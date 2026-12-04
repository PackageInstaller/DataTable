namespace IQIGame.Onigao.GamePlay;

public abstract class LevelEntityBaseComponent : TReusableEvtComponent
{
	public LevelPlayBaseEntity entity { get; protected set; }

	public override void OnCreate(TEntity entity)
	{
		this.entity = entity as LevelPlayBaseEntity;
	}

	public override void OnReset()
	{
		base.OnReset();
		entity = null;
	}
}
