using System;
using Azur.Gameplay.Rogue;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;
using UnityEngine.Events;

namespace Azur.Gameplay.UI;

public class CellRogueSkillPoint : UIModule
{
	private const string GO_DECORATE = "go_decorate";

	private const string BTN_CLICK = "btn_click";

	private const string GO_SKILL_BIG = "go_skillBig";

	private const string GO_SKILL_BIG_LOCK = "go_skillBigLock";

	private const string IMG_SKILL_BIG_ICON1 = "img_skillBigIcon1";

	private const string GO_SKILL_BIG_UNLOCK = "go_skillBigUnlock";

	private const string IMG_SKILL_BIG_ICON2 = "img_skillBigIcon2";

	private const string GO_SKILL_SMALL = "go_skillSmall";

	private const string GO_SKILL_SMALL_LOCK = "go_skillSmallLock";

	private const string IMG_SKILL_SMALL_ICON1 = "img_skillSmallIcon1";

	private const string GO_SKILL_SMALL_UNLOCK = "go_skillSmallUnlock";

	private const string IMG_SKILL_SMALL_ICON2 = "img_skillSmallIcon2";

	private const string ROT_STAR = "rot_star";

	private const string GO_BIG_LOCK_ICON = "go_bigLockIcon";

	private const string GO_BIG_READY_UNLOCK = "go_bigReadyUnlock";

	private const string GO_BIG_SELECTED = "go_bigSelected";

	private const string GO_SMALL_LOCK_ICON = "go_smallLockIcon";

	private const string GO_SMALL_READY_UNLOCK = "go_smallReadyUnlock";

	private const string GO_SMALL_SELECTED = "go_smallSelected";

	private GameObjectBinderWrapBool m_goDecorate;

	private LButtonBinderWrap<UnityAction> m_btnClick;

	private GameObjectBinderWrapBool m_goSkillBig;

	private GameObjectBinderWrapBool m_goSkillBigLock;

	private LImageBinderWrap<string> m_imgSkillBigIcon1;

	private GameObjectBinderWrapBool m_goSkillBigUnlock;

	private LImageBinderWrap<string> m_imgSkillBigIcon2;

	private GameObjectBinderWrapBool m_goSkillSmall;

	private GameObjectBinderWrapBool m_goSkillSmallLock;

	private LImageBinderWrap<string> m_imgSkillSmallIcon1;

	private GameObjectBinderWrapBool m_goSkillSmallUnlock;

	private LImageBinderWrap<string> m_imgSkillSmallIcon2;

	private RectTransformBinderWrapVector3 m_rotStar;

	private GameObjectBinderWrapBool m_goBigLockIcon;

	private GameObjectBinderWrapBool m_goBigReadyUnlock;

	private GameObjectBinderWrapBool m_goBigSelected;

	private GameObjectBinderWrapBool m_goSmallLockIcon;

	private GameObjectBinderWrapBool m_goSmallReadyUnlock;

	private GameObjectBinderWrapBool m_goSmallSelected;

	private const string REDDOT_NORMAL_BIG_SKILL = "reddotNormal_bigSkill";

	private const string REDDOT_NORMAL_SMALL_SKILL = "reddotNormal_smallSkill";

	private const string SELF_TSF = "selfTsf";

	private RectTransform m_reddotNormalBigSkill;

	private RectTransform m_reddotNormalSmallSkill;

	private RectTransform m_selfTsf;

	private Action<RogueSkill> m_clickSkill;

	private RogueSkill m_rogueSkill;

	private Vector2 m_centerPosition;

	private ERogueSkillPointType m_pointType;

	public RogueSkill RogueSkill => m_rogueSkill;

	public Vector3 SkillPos => gameObject.transform.position;

	private RogueSkillData m_skillData => AzurWorld.rogueMgr.rogueGlobalData.rogueSkillData;

	public override void BindComponent()
	{
		base.BindComponent();
		m_reddotNormalBigSkill = bind.GetComponent<RectTransform>("reddotNormal_bigSkill");
		m_reddotNormalSmallSkill = bind.GetComponent<RectTransform>("reddotNormal_smallSkill");
		m_selfTsf = bind.GetComponent<RectTransform>("selfTsf");
		m_goDecorate = new GameObjectBinderWrapBool("go_decorate", bind);
		m_btnClick = new LButtonBinderWrap<UnityAction>("btn_click", bind);
		m_goSkillBig = new GameObjectBinderWrapBool("go_skillBig", bind);
		m_goSkillBigLock = new GameObjectBinderWrapBool("go_skillBigLock", bind);
		m_imgSkillBigIcon1 = new LImageBinderWrap<string>("img_skillBigIcon1", bind);
		m_goSkillBigUnlock = new GameObjectBinderWrapBool("go_skillBigUnlock", bind);
		m_imgSkillBigIcon2 = new LImageBinderWrap<string>("img_skillBigIcon2", bind);
		m_goSkillSmall = new GameObjectBinderWrapBool("go_skillSmall", bind);
		m_goSkillSmallLock = new GameObjectBinderWrapBool("go_skillSmallLock", bind);
		m_imgSkillSmallIcon1 = new LImageBinderWrap<string>("img_skillSmallIcon1", bind);
		m_goSkillSmallUnlock = new GameObjectBinderWrapBool("go_skillSmallUnlock", bind);
		m_imgSkillSmallIcon2 = new LImageBinderWrap<string>("img_skillSmallIcon2", bind);
		m_rotStar = new RectTransformBinderWrapVector3("rot_star", bind);
		m_goBigLockIcon = new GameObjectBinderWrapBool("go_bigLockIcon", bind);
		m_goBigReadyUnlock = new GameObjectBinderWrapBool("go_bigReadyUnlock", bind);
		m_goBigSelected = new GameObjectBinderWrapBool("go_bigSelected", bind);
		m_goSmallLockIcon = new GameObjectBinderWrapBool("go_smallLockIcon", bind);
		m_goSmallReadyUnlock = new GameObjectBinderWrapBool("go_smallReadyUnlock", bind);
		m_goSmallSelected = new GameObjectBinderWrapBool("go_smallSelected", bind);
	}

	public override void Created()
	{
		InitUIEvents();
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
	}

	public override void OnOpen()
	{
		base.OnOpen();
	}

	private void InitUIEvents()
	{
		m_btnClick.Add = OnClickSkillPoint;
	}

	public void RefreshByData(CellRogueSkillPointOptions param)
	{
		SyncData(param);
		RefreshPos();
		RefreshUI();
	}

	public void SyncData(CellRogueSkillPointOptions param)
	{
		if (param != null)
		{
			m_rogueSkill = param.skill;
			m_centerPosition = param.centerPosition;
			m_clickSkill = param.clickSkill;
			m_pointType = (ERogueSkillPointType)m_rogueSkill.cfg.type;
		}
	}

	private void RefreshPos()
	{
		TDRogueSkillTree cfg = m_rogueSkill.cfg;
		int locationx = cfg.locationx;
		int locationy = cfg.locationy;
		Vector2 skillLocalPos = RogueSkillHelper.GetSkillLocalPos(m_centerPosition, locationx, locationy);
		m_selfTsf.anchoredPosition = skillLocalPos;
	}

	private void RefreshUI()
	{
		m_reddotNormalBigSkill.gameObject.SetActive(value: false);
		m_reddotNormalSmallSkill.gameObject.SetActive(value: false);
		m_goDecorate.Value = m_pointType == ERogueSkillPointType.Decorate;
		m_goSkillBig.Value = m_pointType == ERogueSkillPointType.BigPoint;
		m_goSkillSmall.Value = m_pointType == ERogueSkillPointType.SmallPoint;
		TDRogueSkillTree cfg = m_rogueSkill.cfg;
		int locationy = cfg.locationy;
		bool hasUnlocked = m_rogueSkill.hasUnlocked;
		bool pointEnoughUnlock = m_skillData.GetPointEnoughUnlock(cfg.id);
		bool flag = m_skillData.SkillCanUnlock(cfg.id);
		if (m_pointType == ERogueSkillPointType.Decorate)
		{
			m_rotStar.Value = RogueSkillHelper.GetSkillRotation(locationy);
		}
		else if (m_pointType == ERogueSkillPointType.BigPoint)
		{
			m_imgSkillBigIcon1.Value = cfg.icon[0];
			m_imgSkillBigIcon2.Value = cfg.icon[0];
			m_goSkillBigLock.Value = !hasUnlocked;
			m_goSkillBigUnlock.Value = hasUnlocked;
			if (!hasUnlocked)
			{
				m_goBigLockIcon.Value = !flag;
				m_goBigReadyUnlock.Value = flag & pointEnoughUnlock;
			}
		}
		else if (m_pointType == ERogueSkillPointType.SmallPoint)
		{
			m_imgSkillSmallIcon1.Value = cfg.icon[0];
			m_imgSkillSmallIcon2.Value = cfg.icon[0];
			m_goSkillSmallLock.Value = !hasUnlocked;
			m_goSkillSmallUnlock.Value = hasUnlocked;
			if (!hasUnlocked)
			{
				m_goSmallLockIcon.Value = !flag;
				m_goSmallReadyUnlock.Value = flag & pointEnoughUnlock;
			}
		}
	}

	public void RefreshSelected(int skillId)
	{
		if (m_pointType == ERogueSkillPointType.BigPoint)
		{
			m_goBigSelected.Value = skillId == m_rogueSkill.cfg.id;
		}
		else if (m_pointType == ERogueSkillPointType.SmallPoint)
		{
			m_goSmallSelected.Value = skillId == m_rogueSkill.cfg.id;
		}
	}

	private void OnClickSkillPoint()
	{
		if (m_clickSkill != null)
		{
			m_clickSkill(m_rogueSkill);
		}
	}
}
