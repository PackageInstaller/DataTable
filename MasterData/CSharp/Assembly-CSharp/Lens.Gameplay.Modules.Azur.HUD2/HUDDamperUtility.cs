using Runtime;

namespace Lens.Gameplay.Modules.Azur.HUD2;

public static class HUDDamperUtility
{
	public static Damper Get(this EHUDDamperType _type)
	{
		return _type switch
		{
			EHUDDamperType.FastCritical => new Damper
			{
				mode = EDamperMode.SpringCritical,
				halfLife = 0.08f
			}, 
			EHUDDamperType.SlowCritical => new Damper
			{
				mode = EDamperMode.SpringCritical,
				halfLife = 0.2f
			}, 
			_ => new Damper
			{
				mode = EDamperMode.Instant
			}, 
		};
	}
}
