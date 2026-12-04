using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class LevelEntityAudioComponent : EntityAudioComponent
{
	private new LevelPlayRealityEntity _entity;

	public override void OnCreate(TEntity entity)
	{
		base.OnCreate(entity);
		_entity = entity as LevelPlayRealityEntity;
	}

	protected override GameObject GetGameObject()
	{
		return _entity?.transform.gameObject;
	}

	protected override void PlayBuildInLoopAudio()
	{
		if (!_entity.isPlayerAvatarEntity)
		{
			DynLevelEntity dynLevelEntity = _entity.GetDynLevelEntity();
			if (dynLevelEntity.loopAudio != 0)
			{
				PlayLoopAudio(dynLevelEntity.loopAudio);
			}
		}
	}

	public override void OnPoolReset()
	{
		base.OnPoolReset();
		_entity = null;
	}

	public void RecoverBuildInLoopAudio(int externalLoopAudioCid)
	{
		StopLoopAudio(removeSource: false, externalLoopAudioCid);
		PlayBuildInLoopAudio();
	}
}
