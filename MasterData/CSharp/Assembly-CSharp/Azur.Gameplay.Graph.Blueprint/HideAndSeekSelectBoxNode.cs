using System.Collections.Generic;
using Azur.Gameplay.World.WorldInteract;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("FBFF88")]
[Name("躲猫猫选择箱子", 0)]
[Category("世界/玩法")]
[Description("为箱子添加交互功能，等待玩家选择")]
public class HideAndSeekSelectBoxNode : WorldUpdatableFlowNode
{
	private ValueInput<List<int>> m_BoxIdList;

	private ValueInput<float> m_BoxRange;

	private ValueInput<float> m_InteractiveAngle;

	private ValueInput<int> m_HidBoxId;

	private FlowOutput m_StartOutput;

	private FlowOutput m_SuccOutput;

	private FlowOutput m_FailOutput;

	private Flow m_flow;

	private List<int> m_InteractRidList = new List<int>();

	private List<int> m_BoxIdListInternal;

	private int m_SelectedBoxId;

	private bool m_IsSelected;

	protected override void RegisterPorts()
	{
		m_StartOutput = AddFlowOutput("开始");
		m_SuccOutput = AddFlowOutput("成功");
		m_FailOutput = AddFlowOutput("失败");
		m_BoxIdList = AddValueInput<List<int>>("箱子ID列表");
		m_BoxRange = AddValueInput<float>("箱子交互半径");
		m_InteractiveAngle = AddValueInput<float>("角色交互角度");
		m_HidBoxId = AddValueInput<int>("隐藏的箱子ID");
		AddValueOutput("交互ID列表", () => m_InteractRidList);
		AddValueOutput("选择的箱子ID", () => m_SelectedBoxId);
		AddFlowInput("In", OnFlowInput);
	}

	private void OnFlowInput(Flow flow)
	{
		m_flow = flow;
		m_InteractRidList.Clear();
		m_BoxIdListInternal = new List<int>(m_BoxIdList.value);
		m_IsSelected = false;
		m_SelectedBoxId = 0;
		if (m_BoxIdListInternal == null || m_BoxIdListInternal.Count == 0)
		{
			m_StartOutput.Call(flow);
			return;
		}
		AddBoxInteractive();
		m_StartOutput.Call(flow);
		StartUpdateRunning();
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (m_IsSelected)
		{
			RemoveAllInteractives();
			if (m_SelectedBoxId == m_HidBoxId.value)
			{
				StopUpdateRunning();
				m_SuccOutput.Call(m_flow);
			}
			else
			{
				StopUpdateRunning();
				m_FailOutput.Call(m_flow);
			}
			m_IsSelected = false;
		}
	}

	protected override void OnStop()
	{
		RemoveAllInteractives();
		StopUpdateRunning();
	}

	private void AddBoxInteractive()
	{
		for (int i = 0; i < m_BoxIdListInternal.Count; i++)
		{
			PlayableObject playableById = GetPlayableById(m_BoxIdListInternal.get_Item(i));
			if (playableById != null)
			{
				AddInteractive(playableById.entityHandle);
			}
		}
	}

	private PlayableObject GetPlayableById(int id)
	{
		PlayableObject playableObject;
		return PlayableGraphHelper.GetPlayableUnit(graphTarget, out playableObject)?.FindPlayableObject(id);
	}

	private void AddInteractive(EntityHandle handle)
	{
		WorldInteractCustomData worldInteractCustomData = ClassManager.Get<WorldInteractCustomData>();
		worldInteractCustomData.interactId = 4100;
		worldInteractCustomData.btnName = "藏在这里？";
		worldInteractCustomData.range = m_BoxRange.value;
		worldInteractCustomData.playerAngle = m_InteractiveAngle.value;
		worldInteractCustomData.actionCb = () =>
		{
			SelectBox(handle.entity);
		};
		WorldInteractObject worldInteractObject = AzurWorld.InteractMgr.AddInteractByConfigId(handle, worldInteractCustomData.interactId);
		if (worldInteractObject != null)
		{
			worldInteractObject.InitCustomData(worldInteractCustomData);
			m_InteractRidList.Add(worldInteractObject.GetSID());
		}
		else
		{
			ClassManager.Free(worldInteractCustomData);
		}
	}

	private void SelectBox(Entity entity)
	{
		if (entity is WorldEntity worldEntity)
		{
			PlayableUnitHelper.GetEntityPlayableObject(worldEntity, out var playableObject);
			m_SelectedBoxId = playableObject.id;
			m_IsSelected = true;
		}
	}

	private void RemoveAllInteractives()
	{
		if (m_BoxIdListInternal == null || m_InteractRidList == null)
		{
			return;
		}
		for (int i = 0; i < m_BoxIdListInternal.Count; i++)
		{
			if (i < m_InteractRidList.Count)
			{
				PlayableObject playableById = GetPlayableById(m_BoxIdListInternal.get_Item(i));
				if (playableById != null)
				{
					AzurWorld.InteractMgr.RemoveInteractBySId(playableById.entityHandle, m_InteractRidList.get_Item(i));
				}
			}
		}
	}
}
