using CSnap.Core;

namespace CustomGamePlay;

public interface IMonsterPawnActor : IBasePawnActor, ITPSBaseActor, IEntityActor, IBeAttackAble, IBeAttackAbleColliderDetailHandler, IAnimatorProxy, ITransformView, IKinematicCharacterControllerProxy, ICharacterControllerProxy
{
}
