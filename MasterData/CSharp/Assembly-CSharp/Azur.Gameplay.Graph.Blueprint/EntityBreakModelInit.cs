using System.Collections.Generic;
using Azur.Gameplay.Log;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("可破坏物体模型初始化", 0)]
[Category("世界/世界物体")]
[Description("可破坏物到达一定阶段时，模型要进行一次切换，Prefab的Step节点要进行显影切换")]
public class EntityBreakModelInit : WorldFlowNode
{
	private FlowInput _in;

	private FlowOutput _out;

	private ValueInput<int> m_breakStep;

	[Name("默认当前血量", 0)]
	public int m_nowHp;

	[Name("默认最大血量", 0)]
	public int m_maxHp;

	[Name("总破坏阶段", 0)]
	public BBParameter<int> m_allStep;

	[Name("物件血量列表", 0)]
	public BBParameter<string> m_hpList;

	[Name("初始化HUD", 0)]
	public bool m_hudShow;

	protected override void RegisterPorts()
	{
		_in = AddFlowInput("In", OnInput);
		_out = AddFlowOutput("Out");
		m_breakStep = AddValueInput<int>("当前阶段");
		AddValueOutput("当前血量", () => m_nowHp);
		AddValueOutput("最大血量", () => m_maxHp);
	}

	private void OnInput(Flow f)
	{
		if (m_allStep.value <= 0)
		{
			_out.Call(f);
			return;
		}
		List<int> spiteDictionaryData = GraphHelper.GetSpiteDictionaryData(m_hpList.value);
		int value = m_breakStep.value;
		for (int i = 0; i < m_allStep.value; i++)
		{
			Transform transform = entity.GetEntity<AliveEntity>().model.Get($"step{i}");
			if (transform != null && transform?.gameObject.activeSelf != (i == value))
			{
				transform?.gameObject?.SetActive(i == value);
			}
		}
		if (spiteDictionaryData != null)
		{
			if (spiteDictionaryData.IndexOutOfList(value))
			{
				int graphWorldObjectId = GraphHelper.GetGraphWorldObjectId(entity, graphTarget);
				MJLog.LogError("[Entity Error] Entity Name: {0} : WorldMap Id {1}", entity.entity.transform.name, graphWorldObjectId);
				m_nowHp = spiteDictionaryData.SafeGetData(0);
				m_maxHp = spiteDictionaryData.SafeGetData(0);
			}
			else
			{
				m_nowHp = spiteDictionaryData.SafeGetData(value);
				m_maxHp = spiteDictionaryData.SafeGetData(0);
			}
		}
		if (m_hudShow)
		{
			SendItemBreakAttackEvent();
		}
		_out.Call(f);
	}

	private void SendItemBreakAttackEvent()
	{
		WorldItemBreakAttackArgs worldItemBreakAttackArgs = ClassManager.Get<WorldItemBreakAttackArgs>();
		worldItemBreakAttackArgs.isShow = true;
		worldItemBreakAttackArgs.maxHp = m_maxHp;
		worldItemBreakAttackArgs.nowHp = m_nowHp;
		worldItemBreakAttackArgs.reduceHp = 0;
		worldItemBreakAttackArgs.step = m_breakStep.value;
		entity.entity.Transmit(ETransmitType.WorldItemBreakAttackEvent, worldItemBreakAttackArgs);
		worldItemBreakAttackArgs.Free();
	}
}
