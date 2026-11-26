using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.CommonAction;

public class PlayFreeDialogData : CommonActionDataBase
{
	public int dialogId;

	public bool onlyMainPlayer = true;

	public List<CountPlayDialogItem> countPlayList = new List<CountPlayDialogItem>();

	[HideInInspector]
	public string countKey;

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
