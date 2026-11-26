using Azur.Gameplay.Table;

namespace Lens.Gameplay.Modules.Azur;

public class PopperPartyVoltDollUnit : PopperPartyBuffNpcUnit
{
	protected override IPopperPartyBuffEffectUnit GetBuffEffectUnit(int expandId)
	{
		return AzurWorld.WorldMapMgr.GetWorldMapUnit<PopperPartyStunEffectUnit>(expandId);
	}

	protected override string GetAnimName()
	{
		return TDGameTable.QueryString(ConstType.POPPERPARTY_VOLT_DOLL_ANIM, "Personal1");
	}
}
