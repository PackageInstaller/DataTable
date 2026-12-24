namespace System
{
	public class UnityDebugerConsole : IDebugerConsole
	{
		private object[] m_tmpArgs = new string[1] { "" };

		private MethodInfo m_miLog;

		private MethodInfo m_miLogWarning;

		private MethodInfo m_miLogError;

		public UnityDebugerConsole()
		{
			Type type = Type.GetType("UnityEngine.Debug, UnityEngine");
			m_miLog = type.GetMethod("Log", new Type[1] { typeof(object) });
			m_miLogWarning = type.GetMethod("LogWarning", new Type[1] { typeof(object) });
			m_miLogError = type.GetMethod("LogError", new Type[1] { typeof(object) });
		}

		public void Log(string msg, object context = null)
		{
			m_tmpArgs[0] = msg;
			m_miLog.Invoke(null, m_tmpArgs);
		}

		public void LogWarning(string msg, object context = null)
		{
			m_tmpArgs[0] = msg;
			m_miLogWarning.Invoke(null, m_tmpArgs);
		}

		public void LogError(string msg, object context = null)
		{
			m_tmpArgs[0] = msg;
			m_miLogError.Invoke(null, m_tmpArgs);
		}
	}
}
