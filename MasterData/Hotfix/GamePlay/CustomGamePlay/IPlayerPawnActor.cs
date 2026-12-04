using CSnap.Core;

namespace CustomGamePlay;

public interface IPlayerPawnActor : IBasePawnActor, ITPSBaseActor, IEntityActor, IBeAttackAble, IBeAttackAbleColliderDetailHandler, IAnimatorProxy, ITransformView, IKinematicCharacterControllerProxy, ICharacterControllerProxy, IIkProxy
{
}
