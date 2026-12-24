namespace Vcm.Protocol
{
	public sealed class ZoneGmCmdGetInfoArrangeMustSuccessMsg : IMessage<ZoneGmCmdGetInfoArrangeMustSuccessMsg>, IMessage, IEquatable<ZoneGmCmdGetInfoArrangeMustSuccessMsg>, IDeepCloneable<ZoneGmCmdGetInfoArrangeMustSuccessMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneGmCmdGetInfoArrangeMustSuccessMsg> _parser = new MessageParser<ZoneGmCmdGetInfoArrangeMustSuccessMsg>(() => new ZoneGmCmdGetInfoArrangeMustSuccessMsg());

		private UnknownFieldSet _unknownFields;

		public const int ScheduleTypeFieldNumber = 1;

		private int scheduleType_;

		public const int ScheduleSubtypeFieldNumber = 2;

		private int scheduleSubtype_;

		public const int IsMustSuccessFieldNumber = 3;

		private int isMustSuccess_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneGmCmdGetInfoArrangeMustSuccessMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((1057169443), (1866974592))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneGmCmdGetInfoArrangeMustSuccessMsg.Descriptor;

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
		public int ScheduleSubtype
		{
			get
			{
				return scheduleSubtype_;
			}
			set
			{
				scheduleSubtype_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int IsMustSuccess
		{
			get
			{
				return isMustSuccess_;
			}
			set
			{
				isMustSuccess_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneGmCmdGetInfoArrangeMustSuccessMsg()
		{
		}

		[DebuggerNonUserCode]
		public ZoneGmCmdGetInfoArrangeMustSuccessMsg(ZoneGmCmdGetInfoArrangeMustSuccessMsg other)
			: this()
		{
			scheduleType_ = other.scheduleType_;
			scheduleSubtype_ = other.scheduleSubtype_;
			isMustSuccess_ = other.isMustSuccess_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneGmCmdGetInfoArrangeMustSuccessMsg Clone()
		{
			return new ZoneGmCmdGetInfoArrangeMustSuccessMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneGmCmdGetInfoArrangeMustSuccessMsg)(this)).Equals((ZoneGmCmdGetInfoArrangeMustSuccessMsg)(other as ZoneGmCmdGetInfoArrangeMustSuccessMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneGmCmdGetInfoArrangeMustSuccessMsg other)
		{
			int num = ((other == null) ? 9 : 5);
			while (true)
			{
				switch (num)
				{
				case 0:
					num = ((((ZoneGmCmdGetInfoArrangeMustSuccessMsg)(this)).ScheduleType != ((ZoneGmCmdGetInfoArrangeMustSuccessMsg)(other)).ScheduleType) ? 6 : 3);
					break;
				case 1:
					num = ((((ZoneGmCmdGetInfoArrangeMustSuccessMsg)(this)).IsMustSuccess != ((ZoneGmCmdGetInfoArrangeMustSuccessMsg)(other)).IsMustSuccess) ? 4 : 7);
					break;
				case 5:
					num = ((other != this) ? 0 : 8);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					return (byte)(0) != 0;
				case 8:
					return (byte)(1) != 0;
				case 6:
					return (byte)(0) != 0;
				case 3:
					num = ((((ZoneGmCmdGetInfoArrangeMustSuccessMsg)(this)).ScheduleSubtype != ((ZoneGmCmdGetInfoArrangeMustSuccessMsg)(other)).ScheduleSubtype) ? 2 : 1);
					break;
				case 2:
					return (byte)(0) != 0;
				case 7:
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
				case 7:
					num2 ^= ((ZoneGmCmdGetInfoArrangeMustSuccessMsg)(this)).IsMustSuccess.GetHashCode();
					goto IL_0075;
				case 2:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 4:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 3:
					num2 ^= ((ZoneGmCmdGetInfoArrangeMustSuccessMsg)(this)).ScheduleType.GetHashCode();
					goto IL_0129;
				case 5:
					if (((ZoneGmCmdGetInfoArrangeMustSuccessMsg)(this)).ScheduleSubtype != 0)
					{
						num = 1;
						continue;
					}
					goto IL_007d;
				case 0:
					if (((ZoneGmCmdGetInfoArrangeMustSuccessMsg)(this)).IsMustSuccess != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0075;
				case 1:
					num2 = ExprUtility.Xor((num2), (((ZoneGmCmdGetInfoArrangeMustSuccessMsg)(this)).ScheduleSubtype.GetHashCode()));
					goto IL_007d;
				default:
					{
						num2 = 1;
						if (((ZoneGmCmdGetInfoArrangeMustSuccessMsg)(this)).ScheduleType != 0)
						{
							num = 3;
							continue;
						}
						goto IL_0129;
					}
					IL_0075:
					num = 2;
					continue;
					IL_007d:
					num = 0;
					continue;
					IL_0129:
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
						goto __obf_state_252_default;
			__obf_state_252_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGmCmdGetInfoArrangeMustSuccessMsg)(this)).IsMustSuccess));
				goto IL_005c;
			__obf_state_252_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGmCmdGetInfoArrangeMustSuccessMsg)(this)).ScheduleType));
				goto IL_00b5;
			__obf_state_252_default:
				if (((ZoneGmCmdGetInfoArrangeMustSuccessMsg)(this)).ScheduleType != 0)
				{
					goto __obf_state_252_3;
				}
				goto IL_00b5;
			__obf_state_252_1:
				if (((ZoneGmCmdGetInfoArrangeMustSuccessMsg)(this)).IsMustSuccess != 0)
				{
					goto __obf_state_252_7;
				}
				goto IL_005c;
			__obf_state_252_0:
				if (_unknownFields != null)
				{
					goto __obf_state_252_6;
				}
				return;
			__obf_state_252_2:
				if (((ZoneGmCmdGetInfoArrangeMustSuccessMsg)(this)).ScheduleSubtype != 0)
				{
					goto __obf_state_252_4;
				}
				goto IL_009b;
			__obf_state_252_6:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_252_4:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGmCmdGetInfoArrangeMustSuccessMsg)(this)).ScheduleSubtype));
					goto IL_009b;
				}
			IL_009b:
				goto __obf_state_252_1;
			IL_00b5:
				goto __obf_state_252_2;
			IL_005c:
				goto __obf_state_252_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((ZoneGmCmdGetInfoArrangeMustSuccessMsg)(this)).IsMustSuccess != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0101;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ZoneGmCmdGetInfoArrangeMustSuccessMsg)(this)).ScheduleType != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0180;
				case 7:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneGmCmdGetInfoArrangeMustSuccessMsg)(this)).ScheduleType));
					goto IL_0180;
				case 1:
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 6:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneGmCmdGetInfoArrangeMustSuccessMsg)(this)).ScheduleSubtype));
					goto IL_005b;
				case 5:
					if (((ZoneGmCmdGetInfoArrangeMustSuccessMsg)(this)).ScheduleSubtype != 0)
					{
						num = 6;
						continue;
					}
					goto IL_005b;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneGmCmdGetInfoArrangeMustSuccessMsg)(this)).IsMustSuccess))))));
					goto IL_0101;
				case 3:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_0180:
					num = 5;
					continue;
					IL_005b:
					num = 0;
					continue;
					IL_0101:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneGmCmdGetInfoArrangeMustSuccessMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_253_default;
			__obf_state_253_2:
				if (((ZoneGmCmdGetInfoArrangeMustSuccessMsg)(other)).IsMustSuccess != 0)
				{
					goto __obf_state_253_6;
				}
				goto IL_0049;
			__obf_state_253_6:
				((ZoneGmCmdGetInfoArrangeMustSuccessMsg)(this)).IsMustSuccess = (((ZoneGmCmdGetInfoArrangeMustSuccessMsg)(other)).IsMustSuccess);
				goto IL_0049;
			__obf_state_253_1:
				((ZoneGmCmdGetInfoArrangeMustSuccessMsg)(this)).ScheduleSubtype = (((ZoneGmCmdGetInfoArrangeMustSuccessMsg)(other)).ScheduleSubtype);
				goto IL_00be;
			__obf_state_253_5:
				((ZoneGmCmdGetInfoArrangeMustSuccessMsg)(this)).ScheduleType = (((ZoneGmCmdGetInfoArrangeMustSuccessMsg)(other)).ScheduleType);
				goto IL_00c9;
			__obf_state_253_3:
				if (((ZoneGmCmdGetInfoArrangeMustSuccessMsg)(other)).ScheduleSubtype != 0)
				{
					goto __obf_state_253_1;
				}
				goto IL_00be;
			__obf_state_253_default:
				if (((ZoneGmCmdGetInfoArrangeMustSuccessMsg)(other)).ScheduleType != 0)
				{
					goto __obf_state_253_5;
				}
				goto IL_00c9;
			__obf_state_253_4:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0049:
				goto __obf_state_253_4;
			IL_00c9:
				goto __obf_state_253_3;
			IL_00be:
				goto __obf_state_253_2;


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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						((ZoneGmCmdGetInfoArrangeMustSuccessMsg)(this)).ScheduleType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 6 : 3);
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 2;
						continue;
					case 5:
						num = ((num2 != (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 7 : 4);
						continue;
					case 1:
						((ZoneGmCmdGetInfoArrangeMustSuccessMsg)(this)).ScheduleSubtype = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						num = ((num2 != (uint)16) ? 5 : 1);
						continue;
					case 4:
						((ZoneGmCmdGetInfoArrangeMustSuccessMsg)(this)).IsMustSuccess = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					}
					break;
				}
			}
		}
	}
}
