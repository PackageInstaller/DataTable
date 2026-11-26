using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.Modules.BigWorld;

public class CommonArgs : BaseTransmitArgs
{
	private SimpleBlackBoard m_Properties = new SimpleBlackBoard();

	public override void OnReset()
	{
		base.OnReset();
		m_Properties.ClearAll();
	}

	public void SetValue<T>(string name, T value)
	{
		m_Properties.SetValue(name, value);
	}

	public T GetValue<T>(string name)
	{
		return m_Properties.GetValue<T>(name);
	}

	public bool TryGetValue<T>(string name, out T value)
	{
		return m_Properties.TryGetValue<T>(name, out value);
	}

	public T GetValueOrDefault<T>(string name, T defaultT)
	{
		if (m_Properties.TryGetValue<T>(name, out var value))
		{
			return value;
		}
		return defaultT;
	}

	public void Clear()
	{
		m_Properties.ClearAll();
	}
}
