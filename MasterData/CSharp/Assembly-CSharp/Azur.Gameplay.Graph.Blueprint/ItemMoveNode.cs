using System;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("【物体寻路】 开始", 0)]
[Category("世界/通用/entity")]
[Description("【物体寻路】 开始")]
public class ItemMoveNode : WorldFlowNode
{
	[HideInInspector]
	public struct NavigatorInputData
	{
		public ItemMoveConst.EMoveNavigatorType type;

		public NavigateInitData data;
	}

	[HideInInspector]
	public struct MoveEngineInputData
	{
		public ItemMoveConst.EItemMoveEngineType type;

		public MoveEngineInitData data;
	}

	[Name("物体", 0)]
	private ValueInput<EntityHandle> m_Entity;

	[Name("导航器", 0)]
	private ValueInput<NavigatorInputData> m_Navigator;

	[Name("移动引擎", 0)]
	private ValueInput<MoveEngineInputData> m_Engine;

	[Name("叠加运动", 0)]
	public BBParameter<bool> m_IsExtra = false;

	private FlowOutput m_OutSuccess;

	private FlowOutput m_OutFail;

	private Flow m_Flow;

	private int moveId = -1;

	protected override void RegisterPorts()
	{
		m_Entity = AddValueInput<EntityHandle>("物体");
		m_Navigator = AddValueInput<NavigatorInputData>("导航器");
		m_Engine = AddValueInput<MoveEngineInputData>("移动引擎");
		AddValueOutput("MoveId", () => moveId);
		AddFlowInput("移动开始", OnInput);
		m_OutSuccess = AddFlowOutput("移动完成");
		m_OutFail = AddFlowOutput("移动被打断");
	}

	private void OnInput(Flow f)
	{
		EntityHandle value = m_Entity.value;
		if (value == null)
		{
			value = entity;
		}
		m_Flow = f;
		if (value != null)
		{
			value.entity.GetAddSystem<WorldItemMoveSystem>();
			CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
			commonArgs.SetValue(ItemMoveConst.IS_MAIN, !m_IsExtra.value);
			commonArgs.SetValue(ItemMoveConst.NAVIGATOR_TYPE, m_Navigator.value.type);
			commonArgs.SetValue(ItemMoveConst.NAVIGATOR_DATA, m_Navigator.value.data);
			commonArgs.SetValue(ItemMoveConst.ENGINE_TYPE, m_Engine.value.type);
			commonArgs.SetValue(ItemMoveConst.ENGINE_DATA, m_Engine.value.data);
			commonArgs.SetValue<Action<bool>>(ItemMoveConst.MOVE_DONE_CB, OnMoveDone);
			value.entity.Transmit(ETransmitType.WorldItemStartMove, commonArgs);
			moveId = commonArgs.GetValue<int>(ItemMoveConst.MOVE_ID);
			commonArgs.Free();
		}
	}

	private void OnMoveDone(bool complete)
	{
		if (complete)
		{
			m_OutSuccess.Call(m_Flow);
		}
		else
		{
			m_OutFail.Call(m_Flow);
		}
	}
}
