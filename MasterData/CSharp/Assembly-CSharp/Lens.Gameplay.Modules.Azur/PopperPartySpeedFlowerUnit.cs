using Azur.Gameplay.Table;

namespace Lens.Gameplay.Modules.Azur;

public class PopperPartySpeedFlowerUnit : PopperPartyBuffNpcUnit
{
	protected override IPopperPartyBuffEffectUnit GetBuffEffectUnit(int expandId)
	{
		return AzurWorld.WorldMapMgr.GetWorldMapUnit<PopperPartySpeedEffectUnit>(expandId);
	}

	protected override string GetAnimName()
	{
		return TDGameTable.QueryString(ConstType.POPPERPARTY_SPEED_FLOWER_ANIM, "Personal1");
	}
}
