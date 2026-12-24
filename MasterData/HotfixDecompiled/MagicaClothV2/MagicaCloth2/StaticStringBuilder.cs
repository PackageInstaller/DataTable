namespace MagicaCloth2
{
	public class StaticStringBuilder
	{
		private static StringBuilder stringBuilder = new StringBuilder(1024);

		public static StringBuilder Instance
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(26))
				{
					return WrappersManagerImpl.GetPatch(26).__Gen_Wrap_14();
				}
				return stringBuilder;
			}
		}

		public static void Clear()
		{
			if (WrappersManagerImpl.IsPatched(27))
			{
				WrappersManagerImpl.GetPatch(27).__Gen_Wrap_15();
			}
			else
			{
				stringBuilder.Length = 0;
			}
		}

		public static StringBuilder Append(params object[] args)
		{
			if (WrappersManagerImpl.IsPatched(28))
			{
				return WrappersManagerImpl.GetPatch(28).__Gen_Wrap_16(args);
			}
			for (int i = 0; i < args.Length; i++)
			{
				stringBuilder.Append(args[i]);
			}
			return stringBuilder;
		}

		[IDTag(0)]
		public static StringBuilder AppendLine(params object[] args)
		{
			if (WrappersManagerImpl.IsPatched(29))
			{
				return WrappersManagerImpl.GetPatch(29).__Gen_Wrap_16(args);
			}
			for (int i = 0; i < args.Length; i++)
			{
				stringBuilder.Append(args[i]);
			}
			stringBuilder.Append("\n");
			return stringBuilder;
		}

		[IDTag(1)]
		public static StringBuilder AppendLine()
		{
			if (WrappersManagerImpl.IsPatched(30))
			{
				return WrappersManagerImpl.GetPatch(30).__Gen_Wrap_14();
			}
			stringBuilder.Append("\n");
			return stringBuilder;
		}

		public static string AppendToString(params object[] args)
		{
			if (WrappersManagerImpl.IsPatched(31))
			{
				return WrappersManagerImpl.GetPatch(31).__Gen_Wrap_17(args);
			}
			stringBuilder.Length = 0;
			for (int i = 0; i < args.Length; i++)
			{
				stringBuilder.Append(args[i]);
			}
			return stringBuilder.ToString();
		}

		public new static string ToString()
		{
			if (WrappersManagerImpl.IsPatched(32))
			{
				return WrappersManagerImpl.GetPatch(32).__Gen_Wrap_18();
			}
			return stringBuilder.ToString();
		}
	}
}
