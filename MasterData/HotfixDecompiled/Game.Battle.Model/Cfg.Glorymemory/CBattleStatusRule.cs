namespace Cfg.Glorymemory
{
	public sealed class CBattleStatusRule : IMessage<CBattleStatusRule>, IMessage, IEquatable<CBattleStatusRule>, IDeepCloneable<CBattleStatusRule>, IBufferMessage
	{
		private static readonly MessageParser<CBattleStatusRule> _parser = new MessageParser<CBattleStatusRule>(() => new CBattleStatusRule());

		private UnknownFieldSet _unknownFields;

		public const int GroupIDFieldNumber = 1;

		private int groupID_;

		public const int IPStatusListFieldNumber = 2;

		private static readonly FieldCodec<CIPBattleStatusItem> _repeated_iPStatusList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<CIPBattleStatusItem>)(CIPBattleStatusItem.Parser));

		private readonly RepeatedField<CIPBattleStatusItem> iPStatusList_ = new RepeatedField<CIPBattleStatusItem>();

		[DebuggerNonUserCode]
		public static MessageParser<CBattleStatusRule> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgGlorymemoryReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CBattleStatusRule.Descriptor;

		[DebuggerNonUserCode]
		public int GroupID
		{
			get
			{
				return groupID_;
			}
			set
			{
				groupID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<CIPBattleStatusItem> IPStatusList => iPStatusList_;

		[DebuggerNonUserCode]
		public CBattleStatusRule()
		{
		}

		[DebuggerNonUserCode]
		public CBattleStatusRule(CBattleStatusRule other)
			: this()
		{
			groupID_ = other.groupID_;
			iPStatusList_ = ((RepeatedField<CIPBattleStatusItem>)(other.iPStatusList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CBattleStatusRule Clone()
		{
			return new CBattleStatusRule(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CBattleStatusRule)(this)).Equals((CBattleStatusRule)(other as CBattleStatusRule));
		}

		[DebuggerNonUserCode]
		public bool Equals(CBattleStatusRule other)
		{
			int num = ((other != null) ? 5 : 6);
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(1) != 0;
				case 7:
					return (byte)(0) != 0;
				case 5:
					num = ((other == this) ? 3 : 4);
					break;
				case 2:
					num = ((!((RepeatedField<CIPBattleStatusItem>)(iPStatusList_)).Equals((RepeatedField<CIPBattleStatusItem>)(other.iPStatusList_))) ? 7 : 1);
					break;
				case 4:
					num = ((((CBattleStatusRule)(this)).GroupID != ((CBattleStatusRule)(other)).GroupID) ? 0 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (iPStatusList_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					num2 ^= ((CBattleStatusRule)(this)).GroupID.GetHashCode();
					goto IL_0077;
				default:
					{
						num2 = 1;
						if (((CBattleStatusRule)(this)).GroupID != 0)
						{
							num = 3;
							continue;
						}
						goto IL_0077;
					}
					IL_0077:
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
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 0:
					((RepeatedField<CIPBattleStatusItem>)(iPStatusList_)).WriteTo(ref output, (FieldCodec<CIPBattleStatusItem>)(_repeated_iPStatusList_codec));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					return;
				default:
					if (((CBattleStatusRule)(this)).GroupID != 0)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CBattleStatusRule)(this)).GroupID));
					break;
				}
				num = 0;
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
					num2 += ((RepeatedField<CIPBattleStatusItem>)(iPStatusList_)).CalculateSize((FieldCodec<CIPBattleStatusItem>)(_repeated_iPStatusList_codec));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CBattleStatusRule)(this)).GroupID));
					goto IL_00c0;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((CBattleStatusRule)(this)).GroupID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00c0;
				case 1:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_00c0:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CBattleStatusRule other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_866_default;
			__obf_state_866_1:
				((CBattleStatusRule)(this)).GroupID = (((CBattleStatusRule)(other)).GroupID);
				goto IL_0021;
			__obf_state_866_default:
				if (((CBattleStatusRule)(other)).GroupID != 0)
				{
					goto __obf_state_866_1;
				}
				goto IL_0021;
			__obf_state_866_2:
				{
					((RepeatedField<CIPBattleStatusItem>)(iPStatusList_)).Add((IEnumerable<CIPBattleStatusItem>)(other.iPStatusList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0021:
				goto __obf_state_866_2;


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
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 1:
						((RepeatedField<CIPBattleStatusItem>)(iPStatusList_)).AddEntriesFrom(ref input, (FieldCodec<CIPBattleStatusItem>)(_repeated_iPStatusList_codec));
						break;
					case 2:
						((CBattleStatusRule)(this)).GroupID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						num = ((num2 == (uint)18) ? 1 : 4);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					default:
						num = ((num2 == (uint)8) ? 2 : 5);
						continue;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
