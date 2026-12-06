public class BattlePerformData : IBattleDataClear
{
	public PerformDataType DataType;

	public string TimelineEvent;

	public bool HadDuration;

	public bool PerformNeedWaitFinish;

	public CallBackVoid CallBackWaitFinish;

	public virtual void Init()
	{
	}

	public void SetWaitFinshCallBack(CallBackVoid callBackWaitFinish)
	{
		CallBackWaitFinish = callBackWaitFinish;
	}

	public virtual void OnPerform()
	{
	}

	public virtual void OnPerformByEvent(string param)
	{
	}

	public virtual void PreExcute()
	{
	}

	public virtual void Undo()
	{
	}

	public virtual void Clear()
	{
		DataType = PerformDataType.None;
		TimelineEvent = string.Empty;
		CallBackWaitFinish = null;
	}
}
