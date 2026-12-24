namespace Cfg.Commoncondition
{
	public sealed class TeamChangeType : IMessage<TeamChangeType>, IMessage, IEquatable<TeamChangeType>, IDeepCloneable<TeamChangeType>, IBufferMessage
	{
		private static readonly MessageParser<TeamChangeType> _parser = new MessageParser<TeamChangeType>(() => new TeamChangeType());

		private UnknownFieldSet _unknownFields;

		public const int ChangeTypeFieldNumber = 1;

		private int changeType_;

		[DebuggerNonUserCode]
		public static MessageParser<TeamChangeType> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[50];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.TeamChangeType.Descriptor;

		[DebuggerNonUserCode]
		public int ChangeType
		{
			get
			{
				return changeType_;
			}
			set
			{
				changeType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public TeamChangeType()
		{
		}

		[DebuggerNonUserCode]
		public TeamChangeType(TeamChangeType other)
			: this()
		{
			changeType_ = other.changeType_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public TeamChangeType Clone()
		{
			return new TeamChangeType(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.TeamChangeType)(this)).Equals((Cfg.Commoncondition.TeamChangeType)(other as TeamChangeType));
		}

		[DebuggerNonUserCode]
		public bool Equals(TeamChangeType other)
		{
			int num = ((other == null) ? 2 : 5);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((other != this) ? 4 : 3);
					break;
				case 3:
					return (byte)(1) != 0;
				case 4:
					num = ((((Cfg.Commoncondition.TeamChangeType)(this)).ChangeType == ((Cfg.Commoncondition.TeamChangeType)(other)).ChangeType) ? 0 : 1);
					break;
				case 1:
					return (byte)(0) != 0;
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
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((Cfg.Commoncondition.TeamChangeType)(this)).ChangeType != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0071;
				case 3:
					num2 ^= ((Cfg.Commoncondition.TeamChangeType)(this)).ChangeType.GetHashCode();
					goto IL_0071;
				case 2:
					{
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_0071:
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
						goto __obf_state_1265_default;
			__obf_state_1265_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.TeamChangeType)(this)).ChangeType));
				goto IL_0056;
			__obf_state_1265_default:
				if (((Cfg.Commoncondition.TeamChangeType)(this)).ChangeType != 0)
				{
					goto __obf_state_1265_3;
				}
				goto IL_0056;
			__obf_state_1265_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1265_2:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_1265_1;
					}
					return;
				}
			IL_0056:
				goto __obf_state_1265_2;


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
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.TeamChangeType)(this)).ChangeType));
					goto IL_009f;
				case 1:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (((Cfg.Commoncondition.TeamChangeType)(this)).ChangeType != 0)
						{
							num = 3;
							continue;
						}
						goto IL_009f;
					}
					IL_009f:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(TeamChangeType other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1266_default;
			__obf_state_1266_default:
				if (((Cfg.Commoncondition.TeamChangeType)(other)).ChangeType != 0)
				{
					goto __obf_state_1266_1;
				}
				goto IL_0051;
			__obf_state_1266_1:
				((Cfg.Commoncondition.TeamChangeType)(this)).ChangeType = (((Cfg.Commoncondition.TeamChangeType)(other)).ChangeType);
				goto IL_0051;
			__obf_state_1266_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0051:
				goto __obf_state_1266_0;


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
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((Cfg.Commoncondition.TeamChangeType)(this)).ChangeType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
