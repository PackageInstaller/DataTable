using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("玩法 扫描配置", 0)]
[Category("世界/玩法")]
[Description("注册玩法扫描参数覆盖。SCAN_RANGE 为米数；SCAN_MARK_TIME / SCAN_CD 为万分比（与 game 配表一致，如 30000=3秒）。填 0 或留空则该项使用配表默认值。")]
public class PuzzleRangeScanHighlightNode : WorldFlowNode
{
	private ValueInput<float> m_ScanRange;

	private ValueInput<float> m_ScanMarkTime;

	private ValueInput<float> m_ScanCd;

	private ValueInput<List<int>> m_ScanDefaultType;

	private FlowOutput m_Out;

	protected override void RegisterPorts()
	{
		m_ScanRange = AddValueInput<float>("扫描半径(SCAN_RANGE)").SetDefaultAndSerializedValue(0f);
		m_ScanMarkTime = AddValueInput<float>("扫描标记时长(SCAN_MARK_TIME)").SetDefaultAndSerializedValue(0f);
		m_ScanCd = AddValueInput<float>("扫描按键CD(SCAN_CD)").SetDefaultAndSerializedValue(0f);
		m_ScanDefaultType = AddValueInput<List<int>>("物件类型白名单(SCAN_DEFAULT_TYPE)");
		m_Out = AddFlowOutput("Out");
		AddFlowInput("注册", OnRegister);
		AddFlowInput("取消注册", OnUnregister);
	}

	private void OnRegister(Flow flow)
	{
		AzurWorld.ScanMgr.SetScanConfigOverride(m_ScanRange.value, m_ScanMarkTime.value, m_ScanCd.value, m_ScanDefaultType.value);
		m_Out.Call(flow);
	}

	private void OnUnregister(Flow flow)
	{
		AzurWorld.ScanMgr.ClearScanConfigOverride();
		m_Out.Call(flow);
	}

	protected override void OnStop()
	{
		AzurWorld.ScanMgr.ClearScanConfigOverride();
		base.OnStop();
	}

	protected override void OnNodeReset()
	{
		AzurWorld.ScanMgr.ClearScanConfigOverride();
		base.OnNodeReset();
	}
}
