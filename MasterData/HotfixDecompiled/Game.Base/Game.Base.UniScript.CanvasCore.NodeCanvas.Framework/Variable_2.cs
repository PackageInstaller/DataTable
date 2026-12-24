namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework
{
	[MemoryPackable(GenerateType.NoGenerate)]
	public abstract class Variable<T> : Variable, IGenericScript
	{
		[fsSerializeAs("_propertyPath")]
		[MemoryPackOrder(-9)]
		[MemoryPackInclude]
		internal string _propertyPath;

		public override Type varType => typeof(T);

		public override string propertyPath
		{
			get
			{
				return _propertyPath;
			}
			set
			{
				if (TraceRt.On)
				{
					TraceRt.E0((346821812));
				}
				if (TraceRt.On)
				{
					TraceRt.WO((value), (105165095));
				}
				_propertyPath = value;
			}
		}

		public new abstract T value { get; set; }

		public override object GetValueBoxed()
		{
			if (TraceRt.On)
			{
				TraceRt.E0((ExprUtility.Xor((-96401004), (-215460721))));
			}
			return value;
		}

		public override void SetValueBoxed(object newValue)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((245591894));
			}
			value = (T)newValue;
		}

		public T GetValue()
		{
			if (TraceRt.On)
			{
				TraceRt.E0((77195281));
			}
			return value;
		}

		public void SetValue(T newValue)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((535367750));
			}
			value = newValue;
		}

		public override void BindProperty(MemberInfo prop)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((0x53E32270 ^ 1187755495));
			}
			if (prop is PropertyInfo || prop is FieldInfo)
			{
				string text = ZString.Format((string)("{0}.{1}"), (string)(((MemberInfo)(prop)).RTReflectedOrDeclaredType().FullName), (string)(prop.Name));
				if (TraceRt.On)
				{
					TraceRt.WO((text), (386937999));
				}
				_propertyPath = text;
			}
		}

		public override Variable CopyTo(IBlackboard targetBB)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((436608558));
			}
			return targetBB.AddVariable(((Variable)(this)).name, value);
		}

		[MemoryPackConstructor]
		public Variable()
		{
		}

		public Variable(string name, string ID)
			: base(name, ID)
		{
		}
	}
}
