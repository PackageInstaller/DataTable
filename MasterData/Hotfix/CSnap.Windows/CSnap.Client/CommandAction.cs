using System;

namespace CSnap.Client;

public class CommandAction : CommandBase
{
	private Action _action;

	public CommandAction OnInit(Action action)
	{
		_action = action;
		return this;
	}

	public override void OnStart()
	{
		if (_action != null)
		{
			_action();
		}
		DoFinish();
	}

	public override CommandType GetCommandType()
	{
		return CommandType.CommandAction;
	}
}
