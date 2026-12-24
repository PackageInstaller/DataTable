namespace Game.Base.UniScript.CanvasCore
{
	public static class ObjectUtils
	{
		public static bool AnyEquals(object a, object b)
		{
						goto __obf_state_217_default;
			__obf_state_217_2:
				return a == b;
			__obf_state_217_3:
				if (!object.Equals(a, b))
				{
					goto __obf_state_217_2;
				}
				goto IL_003c;
			__obf_state_217_default:
				if (a != b)
				{
					goto __obf_state_217_3;
				}
				goto IL_003c;
			__obf_state_217_0:
				{
					return (byte)(1) != 0;
				}
			IL_003c:
				goto __obf_state_217_0;


		}

		public static bool Is<T>(this object o, out T result)
		{
			if (o is T)
			{
				result = (T)o;
				return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			}
			result = default;
			return (byte)(0) != 0;
		}
	}
}
