using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Utility;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleCoolRunningSkillBtnPC : UIModule
{
	private enum ConstAttackBtnStatus
	{
		None,
		Init,
		BoostDo
	}

	private const string ATTACK_ANIM = "attackAnim";

	private const string MODULE_BATTLE_ATTACK_BTN = "moduleBattleAttackBtn";

	private const string FILL_MASK_SKILL_CD = "fill_maskSkillCd";

	private const string TXT_SKILL_CD = "txt_skillCd";

	private const string GO_SKILL_CD = "go_skillCd";

	private Animator m_attackAnim;

	private LButton m_moduleBattleAttackBtn;

	private LImageBinderWrapFloat m_fillMaskSkillCd;

	private LTextMeshProUGUIBinderWrap<string> m_txtSkillCd;

	private GameObjectBinderWrapBool m_goSkillCd;

	protected ESkillSlotType m_slotType = ESkillSlotType.CoolRunningSkill;

	private ConstAttackBtnStatus m_attackStatus;

	private TimerComponent _timer;

	private float _lastCdValue = -1f;

	private bool _lastShowCd = true;

	private string _lastCdText = "";

	private int _lastSkillId = -1;

	public override void BindComponent()
	{
		base.BindComponent();
		m_attackAnim = bind.GetComponent<Animator>("attackAnim");
		m_moduleBattleAttackBtn = bind.GetComponent<LButton>("moduleBattleAttackBtn");
		m_fillMaskSkillCd = new LImageBinderWrapFloat("fill_maskSkillCd", bind);
		m_txtSkillCd = new LTextMeshProUGUIBinderWrap<string>("txt_skillCd", bind);
		m_goSkillCd = new GameObjectBinderWrapBool("go_skillCd", bind);
	}

	public override void Created()
	{
		_timer = AddComponent<TimerComponent>();
		m_moduleBattleAttackBtn.onDown.AddListener(OnDownSkill);
		m_moduleBattleAttackBtn.onUp.AddListener(OnUpSkill);
	}

	public override void OnOpen()
	{
		base.OnOpen();
		InputManager.AddKeyListener(EInputKeyType.EPageCoolRunningSkill, OnKeySkill);
		if (AppConfigManager.IsMobilePlatformForGamepad)
		{
			m_moduleBattleAttackBtn?.BindInputKeyToSimulateClick(EInputKeyType.EPageCoolRunningSkill);
		}
		ResetEffect();
		_timer.AddTimer("SkillCdRefresh", RefreshSkillCd);
		m_attackAnim.SetBool("Zero", value: true);
		if (AppConfigManager.IsMobilePlatformForGamepad || AppConfigManager.IsPcPlatformForUI)
		{
			gameObject.transform.Find("BgKey")?.gameObject.SetActive(value: false);
			LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "MainCoolRunningSkill", 8, gameObject.transform as RectTransform, new Vector3(0f, 0f, 0f), 1f, LuaCallMode.Self);
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		InputManager.RemoveKeyListener(EInputKeyType.EPageCoolRunningSkill, OnKeySkill);
		m_moduleBattleAttackBtn?.UnbindInputKeyToSimulateClick(EInputKeyType.EPageCoolRunningSkill);
		if (_timer != null)
		{
			_timer.RemoveTimer("SkillCdRefresh");
		}
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
	}

	public void InitSlot(ESkillSlotType slot)
	{
		m_slotType = slot;
	}

	private void OnDownSkill()
	{
		InputManager.OnUITriggerKey(EInputKeyType.EPageCoolRunningSkill, isPress: true);
	}

	private void OnUpSkill()
	{
		InputManager.OnUITriggerKey(EInputKeyType.EPageCoolRunningSkill, isPress: false);
	}

	private void OnKeySkill(bool isPressed)
	{
	}

	private void RefreshSkillCd(float deltaTime)
	{
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity == null || controllingEntity.entity == null)
		{
			return;
		}
		MountEntity entity = controllingEntity.GetEntity<MountEntity>();
		if (entity == null || entity.data == null || entity.data.entityType != EEntityType.Mount)
		{
			return;
		}
		SkillProperty.Skill skillBySlot = entity.data.skillProperty.GetSkillBySlot((int)m_slotType);
		if (skillBySlot == null)
		{
			return;
		}
		CheckSkillCast(skillBySlot);
		CoolDown coolDown = skillBySlot.coolDown;
		bool flag = false;
		float num = 0f;
		string text = "";
		if (coolDown == null)
		{
			return;
		}
		if (coolDown.Ready())
		{
			flag = false;
		}
		else
		{
			flag = true;
			float num2 = MyFloatUtility.GetFloat(coolDown.coolTime);
			float num3 = MyFloatUtility.GetFloat(coolDown.coolDown);
			if (num3 > 0f)
			{
				num = num2 / num3;
				text = Mathf.CeilToInt(num2).ToString();
			}
		}
		if (!Mathf.Approximately(_lastCdValue, num))
		{
			_lastCdValue = num;
			m_fillMaskSkillCd.Value = num;
		}
		if (_lastShowCd != flag)
		{
			_lastShowCd = flag;
			m_goSkillCd.Value = flag;
		}
		if (_lastCdText != text)
		{
			_lastCdText = text;
			m_txtSkillCd.Value = text;
		}
	}

	private void CheckSkillCast(SkillProperty.Skill skill)
	{
		if (skill.id != _lastSkillId)
		{
			_lastSkillId = skill.id;
			m_attackStatus = ConstAttackBtnStatus.BoostDo;
		}
	}

	private void ResetEffect()
	{
		m_attackStatus = ConstAttackBtnStatus.Init;
		_lastCdValue = -1f;
		_lastShowCd = false;
		_lastCdText = "";
		_lastSkillId = -1;
		m_goSkillCd.Value = false;
	}

	private void PlayAnim(string animName)
	{
		if (!(m_attackAnim == null))
		{
			m_attackAnim.Play(animName, 1);
		}
	}
}
