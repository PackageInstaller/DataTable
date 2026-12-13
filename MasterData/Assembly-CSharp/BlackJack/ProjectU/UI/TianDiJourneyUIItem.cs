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

	public void Init(EasyObjectPool _1)
	{
		base.Init(this);
		m_pool = _1;
		m_pool.EventOnPoolObjectCreated += OnPoolObjectCreated;
	}

	public void UpdateView(TianDiJourneyMilestoneItem _1)
	{
		if (m_upDummy.childCount > 0)
		{
			m_pool.ReturnObjectToPool(m_upDummy.GetChild(0).gameObject);
		}
		if (m_downDummy.childCount > 0)
		{
			m_pool.ReturnObjectToPool(m_downDummy.GetChild(0).gameObject);
		}
		m_upArrow.SetActiveSafely(_1: false);
		m_downArrow.SetActiveSafely(_1: false);
		if (_1 != null)
		{
			string text = TianDiJourneyItemPoolName.Type2PoolName(_1.MilestoneItemType);
			ConfigDataTianDiJourneyMilestoneTypeInfo configDataTianDiJourneyMilestoneTypeInfo = ConfigDataLoader.Instance.GetConfigDataTianDiJourneyMilestoneTypeInfo((int)_1.MilestoneItemType);
			m_upArrow.SetActiveSafely(configDataTianDiJourneyMilestoneTypeInfo.UILocation == 0);
			m_downArrow.SetActiveSafely(configDataTianDiJourneyMilestoneTypeInfo.UILocation != 0);
			GameObject objectFromPool = m_pool.GetObjectFromPool(text);
			Transform parent = ((configDataTianDiJourneyMilestoneTypeInfo.UILocation == 0) ? m_upDummy : m_downDummy);
			objectFromPool.transform.SetParent(parent, worldPositionStays: false);
			objectFromPool.gameObject.transform.localScale = Vector3.one;
			objectFromPool.transform.localRotation = Quaternion.identity;
			objectFromPool.gameObject.transform.localPosition = Vector3.zero;
			objectFromPool.GetComponent<TianDiJourneyUIDetailItemBase>().UpdateView(_1);
		}
	}

	private void OnPoolObjectCreated(string _1, GameObject _1)
	{
		if (string.Compare(_1, "Item") != 0 && _1.GetComponent<TianDiJourneyUIDetailItemBase>() == null)
		{
			if (string.Compare(_1, "ItemDown") == 0)
			{
				GameObjectUtility.AddControllerToGameObject<TianDiJourneyItemGrowUp>(_1);
			}
			if (string.Compare(_1, "ItemDownName") == 0)
			{
				GameObjectUtility.AddControllerToGameObject<TianDiJourneyItemMingpai>(_1);
			}
			if (string.Compare(_1, "ItemUpActivity") == 0)
			{
				GameObjectUtility.AddControllerToGameObject<TianDiJourneyItemActivity>(_1);
			}
			if (string.Compare(_1, "ItemUpBaiChuan") == 0)
			{
				GameObjectUtility.AddControllerToGameObject<TianDiJourneyItemGDTribulationBoss>(_1);
			}
			if (string.Compare(_1, "ItemUpBaiChuanN") == 0)
			{
				GameObjectUtility.AddControllerToGameObject<TianDiJourneyItemGDTribulationChallenge>(_1);
			}
			if (string.Compare(_1, "ItemUpPeak") == 0)
			{
				GameObjectUtility.AddControllerToGameObject<TianDiJourneyItemArena>(_1);
			}
			if (string.Compare(_1, "ItemUpPeakRank") == 0)
			{
				GameObjectUtility.AddControllerToGameObject<TianDiJourneyItemArenaPick>(_1);
			}
			if (string.Compare(_1, "ItemSBV") == 0)
			{
				GameObjectUtility.AddControllerToGameObject<TianDiJourneyItemSBV>(_1);
			}
			if (string.Compare(_1, "ItemUpPlay") == 0)
			{
				GameObjectUtility.AddControllerToGameObject<TianDiJourneyItemPlay>(_1);
			}
			if (string.Compare(_1, "ItemSSMain") == 0)
			{
				GameObjectUtility.AddControllerToGameObject<TianDiJourneyItemPlayMain>(_1);
			}
			if (string.Compare(_1, "ItemUpPlayMain") == 0)
			{
				GameObjectUtility.AddControllerToGameObject<TianDiJourneyItemPlayMain>(_1);
			}
			if (string.Compare(_1, "ItemUpPlayerInfo") == 0)
			{
				GameObjectUtility.AddControllerToGameObject<TianDiJourneyItemPlayerInfo>(_1);
			}
			if (string.Compare(_1, "ItemUpXiaZhu") == 0)
			{
				GameObjectUtility.AddControllerToGameObject<TianDiJourneyItemXiaZhu>(_1);
			}
		}
	}
}
