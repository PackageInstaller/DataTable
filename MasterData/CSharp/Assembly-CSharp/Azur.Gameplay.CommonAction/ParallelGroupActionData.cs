using System.Collections.Generic;
using UnityEngine;

namespace Azur.Gameplay.CommonAction;

public class ParallelGroupActionData : CommonActionDataBase
{
	[SerializeReference]
	public List<CommonActionDataBase> stpActionList = new List<CommonActionDataBase>();

	private bool m_IsDirty;

	private void ValueChanged()
	{
		m_IsDirty = true;
	}

	protected override void OnSaveAsset()
	{
		m_IsDirty = false;
		for (int i = 0; i < stpActionList.Count; i++)
		{
			stpActionList.get_Item(i).SaveAsset();
		}
	}

	protected override bool OnGetEditorDirty()
	{
		if (m_IsDirty)
		{
			return true;
		}
		for (int i = 0; i < stpActionList.Count; i++)
		{
			if (stpActionList.get_Item(i).GetEditorDirty())
			{
				return true;
			}
		}
		return m_IsDirty;
	}
}
