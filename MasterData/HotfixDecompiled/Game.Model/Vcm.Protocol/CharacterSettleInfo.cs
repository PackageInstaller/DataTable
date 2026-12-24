namespace Vcm.Protocol
{
	public sealed class CharacterSettleInfo : IMessage<CharacterSettleInfo>, IMessage, IEquatable<CharacterSettleInfo>, IDeepCloneable<CharacterSettleInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<CharacterSettleInfo> _parser = new MessageParser<CharacterSettleInfo>(() => new CharacterSettleInfo());

		private UnknownFieldSet _unknownFields;

		public const int CharacterIdFieldNumber = 1;

		private int characterId_;

		public const int IsMvpFieldNumber = 2;

		private int isMvp_;

		public const int TotalDamageFieldNumber = 3;

		private int totalDamage_;

		public const int TotalTreatmentFieldNumber = 4;

		private int totalTreatment_;

		public const int GetExplosivePointCountFieldNumber = 5;

		private int getExplosivePointCount_;

		public const int TakeDamageFieldNumber = 6;

		private int takeDamage_;

		public const int KillCountFieldNumber = 7;

		private int killCount_;

		public const int BattleScoreFieldNumber = 8;

		private long battleScore_;

		public const int SkillUseCountInfoListFieldNumber = 9;

		private static readonly FieldCodec<SkillUseCountInfo> _repeated_skillUseCountInfoList_codec = FieldCodec.ForMessage(((uint)(0x21E7AF9D ^ 568831959)), (MessageParser<SkillUseCountInfo>)(SkillUseCountInfo.Parser));

		private readonly RepeatedField<SkillUseCountInfo> skillUseCountInfoList_ = new RepeatedField<SkillUseCountInfo>();

		public const int BuffTokenCountInfoListFieldNumber = 10;

		private static readonly FieldCodec<BuffTokenCountInfo> _repeated_buffTokenCountInfoList_codec = FieldCodec.ForMessage(((uint)82), (MessageParser<BuffTokenCountInfo>)(BuffTokenCountInfo.Parser));

		private readonly RepeatedField<BuffTokenCountInfo> buffTokenCountInfoList_ = new RepeatedField<BuffTokenCountInfo>();

		public const int VtypeIdFieldNumber = 11;

		private int vtypeId_;

		public const int StyleIdFieldNumber = 12;

		private int styleId_;

		public const int IsOnStageFieldNumber = 13;

		private int isOnStage_;

		public const int TeamIndexFieldNumber = 14;

		private int teamIndex_;

		[DebuggerNonUserCode]
		public static MessageParser<CharacterSettleInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[117];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CharacterSettleInfo.Descriptor;

		[DebuggerNonUserCode]
		public int CharacterId
		{
			get
			{
				return characterId_;
			}
			set
			{
				characterId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int IsMvp
		{
			get
			{
				return isMvp_;
			}
			set
			{
				isMvp_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TotalDamage
		{
			get
			{
				return totalDamage_;
			}
			set
			{
				totalDamage_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TotalTreatment
		{
			get
			{
				return totalTreatment_;
			}
			set
			{
				totalTreatment_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int GetExplosivePointCount
		{
			get
			{
				return getExplosivePointCount_;
			}
			set
			{
				getExplosivePointCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TakeDamage
		{
			get
			{
				return takeDamage_;
			}
			set
			{
				takeDamage_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int KillCount
		{
			get
			{
				return killCount_;
			}
			set
			{
				killCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long BattleScore
		{
			get
			{
				return battleScore_;
			}
			set
			{
				battleScore_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<SkillUseCountInfo> SkillUseCountInfoList => skillUseCountInfoList_;

		[DebuggerNonUserCode]
		public RepeatedField<BuffTokenCountInfo> BuffTokenCountInfoList => buffTokenCountInfoList_;

		[DebuggerNonUserCode]
		public int VtypeId
		{
			get
			{
				return vtypeId_;
			}
			set
			{
				vtypeId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int StyleId
		{
			get
			{
				return styleId_;
			}
			set
			{
				styleId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int IsOnStage
		{
			get
			{
				return isOnStage_;
			}
			set
			{
				isOnStage_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TeamIndex
		{
			get
			{
				return teamIndex_;
			}
			set
			{
				teamIndex_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CharacterSettleInfo()
		{
		}

		[DebuggerNonUserCode]
		public CharacterSettleInfo(CharacterSettleInfo other)
			: this()
		{
			characterId_ = other.characterId_;
			isMvp_ = other.isMvp_;
			totalDamage_ = other.totalDamage_;
			totalTreatment_ = other.totalTreatment_;
			getExplosivePointCount_ = other.getExplosivePointCount_;
			takeDamage_ = other.takeDamage_;
			killCount_ = other.killCount_;
			battleScore_ = other.battleScore_;
			skillUseCountInfoList_ = ((RepeatedField<SkillUseCountInfo>)(other.skillUseCountInfoList_)).Clone();
			buffTokenCountInfoList_ = ((RepeatedField<BuffTokenCountInfo>)(other.buffTokenCountInfoList_)).Clone();
			vtypeId_ = other.vtypeId_;
			styleId_ = other.styleId_;
			isOnStage_ = other.isOnStage_;
			teamIndex_ = other.teamIndex_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CharacterSettleInfo Clone()
		{
			return new CharacterSettleInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CharacterSettleInfo)(this)).Equals((CharacterSettleInfo)(other as CharacterSettleInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(CharacterSettleInfo other)
		{
			int num = ((other == null) ? 26 : 5);
			while (true)
			{
				switch (num)
				{
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((((CharacterSettleInfo)(this)).TakeDamage != ((CharacterSettleInfo)(other)).TakeDamage) ? 29 : 11);
					break;
				case 31:
					num = ((((CharacterSettleInfo)(this)).VtypeId != ((CharacterSettleInfo)(other)).VtypeId) ? 12 : 10);
					break;
				case 21:
					num = (((RepeatedField<BuffTokenCountInfo>)(buffTokenCountInfoList_)).Equals((RepeatedField<BuffTokenCountInfo>)(other.buffTokenCountInfoList_)) ? 31 : 2);
					break;
				case 11:
					num = ((((CharacterSettleInfo)(this)).KillCount == ((CharacterSettleInfo)(other)).KillCount) ? 18 : 19);
					break;
				case 19:
					return (byte)(0) != 0;
				case 0:
					num = ((((CharacterSettleInfo)(this)).TeamIndex != ((CharacterSettleInfo)(other)).TeamIndex) ? 13 : 24);
					break;
				case 16:
					return (byte)(1) != 0;
				case 18:
					num = ((((CharacterSettleInfo)(this)).BattleScore == ((CharacterSettleInfo)(other)).BattleScore) ? 9 : 7);
					break;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 14:
					return (byte)(0) != 0;
				case 27:
					num = ((((CharacterSettleInfo)(this)).TotalTreatment != ((CharacterSettleInfo)(other)).TotalTreatment) ? 17 : 8);
					break;
				case 7:
					return (byte)(0) != 0;
				case 15:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 30:
					return (byte)(0) != 0;
				case 29:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 12:
					return (byte)(0) != 0;
				case 5:
					num = ((other == this) ? 16 : 28);
					break;
				case 6:
					num = ((((CharacterSettleInfo)(this)).IsMvp == ((CharacterSettleInfo)(other)).IsMvp) ? 23 : 15);
					break;
				case 2:
					return (byte)(0) != 0;
				case 23:
					num = ((((CharacterSettleInfo)(this)).TotalDamage != ((CharacterSettleInfo)(other)).TotalDamage) ? 25 : 27);
					break;
				case 9:
					num = (((RepeatedField<SkillUseCountInfo>)(skillUseCountInfoList_)).Equals((RepeatedField<SkillUseCountInfo>)(other.skillUseCountInfoList_)) ? 21 : 1);
					break;
				case 17:
					return (byte)(0) != 0;
				case 20:
					return (byte)(0) != 0;
				case 22:
					num = ((((CharacterSettleInfo)(this)).IsOnStage == ((CharacterSettleInfo)(other)).IsOnStage) ? 0 : 4);
					break;
				case 25:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 8:
					num = ((((CharacterSettleInfo)(this)).GetExplosivePointCount == ((CharacterSettleInfo)(other)).GetExplosivePointCount) ? 3 : 14);
					break;
				case 28:
					num = ((((CharacterSettleInfo)(this)).CharacterId != ((CharacterSettleInfo)(other)).CharacterId) ? 30 : 6);
					break;
				case 10:
					num = ((((CharacterSettleInfo)(this)).StyleId != ((CharacterSettleInfo)(other)).StyleId) ? 20 : 22);
					break;
				case 24:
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
				case 4:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((CharacterSettleInfo)(this)).CharacterId != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0120;
				case 23:
					num2 ^= ((CharacterSettleInfo)(this)).IsOnStage.GetHashCode();
					goto IL_03fd;
				case 22:
					if (((CharacterSettleInfo)(this)).BattleScore != 0L)
					{
						num = 12;
						continue;
					}
					goto IL_03dc;
				case 15:
					num2 ^= skillUseCountInfoList_.GetHashCode();
					num2 = ExprUtility.Xor((num2), (buffTokenCountInfoList_.GetHashCode()));
					if (((CharacterSettleInfo)(this)).VtypeId != 0)
					{
						num = 10;
						continue;
					}
					goto IL_031b;
				case 19:
					num2 ^= ((CharacterSettleInfo)(this)).TeamIndex.GetHashCode();
					goto IL_009d;
				case 2:
					num2 ^= ((CharacterSettleInfo)(this)).IsMvp.GetHashCode();
					goto IL_03f2;
				case 12:
					num2 ^= ((CharacterSettleInfo)(this)).BattleScore.GetHashCode();
					goto IL_03dc;
				case 1:
					if (((CharacterSettleInfo)(this)).TeamIndex != 0)
					{
						num = 19;
						continue;
					}
					goto IL_009d;
				case 13:
					if (((CharacterSettleInfo)(this)).TotalDamage != 0)
					{
						num = 16;
						continue;
					}
					goto IL_022e;
				case 24:
					if (((CharacterSettleInfo)(this)).KillCount != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0211;
				case 17:
					if (((CharacterSettleInfo)(this)).TotalTreatment != 0)
					{
						num = 20;
						continue;
					}
					goto IL_01cc;
				case 25:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 8:
					num2 ^= ((CharacterSettleInfo)(this)).CharacterId.GetHashCode();
					goto IL_0120;
				case 10:
					num2 ^= ((CharacterSettleInfo)(this)).VtypeId.GetHashCode();
					goto IL_031b;
				case 3:
					num2 = ExprUtility.Xor((num2), (((CharacterSettleInfo)(this)).KillCount.GetHashCode()));
					goto IL_0211;
				case 5:
					num2 ^= ((CharacterSettleInfo)(this)).GetExplosivePointCount.GetHashCode();
					goto IL_0375;
				case 11:
					num2 ^= ((CharacterSettleInfo)(this)).TakeDamage.GetHashCode();
					goto IL_00cf;
				case 21:
					if (((CharacterSettleInfo)(this)).GetExplosivePointCount != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0375;
				case 18:
					if (((CharacterSettleInfo)(this)).IsOnStage != 0)
					{
						num = 23;
						continue;
					}
					goto IL_03fd;
				case 16:
					num2 = ExprUtility.Xor((num2), (((CharacterSettleInfo)(this)).TotalDamage.GetHashCode()));
					goto IL_022e;
				case 20:
					num2 ^= ((CharacterSettleInfo)(this)).TotalTreatment.GetHashCode();
					goto IL_01cc;
				case 7:
					num2 = ExprUtility.Xor((num2), (((CharacterSettleInfo)(this)).StyleId.GetHashCode()));
					goto IL_00da;
				case 6:
					if (((CharacterSettleInfo)(this)).IsMvp != 0)
					{
						num = 2;
						continue;
					}
					goto IL_03f2;
				case 0:
					if (((CharacterSettleInfo)(this)).TakeDamage != 0)
					{
						num = 11;
						continue;
					}
					goto IL_00cf;
				case 14:
					{
						if (((CharacterSettleInfo)(this)).StyleId != 0)
						{
							num = 7;
							continue;
						}
						goto IL_00da;
					}
					IL_009d:
					num = 25;
					continue;
					IL_00da:
					num = 18;
					continue;
					IL_031b:
					num = 14;
					continue;
					IL_00cf:
					num = 24;
					continue;
					IL_0375:
					num = 0;
					continue;
					IL_0120:
					num = 6;
					continue;
					IL_03dc:
					num = 15;
					continue;
					IL_01cc:
					num = 21;
					continue;
					IL_0211:
					num = 22;
					continue;
					IL_03fd:
					num = 1;
					continue;
					IL_022e:
					num = 17;
					continue;
					IL_03f2:
					num = 13;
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
						goto __obf_state_233_default;
			__obf_state_233_18:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)104)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CharacterSettleInfo)(this)).IsOnStage));
				goto IL_00f5;
			__obf_state_233_1:
				if (((CharacterSettleInfo)(this)).TeamIndex != 0)
				{
					goto __obf_state_233_15;
				}
				goto IL_023e;
			__obf_state_233_22:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CharacterSettleInfo)(this)).TakeDamage));
				goto IL_0208;
			__obf_state_233_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CharacterSettleInfo)(this)).CharacterId));
				goto IL_03df;
			__obf_state_233_24:
				((RepeatedField<SkillUseCountInfo>)(skillUseCountInfoList_)).WriteTo(ref output, (FieldCodec<SkillUseCountInfo>)(_repeated_skillUseCountInfoList_codec));
				((RepeatedField<BuffTokenCountInfo>)(buffTokenCountInfoList_)).WriteTo(ref output, (FieldCodec<BuffTokenCountInfo>)(_repeated_buffTokenCountInfoList_codec));
				if (((CharacterSettleInfo)(this)).VtypeId != 0)
				{
					goto __obf_state_233_6;
				}
				goto IL_0423;
			__obf_state_233_2:
				if (((CharacterSettleInfo)(this)).TotalTreatment != 0)
				{
					goto __obf_state_233_11;
				}
				goto IL_03b3;
			__obf_state_233_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CharacterSettleInfo)(this)).TotalTreatment));
				goto IL_03b3;
			__obf_state_233_10:
				if (_unknownFields != null)
				{
					goto __obf_state_233_9;
				}
				return;
			__obf_state_233_default:
				if (((CharacterSettleInfo)(this)).CharacterId != 0)
				{
					goto __obf_state_233_7;
				}
				goto IL_03df;
			__obf_state_233_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(537900291 ^ 0x200FB563))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CharacterSettleInfo)(this)).StyleId));
				goto IL_046a;
			__obf_state_233_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((-1283068237), (-1515113008)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CharacterSettleInfo)(this)).TeamIndex));
				goto IL_023e;
			__obf_state_233_3:
				if (((CharacterSettleInfo)(this)).GetExplosivePointCount != 0)
				{
					goto __obf_state_233_4;
				}
				goto IL_03be;
			__obf_state_233_9:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_233_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CharacterSettleInfo)(this)).KillCount));
				goto IL_0100;
			__obf_state_233_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CharacterSettleInfo)(this)).IsMvp));
				goto IL_042e;
			__obf_state_233_25:
				if (((CharacterSettleInfo)(this)).KillCount != 0)
				{
					goto __obf_state_233_14;
				}
				goto IL_0100;
			__obf_state_233_17:
				if (((CharacterSettleInfo)(this)).StyleId != 0)
				{
					goto __obf_state_233_13;
				}
				goto IL_046a;
			__obf_state_233_19:
				if (((CharacterSettleInfo)(this)).IsOnStage != 0)
				{
					goto __obf_state_233_18;
				}
				goto IL_00f5;
			__obf_state_233_5:
				if (((CharacterSettleInfo)(this)).IsMvp != 0)
				{
					goto __obf_state_233_16;
				}
				goto IL_042e;
			__obf_state_233_12:
				if (((CharacterSettleInfo)(this)).BattleScore != 0L)
				{
					goto __obf_state_233_0;
				}
				goto IL_03d4;
			__obf_state_233_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(88))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CharacterSettleInfo)(this)).VtypeId));
				goto IL_0423;
			__obf_state_233_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CharacterSettleInfo)(this)).GetExplosivePointCount));
				goto IL_03be;
			__obf_state_233_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((CharacterSettleInfo)(this)).BattleScore));
				goto IL_03d4;
			__obf_state_233_8:
				if (((CharacterSettleInfo)(this)).TotalDamage != 0)
				{
					goto __obf_state_233_23;
				}
				goto IL_00ea;
			__obf_state_233_23:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CharacterSettleInfo)(this)).TotalDamage));
				goto IL_00ea;
			__obf_state_233_21:
				{
					if (((CharacterSettleInfo)(this)).TakeDamage != 0)
					{
						goto __obf_state_233_22;
					}
					goto IL_0208;
				}
			IL_03b3:
				goto __obf_state_233_3;
			IL_00ea:
				goto __obf_state_233_2;
			IL_03d4:
				goto __obf_state_233_24;
			IL_0423:
				goto __obf_state_233_17;
			IL_03df:
				goto __obf_state_233_5;
			IL_042e:
				goto __obf_state_233_8;
			IL_0100:
				goto __obf_state_233_12;
			IL_0208:
				goto __obf_state_233_25;
			IL_03be:
				goto __obf_state_233_21;
			IL_046a:
				goto __obf_state_233_19;
			IL_00f5:
				goto __obf_state_233_1;
			IL_023e:
				goto __obf_state_233_10;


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
				case 8:
					num2 += ((RepeatedField<SkillUseCountInfo>)(skillUseCountInfoList_)).CalculateSize((FieldCodec<SkillUseCountInfo>)(_repeated_skillUseCountInfoList_codec));
					num2 += ((RepeatedField<BuffTokenCountInfo>)(buffTokenCountInfoList_)).CalculateSize((FieldCodec<BuffTokenCountInfo>)(_repeated_buffTokenCountInfoList_codec));
					if (((CharacterSettleInfo)(this)).VtypeId != 0)
					{
						num = 13;
						continue;
					}
					goto IL_03a0;
				case 10:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CharacterSettleInfo)(this)).TotalTreatment));
					goto IL_03c1;
				case 15:
					if (((CharacterSettleInfo)(this)).IsOnStage != 0)
					{
						num = 20;
						continue;
					}
					goto IL_02c7;
				case 16:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((CharacterSettleInfo)(this)).StyleId))))));
					goto IL_0395;
				case 18:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CharacterSettleInfo)(this)).TeamIndex));
					goto IL_04b8;
				case 25:
					if (((CharacterSettleInfo)(this)).TotalTreatment != 0)
					{
						num = 10;
						continue;
					}
					goto IL_03c1;
				case 21:
					if (((CharacterSettleInfo)(this)).StyleId != 0)
					{
						num = 16;
						continue;
					}
					goto IL_0395;
				case 9:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CharacterSettleInfo)(this)).KillCount));
					goto IL_04c3;
				case 24:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((CharacterSettleInfo)(this)).CharacterId != 0)
					{
						num = 22;
						continue;
					}
					goto IL_0484;
				case 11:
					if (((CharacterSettleInfo)(this)).KillCount != 0)
					{
						num = 9;
						continue;
					}
					goto IL_04c3;
				case 12:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CharacterSettleInfo)(this)).IsMvp));
					goto IL_03f7;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt64Size((((CharacterSettleInfo)(this)).BattleScore));
					goto IL_01aa;
				case 19:
					if (((CharacterSettleInfo)(this)).TotalDamage != 0)
					{
						num = 7;
						continue;
					}
					goto IL_016b;
				case 20:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CharacterSettleInfo)(this)).IsOnStage));
					goto IL_02c7;
				case 23:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((CharacterSettleInfo)(this)).GetExplosivePointCount))));
					goto IL_0378;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CharacterSettleInfo)(this)).TakeDamage));
					goto IL_00df;
				case 14:
					if (((CharacterSettleInfo)(this)).TeamIndex != 0)
					{
						num = 18;
						continue;
					}
					goto IL_04b8;
				case 0:
					if (((CharacterSettleInfo)(this)).TakeDamage != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00df;
				case 5:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CharacterSettleInfo)(this)).TotalDamage));
					goto IL_016b;
				case 22:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((CharacterSettleInfo)(this)).CharacterId))))));
					goto IL_0484;
				case 13:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CharacterSettleInfo)(this)).VtypeId));
					goto IL_03a0;
				case 2:
					if (((CharacterSettleInfo)(this)).BattleScore != 0L)
					{
						num = 6;
						continue;
					}
					goto IL_01aa;
				case 17:
					if (((CharacterSettleInfo)(this)).GetExplosivePointCount != 0)
					{
						num = 23;
						continue;
					}
					goto IL_0378;
				case 1:
					{
						if (((CharacterSettleInfo)(this)).IsMvp != 0)
						{
							num = 12;
							continue;
						}
						goto IL_03f7;
					}
					IL_04b8:
					num = 24;
					continue;
					IL_0395:
					num = 15;
					continue;
					IL_00df:
					num = 11;
					continue;
					IL_0378:
					num = 0;
					continue;
					IL_016b:
					num = 25;
					continue;
					IL_01aa:
					num = 8;
					continue;
					IL_03f7:
					num = 19;
					continue;
					IL_03a0:
					num = 21;
					continue;
					IL_02c7:
					num = 14;
					continue;
					IL_0484:
					num = 1;
					continue;
					IL_04c3:
					num = 2;
					continue;
					IL_03c1:
					num = 17;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CharacterSettleInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_234_default;
			__obf_state_234_17:
				if (((CharacterSettleInfo)(other)).BattleScore != 0L)
				{
					goto __obf_state_234_4;
				}
				goto IL_0225;
			__obf_state_234_12:
				((CharacterSettleInfo)(this)).CharacterId = (((CharacterSettleInfo)(other)).CharacterId);
				goto IL_0082;
			__obf_state_234_24:
				((CharacterSettleInfo)(this)).GetExplosivePointCount = (((CharacterSettleInfo)(other)).GetExplosivePointCount);
				goto IL_0362;
			__obf_state_234_20:
				((RepeatedField<SkillUseCountInfo>)(skillUseCountInfoList_)).Add((IEnumerable<SkillUseCountInfo>)(other.skillUseCountInfoList_));
				((RepeatedField<BuffTokenCountInfo>)(buffTokenCountInfoList_)).Add((IEnumerable<BuffTokenCountInfo>)(other.buffTokenCountInfoList_));
				if (((CharacterSettleInfo)(other)).VtypeId != 0)
				{
					goto __obf_state_234_0;
				}
				goto IL_008a;
			__obf_state_234_10:
				((CharacterSettleInfo)(this)).StyleId = (((CharacterSettleInfo)(other)).StyleId);
				goto IL_0282;
			__obf_state_234_3:
				if (((CharacterSettleInfo)(other)).GetExplosivePointCount != 0)
				{
					goto __obf_state_234_24;
				}
				goto IL_0362;
			__obf_state_234_5:
				((CharacterSettleInfo)(this)).TotalDamage = (((CharacterSettleInfo)(other)).TotalDamage);
				goto IL_01ad;
			__obf_state_234_9:
				((CharacterSettleInfo)(this)).IsMvp = (((CharacterSettleInfo)(other)).IsMvp);
				goto IL_02ed;
			__obf_state_234_8:
				((CharacterSettleInfo)(this)).TakeDamage = (((CharacterSettleInfo)(other)).TakeDamage);
				goto IL_00aa;
			__obf_state_234_1:
				if (((CharacterSettleInfo)(other)).IsOnStage != 0)
				{
					goto __obf_state_234_6;
				}
				goto IL_036d;
			__obf_state_234_default:
				if (((CharacterSettleInfo)(other)).CharacterId != 0)
				{
					goto __obf_state_234_12;
				}
				goto IL_0082;
			__obf_state_234_11:
				if (((CharacterSettleInfo)(other)).TeamIndex != 0)
				{
					goto __obf_state_234_19;
				}
				goto IL_0298;
			__obf_state_234_23:
				if (((CharacterSettleInfo)(other)).TakeDamage != 0)
				{
					goto __obf_state_234_8;
				}
				goto IL_00aa;
			__obf_state_234_13:
				if (((CharacterSettleInfo)(other)).StyleId != 0)
				{
					goto __obf_state_234_10;
				}
				goto IL_0282;
			__obf_state_234_4:
				((CharacterSettleInfo)(this)).BattleScore = (((CharacterSettleInfo)(other)).BattleScore);
				goto IL_0225;
			__obf_state_234_19:
				((CharacterSettleInfo)(this)).TeamIndex = (((CharacterSettleInfo)(other)).TeamIndex);
				goto IL_0298;
			__obf_state_234_0:
				((CharacterSettleInfo)(this)).VtypeId = (((CharacterSettleInfo)(other)).VtypeId);
				goto IL_008a;
			__obf_state_234_21:
				((CharacterSettleInfo)(this)).TotalTreatment = (((CharacterSettleInfo)(other)).TotalTreatment);
				goto IL_01e8;
			__obf_state_234_16:
				if (((CharacterSettleInfo)(other)).IsMvp != 0)
				{
					goto __obf_state_234_9;
				}
				goto IL_02ed;
			__obf_state_234_7:
				if (((CharacterSettleInfo)(other)).TotalTreatment != 0)
				{
					goto __obf_state_234_21;
				}
				goto IL_01e8;
			__obf_state_234_15:
				if (((CharacterSettleInfo)(other)).TotalDamage != 0)
				{
					goto __obf_state_234_5;
				}
				goto IL_01ad;
			__obf_state_234_2:
				((CharacterSettleInfo)(this)).KillCount = (((CharacterSettleInfo)(other)).KillCount);
				goto IL_0383;
			__obf_state_234_14:
				if (((CharacterSettleInfo)(other)).KillCount != 0)
				{
					goto __obf_state_234_2;
				}
				goto IL_0383;
			__obf_state_234_6:
				((CharacterSettleInfo)(this)).IsOnStage = (((CharacterSettleInfo)(other)).IsOnStage);
				goto IL_036d;
			__obf_state_234_18:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0383:
				goto __obf_state_234_17;
			IL_0282:
				goto __obf_state_234_1;
			IL_0225:
				goto __obf_state_234_20;
			IL_01e8:
				goto __obf_state_234_3;
			IL_008a:
				goto __obf_state_234_13;
			IL_0362:
				goto __obf_state_234_23;
			IL_0298:
				goto __obf_state_234_18;
			IL_0082:
				goto __obf_state_234_16;
			IL_036d:
				goto __obf_state_234_11;
			IL_00aa:
				goto __obf_state_234_14;
			IL_02ed:
				goto __obf_state_234_15;
			IL_01ad:
				goto __obf_state_234_7;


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
					case 7:
						num = ((num2 != (uint)16) ? 6 : 8);
						continue;
					case 30:
						if (num2 != (uint)(40))
						{
							goto IL_019e;
						}
						num = 0;
						continue;
					case 29:
						num = ((num2 <= (uint)(537900291 ^ 0x200FB563)) ? 14 : 21);
						continue;
					case 16:
						if (num2 != (uint)56)
						{
							goto IL_019e;
						}
						num = 31;
						continue;
					case 11:
						num = ((num2 <= (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 22 : 32);
						continue;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 33;
						continue;
					case 34:
						if (num2 != (uint)ExprUtility.Xor((537900291), (537900387)))
						{
							goto IL_019e;
						}
						num = 12;
						continue;
					case 3:
						num = ((num2 == (uint)32) ? 23 : 30);
						continue;
					default:
						num = ((num2 > (uint)56) ? 20 : 11);
						continue;
					case 0:
						((CharacterSettleInfo)(this)).GetExplosivePointCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 24:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 15:
						((CharacterSettleInfo)(this)).IsOnStage = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 32:
						num = ((num2 > (uint)(40)) ? 18 : 3);
						continue;
					case 17:
						((CharacterSettleInfo)(this)).VtypeId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						((CharacterSettleInfo)(this)).IsMvp = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 28:
						((CharacterSettleInfo)(this)).CharacterId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 22:
						num = ((num2 != (uint)8) ? 7 : 28);
						continue;
					case 27:
						((CharacterSettleInfo)(this)).TakeDamage = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 23:
						((CharacterSettleInfo)(this)).TotalTreatment = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 13:
						num = ((num2 != (uint)ExprUtility.Xor((568831901), (568831959))) ? 19 : 10);
						continue;
					case 19:
						if (num2 != (uint)82)
						{
							goto IL_019e;
						}
						num = 4;
						continue;
					case 9:
						((CharacterSettleInfo)(this)).TotalDamage = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 25:
						((CharacterSettleInfo)(this)).TeamIndex = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 21:
						num = ((num2 == (uint)104) ? 15 : 5);
						continue;
					case 26:
						((CharacterSettleInfo)(this)).BattleScore = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 5:
						if (num2 != (uint)(112))
						{
							goto IL_019e;
						}
						num = 25;
						continue;
					case 20:
						num = ((num2 > (uint)82) ? 29 : 2);
						continue;
					case 12:
						((CharacterSettleInfo)(this)).StyleId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						((RepeatedField<BuffTokenCountInfo>)(buffTokenCountInfoList_)).AddEntriesFrom(ref input, (FieldCodec<BuffTokenCountInfo>)(_repeated_buffTokenCountInfoList_codec));
						break;
					case 18:
						num = ((num2 != (uint)(2107430259 ^ 0x7D9CD543)) ? 16 : 27);
						continue;
					case 2:
						num = ((num2 == (uint)64) ? 26 : 13);
						continue;
					case 14:
						num = ((num2 != (uint)(88)) ? 34 : 17);
						continue;
					case 31:
						((CharacterSettleInfo)(this)).KillCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						if (num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341)))
						{
							goto IL_019e;
						}
						num = 9;
						continue;
					case 10:
						{
							((RepeatedField<SkillUseCountInfo>)(skillUseCountInfoList_)).AddEntriesFrom(ref input, (FieldCodec<SkillUseCountInfo>)(_repeated_skillUseCountInfoList_codec));
							break;
						}
						IL_019e:
						num = 24;
						continue;
					}
					break;
				}
			}
		}
	}
}
