using System.Collections;
using System.Collections.Generic;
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

public class UnRealSeaCatalogueUICtrl_V5 : UIControllerBase
{
	public ConfigDataUnrealSeaInfo m_cfgItem;

	public List<UnRealSeaItemUICtrl> mItems = new List<UnRealSeaItemUICtrl>(10);

	private UnRealSeaDetailUICtrl_V5 mDetailCtrl;

	private UnRealSeaUIController_V5 mRootCtrl;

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
		mDetailCtrl = GameObjectUtility.AddControllerToGameObject<UnRealSeaDetailUICtrl_V5>(m_DetailObj);
		mDetailCtrl.SetActiveSafely(_1: false);
		m_goDetailObj.SetActiveSafely(_1: false);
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
			mDetailCtrl.SetActiveSafely(_1: false);
		}
		m_goDetailObj.SetActiveSafely(_1: false);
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
		if (mDetailCtrl != null)
		{
			mDetailCtrl.Hide();
		}
		List<ConfigDataUnrealSeaInfo> list = new List<ConfigDataUnrealSeaInfo>();
		for (int i = mRootCtrl.m_belongtask.m_Cfg.StartID; i <= mRootCtrl.m_belongtask.m_Cfg.EndID; i++)
		{
			list.Add(ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(i));
		}
		m_txtName.text = ConfigDataUtils._0024MGb(mRootCtrl.m_belongtask.m_Cfg.NameStrKey);
		float num = 0f;
		float num2 = 0f;
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024VYD(mRootCtrl.m_belongtask.m_Cfg.ActivityID);
		bool flag = iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024vIe(GameStaticVar.playerContext.GetCurrServerTime());
		int _2 = 0;
		int num3 = -1;
		foreach (ConfigDataUnrealSeaInfo item in list)
		{
			if (PlayerContext.GamePlayer._0024PzD(mRootCtrl.m_belongtask.m_Cfg.ActivityID, item.ID, out _2))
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
			bool flag2 = item2.ID != _1;
			bool flag3 = PlayerContext.GamePlayer._0024PzD(mRootCtrl.m_belongtask.m_Cfg.ActivityID, item2.ID, out _2);
			bool flag4 = false;
			bool flag5 = false;
			bool flag6 = false;
			if (item2.DialogSectionId > 0)
			{
				flag6 = (flag4 = (flag5 = PlayerContext.GamePlayer._0024OzD(item2.ID)));
			}
			else
			{
				ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(item2.BattleSectionId);
				if (configDataUnrealSeaBattleSectionInfo != null)
				{
					ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaBattleSectionInfo.StartLevel);
					if (!PlayerContext.GamePlayer._0024ozD(configDataUnrealSeaBattleSectionInfo.StartLevel))
					{
						flag4 = (flag5 = false);
					}
					else
					{
						flag6 = true;
						flag4 = true;
						flag5 = true;
						for (configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaLevelInfo.Next); configDataUnrealSeaLevelInfo != null; configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(configDataUnrealSeaLevelInfo.Next))
						{
							if (!PlayerContext.GamePlayer._0024ozD(configDataUnrealSeaLevelInfo.ID) && configDataUnrealSeaLevelInfo.ShowType == UnrealSeaLevelInfotShowType.UnrealSeaLevelInfotShowType_Scenario)
							{
								flag4 = (flag5 = false);
							}
						}
					}
				}
			}
			if (num3 == item2.ID)
			{
				if (flag5)
				{
					num3 = -1;
				}
			}
			else if (num3 < 0)
			{
				num3 = item2.ID;
			}
			unRealSeaItemUICtrl.Show(item2, !flag3, flag4, flag5, num3 == item2.ID, flag6, flag);
			unRealSeaItemUICtrl.SetCollapse(flag2);
			if (!flag2)
			{
				m_goDetailObj.SetActiveSafely(_1: true);
				mDetailCtrl.Show(item2, mRootCtrl.m_belongtask.m_Cfg);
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
		m_goRdMark.SetActiveSafely(StrangeMazeUtil.HasExchangeNewGood(mRootCtrl.m_belongtask.m_Cfg.ActivityID));
		m_btnIntroVideo.SetActiveSafely(mRootCtrl.m_belongtask.m_Cfg.Video != 0);
	}

	public void PlayShowUIState()
	{
		for (int i = 0; i < mItems.Count; i++)
		{
			mItems.get_Item(i).PlayShowState(0.1f * (float)i);
		}
	}

	public void OnSelectItem(ConfigDataUnrealSeaInfo _1)
	{
		int _2 = 0;
		int activityID = mRootCtrl.m_belongtask.m_Cfg.ActivityID;
		if (!PlayerContext.GamePlayer._0024PzD(activityID, _1.ID, out _2))
		{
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
		if (m_cfgItem == null)
		{
			mDetailCtrl.Hide();
			m_goDetailObj.SetActiveSafely(_1: false);
		}
		float num = 0f;
		float num2 = 0f;
		for (int i = 0; i < mItems.Count; i++)
		{
			if (mItems.get_Item(i).m_Cfg == m_cfgItem)
			{
				m_goDetailObj.SetActiveSafely(_1: true);
				mDetailCtrl.Show(m_cfgItem, mRootCtrl.m_belongtask.m_Cfg);
				m_goDetailObj.transform.SetSiblingIndex(i + 1);
				mItems.get_Item(i).SetCollapse(_1: false);
				num = num2;
				num2 += mDetailCtrl.GetComponent<LayoutElement>().preferredWidth;
				num2 += (mItems.get_Item(i).transform as RectTransform).rect.width;
			}
			else
			{
				mItems.get_Item(i).SetCollapse(_1: true);
				num2 += (mItems.get_Item(i).transform as RectTransform).rect.width;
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

	public void SetRootControl(UnRealSeaUIController_V5 _1)
	{
		mRootCtrl = _1;
		mDetailCtrl.SetRootControl(_1);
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
		ExchangeStore exchangeStore = GameStaticVar.gamePlayer._0024YVd(recycleStoreInstanceId.Value);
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
