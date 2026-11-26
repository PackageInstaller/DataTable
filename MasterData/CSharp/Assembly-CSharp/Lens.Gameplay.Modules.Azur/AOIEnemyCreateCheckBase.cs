namespace Lens.Gameplay.Modules.Azur;

public abstract class AOIEnemyCreateCheckBase : IAOIEnemyCreateCheck
{
	public AOIEnemyCreateCheckBase Init()
	{
		OnInit();
		return this;
	}

	public void Destroy()
	{
		OnDestroy();
	}

	protected virtual void OnInit()
	{
	}

	protected virtual void OnDestroy()
	{
	}

	public abstract bool CanCreate(AOIEnemyCheckShareData shareData, AOIEnemyCheckData data);
}
