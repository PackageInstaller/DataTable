using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("FBFF88")]
[Name("躲猫猫箱子播放特效动画", 0)]
[Category("世界/玩法")]
[Description("躲猫猫箱子播放特效动画")]
public class HideAndSeekEnableEffectNode : WorldFlowNode
{
	private ValueInput<List<int>> m_BoxList;

	private ValueInput<string> m_EffectName;

	private ValueInput<string> m_Name;

	private ValueInput<int> m_BoxId;

	private FlowOutput m_Out;

	protected override void RegisterPorts()
	{
		m_Out = AddFlowOutput("Out");
		m_BoxList = AddValueInput<List<int>>("需要显影的id列表");
		m_BoxId = AddValueInput<int>("需要显影的id");
		m_EffectName = AddValueInput<string>("特效名称");
		m_Name = AddValueInput<string>("播放的动画");
		AddFlowInput("In", OnFlowInput);
	}

	private void OnFlowInput(Flow flow)
	{
		if (m_EffectName.value == null || string.IsNullOrEmpty(m_EffectName.value))
		{
			m_Out.Call(flow);
			return;
		}
		if (m_BoxList.value != null && m_BoxList.value.Count > 0)
		{
			foreach (int item in m_BoxList.value)
			{
				SetEnable(item);
			}
		}
		else
		{
			if (m_BoxId.value <= 0)
			{
				m_Out.Call(flow);
				return;
			}
			SetEnable(m_BoxId.value);
		}
		m_Out.Call(flow);
	}

	private bool SetEnable(int playableId)
	{
		PlayableObject playableById = GetPlayableById(playableId);
		if (playableById == null)
		{
			return false;
		}
		WorldEntity worldEntity = playableById.entity;
		if (worldEntity == null)
		{
			return false;
		}
		IEffect effect = worldEntity.model.Get<IEffect>(m_EffectName.value);
		if (effect == null)
		{
			return false;
		}
		effect.PlayAnimToName(m_Name.value);
		return true;
	}

	private PlayableObject GetPlayableById(int id)
	{
		PlayableObject playableObject;
		return PlayableGraphHelper.GetPlayableUnit(graphTarget, out playableObject)?.FindPlayableObject(id);
	}
}
