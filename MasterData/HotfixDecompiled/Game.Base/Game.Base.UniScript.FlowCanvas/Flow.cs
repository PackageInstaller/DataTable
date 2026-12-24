namespace Game.Base.UniScript.FlowCanvas
{
	[SpoofAOT]
	public struct Flow
	{
		public struct ReturnData
		{
			public FlowReturn returnCall { get; private set; }

			public Type returnType { get; private set; }

			public unsafe ReturnData(FlowReturn call, Type type)
			{
				((Flow.ReturnData*)((nint)Unsafe.AsPointer(ref this)))->returnCall = (FlowReturn)(call);
				((Flow.ReturnData*)((nint)Unsafe.AsPointer(ref this)))->returnType = (Type)(type);
			}
		}

		private ETCancellationToken _cancellationToken;

		private Dictionary<string, object> parameters;

		private ReturnData returnData;

		private FlowBreak breakCall;

		public Node node { get; set; }

		public ETCancellationToken cancellationToken
		{
			get
			{
								goto __obf_state_70_default;
				__obf_state_70_default:
					if (_cancellationToken == null)
					{
						goto __obf_state_70_1;
					}
					goto IL_0039;
				__obf_state_70_1:
					_cancellationToken = new ETCancellationToken();
					goto IL_0039;
				__obf_state_70_0:
					{
						return _cancellationToken;
					}
				IL_0039:
					goto __obf_state_70_0;


			}
		}

		public int ticks { get; internal set; }

		public static Flow New => default;

		public void Call(FlowOutput port)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				((FlowOutput)(port)).Call((this));
				return;
			}
			TraceRt.E0((35859228));
			goto IL_0029;
		}

		public T ReadParameter<T>(string name)
		{
			object value = default(T);
			if (parameters != null)
			{
				parameters.TryGetValue(name, out value);
			}
			if (!(value is T))
			{
				return default;
			}
			return (T)value;
		}

		public void WriteParameter<T>(string name, T value)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((ExprUtility.Add((912161888), (-520263993))));
			}
			if (parameters == null)
			{
				parameters = new Dictionary<string, object>();
			}
			Dictionary<string, object> dictionary = parameters;
			object value2 = value;
			if (TraceRt.On)
			{
				TraceRt.WS((253312780));
			}
			dictionary[name] = value2;
		}

		public void SetReturnData(FlowReturn call, Type expectedType)
		{
			returnData = new ReturnData(call, expectedType);
		}

		public unsafe void Return(object value, FlowNode context)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0096;
			IL_0096:
			num = 5;
			goto IL_000b;
			IL_000b:
			object obj = default;
			Type type = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((((Flow.ReturnData*)((nint)Unsafe.AsPointer(ref returnData)))->returnCall == null) ? 6 : 2);
					continue;
				case 0:
					if (((Flow.ReturnData*)((nint)Unsafe.AsPointer(ref returnData)))->returnType == null && value != null)
					{
						num = 3;
						continue;
					}
					goto IL_008b;
				case 3:
					((Node)(context)).Warn((string)("Returning a value when no value is required."));
					goto IL_008b;
				case 2:
					if (((Flow.ReturnData*)((nint)Unsafe.AsPointer(ref returnData)))->returnType != null)
					{
						obj = value?.GetType();
						num = 8;
						continue;
					}
					goto IL_0100;
				case 8:
					type = (Type)obj;
					if (type != null)
					{
						num = 7;
						continue;
					}
					goto IL_0100;
				case 6:
					((Node)(context)).Fail((string)("Called Return without anything to return out from."));
					return;
				case 4:
					((Node)(context)).Fail((string)(ZString.Format((string)("Return Value is not of expected type '{0}'"), (string)(((Type)(((Flow.ReturnData*)((nint)Unsafe.AsPointer(ref returnData)))->returnType)).FriendlyName((((byte)(0))) != 0)))));
					return;
				case 7:
					if (!((Type)(type)).RTIsAssignableTo((Type)(((Flow.ReturnData*)((nint)Unsafe.AsPointer(ref returnData)))->returnType)))
					{
						num = 4;
						continue;
					}
					goto IL_0100;
				case 9:
					{
						((Flow.ReturnData*)((nint)Unsafe.AsPointer(ref returnData)))->returnCall(value);
						return;
					}
					IL_0100:
					num = 0;
					continue;
					IL_008b:
					num = 9;
					continue;
				}
				break;
			}
			TraceRt.E0((228644579));
			goto IL_0096;
		}

		public void BeginBreakBlock(FlowBreak callback)
		{
			breakCall = callback;
		}

		public void EndBreakBlock()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (breakCall == null)
					{
						return;
					}
					break;
				case 1:
					breakCall = null;
					return;
				}
				num = 1;
			}
		}

		public void Break(FlowNode context)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_0028;
			IL_0028:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					((Node)(context)).Warn((string)("Called Break without anything to break out from."));
					return;
				case 0:
					num = ((breakCall != null) ? 2 : 1);
					continue;
				case 2:
					breakCall();
					return;
				}
				break;
			}
			TraceRt.E0((ExprUtility.Multiply((-197824807), (-1434296682))));
			goto IL_0028;
		}
	}
}
