using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class UnRealSea3DBLZCMainUIController : UIControllerBase
{
	public Action<int> EventOnBattleButtonClick;

	private UnRealSea3DBLZCMainLevelPanelUIController m_levelPanelCtrl;

	private UnRealSea3DBLZCGainPanelUIController m_gainPanelCtrl;

	private GameObjectPool<UnRealSea3DBLZCTagItemUIController> m_tagPool = new GameObjectPool<UnRealSea3DBLZCTagItemUIController>();

	private PlayerCurrencyUIController m_currencyCtrl;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./Root/PlayerCurrency", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_currGameObj;

	[AutoBind("./Root/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Root/VoiceButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_voiceButton;

	[AutoBind("./Root/VoiceButton/RedMark", AutoBindAttribute.InitState.Inactive, false)]
	public Transform m_voiceRedMark;

	[AutoBind("./Root/RumourButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_newsButton;

	[AutoBind("./Root/RumourButton/RedMark", AutoBindAttribute.InitState.Inactive, false)]
	public Transform m_newsRedMark;

	[AutoBind("./Root/ShopButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_shopButton;

	[AutoBind("./Root/ShopButton/RedMark", AutoBindAttribute.InitState.Inactive, false)]
	public Transform m_shopRedMark;

	[AutoBind("./Root/TitleGroup/ExplainButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_explainButton;

	[AutoBind("./Root/PlayButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_playButton;

	[AutoBind("./LevelPanel", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_battleLevelPanel;

	[AutoBind("./PopUpPannel", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_gainPanel;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_levelPanelCtrl = GameObjectUtility.AddControllerToGameObject<UnRealSea3DBLZCMainLevelPanelUIController>(m_battleLevelPanel);
		if (null != m_levelPanelCtrl.m_button)
		{
			m_levelPanelCtrl.m_button.onClick.AddListener(OnBattleButtonClick);
		}
		m_gainPanelCtrl = GameObjectUtility.AddControllerToGameObject<UnRealSea3DBLZCGainPanelUIController>(m_gainPanel);
		m_currencyCtrl = GameObjectUtility.AddControllerToGameObject<PlayerCurrencyUIController>(m_currGameObj);
		m_currencyCtrl.InitCurrencyInfo(ShowCurrencyType.Energy);
		if (GameStaticVar.gamePlayer != null)
		{
			GameStaticVar.gamePlayer._0024lod(PlayerContext_OnEnergyChange);
		}
	}

	public override void Clear()
	{
		if (GameStaticVar.gamePlayer != null)
		{
			GameStaticVar.gamePlayer._0024Lod(PlayerContext_OnEnergyChange);
		}
		base.Clear();
	}

	private void PlayerContext_OnEnergyChange(int _1, int _1)
	{
		m_currencyCtrl.UpdatePlayerResource();
	}

	public UIProcess GetShowUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, "Show", _1: false, _1));
	}

	public UIProcess GetCloseUIProcess(bool _1 = false)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, "Close", _1));
	}

	public UIProcess GetLevelPanelShowUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_levelPanelCtrl.m_mainStateController, "Show", _1: false, _1));
	}

	public UIProcess GetLevelPanelCloseUIProcess(bool _1 = false)
	{
		if (!m_levelPanelCtrl.gameObject.activeSelf)
		{
			return null;
		}
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_levelPanelCtrl.m_mainStateController, "Close", _1));
	}

	public void UpdateBattleLevelPanel(int _1, int _1)
	{
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(_1);
		if (configDataUnrealSeaInfo == null)
		{
			Debug.LogError($"UnRealSea3DBLZCMainUIController UpdateBattleLevelPanel seaInfoCnfId:{_1} not found");
		}
		m_levelPanelCtrl.UpdateLevel(_1, configDataUnrealSeaInfo);
	}

	public void UpdateInfo(int _1)
	{
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(_1);
		ConfigDataUnrealSeaAnniversaryExtInfo configDataUnrealSeaAnniversaryExtInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaAnniversaryExtInfo(_1);
		if (configDataUnrealSeaAnniversaryExtInfo != null && configDataUnrealSeaSetting != null)
		{
			bool flag = GameStaticVar.gamePlayer._0024OzD(configDataUnrealSeaAnniversaryExtInfo.UnlockActionNewsId);
			m_newsButton.SetActiveSafely(flag);
			bool flag2 = GameStaticVar.gamePlayer._0024OzD(configDataUnrealSeaAnniversaryExtInfo.UnlockActionDialogId);
			m_voiceButton.SetActiveSafely(flag2);
			m_newsRedMark.SetActiveSafely(UnRealSea3DBLZCUtil.HaveNewsRedMark(configDataUnrealSeaSetting.ActivityID));
			m_voiceRedMark.SetActiveSafely(UnRealSea3DBLZCUtil.HaveVoiceRedMark(configDataUnrealSeaSetting.ActivityID));
			m_shopRedMark.SetActiveSafely(UnRealSea3DBLZCUtil.HaveStoreRedPoint(configDataUnrealSeaSetting.ActivityID));
			m_shopButton.SetActiveSafely(UnRealSea3DBLZCMainUITask.IsActivityOpen(configDataUnrealSeaSetting.ActivityID));
		}
	}

	public void ShowGainPanel(int _1, bool _1)
	{
		m_gainPanelCtrl.ShowGainPanel(_1, _1);
	}

	public void BindTags(List<UnRealSea3DBLZCSceneItemController> _1)
	{
		for (int i = 0; i < _1.Count; i++)
		{
			UnRealSea3DBLZCTagItemUIController unRealSea3DBLZCTagItemUIController = m_tagPool.Refresh(i, out var _);
			unRealSea3DBLZCTagItemUIController.SetBindSceneItem(_1.get_Item(i));
			unRealSea3DBLZCTagItemUIController.UpdatePosition();
		}
		m_tagPool.DeactiveFrom(_1.Count);
	}

	public void UpdateTagsPosition()
	{
		foreach (UnRealSea3DBLZCTagItemUIController item in m_tagPool.GetList())
		{
			if (!item.IsCameraChanged())
			{
				break;
			}
			item.UpdatePosition();
		}
	}

	private void OnBattleButtonClick()
	{
		int obj = ((m_levelPanelCtrl.SeaInfoCnf != null) ? m_levelPanelCtrl.SeaInfoCnf.ID : 0);
		EventOnBattleButtonClick?.Invoke(obj);
	}
}
