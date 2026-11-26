using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Log;
using Azur.Gameplay.WorldPlayable;
using Azur.Gameplay.WorldPlayable.Bowling;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
[Name("奇波保龄球玩法 主模块", 0)]
[Category("世界/玩法")]
[Description("保龄球玩法主要模块 用以初始化和提供玩法中事件回调")]
public class PlayableBowlingNode : BasePlayableFlowNode
{
	[Name("UI-当前击倒保龄球数量", 0)]
	public BBParameter<int> curBowlingCount;

	[Name("最大波次", 0)]
	public BBParameter<int> maxWave;

	[Name("波次tag列表", 0)]
	public BBParameter<string> waveTagList;

	[Name("奇波变身id", 0)]
	public BBParameter<int> transformId;

	[Name("蓄力未开始时显示瞄准线", 0)]
	public BBParameter<bool> showTrajectoryBeforeCharging = true;

	[Name("特效初始长度", 0)]
	public BBParameter<int> trajectoryInitialLength = 10;

	[Name("特效总长度", 0)]
	public BBParameter<int> trajectoryTotalLength = 20;

	[Name("反弹次数", 0)]
	public BBParameter<int> trajectoryReboundCount = 1;

	[Name("入口NPC tag", 0)]
	public BBParameter<string> tagNpc = "npc";

	[Name("入口奇波tag", 0)]
	public BBParameter<string> tagKibo = "qb";

	[Name("起点tag", 0)]
	public BBParameter<string> tagStart;

	[Name("反弹障碍物tag", 0)]
	public BBParameter<string> tagRebound;

	[Name("保龄球tag-前缀", 0)]
	public BBParameter<string> tagBowling;

	[Name("木桶出现-虚拟状态", 0)]
	public BBParameter<string> appearVirtualState;

	[Name("保龄球受击-虚拟状态", 0)]
	public BBParameter<string> hitVirtualState;

	[Name("保龄球消失-虚拟状态名", 0)]
	public BBParameter<string> skillEndVirtualState;

	private FlowOutput m_OnInit;

	private FlowOutput m_OnStart;

	private FlowOutput m_OnRestart;

	private FlowOutput m_OnReset;

	private FlowOutput m_OnTransform;

	private FlowOutput m_OnBowlingHit;

	private FlowOutput m_OnSkillStart;

	private FlowOutput m_OnSkillEnd;

	private FlowOutput m_OnSuccess;

	private FlowOutput m_OnFail;

	private FlowOutput m_OnStop;

	private Bowling m_Bowling;

	private ValueInput<int> m_ChargeSkillIdInput;

	private ValueInput<int> m_RunSkillIdInput;

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		AddFlowInput("初始化", OnInitInput);
		AddFlowInput("快速重开", (Flow _) =>
		{
			m_Bowling?.Restart();
		});
		AddFlowInput("传送回起始点", OnMoveToStartInput);
		AddFlowInput("开始下一波", OnNextWaveInput);
		AddFlowInput("结算当前波次", OnSettleCurrentWaveInput);
		m_ChargeSkillIdInput = AddValueInput<int>("蓄力技能ID").SetDefaultAndSerializedValue(31005651);
		m_RunSkillIdInput = AddValueInput<int>("弹射技能ID").SetDefaultAndSerializedValue(31005650);
		m_OnInit = AddFlowOutput("初始化完成时");
		m_OnStart = AddFlowOutput("开始玩法时");
		m_OnRestart = AddFlowOutput("开始重开时");
		m_OnReset = AddFlowOutput("快速重开时");
		m_OnTransform = AddFlowOutput("变身成功");
		m_OnBowlingHit = AddFlowOutput("击倒保龄球时");
		m_OnSkillStart = AddFlowOutput("技能开始");
		m_OnSkillEnd = AddFlowOutput("技能结束");
		m_OnSuccess = AddFlowOutput("玩法完成");
		m_OnStop = AddFlowOutput("中止玩法");
		AddValueOutput("总击倒个数", () => m_Bowling?.CurHitCount ?? 0);
		AddValueOutput("最大保龄球数量", () => m_Bowling?.MaxHitCount ?? 0);
	}

	protected override void OnStart()
	{
		base.OnStart();
		if (Playable == null)
		{
			MJLog.LogError("{0} onStart找不到所属的玩法unit,这个节点只能被使用在玩法蓝图内!graph:{1},graphTarget:{2}", GetType().Name, graph?.name, graph?.graphTarget, ELogModule.Playable);
			return;
		}
		PlayableModuleComponent component = Playable.GetComponent<PlayableModuleComponent>();
		if (component == null)
		{
			MJLog.LogError("{0} onStart获取不到PlayableModuleComponent,添加玩法module失败!graph:{1},graphTarget:{2}", GetType().Name, graph?.name, graph?.graphTarget, ELogModule.Playable);
		}
		else
		{
			m_Bowling = component.AddPlayableModule<Bowling>();
		}
	}

	protected override void OnStop()
	{
		base.OnStop();
		m_Bowling = null;
	}

	private void OnInitInput(Flow flow)
	{
		Bowling bowling = m_Bowling;
		if (bowling != null && bowling.CurState == EBowlingState.None)
		{
			List<string> tagList = GetTagList(waveTagList?.value ?? string.Empty);
			maxWave.value = tagList.Count;
			BowlingCfgData initData = new BowlingCfgData
			{
				XULiSkillId = m_ChargeSkillIdInput.value,
				TansheSkillID = m_RunSkillIdInput.value,
				maxWave = maxWave.value,
				waveTagList = tagList,
				transformId = transformId.value,
				showTrajectoryBeforeCharging = showTrajectoryBeforeCharging.value,
				trajectoryInitialLength = trajectoryInitialLength.value,
				trajectoryTotalLength = trajectoryTotalLength.value,
				trajectoryReboundCount = trajectoryReboundCount.value,
				tagNpc = tagNpc.value,
				tagKibo = tagKibo.value,
				tagStart = (tagStart?.value ?? string.Empty),
				tagRebound = (tagRebound?.value ?? string.Empty),
				tagBowling = (tagBowling?.value ?? string.Empty),
				appearVirtualState = (appearVirtualState?.value ?? string.Empty),
				hitVirtualState = (hitVirtualState?.value ?? string.Empty),
				skillEndVirtualState = (skillEndVirtualState?.value ?? string.Empty),
				onInit = OnInitCb,
				onStart = OnStartCb,
				onRestart = () =>
				{
					m_OnRestart.Call(default);
				},
				onReset = OnResetCb,
				onTransform = OnTransformCb,
				onHitCountChange = OnHitCountChangeCb,
				onSkillStart = OnSkillStartCb,
				onSkillEnd = OnSkillEndCb,
				onStop = OnStopCb,
				onFinish = OnFinishCb
			};
			m_Bowling.Init(initData);
		}
	}

	private List<string> GetTagList(string targetList)
	{
		List<string> result = new List<string>();
		if (string.IsNullOrEmpty(targetList))
		{
			MJLog.LogError("【保龄球】 自定义的字符串参数未配置 请检查", ELogModule.Playable);
		}
		else
		{
			targetList.ToListString(result, ':', ignoreEmpty: true);
		}
		return result;
	}

	private void OnNextWaveInput(Flow f)
	{
		m_Bowling?.NextWave();
	}

	private void OnMoveToStartInput(Flow f)
	{
		m_Bowling?.MoveToStartPoint();
	}

	private void OnSettleCurrentWaveInput(Flow f)
	{
		m_Bowling?.SettleCurrentWave();
	}

	private void OnInitCb()
	{
		m_OnInit.Call(default);
	}

	private void OnStartCb()
	{
		m_OnStart.Call(default);
	}

	private void OnResetCb()
	{
		curBowlingCount.value = 0;
		m_OnReset.Call(default);
	}

	private void OnTransformCb()
	{
		m_OnTransform.Call(default);
	}

	private void OnSkillStartCb()
	{
		m_OnSkillStart.Call(default);
	}

	private void OnSkillEndCb()
	{
		m_OnSkillEnd.Call(default);
	}

	private void OnHitCountChangeCb(int count)
	{
		curBowlingCount.value = count;
		m_OnBowlingHit.Call(default);
	}

	private void OnStopCb()
	{
		m_OnStop.Call(default);
	}

	private void OnFinishCb()
	{
		m_OnSuccess.Call(default);
	}
}
