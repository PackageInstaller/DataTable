using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.UI;

public sealed class GamePlotDetailUITask(string p1) : UITask(typeof(GamePlotDetailUITask).Name)
{
	private static readonly string ParamKey_ItemId = "ParamKey_ItemId";

	private static readonly string ParamKey_SkipNetReq = "ParamKey_SkipNetReq";

	private GamePlotDetailUIController m_mainCtrl;

	private int m_itemId;

	private bool m_skipNetReq;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "GamePlotDetailUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/SingleStoryRiftPrefab_ABS/SingleStoryDetailUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "GamePlotDetailUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.GamePlotDetailUIController"),
			m_ctrlName = "GamePlotDetailUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static GamePlotDetailUITask StartUITask(UIIntent p1, int p2, bool p3 = true)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(p1, "GamePlotDetailUITask");
		uIIntentReturnable.SetParam(ParamKey_ItemId, p2);
		uIIntentReturnable.SetParam(ParamKey_SkipNetReq, p3);
		return UIManager.Instance.StartUITask(uIIntentReturnable, p2: true) as GamePlotDetailUITask;
	}

	protected override bool OnStart(UIIntent p1, Action<bool> p2)
	{
		InitDataFromUIIntent(p1);
		return base.OnStart(p1, p2);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.ActionOnCloseBtnClick = null;
			m_mainCtrl.ActionOnGoButtonClick = null;
		}
		base.OnStop();
	}

	protected override void OnPause()
	{
		base.OnPause();
	}

	protected override bool OnResume(UIIntent p1, Action<bool> p2)
	{
		InitDataFromUIIntent(p1);
		return base.OnResume(p1, p2);
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
		if (m_skipNetReq)
		{
			return;
		}
		new GamePloEntryNetTask(GamePlotUtil.GetEntryIdByStorySumItemId(m_itemId)).Send((GamePloEntryNetTask p1) =>
		{
			if (p1.Result == 0 && m_mainCtrl != null)
			{
				m_mainCtrl.FillDetailInfo(m_itemId);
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
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as GamePlotDetailUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.ActionOnCloseBtnClick = OnBackBtnClick;
			m_mainCtrl.ActionOnGoButtonClick = OnGoButtonClick;
		}
	}

	private void AutomationInitUIControllers()
	{
	}

	protected override void UpdateView()
	{
		if (m_mainCtrl != null && m_itemId > 0)
		{
			m_mainCtrl.ShowUI(m_itemId);
		}
	}

	protected override void PostUpdateView()
	{
		base.PostUpdateView();
	}

	private void OnBackBtnClick()
	{
		m_mainCtrl.CloseUI(() =>
		{
			ReturnPrevUITask();
			Stop();
		});
	}

	private void OnGoButtonClick()
	{
		ConfigDataStorySumItemInfo configDataStorySumItemInfo = ConfigDataLoader.Instance.GetConfigDataStorySumItemInfo(m_itemId);
		if (configDataStorySumItemInfo == null)
		{
			return;
		}
		if (configDataStorySumItemInfo.OpenCondition != null && configDataStorySumItemInfo.OpenCondition.Count > 0 && !GameStaticVar.gamePlayer._0024cQD(configDataStorySumItemInfo.OpenCondition, out var p))
		{
			switch (p)
			{
			case 3108:
			{
				int scenario = configDataStorySumItemInfo.OpenCondition.FirstOrDefault((ConditionInfo conditionInfo) => conditionInfo.CondType == ConditionType.ConditionType_Scenario).P1;
				string name = ConfigDataLoader.Instance.GetAllConfigDataWayPointChapterInfo().FirstOrDefault((KeyValuePair<int, ConfigDataWayPointChapterInfo> keyValuePair) => keyValuePair.Value.EndEventiId == scenario).Value.Name;
				string name2 = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(scenario).Name;
				string arg = $"{name}·{name2}";
				TipWindowUITask.ShowTipWindow(string.Format(StringTableId.StringTableId_GamePlotChapterUnlockTip.GetString(), arg));
				break;
			}
			case 2006:
			{
				int p2 = configDataStorySumItemInfo.OpenCondition.FirstOrDefault((ConditionInfo conditionInfo) => conditionInfo.CondType == ConditionType.ConditionType_PlayerLevel).P1;
				TipWindowUITask.ShowTipWindow(string.Format(StringTableId.StringTableId_GamePlotPlayerLevelLimit.GetString(), p2));
				break;
			}
			default:
				TipWindowUITask.ShowTipWindow(p, TipWindowUITask.TipType.Normal);
				break;
			}
			return;
		}
		RepeatedField<StoryJumpInfo> jumpGameFunType = configDataStorySumItemInfo.JumpGameFunType;
		if (jumpGameFunType != null && jumpGameFunType.Count <= 0)
		{
			Debug.LogError("entryItemInfo.JumpGameFunType?.Count <= 0");
			return;
		}
		GameFunctionType gameFuncType = configDataStorySumItemInfo.JumpGameFunType.get_Item(0).GameFuncType;
		WindowJumpIntent windowJumpIntent = new WindowJumpIntent
		{
			m_prevIntent = CurrentIntent
		};
		switch (gameFuncType)
		{
		case GameFunctionType.GameFunctionType_WorldMapChapter:
		{
			List<int> p3 = configDataStorySumItemInfo.FunParam.Select((SSItemParam sSItemParam) => sSItemParam.Key).ToList();
			windowJumpIntent.PushParam(p3);
			WindowJump.JumpTo(configDataStorySumItemInfo.GameFunType, windowJumpIntent, p3: true, Stop);
			break;
		}
		case GameFunctionType.GameFunctionType_UnrealSea:
		{
			int num = 0;
			num = ((configDataStorySumItemInfo.FunParam.Count <= 0) ? configDataStorySumItemInfo.JumpGameFunType.get_Item(0).P1 : configDataStorySumItemInfo.FunParam.get_Item(0).Key);
			windowJumpIntent.PushParam(num);
			WindowJump.JumpTo(gameFuncType, windowJumpIntent, p3: true, Stop);
			break;
		}
		default:
			windowJumpIntent.PushParam(configDataStorySumItemInfo.JumpGameFunType.get_Item(0).P1);
			windowJumpIntent.PushParam(configDataStorySumItemInfo.JumpGameFunType.get_Item(0).P2);
			windowJumpIntent.PushParam(configDataStorySumItemInfo.JumpGameFunType.get_Item(0).P3);
			WindowJump.JumpTo(gameFuncType, windowJumpIntent, p3: true, Stop);
			break;
		}
	}

	private void InitDataFromUIIntent(UIIntent p1)
	{
		m_skipNetReq = false;
		if (p1 is UIIntentReturnable uIIntentReturnable)
		{
			if (uIIntentReturnable.TryGetParam(ParamKey_ItemId, out var p2))
			{
				m_itemId = (int)p2;
			}
			if (uIIntentReturnable.TryGetParam(ParamKey_SkipNetReq, out var p3))
			{
				m_skipNetReq = (bool)p3;
				uIIntentReturnable.RemoveParam(ParamKey_SkipNetReq);
			}
		}
	}
}
