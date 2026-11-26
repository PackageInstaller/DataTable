using System;
using System.Runtime.InteropServices;
using Unity.Collections.LowLevel.Unsafe;

namespace Lens.Framework.Avatar;

public class AvatarEffectConst
{
	public enum AvatarProperty
	{
		Alpha,
		Count
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public readonly struct PropertyStoreConfig : IEffectPropertyStoreConfig<AvatarProperty>
	{
		public int count => 1;

		public int ToIndex(AvatarProperty key)
		{
			return (int)key;
		}

		public bool TryGetPropertyType(AvatarProperty key, out Type propertyType)
		{
			return AvatarEffectConst.TryGetPropertyType(key, out propertyType);
		}

		public T GetDefaultValue<T>(AvatarProperty key)
		{
			return AvatarEffectConst.GetDefaultValue<T>(key);
		}

		public bool IsDefaultValue<T>(AvatarProperty key, T value)
		{
			return AvatarEffectConst.IsDefaultValue(key, value);
		}
	}

	public enum Sign
	{
		Common,
		FadeCommon,
		EffectSystem
	}

	public enum Priory
	{
		LevelCommon
	}

	public static readonly Type[] TypeSign = new Type[1] { typeof(AvatarEffectFade) };

	public static bool TryGetPropertyType(AvatarProperty key, out Type propertyType)
	{
		if ((uint)key < (uint)TypeSign.Length)
		{
			propertyType = TypeSign[(int)key];
			return propertyType != null;
		}
		propertyType = null;
		return false;
	}

	public static T GetDefaultValue<T>(AvatarProperty key)
	{
		if (typeof(T) == typeof(float))
		{
			float from = GetDefaultFloat(key);
			return UnsafeUtility.As<float, T>(ref from);
		}
		return default;
	}

	public static bool IsDefaultValue<T>(AvatarProperty key, T value)
	{
		if (typeof(T) == typeof(float))
		{
			float num = UnsafeUtility.As<T, float>(ref value);
			return num.Equals(GetDefaultFloat(key));
		}
		return false;
	}

	private static float GetDefaultFloat(AvatarProperty key)
	{
		if (key == AvatarProperty.Alpha)
		{
			return 1f;
		}
		return 0f;
	}
}
