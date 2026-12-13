using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class SouShenCardDetailUIController : UIControllerBase
{
	private int m_cardId;

	private int m_groupId;

	private SouShenCardDetailGetPathPanelUIController m_getPathPanelCtrl;

	private SouShenCardDetailPanelUIController m_cardDetailPanelCtrl;

	private SouShenCardSkillDetailUIController m_skillDescCtrl;

	public Action<int, SkillTypeEnum> EventOnSkillClick;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainStateCtrl;

	[AutoBind("./Detail/RightGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_rightPanelRoot;

	[AutoBind("./Detail/leftGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_getPathPanelRoot;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backButton;

	[AutoBind("./CardDummy", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_cardDummy;

	public SouShenCardDetailGetPathPanelUIController GetPathPanelCtrl => m_getPathPanelCtrl;

	public SouShenCardDetailPanelUIController CardDetailPanelCtrl => m_cardDetailPanelCtrl;

	public event Action<string, string> EventOnContentLinkTextClick;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_getPathPanelCtrl = GameObjectUtility.AddControllerToGameObject<SouShenCardDetailGetPathPanelUIController>(m_getPathPanelRoot);
		m_cardDetailPanelCtrl = GameObjectUtility.AddControllerToGameObject<SouShenCardDetailPanelUIController>(m_rightPanelRoot);
		SouShenCardDetailPanelUIController cardDetailPanelCtrl = m_cardDetailPanelCtrl;
		cardDetailPanelCtrl.EventOnSkillClick = (Action<int, SkillTypeEnum>)Delegate.Combine(cardDetailPanelCtrl.EventOnSkillClick, new Action<int, SkillTypeEnum>(OnSkillClick));
		m_cardDetailPanelCtrl.EventOnContentLinkTextClick += OnContentLinkTextClick;
		GameObject gameObject = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPrefab_ABS/SearchGodSkillDescUIPrefab.prefab"), base.gameObject.transform);
		m_skillDescCtrl = GameObjectUtility.AddControllerToGameObject<SouShenCardSkillDetailUIController>(gameObject);
		m_skillDescCtrl.SetActiveSafely(_1: false);
	}

	public void ShowSkillDesc(int _1, SkillTypeEnum _1, bool _1)
	{
		m_skillDescCtrl.ShowSkillDesc(_1, _1, _1);
	}

	public void ShowBufDesc(int _1)
	{
		m_skillDescCtrl.ShowSingleBufDesc(_1);
	}

	public UIProcess GetShowOrCloseUIProcess(bool _1, bool _1 = false)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, (!_1) ? (_1 ? "CloseLeft" : "Close") : (_1 ? "ShowLeft" : "Show"), false, true));
	}

	public void UpdatePanel(int _1, int _1, StaticActor _1, SouShenCharacterCard _1, bool _1)
	{
		m_groupId = _1;
		m_cardId = _1;
		m_cardDetailPanelCtrl.UpdatePanel(_1, _1, _1, _1, _1);
		m_getPathPanelCtrl.UpdatePanel(_1);
	}

	public void AttachCardItem(int _1)
	{
		SouShenCardItemUIController souShenCardItemUIController = m_cardDummy.GetComponentInChildren<SouShenCardItemUIController>(includeInactive: true);
		if (souShenCardItemUIController == null)
		{
			souShenCardItemUIController = GameObjectUtility.AddControllerToGameObject<SouShenCardItemUIController>(GameObjectInstanteUtil.Instantiate(SouShenCardItemUIController.GetCardGameObject(), m_cardDummy.transform));
		}
		souShenCardItemUIController.UpdateItem(0, _1, true, 1, false, false);
		souShenCardItemUIController.ShowCardSelf();
	}

	public void DetachCardItem()
	{
		SouShenCardItemUIController componentInChildren = m_cardDummy.GetComponentInChildren<SouShenCardItemUIController>();
		if (componentInChildren != null)
		{
			componentInChildren.SetActiveSafely(_1: false);
		}
	}

	private void OnSkillClick(int _1, SkillTypeEnum _1)
	{
		if (EventOnSkillClick != null)
		{
			EventOnSkillClick(_1, _1);
		}
	}

	private void OnContentLinkTextClick(string _1, string _1)
	{
		if (EventOnContentLinkTextClick != null)
		{
			EventOnContentLinkTextClick(_1, _1);
		}
	}
}
