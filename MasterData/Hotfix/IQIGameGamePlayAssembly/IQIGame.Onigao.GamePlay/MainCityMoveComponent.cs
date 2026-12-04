using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class MainCityMoveComponent : EntityMoveComponent
{
	private EntityAnimationComponent _animComponent;

	public MainCityRealityEntity entity => _entity as MainCityRealityEntity;

	public override TransformAgent transform => entity.transform;

	protected override TNavigationController navigationCtrl => Singleton<MainCityModule>.Instance.mainController.regionCtrl.navigationCtrl;

	protected override EntityAnimationComponent animComponent
	{
		get
		{
			_animComponent = _animComponent ?? entity.GetComponent<MainCityAnimationComponent>(ETComponentType.EntityAnimation);
			return _animComponent;
		}
	}

	public override uint MaxStore => 100u;

	public override void SetActionRotation(Vector3 euler)
	{
		entity.dynEntity.ClientSetDir(euler);
		base.SetActionRotation(euler);
	}

	public override void OnPoolReset()
	{
		_animComponent = null;
	}
}
