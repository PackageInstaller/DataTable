using System.Collections.Generic;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Setting;
using UnityEngine;

namespace Lens.Gameplay.UI.Option;

public class ModuleSetItem_MultiMenu : ModuleSetItemBase
{
	private const string LIST = "list";

	private LListBinderModuleWrap<CellSetMultiItem> m_list;

	private SettingItemOptionInt settingItemOptionInt;

	private List<SettingUIOption> optionList = new List<SettingUIOption>();

	public override void BindComponent()
	{
		base.BindComponent();
		m_list = new LListBinderModuleWrap<CellSetMultiItem>("list", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_list.Dispose();
	}

	public override void Created()
	{
		base.Created();
		m_list.SetOnAddAction((GameObject go, int index, bool b, CellSetMultiItem item) =>
		{
			if (index >= 0 && index < optionList.Count)
			{
				item.InitData(optionList.get_Item(index), OnClickCallback);
			}
		});
	}

	private void OnClickCallback(int index)
	{
		settingItemOptionInt.SetValueByUI(index);
		RefreshShow();
	}

	public override void InitShow()
	{
		if (settingItem is SettingItemOptionInt settingItemOptionInt)
		{
			this.settingItemOptionInt = settingItemOptionInt;
			optionList = this.settingItemOptionInt.GetOptions();
			m_list.Count = optionList.Count;
		}
		else
		{
			Debug.LogError($"数据类型错误{configId}");
		}
	}

	public override void RefreshShow()
	{
		if (settingItemOptionInt == null)
		{
			return;
		}
		int displayValue = settingItemOptionInt.GetDisplayValue();
		if (!(m_list.bindData.obj is LList lList))
		{
			return;
		}
		foreach (KeyValuePair<int, UIModule> item in lList.tableComponent)
		{
			if (item.Value is CellSetMultiItem cellSetMultiItem)
			{
				cellSetMultiItem.SetSelect(displayValue);
			}
		}
	}
}
