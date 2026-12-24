namespace VGame.UniScript.Impl
{
	[Name("事件", 0)]
	[Attachable(new System.Type[] { typeof(ActorActionTrack) })]
	public abstract class DurationActionClip : ActionClip
	{
		[fsSerializeAs("_length")]
		[MemoryPackOrder(-38)]
		[MemoryPackInclude]
		protected FP _length;

		public override FP length
		{
			get
			{
				return _length;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 1;
					goto IL_0008;
				}
				goto IL_0076;
				IL_0076:
				num = 0;
				goto IL_0008;
				IL_0008:
				DurationActionClip durationActionClip = default;
				FP fP = default;
				while (true)
				{
					DurationActionClip durationActionClip2;
					FP fP2;
					switch (num)
					{
					case 3:
						durationActionClip2 = durationActionClip;
						fP2 = __TraceHelpers.W_FP((fP), (140495468));
						goto IL_0088;
					case 0:
						durationActionClip2 = this;
						fP2 = value;
						if (TraceRt.On)
						{
							fP = fP2;
							durationActionClip = durationActionClip2;
							num = 3;
							continue;
						}
						goto IL_0088;
					case 2:
						{
							durationActionClip._length = fP;
							return;
						}
						IL_0088:
						fP = fP2;
						durationActionClip = durationActionClip2;
						num = 2;
						continue;
					}
					break;
				}
				int num2 = 435346668;
				long serializedValue = value._serializedValue;
				TraceRt.E1((num2), ((int)(serializedValue ^ (serializedValue >> 32))));
				goto IL_0076;
			}
		}
	}
}
