namespace Cfg.Taskconf
{
	public sealed class TaskCondition_ScriptSettleCellBoxStar : IMessage<TaskCondition_ScriptSettleCellBoxStar>, IMessage, IEquatable<TaskCondition_ScriptSettleCellBoxStar>, IDeepCloneable<TaskCondition_ScriptSettleCellBoxStar>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_ScriptSettleCellBoxStar> _parser = new MessageParser<TaskCondition_ScriptSettleCellBoxStar>(() => new TaskCondition_ScriptSettleCellBoxStar());

		private UnknownFieldSet _unknownFields;

		public const int NumFieldNumber = 1;

		private int num_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_ScriptSettleCellBoxStar> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[ExprUtility.Xor((537900291), (537900387))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_ScriptSettleCellBoxStar.Descriptor;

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
		public TaskCondition_ScriptSettleCellBoxStar()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_ScriptSettleCellBoxStar(TaskCondition_ScriptSettleCellBoxStar other)
			: this()
		{
			num_ = other.num_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_ScriptSettleCellBoxStar Clone()
		{
			return new TaskCondition_ScriptSettleCellBoxStar(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_ScriptSettleCellBoxStar)(this)).Equals((TaskCondition_ScriptSettleCellBoxStar)(other as TaskCondition_ScriptSettleCellBoxStar));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_ScriptSettleCellBoxStar other)
		{
			int num = ((other != null) ? 5 : 4);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((((TaskCondition_ScriptSettleCellBoxStar)(this)).Num == ((TaskCondition_ScriptSettleCellBoxStar)(other)).Num) ? 2 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
					num = ((other == this) ? 3 : 0);
					break;
				case 3:
					return (byte)(1) != 0;
				case 1:
					return (byte)(0) != 0;
				case 2:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((TaskCondition_ScriptSettleCellBoxStar)(this)).Num != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0083;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 3:
					{
						num2 ^= ((TaskCondition_ScriptSettleCellBoxStar)(this)).Num.GetHashCode();
						goto IL_0083;
					}
					IL_0083:
					num = 1;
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
						goto __obf_state_218_default;
			__obf_state_218_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_ScriptSettleCellBoxStar)(this)).Num));
				goto IL_008d;
			__obf_state_218_default:
				if (((TaskCondition_ScriptSettleCellBoxStar)(this)).Num != 0)
				{
					goto __obf_state_218_3;
				}
				goto IL_008d;
			__obf_state_218_0:
				if (_unknownFields != null)
				{
					goto __obf_state_218_1;
				}
				return;
			__obf_state_218_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_008d:
				goto __obf_state_218_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 2;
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
				default:
					num2 = 0;
					if (((TaskCondition_ScriptSettleCellBoxStar)(this)).Num != 0)
					{
						num = 3;
						continue;
					}
					goto IL_002b;
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((TaskCondition_ScriptSettleCellBoxStar)(this)).Num));
					goto IL_002b;
				case 1:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_002b:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_ScriptSettleCellBoxStar other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_219_default;
			__obf_state_219_default:
				if (((TaskCondition_ScriptSettleCellBoxStar)(other)).Num != 0)
				{
					goto __obf_state_219_2;
				}
				goto IL_001c;
			__obf_state_219_2:
				((TaskCondition_ScriptSettleCellBoxStar)(this)).Num = (((TaskCondition_ScriptSettleCellBoxStar)(other)).Num);
				goto IL_001c;
			__obf_state_219_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_001c:
				goto __obf_state_219_1;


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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((TaskCondition_ScriptSettleCellBoxStar)(this)).Num = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 1 : 2);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					}
					break;
				}
			}
		}
	}
}
