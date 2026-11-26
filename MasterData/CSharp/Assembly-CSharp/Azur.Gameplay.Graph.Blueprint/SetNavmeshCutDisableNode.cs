using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Pathfinding;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("开关 目标Entity上的NavmeshCut组件", 0)]
[Category("世界/通用/大世界")]
[Description("【这是一个技术节点,如果不确认这个节点的实际功能,请先询问程序】\n关闭 -> NavmeshCut.enable = false; 开启 -> NavmeshCut.enable = true")]
public class SetNavmeshCutDisableNode : WorldFlowNode
{
	public ValueInput<EntityHandle> targetEntity;

	private FlowOutput m_Out;

	private bool m_HasSet;

	protected override void RegisterPorts()
	{
		AddFlowInput("关闭", OnDisableInput);
		AddFlowInput("开启", OnEnableInput);
		m_Out = AddFlowOutput("Out");
		AddValueOutput("当前状态", GetTargetEntityNavcutStatus);
		targetEntity = AddValueInput<EntityHandle>("目标Entity");
	}

	protected override void OnStart()
	{
		m_HasSet = false;
	}

	protected override void OnStop()
	{
		if (m_HasSet)
		{
			SetNavmeshCutActive(active: false);
		}
	}

	private void OnEnableInput(Flow f)
	{
		SetNavmeshCutActive(active: true);
		m_Out.Call(f);
	}

	private void OnDisableInput(Flow f)
	{
		SetNavmeshCutActive(active: false);
		m_Out.Call(f);
	}

	private void SetNavmeshCutActive(bool active)
	{
		GameObject gameObject = targetEntity?.value?.GetEntity<AliveEntity>()?.model?.gameObject;
		if (gameObject == null)
		{
			MJLog.LogError("蓝图:{0} 设置navmeshcut:{1}失败，未找到entity或gameobject为空", name, active);
			return;
		}
		NavmeshCut[] componentsInChildren = gameObject.GetComponentsInChildren<NavmeshCut>();
		if (componentsInChildren != null && componentsInChildren.Length != 0)
		{
			NavmeshCut[] array = componentsInChildren;
			for (int i = 0; i < array.Length; i++)
			{
				((Behaviour)(object)array[i]).enabled = active;
			}
			m_HasSet |= active;
		}
		else
		{
			MJLog.LogError("蓝图:{0} 目标go:{1} 设置navmeshcut:{2}失败 未找到NavmeshCut组件", name, gameObject.name, active);
		}
	}

	private bool GetTargetEntityNavcutStatus()
	{
		GameObject gameObject = targetEntity?.value?.GetEntity<AliveEntity>()?.model?.gameObject;
		if (gameObject == null)
		{
			MJLog.LogError("蓝图:{0} 未找到entity或gameobject为空", name);
			return false;
		}
		NavmeshCut componentInChildren = gameObject.GetComponentInChildren<NavmeshCut>();
		if ((Object)(object)componentInChildren == null)
		{
			MJLog.LogError("蓝图:{0} 目标go:{1} 未找到NavmeshCut组件", name, gameObject.name);
			return false;
		}
		return ((Behaviour)(object)componentInChildren).enabled;
	}
}
