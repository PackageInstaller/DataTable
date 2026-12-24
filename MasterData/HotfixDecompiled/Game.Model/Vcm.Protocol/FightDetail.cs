namespace Vcm.Protocol
{
	public sealed class FightDetail : IMessage<FightDetail>, IMessage, IEquatable<FightDetail>, IDeepCloneable<FightDetail>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<FightDetail> _parser = new MessageParser<FightDetail>(() => new FightDetail());

		private UnknownFieldSet _unknownFields;

		public const int BattleTimeMsFieldNumber = 2;

		private int battleTimeMs_;

		public const int RemainTeamHpFieldNumber = 3;

		private int remainTeamHp_;

		public const int TeamDamageTakedFieldNumber = 4;

		private int teamDamageTaked_;

		public const int CellBoxStarFieldNumber = 5;

		private int cellBoxStar_;

		public const int CharacterFightDetailListFieldNumber = 11;

		private static readonly FieldCodec<FightDetailCharacter> _repeated_characterFightDetailList_codec = FieldCodec.ForMessage(((uint)90), (MessageParser<FightDetailCharacter>)(FightDetailCharacter.Parser));

		private readonly RepeatedField<FightDetailCharacter> characterFightDetailList_ = new RepeatedField<FightDetailCharacter>();

		public const int OperateFightDetailListFieldNumber = 12;

		private static readonly FieldCodec<FightDetailOperate> _repeated_operateFightDetailList_codec = FieldCodec.ForMessage(((uint)98), (MessageParser<FightDetailOperate>)(FightDetailOperate.Parser));

		private readonly RepeatedField<FightDetailOperate> operateFightDetailList_ = new RepeatedField<FightDetailOperate>();

		public const int TeamRoundDetailListFieldNumber = 13;

		private static readonly FieldCodec<FightDetailTeamRound> _repeated_teamRoundDetailList_codec = FieldCodec.ForMessage(((uint)106), (MessageParser<FightDetailTeamRound>)(FightDetailTeamRound.Parser));

		private readonly RepeatedField<FightDetailTeamRound> teamRoundDetailList_ = new RepeatedField<FightDetailTeamRound>();

		[DebuggerNonUserCode]
		public static MessageParser<FightDetail> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-239410172), (-239410129))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => FightDetail.Descriptor;

		[DebuggerNonUserCode]
		public int BattleTimeMs
		{
			get
			{
				return battleTimeMs_;
			}
			set
			{
				battleTimeMs_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RemainTeamHp
		{
			get
			{
				return remainTeamHp_;
			}
			set
			{
				remainTeamHp_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TeamDamageTaked
		{
			get
			{
				return teamDamageTaked_;
			}
			set
			{
				teamDamageTaked_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CellBoxStar
		{
			get
			{
				return cellBoxStar_;
			}
			set
			{
				cellBoxStar_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<FightDetailCharacter> CharacterFightDetailList => characterFightDetailList_;

		[DebuggerNonUserCode]
		public RepeatedField<FightDetailOperate> OperateFightDetailList => operateFightDetailList_;

		[DebuggerNonUserCode]
		public RepeatedField<FightDetailTeamRound> TeamRoundDetailList => teamRoundDetailList_;

		[DebuggerNonUserCode]
		public FightDetail()
		{
		}

		[DebuggerNonUserCode]
		public FightDetail(FightDetail other)
			: this()
		{
			battleTimeMs_ = other.battleTimeMs_;
			remainTeamHp_ = other.remainTeamHp_;
			teamDamageTaked_ = other.teamDamageTaked_;
			cellBoxStar_ = other.cellBoxStar_;
			characterFightDetailList_ = ((RepeatedField<FightDetailCharacter>)(other.characterFightDetailList_)).Clone();
			operateFightDetailList_ = ((RepeatedField<FightDetailOperate>)(other.operateFightDetailList_)).Clone();
			teamRoundDetailList_ = ((RepeatedField<FightDetailTeamRound>)(other.teamRoundDetailList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public FightDetail Clone()
		{
			return new FightDetail(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((FightDetail)(this)).Equals((FightDetail)(other as FightDetail));
		}

		[DebuggerNonUserCode]
		public bool Equals(FightDetail other)
		{
			int num = ((other == null) ? 8 : 2);
			while (true)
			{
				switch (num)
				{
				case 12:
					num = ((!((RepeatedField<FightDetailOperate>)(operateFightDetailList_)).Equals((RepeatedField<FightDetailOperate>)(other.operateFightDetailList_))) ? 5 : 4);
					break;
				case 2:
					num = ((other == this) ? 13 : 11);
					break;
				case 15:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 16:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 13:
					return (byte)(1) != 0;
				case 0:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 10:
					num = ((((FightDetail)(this)).RemainTeamHp == ((FightDetail)(other)).RemainTeamHp) ? 1 : 6);
					break;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 17:
					num = ((((FightDetail)(this)).CellBoxStar == ((FightDetail)(other)).CellBoxStar) ? 14 : 0);
					break;
				case 4:
					num = ((!((RepeatedField<FightDetailTeamRound>)(teamRoundDetailList_)).Equals((RepeatedField<FightDetailTeamRound>)(other.teamRoundDetailList_))) ? 7 : 9);
					break;
				case 11:
					num = ((((FightDetail)(this)).BattleTimeMs != ((FightDetail)(other)).BattleTimeMs) ? 15 : 10);
					break;
				case 14:
					num = (((RepeatedField<FightDetailCharacter>)(characterFightDetailList_)).Equals((RepeatedField<FightDetailCharacter>)(other.characterFightDetailList_)) ? 12 : 16);
					break;
				case 1:
					num = ((((FightDetail)(this)).TeamDamageTaked == ((FightDetail)(other)).TeamDamageTaked) ? 17 : 3);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 9:
					num2 ^= ((FightDetail)(this)).BattleTimeMs.GetHashCode();
					goto IL_005d;
				case 8:
					if (((FightDetail)(this)).RemainTeamHp != 0)
					{
						num = 6;
						continue;
					}
					goto IL_01a9;
				case 2:
					num2 ^= characterFightDetailList_.GetHashCode();
					num2 ^= operateFightDetailList_.GetHashCode();
					num2 ^= teamRoundDetailList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 7:
					num2 ^= ((FightDetail)(this)).TeamDamageTaked.GetHashCode();
					goto IL_0135;
				case 3:
					num2 = ExprUtility.Xor((num2), (((FightDetail)(this)).CellBoxStar.GetHashCode()));
					goto IL_0107;
				case 6:
					num2 ^= ((FightDetail)(this)).RemainTeamHp.GetHashCode();
					goto IL_01a9;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((FightDetail)(this)).BattleTimeMs != 0)
					{
						num = 9;
						continue;
					}
					goto IL_005d;
				case 1:
					if (((FightDetail)(this)).TeamDamageTaked != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0135;
				case 0:
					{
						if (((FightDetail)(this)).CellBoxStar != 0)
						{
							num = 3;
							continue;
						}
						goto IL_0107;
					}
					IL_01a9:
					num = 1;
					continue;
					IL_0107:
					num = 2;
					continue;
					IL_0135:
					num = 0;
					continue;
					IL_005d:
					num = 8;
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
						goto __obf_state_107_default;
			__obf_state_107_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((FightDetail)(this)).CellBoxStar));
				goto IL_0085;
			__obf_state_107_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_107_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((FightDetail)(this)).TeamDamageTaked));
				goto IL_0107;
			__obf_state_107_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((FightDetail)(this)).RemainTeamHp));
				goto IL_0090;
			__obf_state_107_7:
				((RepeatedField<FightDetailCharacter>)(characterFightDetailList_)).WriteTo(ref output, (FieldCodec<FightDetailCharacter>)(_repeated_characterFightDetailList_codec));
				((RepeatedField<FightDetailOperate>)(operateFightDetailList_)).WriteTo(ref output, (FieldCodec<FightDetailOperate>)(_repeated_operateFightDetailList_codec));
				((RepeatedField<FightDetailTeamRound>)(teamRoundDetailList_)).WriteTo(ref output, (FieldCodec<FightDetailTeamRound>)(_repeated_teamRoundDetailList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_107_3;
				}
				return;
			__obf_state_107_4:
				if (((FightDetail)(this)).RemainTeamHp != 0)
				{
					goto __obf_state_107_0;
				}
				goto IL_0090;
			__obf_state_107_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((FightDetail)(this)).BattleTimeMs));
				goto IL_0112;
			__obf_state_107_default:
				if (((FightDetail)(this)).BattleTimeMs != 0)
				{
					goto __obf_state_107_1;
				}
				goto IL_0112;
			__obf_state_107_6:
				if (((FightDetail)(this)).CellBoxStar != 0)
				{
					goto __obf_state_107_9;
				}
				goto IL_0085;
			__obf_state_107_2:
				{
					if (((FightDetail)(this)).TeamDamageTaked != 0)
					{
						goto __obf_state_107_8;
					}
					goto IL_0107;
				}
			IL_0107:
				goto __obf_state_107_6;
			IL_0112:
				goto __obf_state_107_4;
			IL_0085:
				goto __obf_state_107_7;
			IL_0090:
				goto __obf_state_107_2;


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
					num2 = 0;
					if (((FightDetail)(this)).BattleTimeMs != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00fd;
				case 4:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((FightDetail)(this)).RemainTeamHp))));
					goto IL_0054;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((FightDetail)(this)).TeamDamageTaked));
					goto IL_00cd;
				case 8:
					if (((FightDetail)(this)).TeamDamageTaked != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00cd;
				case 9:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					if (((FightDetail)(this)).CellBoxStar != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00c2;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((FightDetail)(this)).BattleTimeMs));
					goto IL_00fd;
				case 6:
					if (((FightDetail)(this)).RemainTeamHp != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0054;
				case 1:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((FightDetail)(this)).CellBoxStar))));
					goto IL_00c2;
				case 2:
					{
						num2 += ((RepeatedField<FightDetailCharacter>)(characterFightDetailList_)).CalculateSize((FieldCodec<FightDetailCharacter>)(_repeated_characterFightDetailList_codec));
						num2 += ((RepeatedField<FightDetailOperate>)(operateFightDetailList_)).CalculateSize((FieldCodec<FightDetailOperate>)(_repeated_operateFightDetailList_codec));
						num2 = ExprUtility.Add((num2), (((RepeatedField<FightDetailTeamRound>)(teamRoundDetailList_)).CalculateSize((FieldCodec<FightDetailTeamRound>)(_repeated_teamRoundDetailList_codec))));
						if (_unknownFields != null)
						{
							num = 9;
							continue;
						}
						break;
					}
					IL_0054:
					num = 8;
					continue;
					IL_00c2:
					num = 2;
					continue;
					IL_00fd:
					num = 6;
					continue;
					IL_00cd:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(FightDetail other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_108_default;
			__obf_state_108_1:
				if (((FightDetail)(other)).TeamDamageTaked != 0)
				{
					goto __obf_state_108_0;
				}
				goto IL_00dd;
			__obf_state_108_0:
				((FightDetail)(this)).TeamDamageTaked = (((FightDetail)(other)).TeamDamageTaked);
				goto IL_00dd;
			__obf_state_108_4:
				((FightDetail)(this)).CellBoxStar = (((FightDetail)(other)).CellBoxStar);
				goto IL_012b;
			__obf_state_108_7:
				if (((FightDetail)(other)).RemainTeamHp != 0)
				{
					goto __obf_state_108_8;
				}
				goto IL_004c;
			__obf_state_108_2:
				((FightDetail)(this)).BattleTimeMs = (((FightDetail)(other)).BattleTimeMs);
				goto IL_00c2;
			__obf_state_108_8:
				((FightDetail)(this)).RemainTeamHp = (((FightDetail)(other)).RemainTeamHp);
				goto IL_004c;
			__obf_state_108_3:
				if (((FightDetail)(other)).CellBoxStar != 0)
				{
					goto __obf_state_108_4;
				}
				goto IL_012b;
			__obf_state_108_default:
				if (((FightDetail)(other)).BattleTimeMs != 0)
				{
					goto __obf_state_108_2;
				}
				goto IL_00c2;
			__obf_state_108_6:
				{
					((RepeatedField<FightDetailCharacter>)(characterFightDetailList_)).Add((IEnumerable<FightDetailCharacter>)(other.characterFightDetailList_));
					((RepeatedField<FightDetailOperate>)(operateFightDetailList_)).Add((IEnumerable<FightDetailOperate>)(other.operateFightDetailList_));
					((RepeatedField<FightDetailTeamRound>)(teamRoundDetailList_)).Add((IEnumerable<FightDetailTeamRound>)(other.teamRoundDetailList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00c2:
				goto __obf_state_108_7;
			IL_00dd:
				goto __obf_state_108_3;
			IL_004c:
				goto __obf_state_108_1;
			IL_012b:
				goto __obf_state_108_6;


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
				int num = 11;
				while (true)
				{
					switch (num)
					{
					case 2:
						if (num2 != (uint)90)
						{
							goto IL_01d4;
						}
						num = 6;
						continue;
					case 14:
						((RepeatedField<FightDetailOperate>)(operateFightDetailList_)).AddEntriesFrom(ref input, (FieldCodec<FightDetailOperate>)(_repeated_operateFightDetailList_codec));
						break;
					case 13:
						num = ((num2 != (uint)ExprUtility.Add((878968331), (-878968291))) ? 2 : 10);
						continue;
					case 15:
						((FightDetail)(this)).RemainTeamHp = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						num = ((num2 == (uint)98) ? 14 : 7);
						continue;
					case 8:
						num = ((num2 != (uint)(24)) ? 3 : 15);
						continue;
					case 11:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 17;
						continue;
					case 4:
						((RepeatedField<FightDetailTeamRound>)(teamRoundDetailList_)).AddEntriesFrom(ref input, (FieldCodec<FightDetailTeamRound>)(_repeated_teamRoundDetailList_codec));
						break;
					case 10:
						((FightDetail)(this)).CellBoxStar = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 7:
						if (num2 != (uint)106)
						{
							goto IL_01d4;
						}
						num = 4;
						continue;
					case 16:
						num = ((num2 > (uint)90) ? 0 : 13);
						continue;
					case 6:
						((RepeatedField<FightDetailCharacter>)(characterFightDetailList_)).AddEntriesFrom(ref input, (FieldCodec<FightDetailCharacter>)(_repeated_characterFightDetailList_codec));
						break;
					case 12:
						num = ((num2 != (uint)16) ? 8 : 9);
						continue;
					case 9:
						((FightDetail)(this)).BattleTimeMs = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 <= (uint)32) ? 12 : 16);
						continue;
					case 1:
						((FightDetail)(this)).TeamDamageTaked = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						{
							if (num2 == (uint)32)
							{
								num = 1;
								continue;
							}
							goto IL_01d4;
						}
						IL_01d4:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}
