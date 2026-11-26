using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.WorldPlayable;
using Azur.Gameplay.WorldPlayable.ShowWayGrass;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
[Name("指路草玩法 主模块", 0)]
[Category("世界/玩法")]
[Description("指路草玩法状态机, 复用已有通用节点处理交互/范围/Timeline")]
public class ShowWayGrassNode : BasePlayableFlowNode
{
	[Header("------ 物件相关配置 -------")]
	[Name("标签配置", 0)]
	[Description("按 tag 把 PlayableUnit 中的所有 PlayableObject 切分成多个步骤")]
	public BBParameter<ShowWayGrassTag> tagConfig;

	[Name("生成延迟配置", 0)]
	public BBParameter<ShowWayGrassSpawnDelay> spawnDelayConfig;

	[Name("NPC玩法停止后保留", 0)]
	public BBParameter<bool> keepNpcAfterStop;

	[Name("目标对象玩法停止后保留", 0)]
	public BBParameter<bool> keepTargetAfterStop;

	[Header("------ 宝箱 -------")]
	[Name("宝箱Index", 0)]
	public BBParameter<int> chestIndex;

	[Name("宝箱Tip配表Id", 0)]
	public BBParameter<int> chestTipConfigId;

	[Name("宝箱Tip显示时长", 0)]
	public BBParameter<float> chestTipDuration;

	[Header("------ 清理 -------")]
	[Name("玩法停止后销毁保留对象延迟(秒)", 0)]
	public BBParameter<float> stopDestroyDelay;

	[Header("------ 剧情 -------")]
	[Name("步骤交互剧情\"stepIndex;storyId;stepIndex;storyId\"", 0)]
	public BBParameter<string> stepInteractStoryConfig;

	[Name("玩法结束后剧情Id", 0)]
	public BBParameter<int> finishStoryId;

	[Header("------ 输出到黑板 -------")]
	[Name("当前步骤Index", 0)]
	public BBParameter<int> curStepIndex;

	[Name("当前步骤StoryId", 0)]
	public BBParameter<int> curStepStoryId;

	[Name("当前步骤NPC Entity", 0)]
	[Description("步骤NPC就绪/步骤开始 时输出, 蓝图侧给 EntityInteract/SetEntityTimeLinePos 用")]
	public BBParameter<EntityHandle> curStepNpcEntity;

	[Name("当前步骤目标ObjId", 0)]
	public BBParameter<int> curStepTargetObjId;

	[Name("当前步骤目标 Entity", 0)]
	[Description("步骤目标就绪时输出, 蓝图侧给 EntityInteract/SetEntityTimeLinePos 用")]
	public BBParameter<EntityHandle> curStepTargetEntity;

	[Name("当前步骤目标Obj", 0)]
	[Description("步骤目标触达时输出, 蓝图侧给 SetEntityTimeLinePos/PlayableRangeCheck 用")]
	public BBParameter<PlayableObjectBase> curStepTargetObj;

	private FlowOutput m_OutInteractStartTask;

	private FlowOutput m_OutStepNpcReady;

	private FlowOutput m_OutStepBegin;

	private FlowOutput m_OutStepTargetCreated;

	private FlowOutput m_OutStepReached;

	private FlowOutput m_OutPerformanceBegin;

	private FlowOutput m_OutStopCleanup;

	private FlowOutput m_OutPlayableFinish;

	private ShowWayGrassModule m_Module;

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		AddFlowInput("初始化", InInitialize);
		AddFlowInput("玩法开始失败", InPlayableStartFail);
		AddFlowInput("步骤交互完成", InStepInteractDone);
		AddFlowInput("步骤目标触达", InStepTargetReached);
		AddFlowInput("步骤表演完成", InStepPerformanceDone);
		m_OutInteractStartTask = AddFlowOutput("触发开始交互");
		m_OutStepNpcReady = AddFlowOutput("步骤NPC就绪");
		m_OutStepBegin = AddFlowOutput("步骤开始");
		m_OutStepTargetCreated = AddFlowOutput("步骤目标生成");
		m_OutStepReached = AddFlowOutput("步骤目标触达");
		m_OutPerformanceBegin = AddFlowOutput("玩法完成表演开始");
		m_OutStopCleanup = AddFlowOutput("玩法停止清理");
		m_OutPlayableFinish = AddFlowOutput("玩法完成");
	}

	protected override void OnStart()
	{
		base.OnStart();
		if (Playable == null)
		{
			MJLog.LogError("ShowWayGrassNode onStart找不到所属的玩法unit! graph:{0}, graphTarget:{1}", graph?.name, graph?.graphTarget, ELogModule.Playable);
			return;
		}
		PlayableModuleComponent component = Playable.GetComponent<PlayableModuleComponent>();
		if (component == null)
		{
			MJLog.LogError("ShowWayGrassNode onStart获取不到PlayableModuleComponent! graph:{0}, graphTarget:{1}", graph?.name, graph?.graphTarget, ELogModule.Playable);
		}
		else
		{
			m_Module = component.AddPlayableModule<ShowWayGrassModule>();
		}
	}

	protected override void OnStop()
	{
		base.OnStop();
		m_Module = null;
		curStepNpcEntity.value = null;
		curStepTargetObj.value = null;
	}

	private void InInitialize(Flow flow)
	{
		if (m_Module != null)
		{
			ShowWayGrassTag value = tagConfig.value;
			if (value == null || string.IsNullOrEmpty(value.grass))
			{
				MJLog.LogError("ShowWayGrassNode tag配置为空或缺少npc tag", ELogModule.Playable);
				return;
			}
			ShowWayGrassInitData initData = new ShowWayGrassInitData
			{
				tagConfig = value,
				spawnDelay = spawnDelayConfig.value,
				keepNpcAfterStop = keepNpcAfterStop.value,
				keepTargetAfterStop = keepTargetAfterStop.value,
				chestObjId = chestIndex.value,
				chestTipConfigId = chestTipConfigId.value,
				chestTipDuration = chestTipDuration.value,
				stopDestroyDelay = stopDestroyDelay.value,
				stepInteractStories = ParseStepInteractStories(stepInteractStoryConfig.value),
				onInteractStartTask = OutInteractStartTask,
				onStepNpcReady = OutStepNpcReady,
				onStepBegin = OutStepBegin,
				onStepTargetCreated = OutStepTargetCreated,
				onStepReached = OutStepReached,
				onPerformanceBegin = OutPerformanceBegin,
				onStopCleanup = OutStopCleanup,
				onPlayableFinish = OutPlayableFinish
			};
			m_Module.Initialize(initData);
		}
	}

	private void InPlayableStartFail(Flow flow)
	{
		m_Module?.OnPlayableStartFail();
	}

	private void InStepInteractDone(Flow flow)
	{
		m_Module?.OnStepInteractDone();
	}

	private void InStepTargetReached(Flow flow)
	{
		m_Module?.OnStepTargetReached();
	}

	private void InStepPerformanceDone(Flow flow)
	{
		m_Module?.OnStepPerformanceDone();
	}

	private void OutInteractStartTask()
	{
		m_OutInteractStartTask.Call(default);
	}

	private void OutStepNpcReady(int stepIndex)
	{
		UpdateBlackboard(stepIndex);
		m_OutStepNpcReady.Call(default);
	}

	private void OutStepTargetCreated(int id, EntityHandle targetEntity)
	{
		curStepTargetObjId.value = id;
		curStepTargetEntity.value = targetEntity;
		m_OutStepTargetCreated.Call(default);
	}

	private void OutStepBegin(int stepIndex)
	{
		UpdateBlackboard(stepIndex);
		m_OutStepBegin.Call(default);
	}

	private void OutStepReached(int stepIndex)
	{
		UpdateBlackboard(stepIndex);
		curStepTargetObj.value = m_Module?.curStepTargetObj;
		m_OutStepReached.Call(default);
	}

	private void OutPerformanceBegin()
	{
		m_OutPerformanceBegin.Call(default);
	}

	private void OutStopCleanup()
	{
		m_OutStopCleanup.Call(default);
	}

	private void OutPlayableFinish()
	{
		m_OutPlayableFinish.Call(default);
	}

	private void UpdateBlackboard(int stepIndex)
	{
		curStepIndex.value = stepIndex;
		curStepNpcEntity.value = m_Module.GetStepNpcEntityHandle(stepIndex);
		curStepStoryId.value = m_Module.GetStepInteractStoryId(stepIndex);
	}

	private static Dictionary<int, int> ParseStepInteractStories(string config)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		if (string.IsNullOrWhiteSpace(config))
		{
			return dictionary;
		}
		string[] array = config.Split(';');
		if ((array.Length & 1) != 0)
		{
			MJLog.LogError("ShowWayGrassNode 步骤剧情配置个数不是偶数 config={0}", config, ELogModule.Playable);
		}
		for (int i = 0; i + 1 < array.Length; i += 2)
		{
			string text = array[i].Trim();
			string text2 = array[i + 1].Trim();
			if (!string.IsNullOrEmpty(text) || !string.IsNullOrEmpty(text2))
			{
				if (!int.TryParse(text, out var result) || !int.TryParse(text2, out var result2))
				{
					MJLog.LogError("ShowWayGrassNode 步骤剧情配置解析失败 step={0}, story={1}", text, text2, ELogModule.Playable);
				}
				else
				{
					dictionary.set_Item(result, result2);
				}
			}
		}
		return dictionary;
	}
}
