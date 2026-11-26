using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.RenderPipeline;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("007979")]
[Name("播放or结束 Timeline滤镜效果", 0)]
[Category("世界/通用/表现")]
[Description("播放or结束 Timeline滤镜效果")]
public class PlaySingleTimelineEffect : WorldFlowNode
{
	private FlowOutput m_Out;

	[Name("玩法子对象", 0)]
	public bool m_IsPlayableChild;

	[Name("滤镜效果类型", 0)]
	public TimelinePhotoFilterController.PreFilter m_FilterType;

	[Name("滤镜效果强度", 0)]
	public float m_FilterIntensity;

	private ValueInput<PuzzleSpawnerObject> m_PuzzleSpawnerObject;

	protected override void RegisterPorts()
	{
		AddFlowInput("open", OnOpen);
		AddFlowInput("close", OnClose);
		m_Out = AddFlowOutput("Out");
		m_PuzzleSpawnerObject = AddValueInput<PuzzleSpawnerObject>("滤镜对象");
	}

	private void OnOpen(Flow f)
	{
		SetFilterEffect(isOpen: true);
		m_Out?.Call(f);
	}

	private void OnClose(Flow f)
	{
		SetFilterEffect(isOpen: false);
		m_Out?.Call(f);
	}

	private void SetFilterEffect(bool isOpen)
	{
		if (m_PuzzleSpawnerObject.value == null)
		{
			return;
		}
		Transform transform = m_PuzzleSpawnerObject.value.GetWorldInstance().transform;
		if (transform == null)
		{
			return;
		}
		TimelinePhotoFilterController componentInChildren = transform.GetComponentInChildren<TimelinePhotoFilterController>();
		if (!(componentInChildren == null))
		{
			componentInChildren.filterEnable = isOpen;
			if (isOpen)
			{
				componentInChildren.preFilter = m_FilterType;
				componentInChildren.preFilterIntensity = m_FilterIntensity;
			}
		}
	}
}
