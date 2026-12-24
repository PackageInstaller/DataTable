namespace Cfg.Commoncondition
{
	public sealed class TeamNum : IMessage<TeamNum>, IMessage, IEquatable<TeamNum>, IDeepCloneable<TeamNum>, IBufferMessage
	{
		private static readonly MessageParser<TeamNum> _parser = new MessageParser<TeamNum>(() => new TeamNum());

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
		public static MessageParser<TeamNum> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[21];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.TeamNum.Descriptor;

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
		public TeamNum()
		{
		}

		[DebuggerNonUserCode]
		public TeamNum(TeamNum other)
			: this()
		{
			scriptID_ = other.scriptID_;
			attributeType_ = other.attributeType_;
			attributeValue_ = other.attributeValue_;
			teamFinialNumbers_ = other.teamFinialNumbers_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TeamNum Clone()
		{
			return new TeamNum(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.TeamNum)(this)).Equals((Cfg.Commoncondition.TeamNum)(other as TeamNum));
		}

		[DebuggerNonUserCode]
		public bool Equals(TeamNum other)
		{
			int num = ((other == null) ? 10 : 9);
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)(0) != 0;
				case 11:
					num = ((((Cfg.Commoncondition.TeamNum)(this)).TeamFinialNumbers == ((Cfg.Commoncondition.TeamNum)(other)).TeamFinialNumbers) ? 4 : 8);
					break;
				case 2:
					num = ((((Cfg.Commoncondition.TeamNum)(this)).AttributeValue != ((Cfg.Commoncondition.TeamNum)(other)).AttributeValue) ? 6 : 11);
					break;
				default:
					return (byte)(0) != 0;
				case 3:
					num = ((((Cfg.Commoncondition.TeamNum)(this)).ScriptID != ((Cfg.Commoncondition.TeamNum)(other)).ScriptID) ? 7 : 1);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					num = ((other == this) ? 0 : 3);
					break;
				case 0:
					return (byte)(1) != 0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((((Cfg.Commoncondition.TeamNum)(this)).AttributeType != ((Cfg.Commoncondition.TeamNum)(other)).AttributeType) ? 5 : 2);
					break;
				case 4:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 ^= ((Cfg.Commoncondition.TeamNum)(this)).TeamFinialNumbers.GetHashCode();
					goto IL_0049;
				case 2:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.TeamNum)(this)).AttributeType.GetHashCode()));
					goto IL_0041;
				case 6:
					num2 ^= ((Cfg.Commoncondition.TeamNum)(this)).AttributeValue.GetHashCode();
					goto IL_0039;
				case 3:
					if (((Cfg.Commoncondition.TeamNum)(this)).TeamFinialNumbers != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0049;
				case 7:
					num2 ^= ((Cfg.Commoncondition.TeamNum)(this)).ScriptID.GetHashCode();
					goto IL_016d;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Commoncondition.TeamNum)(this)).ScriptID != 0)
					{
						num = 7;
						continue;
					}
					goto IL_016d;
				case 0:
					if (_unknownFields != null)
					{
						num = 9;
						continue;
					}
					break;
				case 5:
					if (((Cfg.Commoncondition.TeamNum)(this)).AttributeValue != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0039;
				case 9:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 8:
					{
						if (((Cfg.Commoncondition.TeamNum)(this)).AttributeType != 0)
						{
							num = 2;
							continue;
						}
						goto IL_0041;
					}
					IL_0039:
					num = 3;
					continue;
					IL_0041:
					num = 5;
					continue;
					IL_016d:
					num = 8;
					continue;
					IL_0049:
					num = 0;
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
						goto __obf_state_1215_default;
			__obf_state_1215_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.TeamNum)(this)).TeamFinialNumbers));
				goto IL_0182;
			__obf_state_1215_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.TeamNum)(this)).AttributeValue));
				goto IL_00ff;
			__obf_state_1215_default:
				if (((Cfg.Commoncondition.TeamNum)(this)).ScriptID != 0)
				{
					goto __obf_state_1215_7;
				}
				goto IL_0069;
			__obf_state_1215_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.TeamNum)(this)).ScriptID));
				goto IL_0069;
			__obf_state_1215_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1215_6:
				if (((Cfg.Commoncondition.TeamNum)(this)).TeamFinialNumbers != 0)
				{
					goto __obf_state_1215_4;
				}
				goto IL_0182;
			__obf_state_1215_8:
				if (_unknownFields != null)
				{
					goto __obf_state_1215_2;
				}
				return;
			__obf_state_1215_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.TeamNum)(this)).AttributeType));
				goto IL_0198;
			__obf_state_1215_0:
				if (((Cfg.Commoncondition.TeamNum)(this)).AttributeType != 0)
				{
					goto __obf_state_1215_9;
				}
				goto IL_0198;
			__obf_state_1215_5:
				{
					if (((Cfg.Commoncondition.TeamNum)(this)).AttributeValue != 0)
					{
						goto __obf_state_1215_1;
					}
					goto IL_00ff;
				}
			IL_0069:
				goto __obf_state_1215_0;
			IL_0198:
				goto __obf_state_1215_5;
			IL_00ff:
				goto __obf_state_1215_6;
			IL_0182:
				goto __obf_state_1215_8;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 8;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((Cfg.Commoncondition.TeamNum)(this)).TeamFinialNumbers != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0155;
				case 9:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.TeamNum)(this)).ScriptID));
					goto IL_004e;
				case 6:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 7:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.TeamNum)(this)).AttributeValue))));
					goto IL_01c2;
				case 0:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.TeamNum)(this)).AttributeType))));
					goto IL_009c;
				default:
					num2 = 0;
					if (((Cfg.Commoncondition.TeamNum)(this)).ScriptID != 0)
					{
						num = 9;
						continue;
					}
					goto IL_004e;
				case 4:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.TeamNum)(this)).TeamFinialNumbers))));
					goto IL_0155;
				case 5:
					if (((Cfg.Commoncondition.TeamNum)(this)).AttributeType != 0)
					{
						num = 0;
						continue;
					}
					goto IL_009c;
				case 1:
					if (((Cfg.Commoncondition.TeamNum)(this)).AttributeValue != 0)
					{
						num = 7;
						continue;
					}
					goto IL_01c2;
				case 3:
					{
						if (_unknownFields != null)
						{
							num = 6;
							continue;
						}
						break;
					}
					IL_004e:
					num = 5;
					continue;
					IL_0155:
					num = 3;
					continue;
					IL_009c:
					num = 1;
					continue;
					IL_01c2:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TeamNum other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1216_default;
			__obf_state_1216_1:
				((Cfg.Commoncondition.TeamNum)(this)).AttributeValue = (((Cfg.Commoncondition.TeamNum)(other)).AttributeValue);
				goto IL_007c;
			__obf_state_1216_8:
				((Cfg.Commoncondition.TeamNum)(this)).AttributeType = (((Cfg.Commoncondition.TeamNum)(other)).AttributeType);
				goto IL_00b7;
			__obf_state_1216_5:
				if (((Cfg.Commoncondition.TeamNum)(other)).TeamFinialNumbers != 0)
				{
					goto __obf_state_1216_0;
				}
				goto IL_00ef;
			__obf_state_1216_7:
				((Cfg.Commoncondition.TeamNum)(this)).ScriptID = (((Cfg.Commoncondition.TeamNum)(other)).ScriptID);
				goto IL_0093;
			__obf_state_1216_2:
				if (((Cfg.Commoncondition.TeamNum)(other)).AttributeType != 0)
				{
					goto __obf_state_1216_8;
				}
				goto IL_00b7;
			__obf_state_1216_default:
				if (((Cfg.Commoncondition.TeamNum)(other)).ScriptID != 0)
				{
					goto __obf_state_1216_7;
				}
				goto IL_0093;
			__obf_state_1216_4:
				if (((Cfg.Commoncondition.TeamNum)(other)).AttributeValue != 0)
				{
					goto __obf_state_1216_1;
				}
				goto IL_007c;
			__obf_state_1216_0:
				((Cfg.Commoncondition.TeamNum)(this)).TeamFinialNumbers = (((Cfg.Commoncondition.TeamNum)(other)).TeamFinialNumbers);
				goto IL_00ef;
			__obf_state_1216_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00b7:
				goto __obf_state_1216_4;
			IL_0093:
				goto __obf_state_1216_2;
			IL_007c:
				goto __obf_state_1216_5;
			IL_00ef:
				goto __obf_state_1216_6;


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
				int num = 9;
				while (true)
				{
					switch (num)
					{
					case 0:
						if (num2 != (uint)16)
						{
							goto IL_00a7;
						}
						num = 4;
						continue;
					case 4:
						((Cfg.Commoncondition.TeamNum)(this)).AttributeType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						num = ((num2 != (uint)(24)) ? 10 : 6);
						continue;
					default:
						num = ((num2 > (uint)16) ? 3 : 5);
						continue;
					case 6:
						((Cfg.Commoncondition.TeamNum)(this)).AttributeValue = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 1;
							continue;
						}
						return;
					case 10:
						if (num2 == (uint)32)
						{
							num = 7;
							continue;
						}
						goto IL_00a7;
					case 5:
						num = ((num2 == (uint)8) ? 8 : 0);
						continue;
					case 7:
						((Cfg.Commoncondition.TeamNum)(this)).TeamFinialNumbers = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						((Cfg.Commoncondition.TeamNum)(this)).ScriptID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_00a7:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
