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

public class SelectCardPreviewLevelUITask(string p1) : UITask("SelectCardPreviewLevelUITask")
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

	public static void StartUITask(int p1, int p2)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom("SelectCardPreviewLevelUITask");
		uIIntentCustom.SetParam("ParamKeyCardPoolId", p1);
		uIIntentCustom.SetParam("ParamKeyLevelGroupId", p2);
		UIManager.Instance.StartUITask(uIIntentCustom);
	}

	public static void StartUITask(List<UTuple<int, int>> p1)
	{
		UIIntentCustom uIIntentCustom = new UIIntentCustom("SelectCardPreviewLevelUITask");
		uIIntentCustom.SetParam("0", p1);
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
			PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: true));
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

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitFromIntent(p1);
		return base.OnStart(p1, p2);
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitFromIntent(p1);
		return base.OnResume(p1, p2);
	}

	private void InitFromIntent(UIIntent p1)
	{
		if (p1 is UIIntentCustom uIIntentCustom)
		{
			m_cardLevelGroup = uIIntentCustom.GetClassParam<List<UTuple<int, int>>>("0");
			if (m_cardLevelGroup == null)
			{
				m_cardPoolId = uIIntentCustom.GetStructParam<int>("ParamKeyCardPoolId");
				m_levelGroupId = uIIntentCustom.GetStructParam<int>("ParamKeyLevelGroupId");
			}
		}
	}

	private void OnClickClose(UIControllerBase p1)
	{
		PlayUIProcess(m_mainCtrl.CreateUIProcess(p1: false), p2: true, (UIProcess uIProcess, bool flag) =>
		{
			Stop();
		});
	}

	private void OnClickItemCombat(UIControllerBase p1)
	{
		SelectCardPreviewLevelItemUIController selectCardPreviewLevelItemUIController = p1 as SelectCardPreviewLevelItemUIController;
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
