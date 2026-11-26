using System.Collections.Generic;

namespace Azur.Gameplay.CommonAction;

public class PlayRandomFreeDialogData : CommonActionDataBase
{
	public bool onlyMainPlayer = true;

	public List<DialogWeightItem> dialogList = new List<DialogWeightItem>();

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
