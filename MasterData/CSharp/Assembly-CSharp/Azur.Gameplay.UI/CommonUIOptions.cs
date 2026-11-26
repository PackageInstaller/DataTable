namespace Azur.Gameplay.UI;

public class CommonUIOptions<T> : UIOptions
{
	public T value1;

	public T value
	{
		get
		{
			return value1;
		}
		set
		{
			value1 = value;
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		value1 = default;
	}
}
public class CommonUIOptions<T1, T2> : UIOptions
{
	public T1 value1;

	public T2 value2;

	public override void OnReset()
	{
		base.OnReset();
		value1 = default;
		value2 = default;
	}
}
public class CommonUIOptions<T1, T2, T3> : UIOptions
{
	public T1 value1;

	public T2 value2;

	public T3 value3;

	public override void OnReset()
	{
		base.OnReset();
		value1 = default;
		value2 = default;
		value3 = default;
	}
}
public class CommonUIOptions<T1, T2, T3, T4> : UIOptions
{
	public T1 value1;

	public T2 value2;

	public T3 value3;

	public T4 value4;

	public override void OnReset()
	{
		base.OnReset();
		value1 = default;
		value2 = default;
		value3 = default;
		value4 = default;
	}
}
