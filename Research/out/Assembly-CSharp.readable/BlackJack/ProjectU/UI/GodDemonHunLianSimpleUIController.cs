using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class GodDemonHunLianSimpleUIController : UIControllerBase
{
	private List<GodDemonHunLianSlotActorSignUIController> m_attackSignList = new List<GodDemonHunLianSlotActorSignUIController>(3);

	private List<GodDemonHunLianSlotActorSignUIController> m_defendSignList = new List<GodDemonHunLianSlotActorSignUIController>(3);

	private GodDemonHunLianSlotRatioGroupController m_slotRatioCtrl;

	[AutoBind("./PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_propertyDummy;

	[AutoBind("./PropertyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_hunlianProperty;

	[AutoBind("./PropertyGroup/Attack/PropertyRoot", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_attackSignParent;

	[AutoBind("./PropertyGroup/Defense/PropertyRoot", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_defenseSignParent;

	public static GodDemonHunLianSimpleUIController Bind(Transform p1)
	{
		if (null == p1)
		{
			return null;
		}
		GodDemonHunLianSimpleUIController godDemonHunLianSimpleUIController = null;
		if (p1.childCount > 0)
		{
			godDemonHunLianSimpleUIController = p1.GetChild(0).GetComponent<GodDemonHunLianSimpleUIController>();
			if (null == godDemonHunLianSimpleUIController)
			{
				godDemonHunLianSimpleUIController = p1.GetComponentInChildren<GodDemonHunLianSimpleUIController>();
			}
		}
		if (null != godDemonHunLianSimpleUIController)
		{
			return godDemonHunLianSimpleUIController;
		}
		GameObject asset = AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/CommonPrefabNew_ABS/HunLianGroupSimpleUIPrefab.prefab");
		if (null == asset)
		{
			return null;
		}
		return GameObjectUtility.AddControllerToGameObject<GodDemonHunLianSimpleUIController>(GameObjectUtility.CloneGameObject(asset, p1));
	}

	protected override void OnBindFiledsCompleted()
	{
		m_slotRatioCtrl = GameObjectUtility.AddControllerToGameObject<GodDemonHunLianSlotRatioGroupController>(m_hunlianProperty.gameObject);
		for (int i = 0; i < m_attackSignParent.childCount; i++)
		{
			GodDemonHunLianSlotActorSignUIController item = GameObjectUtility.AddControllerToGameObject<GodDemonHunLianSlotActorSignUIController>(m_attackSignParent.GetChild(i).gameObject);
			m_attackSignList.Add(item);
		}
		for (int j = 0; j < m_defenseSignParent.childCount; j++)
		{
			GodDemonHunLianSlotActorSignUIController item2 = GameObjectUtility.AddControllerToGameObject<GodDemonHunLianSlotActorSignUIController>(m_defenseSignParent.GetChild(j).gameObject);
			m_defendSignList.Add(item2);
		}
	}

	public void UpdateView(CharSimpleInfo p1)
	{
		ActorSignCareerCtrl.SetInfo(p1, m_propertyDummy);
		if (p1 != null)
		{
			m_slotRatioCtrl.UpdateView(p1);
			int attackSlotAddCharNum = GodDemonUIUtil.GetAttackSlotAddCharNum(p1);
			ActorSign attackSlotAddSign = GodDemonUIUtil.GetAttackSlotAddSign(p1);
			for (int i = 0; i < m_attackSignList.Count; i++)
			{
				m_attackSignList.get_Item(i).UpdateView(attackSlotAddSign, i >= attackSlotAddCharNum);
			}
			int defenseSlotAddCharNum = GodDemonUIUtil.GetDefenseSlotAddCharNum(p1);
			ActorSign defenseSlotAddSign = GodDemonUIUtil.GetDefenseSlotAddSign(p1);
			for (int j = 0; j < m_defendSignList.Count; j++)
			{
				m_defendSignList.get_Item(j).UpdateView(defenseSlotAddSign, j >= defenseSlotAddCharNum);
			}
		}
	}

	public void UpdateView(StaticActor p1, List<int> p2 = null)
	{
		ActorSignCareerCtrl.SetInfo(p1, m_propertyDummy);
		if (p1 != null)
		{
			m_slotRatioCtrl.UpdateView(p1, p2);
			int attackSlotAddCharNum = GodDemonUIUtil.GetAttackSlotAddCharNum(p1);
			ActorSign attackSlotAddSign = GodDemonUIUtil.GetAttackSlotAddSign(p1);
			for (int i = 0; i < m_attackSignList.Count; i++)
			{
				m_attackSignList.get_Item(i).UpdateView(attackSlotAddSign, i >= attackSlotAddCharNum);
			}
			int defenseSlotAddCharNum = GodDemonUIUtil.GetDefenseSlotAddCharNum(p1);
			ActorSign defenseSlotAddSign = GodDemonUIUtil.GetDefenseSlotAddSign(p1);
			for (int j = 0; j < m_defendSignList.Count; j++)
			{
				m_defendSignList.get_Item(j).UpdateView(defenseSlotAddSign, j >= defenseSlotAddCharNum);
			}
		}
	}

	public void UpdateView(BattleActorChar p1, List<int> p2)
	{
		ActorSignCareerCtrl.SetInfo(p1, m_propertyDummy);
		if (p1 != null)
		{
			m_slotRatioCtrl.UpdateView(p1, p2);
			int attackSlotAddCharNum = GodDemonUIUtil.GetAttackSlotAddCharNum(p1);
			ActorSign attackSlotAddSign = GodDemonUIUtil.GetAttackSlotAddSign(p1);
			for (int i = 0; i < m_attackSignList.Count; i++)
			{
				m_attackSignList.get_Item(i).UpdateView(attackSlotAddSign, i >= attackSlotAddCharNum);
			}
			int defenseSlotAddCharNum = GodDemonUIUtil.GetDefenseSlotAddCharNum(p1);
			ActorSign defenseSlotAddSign = GodDemonUIUtil.GetDefenseSlotAddSign(p1);
			for (int j = 0; j < m_defendSignList.Count; j++)
			{
				m_defendSignList.get_Item(j).UpdateView(defenseSlotAddSign, j >= defenseSlotAddCharNum);
			}
		}
	}
}
