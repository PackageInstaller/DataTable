namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework
{
	[SpoofAOT]
	public static class IBlackboardExtensions
	{
		[CompilerGenerated]
		private sealed class <GetAllParents>d__1 : IEnumerable<IBlackboard>, IEnumerable, IEnumerator<IBlackboard>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private IBlackboard <>2__current;

			private int <>l__initialThreadId;

			private IBlackboard blackboard;

			public IBlackboard <>3__blackboard;

			private bool includeSelf;

			public bool <>3__includeSelf;

			private IBlackboard <current>5__2;

			IBlackboard IEnumerator<IBlackboard>.Current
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
			public <GetAllParents>d__1(int <>1__state)
			{
				this.<>1__state = <>1__state;
				<>l__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
			}

			private bool MoveNext()
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 5:
						<>1__state = -1;
						num = ((blackboard == null) ? 6 : 8);
						break;
					case 9:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					case 0:
						num = ((<current>5__2 != null) ? 1 : 11);
						break;
					default:
						num = <>1__state switch
						{
							2 => 7, 
							1 => 10, 
							0 => 5, 
							_ => 9, 
						};
						break;
					case 3:
						<>2__current = blackboard;
						<>1__state = ExprUtility.Xor((-2097817526), (-2097817525));
						return (byte)(1) != 0;
					case 10:
						<>1__state = -1;
						goto IL_014b;
					case 1:
						<>2__current = <current>5__2;
						<>1__state = 2;
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					case 8:
						if (includeSelf)
						{
							num = 3;
							break;
						}
						goto IL_014b;
					case 4:
						<current>5__2 = ((IBlackboard)(blackboard)).parent;
						goto IL_016e;
					case 7:
						<>1__state = -1;
						<current>5__2 = ((IBlackboard)(<current>5__2)).parent;
						goto IL_016e;
					case 6:
						return (byte)(0) != 0;
					case 11:
						{
							return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
						}
						IL_016e:
						num = 0;
						break;
						IL_014b:
						num = 4;
						break;
					}
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<IBlackboard> IEnumerable<IBlackboard>.GetEnumerator()
			{
				<GetAllParents>d__1 obj = default;
								goto __obf_state_245_default;
				__obf_state_245_default:
					if (<>1__state == -2)
					{
						goto __obf_state_245_4;
					}
					goto IL_003f;
				__obf_state_245_1:
					<>1__state = 0;
					obj = this;
					goto IL_0037;
				__obf_state_245_0:
					obj = new <GetAllParents>d__1(0);
					goto IL_0037;
				__obf_state_245_4:
					if (<>l__initialThreadId == Environment.CurrentManagedThreadId)
					{
						goto __obf_state_245_1;
					}
					goto IL_003f;
				__obf_state_245_2:
					{
						obj.blackboard = <>3__blackboard;
						obj.includeSelf = <>3__includeSelf;
						return obj;
					}
				IL_003f:
					goto __obf_state_245_0;
				IL_0037:
					goto __obf_state_245_2;


			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<IBlackboard>)(this)).GetEnumerator();
			}
		}

		[CompilerGenerated]
		private sealed class <GetVariables>d__14 : IEnumerable<Variable>, IEnumerable, IEnumerator<Variable>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private Variable <>2__current;

			private int <>l__initialThreadId;

			private IBlackboard blackboard;

			public IBlackboard <>3__blackboard;

			private Type ofType;

			public Type <>3__ofType;

			private IEnumerator<Variable> <>7__wrap1;

			private Dictionary<string, Variable>.Enumerator <>7__wrap2;

			Variable IEnumerator<Variable>.Current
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
			public <GetVariables>d__14(int <>1__state)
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
				switch (ExprUtility.Subtract((num), (-4)))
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
							((IBlackboardExtensions.<GetVariables>d__14)(this)).<>m__Finally1();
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
							((IBlackboardExtensions.<GetVariables>d__14)(this)).<>m__Finally2();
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
					int num = 1;
					KeyValuePair<string, Variable> current = default;
					while (true)
					{
						switch (num)
						{
						case 9:
						{
							Variable current2 = <>7__wrap1.Current;
							<>2__current = current2;
							<>1__state = 1;
							return (byte)(1) != 0;
						}
						case 5:
							((IBlackboardExtensions.<GetVariables>d__14)(this)).<>m__Finally1();
							<>7__wrap1 = null;
							goto IL_0088;
						case 11:
							<>7__wrap2 = ((IBlackboard)(blackboard)).variables.GetEnumerator();
							<>1__state = ExprUtility.Multiply((907275039), (-252658556));
							goto IL_0153;
						case 6:
							<>7__wrap1 = ((IBlackboard)(((IBlackboard)(blackboard)).parent)).GetVariables((Type)(ofType)).GetEnumerator();
							<>1__state = -3;
							goto IL_01c3;
						case 0:
							<>1__state = -1;
							if (((IBlackboard)(blackboard)).parent != null)
							{
								num = 6;
								break;
							}
							goto IL_0088;
						default:
							num = <>1__state switch
							{
								1 => 10, 
								0 => 0, 
								2 => 12, 
								_ => 2, 
							};
							break;
						case 14:
							num = (<>7__wrap1.MoveNext() ? 9 : 5);
							break;
						case 2:
							return (byte)(0) != 0;
						case 7:
							num = (<>7__wrap2.MoveNext() ? 8 : 4);
							break;
						case 13:
							if (!(ofType == typeof(object)))
							{
								num = 15;
								break;
							}
							goto IL_02ae;
						case 15:
							if (!((Variable)(current.Value)).CanConvertTo((Type)(ofType)))
							{
								goto IL_0153;
							}
							goto IL_02ae;
						case 10:
							<>1__state = -3;
							goto IL_01c3;
						case 8:
							current = <>7__wrap2.Current;
							if (!(ofType == null))
							{
								num = 13;
								break;
							}
							goto IL_02ae;
						case 3:
							<>2__current = current.Value;
							<>1__state = 2;
							return (byte)(1) != 0;
						case 12:
							<>1__state = ExprUtility.Multiply((907275039), (-252658556));
							goto IL_0153;
						case 4:
							{
								((IBlackboardExtensions.<GetVariables>d__14)(this)).<>m__Finally2();
								<>7__wrap2 = default;
								return (byte)(0) != 0;
							}
							IL_01c3:
							num = 14;
							break;
							IL_02ae:
							num = 3;
							break;
							IL_0153:
							num = 7;
							break;
							IL_0088:
							num = 11;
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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						<>7__wrap1.Dispose();
						return;
					}
					<>1__state = -1;
					if (<>7__wrap1 != null)
					{
						num = 1;
						continue;
					}
					return;
				}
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
			IEnumerator<Variable> IEnumerable<Variable>.GetEnumerator()
			{
				<GetVariables>d__14 obj = default;
								goto __obf_state_246_default;
				__obf_state_246_4:
					<>1__state = ExprUtility.Multiply((-1691519837), (0));
					obj = this;
					goto IL_0078;
				__obf_state_246_3:
					obj = new <GetVariables>d__14(0);
					goto IL_0078;
				__obf_state_246_default:
					if (<>1__state == -2)
					{
						goto __obf_state_246_2;
					}
					goto IL_0070;
				__obf_state_246_2:
					if (<>l__initialThreadId == Environment.CurrentManagedThreadId)
					{
						goto __obf_state_246_4;
					}
					goto IL_0070;
				__obf_state_246_0:
					{
						obj.blackboard = <>3__blackboard;
						obj.ofType = <>3__ofType;
						return obj;
					}
				IL_0078:
					goto __obf_state_246_0;
				IL_0070:
					goto __obf_state_246_3;


			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<Variable>)(this)).GetEnumerator();
			}
		}

		public static IBlackboard GetRoot(this IBlackboard blackboard)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((IBlackboard)(blackboard)).parent != null)
					{
						goto IL_0024;
					}
					return blackboard;
				case 0:
					return ((IBlackboard)(((IBlackboard)(blackboard)).parent)).GetRoot();
				}
				break;
				IL_0024:
				num = 0;
			}
			TraceRt.E0((212975065));
			goto IL_001c;
		}

		[IteratorStateMachine(typeof(<GetAllParents>d__1))]
		public static IEnumerable<IBlackboard> GetAllParents(this IBlackboard blackboard, bool includeSelf)
		{
			return new <GetAllParents>d__1(-2)
			{
				<>3__blackboard = blackboard,
				<>3__includeSelf = includeSelf
			};
		}

		public static bool IsPartOf(this IBlackboard blackboard, IBlackboard child)
		{
			int num;
			if (TraceRt.On)
			{
				num = 4;
				goto IL_0008;
			}
			goto IL_0087;
			IL_0087:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((blackboard == child) ? 5 : 1);
					continue;
				case 0:
					num = ((blackboard != null && child != null) ? 2 : 3);
					continue;
				case 5:
					return (byte)(1) != 0;
				case 3:
					return (byte)(0) != 0;
				case 1:
					return ((IBlackboard)(blackboard)).IsPartOf((IBlackboard)(((IBlackboard)(child)).parent));
				}
				break;
			}
			TraceRt.E0((381669352));
			goto IL_0087;
		}

		public static Variable<T> AddVariable<T>(this IBlackboard blackboard, string varName, T value)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((389888757));
			}
			Variable<T> variable = blackboard.AddVariable<T>(varName);
			variable.value = value;
			return variable;
		}

		public static Variable<T> AddVariable<T>(this IBlackboard blackboard, string varName)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((423013885));
			}
			if (((IBlackboard)(blackboard)).variables.TryGetValue(varName, out var value))
			{
				if (value is Variable<T> result)
				{
					return result;
				}
				return null;
			}
			Variable variable = VariableFactory.Create<T>();
			((Variable)(variable)).name = (string)(varName);
			Dictionary<string, Variable> dictionary = ((IBlackboard)(blackboard)).variables;
			if (TraceRt.On)
			{
				TraceRt.WS((400295045));
			}
			dictionary[varName] = variable;
			((IBlackboard)(blackboard)).TryInvokeOnVariableAdded((Variable)(variable));
			return (Variable<T>)variable;
		}

		public static Variable AddVariable(this IBlackboard blackboard, string varName, object value)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0086;
			IL_0086:
			num = 2;
			goto IL_0008;
			IL_0008:
			Variable variable = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (value != null)
					{
						num = 3;
						continue;
					}
					return null;
				case 3:
					variable = ((IBlackboard)(blackboard)).AddVariable((string)(varName), (Type)(value.GetType()));
					if (variable != null)
					{
						num = 1;
						continue;
					}
					goto IL_0091;
				case 1:
					{
						((Variable)(variable)).value = (value);
						goto IL_0091;
					}
					IL_0091:
					return variable;
				}
				break;
			}
			TraceRt.E0((204968828));
			goto IL_0086;
		}

		public static Variable AddVariable(this IBlackboard blackboard, string varName, Type type)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_0008;
			}
			goto IL_006d;
			IL_006d:
			num = 5;
			goto IL_0008;
			IL_0008:
			Variable variable2 = default;
			Variable variable = default;
			object obj = default;
			Dictionary<string, Variable> dictionary = default;
			Variable value = default;
			while (true)
			{
				Dictionary<string, Variable> dictionary2;
				object obj2;
				Variable variable3;
				switch (num)
				{
				case 2:
					variable2 = VariableFactory.Create((Type)(type));
					((Variable)(variable2)).name = (string)(varName);
					dictionary2 = ((IBlackboard)(blackboard)).variables;
					obj2 = varName;
					variable3 = variable2;
					if (TraceRt.On)
					{
						variable = variable3;
						obj = obj2;
						dictionary = dictionary2;
						num = 1;
						continue;
					}
					goto IL_00fa;
				case 5:
					num = (((IBlackboard)(blackboard)).variables.TryGetValue(varName, out value) ? 4 : 2);
					continue;
				case 1:
					dictionary2 = dictionary;
					obj2 = obj;
					variable3 = variable;
					TraceRt.WS((426547542));
					goto IL_00fa;
				case 4:
					if (!((Variable)(value)).CanConvertTo((Type)(type)))
					{
						return null;
					}
					return value;
				case 0:
					{
						dictionary[(string)obj] = variable;
						((IBlackboard)(blackboard)).TryInvokeOnVariableAdded((Variable)(variable2));
						return variable2;
					}
					IL_00fa:
					variable = variable3;
					obj = obj2;
					dictionary = dictionary2;
					num = 0;
					continue;
				}
				break;
			}
			TraceRt.E0((115460309));
			goto IL_006d;
		}

		public static Variable RemoveVariable(this IBlackboard blackboard, string varName)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_000b;
			}
			goto IL_0055;
			IL_0055:
			num = 3;
			goto IL_000b;
			IL_000b:
			object obj = default;
			Dictionary<string, Variable> dictionary = default;
			Variable value = default;
			while (true)
			{
				Dictionary<string, Variable> dictionary2;
				object obj2;
				switch (num)
				{
				case 4:
					dictionary2 = ((IBlackboard)(blackboard)).variables;
					obj2 = varName;
					if (TraceRt.On)
					{
						obj = obj2;
						dictionary = dictionary2;
						num = 2;
						continue;
					}
					goto IL_00f6;
				case 0:
					dictionary.Remove((string)obj);
					((IBlackboard)(blackboard)).TryInvokeOnVariableRemoved((Variable)(value));
					((Variable)(value)).OnDestroy();
					goto IL_0103;
				case 2:
					dictionary2 = dictionary;
					obj2 = obj;
					TraceRt.WS((ExprUtility.Add((821955505), (-649965427))));
					goto IL_00f6;
				case 3:
					{
						value = null;
						if (((IBlackboard)(blackboard)).variables.TryGetValue(varName, out value))
						{
							num = 4;
							continue;
						}
						goto IL_0103;
					}
					IL_00f6:
					obj = obj2;
					dictionary = dictionary2;
					num = 0;
					continue;
					IL_0103:
					return value;
				}
				break;
			}
			TraceRt.E0((293068901));
			goto IL_0055;
		}

		public static void ClearVariable(this IBlackboard blackboard)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 3;
			goto IL_0008;
			IL_0008:
			Dictionary<string, Variable> dictionary = default;
			while (true)
			{
				Dictionary<string, Variable> dictionary2;
				switch (num)
				{
				case 3:
					dictionary2 = ((IBlackboard)(blackboard)).variables;
					if (TraceRt.On)
					{
						dictionary = dictionary2;
						num = 1;
						continue;
					}
					goto IL_0080;
				case 1:
					dictionary2 = dictionary;
					TraceRt.WS((226127655));
					goto IL_0080;
				case 2:
					{
						dictionary.Clear();
						return;
					}
					IL_0080:
					dictionary = dictionary2;
					num = 2;
					continue;
				}
				break;
			}
			TraceRt.E0((144992656));
			goto IL_0020;
		}

		public static T GetVariableValue<T>(this IBlackboard blackboard, string varName)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((502247935));
			}
			Variable<T> variable = blackboard.GetVariable<T>(varName);
			if (variable == null)
			{
				return default;
			}
			if (variable != null)
			{
				return variable.value;
			}
			try
			{
				return variable.value;
			}
			catch
			{
			}
			return default;
		}

		public static Variable SetVariableValue(this IBlackboard blackboard, string varName, object value)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0065;
			IL_0065:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((IBlackboard)(blackboard)).AddVariable((string)(varName), (value));
				case 0:
				{
					if (!((IBlackboard)(blackboard)).variables.TryGetValue(varName, out var value2))
					{
						goto IL_005d;
					}
					try
					{
						switch (0)
						{
						default:
							((Variable)(value2)).value = (value);
							return value2;
						}
					}
					catch
					{
						return 0 switch
						{
							_ => (Variable)null, 
						};
					}
				}
				}
				break;
				IL_005d:
				num = 2;
			}
			TraceRt.E0((55967584));
			goto IL_0065;
		}

		public static Variable<T> GetVariable<T>(this IBlackboard blackboard, string varName)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((115619476));
			}
			return (Variable<T>)((IBlackboard)(blackboard)).GetVariable((string)(varName), (Type)(typeof(T)));
		}

		public static Variable GetVariable(this IBlackboard blackboard, string varName, Type ofType = null)
		{
			int num;
			if (TraceRt.On)
			{
				num = 6;
				goto IL_000b;
			}
			goto IL_006b;
			IL_006b:
			num = 5;
			goto IL_000b;
			IL_000b:
			Variable value = default;
			while (true)
			{
				switch (num)
				{
				case 7:
				{
					Variable variable = ((IBlackboard)(((IBlackboard)(blackboard)).parent)).GetVariable((string)(varName), (Type)(ofType));
					if (variable != null)
					{
						return variable;
					}
					goto IL_013c;
				}
				case 2:
					if (!((Variable)(value)).CanConvertTo((Type)(ofType)))
					{
						goto IL_0033;
					}
					goto IL_00e8;
				case 3:
					if (((IBlackboard)(blackboard)).variables.TryGetValue(varName, out value))
					{
						num = 0;
						continue;
					}
					goto IL_0033;
				case 1:
					if (!(ofType == typeof(object)))
					{
						num = 2;
						continue;
					}
					goto IL_00e8;
				case 0:
					if (!(ofType == null))
					{
						num = 1;
						continue;
					}
					goto IL_00e8;
				case 5:
					if (((IBlackboard)(blackboard)).variables != null && varName != null)
					{
						num = 3;
						continue;
					}
					goto IL_0033;
				case 4:
					{
						if (((IBlackboard)(blackboard)).parent != null)
						{
							num = 7;
							continue;
						}
						goto IL_013c;
					}
					IL_013c:
					return null;
					IL_00e8:
					return value;
					IL_0033:
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((2145689367 ^ 0x64297023));
			goto IL_006b;
		}

		public static Variable GetVariableByID(this IBlackboard blackboard, string ID)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0009;
			}
			goto IL_001e;
			IL_001e:
			num = 2;
			goto IL_0009;
			IL_0009:
			KeyValuePair<string, Variable> current = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((IBlackboard)(blackboard)).variables != null && ID != null)
					{
						goto IL_0030;
					}
					goto IL_0167;
				case 1:
					{
						Dictionary<string, Variable>.Enumerator enumerator = ((IBlackboard)(blackboard)).variables.GetEnumerator();
						try
						{
							while (true)
							{
								IL_00f2:
								num = 1;
								while (true)
								{
									switch (num)
									{
									case 1:
										if (!enumerator.MoveNext())
										{
											goto end_IL_008e;
										}
										num = 0;
										continue;
									case 2:
										return current.Value;
									}
									current = enumerator.Current;
									if (((Variable)(current.Value)).ID == ID)
									{
										num = 2;
										continue;
									}
									goto IL_00f2;
									continue;
									end_IL_008e:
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
						goto IL_0167;
					}
					IL_0167:
					num = 0;
					while (true)
					{
						switch (num)
						{
						case 1:
						{
							Variable variable = ((IBlackboard)(((IBlackboard)(blackboard)).parent)).GetVariableByID((string)(ID));
							if (variable != null)
							{
								return variable;
							}
							break;
						}
						default:
							if (((IBlackboard)(blackboard)).parent != null)
							{
								goto IL_015e;
							}
							break;
						}
						break;
						IL_015e:
						num = 1;
					}
					return null;
				}
				break;
				IL_0030:
				num = 1;
			}
			TraceRt.E0((0x74502BEC ^ 1986532671));
			goto IL_001e;
		}

		[IteratorStateMachine(typeof(<GetVariables>d__14))]
		public static IEnumerable<Variable> GetVariables(this IBlackboard blackboard, Type ofType = null)
		{
			return new <GetVariables>d__14(-2)
			{
				<>3__blackboard = blackboard,
				<>3__ofType = ofType
			};
		}

		public static Variable ChangeVariableType(this IBlackboard blackboard, Variable target, Type newType)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_000b;
			}
			goto IL_00db;
			IL_00db:
			num = 2;
			goto IL_000b;
			IL_000b:
			Variable variable2 = default;
			Variable variable = default;
			object obj = default;
			Dictionary<string, Variable> dictionary = default;
			while (true)
			{
				Dictionary<string, Variable> dictionary2;
				object obj2;
				Variable variable3;
				switch (num)
				{
				case 2:
				{
					Type typeFromHandle = typeof(Variable<>);
					Type[] array = new Type[ExprUtility.Xor((-2097817526), (-2097817525))];
					array[ExprUtility.Multiply((-1691519837), (0))] = newType;
					Type type = ((Type)(typeFromHandle)).RTMakeGenericType((array));
					object[] array2 = new object[2];
					array2[0] = ((Variable)(target)).name;
					array2[1] = ((Variable)(target)).ID;
					variable2 = (Variable)Activator.CreateInstance(type, array2);
					dictionary2 = ((IBlackboard)(blackboard)).variables;
					obj2 = ((Variable)(target)).name;
					variable3 = variable2;
					if (TraceRt.On)
					{
						variable = variable3;
						obj = obj2;
						dictionary = dictionary2;
						num = 1;
						continue;
					}
					goto IL_0133;
				}
				case 1:
					dictionary2 = dictionary;
					obj2 = obj;
					variable3 = variable;
					TraceRt.WS((ExprUtility.Add((-402663610), (426772311))));
					goto IL_0133;
				case 3:
					{
						dictionary[(string)obj] = variable;
						((IBlackboard)(blackboard)).TryInvokeOnVariableAdded((Variable)(variable2));
						return variable2;
					}
					IL_0133:
					variable = variable3;
					obj = obj2;
					dictionary = dictionary2;
					num = 3;
					continue;
				}
				break;
			}
			TraceRt.E0((352285169));
			goto IL_00db;
		}

		public static void OverwriteFrom(this IBlackboard blackboard, IBlackboard sourceBlackboard, bool removeMissingVariables = true)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0009;
			}
			goto IL_001e;
			IL_001e:
			num = 0;
			goto IL_0009;
			IL_0009:
			KeyValuePair<string, Variable> current = default;
			Dictionary<string, Variable> dictionary = default;
			object obj = default;
			string current2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (sourceBlackboard != null)
					{
						goto IL_0060;
					}
					return;
				case 2:
				{
					Dictionary<string, Variable>.Enumerator enumerator = ((IBlackboard)(sourceBlackboard)).variables.GetEnumerator();
					try
					{
						while (true)
						{
							IL_00fe:
							num = 2;
							while (true)
							{
								switch (num)
								{
								default:
									current = enumerator.Current;
									num = ((!((IBlackboard)(blackboard)).variables.ContainsKey(current.Key)) ? 3 : 1);
									continue;
								case 3:
									((Variable)(current.Value)).CopyTo((IBlackboard)(blackboard));
									break;
								case 2:
									if (!enumerator.MoveNext())
									{
										goto end_IL_0087;
									}
									num = 0;
									continue;
								case 1:
									((IBlackboard)(blackboard)).SetVariableValue((string)(current.Key), (((Variable)(current.Value)).value));
									break;
								}
								goto IL_00fe;
								continue;
								end_IL_0087:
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
					if (!removeMissingVariables)
					{
						return;
					}
					switch (0)
					{
					default:
					{
						List<string>.Enumerator enumerator2 = new List<string>(((IBlackboard)(blackboard)).variables.Keys).GetEnumerator();
						try
						{
							while (true)
							{
								num = 0;
								while (true)
								{
									Dictionary<string, Variable> dictionary2;
									object obj2;
									switch (num)
									{
									case 3:
										dictionary2 = dictionary;
										obj2 = obj;
										TraceRt.WS((ExprUtility.Multiply((324022645), (-528095334))));
										goto IL_0261;
									case 2:
										dictionary.Remove((string)obj);
										break;
									case 1:
										dictionary2 = ((IBlackboard)(blackboard)).variables;
										obj2 = current2;
										if (TraceRt.On)
										{
											obj = obj2;
											dictionary = dictionary2;
											num = 3;
											continue;
										}
										goto IL_0261;
									case 0:
										if (enumerator2.MoveNext())
										{
											num = 4;
											continue;
										}
										return;
									default:
										{
											current2 = enumerator2.Current;
											if (!((IBlackboard)(sourceBlackboard)).variables.ContainsKey(current2))
											{
												num = 1;
												continue;
											}
											break;
										}
										IL_0261:
										obj = obj2;
										dictionary = dictionary2;
										num = 2;
										continue;
									}
									break;
								}
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					}
				}
				}
				break;
				IL_0060:
				num = 2;
			}
			TraceRt.E1((ExprUtility.Multiply((-662046371), (-1099532654))), (removeMissingVariables ? 1 : 0));
			goto IL_001e;
		}

		public static void OverwriteFromWithHead(this IBlackboard blackboard, IBlackboard sourceBlackboard, string head)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 0;
			goto IL_0008;
			IL_0008:
			KeyValuePair<string, Variable> current = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (sourceBlackboard != null)
					{
						goto IL_004b;
					}
					return;
				case 1:
				{
					Dictionary<string, Variable>.Enumerator enumerator = ((IBlackboard)(sourceBlackboard)).variables.GetEnumerator();
					try
					{
						while (true)
						{
							num = 2;
							while (true)
							{
								switch (num)
								{
								case 0:
									num = ((!((IBlackboard)(blackboard)).variables.ContainsKey(current.Key)) ? 1 : 4);
									continue;
								case 4:
									((IBlackboard)(blackboard)).SetVariableValue((string)(current.Key), (((Variable)(current.Value)).value));
									break;
								case 2:
									if (enumerator.MoveNext())
									{
										num = 3;
										continue;
									}
									return;
								case 1:
									((Variable)(current.Value)).CopyTo((IBlackboard)(blackboard));
									break;
								default:
									current = enumerator.Current;
									if (current.Key.StartsWith(head, (StringComparison)5))
									{
										num = 0;
										continue;
									}
									break;
								}
								break;
							}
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
				}
				}
				break;
				IL_004b:
				num = 1;
			}
			TraceRt.E0((0x220186 ^ 419671131));
			goto IL_001c;
		}
	}
}
