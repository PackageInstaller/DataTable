namespace Cfg.Taskconf
{
	public sealed class TaskCondition_SendStreamerLetter : IMessage<TaskCondition_SendStreamerLetter>, IMessage, IEquatable<TaskCondition_SendStreamerLetter>, IDeepCloneable<TaskCondition_SendStreamerLetter>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_SendStreamerLetter> _parser = new MessageParser<TaskCondition_SendStreamerLetter>(() => new TaskCondition_SendStreamerLetter());

		private UnknownFieldSet _unknownFields;

		public const int IpIDFieldNumber = 1;

		private global::Cfg.IpCharacter.IPCharacterEnum ipID_;

		public const int ItemIDFieldNumber = 2;

		private int itemID_;

		public const int NumFieldNumber = 3;

		private int num_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_SendStreamerLetter> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[80];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_SendStreamerLetter.Descriptor;

		[DebuggerNonUserCode]
		public global::Cfg.IpCharacter.IPCharacterEnum IpID
		{
			get
			{
				return ipID_;
			}
			set
			{
				ipID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ItemID
		{
			get
			{
				return itemID_;
			}
			set
			{
				itemID_ = value;
			}
		}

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
		public TaskCondition_SendStreamerLetter()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_SendStreamerLetter(TaskCondition_SendStreamerLetter other)
			: this()
		{
			ipID_ = other.ipID_;
			itemID_ = other.itemID_;
			num_ = other.num_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_SendStreamerLetter Clone()
		{
			return new TaskCondition_SendStreamerLetter(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_SendStreamerLetter)(this)).Equals((TaskCondition_SendStreamerLetter)(other as TaskCondition_SendStreamerLetter));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_SendStreamerLetter other)
		{
			int num = ((other == null) ? 6 : 4);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((other == this) ? 7 : 3);
					break;
				case 9:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 7:
					return (byte)(1) != 0;
				case 0:
					num = ((((TaskCondition_SendStreamerLetter)(this)).Num != ((TaskCondition_SendStreamerLetter)(other)).Num) ? 8 : 1);
					break;
				case 5:
					num = ((((TaskCondition_SendStreamerLetter)(this)).ItemID != ((TaskCondition_SendStreamerLetter)(other)).ItemID) ? 9 : 0);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((((TaskCondition_SendStreamerLetter)(this)).IpID != ((TaskCondition_SendStreamerLetter)(other)).IpID) ? 2 : 5);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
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
				case 7:
					num2 ^= ((TaskCondition_SendStreamerLetter)(this)).IpID.GetHashCode();
					goto IL_00b3;
				case 6:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 5:
					if (((TaskCondition_SendStreamerLetter)(this)).Num != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00ed;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 4:
					if (((TaskCondition_SendStreamerLetter)(this)).ItemID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_002e;
				default:
					num2 = 1;
					if (((TaskCondition_SendStreamerLetter)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 7;
						continue;
					}
					goto IL_00b3;
				case 2:
					num2 = ExprUtility.Xor((num2), (((TaskCondition_SendStreamerLetter)(this)).ItemID.GetHashCode()));
					goto IL_002e;
				case 1:
					{
						num2 = ExprUtility.Xor((num2), (((TaskCondition_SendStreamerLetter)(this)).Num.GetHashCode()));
						goto IL_00ed;
					}
					IL_00b3:
					num = 4;
					continue;
					IL_002e:
					num = 5;
					continue;
					IL_00ed:
					num = 6;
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
						goto __obf_state_186_default;
			__obf_state_186_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_186_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_SendStreamerLetter)(this)).ItemID));
				goto IL_012c;
			__obf_state_186_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_SendStreamerLetter)(this)).Num));
				goto IL_0047;
			__obf_state_186_3:
				if (((TaskCondition_SendStreamerLetter)(this)).Num != 0)
				{
					goto __obf_state_186_6;
				}
				goto IL_0047;
			__obf_state_186_1:
				if (((TaskCondition_SendStreamerLetter)(this)).ItemID != 0)
				{
					goto __obf_state_186_2;
				}
				goto IL_012c;
			__obf_state_186_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((TaskCondition_SendStreamerLetter)(this)).IpID));
				goto IL_00c7;
			__obf_state_186_0:
				if (_unknownFields != null)
				{
					goto __obf_state_186_4;
				}
				return;
			__obf_state_186_default:
				{
					if (((TaskCondition_SendStreamerLetter)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						goto __obf_state_186_7;
					}
					goto IL_00c7;
				}
			IL_0047:
				goto __obf_state_186_0;
			IL_00c7:
				goto __obf_state_186_1;
			IL_012c:
				goto __obf_state_186_3;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((TaskCondition_SendStreamerLetter)(this)).ItemID))));
					goto IL_009b;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 7:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_SendStreamerLetter)(this)).Num))));
					goto IL_012b;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((TaskCondition_SendStreamerLetter)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 3;
						continue;
					}
					goto IL_0170;
				case 2:
					if (((TaskCondition_SendStreamerLetter)(this)).Num != 0)
					{
						num = 7;
						continue;
					}
					goto IL_012b;
				case 1:
					if (((TaskCondition_SendStreamerLetter)(this)).ItemID != 0)
					{
						num = 6;
						continue;
					}
					goto IL_009b;
				case 3:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((TaskCondition_SendStreamerLetter)(this)).IpID))));
						goto IL_0170;
					}
					IL_009b:
					num = 2;
					continue;
					IL_0170:
					num = 1;
					continue;
					IL_012b:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_SendStreamerLetter other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_187_default;
			__obf_state_187_default:
				if (((TaskCondition_SendStreamerLetter)(other)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_187_2;
				}
				goto IL_00cb;
			__obf_state_187_1:
				if (((TaskCondition_SendStreamerLetter)(other)).ItemID != 0)
				{
					goto __obf_state_187_6;
				}
				goto IL_002c;
			__obf_state_187_6:
				((TaskCondition_SendStreamerLetter)(this)).ItemID = (((TaskCondition_SendStreamerLetter)(other)).ItemID);
				goto IL_002c;
			__obf_state_187_5:
				((TaskCondition_SendStreamerLetter)(this)).Num = (((TaskCondition_SendStreamerLetter)(other)).Num);
				goto IL_0034;
			__obf_state_187_2:
				((TaskCondition_SendStreamerLetter)(this)).IpID = (Cfg.IpCharacter.IPCharacterEnum)((int)((TaskCondition_SendStreamerLetter)(other)).IpID);
				goto IL_00cb;
			__obf_state_187_0:
				if (((TaskCondition_SendStreamerLetter)(other)).Num != 0)
				{
					goto __obf_state_187_5;
				}
				goto IL_0034;
			__obf_state_187_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0034:
				goto __obf_state_187_4;
			IL_00cb:
				goto __obf_state_187_1;
			IL_002c:
				goto __obf_state_187_0;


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
				int num = 7;
				while (true)
				{
					switch (num)
					{
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 6 : 0);
						continue;
					case 1:
						((TaskCondition_SendStreamerLetter)(this)).IpID = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 0:
						((TaskCondition_SendStreamerLetter)(this)).Num = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					default:
						num = ((num2 == (uint)8) ? 1 : 3);
						continue;
					case 4:
						((TaskCondition_SendStreamerLetter)(this)).ItemID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						num = ((num2 != (uint)16) ? 5 : 4);
						continue;
					}
					break;
				}
			}
		}
	}
}
