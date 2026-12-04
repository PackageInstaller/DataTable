namespace IQIGame.Onigao.GamePlay;

public class MiniGameMoveComponent : EntityMoveComponent
{
	private EntityAnimationComponent _animComponent;

	public override uint MaxStore => 1u;

	public MiniGamePlayerAvatarEntity entity => _entity as MiniGamePlayerAvatarEntity;

	public override TransformAgent transform => entity.transform;

	protected override EntityAnimationComponent animComponent
	{
		get
		{
			_animComponent = _animComponent ?? entity.GetComponent<MiniGameAnimationComponent>(ETComponentType.EntityAnimation);
			return _animComponent;
		}
	}

	protected override TNavigationController navigationCtrl => entity.navigationCtrl;

	public override void OnPoolReset()
	{
		_animComponent = null;
	}
}
