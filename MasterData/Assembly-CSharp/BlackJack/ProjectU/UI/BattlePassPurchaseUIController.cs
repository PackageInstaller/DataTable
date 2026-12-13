using System;
using System.Collections;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class BattlePassPurchaseUIController : UIControllerBase
{
	private Coroutine m_spineCorutine;

	private BattlePassPurchaseItemUIController m_normalBattlePassItemCtrl;

	private BattlePassPurchaseAdvanceItemUIController m_premiumBattlePassItemCtrl;

	private CommonItemIconUIController m_noSkinItemCtrl;

	private List<int> m_skinItemIds = new List<int>();

	private int m_curSkinItemIndex = -1;

	private bool m_isActorSpeaking;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/BasicButton", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_normalBattlePassItemRoot;

	[AutoBind("./Detail/LuxuryButton", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_premiumBattlePassItemRoot;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./Detail/ActivateSuccessPanel", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_activeShowCtrl;

	[AutoBind("./ChangeState", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_middlePanelCtrl;

	[AutoBind("./Detail/SpineChar0", AutoBindAttribute.InitState.NotInit, false)]
	public FlatActorWrap m_heroWrap;

	[AutoBind("./Detail/SpineChar0", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_heroWrapState;

	[AutoBind("./Detail/TipsGroup/IconDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_noSkinItemDummy;

	[AutoBind("./Detail/TipsGroup/TipsText (2)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_noSkinItemCount;

	public event Action<UIControllerBase> EventOnBattlePassItemPurchaseButtonClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_normalBattlePassItemCtrl = GameObjectUtility.AddControllerToGameObject<BattlePassPurchaseItemUIController>(m_normalBattlePassItemRoot);
		m_premiumBattlePassItemCtrl = GameObjectUtility.AddControllerToGameObject<BattlePassPurchaseAdvanceItemUIController>(m_premiumBattlePassItemRoot);
		m_normalBattlePassItemCtrl.RegisterPurchaseButtonClickEvent(OnBattlePassItemPurchaseButtonClick);
		m_premiumBattlePassItemCtrl.RegisterPurchaseButtonClickEvent(OnBattlePassItemPurchaseButtonClick);
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>(ConstDefine.m_bagItemResPath), m_noSkinItemDummy);
		PrefabControllerCreater.CreateAllControllers(gameObject);
		m_noSkinItemCtrl = gameObject.GetComponent<CommonItemIconUIController>();
		m_noSkinItemCtrl.RegisterDefaultItemClick();
		m_heroWrap.Init(null);
	}

	public override void Clear()
	{
		base.Clear();
	}

	public UIProcess GetShowOrHideUIProcess(bool _1, ConfigDataBattlePassInfo _1)
	{
		string text = (BattlePassUtil.HasAdvanceActivation() ? "ShowTwoItem" : "ShowSingleItem");
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, _1 ? text : "Close"));
	}

	public void UpdatePanel(int _1, ConfigDataBattlePassInfo _1, int _1, int _1, ConfigDataBattlePassActivationShowInfo _1, ConfigDataBattlePassActivationShowInfo _1)
	{
		bool flag = !BattlePassUtil.IsNormalActivationBought(_1);
		UpdateMiddlePanel(_1);
		m_normalBattlePassItemCtrl.UpdateItem(_1, _1, _1: false, _1);
		if (BattlePassUtil.HasAdvanceActivation())
		{
			m_premiumBattlePassItemCtrl.gameObject.SetActiveSafely(_1: true);
			m_premiumBattlePassItemCtrl.UpdateItem(_1, _1, flag, _1);
		}
		else
		{
			m_premiumBattlePassItemCtrl.gameObject.SetActiveSafely(_1: false);
		}
	}

	private void UpdateMiddlePanel(ConfigDataBattlePassInfo _1)
	{
		ConfigDataUtils._0024MGb(_1.RewardNameStrKey);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1.RewardItemId);
		m_noSkinItemCtrl.SetItemInfo(configDataItemInfo);
		m_noSkinItemCount.SetTextSafely("X" + _1.RewardQuantShow);
		m_skinItemIds.Clear();
		m_skinItemIds.AddRange(_1.RewardSkinItemIds);
		SetSpineSwitchStop(true, false);
		if (m_skinItemIds.Count > 0)
		{
			SetSpineSwitchStop(false, false);
		}
	}

	private IEnumerator StartUpdateSpineCoroutine()
	{
		while (true)
		{
			yield return new WaitForSeconds(10f);
			while (m_isActorSpeaking)
			{
				yield return null;
			}
			m_heroWrapState.SetToUIStateExtra("Out", _1: false, _1: true, delegate
			{
				m_heroWrapState.SetToUIStateExtra("In");
				UpdateActorSpine();
			});
		}
	}

	private void UpdateActorSpine()
	{
		if (m_skinItemIds.Count == 0)
		{
			return;
		}
		m_curSkinItemIndex++;
		m_curSkinItemIndex %= m_skinItemIds.Count;
		int num = m_skinItemIds.get_Item(m_curSkinItemIndex);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(num);
		int num2 = ((configDataItemInfo != null && configDataItemInfo.FunParams.Count > 0) ? configDataItemInfo.FunParams.get_Item(0) : 0);
		ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(num2);
		if (configDataCharacterShowInfo == null)
		{
			Debug.LogErrorFormat("can not find character show config for skinItemId {0}", num);
			return;
		}
		m_heroWrap.SetActor(num2, EFlatActorRootType.ActorSkin, EFlatActorResourceType.CharacterShow, EFlatActorType.Spine);
		m_heroWrap.SetNormalColor();
		ConfigDataPerformanceInfo configDataPerformanceInfo = ConfigDataLoader.Instance.GetConfigDataPerformanceInfo(configDataCharacterShowInfo.VoicePerfermanceId);
		if (configDataPerformanceInfo == null || configDataPerformanceInfo.CharacterPerformances_ID.Count < 1)
		{
			Debug.LogErrorFormat("can not find performance config for character show {0}", configDataCharacterShowInfo.ID);
			return;
		}
		ConfigDataCharacterPerformanceInfo configDataCharacterPerformanceInfo = ConfigDataLoader.Instance.GetConfigDataCharacterPerformanceInfo(configDataPerformanceInfo.CharacterPerformances_ID.get_Item(0));
		AudioPlayUtility.StopAudio(BlackJack.BJFramework.Runtime.AudioType.NpcSpeech);
		string voice = configDataCharacterPerformanceInfo.Voice;
		if (voice != string.Empty)
		{
			m_isActorSpeaking = true;
			AudioPlayUtility.PlaySpeechSound(voice, () =>
			{
				m_isActorSpeaking = false;
			});
		}
	}

	public void RefreshBattlePassItem()
	{
		m_normalBattlePassItemCtrl.RefreshItem();
		if (BattlePassUtil.HasAdvanceActivation())
		{
			m_premiumBattlePassItemCtrl.RefreshItem();
		}
	}

	public void PlayVoice()
	{
	}

	public void StopVoice()
	{
		AudioPlayUtility.StopAudio(BlackJack.BJFramework.Runtime.AudioType.NpcSpeech);
	}

	public void SetSpineSwitchStop(bool _1, bool _1 = false)
	{
		if (_1)
		{
			if (m_spineCorutine != null)
			{
				StopCoroutine(m_spineCorutine);
				m_spineCorutine = null;
			}
			return;
		}
		if (_1)
		{
			m_heroWrapState.SetToUIStateExtra("Out", _1: false, _1: true, delegate
			{
				m_heroWrapState.SetToUIStateExtra("In");
				UpdateActorSpine();
			});
		}
		else
		{
			UpdateActorSpine();
		}
		if (m_spineCorutine != null)
		{
			StopCoroutine(m_spineCorutine);
			m_spineCorutine = null;
		}
		m_spineCorutine = StartCoroutine("StartUpdateSpineCoroutine");
	}

	public UIProcess GetShowActiveProcess()
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_activeShowCtrl, "Show"));
	}

	private void OnBattlePassItemPurchaseButtonClick(UIControllerBase _1)
	{
		if (EventOnBattlePassItemPurchaseButtonClick != null)
		{
			EventOnBattlePassItemPurchaseButtonClick(_1);
		}
	}
}
