using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class EquipItemUICtrl
{
	public Transform ItemDummyRoot;

	public Image EnchantImg;

	public GameObject EnchantRoot;

	public CharacterEquipmentItemUIController EquipItemCtrl;

	public CharacterEquipInfo EquipInfo;

	public CharacterEquipType EquipType;

	public Transform RedMark;

	private Action<EquipItemUICtrl> ItemCallBack;

	public void Initialize(Action<EquipItemUICtrl> p1)
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_equiptItemResPath));
		PrefabControllerCreater.CreateAllControllers(gameObject);
		gameObject.transform.SetParent(ItemDummyRoot, worldPositionStays: false);
		EquipItemCtrl = gameObject.GetComponent<CharacterEquipmentItemUIController>();
		if (EquipItemCtrl == null)
		{
			EquipItemCtrl = GameObjectUtility.AddControllerToGameObject<CharacterEquipmentItemUIController>(gameObject);
		}
		ItemCallBack = p1;
		EquipItemCtrl.EventOnEquiptIconClick += OnClick;
		RedMark = ItemDummyRoot.Find("RedMark");
		RedMark.SetActiveSafely(p2: false);
		if (RedMark != null)
		{
			RedMark.SetAsLastSibling();
		}
	}

	public void SetEquip(CharacterEquipType p1, CharacterEquipInfo p2)
	{
		if (CharacterUtil.GetConfEquipRarityInfo(p2) != null)
		{
			p2._0024WGb(out var _);
			CharacterUtil.GetCurSectionByRaraty(p2);
			EquipItemCtrl.ShowScrollInfo(p2);
		}
		EquipInfo = p2;
		EquipType = p1;
		RedMark.SetActiveSafely(CharacterUtil.HasAvailableEnchantItem(EquipInfo, p1));
	}

	public void Selected(bool p1)
	{
		EquipItemCtrl.ShowFrame(p1);
	}

	public void OnClick(CharacterEquipmentItemUIController p1)
	{
		ItemCallBack(this);
	}
}
