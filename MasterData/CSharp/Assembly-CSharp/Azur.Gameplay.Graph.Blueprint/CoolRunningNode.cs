using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.WorldPlayable;
using Azur.Gameplay.WorldPlayable.CoolRunning;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
[Name("骑乘酷跑玩法 主模块", 0)]
[Category("世界/玩法")]
[Description("骑乘酷跑玩法主要模块 用以初始化和提供玩法中事件回调")]
public class CoolRunningNode : BasePlayableFlowNode
{
	[Name("轨道配置路径", 0)]
	public BBParameter<int> railConfigID;

	[Name("专用坐骑配置id", 0)]
	public BBParameter<int> fakeMountId;

	[Name("怪物玩法子对象tag", 0)]
	public BBParameter<string> monsterTag;

	[Name("起点玩法子对象tag", 0)]
	public BBParameter<string> startPointTag;

	[Name("放弃传送点子对象tag", 0)]
	public BBParameter<string> abandonPointTag;

	[Name("可破坏物子对象tag", 0)]
	public BBParameter<string> breakableItemTag;

	[Name("荆棘子对象tag", 0)]
	public BBParameter<string> thornsItemTag;

	[Name("加速种子子对象tag", 0)]
	public BBParameter<string> accelerateSeedItemTag;

	[Name("巨石子对象tag", 0)]
	public BBParameter<string> rockItemTag;

	[Name("树桩撞击特效id", 0)]
	public BBParameter<List<int>> stumpElementID;

	[Name("荆棘撞击特效id", 0)]
	public BBParameter<List<int>> thornsElementID;

	[Name("巨石撞击特效id", 0)]
	public BBParameter<List<int>> rockElementID;

	[Name("加速种子撞击特效id", 0)]
	public BBParameter<List<int>> accelerateSeedElementID;

	[Name("行为树单位tag", 0)]
	public BBParameter<string> btUnitTag;

	[Name("行为树单位撞击特效id", 0)]
	public BBParameter<List<int>> btUnitElementID;

	[Name("撞击行为树单位特效id", 0)]
	public BBParameter<List<int>> attackBtUnitElementID;

	[Name("奇波受伤时玩家扣血", 0)]
	public BBParameter<float> btUnitDamageHeroHp = 10f;

	[Name("玩家血量", 0)]
	public BBParameter<float> heroHp;

	[Name("伤害CD元素id", 0)]
	public BBParameter<List<int>> damageCDElementID;

	[Name("伤害CD(秒)", 0)]
	public BBParameter<float> damageCD;

	[Name("播放音频事件名", 0)]
	public BBParameter<string> playAudioEvent;

	[Name("停止音频事件名", 0)]
	public BBParameter<string> stopAudioEvent;

	[Name("屏蔽区域中心点(玩法相对坐标)", 0)]
	public BBParameter<Vector3> excludeCenterLocalPosition;

	[Name("屏蔽区域半径", 0)]
	public BBParameter<float> excludeRadius;

	[Name("屏蔽区域高度", 0)]
	public BBParameter<float> excludeHeight;

	private FlowOutput m_OnModuleRestart;

	private FlowOutput m_OnModuleStart;

	private FlowOutput m_OnModuleSuccess;

	private CoolRunning m_CoolRunning;

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		AddFlowInput("初始化", OnInitInput);
		AddFlowInput("重新挑战", OnRestartInput);
		AddFlowInput("玩法完成时", OnEnterSuccess);
		m_OnModuleRestart = AddFlowOutput("玩法重启时");
		m_OnModuleStart = AddFlowOutput("开始进入游玩状态时");
		m_OnModuleSuccess = AddFlowOutput("成功时");
	}

	protected override void OnStart()
	{
		base.OnStart();
		if (Playable == null)
		{
			MJLog.LogError("CoolRunningNode onStart找不到所属的玩法unit,这个节点只能被使用在玩法蓝图内!graph:{0},graphTarget:{1}", graph?.name, graph?.graphTarget, ELogModule.Playable);
			return;
		}
		PlayableModuleComponent component = Playable.GetComponent<PlayableModuleComponent>();
		if (component == null)
		{
			MJLog.LogError("CoolRunningNode onStart获取不到PlayableModuleComponent,添加玩法module失败!graph:{0},graphTarget:{1}", graph?.name, graph?.graphTarget, ELogModule.Playable);
		}
		else
		{
			m_CoolRunning = component.AddPlayableModule<CoolRunning>();
		}
	}

	protected override void OnStop()
	{
		base.OnStop();
		m_CoolRunning = null;
	}

	protected void OnEnterSuccess(Flow flow)
	{
		m_CoolRunning.OnEnterSuccessTrigger();
	}

	private void OnInitInput(Flow flow)
	{
		if (m_CoolRunning != null && m_CoolRunning.curState == CoolRunning.EState.None)
		{
			CoolRunningInitData initData = new CoolRunningInitData
			{
				railConfigID = railConfigID.value,
				fakeMountId = (fakeMountId?.value ?? 0),
				startPointTag = startPointTag?.value,
				abandonPointTag = abandonPointTag?.value,
				breakableItemTag = breakableItemTag?.value,
				thornsItemTag = thornsItemTag?.value,
				rockItemTag = rockItemTag?.value,
				accelerateSeedTag = accelerateSeedItemTag?.value,
				OnRestart = OnModuleRestart,
				OnStartPlay = OnModuleStartPlay,
				OnSuccess = OnModuleSuccess,
				stumpElementID = stumpElementID?.value,
				thornsElementID = thornsElementID?.value,
				accelerateSeedElementID = accelerateSeedElementID?.value,
				rockElementID = rockElementID?.value,
				btUnitTag = btUnitTag?.value,
				btUnitElementID = btUnitElementID?.value,
				btUnitDamageHeroHp = (btUnitDamageHeroHp?.value ?? 10f),
				heroHp = (heroHp?.value ?? 0f),
				damageCDElementID = damageCDElementID?.value,
				damageCD = (damageCD?.value ?? 0f),
				attackBtUnitElementID = attackBtUnitElementID?.value,
				playAudioEvent = playAudioEvent?.value,
				stopAudioEvent = stopAudioEvent?.value,
				excludeCenterLocalPosition = (excludeCenterLocalPosition?.value ?? Vector3.zero),
				excludeRadius = (excludeRadius?.value ?? 0f),
				excludeHeight = (excludeHeight?.value ?? 0f)
			};
			m_CoolRunning.Initialize(initData);
		}
	}

	private void OnRestartInput(Flow flow)
	{
		if (m_CoolRunning != null && m_CoolRunning.curState != CoolRunning.EState.None)
		{
			m_CoolRunning.AbandonFromResetButton();
		}
	}

	private void OnModuleRestart()
	{
		m_OnModuleRestart.Call(default);
	}

	private void OnModuleStartPlay()
	{
		m_OnModuleStart.Call(default);
	}

	private void OnModuleSuccess()
	{
		m_OnModuleSuccess.Call(default);
	}
}
