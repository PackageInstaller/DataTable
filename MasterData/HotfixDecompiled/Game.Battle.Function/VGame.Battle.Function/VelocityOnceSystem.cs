namespace VGame.Battle.Function
{
	[FriendOf(typeof(VelocityOnceComponent))]
	public static class VelocityOnceSystem
	{
		public static VelocityOnceComponent PushVelocity(this VelocityOnceComponent self, FP velocityMagnitude)
		{
			((FixedLengthQueue<VelocityOnce>)(self.VelocityOnceQueue)).Enqueue((new VelocityOnce
			{
				VelocityMagnitude = velocityMagnitude,
				Timestamp = ET.Game.FixedTime
			}));
			return self;
		}

		public static FP VelocityTrend(this VelocityOnceComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0040;
			IL_0040:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return ((VelocityOnceComponent)(self)).CalcAvgVelocity();
			}
			TraceRt.E0((303328278));
			goto IL_0040;
		}

		public static FP CalcAvgVelocity(this VelocityOnceComponent self)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0021;
			IL_0021:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				FP fP = FP.Zero;
				Queue<VelocityOnce>.Enumerator enumerator = self.VelocityOnceQueue.GetEnumerator();
				try
				{
					while (true)
					{
						IL_006d:
						num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								goto end_IL_005d;
							}
							fP = (fP) + (enumerator.Current.VelocityMagnitude);
							goto IL_006d;
							continue;
							end_IL_005d:
							break;
						}
						break;
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
				return 0 switch
				{
					_ => (fP) / ((self.VelocityOnceQueue.Count)), 
				};
			}
			}
			TraceRt.E0((156535072));
			goto IL_0021;
		}
	}
}
