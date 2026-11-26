using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("FBFF88")]
[Name("躲猫猫结束表现", 0)]
[Category("世界/玩法")]
[Description("躲猫猫结束表现：根据成功或失败执行不同的表现")]
public class HideAndSeekEndShowNode : WorldFlowNode
{
	private ValueInput<int> m_HidBoxId;

	private ValueInput<int> m_SelectedBoxId;

	private ValueInput<string> m_TargetTag;

	private ValueInput<string> m_BoxTag;

	private FlowOutput m_EndOutput;

	private Flow m_flow;

	protected override void RegisterPorts()
	{
		m_EndOutput = AddFlowOutput("完成");
		m_HidBoxId = AddValueInput<int>("隐藏的箱子ID");
		m_SelectedBoxId = AddValueInput<int>("选择的箱子ID");
		m_TargetTag = AddValueInput<string>("目标Tag");
		m_BoxTag = AddValueInput<string>("箱子Tag");
		AddFlowInput("成功", OnSuccessInput);
		AddFlowInput("失败", OnFailInput);
	}

	private void OnSuccessInput(Flow flow)
	{
		m_flow = flow;
		ShowSuccessEffect();
		m_EndOutput.Call(flow);
	}

	private void OnFailInput(Flow flow)
	{
		m_flow = flow;
		ShowFailEffect();
		m_EndOutput.Call(flow);
	}

	private void ShowSuccessEffect()
	{
		List<PlayableObject> playable = GetPlayable(m_TargetTag.value);
		if (playable != null && playable.Count != 0)
		{
			PlayableObject playableObject = playable.get_Item(0);
			PlayableObject playableById = GetPlayableById(m_HidBoxId.value);
			if (playableById != null)
			{
				ShowBoxEffect(playableById.entity);
				AzurWorld.visbleMgr.SetEntityVisible(show: true, playableObject.entityId, EEntityHideSource.PlayablePreloadHide);
				playableObject.entity.SetPosition(playableById.entity.data.GetPosition());
			}
		}
	}

	private void ShowFailEffect()
	{
	}

	private void ShowBoxEffect(WorldEntity worldEntity)
	{
		Transform transform = worldEntity.model.GetTransform("open");
		Transform transform2 = worldEntity.model.GetTransform("fbx_common_active_wumi_01");
		if (transform != null)
		{
			transform.gameObject.SetActive(value: true);
		}
		if (transform2 != null)
		{
			transform2.gameObject.SetActive(value: false);
		}
	}

	private List<PlayableObject> GetPlayable(string tag)
	{
		PlayableObject playableObject;
		return PlayableGraphHelper.GetPlayableUnit(graphTarget, out playableObject)?.FindPlayableObjects(tag);
	}

	private PlayableObject GetPlayableById(int id)
	{
		PlayableObject playableObject;
		return PlayableGraphHelper.GetPlayableUnit(graphTarget, out playableObject)?.FindPlayableObject(id);
	}
}
