namespace Vcm.Protocol
{
	public sealed class ZoneArenaMainInfo : IMessage<ZoneArenaMainInfo>, IMessage, IEquatable<ZoneArenaMainInfo>, IDeepCloneable<ZoneArenaMainInfo>, IBufferMessage, IMsg
	{
		[DebuggerNonUserCode]
		public static class Types
		{
			public enum Status
			{
				[OriginalName("E_STATUS_INIT")]
				EStatusInit,
				[OriginalName("E_STATUS_ENTER")]
				EStatusEnter,
				[OriginalName("E_STATUS_FIGHT")]
				EStatusFight
			}
		}

		private static readonly MessageParser<ZoneArenaMainInfo> _parser = new MessageParser<ZoneArenaMainInfo>(() => new ZoneArenaMainInfo());

		private UnknownFieldSet _unknownFields;

		public const int StatusFieldNumber = 1;

		private int status_;

		public const int WinBattleCntFieldNumber = 2;

		private int winBattleCnt_;

		public const int TotalBattleCntFieldNumber = 3;

		private int totalBattleCnt_;

		public const int RemainRefreshCntFieldNumber = 4;

		private int remainRefreshCnt_;

		public const int RemainCntFieldNumber = 5;

		private int remainCnt_;

		public const int TotalCntFieldNumber = 6;

		private int totalCnt_;

		public const int IsNoRewardFieldNumber = 7;

		private bool isNoReward_;

		public const int RandomCharacterListFieldNumber = 11;

		private static readonly FieldCodec<ZoneArenaIpCharacterInfo> _repeated_randomCharacterList_codec = FieldCodec.ForMessage(((uint)90), (MessageParser<ZoneArenaIpCharacterInfo>)(ZoneArenaIpCharacterInfo.Parser));

		private readonly RepeatedField<ZoneArenaIpCharacterInfo> randomCharacterList_;

		public const int RandomCellBoxListFieldNumber = 12;

		private static readonly FieldCodec<ZoneArenaRandomCellBoxItem> _repeated_randomCellBoxList_codec = FieldCodec.ForMessage(((uint)98), (MessageParser<ZoneArenaRandomCellBoxItem>)(ZoneArenaRandomCellBoxItem.Parser));

		private readonly RepeatedField<ZoneArenaRandomCellBoxItem> randomCellBoxList_;

		public const int CharacterListFieldNumber = 21;

		private static readonly FieldCodec<ZoneArenaIpCharacterInfo> _repeated_characterList_codec = FieldCodec.ForMessage(((uint)170), (MessageParser<ZoneArenaIpCharacterInfo>)(ZoneArenaIpCharacterInfo.Parser));

		private readonly RepeatedField<ZoneArenaIpCharacterInfo> characterList_;

		public const int CellBoxTeamFieldNumber = 23;

		private CellBoxTeamInfo cellBoxTeam_;

		public const int ShopInfoFieldNumber = 24;

		private ChessCardShopInfo shopInfo_;

		public const int BattleInfoListFieldNumber = 25;

		private static readonly FieldCodec<ZoneArenaBattleInfo> _repeated_battleInfoList_codec = FieldCodec.ForMessage(((uint)202), (MessageParser<ZoneArenaBattleInfo>)(ZoneArenaBattleInfo.Parser));

		private readonly RepeatedField<ZoneArenaBattleInfo> battleInfoList_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneArenaMainInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleArenaReflection.Descriptor)).MessageTypes[6];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneArenaMainInfo.Descriptor;

		[DebuggerNonUserCode]
		public int Status
		{
			get
			{
				return status_;
			}
			set
			{
				status_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int WinBattleCnt
		{
			get
			{
				return winBattleCnt_;
			}
			set
			{
				winBattleCnt_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TotalBattleCnt
		{
			get
			{
				return totalBattleCnt_;
			}
			set
			{
				totalBattleCnt_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RemainRefreshCnt
		{
			get
			{
				return remainRefreshCnt_;
			}
			set
			{
				remainRefreshCnt_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RemainCnt
		{
			get
			{
				return remainCnt_;
			}
			set
			{
				remainCnt_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TotalCnt
		{
			get
			{
				return totalCnt_;
			}
			set
			{
				totalCnt_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool IsNoReward
		{
			get
			{
				return isNoReward_;
			}
			set
			{
				isNoReward_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ZoneArenaIpCharacterInfo> RandomCharacterList => randomCharacterList_;

		[DebuggerNonUserCode]
		public RepeatedField<ZoneArenaRandomCellBoxItem> RandomCellBoxList => randomCellBoxList_;

		[DebuggerNonUserCode]
		public RepeatedField<ZoneArenaIpCharacterInfo> CharacterList => characterList_;

		[DebuggerNonUserCode]
		public CellBoxTeamInfo CellBoxTeam
		{
			get
			{
				return cellBoxTeam_;
			}
			set
			{
				cellBoxTeam_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ChessCardShopInfo ShopInfo
		{
			get
			{
				return shopInfo_;
			}
			set
			{
				shopInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ZoneArenaBattleInfo> BattleInfoList => battleInfoList_;

		[DebuggerNonUserCode]
		public ZoneArenaMainInfo()
		{
			randomCharacterList_ = new RepeatedField<ZoneArenaIpCharacterInfo>();
			randomCellBoxList_ = new RepeatedField<ZoneArenaRandomCellBoxItem>();
			characterList_ = new RepeatedField<ZoneArenaIpCharacterInfo>();
			battleInfoList_ = new RepeatedField<ZoneArenaBattleInfo>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneArenaMainInfo(ZoneArenaMainInfo other)
		{
			int num = 1;
			ZoneArenaMainInfo zoneArenaMainInfo5 = default;
			ZoneArenaMainInfo zoneArenaMainInfo6 = default;
			object obj4 = default;
			ZoneArenaMainInfo zoneArenaMainInfo3 = default;
			ZoneArenaMainInfo zoneArenaMainInfo = default;
			object obj = default;
			while (true)
			{
				ZoneArenaMainInfo zoneArenaMainInfo4;
				object obj3;
				ZoneArenaMainInfo zoneArenaMainInfo2;
				object obj2;
				switch (num)
				{
				case 0:
					zoneArenaMainInfo4 = zoneArenaMainInfo5;
					obj3 = null;
					goto IL_0160;
				case 5:
					zoneArenaMainInfo6.cellBoxTeam_ = (CellBoxTeamInfo)obj4;
					if (other.shopInfo_ == null)
					{
						zoneArenaMainInfo5 = this;
						num = 0;
					}
					else
					{
						zoneArenaMainInfo5 = this;
						num = 6;
					}
					continue;
				case 2:
					zoneArenaMainInfo2 = zoneArenaMainInfo3;
					obj2 = null;
					goto IL_0139;
				case 6:
					zoneArenaMainInfo4 = zoneArenaMainInfo5;
					obj3 = ((ChessCardShopInfo)(other.shopInfo_)).Clone();
					goto IL_0160;
				case 4:
					zoneArenaMainInfo2 = zoneArenaMainInfo3;
					obj2 = ((CellBoxTeamInfo)(other.cellBoxTeam_)).Clone();
					goto IL_0139;
				case 3:
					{
						zoneArenaMainInfo.shopInfo_ = (ChessCardShopInfo)obj;
						battleInfoList_ = ((RepeatedField<ZoneArenaBattleInfo>)(other.battleInfoList_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0139:
					obj4 = obj2;
					zoneArenaMainInfo6 = zoneArenaMainInfo2;
					num = 5;
					continue;
					IL_0160:
					obj = obj3;
					zoneArenaMainInfo = zoneArenaMainInfo4;
					num = 3;
					continue;
				}
				this..ctor();
				status_ = other.status_;
				winBattleCnt_ = other.winBattleCnt_;
				totalBattleCnt_ = other.totalBattleCnt_;
				remainRefreshCnt_ = other.remainRefreshCnt_;
				remainCnt_ = other.remainCnt_;
				totalCnt_ = other.totalCnt_;
				isNoReward_ = other.isNoReward_;
				randomCharacterList_ = ((RepeatedField<ZoneArenaIpCharacterInfo>)(other.randomCharacterList_)).Clone();
				randomCellBoxList_ = ((RepeatedField<ZoneArenaRandomCellBoxItem>)(other.randomCellBoxList_)).Clone();
				characterList_ = ((RepeatedField<ZoneArenaIpCharacterInfo>)(other.characterList_)).Clone();
				if (other.cellBoxTeam_ == null)
				{
					zoneArenaMainInfo3 = this;
					num = 2;
				}
				else
				{
					zoneArenaMainInfo3 = this;
					num = 4;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneArenaMainInfo Clone()
		{
			return new ZoneArenaMainInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneArenaMainInfo)(this)).Equals((ZoneArenaMainInfo)(other as ZoneArenaMainInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneArenaMainInfo other)
		{
			int num = ((other == null) ? 17 : 23);
			while (true)
			{
				switch (num)
				{
				case 29:
					return (byte)(0) != 0;
				case 12:
					num = ((!object.Equals(((ZoneArenaMainInfo)(this)).CellBoxTeam, ((ZoneArenaMainInfo)(other)).CellBoxTeam)) ? 25 : 2);
					break;
				case 9:
					return (byte)(0) != 0;
				case 26:
					return (byte)(0) != 0;
				case 3:
					num = ((((ZoneArenaMainInfo)(this)).Status == ((ZoneArenaMainInfo)(other)).Status) ? 14 : 24);
					break;
				case 22:
					num = ((((ZoneArenaMainInfo)(this)).RemainCnt != ((ZoneArenaMainInfo)(other)).RemainCnt) ? 26 : 1);
					break;
				case 28:
					return (byte)(0) != 0;
				case 13:
					return (byte)(0) != 0;
				case 15:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 20:
					num = (((RepeatedField<ZoneArenaIpCharacterInfo>)(characterList_)).Equals((RepeatedField<ZoneArenaIpCharacterInfo>)(other.characterList_)) ? 12 : 28);
					break;
				case 2:
					num = (object.Equals(((ZoneArenaMainInfo)(this)).ShopInfo, ((ZoneArenaMainInfo)(other)).ShopInfo) ? 0 : 16);
					break;
				case 8:
					num = ((((ZoneArenaMainInfo)(this)).TotalBattleCnt == ((ZoneArenaMainInfo)(other)).TotalBattleCnt) ? 18 : 29);
					break;
				case 0:
					num = (((RepeatedField<ZoneArenaBattleInfo>)(battleInfoList_)).Equals((RepeatedField<ZoneArenaBattleInfo>)(other.battleInfoList_)) ? 5 : 13);
					break;
				case 23:
					num = ((other == this) ? 6 : 3);
					break;
				case 4:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				case 25:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 24:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 21:
					return (byte)(0) != 0;
				case 27:
					num = ((!((RepeatedField<ZoneArenaRandomCellBoxItem>)(randomCellBoxList_)).Equals((RepeatedField<ZoneArenaRandomCellBoxItem>)(other.randomCellBoxList_))) ? 7 : 20);
					break;
				case 6:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 19:
					num = ((((ZoneArenaMainInfo)(this)).IsNoReward == ((ZoneArenaMainInfo)(other)).IsNoReward) ? 10 : 11);
					break;
				case 16:
					return (byte)(0) != 0;
				case 14:
					num = ((((ZoneArenaMainInfo)(this)).WinBattleCnt != ((ZoneArenaMainInfo)(other)).WinBattleCnt) ? 4 : 8);
					break;
				case 18:
					num = ((((ZoneArenaMainInfo)(this)).RemainRefreshCnt != ((ZoneArenaMainInfo)(other)).RemainRefreshCnt) ? 15 : 22);
					break;
				case 10:
					num = (((RepeatedField<ZoneArenaIpCharacterInfo>)(randomCharacterList_)).Equals((RepeatedField<ZoneArenaIpCharacterInfo>)(other.randomCharacterList_)) ? 27 : 9);
					break;
				case 11:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((((ZoneArenaMainInfo)(this)).TotalCnt == ((ZoneArenaMainInfo)(other)).TotalCnt) ? 19 : 21);
					break;
				case 5:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 11;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneArenaMainInfo)(this)).Status != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0200;
				case 16:
					if (((ZoneArenaMainInfo)(this)).TotalBattleCnt != 0)
					{
						num = 12;
						continue;
					}
					goto IL_006e;
				case 3:
					num2 ^= ((ZoneArenaMainInfo)(this)).IsNoReward.GetHashCode();
					goto IL_023a;
				case 17:
					num2 ^= randomCharacterList_.GetHashCode();
					num2 = ExprUtility.Xor((num2), (randomCellBoxList_.GetHashCode()));
					num2 = ExprUtility.Xor((num2), (characterList_.GetHashCode()));
					if (cellBoxTeam_ != null)
					{
						num = 8;
						continue;
					}
					goto IL_02e1;
				case 2:
					num2 ^= ((ZoneArenaMainInfo)(this)).WinBattleCnt.GetHashCode();
					goto IL_029c;
				case 13:
					num2 ^= ((ZoneArenaMainInfo)(this)).RemainCnt.GetHashCode();
					goto IL_01cc;
				case 8:
					num2 = ExprUtility.Xor((num2), (((ZoneArenaMainInfo)(this)).CellBoxTeam.GetHashCode()));
					goto IL_02e1;
				case 10:
					num2 ^= ((ZoneArenaMainInfo)(this)).TotalCnt.GetHashCode();
					goto IL_007e;
				case 12:
					num2 = ExprUtility.Xor((num2), (((ZoneArenaMainInfo)(this)).TotalBattleCnt.GetHashCode()));
					goto IL_006e;
				case 4:
					num2 ^= battleInfoList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 19;
						continue;
					}
					break;
				case 6:
					if (((ZoneArenaMainInfo)(this)).TotalCnt != 0)
					{
						num = 10;
						continue;
					}
					goto IL_007e;
				case 18:
					if (((ZoneArenaMainInfo)(this)).RemainRefreshCnt != 0)
					{
						num = 9;
						continue;
					}
					goto IL_01f5;
				case 1:
					num2 = ExprUtility.Xor((num2), (((ZoneArenaMainInfo)(this)).ShopInfo.GetHashCode()));
					goto IL_0161;
				case 14:
					if (shopInfo_ != null)
					{
						num = 1;
						continue;
					}
					goto IL_0161;
				case 19:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (((ZoneArenaMainInfo)(this)).Status.GetHashCode()));
					goto IL_0200;
				case 9:
					num2 = ExprUtility.Xor((num2), (((ZoneArenaMainInfo)(this)).RemainRefreshCnt.GetHashCode()));
					goto IL_01f5;
				case 15:
					if (((ZoneArenaMainInfo)(this)).RemainCnt != 0)
					{
						num = 13;
						continue;
					}
					goto IL_01cc;
				case 7:
					if (((ZoneArenaMainInfo)(this)).WinBattleCnt != 0)
					{
						num = 2;
						continue;
					}
					goto IL_029c;
				case 5:
					{
						if (((ZoneArenaMainInfo)(this)).IsNoReward)
						{
							num = 3;
							continue;
						}
						goto IL_023a;
					}
					IL_02e1:
					num = 14;
					continue;
					IL_023a:
					num = 17;
					continue;
					IL_0161:
					num = 4;
					continue;
					IL_01f5:
					num = 15;
					continue;
					IL_0200:
					num = 7;
					continue;
					IL_006e:
					num = 18;
					continue;
					IL_007e:
					num = 5;
					continue;
					IL_01cc:
					num = 6;
					continue;
					IL_029c:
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
						goto __obf_state_413_default;
			__obf_state_413_11:
				if (((ZoneArenaMainInfo)(this)).TotalBattleCnt != 0)
				{
					goto __obf_state_413_16;
				}
				goto IL_007b;
			__obf_state_413_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneArenaMainInfo)(this)).Status));
				goto IL_0073;
			__obf_state_413_14:
				((RepeatedField<ZoneArenaBattleInfo>)(battleInfoList_)).WriteTo(ref output, (FieldCodec<ZoneArenaBattleInfo>)(_repeated_battleInfoList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_413_7;
				}
				return;
			__obf_state_413_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneArenaMainInfo)(this)).RemainCnt));
				goto IL_01e2;
			__obf_state_413_3:
				if (((ZoneArenaMainInfo)(this)).TotalCnt != 0)
				{
					goto __obf_state_413_10;
				}
				goto IL_0144;
			__obf_state_413_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneArenaMainInfo)(this)).TotalBattleCnt));
				goto IL_007b;
			__obf_state_413_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneArenaMainInfo)(this)).WinBattleCnt));
				goto IL_0389;
			__obf_state_413_15:
				if (((ZoneArenaMainInfo)(this)).RemainCnt != 0)
				{
					goto __obf_state_413_4;
				}
				goto IL_01e2;
			__obf_state_413_8:
				if (((ZoneArenaMainInfo)(this)).WinBattleCnt != 0)
				{
					goto __obf_state_413_2;
				}
				goto IL_0389;
			__obf_state_413_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneArenaMainInfo)(this)).IsNoReward ? ((byte)1) : ((byte)0))) != 0);
				goto IL_00d1;
			__obf_state_413_12:
				if (((ZoneArenaMainInfo)(this)).IsNoReward)
				{
					goto __obf_state_413_13;
				}
				goto IL_00d1;
			__obf_state_413_7:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_413_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneArenaMainInfo)(this)).RemainRefreshCnt));
				goto IL_019a;
			__obf_state_413_6:
				((RepeatedField<ZoneArenaIpCharacterInfo>)(randomCharacterList_)).WriteTo(ref output, (FieldCodec<ZoneArenaIpCharacterInfo>)(_repeated_randomCharacterList_codec));
				((RepeatedField<ZoneArenaRandomCellBoxItem>)(randomCellBoxList_)).WriteTo(ref output, (FieldCodec<ZoneArenaRandomCellBoxItem>)(_repeated_randomCellBoxList_codec));
				((RepeatedField<ZoneArenaIpCharacterInfo>)(characterList_)).WriteTo(ref output, (FieldCodec<ZoneArenaIpCharacterInfo>)(_repeated_characterList_codec));
				if (cellBoxTeam_ != null)
				{
					goto __obf_state_413_19;
				}
				goto IL_037e;
			__obf_state_413_19:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)186)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneArenaMainInfo)(this)).CellBoxTeam));
				goto IL_037e;
			__obf_state_413_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneArenaMainInfo)(this)).TotalCnt));
				goto IL_0144;
			__obf_state_413_18:
				if (((ZoneArenaMainInfo)(this)).RemainRefreshCnt != 0)
				{
					goto __obf_state_413_9;
				}
				goto IL_019a;
			__obf_state_413_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(194))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneArenaMainInfo)(this)).ShopInfo));
				goto IL_00dc;
			__obf_state_413_default:
				if (((ZoneArenaMainInfo)(this)).Status != 0)
				{
					goto __obf_state_413_5;
				}
				goto IL_0073;
			__obf_state_413_0:
				{
					if (shopInfo_ != null)
					{
						goto __obf_state_413_1;
					}
					goto IL_00dc;
				}
			IL_0144:
				goto __obf_state_413_12;
			IL_00dc:
				goto __obf_state_413_14;
			IL_01e2:
				goto __obf_state_413_3;
			IL_037e:
				goto __obf_state_413_0;
			IL_019a:
				goto __obf_state_413_15;
			IL_007b:
				goto __obf_state_413_18;
			IL_00d1:
				goto __obf_state_413_6;
			IL_0073:
				goto __obf_state_413_8;
			IL_0389:
				goto __obf_state_413_11;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 17;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneArenaMainInfo)(this)).ShopInfo))))));
					goto IL_0355;
				case 19:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneArenaMainInfo)(this)).TotalCnt))));
					goto IL_00d0;
				default:
					num2 = 0;
					if (((ZoneArenaMainInfo)(this)).Status != 0)
					{
						num = 6;
						continue;
					}
					goto IL_02a5;
				case 11:
					if (((ZoneArenaMainInfo)(this)).RemainCnt != 0)
					{
						num = 0;
						continue;
					}
					goto IL_02f7;
				case 16:
					if (((ZoneArenaMainInfo)(this)).TotalBattleCnt != 0)
					{
						num = 9;
						continue;
					}
					goto IL_029a;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneArenaMainInfo)(this)).RemainCnt));
					goto IL_02f7;
				case 9:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneArenaMainInfo)(this)).TotalBattleCnt));
					goto IL_029a;
				case 5:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneArenaMainInfo)(this)).CellBoxTeam))));
					goto IL_028f;
				case 3:
					if (((ZoneArenaMainInfo)(this)).WinBattleCnt != 0)
					{
						num = 14;
						continue;
					}
					goto IL_0380;
				case 8:
					num2 += ((RepeatedField<ZoneArenaBattleInfo>)(battleInfoList_)).CalculateSize((FieldCodec<ZoneArenaBattleInfo>)(_repeated_battleInfoList_codec));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 10:
					num2 = ExprUtility.Add((num2), (((RepeatedField<ZoneArenaIpCharacterInfo>)(randomCharacterList_)).CalculateSize((FieldCodec<ZoneArenaIpCharacterInfo>)(_repeated_randomCharacterList_codec))));
					num2 += ((RepeatedField<ZoneArenaRandomCellBoxItem>)(randomCellBoxList_)).CalculateSize((FieldCodec<ZoneArenaRandomCellBoxItem>)(_repeated_randomCellBoxList_codec));
					num2 += ((RepeatedField<ZoneArenaIpCharacterInfo>)(characterList_)).CalculateSize((FieldCodec<ZoneArenaIpCharacterInfo>)(_repeated_characterList_codec));
					if (cellBoxTeam_ != null)
					{
						num = 5;
						continue;
					}
					goto IL_028f;
				case 13:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneArenaMainInfo)(this)).RemainRefreshCnt))));
					goto IL_0375;
				case 6:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneArenaMainInfo)(this)).Status));
					goto IL_02a5;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 7:
					if (((ZoneArenaMainInfo)(this)).RemainRefreshCnt != 0)
					{
						num = 13;
						continue;
					}
					goto IL_0375;
				case 18:
					if (shopInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_0355;
				case 2:
					num2 += 2;
					goto IL_038b;
				case 15:
					if (((ZoneArenaMainInfo)(this)).IsNoReward)
					{
						num = 2;
						continue;
					}
					goto IL_038b;
				case 14:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneArenaMainInfo)(this)).WinBattleCnt))));
					goto IL_0380;
				case 12:
					{
						if (((ZoneArenaMainInfo)(this)).TotalCnt != 0)
						{
							num = 19;
							continue;
						}
						goto IL_00d0;
					}
					IL_038b:
					num = 10;
					continue;
					IL_02f7:
					num = 12;
					continue;
					IL_0375:
					num = 11;
					continue;
					IL_0355:
					num = 8;
					continue;
					IL_02a5:
					num = 3;
					continue;
					IL_0380:
					num = 16;
					continue;
					IL_028f:
					num = 18;
					continue;
					IL_00d0:
					num = 15;
					continue;
					IL_029a:
					num = 7;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneArenaMainInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_414_default;
			__obf_state_414_5:
				((ZoneArenaMainInfo)(this)).TotalCnt = (((ZoneArenaMainInfo)(other)).TotalCnt);
				goto IL_0321;
			__obf_state_414_11:
				((ZoneArenaMainInfo)(this)).WinBattleCnt = (((ZoneArenaMainInfo)(other)).WinBattleCnt);
				goto IL_007a;
			__obf_state_414_9:
				if (((ZoneArenaMainInfo)(other)).IsNoReward)
				{
					goto __obf_state_414_16;
				}
				goto IL_0363;
			__obf_state_414_4:
				if (((ZoneArenaMainInfo)(other)).TotalCnt != 0)
				{
					goto __obf_state_414_5;
				}
				goto IL_0321;
			__obf_state_414_16:
				((ZoneArenaMainInfo)(this)).IsNoReward = ((((ZoneArenaMainInfo)(other)).IsNoReward ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0363;
			__obf_state_414_22:
				if (shopInfo_ == null)
				{
					goto __obf_state_414_0;
				}
				goto IL_0072;
			__obf_state_414_12:
				((ZoneArenaMainInfo)(this)).RemainRefreshCnt = (((ZoneArenaMainInfo)(other)).RemainRefreshCnt);
				goto IL_0178;
			__obf_state_414_2:
				if (((ZoneArenaMainInfo)(other)).WinBattleCnt != 0)
				{
					goto __obf_state_414_11;
				}
				goto IL_007a;
			__obf_state_414_1:
				((ZoneArenaMainInfo)(this)).CellBoxTeam = (CellBoxTeamInfo)(new CellBoxTeamInfo());
				goto IL_0115;
			__obf_state_414_13:
				((ZoneArenaMainInfo)(this)).RemainCnt = (((ZoneArenaMainInfo)(other)).RemainCnt);
				goto IL_00a1;
			__obf_state_414_7:
				if (((ZoneArenaMainInfo)(other)).RemainCnt != 0)
				{
					goto __obf_state_414_13;
				}
				goto IL_00a1;
			__obf_state_414_0:
				((ZoneArenaMainInfo)(this)).ShopInfo = (ChessCardShopInfo)(new ChessCardShopInfo());
				goto IL_0072;
			__obf_state_414_14:
				if (((ZoneArenaMainInfo)(other)).TotalBattleCnt != 0)
				{
					goto __obf_state_414_20;
				}
				goto IL_01f4;
			__obf_state_414_8:
				if (other.shopInfo_ != null)
				{
					goto __obf_state_414_22;
				}
				goto IL_0082;
			__obf_state_414_6:
				((ZoneArenaMainInfo)(this)).Status = (((ZoneArenaMainInfo)(other)).Status);
				goto IL_01c3;
			__obf_state_414_default:
				if (((ZoneArenaMainInfo)(other)).Status != 0)
				{
					goto __obf_state_414_6;
				}
				goto IL_01c3;
			__obf_state_414_19:
				((RepeatedField<ZoneArenaIpCharacterInfo>)(randomCharacterList_)).Add((IEnumerable<ZoneArenaIpCharacterInfo>)(other.randomCharacterList_));
				((RepeatedField<ZoneArenaRandomCellBoxItem>)(randomCellBoxList_)).Add((IEnumerable<ZoneArenaRandomCellBoxItem>)(other.randomCellBoxList_));
				((RepeatedField<ZoneArenaIpCharacterInfo>)(characterList_)).Add((IEnumerable<ZoneArenaIpCharacterInfo>)(other.characterList_));
				if (other.cellBoxTeam_ != null)
				{
					goto __obf_state_414_10;
				}
				goto IL_00dd;
			__obf_state_414_10:
				if (cellBoxTeam_ == null)
				{
					goto __obf_state_414_1;
				}
				goto IL_0115;
			__obf_state_414_20:
				((ZoneArenaMainInfo)(this)).TotalBattleCnt = (((ZoneArenaMainInfo)(other)).TotalBattleCnt);
				goto IL_01f4;
			__obf_state_414_18:
				if (((ZoneArenaMainInfo)(other)).RemainRefreshCnt != 0)
				{
					goto __obf_state_414_12;
				}
				goto IL_0178;
			__obf_state_414_15:
				((ChessCardShopInfo)(((ZoneArenaMainInfo)(this)).ShopInfo)).MergeFrom((ChessCardShopInfo)(((ZoneArenaMainInfo)(other)).ShopInfo));
				goto IL_0082;
			__obf_state_414_17:
				((CellBoxTeamInfo)(((ZoneArenaMainInfo)(this)).CellBoxTeam)).MergeFrom((CellBoxTeamInfo)(((ZoneArenaMainInfo)(other)).CellBoxTeam));
				goto IL_00dd;
			__obf_state_414_21:
				{
					((RepeatedField<ZoneArenaBattleInfo>)(battleInfoList_)).Add((IEnumerable<ZoneArenaBattleInfo>)(other.battleInfoList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0072:
				goto __obf_state_414_15;
			IL_00dd:
				goto __obf_state_414_8;
			IL_01c3:
				goto __obf_state_414_2;
			IL_0082:
				goto __obf_state_414_21;
			IL_0321:
				goto __obf_state_414_9;
			IL_01f4:
				goto __obf_state_414_18;
			IL_0363:
				goto __obf_state_414_19;
			IL_00a1:
				goto __obf_state_414_4;
			IL_0115:
				goto __obf_state_414_17;
			IL_0178:
				goto __obf_state_414_7;
			IL_007a:
				goto __obf_state_414_14;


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
				int num = 24;
				while (true)
				{
					switch (num)
					{
					case 34:
						((RepeatedField<ZoneArenaBattleInfo>)(battleInfoList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneArenaBattleInfo>)(_repeated_battleInfoList_codec));
						break;
					case 23:
						if (cellBoxTeam_ == null)
						{
							num = 21;
							continue;
						}
						goto IL_012b;
					case 13:
						((RepeatedField<ZoneArenaRandomCellBoxItem>)(randomCellBoxList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneArenaRandomCellBoxItem>)(_repeated_randomCellBoxList_codec));
						break;
					case 8:
						if (num2 != (uint)186)
						{
							goto IL_0429;
						}
						num = 23;
						continue;
					case 4:
						num = ((num2 == (uint)ExprUtility.Add((878968331), (-878968291))) ? 32 : 25);
						continue;
					case 11:
						((ZoneArenaMainInfo)(this)).Status = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 15:
						((ZoneArenaMainInfo)(this)).IsNoReward = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 14:
						((ZoneArenaMainInfo)(this)).TotalCnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						((ZoneArenaMainInfo)(this)).ShopInfo = (ChessCardShopInfo)(new ChessCardShopInfo());
						goto IL_041e;
					case 27:
						if (shopInfo_ == null)
						{
							num = 3;
							continue;
						}
						goto IL_041e;
					case 26:
						num = ((num2 <= (uint)(24)) ? 1 : 29);
						continue;
					case 12:
						((RepeatedField<ZoneArenaIpCharacterInfo>)(characterList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneArenaIpCharacterInfo>)(_repeated_characterList_codec));
						break;
					case 10:
						num = ((num2 != (uint)ExprUtility.Add((1014709461), (-1014709267))) ? 33 : 27);
						continue;
					case 0:
						num = ((num2 == (uint)90) ? 9 : 19);
						continue;
					case 6:
						if (num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341)))
						{
							num = 16;
							continue;
						}
						goto IL_0429;
					case 25:
						if (num2 != (uint)ExprUtility.Xor((2107430259), (2107430211)))
						{
							goto IL_0429;
						}
						num = 14;
						continue;
					case 9:
						((RepeatedField<ZoneArenaIpCharacterInfo>)(randomCharacterList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneArenaIpCharacterInfo>)(_repeated_randomCharacterList_codec));
						break;
					case 28:
						num = ((num2 == (uint)56) ? 15 : 0);
						continue;
					case 22:
						num = ((num2 == (uint)16) ? 30 : 6);
						continue;
					case 19:
						if (num2 != (uint)98)
						{
							goto IL_0429;
						}
						num = 13;
						continue;
					case 20:
						num = ((num2 != (uint)170) ? 8 : 12);
						continue;
					case 24:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 35;
							continue;
						}
						return;
					case 30:
						((ZoneArenaMainInfo)(this)).WinBattleCnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneArenaMainInfo)(this)).ShopInfo));
						break;
					case 5:
						((ZoneArenaMainInfo)(this)).RemainRefreshCnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 16:
						((ZoneArenaMainInfo)(this)).TotalBattleCnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 18:
						num = ((num2 > (uint)186) ? 10 : 20);
						continue;
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 17:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneArenaMainInfo)(this)).CellBoxTeam));
						break;
					case 1:
						num = ((num2 != (uint)8) ? 22 : 11);
						continue;
					default:
						num = ((num2 > (uint)(2107430259 ^ 0x7D9CD543)) ? 31 : 26);
						continue;
					case 21:
						((ZoneArenaMainInfo)(this)).CellBoxTeam = (CellBoxTeamInfo)(new CellBoxTeamInfo());
						goto IL_012b;
					case 32:
						((ZoneArenaMainInfo)(this)).RemainCnt = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 31:
						num = ((num2 <= (uint)98) ? 28 : 18);
						continue;
					case 33:
						if (num2 == (uint)202)
						{
							num = 34;
							continue;
						}
						goto IL_0429;
					case 29:
						{
							num = ((num2 != (uint)32) ? 4 : 5);
							continue;
						}
						IL_0429:
						num = 7;
						continue;
						IL_012b:
						num = 17;
						continue;
						IL_041e:
						num = 2;
						continue;
					}
					break;
				}
			}
		}
	}
}
