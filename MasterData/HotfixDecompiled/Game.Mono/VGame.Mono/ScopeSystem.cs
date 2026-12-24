namespace VGame.Mono
{
	public struct ScopeSystem : IDisposable
	{
		private const string s_LoadPrefix = "VGame.Load.{0}.{1}";

		private const string s_InstacnPrefix = "VGame.Instantiate.{0}.{1}";

		private ProfilerScope m_ProfilerScope;

		private TimerScope m_TimerScope;

		public static ScopeSystem BeginLoad<T>(string key)
		{
			if (string.IsNullOrEmpty(key))
			{
				return default;
			}
			string name = ZString.Format((string)("VGame.Load.{0}.{1}"), (string)(typeof(T).Name), (string)(key));
			return new ScopeSystem
			{
				m_ProfilerScope = new ProfilerScope(name),
				m_TimerScope = new TimerScope(key)
			};
		}

		public static ScopeSystem BeginInstantiate<T>(string key)
		{
			if (string.IsNullOrEmpty(key))
			{
				return default;
			}
			string name = ZString.Format((string)("VGame.Instantiate.{0}.{1}"), (string)(typeof(T).Name), (string)(key));
			return new ScopeSystem
			{
				m_ProfilerScope = new ProfilerScope(name),
				m_TimerScope = new TimerScope(key)
			};
		}

		public unsafe void Dispose()
		{
			((ProfilerScope*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_ProfilerScope)))->Dispose();
			((TimerScope*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref m_TimerScope)))->Dispose();
		}
	}
}
