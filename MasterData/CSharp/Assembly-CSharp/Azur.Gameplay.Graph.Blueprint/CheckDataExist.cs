using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("00FFFF")]
[Name("【通用】检查数据是否已存在", 0)]
[Category("世界/通用/工具")]
[Description("【通用】检查数据是否已存在")]
public class CheckDataExist<T> : WorldFlowNode where T : struct
{
	private HashSet<T> m_DataSet = new HashSet<T>();

	private ValueInput<T> m_DataInput;

	private ValueInput<bool> m_AutoAdded;

	private FlowOutput m_TrueOut;

	private FlowOutput m_FalseOut;

	protected override void RegisterPorts()
	{
		AddFlowInput("Check", OnCheck);
		AddFlowInput("Clear", Clear);
		m_DataInput = AddValueInput<T>("Data");
		m_AutoAdded = AddValueInput<bool>("自动添加进集合");
		m_TrueOut = AddFlowOutput("True");
		m_FalseOut = AddFlowOutput("False");
	}

	private void OnCheck(Flow f)
	{
		T value = m_DataInput.GetValue();
		if (m_DataSet.Contains(value))
		{
			m_TrueOut.Call(f);
			return;
		}
		if (m_AutoAdded.value)
		{
			m_DataSet.Add(value);
		}
		m_FalseOut.Call(f);
	}

	private void Clear(Flow f)
	{
		m_DataSet.Clear();
	}

	protected override void OnNodeReset()
	{
		m_DataSet.Clear();
		base.OnNodeReset();
	}
}
