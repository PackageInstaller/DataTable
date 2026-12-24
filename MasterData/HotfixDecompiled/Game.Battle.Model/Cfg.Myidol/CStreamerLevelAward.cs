namespace Cfg.Myidol
{
	public sealed class CStreamerLevelAward : IMessage<CStreamerLevelAward>, IMessage, IEquatable<CStreamerLevelAward>, IDeepCloneable<CStreamerLevelAward>, IBufferMessage
	{
		private static readonly MessageParser<CStreamerLevelAward> _parser = new MessageParser<CStreamerLevelAward>(() => new CStreamerLevelAward());

		private UnknownFieldSet _unknownFields;

		public const int IDFieldNumber = 1;

		private int iD_;

		public const int LetterCountFieldNumber = 2;

		private int letterCount_;

		public const int AwardListFieldNumber = 3;

		private static readonly FieldCodec<StreamerAwardItem> _repeated_awardList_codec = FieldCodec.ForMessage(((uint)(26)), (MessageParser<StreamerAwardItem>)(StreamerAwardItem.Parser));

		private readonly RepeatedField<StreamerAwardItem> awardList_ = new RepeatedField<StreamerAwardItem>();

		[DebuggerNonUserCode]
		public static MessageParser<CStreamerLevelAward> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgMyidolReflection.Descriptor)).MessageTypes[8];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CStreamerLevelAward.Descriptor;

		[DebuggerNonUserCode]
		public int ID
		{
			get
			{
				return iD_;
			}
			set
			{
				iD_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int LetterCount
		{
			get
			{
				return letterCount_;
			}
			set
			{
				letterCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<StreamerAwardItem> AwardList => awardList_;

		[DebuggerNonUserCode]
		public CStreamerLevelAward()
		{
		}

		[DebuggerNonUserCode]
		public CStreamerLevelAward(CStreamerLevelAward other)
			: this()
		{
			iD_ = other.iD_;
			letterCount_ = other.letterCount_;
			awardList_ = ((RepeatedField<StreamerAwardItem>)(other.awardList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CStreamerLevelAward Clone()
		{
			return new CStreamerLevelAward(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CStreamerLevelAward)(this)).Equals((CStreamerLevelAward)(other as CStreamerLevelAward));
		}

		[DebuggerNonUserCode]
		public bool Equals(CStreamerLevelAward other)
		{
			int num = ((other != null) ? 2 : 4);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((other == this) ? 8 : 0);
					break;
				case 7:
					num = ((((CStreamerLevelAward)(this)).LetterCount != ((CStreamerLevelAward)(other)).LetterCount) ? 6 : 1);
					break;
				case 3:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 8:
					return (byte)(1) != 0;
				case 0:
					num = ((((CStreamerLevelAward)(this)).ID != ((CStreamerLevelAward)(other)).ID) ? 3 : 7);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((!((RepeatedField<StreamerAwardItem>)(awardList_)).Equals((RepeatedField<StreamerAwardItem>)(other.awardList_))) ? 5 : 9);
					break;
				case 9:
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
					if (((CStreamerLevelAward)(this)).LetterCount != 0)
					{
						num = 1;
						continue;
					}
					goto IL_007f;
				case 5:
					num2 = ExprUtility.Xor((num2), (awardList_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					num2 ^= ((CStreamerLevelAward)(this)).LetterCount.GetHashCode();
					goto IL_007f;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((CStreamerLevelAward)(this)).ID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0053;
				case 4:
					{
						num2 ^= ((CStreamerLevelAward)(this)).ID.GetHashCode();
						goto IL_0053;
					}
					IL_0053:
					num = 2;
					continue;
					IL_007f:
					num = 5;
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
						goto __obf_state_697_default;
			__obf_state_697_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CStreamerLevelAward)(this)).ID));
				goto IL_00f9;
			__obf_state_697_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_697_default:
				if (((CStreamerLevelAward)(this)).ID != 0)
				{
					goto __obf_state_697_3;
				}
				goto IL_00f9;
			__obf_state_697_1:
				((RepeatedField<StreamerAwardItem>)(awardList_)).WriteTo(ref output, (FieldCodec<StreamerAwardItem>)(_repeated_awardList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_697_2;
				}
				return;
			__obf_state_697_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CStreamerLevelAward)(this)).LetterCount));
				goto IL_00ee;
			__obf_state_697_5:
				{
					if (((CStreamerLevelAward)(this)).LetterCount != 0)
					{
						goto __obf_state_697_4;
					}
					goto IL_00ee;
				}
			IL_00ee:
				goto __obf_state_697_1;
			IL_00f9:
				goto __obf_state_697_5;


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
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CStreamerLevelAward)(this)).LetterCount));
					goto IL_0064;
				case 0:
					if (((CStreamerLevelAward)(this)).LetterCount != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0064;
				default:
					num2 = 0;
					if (((CStreamerLevelAward)(this)).ID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_010b;
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((CStreamerLevelAward)(this)).ID))))));
					goto IL_010b;
				case 2:
					num2 += ((RepeatedField<StreamerAwardItem>)(awardList_)).CalculateSize((FieldCodec<StreamerAwardItem>)(_repeated_awardList_codec));
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 4:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0064:
					num = 2;
					continue;
					IL_010b:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CStreamerLevelAward other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_698_default;
			__obf_state_698_2:
				if (((CStreamerLevelAward)(other)).LetterCount != 0)
				{
					goto __obf_state_698_3;
				}
				goto IL_006c;
			__obf_state_698_3:
				((CStreamerLevelAward)(this)).LetterCount = (((CStreamerLevelAward)(other)).LetterCount);
				goto IL_006c;
			__obf_state_698_default:
				if (((CStreamerLevelAward)(other)).ID != 0)
				{
					goto __obf_state_698_0;
				}
				goto IL_005c;
			__obf_state_698_0:
				((CStreamerLevelAward)(this)).ID = (((CStreamerLevelAward)(other)).ID);
				goto IL_005c;
			__obf_state_698_1:
				{
					((RepeatedField<StreamerAwardItem>)(awardList_)).Add((IEnumerable<StreamerAwardItem>)(other.awardList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_006c:
				goto __obf_state_698_1;
			IL_005c:
				goto __obf_state_698_2;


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
					case 5:
						num = ((num2 == (uint)ExprUtility.Add((2138361805), (-2138361779))) ? 4 : 0);
						continue;
					case 4:
						((RepeatedField<StreamerAwardItem>)(awardList_)).AddEntriesFrom(ref input, (FieldCodec<StreamerAwardItem>)(_repeated_awardList_codec));
						break;
					default:
						num = ((num2 != (uint)8) ? 6 : 3);
						continue;
					case 7:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 2:
						((CStreamerLevelAward)(this)).LetterCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						((CStreamerLevelAward)(this)).ID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						num = ((num2 != (uint)16) ? 5 : 2);
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
