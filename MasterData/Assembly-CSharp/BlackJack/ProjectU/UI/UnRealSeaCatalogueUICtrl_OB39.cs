using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using DG.Tweening;
using MarchingBytes;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class UnRealSeaCatalogueUICtrl_OB39 : UIControllerBase
{
	private const string PoolName = "ItemGroupPool";

	public ConfigDataUnrealSeaInfo m_cfgItem;

	public List<UnRealSeaItemContainer_OB39> mItems = new List<UnRealSeaItemContainer_OB39>(10);

	public UnRealSeaUIController_OB39 m_RootCtrl;

	public EasyObjectPool m_itemPool;

	[AutoBind("./ListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_ListScroll;

	[AutoBind("./ListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public HorizontalLayoutGroup m_Content;

	[AutoBind("./ListScrollView/Viewport/Content/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_PrefabItem;

	public ProjectUPlayerContext PlayerContext
	{
		get
		{
			if (GameManager.Instance == null)
			{
				return null;
			}
			return GameManager.Instance.PlayerContext as ProjectUPlayerContext;
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		if (m_itemPool == null)
		{
			m_itemPool = gameObject.GetComponent<EasyObjectPool>();
			if (m_itemPool == null)
			{
				m_itemPool = gameObject.AddComponent<EasyObjectPool>();
				m_itemPool.poolInfo = new PoolInfo[1]
				{
					new PoolInfo
					{
						fixedSize = false,
						poolSize = 8,
						poolName = "ItemGroupPool",
						prefab = m_PrefabItem
					}
				};
			}
		}
		if (m_itemPool != null)
		{
			m_itemPool.CreatePools();
			m_PrefabItem.SetActiveSafely(p2: false);
			m_PrefabItem.SetParent(m_itemPool.gameObject);
		}
		GameObjectUtility.AddControllerToGameObject<UnRealSeaItemContainer_OB39>(m_PrefabItem);
	}

	private void OnDisable()
	{
		StopAllCoroutines();
	}

	public void SetRootControl(UnRealSeaUIController_OB39 p1)
	{
		m_RootCtrl = p1;
	}

	public void ClearItem()
	{
		for (int i = 0; i < mItems.Count; i++)
		{
			m_itemPool.ReturnObjectToPool(mItems.get_Item(i).gameObject);
		}
		mItems.Clear();
		m_cfgItem = null;
	}

	public void Show(int p1 = 0)
	{
		ClearItem();
		List<ConfigDataUnrealSeaInfo> list = new List<ConfigDataUnrealSeaInfo>();
		for (int i = m_RootCtrl.m_belongtask.m_Cfg.StartID; i <= m_RootCtrl.m_belongtask.m_Cfg.EndID; i++)
		{
			list.Add(ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(i));
		}
		int p2 = 0;
		int num = -1;
		foreach (ConfigDataUnrealSeaInfo item in list)
		{
			if (PlayerContext.GamePlayer._0024Rae(m_RootCtrl.m_belongtask.m_Cfg.ActivityID, item.ID, out p2))
			{
				num = item.ID;
				continue;
			}
			break;
		}
		float num2 = 0f;
		float num3 = 0f;
		UnRealSeaItemContainer_OB39 unRealSeaItemContainer_OB = null;
		foreach (ConfigDataUnrealSeaInfo item2 in list)
		{
			GameObject objectFromPool = m_itemPool.GetObjectFromPool("ItemGroupPool");
			objectFromPool.transform.SetParent(m_Content.transform);
			objectFromPool.transform.localPosition = Vector3.zero;
			objectFromPool.transform.localScale = Vector3.one;
			UnRealSeaItemContainer_OB39 unRealSeaItemContainer_OB2 = objectFromPool.GetComponent<UnRealSeaItemContainer_OB39>();
			if (unRealSeaItemContainer_OB2 == null)
			{
				unRealSeaItemContainer_OB2 = GameObjectUtility.AddControllerToGameObject<UnRealSeaItemContainer_OB39>(objectFromPool);
			}
			unRealSeaItemContainer_OB2.SetRootControl(m_RootCtrl);
			unRealSeaItemContainer_OB2.m_ItemCtrl.onSelect = OnSelectItem;
			mItems.Add(unRealSeaItemContainer_OB2);
			bool flag = item2.ID != p1;
			bool flag2 = PlayerContext.GamePlayer._0024Rae(m_RootCtrl.m_belongtask.m_Cfg.ActivityID, item2.ID, out p2);
			bool p3 = false;
			bool flag3 = true;
			if (item2.DialogSectionId > 0)
			{
				p3 = (flag3 = PlayerContext.GamePlayer._0024Qae(item2.ID));
			}
			else
			{
				ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(item2.BattleSectionId);
				if (configDataUnrealSeaBattleSectionInfo != null)
				{
					int num4 = 0;
					int num5 = 0;
					int num6 = 0;
					for (ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.StartLevel); configDataUnrealSeaLevelInfo != null; configDataUnrealSeaLevelInfo = ((configDataUnrealSeaLevelInfo.Next > configDataUnrealSeaLevelInfo.ID) ? ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaLevelInfo.Next) : null))
					{
						ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataUnrealSeaLevelInfo.BattleSceneId);
						if (configDataBattleSceneInfo == null)
						{
							break;
						}
						bool flag4 = PlayerContext.GamePlayer._0024qae(configDataUnrealSeaLevelInfo.ID);
						bool flag5 = configDataBattleSceneInfo.BattleAchievementIds.Count == 0 && !configDataUnrealSeaLevelInfo.LoopStage;
						bool flag6 = configDataBattleSceneInfo.BattleAchievementIds.Count > 0 && !configDataUnrealSeaLevelInfo.LoopStage;
						if (num4 == 0)
						{
							if (flag5)
							{
								flag3 &= flag4;
							}
							else
							{
								num4++;
							}
						}
						if (num4 == 1)
						{
							if (!flag6)
							{
								break;
							}
							flag3 &= flag4;
							num5 += configDataBattleSceneInfo.BattleAchievementIds.Count;
							if (flag4)
							{
								IEnumerable<int> enumerable = PlayerContext.GamePlayer._0024tae(configDataUnrealSeaLevelInfo.ID);
								if (enumerable != null)
								{
									num6 += enumerable.Count();
								}
							}
						}
					}
					p3 = flag3 && num6 >= num5;
				}
			}
			if (num == item2.ID)
			{
				if (flag3)
				{
					num = -1;
				}
			}
			else if (flag2 && num < 0)
			{
				num = item2.ID;
			}
			int activityID = m_RootCtrl.m_belongtask.m_Cfg.ActivityID;
			unRealSeaItemContainer_OB2.m_ItemCtrl.Show(activityID, item2, mItems.Count - 1, !flag2, p3, flag3, num == item2.ID);
			if (!flag)
			{
				unRealSeaItemContainer_OB2.mDetailCtrl.Show(item2, m_RootCtrl.m_belongtask.m_Cfg);
				unRealSeaItemContainer_OB = unRealSeaItemContainer_OB2;
				m_cfgItem = item2;
				num2 = num3;
				num3 += unRealSeaItemContainer_OB2.m_fExpandWidth;
			}
			else
			{
				unRealSeaItemContainer_OB2.SetExpand(p1: false);
				num3 += unRealSeaItemContainer_OB2.m_fCollapseWidth;
			}
		}
		m_RootCtrl.m_detailAnimator.Rebind();
		if (unRealSeaItemContainer_OB != null)
		{
			unRealSeaItemContainer_OB.SetExpand(p1: true);
		}
		num3 -= (m_ListScroll.transform as RectTransform).rect.width;
		float p4 = ((num2 == 0f || num3 == 0f) ? 0f : Mathf.Clamp01(num2 / num3));
		StartCoroutine(StartScrollFit(p4));
	}

	public void PlayShowUIState()
	{
		for (int i = 0; i < mItems.Count; i++)
		{
			mItems.get_Item(i).PlayShowState(0.1f * (float)i);
		}
	}

	public void UpdateState()
	{
		Show((m_cfgItem != null) ? m_cfgItem.ID : 0);
	}

	public void OnSelectItem(ConfigDataUnrealSeaInfo p1)
	{
		if (!CheckWhenItemSelect(p1))
		{
			return;
		}
		if (m_cfgItem == p1)
		{
			m_cfgItem = null;
		}
		else
		{
			m_cfgItem = p1;
		}
		float num = 0f;
		float num2 = 0f;
		UnRealSeaItemContainer_OB39 unRealSeaItemContainer_OB = null;
		for (int i = 0; i < mItems.Count; i++)
		{
			if (mItems.get_Item(i).m_ItemCtrl.m_Cfg == m_cfgItem)
			{
				mItems.get_Item(i).mDetailCtrl.Show(m_cfgItem, m_RootCtrl.m_belongtask.m_Cfg);
				unRealSeaItemContainer_OB = mItems.get_Item(i);
				num = num2;
				num2 += mItems.get_Item(i).m_fExpandWidth;
			}
			else
			{
				mItems.get_Item(i).SetExpand(p1: false);
				num2 += mItems.get_Item(i).m_fCollapseWidth;
			}
		}
		num2 -= (m_ListScroll.transform as RectTransform).rect.width;
		if (unRealSeaItemContainer_OB != null)
		{
			unRealSeaItemContainer_OB.SetExpand(p1: true);
			float p2 = ((num == 0f || num2 == 0f) ? 0f : Mathf.Clamp01(num / num2));
			StartCoroutine(StartScrollFit(p2));
		}
	}

	private IEnumerator StartScrollFit(float p1)
	{
		yield return null;
		DOTween.To(() => m_ListScroll.horizontalNormalizedPosition, (float horizontalNormalizedPosition) =>
		{
			m_ListScroll.horizontalNormalizedPosition = horizontalNormalizedPosition;
		}, p1, 0.4f);
	}

	private bool CheckWhenItemSelect(ConfigDataUnrealSeaInfo p1)
	{
		int activityID = m_RootCtrl.m_belongtask.m_Cfg.ActivityID;
		if (!PlayerContext.GamePlayer._0024Rae(activityID, p1.ID, out var p2))
		{
			if (p2 == 7310 && p1.DaysSinceFuncOpen > 0)
			{
				ILBOperationalActivityBase iLBOperationalActivityBase = PlayerContext.GamePlayer._0024XZD(activityID);
				if (iLBOperationalActivityBase != null)
				{
					DateTime currServerTime = PlayerContext.GetCurrServerTime();
					int days = (iLBOperationalActivityBase._0024Gke().AddDays(p1.DaysSinceFuncOpen).Date - currServerTime.Date).Days;
					if (days > 0)
					{
						TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ActivityUnLockAfterDays), days));
						return false;
					}
				}
			}
			TipWindowUITask.ShowTipWindow(p2, TipWindowUITask.TipType.Normal);
			return false;
		}
		return true;
	}
}
