using System;
using Azur.Gameplay.Log;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Obsolete]
[Name("通用玩法 子模块结束【已弃用】", 0)]
[Category("世界/玩法")]
[Description("通用玩法的起点，从这里开始往后执行【已弃用】")]
public class PlayableObjectComplete : WorldEventNode
{
	private FlowOutput m_Out;

	private int m_Index;

	private int m_DataInt;

	private string m_DataStr = "";

	private float m_DataFloat;

	protected override void RegisterPorts()
	{
		m_Out = AddFlowOutput("Out");
		AddValueOutput("Index", () => m_Index);
		AddValueOutput("DataInt", () => m_DataInt);
		AddValueOutput("DataFloat", () => m_DataFloat);
		AddValueOutput("DataStr", () => m_DataStr);
	}

	protected override void OnStart()
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit != null && playableUnit.node != null)
		{
			playableUnit.node.RemoveOnObjectComplete(OnObjectComplete);
			playableUnit.node.AddOnObjectComplete(OnObjectComplete);
		}
	}

	protected override void OnStop()
	{
		PlayableUnit playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		if (playableUnit != null && playableUnit.node != null)
		{
			playableUnit.node.RemoveOnObjectComplete(OnObjectComplete);
		}
	}

	private void OnObjectComplete(int index, PlayableObjectData objData)
	{
		if (PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _) == null)
		{
			MJLog.LogError("playableUnit is null");
			return;
		}
		m_Index = index;
		if (objData != null)
		{
			m_DataInt = objData.dataInt;
			m_DataStr = objData.dataStr;
			m_DataFloat = objData.dataFloat;
		}
		else
		{
			m_DataInt = 0;
			m_DataStr = "";
			m_DataFloat = 0f;
		}
		m_Out.Call(Flow.New);
	}
}
