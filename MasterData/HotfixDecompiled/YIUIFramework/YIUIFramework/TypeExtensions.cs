namespace YIUIFramework
{
	public static class TypeExtensions
	{
		public static bool IsStruct(this Type type)
		{
			if (WrappersManagerImpl.IsPatched(2402))
			{
				return WrappersManagerImpl.GetPatch(2402).__Gen_Wrap_21(type);
			}
			if (type.IsValueType && !type.IsPrimitive)
			{
				return !type.IsEnum;
			}
			return false;
		}

		public static FieldInfo[] GetFieldInfosIncludingBaseClasses(this Type type, BindingFlags bindingFlags)
		{
			if (WrappersManagerImpl.IsPatched(2403))
			{
				return WrappersManagerImpl.GetPatch(2403).__Gen_Wrap_446(type, bindingFlags);
			}
			FieldInfo[] fields = type.GetFields(bindingFlags);
			if (type.BaseType == typeof(object))
			{
				return fields;
			}
			List<FieldInfo> list = new List<FieldInfo>(fields);
			while (type.BaseType != typeof(object))
			{
				type = type.BaseType;
				fields = type.GetFields(bindingFlags);
				FieldInfo[] array = fields;
				foreach (FieldInfo fieldInfo in array)
				{
					bool flag = false;
					foreach (FieldInfo item in list)
					{
						if (item.Name == fieldInfo.Name && item.DeclaringType == fieldInfo.DeclaringType)
						{
							flag = true;
							break;
						}
					}
					if (!flag)
					{
						list.Add(fieldInfo);
					}
				}
			}
			return list.ToArray();
		}
	}
}
