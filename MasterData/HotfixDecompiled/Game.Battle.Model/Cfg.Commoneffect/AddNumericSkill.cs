namespace Cfg.Commoneffect
{
	public sealed class AddNumericSkill : IMessage<AddNumericSkill>, IMessage, IEquatable<AddNumericSkill>, IDeepCloneable<AddNumericSkill>, IBufferMessage
	{
		private static readonly MessageParser<AddNumericSkill> _parser = new MessageParser<AddNumericSkill>(() => new AddNumericSkill());

		private UnknownFieldSet _unknownFields;

		public const int NumericListFieldNumber = 1;

		private static readonly FieldCodec<ChessNumericPair> _repeated_numericList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-201418147), (201418157))), (MessageParser<Cfg.Commoneffect.ChessNumericPair>)(Cfg.Commoneffect.ChessNumericPair.Parser));

		private readonly RepeatedField<ChessNumericPair> numericList_ = new RepeatedField<ChessNumericPair>();

		public const int DescTextIDFieldNumber = 2;

		private int descTextID_;

		[DebuggerNonUserCode]
		public static MessageParser<AddNumericSkill> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[17];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.AddNumericSkill.Descriptor;

		[DebuggerNonUserCode]
		public RepeatedField<ChessNumericPair> NumericList => numericList_;

		[DebuggerNonUserCode]
		public int DescTextID
		{
			get
			{
				return descTextID_;
			}
			set
			{
				descTextID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public AddNumericSkill()
		{
		}

		[DebuggerNonUserCode]
		public AddNumericSkill(AddNumericSkill other)
			: this()
		{
			numericList_ = ((RepeatedField<Cfg.Commoneffect.ChessNumericPair>)(other.numericList_)).Clone();
			descTextID_ = other.descTextID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public AddNumericSkill Clone()
		{
			return new AddNumericSkill(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.AddNumericSkill)(this)).Equals((Cfg.Commoneffect.AddNumericSkill)(other as AddNumericSkill));
		}

		[DebuggerNonUserCode]
		public bool Equals(AddNumericSkill other)
		{
			int num = ((other == null) ? 1 : 5);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((((Cfg.Commoneffect.AddNumericSkill)(this)).DescTextID == ((Cfg.Commoneffect.AddNumericSkill)(other)).DescTextID) ? 3 : 6);
					break;
				case 0:
					num = (((RepeatedField<Cfg.Commoneffect.ChessNumericPair>)(numericList_)).Equals((RepeatedField<Cfg.Commoneffect.ChessNumericPair>)(other.numericList_)) ? 4 : 2);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((other != this) ? 0 : 7);
					break;
				case 6:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)(1) != 0;
				case 3:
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
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					num2 ^= numericList_.GetHashCode();
					if (((Cfg.Commoneffect.AddNumericSkill)(this)).DescTextID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0061;
				case 0:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					{
						num2 ^= ((Cfg.Commoneffect.AddNumericSkill)(this)).DescTextID.GetHashCode();
						goto IL_0061;
					}
					IL_0061:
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
						goto __obf_state_1077_default;
			__obf_state_1077_1:
				if (_unknownFields != null)
				{
					goto __obf_state_1077_3;
				}
				return;
			__obf_state_1077_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1077_default:
				((RepeatedField<Cfg.Commoneffect.ChessNumericPair>)(numericList_)).WriteTo(ref output, (FieldCodec<Cfg.Commoneffect.ChessNumericPair>)(_repeated_numericList_codec));
				if (((Cfg.Commoneffect.AddNumericSkill)(this)).DescTextID != 0)
				{
					goto __obf_state_1077_2;
				}
				goto IL_003e;
			__obf_state_1077_2:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.AddNumericSkill)(this)).DescTextID));
					goto IL_003e;
				}
			IL_003e:
				goto __obf_state_1077_1;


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
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = 0;
					num2 += ((RepeatedField<Cfg.Commoneffect.ChessNumericPair>)(numericList_)).CalculateSize((FieldCodec<Cfg.Commoneffect.ChessNumericPair>)(_repeated_numericList_codec));
					if (((Cfg.Commoneffect.AddNumericSkill)(this)).DescTextID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00ad;
				case 1:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.AddNumericSkill)(this)).DescTextID))));
					goto IL_00ad;
				case 3:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_00ad:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(AddNumericSkill other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1078_default;
			__obf_state_1078_default:
				((RepeatedField<Cfg.Commoneffect.ChessNumericPair>)(numericList_)).Add((IEnumerable<Cfg.Commoneffect.ChessNumericPair>)(other.numericList_));
				if (((Cfg.Commoneffect.AddNumericSkill)(other)).DescTextID != 0)
				{
					goto __obf_state_1078_2;
				}
				goto IL_0067;
			__obf_state_1078_2:
				((Cfg.Commoneffect.AddNumericSkill)(this)).DescTextID = (((Cfg.Commoneffect.AddNumericSkill)(other)).DescTextID);
				goto IL_0067;
			__obf_state_1078_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0067:
				goto __obf_state_1078_1;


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
					default:
						num = ((num2 == (uint)ExprUtility.Add((-201418147), (201418157))) ? 3 : 5);
						continue;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((RepeatedField<Cfg.Commoneffect.ChessNumericPair>)(numericList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Commoneffect.ChessNumericPair>)(_repeated_numericList_codec));
						break;
					case 2:
						((Cfg.Commoneffect.AddNumericSkill)(this)).DescTextID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						num = ((num2 == (uint)16) ? 2 : 1);
						continue;
					}
					break;
				}
			}
		}
	}
}
