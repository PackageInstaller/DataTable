using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.Logic;

public abstract class LogicBaseEntityComponent : IReusableClass
{
	public abstract uint MaxStore { get; }

	public bool isReleased { get; private set; } = true;

	public abstract void Awake(BaseEntity entity);

	public abstract void LogicOnUpdate();

	public abstract void OnRelease();

	public abstract void StopComponentBehav();

	public void OnInit(BaseEntity entity)
	{
		isReleased = false;
		Awake(entity);
	}

	public void OnReset()
	{
		isReleased = true;
		OnRelease();
	}
}
