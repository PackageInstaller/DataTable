namespace Lens.Gameplay.Modules.BigWorld;

public class KiBoPVEProperty : BaseProperty
{
	public bool isTimeUpdate = true;

	public float startTimeStamp { get; private set; }

	public float battleTimeStamp { get; private set; }

	public bool uiCountDownInit { get; private set; }

	public void SetUICountDownInit()
	{
		uiCountDownInit = true;
		isTimeUpdate = true;
	}

	public void EnterBattleSetTime()
	{
		startTimeStamp = TimeManager.globalTime;
	}

	public void RefreshFieldTime()
	{
		if (isTimeUpdate)
		{
			if (startTimeStamp == 0f)
			{
				battleTimeStamp = 0f;
			}
			else
			{
				battleTimeStamp = TimeManager.globalTime - startTimeStamp;
			}
		}
	}

	public override void OnReset()
	{
		startTimeStamp = 0f;
		battleTimeStamp = 0f;
		uiCountDownInit = false;
		isTimeUpdate = false;
		base.OnReset();
	}
}
