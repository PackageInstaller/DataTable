namespace ET
{
	public class UnityLogger : ILog
	{
		public void Trace(string msg)
		{
			if (WrappersManagerImpl.IsPatched(464))
			{
				WrappersManagerImpl.GetPatch(464).__Gen_Wrap_23(this, msg);
			}
			else
			{
				UnityEngine.Debug.Log(msg);
			}
		}

		public void Debug(string msg)
		{
			if (WrappersManagerImpl.IsPatched(465))
			{
				WrappersManagerImpl.GetPatch(465).__Gen_Wrap_23(this, msg);
			}
			else
			{
				UnityEngine.Debug.Log(msg);
			}
		}

		public void Info(string msg)
		{
			if (WrappersManagerImpl.IsPatched(466))
			{
				WrappersManagerImpl.GetPatch(466).__Gen_Wrap_23(this, msg);
			}
			else
			{
				UnityEngine.Debug.Log(msg);
			}
		}

		public void Warning(string msg)
		{
			if (WrappersManagerImpl.IsPatched(467))
			{
				WrappersManagerImpl.GetPatch(467).__Gen_Wrap_23(this, msg);
			}
			else
			{
				UnityEngine.Debug.LogWarning(msg);
			}
		}

		[IDTag(0)]
		public void Error(string msg)
		{
			if (WrappersManagerImpl.IsPatched(468))
			{
				WrappersManagerImpl.GetPatch(468).__Gen_Wrap_23(this, msg);
			}
			else
			{
				UnityEngine.Debug.LogError(msg);
			}
		}

		[IDTag(1)]
		public void Error(Exception e)
		{
			if (WrappersManagerImpl.IsPatched(469))
			{
				WrappersManagerImpl.GetPatch(469).__Gen_Wrap_23(this, e);
			}
			else
			{
				UnityEngine.Debug.LogException(e);
			}
		}
	}
}
