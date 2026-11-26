using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.UI.BlackMask;

namespace Azur.Gameplay.Graph.Blueprint;

[HasRefreshButton]
[Name("操作黑屏", 0)]
[Category("世界/通用/UI")]
[Description("按不同操作模式操作黑屏")]
public class BlackMask : WorldFlowNode
{
	public enum EBlackMaskOperation
	{
		[Name("开启黑屏一段时间", 0)]
		OpenForSpecificTime,
		[Name("开启黑屏", 0)]
		Open,
		[Name("关闭黑屏", 0)]
		Close
	}

	[Name("黑屏操作模式", 0)]
	[GatherPortsCallback]
	public EBlackMaskOperation operation;

	[Name("黑幕业务来源", 0)]
	public EBlackMaskSource source = EBlackMaskSource.Playable;

	[Name("黑幕超时保底（秒）", 0)]
	[Description("大于 0 时，从黑幕显示开始按真实时间计时，蓝图 Stop 不关闭黑幕，到期保底关闭；0 或负数保持 Stop 立即关闭。原有定时关闭和主动关闭仍可提前生效。")]
	public float stopCloseDelay;

	private bool m_HasOpened;

	private FlowInput m_Input;

	private FlowOutput m_Output;

	private ValueInput<float> m_FadeIn;

	private ValueInput<float> m_FadeStay;

	private ValueInput<float> m_FadeOut;

	private ValueInput<bool> m_NoTimePause;

	private BlackMaskHandle m_BlackMaskHandle;

	public override string name => "操作黑屏";

	protected override void RegisterPorts()
	{
		m_Input = AddFlowInput("In", OnInput);
		m_Output = AddFlowOutput("Out");
		switch (operation)
		{
		case EBlackMaskOperation.OpenForSpecificTime:
			m_FadeIn = AddValueInput<float>("淡入时间");
			m_FadeStay = AddValueInput<float>("完全黑屏时间");
			m_FadeOut = AddValueInput<float>("淡出时间");
			m_NoTimePause = AddValueInput<bool>("黑屏无时停");
			break;
		case EBlackMaskOperation.Open:
			m_FadeIn = AddValueInput<float>("淡入时间");
			m_NoTimePause = AddValueInput<bool>("黑屏无时停");
			break;
		case EBlackMaskOperation.Close:
			m_FadeOut = AddValueInput<float>("淡出时间");
			break;
		}
	}

	private void OnInput(Flow f)
	{
		switch (operation)
		{
		case EBlackMaskOperation.OpenForSpecificTime:
		{
			BlackMaskRequest blackMaskRequest2 = BlackMaskHelper.CreatePlayable(isWhite: false, m_FadeIn.value, m_FadeOut.value, m_FadeStay.value, blockInput: true, isContinuous: false, m_FadeIn.value <= 0f, autoClose: true, closeKiboLoading: true, null, null, EBlackMaskCursorPolicy.Inherit, stopCloseDelay);
			blackMaskRequest2.Source = source;
			blackMaskRequest2.BlockWorldTime = !m_NoTimePause.value;
			m_BlackMaskHandle = BlackMaskManager.Instance.Play(blackMaskRequest2);
			break;
		}
		case EBlackMaskOperation.Open:
		{
			BlackMaskRequest blackMaskRequest = BlackMaskHelper.CreatePlayable(isWhite: false, m_FadeIn.value, 0f, 0f, blockInput: true, isContinuous: false, m_FadeIn.value <= 0f, autoClose: false, closeKiboLoading: true, null, null, EBlackMaskCursorPolicy.Inherit, stopCloseDelay);
			blackMaskRequest.Source = source;
			blackMaskRequest.BlockWorldTime = !m_NoTimePause.value;
			m_BlackMaskHandle = BlackMaskManager.Instance.Play(blackMaskRequest);
			m_HasOpened = true;
			break;
		}
		case EBlackMaskOperation.Close:
			BlackMaskManager.Instance.Close(source, "Blueprint BlackMask close", m_FadeOut.value);
			m_HasOpened = false;
			break;
		}
		m_Output.Call(f);
	}

	protected override void OnStart()
	{
		m_BlackMaskHandle = null;
		m_HasOpened = false;
	}

	protected override void OnStop()
	{
		if (m_BlackMaskHandle != null && m_BlackMaskHandle.Spec.TimeoutSeconds <= 0f)
		{
			m_BlackMaskHandle.Close("Blueprint BlackMask stopped", 0f);
		}
		m_BlackMaskHandle = null;
		m_HasOpened = false;
	}
}
