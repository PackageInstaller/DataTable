using System;
using System.Runtime.InteropServices;
using Unity.Collections.LowLevel.Unsafe;

namespace Lens.Framework.Avatar;

public class EffectConst
{
	public enum EffectProperty
	{
		Show,
		Alpha,
		Pause,
		Speed,
		Count
	}

	[StructLayout(LayoutKind.Sequential, Size = 1)]
	public readonly struct PropertyStoreConfig : IEffectPropertyStoreConfig<EffectProperty>
	{
		public int count => 4;

		public int ToIndex(EffectProperty key)
		{
			return (int)key;
		}

		public bool TryGetPropertyType(EffectProperty key, out Type propertyType)
		{
			return EffectConst.TryGetPropertyType(key, out propertyType);
		}

		public T GetDefaultValue<T>(EffectProperty key)
		{
			return EffectConst.GetDefaultValue<T>(key);
		}

		public bool IsDefaultValue<T>(EffectProperty key, T value)
		{
			return EffectConst.IsDefaultValue(key, value);
		}
	}

	public enum Sign
	{
		Common,
		FadeCommon,
		EffectSystem,
		AvatarEffect,
		Animation,
		FreeLerp,
		KiboSummon,
		GlobalEffectConfig,
		AvatarEffectFade,
		EntityHide,
		KiboCatch,
		MonsterPerform,
		StoryPlay,
		EffectManager,
		ItemEffectControl,
		RawSpeed,
		EffectEmitter,
		EffectTag
	}

	public enum Priory
	{
		LevelCommon
	}

	public static readonly Type[] TypeSign = new Type[4]
	{
		typeof(EffectShow),
		typeof(EffectFade),
		typeof(EffectPause),
		typeof(EffectSpeed)
	};

	public static bool TryGetPropertyType(EffectProperty key, out Type propertyType)
	{
		if ((uint)key < (uint)TypeSign.Length)
		{
			propertyType = TypeSign[(int)key];
			return propertyType != null;
		}
		propertyType = null;
		return false;
	}

	public static T GetDefaultValue<T>(EffectProperty key)
	{
		if (typeof(T) == typeof(float))
		{
			float from = GetDefaultFloat(key);
			return UnsafeUtility.As<float, T>(ref from);
		}
		if (typeof(T) == typeof(bool))
		{
			bool from2 = GetDefaultBool(key);
			return UnsafeUtility.As<bool, T>(ref from2);
		}
		return default;
	}

	public static bool IsDefaultValue<T>(EffectProperty key, T value)
	{
		if (typeof(T) == typeof(float))
		{
			float num = UnsafeUtility.As<T, float>(ref value);
			return num.Equals(GetDefaultFloat(key));
		}
		if (typeof(T) == typeof(bool))
		{
			return UnsafeUtility.As<T, bool>(ref value) == GetDefaultBool(key);
		}
		return false;
	}

	public static bool ShouldKeepPropertyOnEffectReset(EffectProperty key)
	{
		if (key == EffectProperty.Alpha || key == EffectProperty.Speed)
		{
			return true;
		}
		return false;
	}

	private static float GetDefaultFloat(EffectProperty key)
	{
		if (key == EffectProperty.Alpha || key == EffectProperty.Speed)
		{
			return 1f;
		}
		return 0f;
	}

	private static bool GetDefaultBool(EffectProperty key)
	{
		if (key == EffectProperty.Show)
		{
			return true;
		}
		return false;
	}
}
