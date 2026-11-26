using XLua;

namespace Azur.Gameplay.UI;

public class LuaUIOptions : UIOptions
{
	public LuaTable table;

	public override bool clearStackOnGoToNextStack
	{
		get
		{
			if (table != null && table.ContainsKey("clearStackOnGoToNextStack"))
			{
				return Get<bool>("clearStackOnGoToNextStack");
			}
			return _clearStackOnGoToNextStack;
		}
		set
		{
			_clearStackOnGoToNextStack = value;
			if (table != null)
			{
				Set("clearStackOnGoToNextStack", value);
			}
		}
	}

	public void Set<Tkey, TVal>(Tkey key, TVal val)
	{
		table.Set(key, val);
	}

	public LuaUIOptions SetTable(LuaTable t)
	{
		table = t;
		return this;
	}

	public T Get<T>(string key)
	{
		if (table.ContainsKey(key))
		{
			return table.Get<T>(key);
		}
		return default;
	}

	public override void OnReset()
	{
		table = null;
		base.OnReset();
	}
}
