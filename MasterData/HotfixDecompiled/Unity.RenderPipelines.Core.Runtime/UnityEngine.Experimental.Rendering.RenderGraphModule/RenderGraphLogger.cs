namespace UnityEngine.Experimental.Rendering.RenderGraphModule
{
	internal class RenderGraphLogger
	{
		private Dictionary<string, StringBuilder> m_LogMap = new Dictionary<string, StringBuilder>();

		private StringBuilder m_CurrentBuilder;

		private int m_CurrentIndentation;

		public void Initialize(string logName)
		{
			if (WrappersManagerImpl.IsPatched(311))
			{
				WrappersManagerImpl.GetPatch(311).__Gen_Wrap_7(this, logName);
				return;
			}
			if (!m_LogMap.TryGetValue(logName, out var value))
			{
				value = new StringBuilder();
				m_LogMap.Add(logName, value);
			}
			m_CurrentBuilder = value;
			m_CurrentBuilder.Clear();
			m_CurrentIndentation = 0;
		}

		public void IncrementIndentation(int value)
		{
			if (WrappersManagerImpl.IsPatched(389))
			{
				WrappersManagerImpl.GetPatch(389).__Gen_Wrap_53(this, value);
			}
			else
			{
				m_CurrentIndentation += Math.Abs(value);
			}
		}

		public void DecrementIndentation(int value)
		{
			if (WrappersManagerImpl.IsPatched(125))
			{
				WrappersManagerImpl.GetPatch(125).__Gen_Wrap_53(this, value);
			}
			else
			{
				m_CurrentIndentation = Math.Max(0, m_CurrentIndentation - Math.Abs(value));
			}
		}

		public void LogLine(string format, params object[] args)
		{
			if (WrappersManagerImpl.IsPatched(99))
			{
				WrappersManagerImpl.GetPatch(99).__Gen_Wrap_21(this, format, args);
				return;
			}
			for (int i = 0; i < m_CurrentIndentation; i++)
			{
				m_CurrentBuilder.Append('\t');
			}
			m_CurrentBuilder.AppendFormat(format, args);
			m_CurrentBuilder.AppendLine();
		}

		public string GetLog(string logName)
		{
			if (WrappersManagerImpl.IsPatched(390))
			{
				return WrappersManagerImpl.GetPatch(390).__Gen_Wrap_158(this, logName);
			}
			if (m_LogMap.TryGetValue(logName, out var value))
			{
				return value.ToString();
			}
			return "";
		}

		public string GetAllLogs()
		{
			if (WrappersManagerImpl.IsPatched(273))
			{
				return WrappersManagerImpl.GetPatch(273).__Gen_Wrap_70(this);
			}
			string text = "";
			foreach (KeyValuePair<string, StringBuilder> item in m_LogMap)
			{
				StringBuilder value = item.Value;
				value.AppendLine();
				text += value.ToString();
			}
			return text;
		}
	}
}
