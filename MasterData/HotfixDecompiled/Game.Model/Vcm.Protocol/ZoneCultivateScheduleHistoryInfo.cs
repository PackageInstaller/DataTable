namespace Vcm.Protocol
{
	public sealed class ZoneCultivateScheduleHistoryInfo : IMessage<ZoneCultivateScheduleHistoryInfo>, IMessage, IEquatable<ZoneCultivateScheduleHistoryInfo>, IDeepCloneable<ZoneCultivateScheduleHistoryInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateScheduleHistoryInfo> _parser = new MessageParser<ZoneCultivateScheduleHistoryInfo>(() => new ZoneCultivateScheduleHistoryInfo());

		private UnknownFieldSet _unknownFields;

		public const int ScheduleIdFieldNumber = 1;

		private int scheduleId_;

		public const int ScheduleTypeFieldNumber = 2;

		private int scheduleType_;

		public const int CurrentScheduleOrderFieldNumber = 3;

		private int currentScheduleOrder_;

		public const int WatchingIpidFieldNumber = 6;

		private int watchingIpid_;

		public const int NightHealthIpidFieldNumber = 7;

		private int nightHealthIpid_;

		public const int DungeonIdFieldNumber = 8;

		private int dungeonId_;

		public const int ScheduleCharacterHistoryListFieldNumber = 9;

		private static readonly FieldCodec<ZoneCultivateCharacterScheduleHistoryInfo> _repeated_scheduleCharacterHistoryList_codec = FieldCodec.ForMessage(((uint)(0x21E7AF9D ^ 568831959)), (MessageParser<ZoneCultivateCharacterScheduleHistoryInfo>)(ZoneCultivateCharacterScheduleHistoryInfo.Parser));

		private readonly RepeatedField<ZoneCultivateCharacterScheduleHistoryInfo> scheduleCharacterHistoryList_ = new RepeatedField<ZoneCultivateCharacterScheduleHistoryInfo>();

		public const int MatchCharacterHistoryListFieldNumber = 10;

		private static readonly FieldCodec<ZoneCultivateCharacterMatchHistoryInfo> _repeated_matchCharacterHistoryList_codec = FieldCodec.ForMessage(((uint)82), (MessageParser<ZoneCultivateCharacterMatchHistoryInfo>)(ZoneCultivateCharacterMatchHistoryInfo.Parser));

		private readonly RepeatedField<ZoneCultivateCharacterMatchHistoryInfo> matchCharacterHistoryList_ = new RepeatedField<ZoneCultivateCharacterMatchHistoryInfo>();

		public const int MatchResultFieldNumber = 11;

		private int matchResult_;

		public const int ScoreDeltaFieldNumber = 12;

		private int scoreDelta_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateScheduleHistoryInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[24];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateScheduleHistoryInfo.Descriptor;

		[DebuggerNonUserCode]
		public int ScheduleId
		{
			get
			{
				return scheduleId_;
			}
			set
			{
				scheduleId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScheduleType
		{
			get
			{
				return scheduleType_;
			}
			set
			{
				scheduleType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CurrentScheduleOrder
		{
			get
			{
				return currentScheduleOrder_;
			}
			set
			{
				currentScheduleOrder_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int WatchingIpid
		{
			get
			{
				return watchingIpid_;
			}
			set
			{
				watchingIpid_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int NightHealthIpid
		{
			get
			{
				return nightHealthIpid_;
			}
			set
			{
				nightHealthIpid_ = value;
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
		public RepeatedField<ZoneCultivateCharacterScheduleHistoryInfo> ScheduleCharacterHistoryList => scheduleCharacterHistoryList_;

		[DebuggerNonUserCode]
		public RepeatedField<ZoneCultivateCharacterMatchHistoryInfo> MatchCharacterHistoryList => matchCharacterHistoryList_;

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
		public int ScoreDelta
		{
			get
			{
				return scoreDelta_;
			}
			set
			{
				scoreDelta_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateScheduleHistoryInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateScheduleHistoryInfo(ZoneCultivateScheduleHistoryInfo other)
			: this()
		{
			scheduleId_ = other.scheduleId_;
			scheduleType_ = other.scheduleType_;
			currentScheduleOrder_ = other.currentScheduleOrder_;
			watchingIpid_ = other.watchingIpid_;
			nightHealthIpid_ = other.nightHealthIpid_;
			dungeonId_ = other.dungeonId_;
			scheduleCharacterHistoryList_ = ((RepeatedField<ZoneCultivateCharacterScheduleHistoryInfo>)(other.scheduleCharacterHistoryList_)).Clone();
			matchCharacterHistoryList_ = ((RepeatedField<ZoneCultivateCharacterMatchHistoryInfo>)(other.matchCharacterHistoryList_)).Clone();
			matchResult_ = other.matchResult_;
			scoreDelta_ = other.scoreDelta_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateScheduleHistoryInfo Clone()
		{
			return new ZoneCultivateScheduleHistoryInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateScheduleHistoryInfo)(this)).Equals((ZoneCultivateScheduleHistoryInfo)(other as ZoneCultivateScheduleHistoryInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateScheduleHistoryInfo other)
		{
			int num = ((other == null) ? 19 : 17);
			while (true)
			{
				switch (num)
				{
				case 22:
					num = ((((ZoneCultivateScheduleHistoryInfo)(this)).WatchingIpid == ((ZoneCultivateScheduleHistoryInfo)(other)).WatchingIpid) ? 14 : 13);
					break;
				case 0:
					num = ((((ZoneCultivateScheduleHistoryInfo)(this)).ScheduleId != ((ZoneCultivateScheduleHistoryInfo)(other)).ScheduleId) ? 20 : 18);
					break;
				case 11:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)(1) != 0;
				case 12:
					num = ((((ZoneCultivateScheduleHistoryInfo)(this)).ScoreDelta == ((ZoneCultivateScheduleHistoryInfo)(other)).ScoreDelta) ? 1 : 21);
					break;
				case 18:
					num = ((((ZoneCultivateScheduleHistoryInfo)(this)).ScheduleType == ((ZoneCultivateScheduleHistoryInfo)(other)).ScheduleType) ? 16 : 11);
					break;
				case 3:
					num = ((((ZoneCultivateScheduleHistoryInfo)(this)).MatchResult == ((ZoneCultivateScheduleHistoryInfo)(other)).MatchResult) ? 12 : 8);
					break;
				case 6:
					return (byte)(0) != 0;
				case 4:
					num = ((((ZoneCultivateScheduleHistoryInfo)(this)).DungeonId == ((ZoneCultivateScheduleHistoryInfo)(other)).DungeonId) ? 2 : 23);
					break;
				case 5:
					num = (((RepeatedField<ZoneCultivateCharacterMatchHistoryInfo>)(matchCharacterHistoryList_)).Equals((RepeatedField<ZoneCultivateCharacterMatchHistoryInfo>)(other.matchCharacterHistoryList_)) ? 3 : 6);
					break;
				case 16:
					num = ((((ZoneCultivateScheduleHistoryInfo)(this)).CurrentScheduleOrder != ((ZoneCultivateScheduleHistoryInfo)(other)).CurrentScheduleOrder) ? 10 : 22);
					break;
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 23:
					return (byte)(0) != 0;
				case 20:
					return (byte)(0) != 0;
				case 10:
					return (byte)(0) != 0;
				case 21:
					return (byte)(0) != 0;
				case 17:
					num = ((other == this) ? 7 : 0);
					break;
				case 14:
					num = ((((ZoneCultivateScheduleHistoryInfo)(this)).NightHealthIpid != ((ZoneCultivateScheduleHistoryInfo)(other)).NightHealthIpid) ? 15 : 4);
					break;
				case 2:
					num = (((RepeatedField<ZoneCultivateCharacterScheduleHistoryInfo>)(scheduleCharacterHistoryList_)).Equals((RepeatedField<ZoneCultivateCharacterScheduleHistoryInfo>)(other.scheduleCharacterHistoryList_)) ? 5 : 9);
					break;
				case 15:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					return (byte)(0) != 0;
				case 1:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 10;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 16:
					num2 ^= ((ZoneCultivateScheduleHistoryInfo)(this)).ScheduleId.GetHashCode();
					goto IL_015a;
				case 13:
					num2 ^= ((ZoneCultivateScheduleHistoryInfo)(this)).ScoreDelta.GetHashCode();
					goto IL_010e;
				case 0:
					if (((ZoneCultivateScheduleHistoryInfo)(this)).WatchingIpid != 0)
					{
						num = 6;
						continue;
					}
					goto IL_01b9;
				case 4:
					if (((ZoneCultivateScheduleHistoryInfo)(this)).ScoreDelta != 0)
					{
						num = 13;
						continue;
					}
					goto IL_010e;
				case 12:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 7:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateScheduleHistoryInfo)(this)).NightHealthIpid.GetHashCode()));
					goto IL_01ae;
				case 17:
					if (_unknownFields != null)
					{
						num = 12;
						continue;
					}
					break;
				case 3:
					num2 ^= ((ZoneCultivateScheduleHistoryInfo)(this)).ScheduleType.GetHashCode();
					goto IL_0059;
				case 9:
					num2 ^= ((ZoneCultivateScheduleHistoryInfo)(this)).MatchResult.GetHashCode();
					goto IL_01ec;
				case 15:
					num2 ^= ((ZoneCultivateScheduleHistoryInfo)(this)).DungeonId.GetHashCode();
					goto IL_02dc;
				case 11:
					if (((ZoneCultivateScheduleHistoryInfo)(this)).NightHealthIpid != 0)
					{
						num = 7;
						continue;
					}
					goto IL_01ae;
				case 2:
					if (((ZoneCultivateScheduleHistoryInfo)(this)).DungeonId != 0)
					{
						num = 15;
						continue;
					}
					goto IL_02dc;
				default:
					num2 = 1;
					if (((ZoneCultivateScheduleHistoryInfo)(this)).ScheduleId != 0)
					{
						num = 16;
						continue;
					}
					goto IL_015a;
				case 14:
					num2 = ExprUtility.Xor((num2), (scheduleCharacterHistoryList_.GetHashCode()));
					num2 = ExprUtility.Xor((num2), (matchCharacterHistoryList_.GetHashCode()));
					if (((ZoneCultivateScheduleHistoryInfo)(this)).MatchResult != 0)
					{
						num = 9;
						continue;
					}
					goto IL_01ec;
				case 5:
					if (((ZoneCultivateScheduleHistoryInfo)(this)).CurrentScheduleOrder != 0)
					{
						num = 8;
						continue;
					}
					goto IL_01e1;
				case 8:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateScheduleHistoryInfo)(this)).CurrentScheduleOrder.GetHashCode()));
					goto IL_01e1;
				case 1:
					if (((ZoneCultivateScheduleHistoryInfo)(this)).ScheduleType != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0059;
				case 6:
					{
						num2 ^= ((ZoneCultivateScheduleHistoryInfo)(this)).WatchingIpid.GetHashCode();
						goto IL_01b9;
					}
					IL_01e1:
					num = 0;
					continue;
					IL_015a:
					num = 1;
					continue;
					IL_01b9:
					num = 11;
					continue;
					IL_02dc:
					num = 14;
					continue;
					IL_01ec:
					num = 4;
					continue;
					IL_0059:
					num = 5;
					continue;
					IL_010e:
					num = 17;
					continue;
					IL_01ae:
					num = 2;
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
						goto __obf_state_649_default;
			__obf_state_649_11:
				if (((ZoneCultivateScheduleHistoryInfo)(this)).CurrentScheduleOrder != 0)
				{
					goto __obf_state_649_8;
				}
				goto IL_0204;
			__obf_state_649_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateScheduleHistoryInfo)(this)).CurrentScheduleOrder));
				goto IL_0204;
			__obf_state_649_14:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_649_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateScheduleHistoryInfo)(this)).NightHealthIpid));
				goto IL_021a;
			__obf_state_649_17:
				if (((ZoneCultivateScheduleHistoryInfo)(this)).DungeonId != 0)
				{
					goto __obf_state_649_15;
				}
				goto IL_0059;
			__obf_state_649_5:
				if (((ZoneCultivateScheduleHistoryInfo)(this)).WatchingIpid != 0)
				{
					goto __obf_state_649_13;
				}
				goto IL_0194;
			__obf_state_649_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateScheduleHistoryInfo)(this)).WatchingIpid));
				goto IL_0194;
			__obf_state_649_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(88))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateScheduleHistoryInfo)(this)).MatchResult));
				goto IL_0189;
			__obf_state_649_1:
				if (((ZoneCultivateScheduleHistoryInfo)(this)).ScoreDelta != 0)
				{
					goto __obf_state_649_16;
				}
				goto IL_0105;
			__obf_state_649_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateScheduleHistoryInfo)(this)).ScheduleType));
				goto IL_02f8;
			__obf_state_649_default:
				if (((ZoneCultivateScheduleHistoryInfo)(this)).ScheduleId != 0)
				{
					goto __obf_state_649_0;
				}
				goto IL_0256;
			__obf_state_649_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(537900291 ^ 0x200FB563))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateScheduleHistoryInfo)(this)).ScoreDelta));
				goto IL_0105;
			__obf_state_649_9:
				((RepeatedField<ZoneCultivateCharacterScheduleHistoryInfo>)(scheduleCharacterHistoryList_)).WriteTo(ref output, (FieldCodec<ZoneCultivateCharacterScheduleHistoryInfo>)(_repeated_scheduleCharacterHistoryList_codec));
				((RepeatedField<ZoneCultivateCharacterMatchHistoryInfo>)(matchCharacterHistoryList_)).WriteTo(ref output, (FieldCodec<ZoneCultivateCharacterMatchHistoryInfo>)(_repeated_matchCharacterHistoryList_codec));
				if (((ZoneCultivateScheduleHistoryInfo)(this)).MatchResult != 0)
				{
					goto __obf_state_649_4;
				}
				goto IL_0189;
			__obf_state_649_7:
				if (((ZoneCultivateScheduleHistoryInfo)(this)).NightHealthIpid != 0)
				{
					goto __obf_state_649_2;
				}
				goto IL_021a;
			__obf_state_649_6:
				if (_unknownFields != null)
				{
					goto __obf_state_649_14;
				}
				return;
			__obf_state_649_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateScheduleHistoryInfo)(this)).DungeonId));
				goto IL_0059;
			__obf_state_649_12:
				if (((ZoneCultivateScheduleHistoryInfo)(this)).ScheduleType != 0)
				{
					goto __obf_state_649_3;
				}
				goto IL_02f8;
			__obf_state_649_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateScheduleHistoryInfo)(this)).ScheduleId));
					goto IL_0256;
				}
			IL_0204:
				goto __obf_state_649_5;
			IL_0059:
				goto __obf_state_649_9;
			IL_021a:
				goto __obf_state_649_17;
			IL_0256:
				goto __obf_state_649_12;
			IL_02f8:
				goto __obf_state_649_11;
			IL_0105:
				goto __obf_state_649_6;
			IL_0189:
				goto __obf_state_649_1;
			IL_0194:
				goto __obf_state_649_7;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 11;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					if (((ZoneCultivateScheduleHistoryInfo)(this)).DungeonId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0285;
				case 7:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateScheduleHistoryInfo)(this)).ScheduleId))));
					goto IL_02a6;
				case 17:
					if (_unknownFields != null)
					{
						num = 16;
						continue;
					}
					break;
				case 10:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateScheduleHistoryInfo)(this)).ScheduleType));
					goto IL_027a;
				case 5:
					num2 += ((RepeatedField<ZoneCultivateCharacterScheduleHistoryInfo>)(scheduleCharacterHistoryList_)).CalculateSize((FieldCodec<ZoneCultivateCharacterScheduleHistoryInfo>)(_repeated_scheduleCharacterHistoryList_codec));
					num2 += ((RepeatedField<ZoneCultivateCharacterMatchHistoryInfo>)(matchCharacterHistoryList_)).CalculateSize((FieldCodec<ZoneCultivateCharacterMatchHistoryInfo>)(_repeated_matchCharacterHistoryList_codec));
					if (((ZoneCultivateScheduleHistoryInfo)(this)).MatchResult != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0069;
				case 14:
					if (((ZoneCultivateScheduleHistoryInfo)(this)).ScheduleType != 0)
					{
						num = 10;
						continue;
					}
					goto IL_027a;
				case 12:
					if (((ZoneCultivateScheduleHistoryInfo)(this)).CurrentScheduleOrder != 0)
					{
						num = 13;
						continue;
					}
					goto IL_0086;
				case 2:
					if (((ZoneCultivateScheduleHistoryInfo)(this)).WatchingIpid != 0)
					{
						num = 15;
						continue;
					}
					goto IL_0290;
				case 13:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateScheduleHistoryInfo)(this)).CurrentScheduleOrder));
					goto IL_0086;
				case 16:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateScheduleHistoryInfo)(this)).DungeonId));
					goto IL_0285;
				case 15:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateScheduleHistoryInfo)(this)).WatchingIpid))))));
					goto IL_0290;
				case 0:
					if (((ZoneCultivateScheduleHistoryInfo)(this)).ScoreDelta != 0)
					{
						num = 6;
						continue;
					}
					goto IL_01b5;
				case 9:
					if (((ZoneCultivateScheduleHistoryInfo)(this)).NightHealthIpid != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0160;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateScheduleHistoryInfo)(this)).ScoreDelta));
					goto IL_01b5;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateScheduleHistoryInfo)(this)).MatchResult))));
					goto IL_0069;
				default:
					num2 = 0;
					if (((ZoneCultivateScheduleHistoryInfo)(this)).ScheduleId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_02a6;
				case 3:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateScheduleHistoryInfo)(this)).NightHealthIpid));
						goto IL_0160;
					}
					IL_027a:
					num = 12;
					continue;
					IL_0160:
					num = 8;
					continue;
					IL_01b5:
					num = 17;
					continue;
					IL_0285:
					num = 5;
					continue;
					IL_0290:
					num = 9;
					continue;
					IL_0086:
					num = 2;
					continue;
					IL_02a6:
					num = 14;
					continue;
					IL_0069:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateScheduleHistoryInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_650_default;
			__obf_state_650_12:
				if (((ZoneCultivateScheduleHistoryInfo)(other)).NightHealthIpid != 0)
				{
					goto __obf_state_650_9;
				}
				goto IL_0152;
			__obf_state_650_13:
				((RepeatedField<ZoneCultivateCharacterScheduleHistoryInfo>)(scheduleCharacterHistoryList_)).Add((IEnumerable<ZoneCultivateCharacterScheduleHistoryInfo>)(other.scheduleCharacterHistoryList_));
				((RepeatedField<ZoneCultivateCharacterMatchHistoryInfo>)(matchCharacterHistoryList_)).Add((IEnumerable<ZoneCultivateCharacterMatchHistoryInfo>)(other.matchCharacterHistoryList_));
				if (((ZoneCultivateScheduleHistoryInfo)(other)).MatchResult != 0)
				{
					goto __obf_state_650_16;
				}
				goto IL_0283;
			__obf_state_650_2:
				((ZoneCultivateScheduleHistoryInfo)(this)).ScoreDelta = (((ZoneCultivateScheduleHistoryInfo)(other)).ScoreDelta);
				goto IL_0147;
			__obf_state_650_4:
				((ZoneCultivateScheduleHistoryInfo)(this)).ScheduleId = (((ZoneCultivateScheduleHistoryInfo)(other)).ScheduleId);
				goto IL_026d;
			__obf_state_650_14:
				if (((ZoneCultivateScheduleHistoryInfo)(other)).ScheduleType != 0)
				{
					goto __obf_state_650_7;
				}
				goto IL_00ef;
			__obf_state_650_7:
				((ZoneCultivateScheduleHistoryInfo)(this)).ScheduleType = (((ZoneCultivateScheduleHistoryInfo)(other)).ScheduleType);
				goto IL_00ef;
			__obf_state_650_default:
				if (((ZoneCultivateScheduleHistoryInfo)(other)).ScheduleId != 0)
				{
					goto __obf_state_650_4;
				}
				goto IL_026d;
			__obf_state_650_1:
				if (((ZoneCultivateScheduleHistoryInfo)(other)).DungeonId != 0)
				{
					goto __obf_state_650_10;
				}
				goto IL_0131;
			__obf_state_650_6:
				if (((ZoneCultivateScheduleHistoryInfo)(other)).WatchingIpid != 0)
				{
					goto __obf_state_650_3;
				}
				goto IL_017a;
			__obf_state_650_16:
				((ZoneCultivateScheduleHistoryInfo)(this)).MatchResult = (((ZoneCultivateScheduleHistoryInfo)(other)).MatchResult);
				goto IL_0283;
			__obf_state_650_3:
				((ZoneCultivateScheduleHistoryInfo)(this)).WatchingIpid = (((ZoneCultivateScheduleHistoryInfo)(other)).WatchingIpid);
				goto IL_017a;
			__obf_state_650_10:
				((ZoneCultivateScheduleHistoryInfo)(this)).DungeonId = (((ZoneCultivateScheduleHistoryInfo)(other)).DungeonId);
				goto IL_0131;
			__obf_state_650_9:
				((ZoneCultivateScheduleHistoryInfo)(this)).NightHealthIpid = (((ZoneCultivateScheduleHistoryInfo)(other)).NightHealthIpid);
				goto IL_0152;
			__obf_state_650_0:
				if (((ZoneCultivateScheduleHistoryInfo)(other)).CurrentScheduleOrder != 0)
				{
					goto __obf_state_650_15;
				}
				goto IL_00c9;
			__obf_state_650_5:
				if (((ZoneCultivateScheduleHistoryInfo)(other)).ScoreDelta != 0)
				{
					goto __obf_state_650_2;
				}
				goto IL_0147;
			__obf_state_650_15:
				((ZoneCultivateScheduleHistoryInfo)(this)).CurrentScheduleOrder = (((ZoneCultivateScheduleHistoryInfo)(other)).CurrentScheduleOrder);
				goto IL_00c9;
			__obf_state_650_8:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0147:
				goto __obf_state_650_8;
			IL_00c9:
				goto __obf_state_650_6;
			IL_017a:
				goto __obf_state_650_12;
			IL_0152:
				goto __obf_state_650_1;
			IL_0131:
				goto __obf_state_650_13;
			IL_0283:
				goto __obf_state_650_5;
			IL_00ef:
				goto __obf_state_650_0;
			IL_026d:
				goto __obf_state_650_14;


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
					case 4:
						num = ((num2 == (uint)ExprUtility.Xor((2107430259), (2107430211))) ? 18 : 20);
						continue;
					case 19:
						if (num2 != (uint)ExprUtility.Xor((568831901), (568831959)))
						{
							goto IL_0250;
						}
						num = 11;
						continue;
					default:
						num = ((num2 > (uint)56) ? 7 : 10);
						continue;
					case 9:
						((ZoneCultivateScheduleHistoryInfo)(this)).CurrentScheduleOrder = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 17:
						num = ((num2 != (uint)(88)) ? 21 : 6);
						continue;
					case 8:
						if (num2 != (uint)16)
						{
							goto IL_0250;
						}
						num = 15;
						continue;
					case 10:
						num = ((num2 > (uint)16) ? 5 : 24);
						continue;
					case 21:
						if (num2 == (uint)(537900291 ^ 0x200FB563))
						{
							num = 16;
							continue;
						}
						goto IL_0250;
					case 6:
						((ZoneCultivateScheduleHistoryInfo)(this)).MatchResult = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 22:
						num = ((num2 != (uint)82) ? 17 : 3);
						continue;
					case 0:
						((ZoneCultivateScheduleHistoryInfo)(this)).ScheduleId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 4 : 9);
						continue;
					case 16:
						((ZoneCultivateScheduleHistoryInfo)(this)).ScoreDelta = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 12;
							continue;
						}
						return;
					case 14:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 20:
						if (num2 != (uint)56)
						{
							goto IL_0250;
						}
						num = 23;
						continue;
					case 13:
						((ZoneCultivateScheduleHistoryInfo)(this)).DungeonId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						num = ((num2 > (uint)(0x21E7AF9D ^ 568831959)) ? 22 : 2);
						continue;
					case 23:
						((ZoneCultivateScheduleHistoryInfo)(this)).NightHealthIpid = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 15:
						((ZoneCultivateScheduleHistoryInfo)(this)).ScheduleType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						num = ((num2 == (uint)64) ? 13 : 19);
						continue;
					case 3:
						((RepeatedField<ZoneCultivateCharacterMatchHistoryInfo>)(matchCharacterHistoryList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivateCharacterMatchHistoryInfo>)(_repeated_matchCharacterHistoryList_codec));
						break;
					case 24:
						num = ((num2 != (uint)8) ? 8 : 0);
						continue;
					case 11:
						((RepeatedField<ZoneCultivateCharacterScheduleHistoryInfo>)(scheduleCharacterHistoryList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneCultivateCharacterScheduleHistoryInfo>)(_repeated_scheduleCharacterHistoryList_codec));
						break;
					case 18:
						{
							((ZoneCultivateScheduleHistoryInfo)(this)).WatchingIpid = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_0250:
						num = 14;
						continue;
					}
					break;
				}
			}
		}
	}
}
