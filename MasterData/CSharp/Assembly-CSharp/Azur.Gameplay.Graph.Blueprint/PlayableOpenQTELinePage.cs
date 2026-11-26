using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Color("03fcfc")]
[Name("开启QTE小游戏界面", 0)]
[Category("世界/玩法")]
[Description("开启QTE小游戏界面")]
public class PlayableOpenQTELinePage : WorldEventNode
{
	private ValueInput<string> m_FloatConfig;

	private ValueInput<string> m_StringConfig;

	private ValueInput<string> m_IntConfig;

	private FlowOutput o_success;

	private FlowOutput o_fail;

	private Flow m_flow;

	[Name("ui关闭渐隐传入时长(s)", 0)]
	public BBParameter<float> m_uiCloseTime;

	[Name("钥匙位置起始位置(0-1)", 0)]
	public BBParameter<float> m_uiKeyStarPos;

	[Name("长度", 0)]
	public BBParameter<float> m_lineWidth;

	[Name("移动速度", 0)]
	public BBParameter<float> m_pointerSpeed;

	[Name("移动速度End", 0)]
	public BBParameter<float> m_pointerEndSpeed;

	[Name("是否垂直", 0)]
	public BBParameter<int> m_isVertical;

	private PageQTEMgr m_qteMgr;

	protected override void RegisterPorts()
	{
		AddFlowInput("长条", OpenPageLine);
		AddFlowInput("圆环", OpenPageCircle);
		o_success = AddFlowOutput("success");
		o_fail = AddFlowOutput("fail");
		m_FloatConfig = AddValueInput<string>("float param");
		m_StringConfig = AddValueInput<string>("string param");
		m_IntConfig = AddValueInput<string>("int param");
	}

	private void OpenPageLine(Flow flow)
	{
		m_flow = flow;
		if (m_qteMgr != null)
		{
			return;
		}
		List<KeyValuePair<string, string>> listKT = new List<KeyValuePair<string, string>>();
		m_StringConfig.value.ToKeyValueList(ref listKT);
		List<KeyValuePair<string, int>> listKT2 = new List<KeyValuePair<string, int>>();
		m_IntConfig.value.ToKeyValueList(ref listKT2);
		List<KeyValuePair<string, float>> listKT3 = new List<KeyValuePair<string, float>>();
		m_FloatConfig.value.ToKeyValueList(ref listKT3);
		PageQTELineData pageQTELineData = ClassManager.Get<PageQTELineData>();
		pageQTELineData.blockNames.Clear();
		pageQTELineData.blockWidth.Clear();
		pageQTELineData.blockPos.Clear();
		foreach (KeyValuePair<string, string> item in listKT)
		{
			pageQTELineData.blockNames.Add(item.Value);
		}
		pageQTELineData.isVertical = m_isVertical.value == 1;
		pageQTELineData.length = m_lineWidth.value;
		pageQTELineData.speedNormal = m_pointerSpeed.value;
		pageQTELineData.speedEnd = m_pointerEndSpeed.value;
		pageQTELineData.uiCloseTimeSec = m_uiCloseTime.value;
		pageQTELineData.keyStarPos = m_uiKeyStarPos.value;
		foreach (KeyValuePair<string, float> item2 in listKT3)
		{
			if (item2.Key.Contains("BlockWidth"))
			{
				pageQTELineData.blockWidth.Add(item2.Value);
			}
			else if (item2.Key.Contains("BlockPos"))
			{
				pageQTELineData.blockPos.Add(item2.Value);
			}
		}
		pageQTELineData.onSuccess = OnSuccess;
		pageQTELineData.onFail = OnFail;
		m_qteMgr = new PageQTEMgr(pageQTELineData);
	}

	private void OpenPageCircle(Flow flow)
	{
		m_flow = flow;
		if (UIManager.GetPage("pageQTECircle") != null)
		{
			return;
		}
		List<KeyValuePair<string, string>> listKT = new List<KeyValuePair<string, string>>();
		m_StringConfig.value.ToKeyValueList(ref listKT);
		List<KeyValuePair<string, float>> listKT2 = new List<KeyValuePair<string, float>>();
		m_FloatConfig.value.ToKeyValueList(ref listKT2);
		PageQTELineData pageQTELineData = ClassManager.Get<PageQTELineData>();
		foreach (KeyValuePair<string, string> item in listKT)
		{
			pageQTELineData.blockNames.Add(item.Value);
		}
		foreach (KeyValuePair<string, float> item2 in listKT2)
		{
			if (item2.Key.Contains("LineWidth"))
			{
				pageQTELineData.length = item2.Value;
			}
			else if (item2.Key.Contains("PointerSpeed"))
			{
				pageQTELineData.speedNormal = item2.Value;
			}
			else if (item2.Key.Contains("PointerEndSpeed"))
			{
				pageQTELineData.speedEnd = item2.Value;
			}
			else if (item2.Key.Contains("BlockWidth"))
			{
				pageQTELineData.blockWidth.Add(item2.Value);
			}
			else if (item2.Key.Contains("BlockPos"))
			{
				pageQTELineData.blockPos.Add(item2.Value);
			}
		}
		pageQTELineData.onSuccess = OnSuccess;
		pageQTELineData.onFail = OnFail;
		UIManager.Open<PageQTECircle>(pageQTELineData);
	}

	private void OnSuccess()
	{
		Clean();
		o_success?.Call(m_flow);
	}

	private void OnFail()
	{
		Clean();
		o_fail?.Call(m_flow);
	}

	private void Clean()
	{
		if (m_qteMgr != null)
		{
			m_qteMgr.Dispose();
			m_qteMgr = null;
		}
	}
}
