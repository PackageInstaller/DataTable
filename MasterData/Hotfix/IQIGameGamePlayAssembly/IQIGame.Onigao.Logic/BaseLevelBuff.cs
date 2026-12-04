using IQIGame.Onigao.Framework;
using NetProtocol.POD;

namespace IQIGame.Onigao.Logic;

public abstract class BaseLevelBuff : BaseLevelEO
{
	protected BaseLevelFunctionHost _host;

	protected int _startFrame;

	public abstract int cid { get; }

	public bool isExpired { get; set; }

	public int stack { get; protected set; }

	public abstract int durationFrame { get; }

	public abstract int triggerInterval { get; }

	public abstract int maxStack { get; }

	public int leftFrame
	{
		get
		{
			if (durationFrame <= 0)
			{
				return -1;
			}
			int num = durationFrame - (_host.region.level.levelFrame - _startFrame);
			if (num < 0)
			{
				num = 0;
			}
			return num;
		}
	}

	public void LogicOnUpdate()
	{
		if (!isExpired)
		{
			OnUpdateIntervalTrigger();
			if (durationFrame > 0 && _host.region.level.levelFrame - _startFrame >= durationFrame)
			{
				isExpired = true;
			}
		}
	}

	protected virtual void OnUpdateIntervalTrigger()
	{
	}

	public virtual void OnAdd()
	{
		_startFrame = _host.region.level.levelFrame;
		stack = 1;
	}

	public virtual void OnRemove()
	{
	}

	protected virtual void OnAddStack(int addValue, bool isManualModify)
	{
	}

	public virtual bool AddStack(int addValue, bool isManualModify)
	{
		if (isExpired)
		{
			return false;
		}
		int num = stack;
		stack += addValue;
		if (stack < 0)
		{
			stack = 0;
		}
		else
		{
			int num2 = maxStack;
			if (num2 > 0 && stack > num2)
			{
				stack = num2;
			}
		}
		OnAddStack(addValue, isManualModify);
		if (addValue <= 0)
		{
			return num != stack;
		}
		return true;
	}

	public abstract bool TryTriggerService(ServiceTriggerType triggerType = ServiceTriggerType.None, object objectParam = null, TrigValueTypeParam valueTypeParam = default(TrigValueTypeParam));

	public override IPOD GeneratePOD()
	{
		return new LevelBuffPOD
		{
			cid = cid,
			stack = stack,
			leftSec = ((leftFrame == -1) ? (-1f) : ((float)leftFrame / 30f))
		};
	}

	public string GetDebugInfo()
	{
		return string.Empty;
	}

	public override void OnReset()
	{
		base.OnReset();
		_host = null;
		_startFrame = 0;
		isExpired = false;
		stack = 0;
	}
}
