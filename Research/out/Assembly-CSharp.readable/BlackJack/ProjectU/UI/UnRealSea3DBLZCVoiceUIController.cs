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

	public UIProcess GetShowUIProcess(bool p1)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, "Show", p3: false, p1));
	}

	public UIProcess GetCloseUIProcess(bool p1 = false)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateController, "Close", p1));
	}

	public void UpdateInfo(int p1, List<ConfigDataUnrealSeaAnniversaryVoiceInfo> p2)
	{
		for (int i = 0; i < p2.Count; i++)
		{
			ConfigDataUnrealSeaAnniversaryVoiceInfo p3 = p2.get_Item(i);
			UnRealSea3DBLZCVoiceUIItemController unRealSea3DBLZCVoiceUIItemController = m_itemPool.Refresh(i, out var p4);
			if (p4)
			{
				unRealSea3DBLZCVoiceUIItemController.EventOnVoiceItemClick = OnVoiceItemClick;
			}
			unRealSea3DBLZCVoiceUIItemController.UpdateInfo(p1, i, p3);
		}
		m_itemPool.DeactiveFrom(p2.Count);
		if (p2.Count > 0)
		{
			UpdateSpine(p2.get_Item(0).CharId);
		}
	}

	private void UpdateSpine(int p1)
	{
		int p2 = GameStaticVar.gamePlayer._0024snD(p1)?._0024JJC() ?? 0;
		p2 = UIUtility.GetCharacterShowInfo(p1, p2)?.ID ?? 0;
		m_heroWrap.SetActor(p2, EFlatActorRootType.ActorSkin, EFlatActorResourceType.CharacterShow, EFlatActorType.Spine);
		m_heroWrap.SetNormalColor();
	}

	private void OnVoiceItemClick(ConfigDataUnrealSeaAnniversaryVoiceInfo p1)
	{
		if (!GameStaticVar.gamePlayer._0024BAe(p1.ID))
		{
			TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_LockedTip);
			return;
		}
		ConfigDataCharacterPerformanceInfo configDataCharacterPerformanceInfo = ConfigDataLoader.Instance.GetConfigDataCharacterPerformanceInfo(p1.PerformanceId);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1.CharId);
		UpdateSpine(p1.CharId);
		m_dialogUICtrl.InitDialog(configDataCharacterInfo.CharacterShowId, CharacterDialogUIController.DialogShowState.All, m_heroWrap);
		m_dialogUICtrl.PlayOnePerformance(configDataCharacterPerformanceInfo);
		CharacterLifeRedMarkUtil.SetHaveReaded(configDataCharacterPerformanceInfo);
	}
}
