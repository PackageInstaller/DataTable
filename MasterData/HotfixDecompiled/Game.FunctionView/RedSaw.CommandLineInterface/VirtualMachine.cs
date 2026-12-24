namespace RedSaw.CommandLineInterface
{
	public class VirtualMachine
	{
		public enum CallTarget
		{
			Unset,
			RequireCallable,
			RequireValue
		}

		public struct ExecuteStatus(System.Type requiredType, CallTarget target)
		{
			public System.Type requiredType = requiredType;

			public CallTarget target = target;
		}

		[CompilerGenerated]
		private sealed class <get_AllProperties>d__14 : IEnumerable<StackProperty>, IEnumerable, IEnumerator<StackProperty>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private StackProperty <>2__current;

			private int <>l__initialThreadId;

			public VirtualMachine <>4__this;

			private Dictionary<string, StackProperty>.ValueCollection.Enumerator <>7__wrap1;

			private Dictionary<string, StackPropertyCustom>.ValueCollection.Enumerator <>7__wrap2;

			StackProperty IEnumerator<StackProperty>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <get_AllProperties>d__14(int <>1__state)
			{
				this.<>1__state = <>1__state;
				<>l__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				switch (0)
				{
				}
				int num = <>1__state;
				switch (num - ExprUtility.Multiply((907275039), (-252658556)))
				{
				case 1:
				case 5:
					try
					{
						break;
					}
					finally
					{
						switch (0)
						{
						default:
							((VirtualMachine.<get_AllProperties>d__14)(this)).<>m__Finally1();
							break;
						}
					}
				case 0:
				case 6:
					try
					{
						break;
					}
					finally
					{
						switch (0)
						{
						default:
							((VirtualMachine.<get_AllProperties>d__14)(this)).<>m__Finally2();
							break;
						}
					}
				case 2:
				case 3:
				case 4:
					break;
				}
			}

			private bool MoveNext()
			{
				try
				{
					int num = 7;
					VirtualMachine virtualMachine = default;
					while (true)
					{
						switch (num)
						{
						case 2:
							<>1__state = -3;
							goto IL_011f;
						case 5:
						{
							StackPropertyCustom current2 = <>7__wrap2.Current;
							<>2__current = current2;
							<>1__state = 2;
							return (byte)(1) != 0;
						}
						case 10:
						{
							StackProperty current = <>7__wrap1.Current;
							<>2__current = current;
							<>1__state = ExprUtility.Xor((-2097817526), (-2097817525));
							return (byte)(1) != 0;
						}
						case 3:
							((VirtualMachine.<get_AllProperties>d__14)(this)).<>m__Finally1();
							<>7__wrap1 = default;
							<>7__wrap2 = virtualMachine.localVariables.Values.GetEnumerator();
							<>1__state = ExprUtility.Multiply((907275039), (-252658556));
							goto IL_0217;
						case 8:
							<>1__state = -4;
							goto IL_0217;
						case 4:
							<>1__state = -1;
							<>7__wrap1 = virtualMachine.properties.Values.GetEnumerator();
							<>1__state = -3;
							goto IL_011f;
						default:
						{
							int num2 = <>1__state;
							virtualMachine = <>4__this;
							num = num2 switch
							{
								0 => 4, 
								1 => 2, 
								2 => 8, 
								_ => 6, 
							};
							break;
						}
						case 0:
							num = (<>7__wrap1.MoveNext() ? 10 : 3);
							break;
						case 1:
							num = (<>7__wrap2.MoveNext() ? 5 : 9);
							break;
						case 6:
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						case 9:
							{
								((VirtualMachine.<get_AllProperties>d__14)(this)).<>m__Finally2();
								<>7__wrap2 = default;
								return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
							}
							IL_011f:
							num = 0;
							break;
							IL_0217:
							num = 1;
							break;
						}
					}
				}
				catch
				{
					//try-fault
					switch (0)
					{
					default:
						((IDisposable)(this)).Dispose();
						break;
					}
					throw;
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				<>1__state = -1;
				((IDisposable)<>7__wrap1/*cast due to constrained. prefix*/).Dispose();
			}

			private void <>m__Finally2()
			{
				<>1__state = -1;
				((IDisposable)<>7__wrap2/*cast due to constrained. prefix*/).Dispose();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<StackProperty> IEnumerable<StackProperty>.GetEnumerator()
			{
				int num = 0;
				<get_AllProperties>d__14 result;
				while (true)
				{
					switch (num)
					{
					default:
						if (<>1__state == ExprUtility.Multiply((-996003215), (1729716958)))
						{
							num = 3;
							continue;
						}
						goto IL_0026;
					case 3:
						if (<>l__initialThreadId == Environment.CurrentManagedThreadId)
						{
							num = 1;
							continue;
						}
						goto IL_0026;
					case 2:
						result = new <get_AllProperties>d__14(0)
						{
							<>4__this = <>4__this
						};
						break;
					case 1:
						{
							<>1__state = ExprUtility.Multiply((-1691519837), (0));
							result = this;
							break;
						}
						IL_0026:
						num = 2;
						continue;
					}
					break;
				}
				return result;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<StackProperty>)(this)).GetEnumerator();
			}
		}

		private readonly bool IgnoreInvalidSetBehaviour;

		private readonly bool TreatVoidAsNull;

		private readonly bool ReceiveValueFromNonStringType;

		private readonly Stack<StackObject> _stack = new Stack<StackObject>();

		private readonly ValueParserManager parsersDefault = new ValueParserManager(DefaultTypeParserDefination.DefaultTypeParser, DefaultTypeParserDefination.DefaultTypeAlias);

		private readonly ValueParserManager parsersCustom = new ValueParserManager();

		private readonly Dictionary<string, StackProperty> properties = new Dictionary<string, StackProperty>();

		private readonly Dictionary<string, StackPropertyCustom> localVariables = new Dictionary<string, StackPropertyCustom>();

		private readonly Dictionary<string, StackCallable> callables = new Dictionary<string, StackCallable>();

		public IEnumerable<StackCallable> AllCallables => callables.Values;

		public IEnumerable<StackProperty> AllProperties
		{
			[IteratorStateMachine(typeof(<get_AllProperties>d__14))]
			get
			{
				return new <get_AllProperties>d__14(-2)
				{
					<>4__this = this
				};
			}
		}

		public StackObject TopValue
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						return _stack.Pop();
					case 1:
						throw new CommandExecuteException("fatal stack error");
					}
					num = ((_stack.Count <= ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
				}
			}
		}

		public VirtualMachine(bool IgnoreInvalidSetBehaviour = true, bool ReceiveValueFromNonStringType = true, bool TreatVoidAsNull = true)
		{
			this.IgnoreInvalidSetBehaviour = IgnoreInvalidSetBehaviour;
			this.ReceiveValueFromNonStringType = ReceiveValueFromNonStringType;
			this.TreatVoidAsNull = TreatVoidAsNull;
		}

		public void RegisterValueParser(System.Type type, ValueParser parser, string typeAlias = null)
		{
			((ValueParserManager)(parsersCustom)).RegisterParser((System.Type)(type), (ValueParser)(parser), (string)(typeAlias));
		}

		public bool RegisterCallable(StackCallable callable, bool shouldOverwrite = true)
		{
			int num = 2;
			string key = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					callables[key] = callable;
					return (byte)(1) != 0;
				case 0:
					return (byte)(0) != 0;
				case 1:
					callables.Add(key, callable);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				key = ((StackCallable)(callable)).GetKey();
				if (callables.ContainsKey(key))
				{
					num = ((!shouldOverwrite) ? 0 : 3);
				}
				else
				{
					num = 1;
				}
			}
		}

		public bool RegisterProperty(StackProperty property, bool shouldOverwrite = true)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(0) != 0;
				case 0:
					properties[((StackProperty)(property)).Name] = property;
					return (byte)(1) != 0;
				case 1:
					properties.Add(((StackProperty)(property)).Name, property);
					return (byte)(1) != 0;
				}
				if (properties.ContainsKey(((StackProperty)(property)).Name))
				{
					num = ((!shouldOverwrite) ? 3 : 0);
				}
				else
				{
					num = 1;
				}
			}
		}

		public object GetLocalVariable(string name)
		{
			int num = 1;
			StackPropertyCustom value = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (localVariables.TryGetValue(name, out value))
					{
						break;
					}
					return null;
				case 0:
					return ((StackProperty)(value)).GetValue();
				}
				num = 0;
			}
		}

		public void SetLocalVariable(string name, object value)
		{
			int num = 0;
			StackPropertyCustom value3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					((StackProperty)(value3)).SetValue((value));
					return;
				default:
					num = (localVariables.TryGetValue(name, out value3) ? 2 : 1);
					break;
				case 1:
				{
					StackPropertyCustom value2 = new StackPropertyCustom(name, value);
					localVariables.Add(name, value2);
					return;
				}
				}
			}
		}

		public System.Type GetPropertyType(string propertyName)
		{
			int num = 3;
			StackProperty value2 = default;
			StackPropertyCustom value = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ((StackProperty)(value2)).ValueType;
				default:
					num = (localVariables.TryGetValue(propertyName, out value) ? 2 : 0);
					break;
				case 0:
					if (properties.TryGetValue(propertyName, out value2))
					{
						num = 1;
						break;
					}
					return null;
				case 2:
					return ((StackProperty)(value)).ValueType;
				}
			}
		}

		public System.Type GetCallableType(string key)
		{
			int num = 0;
			StackCallable value = default;
			object obj2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return null;
				default:
					if (callables.TryGetValue(key, out value))
					{
						num = 3;
						break;
					}
					return null;
				case 1:
					return obj2.GetType();
				case 3:
				{
					object obj = ((StackCallable)(value)).Instance;
					if (obj == null)
					{
						obj2 = obj;
						num = 2;
					}
					else
					{
						obj2 = obj;
						num = 1;
					}
					break;
				}
				}
			}
		}

		public StackCallable GetCallable(string key)
		{
			switch (0)
			{
			default:
			{
				if (callables.TryGetValue(key, out var value))
				{
					return value;
				}
				return null;
			}
			}
		}

		private unsafe void SetProperty(IValueSetter propertyHandle, object value, string DebugInfo)
		{
			int num = 2;
			StackPropertyCustom stackPropertyCustom = default;
			string text = default;
			System.Type type2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					num = ((!(((IValueSetter)(propertyHandle)).ValueType == typeof(string))) ? 7 : 13);
					break;
				case 6:
					((IValueSetter)(propertyHandle)).SetValue((value));
					return;
				case 11:
					((IValueSetter)(propertyHandle)).SetValue((value));
					return;
				case 1:
					((IValueSetter)(propertyHandle)).SetValue((value.ToString()));
					return;
				case 8:
					((StackProperty)(stackPropertyCustom)).SetValue((value));
					return;
				case 12:
					text = (string)value;
					num = (((VirtualMachine)(this)).TryParseInput((string)(text), (System.Type)(((IValueSetter)(propertyHandle)).ValueType), out *(object*)((UIntPtr)(&value))) ? 11 : 3);
					break;
				case 5:
				{
					string[] array2 = new string[5];
					array2[0] = "cannot assign \"null\" to \"";
					array2[1] = ((IValueSetter)(propertyHandle)).Name;
					array2[2] = "\" near \"";
					array2[3] = DebugInfo;
					array2[4] = "\"";
					throw new CommandExecuteException(string.Concat(array2));
				}
				case 3:
					throw new CommandExecuteException($"cannot parse \"{text}\" to type \"{((IValueSetter)(propertyHandle)).ValueType}\" near \"{DebugInfo}\"");
				case 15:
					type2 = value.GetType();
					num = (((IValueSetter)(propertyHandle)).ValueType.IsAssignableFrom(type2) ? 6 : 9);
					break;
				case 7:
					num = ((!(type2 == typeof(string))) ? 14 : 12);
					break;
				case 0:
					((IValueSetter)(propertyHandle)).SetValue((null));
					return;
				case 4:
				{
					object[] array3 = new object[ExprUtility.Add((2018297415), (-2018297411))];
					array3[0] = value;
					array3[ExprUtility.Xor((-2097817526), (-2097817525))] = value.GetType();
					array3[2] = ((IValueSetter)(propertyHandle)).Name;
					array3[3] = DebugInfo;
					throw new CommandExecuteException(string.Format("cannot assign \"{0}({1})\" to \"{2} (string)\" near \"{3}\"", array3));
				}
				case 10:
					num = ((!((System.Type)(((IValueSetter)(propertyHandle)).ValueType)).IsNullable()) ? 5 : 0);
					break;
				case 13:
					num = (ReceiveValueFromNonStringType ? 1 : 4);
					break;
				default:
					stackPropertyCustom = propertyHandle as StackPropertyCustom;
					if (stackPropertyCustom != null)
					{
						num = 8;
					}
					else
					{
						num = ((value != null) ? 15 : 10);
					}
					break;
				case 14:
				{
					object[] array = new object[5];
					array[0] = value;
					array[1] = value.GetType();
					array[2] = ((IValueSetter)(propertyHandle)).Name;
					array[3] = ((IValueSetter)(propertyHandle)).ValueType;
					array[4] = DebugInfo;
					throw new CommandExecuteException(string.Format("cannot assign \"{0} ({1})\" to {2} ({3}) near \"{4}\"", array));
				}
				}
			}
		}

		private unsafe bool TryParseInput(string input, System.Type type, out object data)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = (((ValueParserManager)(parsersCustom)).TryParseSafe((System.Type)(type), (string)(input), out data) ? 2 : 0);
					break;
				case 2:
					return (byte)(1) != 0;
				default:
					num = (type.IsEnum ? 1 : 4);
					break;
				case 1:
					return Enum.TryParse(type, input, (byte)(1) != 0, out data);
				case 0:
					return ((ValueParserManager)(parsersDefault)).TryParse((System.Type)(type), (string)(input), out data);
				}
			}
		}

		private unsafe System.Type TryGetTypeByAlias(string alias)
		{
			int num = 0;
			System.Type result = default;
			while (true)
			{
				switch (num)
				{
				default:
					if (((ValueParserManager)(parsersCustom)).QueryType((string)(alias), out *(System.Type*)((UIntPtr)(&result))))
					{
						return result;
					}
					break;
				case 1:
					if (!((ValueParserManager)(parsersDefault)).QueryType((string)(alias), out *(System.Type*)((UIntPtr)(&result))))
					{
						return null;
					}
					return result;
				}
				num = 1;
			}
		}

		private bool TryLoadVariable(string name)
		{
			int num = 4;
			StackPropertyCustom value2 = default;
			StackProperty value = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num = (localVariables.TryGetValue(name, out value2) ? 0 : 3);
					break;
				case 0:
					_stack.Push(value2);
					return (byte)(1) != 0;
				default:
					num = (properties.TryGetValue(name, out value) ? 2 : 1);
					break;
				case 2:
					_stack.Push(value);
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				}
			}
		}

		private object UnwrapStackObjectNoRequire(StackObject container)
		{
			int num = 3;
			StackCallable stackCallable = default;
			IValueGetter valueGetter = default;
			StackSourceInput stackSourceInput = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					stackCallable = container as StackCallable;
					num = ((stackCallable == null) ? 2 : 5);
					break;
				case 5:
					return ((StackCallable)(stackCallable)).Instance;
				default:
					valueGetter = container as IValueGetter;
					num = ((valueGetter == null) ? 4 : 0);
					break;
				case 1:
					return stackSourceInput.inputStr;
				case 0:
					return ((IValueGetter)(valueGetter)).GetValue();
				case 2:
					stackSourceInput = container as StackSourceInput;
					if (stackSourceInput != null)
					{
						num = 1;
						break;
					}
					return null;
				}
			}
		}

		public object ExecuteRoot(SyntaxTree node)
		{
			int num = 4;
			StackSourceInput stackSourceInput = default;
			StackObject stackObject = default;
			StackCallable stackCallable = default;
			IValueGetter valueGetter = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					stackSourceInput = stackObject as StackSourceInput;
					if (stackSourceInput != null)
					{
						num = 0;
						break;
					}
					return null;
				case 5:
					return ((StackCallable)(stackCallable)).Instance;
				case 3:
					stackObject = ((VirtualMachine)(this)).TopValue;
					_stack.Clear();
					valueGetter = stackObject as IValueGetter;
					num = ((valueGetter != null) ? 1 : 6);
					break;
				case 6:
					stackCallable = stackObject as StackCallable;
					num = ((stackCallable == null) ? 2 : 5);
					break;
				case 1:
					return ((IValueGetter)(valueGetter)).GetValue();
				case 0:
					return stackSourceInput.inputStr;
				default:
					((VirtualMachine)(this)).Execute((SyntaxTree)(node), (default));
					if (_stack.Count != 0)
					{
						num = 3;
						break;
					}
					return null;
				}
			}
		}

		private void Execute(SyntaxTree node, ExecuteStatus status = default(ExecuteStatus))
		{
			int num = 12;
			while (true)
			{
				switch (num)
				{
				case 9:
					((VirtualMachine)(this)).ExecuteSetElement((SyntaxTree)(node), (status));
					return;
				case 13:
					((VirtualMachine)(this)).ExecuteFactorInput((SyntaxTree)(node), (status));
					return;
				case 15:
					((VirtualMachine)(this)).ExecuteFactorInt((SyntaxTree)(node), (status));
					return;
				case 10:
					((VirtualMachine)(this)).ExecuteConvert((SyntaxTree)(node), (status));
					return;
				case 6:
					((VirtualMachine)(this)).ExecuteFactorTrue((SyntaxTree)(node), (status));
					return;
				case 4:
					((VirtualMachine)(this)).ExecuteDot((SyntaxTree)(node), (status));
					return;
				case 11:
					((VirtualMachine)(this)).ExecuteCall((SyntaxTree)(node), (status));
					return;
				case 8:
					((VirtualMachine)(this)).ExecuteLoadVariable((SyntaxTree)(node), (status));
					return;
				case 5:
					((VirtualMachine)(this)).ExecuteIndex((SyntaxTree)(node), (status));
					return;
				case 0:
					((VirtualMachine)(this)).ExecuteFactorFalse((SyntaxTree)(node), (status));
					return;
				case 3:
					((VirtualMachine)(this)).ExecuteFactorString((SyntaxTree)(node), (status));
					return;
				case 2:
					((VirtualMachine)(this)).ExecuteFactorNull((SyntaxTree)(node), (status));
					return;
				case 1:
					((VirtualMachine)(this)).ExecuteAssign((SyntaxTree)(node), (status));
					return;
				case 14:
					((VirtualMachine)(this)).ExecuteFactorFloat((SyntaxTree)(node), (status));
					return;
				case 7:
					((VirtualMachine)(this)).ExecuteSetField((SyntaxTree)(node), (status));
					return;
				}
				switch (node.opcode)
				{
				case SyntaxTreeCode.OP_ASSIGN:
					num = 1;
					break;
				case SyntaxTreeCode.OP_CALL:
					num = 11;
					break;
				case SyntaxTreeCode.FACTOR_NULL:
					num = 2;
					break;
				case SyntaxTreeCode.FACTOR_STRING:
					num = 3;
					break;
				case SyntaxTreeCode.FACTOR_INT:
					num = 15;
					break;
				case SyntaxTreeCode.FACTOR_FALSE:
					num = 0;
					break;
				case SyntaxTreeCode.OP_CVT:
					num = 10;
					break;
				case SyntaxTreeCode.OP_INDEX:
					num = 5;
					break;
				case SyntaxTreeCode.OP_DOT:
					num = 4;
					break;
				case SyntaxTreeCode.FACTOR_TRUE:
					num = 6;
					break;
				default:
					return;
				case SyntaxTreeCode.FACTOR_INPUT:
					num = 13;
					break;
				case SyntaxTreeCode.OP_SET_ELEMENT:
					num = 9;
					break;
				case SyntaxTreeCode.FACTOR_FLOAT:
					num = 14;
					break;
				case SyntaxTreeCode.OP_SET_FIELD:
					num = 7;
					break;
				case SyntaxTreeCode.OP_LOADVAR:
					num = 8;
					break;
				case SyntaxTreeCode.FACTOR_ID:
				case SyntaxTreeCode.FACTOR_PARAMS:
					return;
				}
			}
		}

		private unsafe void ExecuteFactorFloat(SyntaxTree node, ExecuteStatus status)
		{
			int num = 1;
			StackCallable value = default;
			object obj = default;
			CallTarget target = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					num = ((!status.requiredType.IsAssignableFrom(typeof(float))) ? 5 : 3);
					break;
				case 3:
					_stack.Push(new StackFloat(float.Parse(node.data)));
					return;
				case 2:
					num = (callables.TryGetValue(node.data, out value) ? 12 : 6);
					break;
				case 11:
					throw new CommandExecuteException($"cannot convert \"{node.data}\" to type \"{status.requiredType}\" near \"{((SyntaxTree)(node)).DebugInfo}\"");
				case 12:
					_stack.Push(value);
					return;
				case 5:
					num = (((VirtualMachine)(this)).TryParseInput((string)(node.data), (System.Type)(status.requiredType), out *(object*)((UIntPtr)(&obj))) ? 7 : 11);
					break;
				case 4:
					num = ((status.requiredType != null) ? 10 : 9);
					break;
				case 0:
					num = ((target == (CallTarget)2) ? 4 : 8);
					break;
				case 9:
					_stack.Push(new StackFloat(float.Parse(node.data)));
					return;
				default:
					target = status.target;
					num = ((target == (CallTarget)ExprUtility.Xor((-2097817526), (-2097817525))) ? 2 : 0);
					break;
				case 7:
					_stack.Push(StackValue.Wrap((obj)));
					return;
				case 6:
				{
					string[] array = new string[5];
					array[ExprUtility.Multiply((-1691519837), (0))] = "cannot find callable named \"";
					array[1] = node.data;
					array[2] = "\" near \"";
					array[3] = ((SyntaxTree)(node)).DebugInfo;
					array[4] = "\"";
					throw new CommandExecuteException(string.Concat(array));
				}
				case 8:
					_stack.Push(new StackFloat(float.Parse(node.data)));
					return;
				}
			}
		}

		private unsafe void ExecuteFactorInt(SyntaxTree node, ExecuteStatus status)
		{
			int num = 8;
			CallTarget target = default;
			StackCallable value = default;
			object obj = default;
			while (true)
			{
				switch (num)
				{
				case 6:
				{
					string[] array = new string[5];
					array[0] = "cannot find callable named \"";
					array[1] = node.data;
					array[2] = "\" near \"";
					array[3] = ((SyntaxTree)(node)).DebugInfo;
					array[4] = "\"";
					throw new CommandExecuteException(string.Concat(array));
				}
				default:
					target = status.target;
					num = ((target != (CallTarget)(1)) ? 12 : 1);
					break;
				case 7:
					num = ((!status.requiredType.IsAssignableFrom(typeof(int))) ? 3 : 5);
					break;
				case 2:
					_stack.Push(new StackInt(int.Parse(node.data)));
					return;
				case 0:
					num = ((status.requiredType != null) ? 7 : 2);
					break;
				case 5:
					_stack.Push(new StackInt(int.Parse(node.data)));
					return;
				case 9:
					_stack.Push(value);
					return;
				case 11:
					_stack.Push(StackValue.Wrap((obj)));
					return;
				case 1:
					num = ((!callables.TryGetValue(node.data, out value)) ? 6 : 9);
					break;
				case 3:
					num = ((!((VirtualMachine)(this)).TryParseInput((string)(node.data), (System.Type)(status.requiredType), out *(object*)((UIntPtr)(&obj)))) ? 4 : 11);
					break;
				case 12:
					num = ((target != (CallTarget)2) ? 10 : 0);
					break;
				case 4:
					throw new CommandExecuteException($"cannot convert \"{node.data}\" to type \"{status.requiredType}\" near \"{((SyntaxTree)(node)).DebugInfo}\"");
				case 10:
					_stack.Push(new StackInt(int.Parse(node.data)));
					return;
				}
			}
		}

		private unsafe void ExecuteFactorTrue(SyntaxTree node, ExecuteStatus status)
		{
			int num = 7;
			StackCallable value = default;
			object obj = default;
			CallTarget target = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					throw new CommandExecuteException($"cannot convert \"{node.data}\" to type \"{status.requiredType}\" near \"{((SyntaxTree)(node)).DebugInfo}\"");
				case 4:
					num = (status.requiredType.IsAssignableFrom(typeof(bool)) ? 1 : 11);
					break;
				case 3:
					_stack.Push(value);
					return;
				case 12:
					num = ((status.requiredType != null) ? 4 : 9);
					break;
				case 11:
					num = ((!((VirtualMachine)(this)).TryParseInput((string)(node.data), (System.Type)(status.requiredType), out *(object*)((UIntPtr)(&obj)))) ? 10 : 5);
					break;
				case 2:
					num = ((target != (CallTarget)2) ? 8 : 12);
					break;
				default:
					target = status.target;
					num = ((target == (CallTarget)ExprUtility.Xor((-2097817526), (-2097817525))) ? 0 : 2);
					break;
				case 0:
					num = (callables.TryGetValue(node.data, out value) ? 3 : 6);
					break;
				case 6:
				{
					string[] array = new string[5];
					array[0] = "cannot find callable named \"";
					array[ExprUtility.Xor((-2097817526), (-2097817525))] = node.data;
					array[2] = "\" near \"";
					array[3] = ((SyntaxTree)(node)).DebugInfo;
					array[4] = "\"";
					throw new CommandExecuteException(string.Concat(array));
				}
				case 1:
					_stack.Push(StackBool.True);
					return;
				case 9:
					_stack.Push(StackBool.True);
					return;
				case 5:
					_stack.Push(StackValue.Wrap((obj)));
					return;
				case 8:
					_stack.Push(StackBool.True);
					return;
				}
			}
		}

		private unsafe void ExecuteFactorFalse(SyntaxTree node, ExecuteStatus status)
		{
			int num = 12;
			CallTarget target = default;
			object obj = default;
			StackCallable value = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					num = ((target == (CallTarget)2) ? 0 : 4);
					break;
				default:
					target = status.target;
					num = ((target != (CallTarget)(1)) ? 10 : 8);
					break;
				case 7:
				{
					string[] array = new string[5];
					array[ExprUtility.Multiply((-1691519837), (0))] = "cannot find callable named \"";
					array[ExprUtility.Xor((-2097817526), (-2097817525))] = node.data;
					array[2] = "\" near \"";
					array[3] = ((SyntaxTree)(node)).DebugInfo;
					array[4] = "\"";
					throw new CommandExecuteException(string.Concat(array));
				}
				case 5:
					_stack.Push(StackBool.False);
					return;
				case 11:
					_stack.Push(StackBool.False);
					return;
				case 6:
					num = (((VirtualMachine)(this)).TryParseInput((string)(node.data), (System.Type)(status.requiredType), out *(object*)((UIntPtr)(&obj))) ? 2 : 3);
					break;
				case 0:
					num = ((status.requiredType != null) ? 1 : 11);
					break;
				case 1:
					num = ((!status.requiredType.IsAssignableFrom(typeof(bool))) ? 6 : 5);
					break;
				case 2:
					_stack.Push(StackValue.Wrap((obj)));
					return;
				case 3:
					throw new CommandExecuteException($"cannot convert \"{node.data}\" to type \"{status.requiredType}\" near \"{((SyntaxTree)(node)).DebugInfo}\"");
				case 9:
					_stack.Push(value);
					return;
				case 8:
					num = (callables.TryGetValue(node.data, out value) ? 9 : 7);
					break;
				case 4:
					_stack.Push(StackBool.False);
					return;
				}
			}
		}

		private unsafe void ExecuteFactorNull(SyntaxTree node, ExecuteStatus status)
		{
			int num = 0;
			object obj = default;
			CallTarget target = default;
			StackCallable value = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					_stack.Push(StackValue.Wrap((obj)));
					return;
				case 5:
				{
					string[] array = new string[5];
					array[0] = "cannot find callable named \"";
					array[1] = node.data;
					array[2] = "\" near \"";
					array[3] = ((SyntaxTree)(node)).DebugInfo;
					array[4] = "\"";
					throw new CommandExecuteException(string.Concat(array));
				}
				default:
					target = status.target;
					num = ((target == (CallTarget)(1)) ? 7 : 8);
					break;
				case 3:
					throw new CommandExecuteException($"cannot convert \"{node.data}\" to type \"{status.requiredType}\" near \"{((SyntaxTree)(node)).DebugInfo}\"");
				case 9:
					num = ((!((System.Type)(status.requiredType)).IsNullable()) ? 2 : 12);
					break;
				case 6:
					_stack.Push(StackNull.Default);
					return;
				case 11:
					num = ((status.requiredType != null) ? 9 : 6);
					break;
				case 8:
					num = ((target != (CallTarget)2) ? 10 : 11);
					break;
				case 7:
					num = ((!callables.TryGetValue(node.data, out value)) ? 5 : 4);
					break;
				case 12:
					_stack.Push(StackNull.Default);
					return;
				case 2:
					num = (((VirtualMachine)(this)).TryParseInput((string)(node.data), (System.Type)(status.requiredType), out *(object*)((UIntPtr)(&obj))) ? 1 : 3);
					break;
				case 4:
					_stack.Push(value);
					return;
				case 10:
					_stack.Push(StackNull.Default);
					return;
				}
			}
		}

		private unsafe bool HandleString(string input, ExecuteStatus status, string DebugInfo)
		{
			int num = 4;
			StackCallable value = default;
			object obj2 = default;
			StackCallable value2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					if (callables.TryGetValue(input, out value))
					{
						num = 14;
						break;
					}
					goto IL_01a4;
				case 10:
					num = (((VirtualMachine)(this)).TryParseInput((string)(input), (System.Type)(status.requiredType), out *(object*)((UIntPtr)(&obj2))) ? 3 : 6);
					break;
				case 3:
					_stack.Push(StackValue.Wrap((obj2)));
					return (byte)(1) != 0;
				case 2:
				{
					object obj = ((StackCallable)(value2)).Invoke((Array.Empty<object>()));
					_stack.Push(StackValue.Wrap((obj)));
					return (byte)(1) != 0;
				}
				case 7:
					if (callables.TryGetValue(input, out value2))
					{
						num = 1;
						break;
					}
					goto IL_0198;
				case 13:
					num = ((!(status.requiredType != null)) ? 7 : 11);
					break;
				case 0:
					return (byte)(0) != 0;
				case 6:
					throw new CommandExecuteException($"cannot parse \"{input}\" to type \"{status.requiredType}\" near \"{DebugInfo}\"");
				case 5:
					if (status.target == (CallTarget)(1))
					{
						num = 9;
						break;
					}
					goto IL_01a4;
				default:
					num = ((status.target == (CallTarget)2) ? 13 : 5);
					break;
				case 12:
					_stack.Push(new StackString(input));
					return (byte)(1) != 0;
				case 1:
					if (((StackCallable)(value2)).ParameterCount == 0)
					{
						num = 2;
						break;
					}
					goto IL_0198;
				case 11:
					num = ((!status.requiredType.IsAssignableFrom(typeof(string))) ? 10 : 12);
					break;
				case 14:
					_stack.Push(value);
					return (byte)(1) != 0;
				case 8:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_01a4:
					num = 8;
					break;
					IL_0198:
					num = 0;
					break;
				}
			}
		}

		private void ExecuteFactorInput(SyntaxTree node, ExecuteStatus status)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (((VirtualMachine)(this)).HandleString((string)(node.data), (status), (string)(((SyntaxTree)(node)).DebugInfo)))
					{
						return;
					}
					break;
				case 1:
					_stack.Push(new StackSourceInput(node.data));
					return;
				}
				num = 1;
			}
		}

		private void ExecuteFactorString(SyntaxTree node, ExecuteStatus status)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((VirtualMachine)(this)).HandleString((string)(node.data), (status), (string)(((SyntaxTree)(node)).DebugInfo)))
					{
						return;
					}
					break;
				case 0:
					_stack.Push(new StackString(node.data));
					return;
				}
				num = 0;
			}
		}

		private unsafe void ExecuteSetField(SyntaxTree node, ExecuteStatus status)
		{
			int num = 6;
			StackProperty stackProperty = default;
			object obj2 = default;
			StackSourceInput stackSourceInput = default;
			StackObject stackObject = default;
			object obj5 = default;
			MemberInfo memberInfo = default;
			System.Type type2 = default;
			object obj3 = default;
			string data = default;
			StackProperty stackProperty4 = default;
			MemberTypes memberType = default;
			object obj = default;
			IValueGetter valueGetter = default;
			System.Type type3 = default;
			MemberInfo memberInfo2 = default;
			StackProperty stackProperty2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((StackProperty)(stackProperty)).SetValue((obj2));
					return;
				case 9:
					stackSourceInput = stackObject as StackSourceInput;
					num = ((stackSourceInput != null) ? 11 : 17);
					break;
				default:
				{
					((VirtualMachine)(this)).Execute((SyntaxTree)(node.children[0]), (new ExecuteStatus
					{
						target = (CallTarget)2
					}));
					StackObject stackObject2 = ((VirtualMachine)(this)).TopValue;
					object obj4 = ((VirtualMachine)(this)).UnwrapStackObjectNoRequire((StackObject)(stackObject2));
					if (obj4 == null)
					{
						obj5 = obj4;
						num = 3;
					}
					else
					{
						obj5 = obj4;
						num = 18;
					}
					break;
				}
				case 16:
				{
					PropertyInfo propertyInfo = (PropertyInfo)memberInfo;
					type2 = propertyInfo.PropertyType;
					StackProperty stackProperty5 = ((PropertyInfo)(propertyInfo)).CreateStackProperty((obj3), (string)(data));
					if (stackProperty5 == null)
					{
						stackProperty4 = stackProperty5;
						num = 19;
					}
					else
					{
						stackProperty4 = stackProperty5;
						num = 4;
					}
					break;
				}
				case 13:
					num = ((memberType != (MemberTypes)16) ? 15 : 16);
					break;
				case 2:
					obj = ((IValueGetter)(valueGetter)).GetValue();
					num = 5;
					break;
				case 3:
				{
					string[] array3 = new string[5];
					array3[ExprUtility.Multiply((-1691519837), (0))] = "cannot write value to \"null.";
					array3[1] = node.children[ExprUtility.Xor((-2097817526), (-2097817525))].data;
					array3[2] = "\" near \"";
					array3[3] = ((SyntaxTree)(node)).DebugInfo;
					array3[4] = "\"";
					throw new CommandExecuteException(string.Concat(array3));
				}
				case 15:
				{
					string[] array2 = new string[7];
					array2[0] = "cannot write value to \"";
					array2[1] = node.children[ExprUtility.Multiply((-1691519837), (0))].data;
					array2[2] = ".";
					array2[3] = data;
					array2[ExprUtility.Add((2018297415), (-2018297411))] = "\" near \"";
					array2[5] = ((SyntaxTree)(node)).DebugInfo;
					array2[6] = "\"";
					throw new CommandExecuteException(string.Concat(array2));
				}
				case 19:
					throw new CommandExecuteException($"cannot write value to \"{data}\" of \"{type3}\" near \"{((SyntaxTree)(node)).DebugInfo}\"");
				case 18:
				{
					obj3 = obj5;
					type3 = obj3.GetType();
					data = node.children[1].data;
					MemberInfo memberInfo3 = ((System.Type)(type3)).GetDefaultMember((string)(data));
					if ((object)memberInfo3 == null)
					{
						memberInfo2 = memberInfo3;
						num = 1;
					}
					else
					{
						memberInfo2 = memberInfo3;
						num = 20;
					}
					break;
				}
				case 4:
					stackProperty = stackProperty4;
					goto IL_0404;
				case 20:
					memberInfo = memberInfo2;
					memberType = memberInfo.MemberType;
					num = ((memberType == (MemberTypes)ExprUtility.Add((2018297415), (-2018297411))) ? 12 : 13);
					break;
				case 12:
				{
					FieldInfo fieldInfo = (FieldInfo)memberInfo;
					type2 = fieldInfo.FieldType;
					StackProperty stackProperty3 = ((FieldInfo)(fieldInfo)).CreateStackProperty((obj3), (string)(data));
					if (stackProperty3 == null)
					{
						stackProperty2 = stackProperty3;
						num = 7;
					}
					else
					{
						stackProperty2 = stackProperty3;
						num = 10;
					}
					break;
				}
				case 11:
					num = (((VirtualMachine)(this)).TryParseInput((string)(stackSourceInput.inputStr), (System.Type)(type2), out *(object*)((UIntPtr)(&obj2))) ? 0 : 14);
					break;
				case 17:
					throw new CommandExecuteException($"cannot assign <{stackObject.stackType}> to {stackObject.stackType} near \"{((SyntaxTree)(node)).DebugInfo}\"");
				case 7:
					throw new CommandExecuteException($"cannot write value to \"{data}\" of \"{type3}\" near \"{((SyntaxTree)(node)).DebugInfo}\"");
				case 14:
					throw new CommandExecuteException($"cannot parse \"{stackSourceInput.inputStr}\" to type {type2} near \"{((SyntaxTree)(node)).DebugInfo}\"");
				case 8:
					((VirtualMachine)(this)).Execute((SyntaxTree)(node.children[2]), (new ExecuteStatus
					{
						target = (CallTarget)2,
						requiredType = type2
					}));
					stackObject = ((VirtualMachine)(this)).TopValue;
					valueGetter = stackObject as IValueGetter;
					num = ((valueGetter == null) ? 9 : 2);
					break;
				case 10:
					stackProperty = stackProperty2;
					goto IL_0404;
				case 1:
				{
					string[] array = new string[7];
					array[0] = "\"";
					array[ExprUtility.Xor((-2097817526), (-2097817525))] = node.children[0].data;
					array[2] = "\" has no member named \"";
					array[3] = data;
					array[4] = "\" near \"";
					array[5] = ((SyntaxTree)(node)).DebugInfo;
					array[6] = "\"";
					throw new CommandExecuteException(string.Concat(array));
				}
				case 5:
					{
						((VirtualMachine)(this)).SetProperty((IValueSetter)(stackProperty), (obj), (string)(((SyntaxTree)(node)).DebugInfo));
						return;
					}
					IL_0404:
					num = 8;
					break;
				}
			}
		}

		private void ExecuteLoadVariable(SyntaxTree node, ExecuteStatus status)
		{
			int num = 1;
			string data = default;
			while (true)
			{
				switch (num)
				{
				default:
					data = node.data;
					if (((VirtualMachine)(this)).TryLoadVariable((string)(data)))
					{
						return;
					}
					break;
				case 0:
				{
					StackPropertyCustom stackPropertyCustom = new StackPropertyCustom(data);
					localVariables.Add(data, stackPropertyCustom);
					_stack.Push(stackPropertyCustom);
					return;
				}
				}
				num = 0;
			}
		}

		private void ExecuteDot(SyntaxTree node, ExecuteStatus status)
		{
			int num = 24;
			string data = default;
			StackObject stackObject = default;
			StackObject item = default;
			StackProperty stackProperty = default;
			StackSourceInput stackSourceInput = default;
			object obj = default;
			StackCallable stackCallable = default;
			MemberInfo memberInfo = default;
			StackProperty stackProperty2 = default;
			StackCallable stackCallable3 = default;
			object obj2 = default;
			System.Type type2 = default;
			MemberInfo memberInfo2 = default;
			MemberTypes memberType = default;
			IValueGetter valueGetter = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					throw new CommandExecuteException($"invalid member dot \"{data}\" from {stackObject.GetType()} around \"{((SyntaxTree)(node)).DebugInfo}\"");
				case 23:
					item = stackProperty;
					goto IL_02a4;
				case 2:
					stackSourceInput = stackObject as StackSourceInput;
					num = ((stackSourceInput != null) ? 8 : 22);
					break;
				case 20:
					obj = ((StackCallable)(stackCallable)).Instance;
					goto IL_0334;
				case 13:
				{
					StackProperty stackProperty3 = ((FieldInfo)((FieldInfo)memberInfo)).CreateStackProperty((obj), (string)(data));
					if (stackProperty3 == null)
					{
						stackProperty = stackProperty3;
						num = 0;
					}
					else
					{
						stackProperty = stackProperty3;
						num = 23;
					}
					break;
				}
				case 18:
					throw new CommandExecuteException("cannot get member from null near \"" + ((SyntaxTree)(node)).DebugInfo + "\"");
				case 5:
					item = stackProperty2;
					goto IL_02a4;
				case 3:
				{
					StackCallable stackCallable2 = ((MethodInfo)((MethodInfo)memberInfo)).CreateStackCallable((obj));
					if (stackCallable2 == null)
					{
						stackCallable3 = stackCallable2;
						num = 9;
					}
					else
					{
						stackCallable3 = stackCallable2;
						num = 12;
					}
					break;
				}
				case 19:
					obj = obj2;
					goto IL_0334;
				case 15:
				{
					type2 = obj.GetType();
					data = node.children[1].data;
					MemberInfo memberInfo3 = ((System.Type)(type2)).GetDefaultMember((string)(data));
					if ((object)memberInfo3 == null)
					{
						memberInfo2 = memberInfo3;
						num = 7;
					}
					else
					{
						memberInfo2 = memberInfo3;
						num = 6;
					}
					break;
				}
				case 16:
				{
					StackProperty stackProperty4 = ((PropertyInfo)((PropertyInfo)memberInfo)).CreateStackProperty((obj), (string)(data));
					if (stackProperty4 == null)
					{
						stackProperty2 = stackProperty4;
						num = 17;
					}
					else
					{
						stackProperty2 = stackProperty4;
						num = 5;
					}
					break;
				}
				case 1:
					stackCallable = stackObject as StackCallable;
					num = ((stackCallable != null) ? 20 : 2);
					break;
				case 17:
					throw new CommandExecuteException($"invalid member dot \"{data}\" from {stackObject.GetType()} around \"{((SyntaxTree)(node)).DebugInfo}\"");
				case 12:
					item = stackCallable3;
					goto IL_02a4;
				case 10:
					num = ((memberType == (MemberTypes)16) ? 16 : 21);
					break;
				case 7:
					throw new CommandExecuteException($"\"{type2}\" has no member named \"{data}\" near \"{((SyntaxTree)(node)).DebugInfo}\"");
				case 0:
					throw new CommandExecuteException($"invalid member dot \"{data}\" from {stackObject.GetType()} around \"{((SyntaxTree)(node)).DebugInfo}\"");
				case 8:
					obj = stackSourceInput.inputStr;
					goto IL_0334;
				case 4:
				{
					object obj3 = ((IValueGetter)(valueGetter)).GetValue();
					if (obj3 == null)
					{
						obj2 = obj3;
						num = 18;
					}
					else
					{
						obj2 = obj3;
						num = 19;
					}
					break;
				}
				case 22:
					throw new CommandExecuteException($"cannot get member from <{stackObject.stackType}> near \"{((SyntaxTree)(node)).DebugInfo}\"");
				case 21:
					throw new CommandExecuteException($"cannot get member \"{data}\" from {stackObject.GetType()} around \"{((SyntaxTree)(node)).DebugInfo}\"");
				case 11:
					num = ((memberType == (MemberTypes)8) ? 3 : 10);
					break;
				default:
					((VirtualMachine)(this)).Execute((SyntaxTree)(node.children[0]), (new ExecuteStatus
					{
						target = (CallTarget)2
					}));
					stackObject = ((VirtualMachine)(this)).TopValue;
					valueGetter = stackObject as IValueGetter;
					num = ((valueGetter == null) ? 1 : 4);
					break;
				case 6:
					memberInfo = memberInfo2;
					memberType = memberInfo.MemberType;
					num = ((memberType == (MemberTypes)(4)) ? 13 : 11);
					break;
				case 14:
					{
						_stack.Push(item);
						return;
					}
					IL_0334:
					num = 15;
					break;
					IL_02a4:
					num = 14;
					break;
				}
			}
		}

		private unsafe void ExecuteCall(SyntaxTree node, ExecuteStatus status = default(ExecuteStatus))
		{
			int num = 30;
			object obj = default;
			ParameterInfo parameterInfo = default;
			System.Type parameterType = default;
			object[] array2 = default;
			int num2 = default;
			object obj6 = default;
			SyntaxTree syntaxTree = default;
			StackCallable stackCallable = default;
			object obj2 = default;
			string inputStr2 = default;
			StackSourceInput stackSourceInput2 = default;
			object obj3 = default;
			StackSourceInput stackSourceInput = default;
			StackObject stackObject = default;
			object obj7 = default;
			string inputStr = default;
			StackCallable stackCallable2 = default;
			object obj4 = default;
			object obj5 = default;
			IValueGetter valueGetter = default;
			while (true)
			{
				switch (num)
				{
				case 41:
				{
					object[] array = new object[4];
					array[0] = obj.GetType();
					array[1] = parameterInfo.Name;
					array[2] = parameterType;
					array[3] = ((SyntaxTree)(node)).DebugInfo;
					throw new CommandExecuteException(string.Format("invalid parameter type \"{0}\" for \"{1}\" ({2}) near \"{3}\"", array));
				}
				case 34:
					array2[num2] = null;
					goto IL_00fb;
				case 8:
					array2[num2] = obj6;
					goto IL_00fb;
				case 28:
					syntaxTree = node.children[1];
					array2 = new object[((StackCallable)(stackCallable)).ParameterCount];
					num2 = 0;
					goto IL_01bd;
				case 29:
					array2[num2] = obj2;
					goto IL_00fb;
				case 22:
					inputStr2 = stackSourceInput2.inputStr;
					num = ((!(parameterType == typeof(string))) ? 37 : 10);
					break;
				case 1:
				{
					string text2 = obj.ToString();
					if (text2 == null)
					{
						obj3 = text2;
						num = 35;
					}
					else
					{
						obj3 = text2;
						num = 7;
					}
					break;
				}
				case 18:
					stackSourceInput = stackObject as StackSourceInput;
					num = ((stackSourceInput == null) ? 13 : 23);
					break;
				case 38:
					parameterInfo = ((StackCallable)(stackCallable)).GetParameter((num2));
					parameterType = parameterInfo.ParameterType;
					num = ((num2 < syntaxTree.children.Length) ? 9 : 4);
					break;
				case 4:
					num = (((StackCallable)(stackCallable)).TryGetParameterDefaultValue((num2), out *(object*)((UIntPtr)(&obj7))) ? 45 : 40);
					break;
				case 42:
					_stack.Push(new StackString(inputStr));
					return;
				case 31:
				{
					string[] array5 = new string[5];
					array5[ExprUtility.Multiply((-1691519837), (0))] = "don't know how to handle input \"";
					array5[1] = inputStr;
					array5[2] = "\" near \"";
					array5[3] = ((SyntaxTree)(node)).DebugInfo;
					array5[4] = "\"";
					throw new CommandExecuteException(string.Concat(array5));
				}
				case 37:
					num = ((!((VirtualMachine)(this)).TryParseInput((string)(inputStr2), (System.Type)(parameterType), out *(object*)((UIntPtr)(&obj6)))) ? 39 : 8);
					break;
				case 25:
					throw new CommandExecuteException($"invalid parameter value \"null\" for \"{parameterInfo.Name}\" ({parameterType}) near \"{((SyntaxTree)(node)).DebugInfo}\"");
				case 2:
					num2 += 1;
					goto IL_01bd;
				case 11:
					throw new CommandExecuteException($"cannot parse \"{inputStr}\" to type {status.requiredType} near \"{((SyntaxTree)(node)).DebugInfo}\"");
				case 5:
				{
					object[] array4 = new object[4];
					array4[0] = obj2.GetType();
					array4[1] = parameterInfo.Name;
					array4[2] = parameterType;
					array4[3] = ((SyntaxTree)(node)).DebugInfo;
					throw new CommandExecuteException(string.Format("invalid parameter type \"{0}\" for \"{1}\" ({2}) near \"{3}\"", array4));
				}
				default:
					((VirtualMachine)(this)).Execute((SyntaxTree)(node.children[0]), (new ExecuteStatus
					{
						target = (CallTarget)(1)
					}));
					stackObject = ((VirtualMachine)(this)).TopValue;
					stackCallable = stackObject as StackCallable;
					num = ((stackCallable != null) ? 28 : 18);
					break;
				case 40:
				{
					string[] array3 = new string[5];
					array3[0] = "parameter \"";
					array3[1] = parameterInfo.Name;
					array3[2] = "\" of method \"";
					array3[3] = ((StackCallable)(stackCallable)).Name;
					array3[4] = "\" is not provided";
					throw new CommandExecuteException(string.Concat(array3));
				}
				case 23:
					inputStr = stackSourceInput.inputStr;
					num = ((!(status.requiredType == null)) ? 3 : 31);
					break;
				case 0:
					stackCallable2 = stackObject as StackCallable;
					num = ((stackCallable2 == null) ? 15 : 44);
					break;
				case 20:
					num = (((StackCallable)(stackCallable)).HasReturnValue ? 33 : 32);
					break;
				case 6:
					num = ((num2 < ((StackCallable)(stackCallable)).ParameterCount) ? 38 : 20);
					break;
				case 35:
				{
					object[] array6 = new object[ExprUtility.Add((2018297415), (-2018297411))];
					array6[0] = obj.GetType();
					array6[1] = parameterInfo.Name;
					array6[2] = parameterType;
					array6[3] = ((SyntaxTree)(node)).DebugInfo;
					throw new CommandExecuteException(string.Format("invalid parameter type \"{0}\" for \"{1}\" ({2}) near \"{3}\"", array6));
				}
				case 36:
					_stack.Push(StackNull.Default);
					return;
				case 45:
					array2[num2] = obj7;
					goto IL_00fb;
				case 27:
					array2[num2] = obj;
					goto IL_00fb;
				case 39:
					throw new CommandExecuteException($"cannot parse \"{inputStr2}\" to type \"{parameterType}\" near \"{((SyntaxTree)(node)).DebugInfo}\"");
				case 15:
					stackSourceInput2 = stackObject as StackSourceInput;
					num = ((stackSourceInput2 != null) ? 22 : 43);
					break;
				case 17:
					array2[num2] = null;
					goto IL_00fb;
				case 21:
					array2[num2] = obj4;
					goto IL_00fb;
				case 32:
					((StackCallable)(stackCallable)).Invoke((array2));
					if (TreatVoidAsNull)
					{
						num = 36;
						break;
					}
					return;
				case 16:
					_stack.Push(StackValue.Wrap((obj5)));
					return;
				case 3:
					num = ((status.requiredType == typeof(string)) ? 42 : 24);
					break;
				case 33:
					_stack.Push(StackValue.Wrap((((StackCallable)(stackCallable)).Invoke((array2)))));
					return;
				case 10:
					array2[num2] = inputStr2;
					goto IL_00fb;
				case 24:
					num = ((!((VirtualMachine)(this)).TryParseInput((string)(inputStr), (System.Type)(status.requiredType), out *(object*)((UIntPtr)(&obj5)))) ? 11 : 16);
					break;
				case 19:
					num = ((!((System.Type)(parameterType)).IsNullable()) ? 25 : 34);
					break;
				case 14:
					array2[num2] = 0;
					goto IL_00fb;
				case 44:
					obj2 = ((StackCallable)(stackCallable2)).Instance;
					num = (parameterType.IsAssignableFrom(obj2.GetType()) ? 29 : 5);
					break;
				case 43:
					num = ((!((System.Type)(parameterType)).IsNullable()) ? 14 : 17);
					break;
				case 7:
				{
					string text = (string)obj3;
					num = (((VirtualMachine)(this)).TryParseInput((string)(text), (System.Type)(parameterType), out *(object*)((UIntPtr)(&obj4))) ? 21 : 41);
					break;
				}
				case 12:
				{
					System.Type c = obj.GetType();
					num = (parameterType.IsAssignableFrom(c) ? 27 : 1);
					break;
				}
				case 26:
					obj = ((IValueGetter)(valueGetter)).GetValue();
					num = ((obj == null) ? 19 : 12);
					break;
				case 9:
					((VirtualMachine)(this)).Execute((SyntaxTree)(syntaxTree.children[num2]), (new ExecuteStatus
					{
						target = (CallTarget)2,
						requiredType = parameterType
					}));
					stackObject = ((VirtualMachine)(this)).TopValue;
					valueGetter = stackObject as IValueGetter;
					num = ((valueGetter == null) ? 0 : 26);
					break;
				case 13:
					{
						throw new CommandExecuteException($"<{stackObject.stackType}> is not callable near \"{((SyntaxTree)(node)).DebugInfo}\"");
					}
					IL_00fb:
					num = 2;
					break;
					IL_01bd:
					num = 6;
					break;
				}
			}
		}

		private unsafe void ExecuteAssign(SyntaxTree node, ExecuteStatus status)
		{
			int num = 5;
			StackSourceInput stackSourceInput = default;
			IValueSetter valueSetter = default;
			StackObject stackObject = default;
			object obj = default;
			StackPropertyCustom stackPropertyCustom = default;
			IValueGetter valueGetter = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					throw new CommandExecuteException($"cannot parse \"{stackSourceInput.inputStr}\" to type \"{((IValueSetter)(valueSetter)).ValueType}\" near \"{((SyntaxTree)(node)).DebugInfo}\"");
				default:
					((VirtualMachine)(this)).Execute((SyntaxTree)(node.children[0]), (default));
					stackObject = ((VirtualMachine)(this)).TopValue;
					valueSetter = stackObject as IValueSetter;
					num = ((valueSetter != null) ? 13 : 14);
					break;
				case 9:
					num = ((!((VirtualMachine)(this)).TryParseInput((string)(stackSourceInput.inputStr), (System.Type)(((IValueSetter)(valueSetter)).ValueType), out *(object*)((UIntPtr)(&obj)))) ? 0 : 3);
					break;
				case 14:
					num = (IgnoreInvalidSetBehaviour ? 10 : 15);
					break;
				case 15:
					throw new CommandExecuteException($"cannot assign value to <{stackObject.stackType}> near \"{((SyntaxTree)(node)).DebugInfo}\"");
				case 8:
					throw new CommandExecuteException($"cannot assign <{stackObject.stackType}> to \"{stackObject.stackType}\" near \"{((SyntaxTree)(node)).DebugInfo}\"");
				case 11:
					((VirtualMachine)(this)).Execute((SyntaxTree)(node.children[1]), (new ExecuteStatus
					{
						target = (CallTarget)2
					}));
					goto IL_02c3;
				case 3:
					((IValueSetter)(valueSetter)).SetValue((obj));
					return;
				case 13:
					num = ((!(valueSetter is StackPropertyCustom)) ? 7 : 11);
					break;
				case 10:
					((VirtualMachine)(this)).Execute((SyntaxTree)(node.children[1]), (default));
					return;
				case 1:
					((StackProperty)(stackPropertyCustom)).SetValue((stackSourceInput.inputStr));
					return;
				case 2:
					obj = ((IValueGetter)(valueGetter)).GetValue();
					num = 4;
					break;
				case 12:
					stackPropertyCustom = valueSetter as StackPropertyCustom;
					num = ((stackPropertyCustom == null) ? 9 : 1);
					break;
				case 16:
					stackObject = ((VirtualMachine)(this)).TopValue;
					valueGetter = stackObject as IValueGetter;
					num = ((valueGetter != null) ? 2 : 6);
					break;
				case 7:
					((VirtualMachine)(this)).Execute((SyntaxTree)(node.children[ExprUtility.Xor((-2097817526), (-2097817525))]), (new ExecuteStatus
					{
						target = (CallTarget)2,
						requiredType = ((IValueSetter)(valueSetter)).ValueType
					}));
					goto IL_02c3;
				case 6:
					stackSourceInput = stackObject as StackSourceInput;
					num = ((stackSourceInput != null) ? 12 : 8);
					break;
				case 4:
					{
						((VirtualMachine)(this)).SetProperty((IValueSetter)(valueSetter), (obj), (string)(((SyntaxTree)(node)).DebugInfo));
						return;
					}
					IL_02c3:
					num = 16;
					break;
				}
			}
		}

		private void ExecuteIndex(SyntaxTree node, ExecuteStatus status)
		{
			int num = 12;
			object obj4 = default;
			IValueGetter valueGetter2 = default;
			StackObject stackObject = default;
			object obj7 = default;
			StackInt stackInt = default;
			object obj5 = default;
			int num3 = default;
			IValueGetter valueGetter = default;
			object obj2 = default;
			System.Type arg = default;
			StackBool stackBool = default;
			while (true)
			{
				object obj3;
				int num2;
				switch (num)
				{
				case 8:
					obj3 = obj4;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_02da;
				case 2:
					valueGetter2 = stackObject as IValueGetter;
					num = ((valueGetter2 == null) ? 11 : 9);
					continue;
				case 10:
				{
					object obj11 = VirtualMachineUtils.GetElement((obj7), (stackInt.intValue));
					_stack.Push(StackValue.Wrap((obj11)));
					return;
				}
				case 4:
					throw new CommandExecuteException("cannot get element from \"null\" near \"" + ((SyntaxTree)(node)).DebugInfo + "\"");
				case 0:
				{
					object obj8 = VirtualMachineUtils.GetElement((obj5), (num3));
					_stack.Push(StackValue.Wrap((obj8)));
					return;
				}
				case 5:
					throw new CommandExecuteException($"cannot get element from <{stackObject.stackType}> near \"{((SyntaxTree)(node)).DebugInfo}\"");
				case 7:
				{
					object obj = ((IValueGetter)(valueGetter)).GetValue();
					if (obj == null)
					{
						obj2 = obj;
						num = 4;
					}
					else
					{
						obj2 = obj;
						num = 6;
					}
					continue;
				}
				case 6:
					obj7 = obj2;
					arg = obj7.GetType();
					((VirtualMachine)(this)).Execute((SyntaxTree)(node.children[1]), (default));
					stackObject = ((VirtualMachine)(this)).TopValue;
					stackInt = stackObject as StackInt;
					num = ((stackInt != null) ? 10 : 3);
					continue;
				case 9:
				{
					object obj9 = ((IValueGetter)(valueGetter2)).GetValue();
					object obj10 = VirtualMachineUtils.GetElement((obj7), (obj9));
					_stack.Push(StackValue.Wrap((obj10)));
					return;
				}
				case 1:
					obj3 = obj4;
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_02da;
				case 13:
				{
					object obj6 = obj7;
					if (!stackBool.boolValue)
					{
						obj4 = obj6;
						num = 8;
					}
					else
					{
						obj4 = obj6;
						num = 1;
					}
					continue;
				}
				case 3:
					stackBool = stackObject as StackBool;
					num = ((stackBool == null) ? 2 : 13);
					continue;
				case 11:
					{
						throw new CommandExecuteException($"<{stackObject.stackType}> cannot be index of \"{arg}\" near \"{((SyntaxTree)(node)).DebugInfo}\"");
					}
					IL_02da:
					num3 = num2;
					obj5 = obj3;
					num = 0;
					continue;
				}
				((VirtualMachine)(this)).Execute((SyntaxTree)(node.children[ExprUtility.Multiply((-1691519837), (0))]), (default));
				stackObject = ((VirtualMachine)(this)).TopValue;
				IValueGetter obj12 = stackObject as IValueGetter;
				if (obj12 == null)
				{
					valueGetter = obj12;
					num = 5;
				}
				else
				{
					valueGetter = obj12;
					num = 7;
				}
			}
		}

		private void ExecuteSetElement(SyntaxTree node, ExecuteStatus status)
		{
			int num = 3;
			System.Type type2 = default;
			StackObject stackObject = default;
			IValueGetter valueGetter2 = default;
			object obj4 = default;
			int num2 = default;
			object obj3 = default;
			bool flag = default;
			System.Type type3 = default;
			object obj = default;
			StackInt stackInt = default;
			StackBool stackBool = default;
			object obj8 = default;
			object obj6 = default;
			object obj2 = default;
			IValueGetter valueGetter3 = default;
			object obj9 = default;
			int num4 = default;
			IValueGetter valueGetter = default;
			while (true)
			{
				int num3;
				object obj12;
				int num5;
				switch (num)
				{
				case 20:
					throw new CommandExecuteException("cannot set element of null near \"" + ((SyntaxTree)(node)).DebugInfo + "\"");
				case 24:
					num3 = 1;
					goto IL_0495;
				case 22:
				{
					((VirtualMachine)(this)).Execute((SyntaxTree)(node.children[2]), (new ExecuteStatus
					{
						requiredType = type2
					}));
					stackObject = ((VirtualMachine)(this)).TopValue;
					IValueGetter obj10 = stackObject as IValueGetter;
					if (obj10 == null)
					{
						valueGetter2 = obj10;
						num = 10;
					}
					else
					{
						valueGetter2 = obj10;
						num = 8;
					}
					break;
				}
				case 4:
					throw new CommandExecuteException("null cannot be index \"" + ((SyntaxTree)(node)).DebugInfo + "\"");
				case 25:
					num3 = ((stackObject is StackBool) ? 1 : 0);
					goto IL_0495;
				case 26:
					VirtualMachineUtils.SetElement((obj4), (num2), (obj3));
					return;
				case 21:
					throw new CommandExecuteException($"cannot set element of <{stackObject.stackType}> near \"{((SyntaxTree)(node)).DebugInfo}\"");
				case 8:
					obj3 = ((IValueGetter)(valueGetter2)).GetValue();
					num = ((!flag) ? 16 : 19);
					break;
				case 2:
					type2 = type3;
					goto IL_0295;
				case 28:
					VirtualMachineUtils.SetElement((obj), (stackInt.intValue), (obj3));
					return;
				case 14:
				{
					object obj7 = obj;
					if (!stackBool.boolValue)
					{
						obj8 = obj7;
						num = 7;
					}
					else
					{
						obj8 = obj7;
						num = 5;
					}
					break;
				}
				case 11:
					obj = obj6;
					type2 = null;
					if (flag)
					{
						num = 9;
						break;
					}
					goto IL_0211;
				case 15:
				{
					flag = (byte)(0) != 0;
					System.Type type4 = VirtualMachineUtils.GetElementTypeOfDict((obj), (System.Type)(obj2.GetType()));
					if ((object)type4 == null)
					{
						type3 = type4;
						num = 21;
					}
					else
					{
						type3 = type4;
						num = 2;
					}
					break;
				}
				case 6:
					if (type2 == null)
					{
						num = 15;
						break;
					}
					goto IL_0295;
				case 0:
				{
					object obj14 = ((IValueGetter)(valueGetter3)).GetValue();
					if (obj14 == null)
					{
						obj9 = obj14;
						num = 4;
					}
					else
					{
						obj9 = obj14;
						num = 23;
					}
					break;
				}
				case 7:
					obj12 = obj8;
					num5 = 0;
					goto IL_052f;
				case 18:
					throw new CommandExecuteException($"cannot set element of <{stackObject.stackType}> near \"{((SyntaxTree)(node)).DebugInfo}\"");
				default:
				{
					((VirtualMachine)(this)).Execute((SyntaxTree)(node.children[ExprUtility.Xor((-2097817526), (-2097817525))]), (default));
					stackObject = ((VirtualMachine)(this)).TopValue;
					IValueGetter obj13 = stackObject as IValueGetter;
					if (obj13 == null)
					{
						valueGetter3 = obj13;
						num = 27;
					}
					else
					{
						valueGetter3 = obj13;
						num = 0;
					}
					break;
				}
				case 5:
					obj12 = obj8;
					num5 = 1;
					goto IL_052f;
				case 9:
					type2 = VirtualMachineUtils.GetElementTypeOfArray((obj));
					goto IL_0211;
				case 17:
				{
					flag = (byte)num4 != 0;
					((VirtualMachine)(this)).Execute((SyntaxTree)(node.children[0]), (default));
					stackObject = ((VirtualMachine)(this)).TopValue;
					IValueGetter obj11 = stackObject as IValueGetter;
					if (obj11 == null)
					{
						valueGetter = obj11;
						num = 18;
					}
					else
					{
						valueGetter = obj11;
						num = 12;
					}
					break;
				}
				case 10:
					throw new CommandExecuteException($"cannot set <{stackObject.stackType}> as element of {obj.GetType()} near \"{((SyntaxTree)(node)).DebugInfo}\"");
				case 13:
					throw new CommandExecuteException($"cannot convert \"{obj2}\" to int type near \"{((SyntaxTree)(node)).DebugInfo}\"");
				case 23:
					obj2 = obj9;
					num = ((!(stackObject is StackInt)) ? 25 : 24);
					break;
				case 19:
					stackInt = stackObject as StackInt;
					num = ((stackInt == null) ? 1 : 28);
					break;
				case 27:
					throw new CommandExecuteException($"<{stackObject.stackType}> cannot be index near \"{((SyntaxTree)(node)).DebugInfo}\"");
				case 12:
				{
					object obj5 = ((IValueGetter)(valueGetter)).GetValue();
					if (obj5 == null)
					{
						obj6 = obj5;
						num = 20;
					}
					else
					{
						obj6 = obj5;
						num = 11;
					}
					break;
				}
				case 1:
					stackBool = stackObject as StackBool;
					num = ((stackBool == null) ? 13 : 14);
					break;
				case 16:
					{
						VirtualMachineUtils.SetElement((obj), (obj2), (obj3));
						return;
					}
					IL_0211:
					num = 6;
					break;
					IL_0495:
					num4 = num3;
					num = 17;
					break;
					IL_0295:
					num = 22;
					break;
					IL_052f:
					num2 = num5;
					obj4 = obj12;
					num = 26;
					break;
				}
			}
		}

		private unsafe void ExecuteConvert(SyntaxTree node, ExecuteStatus status)
		{
			int num = 16;
			IValueGetter valueGetter = default;
			StackObject stackObject = default;
			StackSourceInput stackSourceInput = default;
			System.Type type2 = default;
			object obj3 = default;
			object obj = default;
			System.Type type3 = default;
			object obj2 = default;
			string text = default;
			while (true)
			{
				System.Type type4;
				switch (num)
				{
				case 7:
					valueGetter = stackObject as IValueGetter;
					if (valueGetter != null)
					{
						num = 0;
						break;
					}
					goto IL_0157;
				case 15:
					if (((VirtualMachine)(this)).TryParseInput((string)(stackSourceInput.inputStr), (System.Type)(type2), out *(object*)((UIntPtr)(&obj3))))
					{
						num = 17;
						break;
					}
					goto IL_02b1;
				case 22:
					num = ((!(type2 == typeof(string))) ? 15 : 19);
					break;
				case 2:
					_stack.Push(stackObject);
					return;
				case 4:
					_stack.Push(StackValue.Wrap((obj)));
					return;
				case 17:
					_stack.Push(StackValue.Wrap((obj3)));
					return;
				case 5:
					num = ((!((System.Type)(type2)).IsNullable()) ? 9 : 1);
					break;
				case 13:
					type2 = type3;
					num = ((type2 == null) ? 2 : 7);
					break;
				case 9:
					throw new CommandExecuteException($"cannot convert \"null\" to \"{status.requiredType}\" near \"{((SyntaxTree)(node)).DebugInfo}\"");
				case 6:
					num = (type2.IsAssignableFrom(obj2.GetType()) ? 10 : 3);
					break;
				case 11:
					type4 = status.requiredType;
					goto IL_0385;
				default:
				{
					((VirtualMachine)(this)).Execute((SyntaxTree)(node.children[0]), (default));
					stackObject = ((VirtualMachine)(this)).TopValue;
					string data = node.children[1].data;
					type4 = ((VirtualMachine)(this)).TryGetTypeByAlias((string)(data));
					if ((object)type4 == null)
					{
						type3 = type4;
						num = 11;
						break;
					}
					goto IL_0385;
				}
				case 21:
					_stack.Push(stackObject);
					return;
				case 14:
					stackSourceInput = stackObject as StackSourceInput;
					if (stackSourceInput != null)
					{
						num = 22;
						break;
					}
					goto IL_02b1;
				case 12:
					_stack.Push(new StackString(text));
					return;
				case 10:
					_stack.Push(stackObject);
					return;
				case 20:
					num = ((type2 == typeof(string)) ? 12 : 18);
					break;
				case 19:
					_stack.Push(new StackString(stackSourceInput.inputStr));
					return;
				case 0:
					obj2 = ((IValueGetter)(valueGetter)).GetValue();
					num = ((obj2 == null) ? 5 : 6);
					break;
				case 1:
					_stack.Push(StackNull.Default);
					return;
				case 3:
					text = obj2.ToString();
					num = ((text != null) ? 20 : 21);
					break;
				case 18:
					if (((VirtualMachine)(this)).TryParseInput((string)(text), (System.Type)(type2), out *(object*)((UIntPtr)(&obj))))
					{
						num = 4;
						break;
					}
					goto IL_0157;
				case 8:
					{
						_stack.Push(stackObject);
						return;
					}
					IL_02b1:
					num = 8;
					break;
					IL_0157:
					num = 14;
					break;
					IL_0385:
					type3 = type4;
					num = 13;
					break;
				}
			}
		}
	}
}
