using System;
using System.Collections.Generic;
using System.Reflection;

namespace BehaviorDesigner.Runtime;

public static class BehaviorDesignerUtility
{
	private static Dictionary<Type, Dictionary<FieldInfo, bool>> attributeFieldCache = new Dictionary<Type, Dictionary<FieldInfo, bool>>();

	public static bool HasAttribute(FieldInfo field, Type attributeType)
	{
		Dictionary<FieldInfo, bool> dictionary = null;
		if (attributeFieldCache.ContainsKey(attributeType))
		{
			dictionary = attributeFieldCache.get_Item(attributeType);
		}
		if (dictionary == null)
		{
			dictionary = new Dictionary<FieldInfo, bool>();
		}
		if (dictionary.ContainsKey(field))
		{
			return dictionary.get_Item(field);
		}
		bool flag = field.GetCustomAttributes(attributeType, inherit: false).Length != 0;
		dictionary.Add(field, flag);
		if (!attributeFieldCache.ContainsKey(attributeType))
		{
			attributeFieldCache.Add(attributeType, dictionary);
		}
		return flag;
	}
}
