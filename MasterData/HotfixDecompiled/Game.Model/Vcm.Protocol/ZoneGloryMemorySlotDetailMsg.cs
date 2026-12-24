namespace Vcm.Protocol
{
	public sealed class ZoneGloryMemorySlotDetailMsg : IMessage<ZoneGloryMemorySlotDetailMsg>, IMessage, IEquatable<ZoneGloryMemorySlotDetailMsg>, IDeepCloneable<ZoneGloryMemorySlotDetailMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneGloryMemorySlotDetailMsg> _parser = new MessageParser<ZoneGloryMemorySlotDetailMsg>(() => new ZoneGloryMemorySlotDetailMsg());

		private UnknownFieldSet _unknownFields;

		public const int ThirdKeyFieldNumber = 1;

		private int thirdKey_;

		public const int IsTempSlotFieldNumber = 3;

		private bool isTempSlot_;

		public const int PointFieldNumber = 4;

		private int point_;

		public const int GradeFieldNumber = 5;

		private int grade_;

		public const int SettleTimeFieldNumber = 6;

		private long settleTime_;

		public const int CellBoxFieldNumber = 7;

		private CellBoxTeamInfo cellBox_;

		public const int ShowPositionFieldNumber = 8;

		private int showPosition_;

		public const int FansFieldNumber = 9;

		private int fans_;

		public const int ScriptIdFieldNumber = 10;

		private int scriptId_;

		public const int MembersFieldNumber = 13;

		private static readonly FieldCodec<ZoneGloryMemorySlotMemberDetailMsg> _repeated_members_codec = FieldCodec.ForMessage(((uint)106), (MessageParser<ZoneGloryMemorySlotMemberDetailMsg>)(ZoneGloryMemorySlotMemberDetailMsg.Parser));

		private readonly RepeatedField<ZoneGloryMemorySlotMemberDetailMsg> members_;

		public const int TagListFieldNumber = 14;

		private static readonly FieldCodec<string> _repeated_tagList_codec = FieldCodec.ForString(((uint)(114)));

		private readonly RepeatedField<string> tagList_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneGloryMemorySlotDetailMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleGloryMemoryReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1698596379), (-1555418321))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneGloryMemorySlotDetailMsg.Descriptor;

		[DebuggerNonUserCode]
		public int ThirdKey
		{
			get
			{
				return thirdKey_;
			}
			set
			{
				thirdKey_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool IsTempSlot
		{
			get
			{
				return isTempSlot_;
			}
			set
			{
				isTempSlot_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Point
		{
			get
			{
				return point_;
			}
			set
			{
				point_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Grade
		{
			get
			{
				return grade_;
			}
			set
			{
				grade_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long SettleTime
		{
			get
			{
				return settleTime_;
			}
			set
			{
				settleTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CellBoxTeamInfo CellBox
		{
			get
			{
				return cellBox_;
			}
			set
			{
				cellBox_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ShowPosition
		{
			get
			{
				return showPosition_;
			}
			set
			{
				showPosition_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Fans
		{
			get
			{
				return fans_;
			}
			set
			{
				fans_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ScriptId
		{
			get
			{
				return scriptId_;
			}
			set
			{
				scriptId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<ZoneGloryMemorySlotMemberDetailMsg> Members => members_;

		[DebuggerNonUserCode]
		public RepeatedField<string> TagList => tagList_;

		[DebuggerNonUserCode]
		public ZoneGloryMemorySlotDetailMsg()
		{
			members_ = new RepeatedField<ZoneGloryMemorySlotMemberDetailMsg>();
			tagList_ = new RepeatedField<string>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemorySlotDetailMsg(ZoneGloryMemorySlotDetailMsg other)
		{
			int num = 1;
			ZoneGloryMemorySlotDetailMsg zoneGloryMemorySlotDetailMsg3 = default;
			ZoneGloryMemorySlotDetailMsg zoneGloryMemorySlotDetailMsg = default;
			object obj = default;
			while (true)
			{
				ZoneGloryMemorySlotDetailMsg zoneGloryMemorySlotDetailMsg2;
				object obj2;
				switch (num)
				{
				case 2:
					zoneGloryMemorySlotDetailMsg2 = zoneGloryMemorySlotDetailMsg3;
					obj2 = null;
					goto IL_00a5;
				case 0:
					zoneGloryMemorySlotDetailMsg2 = zoneGloryMemorySlotDetailMsg3;
					obj2 = ((CellBoxTeamInfo)(other.cellBox_)).Clone();
					goto IL_00a5;
				case 3:
					{
						zoneGloryMemorySlotDetailMsg.cellBox_ = (CellBoxTeamInfo)obj;
						showPosition_ = other.showPosition_;
						fans_ = other.fans_;
						scriptId_ = other.scriptId_;
						members_ = ((RepeatedField<ZoneGloryMemorySlotMemberDetailMsg>)(other.members_)).Clone();
						tagList_ = ((RepeatedField<string>)(other.tagList_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00a5:
					obj = obj2;
					zoneGloryMemorySlotDetailMsg = zoneGloryMemorySlotDetailMsg2;
					num = 3;
					continue;
				}
				this..ctor();
				thirdKey_ = other.thirdKey_;
				isTempSlot_ = other.isTempSlot_;
				point_ = other.point_;
				grade_ = other.grade_;
				settleTime_ = other.settleTime_;
				if (other.cellBox_ == null)
				{
					zoneGloryMemorySlotDetailMsg3 = this;
					num = 2;
				}
				else
				{
					zoneGloryMemorySlotDetailMsg3 = this;
					num = 0;
				}
			}
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemorySlotDetailMsg Clone()
		{
			return new ZoneGloryMemorySlotDetailMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneGloryMemorySlotDetailMsg)(this)).Equals((ZoneGloryMemorySlotDetailMsg)(other as ZoneGloryMemorySlotDetailMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneGloryMemorySlotDetailMsg other)
		{
			int num = ((other != null) ? 20 : 23);
			while (true)
			{
				switch (num)
				{
				case 12:
					return (byte)(1) != 0;
				case 24:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 20:
					num = ((other != this) ? 25 : 12);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = (object.Equals(((ZoneGloryMemorySlotDetailMsg)(this)).CellBox, ((ZoneGloryMemorySlotDetailMsg)(other)).CellBox) ? 18 : 8);
					break;
				case 15:
					num = (((RepeatedField<string>)(tagList_)).Equals((RepeatedField<string>)(other.tagList_)) ? 17 : 11);
					break;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					num = ((((ZoneGloryMemorySlotDetailMsg)(this)).Fans != ((ZoneGloryMemorySlotDetailMsg)(other)).Fans) ? 14 : 22);
					break;
				case 1:
					return (byte)(0) != 0;
				case 16:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 13:
					num = ((((ZoneGloryMemorySlotDetailMsg)(this)).IsTempSlot != ((ZoneGloryMemorySlotDetailMsg)(other)).IsTempSlot) ? 3 : 6);
					break;
				case 25:
					num = ((((ZoneGloryMemorySlotDetailMsg)(this)).ThirdKey == ((ZoneGloryMemorySlotDetailMsg)(other)).ThirdKey) ? 13 : 7);
					break;
				case 21:
					return (byte)(0) != 0;
				case 6:
					num = ((((ZoneGloryMemorySlotDetailMsg)(this)).Point == ((ZoneGloryMemorySlotDetailMsg)(other)).Point) ? 19 : 1);
					break;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 22:
					num = ((((ZoneGloryMemorySlotDetailMsg)(this)).ScriptId != ((ZoneGloryMemorySlotDetailMsg)(other)).ScriptId) ? 10 : 5);
					break;
				case 19:
					num = ((((ZoneGloryMemorySlotDetailMsg)(this)).Grade == ((ZoneGloryMemorySlotDetailMsg)(other)).Grade) ? 4 : 16);
					break;
				case 5:
					num = (((RepeatedField<ZoneGloryMemorySlotMemberDetailMsg>)(members_)).Equals((RepeatedField<ZoneGloryMemorySlotMemberDetailMsg>)(other.members_)) ? 15 : 21);
					break;
				case 11:
					return (byte)(0) != 0;
				case 18:
					num = ((((ZoneGloryMemorySlotDetailMsg)(this)).ShowPosition == ((ZoneGloryMemorySlotDetailMsg)(other)).ShowPosition) ? 9 : 24);
					break;
				case 4:
					num = ((((ZoneGloryMemorySlotDetailMsg)(this)).SettleTime != ((ZoneGloryMemorySlotDetailMsg)(other)).SettleTime) ? 0 : 2);
					break;
				case 7:
					return (byte)(0) != 0;
				case 14:
					return (byte)(0) != 0;
				case 17:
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
				case 0:
					num2 ^= ((ZoneGloryMemorySlotDetailMsg)(this)).Fans.GetHashCode();
					goto IL_00b7;
				case 15:
					if (((ZoneGloryMemorySlotDetailMsg)(this)).IsTempSlot)
					{
						num = 13;
						continue;
					}
					goto IL_02e5;
				case 13:
					num2 ^= ((ZoneGloryMemorySlotDetailMsg)(this)).IsTempSlot.GetHashCode();
					goto IL_02e5;
				case 17:
					if (((ZoneGloryMemorySlotDetailMsg)(this)).SettleTime != 0L)
					{
						num = 3;
						continue;
					}
					goto IL_0229;
				case 3:
					num2 = ExprUtility.Xor((num2), (((ZoneGloryMemorySlotDetailMsg)(this)).SettleTime.GetHashCode()));
					goto IL_0229;
				case 18:
					num2 ^= ((ZoneGloryMemorySlotDetailMsg)(this)).ScriptId.GetHashCode();
					goto IL_021d;
				case 9:
					if (((ZoneGloryMemorySlotDetailMsg)(this)).ScriptId != 0)
					{
						num = 18;
						continue;
					}
					goto IL_021d;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneGloryMemorySlotDetailMsg)(this)).ThirdKey != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0261;
				case 4:
					if (((ZoneGloryMemorySlotDetailMsg)(this)).Fans != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00b7;
				case 19:
					num2 ^= ((ZoneGloryMemorySlotDetailMsg)(this)).ShowPosition.GetHashCode();
					goto IL_0211;
				case 16:
					if (cellBox_ != null)
					{
						num = 12;
						continue;
					}
					goto IL_01ae;
				case 2:
					num2 ^= ((ZoneGloryMemorySlotDetailMsg)(this)).ThirdKey.GetHashCode();
					goto IL_0261;
				case 10:
					num2 = ExprUtility.Xor((num2), (((ZoneGloryMemorySlotDetailMsg)(this)).Grade.GetHashCode()));
					goto IL_0315;
				case 6:
					num2 ^= members_.GetHashCode();
					num2 ^= tagList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 8:
					num2 = ExprUtility.Xor((num2), (((ZoneGloryMemorySlotDetailMsg)(this)).Point.GetHashCode()));
					goto IL_02fd;
				case 11:
					if (((ZoneGloryMemorySlotDetailMsg)(this)).Grade != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0315;
				case 12:
					num2 ^= ((ZoneGloryMemorySlotDetailMsg)(this)).CellBox.GetHashCode();
					goto IL_01ae;
				case 1:
					if (((ZoneGloryMemorySlotDetailMsg)(this)).ShowPosition != 0)
					{
						num = 19;
						continue;
					}
					goto IL_0211;
				case 14:
					if (((ZoneGloryMemorySlotDetailMsg)(this)).Point != 0)
					{
						num = 8;
						continue;
					}
					goto IL_02fd;
				case 5:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_02fd:
					num = 11;
					continue;
					IL_0229:
					num = 16;
					continue;
					IL_0315:
					num = 17;
					continue;
					IL_01ae:
					num = 1;
					continue;
					IL_0211:
					num = 4;
					continue;
					IL_00b7:
					num = 9;
					continue;
					IL_0261:
					num = 15;
					continue;
					IL_02e5:
					num = 14;
					continue;
					IL_021d:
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
						goto __obf_state_906_default;
			__obf_state_906_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemorySlotDetailMsg)(this)).ScriptId));
				goto IL_02b8;
			__obf_state_906_11:
				if (cellBox_ != null)
				{
					goto __obf_state_906_2;
				}
				goto IL_028c;
			__obf_state_906_6:
				if (((ZoneGloryMemorySlotDetailMsg)(this)).ShowPosition != 0)
				{
					goto __obf_state_906_10;
				}
				goto IL_024a;
			__obf_state_906_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemorySlotDetailMsg)(this)).ShowPosition));
				goto IL_024a;
			__obf_state_906_0:
				if (((ZoneGloryMemorySlotDetailMsg)(this)).SettleTime != 0L)
				{
					goto __obf_state_906_16;
				}
				goto IL_00da;
			__obf_state_906_12:
				((RepeatedField<ZoneGloryMemorySlotMemberDetailMsg>)(members_)).WriteTo(ref output, (FieldCodec<ZoneGloryMemorySlotMemberDetailMsg>)(_repeated_members_codec));
				((RepeatedField<string>)(tagList_)).WriteTo(ref output, (FieldCodec<string>)(_repeated_tagList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_906_5;
				}
				return;
			__obf_state_906_8:
				if (((ZoneGloryMemorySlotDetailMsg)(this)).Fans != 0)
				{
					goto __obf_state_906_4;
				}
				goto IL_01ad;
			__obf_state_906_15:
				if (((ZoneGloryMemorySlotDetailMsg)(this)).IsTempSlot)
				{
					goto __obf_state_906_18;
				}
				goto IL_02ad;
			__obf_state_906_1:
				if (((ZoneGloryMemorySlotDetailMsg)(this)).Grade != 0)
				{
					goto __obf_state_906_3;
				}
				goto IL_026b;
			__obf_state_906_18:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((ZoneGloryMemorySlotDetailMsg)(this)).IsTempSlot ? ((byte)1) : ((byte)0))) != 0);
				goto IL_02ad;
			__obf_state_906_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemorySlotDetailMsg)(this)).ThirdKey));
				goto IL_0260;
			__obf_state_906_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemorySlotDetailMsg)(this)).Grade));
				goto IL_026b;
			__obf_state_906_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_906_17:
				if (((ZoneGloryMemorySlotDetailMsg)(this)).Point != 0)
				{
					goto __obf_state_906_19;
				}
				goto IL_00ba;
			__obf_state_906_19:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemorySlotDetailMsg)(this)).Point));
				goto IL_00ba;
			__obf_state_906_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(58))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((ZoneGloryMemorySlotDetailMsg)(this)).CellBox));
				goto IL_028c;
			__obf_state_906_9:
				if (((ZoneGloryMemorySlotDetailMsg)(this)).ScriptId != 0)
				{
					goto __obf_state_906_14;
				}
				goto IL_02b8;
			__obf_state_906_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((ZoneGloryMemorySlotDetailMsg)(this)).SettleTime));
				goto IL_00da;
			__obf_state_906_default:
				if (((ZoneGloryMemorySlotDetailMsg)(this)).ThirdKey != 0)
				{
					goto __obf_state_906_13;
				}
				goto IL_0260;
			__obf_state_906_4:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemorySlotDetailMsg)(this)).Fans));
					goto IL_01ad;
				}
			IL_00da:
				goto __obf_state_906_11;
			IL_00ba:
				goto __obf_state_906_1;
			IL_0260:
				goto __obf_state_906_15;
			IL_026b:
				goto __obf_state_906_0;
			IL_024a:
				goto __obf_state_906_8;
			IL_02ad:
				goto __obf_state_906_17;
			IL_01ad:
				goto __obf_state_906_9;
			IL_02b8:
				goto __obf_state_906_12;
			IL_028c:
				goto __obf_state_906_6;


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
				case 18:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneGloryMemorySlotDetailMsg)(this)).Point));
					goto IL_00ce;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneGloryMemorySlotDetailMsg)(this)).Fans));
					goto IL_013e;
				case 13:
					num2 += 2;
					goto IL_0215;
				case 5:
					if (((ZoneGloryMemorySlotDetailMsg)(this)).ScriptId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0271;
				case 16:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneGloryMemorySlotDetailMsg)(this)).ThirdKey))))));
					goto IL_027c;
				case 11:
					if (((ZoneGloryMemorySlotDetailMsg)(this)).ShowPosition != 0)
					{
						num = 19;
						continue;
					}
					goto IL_0302;
				case 0:
					if (((ZoneGloryMemorySlotDetailMsg)(this)).Fans != 0)
					{
						num = 6;
						continue;
					}
					goto IL_013e;
				case 1:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 8:
					if (((ZoneGloryMemorySlotDetailMsg)(this)).SettleTime != 0L)
					{
						num = 10;
						continue;
					}
					goto IL_0266;
				default:
					num2 = 0;
					if (((ZoneGloryMemorySlotDetailMsg)(this)).ThirdKey != 0)
					{
						num = 16;
						continue;
					}
					goto IL_027c;
				case 2:
					if (((ZoneGloryMemorySlotDetailMsg)(this)).IsTempSlot)
					{
						num = 13;
						continue;
					}
					goto IL_0215;
				case 9:
					num2 = ExprUtility.Add((num2), (((RepeatedField<ZoneGloryMemorySlotMemberDetailMsg>)(members_)).CalculateSize((FieldCodec<ZoneGloryMemorySlotMemberDetailMsg>)(_repeated_members_codec))));
					num2 += ((RepeatedField<string>)(tagList_)).CalculateSize((FieldCodec<string>)(_repeated_tagList_codec));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneGloryMemorySlotDetailMsg)(this)).ScriptId));
					goto IL_0271;
				case 12:
					if (cellBox_ != null)
					{
						num = 14;
						continue;
					}
					goto IL_0069;
				case 19:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneGloryMemorySlotDetailMsg)(this)).ShowPosition));
					goto IL_0302;
				case 14:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeMessageSize((IMessage)(((ZoneGloryMemorySlotDetailMsg)(this)).CellBox))));
					goto IL_0069;
				case 15:
					if (((ZoneGloryMemorySlotDetailMsg)(this)).Grade != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0149;
				case 7:
					if (((ZoneGloryMemorySlotDetailMsg)(this)).Point != 0)
					{
						num = 18;
						continue;
					}
					goto IL_00ce;
				case 3:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneGloryMemorySlotDetailMsg)(this)).Grade))));
					goto IL_0149;
				case 10:
					{
						num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt64Size((((ZoneGloryMemorySlotDetailMsg)(this)).SettleTime))));
						goto IL_0266;
					}
					IL_027c:
					num = 2;
					continue;
					IL_0149:
					num = 8;
					continue;
					IL_00ce:
					num = 15;
					continue;
					IL_0069:
					num = 11;
					continue;
					IL_0271:
					num = 9;
					continue;
					IL_0215:
					num = 7;
					continue;
					IL_0266:
					num = 12;
					continue;
					IL_013e:
					num = 5;
					continue;
					IL_0302:
					num = 0;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneGloryMemorySlotDetailMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_907_default;
			__obf_state_907_17:
				if (cellBox_ == null)
				{
					goto __obf_state_907_6;
				}
				goto IL_026c;
			__obf_state_907_14:
				((ZoneGloryMemorySlotDetailMsg)(this)).ScriptId = (((ZoneGloryMemorySlotDetailMsg)(other)).ScriptId);
				goto IL_019d;
			__obf_state_907_1:
				((ZoneGloryMemorySlotDetailMsg)(this)).ThirdKey = (((ZoneGloryMemorySlotDetailMsg)(other)).ThirdKey);
				goto IL_0261;
			__obf_state_907_11:
				if (((ZoneGloryMemorySlotDetailMsg)(other)).Point != 0)
				{
					goto __obf_state_907_2;
				}
				goto IL_01ba;
			__obf_state_907_3:
				((CellBoxTeamInfo)(((ZoneGloryMemorySlotDetailMsg)(this)).CellBox)).MergeFrom((CellBoxTeamInfo)(((ZoneGloryMemorySlotDetailMsg)(other)).CellBox));
				goto IL_01d7;
			__obf_state_907_9:
				((ZoneGloryMemorySlotDetailMsg)(this)).IsTempSlot = ((((ZoneGloryMemorySlotDetailMsg)(other)).IsTempSlot ? ((byte)1) : ((byte)0))) != 0;
				goto IL_020a;
			__obf_state_907_8:
				((ZoneGloryMemorySlotDetailMsg)(this)).Fans = (((ZoneGloryMemorySlotDetailMsg)(other)).Fans);
				goto IL_01f4;
			__obf_state_907_19:
				if (((ZoneGloryMemorySlotDetailMsg)(other)).ShowPosition != 0)
				{
					goto __obf_state_907_16;
				}
				goto IL_006a;
			__obf_state_907_4:
				if (other.cellBox_ != null)
				{
					goto __obf_state_907_17;
				}
				goto IL_01d7;
			__obf_state_907_5:
				if (((ZoneGloryMemorySlotDetailMsg)(other)).Fans != 0)
				{
					goto __obf_state_907_8;
				}
				goto IL_01f4;
			__obf_state_907_default:
				if (((ZoneGloryMemorySlotDetailMsg)(other)).ThirdKey != 0)
				{
					goto __obf_state_907_1;
				}
				goto IL_0261;
			__obf_state_907_15:
				if (((ZoneGloryMemorySlotDetailMsg)(other)).Grade != 0)
				{
					goto __obf_state_907_18;
				}
				goto IL_023b;
			__obf_state_907_16:
				((ZoneGloryMemorySlotDetailMsg)(this)).ShowPosition = (((ZoneGloryMemorySlotDetailMsg)(other)).ShowPosition);
				goto IL_006a;
			__obf_state_907_2:
				((ZoneGloryMemorySlotDetailMsg)(this)).Point = (((ZoneGloryMemorySlotDetailMsg)(other)).Point);
				goto IL_01ba;
			__obf_state_907_6:
				((ZoneGloryMemorySlotDetailMsg)(this)).CellBox = (CellBoxTeamInfo)(new CellBoxTeamInfo());
				goto IL_026c;
			__obf_state_907_20:
				((ZoneGloryMemorySlotDetailMsg)(this)).SettleTime = (((ZoneGloryMemorySlotDetailMsg)(other)).SettleTime);
				goto IL_013e;
			__obf_state_907_13:
				if (((ZoneGloryMemorySlotDetailMsg)(other)).ScriptId != 0)
				{
					goto __obf_state_907_14;
				}
				goto IL_019d;
			__obf_state_907_10:
				if (((ZoneGloryMemorySlotDetailMsg)(other)).IsTempSlot)
				{
					goto __obf_state_907_9;
				}
				goto IL_020a;
			__obf_state_907_18:
				((ZoneGloryMemorySlotDetailMsg)(this)).Grade = (((ZoneGloryMemorySlotDetailMsg)(other)).Grade);
				goto IL_023b;
			__obf_state_907_7:
				if (((ZoneGloryMemorySlotDetailMsg)(other)).SettleTime != 0L)
				{
					goto __obf_state_907_20;
				}
				goto IL_013e;
			__obf_state_907_0:
				{
					((RepeatedField<ZoneGloryMemorySlotMemberDetailMsg>)(members_)).Add((IEnumerable<ZoneGloryMemorySlotMemberDetailMsg>)(other.members_));
					((RepeatedField<string>)(tagList_)).Add((IEnumerable<string>)(other.tagList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_026c:
				goto __obf_state_907_3;
			IL_01ba:
				goto __obf_state_907_15;
			IL_013e:
				goto __obf_state_907_4;
			IL_023b:
				goto __obf_state_907_7;
			IL_0261:
				goto __obf_state_907_10;
			IL_019d:
				goto __obf_state_907_0;
			IL_006a:
				goto __obf_state_907_5;
			IL_01f4:
				goto __obf_state_907_13;
			IL_020a:
				goto __obf_state_907_11;
			IL_01d7:
				goto __obf_state_907_19;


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
				int num = 27;
				while (true)
				{
					switch (num)
					{
					case 25:
						((ZoneGloryMemorySlotDetailMsg)(this)).ScriptId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((ZoneGloryMemorySlotDetailMsg)(this)).CellBox));
						break;
					case 27:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 10;
						continue;
					case 23:
						if (num2 != (uint)ExprUtility.Xor((2107430259), (2107430211)))
						{
							goto IL_0398;
						}
						num = 2;
						continue;
					case 0:
						num = ((num2 == (uint)64) ? 13 : 9);
						continue;
					case 7:
						if (cellBox_ == null)
						{
							num = 17;
							continue;
						}
						goto IL_025b;
					default:
						num = ((num2 > (uint)(2107430259 ^ 0x7D9CD543)) ? 19 : 3);
						continue;
					case 26:
						((ZoneGloryMemorySlotDetailMsg)(this)).Grade = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 15:
						num = ((num2 != (uint)(58)) ? 0 : 7);
						continue;
					case 16:
						((ZoneGloryMemorySlotDetailMsg)(this)).Fans = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 17:
						((ZoneGloryMemorySlotDetailMsg)(this)).CellBox = (CellBoxTeamInfo)(new CellBoxTeamInfo());
						goto IL_025b;
					case 24:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 28:
						((RepeatedField<string>)(tagList_)).AddEntriesFrom(ref input, (FieldCodec<string>)(_repeated_tagList_codec));
						break;
					case 6:
						num = ((num2 != (uint)8) ? 14 : 8);
						continue;
					case 3:
						num = ((num2 > (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 21 : 6);
						continue;
					case 14:
						if (num2 != (uint)(24))
						{
							goto IL_0398;
						}
						num = 20;
						continue;
					case 20:
						((ZoneGloryMemorySlotDetailMsg)(this)).IsTempSlot = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 1:
						num = ((num2 != (uint)(40)) ? 23 : 26);
						continue;
					case 12:
						((RepeatedField<ZoneGloryMemorySlotMemberDetailMsg>)(members_)).AddEntriesFrom(ref input, (FieldCodec<ZoneGloryMemorySlotMemberDetailMsg>)(_repeated_members_codec));
						break;
					case 13:
						((ZoneGloryMemorySlotDetailMsg)(this)).ShowPosition = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 21:
						num = ((num2 == (uint)32) ? 22 : 1);
						continue;
					case 9:
						if (num2 != (uint)72)
						{
							goto IL_0398;
						}
						num = 16;
						continue;
					case 18:
						num = ((num2 != (uint)80) ? 4 : 25);
						continue;
					case 5:
						if (num2 == (uint)(114))
						{
							num = 28;
							continue;
						}
						goto IL_0398;
					case 4:
						num = ((num2 != (uint)106) ? 5 : 12);
						continue;
					case 19:
						num = ((num2 > (uint)72) ? 18 : 15);
						continue;
					case 2:
						((ZoneGloryMemorySlotDetailMsg)(this)).SettleTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 8:
						((ZoneGloryMemorySlotDetailMsg)(this)).ThirdKey = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 22:
						{
							((ZoneGloryMemorySlotDetailMsg)(this)).Point = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_025b:
						num = 11;
						continue;
						IL_0398:
						num = 24;
						continue;
					}
					break;
				}
			}
		}
	}
}
