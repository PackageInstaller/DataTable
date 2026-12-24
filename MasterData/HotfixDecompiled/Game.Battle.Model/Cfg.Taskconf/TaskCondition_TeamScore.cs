namespace Cfg.Taskconf
{
	public sealed class TaskCondition_TeamScore : IMessage<TaskCondition_TeamScore>, IMessage, IEquatable<TaskCondition_TeamScore>, IDeepCloneable<TaskCondition_TeamScore>, IBufferMessage
	{
		private static readonly MessageParser<TaskCondition_TeamScore> _parser = new MessageParser<TaskCondition_TeamScore>(() => new TaskCondition_TeamScore());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIDFieldNumber = 1;

		private int scriptID_;

		public const int AttributeTypeFieldNumber = 2;

		private int attributeType_;

		public const int AttributeValueFieldNumber = 3;

		private int attributeValue_;

		[DebuggerNonUserCode]
		public static MessageParser<TaskCondition_TeamScore> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgTaskconfReflection.Descriptor)).MessageTypes[64];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => TaskCondition_TeamScore.Descriptor;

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
		public TaskCondition_TeamScore()
		{
		}

		[DebuggerNonUserCode]
		public TaskCondition_TeamScore(TaskCondition_TeamScore other)
			: this()
		{
			scriptID_ = other.scriptID_;
			attributeType_ = other.attributeType_;
			attributeValue_ = other.attributeValue_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TaskCondition_TeamScore Clone()
		{
			return new TaskCondition_TeamScore(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((TaskCondition_TeamScore)(this)).Equals((TaskCondition_TeamScore)(other as TaskCondition_TeamScore));
		}

		[DebuggerNonUserCode]
		public bool Equals(TaskCondition_TeamScore other)
		{
			int num = ((other != null) ? 5 : 9);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((other == this) ? 7 : 4);
					break;
				case 7:
					return (byte)(1) != 0;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((((TaskCondition_TeamScore)(this)).AttributeValue != ((TaskCondition_TeamScore)(other)).AttributeValue) ? 2 : 1);
					break;
				case 6:
					num = ((((TaskCondition_TeamScore)(this)).AttributeType != ((TaskCondition_TeamScore)(other)).AttributeType) ? 8 : 0);
					break;
				case 2:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((((TaskCondition_TeamScore)(this)).ScriptID != ((TaskCondition_TeamScore)(other)).ScriptID) ? 3 : 6);
					break;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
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
				case 1:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 6:
					num2 ^= ((TaskCondition_TeamScore)(this)).ScriptID.GetHashCode();
					goto IL_011a;
				case 3:
					if (((TaskCondition_TeamScore)(this)).AttributeValue != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00a0;
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					if (((TaskCondition_TeamScore)(this)).AttributeType != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0125;
				case 7:
					num2 ^= ((TaskCondition_TeamScore)(this)).AttributeType.GetHashCode();
					goto IL_0125;
				case 2:
					num2 ^= ((TaskCondition_TeamScore)(this)).AttributeValue.GetHashCode();
					goto IL_00a0;
				default:
					{
						num2 = 1;
						if (((TaskCondition_TeamScore)(this)).ScriptID != 0)
						{
							num = 6;
							continue;
						}
						goto IL_011a;
					}
					IL_011a:
					num = 5;
					continue;
					IL_0125:
					num = 3;
					continue;
					IL_00a0:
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
						goto __obf_state_158_default;
			__obf_state_158_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_TeamScore)(this)).AttributeType));
				goto IL_015b;
			__obf_state_158_0:
				if (((TaskCondition_TeamScore)(this)).AttributeType != 0)
				{
					goto __obf_state_158_7;
				}
				goto IL_015b;
			__obf_state_158_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_TeamScore)(this)).AttributeValue));
				goto IL_00c0;
			__obf_state_158_1:
				if (_unknownFields != null)
				{
					goto __obf_state_158_3;
				}
				return;
			__obf_state_158_5:
				if (((TaskCondition_TeamScore)(this)).AttributeValue != 0)
				{
					goto __obf_state_158_2;
				}
				goto IL_00c0;
			__obf_state_158_default:
				if (((TaskCondition_TeamScore)(this)).ScriptID != 0)
				{
					goto __obf_state_158_6;
				}
				goto IL_0041;
			__obf_state_158_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((TaskCondition_TeamScore)(this)).ScriptID));
				goto IL_0041;
			__obf_state_158_3:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0041:
				goto __obf_state_158_0;
			IL_015b:
				goto __obf_state_158_5;
			IL_00c0:
				goto __obf_state_158_1;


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
				case 4:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 3:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_TeamScore)(this)).AttributeType))));
					goto IL_00e4;
				case 6:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((TaskCondition_TeamScore)(this)).AttributeValue))));
					goto IL_0178;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((TaskCondition_TeamScore)(this)).ScriptID));
					goto IL_0117;
				case 5:
					if (((TaskCondition_TeamScore)(this)).AttributeType != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00e4;
				case 1:
					if (((TaskCondition_TeamScore)(this)).AttributeValue != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0178;
				case 7:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (((TaskCondition_TeamScore)(this)).ScriptID != 0)
						{
							num = 2;
							continue;
						}
						goto IL_0117;
					}
					IL_00e4:
					num = 1;
					continue;
					IL_0117:
					num = 5;
					continue;
					IL_0178:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TaskCondition_TeamScore other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_159_default;
			__obf_state_159_6:
				((TaskCondition_TeamScore)(this)).AttributeType = (((TaskCondition_TeamScore)(other)).AttributeType);
				goto IL_005e;
			__obf_state_159_4:
				if (((TaskCondition_TeamScore)(other)).AttributeValue != 0)
				{
					goto __obf_state_159_1;
				}
				goto IL_0066;
			__obf_state_159_default:
				if (((TaskCondition_TeamScore)(other)).ScriptID != 0)
				{
					goto __obf_state_159_5;
				}
				goto IL_0056;
			__obf_state_159_0:
				if (((TaskCondition_TeamScore)(other)).AttributeType != 0)
				{
					goto __obf_state_159_6;
				}
				goto IL_005e;
			__obf_state_159_1:
				((TaskCondition_TeamScore)(this)).AttributeValue = (((TaskCondition_TeamScore)(other)).AttributeValue);
				goto IL_0066;
			__obf_state_159_5:
				((TaskCondition_TeamScore)(this)).ScriptID = (((TaskCondition_TeamScore)(other)).ScriptID);
				goto IL_0056;
			__obf_state_159_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0066:
				goto __obf_state_159_2;
			IL_0056:
				goto __obf_state_159_0;
			IL_005e:
				goto __obf_state_159_4;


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
						num = ((num2 == (uint)8) ? 5 : 7);
						continue;
					case 7:
						num = ((num2 == (uint)16) ? 1 : 0);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 5:
						((TaskCondition_TeamScore)(this)).ScriptID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						num = ((num2 != (uint)(24)) ? 3 : 4);
						continue;
					case 1:
						((TaskCondition_TeamScore)(this)).AttributeType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 6;
							continue;
						}
						return;
					case 4:
						((TaskCondition_TeamScore)(this)).AttributeValue = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
