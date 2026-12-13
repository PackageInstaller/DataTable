using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public sealed class GDChallengeRankRecordUITask(string _1) : UITask(typeof(GDChallengeRankRecordUITask).Name)
{
	private GDChallengeRankRecordUIController m_rankRecordCtrl;

	private GDChallengeRankRecordHeroTipUIController m_challengeRankUICtrl;

	private int m_challengeLevelId;

	private int m_entryId;

	private string m_userId;

	private GDTribulationBossBattleCompletedInfo m_completeRecord;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[2]
	{
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "GDChallengeRankCompleteTeamUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/ShenMoJieQiPrefab_ABS/ShenMoJieQiLevelDetailUIPrefab.prefab"
		},
		new LayerDesc
		{
			m_isUILayer = true,
			m_layerName = "GDChallengeRankCompleteTeamHeroTipUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/ShenMoJieQiPrefab_ABS/ShenMoJieQiZhenFaTipsPrefab.prefab"
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[2]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "GDChallengeRankCompleteTeamUILayer",
			m_attachPath = "./",
			m_ctrlName = "GDChallengeRankRecordUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GDChallengeRankRecordUIController")
		},
		new UIControllerDesc
		{
			m_attachLayerName = "GDChallengeRankCompleteTeamHeroTipUILayer",
			m_attachPath = "./",
			m_ctrlName = "GDChallengeRankRecordHeroTipUIController",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GDChallengeRankRecordHeroTipUIController")
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartTask(int _1, string _1, int _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom("GDChallengeRankRecordUITask");
		uIIntentCustom.SetParam("entryId", _1);
		uIIntentCustom.SetParam("userId", _1);
		uIIntentCustom.SetParam("challengeLevelId", _1);
		UIManager.Instance.StartUITask(uIIntentCustom);
	}

	private void ExtractIntentParam(UIIntentCustom _1)
	{
		if (_1 != null)
		{
			m_entryId = _1.GetStructParam<int>("entryId");
			m_userId = _1.GetClassParam<string>("userId");
			m_challengeLevelId = _1.GetStructParam<int>("challengeLevelId");
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		ExtractIntentParam(_1 as UIIntentCustom);
		return base.OnStart(_1, _1);
	}

	protected override void OnStop()
	{
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		ExtractIntentParam(_1 as UIIntentCustom);
		return base.OnResume(_1, _1);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		new GDTribulationBossBattleRecordInfoNetTask(m_entryId, new List<string> { m_userId }, m_challengeLevelId).Send((GDTribulationBossBattleRecordInfoNetTask gDTribulationBossBattleRecordInfoNetTask) =>
		{
			if (gDTribulationBossBattleRecordInfoNetTask.Result == 0 && gDTribulationBossBattleRecordInfoNetTask.CompletRecords.Count > 0)
			{
				m_completeRecord = gDTribulationBossBattleRecordInfoNetTask.CompletRecords.get_Item(0);
				m_rankRecordCtrl.ShowUI(m_completeRecord, m_challengeLevelId, _1: false);
			}
		});
	}

	protected override bool IsNeedLoadDynamicRes()
	{
		return false;
	}

	protected override List<string> CollectAllDynamicResForLoad()
	{
		return null;
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		AutomationInitUIControllers();
	}

	private void AutomationInitUIControllers()
	{
		m_rankRecordCtrl = m_uiCtrlArray[0] as GDChallengeRankRecordUIController;
		if (m_rankRecordCtrl != null)
		{
			m_rankRecordCtrl.ActionOnBGBtnClick = OnBGBtnClick;
			m_rankRecordCtrl.ActionOnHeroHeadClick = OnHeroHeadClick;
		}
		m_challengeRankUICtrl = m_uiCtrlArray[1] as GDChallengeRankRecordHeroTipUIController;
		if (m_challengeRankUICtrl != null)
		{
			m_challengeRankUICtrl.ActionOnBGBtnClick = OnTipBGBtnClick;
		}
	}

	protected override void UpdateView()
	{
		m_rankRecordCtrl.ShowUI(m_completeRecord, m_challengeLevelId);
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
	}

	private void OnBGBtnClick()
	{
		m_rankRecordCtrl.CloseUI(Stop);
	}

	private void OnHeroHeadClick(int _1)
	{
		ShowOrHideLayer(_1: true, m_layerArray[1]);
		m_challengeRankUICtrl.ShowUI(_1);
	}

	private void OnTipBGBtnClick()
	{
		m_challengeRankUICtrl.CloseUI(() =>
		{
			ShowOrHideLayer(_1: false, m_layerArray[1]);
		});
	}
}
