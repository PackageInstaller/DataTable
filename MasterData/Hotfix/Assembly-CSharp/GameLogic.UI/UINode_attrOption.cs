using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UINode_attrOption : MonoBehaviour
{
	public UILabel uiLabel_attrSelect;

	public UILabel uiLabel_attrUnselect;

	public GameObject uiObj_select;

	public GameObject uiObj_unselect;

	private int _entryId;

	public void CB_Click()
	{
		Singleton<SignalManager>.Get().Find<Signal_Flush_ItemCombineCustomPop_RefreshSelect>()?.Invoke(_entryId);
	}

	public void RefreshData(int entryId)
	{
		_entryId = entryId;
		GameData_EquipSuitMain suitMainEntry = DataMisc.GetSuitMainEntry(entryId, 1);
		if (suitMainEntry != null)
		{
			uiLabel_attrSelect.text = GLMisc.GetAttributeTitle(suitMainEntry.attrType);
			uiLabel_attrUnselect.text = GLMisc.GetAttributeTitle(suitMainEntry.attrType);
		}
		else
		{
			_entryId = 0;
			uiLabel_attrSelect.text = "--";
			uiLabel_attrUnselect.text = "--";
		}
	}

	public void RefreshSelect(int entryId)
	{
		GLMisc.SetActive(uiObj_select, _entryId == entryId);
		GLMisc.SetActive(uiObj_unselect, _entryId != entryId);
	}
}
