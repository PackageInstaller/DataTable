namespace Game.Base.UniScript.FlowCanvas
{
	public abstract class ValueInput : Port
	{
		public object value => ((ValueInput)(this)).GetObjectValue();

		public bool skipSelfInstanceAssignment
		{
			get;
			[CompilerGenerated]
			private set
			{
				int num = 0;
				ValueInput valueInput = default;
				int num2 = default;
				while (true)
				{
					ValueInput valueInput2;
					int num3;
					switch (num)
					{
					case 2:
						valueInput2 = valueInput;
						num3 = TraceRt.WI((num2), (84911555));
						goto IL_0050;
					default:
						valueInput2 = this;
						num3 = (value ? 1 : 0);
						if (TraceRt.On)
						{
							num2 = num3;
							valueInput = valueInput2;
							num = 2;
							break;
						}
						goto IL_0050;
					case 1:
						{
							valueInput.<skipSelfInstanceAssignment>k__BackingField = (byte)num2 != 0;
							return;
						}
						IL_0050:
						num2 = num3;
						valueInput = valueInput2;
						num = 1;
						break;
					}
				}
			}
		}

		public abstract object defaultValue { get; set; }

		public abstract object serializedValue { get; set; }

		public abstract bool isDefaultValue { get; }

		public abstract override Type type { get; }

		public FieldInfo field
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				ValueInput valueInput = default;
				FieldInfo fieldInfo = default;
				while (true)
				{
					ValueInput valueInput2;
					FieldInfo fieldInfo2;
					switch (num)
					{
					case 0:
						valueInput2 = valueInput;
						fieldInfo2 = fieldInfo;
						TraceRt.WO((fieldInfo2), (13769287));
						goto IL_004b;
					default:
						valueInput2 = this;
						fieldInfo2 = value;
						if (TraceRt.On)
						{
							fieldInfo = fieldInfo2;
							valueInput = valueInput2;
							num = 0;
							break;
						}
						goto IL_004b;
					case 1:
						{
							valueInput.<field>k__BackingField = fieldInfo;
							return;
						}
						IL_004b:
						fieldInfo = fieldInfo2;
						valueInput = valueInput2;
						num = 1;
						break;
					}
				}
			}
		}

		public ValueInput(FlowNode parent, string name, string ID)
			: base(parent, name, ID)
		{
		}

		public static ValueInput<T> CreateInstance<T>(FlowNode parent, string name, string ID)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((419921144));
			}
			return new ValueInput<T>(parent, name, ID);
		}

		public static ValueInput CreateInstance(Type t, FlowNode parent, string name, string ID)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
			{
				Type typeFromHandle = typeof(ValueInput<>);
				Type[] array = new Type[ExprUtility.Xor((-2097817526), (-2097817525))];
				array[0] = t;
				Type type = ((Type)(typeFromHandle)).RTMakeGenericType((array));
				object[] array2 = new object[3];
				array2[0] = parent;
				array2[1] = name;
				array2[2] = ID;
				return (ValueInput)Activator.CreateInstance(type, array2);
			}
			}
			TraceRt.E0((139539566));
			goto IL_0029;
		}

		public ValueInput SetDefaultAndSerializedValue(object v)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0038;
			IL_0038:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				((ValueInput)(this)).defaultValue = (v);
				((ValueInput)(this)).serializedValue = (v);
				return this;
			}
			TraceRt.E0((445177875));
			goto IL_0038;
		}

		public ValueInput SkipSelfInstanceAssignment(bool skip)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((ValueInput)(this)).skipSelfInstanceAssignment = ((skip ? ((byte)1) : ((byte)0))) != 0;
				return this;
			}
			TraceRt.E1((446485278), (skip ? 1 : 0));
			goto IL_0020;
		}

		public abstract void BindTo(ValueOutput target);

		public abstract void UnBind();

		public abstract object GetObjectValue();
	}
}
