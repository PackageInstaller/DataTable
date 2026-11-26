using System;
using AK.Wwise;
using Azur.Gameplay.Log;
using Azur.Gameplay.WorldPlayable;
using Azur.Gameplay.WorldPlayable.HanyouyouChase;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
[Name("HanyouyouChase 玩法主模块", 0)]
[Category("世界/玩法")]
[Description("寒悠悠追逐玩法主模块(单配置) 初始化后npc行为树暂停待命,过场结束后由[开始逃跑]输入恢复;路径事件由玩家进触发器触发(triggerType=EnterTrigger,按triggerTag匹配),或由[触发路径事件]输入按[外部触发Tag]外部触发(triggerType=External,与进触发器共用tag→配置→事件Key转换,triggerTag无需对应真实触发器),命中时从[路径事件时]输出,蓝图按[事件Key]分流演出;外部触发命中且事件配置了npcFlight时直接启动寒悠悠NPC轨道飞行(演出编排归蓝图,模块不做门控联动),进触发器路径经演出门控的由[演出结束]触发NPC飞行;蓝图开QTEPage,玩家点击后调[QTE成功]仅触发玩家飞行(playerFlight配置:飞行模式/路点/坐骑轨道,不启动NPC飞行;MountedRail模式由模块自动骑乘临时坐骑playerMountId并沿playerRailGroupId轨道飞行,无需蓝图处理坐骑)")]
public class HanyouyouChaseNode : BasePlayableFlowNode
{
	[Name("追逐配置", 0)]
	public BBParameter<HanyouyouChaseConfig> chaseConfig;

	[Name("调试模式", 0)]
	public BBParameter<bool> debugMode;

	private FlowOutput m_OnModuleStart;

	private FlowOutput m_OnModuleFleeStart;

	private FlowOutput m_OnModuleSuccess;

	private FlowOutput m_OnModuleFail;

	private FlowOutput m_OnModuleReset;

	private FlowOutput m_OnPathEvent;

	private FlowOutput m_OnPlayerWaypointFlightDone;

	private HanyouyouChase m_HanyouyouChase;

	private string m_LastEventKey = "";

	private bool m_LastWaypointFlightSuccess;

	private ValueInput<string> m_ExternalTriggerTag;

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		AddFlowInput("开始", OnStartInput);
		AddFlowInput("开始逃跑", OnStartFleeInput);
		AddFlowInput("演出结束", OnPerformEndInput);
		AddFlowInput("重置", OnResetInput);
		AddFlowInput("跳过", OnSkipInput);
		AddFlowInput("QTE成功", OnQteSuccessInput);
		AddFlowInput("QTE失败", OnQteFailInput);
		AddFlowInput("触发路径事件", OnExternalPathEventInput);
		m_ExternalTriggerTag = AddValueInput<string>("外部触发Tag");
		m_OnModuleStart = AddFlowOutput("开始时");
		m_OnModuleFleeStart = AddFlowOutput("逃跑开始时");
		m_OnPathEvent = AddFlowOutput("路径事件时");
		m_OnModuleSuccess = AddFlowOutput("成功时");
		m_OnModuleFail = AddFlowOutput("失败时");
		m_OnModuleReset = AddFlowOutput("重置时");
		m_OnPlayerWaypointFlightDone = AddFlowOutput("路点飞行完成时");
		AddValueOutput("事件Key", () => m_LastEventKey);
		AddValueOutput("路点飞行成功", () => m_LastWaypointFlightSuccess);
	}

	protected override void OnStart()
	{
		base.OnStart();
		if (Playable == null)
		{
			MJLog.LogError("HanyouyouChaseNode OnStart找不到所属的玩法unit,这个节点只能被使用在玩法蓝图内!graph:{0},graphTarget:{1}", graph?.name, graph?.graphTarget, ELogModule.Playable);
			return;
		}
		PlayableModuleComponent component = Playable.GetComponent<PlayableModuleComponent>();
		if (component == null)
		{
			MJLog.LogError("HanyouyouChaseNode OnStart获取不到PlayableModuleComponent,添加玩法module失败!graph:{0},graphTarget:{1}", graph?.name, graph?.graphTarget, ELogModule.Playable);
			return;
		}
		m_HanyouyouChase = component.AddPlayableModule<HanyouyouChase>();
		m_HanyouyouChase?.Preload(chaseConfig?.value);
	}

	protected override void OnStop()
	{
		base.OnStop();
		string text = chaseConfig?.value?.stopBGMEventName;
		if (!string.IsNullOrEmpty(text))
		{
			AudioManager.Play(text);
		}
		m_HanyouyouChase = null;
		m_LastEventKey = "";
	}

	private void OnStartInput(Flow flow)
	{
		if (m_HanyouyouChase != null)
		{
			if (m_HanyouyouChase.initialized)
			{
				m_HanyouyouChase.CompleteRestart();
				return;
			}
			HanyouyouChaseInitData initData = new HanyouyouChaseInitData
			{
				config = chaseConfig?.value,
				debugMode = (debugMode?.value ?? false),
				OnStartPlay = OnModuleStart,
				OnFleeStart = OnModuleFleeStart,
				OnSuccess = OnModuleSuccess,
				OnFail = OnModuleFail,
				OnRestart = OnModuleReset,
				OnPathEvent = OnModulePathEvent,
				OnPlayerWaypointFlightDone = OnModulePlayerWaypointFlightDone
			};
			m_HanyouyouChase.Initialize(initData);
		}
	}

	private void OnStartFleeInput(Flow flow)
	{
		if (m_HanyouyouChase != null && m_HanyouyouChase.initialized)
		{
			m_HanyouyouChase.StartFlee();
		}
	}

	private void OnPerformEndInput(Flow flow)
	{
		if (m_HanyouyouChase != null && m_HanyouyouChase.initialized)
		{
			m_HanyouyouChase.EndPerform();
		}
	}

	private void OnResetInput(Flow flow)
	{
		if (m_HanyouyouChase != null && m_HanyouyouChase.initialized)
		{
			m_HanyouyouChase.ReStart();
		}
	}

	private void OnSkipInput(Flow flow)
	{
		m_HanyouyouChase?.Skip();
	}

	private void OnModuleStart()
	{
		if (m_HanyouyouChase != null)
		{
			m_OnModuleStart.Call(default);
		}
	}

	private void OnModuleFleeStart()
	{
		if (m_HanyouyouChase != null)
		{
			m_OnModuleFleeStart.Call(default);
		}
	}

	private void OnModuleSuccess()
	{
		if (m_HanyouyouChase != null)
		{
			m_OnModuleSuccess.Call(default);
		}
	}

	private void OnModuleFail()
	{
		if (m_HanyouyouChase != null)
		{
			m_OnModuleFail.Call(default);
		}
	}

	private void OnModuleReset()
	{
		if (m_HanyouyouChase != null)
		{
			m_OnModuleReset.Call(default);
		}
	}

	private void OnModulePathEvent(string eventKey)
	{
		if (m_HanyouyouChase != null)
		{
			m_LastEventKey = eventKey ?? "";
			m_OnPathEvent.Call(default);
		}
	}

	private void OnModulePlayerWaypointFlightDone(bool success)
	{
		if (m_HanyouyouChase != null)
		{
			m_LastWaypointFlightSuccess = success;
			m_OnPlayerWaypointFlightDone.Call(default);
		}
	}

	private void OnQteSuccessInput(Flow flow)
	{
		if (m_HanyouyouChase != null && m_HanyouyouChase.initialized)
		{
			m_HanyouyouChase.OnQteSuccess();
		}
	}

	private void OnQteFailInput(Flow flow)
	{
		if (m_HanyouyouChase != null && m_HanyouyouChase.initialized)
		{
			m_HanyouyouChase.OnQteFail();
		}
	}

	private void OnExternalPathEventInput(Flow flow)
	{
		if (m_HanyouyouChase != null && m_HanyouyouChase.initialized)
		{
			m_HanyouyouChase.TriggerPathEvent(m_ExternalTriggerTag?.value);
		}
	}
}
