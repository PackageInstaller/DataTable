public class GridMobilityCostData
{
	public int costForLightLand = 1;

	public int costForMediumLand = 1;

	public int costForHeavyLand = 1;

	public int costForLightAir = 1;

	public int costForMediumAir = 1;

	public int costForHeavyAir = 1;

	public GridMobilityCostData()
	{
	}

	public GridMobilityCostData(int costForLightLand, int costForMediumLand, int costForHeavyLand, int costForLightAir, int costForMediumAir, int costForHeavyAir)
	{
		this.costForLightLand = costForLightLand;
		this.costForMediumLand = costForMediumLand;
		this.costForHeavyLand = costForHeavyLand;
		this.costForLightAir = costForLightAir;
		this.costForMediumAir = costForMediumAir;
		this.costForHeavyAir = costForHeavyAir;
	}

	public int GetCost(ArmySpecify specify, ArmyType type)
	{
		if (specify == ArmySpecify.Light && type == ArmyType.Land)
		{
			return costForLightLand;
		}
		if (specify == ArmySpecify.Medium && type == ArmyType.Land)
		{
			return costForMediumLand;
		}
		if (specify == ArmySpecify.Heavy && type == ArmyType.Land)
		{
			return costForHeavyLand;
		}
		if (specify == ArmySpecify.Light && type == ArmyType.Air)
		{
			return costForLightAir;
		}
		if (specify == ArmySpecify.Medium && type == ArmyType.Air)
		{
			return costForMediumAir;
		}
		if (specify == ArmySpecify.Heavy && type == ArmyType.Air)
		{
			return costForHeavyAir;
		}
		return 1;
	}
}
