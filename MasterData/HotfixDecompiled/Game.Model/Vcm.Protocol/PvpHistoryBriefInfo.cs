namespace Vcm.Protocol
{
	public sealed class PvpHistoryBriefInfo : IMessage<PvpHistoryBriefInfo>, IMessage, IEquatable<PvpHistoryBriefInfo>, IDeepCloneable<PvpHistoryBriefInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<PvpHistoryBriefInfo> _parser = new MessageParser<PvpHistoryBriefInfo>(() => new PvpHistoryBriefInfo());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private long id_;

		public const int FightTsFieldNumber = 2;

		private long fightTs_;

		public const int ResultFieldNumber = 3;

		private int result_;

		public const int TeamListFieldNumber = 11;

		private static readonly FieldCodec<PvpHisotryBriefTeamInfo> _repeated_teamList_codec = FieldCodec.ForMessage(((uint)90), (MessageParser<PvpHisotryBriefTeamInfo>)(PvpHisotryBriefTeamInfo.Parser));

		private readonly RepeatedField<PvpHisotryBriefTeamInfo> teamList_ = new RepeatedField<PvpHisotryBriefTeamInfo>();

		[DebuggerNonUserCode]
		public static MessageParser<PvpHistoryBriefInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[46];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => PvpHistoryBriefInfo.Descriptor;

		[DebuggerNonUserCode]
		public long Id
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
		public RepeatedField<PvpHisotryBriefTeamInfo> TeamList => teamList_;

		[DebuggerNonUserCode]
		public PvpHistoryBriefInfo()
		{
		}

		[DebuggerNonUserCode]
		public PvpHistoryBriefInfo(PvpHistoryBriefInfo other)
			: this()
		{
			id_ = other.id_;
			fightTs_ = other.fightTs_;
			result_ = other.result_;
			teamList_ = ((RepeatedField<PvpHisotryBriefTeamInfo>)(other.teamList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public PvpHistoryBriefInfo Clone()
		{
			return new PvpHistoryBriefInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((PvpHistoryBriefInfo)(this)).Equals((PvpHistoryBriefInfo)(other as PvpHistoryBriefInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(PvpHistoryBriefInfo other)
		{
			int num = ((other != null) ? 2 : 6);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(0) != 0;
				case 8:
					num = ((((PvpHistoryBriefInfo)(this)).Id != ((PvpHistoryBriefInfo)(other)).Id) ? 7 : 11);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					num = ((((PvpHistoryBriefInfo)(this)).FightTs == ((PvpHistoryBriefInfo)(other)).FightTs) ? 4 : 5);
					break;
				case 7:
					return (byte)(0) != 0;
				case 4:
					num = ((((PvpHistoryBriefInfo)(this)).Result != ((PvpHistoryBriefInfo)(other)).Result) ? 10 : 1);
					break;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					num = (((RepeatedField<PvpHisotryBriefTeamInfo>)(teamList_)).Equals((RepeatedField<PvpHisotryBriefTeamInfo>)(other.teamList_)) ? 9 : 3);
					break;
				case 2:
					num = ((other != this) ? 8 : 0);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 ^= ((PvpHistoryBriefInfo)(this)).FightTs.GetHashCode();
					goto IL_00b6;
				case 0:
					num2 = ExprUtility.Xor((num2), (((PvpHistoryBriefInfo)(this)).Result.GetHashCode()));
					goto IL_00ab;
				case 7:
					if (((PvpHistoryBriefInfo)(this)).FightTs != 0L)
					{
						num = 2;
						continue;
					}
					goto IL_00b6;
				case 5:
					num2 ^= ((PvpHistoryBriefInfo)(this)).Id.GetHashCode();
					goto IL_00ed;
				case 4:
					if (((PvpHistoryBriefInfo)(this)).Result != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00ab;
				case 3:
					num2 = ExprUtility.Xor((num2), (teamList_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((PvpHistoryBriefInfo)(this)).Id != 0L)
					{
						num = 5;
						continue;
					}
					goto IL_00ed;
				case 6:
					{
						num2 ^= _unknownFields.GetHashCode();
						break;
					}
					IL_00ab:
					num = 3;
					continue;
					IL_00ed:
					num = 7;
					continue;
					IL_00b6:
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
						goto __obf_state_112_default;
			__obf_state_112_7:
				if (((PvpHistoryBriefInfo)(this)).FightTs != 0L)
				{
					goto __obf_state_112_6;
				}
				goto IL_0158;
			__obf_state_112_2:
				((RepeatedField<PvpHisotryBriefTeamInfo>)(teamList_)).WriteTo(ref output, (FieldCodec<PvpHisotryBriefTeamInfo>)(_repeated_teamList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_112_4;
				}
				return;
			__obf_state_112_default:
				if (((PvpHistoryBriefInfo)(this)).Id != 0L)
				{
					goto __obf_state_112_0;
				}
				goto IL_0086;
			__obf_state_112_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PvpHistoryBriefInfo)(this)).Result));
				goto IL_002e;
			__obf_state_112_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((PvpHistoryBriefInfo)(this)).Id));
				goto IL_0086;
			__obf_state_112_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((PvpHistoryBriefInfo)(this)).FightTs));
				goto IL_0158;
			__obf_state_112_3:
				if (((PvpHistoryBriefInfo)(this)).Result != 0)
				{
					goto __obf_state_112_5;
				}
				goto IL_002e;
			__obf_state_112_4:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_0158:
				goto __obf_state_112_3;
			IL_002e:
				goto __obf_state_112_2;
			IL_0086:
				goto __obf_state_112_7;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((PvpHistoryBriefInfo)(this)).Id != 0L)
					{
						num = 0;
						continue;
					}
					goto IL_00e2;
				case 3:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 7:
					num2 = ExprUtility.Add((num2), (((RepeatedField<PvpHisotryBriefTeamInfo>)(teamList_)).CalculateSize((FieldCodec<PvpHisotryBriefTeamInfo>)(_repeated_teamList_codec))));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 6:
					if (((PvpHistoryBriefInfo)(this)).FightTs != 0L)
					{
						num = 5;
						continue;
					}
					goto IL_017f;
				case 4:
					if (((PvpHistoryBriefInfo)(this)).Result != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0058;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((PvpHistoryBriefInfo)(this)).Result))))));
					goto IL_0058;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt64Size((((PvpHistoryBriefInfo)(this)).FightTs));
					goto IL_017f;
				case 0:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt64Size((((PvpHistoryBriefInfo)(this)).Id))));
						goto IL_00e2;
					}
					IL_0058:
					num = 7;
					continue;
					IL_017f:
					num = 4;
					continue;
					IL_00e2:
					num = 6;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PvpHistoryBriefInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_113_default;
			__obf_state_113_3:
				if (((PvpHistoryBriefInfo)(other)).Result != 0)
				{
					goto __obf_state_113_2;
				}
				goto IL_00f2;
			__obf_state_113_6:
				((PvpHistoryBriefInfo)(this)).Id = (((PvpHistoryBriefInfo)(other)).Id);
				goto IL_0044;
			__obf_state_113_0:
				((PvpHistoryBriefInfo)(this)).FightTs = (((PvpHistoryBriefInfo)(other)).FightTs);
				goto IL_00e7;
			__obf_state_113_2:
				((PvpHistoryBriefInfo)(this)).Result = (((PvpHistoryBriefInfo)(other)).Result);
				goto IL_00f2;
			__obf_state_113_1:
				if (((PvpHistoryBriefInfo)(other)).FightTs != 0L)
				{
					goto __obf_state_113_0;
				}
				goto IL_00e7;
			__obf_state_113_default:
				if (((PvpHistoryBriefInfo)(other)).Id != 0L)
				{
					goto __obf_state_113_6;
				}
				goto IL_0044;
			__obf_state_113_5:
				{
					((RepeatedField<PvpHisotryBriefTeamInfo>)(teamList_)).Add((IEnumerable<PvpHisotryBriefTeamInfo>)(other.teamList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00f2:
				goto __obf_state_113_5;
			IL_00e7:
				goto __obf_state_113_3;
			IL_0044:
				goto __obf_state_113_1;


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
				int num = 6;
				while (true)
				{
					switch (num)
					{
					case 5:
						if (num2 != (uint)16)
						{
							goto IL_0130;
						}
						num = 2;
						continue;
					case 2:
						((PvpHistoryBriefInfo)(this)).FightTs = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 4:
						if (num2 == (uint)90)
						{
							num = 1;
							continue;
						}
						goto IL_0130;
					case 7:
						((PvpHistoryBriefInfo)(this)).Result = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 > (uint)16) ? 8 : 9);
						continue;
					case 9:
						num = ((num2 == (uint)8) ? 3 : 5);
						continue;
					case 1:
						((RepeatedField<PvpHisotryBriefTeamInfo>)(teamList_)).AddEntriesFrom(ref input, (FieldCodec<PvpHisotryBriefTeamInfo>)(_repeated_teamList_codec));
						break;
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 10;
							continue;
						}
						return;
					case 3:
						((PvpHistoryBriefInfo)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 8:
						{
							num = ((num2 == (uint)(24)) ? 7 : 4);
							continue;
						}
						IL_0130:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}
