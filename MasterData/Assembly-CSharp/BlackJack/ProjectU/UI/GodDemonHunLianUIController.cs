using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class GodDemonHunLianUIController : UIControllerBase
{
	public Action<int, int> EventOnClickSlot;

	private int m_charId;

	private CharacterDetailDataType m_charType;

	private List<GodDemonHunLianSlotCharUIController> m_attackCharList = new List<GodDemonHunLianSlotCharUIController>(3);

	private List<GodDemonHunLianSlotCharUIController> m_defendCharList = new List<GodDemonHunLianSlotCharUIController>(3);

	private GodDemonHunLianSlotRatioGroupController m_slotRatioCtrl;

	[AutoBind("./PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_propertyDummy;

	[AutoBind("./Prefab/HeroItem", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_heroPrefab;

	[AutoBind("./HeroItmDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_upHero1Dummy;

	[AutoBind("./HeroItmDummy2", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_upHero2Dummy;

	[AutoBind("./HeroItmDummy3", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_upHero3Dummy;

	[AutoBind("./HeroItmDummy4", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_downHero1Dummy;

	[AutoBind("./HeroItmDummy5", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_downHero2Dummy;

	[AutoBind("./HeroItmDummy6", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_downHero3Dummy;

	[AutoBind("./PropertyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_hunlianProperty;

	public static GodDemonHunLianUIController Bind(Transform _1)
	{
		if (null == _1)
		{
			return null;
		}
		GodDemonHunLianUIController godDemonHunLianUIController = null;
		if (_1.childCount > 0)
		{
			godDemonHunLianUIController = _1.GetChild(0).GetComponent<GodDemonHunLianUIController>();
			if (null == godDemonHunLianUIController)
			{
				godDemonHunLianUIController = _1.GetComponentInChildren<GodDemonHunLianUIController>();
			}
		}
		if (null != godDemonHunLianUIController)
		{
			return godDemonHunLianUIController;
		}
		GameObject asset = AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefabNew_ABS/HunLianGroupUIPrefab.prefab");
		if (null == asset)
		{
			return null;
		}
		return GameObjectUtility.AddControllerToGameObject<GodDemonHunLianUIController>(GameObjectUtility.CloneGameObject(asset, _1));
	}

	protected override void OnBindFiledsCompleted()
	{
		m_slotRatioCtrl = GameObjectUtility.AddControllerToGameObject<GodDemonHunLianSlotRatioGroupController>(m_hunlianProperty.gameObject);
		m_attackCharList.Add(InstantSlotObj(m_upHero1Dummy));
		m_attackCharList.Add(InstantSlotObj(m_upHero2Dummy));
		m_attackCharList.Add(InstantSlotObj(m_upHero3Dummy));
		m_defendCharList.Add(InstantSlotObj(m_downHero1Dummy));
		m_defendCharList.Add(InstantSlotObj(m_downHero2Dummy));
		m_defendCharList.Add(InstantSlotObj(m_downHero3Dummy));
		for (int i = 0; i < m_attackCharList.Count; i++)
		{
			m_attackCharList.get_Item(i).EventOnSlotClick = ClickSlot;
		}
		for (int j = 0; j < m_defendCharList.Count; j++)
		{
			m_defendCharList.get_Item(j).EventOnSlotClick = ClickSlot;
		}
	}

	private GodDemonHunLianSlotCharUIController InstantSlotObj(Transform _1)
	{
		return GameObjectUtility.AddControllerToGameObject<GodDemonHunLianSlotCharUIController>(GameObjectUtility.CloneGameObject(m_heroPrefab, _1).gameObject);
	}

	public void UpdateView(StaticActor _1, CharacterDetailDataType _1, List<int> _1 = null)
	{
		ActorSignCareerCtrl.SetInfo(_1, m_propertyDummy);
		if (_1 != null)
		{
			m_charType = _1;
			m_charId = _1._0024QeC();
			m_slotRatioCtrl.UpdateView(_1, _1);
			List<int> list = _1._0024deC(_1: true);
			List<int> list2 = _1._0024deC(_1: false);
			UpdateSlotInfo(_1, list, list2);
		}
	}

	public void UpdateView(int _1)
	{
		ActorSignCareerCtrl.SetInfo(_1, m_propertyDummy);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		if (configDataCharacterInfo != null)
		{
			m_charType = CharacterDetailDataType.Normal;
			m_charId = _1;
			m_slotRatioCtrl.UpdateView(_1);
			ConfigDataCharacterBaseGodDemonInfo configDataCharacterBaseGodDemonInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseGodDemonInfo((int)configDataCharacterInfo.ActorSign);
			if (configDataCharacterBaseGodDemonInfo != null)
			{
				UpdateSlotInfo(null, configDataCharacterBaseGodDemonInfo.AttackLinkSlotIds, configDataCharacterBaseGodDemonInfo.DefendLinkSlotIds);
			}
		}
	}

	private void UpdateSlotInfo(StaticActor _1, List<int> _1, List<int> _1)
	{
		for (int i = 0; i < m_attackCharList.Count && i < _1.Count; i++)
		{
			GodDemonHunLianSlotCharUIController godDemonHunLianSlotCharUIController = m_attackCharList.get_Item(i);
			int num = _1.get_Item(i);
			int num2 = _1?._0024AeC(_1: true, num) ?? 0;
			StaticActor staticActor = ((num2 == 0) ? null : (CustomizedCharacterUIUtility.GetStaticActorPreview(m_charType, num2) as StaticActor));
			godDemonHunLianSlotCharUIController.UpdateView(_1, num, staticActor);
		}
		for (int j = 0; j < m_defendCharList.Count && j < _1.Count; j++)
		{
			GodDemonHunLianSlotCharUIController godDemonHunLianSlotCharUIController2 = m_defendCharList.get_Item(j);
			int num3 = _1.get_Item(j);
			int num4 = _1?._0024AeC(_1: false, num3) ?? 0;
			StaticActor staticActor2 = ((num4 == 0) ? null : (CustomizedCharacterUIUtility.GetStaticActorPreview(m_charType, num4) as StaticActor));
			godDemonHunLianSlotCharUIController2.UpdateView(_1, num3, staticActor2);
		}
	}

	private void ClickSlot(int _1)
	{
		if (EventOnClickSlot != null)
		{
			EventOnClickSlot(m_charId, _1);
		}
	}
}
