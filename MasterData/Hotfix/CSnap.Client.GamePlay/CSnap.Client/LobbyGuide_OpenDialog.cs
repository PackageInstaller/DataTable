using CSnap.Client.Flows;
using cfg.client;

namespace CSnap.Client;

[LobbyGuideNode(typeof(Flow_Guide_Condition_OpenDialog))]
public class LobbyGuide_OpenDialog : LobbyGuideStepNodeBase
{
	public int dialogGroupId;

	public int dialogIndexId;

	public bool waitForClose;

	protected override void OnDeserialize(GuideNode tbData)
	{
		base.OnDeserialize(tbData);
		dialogGroupId = tbData.IntParam1;
		dialogIndexId = tbData.IntParam2;
		waitForClose = tbData.BoolParam1;
	}

	protected override void OnStart()
	{
		base.OnStart();
		Log($"看板娘启动：{dialogGroupId}, {dialogIndexId}");
		Signals.Get<FlowDialogShowListenSignal>().Dispatch(dialogGroupId, dialogIndexId);
		if (!waitForClose)
		{
			DoOutput("Out");
		}
		else
		{
			Log($"等待看板娘：{dialogGroupId}, {dialogIndexId}");
		}
	}

	protected override void OnAddListeners()
	{
		base.OnAddListeners();
		if (waitForClose)
		{
			Signals.Get<DialogueCloseUI>().AddListener(OnDialogueClose);
		}
	}

	protected override void OnRemoveListeners()
	{
		base.OnRemoveListeners();
		if (waitForClose)
		{
			Signals.Get<DialogueCloseUI>().RemoveListener(OnDialogueClose);
		}
	}

	private void OnDialogueClose()
	{
		Log($"看板娘关闭：{dialogGroupId}, {dialogIndexId}");
		DoOutput("Out");
	}
}
