using System;
using System.Collections.Generic;
using Azur.Gameplay.World.ScreenUI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Obsolete("使用 玩法控制追踪icon")]
[Name("【废弃】【通用玩法】 显示玩法对象追踪Icon", 0)]
[Category("世界/玩法")]
[Description("显示Entity追踪Icon 【废弃(使用 玩法控制追踪icon)】")]
public class PlayableShowEntityTips : WorldFlowNode
{
	[Name("显示", 0)]
	public bool m_Show = true;

	[Name("Tag", 0)]
	public BBParameter<string> m_Tag = string.Empty;

	[Name("显示时长", 0)]
	private ValueInput<float> m_Duration;

	[Name("标识id", 0)]
	private ValueInput<int> m_TipId;

	private FlowOutput m_Out;

	protected override void RegisterPorts()
	{
		AddFlowInput("In", OnInput);
		m_Out = AddFlowOutput("Out");
		m_Duration = AddValueInput<float>("显示时长");
		m_TipId = AddValueInput<int>("标识id");
	}

	private void OnInput(Flow f)
	{
		float value = m_Duration.value;
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit != null && playableUnit.node != null)
		{
			List<PlayableObject> list = null;
			list = ((!string.IsNullOrEmpty(m_Tag.value)) ? playableUnit.FindPlayableObjects(m_Tag.value) : playableUnit.FindAllPlayableObject());
			int cfgId = -1;
			ValueInput<int> tipId = m_TipId;
			if (tipId != null && tipId.value > 0)
			{
				cfgId = m_TipId.value;
			}
			foreach (PlayableObject item in list)
			{
				if (item.entity != null)
				{
					if (m_Show)
					{
						AzurWorld.ScreenUIMgr.CreateScreenUI(item.entityHandle, ScreenUIDefine.EHideType.Time, value, cfgId);
					}
					else
					{
						AzurWorld.ScreenUIMgr.ForceHideScreenUIByEntityId(item.entityHandle.entity.data.entityId);
					}
				}
			}
		}
		m_Out.Call(f);
	}
}
