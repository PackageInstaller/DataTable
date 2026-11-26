namespace Lens.Gameplay.Modules.Azur;

public interface IAOIEnemyCreateCheck
{
	bool CanCreate(AOIEnemyCheckShareData shareData, AOIEnemyCheckData data);
}
