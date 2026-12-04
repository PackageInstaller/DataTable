namespace IQIGame.Onigao.GamePlay;

public abstract class TComponent : TObject
{
	public abstract void OnCreate(TEntity entity);

	public virtual void OnUpdate(float deltaTime)
	{
	}
}
