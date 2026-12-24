namespace MagicaCloth2
{
	public class TimeSpan
	{
		private string name = string.Empty;

		private DateTime stime;

		private DateTime etime;

		private bool isFinish;

		public TimeSpan()
		{
		}

		public TimeSpan(string name)
		{
			this.name = name;
			stime = DateTime.Now;
			isFinish = false;
		}

		public void Start()
		{
			if (WrappersManagerImpl.IsPatched(45))
			{
				WrappersManagerImpl.GetPatch(45).__Gen_Wrap_1(this);
				return;
			}
			stime = DateTime.Now;
			isFinish = false;
		}

		public void Finish()
		{
			if (WrappersManagerImpl.IsPatched(46))
			{
				WrappersManagerImpl.GetPatch(46).__Gen_Wrap_1(this);
			}
			else if (!isFinish)
			{
				etime = DateTime.Now;
				isFinish = true;
			}
		}

		public double TotalSeconds()
		{
			if (WrappersManagerImpl.IsPatched(47))
			{
				return WrappersManagerImpl.GetPatch(47).__Gen_Wrap_26(this);
			}
			Finish();
			return (etime - stime).TotalSeconds;
		}

		public double TotalMilliSeconds()
		{
			if (WrappersManagerImpl.IsPatched(48))
			{
				return WrappersManagerImpl.GetPatch(48).__Gen_Wrap_26(this);
			}
			Finish();
			return (etime - stime).TotalMilliseconds;
		}

		public override string ToString()
		{
			if (WrappersManagerImpl.IsPatched(49))
			{
				return WrappersManagerImpl.GetPatch(49).__Gen_Wrap_17(this);
			}
			return $"TimeSpan [{name}] : {TotalMilliSeconds()}(ms)";
		}

		public void DebugLog()
		{
			if (WrappersManagerImpl.IsPatched(50))
			{
				WrappersManagerImpl.GetPatch(50).__Gen_Wrap_1(this);
			}
		}

		public void Log()
		{
			if (WrappersManagerImpl.IsPatched(51))
			{
				WrappersManagerImpl.GetPatch(51).__Gen_Wrap_1(this);
				return;
			}
			object mes = this;
			Develop.Log(in mes);
		}

		public string <>iFixBaseProxy_ToString()
		{
			return base.ToString();
		}
	}
}
