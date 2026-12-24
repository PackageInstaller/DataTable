namespace Vcm.Protocol
{
	public sealed class ZoneFightPvpGameEndReq : IMessage<ZoneFightPvpGameEndReq>, IMessage, IEquatable<ZoneFightPvpGameEndReq>, IDeepCloneable<ZoneFightPvpGameEndReq>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneFightPvpGameEndReq> _parser = new MessageParser<ZoneFightPvpGameEndReq>(() => new ZoneFightPvpGameEndReq());

		private UnknownFieldSet _unknownFields;

		public const int DungeonIdFieldNumber = 1;

		private int dungeonId_;

		public const int RandomSeedFieldNumber = 2;

		private int randomSeed_;

		public const int GameIdFieldNumber = 3;

		private int gameId_;

		public const int BattleTimeMsFieldNumber = 4;

		private int battleTimeMs_;

		public const int MvpScoreFieldNumber = 5;

		private int mvpScore_;

		public const int ResultListFieldNumber = 11;

		private static readonly FieldCodec<PvpGameResult> _repeated_resultList_codec = FieldCodec.ForMessage(((uint)90), (MessageParser<PvpGameResult>)(PvpGameResult.Parser));

		private readonly RepeatedField<PvpGameResult> resultList_ = new RepeatedField<PvpGameResult>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneFightPvpGameEndReq> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModulePvpReflection.Descriptor)).MessageTypes[11];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneFightPvpGameEndReq.Descriptor;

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
		public int RandomSeed
		{
			get
			{
				return randomSeed_;
			}
			set
			{
				randomSeed_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int GameId
		{
			get
			{
				return gameId_;
			}
			set
			{
				gameId_ = value;
			}
		}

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
		public int MvpScore
		{
			get
			{
				return mvpScore_;
			}
			set
			{
				mvpScore_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<PvpGameResult> ResultList => resultList_;

		[DebuggerNonUserCode]
		public ZoneFightPvpGameEndReq()
		{
		}

		[DebuggerNonUserCode]
		public ZoneFightPvpGameEndReq(ZoneFightPvpGameEndReq other)
			: this()
		{
			dungeonId_ = other.dungeonId_;
			randomSeed_ = other.randomSeed_;
			gameId_ = other.gameId_;
			battleTimeMs_ = other.battleTimeMs_;
			mvpScore_ = other.mvpScore_;
			resultList_ = ((RepeatedField<PvpGameResult>)(other.resultList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneFightPvpGameEndReq Clone()
		{
			return new ZoneFightPvpGameEndReq(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneFightPvpGameEndReq)(this)).Equals((ZoneFightPvpGameEndReq)(other as ZoneFightPvpGameEndReq));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneFightPvpGameEndReq other)
		{
			int num = ((other == null) ? 3 : 1);
			while (true)
			{
				switch (num)
				{
				case 9:
					num = ((((ZoneFightPvpGameEndReq)(this)).RandomSeed != ((ZoneFightPvpGameEndReq)(other)).RandomSeed) ? 13 : 10);
					break;
				case 12:
					return (byte)(0) != 0;
				case 14:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)(0) != 0;
				case 13:
					return (byte)(0) != 0;
				case 15:
					num = ((((ZoneFightPvpGameEndReq)(this)).MvpScore != ((ZoneFightPvpGameEndReq)(other)).MvpScore) ? 8 : 6);
					break;
				default:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 0:
					num = ((((ZoneFightPvpGameEndReq)(this)).DungeonId == ((ZoneFightPvpGameEndReq)(other)).DungeonId) ? 9 : 14);
					break;
				case 11:
					return (byte)(1) != 0;
				case 1:
					num = ((other != this) ? 0 : 11);
					break;
				case 2:
					num = ((((ZoneFightPvpGameEndReq)(this)).BattleTimeMs == ((ZoneFightPvpGameEndReq)(other)).BattleTimeMs) ? 15 : 7);
					break;
				case 6:
					num = ((!((RepeatedField<PvpGameResult>)(resultList_)).Equals((RepeatedField<PvpGameResult>)(other.resultList_))) ? 5 : 4);
					break;
				case 10:
					num = ((((ZoneFightPvpGameEndReq)(this)).GameId != ((ZoneFightPvpGameEndReq)(other)).GameId) ? 12 : 2);
					break;
				case 4:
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
				case 4:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 8:
					if (((ZoneFightPvpGameEndReq)(this)).GameId != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0049;
				case 5:
					num2 ^= resultList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 6:
					num2 = ExprUtility.Xor((num2), (((ZoneFightPvpGameEndReq)(this)).MvpScore.GetHashCode()));
					goto IL_019a;
				default:
					num2 = 1;
					if (((ZoneFightPvpGameEndReq)(this)).DungeonId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_01cb;
				case 0:
					if (((ZoneFightPvpGameEndReq)(this)).BattleTimeMs != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0139;
				case 3:
					if (((ZoneFightPvpGameEndReq)(this)).RandomSeed != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0041;
				case 2:
					num2 ^= ((ZoneFightPvpGameEndReq)(this)).BattleTimeMs.GetHashCode();
					goto IL_0139;
				case 7:
					num2 = ExprUtility.Xor((num2), (((ZoneFightPvpGameEndReq)(this)).DungeonId.GetHashCode()));
					goto IL_01cb;
				case 9:
					if (((ZoneFightPvpGameEndReq)(this)).MvpScore != 0)
					{
						num = 6;
						continue;
					}
					goto IL_019a;
				case 10:
					num2 ^= ((ZoneFightPvpGameEndReq)(this)).GameId.GetHashCode();
					goto IL_0049;
				case 1:
					{
						num2 ^= ((ZoneFightPvpGameEndReq)(this)).RandomSeed.GetHashCode();
						goto IL_0041;
					}
					IL_0049:
					num = 0;
					continue;
					IL_0041:
					num = 8;
					continue;
					IL_0139:
					num = 9;
					continue;
					IL_01cb:
					num = 3;
					continue;
					IL_019a:
					num = 5;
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
						goto __obf_state_1076_default;
			__obf_state_1076_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneFightPvpGameEndReq)(this)).RandomSeed));
				goto IL_00b6;
			__obf_state_1076_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((878968331), (-878968291)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneFightPvpGameEndReq)(this)).MvpScore));
				goto IL_0217;
			__obf_state_1076_8:
				((RepeatedField<PvpGameResult>)(resultList_)).WriteTo(ref output, (FieldCodec<PvpGameResult>)(_repeated_resultList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_1076_6;
				}
				return;
			__obf_state_1076_4:
				if (((ZoneFightPvpGameEndReq)(this)).RandomSeed != 0)
				{
					goto __obf_state_1076_0;
				}
				goto IL_00b6;
			__obf_state_1076_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneFightPvpGameEndReq)(this)).DungeonId));
				goto IL_0069;
			__obf_state_1076_11:
				if (((ZoneFightPvpGameEndReq)(this)).MvpScore != 0)
				{
					goto __obf_state_1076_10;
				}
				goto IL_0217;
			__obf_state_1076_2:
				if (((ZoneFightPvpGameEndReq)(this)).BattleTimeMs != 0)
				{
					goto __obf_state_1076_1;
				}
				goto IL_00ab;
			__obf_state_1076_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneFightPvpGameEndReq)(this)).BattleTimeMs));
				goto IL_00ab;
			__obf_state_1076_3:
				if (((ZoneFightPvpGameEndReq)(this)).GameId != 0)
				{
					goto __obf_state_1076_5;
				}
				goto IL_015a;
			__obf_state_1076_6:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1076_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneFightPvpGameEndReq)(this)).GameId));
				goto IL_015a;
			__obf_state_1076_default:
				{
					if (((ZoneFightPvpGameEndReq)(this)).DungeonId != 0)
					{
						goto __obf_state_1076_7;
					}
					goto IL_0069;
				}
			IL_00b6:
				goto __obf_state_1076_3;
			IL_015a:
				goto __obf_state_1076_2;
			IL_00ab:
				goto __obf_state_1076_11;
			IL_0217:
				goto __obf_state_1076_8;
			IL_0069:
				goto __obf_state_1076_4;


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
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneFightPvpGameEndReq)(this)).RandomSeed));
					goto IL_0208;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneFightPvpGameEndReq)(this)).DungeonId));
					goto IL_018b;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ZoneFightPvpGameEndReq)(this)).DungeonId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_018b;
				case 7:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneFightPvpGameEndReq)(this)).GameId))));
					goto IL_0257;
				case 3:
					if (((ZoneFightPvpGameEndReq)(this)).RandomSeed != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0208;
				case 10:
					if (((ZoneFightPvpGameEndReq)(this)).BattleTimeMs != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00fe;
				case 11:
					if (((ZoneFightPvpGameEndReq)(this)).MvpScore != 0)
					{
						num = 8;
						continue;
					}
					goto IL_026d;
				case 9:
					num2 += ((RepeatedField<PvpGameResult>)(resultList_)).CalculateSize((FieldCodec<PvpGameResult>)(_repeated_resultList_codec));
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 8:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneFightPvpGameEndReq)(this)).MvpScore))));
					goto IL_026d;
				case 1:
					if (((ZoneFightPvpGameEndReq)(this)).GameId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0257;
				case 5:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneFightPvpGameEndReq)(this)).BattleTimeMs))))));
						goto IL_00fe;
					}
					IL_018b:
					num = 3;
					continue;
					IL_026d:
					num = 9;
					continue;
					IL_00fe:
					num = 11;
					continue;
					IL_0208:
					num = 1;
					continue;
					IL_0257:
					num = 10;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneFightPvpGameEndReq other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1077_default;
			__obf_state_1077_1:
				((ZoneFightPvpGameEndReq)(this)).MvpScore = (((ZoneFightPvpGameEndReq)(other)).MvpScore);
				goto IL_0071;
			__obf_state_1077_4:
				if (((ZoneFightPvpGameEndReq)(other)).GameId != 0)
				{
					goto __obf_state_1077_5;
				}
				goto IL_0185;
			__obf_state_1077_8:
				((ZoneFightPvpGameEndReq)(this)).RandomSeed = (((ZoneFightPvpGameEndReq)(other)).RandomSeed);
				goto IL_0105;
			__obf_state_1077_default:
				if (((ZoneFightPvpGameEndReq)(other)).DungeonId != 0)
				{
					goto __obf_state_1077_0;
				}
				goto IL_00ee;
			__obf_state_1077_10:
				((ZoneFightPvpGameEndReq)(this)).BattleTimeMs = (((ZoneFightPvpGameEndReq)(other)).BattleTimeMs);
				goto IL_017a;
			__obf_state_1077_3:
				if (((ZoneFightPvpGameEndReq)(other)).BattleTimeMs != 0)
				{
					goto __obf_state_1077_10;
				}
				goto IL_017a;
			__obf_state_1077_7:
				if (((ZoneFightPvpGameEndReq)(other)).RandomSeed != 0)
				{
					goto __obf_state_1077_8;
				}
				goto IL_0105;
			__obf_state_1077_6:
				if (((ZoneFightPvpGameEndReq)(other)).MvpScore != 0)
				{
					goto __obf_state_1077_1;
				}
				goto IL_0071;
			__obf_state_1077_5:
				((ZoneFightPvpGameEndReq)(this)).GameId = (((ZoneFightPvpGameEndReq)(other)).GameId);
				goto IL_0185;
			__obf_state_1077_0:
				((ZoneFightPvpGameEndReq)(this)).DungeonId = (((ZoneFightPvpGameEndReq)(other)).DungeonId);
				goto IL_00ee;
			__obf_state_1077_2:
				{
					((RepeatedField<PvpGameResult>)(resultList_)).Add((IEnumerable<PvpGameResult>)(other.resultList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0071:
				goto __obf_state_1077_2;
			IL_0185:
				goto __obf_state_1077_3;
			IL_017a:
				goto __obf_state_1077_6;
			IL_00ee:
				goto __obf_state_1077_7;
			IL_0105:
				goto __obf_state_1077_4;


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
				int num = 12;
				while (true)
				{
					switch (num)
					{
					case 10:
						((ZoneFightPvpGameEndReq)(this)).RandomSeed = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 12:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 7;
							continue;
						}
						return;
					default:
						num = ((num2 <= (uint)(24)) ? 3 : 2);
						continue;
					case 8:
						((ZoneFightPvpGameEndReq)(this)).DungeonId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						num = ((num2 != (uint)8) ? 0 : 8);
						continue;
					case 6:
						if (num2 != (uint)(24))
						{
							goto IL_0229;
						}
						num = 5;
						continue;
					case 2:
						num = ((num2 != (uint)32) ? 14 : 9);
						continue;
					case 11:
						if (num2 == (uint)90)
						{
							num = 4;
							continue;
						}
						goto IL_0229;
					case 4:
						((RepeatedField<PvpGameResult>)(resultList_)).AddEntriesFrom(ref input, (FieldCodec<PvpGameResult>)(_repeated_resultList_codec));
						break;
					case 14:
						num = ((num2 == (uint)ExprUtility.Add((878968331), (-878968291))) ? 13 : 11);
						continue;
					case 13:
						((ZoneFightPvpGameEndReq)(this)).MvpScore = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						((ZoneFightPvpGameEndReq)(this)).BattleTimeMs = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						num = ((num2 != (uint)16) ? 6 : 10);
						continue;
					case 5:
						{
							((ZoneFightPvpGameEndReq)(this)).GameId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_0229:
						num = 1;
						continue;
					}
					break;
				}
			}
		}
	}
}
