using System.Collections.Generic;
using Azur.Gameplay.Core.Misc;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;

namespace Azur.Gameplay.Graph.Blueprint;

[Category("世界/通用/工具/Debug")]
[Name("LogFormat", 0)]
[Description("LogFormat")]
public class LogFormat : WorldFlowNode
{
	private enum ELogOwner
	{
		FeiFeiFei,
		NaiCha,
		BehaviourTree,
		Npc,
		Battle
	}

	[Name("object数量", 0)]
	[SerializeField]
	[ExposeField]
	[GatherPortsCallback]
	[MinValue(0)]
	public int objCount;

	private ValueInput<string> m_Flag;

	private ValueInput<string> m_Text;

	private List<ValueInput<object>> m_ObjList = new List<ValueInput<object>>();

	private FlowOutput m_Out;

	private static Dictionary<ELogOwner, bool> logOpen = new Dictionary<ELogOwner, bool>
	{
		{
			ELogOwner.FeiFeiFei,
			true
		},
		{
			ELogOwner.NaiCha,
			false
		},
		{
			ELogOwner.BehaviourTree,
			false
		}
	};

	protected override void RegisterPorts()
	{
		m_Flag = AddValueInput<string>("Flag");
		m_Text = AddValueInput<string>("文字");
		m_ObjList.Clear();
		for (int i = 0; i < objCount; i++)
		{
			m_ObjList.Add(AddValueInput<object>("object" + i));
		}
		AddFlowInput("In", OnInput);
		m_Out = AddFlowOutput("Out");
	}

	private void OnInput(Flow f)
	{
		object[] array = new object[m_ObjList.Count];
		string[] array2 = new string[m_ObjList.Count];
		for (int i = 0; i < m_ObjList.Count; i++)
		{
			array[i] = m_ObjList.get_Item(i).value;
			array2[i] = StringTool.Concat("{", i.ToString(), "}");
		}
		StringTool.Concat(string.IsNullOrEmpty(m_Flag.value) ? "" : StringTool.Concat("[", m_Flag.value, "] "), m_Text.value, " ", string.Join(", ", array2));
		m_Out.Call(f);
	}

	private static void Log(ELogOwner logowner, string message)
	{
	}

	private static void LogError(ELogOwner logowner, string message)
	{
	}
}
