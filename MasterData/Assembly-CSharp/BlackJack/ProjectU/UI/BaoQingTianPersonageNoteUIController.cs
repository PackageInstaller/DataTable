using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BaoQingTianPersonageNoteUIController : UIControllerBase
{
	private List<int> m_readCharacterIdList;

	private List<int> m_characterIdList;

	private int m_curCharacterId;

	private const string m_personageItemPoolName = "CharacterItemPool";

	[AutoBind("./Right/Hero/Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_detailImage;

	[AutoBind("./Right/Title/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_detailNameText;

	[AutoBind("./Right/Scroll/ViewPort/Content/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_detailDescText;

	[AutoBind("./Left/ItemGroup/", AutoBindAttribute.InitState.NotInit, false)]
	public LoopVerticalScrollRect m_scrollRect;

	[AutoBind("./Left/ItemGroup/", AutoBindAttribute.InitState.NotInit, false)]
	public EasyObjectPool m_easyObjectPool;

	[AutoBind("./Left/ItemGroup/ViewPort/HeroItem", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_personageItemObj;

	public event Action<int> EventOnPersonageItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		GameObjectUtility.AddControllerToGameObject<ScrollItemBaseUIController>(m_personageItemObj);
		GameObjectUtility.AddControllerToGameObject<BaoQingTianPersonageItemUIController>(m_personageItemObj);
		m_easyObjectPool.GetPoolInfoByName("CharacterItemPool").prefab = m_personageItemObj;
		m_personageItemObj.SetActiveSafely(p2: false);
		m_easyObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_easyObjectPool.CreatePools();
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		if (!("CharacterItemPool" != p1))
		{
			p2.GetComponent<BaoQingTianPersonageItemUIController>().Init(OnItemFill, OnItemClick);
		}
	}

	private void OnItemFill(UIControllerBase p1)
	{
		BaoQingTianPersonageItemUIController baoQingTianPersonageItemUIController = p1 as BaoQingTianPersonageItemUIController;
		if (!(baoQingTianPersonageItemUIController == null))
		{
			baoQingTianPersonageItemUIController.UpdateItem(m_characterIdList.get_Item(baoQingTianPersonageItemUIController.ItemIndex), m_curCharacterId);
			baoQingTianPersonageItemUIController.UpdateRedMask(!m_readCharacterIdList.Contains(baoQingTianPersonageItemUIController.ConfigId));
		}
	}

	private void OnItemClick(UIControllerBase p1)
	{
		BaoQingTianPersonageItemUIController baoQingTianPersonageItemUIController = p1 as BaoQingTianPersonageItemUIController;
		if (!(baoQingTianPersonageItemUIController == null) && EventOnPersonageItemClick != null)
		{
			EventOnPersonageItemClick(baoQingTianPersonageItemUIController.ConfigId);
		}
	}

	public void UpdatePersonagePanel(List<int> p1, List<int> p2, bool p3)
	{
		m_readCharacterIdList = p2;
		m_characterIdList = p1;
		m_scrollRect.totalCount = p1.Count;
		m_scrollRect.RefillCells((!p3) ? m_scrollRect.StartItemIndex : 0, p3);
	}

	public void UpdateDetailPanel(int p1)
	{
		m_curCharacterId = p1;
		ConfigDataBaoQingTianCharacterInfo configDataBaoQingTianCharacterInfo = ConfigDataLoader.Instance.GetConfigDataBaoQingTianCharacterInfo(m_curCharacterId);
		ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataBaoQingTianCharacterInfo.CharacterID);
		m_detailImage.sprite = AssetUtility.GetSprite(configDataCharacterShowInfo.Head);
		m_detailNameText.text = ConfigDataUtils._0024Shb(configDataBaoQingTianCharacterInfo.CharacterNameStrKey);
		m_detailDescText.text = ConfigDataUtils._0024Shb(configDataBaoQingTianCharacterInfo.DescStrKey);
		BaoQingTianPersonageItemUIController[] componentsInChildren = m_scrollRect.content.GetComponentsInChildren<BaoQingTianPersonageItemUIController>();
		foreach (BaoQingTianPersonageItemUIController baoQingTianPersonageItemUIController in componentsInChildren)
		{
			if (baoQingTianPersonageItemUIController.ConfigId == p1)
			{
				baoQingTianPersonageItemUIController.UpdateRedMask(p1: false);
			}
		}
	}
}
