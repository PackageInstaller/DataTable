namespace Cfg.Taskconf
{
	public sealed class TaskCondition_EquipAssist : IMessage<TaskCondition_EquipAssist>, IMessage, IEquatable<TaskCondition_EquipAssist>, IDeepCloneable<TaskCondition_EquipAssist>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_EquipAssist> _parser = new MessageParser<TaskCondition_EquipAssist>(() => new TaskCondition_EquipAssist());

		private UnknownFieldSet _unknownFields;

		public const int NumFieldNumber = 1;

		private int num_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_EquipAssist> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[93];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_EquipAssist.Descriptor;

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
		public TaskCondition_EquipAssist()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_EquipAssist(TaskCondition_EquipAssist other)
			: this()
		{
			num_ = other.num_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_EquipAssist Clone()
		{
			return new TaskCondition_EquipAssist(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_EquipAssist)(this)).Equals((TaskCondition_EquipAssist)(other as TaskCondition_EquipAssist));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_EquipAssist other)
		{
			int num = ((other != null) ? 2 : 5);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((((TaskCondition_EquipAssist)(this)).Num == ((TaskCondition_EquipAssist)(other)).Num) ? 0 : 3);
					break;
				case 2:
					num = ((other == this) ? 1 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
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
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 1:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					num2 ^= ((TaskCondition_EquipAssist)(this)).Num.GetHashCode();
					goto IL_001e;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (((TaskCondition_EquipAssist)(this)).Num != 0)
						{
							num = 2;
							continue;
						}
						goto IL_001e;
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
						goto __obf_state_212_default;
			__obf_state_212_2:
				if (_unknownFields != null)
				{
					goto __obf_state_212_3;
				}
				return;
			__obf_state_212_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_EquipAssist)(this)).Num));
				goto IL_0026;
			__obf_state_212_default:
				if (((TaskCondition_EquipAssist)(this)).Num != 0)
				{
					goto __obf_state_212_1;
				}
				goto IL_0026;
			__obf_state_212_3:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0026:
				goto __obf_state_212_2;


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
				case 3:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 1:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((TaskCondition_EquipAssist)(this)).Num))))));
					goto IL_009f;
				default:
					num2 = 0;
					if (((TaskCondition_EquipAssist)(this)).Num != 0)
					{
						num = 1;
						continue;
					}
					goto IL_009f;
				case 0:
					{
						if (_unknownFields != null)
						{
							num = 3;
							continue;
						}
						break;
					}
					IL_009f:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_EquipAssist other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_213_default;
			__obf_state_213_0:
				((TaskCondition_EquipAssist)(this)).Num = (((TaskCondition_EquipAssist)(other)).Num);
				goto IL_001c;
			__obf_state_213_default:
				if (((TaskCondition_EquipAssist)(other)).Num != 0)
				{
					goto __obf_state_213_0;
				}
				goto IL_001c;
			__obf_state_213_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_001c:
				goto __obf_state_213_1;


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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					default:
						num = ((num2 == (uint)8) ? 3 : 1);
						continue;
					case 3:
						((TaskCondition_EquipAssist)(this)).Num = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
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
