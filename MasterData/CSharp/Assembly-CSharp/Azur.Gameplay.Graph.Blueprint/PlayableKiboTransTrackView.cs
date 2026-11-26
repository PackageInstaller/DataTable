using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.WorldPlayable.Bowling;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("矿洞滚地犰专用瞄准线", 0)]
[Category("世界/解谜")]
[Description("独立控制滚地犰变身的轨迹预览")]
public class PlayableKiboTransTrackView : WorldUpdatableFlowNode
{
	private const int DefaultMonsterId = 310056;

	private const int DefaultChargeSkillId = 31005651;

	private const int DefaultLaunchSkillId = 31005650;

	private readonly BowlingTrajectoryPreview_MineDungeon m_TrajectoryPreview = new BowlingTrajectoryPreview_MineDungeon();

	private FlowOutput m_ShowCompleted;

	private FlowOutput m_CloseCompleted;

	private ValueInput<int> m_MonsterId;

	private ValueInput<int> m_ChargeSkillId;

	private ValueInput<int> m_LaunchSkillId;

	private bool m_IsActive;

	private bool m_AreEventsRegistered;

	private int m_ActiveEntityId;

	private int m_ActiveMonsterId;

	private int m_ActiveChargeSkillId;

	private int m_ActiveLaunchSkillId;

	protected override void RegisterPorts()
	{
		AddFlowInput("显示", OnShow);
		AddFlowInput("关闭", OnClose);
		m_ShowCompleted = AddFlowOutput("显示完成");
		m_CloseCompleted = AddFlowOutput("关闭完成");
		m_MonsterId = AddValueInput<int>("怪物ID").SetDefaultAndSerializedValue(310056);
		m_ChargeSkillId = AddValueInput<int>("蓄力技能ID").SetDefaultAndSerializedValue(31005651);
		m_LaunchSkillId = AddValueInput<int>("弹射技能ID").SetDefaultAndSerializedValue(31005650);
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (m_IsActive)
		{
			m_TrajectoryPreview.Update(deltaTime);
		}
	}

	protected override void OnStop()
	{
		StopPreview();
	}

	private void OnShow(Flow flow)
	{
		try
		{
			if (m_IsActive && !IsCurrentTransformTarget())
			{
				StopPreview();
			}
			if (m_IsActive || TryStartPreview())
			{
				m_TrajectoryPreview.SetCharging(isCharging: false);
				m_TrajectoryPreview.Show();
			}
		}
		catch (Exception arg)
		{
			MJLog.LogError("[PlayableKiboTransTrackView] Show trajectory failed. exception:{0}", arg, ELogModule.Playable);
			StopPreview();
		}
		finally
		{
			m_ShowCompleted.Call(flow);
		}
	}

	private void OnClose(Flow flow)
	{
		try
		{
			StopPreview();
		}
		catch (Exception arg)
		{
			MJLog.LogError("[PlayableKiboTransTrackView] Close trajectory failed. exception:{0}", arg, ELogModule.Playable);
		}
		finally
		{
			m_CloseCompleted.Call(flow);
		}
	}

	private bool TryStartPreview()
	{
		MyPlayerData myPlayerData = AzurWorld.playerMgr?.myPlayerData;
		AliveEntity alive = EntityManager.ControllingEntity?.entity as AliveEntity;
		int value = m_MonsterId.value;
		int configId = GetConfigId(alive);
		if (myPlayerData == null || myPlayerData.mainControlType != EPlayerMainControlType.KiBoTransform || myPlayerData.mainControlEntityId == 0 || configId != value)
		{
			return false;
		}
		m_ActiveEntityId = myPlayerData.mainControlEntityId;
		m_ActiveMonsterId = value;
		m_ActiveChargeSkillId = m_ChargeSkillId.value;
		m_ActiveLaunchSkillId = m_LaunchSkillId.value;
		m_IsActive = true;
		RegisterEvents();
		m_TrajectoryPreview.Start();
		StartUpdateRunning();
		return true;
	}

	private void RegisterEvents()
	{
		if (!m_AreEventsRegistered)
		{
			ExternalManager.AddEvent(EExternalEventType.OnCastSkill, OnCastSkill);
			ExternalManager.AddEvent(EExternalEventType.OnStopSkill, OnStopSkill);
			AzurWorld.playerMgr?.RegisterEvent(EPlayerEvent.ETransformMonsterEvent, OnTransformMonster);
			m_AreEventsRegistered = true;
		}
	}

	private void UnregisterEvents()
	{
		if (m_AreEventsRegistered)
		{
			ExternalManager.RemoveEvent(EExternalEventType.OnCastSkill, OnCastSkill);
			ExternalManager.RemoveEvent(EExternalEventType.OnStopSkill, OnStopSkill);
			AzurWorld.playerMgr?.UnregisterEvent(EPlayerEvent.ETransformMonsterEvent, OnTransformMonster);
			m_AreEventsRegistered = false;
		}
	}

	private void OnCastSkill(BaseEventArgs baseEventArgs)
	{
		if (baseEventArgs is CommonIntEventArgs e && IsTargetEntity(e.entityId))
		{
			if (e.intArg == m_ActiveChargeSkillId)
			{
				m_TrajectoryPreview.SetCharging(isCharging: true);
			}
			else if (e.intArg == m_ActiveLaunchSkillId)
			{
				m_TrajectoryPreview.SetCharging(isCharging: false);
				m_TrajectoryPreview.Hide();
			}
		}
	}

	private void OnStopSkill(BaseEventArgs baseEventArgs)
	{
		if (baseEventArgs is CommonTwoIntEventArgs e && IsTargetEntity(e.entityId) && e.int1Arg == m_ActiveChargeSkillId)
		{
			m_TrajectoryPreview.SetCharging(isCharging: false);
		}
	}

	private void OnTransformMonster(EPlayerEvent id, VarList args = null)
	{
		if (m_IsActive && id == EPlayerEvent.ETransformMonsterEvent && args != null && args.GetInt(0) != m_ActiveMonsterId)
		{
			StopPreview();
		}
	}

	private bool IsTargetEntity(int entityId)
	{
		MyPlayerData myPlayerData = AzurWorld.playerMgr?.myPlayerData;
		if (m_IsActive && entityId == m_ActiveEntityId && myPlayerData != null && myPlayerData.mainControlType == EPlayerMainControlType.KiBoTransform)
		{
			return myPlayerData.mainControlEntityId == m_ActiveEntityId;
		}
		return false;
	}

	private bool IsCurrentTransformTarget()
	{
		MyPlayerData myPlayerData = AzurWorld.playerMgr?.myPlayerData;
		AliveEntity alive = EntityManager.ControllingEntity?.entity as AliveEntity;
		if (myPlayerData != null && myPlayerData.mainControlType == EPlayerMainControlType.KiBoTransform && myPlayerData.mainControlEntityId == m_ActiveEntityId)
		{
			return GetConfigId(alive) == m_ActiveMonsterId;
		}
		return false;
	}

	private static int GetConfigId(AliveEntity alive)
	{
		if (alive == null || alive.data == null)
		{
			return 0;
		}
		return alive.data.configId;
	}

	private void StopPreview()
	{
		_ = m_ActiveEntityId;
		_ = m_IsActive;
		m_IsActive = false;
		UnregisterEvents();
		StopUpdateRunning();
		m_TrajectoryPreview.Dispose();
		m_ActiveEntityId = 0;
		m_ActiveMonsterId = 0;
		m_ActiveChargeSkillId = 0;
		m_ActiveLaunchSkillId = 0;
	}
}
