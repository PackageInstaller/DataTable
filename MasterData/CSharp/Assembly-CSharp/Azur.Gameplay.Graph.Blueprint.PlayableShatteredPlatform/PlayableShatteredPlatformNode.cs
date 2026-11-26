using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Log;
using Azur.Gameplay.WorldPlayable;
using Azur.Gameplay.WorldPlayable.ShatteredPlatform;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint.PlayableShatteredPlatform;

[Serializable]
[Name("碎石平台玩法 主模块", 0)]
[Category("世界/玩法")]
[Description("碎石平台玩法主要模块 用以初始化和提供玩法中事件回调")]
public class PlayableShatteredPlatformNode : BasePlayableFlowNode
{
	[Name("能量裂隙tag", 0)]
	public BBParameter<string> fissureTag;

	[Name("碎石平台tag", 0)]
	public BBParameter<string> spTag;

	[Name("最大数量配置名", 0)]
	public BBParameter<string> maxCountParam;

	[Name("目标列表配置名", 0)]
	public BBParameter<string> targetListParam;

	[Name("交互id", 0)]
	public BBParameter<int> interactionId;

	[Name("射箭角色id", 0)]
	public BBParameter<int> midiHeroId;

	[Name("瞄准技能Id", 0)]
	public BBParameter<int> aimSkill;

	[Name("射击技能Id", 0)]
	public BBParameter<int> shootSkill;

	[Name("射击相机自定义偏移量", 0)]
	public BBParameter<Vector3> shootCameraOffset;

	[Name("玩法开始时的碎石状态", 0)]
	public BBParameter<string> spAnimIdle;

	[Name("碎石升起", 0)]
	public BBParameter<string> spAnimRise;

	[Name("碎石拼合成平台", 0)]
	public BBParameter<string> spAnimMerge;

	[Name("平台散成碎石", 0)]
	public BBParameter<string> spAnimShatter;

	[Name("碎石进入禁用", 0)]
	public BBParameter<string> spAnimTriggerInactiveFromShatter;

	[Name("平台进入禁用", 0)]
	public BBParameter<string> spAnimTriggerInactiveFromMerge;

	[Name("裂隙低能量", 0)]
	public BBParameter<string> fissureAnimLowEnergy;

	[Name("裂隙高能量", 0)]
	public BBParameter<string> fissureAnimHighEnergy;

	[Name("裂隙汇聚能量", 0)]
	public BBParameter<string> fissureAnimConvergeEnergy;

	[Name("裂隙熄灭", 0)]
	public BBParameter<string> fissureAnimExtinct;

	private FlowOutput m_OnModuleStop;

	private FlowOutput m_OnModuleFinish;

	private FlowOutput m_OnTriggerActive;

	private FlowOutput m_OnTriggerInactive;

	private ShatteredPlatform m_ShatteredPlatform;

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		AddFlowInput("初始化", OnInitInput);
		AddFlowInput("开始", OnStartInput);
		AddFlowInput("重置玩法", OnResetInput);
		AddFlowInput("进入禁用", OnSetDisabledInput);
		AddFlowInput("退出禁用", OnExitDisabledInput);
		m_OnModuleStop = AddFlowOutput("中止玩法时");
		m_OnModuleFinish = AddFlowOutput("完成时");
		m_OnTriggerActive = AddFlowOutput("站立到裂隙上时");
		m_OnTriggerInactive = AddFlowOutput("离开裂隙时");
	}

	private void OnResetInput(Flow f)
	{
		m_ShatteredPlatform.OnReset();
	}

	private void OnSetDisabledInput(Flow f)
	{
		m_ShatteredPlatform.SetDisabled();
	}

	private void OnExitDisabledInput(Flow f)
	{
		m_ShatteredPlatform.ExitDisabled();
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
			m_ShatteredPlatform = component.AddPlayableModule<ShatteredPlatform>();
		}
	}

	protected override void OnStop()
	{
		base.OnStop();
		m_ShatteredPlatform = null;
	}

	private void OnInitInput(Flow flow)
	{
		ShatteredPlatform shatteredPlatform = m_ShatteredPlatform;
		if (shatteredPlatform != null && shatteredPlatform.CurState == ESpState.None)
		{
			List<int> targetSequence = GetTargetSequence(out var maxTargetCount);
			ShatteredPlatformCfgData initData = new ShatteredPlatformCfgData
			{
				fissureTag = (fissureTag?.value ?? string.Empty),
				spTag = (spTag?.value ?? string.Empty),
				interactId = (interactionId?.value ?? 0),
				midiHeroId = (midiHeroId?.value ?? 0),
				aimSkill = (aimSkill?.value ?? 0),
				shootSkill = (shootSkill?.value ?? 0),
				shootCameraOffset = (shootCameraOffset?.value ?? Vector3.zero),
				maxTargetCount = maxTargetCount,
				targetSequence = targetSequence,
				spAnimRise = (spAnimRise?.value ?? string.Empty),
				spAnimIdle = (spAnimIdle?.value ?? string.Empty),
				spAnimMerge = (spAnimMerge?.value ?? string.Empty),
				spAnimShatter = (spAnimShatter?.value ?? string.Empty),
				spAnimTriggerInactiveFromShatter = (spAnimTriggerInactiveFromShatter?.value ?? string.Empty),
				spAnimTriggerInactiveFromMerge = (spAnimTriggerInactiveFromMerge?.value ?? string.Empty),
				fissureAnimLowEnergy = (fissureAnimLowEnergy?.value ?? string.Empty),
				fissureAnimHighEnergy = (fissureAnimHighEnergy?.value ?? string.Empty),
				fissureAnimConvergeEnergy = (fissureAnimConvergeEnergy?.value ?? string.Empty),
				fissureAnimExtinct = (fissureAnimExtinct?.value ?? string.Empty),
				onStop = OnModuleStop,
				onFinish = OnModuleFinish,
				onTriggerStateChange = OnTriggerStateChange
			};
			m_ShatteredPlatform.Init(initData);
		}
	}

	private List<int> GetTargetSequence(out int maxTargetCount)
	{
		maxTargetCount = 0;
		List<int> resultList = new List<int>();
		if (targetListParam?.value == null || maxCountParam?.value == null)
		{
			MJLog.LogError("【碎石平台】 自定义的拼接顺序字符串未配置 请检查", ELogModule.Playable);
		}
		else
		{
			targetListParam.value.ToListIntCustom(ref resultList, ':');
			maxTargetCount = maxCountParam.value.ToInt();
			if (resultList.Count < 1)
			{
				MJLog.LogError("【碎石平台】碎石平台 自定义的拼接顺序字符串配置格式错误 请使用符号“:”分割子对象id", ELogModule.Playable);
			}
			if (resultList.Count > maxTargetCount)
			{
				MJLog.LogError("【碎石平台】碎石平台 自定义的拼接顺序字符串配置错误 列表元素数量大于最大拼接数量 请检查", ELogModule.Playable);
			}
		}
		return resultList;
	}

	private void OnStartInput(Flow flow)
	{
		ShatteredPlatform shatteredPlatform = m_ShatteredPlatform;
		if (shatteredPlatform != null && shatteredPlatform.CurState == ESpState.Idle)
		{
			m_ShatteredPlatform.Start();
		}
	}

	private void OnModuleStop()
	{
		m_OnModuleStop.Call(default);
	}

	private void OnModuleFinish()
	{
		m_OnModuleFinish.Call(default);
	}

	private void OnTriggerStateChange(bool active)
	{
		if (active)
		{
			m_OnTriggerActive.Call(default);
		}
		else
		{
			m_OnTriggerInactive.Call(default);
		}
	}
}
