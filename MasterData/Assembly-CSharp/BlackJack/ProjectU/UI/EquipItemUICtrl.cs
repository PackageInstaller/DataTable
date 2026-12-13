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

	public void Initialize(Action<EquipItemUICtrl> _1)
	{
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_equiptItemResPath));
		PrefabControllerCreater.CreateAllControllers(gameObject);
		gameObject.transform.SetParent(ItemDummyRoot, worldPositionStays: false);
		EquipItemCtrl = gameObject.GetComponent<CharacterEquipmentItemUIController>();
		if (EquipItemCtrl == null)
		{
			EquipItemCtrl = GameObjectUtility.AddControllerToGameObject<CharacterEquipmentItemUIController>(gameObject);
		}
		ItemCallBack = _1;
		EquipItemCtrl.EventOnEquiptIconClick += OnClick;
		RedMark = ItemDummyRoot.Find("RedMark");
		RedMark.SetActiveSafely(_1: false);
		if (RedMark != null)
		{
			RedMark.SetAsLastSibling();
		}
	}

	public void SetEquip(CharacterEquipType _1, CharacterEquipInfo _1)
	{
		if (CharacterUtil.GetConfEquipRarityInfo(_1) != null)
		{
			_1._0024Qgb(out var _);
			CharacterUtil.GetCurSectionByRaraty(_1);
			EquipItemCtrl.ShowScrollInfo(_1);
		}
		EquipInfo = _1;
		EquipType = _1;
		RedMark.SetActiveSafely(CharacterUtil.HasAvailableEnchantItem(EquipInfo, _1));
	}

	public void Selected(bool _1)
	{
		EquipItemCtrl.ShowFrame(_1);
	}

	public void OnClick(CharacterEquipmentItemUIController _1)
	{
		ItemCallBack(this);
	}
}
