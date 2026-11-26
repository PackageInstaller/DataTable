using System;
using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.WorldPlayable.RotateLight;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint.RotateLight;

[Color("007979")]
[Name("旋转光线机关 主模块", 0)]
[Category("世界/玩法")]
[Description("旋转光线机关 主模块：参数初始化 + 事件转发")]
[HasRefreshButton]
public class RotateLightMainNode : BasePlayableFlowNode
{
	private RotateLightModule m_Module;

	[Name("底座数量", 0)]
	[SerializeField]
	[ExposeField]
	[GatherPortsCallback]
	public int baseCount = 1;

	[Name("底座参数列表", 0)]
	[GatherPortsCallback]
	public List<ValueInput<RotateLightBaseNodeArg>> m_BaseList;

	[Name("正确水晶列表", 0)]
	public List<BBParameter<List<int>>> correctIds;

	[Name("禁用交互的物件id", 0)]
	public BBParameter<List<int>> disableInteractObjIds;

	private ValueInput<InteractData> m_HoldBallInteract;

	private ValueInput<InteractData> m_ActiveBaseInteract;

	private ValueInput<InteractData> m_DisableBaseInteract;

	private ValueInput<InteractData> m_RotateLeftInteract;

	private ValueInput<InteractData> m_RotateRightInteract;

	private FlowOutput m_Out;

	private FlowOutput m_OnHoldBall;

	private FlowOutput m_OnActiveBase;

	private FlowOutput m_OnInactiveBase;

	private FlowOutput m_OnRotateStart;

	private FlowOutput m_OnRotateComplete;

	private FlowOutput m_NewResultOut;

	private int m_OperaEntityId;

	private int m_BallId;

	private int m_OperaBaseId;

	private int m_OperaPointId;

	private int m_CurrentResultIndex;

	protected override void OnStart()
	{
		base.OnStart();
		m_Module = GetOrAddModule<RotateLightModule>();
		m_Module.OnHoldBall += OnHoldBall;
		m_Module.OnActiveBase += OnActiveBase;
		m_Module.OnInactiveBase += OnInactiveBase;
		m_Module.OnRotateStart += OnRotateStart;
		m_Module.OnRotateFinished += OnRotateFinished;
	}

	protected override void RegisterPorts()
	{
		base.RegisterPorts();
		CheckBaseList();
		m_HoldBallInteract = AddValueInput<InteractData>("捡起球交互");
		m_ActiveBaseInteract = AddValueInput<InteractData>("激活底座交互");
		m_DisableBaseInteract = AddValueInput<InteractData>("禁用底座交互");
		m_RotateLeftInteract = AddValueInput<InteractData>("向左旋转交互");
		m_RotateRightInteract = AddValueInput<InteractData>("向右旋转交互");
		AddFlowInput("初始化", InitModule);
		AddValueOutput("操作EntityID", () => m_OperaEntityId);
		AddValueOutput("操作球ID", () => m_BallId);
		AddValueOutput("操作基座ID", () => m_OperaBaseId);
		AddValueOutput("操作水晶ID", () => m_OperaPointId);
		AddValueOutput("新的结果下标", () => m_CurrentResultIndex);
		m_Out = AddFlowOutput("Out");
		m_OnHoldBall = AddFlowOutput("捡起球时");
		m_OnActiveBase = AddFlowOutput("激活底座时");
		m_OnInactiveBase = AddFlowOutput("禁用底座时");
		m_OnRotateStart = AddFlowOutput("旋转开始时");
		m_OnRotateComplete = AddFlowOutput("旋转完成时");
		m_NewResultOut = AddFlowOutput("产生了新的结果");
	}

	private void InitModule(Flow f)
	{
		List<RotateLightBaseNodeArg> list = new List<RotateLightBaseNodeArg>(baseCount);
		for (int i = 0; i < baseCount; i++)
		{
			list.Add(m_BaseList.get_Item(i).value);
		}
		List<List<int>> list2 = new List<List<int>>(correctIds?.Count ?? 0);
		if (correctIds != null)
		{
			foreach (BBParameter<List<int>> correctId in correctIds)
			{
				list2.Add(correctId.value);
			}
		}
		if (m_Module == null)
		{
			MJLog.LogError("[RotateLight] 找不到 Module", ELogModule.Playable);
			return;
		}
		m_Module.InitArgs(list, list2);
		m_Module.InitInteractData(m_HoldBallInteract.value, m_ActiveBaseInteract.value, m_DisableBaseInteract.value, m_RotateLeftInteract.value, m_RotateRightInteract.value);
		m_Module.InitOtherParams(disableInteractObjIds.value);
		m_Out?.Call(f);
	}

	private void CheckBaseList()
	{
		if (m_BaseList == null)
		{
			m_BaseList = new List<ValueInput<RotateLightBaseNodeArg>>();
		}
		int num = Math.Clamp(baseCount, 1, 20);
		if (num != baseCount)
		{
			baseCount = num;
			MJLog.LogError("旋转光线机关：底座参数数量已超出范围，已自动调整为：{0}", num, ELogModule.Playable);
		}
		m_BaseList.Clear();
		for (int i = 0; i < baseCount; i++)
		{
			m_BaseList.Add(AddValueInput<RotateLightBaseNodeArg>($"底座参数{i + 1}"));
		}
		for (int num2 = m_BaseList.Count - 1; num2 >= baseCount; num2--)
		{
			m_BaseList.RemoveAt(num2);
		}
	}

	private void OnHoldBall(RotateLightOpResult result)
	{
		ApplyResult(result);
		m_OnHoldBall?.Call(default);
	}

	private void OnActiveBase(RotateLightOpResult result)
	{
		ApplyResult(result);
		m_OnActiveBase?.Call(default);
		if (result.hasNewResult)
		{
			m_NewResultOut?.Call(default);
		}
	}

	private void OnInactiveBase(RotateLightOpResult result)
	{
		ApplyResult(result);
		m_OnInactiveBase?.Call(default);
	}

	private void OnRotateStart(RotateLightOpResult result)
	{
		ApplyResult(result);
		m_OnRotateStart?.Call(default);
	}

	private void OnRotateFinished(RotateLightOpResult result)
	{
		ApplyResult(result);
		m_OnRotateComplete?.Call(default);
		if (result.hasNewResult)
		{
			m_NewResultOut?.Call(default);
		}
	}

	private void ApplyResult(RotateLightOpResult result)
	{
		m_OperaEntityId = result.entityId;
		m_BallId = result.ballId;
		m_OperaBaseId = result.baseId;
		m_OperaPointId = result.pointId;
		if (result.hasNewResult)
		{
			m_CurrentResultIndex = result.newResultIndex;
		}
	}

	protected override void OnPlayableStop(PlayableUnit playable)
	{
		base.OnPlayableStop(playable);
		if (m_Module != null)
		{
			m_Module.OnHoldBall -= OnHoldBall;
			m_Module.OnActiveBase -= OnActiveBase;
			m_Module.OnInactiveBase -= OnInactiveBase;
			m_Module.OnRotateStart -= OnRotateStart;
			m_Module.OnRotateFinished -= OnRotateFinished;
			m_Module.OnRotateFinished -= OnRotateFinished;
		}
	}
}
