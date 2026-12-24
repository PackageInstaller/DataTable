namespace Cfg.Myidol
{
	public sealed class CStreamerLetterTag : IMessage<CStreamerLetterTag>, IMessage, IEquatable<CStreamerLetterTag>, IDeepCloneable<CStreamerLetterTag>, IBufferMessage
	{
		private static readonly MessageParser<CStreamerLetterTag> _parser = new MessageParser<CStreamerLetterTag>(() => new CStreamerLetterTag());

		private UnknownFieldSet _unknownFields;

		public const int IpIDFieldNumber = 1;

		private global::Cfg.IpCharacter.IPCharacterEnum ipID_;

		public const int LetterTagIDListFieldNumber = 2;

		private static readonly FieldCodec<int> _repeated_letterTagIDList_codec = FieldCodec.ForInt32(((uint)18));

		private readonly RepeatedField<int> letterTagIDList_ = new RepeatedField<int>();

		public const int StreamerTagNumProbFieldNumber = 3;

		private static readonly FieldCodec<StreamerTagNumProb> _repeated_streamerTagNumProb_codec = FieldCodec.ForMessage(((uint)(26)), (MessageParser<Cfg.Myidol.StreamerTagNumProb>)(Cfg.Myidol.StreamerTagNumProb.Parser));

		private readonly RepeatedField<StreamerTagNumProb> streamerTagNumProb_ = new RepeatedField<StreamerTagNumProb>();

		[DebuggerNonUserCode]
		public static MessageParser<CStreamerLetterTag> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgMyidolReflection.Descriptor)).MessageTypes[5];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Myidol.CStreamerLetterTag.Descriptor;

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
		public RepeatedField<int> LetterTagIDList => letterTagIDList_;

		[DebuggerNonUserCode]
		public RepeatedField<StreamerTagNumProb> StreamerTagNumProb => streamerTagNumProb_;

		[DebuggerNonUserCode]
		public CStreamerLetterTag()
		{
		}

		[DebuggerNonUserCode]
		public CStreamerLetterTag(CStreamerLetterTag other)
			: this()
		{
			ipID_ = other.ipID_;
			letterTagIDList_ = ((RepeatedField<int>)(other.letterTagIDList_)).Clone();
			streamerTagNumProb_ = ((RepeatedField<Cfg.Myidol.StreamerTagNumProb>)(other.streamerTagNumProb_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CStreamerLetterTag Clone()
		{
			return new CStreamerLetterTag(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Myidol.CStreamerLetterTag)(this)).Equals((Cfg.Myidol.CStreamerLetterTag)(other as CStreamerLetterTag));
		}

		[DebuggerNonUserCode]
		public bool Equals(CStreamerLetterTag other)
		{
			int num = ((other != null) ? 7 : 6);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((((Cfg.Myidol.CStreamerLetterTag)(this)).IpID != ((Cfg.Myidol.CStreamerLetterTag)(other)).IpID) ? 8 : 3);
					break;
				case 9:
					num = ((!((RepeatedField<Cfg.Myidol.StreamerTagNumProb>)(streamerTagNumProb_)).Equals((RepeatedField<Cfg.Myidol.StreamerTagNumProb>)(other.streamerTagNumProb_))) ? 0 : 1);
					break;
				case 8:
					return (byte)(0) != 0;
				case 3:
					num = (((RepeatedField<int>)(letterTagIDList_)).Equals((RepeatedField<int>)(other.letterTagIDList_)) ? 9 : 5);
					break;
				case 0:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 4:
					return (byte)(1) != 0;
				case 7:
					num = ((other == this) ? 4 : 2);
					break;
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
				default:
					num2 = 1;
					if (((Cfg.Myidol.CStreamerLetterTag)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 0;
						continue;
					}
					goto IL_0062;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 2:
					num2 ^= letterTagIDList_.GetHashCode();
					num2 = ExprUtility.Xor((num2), (streamerTagNumProb_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					{
						num2 ^= ((Cfg.Myidol.CStreamerLetterTag)(this)).IpID.GetHashCode();
						goto IL_0062;
					}
					IL_0062:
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
						goto __obf_state_692_default;
			__obf_state_692_default:
				if (((Cfg.Myidol.CStreamerLetterTag)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_692_0;
				}
				goto IL_001e;
			__obf_state_692_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_692_2:
				((RepeatedField<int>)(letterTagIDList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_letterTagIDList_codec));
				((RepeatedField<Cfg.Myidol.StreamerTagNumProb>)(streamerTagNumProb_)).WriteTo(ref output, (FieldCodec<Cfg.Myidol.StreamerTagNumProb>)(_repeated_streamerTagNumProb_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_692_1;
				}
				return;
			__obf_state_692_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Myidol.CStreamerLetterTag)(this)).IpID));
					goto IL_001e;
				}
			IL_001e:
				goto __obf_state_692_2;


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
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Myidol.CStreamerLetterTag)(this)).IpID))));
					goto IL_0056;
				default:
					num2 = 0;
					if (((Cfg.Myidol.CStreamerLetterTag)(this)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 0;
						continue;
					}
					goto IL_0056;
				case 1:
					num2 += ((RepeatedField<int>)(letterTagIDList_)).CalculateSize((FieldCodec<int>)(_repeated_letterTagIDList_codec));
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Myidol.StreamerTagNumProb>)(streamerTagNumProb_)).CalculateSize((FieldCodec<Cfg.Myidol.StreamerTagNumProb>)(_repeated_streamerTagNumProb_codec))));
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_0056:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CStreamerLetterTag other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_693_default;
			__obf_state_693_0:
				((Cfg.Myidol.CStreamerLetterTag)(this)).IpID = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Myidol.CStreamerLetterTag)(other)).IpID);
				goto IL_0041;
			__obf_state_693_default:
				if (((Cfg.Myidol.CStreamerLetterTag)(other)).IpID != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_693_0;
				}
				goto IL_0041;
			__obf_state_693_1:
				{
					((RepeatedField<int>)(letterTagIDList_)).Add((IEnumerable<int>)(other.letterTagIDList_));
					((RepeatedField<Cfg.Myidol.StreamerTagNumProb>)(streamerTagNumProb_)).Add((IEnumerable<Cfg.Myidol.StreamerTagNumProb>)(other.streamerTagNumProb_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0041:
				goto __obf_state_693_1;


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
					case 5:
						((RepeatedField<Cfg.Myidol.StreamerTagNumProb>)(streamerTagNumProb_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Myidol.StreamerTagNumProb>)(_repeated_streamerTagNumProb_codec));
						break;
					case 8:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					default:
						num = ((num2 > (uint)16) ? 4 : 7);
						continue;
					case 1:
						if (num2 != (uint)ExprUtility.Add((2138361805), (-2138361779)))
						{
							goto IL_00f2;
						}
						num = 5;
						continue;
					case 7:
						num = ((num2 == (uint)8) ? 6 : 9);
						continue;
					case 4:
						if (num2 != (uint)18)
						{
							num = 1;
							continue;
						}
						goto IL_00fd;
					case 9:
						if (num2 != (uint)16)
						{
							goto IL_00f2;
						}
						goto IL_00fd;
					case 6:
						((Cfg.Myidol.CStreamerLetterTag)(this)).IpID = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 2:
						{
							((RepeatedField<int>)(letterTagIDList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_letterTagIDList_codec));
							break;
						}
						IL_00fd:
						num = 2;
						continue;
						IL_00f2:
						num = 8;
						continue;
					}
					break;
				}
			}
		}
	}
}
