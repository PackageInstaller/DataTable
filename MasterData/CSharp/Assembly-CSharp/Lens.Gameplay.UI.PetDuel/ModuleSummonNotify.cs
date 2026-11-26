using AK.Wwise;
using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.KiboDuel;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.UI.PetDuel;

public class ModuleSummonNotify : UIModule
{
	private const string PLAYER_NOTIFY = "playerNotify";

	private const string ENEMY_NOTIFY = "enemyNotify";

	private const string CONTENT_ACTIVE = "contentActive";

	private const string PLAYER_ACTIVE = "playerActive";

	private const string ENEMY_ACTIVE = "enemyActive";

	private UIBindingBinderWrap<ModulePetNotify> m_playerNotify;

	private UIBindingBinderWrap<ModulePetNotify> m_enemyNotify;

	private GameObjectBinderWrapBool m_contentActive;

	private GameObjectBinderWrapBool m_playerActive;

	private GameObjectBinderWrapBool m_enemyActive;

	private bool playerShow;

	private bool enemyShow;

	private bool playerSummonedOnce;

	private bool enemySummonedOnce;

	private ModulePetNotify playerNotify;

	private ModulePetNotify enemyNotify;

	public override void BindComponent()
	{
		base.BindComponent();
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
		AzurWorld.KiboDuelSystemMgr.RegisterEvent(EKiboDuelEvent.KiBoSummoned, OnKiboSummoned);
		AzurWorld.KiboDuelSystemMgr.RegisterEvent(EKiboDuelEvent.RestartKiBoDuel, OnRestartKiboDuel);
		playerNotify = m_playerNotify.Value;
		enemyNotify = m_enemyNotify.Value;
		m_playerActive.Value = false;
		m_enemyActive.Value = false;
	}

	public override void OnClose()
	{
		base.OnClose();
		AzurWorld.KiboDuelSystemMgr.UnregisterEvent(EKiboDuelEvent.KiBoSummoned, OnKiboSummoned);
		AzurWorld.KiboDuelSystemMgr.UnregisterEvent(EKiboDuelEvent.RestartKiBoDuel, OnRestartKiboDuel);
	}

	private void OnKiboSummoned(EKiboDuelEvent e, VarList v)
	{
		ulong guid = v.GetUlong(0);
		int configId = v.GetInt(1);
		bool flag = v.GetBool(2);
		ulong souPetGuid = v.GetUlong(3);
		if (flag)
		{
			m_playerActive.Value = false;
			if (playerShow)
			{
				if (!playerSummonedOnce)
				{
					playerSummonedOnce = true;
					return;
				}
				playerNotify.SetPet(configId, guid, isPlayer: true, souPetGuid);
				m_playerActive.Value = true;
				AudioManager.Play("Play_SFX_System_QiboBattle_Summon_Left");
				AudioManager.Play("Play_QVO_Battle_" + configId + "_IntoBattle_QBF");
			}
			return;
		}
		m_enemyActive.Value = false;
		if (enemyShow)
		{
			if (!enemySummonedOnce)
			{
				enemySummonedOnce = true;
				return;
			}
			enemyNotify.SetPet(configId, guid, isPlayer: false, souPetGuid);
			m_enemyActive.Value = true;
			AudioManager.Play("Play_SFX_System_QiboBattle_Summon_Right");
		}
	}

	private void OnRestartKiboDuel(EKiboDuelEvent e, VarList v)
	{
		playerSummonedOnce = false;
		enemySummonedOnce = false;
		m_enemyActive.Value = false;
		m_playerActive.Value = false;
	}
}
