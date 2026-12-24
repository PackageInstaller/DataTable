namespace Vcm.Protocol
{
	public sealed class ZoneFightPveEndResp : IMessage<ZoneFightPveEndResp>, IMessage, IEquatable<ZoneFightPveEndResp>, IDeepCloneable<ZoneFightPveEndResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneFightPveEndResp> _parser = new MessageParser<ZoneFightPveEndResp>(() => new ZoneFightPveEndResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int DungeonIdFieldNumber = 2;

		private int dungeonId_;

		public const int FightResultFieldNumber = 3;

		private int fightResult_;

		public const int BonusFieldNumber = 4;

		private static readonly FieldCodec<ItemMsg> _repeated_bonus_codec = FieldCodec.ForMessage(((uint)34), (MessageParser<ItemMsg>)(ItemMsg.Parser));

		private readonly RepeatedField<ItemMsg> bonus_;

		public const int GroupBonusFieldNumber = 5;

		private static readonly FieldCodec<ItemMsg> _repeated_groupBonus_codec = FieldCodec.ForMessage(((uint)(42)), (MessageParser<ItemMsg>)(ItemMsg.Parser));

		private readonly RepeatedField<ItemMsg> groupBonus_;

		public const int PassTimeFieldNumber = 7;

		private int passTime_;

		public const int FastestPassTimeFieldNumber = 8;

		private int fastestPassTime_;

		public const int DungeonPrivilegeFieldNumber = 21;

		private DungeonPrivilege dungeonPrivilege_;

		public const int FightDetailFieldNumber = 23;

		private PlayerFightDetail fightDetail_;

		public const int ExtraParamFieldNumber = 24;

		private PveEndRespExtraParam extraParam_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneFightPveEndResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModulePveReflection.Descriptor)).MessageTypes[6];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneFightPveEndResp.Descriptor;

		[DebuggerNonUserCode]
		public RetInfo RetInfo
		{
			get
			{
				return retInfo_;
			}
			set
			{
				retInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int DungeonId
		{
			get
			{
				return dungeonId_;
			}
			set
			{
				dungeonId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int FightResult
		{
			get
			{
				return fightResult_;
			}
			set
			{
				fightResult_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ItemMsg> Bonus => bonus_;

		[DebuggerNonUserCode]
		public RepeatedField<ItemMsg> GroupBonus => groupBonus_;

		[DebuggerNonUserCode]
		public int PassTime
		{
			get
			{
				return passTime_;
			}
			set
			{
				passTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int FastestPassTime
		{
			get
			{
				return fastestPassTime_;
			}
			set
			{
				fastestPassTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public DungeonPrivilege DungeonPrivilege
		{
			get
			{
				return dungeonPrivilege_;
			}
			set
			{
				dungeonPrivilege_ = value;
			}
		}

		[DebuggerNonUserCode]
		public PlayerFightDetail FightDetail
		{
			get
			{
				return fightDetail_;
			}
			set
			{
				fightDetail_ = value;
			}
		}

		[DebuggerNonUserCode]
		public PveEndRespExtraParam ExtraParam
		{
			get
			{
				return extraParam_;
			}
			set
			{
				extraParam_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneFightPveEndResp()
		{
			bonus_ = new RepeatedField<ItemMsg>();
			groupBonus_ = new RepeatedField<ItemMsg>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneFightPveEndResp(ZoneFightPveEndResp other)
		{
			int num = 11;
			ZoneFightPveEndResp zoneFightPveEndResp12 = default;
			ZoneFightPveEndResp zoneFightPveEndResp3 = default;
			ZoneFightPveEndResp zoneFightPveEndResp5 = default;
			ZoneFightPveEndResp zoneFightPveEndResp9 = default;
			object obj6 = default;
			ZoneFightPveEndResp zoneFightPveEndResp8 = default;
			object obj5 = default;
			ZoneFightPveEndResp zoneFightPveEndResp10 = default;
			object obj7 = default;
			ZoneFightPveEndResp zoneFightPveEndResp7 = default;
			ZoneFightPveEndResp zoneFightPveEndResp = default;
			object obj = default;
			while (true)
			{
				ZoneFightPveEndResp zoneFightPveEndResp11;
				object obj8;
				ZoneFightPveEndResp zoneFightPveEndResp4;
				object obj3;
				ZoneFightPveEndResp zoneFightPveEndResp2;
				object obj2;
				ZoneFightPveEndResp zoneFightPveEndResp6;
				object obj4;
				switch (num)
				{
				case 5:
					zoneFightPveEndResp11 = zoneFightPveEndResp12;
					obj8 = null;
					goto IL_01bf;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneFightPveEndResp3 = this;
						num = 7;
					}
					else
					{
						zoneFightPveEndResp3 = this;
						num = 3;
					}
					break;
				case 1:
					zoneFightPveEndResp4 = zoneFightPveEndResp5;
					obj3 = null;
					goto IL_0211;
				case 12:
					zoneFightPveEndResp9.retInfo_ = (RetInfo)obj6;
					dungeonId_ = other.dungeonId_;
					fightResult_ = other.fightResult_;
					bonus_ = ((RepeatedField<ItemMsg>)(other.bonus_)).Clone();
					groupBonus_ = ((RepeatedField<ItemMsg>)(other.groupBonus_)).Clone();
					passTime_ = other.passTime_;
					fastestPassTime_ = other.fastestPassTime_;
					if (other.dungeonPrivilege_ == null)
					{
						zoneFightPveEndResp12 = this;
						num = 5;
					}
					else
					{
						zoneFightPveEndResp12 = this;
						num = 6;
					}
					break;
				case 2:
					zoneFightPveEndResp8.fightDetail_ = (PlayerFightDetail)obj5;
					if (other.extraParam_ == null)
					{
						zoneFightPveEndResp5 = this;
						num = 1;
					}
					else
					{
						zoneFightPveEndResp5 = this;
						num = 8;
					}
					break;
				case 6:
					zoneFightPveEndResp11 = zoneFightPveEndResp12;
					obj8 = ((DungeonPrivilege)(other.dungeonPrivilege_)).Clone();
					goto IL_01bf;
				case 9:
					zoneFightPveEndResp10.dungeonPrivilege_ = (DungeonPrivilege)obj7;
					if (other.fightDetail_ == null)
					{
						zoneFightPveEndResp7 = this;
						num = 4;
					}
					else
					{
						zoneFightPveEndResp7 = this;
						num = 0;
					}
					break;
				case 7:
					zoneFightPveEndResp2 = zoneFightPveEndResp3;
					obj2 = null;
					goto IL_0198;
				case 4:
					zoneFightPveEndResp6 = zoneFightPveEndResp7;
					obj4 = null;
					goto IL_01e8;
				case 0:
					zoneFightPveEndResp6 = zoneFightPveEndResp7;
					obj4 = ((PlayerFightDetail)(other.fightDetail_)).Clone();
					goto IL_01e8;
				case 8:
					zoneFightPveEndResp4 = zoneFightPveEndResp5;
					obj3 = ((PveEndRespExtraParam)(other.extraParam_)).Clone();
					goto IL_0211;
				case 3:
					zoneFightPveEndResp2 = zoneFightPveEndResp3;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0198;
				case 10:
					{
						zoneFightPveEndResp.extraParam_ = (PveEndRespExtraParam)obj;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_01e8:
					obj5 = obj4;
					zoneFightPveEndResp8 = zoneFightPveEndResp6;
					num = 2;
					break;
					IL_0198:
					obj6 = obj2;
					zoneFightPveEndResp9 = zoneFightPveEndResp2;
					num = 12;
					break;
					IL_01bf:
					obj7 = obj8;
					zoneFightPveEndResp10 = zoneFightPveEndResp11;
					num = 9;
					break;
					IL_0211:
					obj = obj3;
					zoneFightPveEndResp = zoneFightPveEndResp4;
					num = 10;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneFightPveEndResp Clone()
		{
			return new ZoneFightPveEndResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneFightPveEndResp)(this)).Equals((ZoneFightPveEndResp)(other as ZoneFightPveEndResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneFightPveEndResp other)
		{
			int num = ((other != null) ? 6 : 17);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((((ZoneFightPveEndResp)(this)).PassTime != ((ZoneFightPveEndResp)(other)).PassTime) ? 3 : 22);
					break;
				case 9:
					num = ((!object.Equals(((ZoneFightPveEndResp)(this)).DungeonPrivilege, ((ZoneFightPveEndResp)(other)).DungeonPrivilege)) ? 2 : 12);
					break;
				case 23:
					num = (((RepeatedField<ItemMsg>)(groupBonus_)).Equals((RepeatedField<ItemMsg>)(other.groupBonus_)) ? 0 : 4);
					break;
				case 15:
					num = ((!((RepeatedField<ItemMsg>)(bonus_)).Equals((RepeatedField<ItemMsg>)(other.bonus_))) ? 7 : 23);
					break;
				case 8:
					return (byte)(1) != 0;
				case 4:
					return (byte)(0) != 0;
				case 22:
					num = ((((ZoneFightPveEndResp)(this)).FastestPassTime != ((ZoneFightPveEndResp)(other)).FastestPassTime) ? 10 : 9);
					break;
				case 19:
					num = ((((ZoneFightPveEndResp)(this)).DungeonId == ((ZoneFightPveEndResp)(other)).DungeonId) ? 16 : 14);
					break;
				case 21:
					return (byte)(0) != 0;
				case 14:
					return (byte)(0) != 0;
				case 10:
					return (byte)(0) != 0;
				case 20:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 18:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 16:
					num = ((((ZoneFightPveEndResp)(this)).FightResult != ((ZoneFightPveEndResp)(other)).FightResult) ? 1 : 15);
					break;
				case 3:
					return (byte)(0) != 0;
				case 12:
					num = (object.Equals(((ZoneFightPveEndResp)(this)).FightDetail, ((ZoneFightPveEndResp)(other)).FightDetail) ? 5 : 20);
					break;
				case 6:
					num = ((other != this) ? 13 : 8);
					break;
				case 1:
					return (byte)(0) != 0;
				case 13:
					num = (object.Equals(((ZoneFightPveEndResp)(this)).RetInfo, ((ZoneFightPveEndResp)(other)).RetInfo) ? 19 : 21);
					break;
				case 5:
					num = (object.Equals(((ZoneFightPveEndResp)(this)).ExtraParam, ((ZoneFightPveEndResp)(other)).ExtraParam) ? 11 : 18);
					break;
				case 11:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 17;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 1;
					if (retInfo_ != null)
					{
						num = 10;
						continue;
					}
					goto IL_018e;
				case 14:
					num2 ^= ((ZoneFightPveEndResp)(this)).FastestPassTime.GetHashCode();
					goto IL_01b1;
				case 9:
					if (((ZoneFightPveEndResp)(this)).FightResult != 0)
					{
						num = 15;
						continue;
					}
					goto IL_0212;
				case 2:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 11:
					if (dungeonPrivilege_ != null)
					{
						num = 12;
						continue;
					}
					goto IL_0114;
				case 0:
					num2 ^= ((ZoneFightPveEndResp)(this)).PassTime.GetHashCode();
					goto IL_00bd;
				case 13:
					num2 ^= ((ZoneFightPveEndResp)(this)).FightDetail.GetHashCode();
					goto IL_023d;
				case 15:
					num2 ^= ((ZoneFightPveEndResp)(this)).FightResult.GetHashCode();
					goto IL_0212;
				case 12:
					num2 ^= ((ZoneFightPveEndResp)(this)).DungeonPrivilege.GetHashCode();
					goto IL_0114;
				case 6:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 8:
					if (((ZoneFightPveEndResp)(this)).FastestPassTime != 0)
					{
						num = 14;
						continue;
					}
					goto IL_01b1;
				case 4:
					if (extraParam_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0207;
				case 1:
					num2 ^= ((ZoneFightPveEndResp)(this)).ExtraParam.GetHashCode();
					goto IL_0207;
				case 10:
					num2 ^= ((ZoneFightPveEndResp)(this)).RetInfo.GetHashCode();
					goto IL_018e;
				case 5:
					if (((ZoneFightPveEndResp)(this)).DungeonId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00e4;
				case 7:
					num2 ^= ((ZoneFightPveEndResp)(this)).DungeonId.GetHashCode();
					goto IL_00e4;
				case 3:
					num2 ^= bonus_.GetHashCode();
					num2 = ExprUtility.Xor((num2), (groupBonus_.GetHashCode()));
					if (((ZoneFightPveEndResp)(this)).PassTime != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00bd;
				case 16:
					{
						if (fightDetail_ != null)
						{
							num = 13;
							continue;
						}
						goto IL_023d;
					}
					IL_018e:
					num = 5;
					continue;
					IL_00e4:
					num = 9;
					continue;
					IL_0212:
					num = 3;
					continue;
					IL_0207:
					num = 6;
					continue;
					IL_01b1:
					num = 11;
					continue;
					IL_023d:
					num = 4;
					continue;
					IL_00bd:
					num = 8;
					continue;
					IL_0114:
					num = 16;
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
						goto __obf_state_1034_default;
			__obf_state_1034_5:
				((RepeatedField<ItemMsg>)(bonus_)).WriteTo(ref output, (FieldCodec<ItemMsg>)(_repeated_bonus_codec));
				((RepeatedField<ItemMsg>)(groupBonus_)).WriteTo(ref output, (FieldCodec<ItemMsg>)(_repeated_groupBonus_codec));
				if (((ZoneFightPveEndResp)(this)).PassTime != 0)
				{
					goto __obf_state_1034_13;
				}
				goto IL_02df;
			__obf_state_1034_16:
				if (((ZoneFightPveEndResp)(this)).DungeonId != 0)
				{
					goto __obf_state_1034_7;
				}
				goto IL_02ea;
			__obf_state_1034_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((1014709461), (-1014709267)))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneFightPveEndResp)(this)).ExtraParam));
				goto IL_026e;
			__obf_state_1034_6:
				if (_unknownFields != null)
				{
					goto __obf_state_1034_3;
				}
				return;
			__obf_state_1034_11:
				if (dungeonPrivilege_ != null)
				{
					goto __obf_state_1034_14;
				}
				goto IL_0059;
			__obf_state_1034_9:
				if (((ZoneFightPveEndResp)(this)).FastestPassTime != 0)
				{
					goto __obf_state_1034_8;
				}
				goto IL_01f9;
			__obf_state_1034_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)186)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneFightPveEndResp)(this)).FightDetail));
				goto IL_011f;
			__obf_state_1034_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneFightPveEndResp)(this)).FightResult));
				goto IL_02f5;
			__obf_state_1034_default:
				if (retInfo_ != null)
				{
					goto __obf_state_1034_4;
				}
				goto IL_01d8;
			__obf_state_1034_17:
				if (fightDetail_ != null)
				{
					goto __obf_state_1034_0;
				}
				goto IL_011f;
			__obf_state_1034_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1034_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneFightPveEndResp)(this)).FastestPassTime));
				goto IL_01f9;
			__obf_state_1034_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneFightPveEndResp)(this)).PassTime));
				goto IL_02df;
			__obf_state_1034_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(10))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneFightPveEndResp)(this)).RetInfo));
				goto IL_01d8;
			__obf_state_1034_10:
				if (extraParam_ != null)
				{
					goto __obf_state_1034_2;
				}
				goto IL_026e;
			__obf_state_1034_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneFightPveEndResp)(this)).DungeonId));
				goto IL_02ea;
			__obf_state_1034_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)170)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneFightPveEndResp)(this)).DungeonPrivilege));
				goto IL_0059;
			__obf_state_1034_12:
				{
					if (((ZoneFightPveEndResp)(this)).FightResult != 0)
					{
						goto __obf_state_1034_15;
					}
					goto IL_02f5;
				}
			IL_026e:
				goto __obf_state_1034_6;
			IL_01d8:
				goto __obf_state_1034_16;
			IL_02f5:
				goto __obf_state_1034_5;
			IL_011f:
				goto __obf_state_1034_10;
			IL_02df:
				goto __obf_state_1034_9;
			IL_01f9:
				goto __obf_state_1034_11;
			IL_02ea:
				goto __obf_state_1034_12;
			IL_0059:
				goto __obf_state_1034_17;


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
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 15;
						continue;
					}
					goto IL_0111;
				case 14:
					num2 = ExprUtility.Add((num2), (((RepeatedField<ItemMsg>)(bonus_)).CalculateSize((FieldCodec<ItemMsg>)(_repeated_bonus_codec))));
					num2 = ExprUtility.Add((num2), (((RepeatedField<ItemMsg>)(groupBonus_)).CalculateSize((FieldCodec<ItemMsg>)(_repeated_groupBonus_codec))));
					if (((ZoneFightPveEndResp)(this)).PassTime != 0)
					{
						num = 8;
						continue;
					}
					goto IL_031a;
				case 16:
					if (((ZoneFightPveEndResp)(this)).FightResult != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0283;
				case 17:
					if (dungeonPrivilege_ != null)
					{
						num = 3;
						continue;
					}
					goto IL_0325;
				case 2:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneFightPveEndResp)(this)).DungeonId))));
					goto IL_021c;
				case 6:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneFightPveEndResp)(this)).ExtraParam))));
					goto IL_007a;
				case 0:
					if (((ZoneFightPveEndResp)(this)).DungeonId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_021c;
				case 1:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneFightPveEndResp)(this)).FightResult))));
					goto IL_0283;
				case 8:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneFightPveEndResp)(this)).PassTime))));
					goto IL_031a;
				case 7:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 4:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneFightPveEndResp)(this)).FastestPassTime))));
					goto IL_0056;
				case 10:
					if (fightDetail_ != null)
					{
						num = 13;
						continue;
					}
					goto IL_0299;
				case 12:
					if (((ZoneFightPveEndResp)(this)).FastestPassTime != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0056;
				case 13:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneFightPveEndResp)(this)).FightDetail))));
					goto IL_0299;
				case 11:
					if (extraParam_ != null)
					{
						num = 6;
						continue;
					}
					goto IL_007a;
				case 3:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneFightPveEndResp)(this)).DungeonPrivilege))));
					goto IL_0325;
				case 15:
					num2 += (1) + CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneFightPveEndResp)(this)).RetInfo));
					goto IL_0111;
				case 9:
					{
						if (_unknownFields != null)
						{
							num = 7;
							continue;
						}
						break;
					}
					IL_0283:
					num = 14;
					continue;
					IL_0299:
					num = 11;
					continue;
					IL_0056:
					num = 17;
					continue;
					IL_0111:
					num = 0;
					continue;
					IL_007a:
					num = 9;
					continue;
					IL_021c:
					num = 16;
					continue;
					IL_031a:
					num = 12;
					continue;
					IL_0325:
					num = 10;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneFightPveEndResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1035_default;
			__obf_state_1035_19:
				if (((ZoneFightPveEndResp)(other)).FightResult != 0)
				{
					goto __obf_state_1035_10;
				}
				goto IL_00e6;
			__obf_state_1035_10:
				((ZoneFightPveEndResp)(this)).FightResult = (((ZoneFightPveEndResp)(other)).FightResult);
				goto IL_00e6;
			__obf_state_1035_9:
				((ZoneFightPveEndResp)(this)).FightDetail = (PlayerFightDetail)(new PlayerFightDetail());
				goto IL_036b;
			__obf_state_1035_8:
				((RepeatedField<ItemMsg>)(bonus_)).Add((IEnumerable<ItemMsg>)(other.bonus_));
				((RepeatedField<ItemMsg>)(groupBonus_)).Add((IEnumerable<ItemMsg>)(other.groupBonus_));
				if (((ZoneFightPveEndResp)(other)).PassTime != 0)
				{
					goto __obf_state_1035_18;
				}
				goto IL_00c6;
			__obf_state_1035_16:
				if (((ZoneFightPveEndResp)(other)).FastestPassTime != 0)
				{
					goto __obf_state_1035_14;
				}
				goto IL_0291;
			__obf_state_1035_23:
				((ZoneFightPveEndResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_034a;
			__obf_state_1035_4:
				((ZoneFightPveEndResp)(this)).ExtraParam = (PveEndRespExtraParam)(new PveEndRespExtraParam());
				goto IL_00a5;
			__obf_state_1035_0:
				((PveEndRespExtraParam)(((ZoneFightPveEndResp)(this)).ExtraParam)).MergeFrom((PveEndRespExtraParam)(((ZoneFightPveEndResp)(other)).ExtraParam));
				goto IL_0360;
			__obf_state_1035_3:
				if (other.fightDetail_ != null)
				{
					goto __obf_state_1035_20;
				}
				goto IL_00fc;
			__obf_state_1035_20:
				if (fightDetail_ == null)
				{
					goto __obf_state_1035_9;
				}
				goto IL_036b;
			__obf_state_1035_1:
				((ZoneFightPveEndResp)(this)).DungeonId = (((ZoneFightPveEndResp)(other)).DungeonId);
				goto IL_00b0;
			__obf_state_1035_24:
				if (other.dungeonPrivilege_ != null)
				{
					goto __obf_state_1035_5;
				}
				goto IL_029c;
			__obf_state_1035_21:
				((DungeonPrivilege)(((ZoneFightPveEndResp)(this)).DungeonPrivilege)).MergeFrom((DungeonPrivilege)(((ZoneFightPveEndResp)(other)).DungeonPrivilege));
				goto IL_029c;
			__obf_state_1035_13:
				((RetInfo)(((ZoneFightPveEndResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneFightPveEndResp)(other)).RetInfo));
				goto IL_0261;
			__obf_state_1035_7:
				((PlayerFightDetail)(((ZoneFightPveEndResp)(this)).FightDetail)).MergeFrom((PlayerFightDetail)(((ZoneFightPveEndResp)(other)).FightDetail));
				goto IL_00fc;
			__obf_state_1035_5:
				if (dungeonPrivilege_ == null)
				{
					goto __obf_state_1035_6;
				}
				goto IL_01b6;
			__obf_state_1035_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_1035_2;
				}
				goto IL_0261;
			__obf_state_1035_14:
				((ZoneFightPveEndResp)(this)).FastestPassTime = (((ZoneFightPveEndResp)(other)).FastestPassTime);
				goto IL_0291;
			__obf_state_1035_6:
				((ZoneFightPveEndResp)(this)).DungeonPrivilege = (DungeonPrivilege)(new DungeonPrivilege());
				goto IL_01b6;
			__obf_state_1035_2:
				if (retInfo_ == null)
				{
					goto __obf_state_1035_23;
				}
				goto IL_034a;
			__obf_state_1035_22:
				if (extraParam_ == null)
				{
					goto __obf_state_1035_4;
				}
				goto IL_00a5;
			__obf_state_1035_18:
				((ZoneFightPveEndResp)(this)).PassTime = (((ZoneFightPveEndResp)(other)).PassTime);
				goto IL_00c6;
			__obf_state_1035_12:
				if (other.extraParam_ != null)
				{
					goto __obf_state_1035_22;
				}
				goto IL_0360;
			__obf_state_1035_11:
				if (((ZoneFightPveEndResp)(other)).DungeonId != 0)
				{
					goto __obf_state_1035_1;
				}
				goto IL_00b0;
			__obf_state_1035_15:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0291:
				goto __obf_state_1035_24;
			IL_00e6:
				goto __obf_state_1035_8;
			IL_00c6:
				goto __obf_state_1035_16;
			IL_01b6:
				goto __obf_state_1035_21;
			IL_0261:
				goto __obf_state_1035_11;
			IL_029c:
				goto __obf_state_1035_3;
			IL_00b0:
				goto __obf_state_1035_19;
			IL_036b:
				goto __obf_state_1035_7;
			IL_00fc:
				goto __obf_state_1035_12;
			IL_0360:
				goto __obf_state_1035_15;
			IL_00a5:
				goto __obf_state_1035_0;
			IL_034a:
				goto __obf_state_1035_13;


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
				int num = 5;
				while (true)
				{
					switch (num)
					{
					case 11:
						num = ((num2 != (uint)34) ? 21 : 3);
						continue;
					case 7:
						num = ((num2 <= (uint)16) ? 16 : 0);
						continue;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 28:
						num = ((num2 != (uint)170) ? 22 : 13);
						continue;
					case 17:
						if (num2 != (uint)(194))
						{
							goto IL_01ac;
						}
						num = 6;
						continue;
					case 20:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneFightPveEndResp)(this)).ExtraParam));
						break;
					case 22:
						num = ((num2 == (uint)186) ? 23 : 17);
						continue;
					case 31:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneFightPveEndResp)(this)).DungeonPrivilege));
						break;
					case 16:
						num = ((num2 == (uint)(10)) ? 27 : 15);
						continue;
					case 26:
						((ZoneFightPveEndResp)(this)).FightDetail = (PlayerFightDetail)(new PlayerFightDetail());
						goto IL_01a1;
					case 4:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneFightPveEndResp)(this)).FightDetail));
						break;
					case 18:
						((ZoneFightPveEndResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_03f6;
					case 24:
						num = ((num2 != (uint)56) ? 30 : 8);
						continue;
					case 14:
						num = ((num2 > (uint)64) ? 28 : 24);
						continue;
					case 6:
						if (extraParam_ == null)
						{
							num = 19;
							continue;
						}
						goto IL_021d;
					case 21:
						if (num2 != (uint)(42))
						{
							goto IL_01ac;
						}
						num = 29;
						continue;
					case 23:
						if (fightDetail_ == null)
						{
							num = 26;
							continue;
						}
						goto IL_01a1;
					case 12:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 13:
						if (dungeonPrivilege_ == null)
						{
							num = 25;
							continue;
						}
						goto IL_0347;
					case 2:
						((ZoneFightPveEndResp)(this)).FightResult = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 29:
						((RepeatedField<ItemMsg>)(groupBonus_)).AddEntriesFrom(ref input, (FieldCodec<ItemMsg>)(_repeated_groupBonus_codec));
						break;
					default:
						num = ((num2 <= (uint)(42)) ? 7 : 14);
						continue;
					case 8:
						((ZoneFightPveEndResp)(this)).PassTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 27:
						if (retInfo_ == null)
						{
							num = 18;
							continue;
						}
						goto IL_03f6;
					case 3:
						((RepeatedField<ItemMsg>)(bonus_)).AddEntriesFrom(ref input, (FieldCodec<ItemMsg>)(_repeated_bonus_codec));
						break;
					case 32:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneFightPveEndResp)(this)).RetInfo));
						break;
					case 15:
						if (num2 != (uint)16)
						{
							goto IL_01ac;
						}
						num = 9;
						continue;
					case 19:
						((ZoneFightPveEndResp)(this)).ExtraParam = (PveEndRespExtraParam)(new PveEndRespExtraParam());
						goto IL_021d;
					case 25:
						((ZoneFightPveEndResp)(this)).DungeonPrivilege = (DungeonPrivilege)(new DungeonPrivilege());
						goto IL_0347;
					case 30:
						if (num2 != (uint)64)
						{
							goto IL_01ac;
						}
						num = 10;
						continue;
					case 9:
						((ZoneFightPveEndResp)(this)).DungeonId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 11 : 2);
						continue;
					case 10:
						{
							((ZoneFightPveEndResp)(this)).FastestPassTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_03f6:
						num = 32;
						continue;
						IL_01a1:
						num = 4;
						continue;
						IL_0347:
						num = 31;
						continue;
						IL_021d:
						num = 20;
						continue;
						IL_01ac:
						num = 12;
						continue;
					}
					break;
				}
			}
		}
	}
}
