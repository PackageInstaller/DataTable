using System.Collections.Generic;

namespace Azur.Gameplay.CommonAction;

public abstract class CommonSubBlackBoard
{
	public abstract void Clear();
}
public class CommonSubBlackBoard<T> : CommonSubBlackBoard
{
	private Dictionary<string, T> m_ValueDict = new Dictionary<string, T>();

	public void SetValue(string name, T value)
	{
		m_ValueDict.set_Item(name, value);
	}

	public bool GetValue(string name, out T value)
	{
		return m_ValueDict.TryGetValue(name, out value);
	}

	public bool RemoveValue(string name)
	{
		return m_ValueDict.Remove(name);
	}

	public override void Clear()
	{
		m_ValueDict.Clear();
	}
}
