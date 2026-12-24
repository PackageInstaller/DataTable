namespace YIUIBind
{
	public class UIBindParamVo
	{
		private static readonly YIUIFramework.ObjectPool<UIBindParamVo> g_CacheParam = new YIUIFramework.ObjectPool<UIBindParamVo>(null, (UIBindParamVo l) =>
		{
			l.Reset();
		});

		private object m_Data;

		public UIBindParamVo()
		{
		}

		public UIBindParamVo(object data)
		{
			m_Data = data;
		}

		public T Get<T>(int index = 0, T defaultValue = default(T))
		{
			Get(out var outResult, index, defaultValue);
			return outResult;
		}

		private ParamGetResult Get<T>(out T outResult, int index = 0, T defaultValue = default(T))
		{
			if (m_Data == null)
			{
				outResult = defaultValue;
				return ParamGetResult.DataIsNull;
			}
			if (index < 0)
			{
				outResult = defaultValue;
				return ParamGetResult.IndexIsLess;
			}
			object obj;
			if (m_Data is IList list)
			{
				if (index >= list.Count)
				{
					outResult = defaultValue;
					return ParamGetResult.IndexIsOut;
				}
				obj = list[index];
			}
			else
			{
				if (index != 0)
				{
					outResult = defaultValue;
					return ParamGetResult.IndexIsOut;
				}
				obj = m_Data;
			}
			if (obj is string input && typeof(T).IsNumericType())
			{
				if (StrConv.ToNumber<T>(input, out outResult))
				{
					return ParamGetResult.Success;
				}
				outResult = defaultValue;
				return ParamGetResult.ParseErr;
			}
			try
			{
				outResult = (T)obj;
				return ParamGetResult.Success;
			}
			catch (Exception)
			{
				outResult = defaultValue;
				return ParamGetResult.ParseErr;
			}
		}

		private void Reset()
		{
			if (WrappersManagerImpl.IsPatched(1087))
			{
				WrappersManagerImpl.GetPatch(1087).__Gen_Wrap_11(this);
			}
			else
			{
				m_Data = null;
			}
		}

		public static UIBindParamVo Get(object data = null)
		{
			if (WrappersManagerImpl.IsPatched(1088))
			{
				return WrappersManagerImpl.GetPatch(1088).__Gen_Wrap_256(data);
			}
			UIBindParamVo uIBindParamVo = g_CacheParam.Get();
			uIBindParamVo.m_Data = data;
			return uIBindParamVo;
		}

		public static void Put(UIBindParamVo value)
		{
			if (WrappersManagerImpl.IsPatched(1089))
			{
				WrappersManagerImpl.GetPatch(1089).__Gen_Wrap_11(value);
			}
			else if (value != null)
			{
				value.m_Data = null;
				g_CacheParam.Release(value);
			}
		}
	}
}
