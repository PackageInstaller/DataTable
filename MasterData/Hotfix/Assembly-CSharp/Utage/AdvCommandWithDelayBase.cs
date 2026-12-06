using UnityEngine;

namespace Utage;

public abstract class AdvCommandWithDelayBase : AdvCommandWaitBase, IAdvCommandEffect
{
	public AdvScenarioThread Thread { get; protected set; }

	protected Timer Timer { get; set; }

	public AdvCommandWithDelayBase(StringGridRow row)
		: base(row)
	{
		ParseWait(AdvColumnName.WaitType);
	}

	protected virtual void ParseWait(AdvColumnName columnName)
	{
		AdvCommandWaitType val;
		if (IsEmptyCell(columnName))
		{
			WaitType = AdvCommandWaitType.PageWaitSkippable;
		}
		else if (!ParserUtil.TryParaseEnum<AdvCommandWaitType>(ParseCell<string>(columnName), out val))
		{
			WaitType = AdvCommandWaitType.NoWait;
			Debug.LogError(ToErrorString("UNKNOWN WaitType"));
		}
		else
		{
			WaitType = val;
		}
	}

	public void OnEffectFinalize()
	{
		Timer = null;
	}

	public override void DoCommand(AdvEngine engine)
	{
		base.DoCommand(engine);
		Thread = CurrentTread;
	}

	protected abstract void OnSkip(AdvEngine engine);

	public void OnEffectSkip(AdvEngine engine, AdvWaitManager waitManager)
	{
		OnSkip(engine);
		OnComplete(waitManager);
	}
}
