using System.Collections.Generic;
using AK.Wwise;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("FBFF88")]
[Name("玩法躲猫猫成功表现", 0)]
[Category("世界/玩法")]
[Description("躲猫猫成功表现逻辑运行脚本")]
public class PlayableHideAndSeekWinShowNode : WorldUpdatableFlowNode
{
	private ValueInput<int> m_BoxId;

	private ValueInput<string> m_TargetTag;

	private ValueInput<float> m_ShowTime;

	private ValueInput<float> m_WaitTime;

	private float m_ShowTimeCount;

	private FlowOutput m_Success;

	private Flow m_Flow;

	private FlowOutput m_StartShow;

	protected override void RegisterPorts()
	{
		m_Success = AddFlowOutput("Out");
		m_BoxId = AddValueInput<int>("躲藏的箱子id");
		m_TargetTag = AddValueInput<string>("目标的Tag");
		m_ShowTime = AddValueInput<float>("表演时间");
		m_StartShow = AddFlowOutput("炸开之后");
		AddFlowInput("In", OnFlowInput);
	}

	private void OnFlowInput(Flow flow)
	{
		m_Flow = flow;
		List<PlayableObject> playable = GetPlayable(m_TargetTag.value);
		if (playable == null || playable.Count == 0)
		{
			m_Success.Call(m_Flow);
			StopUpdateRunning();
			return;
		}
		PlayableObject playableObject = playable.get_Item(0);
		PlayableObject playable2 = GetPlayable(m_BoxId.value);
		ShowEffect(playable2.entity);
		AzurWorld.visbleMgr.SetEntityVisible(show: true, playableObject.entityId, EEntityHideSource.PlayablePreloadHide);
		playableObject.entity.SetPosition(playable2.entity.data.GetPosition());
		StartUpdateRunning();
		m_StartShow.Call(m_Flow);
	}

	private void ShowEffect(WorldEntity worldEntity)
	{
		Transform transform = worldEntity.model.GetTransform("open");
		Transform transform2 = worldEntity.model.GetTransform("fbx_common_active_wumi_01");
		AudioManager.Play("Play_SFX_World_GPO_Puzzle_SCQZ_Explo", worldEntity.transform.gameObject);
		transform.gameObject.SetActive(value: true);
		transform2.gameObject.SetActive(value: false);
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

	protected override void OnUpdate(float deltaTime)
	{
		if (m_ShowTimeCount >= m_ShowTime.value)
		{
			StopUpdateRunning();
			m_Success.Call(m_Flow);
		}
		m_ShowTimeCount += deltaTime;
	}

	protected override void OnStop()
	{
		StopUpdateRunning();
	}
}
