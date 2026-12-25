using System;
using BlackJack.BJFramework.Runtime.PlayerContext;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CaveRaidResultUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./FightInfoGroup/Kill/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_killText;

	[AutoBind("./FightInfoGroup/Wish/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_wishText;

	[AutoBind("./FightInfoGroup/GetTreasure/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_treasureText;

	[AutoBind("./FightInfoGroup/BuyTreasure/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_buyText;

	[AutoBind("./FightInfoGroup/GetGem/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_stoneText;

	[AutoBind("./FightInfoGroup/Die/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_deadText;

	[AutoBind("./ExchangeGroup/LingShi/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_stoneExText;

	[AutoBind("./ExchangeGroup/ShiZhiJing/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_crystalExText;

	[AutoBind("./ItemScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObjectPool m_pool;

	[AutoBind("./ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_continueBtn;

	[AutoBind("./Char", AutoBindAttribute.InitState.NotInit, false)]
	private FlatActorWrap m_actorWrap;

	[AutoBind("./Char/CharImg", AutoBindAttribute.InitState.NotInit, false)]
	private ImageActor m_imageActor;

	[AutoBind("./FightInfoGroup", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_fightGroupTrans;

	[AutoBind("./ExchangeGroup", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_exchangeGroupTrans;

	public Action actionOnCloseEnd;

	private bool m_canClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_pool.Init(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath), OnItemInit);
		m_continueBtn.onClick.AddListener(OnContinueBtnClicked);
		m_actorWrap.Init(m_imageActor);
	}

	public void UpdateView(bool p1)
	{
		ProjectUPlayerContext projectUPlayerContext = PlayerContextBase.GetInstance() as ProjectUPlayerContext;
		MountainSeasonStatisticsInfo mountainSeasonStatisticsInfo = projectUPlayerContext.GamePlayer._0024Nzd();
		m_killText.text = mountainSeasonStatisticsInfo.KillEnemyCount.ToString();
		m_wishText.text = projectUPlayerContext.GamePlayer._0024nzd().Count.ToString();
		m_treasureText.text = mountainSeasonStatisticsInfo.ArtifactKinds.ToString();
		m_buyText.text = mountainSeasonStatisticsInfo.ShopBuyTimes.ToString();
		m_stoneText.text = GetGotStonCount(mountainSeasonStatisticsInfo).ToString();
		m_deadText.text = mountainSeasonStatisticsInfo.CharDeadTimes.ToString();
		m_stoneExText.text = GetBeforeStoneCount(mountainSeasonStatisticsInfo).ToString();
		m_crystalExText.text = GetAfterCrystalCount(mountainSeasonStatisticsInfo).ToString();
		m_pool.ReleaseAll();
		for (int i = 0; i < mountainSeasonStatisticsInfo.GotRewards.Count; i++)
		{
			BagItem bagItem = mountainSeasonStatisticsInfo.GotRewards.get_Item(i);
			if (bagItem.ItemConfig != null && bagItem.ItemConfig.ItemType != ItemType.ItemType_MountainArtifact)
			{
				CommonItemIconUIController commonItemIconUIController = m_pool.FetchComponent<CommonItemIconUIController>();
				commonItemIconUIController.SetItemInfo(bagItem);
				commonItemIconUIController.RegisterDefaultItemClick();
			}
		}
		m_actorWrap.SetActor(100100000, EFlatActorRootType.CaveRaidResult);
		m_mainStateCtrl.SetToUIStateExtra("Show", p2: false, p3: true, (bool flag) =>
		{
			m_canClick = true;
		});
		if (!p1)
		{
			Invoke("HideStatisticInfo", 0.01f);
		}
	}

	private void HideStatisticInfo()
	{
		m_fightGroupTrans.SetActiveSafely(p2: false);
		m_exchangeGroupTrans.SetActiveSafely(p2: false);
	}

	private void OnItemInit(GameObjectPool.PoolObjHolder p1)
	{
		p1.AddComponent(GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(p1.obj));
	}

	private void OnContinueBtnClicked()
	{
		m_mainStateCtrl.SetToUIStateExtra("Close", p2: false, p3: true, (bool p1) =>
		{
			if (actionOnCloseEnd != null)
			{
				actionOnCloseEnd();
			}
		});
	}

	private int GetGotStonCount(MountainSeasonStatisticsInfo p1)
	{
		int num = 0;
		foreach (BagItem gotReward in p1.GotRewards)
		{
			if (gotReward.m_type == ItemType.ItemType_MountainArtifact)
			{
				ConfigDataMountainItemInfo configDataMountainItemInfo = ConfigDataLoader.Instance.GetConfigDataMountainItemInfo(gotReward.m_itemId);
				if (configDataMountainItemInfo != null && configDataMountainItemInfo.Type == MountainItemType.MountainItemType_Coin)
				{
					num += gotReward.m_count;
				}
			}
		}
		return num;
	}

	private int GetBeforeStoneCount(MountainSeasonStatisticsInfo p1)
	{
		int num = 0;
		foreach (ItemInfo beforeExchangeItem in p1.BeforeExchangeItems)
		{
			num += beforeExchangeItem.Count;
		}
		return num;
	}

	private int GetAfterCrystalCount(MountainSeasonStatisticsInfo p1)
	{
		int num = 0;
		foreach (BagItem afterExchangeItem in p1.AfterExchangeItems)
		{
			num += afterExchangeItem.m_count;
		}
		return num;
	}
}
