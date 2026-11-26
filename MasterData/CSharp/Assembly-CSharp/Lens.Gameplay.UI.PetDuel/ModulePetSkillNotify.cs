using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.KiboDuel;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI.PetDuel;

public class ModulePetSkillNotify : UIModule
{
	protected const string PLAYER_NOTIFY = "playerNotify";

	protected const string ENEMY_NOTIFY = "enemyNotify";

	protected const string CONTENT_ACTIVE = "contentActive";

	protected const string PLAYER_ACTIVE = "playerActive";

	protected const string ENEMY_ACTIVE = "enemyActive";

	protected UIBindingBinderWrap<ModulePetNotify> m_playerNotify;

	protected UIBindingBinderWrap<ModulePetNotify> m_enemyNotify;

	protected GameObjectBinderWrapBool m_contentActive;

	protected GameObjectBinderWrapBool m_playerActive;

	protected GameObjectBinderWrapBool m_enemyActive;

	protected const string PLAYER_NOTIFY_ANIM = "playerNotifyAnim";

	protected const string ENEMY_NOTIFY_ANIM = "enemyNotifyAnim";

	protected Animation m_playerNotifyAnim;

	protected Animation m_enemyNotifyAnim;

	private const string PLAYER_NOTIFY_ANIM_NAME = "anim_petbattle_skill_Lin";

	private const string ENEMY_NOTIFY_ANIM_NAME = "anim_petbattle_skill_Rin";

	private bool playerShow;

	private bool enemyShow;

	private ModulePetNotify playerNotify;

	private ModulePetNotify enemyNotify;

	public override void BindComponent()
	{
		base.BindComponent();
		m_playerNotifyAnim = bind.GetComponent<Animation>("playerNotifyAnim");
		m_enemyNotifyAnim = bind.GetComponent<Animation>("enemyNotifyAnim");
		m_playerNotify = new UIBindingBinderWrap<ModulePetNotify>("playerNotify", bind, this);
		m_enemyNotify = new UIBindingBinderWrap<ModulePetNotify>("enemyNotify", bind, this);
		m_contentActive = new GameObjectBinderWrapBool("contentActive", bind);
		m_playerActive = new GameObjectBinderWrapBool("playerActive", bind);
		m_enemyActive = new GameObjectBinderWrapBool("enemyActive", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_playerNotify.Dispose();
		m_enemyNotify.Dispose();
	}

	public override void Created()
	{
		playerShow = TDGameTable.GetData("KIBO_DUEL_CUT_IN_PLAYER").boolVal;
		enemyShow = TDGameTable.GetData("KIBO_DUEL_CUT_IN_ENEMY").boolVal;
		AzurWorld.KiboDuelSystemMgr.RegisterEvent(EKiboDuelEvent.KiBoUltraSkillStart, OnKiboUltraSkillStart);
		AzurWorld.KiboDuelSystemMgr.RegisterEvent(EKiboDuelEvent.RestartKiBoDuel, OnRestartKiboDuel);
		playerNotify = m_playerNotify.Value;
		enemyNotify = m_enemyNotify.Value;
		m_playerActive.Value = false;
		m_enemyActive.Value = false;
	}

	public override void OnClose()
	{
		base.OnClose();
		AzurWorld.KiboDuelSystemMgr.UnregisterEvent(EKiboDuelEvent.KiBoUltraSkillStart, OnKiboUltraSkillStart);
		AzurWorld.KiboDuelSystemMgr.UnregisterEvent(EKiboDuelEvent.RestartKiBoDuel, OnRestartKiboDuel);
	}

	private void OnKiboUltraSkillStart(EKiboDuelEvent e, VarList v)
	{
		ulong guid = v.GetUlong(0);
		int petConfigId = v.GetInt(1);
		int skillId = v.GetInt(2);
		if (v.GetBool(3))
		{
			m_playerNotifyAnim.Stop();
			m_playerActive.Value = false;
			if (playerShow)
			{
				playerNotify.SetSkill(guid, petConfigId, skillId);
				m_playerActive.Value = true;
				m_playerNotifyAnim.Play("anim_petbattle_skill_Lin");
				AudioManager.Play("Play_SFX_System_QiboBattle_Qibo_SkillCast_Left");
				AudioManager.Play("Play_QVO_Battle_" + petConfigId + "_HeavyAttack_QBF");
			}
		}
		else
		{
			m_enemyNotifyAnim.Stop();
			m_enemyActive.Value = false;
			if (enemyShow)
			{
				enemyNotify.SetSkill(guid, petConfigId, skillId, isPlayer: false);
				m_enemyActive.Value = true;
				m_enemyNotifyAnim.Play("anim_petbattle_skill_Rin");
				AudioManager.Play("Play_SFX_System_QiboBattle_Qibo_SkillCast_Right");
			}
		}
	}

	private void OnRestartKiboDuel(EKiboDuelEvent e, VarList v)
	{
		m_playerNotifyAnim.Stop();
		m_enemyNotifyAnim.Stop();
		m_enemyActive.Value = false;
		m_playerActive.Value = false;
	}
}
