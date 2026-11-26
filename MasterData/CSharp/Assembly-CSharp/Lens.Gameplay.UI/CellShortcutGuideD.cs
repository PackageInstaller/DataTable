using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellShortcutGuideD : UIModule
{
	private const string KEY_LIST = "keyList";

	private const string CELL_SHORTCUT_GUIDE_D = "cellShortcutGuideD";

	private LList m_keyList;

	private UIDarkenSafeHelper m_cellShortcutGuideD;

	private ShortcutGuidePcParams m_shortcutGuidePcParams;

	private List<SingleShortcutParams> cacheCellShortcutKeyParams;

	private TableComponent<CellShortcutKey> m_cellShortcutKey;

	public override void BindComponent()
	{
		base.BindComponent();
		m_keyList = bind.GetComponent<LList>("keyList");
		m_cellShortcutGuideD = bind.GetComponent<UIDarkenSafeHelper>("cellShortcutGuideD");
	}

	public override void Created()
	{
		m_keyList.onAddHandler = OnAddShortcutR;
		m_cellShortcutKey = AddComponent<TableComponent<CellShortcutKey>>();
		cacheCellShortcutKeyParams = new List<SingleShortcutParams>();
	}

	public void Refresh(ShortcutGuidePcParams pcParams)
	{
		m_shortcutGuidePcParams = pcParams;
		TDPcButtonHint data = TDBaseTable<TDPcButtonHintTable, TDPcButtonHint, int>.GetData(m_shortcutGuidePcParams.tdId);
		if (!(data == null))
		{
			cacheCellShortcutKeyParams = AzurWorld.ShortcutGuidePcMgr.AnalysizeShortcutDesc(data.text.value);
			m_keyList.totalCount = cacheCellShortcutKeyParams.Count;
			m_keyList.ReloadData();
			if (pcParams.isGray)
			{
				m_cellShortcutGuideD.SetGray();
			}
			else
			{
				m_cellShortcutGuideD.ResetColors();
			}
		}
	}

	private void OnAddShortcutR(GameObject go, int index, bool _)
	{
		m_cellShortcutKey.Spawn(go, index).Refresh(cacheCellShortcutKeyParams.get_Item(index));
	}

	public void OnInputAction(string inputEventType, bool isPress)
	{
		foreach (KeyValuePair<GameObject, CellShortcutKey> cell in m_cellShortcutKey.GetCells())
		{
			CellShortcutKey value = cell.Value;
			string byShortType = value.GetByShortType();
			if (inputEventType.Equals(byShortType))
			{
				value.OnPlayAnimation(isPress);
			}
		}
	}
}
