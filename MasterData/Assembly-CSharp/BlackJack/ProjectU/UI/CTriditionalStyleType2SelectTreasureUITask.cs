using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class CTriditionalStyleType2SelectTreasureUITask(string _1) : UITask(typeof(CTriditionalStyleType2SelectTreasureUITask).Name)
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

	public static CTriditionalStyleType2SelectTreasureUITask StartUITask(UIIntent _1, int _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(CTriditionalStyleType2SelectTreasureUITask).Name);
		uIIntentReturnable.SetParam(ParamKey_EntryId, _1);
		CTriditionalStyleType2SelectTreasureUITask obj = UIManager.Instance.StartUITask(uIIntentReturnable, true) as CTriditionalStyleType2SelectTreasureUITask;
		if (obj == null)
		{
			Debug.LogError("start CTriditionalStyleType2SelectTreasureUITask failed.");
		}
		return obj;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		RegisterNetEvent();
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
	}

	public override bool OnNewIntent(UIIntent _1, Action<bool> _1)
	{
		return base.OnNewIntent(_1, _1);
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

	public static List<T> GetRandomElementsFisherYates<T>(List<T> _1, int _1)
	{
		if (_1 == null || _1.Count == 0)
		{
			return new List<T>();
		}
		if (_1 >= _1.Count)
		{
			return new List<T>(_1);
		}
		Random random = new Random();
		List<T> list = new List<T>(_1);
		List<T> list2 = new List<T>(_1);
		for (int i = 0; i < _1; i++)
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
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
	}

	private void OnBackButtonClick(UIControllerBase _1)
	{
		Debug.Log("CTriditionalStyleType2SelectTreasureUITask.OnBackButtonClick");
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			ReturnPrevUITask();
			Pause();
		});
	}

	private void OnFightButtonClick(UIControllerBase _1)
	{
		Debug.Log("CTriditionalStyleType2SelectTreasureUITask.OnFightButtonClick");
		int _2 = 0;
		if (!GameStaticVar.gamePlayer._0024EgD(m_entryId, m_levelId, m_selectBufId, out _2))
		{
			TipWindowUITask.ShowTipWindow(_2, TipWindowUITask.TipType.Normal);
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

	private void OnHeroDetailButtonClick(UIControllerBase _1)
	{
		CTriditionalStyleType2CharListUITask.StartUITask(m_entryId);
	}

	private void OnTreasureExplainButtonClick(UIControllerBase _1)
	{
		CTriditionalStyleType2BufExplainUITask.StartUITask(m_entryId);
	}

	private void OnTreasureItemClick(int _1)
	{
		if (m_selectBufId != _1)
		{
			m_selectBufId = _1;
			StartUpdatePipeLine();
		}
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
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
