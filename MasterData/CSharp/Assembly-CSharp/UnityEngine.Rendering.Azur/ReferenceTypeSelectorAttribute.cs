using System;
using System.Collections.Generic;
using System.Linq;

namespace UnityEngine.Rendering.Azur;

[AttributeUsage(AttributeTargets.Field)]
public class ReferenceTypeSelectorAttribute : PropertyAttribute
{
	private string filterMethod;

	public bool isAbstractBase { get; private set; }

	public bool isValidate { get; private set; }

	public Type baseType { get; private set; }

	public IEnumerable<Type> subTypes { get; private set; }

	public ReferenceTypeSelectorAttribute(Type baseType)
	{
		this.baseType = baseType;
		subTypes = from t in baseType.Assembly.GetTypes()
			where baseType.IsAssignableFrom(t) && t != baseType && !t.IsAbstract && !t.IsGenericTypeDefinition
			select t;
		isAbstractBase = baseType.IsAbstract;
		isValidate = true;
	}

	public ReferenceTypeSelectorAttribute(Type baseType, string filterMethod)
	{
		this.baseType = baseType;
		this.filterMethod = filterMethod;
		isAbstractBase = baseType.IsAbstract;
	}
}
