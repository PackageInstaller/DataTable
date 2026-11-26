using System;
using System.Collections.Generic;
using Azur.Core.VM;

namespace Lens.Gameplay.Modules.BigWorld;

public class WorldClassPreloadTypesGetter : ITargetTypesGetter
{
	public static readonly int GroupId = TargetTypesHelper.idCounter++;

	public int step => 2;

	public int groupId => GroupId;

	public void GetTargetTypes(List<Type> types)
	{
		Type[] array = new Type[5]
		{
			typeof(SkillBehaviorBase),
			typeof(BaseElement),
			typeof(BulletTriggerBase),
			typeof(BulletConditionBase),
			typeof(BulletBaseMove)
		};
		foreach (Type allRuntimeType in TargetTypesHelper.GetAllRuntimeTypes())
		{
			if (allRuntimeType.IsGenericType || allRuntimeType.IsAbstract)
			{
				continue;
			}
			Type[] array2 = array;
			foreach (Type c in array2)
			{
				if (allRuntimeType.IsSubclassOf(c))
				{
					types.Add(allRuntimeType);
					break;
				}
			}
		}
	}
}
