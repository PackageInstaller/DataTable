namespace Game.Base.UniScript.FlowCanvas
{
	public class ValueOutput<T> : ValueOutput
	{
		public ValueHandler<T> getter
		{
			get;
			[CompilerGenerated]
			private set
			{
				if (TraceRt.On)
				{
					TraceRt.WO((value), (155900280));
				}
				field = value;
			}
		}

		public override Type type => typeof(T);

		public ValueOutput(FlowNode parent, string name, string ID, ValueHandler<T> getter)
			: base(parent, name, ID)
		{
			this.getter = getter;
		}

		public ValueOutput(FlowNode parent, string name, string ID, ValueHandlerObject getter)
			: base(parent, name, ID)
		{
			this.getter = () =>
			{
				if (TraceRt.On)
				{
					TraceRt.E0((147479550));
				}
				return (T)getter();
			};
		}

		public override object GetObjectValue()
		{
			if (TraceRt.On)
			{
				TraceRt.E0((71846421));
			}
			return getter();
		}

		public static explicit operator T(ValueOutput<T> port)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((233178336));
			}
			return port.getter();
		}
	}
}
