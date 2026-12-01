using Content.Client._Impstation.Administration.Components;
using Robust.Client.GameObjects;
using Robust.Shared.Utility;
using System.Numerics;

namespace Content.Client._Impstation.Administration.Systems;

public sealed class EatSignSystem : EntitySystem
{
    [Dependency] private readonly SpriteSystem _sprite = default!;

    public override void Initialize()
    {
        SubscribeLocalEvent<EatSignComponent, ComponentStartup>(EatSignAdded);
        SubscribeLocalEvent<EatSignComponent, ComponentShutdown>(EatSignRemoved);
    }

    private void EatSignRemoved(EntityUid uid, EatSignComponent component, ComponentShutdown args)
    {
        if (!_sprite.LayerMapTryGet(uid, EatSignKey.Key, out var layer, false))
            return;

        _sprite.RemoveLayer(uid, layer);
    }

    private void EatSignAdded(EntityUid uid, EatSignComponent component, ComponentStartup args)
    {
        if (!TryComp<SpriteComponent>(uid, out var sprite))
            return;

        if (_sprite.LayerMapTryGet(uid, EatSignKey.Key, out _, false))
            return;

        var adj = _sprite.GetLocalBounds((uid, sprite)).Height - 0.6f;

        var layer = _sprite.AddLayer(uid, new SpriteSpecifier.Rsi(new ResPath("_Impstation/Objects/Misc/eatsign.rsi"), "sign"));
        _sprite.LayerMapSet(uid, EatSignKey.Key, layer);

        _sprite.LayerSetOffset(uid, layer, new Vector2(0.0f, adj));
        sprite.LayerSetShader(layer, "unshaded");
    }

    private enum EatSignKey
    {
        Key,
    }
}
