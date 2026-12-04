namespace IQIGame.Onigao.GamePlay;

public class BuddyMoveComponent : EntityMoveComponent
{
	private EntityAnimationComponent _animComponent;

	public override uint MaxStore => 3u;

	public override TransformAgent transform => _entity.transform;

	protected override EntityAnimationComponent animComponent
	{
		get
		{
			_animComponent = _animComponent ?? _entity.GetComponent<EntityAnimationComponent>(ETComponentType.EntityAnimation);
			return _animComponent;
		}
	}

	protected override TNavigationController navigationCtrl => (_entity as BaseBuddyEntity).navigationCtrl;

	public override void OnPoolReset()
	{
		_animComponent = null;
	}
}
