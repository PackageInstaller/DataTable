namespace Cfg.Actbless
{
	public sealed class CGiftStoryMail : IMessage<CGiftStoryMail>, IMessage, IEquatable<CGiftStoryMail>, IDeepCloneable<CGiftStoryMail>, IBufferMessage
	{
		private static readonly MessageParser<CGiftStoryMail> _parser = new MessageParser<CGiftStoryMail>(() => new CGiftStoryMail());

		private UnknownFieldSet _unknownFields;

		public const int ActIDFieldNumber = 1;

		private int actID_;

		public const int GiftStoryMailInfoFieldNumber = 2;

		private static readonly FieldCodec<GiftStoryMailInfo> _repeated_giftStoryMailInfo_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<GiftStoryMailInfo>)(GiftStoryMailInfo.Parser));

		private readonly RepeatedField<GiftStoryMailInfo> giftStoryMailInfo_ = new RepeatedField<GiftStoryMailInfo>();

		[DebuggerNonUserCode]
		public static MessageParser<CGiftStoryMail> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgActblessReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CGiftStoryMail.Descriptor;

		[DebuggerNonUserCode]
		public int ActID
		{
			get
			{
				return actID_;
			}
			set
			{
				actID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<GiftStoryMailInfo> GiftStoryMailInfo => giftStoryMailInfo_;

		[DebuggerNonUserCode]
		public CGiftStoryMail()
		{
		}

		[DebuggerNonUserCode]
		public CGiftStoryMail(CGiftStoryMail other)
			: this()
		{
			actID_ = other.actID_;
			giftStoryMailInfo_ = ((RepeatedField<GiftStoryMailInfo>)(other.giftStoryMailInfo_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CGiftStoryMail Clone()
		{
			return new CGiftStoryMail(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CGiftStoryMail)(this)).Equals((CGiftStoryMail)(other as CGiftStoryMail));
		}

		[DebuggerNonUserCode]
		public bool Equals(CGiftStoryMail other)
		{
			int num = ((other == null) ? 3 : 0);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((!((RepeatedField<GiftStoryMailInfo>)(giftStoryMailInfo_)).Equals((RepeatedField<GiftStoryMailInfo>)(other.giftStoryMailInfo_))) ? 2 : 1);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					return (byte)(0) != 0;
				case 6:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					num = ((((CGiftStoryMail)(this)).ActID != ((CGiftStoryMail)(other)).ActID) ? 7 : 4);
					break;
				case 0:
					num = ((other == this) ? 6 : 5);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 = ExprUtility.Xor((num2), (giftStoryMailInfo_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					num2 ^= ((CGiftStoryMail)(this)).ActID.GetHashCode();
					goto IL_003f;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((CGiftStoryMail)(this)).ActID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_003f;
				case 1:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_003f:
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
						goto __obf_state_1451_default;
			__obf_state_1451_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CGiftStoryMail)(this)).ActID));
				goto IL_001e;
			__obf_state_1451_1:
				((RepeatedField<GiftStoryMailInfo>)(giftStoryMailInfo_)).WriteTo(ref output, (FieldCodec<GiftStoryMailInfo>)(_repeated_giftStoryMailInfo_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_1451_2;
				}
				return;
			__obf_state_1451_default:
				if (((CGiftStoryMail)(this)).ActID != 0)
				{
					goto __obf_state_1451_0;
				}
				goto IL_001e;
			__obf_state_1451_2:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_001e:
				goto __obf_state_1451_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					num2 = ExprUtility.Add((num2), (((RepeatedField<GiftStoryMailInfo>)(giftStoryMailInfo_)).CalculateSize((FieldCodec<GiftStoryMailInfo>)(_repeated_giftStoryMailInfo_codec))));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((CGiftStoryMail)(this)).ActID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0094;
				case 0:
					{
						num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((CGiftStoryMail)(this)).ActID))));
						goto IL_0094;
					}
					IL_0094:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CGiftStoryMail other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1452_default;
			__obf_state_1452_1:
				((CGiftStoryMail)(this)).ActID = (((CGiftStoryMail)(other)).ActID);
				goto IL_0024;
			__obf_state_1452_default:
				if (((CGiftStoryMail)(other)).ActID != 0)
				{
					goto __obf_state_1452_1;
				}
				goto IL_0024;
			__obf_state_1452_2:
				{
					((RepeatedField<GiftStoryMailInfo>)(giftStoryMailInfo_)).Add((IEnumerable<GiftStoryMailInfo>)(other.giftStoryMailInfo_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0024:
				goto __obf_state_1452_2;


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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 4:
						((CGiftStoryMail)(this)).ActID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						((RepeatedField<GiftStoryMailInfo>)(giftStoryMailInfo_)).AddEntriesFrom(ref input, (FieldCodec<GiftStoryMailInfo>)(_repeated_giftStoryMailInfo_codec));
						break;
					case 0:
						num = ((num2 == (uint)18) ? 5 : 3);
						continue;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 == (uint)8) ? 4 : 0);
						continue;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					}
					break;
				}
			}
		}
	}
}
