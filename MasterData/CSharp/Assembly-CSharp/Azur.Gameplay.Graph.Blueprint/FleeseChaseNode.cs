using System;
using AK.Wwise;
using Azur.Gameplay.Log;
using Azur.Gameplay.WorldPlayable;
using Azur.Gameplay.WorldPlayable.FleeseChase;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
[Name("FleeseChase 玩法主模块", 0)]
[Category("世界/玩法")]
[Description("FleeseChase 玩法主要模块 用以初始化和提供玩法中事件回调")]
public class FleeseChaseNode : BasePlayableFlowNode
{
	[Name("注视前置寻路点子对象tag", 0)]
	public BBParameter<string> onLookPrePosTag;

	[Name("女主注视位置子对象tag", 0)]
	public BBParameter<string> onLookPosTag;

	[Name("男主注视位置子对象tag", 0)]
	public BBParameter<string> maleOnLookPosTag;

	[Name("小玉NPC子对象tag", 0)]
	public BBParameter<string> npcTag;

	[Name("莉莉NPC子对象tag", 0)]
	public BBParameter<string> npcLilyTag;

	[Name("跳跃触发器tag", 0)]
	public BBParameter<string> jumpTriggerTag;

	[Name("二层终点触发器tag", 0)]
	public BBParameter<string> floor2TriggerTag;

	[Name("遇见莉莉触发器tag", 0)]
	public BBParameter<string> meetLilyTriggerTag;

	[Name("女主注视时间轴ID", 0)]
	public BBParameter<long> onLookTimelineId;

	[Name("男主注视时间轴ID", 0)]
	public BBParameter<long> maleOnLookTimelineId;

	[Name("BGM停止事件", 0)]
	public BBParameter<string> stopBGMEventName;

	[Name("调试模式", 0)]
	public BBParameter<bool> debugMode;

	[Name("飘字时间", 0)]
	public BBParameter<float> messageTime;

	[Name("存档ID", 0)]
	public BBParameter<int> archiveId;

	[Name("超出距离时飘字", 0)]
	public BBParameter<string> outRangeHint;

	private FlowOutput m_OnModuleStart;

	private FlowOutput m_OnModuleEnd;

	private FlowOutput m_OnModuleReset;

	private FlowOutput m_OnModuleFail;

	private FleeseChase m_FleeseChase;

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		AddFlowInput("开始", OnStartInput);
		AddFlowInput("重置", OnResetInput);
		AddFlowInput("跳过", (Flow _) =>
		{
			m_FleeseChase?.Skip();
		});
		m_OnModuleStart = AddFlowOutput("开始时");
		m_OnModuleEnd = AddFlowOutput("结束时");
		m_OnModuleReset = AddFlowOutput("重置时");
		m_OnModuleFail = AddFlowOutput("失败时");
	}

	protected override void OnStart()
	{
		base.OnStart();
		if (Playable == null)
		{
			MJLog.LogError("FleeseChaseNode OnStart找不到所属的玩法unit,这个节点只能被使用在玩法蓝图内!graph:{0},graphTarget:{1}", graph?.name, graph?.graphTarget, ELogModule.Playable);
			return;
		}
		PlayableModuleComponent component = Playable.GetComponent<PlayableModuleComponent>();
		if (component == null)
		{
			MJLog.LogError("FleeseChaseNode OnStart获取不到PlayableModuleComponent,添加玩法module失败!graph:{0},graphTarget:{1}", graph?.name, graph?.graphTarget, ELogModule.Playable);
			return;
		}
		m_FleeseChase = component.AddPlayableModule<FleeseChase>();
		if (m_FleeseChase != null && m_FleeseChase.curState == FleeseChase.EState.None && !GetFlag())
		{
			FleeseChaseInitData initData = new FleeseChaseInitData
			{
				npcTag = npcTag?.value,
				npcLilyTag = npcLilyTag?.value,
				jumpTriggerTag = jumpTriggerTag?.value,
				onLookPrePosTag = onLookPrePosTag?.value,
				onLookPosTag = onLookPosTag?.value,
				maleOnLookPosTag = maleOnLookPosTag?.value,
				floor2TriggerTag = floor2TriggerTag?.value,
				meetLilyTriggerTag = meetLilyTriggerTag?.value,
				onLookTimelineId = (onLookTimelineId?.value ?? 0),
				maleOnLookTimelineId = (maleOnLookTimelineId?.value ?? 0),
				debugMode = (debugMode?.value ?? false),
				time = messageTime.value,
				hintText = outRangeHint.value,
				stopBGMEventName = stopBGMEventName.value,
				OnStartPlay = OnModuleStart,
				OnSuccess = OnModuleEnd,
				OnRestart = OnModuleReset,
				OnFail = OnModuleFail
			};
			m_FleeseChase.Initialize(initData);
		}
	}

	protected override void OnStop()
	{
		base.OnStop();
		string text = stopBGMEventName?.value;
		if (!string.IsNullOrEmpty(text))
		{
			AudioManager.Play(text);
		}
		m_FleeseChase = null;
	}

	private void OnStartInput(Flow flow)
	{
		if (m_FleeseChase != null)
		{
			if (HasFleeseCheckpoint())
			{
				m_OnModuleEnd.Call(flow);
			}
			else if (m_FleeseChase.curState == FleeseChase.EState.Initialize || m_FleeseChase.curState == FleeseChase.EState.Restart)
			{
				m_FleeseChase.Start();
			}
		}
	}

	private bool HasFleeseCheckpoint()
	{
		return GetFlag();
	}

	private bool GetFlag()
	{
		if (TryGetBooleanArchiveInfo(out var archiveInfo))
		{
			return archiveInfo.flag;
		}
		return false;
	}

	private bool TryGetBooleanArchiveInfo(out BooleanArchiveInfo archiveInfo)
	{
		archiveInfo = null;
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit == null)
		{
			return false;
		}
		PlayableArchiveController component = playableUnit.GetComponent<PlayableArchiveController>();
		if (component == null)
		{
			return false;
		}
		archiveInfo = component.GetArchiveInfo(archiveId.value) as BooleanArchiveInfo;
		return archiveInfo != null;
	}

	private void OnResetInput(Flow flow)
	{
		if (m_FleeseChase != null && m_FleeseChase.curState != FleeseChase.EState.None)
		{
			m_FleeseChase.ReStart();
		}
	}

	private void OnModuleStart()
	{
		m_OnModuleStart.Call(default);
	}

	private void OnModuleEnd()
	{
		m_OnModuleEnd.Call(default);
	}

	private void OnModuleReset()
	{
		m_OnModuleReset.Call(default);
	}

	private void OnModuleFail()
	{
		m_OnModuleFail.Call(default);
	}
}
