using System;

[Serializable]
public class ControlPointRadiusEntry
{
	public int ControlPointId;

	public float Radius;

	[NonSerialized]
	private Action m_OnRadiusChanged;

	public void SetChangeCallback(Action callback)
	{
		m_OnRadiusChanged = callback;
	}

	private void OnRadiusChanged()
	{
		m_OnRadiusChanged?.Invoke();
	}
}
