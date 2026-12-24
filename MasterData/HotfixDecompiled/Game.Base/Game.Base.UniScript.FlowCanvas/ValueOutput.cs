namespace Game.Base.UniScript.FlowCanvas
{
	public abstract class ValueOutput : Port
	{
		public ValueOutput(FlowNode parent, string name, string ID)
			: base(parent, name, ID)
		{
		}

		public static ValueOutput<T> CreateInstance<T>(FlowNode parent, string name, string ID, ValueHandler<T> getter)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((522844610));
			}
			return new ValueOutput<T>(parent, name, ID, getter);
		}

		public static ValueOutput CreateInstance(Type t, FlowNode parent, string name, string ID, ValueHandlerObject getter)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0032;
			IL_0032:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				Type typeFromHandle = typeof(ValueOutput<>);
				Type[] array = new Type[ExprUtility.Xor((-2097817526), (-2097817525))];
				array[0] = t;
				Type type = ((Type)(typeFromHandle)).RTMakeGenericType((array));
				object[] array2 = new object[ExprUtility.Add((2018297415), (-2018297411))];
				array2[0] = parent;
				array2[1] = name;
				array2[2] = ID;
				array2[3] = getter;
				return (ValueOutput)Activator.CreateInstance(type, array2);
			}
			}
			TraceRt.E0((297107820));
			goto IL_0032;
		}

		public abstract object GetObjectValue();
	}
}
