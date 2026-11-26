using Azur.Gameplay.InsertionDialogue;
using Azur.Gameplay.Table;
using Cinemachine;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using Lens.Gameplay.Story;
using Protocal.Cs;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CanvasNodes;

[Category("Battle/Story/Action")]
[Description("播放剧情Id")]
[Name("播放剧情Id", 0)]
public class PlayStory : ActionTask
{
	[Name("剧情配置", 0)]
	public BBParameter<string> storyID;

	[Name("是否连续播放", 0)]
	public BBParameter<bool> isContinuous = false;

	[Name("结束后黑幕需要暂停时间（特殊 不要修改）", 0)]
	public bool isPageMaskElapse = true;

	[Name("指定舞台位置", 0)]
	private BBParameter<WorldConst.BattleStoryPlayCenterType> CenterType = WorldConst.BattleStoryPlayCenterType.Default;

	[Name("怪物组worldMapId", 0)]
	private BBParameter<int> worldMapId = -1;

	[Name("怪物索引", 0)]
	private BBParameter<int> monsterIdx = -1;

	[Name("使用怪物自身旋转(默认使用怪物组配表旋转)", 0)]
	private BBParameter<bool> useMonsterRotation = false;

	[Name("绝对坐标", 0)]
	private BBParameter<Vector3> position = Vector3.zero;

	[Name("绝对旋转", 0)]
	private BBParameter<Vector3> eulerAngle = Vector3.zero;

	protected override string info => "播放剧情";

	protected override void OnExecute()
	{
		int num = int.Parse(storyID.value);
		TDStory data = TDBaseTable<TDStoryTable, TDStory, int>.GetData(num);
		if (data == null)
		{
			return;
		}
		if (data.storyType == 2)
		{
			if (!InsertionDialogueHelper.PlayStoryLeftInsertionDialogue(num, PlayEnd))
			{
				EndAction(success: false);
			}
			return;
		}
		StoryCallPlayParam storyCallPlayParam = new StoryCallPlayParam
		{
			isPageMaskElapse = isPageMaskElapse
		};
		if (CenterType.value == WorldConst.BattleStoryPlayCenterType.WorldMap)
		{
			EnemyGroupUnit enemyGroupUnit = AzurWorld.EnemyGroupMgr.GetEnemyGroupUnit(FightObjType.FOMonster, worldMapId.value);
			if (enemyGroupUnit != null)
			{
				Entity entity = enemyGroupUnit.GetEnemyUnitByEnemyIndex(monsterIdx.value)?.monsterEntity?.entity;
				if (entity != null)
				{
					storyCallPlayParam.playPosition = entity.transform.position;
					if (useMonsterRotation.value)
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
		else if (CenterType.value == WorldConst.BattleStoryPlayCenterType.FixPoint)
		{
			storyCallPlayParam.playPosition = position.value;
			storyCallPlayParam.playRotation = Quaternion.Euler(eulerAngle.value);
		}
		AzurWorld.StoryMgr.PlayStory(num, PlayEnd, isContinuous.value, null, null, null, storyCallPlayParam);
	}

	private void PlayEnd(bool isOver, StoryRealEndCallbackParam param)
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
		EndAction(success: true);
	}
}
