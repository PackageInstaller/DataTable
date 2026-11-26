using System;

namespace Azur.Gameplay.CommonAction;

[Serializable]
public class ToggleObstacleCrossingData : CommonActionDataBase
{
	public bool isOpen = true;

	public bool onlyMainPlayer = true;

	private bool m_IsDirty;

	private void ValueChanged()
	{
		m_IsDirty = true;
	}

	protected override void OnSaveAsset()
	{
		m_IsDirty = false;
	}

	protected override bool OnGetEditorDirty()
	{
		return m_IsDirty;
	}
}
