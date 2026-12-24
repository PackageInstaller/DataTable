namespace Cfg.Glorymemory
{
	public sealed class CIPBattleStatusItem : IMessage<CIPBattleStatusItem>, IMessage, IEquatable<CIPBattleStatusItem>, IDeepCloneable<CIPBattleStatusItem>, IBufferMessage
	{
		private static readonly MessageParser<CIPBattleStatusItem> _parser = new MessageParser<CIPBattleStatusItem>(() => new CIPBattleStatusItem());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private global::Cfg.IpCharacter.IPCharacterEnum id_;

		public const int StatusListFieldNumber = 2;

		private static readonly FieldCodec<CBattleStatusWeightItem> _repeated_statusList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<CBattleStatusWeightItem>)(CBattleStatusWeightItem.Parser));

		private readonly RepeatedField<CBattleStatusWeightItem> statusList_ = new RepeatedField<CBattleStatusWeightItem>();

		[DebuggerNonUserCode]
		public static MessageParser<CIPBattleStatusItem> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgGlorymemoryReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CIPBattleStatusItem.Descriptor;

		[DebuggerNonUserCode]
		public global::Cfg.IpCharacter.IPCharacterEnum Id
		{
			get
			{
				return id_;
			}
			set
			{
				id_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<CBattleStatusWeightItem> StatusList => statusList_;

		[DebuggerNonUserCode]
		public CIPBattleStatusItem()
		{
		}

		[DebuggerNonUserCode]
		public CIPBattleStatusItem(CIPBattleStatusItem other)
			: this()
		{
			id_ = other.id_;
			statusList_ = ((RepeatedField<CBattleStatusWeightItem>)(other.statusList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CIPBattleStatusItem Clone()
		{
			return new CIPBattleStatusItem(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CIPBattleStatusItem)(this)).Equals((CIPBattleStatusItem)(other as CIPBattleStatusItem));
		}

		[DebuggerNonUserCode]
		public bool Equals(CIPBattleStatusItem other)
		{
			int num = ((other != null) ? 5 : 1);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((((CIPBattleStatusItem)(this)).Id != ((CIPBattleStatusItem)(other)).Id) ? 2 : 6);
					break;
				case 7:
					return (byte)(1) != 0;
				case 6:
					num = (((RepeatedField<CBattleStatusWeightItem>)(statusList_)).Equals((RepeatedField<CBattleStatusWeightItem>)(other.statusList_)) ? 3 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
					num = ((other != this) ? 0 : 7);
					break;
				case 2:
					return (byte)(0) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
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
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					num2 ^= statusList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					num2 ^= ((CIPBattleStatusItem)(this)).Id.GetHashCode();
					goto IL_006c;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (((CIPBattleStatusItem)(this)).Id != global::Cfg.IpCharacter.IPCharacterEnum.None)
						{
							num = 1;
							continue;
						}
						goto IL_006c;
					}
					IL_006c:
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
						goto __obf_state_867_default;
			__obf_state_867_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_867_2:
				((RepeatedField<CBattleStatusWeightItem>)(statusList_)).WriteTo(ref output, (FieldCodec<CBattleStatusWeightItem>)(_repeated_statusList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_867_3;
				}
				return;
			__obf_state_867_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((CIPBattleStatusItem)(this)).Id));
				goto IL_0054;
			__obf_state_867_default:
				{
					if (((CIPBattleStatusItem)(this)).Id != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						goto __obf_state_867_1;
					}
					goto IL_0054;
				}
			IL_0054:
				goto __obf_state_867_2;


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
				default:
					num2 = 0;
					if (((CIPBattleStatusItem)(this)).Id != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 1;
						continue;
					}
					goto IL_009e;
				case 0:
					num2 = ExprUtility.Add((num2), (((RepeatedField<CBattleStatusWeightItem>)(statusList_)).CalculateSize((FieldCodec<CBattleStatusWeightItem>)(_repeated_statusList_codec))));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((CIPBattleStatusItem)(this)).Id));
					goto IL_009e;
				case 3:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_009e:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CIPBattleStatusItem other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_868_default;
			__obf_state_868_default:
				if (((CIPBattleStatusItem)(other)).Id != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_868_1;
				}
				goto IL_0051;
			__obf_state_868_1:
				((CIPBattleStatusItem)(this)).Id = (Cfg.IpCharacter.IPCharacterEnum)((int)((CIPBattleStatusItem)(other)).Id);
				goto IL_0051;
			__obf_state_868_2:
				{
					((RepeatedField<CBattleStatusWeightItem>)(statusList_)).Add((IEnumerable<CBattleStatusWeightItem>)(other.statusList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0051:
				goto __obf_state_868_2;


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
					case 2:
						((RepeatedField<CBattleStatusWeightItem>)(statusList_)).AddEntriesFrom(ref input, (FieldCodec<CBattleStatusWeightItem>)(_repeated_statusList_codec));
						break;
					default:
						num = ((num2 == (uint)8) ? 5 : 1);
						continue;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 5:
						((CIPBattleStatusItem)(this)).Id = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 1:
						num = ((num2 == (uint)18) ? 2 : 4);
						continue;
					}
					break;
				}
			}
		}
	}
}
