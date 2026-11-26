using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.BigWorld.Config;
using Lens.Gameplay.Setting;
using Lens.Gameplay.UI.Option;

namespace Lens.Gameplay.UI;

[CSPage("pageMangedBattleAutoReceive")]
public class PageMangedBattleAutoReceive : Page
{
	private const string ITEM_00 = "item_00";

	private const string ITEM_01 = "item_01";

	private const string ITEM_02 = "item_02";

	private const string ITEM_03 = "item_03";

	private UIBindingBinderWrap<CellSetMultiItem> m_item00;

	private UIBindingBinderWrap<CellSetMultiItem> m_item01;

	private UIBindingBinderWrap<CellSetMultiItem> m_item02;

	private UIBindingBinderWrap<CellSetMultiItem> m_item03;

	private List<CellSetMultiItem> m_item = new List<CellSetMultiItem>(4);

	private int m_currIndex;

	private int m_lastIndex;

	public override void BindComponent()
	{
		base.BindComponent();
		m_item00 = new UIBindingBinderWrap<CellSetMultiItem>("item_00", bind, this);
		m_item01 = new UIBindingBinderWrap<CellSetMultiItem>("item_01", bind, this);
		m_item02 = new UIBindingBinderWrap<CellSetMultiItem>("item_02", bind, this);
		m_item03 = new UIBindingBinderWrap<CellSetMultiItem>("item_03", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_item00.Dispose();
		m_item01.Dispose();
		m_item02.Dispose();
		m_item03.Dispose();
	}

	public override void Created()
	{
		BuilderItemList();
	}

	public override void OnOpen()
	{
		int settingValue = GameSettingManager.GetSettingValue(SettingType.MangedBattleAutoReceive, 0);
		if (settingValue - 1 >= 0)
		{
			m_currIndex = settingValue - 1;
		}
		RefreshView();
		SelectIndex(m_currIndex, m_lastIndex);
	}

	public override void Destroy()
	{
		m_item.Clear();
		base.Destroy();
	}

	private void RefreshView()
	{
		TDOptionData data = TDBaseTable<TDOptionDataTable, TDOptionData, int>.GetData(130);
		if (!(data != null))
		{
			return;
		}
		List<LangString> optionPara = data.optionPara6;
		for (int i = 0; i < optionPara.Count; i++)
		{
			if (i < m_item.Count)
			{
				SettingUIOption option = new SettingUIOption
				{
					index = i,
					name = optionPara.get_Item(i).value
				};
				m_item.get_Item(i).InitData(option, OnClick);
			}
		}
	}

	private void SelectIndex(int curr, int last)
	{
		if (last < m_item.Count)
		{
			m_item.get_Item(last).SetSelect(curr);
		}
		if (curr < m_item.Count)
		{
			m_item.get_Item(curr).SetSelect(curr);
		}
	}

	private void BuilderItemList()
	{
		m_item.Clear();
		m_item.Add(m_item00.Value);
		m_item.Add(m_item01.Value);
		m_item.Add(m_item02.Value);
		m_item.Add(m_item03.Value);
	}

	private void OnClick(int index)
	{
		m_lastIndex = m_currIndex;
		m_currIndex = index;
		SelectIndex(m_currIndex, m_lastIndex);
		GameSettingManager.GetSettingData<SettingItem_AutoReceive>(SettingType.MangedBattleAutoReceive).SetValue(m_currIndex + 1);
	}
}
