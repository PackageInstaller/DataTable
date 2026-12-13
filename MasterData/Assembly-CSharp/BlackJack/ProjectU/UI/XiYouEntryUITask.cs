using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class XiYouEntryUITask(string _1) : UITask(typeof(XiYouEntryUITask).Name)
{
	private XiYouEntryUIController m_mainCtrl;

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "XiYouEntryUI",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/XiYouJiUIPrefab_ABS/XiYouMainUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "XiYouEntryUI",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.XiYouEntryUIController"),
			m_ctrlName = "XiYouEntryUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static XiYouEntryUITask StartUITask(UIIntent _1, Action _1 = null)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(XiYouEntryUITask).Name);
		return UIManager.Instance.StartUITask(uIIntentReturnable, _1: true, _1: false, _1) as XiYouEntryUITask;
	}

	protected override bool OnStart(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		HandleUIAudio();
		return base.OnStart(_1, _1);
	}

	protected override bool OnResume(UIIntent _1, Action<bool> _1)
	{
		InitPipeLineCtx(_1);
		HandleUIAudio();
		return base.OnResume(_1, _1);
	}

	protected override void OnStop()
	{
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_confirmButton", null);
		}
		base.OnStop();
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		if (m_uiCtrlArray.Length != 0)
		{
			m_mainCtrl = m_uiCtrlArray[0] as XiYouEntryUIController;
		}
		if (m_mainCtrl != null)
		{
			m_mainCtrl.SetButtonClickListener("m_leftButton", OnCoveredButtonClick);
			m_mainCtrl.SetButtonClickListener("m_shopButton", OnShopCb);
			m_mainCtrl.SetButtonClickListener("m_cardButton", OnCardCb);
			m_mainCtrl.SetButtonClickListener("m_bossBattleButton", OnBossCb);
			m_mainCtrl.SetButtonClickListener("m_lingYangBianButton", OnRougeLikeCb);
			m_mainCtrl.SetButtonClickListener("m_openingButton", OnEnterCb);
		}
	}

	protected override bool IsNeedUpdateDataCache()
	{
		return true;
	}

	protected override void UpdateDataCache()
	{
	}

	protected override void UpdateView()
	{
		if (m_currPipeLineCtx.m_isInitPipeLine || m_currPipeLineCtx.m_isTaskResume)
		{
			PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: true));
		}
		XiYouUtils.UpdateRedPoint();
		m_mainCtrl.UpdatePanel();
	}

	private void OnCoveredButtonClick(UIControllerBase _1)
	{
		PlayUIProcess(m_mainCtrl.GetShowOrCloseUIProcess(_1: false), _1: true, delegate
		{
			Stop();
			ReturnPrevUITask();
		});
	}

	private void OnEnterCb(UIControllerBase _1)
	{
		Pause();
		XiYouMainUITask.StartUITask(m_currIntent, XiYouMainUITask.XiYouShowState.Formation);
	}

	private void OnShopCb(UIControllerBase _1)
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024FTD(OperationalActivityType.OperationalActivityType_XiyouStory);
		if (iLBOperationalActivityBase == null)
		{
			Debug.LogError("activityConf == null: " + OperationalActivityType.OperationalActivityType_XiyouStory);
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
			return;
		}
		ConfigDataUnrealSeaSetting.Activity2Setting.TryGetValue(iLBOperationalActivityBase._0024dCe(), out var setting);
		if (setting != null && iLBOperationalActivityBase._0024hCe(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			CommonUITask.Instance.StartShowFadeOutLoadingFadeIn(() =>
			{
				ActivityStoreExchangeUITask.StartTask(setting.StoreID, CurrentIntent, () =>
				{
					UIUtility.UITaskLoadAllResCompleted(typeof(ActivityStoreExchangeUITask));
					Pause();
				});
			});
		}
		else
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_ActivityNotOpen);
		}
	}

	private void OnCardCb(UIControllerBase _1)
	{
		OperateActivityUIUtil.JumpToSelectCard(OperationalActivityType.OperationalActivityType_XiyouStory, m_currIntent, Stop);
	}

	private void OnBossCb(UIControllerBase _1)
	{
		if (XianJianChallengeUtils.CheckXianJianChallenge(_1: true))
		{
			XianJianChallengeUITask.StartUITask(CurrentIntent);
			Pause();
		}
	}

	private void OnRougeLikeCb(UIControllerBase _1)
	{
		if (!UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_XiYouRogue))
		{
			return;
		}
		if (!XiYouRogueUIUtil.IsVeteran())
		{
			XiYouBeginnerTipUITask.StartUITask(m_currIntent, Pause);
			return;
		}
		XiYouRogueEnterUITask.StartRogue(m_currIntent, (bool flag) =>
		{
			if (flag)
			{
				Pause();
			}
		});
	}

	private void InitPipeLineCtx(UIIntent _1)
	{
		_ = _1 is UIIntentCustom;
	}

	private void HandleUIAudio()
	{
		AudioPlayUtility.PlayBackGroundMusic("BGM_Emotion_Humor_1");
		AudioPlayUtility.EnterCurrentUIAndMuteEnvSound();
	}
}
