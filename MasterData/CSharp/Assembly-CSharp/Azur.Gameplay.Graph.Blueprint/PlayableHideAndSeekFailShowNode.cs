using System.Collections.Generic;
using AK.Wwise;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("FBFF88")]
[Name("玩法躲猫猫失败表现", 0)]
[Category("世界/玩法")]
[Description("躲猫猫失败表现逻辑运行脚本")]
public class PlayableHideAndSeekFailShowNode : WorldUpdatableFlowNode
{
	private enum ShowStatus
	{
		None,
		SelectBox,
		HideBox,
		Melt
	}

	private ValueInput<int> m_BoxId;

	private ValueInput<int> m_SelectBoxId;

	private ValueInput<string> m_BoxTag;

	private ValueInput<string> m_TargetTag;

	private ValueInput<float> m_SelectTime;

	private ValueInput<float> m_HideTime;

	private ValueInput<float> m_MeltTime;

	private float m_ShowTimeCount;

	private FlowOutput m_Success;

	private Flow m_Flow;

	private ShowStatus m_ShowStatus;

	protected override void RegisterPorts()
	{
		m_Success = AddFlowOutput("Out");
		m_BoxId = AddValueInput<int>("躲藏的箱子id");
		m_SelectBoxId = AddValueInput<int>("选择箱子id");
		m_BoxTag = AddValueInput<string>("躲藏的箱子tag");
		m_TargetTag = AddValueInput<string>("目标的tag");
		m_SelectTime = AddValueInput<float>("选择箱子表现时间");
		m_HideTime = AddValueInput<float>("躲藏箱子表现时间");
		m_MeltTime = AddValueInput<float>("箱子融化时间");
		AddFlowInput("In", OnFlowInput);
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (m_ShowStatus == ShowStatus.SelectBox && m_ShowTimeCount >= m_SelectTime.value)
		{
			m_ShowTimeCount = 0f;
			ShowHideBox();
			m_ShowStatus = ShowStatus.HideBox;
		}
		if (m_ShowStatus == ShowStatus.HideBox && m_ShowTimeCount >= m_HideTime.value)
		{
			m_ShowTimeCount = 0f;
			StopUpdateRunning();
			m_Success.Call(m_Flow);
			m_ShowStatus = ShowStatus.Melt;
		}
		if (m_ShowStatus == ShowStatus.Melt)
		{
			_ = m_ShowTimeCount;
			_ = m_MeltTime.value;
		}
		m_ShowTimeCount += deltaTime;
	}

	private void OnFlowInput(Flow flow)
	{
		m_ShowTimeCount = 0f;
		m_Flow = flow;
		ShowSelectBox();
		m_ShowStatus = ShowStatus.SelectBox;
		StartUpdateRunning();
	}

	private void ShowSelectBox()
	{
		PlayableObject playable = GetPlayable(m_SelectBoxId.value);
		ShowEffect(playable.entity);
	}

	private void ShowHideBox()
	{
		List<PlayableObject> playable = GetPlayable(m_TargetTag.value);
		if (playable == null || playable.Count == 0)
		{
			StopUpdateRunning();
			m_Success.Call(m_Flow);
			return;
		}
		PlayableObject playableObject = playable.get_Item(0);
		PlayableObject playable2 = GetPlayable(m_BoxId.value);
		ShowEffect(playable2.entity);
		AzurWorld.visbleMgr.SetEntityVisible(show: true, playableObject.entityId, EEntityHideSource.PlayablePreloadHide);
		playableObject.entity.SetPosition(playable2.entity.data.GetPosition());
	}

	private void ShowBox()
	{
		List<PlayableObject> playable = GetPlayable(m_BoxTag.value);
		for (int i = 0; i < playable.Count; i++)
		{
			if (playable.get_Item(i).id != m_BoxId.value && playable.get_Item(i).id != m_SelectBoxId.value)
			{
				ShowMelt(playable.get_Item(i).entity);
			}
		}
	}

	private void ShowMelt(WorldEntity worldEntity)
	{
		using GraduallyFadeArgs graduallyFadeArgs = ClassManager.Get<GraduallyFadeArgs>();
		graduallyFadeArgs.visible = false;
		graduallyFadeArgs.duration = m_MeltTime.value;
		worldEntity.Transmit(ETransmitType.GraduallyFade, graduallyFadeArgs);
	}

	private void ShowEffect(WorldEntity worldEntity)
	{
		Transform transform = worldEntity.model.GetTransform("open");
		Transform transform2 = worldEntity.model.GetTransform("fbx_common_active_wumi_01");
		AudioManager.Play("Play_SFX_World_GPO_Puzzle_SCQZ_Explo", worldEntity.transform.gameObject);
		transform?.gameObject.SetActive(value: true);
		transform2?.gameObject.SetActive(value: false);
	}

	private List<PlayableObject> GetPlayable(string tag)
	{
		PlayableObject playableObject;
		return PlayableGraphHelper.GetPlayableUnit(graphTarget, out playableObject)?.FindPlayableObjects(tag);
	}

	private PlayableObject GetPlayable(int index)
	{
		PlayableObject playableObject;
		return PlayableGraphHelper.GetPlayableUnit(graphTarget, out playableObject)?.FindPlayableObject(index);
	}

	protected override void OnStop()
	{
		StopUpdateRunning();
	}
}
