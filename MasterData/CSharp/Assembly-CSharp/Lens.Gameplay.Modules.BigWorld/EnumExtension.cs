using System;
using System.ComponentModel;
using System.Reflection;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public static class EnumExtension
{
	public static T GetAttribute<T>(this Enum value) where T : Attribute
	{
		MemberInfo[] member = value.GetType().GetMember(value.ToString());
		if (member.Length == 0)
		{
			return null;
		}
		object[] customAttributes = member[0].GetCustomAttributes(typeof(T), inherit: false);
		if (customAttributes.Length == 0)
		{
			return null;
		}
		return (T)customAttributes[0];
	}

	public static object[] GetAttributes<T>(this Enum value) where T : Attribute
	{
		MemberInfo[] member = value.GetType().GetMember(value.ToString());
		if (member.Length == 0)
		{
			return new object[0];
		}
		object[] customAttributes = member[0].GetCustomAttributes(typeof(T), inherit: false);
		if (customAttributes.Length == 0)
		{
			return new object[0];
		}
		return customAttributes;
	}

	public static string ToName(this Enum value)
	{
		InspectorNameAttribute attribute = value.GetAttribute<InspectorNameAttribute>();
		if (attribute != null)
		{
			return attribute.displayName;
		}
		DescriptionAttribute attribute2 = value.GetAttribute<DescriptionAttribute>();
		if (attribute2 != null)
		{
			return attribute2.Description;
		}
		return value.ToString();
	}
}
