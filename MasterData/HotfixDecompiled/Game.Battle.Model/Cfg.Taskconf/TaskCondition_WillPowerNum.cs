namespace Cfg.Taskconf
{
	public sealed class TaskCondition_WillPowerNum : IMessage<TaskCondition_WillPowerNum>, IMessage, IEquatable<TaskCondition_WillPowerNum>, IDeepCloneable<TaskCondition_WillPowerNum>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_WillPowerNum> _parser = new MessageParser<TaskCondition_WillPowerNum>(() => new TaskCondition_WillPowerNum());

		private UnknownFieldSet _unknownFields;

		public const int NumFieldNumber = 1;

		private int num_;

		public const int ValueFieldNumber = 2;

		private int value_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_WillPowerNum> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[91];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_WillPowerNum.Descriptor;

		[DebuggerNonUserCode]
		public int Num
		{
			get
			{
				return num_;
			}
			set
			{
				num_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Value
		{
			get
			{
				return value_;
			}
			set
			{
				value_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_WillPowerNum()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_WillPowerNum(TaskCondition_WillPowerNum other)
			: this()
		{
			num_ = other.num_;
			value_ = other.value_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_WillPowerNum Clone()
		{
			return new TaskCondition_WillPowerNum(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_WillPowerNum)(this)).Equals((TaskCondition_WillPowerNum)(other as TaskCondition_WillPowerNum));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_WillPowerNum other)
		{
			int num = ((other != null) ? 3 : 4);
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((((TaskCondition_WillPowerNum)(this)).Num != ((TaskCondition_WillPowerNum)(other)).Num) ? 5 : 7);
					break;
				case 7:
					num = ((((TaskCondition_WillPowerNum)(this)).Value == ((TaskCondition_WillPowerNum)(other)).Value) ? 0 : 2);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 3:
					num = ((other == this) ? 1 : 6);
					break;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 2:
					if (((TaskCondition_WillPowerNum)(this)).Value != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00e3;
				case 3:
					num2 = ExprUtility.Xor((num2), (((TaskCondition_WillPowerNum)(this)).Value.GetHashCode()));
					goto IL_00e3;
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((TaskCondition_WillPowerNum)(this)).Num != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00d8;
				case 1:
					{
						num2 ^= ((TaskCondition_WillPowerNum)(this)).Num.GetHashCode();
						goto IL_00d8;
					}
					IL_00e3:
					num = 0;
					continue;
					IL_00d8:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public override string ToString()
		{
			return JsonFormatter.ToDiagnosticString((IMessage)(this));
		}

		[DebuggerNonUserCode]
		public void WriteTo(CodedOutputStream output)
		{
			((CodedOutputStream)(output)).WriteRawMessage((IMessage)(this));
		}

		[DebuggerNonUserCode]
		unsafe void IBufferMessage.InternalWriteTo(ref WriteContext output)
		{
						goto __obf_state_208_default;
			__obf_state_208_5:
				if (((TaskCondition_WillPowerNum)(this)).Value != 0)
				{
					goto __obf_state_208_3;
				}
				goto IL_00cf;
			__obf_state_208_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_WillPowerNum)(this)).Value));
				goto IL_00cf;
			__obf_state_208_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_WillPowerNum)(this)).Num));
				goto IL_00e5;
			__obf_state_208_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_208_default:
				if (((TaskCondition_WillPowerNum)(this)).Num != 0)
				{
					goto __obf_state_208_2;
				}
				goto IL_00e5;
			__obf_state_208_1:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_208_4;
					}
					return;
				}
			IL_00cf:
				goto __obf_state_208_1;
			IL_00e5:
				goto __obf_state_208_5;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_WillPowerNum)(this)).Num));
					goto IL_00fe;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_WillPowerNum)(this)).Value));
					goto IL_0029;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 5:
					if (((TaskCondition_WillPowerNum)(this)).Value != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0029;
				default:
					{
						num2 = 0;
						if (((TaskCondition_WillPowerNum)(this)).Num != 0)
						{
							num = 2;
							continue;
						}
						goto IL_00fe;
					}
					IL_00fe:
					num = 5;
					continue;
					IL_0029:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_WillPowerNum other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_209_default;
			__obf_state_209_4:
				if (((TaskCondition_WillPowerNum)(other)).Value != 0)
				{
					goto __obf_state_209_0;
				}
				goto IL_0024;
			__obf_state_209_0:
				((TaskCondition_WillPowerNum)(this)).Value = (((TaskCondition_WillPowerNum)(other)).Value);
				goto IL_0024;
			__obf_state_209_3:
				((TaskCondition_WillPowerNum)(this)).Num = (((TaskCondition_WillPowerNum)(other)).Num);
				goto IL_0058;
			__obf_state_209_default:
				if (((TaskCondition_WillPowerNum)(other)).Num != 0)
				{
					goto __obf_state_209_3;
				}
				goto IL_0058;
			__obf_state_209_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0024:
				goto __obf_state_209_2;
			IL_0058:
				goto __obf_state_209_4;


		}

		[DebuggerNonUserCode]
		public void MergeFrom(CodedInputStream input)
		{
			((CodedInputStream)(input)).ReadRawMessage((IMessage)(this));
		}

		[DebuggerNonUserCode]
		unsafe void IBufferMessage.InternalMergeFrom(ref ParseContext input)
		{
			uint num2 = default;
			while (true)
			{
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 5:
						num = ((num2 == (uint)16) ? 4 : 2);
						continue;
					case 4:
						((TaskCondition_WillPowerNum)(this)).Value = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((TaskCondition_WillPowerNum)(this)).Num = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 5 : 1);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
