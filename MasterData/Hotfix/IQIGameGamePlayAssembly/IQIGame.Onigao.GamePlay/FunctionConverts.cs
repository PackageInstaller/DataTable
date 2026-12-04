namespace IQIGame.Onigao.GamePlay;

public static class FunctionConverts
{
	public static int ConvertByUIHeroInfoType(UIHeroInfoTabType type)
	{
		return type switch
		{
			UIHeroInfoTabType.Equip => 10012, 
			UIHeroInfoTabType.UpLevel => 10005, 
			UIHeroInfoTabType.UpStar => 10006, 
			UIHeroInfoTabType.Skill => 10008, 
			UIHeroInfoTabType.FateTrajectory => 10007, 
			_ => 0, 
		};
	}
}
