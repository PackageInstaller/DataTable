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

	public static GodDemonHunLianUIController Bind(Transform p1)
	{
		if (null == p1)
		{
			return null;
		}
		GodDemonHunLianUIController godDemonHunLianUIController = null;
		if (p1.childCount > 0)
		{
			godDemonHunLianUIController = p1.GetChild(0).GetComponent<GodDemonHunLianUIController>();
			if (null == godDemonHunLianUIController)
			{
				godDemonHunLianUIController = p1.GetComponentInChildren<GodDemonHunLianUIController>();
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
		return GameObjectUtility.AddControllerToGameObject<GodDemonHunLianUIController>(GameObjectUtility.CloneGameObject(asset, p1));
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

	private GodDemonHunLianSlotCharUIController InstantSlotObj(Transform p1)
	{
		return GameObjectUtility.AddControllerToGameObject<GodDemonHunLianSlotCharUIController>(GameObjectUtility.CloneGameObject(m_heroPrefab, p1).gameObject);
	}

	public void UpdateView(StaticActor p1, CharacterDetailDataType p2, List<int> p3 = null)
	{
		ActorSignCareerCtrl.SetInfo(p1, m_propertyDummy);
		if (p1 != null)
		{
			m_charType = p2;
			m_charId = p1._0024IJC();
			m_slotRatioCtrl.UpdateView(p1, p3);
			List<int> p4 = p1._0024UjC(p1: true);
			List<int> p5 = p1._0024UjC(p1: false);
			UpdateSlotInfo(p1, p4, p5);
		}
	}

	public void UpdateView(int p1)
	{
		ActorSignCareerCtrl.SetInfo(p1, m_propertyDummy);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
		if (configDataCharacterInfo != null)
		{
			m_charType = CharacterDetailDataType.Normal;
			m_charId = p1;
			m_slotRatioCtrl.UpdateView(p1);
			ConfigDataCharacterBaseGodDemonInfo configDataCharacterBaseGodDemonInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseGodDemonInfo((int)configDataCharacterInfo.ActorSign);
			if (configDataCharacterBaseGodDemonInfo != null)
			{
				UpdateSlotInfo(null, configDataCharacterBaseGodDemonInfo.AttackLinkSlotIds, configDataCharacterBaseGodDemonInfo.DefendLinkSlotIds);
			}
		}
	}

	private void UpdateSlotInfo(StaticActor p1, List<int> p2, List<int> p3)
	{
		for (int i = 0; i < m_attackCharList.Count && i < p2.Count; i++)
		{
			GodDemonHunLianSlotCharUIController godDemonHunLianSlotCharUIController = m_attackCharList.get_Item(i);
			int p4 = p2.get_Item(i);
			int num = p1?._0024sjC(p1: true, p4) ?? 0;
			StaticActor p5 = ((num == 0) ? null : (CustomizedCharacterUIUtility.GetStaticActorPreview(m_charType, num) as StaticActor));
			godDemonHunLianSlotCharUIController.UpdateView(p1, p4, p5);
		}
		for (int j = 0; j < m_defendCharList.Count && j < p3.Count; j++)
		{
			GodDemonHunLianSlotCharUIController godDemonHunLianSlotCharUIController2 = m_defendCharList.get_Item(j);
			int p6 = p3.get_Item(j);
			int num2 = p1?._0024sjC(p1: false, p6) ?? 0;
			StaticActor p7 = ((num2 == 0) ? null : (CustomizedCharacterUIUtility.GetStaticActorPreview(m_charType, num2) as StaticActor));
			godDemonHunLianSlotCharUIController2.UpdateView(p1, p6, p7);
		}
	}

	private void ClickSlot(int p1)
	{
		if (EventOnClickSlot != null)
		{
			EventOnClickSlot(m_charId, p1);
		}
	}
}
