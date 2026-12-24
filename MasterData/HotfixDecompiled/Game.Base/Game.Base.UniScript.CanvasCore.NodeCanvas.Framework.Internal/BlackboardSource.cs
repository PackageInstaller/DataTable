namespace Game.Base.UniScript.CanvasCore.NodeCanvas.Framework.Internal
{
	[Serializable]
	[MemoryPackable(GenerateType.Object)]
	public class BlackboardSource : IBlackboard, IMemoryPackable<BlackboardSource>, IMemoryPackFormatterRegister
	{
		[Preserve]
		private sealed class BlackboardSourceFormatter : MemoryPackFormatter<BlackboardSource>
		{
			[Preserve]
			public override void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref BlackboardSource value)
			{
				BlackboardSource.Serialize(ref writer, ref value);
			}

			[Preserve]
			public unsafe override void Deserialize(ref MemoryPackReader reader, ref BlackboardSource value)
			{
				BlackboardSource.Deserialize(ref *(MemoryPackReader*)((UIntPtr)Unsafe.AsPointer(ref reader)), ref *(BlackboardSource?*)((UIntPtr)Unsafe.AsPointer(ref value)));
			}
		}

		[fsSerializeAs("_variables")]
		[MemoryPackOrder(0)]
		[MemoryPackInclude]
		internal Dictionary<string, Variable> _variables = new Dictionary<string, Variable>(StringComparer.Ordinal);

		[CompilerGenerated]
		private Action<Variable> m_onVariableAdded;

		[CompilerGenerated]
		private Action<Variable> m_onVariableRemoved;

		public string identifier => "Graph";

		public Dictionary<string, Variable> variables
		{
			get
			{
				return _variables;
			}
			set
			{
				int num;
				if (TraceRt.On)
				{
					num = 2;
					goto IL_0008;
				}
				goto IL_004e;
				IL_004e:
				num = 0;
				goto IL_0008;
				IL_0008:
				Dictionary<string, Variable> dictionary = default;
				BlackboardSource blackboardSource = default;
				while (true)
				{
					BlackboardSource blackboardSource2;
					Dictionary<string, Variable> dictionary2;
					switch (num)
					{
					case 0:
						blackboardSource2 = this;
						dictionary2 = value;
						if (TraceRt.On)
						{
							dictionary = dictionary2;
							blackboardSource = blackboardSource2;
							num = 3;
							continue;
						}
						goto IL_0074;
					case 3:
						blackboardSource2 = blackboardSource;
						dictionary2 = dictionary;
						TraceRt.WO((dictionary2), (504568106));
						goto IL_0074;
					case 1:
						{
							blackboardSource._variables = dictionary;
							return;
						}
						IL_0074:
						dictionary = dictionary2;
						blackboardSource = blackboardSource2;
						num = 1;
						continue;
					}
					break;
				}
				TraceRt.E0((331659373));
				goto IL_004e;
			}
		}

		public IBlackboard parent
		{
			get;
			[CompilerGenerated]
			set
			{
				int num = 2;
				IBlackboard blackboard = default;
				BlackboardSource blackboardSource = default;
				while (true)
				{
					BlackboardSource blackboardSource2;
					IBlackboard blackboard2;
					switch (num)
					{
					default:
						blackboardSource2 = this;
						blackboard2 = value;
						if (TraceRt.On)
						{
							blackboard = blackboard2;
							blackboardSource = blackboardSource2;
							num = 1;
							break;
						}
						goto IL_0051;
					case 1:
						blackboardSource2 = blackboardSource;
						blackboard2 = blackboard;
						TraceRt.WO((blackboard2), (478981685));
						goto IL_0051;
					case 0:
						{
							blackboardSource.<parent>k__BackingField = blackboard;
							return;
						}
						IL_0051:
						blackboard = blackboard2;
						blackboardSource = blackboardSource2;
						num = 0;
						break;
					}
				}
			}
		}

		string IBlackboard.independantVariablesFieldName => null;

		public event Action<Variable> onVariableAdded
		{
			[CompilerGenerated]
			add
			{
				int num = 0;
				Action<Variable> action = default;
				while (true)
				{
					switch (num)
					{
					case 1:
					{
						Action<Variable> action2 = action;
						Action<Variable> value2 = (Action<Variable>)Delegate.Combine(action2, value);
						action = Interlocked.CompareExchange(ref this.m_onVariableAdded, value2, action2);
						if ((object)action == action2)
						{
							return;
						}
						break;
					}
					default:
						action = this.m_onVariableAdded;
						break;
					}
					num = 1;
				}
			}
			[CompilerGenerated]
			remove
			{
				int num = 1;
				Action<Variable> action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						action2 = this.m_onVariableAdded;
						break;
					case 0:
					{
						Action<Variable> action = action2;
						Action<Variable> value2 = (Action<Variable>)Delegate.Remove(action, value);
						action2 = Interlocked.CompareExchange(ref this.m_onVariableAdded, value2, action);
						if ((object)action2 == action)
						{
							return;
						}
						break;
					}
					}
					num = 0;
				}
			}
		}

		public event Action<Variable> onVariableRemoved
		{
			[CompilerGenerated]
			add
			{
				int num = 0;
				Action<Variable> action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						action2 = this.m_onVariableRemoved;
						break;
					case 1:
					{
						Action<Variable> action = action2;
						Action<Variable> value2 = (Action<Variable>)Delegate.Combine(action, value);
						action2 = Interlocked.CompareExchange(ref this.m_onVariableRemoved, value2, action);
						if ((object)action2 == action)
						{
							return;
						}
						break;
					}
					}
					num = 1;
				}
			}
			[CompilerGenerated]
			remove
			{
				int num = 1;
				Action<Variable> action = default;
				while (true)
				{
					switch (num)
					{
					case 0:
					{
						Action<Variable> action2 = action;
						Action<Variable> value2 = (Action<Variable>)Delegate.Remove(action2, value);
						action = Interlocked.CompareExchange(ref this.m_onVariableRemoved, value2, action2);
						if ((object)action == action2)
						{
							return;
						}
						break;
					}
					default:
						action = this.m_onVariableRemoved;
						break;
					}
					num = 0;
				}
			}
		}

		void IBlackboard.TryInvokeOnVariableAdded(Variable variable)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0057;
			IL_0057:
			num = 0;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 0:
					if (this.m_onVariableAdded != null)
					{
						goto IL_003e;
					}
					return;
				case 1:
					this.m_onVariableAdded(variable);
					return;
				}
				break;
				IL_003e:
				num = 1;
			}
			TraceRt.E0((306214793));
			goto IL_0057;
		}

		void IBlackboard.TryInvokeOnVariableRemoved(Variable variable)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0047;
			IL_0047:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 2:
					if (this.m_onVariableRemoved != null)
					{
						goto IL_004f;
					}
					return;
				case 0:
					this.m_onVariableRemoved(variable);
					return;
				}
				break;
				IL_004f:
				num = 0;
			}
			TraceRt.E0((23193323));
			goto IL_0047;
		}

		public override string ToString()
		{
			return ((BlackboardSource)(this)).identifier;
		}

		static BlackboardSource()
		{
			BlackboardSource.RegisterFormatter();
		}

		[Preserve]
		public static void RegisterFormatter()
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 5:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<Dictionary<string, Variable>>)(new DictionaryFormatter<string, Variable>()));
					return;
				case 0:
					if (!MemoryPackFormatterProvider.IsRegistered<Dictionary<string, Variable>>())
					{
						num = 5;
						continue;
					}
					return;
				case 1:
					MemoryPackFormatterProvider.Register((MemoryPackFormatter<BlackboardSource[]>)(new ArrayFormatter<BlackboardSource>()));
					goto IL_007f;
				default:
					if (!MemoryPackFormatterProvider.IsRegistered<BlackboardSource>())
					{
						num = 4;
						continue;
					}
					break;
				case 3:
					if (!MemoryPackFormatterProvider.IsRegistered<BlackboardSource[]>())
					{
						num = 1;
						continue;
					}
					goto IL_007f;
				case 4:
					{
						MemoryPackFormatterProvider.Register((MemoryPackFormatter<BlackboardSource>)(new BlackboardSourceFormatter()));
						break;
					}
					IL_007f:
					num = 0;
					continue;
				}
				num = 3;
			}
		}

		[Preserve]
		public static void Serialize<TBufferWriter>(ref MemoryPackWriter<TBufferWriter> writer, ref BlackboardSource? value) where TBufferWriter : class, IBufferWriter<byte>
		{
			if (value == null)
			{
				writer.WriteNullObjectHeader();
				return;
			}
			byte memberCount = (byte)(MemoryPackSerializer.release ? (1) : (1));
			writer.WriteObjectHeader(memberCount);
			writer.WriteValue(in value._variables);
		}

		[Preserve]
		public unsafe static void Deserialize(ref MemoryPackReader reader, ref BlackboardSource? value)
		{
			int num = 18;
			Dictionary<string, Variable> dictionary = default;
			byte b2 = default;
			byte b = default;
			int num2 = default;
			while (true)
			{
				int num3;
				switch (num)
				{
				case 1:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, Variable>?*)((UIntPtr)(&dictionary)));
					if (b2 != (1))
					{
					}
					goto IL_015c;
				case 8:
					num = ((value != null) ? 14 : 13);
					break;
				case 13:
					dictionary = null;
					goto IL_00ce;
				case 10:
					num = ((value != null) ? 16 : 7);
					break;
				case 17:
					value = new BlackboardSource();
					num = ((!MemoryPackSerializer.release) ? 4 : 15);
					break;
				case 19:
					num = ((b2 > b) ? 20 : 8);
					break;
				case 5:
					if (value == null)
					{
						goto IL_026d;
					}
					goto IL_028c;
				case 0:
					num3 = 1;
					goto IL_02e4;
				case 15:
					if ((1) <= b2)
					{
						num = 11;
						break;
					}
					return;
				case 2:
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, Variable>?*)((UIntPtr)(&dictionary)));
					ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_015c;
				case 21:
					value = null;
					return;
				case 6:
					value._variables = dictionary;
					return;
				case 3:
					value._variables = dictionary;
					return;
				case 14:
					dictionary = value._variables;
					goto IL_00ce;
				case 7:
					dictionary = ((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue<Dictionary<string, Variable>>();
					goto IL_026d;
				case 12:
					num3 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_02e4;
				case 16:
					dictionary = value._variables;
					((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->ReadValue(ref *(Dictionary<string, Variable>?*)((UIntPtr)(&dictionary)));
					goto IL_028c;
				case 4:
					if (ExprUtility.Xor((-2097817526), (-2097817525)) <= b2)
					{
						num = 6;
						break;
					}
					return;
				default:
					if (((MemoryPackReader*)((nint)Unsafe.AsPointer(ref reader)))->TryReadObjectHeader(out *(byte*)((UIntPtr)(&b2))))
					{
						num = (MemoryPackSerializer.release ? 12 : 0);
					}
					else
					{
						num = 21;
					}
					break;
				case 9:
					b = (byte)num2;
					num = ((b2 == b) ? 10 : 19);
					break;
				case 20:
					MemoryPackSerializationException.ThrowInvalidPropertyCount((Type)(typeof(BlackboardSource)), ((b)), ((b2)));
					return;
				case 11:
					{
						value._variables = dictionary;
						return;
					}
					IL_015c:
					num = 5;
					break;
					IL_00ce:
					if (b2 != 0)
					{
						num = ((!MemoryPackSerializer.release) ? 1 : 2);
						break;
					}
					goto IL_015c;
					IL_02e4:
					num2 = num3;
					num = 9;
					break;
					IL_028c:
					num = 3;
					break;
					IL_026d:
					num = 17;
					break;
				}
			}
		}
	}
}
