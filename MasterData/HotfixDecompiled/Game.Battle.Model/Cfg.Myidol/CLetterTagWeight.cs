namespace Cfg.Myidol
{
	public sealed class CLetterTagWeight : IMessage<CLetterTagWeight>, IMessage, IEquatable<CLetterTagWeight>, IDeepCloneable<CLetterTagWeight>, IBufferMessage
	{
		private static readonly MessageParser<CLetterTagWeight> _parser = new MessageParser<CLetterTagWeight>(() => new CLetterTagWeight());

		private UnknownFieldSet _unknownFields;

		public const int IpIDFieldNumber = 1;

		private global::Cfg.IpCharacter.IPCharacterEnum ipID_;

		public const int StreamerTagProbFieldNumber = 2;

		private static readonly FieldCodec<TagProb> _repeated_streamerTagProb_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<Cfg.Myidol.TagProb>)(Cfg.Myidol.TagProb.Parser));

		private readonly RepeatedField<TagProb> streamerTagProb_ = new RepeatedField<TagProb>();

		[DebuggerNonUserCode]
		public static MessageParser<CLetterTagWeight> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgMyidolReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-2097817526), (-2097817525))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CLetterTagWeight.Descriptor;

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
		public RepeatedField<TagProb> StreamerTagProb => streamerTagProb_;

		[DebuggerNonUserCode]
		public CLetterTagWeight()
		{
		}

		[DebuggerNonUserCode]
		public CLetterTagWeight(CLetterTagWeight other)
			: this()
		{
			ipID_ = other.ipID_;
			streamerTagProb_ = ((RepeatedField<Cfg.Myidol.TagProb>)(other.streamerTagProb_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CLetterTagWeight Clone()
		{
			return new CLetterTagWeight(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CLetterTagWeight)(this)).Equals((CLetterTagWeight)(other as CLetterTagWeight));
		}

		[DebuggerNonUserCode]
		public bool Equals(CLetterTagWeight other)
		{
			int num = ((other == null) ? 4 : 1);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 1:
					num = ((other == this) ? 6 : 7);
					break;
				case 7:
					num = ((((CLetterTagWeight)(this)).IpID == ((CLetterTagWeight)(other)).IpID) ? 0 : 2);
					break;
				case 0:
					num = ((!((RepeatedField<Cfg.Myidol.TagProb>)(streamerTagProb_)).Equals((RepeatedField<Cfg.Myidol.TagProb>)(other.streamerTagProb_))) ? 5 : 3);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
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
				case 1:
					num2 ^= streamerTagProb_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((CLetterTagWeight)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 2;
						continue;
					}
					goto IL_0080;
				case 2:
					num2 = ExprUtility.Xor((num2), (((CLetterTagWeight)(this)).IpID.GetHashCode()));
					goto IL_0080;
				case 3:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_0080:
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
						goto __obf_state_684_default;
			__obf_state_684_2:
				((RepeatedField<Cfg.Myidol.TagProb>)(streamerTagProb_)).WriteTo(ref output, (FieldCodec<Cfg.Myidol.TagProb>)(_repeated_streamerTagProb_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_684_3;
				}
				return;
			__obf_state_684_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_684_default:
				if (((CLetterTagWeight)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_684_1;
				}
				goto IL_003e;
			__obf_state_684_1:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((CLetterTagWeight)(this)).IpID));
					goto IL_003e;
				}
			IL_003e:
				goto __obf_state_684_2;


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
				case 0:
					num2 += ((RepeatedField<Cfg.Myidol.TagProb>)(streamerTagProb_)).CalculateSize((FieldCodec<Cfg.Myidol.TagProb>)(_repeated_streamerTagProb_codec));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((CLetterTagWeight)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 1;
						continue;
					}
					goto IL_0026;
				case 1:
					{
						num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((CLetterTagWeight)(this)).IpID));
						goto IL_0026;
					}
					IL_0026:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CLetterTagWeight other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_685_default;
			__obf_state_685_0:
				((CLetterTagWeight)(this)).IpID = (Cfg.IpCharacter.IPCharacterEnum)((int)((CLetterTagWeight)(other)).IpID);
				goto IL_0059;
			__obf_state_685_default:
				if (((CLetterTagWeight)(other)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_685_0;
				}
				goto IL_0059;
			__obf_state_685_2:
				{
					((RepeatedField<Cfg.Myidol.TagProb>)(streamerTagProb_)).Add((IEnumerable<Cfg.Myidol.TagProb>)(other.streamerTagProb_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0059:
				goto __obf_state_685_2;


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
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((RepeatedField<Cfg.Myidol.TagProb>)(streamerTagProb_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Myidol.TagProb>)(_repeated_streamerTagProb_codec));
						break;
					case 3:
						((CLetterTagWeight)(this)).IpID = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					default:
						num = ((num2 == (uint)8) ? 3 : 5);
						continue;
					case 5:
						num = ((num2 != (uint)18) ? 2 : 1);
						continue;
					}
					break;
				}
			}
		}
	}
}
