namespace Cfg.Taskconf
{
	public sealed class TaskCondition_ActLoginDay : IMessage<TaskCondition_ActLoginDay>, IMessage, IEquatable<TaskCondition_ActLoginDay>, IDeepCloneable<TaskCondition_ActLoginDay>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_ActLoginDay> _parser = new MessageParser<TaskCondition_ActLoginDay>(() => new TaskCondition_ActLoginDay());

		private UnknownFieldSet _unknownFields;

		public const int CntFieldNumber = 1;

		private int cnt_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_ActLoginDay> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[0x21E7AF9D ^ 568831959];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_ActLoginDay.Descriptor;

		[DebuggerNonUserCode]
		public int Cnt
		{
			get
			{
				return cnt_;
			}
			set
			{
				cnt_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_ActLoginDay()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_ActLoginDay(TaskCondition_ActLoginDay other)
			: this()
		{
			cnt_ = other.cnt_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_ActLoginDay Clone()
		{
			return new TaskCondition_ActLoginDay(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_ActLoginDay)(this)).Equals((TaskCondition_ActLoginDay)(other as TaskCondition_ActLoginDay));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_ActLoginDay other)
		{
			int num = ((other != null) ? 0 : 1);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				case 0:
					num = ((other != this) ? 5 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
					num = ((((TaskCondition_ActLoginDay)(this)).Cnt == ((TaskCondition_ActLoginDay)(other)).Cnt) ? 2 : 4);
					break;
				case 3:
					return (byte)(1) != 0;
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
				case 3:
					num2 ^= ((TaskCondition_ActLoginDay)(this)).Cnt.GetHashCode();
					goto IL_001e;
				default:
					num2 = 1;
					if (((TaskCondition_ActLoginDay)(this)).Cnt != 0)
					{
						num = 3;
						continue;
					}
					goto IL_001e;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					{
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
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
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					return;
				default:
					if (((TaskCondition_ActLoginDay)(this)).Cnt != 0)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_ActLoginDay)(this)).Cnt));
					break;
				}
				num = 1;
			}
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
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((TaskCondition_ActLoginDay)(this)).Cnt != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00a2;
				case 3:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_ActLoginDay)(this)).Cnt))));
					goto IL_00a2;
				case 1:
					{
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_00a2:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_ActLoginDay other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_176_default;
			__obf_state_176_default:
				if (((TaskCondition_ActLoginDay)(other)).Cnt != 0)
				{
					goto __obf_state_176_1;
				}
				goto IL_001c;
			__obf_state_176_1:
				((TaskCondition_ActLoginDay)(this)).Cnt = (((TaskCondition_ActLoginDay)(other)).Cnt);
				goto IL_001c;
			__obf_state_176_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_001c:
				goto __obf_state_176_0;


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
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					default:
						num = ((num2 != (uint)8) ? 2 : 1);
						continue;
					case 1:
						((TaskCondition_ActLoginDay)(this)).Cnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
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
