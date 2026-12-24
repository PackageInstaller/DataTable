namespace Vcm.Protocol
{
	public sealed class ZoneGmCmdGetInfoArrangeReplaceLogicMsg : IMessage<ZoneGmCmdGetInfoArrangeReplaceLogicMsg>, IMessage, IEquatable<ZoneGmCmdGetInfoArrangeReplaceLogicMsg>, IDeepCloneable<ZoneGmCmdGetInfoArrangeReplaceLogicMsg>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneGmCmdGetInfoArrangeReplaceLogicMsg> _parser = new MessageParser<ZoneGmCmdGetInfoArrangeReplaceLogicMsg>(() => new ZoneGmCmdGetInfoArrangeReplaceLogicMsg());

		private UnknownFieldSet _unknownFields;

		public const int ScheduleTypeFieldNumber = 1;

		private int scheduleType_;

		public const int ScheduleSubtypeFieldNumber = 2;

		private int scheduleSubtype_;

		public const int LogicPoolIdFieldNumber = 3;

		private int logicPoolId_;

		public const int LogicPoolIndexFieldNumber = 4;

		private int logicPoolIndex_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneGmCmdGetInfoArrangeReplaceLogicMsg> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[127];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneGmCmdGetInfoArrangeReplaceLogicMsg.Descriptor;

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
		public int LogicPoolId
		{
			get
			{
				return logicPoolId_;
			}
			set
			{
				logicPoolId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int LogicPoolIndex
		{
			get
			{
				return logicPoolIndex_;
			}
			set
			{
				logicPoolIndex_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneGmCmdGetInfoArrangeReplaceLogicMsg()
		{
		}

		[DebuggerNonUserCode]
		public ZoneGmCmdGetInfoArrangeReplaceLogicMsg(ZoneGmCmdGetInfoArrangeReplaceLogicMsg other)
			: this()
		{
			scheduleType_ = other.scheduleType_;
			scheduleSubtype_ = other.scheduleSubtype_;
			logicPoolId_ = other.logicPoolId_;
			logicPoolIndex_ = other.logicPoolIndex_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneGmCmdGetInfoArrangeReplaceLogicMsg Clone()
		{
			return new ZoneGmCmdGetInfoArrangeReplaceLogicMsg(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneGmCmdGetInfoArrangeReplaceLogicMsg)(this)).Equals((ZoneGmCmdGetInfoArrangeReplaceLogicMsg)(other as ZoneGmCmdGetInfoArrangeReplaceLogicMsg));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneGmCmdGetInfoArrangeReplaceLogicMsg other)
		{
			int num = ((other != null) ? 7 : 11);
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)(0) != 0;
				case 3:
					return (byte)(1) != 0;
				case 7:
					num = ((other == this) ? 3 : 8);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					num = ((((ZoneGmCmdGetInfoArrangeReplaceLogicMsg)(this)).LogicPoolId != ((ZoneGmCmdGetInfoArrangeReplaceLogicMsg)(other)).LogicPoolId) ? 9 : 10);
					break;
				case 2:
					return (byte)(0) != 0;
				case 8:
					num = ((((ZoneGmCmdGetInfoArrangeReplaceLogicMsg)(this)).ScheduleType == ((ZoneGmCmdGetInfoArrangeReplaceLogicMsg)(other)).ScheduleType) ? 1 : 6);
					break;
				case 10:
					num = ((((ZoneGmCmdGetInfoArrangeReplaceLogicMsg)(this)).LogicPoolIndex != ((ZoneGmCmdGetInfoArrangeReplaceLogicMsg)(other)).LogicPoolIndex) ? 2 : 4);
					break;
				case 9:
					return (byte)(0) != 0;
				case 1:
					num = ((((ZoneGmCmdGetInfoArrangeReplaceLogicMsg)(this)).ScheduleSubtype != ((ZoneGmCmdGetInfoArrangeReplaceLogicMsg)(other)).ScheduleSubtype) ? 0 : 5);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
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
				case 7:
					if (_unknownFields != null)
					{
						num = 8;
						continue;
					}
					break;
				case 1:
					num2 ^= ((ZoneGmCmdGetInfoArrangeReplaceLogicMsg)(this)).ScheduleType.GetHashCode();
					goto IL_0039;
				case 4:
					num2 ^= ((ZoneGmCmdGetInfoArrangeReplaceLogicMsg)(this)).LogicPoolIndex.GetHashCode();
					goto IL_0183;
				case 0:
					if (((ZoneGmCmdGetInfoArrangeReplaceLogicMsg)(this)).LogicPoolIndex != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0183;
				case 8:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneGmCmdGetInfoArrangeReplaceLogicMsg)(this)).ScheduleType != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0039;
				case 9:
					num2 ^= ((ZoneGmCmdGetInfoArrangeReplaceLogicMsg)(this)).LogicPoolId.GetHashCode();
					goto IL_009e;
				case 5:
					if (((ZoneGmCmdGetInfoArrangeReplaceLogicMsg)(this)).ScheduleSubtype != 0)
					{
						num = 2;
						continue;
					}
					goto IL_018e;
				case 6:
					if (((ZoneGmCmdGetInfoArrangeReplaceLogicMsg)(this)).LogicPoolId != 0)
					{
						num = 9;
						continue;
					}
					goto IL_009e;
				case 2:
					{
						num2 = ExprUtility.Xor((num2), (((ZoneGmCmdGetInfoArrangeReplaceLogicMsg)(this)).ScheduleSubtype.GetHashCode()));
						goto IL_018e;
					}
					IL_0183:
					num = 7;
					continue;
					IL_018e:
					num = 6;
					continue;
					IL_009e:
					num = 0;
					continue;
					IL_0039:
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
			int num = 5;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					return;
				case 0:
					if (((ZoneGmCmdGetInfoArrangeReplaceLogicMsg)(this)).ScheduleSubtype != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0174;
				default:
					if (((ZoneGmCmdGetInfoArrangeReplaceLogicMsg)(this)).ScheduleType != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0102;
				case 7:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 2:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGmCmdGetInfoArrangeReplaceLogicMsg)(this)).ScheduleSubtype));
					goto IL_0174;
				case 9:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGmCmdGetInfoArrangeReplaceLogicMsg)(this)).LogicPoolId));
					break;
				case 6:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGmCmdGetInfoArrangeReplaceLogicMsg)(this)).ScheduleType));
					goto IL_0102;
				case 4:
					if (((ZoneGmCmdGetInfoArrangeReplaceLogicMsg)(this)).LogicPoolIndex != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0118;
				case 1:
					if (((ZoneGmCmdGetInfoArrangeReplaceLogicMsg)(this)).LogicPoolId != 0)
					{
						num = 9;
						continue;
					}
					break;
				case 8:
					{
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneGmCmdGetInfoArrangeReplaceLogicMsg)(this)).LogicPoolIndex));
						goto IL_0118;
					}
					IL_0118:
					num = 3;
					continue;
					IL_0174:
					num = 1;
					continue;
					IL_0102:
					num = 0;
					continue;
				}
				num = 4;
			}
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
				default:
					num2 = 0;
					if (((ZoneGmCmdGetInfoArrangeReplaceLogicMsg)(this)).ScheduleType != 0)
					{
						num = 7;
						continue;
					}
					goto IL_01b5;
				case 5:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 9:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((ZoneGmCmdGetInfoArrangeReplaceLogicMsg)(this)).LogicPoolIndex))))));
					goto IL_0057;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneGmCmdGetInfoArrangeReplaceLogicMsg)(this)).ScheduleSubtype))));
					goto IL_0195;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneGmCmdGetInfoArrangeReplaceLogicMsg)(this)).LogicPoolId));
					goto IL_01dd;
				case 7:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneGmCmdGetInfoArrangeReplaceLogicMsg)(this)).ScheduleType));
					goto IL_01b5;
				case 6:
					if (((ZoneGmCmdGetInfoArrangeReplaceLogicMsg)(this)).LogicPoolId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_01dd;
				case 1:
					if (((ZoneGmCmdGetInfoArrangeReplaceLogicMsg)(this)).LogicPoolIndex != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0057;
				case 8:
					{
						if (((ZoneGmCmdGetInfoArrangeReplaceLogicMsg)(this)).ScheduleSubtype != 0)
						{
							num = 0;
							continue;
						}
						goto IL_0195;
					}
					IL_01b5:
					num = 8;
					continue;
					IL_01dd:
					num = 1;
					continue;
					IL_0195:
					num = 6;
					continue;
					IL_0057:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneGmCmdGetInfoArrangeReplaceLogicMsg other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_251_default;
			__obf_state_251_4:
				((ZoneGmCmdGetInfoArrangeReplaceLogicMsg)(this)).LogicPoolId = (((ZoneGmCmdGetInfoArrangeReplaceLogicMsg)(other)).LogicPoolId);
				goto IL_00ef;
			__obf_state_251_5:
				if (((ZoneGmCmdGetInfoArrangeReplaceLogicMsg)(other)).LogicPoolId != 0)
				{
					goto __obf_state_251_4;
				}
				goto IL_00ef;
			__obf_state_251_7:
				if (((ZoneGmCmdGetInfoArrangeReplaceLogicMsg)(other)).LogicPoolIndex != 0)
				{
					goto __obf_state_251_3;
				}
				goto IL_00e4;
			__obf_state_251_6:
				((ZoneGmCmdGetInfoArrangeReplaceLogicMsg)(this)).ScheduleSubtype = (((ZoneGmCmdGetInfoArrangeReplaceLogicMsg)(other)).ScheduleSubtype);
				goto IL_0137;
			__obf_state_251_2:
				((ZoneGmCmdGetInfoArrangeReplaceLogicMsg)(this)).ScheduleType = (((ZoneGmCmdGetInfoArrangeReplaceLogicMsg)(other)).ScheduleType);
				goto IL_0143;
			__obf_state_251_1:
				if (((ZoneGmCmdGetInfoArrangeReplaceLogicMsg)(other)).ScheduleSubtype != 0)
				{
					goto __obf_state_251_6;
				}
				goto IL_0137;
			__obf_state_251_3:
				((ZoneGmCmdGetInfoArrangeReplaceLogicMsg)(this)).LogicPoolIndex = (((ZoneGmCmdGetInfoArrangeReplaceLogicMsg)(other)).LogicPoolIndex);
				goto IL_00e4;
			__obf_state_251_default:
				if (((ZoneGmCmdGetInfoArrangeReplaceLogicMsg)(other)).ScheduleType != 0)
				{
					goto __obf_state_251_2;
				}
				goto IL_0143;
			__obf_state_251_8:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00ef:
				goto __obf_state_251_7;
			IL_0143:
				goto __obf_state_251_1;
			IL_0137:
				goto __obf_state_251_5;
			IL_00e4:
				goto __obf_state_251_8;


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
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 7;
						continue;
					case 9:
						((ZoneGmCmdGetInfoArrangeReplaceLogicMsg)(this)).LogicPoolId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 10:
						num = ((num2 == (uint)8) ? 0 : 1);
						continue;
					case 0:
						((ZoneGmCmdGetInfoArrangeReplaceLogicMsg)(this)).ScheduleType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 <= (uint)16) ? 10 : 3);
						continue;
					case 8:
						if (num2 == (uint)32)
						{
							num = 6;
							continue;
						}
						goto IL_017c;
					case 2:
						((ZoneGmCmdGetInfoArrangeReplaceLogicMsg)(this)).ScheduleSubtype = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 6:
						((ZoneGmCmdGetInfoArrangeReplaceLogicMsg)(this)).LogicPoolIndex = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						num = ((num2 == (uint)(24)) ? 9 : 8);
						continue;
					case 1:
						{
							if (num2 != (uint)16)
							{
								goto IL_017c;
							}
							num = 2;
							continue;
						}
						IL_017c:
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}
