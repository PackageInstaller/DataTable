using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.WorldPlayable;
using Azur.Gameplay.WorldPlayable.FlightChase;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Serializable]
[Name("飞行追逐玩法 主模块", 0)]
[Category("世界/玩法")]
[Description("飞行追逐(空战) 玩法主要模块 用以初始化和提供玩法中事件回调")]
public class FlightChaseNode : BasePlayableFlowNode
{
	[Name("轨道配置路径", 0)]
	public BBParameter<string> railConfigPath;

	[Name("指定英雄id", 0)]
	public BBParameter<int> specificHeroId;

	[Name("专用坐骑配置id", 0)]
	public BBParameter<int> fakeMountId;

	[Name("怪物玩法子对象tag", 0)]
	public BBParameter<string> monsterTag;

	[Name("加速圈玩法子对象tag", 0)]
	public BBParameter<string> boostCircleTag;

	[Name("boss总血量", 0)]
	public BBParameter<float> bossHp;

	[Name("玩家血量", 0)]
	public BBParameter<float> heroHp;

	[Name("Qte成功后对boss造成伤害", 0)]
	public BBParameter<float> qteSuccessDamage;

	[Name("屏蔽区域中心点(玩法相对坐标)", 0)]
	public BBParameter<Vector3> excludeCenterLocalPosition;

	[Name("屏蔽区域半径", 0)]
	public BBParameter<float> excludeRadius;

	[Name("屏蔽区域高度", 0)]
	public BBParameter<float> excludeHeight;

	[Name("成功后自动完成追逐的qte配置id", 0)]
	public BBParameter<int> autoFinishChaseQteId;

	[Name("调试模式", 0)]
	public BBParameter<bool> debugMode;

	[Name("玩法中特定隐藏的worldmap物件id", 0)]
	public BBParameter<List<int>> specificRemoveWorldmapIds;

	private FlowOutput m_OnModuleRestart;

	private FlowOutput m_OnModuleStart;

	private FlowOutput m_OnModuleSuccess;

	private FlowOutput m_OnModuleCancel;

	private FlightChase m_FlightChase;

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		AddFlowInput("初始化", OnInitInput);
		AddFlowInput("开始", OnStartInput);
		AddFlowInput("重新挑战", OnRestartInput);
		AddFlowInput("放弃挑战", OnStopInput);
		m_OnModuleRestart = AddFlowOutput("玩法重启时");
		m_OnModuleStart = AddFlowOutput("开始进入游玩状态时");
		m_OnModuleSuccess = AddFlowOutput("成功时");
		m_OnModuleCancel = AddFlowOutput("放弃挑战时");
	}

	protected override void OnStart()
	{
		base.OnStart();
		if (Playable == null)
		{
			MJLog.LogError("FlightChaseNode onStart找不到所属的玩法unit,这个节点只能被使用在玩法蓝图内!graph:{0},graphTarget:{1}", graph?.name, graph?.graphTarget, ELogModule.Playable);
			return;
		}
		PlayableModuleComponent component = Playable.GetComponent<PlayableModuleComponent>();
		if (component == null)
		{
			MJLog.LogError("FlightChaseNode onStart获取不到PlayableModuleComponent,添加玩法module失败!graph:{0},graphTarget:{1}", graph?.name, graph?.graphTarget, ELogModule.Playable);
		}
		else
		{
			m_FlightChase = component.AddPlayableModule<FlightChase>();
		}
	}

	protected override void OnStop()
	{
		base.OnStop();
		m_FlightChase = null;
	}

	private void OnInitInput(Flow flow)
	{
		if (m_FlightChase != null && m_FlightChase.curState == FlightChase.EState.None)
		{
			FightChaseInitData initData = new FightChaseInitData
			{
				railConfigPath = railConfigPath?.value,
				specificHeroId = (specificHeroId?.value ?? 0),
				fakeMountId = (fakeMountId?.value ?? 0),
				monsterTag = monsterTag?.value,
				boostCircleTag = boostCircleTag?.value,
				bossHp = (bossHp?.value ?? 0f),
				heroHp = (heroHp?.value ?? 0f),
				excludeCenterLocalPosition = (excludeCenterLocalPosition?.value ?? Vector3.zero),
				excludeRadius = (excludeRadius?.value ?? 0f),
				excludeHeight = (excludeHeight?.value ?? 0f),
				autoFinishChaseQteId = (autoFinishChaseQteId?.value ?? 0),
				qteSuccessDamage = (qteSuccessDamage?.value ?? 0f),
				debugMode = (debugMode?.value ?? false),
				specificRemoveWorldmapIds = specificRemoveWorldmapIds?.value,
				OnRestart = OnModuleRestart,
				OnStartPlay = OnModuleStartPlay,
				OnSuccess = OnModuleSuccess,
				OnCancel = OnModuleCancel
			};
			m_FlightChase.Initialize(in initData);
		}
	}

	private void OnStartInput(Flow flow)
	{
		if (m_FlightChase != null && m_FlightChase.curState != FlightChase.EState.None)
		{
			m_FlightChase.Start();
		}
	}

	private void OnRestartInput(Flow flow)
	{
		if (m_FlightChase != null && m_FlightChase.curState != FlightChase.EState.None)
		{
			m_FlightChase.ReStart();
		}
	}

	private void OnStopInput(Flow flow)
	{
		if (m_FlightChase != null && m_FlightChase.curState != FlightChase.EState.None)
		{
			m_FlightChase.Stop();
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

	private void OnModuleCancel()
	{
		m_OnModuleCancel.Call(default);
	}
}
