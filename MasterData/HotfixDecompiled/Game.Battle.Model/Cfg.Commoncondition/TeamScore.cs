namespace Cfg.Commoncondition
{
	public sealed class TeamScore : IMessage<TeamScore>, IMessage, IEquatable<TeamScore>, IDeepCloneable<TeamScore>, IBufferMessage
	{
		private static readonly MessageParser<TeamScore> _parser = new MessageParser<TeamScore>(() => new TeamScore());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIDFieldNumber = 1;

		private int scriptID_;

		public const int AttributeTypeFieldNumber = 2;

		private int attributeType_;

		public const int AttributeValueFieldNumber = 3;

		private int attributeValue_;

		[DebuggerNonUserCode]
		public static MessageParser<TeamScore> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[22];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.TeamScore.Descriptor;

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
		public TeamScore()
		{
		}

		[DebuggerNonUserCode]
		public TeamScore(TeamScore other)
			: this()
		{
			scriptID_ = other.scriptID_;
			attributeType_ = other.attributeType_;
			attributeValue_ = other.attributeValue_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TeamScore Clone()
		{
			return new TeamScore(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.TeamScore)(this)).Equals((Cfg.Commoncondition.TeamScore)(other as TeamScore));
		}

		[DebuggerNonUserCode]
		public bool Equals(TeamScore other)
		{
			int num = ((other == null) ? 1 : 6);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(0) != 0;
				case 0:
					num = ((((Cfg.Commoncondition.TeamScore)(this)).AttributeValue != ((Cfg.Commoncondition.TeamScore)(other)).AttributeValue) ? 2 : 8);
					break;
				case 9:
					return (byte)(0) != 0;
				case 3:
					num = ((((Cfg.Commoncondition.TeamScore)(this)).ScriptID == ((Cfg.Commoncondition.TeamScore)(other)).ScriptID) ? 4 : 9);
					break;
				case 6:
					num = ((other == this) ? 7 : 3);
					break;
				case 7:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					num = ((((Cfg.Commoncondition.TeamScore)(this)).AttributeType == ((Cfg.Commoncondition.TeamScore)(other)).AttributeType) ? 0 : 5);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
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
				case 2:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 1:
					if (((Cfg.Commoncondition.TeamScore)(this)).AttributeValue != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00d2;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Commoncondition.TeamScore)(this)).ScriptID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00dd;
				case 3:
					num2 ^= ((Cfg.Commoncondition.TeamScore)(this)).ScriptID.GetHashCode();
					goto IL_00dd;
				case 4:
					if (((Cfg.Commoncondition.TeamScore)(this)).AttributeType != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0069;
				case 6:
					num2 ^= ((Cfg.Commoncondition.TeamScore)(this)).AttributeType.GetHashCode();
					goto IL_0069;
				case 7:
					{
						num2 ^= ((Cfg.Commoncondition.TeamScore)(this)).AttributeValue.GetHashCode();
						goto IL_00d2;
					}
					IL_00d2:
					num = 2;
					continue;
					IL_0069:
					num = 1;
					continue;
					IL_00dd:
					num = 4;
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
						goto __obf_state_1217_default;
			__obf_state_1217_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.TeamScore)(this)).AttributeType));
				goto IL_014d;
			__obf_state_1217_default:
				if (((Cfg.Commoncondition.TeamScore)(this)).ScriptID != 0)
				{
					goto __obf_state_1217_3;
				}
				goto IL_0142;
			__obf_state_1217_6:
				if (((Cfg.Commoncondition.TeamScore)(this)).AttributeType != 0)
				{
					goto __obf_state_1217_1;
				}
				goto IL_014d;
			__obf_state_1217_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1217_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.TeamScore)(this)).AttributeValue));
				goto IL_0061;
			__obf_state_1217_5:
				if (((Cfg.Commoncondition.TeamScore)(this)).AttributeValue != 0)
				{
					goto __obf_state_1217_7;
				}
				goto IL_0061;
			__obf_state_1217_2:
				if (_unknownFields != null)
				{
					goto __obf_state_1217_0;
				}
				return;
			__obf_state_1217_3:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.TeamScore)(this)).ScriptID));
					goto IL_0142;
				}
			IL_014d:
				goto __obf_state_1217_5;
			IL_0142:
				goto __obf_state_1217_6;
			IL_0061:
				goto __obf_state_1217_2;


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
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.TeamScore)(this)).AttributeType));
					goto IL_0096;
				case 1:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 5:
					if (((Cfg.Commoncondition.TeamScore)(this)).AttributeType != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0096;
				case 6:
					if (((Cfg.Commoncondition.TeamScore)(this)).AttributeValue != 0)
					{
						num = 0;
						continue;
					}
					goto IL_012b;
				case 3:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.TeamScore)(this)).ScriptID));
					goto IL_00a1;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.TeamScore)(this)).AttributeValue));
					goto IL_012b;
				default:
					{
						num2 = 0;
						if (((Cfg.Commoncondition.TeamScore)(this)).ScriptID != 0)
						{
							num = 7;
							continue;
						}
						goto IL_00a1;
					}
					IL_00a1:
					num = 5;
					continue;
					IL_0096:
					num = 6;
					continue;
					IL_012b:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TeamScore other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1218_default;
			__obf_state_1218_5:
				((Cfg.Commoncondition.TeamScore)(this)).AttributeType = (((Cfg.Commoncondition.TeamScore)(other)).AttributeType);
				goto IL_008d;
			__obf_state_1218_2:
				((Cfg.Commoncondition.TeamScore)(this)).ScriptID = (((Cfg.Commoncondition.TeamScore)(other)).ScriptID);
				goto IL_00e6;
			__obf_state_1218_4:
				((Cfg.Commoncondition.TeamScore)(this)).AttributeValue = (((Cfg.Commoncondition.TeamScore)(other)).AttributeValue);
				goto IL_00db;
			__obf_state_1218_default:
				if (((Cfg.Commoncondition.TeamScore)(other)).ScriptID != 0)
				{
					goto __obf_state_1218_2;
				}
				goto IL_00e6;
			__obf_state_1218_1:
				if (((Cfg.Commoncondition.TeamScore)(other)).AttributeType != 0)
				{
					goto __obf_state_1218_5;
				}
				goto IL_008d;
			__obf_state_1218_6:
				if (((Cfg.Commoncondition.TeamScore)(other)).AttributeValue != 0)
				{
					goto __obf_state_1218_4;
				}
				goto IL_00db;
			__obf_state_1218_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00e6:
				goto __obf_state_1218_1;
			IL_008d:
				goto __obf_state_1218_6;
			IL_00db:
				goto __obf_state_1218_0;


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
					case 2:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 7 : 1);
						continue;
					case 4:
						((Cfg.Commoncondition.TeamScore)(this)).ScriptID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((Cfg.Commoncondition.TeamScore)(this)).AttributeValue = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 3 : 4);
						continue;
					case 3:
						num = ((num2 != (uint)16) ? 2 : 6);
						continue;
					case 6:
						((Cfg.Commoncondition.TeamScore)(this)).AttributeType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}
