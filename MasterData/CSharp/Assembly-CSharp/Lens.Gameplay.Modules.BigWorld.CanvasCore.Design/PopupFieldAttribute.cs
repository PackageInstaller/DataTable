using System;

namespace Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;

[AttributeUsage(AttributeTargets.Field)]
public class PopupFieldAttribute : DrawerAttribute
{
	public readonly object[] options;

	public PopupFieldAttribute(params object[] options)
	{
		this.options = options;
	}
}
