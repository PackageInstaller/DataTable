using AK.Wwise;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("切换BGM", 0)]
[Category("世界/通用/表现")]
[Description("通过音频事件名切换BGM")]
public class SwitchBGM : WorldFlowNode
{
	private ValueInput<string> m_bgmName;

	private ValueInput<bool> m_addToHistory;

	private FlowInput _in;

	private FlowOutput _out;

	[Name("音频输入值处理(优先输入值)", 0)]
	public BBParameter<string> m_bgmNameBox;

	protected override void RegisterPorts()
	{
		_in = AddFlowInput("In", OnCast);
		_out = AddFlowOutput("Out");
		m_bgmName = AddValueInput<string>("音频事件名", "m_bgmName");
		m_addToHistory = AddValueInput<bool>("是否加入播放历史记录(已废弃)", "m_addToHistory").SetDefaultAndSerializedValue(v: true);
	}

	private void OnCast(Flow f)
	{
		string text = ((!string.IsNullOrWhiteSpace(m_bgmName.value)) ? m_bgmName.value : m_bgmNameBox.value);
		if (!string.IsNullOrWhiteSpace(text))
		{
			AudioManager.PlayBackground(text, 0L);
		}
		_out.Call(f);
	}
}
