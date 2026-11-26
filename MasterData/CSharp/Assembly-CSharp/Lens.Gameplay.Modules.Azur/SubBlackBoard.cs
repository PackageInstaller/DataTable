using System.Collections.Generic;

namespace Lens.Gameplay.Modules.Azur;

internal abstract class SubBlackBoard
{
	public virtual void Clear()
	{
	}

	public virtual void CopyTo(SimpleBlackBoard blackBoard)
	{
	}

	public abstract bool TryGetValue(string name, out object value);
}
internal class SubBlackBoard<T> : SubBlackBoard
{
	private Dictionary<string, T> values = new Dictionary<string, T>();

	public void SetValue(string name, T value)
	{
		values.set_Item(name, value);
	}

	public T GetValue(string name)
	{
		if (values.TryGetValue(name, out var value))
		{
			return value;
		}
		return default;
	}

	public bool TryGetValue(string name, out T value)
	{
		return values.TryGetValue(name, out value);
	}

	public override void Clear()
	{
		values.Clear();
	}

	public override void CopyTo(SimpleBlackBoard blackBoard)
	{
		foreach (KeyValuePair<string, T> value in values)
		{
			blackBoard.SetValue(value.Key, value.Value);
		}
	}

	public override bool TryGetValue(string name, out object value)
	{
		value = null;
		if (values.TryGetValue(name, out var value2))
		{
			value = value2;
			return true;
		}
		return false;
	}
}
