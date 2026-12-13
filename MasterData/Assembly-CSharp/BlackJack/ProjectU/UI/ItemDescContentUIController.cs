using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class ItemDescContentUIController : UIControllerBase
{
	private ItemDescUIController m_mainItemDescCtrl;

	private ItemDescUIController m_nextItemDescCtrl;

	[AutoBind("./ItemDescUIPrefab", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_itemDescUIPrefab;

	[AutoBind("./ItemDescUIPrefab2", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_itemDescUIPrefab2;

	public void ShowDescInfo(ItemType _1, int _1, GameObject _1, int _1 = 0)
	{
		m_mainItemDescCtrl.ShowDescInfo(_1, _1, _1, _1);
		m_nextItemDescCtrl.SetActiveSafely(_1: false);
		m_mainItemDescCtrl.ShowReturnBgImage(_1: false);
	}

	public void ShowSpecialDescInfo(string _1, string _1, string _1, int _1, GameObject _1, int _1, string _1, string _1)
	{
		m_mainItemDescCtrl.ShowSpecialDescInfo(_1, _1, _1, _1, _1, _1, _1, _1);
		m_nextItemDescCtrl.SetActiveSafely(_1: false);
		m_mainItemDescCtrl.ShowReturnBgImage(_1: false);
	}

	public void HideDesc()
	{
		m_mainItemDescCtrl.HideDesc();
		m_nextItemDescCtrl.HideDesc();
	}

	public void HideCount()
	{
		m_mainItemDescCtrl.m_countGroup.SetActiveSafely(_1: false);
		m_nextItemDescCtrl.m_countGroup.SetActiveSafely(_1: false);
	}

	public void ShowReturnBgImage(bool _1)
	{
		m_mainItemDescCtrl.ShowReturnBgImage(_1);
	}

	public void AddPointDescComponent()
	{
		m_mainItemDescCtrl.AddPointDescComponent();
	}

	public void SetUseBtn(bool _1, ItemDescUIController.EUseBtnState _1, Action _1)
	{
		m_mainItemDescCtrl.SetUseBtn(_1, _1, _1);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_mainItemDescCtrl = GameObjectUtility.AddControllerToGameObject<ItemDescUIController>(m_itemDescUIPrefab.gameObject);
		m_mainItemDescCtrl.EventOnLinkCb = OnEventMainLinkCb;
		m_nextItemDescCtrl = GameObjectUtility.AddControllerToGameObject<ItemDescUIController>(m_itemDescUIPrefab2.gameObject);
	}

	private void OnEventMainLinkCb(int _1, string _1, string _1)
	{
		int result2;
		if (_1.Equals("item"))
		{
			if (int.TryParse(_1, out var result) && ConfigDataLoader.Instance.GetConfigDataItemInfo(result) != null)
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(result);
				m_nextItemDescCtrl.ShowNextDesc(configDataItemInfo.ItemType, configDataItemInfo.ID, m_mainItemDescCtrl.GetBgTramsform().gameObject);
			}
		}
		else if (_1.Equals("JewelrySuitInfo") && int.TryParse(_1, out result2) && ConfigDataLoader.Instance.GetConfigDataJewelrySuitInfo(result2) != null)
		{
			EnchantmentTipUITask.StartUITask(result2);
		}
	}
}
