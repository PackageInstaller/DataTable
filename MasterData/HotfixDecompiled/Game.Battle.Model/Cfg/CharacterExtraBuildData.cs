namespace Cfg
{
	public sealed class CharacterExtraBuildData : IMessage<CharacterExtraBuildData>, IMessage, IEquatable<CharacterExtraBuildData>, IDeepCloneable<CharacterExtraBuildData>, IBufferMessage
	{
		private static readonly MessageParser<CharacterExtraBuildData> _parser = new MessageParser<CharacterExtraBuildData>(() => new CharacterExtraBuildData());

		private UnknownFieldSet _unknownFields;

		public const int IpidFieldNumber = 1;

		private int ipid_;

		public const int DataFieldNumber = 2;

		private static readonly FieldCodec<CharacterAttrData> _repeated_data_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<Cfg.CharacterAttrData>)(Cfg.CharacterAttrData.Parser));

		private readonly RepeatedField<CharacterAttrData> data_ = new RepeatedField<CharacterAttrData>();

		public const int OnStageStateFieldNumber = 3;

		private EOnStageState onStageState_;

		public const int ExtraPSkillFieldNumber = 4;

		private static readonly FieldCodec<PSkillInfo> _repeated_extraPSkill_codec = FieldCodec.ForMessage(((uint)34), (MessageParser<Cfg.PSkillInfo>)(Cfg.PSkillInfo.Parser));

		private readonly RepeatedField<PSkillInfo> extraPSkill_ = new RepeatedField<PSkillInfo>();

		public const int StarLevelFieldNumber = 5;

		private int starLevel_;

		public const int StyleListFieldNumber = 6;

		private static readonly FieldCodec<CharacterStyleInfo> _repeated_styleList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Multiply((204414885), (71198922))), (MessageParser<Cfg.CharacterStyleInfo>)(Cfg.CharacterStyleInfo.Parser));

		private readonly RepeatedField<CharacterStyleInfo> styleList_ = new RepeatedField<CharacterStyleInfo>();

		public const int ExtraNumericFieldNumber = 7;

		private static readonly FieldCodec<global::Cfg.Commoneffect.ChessNumericPair> _repeated_extraNumeric_codec = FieldCodec.ForMessage(((uint)(58)), (MessageParser<Cfg.Commoneffect.ChessNumericPair>)(Cfg.Commoneffect.ChessNumericPair.Parser));

		private readonly RepeatedField<global::Cfg.Commoneffect.ChessNumericPair> extraNumeric_ = new RepeatedField<global::Cfg.Commoneffect.ChessNumericPair>();

		[DebuggerNonUserCode]
		public static MessageParser<CharacterExtraBuildData> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(TeamExtraBuildDataReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.CharacterExtraBuildData.Descriptor;

		[DebuggerNonUserCode]
		public int Ipid
		{
			get
			{
				return ipid_;
			}
			set
			{
				ipid_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<CharacterAttrData> Data => data_;

		[DebuggerNonUserCode]
		public EOnStageState OnStageState
		{
			get
			{
				return onStageState_;
			}
			set
			{
				onStageState_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<PSkillInfo> ExtraPSkill => extraPSkill_;

		[DebuggerNonUserCode]
		public int StarLevel
		{
			get
			{
				return starLevel_;
			}
			set
			{
				starLevel_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<CharacterStyleInfo> StyleList => styleList_;

		[DebuggerNonUserCode]
		public RepeatedField<global::Cfg.Commoneffect.ChessNumericPair> ExtraNumeric => extraNumeric_;

		[DebuggerNonUserCode]
		public CharacterExtraBuildData()
		{
		}

		[DebuggerNonUserCode]
		public CharacterExtraBuildData(CharacterExtraBuildData other)
			: this()
		{
			ipid_ = other.ipid_;
			data_ = ((RepeatedField<Cfg.CharacterAttrData>)(other.data_)).Clone();
			onStageState_ = other.onStageState_;
			extraPSkill_ = ((RepeatedField<Cfg.PSkillInfo>)(other.extraPSkill_)).Clone();
			starLevel_ = other.starLevel_;
			styleList_ = ((RepeatedField<Cfg.CharacterStyleInfo>)(other.styleList_)).Clone();
			extraNumeric_ = ((RepeatedField<Cfg.Commoneffect.ChessNumericPair>)(other.extraNumeric_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CharacterExtraBuildData Clone()
		{
			return new CharacterExtraBuildData(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.CharacterExtraBuildData)(this)).Equals((Cfg.CharacterExtraBuildData)(other as CharacterExtraBuildData));
		}

		[DebuggerNonUserCode]
		public bool Equals(CharacterExtraBuildData other)
		{
			int num = ((other == null) ? 16 : 7);
			while (true)
			{
				switch (num)
				{
				case 12:
					num = ((((Cfg.CharacterExtraBuildData)(this)).StarLevel == ((Cfg.CharacterExtraBuildData)(other)).StarLevel) ? 8 : 0);
					break;
				case 17:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 11:
					return (byte)(0) != 0;
				case 8:
					num = ((!((RepeatedField<Cfg.CharacterStyleInfo>)(styleList_)).Equals((RepeatedField<Cfg.CharacterStyleInfo>)(other.styleList_))) ? 10 : 15);
					break;
				case 9:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 13:
					num = (((RepeatedField<Cfg.PSkillInfo>)(extraPSkill_)).Equals((RepeatedField<Cfg.PSkillInfo>)(other.extraPSkill_)) ? 12 : 1);
					break;
				case 15:
					num = ((!((RepeatedField<Cfg.Commoneffect.ChessNumericPair>)(extraNumeric_)).Equals((RepeatedField<Cfg.Commoneffect.ChessNumericPair>)(other.extraNumeric_))) ? 5 : 4);
					break;
				case 6:
					num = ((((Cfg.CharacterExtraBuildData)(this)).Ipid != ((Cfg.CharacterExtraBuildData)(other)).Ipid) ? 3 : 14);
					break;
				case 14:
					num = ((!((RepeatedField<Cfg.CharacterAttrData>)(data_)).Equals((RepeatedField<Cfg.CharacterAttrData>)(other.data_))) ? 17 : 2);
					break;
				case 3:
					return (byte)(0) != 0;
				case 2:
					num = ((((Cfg.CharacterExtraBuildData)(this)).OnStageState != ((Cfg.CharacterExtraBuildData)(other)).OnStageState) ? 11 : 13);
					break;
				case 7:
					num = ((other != this) ? 6 : 9);
					break;
				case 10:
					return (byte)(0) != 0;
				case 4:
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
				case 4:
					num2 ^= styleList_.GetHashCode();
					num2 ^= extraNumeric_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 3:
					num2 ^= ((Cfg.CharacterExtraBuildData)(this)).Ipid.GetHashCode();
					goto IL_00b6;
				case 7:
					num2 = ExprUtility.Xor((num2), (((Cfg.CharacterExtraBuildData)(this)).StarLevel.GetHashCode()));
					goto IL_0126;
				case 1:
					num2 ^= extraPSkill_.GetHashCode();
					if (((Cfg.CharacterExtraBuildData)(this)).StarLevel != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0126;
				case 6:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					num2 = ExprUtility.Xor((num2), (data_.GetHashCode()));
					if (((Cfg.CharacterExtraBuildData)(this)).OnStageState != EOnStageState.Noraml)
					{
						num = 2;
						continue;
					}
					goto IL_00c1;
				case 2:
					num2 ^= ((Cfg.CharacterExtraBuildData)(this)).OnStageState.GetHashCode();
					goto IL_00c1;
				default:
					{
						num2 = 1;
						if (((Cfg.CharacterExtraBuildData)(this)).Ipid != 0)
						{
							num = 3;
							continue;
						}
						goto IL_00b6;
					}
					IL_00b6:
					num = 5;
					continue;
					IL_00c1:
					num = 1;
					continue;
					IL_0126:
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
						goto __obf_state_12_default;
			__obf_state_12_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_12_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((878968331), (-878968291)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.CharacterExtraBuildData)(this)).StarLevel));
				goto IL_011d;
			__obf_state_12_6:
				((RepeatedField<Cfg.CharacterStyleInfo>)(styleList_)).WriteTo(ref output, (FieldCodec<Cfg.CharacterStyleInfo>)(_repeated_styleList_codec));
				((RepeatedField<Cfg.Commoneffect.ChessNumericPair>)(extraNumeric_)).WriteTo(ref output, (FieldCodec<Cfg.Commoneffect.ChessNumericPair>)(_repeated_extraNumeric_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_12_0;
				}
				return;
			__obf_state_12_default:
				if (((Cfg.CharacterExtraBuildData)(this)).Ipid != 0)
				{
					goto __obf_state_12_3;
				}
				goto IL_0112;
			__obf_state_12_4:
				((RepeatedField<Cfg.CharacterAttrData>)(data_)).WriteTo(ref output, (FieldCodec<Cfg.CharacterAttrData>)(_repeated_data_codec));
				if (((Cfg.CharacterExtraBuildData)(this)).OnStageState != EOnStageState.Noraml)
				{
					goto __obf_state_12_1;
				}
				goto IL_0180;
			__obf_state_12_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.CharacterExtraBuildData)(this)).Ipid));
				goto IL_0112;
			__obf_state_12_2:
				((RepeatedField<Cfg.PSkillInfo>)(extraPSkill_)).WriteTo(ref output, (FieldCodec<Cfg.PSkillInfo>)(_repeated_extraPSkill_codec));
				if (((Cfg.CharacterExtraBuildData)(this)).StarLevel != 0)
				{
					goto __obf_state_12_7;
				}
				goto IL_011d;
			__obf_state_12_1:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.CharacterExtraBuildData)(this)).OnStageState));
					goto IL_0180;
				}
			IL_0180:
				goto __obf_state_12_2;
			IL_011d:
				goto __obf_state_12_6;
			IL_0112:
				goto __obf_state_12_4;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.CharacterExtraBuildData)(this)).OnStageState));
					goto IL_0031;
				case 3:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 5:
					num2 += ((RepeatedField<Cfg.CharacterAttrData>)(data_)).CalculateSize((FieldCodec<Cfg.CharacterAttrData>)(_repeated_data_codec));
					if (((Cfg.CharacterExtraBuildData)(this)).OnStageState != EOnStageState.Noraml)
					{
						num = 1;
						continue;
					}
					goto IL_0031;
				case 4:
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.PSkillInfo>)(extraPSkill_)).CalculateSize((FieldCodec<Cfg.PSkillInfo>)(_repeated_extraPSkill_codec))));
					if (((Cfg.CharacterExtraBuildData)(this)).StarLevel != 0)
					{
						num = 0;
						continue;
					}
					goto IL_01b9;
				case 2:
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.CharacterStyleInfo>)(styleList_)).CalculateSize((FieldCodec<Cfg.CharacterStyleInfo>)(_repeated_styleList_codec))));
					num2 += ((RepeatedField<Cfg.Commoneffect.ChessNumericPair>)(extraNumeric_)).CalculateSize((FieldCodec<Cfg.Commoneffect.ChessNumericPair>)(_repeated_extraNumeric_codec));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.CharacterExtraBuildData)(this)).Ipid));
					goto IL_00fc;
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.CharacterExtraBuildData)(this)).StarLevel))))));
					goto IL_01b9;
				default:
					{
						num2 = 0;
						if (((Cfg.CharacterExtraBuildData)(this)).Ipid != 0)
						{
							num = 7;
							continue;
						}
						goto IL_00fc;
					}
					IL_0031:
					num = 4;
					continue;
					IL_00fc:
					num = 5;
					continue;
					IL_01b9:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CharacterExtraBuildData other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_13_default;
			__obf_state_13_1:
				((Cfg.CharacterExtraBuildData)(this)).Ipid = (((Cfg.CharacterExtraBuildData)(other)).Ipid);
				goto IL_011b;
			__obf_state_13_4:
				((Cfg.CharacterExtraBuildData)(this)).StarLevel = (((Cfg.CharacterExtraBuildData)(other)).StarLevel);
				goto IL_00fa;
			__obf_state_13_3:
				((RepeatedField<Cfg.CharacterAttrData>)(data_)).Add((IEnumerable<Cfg.CharacterAttrData>)(other.data_));
				if (((Cfg.CharacterExtraBuildData)(other)).OnStageState != EOnStageState.Noraml)
				{
					goto __obf_state_13_6;
				}
				goto IL_0110;
			__obf_state_13_6:
				((Cfg.CharacterExtraBuildData)(this)).OnStageState = (Cfg.EOnStageState)((int)((Cfg.CharacterExtraBuildData)(other)).OnStageState);
				goto IL_0110;
			__obf_state_13_0:
				((RepeatedField<Cfg.PSkillInfo>)(extraPSkill_)).Add((IEnumerable<Cfg.PSkillInfo>)(other.extraPSkill_));
				if (((Cfg.CharacterExtraBuildData)(other)).StarLevel != 0)
				{
					goto __obf_state_13_4;
				}
				goto IL_00fa;
			__obf_state_13_default:
				if (((Cfg.CharacterExtraBuildData)(other)).Ipid != 0)
				{
					goto __obf_state_13_1;
				}
				goto IL_011b;
			__obf_state_13_5:
				{
					((RepeatedField<Cfg.CharacterStyleInfo>)(styleList_)).Add((IEnumerable<Cfg.CharacterStyleInfo>)(other.styleList_));
					((RepeatedField<Cfg.Commoneffect.ChessNumericPair>)(extraNumeric_)).Add((IEnumerable<Cfg.Commoneffect.ChessNumericPair>)(other.extraNumeric_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00fa:
				goto __obf_state_13_5;
			IL_011b:
				goto __obf_state_13_3;
			IL_0110:
				goto __obf_state_13_0;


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
					case 6:
						num = ((num2 != (uint)34) ? 11 : 15);
						continue;
					case 2:
						if (num2 == (uint)ExprUtility.Multiply((1449687789), (-2044524574)))
						{
							num = 1;
							continue;
						}
						goto IL_0140;
					case 17:
						((Cfg.CharacterExtraBuildData)(this)).StarLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 <= (uint)(24)) ? 5 : 7);
						continue;
					case 13:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 10:
						if (num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341)))
						{
							goto IL_0140;
						}
						num = 0;
						continue;
					case 5:
						num = ((num2 != (uint)8) ? 16 : 14);
						continue;
					case 15:
						((RepeatedField<Cfg.PSkillInfo>)(extraPSkill_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.PSkillInfo>)(_repeated_extraPSkill_codec));
						break;
					case 11:
						if (num2 != (uint)(40))
						{
							goto IL_0140;
						}
						num = 17;
						continue;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 12;
						continue;
					case 7:
						num = ((num2 > (uint)(40)) ? 9 : 6);
						continue;
					case 8:
						((RepeatedField<Cfg.CharacterStyleInfo>)(styleList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.CharacterStyleInfo>)(_repeated_styleList_codec));
						break;
					case 14:
						((Cfg.CharacterExtraBuildData)(this)).Ipid = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						((RepeatedField<Cfg.Commoneffect.ChessNumericPair>)(extraNumeric_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Commoneffect.ChessNumericPair>)(_repeated_extraNumeric_codec));
						break;
					case 0:
						((Cfg.CharacterExtraBuildData)(this)).OnStageState = (Cfg.EOnStageState)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 9:
						num = ((num2 == (uint)ExprUtility.Multiply((204414885), (71198922))) ? 8 : 2);
						continue;
					case 3:
						((RepeatedField<Cfg.CharacterAttrData>)(data_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.CharacterAttrData>)(_repeated_data_codec));
						break;
					case 16:
						{
							num = ((num2 == (uint)18) ? 3 : 10);
							continue;
						}
						IL_0140:
						num = 13;
						continue;
					}
					break;
				}
			}
		}
	}
}
