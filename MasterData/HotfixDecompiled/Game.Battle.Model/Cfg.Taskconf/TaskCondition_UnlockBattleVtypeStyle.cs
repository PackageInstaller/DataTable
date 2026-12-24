namespace Cfg.Taskconf
{
	public sealed class TaskCondition_UnlockBattleVtypeStyle : IMessage<TaskCondition_UnlockBattleVtypeStyle>, IMessage, IEquatable<TaskCondition_UnlockBattleVtypeStyle>, IDeepCloneable<TaskCondition_UnlockBattleVtypeStyle>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_UnlockBattleVtypeStyle> _parser = new MessageParser<TaskCondition_UnlockBattleVtypeStyle>(() => new TaskCondition_UnlockBattleVtypeStyle());

		private UnknownFieldSet _unknownFields;

		public const int NumFieldNumber = 1;

		private int num_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_UnlockBattleVtypeStyle> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[95];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_UnlockBattleVtypeStyle.Descriptor;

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
		public TaskCondition_UnlockBattleVtypeStyle()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_UnlockBattleVtypeStyle(TaskCondition_UnlockBattleVtypeStyle other)
			: this()
		{
			num_ = other.num_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_UnlockBattleVtypeStyle Clone()
		{
			return new TaskCondition_UnlockBattleVtypeStyle(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_UnlockBattleVtypeStyle)(this)).Equals((TaskCondition_UnlockBattleVtypeStyle)(other as TaskCondition_UnlockBattleVtypeStyle));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_UnlockBattleVtypeStyle other)
		{
			int num = ((other == null) ? 4 : 2);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((other != this) ? 0 : 3);
					break;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					num = ((((TaskCondition_UnlockBattleVtypeStyle)(this)).Num == ((TaskCondition_UnlockBattleVtypeStyle)(other)).Num) ? 5 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 5:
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
				case 1:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((TaskCondition_UnlockBattleVtypeStyle)(this)).Num != 0)
					{
						num = 2;
						continue;
					}
					goto IL_001e;
				case 2:
					num2 ^= ((TaskCondition_UnlockBattleVtypeStyle)(this)).Num.GetHashCode();
					goto IL_001e;
				case 3:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_001e:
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
						goto __obf_state_216_default;
			__obf_state_216_default:
				if (((TaskCondition_UnlockBattleVtypeStyle)(this)).Num != 0)
				{
					goto __obf_state_216_1;
				}
				goto IL_0026;
			__obf_state_216_2:
				if (_unknownFields != null)
				{
					goto __obf_state_216_3;
				}
				return;
			__obf_state_216_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_216_1:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_UnlockBattleVtypeStyle)(this)).Num));
					goto IL_0026;
				}
			IL_0026:
				goto __obf_state_216_2;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((TaskCondition_UnlockBattleVtypeStyle)(this)).Num != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0098;
				case 2:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_UnlockBattleVtypeStyle)(this)).Num))));
						goto IL_0098;
					}
					IL_0098:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_UnlockBattleVtypeStyle other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_217_default;
			__obf_state_217_default:
				if (((TaskCondition_UnlockBattleVtypeStyle)(other)).Num != 0)
				{
					goto __obf_state_217_2;
				}
				goto IL_001c;
			__obf_state_217_2:
				((TaskCondition_UnlockBattleVtypeStyle)(this)).Num = (((TaskCondition_UnlockBattleVtypeStyle)(other)).Num);
				goto IL_001c;
			__obf_state_217_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_001c:
				goto __obf_state_217_1;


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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 3:
						((TaskCondition_UnlockBattleVtypeStyle)(this)).Num = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					default:
						num = ((num2 != (uint)8) ? 2 : 3);
						continue;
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
