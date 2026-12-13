using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class JiuRuTowerSweepUITask(string _1) : UITask(_1)
{
	private int m_curLevelId;

	private Dictionary<int, ItemInfo> m_itemInfoDic = new Dictionary<int, ItemInfo>();

	private Dictionary<int, List<int>> m_ItemUnlockDir = new Dictionary<int, List<int>>();

	private JiuruTowerType m_curTowerType;

	private JiuRuTowerSweepUIController m_mainCtrl;

	private const string ParamKey_TowerType = "TowerType";

	private const string ParamKey_LevelId = "LevelId";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "JiuRuTowerSweepUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/UnchartedPrefab_ABS/JiuRuTa/JiuRuTaRaidUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "JiuRuTowerSweepUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.JiuRuTowerSweepUIController"),
			m_ctrlName = "JiuRuTowerSweepUIController"
		}
	};

	public static string TaskName = "JiuRuTowerSweepUITask";

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(UIIntent _1, int _1, JiuruTowerType _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, TaskName);
		uIIntentReturnable.SetParam("LevelId", _1);
		uIIntentReturnable.SetParam("TowerType", _1);
		UIManager.Instance.StartUITask(uIIntentReturnable);
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnSweepItemClick -= OnItemSweepButtonClick;
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
		}
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as JiuRuTowerSweepUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.EventOnSweepItemClick += OnItemSweepButtonClick;
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine && !m_currPipeLineCtx.m_isTaskResume)
		{
			return;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		m_ItemUnlockDir.Clear();
		m_itemInfoDic.Clear();
		foreach (ConfigDataJiuruTowerLevelInfo item in JiuRuTowerUtil.GetTowerLevelInfoByTowerType(m_curTowerType))
		{
			foreach (ItemInfo item2 in JiuRuTowerUtil.GetSweepItemByLevelId(item.ID))
			{
				if (!m_ItemUnlockDir.ContainsKey(item2.ItemId))
				{
					dictionary.set_Item(item2.ItemId, item2.Count);
					m_ItemUnlockDir.set_Item(item2.ItemId, new List<int> { item.Level });
				}
				else if (dictionary.get_Item(item2.ItemId) < item2.Count)
				{
					dictionary.set_Item(item2.ItemId, item2.Count);
					m_ItemUnlockDir.get_Item(item2.ItemId).Add(item.Level);
				}
				m_itemInfoDic.set_Item(item2.ItemId, item2);
			}
		}
		ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruTowerLevelInfo(m_curLevelId);
		if (configDataJiuruTowerLevelInfo == null)
		{
			return;
		}
		foreach (ItemInfo item3 in JiuRuTowerUtil.GetSweepItemByLevelId(configDataJiuruTowerLevelInfo.ID))
		{
			m_itemInfoDic.set_Item(item3.ItemId, item3);
		}
	}

	protected override void UpdateView()
	{
		ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruTowerLevelInfo(m_curLevelId);
		m_mainCtrl.UpdatePanel(configDataJiuruTowerLevelInfo?.Level ?? 0, m_itemInfoDic, m_ItemUnlockDir, m_curTowerType);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	private void OnItemSweepButtonClick(UIControllerBase _1)
	{
		Debug.Log("JiuRuTowerSweepUITask.OnItemSweepButtonClick");
		JiuRuTowerSweepItemUIController jiuRuTowerSweepItemUIController = _1 as JiuRuTowerSweepItemUIController;
		if (jiuRuTowerSweepItemUIController == null)
		{
			return;
		}
		ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruTowerLevelInfo(m_curLevelId);
		if (configDataJiuruTowerLevelInfo == null)
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (int sweepDrop in configDataJiuruTowerLevelInfo.SweepDropList)
		{
			ItemInfo itemInfoByGroupId = JiuRuTowerUtil.GetItemInfoByGroupId(sweepDrop);
			if (itemInfoByGroupId != null)
			{
				list.Add(itemInfoByGroupId.ItemId);
			}
		}
		int num = list.IndexOf(jiuRuTowerSweepItemUIController.ItemId);
		if (!list.Contains(jiuRuTowerSweepItemUIController.ItemId))
		{
			return;
		}
		int _2 = 0;
		if (!m_playerContext.GamePlayer._0024NvD(m_curTowerType, num, out _2))
		{
			TryAddChallengeTimeOrShowErrorTip(_2);
			return;
		}
		JiuRuTowerUtil.SweepJiuRuTower(m_curTowerType, num, null, (int num2) =>
		{
			TryAddChallengeTimeOrShowErrorTip(num2, _1: false);
		}, () =>
		{
			StartUpdatePipeLine();
		});
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			Pause();
		});
	}

	private void TryAddChallengeTimeOrShowErrorTip(int _1, bool _1 = true)
	{
		if (_1 == 10042 && JiuRuTowerUtil.CanAddTime(m_curTowerType))
		{
			JiuRuTowerAddChallengeTimeUITask.StartUITask(m_curTowerType == JiuruTowerType.JiuruTowerType_Main, JiuRuTowerUITask.UpdatePipeline);
		}
		else if (_1)
		{
			CommonUtility.ShowErroCodesStringInfoAndSpecial(_1);
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_curTowerType = uIIntentCustom.GetStructParam<JiuruTowerType>("TowerType");
			m_curLevelId = uIIntentCustom.GetStructParam<int>("LevelId");
		}
	}
}
