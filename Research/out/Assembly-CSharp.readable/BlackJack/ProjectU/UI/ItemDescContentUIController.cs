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

	public void ShowDescInfo(ItemType p1, int p2, GameObject p3, int p4 = 0)
	{
		m_mainItemDescCtrl.ShowDescInfo(p1, p2, p3, p4);
		m_nextItemDescCtrl.SetActiveSafely(p2: false);
		m_mainItemDescCtrl.ShowReturnBgImage(p1: false);
	}

	public void ShowSpecialDescInfo(string p1, string p2, string p3, int p4, GameObject p5, int p6, string p7, string p8)
	{
		m_mainItemDescCtrl.ShowSpecialDescInfo(p1, p2, p3, p4, p5, p6, p7, p8);
		m_nextItemDescCtrl.SetActiveSafely(p2: false);
		m_mainItemDescCtrl.ShowReturnBgImage(p1: false);
	}

	public void HideDesc()
	{
		m_mainItemDescCtrl.HideDesc();
		m_nextItemDescCtrl.HideDesc();
	}

	public void HideCount()
	{
		m_mainItemDescCtrl.m_countGroup.SetActiveSafely(p2: false);
		m_nextItemDescCtrl.m_countGroup.SetActiveSafely(p2: false);
	}

	public void ShowReturnBgImage(bool p1)
	{
		m_mainItemDescCtrl.ShowReturnBgImage(p1);
	}

	public void AddPointDescComponent()
	{
		m_mainItemDescCtrl.AddPointDescComponent();
	}

	public void SetUseBtn(bool p1, ItemDescUIController.EUseBtnState p2, Action p3)
	{
		m_mainItemDescCtrl.SetUseBtn(p1, p2, p3);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_mainItemDescCtrl = GameObjectUtility.AddControllerToGameObject<ItemDescUIController>(m_itemDescUIPrefab.gameObject);
		m_mainItemDescCtrl.EventOnLinkCb = OnEventMainLinkCb;
		m_nextItemDescCtrl = GameObjectUtility.AddControllerToGameObject<ItemDescUIController>(m_itemDescUIPrefab2.gameObject);
	}

	private void OnEventMainLinkCb(int p1, string p2, string p3)
	{
		int result2;
		if (p2.Equals("item"))
		{
			if (int.TryParse(p3, out var result) && ConfigDataLoader.Instance.GetConfigDataItemInfo(result) != null)
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(result);
				m_nextItemDescCtrl.ShowNextDesc(configDataItemInfo.ItemType, configDataItemInfo.ID, m_mainItemDescCtrl.GetBgTramsform().gameObject);
			}
		}
		else if (p2.Equals("JewelrySuitInfo") && int.TryParse(p3, out result2) && ConfigDataLoader.Instance.GetConfigDataJewelrySuitInfo(result2) != null)
		{
			EnchantmentTipUITask.StartUITask(result2);
		}
	}
}
