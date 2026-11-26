using System;
using System.Collections.Generic;
using Azur.Core.VM;

namespace Azur.Gameplay.UI;

public class PageConfigMapTypesGetter : ITargetTypesGetter
{
	public static readonly int GroupId = TargetTypesHelper.idCounter++;

	public int step => 2;

	public int groupId => GroupId;

	public void GetTargetTypes(List<Type> types)
	{
		TargetTypesHelper.GetTargetTypesWithAttribute(types, typeof(CSPageAttribute));
	}
}
