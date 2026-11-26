using System;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld;

public class FilterData : IClass
{
	public int category;

	public int tempId;

	public int damageType;

	public int damgeElementType;

	public Action filterHandler;

	public int hitChance;

	public uint objIndex { get; set; }

	public int version { get; set; }

	void IClass.OnReset()
	{
		filterHandler = null;
		category = 0;
		tempId = 0;
		damageType = 0;
		damgeElementType = 0;
	}
}
