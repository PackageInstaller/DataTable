using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleCTriditionalStyleBufExplainUIItemBig : UIControllerBase
{
	private ConfigDataItemInfo m_item1;

	private ConfigDataItemInfo m_item2;

	private ConfigDataItemInfo m_item;

	private CommonItemIconUIController m_itemIconCtrl1;

	private CommonItemIconUIController m_itemIconCtrl2;

	private CommonItemIconUIController m_itemIconCtrl3;

	[AutoBind("./BgState", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_bgStateCtrl;

	[AutoBind("./EqualState", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_equalStateCtrl;

	[AutoBind("./ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemDummy1;

	[AutoBind("./ItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemDummy2;

	[AutoBind("./ItemDummy3", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_itemDummy3;

	[AutoBind("./NameText1", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_itemName1;

	[AutoBind("./NameText2", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_itemName2;

	[AutoBind("./NameText3", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_itemName3;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_itemIconCtrl1 = UIUtility.AttachCommonItemIconCtrl(m_itemDummy1.transform, _1: true, _1: false, OnItem1Click);
		m_itemIconCtrl2 = UIUtility.AttachCommonItemIconCtrl(m_itemDummy2.transform, _1: true, _1: false, OnItem2Click);
		m_itemIconCtrl3 = UIUtility.AttachCommonItemIconCtrl(m_itemDummy3.transform, _1: true, _1: false, OnItemClick);
	}

	public void UpdateItem(int _1, int _1)
	{
		ConfigDataCTriditionalStyleBufInfo configDataCTriditionalStyleBufInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleBufInfo(_1);
		if (configDataCTriditionalStyleBufInfo != null && configDataCTriditionalStyleBufInfo.PreBufList != null && configDataCTriditionalStyleBufInfo.PreBufList.Count >= 2)
		{
			int num = _1 % 4;
			string text = ((num != 0 && num != 3) ? "HaveBg" : "NoBg");
			m_bgStateCtrl.SetToUIStateExtra(text);
			int num2 = configDataCTriditionalStyleBufInfo.PreBufList.get_Item(0);
			int num3 = configDataCTriditionalStyleBufInfo.PreBufList.get_Item(1);
			ConfigDataCTriditionalStyleBufInfo configDataCTriditionalStyleBufInfo2 = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleBufInfo(num2);
			ConfigDataCTriditionalStyleBufInfo configDataCTriditionalStyleBufInfo3 = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleBufInfo(num3);
			int itemId = configDataCTriditionalStyleBufInfo.ItemId;
			int itemId2 = configDataCTriditionalStyleBufInfo2.ItemId;
			int itemId3 = configDataCTriditionalStyleBufInfo3.ItemId;
			bool flag = IsBufOrHighLevelInBag(configDataCTriditionalStyleBufInfo);
			bool flag2 = IsBufOrHighLevelInBag(configDataCTriditionalStyleBufInfo2);
			bool flag3 = IsBufOrHighLevelInBag(configDataCTriditionalStyleBufInfo3);
			m_item = ConfigDataLoader.Instance.GetConfigDataItemInfo(itemId);
			m_item1 = ConfigDataLoader.Instance.GetConfigDataItemInfo(itemId2);
			m_item2 = ConfigDataLoader.Instance.GetConfigDataItemInfo(itemId3);
			m_itemIconCtrl1.SetItemInfo(m_item1.ItemType, m_item1.ID, "", _1: false);
			m_itemIconCtrl2.SetItemInfo(m_item2.ItemType, m_item2.ID, "", _1: false);
			m_itemIconCtrl3.SetItemInfo(m_item.ItemType, m_item.ID, "", _1: false);
			m_itemName1.SetTextSafely(m_item1.ItemName);
			m_itemName2.SetTextSafely(m_item2.ItemName);
			m_itemName3.SetTextSafely(m_item.ItemName);
			m_equalStateCtrl.SetToUIStateExtra((flag2 & flag3) ? "Normal" : "Gray");
			if (flag2)
			{
				m_itemIconCtrl1.ShowNorState();
			}
			else
			{
				m_itemIconCtrl1.ShowGreyState();
			}
			if (flag3)
			{
				m_itemIconCtrl2.ShowNorState();
			}
			else
			{
				m_itemIconCtrl2.ShowGreyState();
			}
			if (flag)
			{
				m_itemIconCtrl3.ShowNorState();
			}
			else
			{
				m_itemIconCtrl3.ShowGreyState();
			}
		}
	}

	private bool IsBufOrHighLevelInBag(ConfigDataCTriditionalStyleBufInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (!Singleton<BattleManager>.HasInstance || Singleton<BattleManager>.Instance.mainBattle == null)
		{
			return true;
		}
		List<ConfigDataCTriditionalStyleBufInfo> list = Singleton<BattleManager>.Instance.mainBattle._0024Fad();
		if (list == null)
		{
			return false;
		}
		ConfigDataCTriditionalStyleBufGroupInfo configDataCTriditionalStyleBufGroupInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleBufGroupInfo(_1.BufGroupId);
		if (list.Contains(_1))
		{
			return true;
		}
		if (configDataCTriditionalStyleBufGroupInfo != null && configDataCTriditionalStyleBufGroupInfo.BufList != null && configDataCTriditionalStyleBufGroupInfo.BufList.Count > 0)
		{
			for (int i = configDataCTriditionalStyleBufGroupInfo.BufList.IndexOf(_1.ID); i < configDataCTriditionalStyleBufGroupInfo.BufList.Count; i++)
			{
				ConfigDataCTriditionalStyleBufInfo configDataCTriditionalStyleBufInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleBufInfo(configDataCTriditionalStyleBufGroupInfo.BufList.get_Item(i));
				if (configDataCTriditionalStyleBufInfo != null && list.Contains(configDataCTriditionalStyleBufInfo))
				{
					return true;
				}
			}
		}
		return false;
	}

	private void OnItem1Click(UIControllerBase _1)
	{
		CommonUITask.Instance.ShowItemDescView(m_item1.ItemType, m_item1.ID, m_itemDummy1.gameObject);
		CommonUITask.Instance.HideItemCount();
	}

	private void OnItem2Click(UIControllerBase _1)
	{
		CommonUITask.Instance.ShowItemDescView(m_item2.ItemType, m_item2.ID, m_itemDummy2.gameObject);
		CommonUITask.Instance.HideItemCount();
	}

	private void OnItemClick(UIControllerBase _1)
	{
		CommonUITask.Instance.ShowItemDescView(m_item.ItemType, m_item.ID, m_itemDummy3.gameObject);
		CommonUITask.Instance.HideItemCount();
	}
}
