namespace YIUIFramework
{
	public static class RwFlagExt
	{
		public static RwFlag Mark(this RwFlag owner, RwFlag flags)
		{
			if (WrappersManagerImpl.IsPatched(2504))
			{
				return WrappersManagerImpl.GetPatch(2504).__Gen_Wrap_488(owner, flags);
			}
			return owner | flags;
		}

		public static RwFlag Unmark(this RwFlag owner, RwFlag flags)
		{
			if (WrappersManagerImpl.IsPatched(2505))
			{
				return WrappersManagerImpl.GetPatch(2505).__Gen_Wrap_488(owner, flags);
			}
			return owner & ~flags;
		}

		public static void MarkSelf(this ref RwFlag owner, RwFlag flags)
		{
			if (WrappersManagerImpl.IsPatched(2506))
			{
				WrappersManagerImpl.GetPatch(2506).__Gen_Wrap_489(ref owner, flags);
			}
			else
			{
				owner |= flags;
			}
		}

		public static void UnmarkSelf(this ref RwFlag owner, RwFlag flags)
		{
			if (WrappersManagerImpl.IsPatched(2507))
			{
				WrappersManagerImpl.GetPatch(2507).__Gen_Wrap_489(ref owner, flags);
			}
			else
			{
				owner &= ~flags;
			}
		}

		public static bool Has(this RwFlag owner, RwFlag flags)
		{
			if (WrappersManagerImpl.IsPatched(2508))
			{
				return WrappersManagerImpl.GetPatch(2508).__Gen_Wrap_490(owner, flags);
			}
			return (owner & flags) == flags;
		}

		public static bool Overlaps(this RwFlag owner, RwFlag flags)
		{
			if (WrappersManagerImpl.IsPatched(2509))
			{
				return WrappersManagerImpl.GetPatch(2509).__Gen_Wrap_490(owner, flags);
			}
			return (owner & flags) != 0;
		}
	}
}
