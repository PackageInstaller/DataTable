using System;

namespace Gameplay.Tools.RailEditor;

[Serializable]
public class RailPlayableDisplayConfig
{
	public string name;

	public RailPlayableDisplayType track;

	[NonSerialized]
	private Action m_OnChanged;

	public void SetChangeCallback(Action callback)
	{
		m_OnChanged = callback;
	}

	private void OnTrackChanged()
	{
		m_OnChanged?.Invoke();
	}
}
