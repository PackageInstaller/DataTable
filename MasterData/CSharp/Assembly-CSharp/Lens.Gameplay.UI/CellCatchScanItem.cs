using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

public class CellCatchScanItem : UIModule
{
	private const string BIND_ON_CLICK_SELECT = "onclick_Select";

	private const string BIND_TXT_NUM = "txt_num";

	private const string BIND_IMG_ICON = "img_icon";

	private const string BIND_ACTIVE_SELECT = "active_select";

	private int m_configId;

	private int m_keyId;

	public Action<int> onSelect;

	public override void BindComponent()
	{
		base.BindComponent();
		bind.SetAction("onclick_Select", OnClickSelect);
	}

	public override void Created()
	{
	}

	public void SetData(BattleCatchScanItemData data, int keyId)
	{
		if (data != null)
		{
			m_configId = data.itemId;
			m_keyId = keyId;
			TDCommonItem data2 = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(m_configId);
			string val = ((data2 != null && data2.icon != null && data2.icon.Length != 0) ? data2.icon[0] : string.Empty);
			bind.SetString("txt_num", data.itemCount.ToString());
			bind.SetString("img_icon", val);
			bind.SetBool("active_select", data.isEquipped);
		}
	}

	public int OnShowSelectByConfigId(int configId)
	{
		bool flag = configId == m_configId;
		bind.SetBool("active_select", flag);
		if (!flag)
		{
			return -1;
		}
		return m_keyId;
	}

	public int OnShowSelectByKeyId(int keyId)
	{
		bool flag = keyId == m_keyId;
		bind.SetBool("active_select", flag);
		if (!flag)
		{
			return -1;
		}
		return m_configId;
	}

	private void OnClickSelect()
	{
		onSelect?.Invoke(m_configId);
	}
}
