using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.UI;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("87CEEB")]
[Name("奇波保龄球 蓄力界面控制", 0)]
[Category("世界/通用/UI")]
public class BowlingPageNode : WorldFlowNode
{
	private Flow m_Flow;

	private ValueInput<bool> m_hideExit;

	private ValueInput<int> XULiSkillId;

	private ValueInput<int> TansheSkillID;

	private FlowOutput m_OnPageClosed;

	private FlowOutput m_OnPageOpened;

	private bool m_HasCastSkillThisWave;

	private bool m_HasStoppedSkillThisWave;

	private bool m_isChargeSkillRunning;

	private bool m_isLaunchSkillRunning;

	private bool m_IsSkillEventsRegistered;

	private bool m_isstart;

	private PageBowlingOptions m_BowlingOptions;

	protected override void RegisterPorts()
	{
		AddFlowInput("打开", OnOpenFlow);
		AddFlowInput("关闭", OnCloseFlow);
		m_hideExit = AddValueInput<bool>("隐藏退出按钮");
		XULiSkillId = AddValueInput<int>("蓄力技能id").SetDefaultAndSerializedValue(31005651);
		TansheSkillID = AddValueInput<int>("弹射技能id").SetDefaultAndSerializedValue(31005650);
		m_OnPageOpened = AddFlowOutput("页面打开时");
		m_OnPageClosed = AddFlowOutput("页面关闭时");
	}

	private void OnOpenFlow(Flow flow)
	{
		m_Flow = flow;
		ResetSkillState();
		RegisterSkillEvents();
		m_isstart = true;
		OpenBowlingUI();
		m_OnPageOpened.Call(flow);
	}

	private void OnCloseFlow(Flow flow)
	{
		UnregisterSkillEvents();
		m_isstart = false;
		CloseBowlingUI();
		ResetSkillState();
		m_OnPageClosed.Call(flow);
	}

	protected override void OnStop()
	{
		base.OnStop();
		UnregisterSkillEvents();
		m_isstart = false;
		CloseBowlingUI();
		ResetSkillState();
		m_Flow = default;
	}

	private void RegisterSkillEvents()
	{
		if (!m_IsSkillEventsRegistered)
		{
			ExternalManager.AddEvent(EExternalEventType.OnCastSkill, OnCastSkill);
			ExternalManager.AddEvent(EExternalEventType.OnStopSkill, OnStopSkill);
			m_IsSkillEventsRegistered = true;
		}
	}

	private void UnregisterSkillEvents()
	{
		if (m_IsSkillEventsRegistered)
		{
			ExternalManager.RemoveEvent(EExternalEventType.OnCastSkill, OnCastSkill);
			ExternalManager.RemoveEvent(EExternalEventType.OnStopSkill, OnStopSkill);
			m_IsSkillEventsRegistered = false;
		}
	}

	private void OnCastSkill(BaseEventArgs baseEventArgs)
	{
		if (!(baseEventArgs is CommonIntEventArgs { entityId: var entityId } e))
		{
			return;
		}
		int valueOrDefault = (AzurWorld.playerMgr?.myPlayerData?.mainControlEntityId).GetValueOrDefault();
		if (entityId == valueOrDefault)
		{
			if (e.intArg == XULiSkillId.value)
			{
				m_isChargeSkillRunning = true;
			}
			if (e.intArg == TansheSkillID.value && !m_HasCastSkillThisWave)
			{
				m_isChargeSkillRunning = false;
				m_isLaunchSkillRunning = true;
				m_HasCastSkillThisWave = true;
				m_HasStoppedSkillThisWave = false;
			}
		}
	}

	private void OnStopSkill(BaseEventArgs baseEventArgs)
	{
		if (!(baseEventArgs is CommonTwoIntEventArgs { entityId: var entityId } e))
		{
			return;
		}
		int valueOrDefault = (AzurWorld.playerMgr?.myPlayerData?.mainControlEntityId).GetValueOrDefault();
		if (entityId == valueOrDefault)
		{
			if (e.int1Arg == XULiSkillId.value)
			{
				m_isChargeSkillRunning = false;
			}
			if (e.int1Arg == TansheSkillID.value && !m_HasStoppedSkillThisWave && e.int2Arg == 1)
			{
				m_isLaunchSkillRunning = false;
				m_HasStoppedSkillThisWave = true;
				m_HasCastSkillThisWave = false;
			}
		}
	}

	private void OpenBowlingUI()
	{
		Page page = UIManager.GetPage("PageBowling");
		if (page is PageBowling pageBowling && page.bOpen)
		{
			m_BowlingOptions = CreateBowlingOptions();
			pageBowling.RefreshOptions(m_BowlingOptions);
		}
		else
		{
			m_BowlingOptions = CreateBowlingOptions();
			UIManager.Open<PageBowling>(m_BowlingOptions);
		}
	}

	private PageBowlingOptions CreateBowlingOptions()
	{
		return new PageBowlingOptions
		{
			onExit = OnPageExit,
			hideExit = m_hideExit.value,
			getChargeState = GetChargeState,
			getChargeValue = GetChargeValue
		};
	}

	private int GetChargeState()
	{
		if (!m_isstart)
		{
			return 0;
		}
		if (m_isLaunchSkillRunning)
		{
			return 0;
		}
		if (m_isChargeSkillRunning)
		{
			return 2;
		}
		return 1;
	}

	private float GetChargeValue()
	{
		AliveData aliveData = EntityManager.ControllingEntity?.GetData<AliveData>();
		if (aliveData?.skillSyncInfo != null)
		{
			return Mathf.Clamp01(aliveData.skillSyncInfo.chargingValue);
		}
		return 0f;
	}

	private void OnPageExit()
	{
		OnCloseFlow(m_Flow);
	}

	private void ResetSkillState()
	{
		m_HasCastSkillThisWave = false;
		m_HasStoppedSkillThisWave = false;
		m_isChargeSkillRunning = false;
		m_isLaunchSkillRunning = false;
	}

	private void CloseBowlingUI()
	{
		UIManager.Close<PageBowling>();
		m_BowlingOptions = null;
	}
}
