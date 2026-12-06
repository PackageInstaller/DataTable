using Framework.Data;
using Framework.Helper;

public sealed class WeakData<T> : WeakRefer<T> where T : class, DataBase
{
	private int _key = -1;

	public static implicit operator T(WeakData<T> data)
	{
		T val = data.Get();
		if (val == null)
		{
			val = data.Reload();
		}
		return val;
	}

	public static explicit operator WeakData<T>(T data)
	{
		if (data != null)
		{
			return new WeakData<T>(data);
		}
		return null;
	}

	private WeakData(DataBase data)
	{
		SetData(data);
	}

	private T Reload()
	{
		if (_key != -1)
		{
			T data = Singleton<DataHub>.Get().GetData<T>(_key);
			SetData(data);
			return data;
		}
		return null;
	}

	private void SetData(DataBase data)
	{
		Set(data);
		if (data != null)
		{
			_key = data.Key();
		}
	}
}
