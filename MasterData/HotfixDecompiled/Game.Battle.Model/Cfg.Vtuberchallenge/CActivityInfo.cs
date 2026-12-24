namespace Cfg.Vtuberchallenge
{
	public sealed class CActivityInfo : IMessage<CActivityInfo>, IMessage, IEquatable<CActivityInfo>, IDeepCloneable<CActivityInfo>, IBufferMessage
	{
		private static readonly MessageParser<CActivityInfo> _parser = new MessageParser<CActivityInfo>(() => new CActivityInfo());

		private UnknownFieldSet _unknownFields;

		public const int IDFieldNumber = 1;

		private int iD_;

		public const int ThisBatchBeginTimeFieldNumber = 2;

		private long thisBatchBeginTime_;

		public const int ThisBatchEndTimeFieldNumber = 3;

		private long thisBatchEndTime_;

		public const int IsFinalBattleFieldNumber = 4;

		private bool isFinalBattle_;

		public const int ShownTeamIDFieldNumber = 5;

		private global::Cfg.Teamname.TeamID shownTeamID_;

		public const int ActivityMemberInfoListFieldNumber = 6;

		private static readonly FieldCodec<ActivityMemberInfoItem> _repeated_activityMemberInfoList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Multiply((204414885), (71198922))), (MessageParser<ActivityMemberInfoItem>)(ActivityMemberInfoItem.Parser));

		private readonly RepeatedField<ActivityMemberInfoItem> activityMemberInfoList_ = new RepeatedField<ActivityMemberInfoItem>();

		[DebuggerNonUserCode]
		public static MessageParser<CActivityInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgVtuberchallengeReflection.Descriptor)).MessageTypes[0];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CActivityInfo.Descriptor;

		[DebuggerNonUserCode]
		public int ID
		{
			get
			{
				return iD_;
			}
			set
			{
				iD_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long ThisBatchBeginTime
		{
			get
			{
				return thisBatchBeginTime_;
			}
			set
			{
				thisBatchBeginTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long ThisBatchEndTime
		{
			get
			{
				return thisBatchEndTime_;
			}
			set
			{
				thisBatchEndTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool IsFinalBattle
		{
			get
			{
				return isFinalBattle_;
			}
			set
			{
				isFinalBattle_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Teamname.TeamID ShownTeamID
		{
			get
			{
				return shownTeamID_;
			}
			set
			{
				shownTeamID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ActivityMemberInfoItem> ActivityMemberInfoList => activityMemberInfoList_;

		[DebuggerNonUserCode]
		public CActivityInfo()
		{
		}

		[DebuggerNonUserCode]
		public CActivityInfo(CActivityInfo other)
			: this()
		{
			iD_ = other.iD_;
			thisBatchBeginTime_ = other.thisBatchBeginTime_;
			thisBatchEndTime_ = other.thisBatchEndTime_;
			isFinalBattle_ = other.isFinalBattle_;
			shownTeamID_ = other.shownTeamID_;
			activityMemberInfoList_ = ((RepeatedField<ActivityMemberInfoItem>)(other.activityMemberInfoList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CActivityInfo Clone()
		{
			return new CActivityInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CActivityInfo)(this)).Equals((CActivityInfo)(other as CActivityInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(CActivityInfo other)
		{
			int num = ((other != null) ? 13 : 15);
			while (true)
			{
				switch (num)
				{
				case 13:
					num = ((other == this) ? 6 : 10);
					break;
				case 3:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 11:
					num = ((((CActivityInfo)(this)).IsFinalBattle != ((CActivityInfo)(other)).IsFinalBattle) ? 14 : 8);
					break;
				case 10:
					num = ((((CActivityInfo)(this)).ID != ((CActivityInfo)(other)).ID) ? 7 : 4);
					break;
				case 4:
					num = ((((CActivityInfo)(this)).ThisBatchBeginTime != ((CActivityInfo)(other)).ThisBatchBeginTime) ? 1 : 0);
					break;
				case 12:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 0:
					num = ((((CActivityInfo)(this)).ThisBatchEndTime == ((CActivityInfo)(other)).ThisBatchEndTime) ? 11 : 2);
					break;
				case 6:
					return (byte)(1) != 0;
				case 8:
					num = ((((CActivityInfo)(this)).ShownTeamID == ((CActivityInfo)(other)).ShownTeamID) ? 5 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 14:
					return (byte)(0) != 0;
				case 5:
					num = ((!((RepeatedField<ActivityMemberInfoItem>)(activityMemberInfoList_)).Equals((RepeatedField<ActivityMemberInfoItem>)(other.activityMemberInfoList_))) ? 12 : 9);
					break;
				case 9:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 ^= ((CActivityInfo)(this)).ThisBatchBeginTime.GetHashCode();
					goto IL_005b;
				case 6:
					num2 = ExprUtility.Xor((num2), (((CActivityInfo)(this)).ShownTeamID.GetHashCode()));
					goto IL_012e;
				case 10:
					num2 ^= ((CActivityInfo)(this)).IsFinalBattle.GetHashCode();
					goto IL_01f8;
				case 7:
					num2 ^= activityMemberInfoList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					if (((CActivityInfo)(this)).ThisBatchBeginTime != 0L)
					{
						num = 0;
						continue;
					}
					goto IL_005b;
				case 9:
					if (((CActivityInfo)(this)).ThisBatchEndTime != 0L)
					{
						num = 8;
						continue;
					}
					goto IL_00ef;
				case 5:
					if (((CActivityInfo)(this)).ShownTeamID != global::Cfg.Teamname.TeamID.None)
					{
						num = 6;
						continue;
					}
					goto IL_012e;
				case 11:
					if (((CActivityInfo)(this)).IsFinalBattle)
					{
						num = 10;
						continue;
					}
					goto IL_01f8;
				case 1:
					num2 = ExprUtility.Xor((num2), (((CActivityInfo)(this)).ID.GetHashCode()));
					goto IL_0064;
				case 8:
					num2 ^= ((CActivityInfo)(this)).ThisBatchEndTime.GetHashCode();
					goto IL_00ef;
				default:
					num2 = 1;
					if (((CActivityInfo)(this)).ID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0064;
				case 3:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_0064:
					num = 2;
					continue;
					IL_01f8:
					num = 5;
					continue;
					IL_012e:
					num = 7;
					continue;
					IL_00ef:
					num = 11;
					continue;
					IL_005b:
					num = 9;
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
						goto __obf_state_18_default;
			__obf_state_18_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((CActivityInfo)(this)).ThisBatchBeginTime));
				goto IL_013b;
			__obf_state_18_3:
				if (((CActivityInfo)(this)).ThisBatchEndTime != 0L)
				{
					goto __obf_state_18_5;
				}
				goto IL_008e;
			__obf_state_18_4:
				((RepeatedField<ActivityMemberInfoItem>)(activityMemberInfoList_)).WriteTo(ref output, (FieldCodec<ActivityMemberInfoItem>)(_repeated_activityMemberInfoList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_18_6;
				}
				return;
			__obf_state_18_8:
				if (((CActivityInfo)(this)).ShownTeamID != global::Cfg.Teamname.TeamID.None)
				{
					goto __obf_state_18_10;
				}
				goto IL_018e;
			__obf_state_18_2:
				if (((CActivityInfo)(this)).ThisBatchBeginTime != 0L)
				{
					goto __obf_state_18_0;
				}
				goto IL_013b;
			__obf_state_18_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((878968331), (-878968291)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((CActivityInfo)(this)).ShownTeamID));
				goto IL_018e;
			__obf_state_18_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CActivityInfo)(this)).ID));
				goto IL_00f9;
			__obf_state_18_default:
				if (((CActivityInfo)(this)).ID != 0)
				{
					goto __obf_state_18_1;
				}
				goto IL_00f9;
			__obf_state_18_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((CActivityInfo)(this)).ThisBatchEndTime));
				goto IL_008e;
			__obf_state_18_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((CActivityInfo)(this)).IsFinalBattle ? ((byte)1) : ((byte)0))) != 0);
				goto IL_022a;
			__obf_state_18_11:
				if (((CActivityInfo)(this)).IsFinalBattle)
				{
					goto __obf_state_18_7;
				}
				goto IL_022a;
			__obf_state_18_6:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_022a:
				goto __obf_state_18_8;
			IL_00f9:
				goto __obf_state_18_2;
			IL_013b:
				goto __obf_state_18_3;
			IL_008e:
				goto __obf_state_18_11;
			IL_018e:
				goto __obf_state_18_4;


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
				case 6:
					num2 += 2;
					goto IL_0041;
				case 8:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 11:
					if (((CActivityInfo)(this)).IsFinalBattle)
					{
						num = 6;
						continue;
					}
					goto IL_0041;
				case 2:
					num2 += ((RepeatedField<ActivityMemberInfoItem>)(activityMemberInfoList_)).CalculateSize((FieldCodec<ActivityMemberInfoItem>)(_repeated_activityMemberInfoList_codec));
					if (_unknownFields != null)
					{
						num = 8;
						continue;
					}
					break;
				case 5:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((CActivityInfo)(this)).ShownTeamID))));
					goto IL_018b;
				case 0:
					if (((CActivityInfo)(this)).ThisBatchEndTime != 0L)
					{
						num = 4;
						continue;
					}
					goto IL_0146;
				default:
					num2 = 0;
					if (((CActivityInfo)(this)).ID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0226;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt64Size((((CActivityInfo)(this)).ThisBatchEndTime));
					goto IL_0146;
				case 7:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt64Size((((CActivityInfo)(this)).ThisBatchBeginTime));
					goto IL_0049;
				case 10:
					if (((CActivityInfo)(this)).ThisBatchBeginTime != 0L)
					{
						num = 7;
						continue;
					}
					goto IL_0049;
				case 9:
					if (((CActivityInfo)(this)).ShownTeamID != global::Cfg.Teamname.TeamID.None)
					{
						num = 5;
						continue;
					}
					goto IL_018b;
				case 1:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((CActivityInfo)(this)).ID))));
						goto IL_0226;
					}
					IL_0049:
					num = 0;
					continue;
					IL_0041:
					num = 9;
					continue;
					IL_0226:
					num = 10;
					continue;
					IL_0146:
					num = 11;
					continue;
					IL_018b:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CActivityInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_19_default;
			__obf_state_19_5:
				if (((CActivityInfo)(other)).ThisBatchBeginTime != 0L)
				{
					goto __obf_state_19_4;
				}
				goto IL_00f1;
			__obf_state_19_4:
				((CActivityInfo)(this)).ThisBatchBeginTime = (((CActivityInfo)(other)).ThisBatchBeginTime);
				goto IL_00f1;
			__obf_state_19_default:
				if (((CActivityInfo)(other)).ID != 0)
				{
					goto __obf_state_19_8;
				}
				goto IL_00c9;
			__obf_state_19_3:
				((CActivityInfo)(this)).ShownTeamID = (Cfg.Teamname.TeamID)((int)((CActivityInfo)(other)).ShownTeamID);
				goto IL_009c;
			__obf_state_19_6:
				if (((CActivityInfo)(other)).IsFinalBattle)
				{
					goto __obf_state_19_7;
				}
				goto IL_00a7;
			__obf_state_19_1:
				if (((CActivityInfo)(other)).ShownTeamID != global::Cfg.Teamname.TeamID.None)
				{
					goto __obf_state_19_3;
				}
				goto IL_009c;
			__obf_state_19_0:
				if (((CActivityInfo)(other)).ThisBatchEndTime != 0L)
				{
					goto __obf_state_19_9;
				}
				goto IL_0116;
			__obf_state_19_9:
				((CActivityInfo)(this)).ThisBatchEndTime = (((CActivityInfo)(other)).ThisBatchEndTime);
				goto IL_0116;
			__obf_state_19_8:
				((CActivityInfo)(this)).ID = (((CActivityInfo)(other)).ID);
				goto IL_00c9;
			__obf_state_19_7:
				((CActivityInfo)(this)).IsFinalBattle = ((((CActivityInfo)(other)).IsFinalBattle ? ((byte)1) : ((byte)0))) != 0;
				goto IL_00a7;
			__obf_state_19_10:
				{
					((RepeatedField<ActivityMemberInfoItem>)(activityMemberInfoList_)).Add((IEnumerable<ActivityMemberInfoItem>)(other.activityMemberInfoList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00c9:
				goto __obf_state_19_5;
			IL_0116:
				goto __obf_state_19_6;
			IL_00a7:
				goto __obf_state_19_1;
			IL_009c:
				goto __obf_state_19_10;
			IL_00f1:
				goto __obf_state_19_0;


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
					case 7:
						((CActivityInfo)(this)).ThisBatchBeginTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 9:
						((RepeatedField<ActivityMemberInfoItem>)(activityMemberInfoList_)).AddEntriesFrom(ref input, (FieldCodec<ActivityMemberInfoItem>)(_repeated_activityMemberInfoList_codec));
						break;
					case 12:
						num = ((num2 == (uint)8) ? 11 : 2);
						continue;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 1;
						continue;
					case 8:
						num = ((num2 != (uint)(40)) ? 13 : 14);
						continue;
					case 2:
						num = ((num2 == (uint)16) ? 7 : 3);
						continue;
					case 4:
						((CActivityInfo)(this)).ThisBatchEndTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 11:
						((CActivityInfo)(this)).ID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						((CActivityInfo)(this)).IsFinalBattle = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 13:
						if (num2 == (uint)ExprUtility.Multiply((204414885), (71198922)))
						{
							num = 9;
							continue;
						}
						goto IL_0091;
					case 10:
						num = ((num2 != (uint)32) ? 8 : 6);
						continue;
					case 14:
						((CActivityInfo)(this)).ShownTeamID = (Cfg.Teamname.TeamID)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					default:
						num = ((num2 <= (uint)(24)) ? 12 : 10);
						continue;
					case 3:
						{
							if (num2 == (uint)(24))
							{
								num = 4;
								continue;
							}
							goto IL_0091;
						}
						IL_0091:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}
