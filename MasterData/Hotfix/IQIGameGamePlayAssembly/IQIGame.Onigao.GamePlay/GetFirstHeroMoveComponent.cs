namespace IQIGame.Onigao.GamePlay;

public class GetFirstHeroMoveComponent : EntityMoveComponent
{
	public override TransformAgent transform => _entity.transform;

	public override uint MaxStore => 1u;

	protected override EntityAnimationComponent animComponent => null;

	protected override TNavigationController navigationCtrl => null;

	protected override float _entityHeight => 5f;

	protected override float _groundDetectRayLength => 10f;

	public override void OnPoolReset()
	{
	}
}
