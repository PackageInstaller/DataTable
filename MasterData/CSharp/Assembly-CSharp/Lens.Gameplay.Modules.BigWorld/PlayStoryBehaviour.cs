using Azur.Core.MMap;
using Azur.Gameplay.InsertionDialogue;
using Azur.Gameplay.Table;
using Cinemachine;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Story;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class PlayStoryBehaviour : SkillBehaviorBase
{
	private EntityHandle m_AliveEntity;

	private ConfigPlayStoryBehaviourData m_Data;

	private bool isPlaying;

	public override void Initialize(EntityHandle entity, ConfigObject data)
	{
		base.Initialize(entity, data);
		m_AliveEntity = entity;
		m_Data = data.ReadAs<ConfigPlayStoryBehaviourData>();
	}

	public override void OnReset()
	{
		base.OnReset();
		m_AliveEntity = null;
		m_Data = default;
	}

	public override void Start()
	{
		PlayStory();
	}

	public override void End()
	{
	}

	private void PlayStory()
	{
		if (m_Data == null)
		{
			return;
		}
		TDStory data = TDBaseTable<TDStoryTable, TDStory, int>.GetData(m_Data.storyID);
		if (data == null)
		{
			return;
		}
		if (data.storyType == 2)
		{
			InsertionDialogueHelper.PlayStoryLeftInsertionDialogue(m_Data.storyID, OnPlayEnd);
			return;
		}
		StoryCallPlayParam storyCallPlayParam = new StoryCallPlayParam
		{
			isPageMaskElapse = m_Data.isPageMaskElapse
		};
		if (m_Data.CenterType == WorldConst.BattleStoryPlayCenterType.WorldMap)
		{
			EnemyGroupUnit enemyGroupUnit = AzurWorld.EnemyGroupMgr.GetEnemyGroupUnit(FightObjType.FOMonster, m_Data.worldMapId);
			if (enemyGroupUnit != null)
			{
				Entity entity = enemyGroupUnit.GetEnemyUnitByEnemyIndex(m_Data.monsterIdx)?.monsterEntity?.entity;
				if (entity != null)
				{
					storyCallPlayParam.playPosition = entity.transform.position;
					if (m_Data.useMonsterRotation)
					{
						storyCallPlayParam.playRotation = entity.transform.rotation;
					}
					else
					{
						storyCallPlayParam.playRotation = enemyGroupUnit.GroupRotation;
					}
				}
				else
				{
					storyCallPlayParam.playPosition = enemyGroupUnit.GroupCenter;
					storyCallPlayParam.playRotation = enemyGroupUnit.GroupRotation;
				}
			}
		}
		else if (m_Data.CenterType == WorldConst.BattleStoryPlayCenterType.FixPoint)
		{
			storyCallPlayParam.playPosition = m_Data.position;
			storyCallPlayParam.playRotation = Quaternion.Euler(m_Data.eulerAngle);
		}
		EntityHandle playEntity = m_AliveEntity;
		bool isAIPausedByStory = false;
		AzurWorld.StoryMgr.PlayStory(m_Data.storyID, (bool isOver, StoryRealEndCallbackParam endParam) =>
		{
			OnPlayEnd(isOver, endParam);
			if (isAIPausedByStory && playEntity != null && playEntity.IsValid())
			{
				playEntity.GetEntity<AliveEntity>()?.ResumeAI();
			}
		}, m_Data.isContinuous, null, null, null, storyCallPlayParam, ignoreCheckRepeat: false, (bool isStarted) =>
		{
			if (isStarted && playEntity != null && playEntity.IsValid())
			{
				isAIPausedByStory = true;
				playEntity.GetEntity<AliveEntity>()?.PauseAI();
			}
		});
	}

	private void OnPlayEnd(bool isOver, StoryRealEndCallbackParam param)
	{
		CinemachineBrain mainCameraBrain = CameraManager.GetMainCameraBrain();
		if (mainCameraBrain.ActiveVirtualCamera != null && param.endParam.SkipTag == 0 && param.endParam.CameraBlendTag == 1)
		{
			TimelineOverCameraTacticsManager timelineOverCameraTacticsManager = CameraManager.CreateTimelineOverCameraTactics(mainCameraBrain.ActiveVirtualCamera.VirtualCameraGameObject);
			timelineOverCameraTacticsManager.SetEnabled(isEnable: true);
			if (param.endParam.CameraBlendCurve.keys.Length > 1)
			{
				timelineOverCameraTacticsManager.blendDefinitionCustom = new BlendDefinitionCustom
				{
					IsValid = true,
					m_Style = CinemachineBlendDefinition.Style.Custom,
					m_Time = (float)param.endParam.CameraBlendTimeMs / 1000f,
					m_CustomCurve = param.endParam.CameraBlendCurve
				};
			}
		}
		if (param.endParam.CameraResetTag == 1)
		{
			(CameraManager.GetTactics(ECameraType.NewWorld) as NewBigWorldCameraTacticsManager).ResetCameraDirectionToCharacterOrientation();
		}
	}
}
