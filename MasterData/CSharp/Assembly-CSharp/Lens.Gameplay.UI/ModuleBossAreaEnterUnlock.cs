using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Lens.Gameplay.UI;

public class ModuleBossAreaEnterUnlock : BaseUIModulesUnlock
{
	public ModuleBossAreaEnterUnlock()
	{
		m_moduleName = "moduleBossAreaEnter";
	}

	public override void Register(bool isRegist)
	{
		base.Register(isRegist);
		if (isRegist)
		{
			EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.MonsterInEnterBattleRangeChange, SystemFeatureUnlocked);
			AzurWorld.playerMgr.RegisterEvent(EPlayerEvent.EPlayerFightStateChangeEvent, OnPlayerFightStateChange);
		}
		else
		{
			EventAdapter<EWorldObjectEvent>.instance.Cancel(EWorldObjectEvent.MonsterInEnterBattleRangeChange, SystemFeatureUnlocked);
			AzurWorld.playerMgr.UnregisterEvent(EPlayerEvent.EPlayerFightStateChangeEvent, OnPlayerFightStateChange);
		}
	}

	public override bool IsUnlock()
	{
		return false;
	}

	public void SystemFeatureUnlocked(EWorldObjectEvent id, VarList args)
	{
		if (!args.GetBool(0) || BattleManager.IsInBossBattle())
		{
			isUnlocked = false;
			return;
		}
		int num = args.GetInt(2);
		if (TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(num) == null)
		{
			isUnlocked = false;
			return;
		}
		m_dynamicOptions = new ModuleBossAreaEnterOptions
		{
			monsterId = num
		};
		isUnlocked = true;
	}

	private void OnPlayerFightStateChange(EPlayerEvent id, VarList args = null)
	{
		if (args.GetInt(0) == 2)
		{
			isUnlocked = false;
		}
	}
}
