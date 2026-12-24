namespace YIUIFramework
{
	public class ParamVo
	{
		private static readonly SimplePool<ParamVo> g_cacheParam = new SimplePool<ParamVo>(5);

		public object Data;

		public ParamVo()
		{
		}

		public ParamVo(object data)
		{
			Data = data;
		}

		public T Get<T>(int index = 0, T defaultValue = default(T))
		{
			Get(out var outResult, index, defaultValue);
			return outResult;
		}

		public ParamGetResult Get<T>(out T outResult, int index = 0, T defaultValue = default(T))
		{
			if (Data == null)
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
			if (Data is IList)
			{
				IList list = (IList)Data;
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
				obj = Data;
			}
			if (obj is string && typeof(T).IsNumericType())
			{
				if (StrConv.ToNumber<T>((string)obj, out outResult))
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

		public void Reset()
		{
			if (WrappersManagerImpl.IsPatched(2478))
			{
				WrappersManagerImpl.GetPatch(2478).__Gen_Wrap_11(this);
			}
			else
			{
				Data = null;
			}
		}

		public static ParamVo Get(object data = null)
		{
			if (WrappersManagerImpl.IsPatched(1949))
			{
				return WrappersManagerImpl.GetPatch(1949).__Gen_Wrap_356(data);
			}
			ParamVo paramVo = g_cacheParam.Get();
			paramVo.Data = data;
			return paramVo;
		}

		public static void Put(ParamVo value)
		{
			if (WrappersManagerImpl.IsPatched(1950))
			{
				WrappersManagerImpl.GetPatch(1950).__Gen_Wrap_11(value);
			}
			else if (value != null)
			{
				value.Data = null;
				g_cacheParam.Put(value);
			}
		}
	}
}
