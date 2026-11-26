using System;

[Serializable]
public class ControlPointMainControlPointIdEntry
{
	public int ControlPointId;

	public int MainControlPointId = -1;

	[NonSerialized]
	private Action m_OnMainControlPointIdChanged;

	public void SetChangeCallback(Action callback)
	{
		m_OnMainControlPointIdChanged = callback;
	}

	private void OnMainControlPointIdChanged()
	{
		m_OnMainControlPointIdChanged?.Invoke();
	}
}
