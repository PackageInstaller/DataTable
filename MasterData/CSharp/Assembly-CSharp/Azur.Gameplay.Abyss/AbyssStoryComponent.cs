using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.WorldGraph;
using Cinemachine;
using Lens.Framework.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Story;
using Protocal.Cs;
using Protocal.ProtoID;

namespace Azur.Gameplay.Abyss;

public class AbyssStoryComponent : AzurUnitComponent
{
	private int m_StoryID;

	private int m_RelativeWorldMapID;

	private AbyssManager m_AbyssMgr => AzurWorld.abyssMgr;

	private AbyssLevelUnit m_AbyssLevelUnit => m_Target as AbyssLevelUnit;

	private int m_graphOwnerRid => m_AbyssLevelUnit.abyssLevelData.graphOwnerRid;

	protected override void OnCreate()
	{
		m_AbyssMgr.RegisterEvent(EAbyssEvent.AbyssGraphLoadEnd, OnBluePrintLoadEnd);
		m_AbyssMgr.RegisterEvent(EAbyssEvent.AbyssBossIntroStart, OnAbyssBossIntroStart);
	}

	protected override void OnDispose()
	{
		m_AbyssMgr.UnregisterEvent(EAbyssEvent.AbyssGraphLoadEnd, OnBluePrintLoadEnd);
		m_AbyssMgr.UnregisterEvent(EAbyssEvent.AbyssBossIntroStart, OnAbyssBossIntroStart);
		Stop();
	}

	private void Stop()
	{
		m_StoryID = 0;
		m_RelativeWorldMapID = 0;
	}

	private void StartStory()
	{
		if (m_StoryID == 0)
		{
			SendAbyssBossIntroFinish();
			return;
		}
		StoryCallPlayParam storyCallPlayParam = new StoryCallPlayParam
		{
			isStoryUIEnabled = true
		};
		TDWorldmap data = TDWorldmapTable.GetData(m_RelativeWorldMapID, AzurWorld.Instance.CurWorldId);
		if (data != null)
		{
			storyCallPlayParam.playPosition = data.Position;
			storyCallPlayParam.playRotation = data.Rotation;
			AzurWorld.visbleMgr.SetWorldObjectVisibleForDungeonStory(show: false, m_RelativeWorldMapID, EEntityHideSource.PlayStory);
			WorldEnemyGroup worldMapUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit<WorldEnemyGroup>(m_RelativeWorldMapID);
			if (worldMapUnit != null && worldMapUnit.Group != null && worldMapUnit.Group.IsAllEnemyEntityCreated())
			{
				AzurWorld.visbleMgr.SetWorldObjectVisible(show: true, m_RelativeWorldMapID, EEntityHideSource.DungeonPreloadHide);
			}
		}
		AzurWorld.StoryMgr.GetHandler<WaitFlowPlayStoryHandler>().PlayStory(m_StoryID.ToString(), isContinuous: false, null, null, OnStoryRealEnd, storyCallPlayParam);
	}

	private void OnStoryEndCameraBlend(StoryReturnParam param)
	{
		if (param == null)
		{
			return;
		}
		CinemachineBrain mainCameraBrain = CameraManager.GetMainCameraBrain();
		if (mainCameraBrain != null && mainCameraBrain.ActiveVirtualCamera != null && param.SkipTag == 0 && param.CameraBlendTag == 1)
		{
			TimelineOverCameraTacticsManager timelineOverCameraTacticsManager = CameraManager.CreateTimelineOverCameraTactics(mainCameraBrain.ActiveVirtualCamera.VirtualCameraGameObject);
			timelineOverCameraTacticsManager.SetEnabled(isEnable: true);
			if (param.CameraBlendCurve.keys.Length > 1)
			{
				timelineOverCameraTacticsManager.blendDefinitionCustom = new BlendDefinitionCustom
				{
					IsValid = true,
					m_Style = CinemachineBlendDefinition.Style.Custom,
					m_Time = (float)param.CameraBlendTimeMs / 1000f,
					m_CustomCurve = param.CameraBlendCurve
				};
			}
		}
		if (param.CameraResetTag == 1)
		{
			(CameraManager.GetTactics(ECameraType.NewWorld) as NewBigWorldCameraTacticsManager)?.ResetCameraDirectionToCharacterOrientation();
		}
	}

	private void SendAbyssBossIntroFinish()
	{
		CSAbyssBossIntroDone cSAbyssBossIntroDone = ProtoFactory.Get<CSAbyssBossIntroDone>();
		cSAbyssBossIntroDone.stageId = (uint)m_StoryID;
		NetManager.SendMessage(CSProtoIDType.CSProtoAbyssBossIntroDone, cSAbyssBossIntroDone, OnBossIntroSendFinish, isMask: false);
	}

	private void OnBossIntroSendFinish(int errorCode, object msgData)
	{
		if (m_graphOwnerRid != 0)
		{
			AzurWorld.GraphOwnerMgr.GraphDispatch(m_graphOwnerRid, EGraphSendEventType.StoryEnd, VarList.Get() < m_StoryID);
		}
	}

	private void OnStoryRealEnd(StoryReturnParam param)
	{
		OnStoryEndCameraBlend(param);
		AzurWorld.visbleMgr.SetWorldObjectVisibleForDungeonStory(show: true, m_RelativeWorldMapID, EEntityHideSource.PlayStory);
		SendAbyssBossIntroFinish();
	}

	private void OnBluePrintLoadEnd(EAbyssEvent ev, VarList args)
	{
		if (ev == EAbyssEvent.AbyssGraphLoadEnd && m_StoryID != 0)
		{
			StartStory();
		}
	}

	private void OnAbyssBossIntroStart(EAbyssEvent ev, VarList args)
	{
		m_StoryID = args.GetInt(0);
		m_RelativeWorldMapID = args.GetInt(1);
		if (m_graphOwnerRid != 0)
		{
			StartStory();
		}
	}
}
