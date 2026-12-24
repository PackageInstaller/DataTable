namespace VGame.UniScript.Impl
{
	[Name("事件", 0)]
	[Attachable(new System.Type[] { typeof(ActorActionTrack) })]
	public abstract class EventClip : DurationActionClip
	{
		[fsSerializeAs("Once")]
		[MemoryPackOrder(-40)]
		public bool Once = (byte)(1) != 0;

		[NonSerialized]
		public bool Triggered;

		public Action<EventClip> OnTriggerEvent;

		[fsSerializeAs("fireEventName")]
		[MemoryPackOrder(-39)]
		public string fireEventName;

		[fsSerializeAs("name")]
		[MemoryPackOrder(-37)]
		[MemoryPackInclude]
		protected string Name;

		public override bool isValid => (byte)(1) != 0;

		public override string name
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return Name;
					case 1:
						return ((ActionClip)(this)).name;
					}
					num = ((!string.IsNullOrEmpty(Name)) ? 2 : 1);
				}
			}
		}

		public override string info
		{
			get
			{
				int num;
				if (TraceRt.On)
				{
					num = 3;
					goto IL_0008;
				}
				goto IL_0052;
				IL_0052:
				num = 0;
				goto IL_0008;
				IL_0008:
				while (true)
				{
					switch (num)
					{
					case 0:
						num = (string.IsNullOrEmpty(Name) ? 2 : 1);
						continue;
					case 1:
						return Name;
					case 2:
						return ((ActionClip)(this)).info;
					}
					break;
				}
				TraceRt.E0((384480614));
				goto IL_0052;
			}
		}
	}
}
