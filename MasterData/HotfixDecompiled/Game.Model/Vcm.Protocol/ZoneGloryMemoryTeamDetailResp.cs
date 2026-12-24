namespace Vcm.Protocol
{
	public sealed class ZoneGloryMemoryTeamDetailResp : IMessage<ZoneGloryMemoryTeamDetailResp>, IMessage, IEquatable<ZoneGloryMemoryTeamDetailResp>, IDeepCloneable<ZoneGloryMemoryTeamDetailResp>, IBufferMessage, IResp, IMsg
	{
		private static readonly MessageParser<ZoneGloryMemoryTeamDetailResp> _parser = new MessageParser<ZoneGloryMemoryTeamDetailResp>(() => new ZoneGloryMemoryTeamDetailResp());

		private UnknownFieldSet _unknownFields;

		public const int RetInfoFieldNumber = 1;

		private RetInfo retInfo_;

		public const int TeamIdFieldNumber = 2;

		private int teamId_;

		public const int UnlockedSlotCountFieldNumber = 3;

		private int unlockedSlotCount_;

		public const int TeamNameFieldNumber = 4;

		private string teamName_;

		public const int SlotCountFieldNumber = 5;

		private int slotCount_;

		public const int HasTempSlotFieldNumber = 6;

		private bool hasTempSlot_;

		public const int SlotListFieldNumber = 11;

		private static readonly FieldCodec<ZoneGloryMemorySlotDetailMsg> _repeated_slotList_codec = FieldCodec.ForMessage(((uint)90), (MessageParser<ZoneGloryMemorySlotDetailMsg>)(ZoneGloryMemorySlotDetailMsg.Parser));

		private readonly RepeatedField<ZoneGloryMemorySlotDetailMsg> slotList_;

		public const int BadgeDisplayListFieldNumber = 12;

		private static readonly FieldCodec<int> _repeated_badgeDisplayList_codec = FieldCodec.ForInt32(((uint)98));

		private readonly RepeatedField<int> badgeDisplayList_;

		public const int BadgeOwnedListFieldNumber = 13;

		private static readonly FieldCodec<int> _repeated_badgeOwnedList_codec = FieldCodec.ForInt32(((uint)106));

		private readonly RepeatedField<int> badgeOwnedList_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneGloryMemoryTeamDetailResp> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleGloryMemoryReflection.Descriptor)).MessageTypes[12];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneGloryMemoryTeamDetailResp.Descriptor;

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
		public int TeamId
		{
			get
			{
				return teamId_;
			}
			set
			{
				teamId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int UnlockedSlotCount
		{
			get
			{
				return unlockedSlotCount_;
			}
			set
			{
				unlockedSlotCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string TeamName
		{
			get
			{
				return teamName_;
			}
			set
			{
				teamName_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int SlotCount
		{
			get
			{
				return slotCount_;
			}
			set
			{
				slotCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool HasTempSlot
		{
			get
			{
				return hasTempSlot_;
			}
			set
			{
				hasTempSlot_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ZoneGloryMemorySlotDetailMsg> SlotList => slotList_;

		[DebuggerNonUserCode]
		public RepeatedField<int> BadgeDisplayList => badgeDisplayList_;

		[DebuggerNonUserCode]
		public RepeatedField<int> BadgeOwnedList => badgeOwnedList_;

		[DebuggerNonUserCode]
		public ZoneGloryMemoryTeamDetailResp()
		{
			teamName_ = "";
			slotList_ = new RepeatedField<ZoneGloryMemorySlotDetailMsg>();
			badgeDisplayList_ = new RepeatedField<int>();
			badgeOwnedList_ = new RepeatedField<int>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemoryTeamDetailResp(ZoneGloryMemoryTeamDetailResp other)
		{
			int num = 0;
			ZoneGloryMemoryTeamDetailResp zoneGloryMemoryTeamDetailResp2 = default;
			ZoneGloryMemoryTeamDetailResp zoneGloryMemoryTeamDetailResp = default;
			object obj = default;
			while (true)
			{
				ZoneGloryMemoryTeamDetailResp zoneGloryMemoryTeamDetailResp3;
				object obj2;
				switch (num)
				{
				case 1:
					zoneGloryMemoryTeamDetailResp3 = zoneGloryMemoryTeamDetailResp2;
					obj2 = null;
					goto IL_0060;
				case 3:
					zoneGloryMemoryTeamDetailResp3 = zoneGloryMemoryTeamDetailResp2;
					obj2 = ((RetInfo)(other.retInfo_)).Clone();
					goto IL_0060;
				default:
					this..ctor();
					if (other.retInfo_ == null)
					{
						zoneGloryMemoryTeamDetailResp2 = this;
						num = 1;
					}
					else
					{
						zoneGloryMemoryTeamDetailResp2 = this;
						num = 3;
					}
					break;
				case 2:
					{
						zoneGloryMemoryTeamDetailResp.retInfo_ = (RetInfo)obj;
						teamId_ = other.teamId_;
						unlockedSlotCount_ = other.unlockedSlotCount_;
						teamName_ = other.teamName_;
						slotCount_ = other.slotCount_;
						hasTempSlot_ = other.hasTempSlot_;
						slotList_ = ((RepeatedField<ZoneGloryMemorySlotDetailMsg>)(other.slotList_)).Clone();
						badgeDisplayList_ = ((RepeatedField<int>)(other.badgeDisplayList_)).Clone();
						badgeOwnedList_ = ((RepeatedField<int>)(other.badgeOwnedList_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_0060:
					obj = obj2;
					zoneGloryMemoryTeamDetailResp = zoneGloryMemoryTeamDetailResp3;
					num = 2;
					break;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemoryTeamDetailResp Clone()
		{
			return new ZoneGloryMemoryTeamDetailResp(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneGloryMemoryTeamDetailResp)(this)).Equals((ZoneGloryMemoryTeamDetailResp)(other as ZoneGloryMemoryTeamDetailResp));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneGloryMemoryTeamDetailResp other)
		{
			int num = ((other == null) ? 10 : 6);
			while (true)
			{
				switch (num)
				{
				case 17:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(0) != 0;
				case 19:
					num = ((!(((ZoneGloryMemoryTeamDetailResp)(this)).TeamName != ((ZoneGloryMemoryTeamDetailResp)(other)).TeamName)) ? 11 : 21);
					break;
				case 4:
					num = ((((ZoneGloryMemoryTeamDetailResp)(this)).TeamId == ((ZoneGloryMemoryTeamDetailResp)(other)).TeamId) ? 2 : 0);
					break;
				case 3:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 6:
					num = ((other == this) ? 7 : 15);
					break;
				case 15:
					num = ((!object.Equals(((ZoneGloryMemoryTeamDetailResp)(this)).RetInfo, ((ZoneGloryMemoryTeamDetailResp)(other)).RetInfo)) ? 14 : 4);
					break;
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 12:
					return (byte)(0) != 0;
				case 5:
					num = ((!((RepeatedField<int>)(badgeDisplayList_)).Equals((RepeatedField<int>)(other.badgeDisplayList_))) ? 12 : 18);
					break;
				case 9:
					num = ((((ZoneGloryMemoryTeamDetailResp)(this)).HasTempSlot == ((ZoneGloryMemoryTeamDetailResp)(other)).HasTempSlot) ? 20 : 1);
					break;
				case 0:
					return (byte)(0) != 0;
				case 7:
					return (byte)(1) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((((ZoneGloryMemoryTeamDetailResp)(this)).UnlockedSlotCount == ((ZoneGloryMemoryTeamDetailResp)(other)).UnlockedSlotCount) ? 19 : 17);
					break;
				case 14:
					return (byte)(0) != 0;
				case 20:
					num = (((RepeatedField<ZoneGloryMemorySlotDetailMsg>)(slotList_)).Equals((RepeatedField<ZoneGloryMemorySlotDetailMsg>)(other.slotList_)) ? 5 : 13);
					break;
				case 18:
					num = ((!((RepeatedField<int>)(badgeOwnedList_)).Equals((RepeatedField<int>)(other.badgeOwnedList_))) ? 3 : 16);
					break;
				case 21:
					return (byte)(0) != 0;
				case 11:
					num = ((((ZoneGloryMemoryTeamDetailResp)(this)).SlotCount == ((ZoneGloryMemoryTeamDetailResp)(other)).SlotCount) ? 9 : 8);
					break;
				case 16:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					num2 ^= ((ZoneGloryMemoryTeamDetailResp)(this)).RetInfo.GetHashCode();
					goto IL_0046;
				case 10:
					if (((ZoneGloryMemoryTeamDetailResp)(this)).TeamId != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0150;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (retInfo_ != null)
					{
						num = 6;
						continue;
					}
					goto IL_0046;
				case 5:
					num2 ^= ((ZoneGloryMemoryTeamDetailResp)(this)).HasTempSlot.GetHashCode();
					goto IL_01ec;
				case 8:
					if (((ZoneGloryMemoryTeamDetailResp)(this)).HasTempSlot)
					{
						num = 5;
						continue;
					}
					goto IL_01ec;
				case 12:
					num2 = ExprUtility.Xor((num2), (slotList_.GetHashCode()));
					num2 = ExprUtility.Xor((num2), (badgeDisplayList_.GetHashCode()));
					num2 = ExprUtility.Xor((num2), (badgeOwnedList_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 4:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 13:
					if (((ZoneGloryMemoryTeamDetailResp)(this)).TeamName.Length != 0)
					{
						num = 0;
						continue;
					}
					goto IL_01bc;
				case 3:
					num2 ^= ((ZoneGloryMemoryTeamDetailResp)(this)).SlotCount.GetHashCode();
					goto IL_01e1;
				case 11:
					if (((ZoneGloryMemoryTeamDetailResp)(this)).UnlockedSlotCount != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0233;
				case 0:
					num2 ^= ((ZoneGloryMemoryTeamDetailResp)(this)).TeamName.GetHashCode();
					goto IL_01bc;
				case 2:
					if (((ZoneGloryMemoryTeamDetailResp)(this)).SlotCount != 0)
					{
						num = 3;
						continue;
					}
					goto IL_01e1;
				case 9:
					num2 ^= ((ZoneGloryMemoryTeamDetailResp)(this)).TeamId.GetHashCode();
					goto IL_0150;
				case 1:
					{
						num2 ^= ((ZoneGloryMemoryTeamDetailResp)(this)).UnlockedSlotCount.GetHashCode();
						goto IL_0233;
					}
					IL_0233:
					num = 13;
					continue;
					IL_01e1:
					num = 8;
					continue;
					IL_01bc:
					num = 2;
					continue;
					IL_0046:
					num = 10;
					continue;
					IL_0150:
					num = 11;
					continue;
					IL_01ec:
					num = 12;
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
						goto __obf_state_908_default;
			__obf_state_908_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemoryTeamDetailResp)(this)).TeamId));
				goto IL_0232;
			__obf_state_908_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_908_11:
				if (((ZoneGloryMemoryTeamDetailResp)(this)).UnlockedSlotCount != 0)
				{
					goto __obf_state_908_8;
				}
				goto IL_01b1;
			__obf_state_908_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemoryTeamDetailResp)(this)).SlotCount));
				goto IL_0149;
			__obf_state_908_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneGloryMemoryTeamDetailResp)(this)).HasTempSlot ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0298;
			__obf_state_908_0:
				if (((ZoneGloryMemoryTeamDetailResp)(this)).SlotCount != 0)
				{
					goto __obf_state_908_3;
				}
				goto IL_0149;
			__obf_state_908_1:
				((RepeatedField<ZoneGloryMemorySlotDetailMsg>)(slotList_)).WriteTo(ref output, (FieldCodec<ZoneGloryMemorySlotDetailMsg>)(_repeated_slotList_codec));
				((RepeatedField<int>)(badgeDisplayList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_badgeDisplayList_codec));
				((RepeatedField<int>)(badgeOwnedList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_badgeOwnedList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_908_2;
				}
				return;
			__obf_state_908_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemoryTeamDetailResp)(this)).UnlockedSlotCount));
				goto IL_01b1;
			__obf_state_908_4:
				if (((ZoneGloryMemoryTeamDetailResp)(this)).HasTempSlot)
				{
					goto __obf_state_908_5;
				}
				goto IL_0298;
			__obf_state_908_default:
				if (retInfo_ != null)
				{
					goto __obf_state_908_12;
				}
				goto IL_0074;
			__obf_state_908_6:
				if (((ZoneGloryMemoryTeamDetailResp)(this)).TeamId != 0)
				{
					goto __obf_state_908_9;
				}
				goto IL_0232;
			__obf_state_908_13:
				if (((ZoneGloryMemoryTeamDetailResp)(this)).TeamName.Length != 0)
				{
					goto __obf_state_908_10;
				}
				goto IL_00cd;
			__obf_state_908_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ZoneGloryMemoryTeamDetailResp)(this)).TeamName));
				goto IL_00cd;
			__obf_state_908_12:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-201418147), (201418157)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneGloryMemoryTeamDetailResp)(this)).RetInfo));
					goto IL_0074;
				}
			IL_0149:
				goto __obf_state_908_4;
			IL_00cd:
				goto __obf_state_908_0;
			IL_0232:
				goto __obf_state_908_11;
			IL_0074:
				goto __obf_state_908_6;
			IL_01b1:
				goto __obf_state_908_13;
			IL_0298:
				goto __obf_state_908_1;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					if (retInfo_ != null)
					{
						num = 9;
						continue;
					}
					goto IL_0203;
				case 11:
					num2 = ExprUtility.Add((num2), (((RepeatedField<ZoneGloryMemorySlotDetailMsg>)(slotList_)).CalculateSize((FieldCodec<ZoneGloryMemorySlotDetailMsg>)(_repeated_slotList_codec))));
					num2 += ((RepeatedField<int>)(badgeDisplayList_)).CalculateSize((FieldCodec<int>)(_repeated_badgeDisplayList_codec));
					num2 = ExprUtility.Add((num2), (((RepeatedField<int>)(badgeOwnedList_)).CalculateSize((FieldCodec<int>)(_repeated_badgeOwnedList_codec))));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 7:
					num2 += 2;
					goto IL_017f;
				case 10:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneGloryMemoryTeamDetailResp)(this)).TeamId))));
					goto IL_01b3;
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneGloryMemoryTeamDetailResp)(this)).SlotCount))));
					goto IL_01e6;
				case 5:
					if (((ZoneGloryMemoryTeamDetailResp)(this)).TeamName.Length != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0056;
				case 13:
					if (((ZoneGloryMemoryTeamDetailResp)(this)).SlotCount != 0)
					{
						num = 2;
						continue;
					}
					goto IL_01e6;
				case 6:
					if (((ZoneGloryMemoryTeamDetailResp)(this)).TeamId != 0)
					{
						num = 10;
						continue;
					}
					goto IL_01b3;
				case 8:
					if (((ZoneGloryMemoryTeamDetailResp)(this)).HasTempSlot)
					{
						num = 7;
						continue;
					}
					goto IL_017f;
				case 12:
					if (((ZoneGloryMemoryTeamDetailResp)(this)).UnlockedSlotCount != 0)
					{
						num = 1;
						continue;
					}
					goto IL_020e;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((ZoneGloryMemoryTeamDetailResp)(this)).TeamName));
					goto IL_0056;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneGloryMemoryTeamDetailResp)(this)).UnlockedSlotCount));
					goto IL_020e;
				case 3:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 9:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneGloryMemoryTeamDetailResp)(this)).RetInfo))))));
						goto IL_0203;
					}
					IL_020e:
					num = 5;
					continue;
					IL_017f:
					num = 11;
					continue;
					IL_0203:
					num = 6;
					continue;
					IL_0056:
					num = 13;
					continue;
					IL_01e6:
					num = 8;
					continue;
					IL_01b3:
					num = 12;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneGloryMemoryTeamDetailResp other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_909_default;
			__obf_state_909_7:
				if (((ZoneGloryMemoryTeamDetailResp)(other)).TeamName.Length != 0)
				{
					goto __obf_state_909_5;
				}
				goto IL_0052;
			__obf_state_909_4:
				((RetInfo)(((ZoneGloryMemoryTeamDetailResp)(this)).RetInfo)).MergeFrom((RetInfo)(((ZoneGloryMemoryTeamDetailResp)(other)).RetInfo));
				goto IL_00bf;
			__obf_state_909_6:
				if (((ZoneGloryMemoryTeamDetailResp)(other)).TeamId != 0)
				{
					goto __obf_state_909_1;
				}
				goto IL_01f4;
			__obf_state_909_8:
				if (((ZoneGloryMemoryTeamDetailResp)(other)).UnlockedSlotCount != 0)
				{
					goto __obf_state_909_9;
				}
				goto IL_0138;
			__obf_state_909_5:
				((ZoneGloryMemoryTeamDetailResp)(this)).TeamName = (string)(((ZoneGloryMemoryTeamDetailResp)(other)).TeamName);
				goto IL_0052;
			__obf_state_909_12:
				((ZoneGloryMemoryTeamDetailResp)(this)).HasTempSlot = ((((ZoneGloryMemoryTeamDetailResp)(other)).HasTempSlot ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0106;
			__obf_state_909_14:
				if (((ZoneGloryMemoryTeamDetailResp)(other)).HasTempSlot)
				{
					goto __obf_state_909_12;
				}
				goto IL_0106;
			__obf_state_909_13:
				if (((ZoneGloryMemoryTeamDetailResp)(other)).SlotCount != 0)
				{
					goto __obf_state_909_10;
				}
				goto IL_0175;
			__obf_state_909_1:
				((ZoneGloryMemoryTeamDetailResp)(this)).TeamId = (((ZoneGloryMemoryTeamDetailResp)(other)).TeamId);
				goto IL_01f4;
			__obf_state_909_9:
				((ZoneGloryMemoryTeamDetailResp)(this)).UnlockedSlotCount = (((ZoneGloryMemoryTeamDetailResp)(other)).UnlockedSlotCount);
				goto IL_0138;
			__obf_state_909_10:
				((ZoneGloryMemoryTeamDetailResp)(this)).SlotCount = (((ZoneGloryMemoryTeamDetailResp)(other)).SlotCount);
				goto IL_0175;
			__obf_state_909_0:
				((ZoneGloryMemoryTeamDetailResp)(this)).RetInfo = (RetInfo)(new RetInfo());
				goto IL_00fb;
			__obf_state_909_11:
				if (retInfo_ == null)
				{
					goto __obf_state_909_0;
				}
				goto IL_00fb;
			__obf_state_909_default:
				if (other.retInfo_ != null)
				{
					goto __obf_state_909_11;
				}
				goto IL_00bf;
			__obf_state_909_3:
				{
					((RepeatedField<ZoneGloryMemorySlotDetailMsg>)(slotList_)).Add((IEnumerable<ZoneGloryMemorySlotDetailMsg>)(other.slotList_));
					((RepeatedField<int>)(badgeDisplayList_)).Add((IEnumerable<int>)(other.badgeDisplayList_));
					((RepeatedField<int>)(badgeOwnedList_)).Add((IEnumerable<int>)(other.badgeOwnedList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0052:
				goto __obf_state_909_13;
			IL_01f4:
				goto __obf_state_909_8;
			IL_00fb:
				goto __obf_state_909_4;
			IL_0175:
				goto __obf_state_909_14;
			IL_00bf:
				goto __obf_state_909_6;
			IL_0106:
				goto __obf_state_909_3;
			IL_0138:
				goto __obf_state_909_7;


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
				int num = 9;
				while (true)
				{
					switch (num)
					{
					case 4:
						if (num2 != (uint)104)
						{
							num = 6;
							continue;
						}
						goto IL_028e;
					case 12:
						num = ((num2 <= (uint)16) ? 24 : 11);
						continue;
					case 22:
						((ZoneGloryMemoryTeamDetailResp)(this)).UnlockedSlotCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 <= (uint)(40)) ? 12 : 13);
						continue;
					case 8:
						((RepeatedField<int>)(badgeOwnedList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_badgeOwnedList_codec));
						break;
					case 0:
						if (num2 != (uint)16)
						{
							goto IL_0312;
						}
						num = 16;
						continue;
					case 25:
						if (retInfo_ == null)
						{
							num = 18;
							continue;
						}
						goto IL_00e9;
					case 10:
						if (num2 == (uint)(40))
						{
							num = 19;
							continue;
						}
						goto IL_0312;
					case 21:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneGloryMemoryTeamDetailResp)(this)).RetInfo));
						break;
					case 26:
						num = ((num2 != (uint)(2107430259 ^ 0x7D9CD543)) ? 1 : 15);
						continue;
					case 7:
						((ZoneGloryMemoryTeamDetailResp)(this)).TeamName = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 19:
						((ZoneGloryMemoryTeamDetailResp)(this)).SlotCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						num = ((num2 != (uint)(24)) ? 2 : 22);
						continue;
					case 20:
						if (num2 == (uint)ExprUtility.Xor((537900291), (537900387)))
						{
							goto IL_01b6;
						}
						goto IL_0312;
					case 17:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 13:
						num = ((num2 <= (uint)(537900291 ^ 0x200FB563)) ? 26 : 23);
						continue;
					case 18:
						((ZoneGloryMemoryTeamDetailResp)(this)).RetInfo = (RetInfo)(new RetInfo());
						goto IL_00e9;
					case 6:
						if (num2 == (uint)106)
						{
							goto IL_028e;
						}
						goto IL_0312;
					case 3:
						((RepeatedField<int>)(badgeDisplayList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_badgeDisplayList_codec));
						break;
					case 1:
						num = ((num2 == (uint)90) ? 14 : 20);
						continue;
					case 9:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
							continue;
						}
						return;
					case 23:
						if (num2 != (uint)98)
						{
							num = 4;
							continue;
						}
						goto IL_01b6;
					case 14:
						((RepeatedField<ZoneGloryMemorySlotDetailMsg>)(slotList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneGloryMemorySlotDetailMsg>)(_repeated_slotList_codec));
						break;
					case 24:
						num = ((num2 == (uint)(10)) ? 25 : 0);
						continue;
					case 2:
						num = ((num2 != (uint)34) ? 10 : 7);
						continue;
					case 15:
						((ZoneGloryMemoryTeamDetailResp)(this)).HasTempSlot = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 16:
						{
							((ZoneGloryMemoryTeamDetailResp)(this)).TeamId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_028e:
						num = 8;
						continue;
						IL_00e9:
						num = 21;
						continue;
						IL_0312:
						num = 17;
						continue;
						IL_01b6:
						num = 3;
						continue;
					}
					break;
				}
			}
		}
	}
}
