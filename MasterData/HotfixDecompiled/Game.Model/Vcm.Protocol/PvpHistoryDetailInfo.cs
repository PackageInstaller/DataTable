namespace Vcm.Protocol
{
	public sealed class PvpHistoryDetailInfo : IMessage<PvpHistoryDetailInfo>, IMessage, IEquatable<PvpHistoryDetailInfo>, IDeepCloneable<PvpHistoryDetailInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<PvpHistoryDetailInfo> _parser = new MessageParser<PvpHistoryDetailInfo>(() => new PvpHistoryDetailInfo());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private ulong id_;

		public const int FightTsFieldNumber = 2;

		private long fightTs_;

		public const int ResultFieldNumber = 3;

		private int result_;

		public const int ExplosionPointInfoFieldNumber = 4;

		private ZoneFightExplosionPointInfo explosionPointInfo_;

		public const int ResultListFieldNumber = 11;

		private static readonly FieldCodec<FightDetail> _repeated_resultList_codec = FieldCodec.ForMessage(((uint)90), (MessageParser<FightDetail>)(FightDetail.Parser));

		private readonly RepeatedField<FightDetail> resultList_;

		public const int TeamListFieldNumber = 13;

		private static readonly FieldCodec<PvpHisotryDetailTeamInfo> _repeated_teamList_codec = FieldCodec.ForMessage(((uint)106), (MessageParser<PvpHisotryDetailTeamInfo>)(PvpHisotryDetailTeamInfo.Parser));

		private readonly RepeatedField<PvpHisotryDetailTeamInfo> teamList_;

		[DebuggerNonUserCode]
		public static MessageParser<PvpHistoryDetailInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[ExprUtility.Xor((2107430259), (2107430211))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => PvpHistoryDetailInfo.Descriptor;

		[DebuggerNonUserCode]
		public ulong Id
		{
			get
			{
				return id_;
			}
			set
			{
				id_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long FightTs
		{
			get
			{
				return fightTs_;
			}
			set
			{
				fightTs_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Result
		{
			get
			{
				return result_;
			}
			set
			{
				result_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneFightExplosionPointInfo ExplosionPointInfo
		{
			get
			{
				return explosionPointInfo_;
			}
			set
			{
				explosionPointInfo_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<FightDetail> ResultList => resultList_;

		[DebuggerNonUserCode]
		public RepeatedField<PvpHisotryDetailTeamInfo> TeamList => teamList_;

		[DebuggerNonUserCode]
		public PvpHistoryDetailInfo()
		{
			resultList_ = new RepeatedField<FightDetail>();
			teamList_ = new RepeatedField<PvpHisotryDetailTeamInfo>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public PvpHistoryDetailInfo(PvpHistoryDetailInfo other)
		{
			int num = 2;
			PvpHistoryDetailInfo pvpHistoryDetailInfo3 = default;
			PvpHistoryDetailInfo pvpHistoryDetailInfo = default;
			object obj = default;
			while (true)
			{
				PvpHistoryDetailInfo pvpHistoryDetailInfo2;
				object obj2;
				switch (num)
				{
				case 0:
					pvpHistoryDetailInfo2 = pvpHistoryDetailInfo3;
					obj2 = null;
					goto IL_0084;
				case 1:
					pvpHistoryDetailInfo2 = pvpHistoryDetailInfo3;
					obj2 = ((ZoneFightExplosionPointInfo)(other.explosionPointInfo_)).Clone();
					goto IL_0084;
				case 3:
					{
						pvpHistoryDetailInfo.explosionPointInfo_ = (ZoneFightExplosionPointInfo)obj;
						resultList_ = ((RepeatedField<FightDetail>)(other.resultList_)).Clone();
						teamList_ = ((RepeatedField<PvpHisotryDetailTeamInfo>)(other.teamList_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0084:
					obj = obj2;
					pvpHistoryDetailInfo = pvpHistoryDetailInfo2;
					num = 3;
					continue;
				}
				this..ctor();
				id_ = other.id_;
				fightTs_ = other.fightTs_;
				result_ = other.result_;
				if (other.explosionPointInfo_ == null)
				{
					pvpHistoryDetailInfo3 = this;
					num = 0;
				}
				else
				{
					pvpHistoryDetailInfo3 = this;
					num = 1;
				}
			}
		}

		[DebuggerNonUserCode]
		public PvpHistoryDetailInfo Clone()
		{
			return new PvpHistoryDetailInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((PvpHistoryDetailInfo)(this)).Equals((PvpHistoryDetailInfo)(other as PvpHistoryDetailInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(PvpHistoryDetailInfo other)
		{
			int num = ((other == null) ? 9 : 10);
			while (true)
			{
				switch (num)
				{
				case 13:
					num = (object.Equals(((PvpHistoryDetailInfo)(this)).ExplosionPointInfo, ((PvpHistoryDetailInfo)(other)).ExplosionPointInfo) ? 2 : 8);
					break;
				case 1:
					num = (((RepeatedField<PvpHisotryDetailTeamInfo>)(teamList_)).Equals((RepeatedField<PvpHisotryDetailTeamInfo>)(other.teamList_)) ? 6 : 15);
					break;
				case 10:
					num = ((other == this) ? 7 : 14);
					break;
				case 8:
					return (byte)(0) != 0;
				case 2:
					num = (((RepeatedField<FightDetail>)(resultList_)).Equals((RepeatedField<FightDetail>)(other.resultList_)) ? 1 : 11);
					break;
				case 12:
					num = ((((PvpHistoryDetailInfo)(this)).Result == ((PvpHistoryDetailInfo)(other)).Result) ? 13 : 5);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)(0) != 0;
				case 15:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((((PvpHistoryDetailInfo)(this)).FightTs != ((PvpHistoryDetailInfo)(other)).FightTs) ? 0 : 12);
					break;
				case 14:
					num = ((((PvpHistoryDetailInfo)(this)).Id == ((PvpHistoryDetailInfo)(other)).Id) ? 3 : 4);
					break;
				case 7:
					return (byte)(1) != 0;
				case 4:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 6:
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
				case 2:
					num2 ^= ((PvpHistoryDetailInfo)(this)).Result.GetHashCode();
					goto IL_00de;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((PvpHistoryDetailInfo)(this)).Id != 0L)
					{
						num = 9;
						continue;
					}
					goto IL_006f;
				case 4:
					if (((PvpHistoryDetailInfo)(this)).Result != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00de;
				case 8:
					num2 ^= resultList_.GetHashCode();
					num2 ^= teamList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					if (explosionPointInfo_ != null)
					{
						num = 6;
						continue;
					}
					goto IL_00d2;
				case 7:
					num2 ^= ((PvpHistoryDetailInfo)(this)).FightTs.GetHashCode();
					goto IL_0165;
				case 9:
					num2 ^= ((PvpHistoryDetailInfo)(this)).Id.GetHashCode();
					goto IL_006f;
				case 6:
					num2 ^= ((PvpHistoryDetailInfo)(this)).ExplosionPointInfo.GetHashCode();
					goto IL_00d2;
				case 3:
					{
						if (((PvpHistoryDetailInfo)(this)).FightTs != 0L)
						{
							num = 7;
							continue;
						}
						goto IL_0165;
					}
					IL_00de:
					num = 0;
					continue;
					IL_0165:
					num = 4;
					continue;
					IL_006f:
					num = 3;
					continue;
					IL_00d2:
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
						goto __obf_state_116_default;
			__obf_state_116_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_116_0:
				if (((PvpHistoryDetailInfo)(this)).Result != 0)
				{
					goto __obf_state_116_3;
				}
				goto IL_010f;
			__obf_state_116_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((PvpHistoryDetailInfo)(this)).ExplosionPointInfo));
				goto IL_0198;
			__obf_state_116_4:
				((RepeatedField<FightDetail>)(resultList_)).WriteTo(ref output, (FieldCodec<FightDetail>)(_repeated_resultList_codec));
				((RepeatedField<PvpHisotryDetailTeamInfo>)(teamList_)).WriteTo(ref output, (FieldCodec<PvpHisotryDetailTeamInfo>)(_repeated_teamList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_116_1;
				}
				return;
			__obf_state_116_6:
				if (((PvpHistoryDetailInfo)(this)).FightTs != 0L)
				{
					goto __obf_state_116_7;
				}
				goto IL_018d;
			__obf_state_116_default:
				if (((PvpHistoryDetailInfo)(this)).Id != 0L)
				{
					goto __obf_state_116_9;
				}
				goto IL_011a;
			__obf_state_116_5:
				if (explosionPointInfo_ != null)
				{
					goto __obf_state_116_8;
				}
				goto IL_0198;
			__obf_state_116_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((PvpHistoryDetailInfo)(this)).FightTs));
				goto IL_018d;
			__obf_state_116_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt64((((PvpHistoryDetailInfo)(this)).Id));
				goto IL_011a;
			__obf_state_116_3:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PvpHistoryDetailInfo)(this)).Result));
					goto IL_010f;
				}
			IL_0198:
				goto __obf_state_116_4;
			IL_011a:
				goto __obf_state_116_6;
			IL_018d:
				goto __obf_state_116_0;
			IL_010f:
				goto __obf_state_116_5;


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
					num2 += (1) + CodedOutputStream.ComputeUInt64Size((((PvpHistoryDetailInfo)(this)).Id));
					goto IL_0091;
				case 9:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((PvpHistoryDetailInfo)(this)).Result))));
					goto IL_0183;
				case 4:
					if (((PvpHistoryDetailInfo)(this)).FightTs != 0L)
					{
						num = 8;
						continue;
					}
					goto IL_010f;
				case 3:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 2:
					num2 += ((RepeatedField<FightDetail>)(resultList_)).CalculateSize((FieldCodec<FightDetail>)(_repeated_resultList_codec));
					num2 += ((RepeatedField<PvpHisotryDetailTeamInfo>)(teamList_)).CalculateSize((FieldCodec<PvpHisotryDetailTeamInfo>)(_repeated_teamList_codec));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((PvpHistoryDetailInfo)(this)).Id != 0L)
					{
						num = 1;
						continue;
					}
					goto IL_0091;
				case 7:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((PvpHistoryDetailInfo)(this)).ExplosionPointInfo))));
					goto IL_01fa;
				case 0:
					if (explosionPointInfo_ != null)
					{
						num = 7;
						continue;
					}
					goto IL_01fa;
				case 5:
					if (((PvpHistoryDetailInfo)(this)).Result != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0183;
				case 8:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt64Size((((PvpHistoryDetailInfo)(this)).FightTs))));
						goto IL_010f;
					}
					IL_010f:
					num = 5;
					continue;
					IL_01fa:
					num = 2;
					continue;
					IL_0183:
					num = 0;
					continue;
					IL_0091:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PvpHistoryDetailInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_117_default;
			__obf_state_117_7:
				((ZoneFightExplosionPointInfo)(((PvpHistoryDetailInfo)(this)).ExplosionPointInfo)).MergeFrom((ZoneFightExplosionPointInfo)(((PvpHistoryDetailInfo)(other)).ExplosionPointInfo));
				goto IL_00bf;
			__obf_state_117_4:
				((PvpHistoryDetailInfo)(this)).FightTs = (((PvpHistoryDetailInfo)(other)).FightTs);
				goto IL_0042;
			__obf_state_117_10:
				if (explosionPointInfo_ == null)
				{
					goto __obf_state_117_2;
				}
				goto IL_00ca;
			__obf_state_117_5:
				if (((PvpHistoryDetailInfo)(other)).FightTs != 0L)
				{
					goto __obf_state_117_4;
				}
				goto IL_0042;
			__obf_state_117_9:
				((PvpHistoryDetailInfo)(this)).Id = (((PvpHistoryDetailInfo)(other)).Id);
				goto IL_013d;
			__obf_state_117_default:
				if (((PvpHistoryDetailInfo)(other)).Id != 0L)
				{
					goto __obf_state_117_9;
				}
				goto IL_013d;
			__obf_state_117_8:
				((PvpHistoryDetailInfo)(this)).Result = (((PvpHistoryDetailInfo)(other)).Result);
				goto IL_006c;
			__obf_state_117_0:
				if (other.explosionPointInfo_ != null)
				{
					goto __obf_state_117_10;
				}
				goto IL_00bf;
			__obf_state_117_6:
				if (((PvpHistoryDetailInfo)(other)).Result != 0)
				{
					goto __obf_state_117_8;
				}
				goto IL_006c;
			__obf_state_117_2:
				((PvpHistoryDetailInfo)(this)).ExplosionPointInfo = (ZoneFightExplosionPointInfo)(new ZoneFightExplosionPointInfo());
				goto IL_00ca;
			__obf_state_117_1:
				{
					((RepeatedField<FightDetail>)(resultList_)).Add((IEnumerable<FightDetail>)(other.resultList_));
					((RepeatedField<PvpHisotryDetailTeamInfo>)(teamList_)).Add((IEnumerable<PvpHisotryDetailTeamInfo>)(other.teamList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00ca:
				goto __obf_state_117_7;
			IL_006c:
				goto __obf_state_117_0;
			IL_0042:
				goto __obf_state_117_6;
			IL_013d:
				goto __obf_state_117_5;
			IL_00bf:
				goto __obf_state_117_1;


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
					case 12:
						((PvpHistoryDetailInfo)(this)).ExplosionPointInfo = (ZoneFightExplosionPointInfo)(new ZoneFightExplosionPointInfo());
						goto IL_005a;
					case 14:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 13:
						if (num2 != (uint)106)
						{
							goto IL_0115;
						}
						num = 2;
						continue;
					case 11:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 8;
						continue;
					case 5:
						num = ((num2 != (uint)8) ? 15 : 4);
						continue;
					case 7:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((PvpHistoryDetailInfo)(this)).ExplosionPointInfo));
						break;
					case 10:
						if (num2 != (uint)(24))
						{
							goto IL_0115;
						}
						num = 6;
						continue;
					case 2:
						((RepeatedField<PvpHisotryDetailTeamInfo>)(teamList_)).AddEntriesFrom(ref input, (FieldCodec<PvpHisotryDetailTeamInfo>)(_repeated_teamList_codec));
						break;
					case 3:
						num = ((num2 == (uint)34) ? 1 : 16);
						continue;
					case 9:
						((RepeatedField<FightDetail>)(resultList_)).AddEntriesFrom(ref input, (FieldCodec<FightDetail>)(_repeated_resultList_codec));
						break;
					case 16:
						num = ((num2 == (uint)90) ? 9 : 13);
						continue;
					case 4:
						((PvpHistoryDetailInfo)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt64());
						break;
					case 6:
						((PvpHistoryDetailInfo)(this)).Result = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 15:
						num = ((num2 != (uint)16) ? 10 : 0);
						continue;
					case 0:
						((PvpHistoryDetailInfo)(this)).FightTs = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 1:
						if (explosionPointInfo_ == null)
						{
							num = 12;
							continue;
						}
						goto IL_005a;
					default:
						{
							num = ((num2 > (uint)(24)) ? 3 : 5);
							continue;
						}
						IL_0115:
						num = 14;
						continue;
						IL_005a:
						num = 7;
						continue;
					}
					break;
				}
			}
		}
	}
}
