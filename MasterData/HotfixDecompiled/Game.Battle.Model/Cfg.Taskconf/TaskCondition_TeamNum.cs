namespace Cfg.Taskconf
{
	public sealed class TaskCondition_TeamNum : IMessage<TaskCondition_TeamNum>, IMessage, IEquatable<TaskCondition_TeamNum>, IDeepCloneable<TaskCondition_TeamNum>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_TeamNum> _parser = new MessageParser<TaskCondition_TeamNum>(() => new TaskCondition_TeamNum());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIDFieldNumber = 1;

		private int scriptID_;

		public const int AttributeTypeFieldNumber = 2;

		private int attributeType_;

		public const int AttributeValueFieldNumber = 3;

		private int attributeValue_;

		public const int TeamFinialNumbersFieldNumber = 4;

		private int teamFinialNumbers_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_TeamNum> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[ExprUtility.Add((982239153), (-982239091))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_TeamNum.Descriptor;

		[DebuggerNonUserCode]
		public int ScriptID
		{
			get
			{
				return scriptID_;
			}
			set
			{
				scriptID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int AttributeType
		{
			get
			{
				return attributeType_;
			}
			set
			{
				attributeType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int AttributeValue
		{
			get
			{
				return attributeValue_;
			}
			set
			{
				attributeValue_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TeamFinialNumbers
		{
			get
			{
				return teamFinialNumbers_;
			}
			set
			{
				teamFinialNumbers_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TaskCondition_TeamNum()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_TeamNum(TaskCondition_TeamNum other)
			: this()
		{
			scriptID_ = other.scriptID_;
			attributeType_ = other.attributeType_;
			attributeValue_ = other.attributeValue_;
			teamFinialNumbers_ = other.teamFinialNumbers_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_TeamNum Clone()
		{
			return new TaskCondition_TeamNum(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_TeamNum)(this)).Equals((TaskCondition_TeamNum)(other as TaskCondition_TeamNum));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_TeamNum other)
		{
			int num = ((other != null) ? 7 : 11);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				case 0:
					num = ((((TaskCondition_TeamNum)(this)).ScriptID != ((TaskCondition_TeamNum)(other)).ScriptID) ? 4 : 1);
					break;
				case 2:
					num = ((((TaskCondition_TeamNum)(this)).TeamFinialNumbers == ((TaskCondition_TeamNum)(other)).TeamFinialNumbers) ? 9 : 3);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					return (byte)(1) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((((TaskCondition_TeamNum)(this)).AttributeType == ((TaskCondition_TeamNum)(other)).AttributeType) ? 5 : 10);
					break;
				case 5:
					num = ((((TaskCondition_TeamNum)(this)).AttributeValue != ((TaskCondition_TeamNum)(other)).AttributeValue) ? 6 : 2);
					break;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					num = ((other == this) ? 8 : 0);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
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
				case 1:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 8:
					if (((TaskCondition_TeamNum)(this)).AttributeValue != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0080;
				case 3:
					if (((TaskCondition_TeamNum)(this)).AttributeType != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00c6;
				case 9:
					num2 = ExprUtility.Xor((num2), (((TaskCondition_TeamNum)(this)).ScriptID.GetHashCode()));
					goto IL_005e;
				default:
					num2 = 1;
					if (((TaskCondition_TeamNum)(this)).ScriptID != 0)
					{
						num = 9;
						continue;
					}
					goto IL_005e;
				case 4:
					if (((TaskCondition_TeamNum)(this)).TeamFinialNumbers != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0066;
				case 0:
					num2 ^= ((TaskCondition_TeamNum)(this)).AttributeValue.GetHashCode();
					goto IL_0080;
				case 2:
					num2 ^= ((TaskCondition_TeamNum)(this)).AttributeType.GetHashCode();
					goto IL_00c6;
				case 7:
					num2 = ExprUtility.Xor((num2), (((TaskCondition_TeamNum)(this)).TeamFinialNumbers.GetHashCode()));
					goto IL_0066;
				case 6:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_0066:
					num = 1;
					continue;
					IL_005e:
					num = 3;
					continue;
					IL_0080:
					num = 4;
					continue;
					IL_00c6:
					num = 8;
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
						goto __obf_state_154_default;
			__obf_state_154_3:
				if (((TaskCondition_TeamNum)(this)).TeamFinialNumbers != 0)
				{
					goto __obf_state_154_9;
				}
				goto IL_0145;
			__obf_state_154_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_TeamNum)(this)).AttributeValue));
				goto IL_00c9;
			__obf_state_154_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_TeamNum)(this)).TeamFinialNumbers));
				goto IL_0145;
			__obf_state_154_5:
				if (((TaskCondition_TeamNum)(this)).AttributeValue != 0)
				{
					goto __obf_state_154_4;
				}
				goto IL_00c9;
			__obf_state_154_7:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_154_default:
				if (((TaskCondition_TeamNum)(this)).ScriptID != 0)
				{
					goto __obf_state_154_1;
				}
				goto IL_0084;
			__obf_state_154_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_TeamNum)(this)).ScriptID));
				goto IL_0084;
			__obf_state_154_8:
				if (_unknownFields != null)
				{
					goto __obf_state_154_7;
				}
				return;
			__obf_state_154_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_TeamNum)(this)).AttributeType));
				goto IL_018d;
			__obf_state_154_6:
				{
					if (((TaskCondition_TeamNum)(this)).AttributeType != 0)
					{
						goto __obf_state_154_2;
					}
					goto IL_018d;
				}
			IL_018d:
				goto __obf_state_154_5;
			IL_00c9:
				goto __obf_state_154_3;
			IL_0084:
				goto __obf_state_154_6;
			IL_0145:
				goto __obf_state_154_8;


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
				case 9:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_TeamNum)(this)).ScriptID));
					goto IL_00b8;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 8:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 6:
					if (((TaskCondition_TeamNum)(this)).TeamFinialNumbers != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0049;
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((TaskCondition_TeamNum)(this)).TeamFinialNumbers))));
					goto IL_0049;
				default:
					num2 = 0;
					if (((TaskCondition_TeamNum)(this)).ScriptID != 0)
					{
						num = 9;
						continue;
					}
					goto IL_00b8;
				case 3:
					if (((TaskCondition_TeamNum)(this)).AttributeType != 0)
					{
						num = 7;
						continue;
					}
					goto IL_01b7;
				case 7:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((TaskCondition_TeamNum)(this)).AttributeType));
					goto IL_01b7;
				case 4:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_TeamNum)(this)).AttributeValue))));
					goto IL_0051;
				case 5:
					{
						if (((TaskCondition_TeamNum)(this)).AttributeValue != 0)
						{
							num = 4;
							continue;
						}
						goto IL_0051;
					}
					IL_0051:
					num = 6;
					continue;
					IL_00b8:
					num = 3;
					continue;
					IL_01b7:
					num = 5;
					continue;
					IL_0049:
					num = 8;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_TeamNum other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_155_default;
			__obf_state_155_7:
				if (((TaskCondition_TeamNum)(other)).TeamFinialNumbers != 0)
				{
					goto __obf_state_155_1;
				}
				goto IL_00b6;
			__obf_state_155_3:
				((TaskCondition_TeamNum)(this)).AttributeType = (((TaskCondition_TeamNum)(other)).AttributeType);
				goto IL_00ef;
			__obf_state_155_5:
				if (((TaskCondition_TeamNum)(other)).AttributeValue != 0)
				{
					goto __obf_state_155_0;
				}
				goto IL_0076;
			__obf_state_155_1:
				((TaskCondition_TeamNum)(this)).TeamFinialNumbers = (((TaskCondition_TeamNum)(other)).TeamFinialNumbers);
				goto IL_00b6;
			__obf_state_155_4:
				if (((TaskCondition_TeamNum)(other)).AttributeType != 0)
				{
					goto __obf_state_155_3;
				}
				goto IL_00ef;
			__obf_state_155_0:
				((TaskCondition_TeamNum)(this)).AttributeValue = (((TaskCondition_TeamNum)(other)).AttributeValue);
				goto IL_0076;
			__obf_state_155_default:
				if (((TaskCondition_TeamNum)(other)).ScriptID != 0)
				{
					goto __obf_state_155_6;
				}
				goto IL_0137;
			__obf_state_155_6:
				((TaskCondition_TeamNum)(this)).ScriptID = (((TaskCondition_TeamNum)(other)).ScriptID);
				goto IL_0137;
			__obf_state_155_8:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00ef:
				goto __obf_state_155_5;
			IL_0137:
				goto __obf_state_155_4;
			IL_00b6:
				goto __obf_state_155_8;
			IL_0076:
				goto __obf_state_155_7;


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
					case 7:
						((TaskCondition_TeamNum)(this)).ScriptID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 1 : 9);
						continue;
					case 8:
						num = ((num2 != (uint)8) ? 4 : 7);
						continue;
					default:
						num = ((num2 <= (uint)16) ? 8 : 6);
						continue;
					case 4:
						if (num2 != (uint)16)
						{
							goto IL_019d;
						}
						num = 10;
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 9:
						((TaskCondition_TeamNum)(this)).AttributeValue = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						if (num2 != (uint)32)
						{
							goto IL_019d;
						}
						num = 5;
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						((TaskCondition_TeamNum)(this)).TeamFinialNumbers = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 10:
						{
							((TaskCondition_TeamNum)(this)).AttributeType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_019d:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
