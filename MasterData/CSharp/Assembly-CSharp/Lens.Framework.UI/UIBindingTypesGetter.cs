using System;
using System.Collections.Generic;
using System.Reflection;
using Azur.Core.VM;

namespace Lens.Framework.UI;

public class UIBindingTypesGetter : ITargetTypesGetter
{
	public static readonly int GroupId = TargetTypesHelper.idCounter++;

	public int step => 2;

	public int groupId => GroupId;

	public void GetTargetTypes(List<Type> types)
	{
		Type[] exportedTypes = Assembly.GetAssembly(typeof(BinderParamsAttribute)).GetExportedTypes();
		foreach (Type type in exportedTypes)
		{
			if (!type.IsAbstract && type.IsDefined(typeof(BinderAttribute), inherit: true))
			{
				types.Add(type);
			}
		}
	}
}
