namespace VGame.Mono.Graphics
{
	public static class MetalFX
	{
		public enum ScalerType
		{
			Spatial,
			Temporal
		}

		public static bool IsSupported
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(155))
				{
					return WrappersManagerImpl.GetPatch(155).__Gen_Wrap_40();
				}
				return false;
			}
		}

		public static bool IsTemporalSupported
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(156))
				{
					return WrappersManagerImpl.GetPatch(156).__Gen_Wrap_40();
				}
				return false;
			}
		}

		public static string OSBuild
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(157))
				{
					return WrappersManagerImpl.GetPatch(157).__Gen_Wrap_51();
				}
				return string.Empty;
			}
		}

		public static bool Enabled
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(160))
				{
					return WrappersManagerImpl.GetPatch(160).__Gen_Wrap_40();
				}
				return false;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(161))
				{
					WrappersManagerImpl.GetPatch(161).__Gen_Wrap_52(value);
				}
			}
		}

		public static ScalerType Scaler
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(162))
				{
					return WrappersManagerImpl.GetPatch(162).__Gen_Wrap_53();
				}
				return ScalerType.Spatial;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(163))
				{
					WrappersManagerImpl.GetPatch(163).__Gen_Wrap_54(value);
				}
			}
		}

		public static bool LogEnabled
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(165))
				{
					return WrappersManagerImpl.GetPatch(165).__Gen_Wrap_40();
				}
				return false;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(166))
				{
					WrappersManagerImpl.GetPatch(166).__Gen_Wrap_52(value);
				}
				else
				{
					SetLogEnabled(value);
				}
			}
		}

		public static event Action TemporalUnavailable
		{
			add
			{
				if (WrappersManagerImpl.IsPatched(158))
				{
					WrappersManagerImpl.GetPatch(158).__Gen_Wrap_1(value);
				}
			}
			remove
			{
				if (WrappersManagerImpl.IsPatched(159))
				{
					WrappersManagerImpl.GetPatch(159).__Gen_Wrap_1(value);
				}
			}
		}

		public static void SetCameraProvider(Func<Camera> provider)
		{
			if (WrappersManagerImpl.IsPatched(154))
			{
				WrappersManagerImpl.GetPatch(154).__Gen_Wrap_1(provider);
			}
		}

		public static void SetLogEnabled(bool enabled)
		{
			if (WrappersManagerImpl.IsPatched(164))
			{
				WrappersManagerImpl.GetPatch(164).__Gen_Wrap_52(enabled);
			}
		}
	}
}
