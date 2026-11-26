using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleCoolRunningJumpBtnPC : ModuleCoolRunningJumpBtnBase
{
	private enum JumpAnimationState
	{
		Normal,
		Ready,
		Cost
	}

	private const string IMG_ULTIMATE_SKILL = "img_ultimateSkill";

	private const string FILL_SKILL_ULTIMATE = "fill_skillUltimate";

	private const string TXT_SKILL_CD_ULTIMATE = "txt_skillCdUltimate";

	private const string FILL_MASK_SKILL_ULTIMATE = "fill_maskSkillUltimate";

	private const string GO_SKILL_ULTIMATE_CD = "go_skillUltimateCd";

	private const string GO_JUMP_PIC = "go_jumpPic";

	private const string GO_DOUBLE_JUMP_PIC = "go_doubleJumpPic";

	private LImageBinderWrap<Sprite> m_imgUltimateSkill;

	private LImageBinderWrapFloat m_fillSkillUltimate;

	private LTextMeshProUGUIBinderWrap<string> m_txtSkillCdUltimate;

	private LImageBinderWrapFloat m_fillMaskSkillUltimate;

	private GameObjectBinderWrapBool m_goSkillUltimateCd;

	private GameObjectBinderWrapBool m_goJumpPic;

	private GameObjectBinderWrapBool m_goDoubleJumpPic;

	private const string BTN_SKILL = "btn_skill";

	private const string ICON_CANVAS_GROUP = "iconCanvasGroup";

	private const string ULTIMATE_SKILL = "ultimateSkill";

	private const string ULTIMATE_SKILL_ANIM = "ultimateSkillAnim";

	private static readonly int ULT_SKILL_NORMAL = Animator.StringToHash("UltSkillNormal");

	private static readonly int ULT_SKILL_READY = Animator.StringToHash("UltSkillready");

	private static readonly int ULT_SKILL_COST = Animator.StringToHash("UltSkillcost");

	private LButton m_btnSkill;

	private RectTransform m_ultimateSkill;

	private Animator m_ultimateSkillAnim;

	private JumpAnimationState m_jumpAnimationState;

	private bool m_hasLeftGround;

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnSkill = bind.GetComponent<LButton>("btn_skill");
		m_ultimateSkillAnim = bind.GetComponent<Animator>("ultimateSkillAnim");
		m_goJumpPic = new GameObjectBinderWrapBool("go_jumpPic", bind);
		m_goDoubleJumpPic = new GameObjectBinderWrapBool("go_doubleJumpPic", bind);
	}

	public override void Created()
	{
		base.Created();
		m_btnSkill.onDown.AddListener(OnDownJump);
	}

	public override void OnOpen()
	{
		base.OnOpen();
		m_hasLeftGround = false;
		ResetJumpAnimation();
		InputManager.AddKeyListener(EInputKeyType.EMainJump, OnKeyJump);
		if (AppConfigManager.IsMobilePlatformForGamepad)
		{
			m_btnSkill?.BindInputKeyToSimulateClick(EInputKeyType.EMainJump);
		}
		if (AppConfigManager.IsMobilePlatformForGamepad || AppConfigManager.IsPcPlatformForUI)
		{
			gameObject.transform.Find("BgKey")?.gameObject.SetActive(value: false);
			Vector3 t = (AppConfigManager.IsPcPlatformForUI ? Vector3.zero : new Vector3(-15f, 35f, 0f));
			LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "MainJump", 8, gameObject.transform as RectTransform, t, 1f, LuaCallMode.Self);
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		m_btnSkill.onDown.RemoveListener(OnDownJump);
		InputManager.RemoveKeyListener(EInputKeyType.EMainJump, OnKeyJump);
		m_btnSkill?.UnbindInputKeyToSimulateClick(EInputKeyType.EMainJump);
		m_hasLeftGround = false;
		ResetJumpAnimation();
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
	}

	private void OnDownJump()
	{
		DoJump();
	}

	private void OnKeyJump(bool isPressed)
	{
		if (isPressed)
		{
			if (m_jumpAnimationState == JumpAnimationState.Normal && (CheckCanJump() || CheckCanDoubleJump()))
			{
				SetJumpAnimationState(JumpAnimationState.Ready);
			}
			else if (m_jumpAnimationState == JumpAnimationState.Ready && CheckCanDoubleJump())
			{
				SetJumpAnimationState(JumpAnimationState.Cost);
			}
			RefreshJumpIcon();
		}
	}

	protected override void RefreshJumpIcon()
	{
		base.RefreshJumpIcon();
		if (!TryGetJumpState(out var isGrounded, out var hasUsedDoubleJump))
		{
			return;
		}
		if (isGrounded)
		{
			if (m_hasLeftGround)
			{
				m_hasLeftGround = false;
				SetJumpAnimationState(JumpAnimationState.Normal);
			}
			return;
		}
		m_hasLeftGround = true;
		if (hasUsedDoubleJump)
		{
			SetJumpAnimationState(JumpAnimationState.Cost);
		}
		else if (m_jumpAnimationState == JumpAnimationState.Normal)
		{
			SetJumpAnimationState(JumpAnimationState.Ready);
		}
	}

	private void SetJumpAnimationState(JumpAnimationState state)
	{
		if (m_jumpAnimationState != state)
		{
			m_jumpAnimationState = state;
			switch (state)
			{
			case JumpAnimationState.Normal:
				m_ultimateSkillAnim.SetTrigger(ULT_SKILL_NORMAL);
				break;
			case JumpAnimationState.Ready:
				m_ultimateSkillAnim.SetTrigger(ULT_SKILL_READY);
				break;
			case JumpAnimationState.Cost:
				m_ultimateSkillAnim.SetTrigger(ULT_SKILL_COST);
				break;
			}
		}
	}

	private void ResetJumpAnimation()
	{
		ResetJumpAnimationTriggers();
		m_jumpAnimationState = JumpAnimationState.Normal;
	}

	private void ResetJumpAnimationTriggers()
	{
		m_ultimateSkillAnim.ResetTrigger(ULT_SKILL_NORMAL);
		m_ultimateSkillAnim.ResetTrigger(ULT_SKILL_READY);
		m_ultimateSkillAnim.ResetTrigger(ULT_SKILL_COST);
	}
}
