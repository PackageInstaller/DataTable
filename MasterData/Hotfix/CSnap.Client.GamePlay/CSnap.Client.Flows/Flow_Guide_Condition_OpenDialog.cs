using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Name("引导打开看板娘对话栏", 0)]
[Category("客户端/引导操作")]
public class Flow_Guide_Condition_OpenDialog : Flow_Guide_Condition_Base
{
	[Header("看板娘对话组Id")]
	[GuideNodeField(E_GuideNodeFieldType.INT_PARAM_1, "看板娘对话组Id")]
	public int dialogGroupId;

	[Header("看板娘对话Id")]
	[GuideNodeField(E_GuideNodeFieldType.INT_PARAM_2, "看板娘对话Id")]
	public int dialogIndexId;

	[Header("等待看板娘对话栏关闭")]
	[GuideNodeField(E_GuideNodeFieldType.BOOL_PARAM_1, "等待看板娘对话栏关闭")]
	public bool waitForClose;

	public override string name => string.Format("打开看板娘对话栏{0} \n对话组Id:{1},步骤Id:{2}", waitForClose ? "并等待关闭" : "", dialogGroupId, dialogIndexId) + GetJumpPoint();

	protected override void InitMessageListener()
	{
		base.InitMessageListener();
		Log($"[OpenDialog] 看板娘启动：{dialogGroupId}, {dialogIndexId}");
		Signals.Get<FlowDialogShowListenSignal>().Dispatch(dialogGroupId, dialogIndexId);
		if (waitForClose)
		{
			Signals.Get<DialogueCloseUI>().AddListener(OnDialogueClose);
		}
		else
		{
			OnSuccess();
		}
	}

	private void OnDialogueClose()
	{
		Signals.Get<DialogueCloseUI>().RemoveListener(OnDialogueClose);
		OnSuccess();
	}
}
