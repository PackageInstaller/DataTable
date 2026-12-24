namespace Vcm.Protocol
{
	public sealed class ZoneGloryMemoryTeamBriefMsg : IMessage<ZoneGloryMemoryTeamBriefMsg>, IMessage, IEquatable<ZoneGloryMemoryTeamBriefMsg>, IDeepCloneable<ZoneGloryMemoryTeamBriefMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneGloryMemoryTeamBriefMsg> _parser = new MessageParser<ZoneGloryMemoryTeamBriefMsg>(() => new ZoneGloryMemoryTeamBriefMsg());

		private UnknownFieldSet _unknownFields;

		public const int TeamIdFieldNumber = 1;

		private int teamId_;

		public const int TeamNameFieldNumber = 2;

		private string teamName_ = "";

		public const int SlotCountFieldNumber = 3;

		private int slotCount_;

		public const int HasTempSlotFieldNumber = 4;

		private bool hasTempSlot_;

		public const int UnlockedSlotCountFieldNumber = 5;

		private int unlockedSlotCount_;

		public const int BadgeDisplayListFieldNumber = 11;

		private static readonly FieldCodec<int> _repeated_badgeDisplayList_codec = FieldCodec.ForInt32(((uint)90));

		private readonly RepeatedField<int> badgeDisplayList_ = new RepeatedField<int>();

		public const int BadgeOwnedListFieldNumber = 12;

		private static readonly FieldCodec<int> _repeated_badgeOwnedList_codec = FieldCodec.ForInt32(((uint)98));

		private readonly RepeatedField<int> badgeOwnedList_ = new RepeatedField<int>();

		public const int TeamListFieldNumber = 13;

		private static readonly FieldCodec<ZoneGloryMemorySlotBriefMsg> _repeated_teamList_codec = FieldCodec.ForMessage(((uint)106), (MessageParser<ZoneGloryMemorySlotBriefMsg>)(ZoneGloryMemorySlotBriefMsg.Parser));

		private readonly RepeatedField<ZoneGloryMemorySlotBriefMsg> teamList_ = new RepeatedField<ZoneGloryMemorySlotBriefMsg>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneGloryMemoryTeamBriefMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleGloryMemoryReflection.Descriptor)).MessageTypes[7];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneGloryMemoryTeamBriefMsg.Descriptor;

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
		public RepeatedField<int> BadgeDisplayList => badgeDisplayList_;

		[DebuggerNonUserCode]
		public RepeatedField<int> BadgeOwnedList => badgeOwnedList_;

		[DebuggerNonUserCode]
		public RepeatedField<ZoneGloryMemorySlotBriefMsg> TeamList => teamList_;

		[DebuggerNonUserCode]
		public ZoneGloryMemoryTeamBriefMsg()
		{
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemoryTeamBriefMsg(ZoneGloryMemoryTeamBriefMsg other)
			: this()
		{
			teamId_ = other.teamId_;
			teamName_ = other.teamName_;
			slotCount_ = other.slotCount_;
			hasTempSlot_ = other.hasTempSlot_;
			unlockedSlotCount_ = other.unlockedSlotCount_;
			badgeDisplayList_ = ((RepeatedField<int>)(other.badgeDisplayList_)).Clone();
			badgeOwnedList_ = ((RepeatedField<int>)(other.badgeOwnedList_)).Clone();
			teamList_ = ((RepeatedField<ZoneGloryMemorySlotBriefMsg>)(other.teamList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemoryTeamBriefMsg Clone()
		{
			return new ZoneGloryMemoryTeamBriefMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneGloryMemoryTeamBriefMsg)(this)).Equals((ZoneGloryMemoryTeamBriefMsg)(other as ZoneGloryMemoryTeamBriefMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneGloryMemoryTeamBriefMsg other)
		{
			int num = ((other == null) ? 0 : 4);
			while (true)
			{
				switch (num)
				{
				case 19:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 18:
					return (byte)(0) != 0;
				case 17:
					num = ((!((RepeatedField<int>)(badgeOwnedList_)).Equals((RepeatedField<int>)(other.badgeOwnedList_))) ? 6 : 15);
					break;
				case 8:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 10:
					return (byte)(0) != 0;
				case 6:
					return (byte)(0) != 0;
				case 16:
					num = ((((ZoneGloryMemoryTeamBriefMsg)(this)).SlotCount == ((ZoneGloryMemoryTeamBriefMsg)(other)).SlotCount) ? 12 : 18);
					break;
				case 13:
					return (byte)(1) != 0;
				case 1:
					num = ((((ZoneGloryMemoryTeamBriefMsg)(this)).UnlockedSlotCount == ((ZoneGloryMemoryTeamBriefMsg)(other)).UnlockedSlotCount) ? 5 : 8);
					break;
				case 15:
					num = (((RepeatedField<ZoneGloryMemorySlotBriefMsg>)(teamList_)).Equals((RepeatedField<ZoneGloryMemorySlotBriefMsg>)(other.teamList_)) ? 3 : 10);
					break;
				case 14:
					return (byte)(0) != 0;
				case 11:
					num = ((((ZoneGloryMemoryTeamBriefMsg)(this)).TeamId == ((ZoneGloryMemoryTeamBriefMsg)(other)).TeamId) ? 7 : 19);
					break;
				default:
					return (byte)(0) != 0;
				case 12:
					num = ((((ZoneGloryMemoryTeamBriefMsg)(this)).HasTempSlot == ((ZoneGloryMemoryTeamBriefMsg)(other)).HasTempSlot) ? 1 : 2);
					break;
				case 5:
					num = ((!((RepeatedField<int>)(badgeDisplayList_)).Equals((RepeatedField<int>)(other.badgeDisplayList_))) ? 9 : 17);
					break;
				case 7:
					num = ((!(((ZoneGloryMemoryTeamBriefMsg)(this)).TeamName != ((ZoneGloryMemoryTeamBriefMsg)(other)).TeamName)) ? 16 : 14);
					break;
				case 4:
					num = ((other == this) ? 13 : 11);
					break;
				case 3:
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
				case 8:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 10:
					if (((ZoneGloryMemoryTeamBriefMsg)(this)).SlotCount != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0061;
				default:
					num2 = 1;
					if (((ZoneGloryMemoryTeamBriefMsg)(this)).TeamId != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0129;
				case 0:
					if (((ZoneGloryMemoryTeamBriefMsg)(this)).HasTempSlot)
					{
						num = 2;
						continue;
					}
					goto IL_0188;
				case 9:
					num2 ^= ((ZoneGloryMemoryTeamBriefMsg)(this)).UnlockedSlotCount.GetHashCode();
					goto IL_0059;
				case 1:
					num2 ^= badgeDisplayList_.GetHashCode();
					num2 ^= badgeOwnedList_.GetHashCode();
					num2 ^= teamList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 8;
						continue;
					}
					break;
				case 4:
					num2 ^= ((ZoneGloryMemoryTeamBriefMsg)(this)).SlotCount.GetHashCode();
					goto IL_0061;
				case 11:
					num2 ^= ((ZoneGloryMemoryTeamBriefMsg)(this)).TeamId.GetHashCode();
					goto IL_0129;
				case 2:
					num2 ^= ((ZoneGloryMemoryTeamBriefMsg)(this)).HasTempSlot.GetHashCode();
					goto IL_0188;
				case 3:
					num2 ^= ((ZoneGloryMemoryTeamBriefMsg)(this)).TeamName.GetHashCode();
					goto IL_003e;
				case 6:
					if (((ZoneGloryMemoryTeamBriefMsg)(this)).UnlockedSlotCount != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0059;
				case 5:
					{
						if (((ZoneGloryMemoryTeamBriefMsg)(this)).TeamName.Length != 0)
						{
							num = 3;
							continue;
						}
						goto IL_003e;
					}
					IL_0061:
					num = 0;
					continue;
					IL_0129:
					num = 5;
					continue;
					IL_003e:
					num = 10;
					continue;
					IL_0059:
					num = 1;
					continue;
					IL_0188:
					num = 6;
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
						goto __obf_state_898_default;
			__obf_state_898_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((ZoneGloryMemoryTeamBriefMsg)(this)).TeamName));
				goto IL_0203;
			__obf_state_898_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_898_5:
				if (((ZoneGloryMemoryTeamBriefMsg)(this)).SlotCount != 0)
				{
					goto __obf_state_898_11;
				}
				goto IL_0082;
			__obf_state_898_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneGloryMemoryTeamBriefMsg)(this)).HasTempSlot ? ((byte)1) : ((byte)0))) != 0);
				goto IL_024a;
			__obf_state_898_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemoryTeamBriefMsg)(this)).SlotCount));
				goto IL_0082;
			__obf_state_898_default:
				if (((ZoneGloryMemoryTeamBriefMsg)(this)).TeamId != 0)
				{
					goto __obf_state_898_6;
				}
				goto IL_011c;
			__obf_state_898_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemoryTeamBriefMsg)(this)).TeamId));
				goto IL_011c;
			__obf_state_898_8:
				if (((ZoneGloryMemoryTeamBriefMsg)(this)).HasTempSlot)
				{
					goto __obf_state_898_4;
				}
				goto IL_024a;
			__obf_state_898_3:
				((RepeatedField<int>)(badgeDisplayList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_badgeDisplayList_codec));
				((RepeatedField<int>)(badgeOwnedList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_badgeOwnedList_codec));
				((RepeatedField<ZoneGloryMemorySlotBriefMsg>)(teamList_)).WriteTo(ref output, (FieldCodec<ZoneGloryMemorySlotBriefMsg>)(_repeated_teamList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_898_1;
				}
				return;
			__obf_state_898_0:
				if (((ZoneGloryMemoryTeamBriefMsg)(this)).UnlockedSlotCount != 0)
				{
					goto __obf_state_898_9;
				}
				goto IL_013d;
			__obf_state_898_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemoryTeamBriefMsg)(this)).UnlockedSlotCount));
				goto IL_013d;
			__obf_state_898_2:
				{
					if (((ZoneGloryMemoryTeamBriefMsg)(this)).TeamName.Length != 0)
					{
						goto __obf_state_898_10;
					}
					goto IL_0203;
				}
			IL_0203:
				goto __obf_state_898_5;
			IL_013d:
				goto __obf_state_898_3;
			IL_0082:
				goto __obf_state_898_8;
			IL_011c:
				goto __obf_state_898_2;
			IL_024a:
				goto __obf_state_898_0;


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
				case 5:
					num2 = ExprUtility.Add((num2), (((RepeatedField<int>)(badgeDisplayList_)).CalculateSize((FieldCodec<int>)(_repeated_badgeDisplayList_codec))));
					num2 += ((RepeatedField<int>)(badgeOwnedList_)).CalculateSize((FieldCodec<int>)(_repeated_badgeOwnedList_codec));
					num2 += ((RepeatedField<ZoneGloryMemorySlotBriefMsg>)(teamList_)).CalculateSize((FieldCodec<ZoneGloryMemorySlotBriefMsg>)(_repeated_teamList_codec));
					if (_unknownFields != null)
					{
						num = 10;
						continue;
					}
					break;
				case 7:
					if (((ZoneGloryMemoryTeamBriefMsg)(this)).SlotCount != 0)
					{
						num = 3;
						continue;
					}
					goto IL_011a;
				case 2:
					if (((ZoneGloryMemoryTeamBriefMsg)(this)).HasTempSlot)
					{
						num = 9;
						continue;
					}
					goto IL_0258;
				case 11:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneGloryMemoryTeamBriefMsg)(this)).UnlockedSlotCount))));
					goto IL_019e;
				case 8:
					if (((ZoneGloryMemoryTeamBriefMsg)(this)).UnlockedSlotCount != 0)
					{
						num = 11;
						continue;
					}
					goto IL_019e;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneGloryMemoryTeamBriefMsg)(this)).SlotCount));
					goto IL_011a;
				case 10:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 9:
					num2 = ExprUtility.Add((num2), (2));
					goto IL_0258;
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneGloryMemoryTeamBriefMsg)(this)).TeamId));
					goto IL_0193;
				case 6:
					if (((ZoneGloryMemoryTeamBriefMsg)(this)).TeamName.Length != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0125;
				case 4:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((ZoneGloryMemoryTeamBriefMsg)(this)).TeamName))));
					goto IL_0125;
				default:
					{
						num2 = 0;
						if (((ZoneGloryMemoryTeamBriefMsg)(this)).TeamId != 0)
						{
							num = 0;
							continue;
						}
						goto IL_0193;
					}
					IL_0258:
					num = 8;
					continue;
					IL_0125:
					num = 7;
					continue;
					IL_0193:
					num = 6;
					continue;
					IL_019e:
					num = 5;
					continue;
					IL_011a:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneGloryMemoryTeamBriefMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_899_default;
			__obf_state_899_1:
				((ZoneGloryMemoryTeamBriefMsg)(this)).UnlockedSlotCount = (((ZoneGloryMemoryTeamBriefMsg)(other)).UnlockedSlotCount);
				goto IL_00e3;
			__obf_state_899_6:
				if (((ZoneGloryMemoryTeamBriefMsg)(other)).UnlockedSlotCount != 0)
				{
					goto __obf_state_899_1;
				}
				goto IL_00e3;
			__obf_state_899_4:
				if (((ZoneGloryMemoryTeamBriefMsg)(other)).SlotCount != 0)
				{
					goto __obf_state_899_10;
				}
				goto IL_012b;
			__obf_state_899_5:
				if (((ZoneGloryMemoryTeamBriefMsg)(other)).TeamName.Length != 0)
				{
					goto __obf_state_899_7;
				}
				goto IL_007c;
			__obf_state_899_10:
				((ZoneGloryMemoryTeamBriefMsg)(this)).SlotCount = (((ZoneGloryMemoryTeamBriefMsg)(other)).SlotCount);
				goto IL_012b;
			__obf_state_899_2:
				((ZoneGloryMemoryTeamBriefMsg)(this)).HasTempSlot = ((((ZoneGloryMemoryTeamBriefMsg)(other)).HasTempSlot ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0136;
			__obf_state_899_0:
				if (((ZoneGloryMemoryTeamBriefMsg)(other)).HasTempSlot)
				{
					goto __obf_state_899_2;
				}
				goto IL_0136;
			__obf_state_899_9:
				((ZoneGloryMemoryTeamBriefMsg)(this)).TeamId = (((ZoneGloryMemoryTeamBriefMsg)(other)).TeamId);
				goto IL_00d8;
			__obf_state_899_7:
				((ZoneGloryMemoryTeamBriefMsg)(this)).TeamName = (string)(((ZoneGloryMemoryTeamBriefMsg)(other)).TeamName);
				goto IL_007c;
			__obf_state_899_default:
				if (((ZoneGloryMemoryTeamBriefMsg)(other)).TeamId != 0)
				{
					goto __obf_state_899_9;
				}
				goto IL_00d8;
			__obf_state_899_3:
				{
					((RepeatedField<int>)(badgeDisplayList_)).Add((IEnumerable<int>)(other.badgeDisplayList_));
					((RepeatedField<int>)(badgeOwnedList_)).Add((IEnumerable<int>)(other.badgeOwnedList_));
					((RepeatedField<ZoneGloryMemorySlotBriefMsg>)(teamList_)).Add((IEnumerable<ZoneGloryMemorySlotBriefMsg>)(other.teamList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_012b:
				goto __obf_state_899_0;
			IL_00d8:
				goto __obf_state_899_5;
			IL_0136:
				goto __obf_state_899_6;
			IL_00e3:
				goto __obf_state_899_3;
			IL_007c:
				goto __obf_state_899_4;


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
				int num = 10;
				while (true)
				{
					switch (num)
					{
					case 21:
						if (num2 != (uint)(88))
						{
							num = 11;
							continue;
						}
						goto IL_01f7;
					case 4:
						num = ((num2 <= (uint)18) ? 15 : 5);
						continue;
					case 14:
						num = ((num2 == (uint)32) ? 1 : 6);
						continue;
					case 17:
						((ZoneGloryMemoryTeamBriefMsg)(this)).UnlockedSlotCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 19:
						((ZoneGloryMemoryTeamBriefMsg)(this)).TeamId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						if (num2 != (uint)90)
						{
							goto IL_01df;
						}
						goto IL_01f7;
					case 18:
						((RepeatedField<int>)(badgeDisplayList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_badgeDisplayList_codec));
						break;
					case 22:
						if (num2 != (uint)18)
						{
							goto IL_01df;
						}
						num = 0;
						continue;
					case 5:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 14 : 2);
						continue;
					case 16:
						if (num2 != (uint)106)
						{
							goto IL_01df;
						}
						num = 3;
						continue;
					case 9:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 15:
						num = ((num2 != (uint)8) ? 22 : 19);
						continue;
					case 1:
						((ZoneGloryMemoryTeamBriefMsg)(this)).HasTempSlot = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 3:
						((RepeatedField<ZoneGloryMemorySlotBriefMsg>)(teamList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneGloryMemorySlotBriefMsg>)(_repeated_teamList_codec));
						break;
					case 20:
						if (num2 != (uint)(537900291 ^ 0x200FB563))
						{
							num = 13;
							continue;
						}
						goto IL_0325;
					case 2:
						((ZoneGloryMemoryTeamBriefMsg)(this)).SlotCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 <= (uint)(40)) ? 4 : 12);
						continue;
					case 7:
						((RepeatedField<int>)(badgeOwnedList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_badgeOwnedList_codec));
						break;
					case 12:
						num = ((num2 <= (uint)90) ? 21 : 20);
						continue;
					case 10:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 8;
						continue;
					case 0:
						((ZoneGloryMemoryTeamBriefMsg)(this)).TeamName = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 13:
						if (num2 != (uint)98)
						{
							num = 16;
							continue;
						}
						goto IL_0325;
					case 6:
						{
							if (num2 == (uint)ExprUtility.Add((878968331), (-878968291)))
							{
								num = 17;
								continue;
							}
							goto IL_01df;
						}
						IL_01f7:
						num = 18;
						continue;
						IL_01df:
						num = 9;
						continue;
						IL_0325:
						num = 7;
						continue;
					}
					break;
				}
			}
		}
	}
}
