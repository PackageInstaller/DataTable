using System;

[Serializable]
public class ControlPointSpeedEntry
{
	public int ControlPointId;

	public float Speed;

	[NonSerialized]
	private Action m_OnSpeedChanged;

	public void SetChangeCallback(Action callback)
	{
		m_OnSpeedChanged = callback;
	}

	private void OnSpeedChanged()
	{
		m_OnSpeedChanged?.Invoke();
	}
}
