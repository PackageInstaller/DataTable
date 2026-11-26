using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("03fcfc")]
[Name("符文石柱 初始化", 0)]
[Category("世界/玩法")]
[Description("符文石柱 初始化")]
public class PlayablePillarRuneInit : WorldEventNode
{
	[Name("玩法状态", 0)]
	public BBParameter<PillarRuneData> dataCenter;

	[Name("符文子对象", 0)]
	public BBParameter<List<int>> runeObjIds;

	[Name("符文解谜顺序配置", 0)]
	public BBParameter<string> runeOrderConfig;

	[Name("符文指引子对象", 0)]
	public BBParameter<List<int>> runeGuideObjIds;

	[Name("前置玩法子对象", 0)]
	public BBParameter<List<int>> prePuzzleIds;

	private ValueInput<int> m_InputIndex;

	private ValueInput<string> m_InputConfig;

	private FlowOutput m_Output;

	protected override void RegisterPorts()
	{
		AddFlowInput("初始化 配置", InitConfig);
		AddFlowInput("初始化 符文锁定配置", InitRuneLockConfig);
		AddFlowInput("初始化 解谜对应关系", InitPuzzleRelateConfig);
		AddFlowInput("初始化 玩法", InitPlayable);
		m_Output = AddFlowOutput("out");
		m_InputIndex = AddValueInput<int>("Input Index");
		m_InputConfig = AddValueInput<string>("Input Config");
	}

	private void InitConfig(Flow flow)
	{
		if (dataCenter?.value != null)
		{
			dataCenter.value.runeObjIds.Clear();
			dataCenter.value.runeGuideObjIds.Clear();
			dataCenter.value.prePuzzleObjIds.Clear();
			dataCenter.value.runeOrderConfig.Clear();
			dataCenter.value.runeObjIds.AddRange(runeObjIds.value);
			dataCenter.value.runeGuideObjIds.AddRange(runeGuideObjIds.value);
			dataCenter.value.prePuzzleObjIds.AddRange(prePuzzleIds.value);
			dataCenter.value.runeOrderConfig = DecryptOrder(m_InputConfig.value);
			m_Output.Call(flow);
		}
	}

	private void InitRuneLockConfig(Flow flow)
	{
		int value = m_InputIndex.value;
		if (m_InputConfig.value.Contains("Lock"))
		{
			dataCenter.value.runeLockConfig.Add(value, value: true);
		}
		m_Output.Call(flow);
	}

	private void InitPuzzleRelateConfig(Flow flow)
	{
		int value = m_InputIndex.value;
		string value2 = m_InputConfig.value;
		if (value2.Contains("LeadTo"))
		{
			string s = value2.get_Chars(value2.Length - 1).ToString();
			dataCenter.value.prePuzzleRelateConfig.Add(value, int.Parse(s));
		}
		m_Output.Call(flow);
	}

	private void InitPlayable(Flow flow)
	{
		dataCenter.value.playableUnit = PlayableGraphHelper.GetPlayableUnit(graphTarget, out var _);
		dataCenter.value.InitPlayable();
		m_Output.Call(flow);
	}

	private List<int> DecryptOrder(string orderRaw)
	{
		List<KeyValuePair<string, int>> listKT = new List<KeyValuePair<string, int>>();
		orderRaw.ToKeyValueList(ref listKT);
		List<int> list = new List<int>();
		foreach (KeyValuePair<string, int> item in listKT)
		{
			list.Add(item.Value);
		}
		return list;
	}
}
