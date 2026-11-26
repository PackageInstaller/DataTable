using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("设置关闭大世界AOI物件区域", 0)]
[Category("世界/通用/大世界")]
[Description("【这是一个技术节点,如果不确认这个节点的实际功能,请先询问程序】\n设置一个区域，内部的大世界aoi item不进行创建")]
public class SetDisableWorldAOIItemArea : BasePlayableFlowNode
{
	[Name("区域中心世界坐标", 0)]
	public BBParameter<Vector3> areaWorldPos;

	[Name("区域半径", 0)]
	public BBParameter<float> areaRadius;

	[Name("区域高度", 0)]
	public BBParameter<float> areaHeight;

	private bool m_HasSet;

	private int m_ExcludeRangeId;

	protected override void RegisterPorts()
	{
		AddFlowInput("设置", OnInputSetArea);
		AddFlowInput("移除", OnInputRemoveArea);
	}

	protected override void OnStart()
	{
		m_HasSet = false;
	}

	protected override void OnStop()
	{
		RemoveArea();
	}

	private void OnInputRemoveArea(Flow f)
	{
		RemoveArea();
	}

	private void OnInputSetArea(Flow f)
	{
		SetArea();
	}

	private void SetArea()
	{
		if (m_HasSet)
		{
			return;
		}
		if (AzurWorld.AOI != null)
		{
			if (m_ExcludeRangeId > 0)
			{
				AzurWorld.AOI.RemoveExcludeRange(m_ExcludeRangeId);
			}
			m_ExcludeRangeId = AzurWorld.AOI.AddExcludeRange(EAOIExcludeType.Playable, Playable.id, areaWorldPos.GetValue(), areaRadius.GetValue());
		}
		m_HasSet = true;
	}

	private void RemoveArea()
	{
		if (m_HasSet)
		{
			if (AzurWorld.AOI != null && m_ExcludeRangeId > 0)
			{
				AzurWorld.AOI.RemoveExcludeRange(m_ExcludeRangeId);
				m_ExcludeRangeId = 0;
			}
			m_HasSet = false;
		}
	}
}
