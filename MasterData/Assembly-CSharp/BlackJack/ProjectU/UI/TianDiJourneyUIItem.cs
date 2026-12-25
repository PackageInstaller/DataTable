using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using MarchingBytes;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class TianDiJourneyUIItem : ScrollItemBaseUIController
{
	public EasyObjectPool m_pool;

	[AutoBind("./ItemDummyup", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_upDummy;

	[AutoBind("./ItemDummyDown", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_downDummy;

	[AutoBind("./ImageUp", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_upArrow;

	[AutoBind("./ImageDown", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_downArrow;

	public void Init(EasyObjectPool p1)
	{
		base.Init(this);
		m_pool = p1;
		m_pool.EventOnPoolObjectCreated += OnPoolObjectCreated;
	}

	public void UpdateView(TianDiJourneyMilestoneItem p1)
	{
		if (m_upDummy.childCount > 0)
		{
			m_pool.ReturnObjectToPool(m_upDummy.GetChild(0).gameObject);
		}
		if (m_downDummy.childCount > 0)
		{
			m_pool.ReturnObjectToPool(m_downDummy.GetChild(0).gameObject);
		}
		m_upArrow.SetActiveSafely(p2: false);
		m_downArrow.SetActiveSafely(p2: false);
		if (p1 != null)
		{
			string p2 = TianDiJourneyItemPoolName.Type2PoolName(p1.MilestoneItemType);
			ConfigDataTianDiJourneyMilestoneTypeInfo configDataTianDiJourneyMilestoneTypeInfo = ConfigDataLoader.Instance.GetConfigDataTianDiJourneyMilestoneTypeInfo((int)p1.MilestoneItemType);
			m_upArrow.SetActiveSafely(configDataTianDiJourneyMilestoneTypeInfo.UILocation == 0);
			m_downArrow.SetActiveSafely(configDataTianDiJourneyMilestoneTypeInfo.UILocation != 0);
			GameObject objectFromPool = m_pool.GetObjectFromPool(p2);
			Transform parent = ((configDataTianDiJourneyMilestoneTypeInfo.UILocation == 0) ? m_upDummy : m_downDummy);
			objectFromPool.transform.SetParent(parent, worldPositionStays: false);
			objectFromPool.gameObject.transform.localScale = Vector3.one;
			objectFromPool.transform.localRotation = Quaternion.identity;
			objectFromPool.gameObject.transform.localPosition = Vector3.zero;
			objectFromPool.GetComponent<TianDiJourneyUIDetailItemBase>().UpdateView(p1);
		}
	}

	private void OnPoolObjectCreated(string p1, GameObject p2)
	{
		if (string.Compare(p1, "Item") != 0 && p2.GetComponent<TianDiJourneyUIDetailItemBase>() == null)
		{
			if (string.Compare(p1, "ItemDown") == 0)
			{
				GameObjectUtility.AddControllerToGameObject<TianDiJourneyItemGrowUp>(p2);
			}
			if (string.Compare(p1, "ItemDownName") == 0)
			{
				GameObjectUtility.AddControllerToGameObject<TianDiJourneyItemMingpai>(p2);
			}
			if (string.Compare(p1, "ItemUpActivity") == 0)
			{
				GameObjectUtility.AddControllerToGameObject<TianDiJourneyItemActivity>(p2);
			}
			if (string.Compare(p1, "ItemUpBaiChuan") == 0)
			{
				GameObjectUtility.AddControllerToGameObject<TianDiJourneyItemGDTribulationBoss>(p2);
			}
			if (string.Compare(p1, "ItemUpBaiChuanN") == 0)
			{
				GameObjectUtility.AddControllerToGameObject<TianDiJourneyItemGDTribulationChallenge>(p2);
			}
			if (string.Compare(p1, "ItemUpPeak") == 0)
			{
				GameObjectUtility.AddControllerToGameObject<TianDiJourneyItemArena>(p2);
			}
			if (string.Compare(p1, "ItemUpPeakRank") == 0)
			{
				GameObjectUtility.AddControllerToGameObject<TianDiJourneyItemArenaPick>(p2);
			}
			if (string.Compare(p1, "ItemSBV") == 0)
			{
				GameObjectUtility.AddControllerToGameObject<TianDiJourneyItemSBV>(p2);
			}
			if (string.Compare(p1, "ItemUpPlay") == 0)
			{
				GameObjectUtility.AddControllerToGameObject<TianDiJourneyItemPlay>(p2);
			}
			if (string.Compare(p1, "ItemSSMain") == 0)
			{
				GameObjectUtility.AddControllerToGameObject<TianDiJourneyItemPlayMain>(p2);
			}
			if (string.Compare(p1, "ItemUpPlayMain") == 0)
			{
				GameObjectUtility.AddControllerToGameObject<TianDiJourneyItemPlayMain>(p2);
			}
			if (string.Compare(p1, "ItemUpPlayerInfo") == 0)
			{
				GameObjectUtility.AddControllerToGameObject<TianDiJourneyItemPlayerInfo>(p2);
			}
			if (string.Compare(p1, "ItemUpXiaZhu") == 0)
			{
				GameObjectUtility.AddControllerToGameObject<TianDiJourneyItemXiaZhu>(p2);
			}
		}
	}
}
