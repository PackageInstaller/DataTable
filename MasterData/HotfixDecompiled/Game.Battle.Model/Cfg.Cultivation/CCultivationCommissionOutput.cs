namespace Cfg.Cultivation
{
	public sealed class CCultivationCommissionOutput : IMessage<CCultivationCommissionOutput>, IMessage, IEquatable<CCultivationCommissionOutput>, IDeepCloneable<CCultivationCommissionOutput>, IBufferMessage
	{
		private static readonly MessageParser<CCultivationCommissionOutput> _parser = new MessageParser<CCultivationCommissionOutput>(() => new CCultivationCommissionOutput());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIDFieldNumber = 1;

		private int scriptID_;

		public const int DifficultyFieldNumber = 2;

		private int difficulty_;

		public const int CommissionChessCardCfgListFieldNumber = 3;

		private static readonly FieldCodec<CommissionChessCardCfg> _repeated_commissionChessCardCfgList_codec = FieldCodec.ForMessage(((uint)(26)), (MessageParser<Cfg.Cultivation.CommissionChessCardCfg>)(Cfg.Cultivation.CommissionChessCardCfg.Parser));

		private readonly RepeatedField<CommissionChessCardCfg> commissionChessCardCfgList_ = new RepeatedField<CommissionChessCardCfg>();

		public const int MaxTimesFieldNumber = 4;

		private int maxTimes_;

		public const int OwnCardUpdateProbabilityFieldNumber = 5;

		private int ownCardUpdateProbability_;

		public const int GiveAssistCardExpFieldNumber = 6;

		private int giveAssistCardExp_;

		public const int DurabilityGetFieldNumber = 7;

		private int durabilityGet_;

		[DebuggerNonUserCode]
		public static MessageParser<CCultivationCommissionOutput> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[6];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.CCultivationCommissionOutput.Descriptor;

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
		public int Difficulty
		{
			get
			{
				return difficulty_;
			}
			set
			{
				difficulty_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<CommissionChessCardCfg> CommissionChessCardCfgList => commissionChessCardCfgList_;

		[DebuggerNonUserCode]
		public int MaxTimes
		{
			get
			{
				return maxTimes_;
			}
			set
			{
				maxTimes_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int OwnCardUpdateProbability
		{
			get
			{
				return ownCardUpdateProbability_;
			}
			set
			{
				ownCardUpdateProbability_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int GiveAssistCardExp
		{
			get
			{
				return giveAssistCardExp_;
			}
			set
			{
				giveAssistCardExp_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int DurabilityGet
		{
			get
			{
				return durabilityGet_;
			}
			set
			{
				durabilityGet_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CCultivationCommissionOutput()
		{
		}

		[DebuggerNonUserCode]
		public CCultivationCommissionOutput(CCultivationCommissionOutput other)
			: this()
		{
			scriptID_ = other.scriptID_;
			difficulty_ = other.difficulty_;
			commissionChessCardCfgList_ = ((RepeatedField<Cfg.Cultivation.CommissionChessCardCfg>)(other.commissionChessCardCfgList_)).Clone();
			maxTimes_ = other.maxTimes_;
			ownCardUpdateProbability_ = other.ownCardUpdateProbability_;
			giveAssistCardExp_ = other.giveAssistCardExp_;
			durabilityGet_ = other.durabilityGet_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CCultivationCommissionOutput Clone()
		{
			return new CCultivationCommissionOutput(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Cultivation.CCultivationCommissionOutput)(this)).Equals((Cfg.Cultivation.CCultivationCommissionOutput)(other as CCultivationCommissionOutput));
		}

		[DebuggerNonUserCode]
		public bool Equals(CCultivationCommissionOutput other)
		{
			int num = ((other == null) ? 1 : 7);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 4:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					return (byte)(0) != 0;
				case 12:
					num = ((((Cfg.Cultivation.CCultivationCommissionOutput)(this)).GiveAssistCardExp != ((Cfg.Cultivation.CCultivationCommissionOutput)(other)).GiveAssistCardExp) ? 4 : 10);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					num = ((((Cfg.Cultivation.CCultivationCommissionOutput)(this)).DurabilityGet != ((Cfg.Cultivation.CCultivationCommissionOutput)(other)).DurabilityGet) ? 2 : 11);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 16:
					return (byte)(0) != 0;
				case 15:
					num = (((RepeatedField<Cfg.Cultivation.CommissionChessCardCfg>)(commissionChessCardCfgList_)).Equals((RepeatedField<Cfg.Cultivation.CommissionChessCardCfg>)(other.commissionChessCardCfgList_)) ? 5 : 17);
					break;
				case 7:
					num = ((other == this) ? 9 : 3);
					break;
				case 13:
					num = ((((Cfg.Cultivation.CCultivationCommissionOutput)(this)).Difficulty == ((Cfg.Cultivation.CCultivationCommissionOutput)(other)).Difficulty) ? 15 : 16);
					break;
				case 3:
					num = ((((Cfg.Cultivation.CCultivationCommissionOutput)(this)).ScriptID != ((Cfg.Cultivation.CCultivationCommissionOutput)(other)).ScriptID) ? 6 : 13);
					break;
				case 0:
					return (byte)(0) != 0;
				case 14:
					num = ((((Cfg.Cultivation.CCultivationCommissionOutput)(this)).OwnCardUpdateProbability != ((Cfg.Cultivation.CCultivationCommissionOutput)(other)).OwnCardUpdateProbability) ? 0 : 12);
					break;
				case 5:
					num = ((((Cfg.Cultivation.CCultivationCommissionOutput)(this)).MaxTimes == ((Cfg.Cultivation.CCultivationCommissionOutput)(other)).MaxTimes) ? 14 : 8);
					break;
				case 9:
					return (byte)(1) != 0;
				case 17:
					return (byte)(0) != 0;
				case 11:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 9;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num2 ^= commissionChessCardCfgList_.GetHashCode();
					if (((Cfg.Cultivation.CCultivationCommissionOutput)(this)).MaxTimes != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00f0;
				case 0:
					if (((Cfg.Cultivation.CCultivationCommissionOutput)(this)).OwnCardUpdateProbability != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0139;
				case 13:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 1:
					num2 ^= ((Cfg.Cultivation.CCultivationCommissionOutput)(this)).GiveAssistCardExp.GetHashCode();
					goto IL_0090;
				case 7:
					num2 ^= ((Cfg.Cultivation.CCultivationCommissionOutput)(this)).MaxTimes.GetHashCode();
					goto IL_00f0;
				case 5:
					num2 ^= ((Cfg.Cultivation.CCultivationCommissionOutput)(this)).DurabilityGet.GetHashCode();
					goto IL_0223;
				case 12:
					num2 ^= ((Cfg.Cultivation.CCultivationCommissionOutput)(this)).Difficulty.GetHashCode();
					goto IL_01fd;
				case 10:
					if (((Cfg.Cultivation.CCultivationCommissionOutput)(this)).DurabilityGet != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0223;
				case 2:
					if (_unknownFields != null)
					{
						num = 13;
						continue;
					}
					break;
				case 11:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.CCultivationCommissionOutput)(this)).ScriptID.GetHashCode()));
					goto IL_018f;
				default:
					num2 = 1;
					if (((Cfg.Cultivation.CCultivationCommissionOutput)(this)).ScriptID != 0)
					{
						num = 11;
						continue;
					}
					goto IL_018f;
				case 3:
					if (((Cfg.Cultivation.CCultivationCommissionOutput)(this)).GiveAssistCardExp != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0090;
				case 8:
					if (((Cfg.Cultivation.CCultivationCommissionOutput)(this)).Difficulty != 0)
					{
						num = 12;
						continue;
					}
					goto IL_01fd;
				case 4:
					{
						num2 ^= ((Cfg.Cultivation.CCultivationCommissionOutput)(this)).OwnCardUpdateProbability.GetHashCode();
						goto IL_0139;
					}
					IL_00f0:
					num = 0;
					continue;
					IL_018f:
					num = 8;
					continue;
					IL_0139:
					num = 3;
					continue;
					IL_01fd:
					num = 6;
					continue;
					IL_0223:
					num = 2;
					continue;
					IL_0090:
					num = 10;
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
						goto __obf_state_913_default;
			__obf_state_913_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationCommissionOutput)(this)).ScriptID));
				goto IL_01be;
			__obf_state_913_3:
				if (((Cfg.Cultivation.CCultivationCommissionOutput)(this)).Difficulty != 0)
				{
					goto __obf_state_913_5;
				}
				goto IL_024a;
			__obf_state_913_9:
				if (((Cfg.Cultivation.CCultivationCommissionOutput)(this)).OwnCardUpdateProbability != 0)
				{
					goto __obf_state_913_13;
				}
				goto IL_00d1;
			__obf_state_913_0:
				if (_unknownFields != null)
				{
					goto __obf_state_913_6;
				}
				return;
			__obf_state_913_6:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_913_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationCommissionOutput)(this)).GiveAssistCardExp));
				goto IL_0288;
			__obf_state_913_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationCommissionOutput)(this)).DurabilityGet));
				goto IL_00b9;
			__obf_state_913_default:
				if (((Cfg.Cultivation.CCultivationCommissionOutput)(this)).ScriptID != 0)
				{
					goto __obf_state_913_10;
				}
				goto IL_01be;
			__obf_state_913_7:
				if (((Cfg.Cultivation.CCultivationCommissionOutput)(this)).GiveAssistCardExp != 0)
				{
					goto __obf_state_913_11;
				}
				goto IL_0288;
			__obf_state_913_2:
				if (((Cfg.Cultivation.CCultivationCommissionOutput)(this)).DurabilityGet != 0)
				{
					goto __obf_state_913_12;
				}
				goto IL_00b9;
			__obf_state_913_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationCommissionOutput)(this)).Difficulty));
				goto IL_024a;
			__obf_state_913_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationCommissionOutput)(this)).OwnCardUpdateProbability));
				goto IL_00d1;
			__obf_state_913_1:
				((RepeatedField<Cfg.Cultivation.CommissionChessCardCfg>)(commissionChessCardCfgList_)).WriteTo(ref output, (FieldCodec<Cfg.Cultivation.CommissionChessCardCfg>)(_repeated_commissionChessCardCfgList_codec));
				if (((Cfg.Cultivation.CCultivationCommissionOutput)(this)).MaxTimes != 0)
				{
					goto __obf_state_913_8;
				}
				goto IL_0255;
			__obf_state_913_8:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.CCultivationCommissionOutput)(this)).MaxTimes));
					goto IL_0255;
				}
			IL_0255:
				goto __obf_state_913_9;
			IL_00d1:
				goto __obf_state_913_7;
			IL_01be:
				goto __obf_state_913_3;
			IL_00b9:
				goto __obf_state_913_0;
			IL_0288:
				goto __obf_state_913_2;
			IL_024a:
				goto __obf_state_913_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 9;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationCommissionOutput)(this)).OwnCardUpdateProbability));
					goto IL_02b3;
				case 1:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationCommissionOutput)(this)).GiveAssistCardExp))));
					goto IL_0231;
				case 8:
					num2 += ((RepeatedField<Cfg.Cultivation.CommissionChessCardCfg>)(commissionChessCardCfgList_)).CalculateSize((FieldCodec<Cfg.Cultivation.CommissionChessCardCfg>)(_repeated_commissionChessCardCfgList_codec));
					if (((Cfg.Cultivation.CCultivationCommissionOutput)(this)).MaxTimes != 0)
					{
						num = 12;
						continue;
					}
					goto IL_0110;
				case 13:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationCommissionOutput)(this)).Difficulty))));
					goto IL_01bb;
				case 3:
					if (((Cfg.Cultivation.CCultivationCommissionOutput)(this)).Difficulty != 0)
					{
						num = 13;
						continue;
					}
					goto IL_01bb;
				case 5:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 12:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationCommissionOutput)(this)).MaxTimes))));
					goto IL_0110;
				case 11:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((Cfg.Cultivation.CCultivationCommissionOutput)(this)).ScriptID != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0292;
				case 2:
					if (((Cfg.Cultivation.CCultivationCommissionOutput)(this)).GiveAssistCardExp != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0231;
				case 6:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationCommissionOutput)(this)).DurabilityGet))));
					goto IL_0072;
				case 10:
					if (((Cfg.Cultivation.CCultivationCommissionOutput)(this)).OwnCardUpdateProbability != 0)
					{
						num = 0;
						continue;
					}
					goto IL_02b3;
				case 7:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.CCultivationCommissionOutput)(this)).ScriptID))));
					goto IL_0292;
				case 4:
					{
						if (((Cfg.Cultivation.CCultivationCommissionOutput)(this)).DurabilityGet != 0)
						{
							num = 6;
							continue;
						}
						goto IL_0072;
					}
					IL_02b3:
					num = 2;
					continue;
					IL_0072:
					num = 11;
					continue;
					IL_0110:
					num = 10;
					continue;
					IL_0292:
					num = 3;
					continue;
					IL_0231:
					num = 4;
					continue;
					IL_01bb:
					num = 8;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CCultivationCommissionOutput other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_914_default;
			__obf_state_914_12:
				if (((Cfg.Cultivation.CCultivationCommissionOutput)(other)).GiveAssistCardExp != 0)
				{
					goto __obf_state_914_4;
				}
				goto IL_004b;
			__obf_state_914_6:
				((Cfg.Cultivation.CCultivationCommissionOutput)(this)).MaxTimes = (((Cfg.Cultivation.CCultivationCommissionOutput)(other)).MaxTimes);
				goto IL_0053;
			__obf_state_914_4:
				((Cfg.Cultivation.CCultivationCommissionOutput)(this)).GiveAssistCardExp = (((Cfg.Cultivation.CCultivationCommissionOutput)(other)).GiveAssistCardExp);
				goto IL_004b;
			__obf_state_914_10:
				if (((Cfg.Cultivation.CCultivationCommissionOutput)(other)).DurabilityGet != 0)
				{
					goto __obf_state_914_11;
				}
				goto IL_01de;
			__obf_state_914_default:
				if (((Cfg.Cultivation.CCultivationCommissionOutput)(other)).ScriptID != 0)
				{
					goto __obf_state_914_5;
				}
				goto IL_00b7;
			__obf_state_914_0:
				if (((Cfg.Cultivation.CCultivationCommissionOutput)(other)).Difficulty != 0)
				{
					goto __obf_state_914_2;
				}
				goto IL_01e9;
			__obf_state_914_5:
				((Cfg.Cultivation.CCultivationCommissionOutput)(this)).ScriptID = (((Cfg.Cultivation.CCultivationCommissionOutput)(other)).ScriptID);
				goto IL_00b7;
			__obf_state_914_8:
				((RepeatedField<Cfg.Cultivation.CommissionChessCardCfg>)(commissionChessCardCfgList_)).Add((IEnumerable<Cfg.Cultivation.CommissionChessCardCfg>)(other.commissionChessCardCfgList_));
				if (((Cfg.Cultivation.CCultivationCommissionOutput)(other)).MaxTimes != 0)
				{
					goto __obf_state_914_6;
				}
				goto IL_0053;
			__obf_state_914_9:
				((Cfg.Cultivation.CCultivationCommissionOutput)(this)).OwnCardUpdateProbability = (((Cfg.Cultivation.CCultivationCommissionOutput)(other)).OwnCardUpdateProbability);
				goto IL_01b0;
			__obf_state_914_2:
				((Cfg.Cultivation.CCultivationCommissionOutput)(this)).Difficulty = (((Cfg.Cultivation.CCultivationCommissionOutput)(other)).Difficulty);
				goto IL_01e9;
			__obf_state_914_3:
				if (((Cfg.Cultivation.CCultivationCommissionOutput)(other)).OwnCardUpdateProbability != 0)
				{
					goto __obf_state_914_9;
				}
				goto IL_01b0;
			__obf_state_914_11:
				((Cfg.Cultivation.CCultivationCommissionOutput)(this)).DurabilityGet = (((Cfg.Cultivation.CCultivationCommissionOutput)(other)).DurabilityGet);
				goto IL_01de;
			__obf_state_914_7:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_01b0:
				goto __obf_state_914_12;
			IL_0053:
				goto __obf_state_914_3;
			IL_01e9:
				goto __obf_state_914_8;
			IL_00b7:
				goto __obf_state_914_0;
			IL_004b:
				goto __obf_state_914_10;
			IL_01de:
				goto __obf_state_914_7;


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
					case 9:
						num = ((num2 != (uint)(2107430259 ^ 0x7D9CD543)) ? 11 : 10);
						continue;
					case 14:
						((Cfg.Cultivation.CCultivationCommissionOutput)(this)).DurabilityGet = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						if (num2 != (uint)56)
						{
							goto IL_0116;
						}
						num = 14;
						continue;
					case 2:
						num = ((num2 > (uint)(40)) ? 9 : 12);
						continue;
					case 5:
						((Cfg.Cultivation.CCultivationCommissionOutput)(this)).OwnCardUpdateProbability = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						((Cfg.Cultivation.CCultivationCommissionOutput)(this)).ScriptID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						((Cfg.Cultivation.CCultivationCommissionOutput)(this)).MaxTimes = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 <= (uint)ExprUtility.Add((2138361805), (-2138361779))) ? 1 : 2);
						continue;
					case 16:
						if (num2 != (uint)(40))
						{
							goto IL_0116;
						}
						num = 5;
						continue;
					case 3:
						((RepeatedField<Cfg.Cultivation.CommissionChessCardCfg>)(commissionChessCardCfgList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Cultivation.CommissionChessCardCfg>)(_repeated_commissionChessCardCfgList_codec));
						break;
					case 13:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 15:
						((Cfg.Cultivation.CCultivationCommissionOutput)(this)).Difficulty = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						num = ((num2 != (uint)8) ? 7 : 4);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 17;
							continue;
						}
						return;
					case 10:
						((Cfg.Cultivation.CCultivationCommissionOutput)(this)).GiveAssistCardExp = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 12:
						num = ((num2 == (uint)32) ? 8 : 16);
						continue;
					case 6:
						if (num2 == (uint)(26))
						{
							num = 3;
							continue;
						}
						goto IL_0116;
					case 7:
						{
							num = ((num2 != (uint)16) ? 6 : 15);
							continue;
						}
						IL_0116:
						num = 13;
						continue;
					}
					break;
				}
			}
		}
	}
}
