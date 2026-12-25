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
		GameObject p = GameObjectInstanteUtil.Instantiate(AssetUtility.GetAsset<GameObject>("Assets/GameProject/RuntimeAssets/UI/UIPrefab/SearchGodPrefab_ABS/SearchGodSkillDescUIPrefab.prefab"), gameObject.transform);
		m_skillDescCtrl = GameObjectUtility.AddControllerToGameObject<SouShenCardSkillDetailUIController>(p);
		m_skillDescCtrl.SetActiveSafely(p2: false);
	}

	public void ShowSkillDesc(int p1, SkillTypeEnum p2, bool p3)
	{
		m_skillDescCtrl.ShowSkillDesc(p1, p2, p3);
	}

	public void ShowBufDesc(int p1)
	{
		m_skillDescCtrl.ShowSingleBufDesc(p1);
	}

	public UIProcess GetShowOrCloseUIProcess(bool p1, bool p2 = false)
	{
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Parallel, new UIPlayingEffectInfo(m_mainStateCtrl, (!p1) ? (p2 ? "CloseLeft" : "Close") : (p2 ? "ShowLeft" : "Show"), p3: false, p4: true));
	}

	public void UpdatePanel(int p1, int p2, StaticActor p3, SouShenCharacterCard p4, bool p5)
	{
		m_groupId = p1;
		m_cardId = p2;
		m_cardDetailPanelCtrl.UpdatePanel(p1, p2, p3, p4, p5);
		m_getPathPanelCtrl.UpdatePanel(p2);
	}

	public void AttachCardItem(int p1)
	{
		SouShenCardItemUIController souShenCardItemUIController = m_cardDummy.GetComponentInChildren<SouShenCardItemUIController>(includeInactive: true);
		if (souShenCardItemUIController == null)
		{
			souShenCardItemUIController = GameObjectUtility.AddControllerToGameObject<SouShenCardItemUIController>(GameObjectInstanteUtil.Instantiate(SouShenCardItemUIController.GetCardGameObject(), m_cardDummy.transform));
		}
		souShenCardItemUIController.UpdateItem(0, p1, p3: true, 1, p5: false, p6: false);
		souShenCardItemUIController.ShowCardSelf();
	}

	public void DetachCardItem()
	{
		SouShenCardItemUIController componentInChildren = m_cardDummy.GetComponentInChildren<SouShenCardItemUIController>();
		if (componentInChildren != null)
		{
			componentInChildren.SetActiveSafely(p2: false);
		}
	}

	private void OnSkillClick(int p1, SkillTypeEnum p2)
	{
		if (EventOnSkillClick != null)
		{
			EventOnSkillClick(p1, p2);
		}
	}

	private void OnContentLinkTextClick(string p1, string p2)
	{
		if (EventOnContentLinkTextClick != null)
		{
			EventOnContentLinkTextClick(p1, p2);
		}
	}
}
