namespace MagicaCloth2
{
	public class UnityTimeSpan
	{
		private string name = string.Empty;

		private float stime;

		private float etime;

		private bool isFinish;

		public UnityTimeSpan(string name)
		{
			this.name = name;
			stime = Time.realtimeSinceStartup;
		}

		public void Finish()
		{
			if (WrappersManagerImpl.IsPatched(52))
			{
				WrappersManagerImpl.GetPatch(52).__Gen_Wrap_1(this);
			}
			else if (!isFinish)
			{
				etime = Time.realtimeSinceStartup;
				isFinish = true;
			}
		}

		public float TotalSeconds()
		{
			if (WrappersManagerImpl.IsPatched(53))
			{
				return WrappersManagerImpl.GetPatch(53).__Gen_Wrap_27(this);
			}
			Finish();
			return etime - stime;
		}

		public float TotalMilliSeconds()
		{
			if (WrappersManagerImpl.IsPatched(54))
			{
				return WrappersManagerImpl.GetPatch(54).__Gen_Wrap_27(this);
			}
			Finish();
			return (etime - stime) * 1000f;
		}

		public override string ToString()
		{
			if (WrappersManagerImpl.IsPatched(55))
			{
				return WrappersManagerImpl.GetPatch(55).__Gen_Wrap_17(this);
			}
			return $"UnityTimeSpan [{name}] : {TotalMilliSeconds()}(ms)";
		}

		public void DebugLog()
		{
			if (WrappersManagerImpl.IsPatched(56))
			{
				WrappersManagerImpl.GetPatch(56).__Gen_Wrap_1(this);
			}
			else
			{
				UnityEngine.Debug.Log(this);
			}
		}

		public string <>iFixBaseProxy_ToString()
		{
			return base.ToString();
		}
	}
}
