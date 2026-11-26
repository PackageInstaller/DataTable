using System;
using System.Reflection;
using Azur.Gameplay.Log;

namespace Lens.Gameplay.Managers.WorldScene.Test;

public static class DebugUtils
{
	public static void CopyProperties(object src, object dst, BindingFlags srcFlags = BindingFlags.Instance | BindingFlags.NonPublic, BindingFlags dstFlags = BindingFlags.Instance | BindingFlags.Public)
	{
		Type type = src.GetType();
		FieldInfo[] fields = dst.GetType().GetFields(dstFlags);
		foreach (FieldInfo fieldInfo in fields)
		{
			FieldInfo field = type.GetField(fieldInfo.Name, srcFlags);
			if (null == field || fieldInfo.FieldType != field.FieldType)
			{
				MJLog.LogError("{0} {1} type mismatch or is null", fieldInfo.Name, fieldInfo.FieldType);
				continue;
			}
			try
			{
				fieldInfo.SetValue(dst, field.GetValue(src));
			}
			catch (Exception)
			{
			}
		}
	}

	public static float ByteToMB(long size)
	{
		return (float)Math.Round((double)(size / 1024) / 1024.0, 3);
	}
}
