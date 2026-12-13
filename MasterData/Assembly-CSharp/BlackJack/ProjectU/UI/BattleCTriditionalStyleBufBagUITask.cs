using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;

namespace BlackJack.ProjectU.UI;

public class BattleCTriditionalStyleBufBagUITask(string _1) : UITask(typeof(BattleCTriditionalStyleBufBagUITask).Name)
{
	private List<int> m_bufIds = new List<int>();

	private BattleCTriditionalStyleBufBagUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "BattleCTriditionalStyleBufBagUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SanGuoPrefab_ABS/SanGuoDengJiPanelUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "BattleCTriditionalStyleBufBagUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.BattleCTriditionalStyleBufBagUIController"),
			m_ctrlName = "BattleCTriditionalStyleBufBagUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartTask(UIIntent _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(BattleCTriditionalStyleBufBagUITask).Name);
		UIManager.Instance.StartUITask(uIIntentReturnable);
	}

	public static int GetRelateBufId(List<int> _1, int _1)
	{
		return 0;
	}

	public static string GetBufStateName(int _1)
	{
		ConfigDataCTriditionalStyleBufInfo configDataCTriditionalStyleBufInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleBufInfo(_1);
		if (configDataCTriditionalStyleBufInfo == null)
		{
			return "Mi";
		}
		if (configDataCTriditionalStyleBufInfo.TagType == CTriditionalStyleBufTagType.CTriditionalStyleBufTagType_Weapon)
		{
			return "Wu";
		}
		if (configDataCTriditionalStyleBufInfo.TagType == CTriditionalStyleBufTagType.CTriditionalStyleBufTagType_HighLevel)
		{
			return "Gao";
		}
		if (configDataCTriditionalStyleBufInfo.TagType == CTriditionalStyleBufTagType.CTriditionalStyleBufTagType_Te)
		{
			return "Te";
		}
		return "Mi";
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		if (!BattleStaticVar.isOnlineBattle)
		{
			Singleton<BattleManager>.Instance.PauseProcess(ProcessHandlerState.EPauseId.BattleMenu);
		}
		InitPipeLineCtx(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		if (!BattleStaticVar.isOnlineBattle)
		{
			Singleton<BattleManager>.Instance.PauseProcess(ProcessHandlerState.EPauseId.BattleMenu);
		}
		InitPipeLineCtx(_1);
		return base.OnResume(_1, _1);
	}

	protected override void OnPause()
	{
		if (!BattleStaticVar.isOnlineBattle)
		{
			Singleton<BattleManager>.Instance.ResumeProcess(ProcessHandlerState.EPauseId.BattleMenu);
		}
		base.OnPause();
	}

	protected override void OnStop()
	{
		if (!BattleStaticVar.isOnlineBattle)
		{
			Singleton<BattleManager>.Instance.ResumeProcess(ProcessHandlerState.EPauseId.BattleMenu);
		}
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		MainLayer.SetLayerPriority(100);
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as BattleCTriditionalStyleBufBagUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_closeBtn1", OnBackBtnClick);
			m_mainCtrl.SetButtonClickListener("m_closeBtn2", OnBackBtnClick);
			m_mainCtrl.SetButtonClickListener("m_explainBtn", OnExplainBtnClick);
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		if (!m_currPipeLineCtx.m_isInitPipeLine)
		{
			return m_currPipeLineCtx.m_isTaskResume;
		}
		return true;
	}

	protected override void UpdateDataCache()
	{
		m_bufIds.Clear();
		List<ConfigDataCTriditionalStyleBufInfo> list = Singleton<BattleManager>.Instance.mainBattle._0024Fad();
		if (list != null && list.Count > 0)
		{
			foreach (ConfigDataCTriditionalStyleBufInfo item in list)
			{
				m_bufIds.Add(item.ID);
			}
		}
		m_bufIds.Sort((int num, int num2) =>
		{
			ConfigDataCTriditionalStyleBufInfo configDataCTriditionalStyleBufInfo = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleBufInfo(num);
			ConfigDataCTriditionalStyleBufInfo configDataCTriditionalStyleBufInfo2 = ConfigDataLoader.Instance.GetConfigDataCTriditionalStyleBufInfo(num2);
			if (configDataCTriditionalStyleBufInfo == null || configDataCTriditionalStyleBufInfo2 == null)
			{
				return 0;
			}
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataCTriditionalStyleBufInfo.ItemId);
			ConfigDataItemInfo configDataItemInfo2 = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataCTriditionalStyleBufInfo2.ItemId);
			if (configDataItemInfo == null || configDataItemInfo2 == null)
			{
				return 0;
			}
			return (configDataItemInfo.RewardSortIndex != configDataItemInfo2.RewardSortIndex) ? (configDataItemInfo2.RewardSortIndex - configDataItemInfo.RewardSortIndex) : (configDataItemInfo.ID - configDataItemInfo2.ID);
		});
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess());
		}
		m_mainCtrl.UpdatePanel(m_bufIds);
	}

	private void OnBackBtnClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: false), _1: true, (UIProcess uIProcess, bool flag) =>
		{
			if (flag)
			{
				Pause();
				if (m_currIntent is UIIntentReturnable { PrevTaskIntent: not null })
				{
					ReturnPrevUITask();
				}
			}
		});
	}

	private void OnExplainBtnClick(UIControllerBase _1)
	{
		CTriditionalStyleUtil.StartBufExplainUITask();
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		_ = _1 is UIIntentCustom;
	}
}
