namespace Game.Base.UniScript.FlowCanvas
{
	public class ValueInput<T> : ValueInput
	{
		private T _value;

		private T _defaultValue;

		[NonSerialized]
		private bool _isDefault;

		public new T value
		{
			get
			{
				T result = _value;
				if (getter != null)
				{
					result = getter();
				}
				return result;
			}
		}

		public override object defaultValue
		{
			get
			{
				return _defaultValue;
			}
			set
			{
				if (TraceRt.On)
				{
					TraceRt.E0((ExprUtility.Multiply((331679205), (-814451830))));
				}
				T val = (T)value;
				if (TraceRt.On)
				{
					TraceRt.WS((66442541));
				}
				_defaultValue = val;
			}
		}

		public override object serializedValue
		{
			get
			{
				return _value;
			}
			set
			{
				if (TraceRt.On)
				{
					TraceRt.E0((111632919));
				}
				T val = (T)value;
				if (TraceRt.On)
				{
					TraceRt.WS((433854185));
				}
				_value = val;
				if (_value is Entity && ((Entity)(_value as Entity)).Id == 0L)
				{
					_value = default;
				}
			}
		}

		public override bool isDefaultValue => ObjectUtils.AnyEquals((((ValueInput)(this)).serializedValue), (((ValueInput)(this)).defaultValue));

		public override Type type => typeof(T);

		public event ValueHandler<T> getter;

		public ValueInput(FlowNode parent, string name, string ID)
			: base(parent, name, ID)
		{
		}

		public ValueInput<T> SetDefaultAndSerializedValue(T v)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((366287253));
			}
			if (TraceRt.On)
			{
				TraceRt.WS((ExprUtility.Xor((-1045961544), (-1018155225))));
			}
			_defaultValue = v;
			if (TraceRt.On)
			{
				TraceRt.WS((338886944));
			}
			_value = v;
			int num = 1;
			if (TraceRt.On)
			{
				num = TraceRt.WI((num), (0x3DD15540 ^ 816622151));
			}
			_isDefault = (byte)num != 0;
			return this;
		}

		public T GetValue()
		{
			if (TraceRt.On)
			{
				TraceRt.E0((ExprUtility.Add((1841349220), (-1400730329))));
			}
			return value;
		}

		public override object GetObjectValue()
		{
			if (TraceRt.On)
			{
				TraceRt.E0((387200600));
			}
			return value;
		}

		public override void BindTo(ValueOutput source)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((443378085));
			}
			if (source is ValueOutput<T>)
			{
				ValueHandler<T> valueHandler = (source as ValueOutput<T>).getter;
				if (TraceRt.On)
				{
					TraceRt.WO((valueHandler), (308602677));
				}
				getter = valueHandler;
			}
			else
			{
				ValueHandler<T> converterFuncFromTo = TypeConverter.GetConverterFuncFromTo<T>(((Port)(source)).type, typeof(T), source.GetObjectValue);
				if (TraceRt.On)
				{
					TraceRt.WO((converterFuncFromTo), (470798449));
				}
				getter = converterFuncFromTo;
			}
		}

		public override void UnBind()
		{
			if (TraceRt.On)
			{
				TraceRt.E0((131443993));
			}
			if (TraceRt.On)
			{
				TraceRt.WO((null), (485143863));
			}
			getter = null;
		}

		public static explicit operator T(ValueInput<T> port)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((55033060));
			}
			return port.value;
		}
	}
}
