namespace YIUIFramework
{
	public static class NameUtility
	{
		public const string FirstName = "u_";

		public const string ComponentName = "Com";

		public const string DataName = "Data";

		public const string EventName = "Event";

		public const string UIName = "UI";

		public const string NameRegex = "[^a-z0-9A-Z_]";

		public const bool Big = true;

		public static bool CheckFirstName(this string name, string otherName)
		{
			if (WrappersManagerImpl.IsPatched(2467))
			{
				return WrappersManagerImpl.GetPatch(2467).__Gen_Wrap_226(name, otherName);
			}
			if (!string.IsNullOrEmpty(name))
			{
				return name.StartsWith("u_" + otherName);
			}
			return false;
		}

		public static bool CheckComponentName(this string name)
		{
			if (WrappersManagerImpl.IsPatched(2468))
			{
				return WrappersManagerImpl.GetPatch(2468).__Gen_Wrap_21(name);
			}
			if (!string.IsNullOrEmpty(name))
			{
				return name.StartsWith("u_Com");
			}
			return false;
		}

		public static bool CheckDataName(this string name)
		{
			if (WrappersManagerImpl.IsPatched(2469))
			{
				return WrappersManagerImpl.GetPatch(2469).__Gen_Wrap_21(name);
			}
			if (!string.IsNullOrEmpty(name))
			{
				return name.StartsWith("u_Data");
			}
			return false;
		}

		public static bool CheckEventName(this string name)
		{
			if (WrappersManagerImpl.IsPatched(2470))
			{
				return WrappersManagerImpl.GetPatch(2470).__Gen_Wrap_21(name);
			}
			if (!string.IsNullOrEmpty(name))
			{
				return name.StartsWith("u_Event");
			}
			return false;
		}

		public static bool CheckUIName(this string name)
		{
			if (WrappersManagerImpl.IsPatched(2471))
			{
				return WrappersManagerImpl.GetPatch(2471).__Gen_Wrap_21(name);
			}
			if (!string.IsNullOrEmpty(name))
			{
				return name.StartsWith("u_UI");
			}
			return false;
		}

		public static string ChangeToBigName(this string name, string otherName)
		{
			if (WrappersManagerImpl.IsPatched(2472))
			{
				return WrappersManagerImpl.GetPatch(2472).__Gen_Wrap_273(name, otherName);
			}
			if (string.IsNullOrEmpty(name))
			{
				Logger.LogError("名字是空的 无法判断 请检查");
				return name;
			}
			if (!name.CheckFirstName(otherName))
			{
				Logger.LogError("当前命名 不符合 u_" + otherName + " 规范 无法检查是否大写");
				return name;
			}
			int index = "u_".Length + otherName.Length;
			return ToUpperByIndex(name, (uint)index);
		}

		public static string ToFirstUpper(string name)
		{
			if (WrappersManagerImpl.IsPatched(2475))
			{
				return WrappersManagerImpl.GetPatch(2475).__Gen_Wrap_229(name);
			}
			return ToUpperByIndex(name, 0u);
		}

		public static string GetQualifiedName(string name)
		{
			if (WrappersManagerImpl.IsPatched(2474))
			{
				return WrappersManagerImpl.GetPatch(2474).__Gen_Wrap_229(name);
			}
			if (name.IndexOf("(Clone)") > -1)
			{
				name = name.Replace("(Clone)", string.Empty);
			}
			name = Regex.Replace(name, "[^a-z0-9A-Z_]", "");
			return name;
		}

		public static string ToUpperByIndex(string name, uint index)
		{
			if (WrappersManagerImpl.IsPatched(2473))
			{
				return WrappersManagerImpl.GetPatch(2473).__Gen_Wrap_471(name, index);
			}
			if (string.IsNullOrEmpty(name))
			{
				Logger.LogError("名字是空的 无法判断 请检查");
				return name;
			}
			name = GetQualifiedName(name);
			char[] array = name.ToCharArray();
			if (array.Length <= index)
			{
				Logger.LogError($"替换后名称长度不符 {name} 长度:{array.Length} < {index}");
				return name;
			}
			char c = array[index];
			if (c >= 'A' && c <= 'Z')
			{
				return name;
			}
			if (c >= 'a' && c <= 'z')
			{
				char[] array2 = c.ToString().ToUpper().ToCharArray();
				array[index] = array2[0];
			}
			else
			{
				array[index] = 'A';
			}
			return new string(array);
		}
	}
}
