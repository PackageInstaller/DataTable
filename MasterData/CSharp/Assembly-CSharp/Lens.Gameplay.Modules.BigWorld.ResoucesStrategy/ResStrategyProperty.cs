using System;
using Azur.Perf;

namespace Lens.Gameplay.Modules.BigWorld.ResoucesStrategy;

public class ResStrategyProperty<T> : IResStrategyProperty where T : struct
{
	public Type Type => typeof(T);

	public string Name { get; }

	public Action<T> SyncSetter { get; private set; }

	public Func<T> SyncGetter { get; private set; }

	public Action<string> UISetter { get; }

	public Func<string> UIGetter { get; }

	public T currentValue { get; set; }

	public T lowValue { get; private set; }

	public T midValue { get; private set; }

	public T highValue { get; private set; }

	public ResStrategyProperty(T lowValue, T midValue, T highValue, string name, Action<string> uisetter = null, Func<string> uigetter = null)
	{
		this.lowValue = lowValue;
		this.midValue = midValue;
		this.highValue = highValue;
		Name = name;
		UISetter = uisetter ?? new Action<string>(DefaultUISetter);
		UIGetter = uigetter ?? new Func<string>(DefaultUIGetter);
		OnMemoryLevelChange();
	}

	public void SetOverride(T overrideVal)
	{
		currentValue = overrideVal;
		SyncSetter?.Invoke(currentValue);
	}

	public void ConnectOtherValue(Action<T> setter, Func<T> getter, bool overrideOther = true)
	{
		SyncSetter = setter;
		SyncGetter = getter;
		if (overrideOther)
		{
			SyncSetter?.Invoke(currentValue);
		}
		else
		{
			currentValue = SyncGetter();
		}
	}

	public void OnMemoryLevelChange()
	{
		switch (ResStrategyMgr.memoryLevel)
		{
		case MemoryLevel.ExtremelyLow:
		case MemoryLevel.Low:
			SetOverride(lowValue);
			break;
		case MemoryLevel.Medium:
			SetOverride(midValue);
			break;
		case MemoryLevel.High:
		case MemoryLevel.ExtremelyHigh:
			SetOverride(highValue);
			break;
		}
	}

	private void DefaultUISetter(string sval)
	{
		int result5;
		if (Type == typeof(int))
		{
			if (int.TryParse(sval, out var result))
			{
				SetOverride((T)(object)result);
			}
		}
		else if (Type == typeof(float))
		{
			if (float.TryParse(sval, out var result2))
			{
				SetOverride((T)(object)result2);
			}
		}
		else if (Type == typeof(double))
		{
			if (double.TryParse(sval, out var result3))
			{
				SetOverride((T)(object)result3);
			}
		}
		else if (Type == typeof(bool))
		{
			if (bool.TryParse(sval, out var result4))
			{
				SetOverride((T)(object)result4);
			}
		}
		else if (Type == typeof(string))
		{
			SetOverride((T)(ValueType)(object)sval);
		}
		else if (Type.IsEnum && int.TryParse(sval, out result5))
		{
			SetOverride((T)Enum.ToObject(Type, result5));
		}
	}

	private string DefaultUIGetter()
	{
		if (SyncGetter != null)
		{
			currentValue = SyncGetter();
		}
		return currentValue.ToString();
	}
}
