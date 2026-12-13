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

public sealed class UnRealSeaCatalogueUICtrl_V3 : UIControllerBase
{
	public ConfigDataUnrealSeaInfo m_cfgItem;

	public List<UnRealSeaItemContainer_V3> mItems = new List<UnRealSeaItemContainer_V3>(10);

	private UnRealSeaItemContainer_V3 m_ItemContainerCtrl;

	private UnRealSeaUIController_V3 mRootCtrl;

	public const string s_strItemName = "CatItem";

	public EasyObjectPool m_itemPool;

	[AutoBind("./ListScrollView/Viewport/Content/ItemGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_ItemObj;

	[AutoBind("./ListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_Content;

	[AutoBind("./ListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_ListScroll;

	public ProjectUPlayerContext PlayerContext => GameManager.Instance.GetPlayerContext<ProjectUPlayerContext>();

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
						poolSize = 20,
						poolName = "CatItem",
						prefab = m_ItemObj
					}
				};
			}
		}
		if (m_itemPool != null)
		{
			m_itemPool.CreatePools();
			m_ItemObj.SetActiveSafely(_1: false);
			m_ItemObj.SetParent(m_itemPool.gameObject);
		}
		GameObjectUtility.AddControllerToGameObject<UnRealSeaItemContainer_V3>(m_ItemObj);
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

	public void Show(int _1 = 0)
	{
		ClearItem();
		List<ConfigDataUnrealSeaInfo> list = new List<ConfigDataUnrealSeaInfo>();
		for (int i = mRootCtrl.m_belongtask.m_Cfg.StartID; i <= mRootCtrl.m_belongtask.m_Cfg.EndID; i++)
		{
			list.Add(ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(i));
		}
		float num = 0f;
		float num2 = 0f;
		int _2 = 0;
		int num3 = -1;
		foreach (ConfigDataUnrealSeaInfo item in list)
		{
			if (PlayerContext.GamePlayer._0024yTD(mRootCtrl.m_belongtask.m_Cfg.ActivityID, item.ID, out _2))
			{
				num3 = item.ID;
				continue;
			}
			break;
		}
		foreach (ConfigDataUnrealSeaInfo item2 in list)
		{
			GameObject objectFromPool = m_itemPool.GetObjectFromPool("CatItem");
			UnRealSeaItemContainer_V3 unRealSeaItemContainer_V = objectFromPool.GetComponent<UnRealSeaItemContainer_V3>();
			if (unRealSeaItemContainer_V == null)
			{
				unRealSeaItemContainer_V = GameObjectUtility.AddControllerToGameObject<UnRealSeaItemContainer_V3>(objectFromPool);
			}
			unRealSeaItemContainer_V.mDetailCtrl.SetRootControl(mRootCtrl);
			mItems.Add(unRealSeaItemContainer_V);
			objectFromPool.transform.SetParent(m_Content.transform);
			unRealSeaItemContainer_V.m_ItemCtrl.onSelect = OnSelectItem;
			bool flag = item2.ID != _1;
			bool flag2 = PlayerContext.GamePlayer._0024yTD(mRootCtrl.m_belongtask.m_Cfg.ActivityID, item2.ID, out _2);
			bool flag3 = false;
			bool flag4 = false;
			if (item2.DialogSectionId > 0)
			{
				flag3 = (flag4 = PlayerContext.GamePlayer._0024xTD(item2.ID));
			}
			else
			{
				ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(item2.BattleSectionId);
				if (configDataUnrealSeaBattleSectionInfo != null)
				{
					bool flag5 = true;
					int num4 = 0;
					for (ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.StartLevel); configDataUnrealSeaLevelInfo != null; configDataUnrealSeaLevelInfo = ((configDataUnrealSeaLevelInfo.Next > configDataUnrealSeaLevelInfo.ID) ? ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaLevelInfo.Next) : null))
					{
						ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataUnrealSeaLevelInfo.BattleSceneId);
						if (configDataBattleSceneInfo == null)
						{
							break;
						}
						flag5 = PlayerContext.GamePlayer._0024WTD(configDataUnrealSeaLevelInfo.ID);
						bool flag6 = Enumerable.Count(configDataBattleSceneInfo.BattleAchievementIds) == 0 && !configDataUnrealSeaLevelInfo.LoopStage;
						if (num4 == 0)
						{
							if (flag6)
							{
								flag4 &= flag5;
							}
							else
							{
								num4++;
							}
						}
						if (num4 == 1)
						{
							if (!configDataUnrealSeaLevelInfo.LoopStage && !flag6)
							{
								if (flag5)
								{
									IEnumerable<int> source = PlayerContext.GamePlayer._0024ZTD(configDataUnrealSeaLevelInfo.ID);
									int num5 = 0;
									ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaLevelInfo.ID);
									if (configDataUnrealSeaLevelInfo2 != null)
									{
										ConfigDataBattleSceneInfo configDataBattleSceneInfo2 = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataUnrealSeaLevelInfo2.BattleSceneId);
										if (configDataBattleSceneInfo2 != null)
										{
											num5 = configDataBattleSceneInfo2.BattleAchievementIds.Count;
										}
									}
									flag3 = source.Count() >= num5;
								}
							}
							else
							{
								num4++;
							}
						}
					}
				}
			}
			if (num3 == item2.ID)
			{
				if (flag4)
				{
					num3 = -1;
				}
			}
			else if (num3 < 0)
			{
				num3 = item2.ID;
			}
			unRealSeaItemContainer_V.m_ItemCtrl.Show(item2, mItems.Count - 1, !flag2, flag3, flag4, num3 == item2.ID);
			unRealSeaItemContainer_V.SetExpand(!flag);
			if (!flag)
			{
				unRealSeaItemContainer_V.mDetailCtrl.Show(item2, mRootCtrl.m_belongtask.m_Cfg);
				m_cfgItem = item2;
				num = num2;
				num2 += unRealSeaItemContainer_V.m_fExpandWidth;
			}
			else
			{
				num2 += unRealSeaItemContainer_V.m_fCollapseWidth;
			}
		}
		num2 -= (m_ListScroll.transform as RectTransform).rect.width;
		float num6 = ((num == 0f || num2 == 0f) ? 0f : Mathf.Clamp01(num / num2));
		StartCoroutine(StartScrollFit(num6));
	}

	public void PlayShowUIState()
	{
		for (int i = 0; i < mItems.Count; i++)
		{
			mItems.get_Item(i).m_ItemCtrl.PlayShowState(0.1f * (float)i);
		}
	}

	public void OnSelectItem(ConfigDataUnrealSeaInfo _1)
	{
		int _2 = 0;
		int activityID = mRootCtrl.m_belongtask.m_Cfg.ActivityID;
		if (!PlayerContext.GamePlayer._0024yTD(activityID, _1.ID, out _2))
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = PlayerContext.GamePlayer._0024eTD(activityID);
			if (iLBOperationalActivityBase != null && _2 == 7310)
			{
				DateTime currServerTime = PlayerContext.GetCurrServerTime();
				DateTime dateTime = iLBOperationalActivityBase._0024FCe();
				if (_1.DaysSinceFuncOpen > 0)
				{
					DateTime dateTime2 = dateTime.AddDays(_1.DaysSinceFuncOpen);
					if (currServerTime.Date < dateTime2.Date)
					{
						int days = (dateTime2.Date - currServerTime.Date).Days;
						if (days > 0)
						{
							TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024KGb(StringTableId.StringTableId_ActivityUnLockAfterDays), days));
							return;
						}
					}
				}
			}
			TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
			return;
		}
		if (m_cfgItem == _1)
		{
			m_cfgItem = null;
		}
		else
		{
			m_cfgItem = _1;
		}
		_ = m_cfgItem;
		float num = 0f;
		float num2 = 0f;
		for (int i = 0; i < mItems.Count; i++)
		{
			if (mItems.get_Item(i).m_ItemCtrl.m_Cfg == m_cfgItem)
			{
				mItems.get_Item(i).SetExpand(_1: true);
				mItems.get_Item(i).mDetailCtrl.Show(m_cfgItem, mRootCtrl.m_belongtask.m_Cfg);
				num = num2;
				num2 += mItems.get_Item(i).m_fExpandWidth;
			}
			else
			{
				mItems.get_Item(i).SetExpand(_1: false);
				num2 += mItems.get_Item(i).m_fCollapseWidth;
			}
		}
		num2 -= (m_ListScroll.transform as RectTransform).rect.width;
		float num3 = ((num == 0f || num2 == 0f) ? 0f : Mathf.Clamp01(num / num2));
		StartCoroutine(StartScrollFit(num3));
	}

	private IEnumerator StartScrollFit(float _1)
	{
		yield return 1;
		DOTween.To(() => m_ListScroll.horizontalNormalizedPosition, (float horizontalNormalizedPosition) =>
		{
			m_ListScroll.horizontalNormalizedPosition = horizontalNormalizedPosition;
		}, _1, 0.4f).OnComplete(() =>
		{
		});
	}

	public void SetRootControl(UnRealSeaUIController_V3 _1)
	{
		mRootCtrl = _1;
	}

	public void UpdateState()
	{
		Show((m_cfgItem != null) ? m_cfgItem.ID : 0);
	}

	public void OnPlayIntroVideo()
	{
		ConfigDataUnrealSeaSetting cfg = mRootCtrl.m_belongtask.m_Cfg;
		ConfigDataCutInVideo configDataCutInVideo = ConfigDataLoader.Instance.GetConfigDataCutInVideo(cfg.Video);
		if (configDataCutInVideo != null)
		{
			CommonUITask.Instance.m_videoCtrl.StartPlayVideo(configDataCutInVideo, null);
		}
	}

	public void OnShop()
	{
		int? recycleStoreInstanceId = ConfigDataExchangeStoreHelper.GetRecycleStoreInstanceId(mRootCtrl.m_belongtask.m_Cfg.ActivityID);
		if (!recycleStoreInstanceId.HasValue)
		{
			Debug.LogError("ActivityStoreExchangeUITask storeId is null !");
			return;
		}
		ExchangeStore exchangeStore = GameStaticVar.gamePlayer._0024Urd(recycleStoreInstanceId.Value);
		if (exchangeStore == null)
		{
			int? num = recycleStoreInstanceId;
			Debug.LogError("ActivityStoreExchangeUITask storeInfo is null !!!" + num);
		}
		else
		{
			ActivityStoreExchangeUITask.StartTask(exchangeStore, mRootCtrl.m_belongtask.CurrentIntent);
		}
	}
}
