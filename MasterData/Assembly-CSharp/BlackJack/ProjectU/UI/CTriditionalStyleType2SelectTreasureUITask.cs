using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class CTriditionalStyleType2SelectTreasureUITask(string p1) : UITask(typeof(CTriditionalStyleType2SelectTreasureUITask).Name)
{
	private static string ParamKey_EntryId = "EntryId";

	private CTriditionalStyleType2SelectTreasureUIController m_mainCtrl;

	private int m_entryId;

	private int m_levelId;

	private List<int> m_bufIdList = new List<int>();

	private int m_selectBufId;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "CTriditionalStyleType2SelectTreasureUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BaiJieWenDaoPrefab_ABS/ObtainTreasureUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "CTriditionalStyleType2SelectTreasureUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.CTriditionalStyleType2SelectTreasureUIController"),
			m_ctrlName = "CTriditionalStyleType2SelectTreasureUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static CTriditionalStyleType2SelectTreasureUITask StartUITask(UIIntent p1, int p2)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, typeof(CTriditionalStyleType2SelectTreasureUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_EntryId, p2);
		CTriditionalStyleType2SelectTreasureUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) as CTriditionalStyleType2SelectTreasureUITask;
		if (obj == null)
		{
			Debug.LogError("start CTriditionalStyleType2SelectTreasureUITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		RegisterNetEvent();
		InitPipeLineCtx(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitPipeLineCtx(p1);
		return base.OnResume(p1, p2);
	}

	public override bool OnNewIntent(UIIntent p1, Action<bool> p2)
	{
		return base.OnNewIntent(p1, p2);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", null);
			m_mainCtrl.SetButtonClickListener("m_fightButton", null);
			m_mainCtrl.SetButtonClickListener("m_charDetailButton", null);
			m_mainCtrl.SetButtonClickListener("m_treasureExplainButton", null);
			m_mainCtrl.EventOnTreasureItemClick -= OnTreasureItemClick;
		}
		UnRegisterNetEvent();
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as CTriditionalStyleType2SelectTreasureUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_backButton", OnBackButtonClick);
			m_mainCtrl.SetButtonClickListener("m_fightButton", OnFightButtonClick);
			m_mainCtrl.SetButtonClickListener("m_charDetailButton", OnHeroDetailButtonClick);
			m_mainCtrl.SetButtonClickListener("m_treasureExplainButton", OnTreasureExplainButtonClick);
			m_mainCtrl.EventOnTreasureItemClick += OnTreasureItemClick;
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
		ConfigDataCTriditionalStyleEntryInfo configDataCTriditionalStyleEntryInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleEntryInfo(m_entryId);
		ConfigDataCTriditionalStyleEntryExtInfo configDataCTriditionalStyleEntryExtInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleEntryExtInfo(m_entryId);
		if (configDataCTriditionalStyleEntryInfo == null)
		{
			return;
		}
		m_levelId = configDataCTriditionalStyleEntryInfo.LevelIds.GetValueSafely(0, 0);
		m_selectBufId = 0;
		m_bufIdList.Clear();
		List<int> list = new List<int>();
		ConfigDataCTriditionalStyleExtLevelInfo configDataCTriditionalStyleExtLevelInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleExtLevelInfo(m_levelId);
		if (configDataCTriditionalStyleExtLevelInfo != null)
		{
			foreach (int initSecretItem in configDataCTriditionalStyleExtLevelInfo.InitSecretItems)
			{
				if (ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleBufInfo(initSecretItem) != null)
				{
					list.Add(initSecretItem);
				}
			}
		}
		if (list.Count <= configDataCTriditionalStyleEntryExtInfo.InitBufCount)
		{
			m_bufIdList.AddRange(list);
			return;
		}
		List<int> randomElementsFisherYates = GetRandomElementsFisherYates(list, configDataCTriditionalStyleEntryExtInfo.InitBufCount);
		m_bufIdList.AddRange(randomElementsFisherYates.GetRange(0, configDataCTriditionalStyleEntryExtInfo.InitBufCount));
	}

	public static List<T> GetRandomElementsFisherYates<T>(List<T> p1, int p2)
	{
		if (p1 == null || p1.Count == 0)
		{
			return new List<T>();
		}
		if (p2 >= p1.Count)
		{
			return new List<T>(p1);
		}
		Random random = new Random();
		List<T> list = new List<T>(p1);
		List<T> list2 = new List<T>(p2);
		for (int i = 0; i < p2; i++)
		{
			int index = random.Next(i, list.Count);
			T value = list.get_Item(i);
			list.set_Item(i, list.get_Item(index));
			list.set_Item(index, value);
			list2.Add(list.get_Item(i));
		}
		return list2;
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			m_mainCtrl.UpdatePanel(m_entryId, m_bufIdList);
		}
		m_mainCtrl.UpdateSelectState(m_selectBufId);
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase p1)
	{
		Debug.Log("CTriditionalStyleType2SelectTreasureUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnFightButtonClick(UIControllerBase p1)
	{
		Debug.Log("CTriditionalStyleType2SelectTreasureUITask.OnFightButtonClick");
		int p2 = 0;
		if (!GameStaticVar.gamePlayer._0024fmD(m_entryId, m_levelId, m_selectBufId, out p2))
		{
			TipWindowUITask.ShowTipWindow(p2, TipWindowUITask.TipType.Normal);
			return;
		}
		new CTriditionalStyleStartBattleNetTask(m_entryId, m_levelId, m_selectBufId).Send((CTriditionalStyleStartBattleNetTask cTriditionalStyleStartBattleNetTask) =>
		{
			if (cTriditionalStyleStartBattleNetTask.Result == 0)
			{
				ConfigDataCTriditionalStyleLevelInfo configDataCTriditionalStyleLevelInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleLevelInfo(m_levelId);
				Singleton<BattleManager>.Instance.StartBattle(configDataCTriditionalStyleLevelInfo.BattleSceneId);
				UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(CTriditionalStyleType2UITask).Name);
				BattleStaticVar.PreIntent = ((uITaskBase != null && uITaskBase.CurrentIntent is UIIntentReturnable) ? (uITaskBase.CurrentIntent as UIIntentReturnable).PrevTaskIntent : null);
			}
		});
	}

	private void OnHeroDetailButtonClick(UIControllerBase p1)
	{
		CTriditionalStyleType2CharListUITask.StartUITask(m_entryId);
	}

	private void OnTreasureExplainButtonClick(UIControllerBase p1)
	{
		CTriditionalStyleType2BufExplainUITask.StartUITask(m_entryId);
	}

	private void OnTreasureItemClick(int p1)
	{
		if (m_selectBufId != p1)
		{
			m_selectBufId = p1;
			StartUpdatePipeLine();
		}
	}

	private void InitPipeLineCtx(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_entryId = uIIntentCustom.GetStructParam<int>(ParamKey_EntryId);
		}
	}

	private void RegisterNetEvent()
	{
	}

	private void UnRegisterNetEvent()
	{
	}
}
