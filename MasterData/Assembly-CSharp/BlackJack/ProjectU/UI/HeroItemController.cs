using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HeroItemController : UIControllerBase, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerClickHandler
{
	public enum FormationType
	{
		Normal,
		Reinforce
	}

	private ScrollItemBaseUIController m_scrollItemCtrl;

	public Func<List<FormationStaticActor>> GetFormationListFunc;

	private string m_ownerUserId;

	private bool m_isLocked;

	private FormationStaticActor m_formationActor;

	private StaticActor m_staticActor;

	private RectTransform m_parentTransform;

	private Camera m_canvasCamera;

	private Vector2 m_tempScreenPosition;

	private FormationType m_formationType;

	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected RectTransform m_transform;

	[AutoBind("./HeadBgIcon", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_heroBgIcon;

	[AutoBind("./HeadIcon", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_heroIcon;

	[AutoBind("./Lock", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_lock;

	[AutoBind("./PropertyDummy", AutoBindAttribute.InitState.NotInit, false)]
	protected Transform m_propertyDummy;

	[AutoBind("./LevelRoot", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_levelRoot;

	[AutoBind("./LevelRoot/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_levelText;

	[AutoBind("./BattleAssistIcon", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_battleAssistIcon;

	[AutoBind("./FetterBuff", AutoBindAttribute.InitState.NotInit, false)]
	protected GameObject m_fetterBuff;

	[AutoBind("./Up", AutoBindAttribute.InitState.Inactive, false)]
	protected GameObject m_upObj;

	[AutoBind("./ZhuIcon", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_friendAidGameObj;

	[AutoBind("./ChuanGongGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_chuanGongGo;

	[AutoBind("./YongBingGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_yongBingGroup;

	[AutoBind("./Time", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_leftTimeUIState;

	[AutoBind("./Time/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_leftTimeOranceText;

	[AutoBind("./Time/Text01", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_leftTimeRedtext;

	[AutoBind("./GreyUp", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_greyUpObj;

	[AutoBind("./HeroIcon", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_hunLianParent;

	[AutoBind("./HeroIcon/QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_slotToCharQuImg;

	[AutoBind("./HeroIcon/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_slotToCharImage;

	[AutoBind("./SpecialGroup", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_specialGroup;

	[AutoBind("./LeaderGroup", AutoBindAttribute.InitState.Inactive, true)]
	public GameObject m_leaderGroup;

	[AutoBind("./LingQiGroup", AutoBindAttribute.InitState.Inactive, false)]
	public GameObject m_relicGroup;

	[AutoBind("./MarkImage", AutoBindAttribute.InitState.Inactive, false)]
	private GameObject m_ctridionalSytelImage;

	[AutoBind("./YuanXi", AutoBindAttribute.InitState.Inactive, false)]
	private GameObject m_reinforceGroup;

	[AutoBind("./CannotHouYuan", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_canNotReinforceGroup;

	[AutoBind("./CannotHouYuan/ImageBorder", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_canNotReinforceTxt;

	[AutoBind("./HouYuanIcon/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_reinforceIcon;

	[AutoBind("./HouYuanIcon/BlackImage", AutoBindAttribute.InitState.NotInit, false)]
	private GameObject m_reinforceIconGrey;

	[AutoBind("./Shangzhen", AutoBindAttribute.InitState.Inactive, false)]
	private GameObject m_hasFormationGroup;

	[AutoBind("./ShangZhenArrow", AutoBindAttribute.InitState.Inactive, false)]
	private GameObject m_shangZhenArrow;

	private bool m_isDisableUpdate;

	private bool m_isPointDown;

	private Vector3 m_pointDownPos;

	private bool m_isCheckDragState;

	private bool m_isDrag4Formation;

	private int m_pointerId = int.MaxValue;

	private ActorSignCareerCtrl m_careerCtrl;

	public ScrollItemBaseUIController ScrollItemCtrl
	{
		get
		{
			if (m_scrollItemCtrl == null)
			{
				m_scrollItemCtrl = gameObject.GetComponent<ScrollItemBaseUIController>();
				m_scrollItemCtrl.Init(this);
			}
			return m_scrollItemCtrl;
		}
	}

	private bool LearnedReinforce
	{
		get
		{
			if (m_formationType == FormationType.Normal || m_formationActor == null)
			{
				return true;
			}
			if (!m_formationActor.CheckByState(FormationStaticActor.State.LearnedReinforceState))
			{
				return false;
			}
			return true;
		}
	}

	public int CharacterId => m_staticActor._0024QeC();

	public event Action<int, string> EventOnDragBegin;

	public event Action<Vector2> EventOnDraging;

	public event Action<Vector2> EventOnDragEnd;

	public event Action<int, string> EventOnClick;

	public override void Clear()
	{
		base.Clear();
		EventOnDragBegin = null;
		EventOnDraging = null;
		EventOnDragEnd = null;
	}

	public void Initialize(FormationStaticActor _1, FormationType _1 = FormationType.Normal)
	{
		m_formationActor = _1;
		m_formationType = _1;
		bool flag = _1.CheckByState(FormationStaticActor.State.LockState);
		bool flag2 = _1.CheckByState(FormationStaticActor.State.FetterBuffActiveState);
		Initialize(_1.m_staticActor, flag, flag2, _1.m_userId, _1.m_star, _1.m_skinId);
	}

	public void Initialize(StaticActor _1, bool _1, bool _1, string _1, int _1 = 0, int _1 = 0)
	{
		m_staticActor = _1;
		m_isLocked = _1;
		m_ownerUserId = _1;
		if (m_staticActor == null)
		{
			Debug.LogError("操作的角色为空");
			return;
		}
		UIUtility.SetSmallHeadIcon(m_heroIcon, m_heroBgIcon, m_staticActor._0024QeC(), _1: true, _1, _1);
		m_careerCtrl = ActorSignCareerCtrl.SetInfo(m_staticActor, m_propertyDummy);
		m_levelText.text = m_staticActor._0024fbC().ToString();
		if (BattleStaticVar.battleType == BattleType.BattleType_EightDiagram)
		{
			HandleBattleAssistForEightDiagram();
		}
		else
		{
			List<int> list = m_staticActor._0024ZfC();
			if (m_formationType == FormationType.Normal && m_staticActor._0024aFC() && list.Count > 0)
			{
				ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(list.get_Item(0));
				m_battleAssistIcon.sprite = AssetUtility.GetSprite(configDataBattleAssistInfo.Icon);
				m_battleAssistIcon.SetActiveSafely(_1: true);
			}
			else
			{
				m_battleAssistIcon.SetActiveSafely(_1: false);
			}
		}
		m_lock.SetActiveSafely(m_isLocked && m_formationType == FormationType.Normal);
		bool flag = IsGDTribulationLeader();
		if (BattleHelper._0024PUb())
		{
			int num = GameStaticVar.gamePlayer._0024fgD();
			m_specialGroup.SetActiveSafely(!flag && GDTribulationMainUtil.IsSPCharacter(num, m_staticActor));
		}
		else
		{
			m_specialGroup.SetActiveSafely(_1: false);
		}
		m_leaderGroup.SetActiveSafely(flag);
		m_relicGroup.SetActiveSafely(BattleHelper._0024qUb(m_staticActor._0024QeC()));
		if (m_fetterBuff != null)
		{
			m_fetterBuff.SetActiveSafely(_1);
		}
		if (m_upObj != null)
		{
			m_upObj.SetActiveSafely(m_formationActor != null && m_formationActor.CheckByState(FormationStaticActor.State.IsUpState));
		}
		SetFriendAidState(m_ownerUserId != GameStaticVar.gamePlayer._0024PeD());
		StaticActorSourceFromType staticActorSourceFromType = m_staticActor._0024PGD();
		m_chuanGongGo.SetActiveSafely(staticActorSourceFromType == StaticActorSourceFromType.ESKongFu);
		bool flag2 = (staticActorSourceFromType == StaticActorSourceFromType.Mercenary || staticActorSourceFromType == StaticActorSourceFromType.PeakArenaPublicBox) && BattleStaticVar.battleType != BattleType.BattleType_SkillEffectPreview;
		m_yongBingGroup.SetActiveSafely(flag2);
		HandleCloudGalleryUI();
		UpdateHunLianGodDemon();
		UpdateReinforceUI();
		UpdateSpecialUI();
	}

	public void DisableUpdate()
	{
		m_isDisableUpdate = true;
	}

	public void SetFriendAidState(bool _1 = false)
	{
		m_friendAidGameObj.SetActiveSafely(_1);
	}

	protected void Update()
	{
		if (m_isDisableUpdate || !m_isPointDown)
		{
			return;
		}
		if (m_isCheckDragState)
		{
			Vector3 vector = GetCurrentTouchPosition() - m_pointDownPos;
			if ((double)vector.magnitude >= (double)Screen.width * 0.01)
			{
				if (Mathf.Atan2(vector.y, Mathf.Abs(vector.x)) * 57.29578f > 20f)
				{
					OnDragBegin(GetCurrentTouchPosition());
					m_isDrag4Formation = true;
				}
				else
				{
					EventSystem.current.pixelDragThreshold = 5;
				}
				m_isCheckDragState = false;
			}
		}
		if (m_isDrag4Formation)
		{
			OnDrag(GetCurrentTouchPosition());
		}
	}

	protected void OnApplicationFocus(bool _1)
	{
		if (!_1 && !m_isDisableUpdate)
		{
			m_heroIcon.color = Color.white;
			m_heroBgIcon.color = Color.white;
			m_isPointDown = false;
			if (EventSystem.current != null)
			{
				EventSystem.current.pixelDragThreshold = 5;
			}
			if (m_isDrag4Formation)
			{
				OnDragEnd(m_tempScreenPosition);
			}
			m_isDrag4Formation = false;
			m_pointerId = int.MaxValue;
		}
	}

	public void InitDragEvent(Action<int, string> _1, Action<Vector2> _1, Action<Vector2> _1, Action<int, string> _1)
	{
		EventOnDragBegin += _1;
		EventOnDraging += _1;
		EventOnDragEnd += _1;
		EventOnClick += _1;
	}

	public void RegisterItemNeedFillEvent(Action<UIControllerBase> _1)
	{
		ScrollItemCtrl.EventOnUIItemNeedFill = _1;
	}

	public void SetRectPosition(Vector2 _1)
	{
		if (m_isDisableUpdate)
		{
			if (m_parentTransform == null)
			{
				m_parentTransform = m_transform.GetComponentInParent<Canvas>().GetComponent<RectTransform>();
			}
			if (m_canvasCamera == null)
			{
				m_canvasCamera = m_transform.GetComponentInParent<Camera>();
			}
			if (RectTransformUtility.ScreenPointToLocalPointInRectangle(m_parentTransform, _1, m_canvasCamera, out var localPoint))
			{
				m_transform.anchoredPosition = localPoint;
			}
		}
	}

	private Vector3 GetCurrentTouchPosition()
	{
		if (Input.touchCount == 1)
		{
			return Input.GetTouch(0).position;
		}
		return m_pointDownPos;
	}

	private void OnDragBegin(Vector3 _1)
	{
		if (!m_isLocked && LearnedReinforce)
		{
			if (EventOnDragBegin != null)
			{
				EventOnDragBegin(m_staticActor._0024QeC(), m_ownerUserId);
			}
			AudioPlayUtility.PlaySoundIndependently("UI_Combat_SpiritItem_PickUp");
			m_heroIcon.color = Color.gray;
			m_heroBgIcon.color = Color.gray;
		}
	}

	private void OnDrag(Vector3 _1)
	{
		if (!m_isLocked && LearnedReinforce)
		{
			m_tempScreenPosition = _1;
			if (EventOnDraging != null)
			{
				EventOnDraging(_1);
			}
		}
	}

	private void OnDragEnd(Vector3 _1)
	{
		if (!m_isLocked && LearnedReinforce && EventOnDragEnd != null)
		{
			EventOnDragEnd(_1);
		}
	}

	public void OnPointerDown(PointerEventData _1)
	{
		if (m_pointerId == int.MaxValue)
		{
			m_pointerId = _1.pointerId;
			m_isPointDown = true;
			m_isCheckDragState = true;
			m_isDrag4Formation = false;
			m_pointDownPos = _1.position;
			EventSystem.current.pixelDragThreshold = 10000;
		}
	}

	public void OnPointerUp(PointerEventData _1)
	{
		if (m_pointerId == _1.pointerId)
		{
			m_heroIcon.color = Color.white;
			m_heroBgIcon.color = Color.white;
			m_isPointDown = false;
			if (EventSystem.current != null)
			{
				EventSystem.current.pixelDragThreshold = 5;
			}
			if (m_isDrag4Formation)
			{
				OnDragEnd(_1.position);
			}
			m_isDrag4Formation = false;
			m_pointerId = int.MaxValue;
		}
	}

	public void OnPointerClick(PointerEventData _1)
	{
		if (!m_isDrag4Formation && EventOnClick != null)
		{
			EventOnClick(m_staticActor._0024QeC(), m_ownerUserId);
		}
	}

	private void HandleBattleAssistForEightDiagram()
	{
		if (BattleStaticVar.battleType == BattleType.BattleType_EightDiagram)
		{
			ConfigDataBattleAssistInfo battleAssistInfoForActorInEightDiagram = EightDiagramUtils.GetBattleAssistInfoForActorInEightDiagram(m_staticActor._0024QeC());
			if (battleAssistInfoForActorInEightDiagram == null)
			{
				m_battleAssistIcon.SetActiveSafely(_1: false);
				return;
			}
			m_battleAssistIcon.sprite = AssetUtility.GetSprite(battleAssistInfoForActorInEightDiagram.Icon);
			m_battleAssistIcon.SetActiveSafely(_1: true);
		}
	}

	private void HandleCloudGalleryUI()
	{
		if (BattleStaticVar.battleType == BattleType.BattleType_CloudGallery)
		{
			int num = CloudGalleryHelper.ActorLeftUseCount(m_staticActor._0024QeC());
			if (num > 2 || num == 0)
			{
				m_leftTimeUIState.SetActiveSafely(_1: false);
			}
			else if (num == 2)
			{
				m_leftTimeUIState.SetToUIStateExtra("Orange", true);
				m_leftTimeOranceText.text = 2.ToString();
			}
			else
			{
				m_leftTimeUIState.SetToUIStateExtra("Red", true);
				m_leftTimeRedtext.text = 1.ToString();
			}
			m_greyUpObj.SetActiveSafely(_1: false);
			bool flag = CloudGalleryHelper.IsBonusActor(m_staticActor._0024QeC());
			m_upObj.SetActiveSafely(flag);
		}
	}

	private void UpdateHunLianGodDemon()
	{
		if (m_formationType != FormationType.Normal)
		{
			return;
		}
		CharacterDetailDataType characterDetailDataType = BattleHelper._0024QUb();
		int charJoinedToGodDemonId = CustomizedCharacterUIUtility.GetCharJoinedToGodDemonId(characterDetailDataType, m_staticActor._0024QeC());
		IStaticActor staticActorPreview = CustomizedCharacterUIUtility.GetStaticActorPreview(characterDetailDataType, charJoinedToGodDemonId);
		List<FormationStaticActor> list = ((GetFormationListFunc != null) ? GetFormationListFunc() : null);
		bool flag = false;
		if (staticActorPreview != null && list != null)
		{
			foreach (FormationStaticActor item in list)
			{
				if (item.CharacterId == charJoinedToGodDemonId && item.m_staticActor._0024oGD().SourceFrom == m_staticActor._0024oGD().SourceFrom)
				{
					flag = true;
					break;
				}
			}
		}
		m_hunLianParent.SetActiveSafely(flag);
		if (flag)
		{
			int num = staticActorPreview._0024ReC();
			m_slotToCharImage.sprite = AssetUtility.GetSprite(staticActorPreview._0024mGd().GetCharacterCircleHeadIconPath(num));
			UIUtility.SetCircleRarityImgByCharId(staticActorPreview._0024QeC(), staticActorPreview._0024IbC(), m_slotToCharQuImg);
		}
	}

	private void UpdateReinforceUI()
	{
		m_reinforceGroup.SetActiveSafely(_1: false);
		m_hasFormationGroup.SetActiveSafely(_1: false);
		if (m_reinforceIcon == null)
		{
			return;
		}
		m_reinforceIcon.transform.parent.SetActiveSafely(_1: false);
		if (m_formationActor == null || !ReinforceHelper._0024gvb())
		{
			return;
		}
		switch (m_formationType)
		{
		case FormationType.Normal:
			m_reinforceGroup.SetActiveSafely(m_formationActor.CheckByState(FormationStaticActor.State.ReinforceState));
			m_levelRoot.SetActiveSafely(_1: true);
			m_reinforceIcon.transform.parent.SetActiveSafely(_1: false);
			m_canNotReinforceGroup.SetActiveSafely(_1: false);
			m_careerCtrl.SetDark(_1: false);
			break;
		case FormationType.Reinforce:
			m_hasFormationGroup.SetActiveSafely(m_formationActor.CheckByState(FormationStaticActor.State.FormationState));
			m_levelRoot.SetActiveSafely(_1: false);
			m_reinforceIconGrey.SetActiveSafely(_1: false);
			m_reinforceIcon.transform.parent.SetActiveSafely(_1: true);
			if (m_staticActor._0024hCC())
			{
				m_canNotReinforceGroup.SetActiveSafely(m_isLocked);
				m_canNotReinforceTxt.SetActiveSafely(_1: false);
				m_reinforceIcon.SetActiveSafely(_1: true);
				string text = SkillUIInfo._0024VSb(ReinforceHelper._0024ivb(m_staticActor), SkillTypeEnum.PositiveSkill);
				m_reinforceIcon.sprite = AssetUtility.GetSprite(text);
				m_careerCtrl.SetDark(m_isLocked);
			}
			else
			{
				m_canNotReinforceGroup.SetActiveSafely(_1: true);
				m_canNotReinforceTxt.SetActiveSafely(_1: true);
				m_reinforceIcon.SetActiveSafely(_1: false);
				m_careerCtrl.SetDark(_1: true);
			}
			break;
		}
	}

	private void UpdateSpecialUI()
	{
		m_ctridionalSytelImage.SetActiveSafely(_1: false);
		m_shangZhenArrow.SetActiveSafely(_1: false);
		if (m_formationActor != null)
		{
			switch (BattleStaticVar.battleType)
			{
			case BattleType.BattleType_CTriditionalStyle:
				m_ctridionalSytelImage.SetActiveSafely(m_formationActor.CheckByState(FormationStaticActor.State.IsCurChar));
				break;
			case BattleType.BattleType_WuDaoCup:
				m_shangZhenArrow.SetActiveSafely(m_formationActor.CheckByState(FormationStaticActor.State.IsLeiZhu));
				break;
			}
		}
	}

	private bool IsGDTribulationLeader()
	{
		if (m_staticActor != null && BattleHelper._0024PUb())
		{
			return GameStaticVar.gamePlayer._0024ysd(m_staticActor._0024QeC());
		}
		return false;
	}
}
