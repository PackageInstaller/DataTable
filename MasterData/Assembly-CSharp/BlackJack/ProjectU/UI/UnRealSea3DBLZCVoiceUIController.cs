using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class UnRealSea3DBLZCVoiceUIController : UIControllerBase
{
	public CharacterDialogUIController m_dialogUICtrl;

	private GameObjectPool<UnRealSea3DBLZCVoiceUIItemController> m_itemPool = new GameObjectPool<UnRealSea3DBLZCVoiceUIItemController>();

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateController;

	[AutoBind("./Root/BackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Root/Char", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActorWrap m_heroWrap;

	[AutoBind("./Root/Dialog", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_dialog;

	[AutoBind("./Root/RightPanel/LiftPanel/ScrollView/Viewport/LanguageListGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_voicePanelTrans;

	[AutoBind("./Root/RightPanel/LiftPanel/ScrollView/Viewport/LanguageListGroup/LanguageList1", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_voiceItem;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_heroWrap.Init(null);
		m_dialogUICtrl = GameObjectUtility.AddControllerToGameObject<CharacterDialogUIController>(m_dialog);
		m_itemPool.Setup(m_voiceItem, m_voicePanelTrans);
	}

	public UIProcess GetShowUIProcess(bool _1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, "Show", _1: false, _1));
	}

	public UIProcess GetCloseUIProcess(bool _1 = false)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, "Close", _1));
	}

	public void UpdateInfo(int _1, List<ConfigDataUnrealSeaAnniversaryVoiceInfo> _1)
	{
		for (int i = 0; i < _1.Count; i++)
		{
			ConfigDataUnrealSeaAnniversaryVoiceInfo configDataUnrealSeaAnniversaryVoiceInfo = _1.get_Item(i);
			UnRealSea3DBLZCVoiceUIItemController unRealSea3DBLZCVoiceUIItemController = m_itemPool.Refresh(i, out var _2);
			if (_2)
			{
				unRealSea3DBLZCVoiceUIItemController.EventOnVoiceItemClick = OnVoiceItemClick;
			}
			unRealSea3DBLZCVoiceUIItemController.UpdateInfo(_1, i, configDataUnrealSeaAnniversaryVoiceInfo);
		}
		m_itemPool.DeactiveFrom(_1.Count);
		if (_1.Count > 0)
		{
			UpdateSpine(_1.get_Item(0).CharId);
		}
	}

	private void UpdateSpine(int _1)
	{
		int num = GameStaticVar.gamePlayer._0024qmD(_1)?._0024NIC() ?? 0;
		num = UIUtility.GetCharacterShowInfo(_1, num)?.ID ?? 0;
		m_heroWrap.SetActor(num, EFlatActorRootType.ActorSkin, EFlatActorResourceType.CharacterShow, EFlatActorType.Spine);
		m_heroWrap.SetNormalColor();
	}

	private void OnVoiceItemClick(ConfigDataUnrealSeaAnniversaryVoiceInfo _1)
	{
		if (!GameStaticVar.gamePlayer._0024ZzD(_1.ID))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_LockedTip);
			return;
		}
		ConfigDataCharacterPerformanceInfo configDataCharacterPerformanceInfo = ConfigDataLoader.Instance.GetConfigDataCharacterPerformanceInfo(_1.PerformanceId);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1.CharId);
		UpdateSpine(_1.CharId);
		m_dialogUICtrl.InitDialog(configDataCharacterInfo.CharacterShowId, CharacterDialogUIController.DialogShowState.All, m_heroWrap);
		m_dialogUICtrl.PlayOnePerformance(configDataCharacterPerformanceInfo);
		CharacterLifeRedMarkUtil.SetHaveReaded(configDataCharacterPerformanceInfo);
	}
}
