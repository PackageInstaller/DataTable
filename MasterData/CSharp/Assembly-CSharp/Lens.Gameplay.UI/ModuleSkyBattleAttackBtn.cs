using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleSkyBattleAttackBtn : UIModule
{
	private enum ConstAttackBtnStatus
	{
		None,
		Init,
		BoostDo
	}

	private const string ATTACK_ANIM = "attackAnim";

	private const string MODULE_BATTLE_ATTACK_BTN = "moduleBattleAttackBtn";

	private Animator m_attackAnim;

	private LButton m_moduleBattleAttackBtn;

	private const int SHORTCUT_ANCHOR_MIDDLE = 5;

	private ConstAttackBtnStatus m_attackStatus;

	public override void BindComponent()
	{
		base.BindComponent();
		m_attackAnim = bind.GetComponent<Animator>("attackAnim");
		m_moduleBattleAttackBtn = bind.GetComponent<LButton>("moduleBattleAttackBtn");
	}

	public override void Created()
	{
		m_moduleBattleAttackBtn.onDown.AddListener(OnDownAttack);
		m_moduleBattleAttackBtn.onUp.AddListener(OnUpAttack);
	}

	public override void OnOpen()
	{
		base.OnOpen();
		ResetEffect();
		LuaShitManager.BattleDataManager.DoMgrAddListenerFunc<CommonIntEventArgs>("RefreshAttackStatus", OnEventRefreshAttackStatus);
		LuaShitManager.BattleDataManager.DoMgrAddListenerFunc<CommonIntEventArgs>("OnCastSkill", OnEventOnCastSkill);
		LuaShitManager.PlayerManager.DoMgrAddListenerFunc("outMountEnd", OnPlayerOutMount);
		m_moduleBattleAttackBtn?.BindInputKeyToSimulateClick(EInputKeyType.EPageSkyBattleAttack);
		if (AppConfigManager.IsPcPlatformForUI)
		{
			LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, 21, 5, gameObject.transform as RectTransform, new Vector3(0f, -87f, 0f), LuaCallMode.Self);
		}
		if (AppConfigManager.IsMobilePlatformForGamepad)
		{
			LuaShitManager.ShortCutManager.DoAction("addShortKeyFlag", (object)this, "SkyBattleAttack", 8, gameObject.transform as RectTransform, new Vector3(0f, 0f, 0f), LuaCallMode.Self);
		}
	}

	public override void OnShow()
	{
		base.OnShow();
		ResetEffect();
	}

	public override void OnClose()
	{
		base.OnClose();
		m_moduleBattleAttackBtn.onDown.RemoveListener(OnDownAttack);
		m_moduleBattleAttackBtn.onUp.RemoveListener(OnUpAttack);
		LuaShitManager.BattleDataManager.DoMgrRemoveListenerFunc<CommonIntEventArgs>("RefreshAttackStatus", OnEventRefreshAttackStatus);
		LuaShitManager.BattleDataManager.DoMgrRemoveListenerFunc<CommonIntEventArgs>("OnCastSkill", OnEventOnCastSkill);
		LuaShitManager.PlayerManager.DoMgrRemoveListenerFunc("outMountEnd", OnPlayerOutMount);
		LuaShitManager.ShortCutManager.DoAction("clearShortKeyFlag", (object)this, LuaCallMode.Self);
		m_moduleBattleAttackBtn?.UnbindInputKeyToSimulateClick(EInputKeyType.EPageSkyBattleAttack);
	}

	private void OnEventRefreshAttackStatus(CommonIntEventArgs args)
	{
		int intArg = args.intArg;
		if (EntityManager.ControllingHeroEntity?.GetEntity<HeroEntity>() == null)
		{
			return;
		}
		EntityHandle controllingEntity = EntityManager.ControllingEntity;
		if (controllingEntity != null && controllingEntity.entity != null && controllingEntity.GetEntity<MountEntity>() != null && controllingEntity.GetEntity<MountEntity>().data != null)
		{
			SkillProperty.Skill skillBySlot = controllingEntity.GetEntity<MountEntity>().data.skillProperty.GetSkillBySlot(752);
			if (skillBySlot != null && skillBySlot.id == intArg)
			{
				PlayAnim("anim_battle_attack_fightback_cost");
				m_attackStatus = ConstAttackBtnStatus.BoostDo;
			}
		}
	}

	private void OnEventOnCastSkill(CommonIntEventArgs args)
	{
		if (args.intArg == 207)
		{
			PlayAnim("anim_battle_attack_fightback_ready");
		}
		else if (m_attackStatus == ConstAttackBtnStatus.Init)
		{
			PlayAnim("anim_battle_attack_fightback_fade");
		}
		else
		{
			m_attackStatus = ConstAttackBtnStatus.Init;
		}
	}

	private void OnPlayerOutMount()
	{
		ResetEffect();
	}

	private void ResetEffect()
	{
		m_attackStatus = ConstAttackBtnStatus.Init;
	}

	private void OnDownAttack()
	{
		InputManager.OnUITriggerKey(EInputKeyType.EPageSkyBattleAttack, isPress: true);
	}

	private void OnUpAttack()
	{
		InputManager.OnUITriggerKey(EInputKeyType.EPageSkyBattleAttack, isPress: false);
	}

	private void PlayAnim(string animName)
	{
		if (!(m_attackAnim == null))
		{
			m_attackAnim.Play(animName, 1);
		}
	}
}
