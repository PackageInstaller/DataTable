using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using UnityEngine;

public static class LMDDIJGDJBN
{
	public static T KDKIIMDDIBM<T>(this GameObject PJIBLJBPEAO, T IGNKEDAMAOG) where T : Component
	{
		Type type = IGNKEDAMAOG.GetType();
		T val = PJIBLJBPEAO.AddComponent(type) as T;
		if (val == null)
		{
			return null;
		}
		return val.AOICNFEAFMG(IGNKEDAMAOG);
	}

	public static void CCCOFOLMDJB(string IIMAPFMNFHC, string MEDEBCCHKPF)
	{
		Process process = new Process();
		IIMAPFMNFHC = IIMAPFMNFHC.Replace("\\\\", "\\");
		process.StartInfo.FileName = MEDEBCCHKPF;
		process.StartInfo.WorkingDirectory = IIMAPFMNFHC;
		process.StartInfo.CreateNoWindow = true;
		process.Start();
		process.WaitForExit();
	}

	public static KeyValuePair<K, V> GBCCICICHAJ<K, V>(this K BEHMKEPMCJI, V NECKPKCEBJM)
	{
		return new KeyValuePair<K, V>(BEHMKEPMCJI, NECKPKCEBJM);
	}

	public static T AOICNFEAFMG<T>(this Component EIKBPCDDPBM, T FAGMGGJEEDO) where T : Component
	{
		Type type = EIKBPCDDPBM.GetType();
		if (type != FAGMGGJEEDO.GetType())
		{
			return null;
		}
		BindingFlags bindingAttr = BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
		PropertyInfo[] properties = type.GetProperties(bindingAttr);
		foreach (PropertyInfo propertyInfo in properties)
		{
			if (propertyInfo.CanWrite)
			{
				try
				{
					propertyInfo.SetValue(EIKBPCDDPBM, propertyInfo.GetValue(FAGMGGJEEDO, null), null);
				}
				catch
				{
				}
			}
		}
		FieldInfo[] fields = type.GetFields(bindingAttr);
		foreach (FieldInfo fieldInfo in fields)
		{
			fieldInfo.SetValue(EIKBPCDDPBM, fieldInfo.GetValue(FAGMGGJEEDO));
		}
		return EIKBPCDDPBM as T;
	}

	public static T NFBMKJIIMBJ<T>(this Component EIKBPCDDPBM, T FAGMGGJEEDO) where T : Component
	{
		Type type = EIKBPCDDPBM.GetType();
		if (type != FAGMGGJEEDO.GetType())
		{
			return null;
		}
		BindingFlags bindingAttr = BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
		Type type2 = type;
		while (type2.IsSubclassOf(typeof(Component)))
		{
			PropertyInfo[] properties = type2.GetProperties(bindingAttr);
			foreach (PropertyInfo propertyInfo in properties)
			{
				if (propertyInfo.CanWrite)
				{
					try
					{
						propertyInfo.SetValue(EIKBPCDDPBM, propertyInfo.GetValue(FAGMGGJEEDO, null), null);
					}
					catch
					{
					}
				}
			}
			FieldInfo[] fields = type2.GetFields(bindingAttr);
			foreach (FieldInfo fieldInfo in fields)
			{
				fieldInfo.SetValue(EIKBPCDDPBM, fieldInfo.GetValue(FAGMGGJEEDO));
			}
			type2 = type2.BaseType;
		}
		return EIKBPCDDPBM as T;
	}
}
