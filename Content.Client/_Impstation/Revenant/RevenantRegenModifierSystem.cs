using Content.Shared.Revenant;
using Content.Shared.Revenant.Components;
using Robust.Client.GameObjects;
using Robust.Shared.Utility;
using System.Numerics;
using Content.Shared.Alert.Components;
using Timer = Robust.Shared.Timing.Timer;

namespace Content.Client.Revenant;

public sealed class RevenantRegenModifierSystem : EntitySystem
{
    [Dependency] private readonly SpriteSystem _sprite = default!;

    private readonly SpriteSpecifier _witnessIndicator = new SpriteSpecifier.Texture(new ResPath("Interface/Actions/scream.png"));

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<RevenantRegenModifierComponent, GetGenericAlertCounterAmountEvent>(OnGetCounterAmount);
        SubscribeNetworkEvent<RevenantHauntWitnessEvent>(OnWitnesses);
    }

    private void OnWitnesses(RevenantHauntWitnessEvent args)
    {
        foreach (var witness in args.Witnesses)
        {
            var ent = GetEntity(witness);
            if (TryComp<SpriteComponent>(ent, out var sprite))
            {
                var layer = _sprite.AddLayer(ent, _witnessIndicator);

                _sprite.LayerMapSet(ent, RevenantWitnessVisuals.Key, layer);
                _sprite.LayerSetOffset(ent, layer, new Vector2(0, 0.8f));
                _sprite.LayerSetScale(ent, layer, new Vector2(0.65f, 0.65f));

                Timer.Spawn(TimeSpan.FromSeconds(5), () => _sprite.RemoveLayer(ent, RevenantWitnessVisuals.Key));
            }
        }
    }

    private void OnGetCounterAmount(Entity<RevenantRegenModifierComponent> ent, ref GetGenericAlertCounterAmountEvent args)
    {
        if (args.Handled)
            return;

        if (ent.Comp.Alert != args.Alert)
            return;

        var witnesses = Math.Clamp(ent.Comp.Witnesses.Count, 0, 99);
        args.Amount = witnesses;
    }
}

public enum RevenantWitnessVisuals : byte
{
    Key
}
