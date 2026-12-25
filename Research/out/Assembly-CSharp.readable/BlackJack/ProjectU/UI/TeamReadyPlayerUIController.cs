using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TeamReadyPlayerUIController : UIControllerBase, IDragHandler, IEventSystemHandler, IBeginDragHandler, IEndDragHandler
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_mainStateCtrl;

	[AutoBind("./NumImage", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_numStateCtrl;

	[AutoBind("./Line/Text", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_nameText;

	[AutoBind("./Line/NameTagDummy", AutoBindAttribute.InitState.NotInit, false)]
	private Transform m_nameTagDummy;

	[AutoBind("./Hero/HeroBg", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_bgImage;

	[AutoBind("./Hero/HeroIcon", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_iconImage;

	[AutoBind("./Hero/HeroFrameImage", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_frameRoot;

	[AutoBind("./Hero/LevelImage/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_levelText;

	[AutoBind("./BlessingGroup", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_blessingGroup;

	[AutoBind("./BlessingGroup/BlessingBtn", AutoBindAttribute.InitState.NotInit, false)]
	private ButtonEx m_blessingBtn;

	[AutoBind("./BlessingGroup/Tips", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_blessingTips;

	[AutoBind("./BlessingGroup/Tips/TitleText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_blessingTipsTitle;

	[AutoBind("./BlessingGroup/Tips/DescGroup/DescText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_blessingTipsDesc;

	public Action<PointerEventData, TeamReadyPlayerUIController> actionOnBeginDrag;

	public Action<PointerEventData, TeamReadyPlayerUIController> actionOnEndDrag;

	public Action<PointerEventData, TeamReadyPlayerUIController> actionOnDrag;

	private TeamPlayerContext m_context;

	private int m_slotId;

	public int slotId => m_slotId;

	public TeamPlayerContext context => m_context;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_blessingBtn.onClick.AddListener(OnBlessingBtnClick);
		EventTriggerListener eventTriggerListener = EventTriggerListener.Get(m_blessingBtn.gameObject);
		eventTriggerListener.onDeselect = (EventTriggerListener.VoidDelegate)Delegate.Combine(eventTriggerListener.onDeselect, (EventTriggerListener.VoidDelegate)((GameObject p1) =>
		{
			m_blessingTips.SetActiveSafely(p2: false);
		}));
	}

	public void OnDrag(PointerEventData p1)
	{
		if (actionOnDrag != null)
		{
			actionOnDrag(p1, this);
		}
	}

	public void OnBeginDrag(PointerEventData p1)
	{
		if (actionOnBeginDrag != null)
		{
			actionOnBeginDrag(p1, this);
		}
	}

	public void OnEndDrag(PointerEventData p1)
	{
		if (actionOnEndDrag != null)
		{
			actionOnEndDrag(p1, this);
		}
	}

	public void SetIndex(int p1)
	{
		m_slotId = p1;
		m_numStateCtrl.SetToUIStateExtra((p1 + 1).ToString());
	}

	public void SetPlayer(TeamPlayerContext p1)
	{
		m_context = p1;
		m_nameText.text = p1.playerName;
		UIUtility.SetPlayerNameplate(m_nameTagDummy, p1.nameplateId);
		m_levelText.text = p1.level.ToString();
		UIUtility.SetPlayerHeadIcon(p1.headIconId, m_iconImage, m_bgImage, m_frameRoot.transform, p5: false, !p1.isHeadFrameSet);
		if (p1.isLeader)
		{
			m_mainStateCtrl.SetToUIStateExtra("Captain");
		}
		else if (p1.isReady)
		{
			m_mainStateCtrl.SetToUIStateExtra("TeammemReady");
		}
		else
		{
			m_mainStateCtrl.SetToUIStateExtra("Teammember");
		}
		if (p1.secretBuffId > 0)
		{
			m_blessingGroup.SetActiveSafely(p2: true);
			ConfigDataActorBufInfo configDataActorBufInfo = ConfigDataLoader.Instance.GetConfigDataActorBufInfo(p1.secretBuffId);
			m_blessingTipsTitle.text = ConfigDataUtils._0024Shb(configDataActorBufInfo.NameDescStrKey);
			m_blessingTipsDesc.text = ConfigDataUtils._0024Shb(configDataActorBufInfo.BuffDescStrKey);
		}
		else
		{
			m_blessingGroup.SetActiveSafely(p2: false);
		}
	}

	private void OnBlessingBtnClick()
	{
		m_blessingTips.SetActiveSafely(!m_blessingTips.activeSelf);
	}
}
