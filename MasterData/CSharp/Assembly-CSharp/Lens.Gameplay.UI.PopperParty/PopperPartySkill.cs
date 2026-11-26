using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI.PetDuel;
using UnityEngine;

namespace Lens.Gameplay.UI.PopperParty;

public class PopperPartySkill : UIModule, IUpdateSystem
{
	private const string TXT_SKILL_CD = "txt_skillCd";

	private const string FILL_MASK_SKILL = "fill_maskSkill";

	private const string GO_SKILL_CD = "go_skillCd";

	private const string LIMIT_TEXT = "limitText";

	private const string LIST_POINT = "list_point";

	private const string IMG_SKILL = "img_skill";

	private const string TXT_SKILL_COUNT = "txt_skillCount";

	private const string GO_BAN = "go_ban";

	private const string GO_MASK = "go_mask";

	private const string GO_BG = "go_bg";

	private const string IMG_MASK = "img_mask";

	private const string GO_BG_DEC = "go_bgDec";

	private const string MASK_PC_NODE = "maskPcNode";

	private const string BG_KEY_PC_NODE = "BgKeyPcNode";

	private const string MASK_MOBILE_NODE = "maskMobileNode";

	private const string GB_E_SKILL_BTN = "gb_eSkillBtn";

	private const string GB_DEAD_STATE = "gb_deadState";

	private LTextMeshProUGUIBinderWrap<string> m_txtSkillCd;

	private LImageBinderWrapFloat m_fillMaskSkill;

	private GameObjectBinderWrapBool m_goSkillCd;

	private LTextMeshProUGUIBinderWrap<string> m_limitText;

	private LListBinderModuleWrap<CellKiboDuelPoint> m_listPoint;

	private LImageBinderWrap<string> m_imgSkill;

	private LTextMeshProUGUIBinderWrap<string> m_txtSkillCount;

	private GameObjectBinderWrapBool m_goBan;

	private GameObjectBinderWrapBool m_goMask;

	private GameObjectBinderWrapBool m_goBg;

	private LImageBinderWrap<string> m_imgMask;

	private GameObjectBinderWrapBool m_goBgDec;

	private GameObjectBinderWrapBool m_maskPcNode;

	private GameObjectBinderWrapBool m_bgKeyPcNode;

	private GameObjectBinderWrapBool m_maskMobileNode;

	private GameObjectBinderWrapBool m_gbESkillBtn;

	private GameObjectBinderWrapBool m_gbDeadState;

	private const string MASK_ICON = "mask_Icon";

	private const string SKILL_ANIMATOR = "skillAnimator";

	private LImage m_maskIcon;

	private Animation m_skillAnimator;

	public Action<int> GetSkillCall;

	public PopperPartySkillComp Comp = new PopperPartySkillComp();

	public override void BindComponent()
	{
		base.BindComponent();
		m_maskIcon = bind.GetComponent<LImage>("mask_Icon");
		m_skillAnimator = bind.GetComponent<Animation>("skillAnimator");
		m_txtSkillCd = new LTextMeshProUGUIBinderWrap<string>("txt_skillCd", bind);
		m_fillMaskSkill = new LImageBinderWrapFloat("fill_maskSkill", bind);
		m_goSkillCd = new GameObjectBinderWrapBool("go_skillCd", bind);
		m_limitText = new LTextMeshProUGUIBinderWrap<string>("limitText", bind);
		m_listPoint = new LListBinderModuleWrap<CellKiboDuelPoint>("list_point", bind, this);
		m_imgSkill = new LImageBinderWrap<string>("img_skill", bind);
		m_txtSkillCount = new LTextMeshProUGUIBinderWrap<string>("txt_skillCount", bind);
		m_goBan = new GameObjectBinderWrapBool("go_ban", bind);
		m_goMask = new GameObjectBinderWrapBool("go_mask", bind);
		m_goBg = new GameObjectBinderWrapBool("go_bg", bind);
		m_imgMask = new LImageBinderWrap<string>("img_mask", bind);
		m_goBgDec = new GameObjectBinderWrapBool("go_bgDec", bind);
		m_maskPcNode = new GameObjectBinderWrapBool("maskPcNode", bind);
		m_bgKeyPcNode = new GameObjectBinderWrapBool("BgKeyPcNode", bind);
		m_maskMobileNode = new GameObjectBinderWrapBool("maskMobileNode", bind);
		m_gbESkillBtn = new GameObjectBinderWrapBool("gb_eSkillBtn", bind);
		m_gbDeadState = new GameObjectBinderWrapBool("gb_deadState", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_listPoint.Dispose();
	}

	public override void Created()
	{
		Comp.m_txtSkillCd = m_txtSkillCd;
		Comp.m_fillMaskSkill = m_fillMaskSkill;
		Comp.m_goSkillCd = m_goSkillCd;
		Comp.m_limitText = m_txtSkillCount;
		Comp.m_listPoint = m_listPoint;
		Comp.m_imgSkill = m_imgSkill;
		Comp.m_skillAnimator = m_skillAnimator;
		Comp.m_goBan = m_goBan;
		Comp.m_goMask = m_goMask;
		Comp.m_goBg = m_goBg;
		Comp.m_maskIcon = m_maskIcon;
		Comp.m_imgMask = m_imgMask;
		Comp.m_bgDec = m_goBgDec;
		Comp.Created(this);
		m_bgKeyPcNode.Value = false;
		m_maskPcNode.Value = false;
		m_maskMobileNode.Value = false;
		if (AppConfigManager.IsMobilePlatformForUI)
		{
			m_maskMobileNode.Value = true;
		}
		else
		{
			m_maskPcNode.Value = true;
		}
		EventAdapter<EPopperPartyEvents>.instance?.Listen(EPopperPartyEvents.SkillShow, OnSkillShow);
		EventAdapter<EPopperPartyEvents>.instance?.Listen(EPopperPartyEvents.SkillHide, OnSkillHide);
		EventAdapter<EPopperPartyEvents>.instance?.Listen(EPopperPartyEvents.ActiveSkill, OnActiveSkill);
		EventAdapter<EPopperPartyEvents>.instance?.Listen(EPopperPartyEvents.UnActiveSkill, OnUnActiveSkill);
		gameObject.transform.Find("gb_eSkillBtn").GetComponent<LButton>().onClick.AddListener(ClickSkill);
		Comp.InitSkillType(901, UpdateSkillState);
	}

	public override void OnClose()
	{
		base.OnClose();
		Comp.OnClose();
		EventAdapter<EPopperPartyEvents>.instance?.Cancel(EPopperPartyEvents.SkillShow, OnSkillShow);
		EventAdapter<EPopperPartyEvents>.instance?.Cancel(EPopperPartyEvents.SkillHide, OnSkillHide);
		EventAdapter<EPopperPartyEvents>.instance?.Cancel(EPopperPartyEvents.ActiveSkill, OnActiveSkill);
		EventAdapter<EPopperPartyEvents>.instance?.Cancel(EPopperPartyEvents.UnActiveSkill, OnUnActiveSkill);
	}

	private void OnActiveSkill(EPopperPartyEvents id, VarList varList)
	{
		Comp.IsUnActive = false;
	}

	private void OnUnActiveSkill(EPopperPartyEvents id, VarList varList)
	{
		Comp.IsUnActive = true;
	}

	private void OnSkillShow(EPopperPartyEvents id, VarList varList)
	{
		UpdateSkillState();
	}

	private void OnSkillHide(EPopperPartyEvents id, VarList varList)
	{
		UpdateSkillState();
	}

	private void ClickSkill()
	{
		EntityHandle mainPlayer = EntityManager.MainPlayer;
		if (mainPlayer == null || !mainPlayer.IsValid())
		{
			return;
		}
		using UIControlSkillTransmitArgs uIControlSkillTransmitArgs = ClassManager.Get<UIControlSkillTransmitArgs>();
		uIControlSkillTransmitArgs.inputEventType = EInputEventType.PopperPartySkill;
		mainPlayer.entity.Transmit(ETransmitType.UIControlSkill, uIControlSkillTransmitArgs);
	}

	public void ShowSkill()
	{
		m_gbESkillBtn.Value = true;
		if (AppConfigManager.IsPcPlatformForUI)
		{
			m_bgKeyPcNode.Value = true;
		}
		ShowDeadState(hasSkill: true);
	}

	private void ShowDeadState(bool hasSkill)
	{
		bool flag = AzurWorld.popperPartyMgr.IsDead(AzurWorld.playerMgr.myPlayerId);
		m_gbDeadState.Value = flag || !hasSkill;
	}

	public void UpdateSkillState()
	{
		SkillProperty.Skill skill = Comp.GetSkill();
		if (skill != null && skill.coolDown.currentChargeCount > 0)
		{
			if (!m_gbESkillBtn.Value)
			{
				GetSkillCall(skill.id);
			}
			else
			{
				ShowSkill();
			}
		}
		else
		{
			m_gbESkillBtn.Value = false;
			m_bgKeyPcNode.Value = false;
			ShowDeadState(hasSkill: false);
		}
	}

	public void OnUpdate(float time)
	{
		Comp.OnUpdate(time);
	}
}
