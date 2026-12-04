using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public static class TAnyHelper
{
	public static void SetAny<T>(TAny obj, T v)
	{
		if (obj != null)
		{
			(obj as TAnyVal<T>).value = v;
		}
	}

	public static T GetAny<T>(TAny obj, T defaultValue = default(T))
	{
		if (obj == null)
		{
			return defaultValue;
		}
		if (!(obj is TAnyVal<T> tAnyVal))
		{
			return defaultValue;
		}
		return tAnyVal.value;
	}

	public static TAny NewAny(ETAnyType type)
	{
		TAny result = null;
		switch (type)
		{
		case ETAnyType.Bool:
			result = ClassPool.Get<TAnyBool>();
			break;
		case ETAnyType.Int32:
			result = ClassPool.Get<TAnyInt32>();
			break;
		case ETAnyType.Int64:
			result = ClassPool.Get<TAnyInt64>();
			break;
		case ETAnyType.LFloat:
			result = ClassPool.Get<TAnyLFloat>();
			break;
		case ETAnyType.String:
			result = ClassPool.Get<TAnyString>();
			break;
		case ETAnyType.Vector2:
			result = ClassPool.Get<TAnyVector2>();
			break;
		case ETAnyType.Vector3:
			result = ClassPool.Get<TAnyVector3>();
			break;
		}
		return result;
	}
}
