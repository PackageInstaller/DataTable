using System;
using System.Collections.Generic;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Category("世界/通用/工具/Debug")]
[Name("字符串拼接(仅DEBUG)", 0)]
[Description("将多个字符串拼接成一个字符串，仅限DEBUG使用")]
[ContextDefinedInputs(new Type[] { typeof(string) })]
[ContextDefinedOutputs(new Type[] { typeof(string) })]
public class ContactString : WorldFlowNode
{
	[GatherPortsCallback]
	public int stringCount = 2;

	[Name("连接符", 0)]
	public string connector = "";

	protected override void RegisterPorts()
	{
		List<ValueInput<string>> m_inputs = new List<ValueInput<string>>();
		for (int i = 0; i < stringCount; i++)
		{
			m_inputs.Add(AddValueInput<string>(i.ToString()));
		}
		AddValueOutput(" ", () =>
		{
			string text = "";
			foreach (ValueInput<string> item in m_inputs)
			{
				if (item.isConnected)
				{
					text = text + item.value + connector;
				}
			}
			if (!string.IsNullOrEmpty(connector) && text.EndsWith(connector))
			{
				text = text.Substring(0, text.Length - connector.Length);
			}
			return text;
		});
	}
}
