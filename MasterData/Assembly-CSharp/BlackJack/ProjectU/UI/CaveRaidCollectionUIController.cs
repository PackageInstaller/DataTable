using System;
using System.Collections.Generic;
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

public class CaveRaidCollectionUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/ListScrollView1/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	private GameObjectPool m_pool;

	[AutoBind("./Detail/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	private Button m_closeBtn;

	public Action actionOnCloseEnd;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_closeBtn.onClick.AddListener(OnCloseBtnClicked);
		m_pool.Init(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath), OnItemInit);
	}

	public void UpdateView()
	{
		m_mainStateCtrl.SetToUIStateExtra("Show");
		MountainSeasonStatisticsInfo mountainSeasonStatisticsInfo = (PlayerContextBase.GetInstance() as ProjectUPlayerContext).GamePlayer._0024Lyd();
		m_pool.ReleaseAll();
		List<BagItem> list = new List<BagItem>();
		UIUtility.AddBagItemList(mountainSeasonStatisticsInfo.GotRewards, list);
		list.Sort((BagItem bagItem2, BagItem bagItem3) => bagItem2.m_itemId.CompareTo(bagItem3.m_itemId));
		for (int num = 0; num < list.Count; num++)
		{
			BagItem bagItem = list.get_Item(num);
			if (bagItem.m_type != ItemType.ItemType_MountainArtifact)
			{
				m_pool.FetchComponent<CommonItemIconUIController>().SetItemInfo(bagItem);
			}
		}
	}

	private void OnCloseBtnClicked()
	{
		m_mainStateCtrl.SetToUIStateExtra("Close", _1: false, _1: true, delegate
		{
			if (actionOnCloseEnd != null)
			{
				actionOnCloseEnd();
			}
		});
	}

	private void OnItemInit(GameObjectPool.PoolObjHolder _1)
	{
		CommonItemIconUIController commonItemIconUIController = GameObjectUtility.AddControllerToGameObject<CommonItemIconUIController>(_1.obj);
		commonItemIconUIController.RegisterDefaultItemClick();
		_1.AddComponent(commonItemIconUIController);
	}
}
