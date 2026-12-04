using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class MainCityEntityAudioComponent : EntityAudioComponent
{
	private new MainCityRealityEntity _entity;

	public override void OnCreate(TEntity entity)
	{
		base.OnCreate(entity);
		_entity = entity as MainCityRealityEntity;
	}

	protected override GameObject GetGameObject()
	{
		return _entity?.transform.gameObject;
	}

	protected override void PlayBuildInLoopAudio()
	{
		_ = _entity.isPlayerAvatarEntity;
	}

	public override void OnPoolReset()
	{
		base.OnPoolReset();
		_entity = null;
	}
}
