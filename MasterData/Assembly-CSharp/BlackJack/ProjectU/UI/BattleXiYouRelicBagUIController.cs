using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattleXiYouRelicBagUIController : UIControllerBase
{
	public Dictionary<int, List<XiyouRelicInfo>> m_relicDic = new Dictionary<int, List<XiyouRelicInfo>>();

	public GameObjectPool<CommonItemIconUIController> m_relicItemPool;

	public GameObjectPoolIns m_dummyPool;

	public CloseSelfUIWhenClickOut m_closeSelfUIWhenClickOut;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIState;

	[AutoBind("./MainRoot/Item1/ScrollView/Viewport/Content", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_content;

	[AutoBind("./XiYouItemInformationPanelDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_tipsPanelDummy;

	[AutoBind("./MainRoot/Item1/ScrollView", AutoBindAttribute.InitState.NotInit, false)]
	public ScrollRect m_scrollView;

	[AutoBind("./MainRoot/Item1/ScrollView/Viewport/Content/Dummy1", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_itemDummy;

	[AutoBind("./MainRoot/Background/BGImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_bGImage;

	[AutoBind("./MainRoot/Item1/None", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_noneNode;

	public const string m_resPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiYouJiUIPrefab_ABS/XiYouRelicItemPanel.prefab";

	public event Action<XiyouRelicInfo> EventOnRelicItemClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_relicItemPool = new GameObjectPool<CommonItemIconUIController>();
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath));
		gameObject.SetActiveSafely(_1: false);
		m_relicItemPool.Setup(gameObject, m_content);
		m_closeSelfUIWhenClickOut = base.gameObject.AddComponent<CloseSelfUIWhenClickOut>();
		m_closeSelfUIWhenClickOut.m_selfUIObjs.Add(m_bGImage.gameObject);
		m_closeSelfUIWhenClickOut.EventOnCloseUI += () =>
		{
			ShowMainUI(_1: false).Start();
		};
		m_dummyPool = new GameObjectPoolIns();
		m_dummyPool.Setup(m_itemDummy, m_content);
	}

	public static BattleXiYouRelicBagUIController Create(Transform _1)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiYouJiUIPrefab_ABS/XiYouRelicItemPanel.prefab"), _1);
		gameObject.SetActiveSafely(_1: false);
		return GameObjectUtility.AddControllerToGameObject<BattleXiYouRelicBagUIController>(gameObject);
	}

	public UIProcess ShowMainUI(bool _1)
	{
		if (_1)
		{
			m_closeSelfUIWhenClickOut.OpenUI();
			m_scrollView.ScrollToTop();
		}
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainUIState, _1 ? "Show" : "Close", false, true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void RefreshUI()
	{
		RefreshRelicData();
		m_relicItemPool.Deactive();
		m_dummyPool.Deactive();
		foreach (KeyValuePair<int, List<XiyouRelicInfo>> item in m_relicDic)
		{
			if (item.Value.Count == 0 || item.Value.get_Item(0)._0024onb().RelicsType != XiyouRelicsType.XiyouRelicsType_Normal)
			{
				continue;
			}
			if (XiYouRogueUIUtil.GetRelicTimeLimit(item.Key) == -1)
			{
				AllocAndRefreshRelicItem(item.Value.get_Item(0), item.Value.Count);
				continue;
			}
			foreach (XiyouRelicInfo item2 in item.Value)
			{
				AllocAndRefreshRelicItem(item2, 1);
			}
		}
		int count = m_relicItemPool.GetList().Count;
		if (count == 0)
		{
			m_scrollView.SetActiveSafely(_1: false);
			m_noneNode.SetActiveSafely(_1: true);
		}
		else
		{
			m_scrollView.SetActiveSafely(_1: true);
			m_noneNode.SetActiveSafely(_1: false);
			HandleDummy(count);
		}
	}

	private void HandleDummy(int _1)
	{
		int num = 0;
		num = ((_1 >= 6) ? (3 - _1 % 3) : (6 - _1));
		for (int i = 0; i < num; i++)
		{
			m_dummyPool.Allocate(out var _);
		}
	}

	private void RefreshRelicData()
	{
		m_relicDic.Clear();
		foreach (XiyouRelicInfo item in BattleStaticVar.mainBattle._0024HrC())
		{
			if (m_relicDic.ContainsKey(item.m_id))
			{
				m_relicDic.get_Item(item.m_id).Add(item);
				continue;
			}
			m_relicDic.set_Item(item.m_id, new List<XiyouRelicInfo> { item });
		}
	}

	private void AllocAndRefreshRelicItem(XiyouRelicInfo _1, int _1)
	{
		ConfigDataXiyouRelicsInfo configDataXiyouRelicsInfo = ConfigDataLoader.Instance.GetConfigDataXiyouRelicsInfo(_1.m_id);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataXiyouRelicsInfo.ItemId);
		CommonItemIconUIController commonItemIconUIController = m_relicItemPool.Allocate(out var _2);
		if (_2)
		{
			commonItemIconUIController.Init();
			commonItemIconUIController.RegisterItemClickEvent(delegate
			{
				if (EventOnRelicItemClick != null)
				{
					EventOnRelicItemClick(_1);
				}
			});
		}
		if (_1 == 1)
		{
			commonItemIconUIController.SetItemInfo(configDataItemInfo.ItemType, configDataItemInfo.ID, "", _1: false);
		}
		else
		{
			commonItemIconUIController.SetItemInfo(configDataItemInfo.ItemType, configDataItemInfo.ID, _1.ToString());
		}
	}
}
