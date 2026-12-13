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
		m_personageItemObj.SetActiveSafely(_1: false);
		m_easyObjectPool.EventOnPoolObjectCreated += OnPoolObjectCreated;
		m_easyObjectPool.CreatePools();
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		if (!("CharacterItemPool" != _1))
		{
			_1.GetComponent<BaoQingTianPersonageItemUIController>().Init(OnItemFill, OnItemClick);
		}
	}

	private void OnItemFill(UIControllerBase _1)
	{
		BaoQingTianPersonageItemUIController baoQingTianPersonageItemUIController = _1 as BaoQingTianPersonageItemUIController;
		if (!(baoQingTianPersonageItemUIController == null))
		{
			baoQingTianPersonageItemUIController.UpdateItem(m_characterIdList.get_Item(baoQingTianPersonageItemUIController.ItemIndex), m_curCharacterId);
			baoQingTianPersonageItemUIController.UpdateRedMask(!m_readCharacterIdList.Contains(baoQingTianPersonageItemUIController.ConfigId));
		}
	}

	private void OnItemClick(UIControllerBase _1)
	{
		BaoQingTianPersonageItemUIController baoQingTianPersonageItemUIController = _1 as BaoQingTianPersonageItemUIController;
		if (!(baoQingTianPersonageItemUIController == null) && EventOnPersonageItemClick != null)
		{
			EventOnPersonageItemClick(baoQingTianPersonageItemUIController.ConfigId);
		}
	}

	public void UpdatePersonagePanel(List<int> _1, List<int> _1, bool _1)
	{
		m_readCharacterIdList = _1;
		m_characterIdList = _1;
		m_scrollRect.totalCount = _1.Count;
		m_scrollRect.RefillCells((!_1) ? m_scrollRect.StartItemIndex : 0, _1);
	}

	public void UpdateDetailPanel(int _1)
	{
		m_curCharacterId = _1;
		ConfigDataBaoQingTianCharacterInfo configDataBaoQingTianCharacterInfo = ConfigDataLoader.Instance.GetConfigDataBaoQingTianCharacterInfo(m_curCharacterId);
		ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataBaoQingTianCharacterInfo.CharacterID);
		m_detailImage.sprite = AssetUtility.GetSprite(configDataCharacterShowInfo.Head);
		m_detailNameText.text = ConfigDataUtils._0024kGb(configDataBaoQingTianCharacterInfo.CharacterNameStrKey);
		m_detailDescText.text = ConfigDataUtils._0024kGb(configDataBaoQingTianCharacterInfo.DescStrKey);
		BaoQingTianPersonageItemUIController[] componentsInChildren = m_scrollRect.content.GetComponentsInChildren<BaoQingTianPersonageItemUIController>();
		foreach (BaoQingTianPersonageItemUIController baoQingTianPersonageItemUIController in componentsInChildren)
		{
			if (baoQingTianPersonageItemUIController.ConfigId == _1)
			{
				baoQingTianPersonageItemUIController.UpdateRedMask(_1: false);
			}
		}
	}
}
