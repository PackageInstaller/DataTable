using CSnap.Core;

namespace CustomGamePlay;

public interface ITPSBaseActor : IEntityActor, IBeAttackAble, IBeAttackAbleColliderDetailHandler, IAnimatorProxy, ITransformView
{
}
