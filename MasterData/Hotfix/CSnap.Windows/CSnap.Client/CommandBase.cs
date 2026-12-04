namespace CSnap.Client;

public abstract class CommandBase
{
	protected CommandStatus _commandStatus;

	public int priority;

	public bool isFinish => _commandStatus == CommandStatus.Finish;

	public CommandBase SetPriority(int iValue)
	{
		priority = iValue;
		return this;
	}

	public void DoPrepare()
	{
		if (_commandStatus == CommandStatus.None)
		{
			_commandStatus = CommandStatus.Ready;
		}
	}

	public void DoStart(float deltaTime)
	{
		if (_commandStatus == CommandStatus.Ready)
		{
			_commandStatus = CommandStatus.Running;
			OnStart();
		}
	}

	public abstract void OnStart();

	public virtual void DoFinish()
	{
		_commandStatus = CommandStatus.Finish;
	}

	public virtual void OnRecycle()
	{
		_commandStatus = CommandStatus.None;
		priority = 0;
	}

	public virtual void OnDiscard()
	{
		_commandStatus = CommandStatus.Finish;
	}

	public virtual CommandType GetCommandType()
	{
		return CommandType.CommandBase;
	}
}
