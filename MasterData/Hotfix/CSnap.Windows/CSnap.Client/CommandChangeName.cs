using CSnap.Core;

namespace CSnap.Client;

public class CommandChangeName : CommandBase
{
	public override void OnStart()
	{
		MonoSingleton<UIViewManager>.Instance.OpenScreen("LoginNameWindowController");
		Signals.Get<ChangeNameSignal>().AddListener(OnChangeNameSuccess);
	}

	public override void DoFinish()
	{
		Signals.Get<ChangeNameSignal>().RemoveListener(OnChangeNameSuccess);
		base.DoFinish();
	}

	public override void OnDiscard()
	{
		Signals.Get<ChangeNameSignal>().RemoveListener(OnChangeNameSuccess);
		base.OnDiscard();
	}

	private void OnChangeNameSuccess()
	{
		DoFinish();
	}

	public override CommandType GetCommandType()
	{
		return CommandType.CommandChangeName;
	}
}
