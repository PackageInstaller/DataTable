using System;

namespace Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

[AttributeUsage(AttributeTargets.Field)]
public abstract class DrawerAttribute : Attribute
{
	public virtual int priority => int.MaxValue;

	public virtual bool isDecorator => false;
}
