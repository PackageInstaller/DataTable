namespace ET
{
	[Serializable]
	public class ArgumentNullException : ArgumentException
	{
		public ArgumentNullException(string paramName)
			: base("ArgumentNull_Generic", paramName)
		{
		}

		[IDTag(0)]
		public static void ThrowIfNull(object argument, string paramName = null)
		{
			if (WrappersManagerImpl.IsPatched(123))
			{
				WrappersManagerImpl.GetPatch(123).__Gen_Wrap_23(argument, paramName);
			}
			else if (argument == null)
			{
				Throw(paramName);
			}
		}

		[IDTag(1)]
		internal static void ThrowIfNull(IntPtr argument, string paramName = null)
		{
			if (WrappersManagerImpl.IsPatched(125))
			{
				WrappersManagerImpl.GetPatch(125).__Gen_Wrap_64(argument, paramName);
			}
			else if (argument == IntPtr.Zero)
			{
				Throw(paramName);
			}
		}

		internal static void Throw(string paramName)
		{
			if (WrappersManagerImpl.IsPatched(124))
			{
				WrappersManagerImpl.GetPatch(124).__Gen_Wrap_4(paramName);
				return;
			}
			throw new ArgumentNullException(paramName);
		}
	}
}
