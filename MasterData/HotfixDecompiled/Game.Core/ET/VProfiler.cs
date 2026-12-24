namespace ET
{
	public class VProfiler
	{
		[StructLayout(LayoutKind.Sequential, Size = 1)]
		public readonly struct DeepSampleScope : IDisposable
		{
			public void Dispose()
			{
				if (WrappersManagerImpl.IsPatched(479))
				{
					WrappersManagerImpl.GetPatch(479).__Gen_Wrap_188(ref this);
				}
			}
		}

		public static Action<string> HookBeginSample = null;

		public static Action HookEndSample = null;

		public static Func<bool> DeepProfileModeProvider = () => false;

		[Conditional("ENABLE_SAMPLE")]
		public static void BeginSample(string name)
		{
			if (WrappersManagerImpl.IsPatched(472))
			{
				WrappersManagerImpl.GetPatch(472).__Gen_Wrap_4(name);
			}
			else if (HookBeginSample != null)
			{
				HookBeginSample(name);
			}
		}

		[Conditional("ENABLE_SAMPLE")]
		public static void EndSample()
		{
			if (WrappersManagerImpl.IsPatched(473))
			{
				WrappersManagerImpl.GetPatch(473).__Gen_Wrap_28();
			}
			else if (HookEndSample != null)
			{
				HookEndSample();
			}
		}

		[Conditional("ENABLE_SAMPLE")]
		public static void BeginThreadProfiling(string threadname, string name)
		{
			if (WrappersManagerImpl.IsPatched(474))
			{
				WrappersManagerImpl.GetPatch(474).__Gen_Wrap_23(threadname, name);
			}
		}

		[Conditional("ENABLE_SAMPLE")]
		public static void EndThreadProfiling()
		{
			if (WrappersManagerImpl.IsPatched(475))
			{
				WrappersManagerImpl.GetPatch(475).__Gen_Wrap_28();
			}
			else
			{
				Profiler.EndThreadProfiling();
			}
		}

		[Conditional("ENABLE_SAMPLE")]
		public static void BeginDeepSample(string name)
		{
			if (WrappersManagerImpl.IsPatched(476))
			{
				WrappersManagerImpl.GetPatch(476).__Gen_Wrap_4(name);
			}
			else if (DeepProfileModeProvider() && HookBeginSample != null)
			{
				HookBeginSample(name);
			}
		}

		[Conditional("ENABLE_SAMPLE")]
		public static void EndDeepSample()
		{
			if (WrappersManagerImpl.IsPatched(477))
			{
				WrappersManagerImpl.GetPatch(477).__Gen_Wrap_28();
			}
			else if (DeepProfileModeProvider() && HookEndSample != null)
			{
				HookEndSample();
			}
		}

		public static DeepSampleScope DeepSample(string name)
		{
			if (WrappersManagerImpl.IsPatched(478))
			{
				return WrappersManagerImpl.GetPatch(478).__Gen_Wrap_187(name);
			}
			return default;
		}
	}
}
