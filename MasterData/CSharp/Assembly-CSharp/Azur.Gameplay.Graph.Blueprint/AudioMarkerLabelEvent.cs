using System;
using AK.Wwise;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("监听音频Marker点", 0)]
[Category("世界/通用")]
[Description("音频播放到Marker点位时由AudioMakerLabelNotice事件触发，音效事件名和Marker标签留空表示不过滤")]
public class AudioMarkerLabelEvent : WorldEventNode
{
	[Name("音效事件名", 0)]
	public ValueInput<string> filterEventName;

	[Name("Marker标签", 0)]
	public ValueInput<string> filterLabel;

	[Name("图启动时自动监听", 0)]
	public bool autoListenOnStart = true;

	private FlowOutput m_Output;

	protected override void RegisterPorts()
	{
		AddFlowInput("开始监听", OnStartListen);
		AddFlowInput("停止监听", OnStopListen);
		filterEventName = AddValueInput<string>("音效事件名", "filterEventName");
		filterLabel = AddValueInput<string>("Marker标签", "filterLabel");
		m_Output = AddFlowOutput("OnMarkerLabel");
	}

	protected override void OnStart()
	{
		if (autoListenOnStart)
		{
			Register();
		}
	}

	protected override void OnStop()
	{
		Unregister();
	}

	private void OnStartListen(Flow f)
	{
		Register();
	}

	private void OnStopListen(Flow f)
	{
		Unregister();
	}

	private void Register()
	{
		AudioManager.RemoveGlobalMarkerLabelCallback(OnAudioMakerLabelNotice);
		AudioManager.SetGlobalMarkerLabelCallback(OnAudioMakerLabelNotice);
	}

	private void Unregister()
	{
		AudioManager.RemoveGlobalMarkerLabelCallback(OnAudioMakerLabelNotice);
	}

	private void OnAudioMakerLabelNotice(string eventName, string label)
	{
		if (IsMatch(filterEventName?.value, eventName) && IsMatch(filterLabel?.value, label))
		{
			m_Output.Call(default);
		}
	}

	private static bool IsMatch(string filter, string value)
	{
		if (!string.IsNullOrEmpty(filter))
		{
			return string.Equals(filter, value, StringComparison.Ordinal);
		}
		return true;
	}
}
