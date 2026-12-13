using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.TaskNs;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Utility;
using BlackJack.ProjectU.WorldMap;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.UI;

public class SelectCardPreviewLevelUITask(string _1) : UITask("SelectCardPreviewLevelUITask")
{
	private SelectCardPreviewLevelUIController m_mainCtrl;

	private const string ParamKeyLevelGroupId = "ParamKeyLevelGroupId";

	private const string ParamKeyCardPoolId = "ParamKeyCardPoolId";

	private const string ParamKeyPairId = "0";

	private int m_cardPoolId;

	private int m_levelGroupId;

	private List<UTuple<int, int>> m_cardLevelGroup;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "SelectCardPreviewLevelUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SelectCardPrefab_ABS/SelectCardTryOutUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "SelectCardPreviewLevelUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.SelectCardPreviewLevelUIController"),
			m_ctrlName = "SelectCardPreviewLevelUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static void StartUITask(int _1, int _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom("SelectCardPreviewLevelUITask");
		uIIntentCustom.SetParam("ParamKeyCardPoolId", _1);
		uIIntentCustom.SetParam("ParamKeyLevelGroupId", _1);
		UIManager.Instance.StartUITask(uIIntentCustom);
	}

	public static void StartUITask(List<UTuple<int, int>> _1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom("SelectCardPreviewLevelUITask");
		uIIntentCustom.SetParam("0", _1);
		UIManager.Instance.StartUITask(uIIntentCustom);
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainCtrl = m_uiCtrlArray[0] as SelectCardPreviewLevelUIController;
		m_mainCtrl.SetButtonClickListener("m_closeButton", OnClickClose);
		m_mainCtrl.SetButtonClickListener("m_backBGButton", OnClickClose);
		m_mainCtrl.ActionOnClickItemCombat = OnClickItemCombat;
	}

	protected override void ClearAllContextAndRes()
	{
		base.ClearAllContextAndRes();
		if (m_mainCtrl != null)
		{
			m_mainCtrl.ActionOnClickItemCombat = null;
		}
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: true));
		}
		if (m_cardLevelGroup.IsNullOrEmpty())
		{
			m_mainCtrl.UpdateView(m_cardPoolId, m_levelGroupId);
		}
		else
		{
			m_mainCtrl.UpdateView(m_cardLevelGroup);
		}
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitFromIntent(_1);
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitFromIntent(_1);
		return base.OnResume(_1, _1);
	}

	private void InitFromIntent(UIIntent _1)
	{
		if (_1 is UIIntentCustom uIIntentCustom)
		{
			m_cardLevelGroup = uIIntentCustom.GetClassParam<List<UTuple<int, int>>>("0");
			if (m_cardLevelGroup == null)
			{
				m_cardPoolId = uIIntentCustom.GetStructParam<int>("ParamKeyCardPoolId");
				m_levelGroupId = uIIntentCustom.GetStructParam<int>("ParamKeyLevelGroupId");
			}
		}
	}

	private void OnClickClose(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(_1: false), _1: true, delegate
		{
			Stop();
		});
	}

	private void OnClickItemCombat(UIControllerBase _1)
	{
		SelectCardPreviewLevelItemUIController selectCardPreviewLevelItemUIController = _1 as SelectCardPreviewLevelItemUIController;
		if (selectCardPreviewLevelItemUIController == null || selectCardPreviewLevelItemUIController.LevelInfo == null)
		{
			return;
		}
		ConfigDataPreviewLevelInfo levelInfo = selectCardPreviewLevelItemUIController.LevelInfo;
		PreviewLevelStartBattleNetTask previewLevelStartBattleNetTask = new PreviewLevelStartBattleNetTask(selectCardPreviewLevelItemUIController.CardPoolId, levelInfo.ID);
		previewLevelStartBattleNetTask.EventOnStop += (Task task) =>
		{
			PreviewLevelStartBattleNetTask previewLevelStartBattleNetTask2 = task as PreviewLevelStartBattleNetTask;
			if (previewLevelStartBattleNetTask2.Result == 0)
			{
				Singleton<HappeningManager>.Instance.StartBattleHappening(BattleType.BattleType_PreviewLevel, levelInfo.BattleSceneId);
				if (!m_cardLevelGroup.IsNullOrEmpty())
				{
					BattleStaticVar.PreIntent = CurrentIntent;
				}
			}
			else
			{
				CommonUtility.ShowErrorCodeStringInfo(previewLevelStartBattleNetTask2.Result);
			}
		};
		previewLevelStartBattleNetTask.Start();
	}
}
