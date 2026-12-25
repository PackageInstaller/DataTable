using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.PlayerContext;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class MergeSoulPropUICtrl : UIControllerBase
{
	public Action<PropertiesId> onLockPropAction;

	private UIItemList<PropertyItemMergeCtrlWithLock> m_PropItems = new UIItemList<PropertyItemMergeCtrlWithLock>();

	[AutoBind("./TitleGroup/NameText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameTextDef;

	[AutoBind("./TitleGroup/NameText2", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propRootItemLeft;

	[AutoBind("./ItemGroup/PropItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propItemObj;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_state;

	public ProjectUPlayerContext m_playerContext => GameManager.Instance.PlayerContext as ProjectUPlayerContext;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_PropItems.Create(m_propRootItemLeft, m_propRootItemLeft.transform, m_propItemObj, 4);
	}

	public void ShowSoulItem(SoulItemInfo p1)
	{
		m_PropItems.ClearItem();
		if (p1 == null)
		{
			m_state.SetToUIStateExtra("Empty");
			return;
		}
		m_state.SetToUIStateExtra("Normal");
		m_nameText.text = ConfigDataUtils._0024Shb(p1.ItemConfig.ItemNameStrKey);
		if (p1.AdvanceProperties != null)
		{
			for (int i = 0; i < p1.AdvanceProperties.Count; i++)
			{
				PropertyItemMergeCtrlWithLock propertyItemMergeCtrlWithLock = m_PropItems.CreateItem();
				propertyItemMergeCtrlWithLock.ShowProp(p1.AdvanceProperties.get_Item(i).Id, 0);
				propertyItemMergeCtrlWithLock.ShowLock(p1: false);
				propertyItemMergeCtrlWithLock.onLockSwitch = OnPropLockSwitch;
			}
		}
	}

	public void UpdateLockState(SoulItemInfo p1)
	{
		if (p1 == null || p1.AdvanceProperties == null)
		{
			for (int i = 0; i < m_PropItems.m_ItemList.Count; i++)
			{
				m_PropItems.m_ItemList.get_Item(i).ShowLock(p1: false);
			}
			return;
		}
		int i2 = 0;
		while (i2 < m_PropItems.m_ItemList.Count)
		{
			if (p1.AdvanceProperties.Find((CommonPropertyInfo commonPropertyInfo) => commonPropertyInfo.Id == m_PropItems.m_ItemList.get_Item(i2).mPropId) != null)
			{
				m_PropItems.m_ItemList.get_Item(i2).ShowLock(p1: true);
				m_PropItems.m_ItemList.get_Item(i2).SetLock(p1: false);
			}
			else
			{
				m_PropItems.m_ItemList.get_Item(i2).ShowLock(p1: false);
			}
			int num = i2 + 1;
			i2 = num;
		}
	}

	public void OnPropLockSwitch(PropertyItemMergeCtrlWithLock p1)
	{
		if (onLockPropAction != null)
		{
			onLockPropAction(p1.mPropId);
		}
	}

	public void SetLockProp(PropertiesId p1)
	{
		for (int i = 0; i < m_PropItems.m_ItemList.Count; i++)
		{
			if (m_PropItems.m_ItemList.get_Item(i).mPropId == p1)
			{
				m_PropItems.m_ItemList.get_Item(i).SetLock(p1: true);
			}
			else
			{
				m_PropItems.m_ItemList.get_Item(i).ShowLock(p1: false);
			}
		}
	}
}
