using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Utility;
using Unity.Mathematics;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleSkyBattleStoreAttackBtn : UIModule
{
	private const string IMG_ULTIMATE_SKILL = "img_ultimateSkill";

	private const string FILL_SKILL_ULTIMATE = "fill_skillUltimate";

	private const string TXT_SKILL_CD_ULTIMATE = "txt_skillCdUltimate";

	private const string FILL_MASK_SKILL_ULTIMATE = "fill_maskSkillUltimate";

	private const string GO_SKILL_ULTIMATE_CD = "go_skillUltimateCd";

	private LImageBinderWrap<Sprite> m_imgUltimateSkill;

	private LImageBinderWrapFloat m_fillSkillUltimate;

	private LTextMeshProUGUIBinderWrap<string> m_txtSkillCdUltimate;

	private LImageBinderWrapFloat m_fillMaskSkillUltimate;

	private GameObjectBinderWrapBool m_goSkillUltimateCd;

	private const string BTN_SKILL = "btn_skill";

	private const string ULTIMATE_SKILL = "ultimateSkill";

	private const string ULTIMATE_SKILL_ANIM = "ultimateSkillAnim";

	private const string ICON_CANVAS_GROUP = "iconCanvasGroup";

	private LButton m_btnSkill;

	private RectTransform m_ultimateSkill;

	private Animator m_ultimateSkillAnim;

	private CanvasGroup m_iconCanvasGroup;

	private const int SHORTCUT_ANCHOR_MIDDLE = 5;

	private TimerComponent _timer;

	private float _fillSkillUltimate;

	private bool _bShowSkillUltimateCd;

	private bool _skillUltimate;

	private Animator _ultimateSkillAnim;

	private string _strSkillCdUltimate = string.Empty;

	private bool isMobile;

	private LImageCacheComponent _imgCache;

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnSkill = bind.GetComponent<LButton>("btn_skill");
		m_ultimateSkill = bind.GetComponent<RectTransform>("ultimateSkill");
		m_ultimateSkillAnim = bind.GetComponent<Animator>("ultimateSkillAnim");
		m_iconCanvasGroup = bind.GetComponent<CanvasGroup>("iconCanvasGroup");
		m_imgUltimateSkill = new LImageBinderWrap<Sprite>("img_ultimateSkill", bind);
		m_fillSkillUltimate = new LImageBinderWrapFloat("fill_skillUltimate", bind);
		m_txtSkillCdUltimate = new LTextMeshProUGUIBinderWrap<string>("txt_skillCdUltimate", bind);
		m_fillMaskSkillUltimate = new LImageBinderWrapFloat("fill_maskSkillUltimate", bind);
		m_goSkillUltimateCd = new GameObjectBinderWrapBool("go_skillUltimateCd", bind);
	}

	public override void Created()
	{
		_timer = AddComponent<TimerComponent>();
		m_fillSkillUltimate.Value = 0f;
		m_fillMaskSkillUltimate.Value = 0f;
		_fillSkillUltimate = 0f;
		m_goSkillUltimateCd.Value = false;
		_bShowSkillUltimateCd = false;
		isMobile = AppConfigManager.IsMobilePlatformForUI;
		_strSkillCdUltimate = string.Empty;
		m_txtSkillCdUltimate.Value = _strSkillCdUltimate;
		m_btnSkill.onUp.AddListener(OnUp_UltimateSkill);
		m_btnSkill.onDown.AddListener(OnDown_UltimateSkill);
	}

	public override void OnOpen()
	{
		_imgCache = new LImageCacheComponent(3, RefreshSkillIcon);
		RegisterListeners();
		_timer.AddTimer("ModuleSkyBattleStoreAttackBtn", SetTime);
		RefreshSkillIcon();
		if (AppConfigManager.IsPcPlatformForUI)
		{
			LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "R", 5, gameObject.transform as RectTransform, new Vector3(0f, -87f, 0f), LuaCallMode.Self);
		}
		if (AppConfigManager.IsMobilePlatformForGamepad)
		{
			LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "SkyBattleStoreAttack", 8, gameObject.transform as RectTransform, new Vector3(0f, 0f, 0f), LuaCallMode.Self);
		}
	}

	public override void OnShow()
	{
		ResetEffect();
	}

	private void SetTime(float deltaTime)
	{
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		if (controllingHeroEntity == null || controllingHeroEntity.entity == null || controllingHeroEntity.GetEntity<HeroEntity>() == null || controllingHeroEntity.GetEntity<HeroEntity>().data == null)
		{
			return;
		}
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity == null || controllingEntity.entity == null || controllingEntity.GetEntity<MountEntity>() == null || controllingEntity.GetEntity<MountEntity>().data == null)
		{
			return;
		}
		SkillProperty.Skill skillBySlot = controllingEntity.GetEntity<MountEntity>().data.skillProperty.GetSkillBySlot(753);
		bool flag = false;
		if (skillBySlot != null)
		{
			int spCost = skillBySlot.config.spCost;
			int luaSp = controllingHeroEntity.GetEntity<HeroEntity>().data.aliveProperty.luaSp;
			float num = (float)luaSp / ((float)spCost * 1f);
			if (luaSp >= spCost)
			{
				m_fillSkillUltimate.Value = 1f;
				_fillSkillUltimate = 1f;
				if (isMobile)
				{
					m_iconCanvasGroup.alpha = 1f;
				}
			}
			else if (math.abs(_fillSkillUltimate - num) > 0.01f)
			{
				m_fillSkillUltimate.Value = num;
				_fillSkillUltimate = num;
				if (isMobile)
				{
					m_iconCanvasGroup.alpha = 0.3f;
				}
			}
			CoolDown coolDown = skillBySlot.coolDown;
			if (coolDown.Ready())
			{
				SetSkillCdUltimate(string.Empty);
				if (luaSp < spCost)
				{
					flag = true;
				}
				DoEffectSkillUltimate(!flag);
			}
			else
			{
				flag = true;
				DoEffectSkillUltimate(flag: false);
				float num2 = MyFloatUtility.GetFloat(coolDown.coolTime);
				float num3 = MyFloatUtility.GetFloat(coolDown.coolDown);
				SetSkillCdUltimate(math.round(num2).ToString());
				m_fillMaskSkillUltimate.Value = num2 / num3;
			}
		}
		if (_bShowSkillUltimateCd != flag)
		{
			_bShowSkillUltimateCd = flag;
			m_goSkillUltimateCd.Value = _bShowSkillUltimateCd;
		}
	}

	private void SetSkillCdUltimate(string str)
	{
		if (!_strSkillCdUltimate.Equals(str))
		{
			_strSkillCdUltimate = str;
			m_txtSkillCdUltimate.Value = str;
		}
	}

	private void DoEffectSkillUltimate(bool flag)
	{
		if (!_skillUltimate.Equals(flag) && m_ultimateSkillAnim.isActiveAndEnabled)
		{
			_skillUltimate = flag;
			if (flag)
			{
				m_ultimateSkillAnim.Update(0f);
				m_ultimateSkillAnim.Play(Animator.StringToHash("anim_battle_ultSkill_ready"), 1);
			}
			else
			{
				m_ultimateSkillAnim.Update(0f);
				m_ultimateSkillAnim.Play(Animator.StringToHash("anim_battle_ultSkill_init"), 1);
			}
		}
	}

	private void ResetEffect()
	{
		DoEffectSkillUltimate(flag: false);
	}

	private void ResetUltimateSkillTimer()
	{
		if (_timer.FindTimer("UltimateCostTimer"))
		{
			_timer.RemoveTimer("UltimateCostTimer");
		}
	}

	private void RefreshSkillIcon()
	{
		EntityHandle controllingHeroEntity = EntityManager.ControllingHeroEntity;
		if (controllingHeroEntity == null || controllingHeroEntity.entity == null)
		{
			return;
		}
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity != null && controllingEntity.entity != null && EntityManager.ControllingEntity.GetEntity<MountEntity>() != null && EntityManager.ControllingEntity.GetEntity<MountEntity>().data != null)
		{
			SkillProperty.Skill skillBySlot = EntityManager.ControllingEntity.GetEntity<MountEntity>().data.skillProperty.GetSkillBySlot(753);
			if (skillBySlot != null && skillBySlot.id > 0)
			{
				TDSkill data = TDBaseTable<TDSkillTable, TDSkill, int>.GetData(skillBySlot.id);
				m_imgUltimateSkill.Value = _imgCache.GetSprite(data.icon[0]);
			}
		}
	}

	private void SwitchIcon(BaseEventArgs args)
	{
		RefreshSkillIcon();
	}

	private void OnMainControlSet(EPlayerEvent id, VarList args)
	{
		RefreshSkillIcon();
	}

	private void RegisterListeners()
	{
		ExternalManager.AddEvent(EExternalEventType.RefreshSkillIcon, SwitchIcon);
		AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		if (AppConfigManager.IsMobilePlatformForGamepad)
		{
			m_btnSkill?.BindInputKeyToSimulateClick(EInputKeyType.EPageSkyBattleStoreAttack);
		}
	}

	private void RemoveListeners()
	{
		ExternalManager.RemoveEvent(EExternalEventType.RefreshSkillIcon, SwitchIcon);
		AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.ESetMainControl, OnMainControlSet);
		m_btnSkill?.UnbindInputKeyToSimulateClick(EInputKeyType.EPageSkyBattleStoreAttack);
	}

	public override void OnClose()
	{
		RemoveListeners();
		_timer.RemoveTimer("ModuleSkyBattleStoreAttackBtn");
		ResetUltimateSkillTimer();
		_imgCache.Destroy();
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
	}

	private void OnDown_UltimateSkill()
	{
		EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.ETriggerMobileShowSkill);
		if (!_skillUltimate)
		{
			return;
		}
		ResetUltimateSkillTimer();
		m_ultimateSkillAnim.Play(Animator.StringToHash("anim_battle_ultSkill_cost"), 1);
		_timer.AddTimerOnce("UltimateCostTimer", (float deltaTime) =>
		{
			if (_skillUltimate)
			{
				m_ultimateSkillAnim.Play(Animator.StringToHash("anim_battle_ultSkill_ready"), 1);
			}
			else
			{
				m_ultimateSkillAnim.Play(Animator.StringToHash("anim_battle_ultSkill_init"), 1);
			}
		}, 1.12f);
		InputManager.OnUITriggerKey(EInputKeyType.EPageSkyBattleStoreAttack, isPress: true);
	}

	private void OnUp_UltimateSkill()
	{
		InputManager.OnUITriggerKey(EInputKeyType.EPageSkyBattleStoreAttack, isPress: false);
	}
}
