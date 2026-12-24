namespace Vcm.Protocol
{
	public sealed class ZoneFightPvePreSettleReq : IMessage<ZoneFightPvePreSettleReq>, IMessage, IEquatable<ZoneFightPvePreSettleReq>, IDeepCloneable<ZoneFightPvePreSettleReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneFightPvePreSettleReq> _parser = new MessageParser<ZoneFightPvePreSettleReq>(() => new ZoneFightPvePreSettleReq());

		private UnknownFieldSet _unknownFields;

		public const int DungeonIdFieldNumber = 1;

		private int dungeonId_;

		public const int DungeonBattleIdFieldNumber = 2;

		private int dungeonBattleId_;

		public const int BattleSettleInfoFieldNumber = 3;

		private BattleSettleInfo battleSettleInfo_;

		public const int FightDetailFieldNumber = 4;

		private FightDetail fightDetail_;

		public const int MatchResultFieldNumber = 5;

		private int matchResult_;

		public const int NightBattleInstanceIdFieldNumber = 21;

		private int nightBattleInstanceId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneFightPvePreSettleReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModulePveReflection.Descriptor)).MessageTypes[ExprUtility.Xor((2145438344), (2145438343))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneFightPvePreSettleReq.Descriptor;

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
		public int DungeonBattleId
		{
			get
			{
				return dungeonBattleId_;
			}
			set
			{
				dungeonBattleId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public BattleSettleInfo BattleSettleInfo
		{
			get
			{
				return battleSettleInfo_;
			}
			set
			{
				battleSettleInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public FightDetail FightDetail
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
		public int MatchResult
		{
			get
			{
				return matchResult_;
			}
			set
			{
				matchResult_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int NightBattleInstanceId
		{
			get
			{
				return nightBattleInstanceId_;
			}
			set
			{
				nightBattleInstanceId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneFightPvePreSettleReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneFightPvePreSettleReq(ZoneFightPvePreSettleReq other)
		{
			int num = 1;
			ZoneFightPvePreSettleReq zoneFightPvePreSettleReq3 = default;
			ZoneFightPvePreSettleReq zoneFightPvePreSettleReq4 = default;
			object obj3 = default;
			ZoneFightPvePreSettleReq zoneFightPvePreSettleReq6 = default;
			ZoneFightPvePreSettleReq zoneFightPvePreSettleReq = default;
			object obj = default;
			while (true)
			{
				ZoneFightPvePreSettleReq zoneFightPvePreSettleReq2;
				object obj2;
				ZoneFightPvePreSettleReq zoneFightPvePreSettleReq5;
				object obj4;
				switch (num)
				{
				case 2:
					zoneFightPvePreSettleReq2 = zoneFightPvePreSettleReq3;
					obj2 = ((BattleSettleInfo)(other.battleSettleInfo_)).Clone();
					goto IL_00bb;
				case 5:
					zoneFightPvePreSettleReq4.battleSettleInfo_ = (BattleSettleInfo)obj3;
					if (other.fightDetail_ == null)
					{
						zoneFightPvePreSettleReq6 = this;
						num = 6;
					}
					else
					{
						zoneFightPvePreSettleReq6 = this;
						num = 4;
					}
					continue;
				case 6:
					zoneFightPvePreSettleReq5 = zoneFightPvePreSettleReq6;
					obj4 = null;
					goto IL_00e2;
				case 4:
					zoneFightPvePreSettleReq5 = zoneFightPvePreSettleReq6;
					obj4 = ((FightDetail)(other.fightDetail_)).Clone();
					goto IL_00e2;
				case 3:
					zoneFightPvePreSettleReq2 = zoneFightPvePreSettleReq3;
					obj2 = null;
					goto IL_00bb;
				case 0:
					{
						zoneFightPvePreSettleReq.fightDetail_ = (FightDetail)obj;
						matchResult_ = other.matchResult_;
						nightBattleInstanceId_ = other.nightBattleInstanceId_;
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00bb:
					obj3 = obj2;
					zoneFightPvePreSettleReq4 = zoneFightPvePreSettleReq2;
					num = 5;
					continue;
					IL_00e2:
					obj = obj4;
					zoneFightPvePreSettleReq = zoneFightPvePreSettleReq5;
					num = 0;
					continue;
				}
				this..ctor();
				dungeonId_ = other.dungeonId_;
				dungeonBattleId_ = other.dungeonBattleId_;
				if (other.battleSettleInfo_ == null)
				{
					zoneFightPvePreSettleReq3 = this;
					num = 3;
				}
				else
				{
					zoneFightPvePreSettleReq3 = this;
					num = 2;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneFightPvePreSettleReq Clone()
		{
			return new ZoneFightPvePreSettleReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneFightPvePreSettleReq)(this)).Equals((ZoneFightPvePreSettleReq)(other as ZoneFightPvePreSettleReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneFightPvePreSettleReq other)
		{
			int num = ((other != null) ? 4 : 3);
			while (true)
			{
				switch (num)
				{
				case 10:
					return (byte)(0) != 0;
				case 4:
					num = ((other != this) ? 15 : 13);
					break;
				case 12:
					num = ((((ZoneFightPvePreSettleReq)(this)).MatchResult != ((ZoneFightPvePreSettleReq)(other)).MatchResult) ? 8 : 11);
					break;
				case 8:
					return (byte)(0) != 0;
				case 13:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 7:
					num = ((!object.Equals(((ZoneFightPvePreSettleReq)(this)).FightDetail, ((ZoneFightPvePreSettleReq)(other)).FightDetail)) ? 14 : 12);
					break;
				case 11:
					num = ((((ZoneFightPvePreSettleReq)(this)).NightBattleInstanceId == ((ZoneFightPvePreSettleReq)(other)).NightBattleInstanceId) ? 2 : 0);
					break;
				case 15:
					num = ((((ZoneFightPvePreSettleReq)(this)).DungeonId != ((ZoneFightPvePreSettleReq)(other)).DungeonId) ? 5 : 6);
					break;
				case 1:
					return (byte)(0) != 0;
				case 9:
					num = (object.Equals(((ZoneFightPvePreSettleReq)(this)).BattleSettleInfo, ((ZoneFightPvePreSettleReq)(other)).BattleSettleInfo) ? 7 : 10);
					break;
				default:
					return (byte)(0) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 14:
					return (byte)(0) != 0;
				case 6:
					num = ((((ZoneFightPvePreSettleReq)(this)).DungeonBattleId == ((ZoneFightPvePreSettleReq)(other)).DungeonBattleId) ? 9 : 1);
					break;
				case 2:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 12;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num2 ^= ((ZoneFightPvePreSettleReq)(this)).BattleSettleInfo.GetHashCode();
					goto IL_01bc;
				case 13:
					num2 ^= ((ZoneFightPvePreSettleReq)(this)).DungeonId.GetHashCode();
					goto IL_016f;
				case 9:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 5:
					num2 = ExprUtility.Xor((num2), (((ZoneFightPvePreSettleReq)(this)).DungeonBattleId.GetHashCode()));
					goto IL_00af;
				case 3:
					num2 ^= ((ZoneFightPvePreSettleReq)(this)).MatchResult.GetHashCode();
					goto IL_01df;
				case 8:
					if (fightDetail_ != null)
					{
						num = 11;
						continue;
					}
					goto IL_011d;
				case 1:
					if (((ZoneFightPvePreSettleReq)(this)).NightBattleInstanceId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0094;
				case 4:
					if (((ZoneFightPvePreSettleReq)(this)).MatchResult != 0)
					{
						num = 3;
						continue;
					}
					goto IL_01df;
				case 0:
					if (((ZoneFightPvePreSettleReq)(this)).DungeonBattleId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00af;
				case 10:
					if (battleSettleInfo_ != null)
					{
						num = 6;
						continue;
					}
					goto IL_01bc;
				case 7:
					num2 ^= ((ZoneFightPvePreSettleReq)(this)).NightBattleInstanceId.GetHashCode();
					goto IL_0094;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneFightPvePreSettleReq)(this)).DungeonId != 0)
					{
						num = 13;
						continue;
					}
					goto IL_016f;
				case 11:
					num2 ^= ((ZoneFightPvePreSettleReq)(this)).FightDetail.GetHashCode();
					goto IL_011d;
				case 2:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_00af:
					num = 10;
					continue;
					IL_01bc:
					num = 8;
					continue;
					IL_016f:
					num = 0;
					continue;
					IL_0094:
					num = 9;
					continue;
					IL_011d:
					num = 4;
					continue;
					IL_01df:
					num = 1;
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
						goto __obf_state_1049_default;
			__obf_state_1049_default:
				if (((ZoneFightPvePreSettleReq)(this)).DungeonId != 0)
				{
					goto __obf_state_1049_8;
				}
				goto IL_023d;
			__obf_state_1049_9:
				if (((ZoneFightPvePreSettleReq)(this)).MatchResult != 0)
				{
					goto __obf_state_1049_13;
				}
				goto IL_0070;
			__obf_state_1049_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneFightPvePreSettleReq)(this)).BattleSettleInfo));
				goto IL_01a2;
			__obf_state_1049_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneFightPvePreSettleReq)(this)).FightDetail));
				goto IL_012a;
			__obf_state_1049_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1049_10:
				if (battleSettleInfo_ != null)
				{
					goto __obf_state_1049_1;
				}
				goto IL_01a2;
			__obf_state_1049_2:
				if (((ZoneFightPvePreSettleReq)(this)).DungeonBattleId != 0)
				{
					goto __obf_state_1049_6;
				}
				goto IL_0080;
			__obf_state_1049_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((1479648651), (-1479648483)))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneFightPvePreSettleReq)(this)).NightBattleInstanceId));
				goto IL_01cd;
			__obf_state_1049_7:
				if (_unknownFields != null)
				{
					goto __obf_state_1049_0;
				}
				return;
			__obf_state_1049_5:
				if (fightDetail_ != null)
				{
					goto __obf_state_1049_11;
				}
				goto IL_012a;
			__obf_state_1049_4:
				if (((ZoneFightPvePreSettleReq)(this)).NightBattleInstanceId != 0)
				{
					goto __obf_state_1049_12;
				}
				goto IL_01cd;
			__obf_state_1049_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneFightPvePreSettleReq)(this)).DungeonBattleId));
				goto IL_0080;
			__obf_state_1049_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneFightPvePreSettleReq)(this)).DungeonId));
				goto IL_023d;
			__obf_state_1049_13:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneFightPvePreSettleReq)(this)).MatchResult));
					goto IL_0070;
				}
			IL_01a2:
				goto __obf_state_1049_5;
			IL_023d:
				goto __obf_state_1049_2;
			IL_01cd:
				goto __obf_state_1049_7;
			IL_0070:
				goto __obf_state_1049_4;
			IL_0080:
				goto __obf_state_1049_10;
			IL_012a:
				goto __obf_state_1049_9;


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
					if (((ZoneFightPvePreSettleReq)(this)).DungeonId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00f9;
				case 13:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneFightPvePreSettleReq)(this)).DungeonBattleId));
					goto IL_010f;
				case 5:
					if (_unknownFields != null)
					{
						num = 11;
						continue;
					}
					break;
				case 9:
					if (((ZoneFightPvePreSettleReq)(this)).NightBattleInstanceId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_01c8;
				case 7:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((ZoneFightPvePreSettleReq)(this)).NightBattleInstanceId));
					goto IL_01c8;
				case 8:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneFightPvePreSettleReq)(this)).FightDetail))));
					goto IL_0104;
				case 1:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneFightPvePreSettleReq)(this)).MatchResult))));
					goto IL_01e3;
				case 12:
					if (((ZoneFightPvePreSettleReq)(this)).MatchResult != 0)
					{
						num = 1;
						continue;
					}
					goto IL_01e3;
				case 11:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 6:
					if (((ZoneFightPvePreSettleReq)(this)).DungeonBattleId != 0)
					{
						num = 13;
						continue;
					}
					goto IL_010f;
				case 10:
					if (battleSettleInfo_ != null)
					{
						num = 4;
						continue;
					}
					goto IL_027d;
				case 4:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneFightPvePreSettleReq)(this)).BattleSettleInfo))));
					goto IL_027d;
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneFightPvePreSettleReq)(this)).DungeonId));
					goto IL_00f9;
				case 0:
					{
						if (fightDetail_ != null)
						{
							num = 8;
							continue;
						}
						goto IL_0104;
					}
					IL_00f9:
					num = 6;
					continue;
					IL_027d:
					num = 0;
					continue;
					IL_010f:
					num = 10;
					continue;
					IL_01e3:
					num = 9;
					continue;
					IL_0104:
					num = 12;
					continue;
					IL_01c8:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneFightPvePreSettleReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1050_default;
			__obf_state_1050_10:
				((ZoneFightPvePreSettleReq)(this)).DungeonBattleId = (((ZoneFightPvePreSettleReq)(other)).DungeonBattleId);
				goto IL_00fd;
			__obf_state_1050_16:
				if (fightDetail_ == null)
				{
					goto __obf_state_1050_8;
				}
				goto IL_0170;
			__obf_state_1050_8:
				((ZoneFightPvePreSettleReq)(this)).FightDetail = (FightDetail)(new FightDetail());
				goto IL_0170;
			__obf_state_1050_12:
				((FightDetail)(((ZoneFightPvePreSettleReq)(this)).FightDetail)).MergeFrom((FightDetail)(((ZoneFightPvePreSettleReq)(other)).FightDetail));
				goto IL_019c;
			__obf_state_1050_5:
				((ZoneFightPvePreSettleReq)(this)).MatchResult = (((ZoneFightPvePreSettleReq)(other)).MatchResult);
				goto IL_00f2;
			__obf_state_1050_9:
				if (battleSettleInfo_ == null)
				{
					goto __obf_state_1050_0;
				}
				goto IL_0075;
			__obf_state_1050_14:
				if (other.battleSettleInfo_ != null)
				{
					goto __obf_state_1050_9;
				}
				goto IL_0085;
			__obf_state_1050_15:
				((BattleSettleInfo)(((ZoneFightPvePreSettleReq)(this)).BattleSettleInfo)).MergeFrom((BattleSettleInfo)(((ZoneFightPvePreSettleReq)(other)).BattleSettleInfo));
				goto IL_0085;
			__obf_state_1050_1:
				if (((ZoneFightPvePreSettleReq)(other)).MatchResult != 0)
				{
					goto __obf_state_1050_5;
				}
				goto IL_00f2;
			__obf_state_1050_3:
				((ZoneFightPvePreSettleReq)(this)).NightBattleInstanceId = (((ZoneFightPvePreSettleReq)(other)).NightBattleInstanceId);
				goto IL_01f2;
			__obf_state_1050_2:
				if (((ZoneFightPvePreSettleReq)(other)).NightBattleInstanceId != 0)
				{
					goto __obf_state_1050_3;
				}
				goto IL_01f2;
			__obf_state_1050_default:
				if (((ZoneFightPvePreSettleReq)(other)).DungeonId != 0)
				{
					goto __obf_state_1050_7;
				}
				goto IL_024e;
			__obf_state_1050_6:
				if (other.fightDetail_ != null)
				{
					goto __obf_state_1050_16;
				}
				goto IL_019c;
			__obf_state_1050_7:
				((ZoneFightPvePreSettleReq)(this)).DungeonId = (((ZoneFightPvePreSettleReq)(other)).DungeonId);
				goto IL_024e;
			__obf_state_1050_0:
				((ZoneFightPvePreSettleReq)(this)).BattleSettleInfo = (BattleSettleInfo)(new BattleSettleInfo());
				goto IL_0075;
			__obf_state_1050_11:
				if (((ZoneFightPvePreSettleReq)(other)).DungeonBattleId != 0)
				{
					goto __obf_state_1050_10;
				}
				goto IL_00fd;
			__obf_state_1050_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_019c:
				goto __obf_state_1050_1;
			IL_024e:
				goto __obf_state_1050_11;
			IL_01f2:
				goto __obf_state_1050_4;
			IL_00fd:
				goto __obf_state_1050_14;
			IL_0170:
				goto __obf_state_1050_12;
			IL_0085:
				goto __obf_state_1050_6;
			IL_0075:
				goto __obf_state_1050_15;
			IL_00f2:
				goto __obf_state_1050_2;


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
					case 8:
						num = ((num2 != (uint)8) ? 9 : 7);
						continue;
					case 10:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneFightPvePreSettleReq)(this)).BattleSettleInfo));
						break;
					case 18:
						if (num2 != (uint)(168))
						{
							goto IL_017c;
						}
						num = 3;
						continue;
					case 3:
						((ZoneFightPvePreSettleReq)(this)).NightBattleInstanceId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						((ZoneFightPvePreSettleReq)(this)).FightDetail = (FightDetail)(new FightDetail());
						goto IL_015b;
					case 6:
						((ZoneFightPvePreSettleReq)(this)).DungeonBattleId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						num = ((num2 != (uint)16) ? 11 : 6);
						continue;
					case 11:
						if (num2 != (uint)(26))
						{
							goto IL_017c;
						}
						num = 0;
						continue;
					case 0:
						if (battleSettleInfo_ == null)
						{
							num = 14;
							continue;
						}
						goto IL_0062;
					case 17:
						num = ((num2 == (uint)(40)) ? 12 : 18);
						continue;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 13;
							continue;
						}
						return;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						num = ((num2 != (uint)34) ? 17 : 15);
						continue;
					case 16:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneFightPvePreSettleReq)(this)).FightDetail));
						break;
					default:
						num = ((num2 > (uint)(26)) ? 1 : 8);
						continue;
					case 12:
						((ZoneFightPvePreSettleReq)(this)).MatchResult = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						((ZoneFightPvePreSettleReq)(this)).DungeonId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 14:
						((ZoneFightPvePreSettleReq)(this)).BattleSettleInfo = (BattleSettleInfo)(new BattleSettleInfo());
						goto IL_0062;
					case 15:
						{
							if (fightDetail_ == null)
							{
								num = 5;
								continue;
							}
							goto IL_015b;
						}
						IL_017c:
						num = 2;
						continue;
						IL_015b:
						num = 16;
						continue;
						IL_0062:
						num = 10;
						continue;
					}
					break;
				}
			}
		}
	}
}
