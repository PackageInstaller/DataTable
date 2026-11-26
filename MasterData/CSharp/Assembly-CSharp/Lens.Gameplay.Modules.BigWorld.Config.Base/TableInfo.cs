using System;

namespace Lens.Gameplay.Modules.BigWorld.Config.Base;

[AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
public class TableInfo : Attribute
{
	public bool IsBattle { get; set; }

	public bool InitLoad { get; set; }

	public TableInfo(bool isBattle, bool isInitLoad = true)
	{
		IsBattle = isBattle;
		InitLoad = isInitLoad;
	}
}
