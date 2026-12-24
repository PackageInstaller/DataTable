namespace RemoteFileExplorer
{
	public sealed class Coroutine : YieldInstruction
	{
		private string m_Key = "";

		private string m_TargetKey = "";

		private IEnumerator m_Routine;

		internal ICoroutineYield CurrentYield = new YieldDefault();

		public string Key => m_Key;

		public string TargetKey => m_TargetKey;

		internal IEnumerator Routine => m_Routine;

		internal bool Finished { get; set; }

		internal Coroutine(IEnumerator routine, string methodName, object target)
		{
			m_TargetKey = target.GetHashCode().ToString();
			m_Key = m_TargetKey + methodName;
			m_Routine = routine;
		}

		internal Coroutine(IEnumerator routine, object target)
		{
			if (target != null)
			{
				m_TargetKey = target.GetHashCode().ToString();
			}
			if (routine != null)
			{
				m_Key = m_TargetKey + routine.GetHashCode();
			}
			m_Routine = routine;
		}
	}
}
