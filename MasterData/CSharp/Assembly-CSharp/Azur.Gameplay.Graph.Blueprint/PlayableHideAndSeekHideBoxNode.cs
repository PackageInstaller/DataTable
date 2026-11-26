using System.Collections.Generic;
using AK.Wwise;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("FBFF88")]
[Name("玩法躲猫猫隐藏箱子", 0)]
[Category("世界/玩法")]
[Description("躲猫猫箱子隐藏表现逻辑运行脚本")]
public class PlayableHideAndSeekHideBoxNode : WorldUpdatableFlowNode
{
	private ValueInput<string> m_BoxTag;

	private ValueInput<int> m_BoxId;

	private ValueInput<float> m_MeltTime;

	private FlowOutput m_End;

	private Flow m_Flow;

	private float m_ShowTimeCount;

	private List<PlayableObject> m_MeltList;

	private int m_MeltIndex;

	private bool m_WaitingMelt;

	private bool m_NeedPlayAudio;

	private const float MELT_INTERVAL = 0.1f;

	protected override void RegisterPorts()
	{
		m_BoxId = AddValueInput<int>("躲藏的箱子id");
		m_BoxTag = AddValueInput<string>("箱子tag");
		m_MeltTime = AddValueInput<float>("箱子融化时间");
		m_End = AddFlowOutput("Out");
		AddFlowInput("In", OnFlowInput);
	}

	protected override void OnUpdate(float deltaTime)
	{
	}

	private void OnFlowInput(Flow flow)
	{
		m_ShowTimeCount = 0f;
		m_Flow = flow;
		m_NeedPlayAudio = true;
		MeltBox();
	}

	private void MeltBox()
	{
		if (m_BoxTag == null || m_BoxId == null)
		{
			m_End.Call(m_Flow);
			return;
		}
		List<PlayableObject> playable = GetPlayable(m_BoxTag.value);
		m_MeltList = new List<PlayableObject>();
		for (int i = 0; i < playable.Count; i++)
		{
			if (playable.get_Item(i).id != m_BoxId.value)
			{
				m_MeltList.Add(playable.get_Item(i));
			}
		}
		if (m_MeltList.Count == 0)
		{
			m_End.Call(m_Flow);
			return;
		}
		foreach (PlayableObject melt in m_MeltList)
		{
			if (melt != null)
			{
				ShowMelt(melt.entity);
			}
		}
		m_End.Call(m_Flow);
	}

	private void MeltNext()
	{
		if (m_MeltIndex < m_MeltList.Count)
		{
			ShowMelt(m_MeltList.get_Item(m_MeltIndex).entity);
			m_MeltIndex++;
			if (m_MeltIndex >= m_MeltList.Count)
			{
				m_WaitingMelt = false;
				m_ShowTimeCount = 0f;
			}
		}
	}

	private void ShowMelt(WorldEntity worldEntity)
	{
		Transform transform = worldEntity.model.GetTransform("open");
		Transform transform2 = worldEntity.model.GetTransform("fbx_common_active_wumi_01");
		if (m_NeedPlayAudio)
		{
			AudioManager.Play("Play_SFX_World_GPO_Puzzle_SCQZ_Explo", worldEntity.transform.gameObject);
			m_NeedPlayAudio = false;
		}
		transform?.gameObject.SetActive(value: true);
		transform2?.gameObject.SetActive(value: false);
	}

	private List<PlayableObject> GetPlayable(string tag)
	{
		PlayableObject playableObject;
		return PlayableGraphHelper.GetPlayableUnit(graphTarget, out playableObject)?.FindPlayableObjects(tag);
	}
}
