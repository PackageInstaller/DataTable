using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace Battle.BattleDebug;

public sealed class ObjectDebugView : DebugView
{
	private static readonly Dictionary<Type, Dictionary<string, MemberInfo>> IOBGJOHNGFG = new Dictionary<Type, Dictionary<string, MemberInfo>>();

	private Dictionary<string, DebugView> IFNCLECGNOA = new Dictionary<string, DebugView>();

	private DebugView ACDPAAALDLK;

	private void ANBFHNHIINK()
	{
		if (DEJHKFNMLIE == null || IOBGJOHNGFG.ContainsKey(DEJHKFNMLIE))
		{
			return;
		}
		FieldInfo[] fields = DEJHKFNMLIE.GetFields(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		Dictionary<string, MemberInfo> dictionary = null;
		if (!IOBGJOHNGFG.ContainsKey(DEJHKFNMLIE))
		{
			IOBGJOHNGFG.Add(DEJHKFNMLIE, new Dictionary<string, MemberInfo>());
		}
		dictionary = IOBGJOHNGFG.get_Item(DEJHKFNMLIE);
		FieldInfo[] array = fields;
		foreach (FieldInfo fieldInfo in array)
		{
			if (!dictionary.ContainsKey(fieldInfo.Name))
			{
				dictionary.Add(fieldInfo.Name, fieldInfo);
			}
		}
		PropertyInfo[] properties = DEJHKFNMLIE.GetProperties(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (propertyInfo.GetIndexParameters().Length == 0)
			{
				dictionary.Add(propertyInfo.Name, propertyInfo);
			}
		}
	}

	private void LFKFOIHLHAC(string GMBEAFBHHHH, MemberInfo LCMOKGNKCFN)
	{
		object obj = null;
		Type type = null;
		if ((LCMOKGNKCFN.MemberType & MemberTypes.Field) != 0)
		{
			FieldInfo fieldInfo = (FieldInfo)LCMOKGNKCFN;
			type = fieldInfo.FieldType;
			obj = fieldInfo.GetValue(KKGEHCPMFDC);
			if (obj != null)
			{
				type = obj.GetType();
			}
		}
		else
		{
			if ((LCMOKGNKCFN.MemberType & MemberTypes.Property) == 0)
			{
				return;
			}
			PropertyInfo propertyInfo = (PropertyInfo)LCMOKGNKCFN;
			try
			{
				type = propertyInfo.PropertyType;
				obj = propertyInfo.GetValue(KKGEHCPMFDC);
				if (obj != null)
				{
					type = obj.GetType();
				}
			}
			catch
			{
				return;
			}
		}
		if (IFNCLECGNOA.ContainsKey(GMBEAFBHHHH))
		{
			if (IFNCLECGNOA.get_Item(GMBEAFBHHHH) == null && !GPMNJHOFCOF(type))
			{
				IFNCLECGNOA.set_Item(GMBEAFBHHHH, DebugView.DBHKJCPNMLM(transform, GMBEAFBHHHH, obj, type));
			}
			if (IFNCLECGNOA.get_Item(GMBEAFBHHHH) != null && !object.Equals(IFNCLECGNOA.get_Item(GMBEAFBHHHH).KKGEHCPMFDC, obj))
			{
				UnityEngine.Object.Destroy(IFNCLECGNOA.get_Item(GMBEAFBHHHH).gameObject);
			}
		}
		else if (!GPMNJHOFCOF(type))
		{
			IFNCLECGNOA.Add(GMBEAFBHHHH, DebugView.DBHKJCPNMLM(transform, GMBEAFBHHHH, obj, type));
		}
		MemberValue.Add(GMBEAFBHHHH, obj);
	}

	private void KBBGHELCGMD()
	{
		if (!(ACDPAAALDLK != null) && !(DEJHKFNMLIE.BaseType == null))
		{
			string nDAHIIHABME = $"Base:{DEJHKFNMLIE.BaseType}";
			ACDPAAALDLK = DebugView.DBHKJCPNMLM(transform, nDAHIIHABME, KKGEHCPMFDC, DEJHKFNMLIE.BaseType);
		}
	}

	public override void FFEPMHOEBGL()
	{
		ANBFHNHIINK();
		Dictionary<string, MemberInfo> dictionary = IOBGJOHNGFG.get_Item(DEJHKFNMLIE);
		SortedMemberName.Clear();
		SortedMemberName.AddRange(dictionary.Keys);
		SortedMemberName.Sort();
		KBBGHELCGMD();
		MemberValue.Clear();
		foreach (string item in SortedMemberName)
		{
			LFKFOIHLHAC(item, dictionary.get_Item(item));
		}
	}
}
