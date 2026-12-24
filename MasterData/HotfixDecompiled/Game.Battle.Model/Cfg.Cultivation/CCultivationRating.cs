namespace Cfg.Cultivation
{
	public sealed class CCultivationRating : IMessage<CCultivationRating>, IMessage, IEquatable<CCultivationRating>, IDeepCloneable<CCultivationRating>, IBufferMessage
	{
		private static readonly MessageParser<CCultivationRating> _parser = new MessageParser<CCultivationRating>(() => new CCultivationRating());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIDFieldNumber = 1;

		private int scriptID_;

		public const int CultivationRatingListFieldNumber = 2;

		private static readonly FieldCodec<CultivationRating> _repeated_cultivationRatingList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<Cfg.Cultivation.CultivationRating>)(Cfg.Cultivation.CultivationRating.Parser));

		private readonly RepeatedField<CultivationRating> cultivationRatingList_ = new RepeatedField<CultivationRating>();

		[DebuggerNonUserCode]
		public static MessageParser<CCultivationRating> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[0x663CB294 ^ 1715253903];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.CCultivationRating.Descriptor;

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
		public RepeatedField<CultivationRating> CultivationRatingList => cultivationRatingList_;

		[DebuggerNonUserCode]
		public CCultivationRating()
		{
		}

		[DebuggerNonUserCode]
		public CCultivationRating(CCultivationRating other)
			: this()
		{
			scriptID_ = other.scriptID_;
			cultivationRatingList_ = ((RepeatedField<Cfg.Cultivation.CultivationRating>)(other.cultivationRatingList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CCultivationRating Clone()
		{
			return new CCultivationRating(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Cultivation.CCultivationRating)(this)).Equals((Cfg.Cultivation.CCultivationRating)(other as CCultivationRating));
		}

		[DebuggerNonUserCode]
		public bool Equals(CCultivationRating other)
		{
			int num = ((other == null) ? 3 : 4);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((other == this) ? 2 : 1);
					break;
				case 5:
					num = ((!((RepeatedField<Cfg.Cultivation.CultivationRating>)(cultivationRatingList_)).Equals((RepeatedField<Cfg.Cultivation.CultivationRating>)(other.cultivationRatingList_))) ? 6 : 0);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					num = ((((Cfg.Cultivation.CCultivationRating)(this)).ScriptID == ((Cfg.Cultivation.CCultivationRating)(other)).ScriptID) ? 5 : 7);
					break;
				case 6:
					return (byte)(0) != 0;
				case 2:
					return (byte)(1) != 0;
				case 7:
					return (byte)(0) != 0;
				case 0:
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
					if (((Cfg.Cultivation.CCultivationRating)(this)).ScriptID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_001e;
				case 2:
					num2 ^= ((Cfg.Cultivation.CCultivationRating)(this)).ScriptID.GetHashCode();
					goto IL_001e;
				case 0:
					num2 ^= cultivationRatingList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 1:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_001e:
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
						goto __obf_state_955_default;
			__obf_state_955_default:
				if (((Cfg.Cultivation.CCultivationRating)(this)).ScriptID != 0)
				{
					goto __obf_state_955_2;
				}
				goto IL_002e;
			__obf_state_955_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationRating)(this)).ScriptID));
				goto IL_002e;
			__obf_state_955_0:
				((RepeatedField<Cfg.Cultivation.CultivationRating>)(cultivationRatingList_)).WriteTo(ref output, (FieldCodec<Cfg.Cultivation.CultivationRating>)(_repeated_cultivationRatingList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_955_1;
				}
				return;
			__obf_state_955_1:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_002e:
				goto __obf_state_955_0;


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
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Cultivation.CCultivationRating)(this)).ScriptID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0070;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 0:
					num2 += ((RepeatedField<Cfg.Cultivation.CultivationRating>)(cultivationRatingList_)).CalculateSize((FieldCodec<Cfg.Cultivation.CultivationRating>)(_repeated_cultivationRatingList_codec));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 2:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationRating)(this)).ScriptID));
						goto IL_0070;
					}
					IL_0070:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CCultivationRating other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_956_default;
			__obf_state_956_default:
				if (((Cfg.Cultivation.CCultivationRating)(other)).ScriptID != 0)
				{
					goto __obf_state_956_1;
				}
				goto IL_0034;
			__obf_state_956_1:
				((Cfg.Cultivation.CCultivationRating)(this)).ScriptID = (((Cfg.Cultivation.CCultivationRating)(other)).ScriptID);
				goto IL_0034;
			__obf_state_956_0:
				{
					((RepeatedField<Cfg.Cultivation.CultivationRating>)(cultivationRatingList_)).Add((IEnumerable<Cfg.Cultivation.CultivationRating>)(other.cultivationRatingList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0034:
				goto __obf_state_956_0;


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
					case 0:
						num = ((num2 != (uint)18) ? 3 : 2);
						continue;
					default:
						num = ((num2 == (uint)8) ? 4 : 0);
						continue;
					case 4:
						((Cfg.Cultivation.CCultivationRating)(this)).ScriptID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((RepeatedField<Cfg.Cultivation.CultivationRating>)(cultivationRatingList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Cultivation.CultivationRating>)(_repeated_cultivationRatingList_codec));
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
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
