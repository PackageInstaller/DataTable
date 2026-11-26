namespace Lens.Gameplay.Modules.Azur;

public class AOIEnemyCreateCheckSpecialType : AOIEnemyCreateCheckBase
{
	public override bool CanCreate(AOIEnemyCheckShareData shareData, AOIEnemyCheckData data)
	{
		return data.specialKiboType > 0;
	}
}
