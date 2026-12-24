namespace Vcm.Protocol
{
	public sealed class ZoneGloryMemoryCharacterStatusInfo : IMessage<ZoneGloryMemoryCharacterStatusInfo>, IMessage, IEquatable<ZoneGloryMemoryCharacterStatusInfo>, IDeepCloneable<ZoneGloryMemoryCharacterStatusInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneGloryMemoryCharacterStatusInfo> _parser = new MessageParser<ZoneGloryMemoryCharacterStatusInfo>(() => new ZoneGloryMemoryCharacterStatusInfo());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int ScheduleIdFieldNumber = 2;

		private int scheduleId_;

		public const int RemainScheduleFieldNumber = 3;

		private int remainSchedule_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneGloryMemoryCharacterStatusInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleGloryMemoryReflection.Descriptor)).MessageTypes[0];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneGloryMemoryCharacterStatusInfo.Descriptor;

		[DebuggerNonUserCode]
		public int Id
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
		public int RemainSchedule
		{
			get
			{
				return remainSchedule_;
			}
			set
			{
				remainSchedule_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemoryCharacterStatusInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemoryCharacterStatusInfo(ZoneGloryMemoryCharacterStatusInfo other)
			: this()
		{
			id_ = other.id_;
			scheduleId_ = other.scheduleId_;
			remainSchedule_ = other.remainSchedule_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneGloryMemoryCharacterStatusInfo Clone()
		{
			return new ZoneGloryMemoryCharacterStatusInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneGloryMemoryCharacterStatusInfo)(this)).Equals((ZoneGloryMemoryCharacterStatusInfo)(other as ZoneGloryMemoryCharacterStatusInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneGloryMemoryCharacterStatusInfo other)
		{
			int num = ((other != null) ? 6 : 7);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(1) != 0;
				case 2:
					num = ((((ZoneGloryMemoryCharacterStatusInfo)(this)).RemainSchedule == ((ZoneGloryMemoryCharacterStatusInfo)(other)).RemainSchedule) ? 3 : 8);
					break;
				case 5:
					num = ((((ZoneGloryMemoryCharacterStatusInfo)(this)).ScheduleId != ((ZoneGloryMemoryCharacterStatusInfo)(other)).ScheduleId) ? 9 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 6:
					num = ((other == this) ? 4 : 0);
					break;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(0) != 0;
				case 0:
					num = ((((ZoneGloryMemoryCharacterStatusInfo)(this)).Id == ((ZoneGloryMemoryCharacterStatusInfo)(other)).Id) ? 5 : 1);
					break;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (((ZoneGloryMemoryCharacterStatusInfo)(this)).ScheduleId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00a4;
				case 0:
					num2 ^= ((ZoneGloryMemoryCharacterStatusInfo)(this)).RemainSchedule.GetHashCode();
					goto IL_0039;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 7:
					num2 = ExprUtility.Xor((num2), (((ZoneGloryMemoryCharacterStatusInfo)(this)).Id.GetHashCode()));
					goto IL_010c;
				case 2:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((ZoneGloryMemoryCharacterStatusInfo)(this)).Id != 0)
					{
						num = 7;
						continue;
					}
					goto IL_010c;
				case 4:
					if (((ZoneGloryMemoryCharacterStatusInfo)(this)).RemainSchedule != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0039;
				case 1:
					{
						num2 ^= ((ZoneGloryMemoryCharacterStatusInfo)(this)).ScheduleId.GetHashCode();
						goto IL_00a4;
					}
					IL_0039:
					num = 2;
					continue;
					IL_00a4:
					num = 4;
					continue;
					IL_010c:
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
						goto __obf_state_884_default;
			__obf_state_884_4:
				if (((ZoneGloryMemoryCharacterStatusInfo)(this)).RemainSchedule != 0)
				{
					goto __obf_state_884_1;
				}
				goto IL_008e;
			__obf_state_884_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_884_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemoryCharacterStatusInfo)(this)).ScheduleId));
				goto IL_005e;
			__obf_state_884_default:
				if (((ZoneGloryMemoryCharacterStatusInfo)(this)).Id != 0)
				{
					goto __obf_state_884_7;
				}
				goto IL_00a8;
			__obf_state_884_6:
				if (((ZoneGloryMemoryCharacterStatusInfo)(this)).ScheduleId != 0)
				{
					goto __obf_state_884_2;
				}
				goto IL_005e;
			__obf_state_884_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemoryCharacterStatusInfo)(this)).Id));
				goto IL_00a8;
			__obf_state_884_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGloryMemoryCharacterStatusInfo)(this)).RemainSchedule));
				goto IL_008e;
			__obf_state_884_5:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_884_3;
					}
					return;
				}
			IL_008e:
				goto __obf_state_884_5;
			IL_00a8:
				goto __obf_state_884_6;
			IL_005e:
				goto __obf_state_884_4;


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
				case 3:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneGloryMemoryCharacterStatusInfo)(this)).Id))));
					goto IL_0031;
				case 5:
					if (((ZoneGloryMemoryCharacterStatusInfo)(this)).RemainSchedule != 0)
					{
						num = 7;
						continue;
					}
					goto IL_013d;
				case 4:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneGloryMemoryCharacterStatusInfo)(this)).ScheduleId));
					goto IL_00ae;
				case 1:
					if (((ZoneGloryMemoryCharacterStatusInfo)(this)).ScheduleId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_00ae;
				case 0:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneGloryMemoryCharacterStatusInfo)(this)).RemainSchedule));
					goto IL_013d;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (((ZoneGloryMemoryCharacterStatusInfo)(this)).Id != 0)
						{
							num = 3;
							continue;
						}
						goto IL_0031;
					}
					IL_0031:
					num = 1;
					continue;
					IL_013d:
					num = 0;
					continue;
					IL_00ae:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneGloryMemoryCharacterStatusInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_885_default;
			__obf_state_885_5:
				((ZoneGloryMemoryCharacterStatusInfo)(this)).RemainSchedule = (((ZoneGloryMemoryCharacterStatusInfo)(other)).RemainSchedule);
				goto IL_0070;
			__obf_state_885_6:
				if (((ZoneGloryMemoryCharacterStatusInfo)(other)).RemainSchedule != 0)
				{
					goto __obf_state_885_5;
				}
				goto IL_0070;
			__obf_state_885_3:
				if (((ZoneGloryMemoryCharacterStatusInfo)(other)).ScheduleId != 0)
				{
					goto __obf_state_885_0;
				}
				goto IL_00cd;
			__obf_state_885_0:
				((ZoneGloryMemoryCharacterStatusInfo)(this)).ScheduleId = (((ZoneGloryMemoryCharacterStatusInfo)(other)).ScheduleId);
				goto IL_00cd;
			__obf_state_885_default:
				if (((ZoneGloryMemoryCharacterStatusInfo)(other)).Id != 0)
				{
					goto __obf_state_885_4;
				}
				goto IL_00e3;
			__obf_state_885_4:
				((ZoneGloryMemoryCharacterStatusInfo)(this)).Id = (((ZoneGloryMemoryCharacterStatusInfo)(other)).Id);
				goto IL_00e3;
			__obf_state_885_1:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0070:
				goto __obf_state_885_1;
			IL_00e3:
				goto __obf_state_885_3;
			IL_00cd:
				goto __obf_state_885_6;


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
					default:
						num = ((num2 == (uint)8) ? 5 : 3);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 0:
						num = ((num2 != (uint)(24)) ? 2 : 1);
						continue;
					case 1:
						((ZoneGloryMemoryCharacterStatusInfo)(this)).RemainSchedule = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 6;
						continue;
					case 4:
						((ZoneGloryMemoryCharacterStatusInfo)(this)).ScheduleId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						num = ((num2 == (uint)16) ? 4 : 0);
						continue;
					case 5:
						((ZoneGloryMemoryCharacterStatusInfo)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
