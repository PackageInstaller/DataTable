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
		GameObject p = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath));
		p.SetActiveSafely(p2: false);
		m_relicItemPool.Setup(p, m_content);
		m_closeSelfUIWhenClickOut = gameObject.AddComponent<CloseSelfUIWhenClickOut>();
		m_closeSelfUIWhenClickOut.m_selfUIObjs.Add(m_bGImage.gameObject);
		m_closeSelfUIWhenClickOut.EventOnCloseUI += () =>
		{
			ShowMainUI(p1: false).Start();
		};
		m_dummyPool = new GameObjectPoolIns();
		m_dummyPool.Setup(m_itemDummy, m_content);
	}

	public static BattleXiYouRelicBagUIController Create(Transform p1)
	{
		GameObject p2 = UnityEngine.Object.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiYouJiUIPrefab_ABS/XiYouRelicItemPanel.prefab"), p1);
		p2.SetActiveSafely(p2: false);
		return GameObjectUtility.AddControllerToGameObject<BattleXiYouRelicBagUIController>(p2);
	}

	public UIProcess ShowMainUI(bool p1)
	{
		if (p1)
		{
			m_closeSelfUIWhenClickOut.OpenUI();
			m_scrollView.ScrollToTop();
		}
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainUIState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void RefreshUI()
	{
		RefreshRelicData();
		m_relicItemPool.Deactive();
		m_dummyPool.Deactive();
		foreach (KeyValuePair<int, List<XiyouRelicInfo>> item in m_relicDic)
		{
			if (item.Value.Count == 0 || item.Value.get_Item(0)._0024XNb().RelicsType != XiyouRelicsType.XiyouRelicsType_Normal)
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
			m_scrollView.SetActiveSafely(p2: false);
			m_noneNode.SetActiveSafely(p2: true);
		}
		else
		{
			m_scrollView.SetActiveSafely(p2: true);
			m_noneNode.SetActiveSafely(p2: false);
			HandleDummy(count);
		}
	}

	private void HandleDummy(int p1)
	{
		int num = 0;
		num = ((p1 >= 6) ? (3 - p1 % 3) : (6 - p1));
		for (int i = 0; i < num; i++)
		{
			m_dummyPool.Allocate(out var _);
		}
	}

	private void RefreshRelicData()
	{
		m_relicDic.Clear();
		foreach (XiyouRelicInfo item in BattleStaticVar.mainBattle._0024KWC())
		{
			if (m_relicDic.ContainsKey(item.m_id))
			{
				m_relicDic.get_Item(item.m_id).Add(item);
				continue;
			}
			m_relicDic.set_Item(item.m_id, new List<XiyouRelicInfo> { item });
		}
	}

	private void AllocAndRefreshRelicItem(XiyouRelicInfo p1, int p2)
	{
		ConfigDataXiyouRelicsInfo configDataXiyouRelicsInfo = ConfigDataLoader.Instance.GetConfigDataXiyouRelicsInfo(p1.m_id);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataXiyouRelicsInfo.ItemId);
		CommonItemIconUIController commonItemIconUIController = m_relicItemPool.Allocate(out var p3);
		if (p3)
		{
			commonItemIconUIController.Init();
			commonItemIconUIController.RegisterItemClickEvent((UIControllerBase uIControllerBase) =>
			{
				if (EventOnRelicItemClick != null)
				{
					EventOnRelicItemClick(p1);
				}
			});
		}
		if (p2 == 1)
		{
			commonItemIconUIController.SetItemInfo(configDataItemInfo.ItemType, configDataItemInfo.ID, "", p4: false);
		}
		else
		{
			commonItemIconUIController.SetItemInfo(configDataItemInfo.ItemType, configDataItemInfo.ID, p2.ToString());
		}
	}
}
