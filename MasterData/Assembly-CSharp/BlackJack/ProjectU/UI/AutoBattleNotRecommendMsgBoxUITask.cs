using System;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public class AutoBattleNotRecommendMsgBoxUITask(string _1) : UITask(_1)
{
	private AutoBattleNotRecommendMsgBoxUIController m_mainUiController;

	private const string BattleAutoPlayTypeKey = "BattleAutoPlayTypeKey";

	private readonly LayerDesc[] m_layerDescArray = new LayerDesc[1]
	{
		new LayerDesc
		{
			m_layerName = "AutoBattleNotRecommendMsgBoxUILayer",
			m_layerResPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/BattlePrefab_ABS/AutomaticBattleMessageBoxUIPrefab.prefab",
			m_isUILayer = true
		}
	};

	private readonly UIControllerDesc[] m_uiCtrlDescArray = new UIControllerDesc[1]
	{
		new UIControllerDesc
		{
			m_attachLayerName = "AutoBattleNotRecommendMsgBoxUILayer",
			m_attachPath = "./",
			m_ctrlTypeDNName = new TypeDNName("BlackJack.ProjectU.UI.AutoBattleNotRecommendMsgBoxUIController"),
			m_ctrlName = "AutoBattleNotRecommendMsgBoxUIController"
		}
	};

	protected override LayerDesc[] LayerDescArray => m_layerDescArray;

	protected override UIControllerDesc[] UICtrlDescArray => m_uiCtrlDescArray;

	public static AutoBattleNotRecommendMsgBoxUITask StartUITask(UIIntent _1, BattleAutoPlayType _1)
	{
		UIIntentReturnable uIIntentReturnable = new UIIntentReturnable(_1, typeof(AutoBattleNotRecommendMsgBoxUITask).Name);
		uIIntentReturnable.SetParam("BattleAutoPlayTypeKey", _1);
		if (!(UIManager.Instance.StartUITask(uIIntentReturnable, true) is AutoBattleNotRecommendMsgBoxUITask result))
		{
			Debug.LogError("start AutoBattleNotRecommendMsgBoxUITask error! ");
			return null;
		}
		return result;
	}

	protected override void InitAllUIControllers()
	{
		base.InitAllUIControllers();
		m_mainUiController = m_uiCtrlArray[0] as AutoBattleNotRecommendMsgBoxUIController;
		if (m_mainUiController != null)
		{
			m_mainUiController.SetButtonClickListener("m_bGButton", OnBGButtonClick);
			m_mainUiController.SetButtonClickListener("m_okButton", OnOKButtonClick);
			m_mainUiController.SetButtonClickListener("m_cancelButton", OnCancelButtonClick);
		}
	}

	protected override void InitLayerStateOnLoadAllResCompleted()
	{
		base.InitLayerStateOnLoadAllResCompleted();
		UIUtility.SetLayerProperty(MainLayer, 150);
	}

	protected override void UpdateView()
	{
		BattleStaticVar.hasShowNotRecomendAutoBattleTips = true;
		UIIntentReturnable uIIntentReturnable = m_currIntent as UIIntentReturnable;
		try
		{
			m_mainUiController.SetTipsUI(uIIntentReturnable.GetStructParam<BattleAutoPlayType>("BattleAutoPlayTypeKey"));
			PlayUIProcess(m_mainUiController.ShowMainUI(_1: true));
		}
		catch (Exception ex)
		{
			Debug.LogError(ex);
		}
	}

	private void OnBGButtonClick(UIControllerBase _1)
	{
		CloseInternal();
	}

	private void OnOKButtonClick(UIControllerBase _1)
	{
		CloseInternal(() =>
		{
			Singleton<EventManager>.Instance._0024wNb(EventID.Battle_SetAutoState, true, true);
		});
	}

	private void OnCancelButtonClick(UIControllerBase _1)
	{
		CloseInternal();
	}

	private void CloseInternal(Action _1 = null)
	{
		PlayUIProcess(m_mainUiController.ShowMainUI(_1: false), _1: true, delegate
		{
			Pause();
			if (_1 != null)
			{
				_1();
			}
		});
	}
}
