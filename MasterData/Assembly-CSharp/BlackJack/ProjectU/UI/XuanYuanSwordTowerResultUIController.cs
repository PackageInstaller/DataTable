using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Other;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class XuanYuanSwordTowerResultUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_closeBtn;

	[AutoBind("./DetailScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObjectPool m_itemGroupPool;

	[AutoBind("./BGGroup/LevelGroup/TitleText1/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_clearLevelText;

	[AutoBind("./DetailScrollView/Viewport/Content/UnLockLevelText/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_unlockLevelText;

	[AutoBind("./DetailScrollView/Viewport/Content/UnLockLevelText", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_unLockLevelRoot;

	[AutoBind("./Pools/SimplePool", AutoBindAttribute.InitState.NotInit, false)]
	private GameObjectPool m_simplePool;

	[AutoBind("./Pools/ItemPool", AutoBindAttribute.InitState.NotInit, false)]
	private GameObjectPool m_itemPool;

	[AutoBind("./Char", AutoBindAttribute.InitState.NotInit, false)]
	private FlatActorWrap m_actorWrap;

	[AutoBind("./Char/CharImg", AutoBindAttribute.InitState.NotInit, false)]
	private ImageActor m_charImg;

	public Action actionOnCloseBtnClicked;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_closeBtn.onClick.AddListener(OnCloseBtnClicked);
		m_itemGroupPool.Init(OnItemGroupInit);
		m_itemPool.Init(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath), OnItemInit);
		m_simplePool.Init(OnSimpleInit);
		m_actorWrap.Init(m_charImg);
	}

	public void UpdateView()
	{
		m_itemPool.ReleaseAll();
		m_simplePool.ReleaseAll();
		m_itemGroupPool.ReleaseAll();
		int lastUnlockDifficulty = XuanYuanSwordTowerClimbData.Instance.LastUnlockDifficulty;
		int curUnlockDifficulty = XuanYuanSwordTowerClimbData.Instance.CurUnlockDifficulty;
		int lastTalentPoint = XuanYuanSwordTowerClimbData.Instance.LastTalentPoint;
		int curTalentPoint = XuanYuanSwordTowerClimbData.Instance.CurTalentPoint;
		if (curUnlockDifficulty <= lastUnlockDifficulty)
		{
			m_unLockLevelRoot.SetActiveSafely(_1: false);
		}
		else
		{
			m_unlockLevelText.text = curUnlockDifficulty.ToString();
			m_unLockLevelRoot.SetActiveSafely(_1: true);
		}
		ClimbTowerSingleGameInfo lastGameInfo = XuanYuanSwordTowerClimbData.Instance.LastGameInfo;
		if (lastGameInfo != null)
		{
			m_clearLevelText.text = lastGameInfo.Difficulty.ToString();
			if (lastGameInfo.UsedLimitators.Count > 0)
			{
				XuanYuanSwordTowerResultItemGroupUIController xuanYuanSwordTowerResultItemGroupUIController = m_itemGroupPool.FetchComponent<XuanYuanSwordTowerResultItemGroupUIController>();
				xuanYuanSwordTowerResultItemGroupUIController.SetTitle(StringTableId.StringTableId_XuanYuanSwordResultLimiterTitle);
				xuanYuanSwordTowerResultItemGroupUIController.UpdateViewByLimiterList(lastGameInfo.UsedLimitators, m_simplePool);
			}
			if (lastGameInfo.TreasureCardInfos.Count > 0)
			{
				XuanYuanSwordTowerResultItemGroupUIController xuanYuanSwordTowerResultItemGroupUIController2 = m_itemGroupPool.FetchComponent<XuanYuanSwordTowerResultItemGroupUIController>();
				xuanYuanSwordTowerResultItemGroupUIController2.SetTitle(StringTableId.StringTableId_XuanYuanSwordResultTreasureTitle);
				xuanYuanSwordTowerResultItemGroupUIController2.UpdateViewByTreasureList(lastGameInfo.TreasureCardInfos, m_simplePool);
			}
			if (curTalentPoint > lastTalentPoint)
			{
				XuanYuanSwordTowerResultItemGroupUIController xuanYuanSwordTowerResultItemGroupUIController3 = m_itemGroupPool.FetchComponent<XuanYuanSwordTowerResultItemGroupUIController>();
				xuanYuanSwordTowerResultItemGroupUIController3.SetTitle(StringTableId.StringTableId_XuanYuanSwordResultTalentTitle);
				xuanYuanSwordTowerResultItemGroupUIController3.UpdateViewByTalentChange(curTalentPoint - lastTalentPoint, m_simplePool);
			}
			List<ItemInfo> itemInfoList = GetItemInfoList(lastGameInfo.TowerId, lastGameInfo.DisplayItems);
			if (itemInfoList.Count > 0)
			{
				XuanYuanSwordTowerResultItemGroupUIController xuanYuanSwordTowerResultItemGroupUIController4 = m_itemGroupPool.FetchComponent<XuanYuanSwordTowerResultItemGroupUIController>();
				xuanYuanSwordTowerResultItemGroupUIController4.SetTitle(StringTableId.StringTableId_XuanYuanSwordResultRewardTitle);
				xuanYuanSwordTowerResultItemGroupUIController4.UpdateViewByItemCountMap(itemInfoList, m_itemPool);
			}
		}
		m_actorWrap.SetActor(100100000, EFlatActorRootType.XuanYuanSwordResult);
	}

	public void PlayShow()
	{
		bool flag = XuanYuanSwordTowerClimbData.Instance.IsLastGameComplete();
		m_mainStateCtrl.SetToUIStateExtra(flag ? "ShowSuccess" : "ShowDefeat");
	}

	public void PlayClose(Action _1)
	{
		m_mainStateCtrl.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			if (_1 != null)
			{
				_1();
			}
		});
	}

	private void OnItemGroupInit(GameObjectPool.PoolObjHolder _1)
	{
		XuanYuanSwordTowerResultItemGroupUIController xuanYuanSwordTowerResultItemGroupUIController = GameObjectUtility.AddControllerToGameObject<XuanYuanSwordTowerResultItemGroupUIController>(_1.obj);
		_1.AddComponent(xuanYuanSwordTowerResultItemGroupUIController);
	}

	private void OnItemInit(GameObjectPool.PoolObjHolder _1)
	{
		CommonItemIconUIController commonItemIconUIController = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(_1.obj);
		commonItemIconUIController.RegisterDefaultItemClick();
		_1.AddComponent(commonItemIconUIController);
	}

	private void OnSimpleInit(GameObjectPool.PoolObjHolder _1)
	{
		XuanYuanSwordTowerResultItemUIController xuanYuanSwordTowerResultItemUIController = GameObjectUtility.AddControllerToGameObject<XuanYuanSwordTowerResultItemUIController>(_1.obj);
		_1.AddComponent(xuanYuanSwordTowerResultItemUIController);
	}

	private void OnCloseBtnClicked()
	{
		if (actionOnCloseBtnClicked != null)
		{
			actionOnCloseBtnClicked();
		}
	}

	private List<ItemInfo> GetItemInfoList(int _1, Dictionary<int, int> _1)
	{
		List<ItemInfo> list = new List<ItemInfo>();
		ConfigDataClimbTowerGameInfo configDataClimbTowerGameInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerGameInfo(_1);
		if (configDataClimbTowerGameInfo != null)
		{
			foreach (KeyValuePair<int, int> item2 in _1)
			{
				int key = item2.Key;
				int value = item2.Value;
				if (configDataClimbTowerGameInfo.DisplayItems.Contains(key))
				{
					ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(key);
					if (configDataItemInfo != null)
					{
						ItemInfo item = new ItemInfo
						{
							ItemId = key,
							ItemType = configDataItemInfo.ItemType,
							Count = value
						};
						list.Add(item);
					}
				}
			}
		}
		return list;
	}
}
