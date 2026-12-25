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

public sealed class UnRealSeaCatalogueUICtrl : UIControllerBase
{
	public ConfigDataUnrealSeaInfo m_cfgItem;

	public List<UnRealSeaItemUICtrl> mItems = new List<UnRealSeaItemUICtrl>(10);

	private UnRealSeaDetailUICtrl_V2 mDetailCtrl;

	private UnRealSeaUIController mRootCtrl;

	public const string s_strItemName = "CatItem";

	public EasyObjectPool m_itemPool;

	[AutoBind("./ListScrollView/Viewport/Content/Item1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_ItemObj;

	[AutoBind("./ListScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_Content;

	[AutoBind("./ListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_ListScroll;

	[AutoBind("./ListScrollView/Viewport/Content/ListScrollView/ViewPort/DetailGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_DetailObj;

	[AutoBind("./ListScrollView/Viewport/Content/ListScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_goDetailObj;

	[AutoBind("./LeftCoverImage/PaiziImage/PanelMiddle/Button", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_btnIntroVideo;

	[AutoBind("./LeftCoverImage/PaiziImage/RedMark", AutoBindAttribute.InitState.NotInit, true)]
	public GameObject m_goRdMark;

	[AutoBind("./LeftCoverImage/PaiziImage/Button", AutoBindAttribute.InitState.NotInit, true)]
	public ButtonEx m_btnShop;

	[AutoBind("./LeftCoverImage/PaiziImage/PanelMiddle/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_txtName;

	[AutoBind("./LeftCoverImage/PaiziImage/PaiziImage2", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_storeGo;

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
			m_ItemObj.SetActiveSafely(p2: false);
			m_ItemObj.SetParent(m_itemPool.gameObject);
		}
		mDetailCtrl = GameObjectUtility.AddControllerToGameObject<UnRealSeaDetailUICtrl_V2>(m_DetailObj);
		mDetailCtrl.SetActiveSafely(p2: false);
		m_goDetailObj.SetActiveSafely(p2: false);
		m_btnIntroVideo.onClick.AddListener(OnPlayIntroVideo);
		if (m_btnShop != null)
		{
			m_btnShop.onClick.AddListener(OnShop);
		}
	}

	public void ClearItem()
	{
		if (mDetailCtrl != null)
		{
			mDetailCtrl.SetActiveSafely(p2: false);
		}
		m_goDetailObj.SetActiveSafely(p2: false);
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
		ConfigDataUnrealSeaSetting cfg = mRootCtrl.m_belongtask.m_Cfg;
		if (mDetailCtrl != null)
		{
			mDetailCtrl.Hide();
		}
		List<ConfigDataUnrealSeaInfo> list = new List<ConfigDataUnrealSeaInfo>();
		for (int i = cfg.StartID; i <= cfg.EndID; i++)
		{
			list.Add(ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(i));
		}
		m_txtName.text = ConfigDataUtils._0024Shb(cfg.NameStrKey);
		float num = 0f;
		float num2 = 0f;
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024XZD(cfg.ActivityID);
		bool p2 = iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024kke(GameStaticVar.playerContext.GetCurrServerTime());
		int p3 = 0;
		int num3 = -1;
		foreach (ConfigDataUnrealSeaInfo item in list)
		{
			if (PlayerContext.GamePlayer._0024Rae(cfg.ActivityID, item.ID, out p3))
			{
				num3 = item.ID;
				continue;
			}
			break;
		}
		foreach (ConfigDataUnrealSeaInfo item2 in list)
		{
			GameObject objectFromPool = m_itemPool.GetObjectFromPool("CatItem");
			UnRealSeaItemUICtrl unRealSeaItemUICtrl = objectFromPool.GetComponent<UnRealSeaItemUICtrl>();
			if (unRealSeaItemUICtrl == null)
			{
				unRealSeaItemUICtrl = GameObjectUtility.AddControllerToGameObject<UnRealSeaItemUICtrl>(objectFromPool);
			}
			mItems.Add(unRealSeaItemUICtrl);
			objectFromPool.transform.SetParent(m_Content.transform);
			unRealSeaItemUICtrl.onSelect = OnSelectItem;
			bool flag = item2.ID != p1;
			bool flag2 = PlayerContext.GamePlayer._0024Rae(cfg.ActivityID, item2.ID, out p3);
			bool p4 = false;
			bool flag3 = false;
			bool p5 = false;
			if (item2.DialogSectionId > 0)
			{
				p5 = (p4 = (flag3 = PlayerContext.GamePlayer._0024Qae(item2.ID)));
			}
			else
			{
				ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(item2.BattleSectionId);
				if (configDataUnrealSeaBattleSectionInfo != null)
				{
					ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.StartLevel);
					if (!PlayerContext.GamePlayer._0024qae(configDataUnrealSeaBattleSectionInfo.StartLevel))
					{
						p4 = (flag3 = false);
					}
					else
					{
						p5 = true;
						if (configDataUnrealSeaLevelInfo != null && configDataUnrealSeaLevelInfo.Next > 0)
						{
							if (!PlayerContext.GamePlayer._0024qae(configDataUnrealSeaLevelInfo.Next))
							{
								p4 = (flag3 = false);
							}
							else
							{
								IEnumerable<int> source = PlayerContext.GamePlayer._0024tae(configDataUnrealSeaLevelInfo.Next);
								int num4 = 0;
								ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaLevelInfo.Next);
								if (configDataUnrealSeaLevelInfo2 != null)
								{
									ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataUnrealSeaLevelInfo2.BattleSceneId);
									if (configDataBattleSceneInfo != null)
									{
										num4 = configDataBattleSceneInfo.BattleAchievementIds.Count;
									}
								}
								p4 = source.Count() >= num4;
								flag3 = true;
							}
						}
						else
						{
							flag3 = true;
							p4 = true;
						}
					}
				}
			}
			if (num3 == item2.ID)
			{
				if (flag3)
				{
					num3 = -1;
				}
			}
			else if (num3 < 0)
			{
				num3 = item2.ID;
			}
			unRealSeaItemUICtrl.Show(item2, !flag2, p4, flag3, num3 == item2.ID, p5, p2);
			unRealSeaItemUICtrl.SetCollapse(flag);
			if (!flag)
			{
				m_goDetailObj.SetActiveSafely(p2: true);
				mDetailCtrl.Show(item2, cfg);
				m_goDetailObj.transform.SetAsLastSibling();
				m_cfgItem = item2;
				num = num2;
				num2 += mDetailCtrl.GetComponent<LayoutElement>().preferredWidth;
				num2 += (unRealSeaItemUICtrl.transform as RectTransform).rect.width;
			}
			else
			{
				num2 += (unRealSeaItemUICtrl.transform as RectTransform).rect.width;
			}
		}
		num2 -= (m_ListScroll.transform as RectTransform).rect.width;
		m_ListScroll.horizontalNormalizedPosition = ((num == 0f || num2 == 0f) ? 0f : Mathf.Clamp01(num / num2));
		m_storeGo.SetActiveSafely(cfg.StoreID > 0);
		m_goRdMark.SetActiveSafely(cfg.StoreID > 0 && StrangeMazeUtil.HasExchangeNewGood(cfg.ActivityID));
		m_btnIntroVideo.SetActiveSafely(cfg.Video != 0);
	}

	public void PlayShowUIState()
	{
		for (int i = 0; i < mItems.Count; i++)
		{
			mItems.get_Item(i).PlayShowState(0.1f * (float)i);
		}
	}

	public void OnSelectItem(ConfigDataUnrealSeaInfo p1)
	{
		int p2 = 0;
		int activityID = mRootCtrl.m_belongtask.m_Cfg.ActivityID;
		if (!PlayerContext.GamePlayer._0024Rae(activityID, p1.ID, out p2))
		{
			ILBOperationalActivityBase iLBOperationalActivityBase = PlayerContext.GamePlayer._0024XZD(activityID);
			if (iLBOperationalActivityBase != null && p2 == 7310)
			{
				DateTime currServerTime = PlayerContext.GetCurrServerTime();
				DateTime dateTime = iLBOperationalActivityBase._0024Gke();
				if (p1.DaysSinceFuncOpen > 0)
				{
					DateTime p3 = dateTime.AddDays(p1.DaysSinceFuncOpen);
					p3 = GameStaticVar.gamePlayer._0024FJD(p3);
					if (currServerTime < p3)
					{
						TimeSpan timeSpan = p3 - currServerTime;
						if (timeSpan.Days > 0)
						{
							TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ActivityUnLockAfterDays), timeSpan.Days + 1));
						}
						else if (timeSpan.Hours > 0)
						{
							TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ActivityUnLockAfterTip), string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_XFormat_X_Hour), timeSpan.Hours)));
						}
						else
						{
							TipWindowUITask.ShowTipWindow(string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_ActivityUnLockAfterTip), string.Format(ConfigDataUtils._0024thb(StringTableId.StringTableId_Format_Minute), (timeSpan.Minutes <= 0) ? 1 : timeSpan.Minutes)));
						}
						return;
					}
				}
			}
			TipWindowUITask.ShowTipWindow(p2, TipWindowUITask.TipType.Normal);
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
		if (m_cfgItem == null)
		{
			mDetailCtrl.Hide();
			m_goDetailObj.SetActiveSafely(p2: false);
		}
		float num = 0f;
		float num2 = 0f;
		for (int i = 0; i < mItems.Count; i++)
		{
			if (mItems.get_Item(i).m_Cfg == m_cfgItem)
			{
				m_goDetailObj.SetActiveSafely(p2: true);
				mDetailCtrl.Show(m_cfgItem, mRootCtrl.m_belongtask.m_Cfg);
				m_goDetailObj.transform.SetSiblingIndex(i + 1);
				mItems.get_Item(i).SetCollapse(p1: false);
				num = num2;
				num2 += mDetailCtrl.GetComponent<LayoutElement>().preferredWidth;
				num2 += (mItems.get_Item(i).transform as RectTransform).rect.width;
			}
			else
			{
				mItems.get_Item(i).SetCollapse(p1: true);
				num2 += (mItems.get_Item(i).transform as RectTransform).rect.width;
			}
		}
		num2 -= (m_ListScroll.transform as RectTransform).rect.width;
		float p4 = ((num == 0f || num2 == 0f) ? 0f : Mathf.Clamp01(num / num2));
		StartCoroutine(StartScrollFit(p4));
	}

	private IEnumerator StartScrollFit(float p1)
	{
		yield return 1;
		DOTween.To(() => m_ListScroll.horizontalNormalizedPosition, (float horizontalNormalizedPosition) =>
		{
			m_ListScroll.horizontalNormalizedPosition = horizontalNormalizedPosition;
		}, p1, 0.4f).OnComplete(() =>
		{
		});
	}

	public void SetRootControl(UnRealSeaUIController p1)
	{
		mRootCtrl = p1;
		mDetailCtrl.SetRootControl(p1);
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
		ExchangeStore exchangeStore = GameStaticVar.gamePlayer._0024Axd(recycleStoreInstanceId.Value);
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
