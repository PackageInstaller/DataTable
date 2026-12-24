namespace Vcm.Protocol
{
	public sealed class ZoneGloryMemorySlotBriefMsg : IMessage<ZoneGloryMemorySlotBriefMsg>, IMessage, IEquatable<ZoneGloryMemorySlotBriefMsg>, IDeepCloneable<ZoneGloryMemorySlotBriefMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneGloryMemorySlotBriefMsg> _parser = new MessageParser<ZoneGloryMemorySlotBriefMsg>(() => new ZoneGloryMemorySlotBriefMsg());

		private UnknownFieldSet _unknownFields;

		public const int SlotIdFieldNumber = 1;

		private int slotId_;

		public const int PointFieldNumber = 2;

		private int point_;

		public const int GradeFieldNumber = 3;

		private int grade_;

		public const int ShowPositionFieldNumber = 4;

		private int showPosition_;

		public const int FansFieldNumber = 5;

		private int fans_;

		public const int ScriptIdFieldNumber = 6;

		private int scriptId_;

		public const int MemberBriefListFieldNumber = 11;

		private static readonly FieldCodec<ZoneGloryMemorySlotMemberBriefMsg> _repeated_memberBriefList_codec = FieldCodec.ForMessage(((uint)90), (MessageParser<ZoneGloryMemorySlotMemberBriefMsg>)(ZoneGloryMemorySlotMemberBriefMsg.Parser));

		private readonly RepeatedField<ZoneGloryMemorySlotMemberBriefMsg> memberBriefList_ = new RepeatedField<ZoneGloryMemorySlotMemberBriefMsg>();

		public const int TagListFieldNumber = 12;

		private static readonly FieldCodec<string> _repeated_tagList_codec = FieldCodec.ForString(((uint)98));

		private readonly RepeatedField<string> tagList_ = new RepeatedField<string>();

		[DebuggerNonUserCode]
		public static MessageParser<ZoneGloryMemorySlotBriefMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleGloryMemoryReflection.Descriptor)).MessageTypes[6];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneGloryMemorySlotBriefMsg.Descriptor;

		[DebuggerNonUserCode]
		public int SlotId
		{
			get
			{
				return slotId_;
			}
			set
			{
				slotId_ = value;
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
		public RepeatedField<ZoneGloryMemorySlotMemberBriefMsg> MemberBriefList => memberBriefList_;

		[DebuggerNonUserCode]
		public RepeatedField<string> TagList => tagList_;

		[DebuggerNonUserCode]
		public ZoneGloryMemorySlotBriefMsg()
		{
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemorySlotBriefMsg(ZoneGloryMemorySlotBriefMsg other)
			: this()
		{
			slotId_ = other.slotId_;
			point_ = other.point_;
			grade_ = other.grade_;
			showPosition_ = other.showPosition_;
			fans_ = other.fans_;
			scriptId_ = other.scriptId_;
			memberBriefList_ = ((RepeatedField<ZoneGloryMemorySlotMemberBriefMsg>)(other.memberBriefList_)).Clone();
			tagList_ = ((RepeatedField<string>)(other.tagList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemorySlotBriefMsg Clone()
		{
			return new ZoneGloryMemorySlotBriefMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneGloryMemorySlotBriefMsg)(this)).Equals((ZoneGloryMemorySlotBriefMsg)(other as ZoneGloryMemorySlotBriefMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneGloryMemorySlotBriefMsg other)
		{
			int num = ((other == null) ? 6 : 5);
			while (true)
			{
				switch (num)
				{
				case 15:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 19:
					num = ((((ZoneGloryMemorySlotBriefMsg)(this)).Grade != ((ZoneGloryMemorySlotBriefMsg)(other)).Grade) ? 8 : 9);
					break;
				case 10:
					num = ((((ZoneGloryMemorySlotBriefMsg)(this)).Fans == ((ZoneGloryMemorySlotBriefMsg)(other)).Fans) ? 1 : 15);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((((ZoneGloryMemorySlotBriefMsg)(this)).ScriptId != ((ZoneGloryMemorySlotBriefMsg)(other)).ScriptId) ? 12 : 11);
					break;
				case 2:
					num = ((((ZoneGloryMemorySlotBriefMsg)(this)).Point != ((ZoneGloryMemorySlotBriefMsg)(other)).Point) ? 7 : 19);
					break;
				case 0:
					num = ((((ZoneGloryMemorySlotBriefMsg)(this)).SlotId == ((ZoneGloryMemorySlotBriefMsg)(other)).SlotId) ? 2 : 14);
					break;
				case 8:
					return (byte)(0) != 0;
				case 11:
					num = (((RepeatedField<ZoneGloryMemorySlotMemberBriefMsg>)(memberBriefList_)).Equals((RepeatedField<ZoneGloryMemorySlotMemberBriefMsg>)(other.memberBriefList_)) ? 16 : 17);
					break;
				case 12:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 17:
					return (byte)(0) != 0;
				case 14:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 16:
					num = (((RepeatedField<string>)(tagList_)).Equals((RepeatedField<string>)(other.tagList_)) ? 18 : 13);
					break;
				case 9:
					num = ((((ZoneGloryMemorySlotBriefMsg)(this)).ShowPosition != ((ZoneGloryMemorySlotBriefMsg)(other)).ShowPosition) ? 3 : 10);
					break;
				case 13:
					return (byte)(0) != 0;
				case 5:
					num = ((other == this) ? 4 : 0);
					break;
				case 4:
					return (byte)(1) != 0;
				case 7:
					return (byte)(0) != 0;
				case 18:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					if (((ZoneGloryMemorySlotBriefMsg)(this)).Fans != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0199;
				case 4:
					num2 ^= ((ZoneGloryMemorySlotBriefMsg)(this)).Fans.GetHashCode();
					goto IL_0199;
				case 9:
					if (((ZoneGloryMemorySlotBriefMsg)(this)).ScriptId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00fa;
				case 6:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 7:
					num2 = ExprUtility.Xor((num2), (((ZoneGloryMemorySlotBriefMsg)(this)).ScriptId.GetHashCode()));
					goto IL_00fa;
				case 2:
					if (((ZoneGloryMemorySlotBriefMsg)(this)).Point != 0)
					{
						num = 1;
						continue;
					}
					goto IL_013e;
				case 0:
					if (((ZoneGloryMemorySlotBriefMsg)(this)).ShowPosition != 0)
					{
						num = 11;
						continue;
					}
					goto IL_00bb;
				case 10:
					if (((ZoneGloryMemorySlotBriefMsg)(this)).Grade != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0208;
				case 13:
					num2 ^= ((ZoneGloryMemorySlotBriefMsg)(this)).SlotId.GetHashCode();
					goto IL_0073;
				case 5:
					num2 = ExprUtility.Xor((num2), (memberBriefList_.GetHashCode()));
					num2 ^= tagList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 8:
					num2 ^= ((ZoneGloryMemorySlotBriefMsg)(this)).Grade.GetHashCode();
					goto IL_0208;
				case 11:
					num2 ^= ((ZoneGloryMemorySlotBriefMsg)(this)).ShowPosition.GetHashCode();
					goto IL_00bb;
				case 1:
					num2 ^= ((ZoneGloryMemorySlotBriefMsg)(this)).Point.GetHashCode();
					goto IL_013e;
				default:
					{
						num2 = 1;
						if (((ZoneGloryMemorySlotBriefMsg)(this)).SlotId != 0)
						{
							num = 13;
							continue;
						}
						goto IL_0073;
					}
					IL_0199:
					num = 9;
					continue;
					IL_0073:
					num = 2;
					continue;
					IL_00fa:
					num = 5;
					continue;
					IL_0208:
					num = 0;
					continue;
					IL_00bb:
					num = 12;
					continue;
					IL_013e:
					num = 10;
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
						goto __obf_state_896_default;
			__obf_state_896_default:
				if (((ZoneGloryMemorySlotBriefMsg)(this)).SlotId != 0)
				{
					goto __obf_state_896_13;
				}
				goto IL_01db;
			__obf_state_896_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemorySlotBriefMsg)(this)).Grade));
				goto IL_0296;
			__obf_state_896_9:
				if (((ZoneGloryMemorySlotBriefMsg)(this)).ScriptId != 0)
				{
					goto __obf_state_896_1;
				}
				goto IL_028b;
			__obf_state_896_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemorySlotBriefMsg)(this)).ShowPosition));
				goto IL_01d0;
			__obf_state_896_4:
				((RepeatedField<ZoneGloryMemorySlotMemberBriefMsg>)(memberBriefList_)).WriteTo(ref output, (FieldCodec<ZoneGloryMemorySlotMemberBriefMsg>)(_repeated_memberBriefList_codec));
				((RepeatedField<string>)(tagList_)).WriteTo(ref output, (FieldCodec<string>)(_repeated_tagList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_896_5;
				}
				return;
			__obf_state_896_5:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_896_12:
				if (((ZoneGloryMemorySlotBriefMsg)(this)).Grade != 0)
				{
					goto __obf_state_896_0;
				}
				goto IL_0296;
			__obf_state_896_2:
				if (((ZoneGloryMemorySlotBriefMsg)(this)).Point != 0)
				{
					goto __obf_state_896_11;
				}
				goto IL_00ac;
			__obf_state_896_6:
				if (((ZoneGloryMemorySlotBriefMsg)(this)).ShowPosition != 0)
				{
					goto __obf_state_896_7;
				}
				goto IL_01d0;
			__obf_state_896_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemorySlotBriefMsg)(this)).SlotId));
				goto IL_01db;
			__obf_state_896_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemorySlotBriefMsg)(this)).ScriptId));
				goto IL_028b;
			__obf_state_896_10:
				if (((ZoneGloryMemorySlotBriefMsg)(this)).Fans != 0)
				{
					goto __obf_state_896_3;
				}
				goto IL_00a1;
			__obf_state_896_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemorySlotBriefMsg)(this)).Point));
				goto IL_00ac;
			__obf_state_896_3:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((878968331), (-878968291)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemorySlotBriefMsg)(this)).Fans));
					goto IL_00a1;
				}
			IL_01db:
				goto __obf_state_896_2;
			IL_00a1:
				goto __obf_state_896_9;
			IL_028b:
				goto __obf_state_896_4;
			IL_00ac:
				goto __obf_state_896_12;
			IL_0296:
				goto __obf_state_896_6;
			IL_01d0:
				goto __obf_state_896_10;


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
				case 2:
					if (((ZoneGloryMemorySlotBriefMsg)(this)).ScriptId != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0073;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 8:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneGloryMemorySlotBriefMsg)(this)).Fans))));
					goto IL_02a8;
				case 4:
					if (((ZoneGloryMemorySlotBriefMsg)(this)).Fans != 0)
					{
						num = 8;
						continue;
					}
					goto IL_02a8;
				case 11:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneGloryMemorySlotBriefMsg)(this)).ScriptId));
					goto IL_0073;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneGloryMemorySlotBriefMsg)(this)).Point));
					goto IL_00cd;
				default:
					num2 = 0;
					if (((ZoneGloryMemorySlotBriefMsg)(this)).SlotId != 0)
					{
						num = 12;
						continue;
					}
					goto IL_021d;
				case 9:
					if (((ZoneGloryMemorySlotBriefMsg)(this)).Point != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00cd;
				case 13:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneGloryMemorySlotBriefMsg)(this)).Grade))))));
					goto IL_00e3;
				case 0:
					num2 += ((RepeatedField<ZoneGloryMemorySlotMemberBriefMsg>)(memberBriefList_)).CalculateSize((FieldCodec<ZoneGloryMemorySlotMemberBriefMsg>)(_repeated_memberBriefList_codec));
					num2 += ((RepeatedField<string>)(tagList_)).CalculateSize((FieldCodec<string>)(_repeated_tagList_codec));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 5:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneGloryMemorySlotBriefMsg)(this)).ShowPosition))));
					goto IL_0177;
				case 12:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneGloryMemorySlotBriefMsg)(this)).SlotId));
					goto IL_021d;
				case 10:
					if (((ZoneGloryMemorySlotBriefMsg)(this)).ShowPosition != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0177;
				case 6:
					{
						if (((ZoneGloryMemorySlotBriefMsg)(this)).Grade != 0)
						{
							num = 13;
							continue;
						}
						goto IL_00e3;
					}
					IL_0073:
					num = 0;
					continue;
					IL_0177:
					num = 4;
					continue;
					IL_02a8:
					num = 2;
					continue;
					IL_00e3:
					num = 10;
					continue;
					IL_021d:
					num = 9;
					continue;
					IL_00cd:
					num = 6;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneGloryMemorySlotBriefMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_897_default;
			__obf_state_897_9:
				((ZoneGloryMemorySlotBriefMsg)(this)).Point = (((ZoneGloryMemorySlotBriefMsg)(other)).Point);
				goto IL_008b;
			__obf_state_897_6:
				if (((ZoneGloryMemorySlotBriefMsg)(other)).Point != 0)
				{
					goto __obf_state_897_9;
				}
				goto IL_008b;
			__obf_state_897_7:
				if (((ZoneGloryMemorySlotBriefMsg)(other)).ShowPosition != 0)
				{
					goto __obf_state_897_2;
				}
				goto IL_00ec;
			__obf_state_897_2:
				((ZoneGloryMemorySlotBriefMsg)(this)).ShowPosition = (((ZoneGloryMemorySlotBriefMsg)(other)).ShowPosition);
				goto IL_00ec;
			__obf_state_897_0:
				if (((ZoneGloryMemorySlotBriefMsg)(other)).ScriptId != 0)
				{
					goto __obf_state_897_3;
				}
				goto IL_0096;
			__obf_state_897_3:
				((ZoneGloryMemorySlotBriefMsg)(this)).ScriptId = (((ZoneGloryMemorySlotBriefMsg)(other)).ScriptId);
				goto IL_0096;
			__obf_state_897_10:
				if (((ZoneGloryMemorySlotBriefMsg)(other)).Grade != 0)
				{
					goto __obf_state_897_11;
				}
				goto IL_0083;
			__obf_state_897_8:
				if (((ZoneGloryMemorySlotBriefMsg)(other)).Fans != 0)
				{
					goto __obf_state_897_5;
				}
				goto IL_00b9;
			__obf_state_897_12:
				((ZoneGloryMemorySlotBriefMsg)(this)).SlotId = (((ZoneGloryMemorySlotBriefMsg)(other)).SlotId);
				goto IL_00f7;
			__obf_state_897_5:
				((ZoneGloryMemorySlotBriefMsg)(this)).Fans = (((ZoneGloryMemorySlotBriefMsg)(other)).Fans);
				goto IL_00b9;
			__obf_state_897_11:
				((ZoneGloryMemorySlotBriefMsg)(this)).Grade = (((ZoneGloryMemorySlotBriefMsg)(other)).Grade);
				goto IL_0083;
			__obf_state_897_default:
				if (((ZoneGloryMemorySlotBriefMsg)(other)).SlotId != 0)
				{
					goto __obf_state_897_12;
				}
				goto IL_00f7;
			__obf_state_897_4:
				{
					((RepeatedField<ZoneGloryMemorySlotMemberBriefMsg>)(memberBriefList_)).Add((IEnumerable<ZoneGloryMemorySlotMemberBriefMsg>)(other.memberBriefList_));
					((RepeatedField<string>)(tagList_)).Add((IEnumerable<string>)(other.tagList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00f7:
				goto __obf_state_897_6;
			IL_00ec:
				goto __obf_state_897_8;
			IL_00b9:
				goto __obf_state_897_0;
			IL_0083:
				goto __obf_state_897_7;
			IL_008b:
				goto __obf_state_897_10;
			IL_0096:
				goto __obf_state_897_4;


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
				int num = 7;
				while (true)
				{
					switch (num)
					{
					case 14:
						((ZoneGloryMemorySlotBriefMsg)(this)).Point = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 16:
						if (num2 != (uint)98)
						{
							goto IL_0224;
						}
						num = 11;
						continue;
					case 3:
						num = ((num2 <= (uint)ExprUtility.Xor((2107430259), (2107430211))) ? 19 : 0);
						continue;
					case 4:
						if (num2 == (uint)16)
						{
							num = 14;
							continue;
						}
						goto IL_0224;
					case 11:
						((RepeatedField<string>)(tagList_)).AddEntriesFrom(ref input, (FieldCodec<string>)(_repeated_tagList_codec));
						break;
					case 2:
						((ZoneGloryMemorySlotBriefMsg)(this)).Grade = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 15:
						num = ((num2 <= (uint)16) ? 18 : 20);
						continue;
					case 5:
						((ZoneGloryMemorySlotBriefMsg)(this)).ScriptId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						((ZoneGloryMemorySlotBriefMsg)(this)).Fans = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						if (num2 == (uint)(2107430259 ^ 0x7D9CD543))
						{
							num = 5;
							continue;
						}
						goto IL_0224;
					case 18:
						num = ((num2 == (uint)8) ? 12 : 4);
						continue;
					case 9:
						((ZoneGloryMemorySlotBriefMsg)(this)).ShowPosition = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 20:
						num = ((num2 == (uint)(24)) ? 2 : 10);
						continue;
					case 13:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 12:
						((ZoneGloryMemorySlotBriefMsg)(this)).SlotId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 19:
						num = ((num2 != (uint)ExprUtility.Add((878968331), (-878968291))) ? 6 : 8);
						continue;
					case 17:
						((RepeatedField<ZoneGloryMemorySlotMemberBriefMsg>)(memberBriefList_)).AddEntriesFrom(ref input, (FieldCodec<ZoneGloryMemorySlotMemberBriefMsg>)(_repeated_memberBriefList_codec));
						break;
					case 10:
						if (num2 != (uint)32)
						{
							goto IL_0224;
						}
						num = 9;
						continue;
					default:
						num = ((num2 > (uint)32) ? 3 : 15);
						continue;
					case 0:
						num = ((num2 == (uint)90) ? 17 : 16);
						continue;
					case 7:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
							{
								return;
							}
							num = 1;
							continue;
						}
						IL_0224:
						num = 13;
						continue;
					}
					break;
				}
			}
		}
	}
}
