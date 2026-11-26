using Assets.Scripts.Gameplay.UI.Page;
using Assets.Scripts.Gameplay.UI.Page.TeamMatch;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class TeamMatchMaterialItem : UIModule, ITeamMatchItem
{
	protected const string IMG_RT = "img_RT";

	protected const string IMG_HERO_MASK = "img_hero_mask";

	protected const string IMG_HERO = "img_hero";

	protected const string LIST_HERO = "list_hero";

	protected const string STATE_LEADER = "state_leader";

	protected const string ANIMATOR_PLAYER = "animator_player";

	protected const string GB_READYED = "gb_readyed";

	protected const string GB_NOT_READY = "gb_notReady";

	protected const string BTN_DELETE_ROLE = "btn_deleteRole";

	protected const string IMG_POS = "img_pos";

	protected const string TXT_POS = "txt_pos";

	protected const string TXT_LEVEL = "txt_level";

	protected const string TXT_NAME = "txt_name";

	protected const string IMG_GENDER = "img_gender";

	protected const string BTN_CHANGE_HERO = "btn_changeHero";

	protected const string BTN_CHANGE = "btn_change";

	protected const string GB_ROTROOT = "gb_rotroot";

	protected const string BTN_DETAIL = "btn_detail";

	protected const string BTN_INVITE = "btn_invite";

	protected const string BTN_GAMEPAD_SUBMIT = "btn_gamepad_submit";

	protected LListBinderModuleWrap<TeamMatchMaterialHeroICardItem> m_listHero;

	private bool m_isMobile;

	private LImage m_ImgHero;

	private LImage m_ImgHeroMask;

	private Animator m_AnimatorSlot;

	private LRawImage m_img_RT;

	private RectTransform m_gb_readyed;

	private RectTransform m_gb_notReady;

	private LButton m_btn_deleteRole;

	private LButton m_btnChange;

	private LButton m_btnDetail;

	private LButton m_btnInvite;

	private LImage m_imgPos;

	private LTextMeshProUGUI m_txtPos;

	private RectTransform m_stateLeader;

	private LTextMeshProUGUI m_txtName;

	private LTextMeshProUGUI m_txtLevel;

	private LImage m_img_gender;

	private RectTransform m_gb_rotroot;

	private LButton m_btnChangeHero;

	private LButton m_btnGamepadSubmit;

	public override void BindComponent()
	{
		base.BindComponent();
		m_listHero = new LListBinderModuleWrap<TeamMatchMaterialHeroICardItem>("list_hero", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listHero.Dispose();
	}

	public override void Created()
	{
		m_ImgHero = bind.Get<RectTransform>("img_hero").GetComponent<LImage>();
		m_ImgHeroMask = bind.Get<RectTransform>("img_hero_mask").GetComponent<LImage>();
		m_AnimatorSlot = bind.Get<RectTransform>("animator_player").GetComponent<Animator>();
		m_img_RT = bind.Get<RectTransform>("img_RT").GetComponent<LRawImage>();
		m_gb_readyed = bind.Get<RectTransform>("gb_readyed");
		m_gb_notReady = bind.Get<RectTransform>("gb_notReady");
		m_btn_deleteRole = bind.Get<RectTransform>("btn_deleteRole").GetComponent<LButton>();
		m_stateLeader = bind.Get<RectTransform>("state_leader");
		m_txtPos = bind.Get<RectTransform>("txt_pos").GetComponent<LTextMeshProUGUI>();
		m_imgPos = bind.Get<RectTransform>("img_pos").GetComponent<LImage>();
		m_txtName = bind.Get<RectTransform>("txt_name").GetComponent<LTextMeshProUGUI>();
		m_txtLevel = bind.Get<RectTransform>("txt_level").GetComponent<LTextMeshProUGUI>();
		m_img_gender = bind.Get<RectTransform>("img_gender").GetComponent<LImage>();
		m_btnChange = bind.Get<RectTransform>("btn_change").GetComponent<LButton>();
		m_btnDetail = bind.Get<RectTransform>("btn_detail").GetComponent<LButton>();
		m_btnInvite = bind.Get<RectTransform>("btn_invite").GetComponent<LButton>();
		m_gb_rotroot = bind.Get<RectTransform>("gb_rotroot");
		m_btnChangeHero = bind.Get<RectTransform>("btn_changeHero").GetComponent<LButton>();
		m_btnGamepadSubmit = bind.Get<RectTransform>("btn_gamepad_submit")?.GetComponent<LButton>();
	}

	public void InitUI(TeamMatchItemBaseSet baseSet)
	{
		TeamMatchMaterialItemSet obj = baseSet as TeamMatchMaterialItemSet;
		obj.m_ImgHero = m_ImgHero;
		obj.m_ImgHeroMask = m_ImgHeroMask;
		obj.m_AnimatorSlot = m_AnimatorSlot;
		obj.m_img_RT = m_img_RT;
		obj.m_gb_readyed = m_gb_readyed;
		obj.m_gb_notReady = m_gb_notReady;
		obj.m_btn_deleteRole = m_btn_deleteRole;
		obj.m_stateLeader = m_stateLeader;
		obj.m_txtPos = m_txtPos;
		obj.m_imgPos = m_imgPos;
		obj.m_listHero = m_listHero;
		obj.m_txtName = m_txtName;
		obj.m_txtLevel = m_txtLevel;
		obj.m_btnChange = m_btnChange;
		obj.m_btnDetail = m_btnDetail;
		obj.m_img_gender = m_img_gender;
		obj.m_gb_rotroot = m_gb_rotroot;
		obj.m_btnChangeHero = m_btnChangeHero;
		obj.m_btnInvite = m_btnInvite;
		obj.m_btnGamepadSubmit = m_btnGamepadSubmit;
	}
}
