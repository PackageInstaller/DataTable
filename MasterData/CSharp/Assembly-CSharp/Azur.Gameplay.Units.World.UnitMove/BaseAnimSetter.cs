using Lens.Framework;

namespace Azur.Gameplay.Units.World.UnitMove;

public abstract class BaseAnimSetter : IClass
{
	public uint objIndex { get; set; }

	public int version { get; set; }

	public WorldUnit Owner { get; private set; }

	public virtual void OnReset()
	{
		Owner = null;
	}

	public void Bind(WorldUnit worldUnit)
	{
		Owner = worldUnit;
		OnBind();
	}

	public abstract void ApplyMoveParam(UnitMoveState moveState, float deltaTime);

	public virtual void OnSwitchViewType(EWorldNpcInstanceType instanceType)
	{
	}

	protected virtual void OnBind()
	{
	}
}
