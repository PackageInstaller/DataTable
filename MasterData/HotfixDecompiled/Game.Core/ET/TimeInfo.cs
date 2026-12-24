namespace ET
{
	public class TimeInfo : Singleton<TimeInfo>, ISingletonFixedUpdate
	{
		private int timeZone;

		public readonly DateTime dt1970;

		private DateTime dt;

		public long FrameTime;

		public int TimeZone
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(263))
				{
					return WrappersManagerImpl.GetPatch(263).__Gen_Wrap_71(this);
				}
				return timeZone;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(264))
				{
					WrappersManagerImpl.GetPatch(264).__Gen_Wrap_109(this, value);
					return;
				}
				timeZone = value;
				DateTime dateTime = dt1970;
				dt = dateTime.AddHours(TimeZone);
			}
		}

		public long ServerMinusClientTime { private get; set; }

		public Func<int> FrameCountProvider { private get; set; }

		public int? RenderFrame
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(265))
				{
					return WrappersManagerImpl.GetPatch(265).__Gen_Wrap_110(this);
				}
				return FrameCountProvider?.Invoke();
			}
		}

		public TimeInfo()
		{
			dt1970 = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
			dt = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
			FrameTime = ClientNow();
		}

		public void Update()
		{
			if (WrappersManagerImpl.IsPatched(267))
			{
				WrappersManagerImpl.GetPatch(267).__Gen_Wrap_4(this);
			}
			else
			{
				FrameTime = ClientNow();
			}
		}

		public DateTime ToDateTime(long timeStamp)
		{
			if (WrappersManagerImpl.IsPatched(268))
			{
				return WrappersManagerImpl.GetPatch(268).__Gen_Wrap_111(this, timeStamp);
			}
			return dt.AddTicks(timeStamp * 10000);
		}

		public long ClientNow()
		{
			if (WrappersManagerImpl.IsPatched(256))
			{
				return WrappersManagerImpl.GetPatch(256).__Gen_Wrap_72(this);
			}
			long ticks = DateTime.UtcNow.Ticks;
			DateTime dateTime = dt1970;
			return (ticks - dateTime.Ticks) / 10000;
		}

		public long ServerNow()
		{
			if (WrappersManagerImpl.IsPatched(259))
			{
				return WrappersManagerImpl.GetPatch(259).__Gen_Wrap_72(this);
			}
			return ClientNow() + Singleton<TimeInfo>.Instance.ServerMinusClientTime;
		}

		public long ClientFrameTime()
		{
			if (WrappersManagerImpl.IsPatched(143))
			{
				return WrappersManagerImpl.GetPatch(143).__Gen_Wrap_72(this);
			}
			return FrameTime;
		}

		public long ServerFrameTime()
		{
			if (WrappersManagerImpl.IsPatched(262))
			{
				return WrappersManagerImpl.GetPatch(262).__Gen_Wrap_72(this);
			}
			return FrameTime + Singleton<TimeInfo>.Instance.ServerMinusClientTime;
		}

		public long Transition(DateTime d)
		{
			if (WrappersManagerImpl.IsPatched(269))
			{
				return WrappersManagerImpl.GetPatch(269).__Gen_Wrap_112(this, d);
			}
			return (d.Ticks - dt.Ticks) / 10000;
		}

		public void BeforeFixedUpdate()
		{
			if (WrappersManagerImpl.IsPatched(270))
			{
				WrappersManagerImpl.GetPatch(270).__Gen_Wrap_4(this);
			}
			else
			{
				Update();
			}
		}

		public void FixedUpdate()
		{
			if (WrappersManagerImpl.IsPatched(271))
			{
				WrappersManagerImpl.GetPatch(271).__Gen_Wrap_4(this);
			}
		}

		public void LateFixedUpdate()
		{
			if (WrappersManagerImpl.IsPatched(272))
			{
				WrappersManagerImpl.GetPatch(272).__Gen_Wrap_4(this);
			}
		}
	}
}
