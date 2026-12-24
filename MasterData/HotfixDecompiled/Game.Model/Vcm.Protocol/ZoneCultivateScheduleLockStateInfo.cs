namespace Vcm.Protocol
{
	public sealed class ZoneCultivateScheduleLockStateInfo : IMessage<ZoneCultivateScheduleLockStateInfo>, IMessage, IEquatable<ZoneCultivateScheduleLockStateInfo>, IDeepCloneable<ZoneCultivateScheduleLockStateInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateScheduleLockStateInfo> _parser = new MessageParser<ZoneCultivateScheduleLockStateInfo>(() => new ZoneCultivateScheduleLockStateInfo());

		private UnknownFieldSet _unknownFields;

		public const int ScheduleTypeFieldNumber = 1;

		private int scheduleType_;

		public const int ScheduleSubtypeFieldNumber = 2;

		private int scheduleSubtype_;

		public const int LockStatusFieldNumber = 3;

		private int lockStatus_;

		public const int LockReasonFieldNumber = 4;

		private int lockReason_;

		public const int LockReasonIdFieldNumber = 5;

		private int lockReasonId_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateScheduleLockStateInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[14];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateScheduleLockStateInfo.Descriptor;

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
		public int LockStatus
		{
			get
			{
				return lockStatus_;
			}
			set
			{
				lockStatus_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int LockReason
		{
			get
			{
				return lockReason_;
			}
			set
			{
				lockReason_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int LockReasonId
		{
			get
			{
				return lockReasonId_;
			}
			set
			{
				lockReasonId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateScheduleLockStateInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateScheduleLockStateInfo(ZoneCultivateScheduleLockStateInfo other)
			: this()
		{
			scheduleType_ = other.scheduleType_;
			scheduleSubtype_ = other.scheduleSubtype_;
			lockStatus_ = other.lockStatus_;
			lockReason_ = other.lockReason_;
			lockReasonId_ = other.lockReasonId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateScheduleLockStateInfo Clone()
		{
			return new ZoneCultivateScheduleLockStateInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateScheduleLockStateInfo)(this)).Equals((ZoneCultivateScheduleLockStateInfo)(other as ZoneCultivateScheduleLockStateInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateScheduleLockStateInfo other)
		{
			int num = ((other != null) ? 0 : 9);
			while (true)
			{
				switch (num)
				{
				case 6:
					num = ((((ZoneCultivateScheduleLockStateInfo)(this)).LockReason != ((ZoneCultivateScheduleLockStateInfo)(other)).LockReason) ? 5 : 11);
					break;
				case 1:
					num = ((((ZoneCultivateScheduleLockStateInfo)(this)).ScheduleSubtype == ((ZoneCultivateScheduleLockStateInfo)(other)).ScheduleSubtype) ? 13 : 8);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((other != this) ? 10 : 2);
					break;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					num = ((((ZoneCultivateScheduleLockStateInfo)(this)).ScheduleType == ((ZoneCultivateScheduleLockStateInfo)(other)).ScheduleType) ? 1 : 3);
					break;
				case 11:
					num = ((((ZoneCultivateScheduleLockStateInfo)(this)).LockReasonId == ((ZoneCultivateScheduleLockStateInfo)(other)).LockReasonId) ? 12 : 7);
					break;
				default:
					return (byte)(0) != 0;
				case 13:
					num = ((((ZoneCultivateScheduleLockStateInfo)(this)).LockStatus == ((ZoneCultivateScheduleLockStateInfo)(other)).LockStatus) ? 6 : 4);
					break;
				case 7:
					return (byte)(0) != 0;
				case 2:
					return (byte)(1) != 0;
				case 4:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 12:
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
				case 7:
					if (((ZoneCultivateScheduleLockStateInfo)(this)).LockReason != 0)
					{
						num = 3;
						continue;
					}
					goto IL_011e;
				case 5:
					if (_unknownFields != null)
					{
						num = 11;
						continue;
					}
					break;
				case 6:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateScheduleLockStateInfo)(this)).ScheduleType.GetHashCode()));
					goto IL_00d7;
				case 3:
					num2 ^= ((ZoneCultivateScheduleLockStateInfo)(this)).LockReason.GetHashCode();
					goto IL_011e;
				case 2:
					num2 ^= ((ZoneCultivateScheduleLockStateInfo)(this)).LockReasonId.GetHashCode();
					goto IL_0041;
				default:
					num2 = 1;
					if (((ZoneCultivateScheduleLockStateInfo)(this)).ScheduleType != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00d7;
				case 4:
					if (((ZoneCultivateScheduleLockStateInfo)(this)).LockStatus != 0)
					{
						num = 8;
						continue;
					}
					goto IL_007b;
				case 10:
					if (((ZoneCultivateScheduleLockStateInfo)(this)).ScheduleSubtype != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0063;
				case 0:
					if (((ZoneCultivateScheduleLockStateInfo)(this)).LockReasonId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0041;
				case 11:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 8:
					num2 = ExprUtility.Xor((num2), (((ZoneCultivateScheduleLockStateInfo)(this)).LockStatus.GetHashCode()));
					goto IL_007b;
				case 9:
					{
						num2 ^= ((ZoneCultivateScheduleLockStateInfo)(this)).ScheduleSubtype.GetHashCode();
						goto IL_0063;
					}
					IL_00d7:
					num = 10;
					continue;
					IL_0063:
					num = 4;
					continue;
					IL_011e:
					num = 0;
					continue;
					IL_007b:
					num = 7;
					continue;
					IL_0041:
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
						goto __obf_state_631_default;
			__obf_state_631_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateScheduleLockStateInfo)(this)).ScheduleType));
				goto IL_0207;
			__obf_state_631_default:
				if (((ZoneCultivateScheduleLockStateInfo)(this)).ScheduleType != 0)
				{
					goto __obf_state_631_6;
				}
				goto IL_0207;
			__obf_state_631_1:
				if (((ZoneCultivateScheduleLockStateInfo)(this)).ScheduleSubtype != 0)
				{
					goto __obf_state_631_0;
				}
				goto IL_00fa;
			__obf_state_631_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateScheduleLockStateInfo)(this)).LockStatus));
				goto IL_017d;
			__obf_state_631_7:
				if (_unknownFields != null)
				{
					goto __obf_state_631_11;
				}
				return;
			__obf_state_631_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((878968331), (-878968291)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateScheduleLockStateInfo)(this)).LockReasonId));
				goto IL_0071;
			__obf_state_631_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateScheduleLockStateInfo)(this)).ScheduleSubtype));
				goto IL_00fa;
			__obf_state_631_2:
				if (((ZoneCultivateScheduleLockStateInfo)(this)).LockStatus != 0)
				{
					goto __obf_state_631_9;
				}
				goto IL_017d;
			__obf_state_631_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateScheduleLockStateInfo)(this)).LockReason));
				goto IL_01c2;
			__obf_state_631_5:
				if (((ZoneCultivateScheduleLockStateInfo)(this)).LockReasonId != 0)
				{
					goto __obf_state_631_4;
				}
				goto IL_0071;
			__obf_state_631_10:
				if (((ZoneCultivateScheduleLockStateInfo)(this)).LockReason != 0)
				{
					goto __obf_state_631_3;
				}
				goto IL_01c2;
			__obf_state_631_11:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_00fa:
				goto __obf_state_631_2;
			IL_01c2:
				goto __obf_state_631_5;
			IL_0071:
				goto __obf_state_631_7;
			IL_0207:
				goto __obf_state_631_1;
			IL_017d:
				goto __obf_state_631_10;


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
				case 10:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateScheduleLockStateInfo)(this)).LockReason));
					goto IL_0188;
				case 4:
					if (_unknownFields != null)
					{
						num = 10;
						continue;
					}
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((ZoneCultivateScheduleLockStateInfo)(this)).ScheduleType != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0172;
				case 9:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateScheduleLockStateInfo)(this)).ScheduleType))));
					goto IL_0172;
				case 8:
					if (((ZoneCultivateScheduleLockStateInfo)(this)).LockReason != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0188;
				case 5:
					if (((ZoneCultivateScheduleLockStateInfo)(this)).LockReasonId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_01df;
				case 2:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateScheduleLockStateInfo)(this)).LockStatus))));
					goto IL_0101;
				case 7:
					if (((ZoneCultivateScheduleLockStateInfo)(this)).ScheduleSubtype != 0)
					{
						num = 11;
						continue;
					}
					goto IL_017d;
				case 11:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateScheduleLockStateInfo)(this)).ScheduleSubtype))));
					goto IL_017d;
				case 0:
					if (((ZoneCultivateScheduleLockStateInfo)(this)).LockStatus != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0101;
				case 3:
					{
						num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((ZoneCultivateScheduleLockStateInfo)(this)).LockReasonId))))));
						goto IL_01df;
					}
					IL_0172:
					num = 7;
					continue;
					IL_017d:
					num = 0;
					continue;
					IL_0101:
					num = 8;
					continue;
					IL_01df:
					num = 4;
					continue;
					IL_0188:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateScheduleLockStateInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_632_default;
			__obf_state_632_1:
				if (((ZoneCultivateScheduleLockStateInfo)(other)).LockStatus != 0)
				{
					goto __obf_state_632_9;
				}
				goto IL_0123;
			__obf_state_632_7:
				((ZoneCultivateScheduleLockStateInfo)(this)).LockReasonId = (((ZoneCultivateScheduleLockStateInfo)(other)).LockReasonId);
				goto IL_0085;
			__obf_state_632_9:
				((ZoneCultivateScheduleLockStateInfo)(this)).LockStatus = (((ZoneCultivateScheduleLockStateInfo)(other)).LockStatus);
				goto IL_0123;
			__obf_state_632_default:
				if (((ZoneCultivateScheduleLockStateInfo)(other)).ScheduleType != 0)
				{
					goto __obf_state_632_4;
				}
				goto IL_00b7;
			__obf_state_632_0:
				((ZoneCultivateScheduleLockStateInfo)(this)).ScheduleSubtype = (((ZoneCultivateScheduleLockStateInfo)(other)).ScheduleSubtype);
				goto IL_0055;
			__obf_state_632_3:
				if (((ZoneCultivateScheduleLockStateInfo)(other)).LockReason != 0)
				{
					goto __obf_state_632_10;
				}
				goto IL_018b;
			__obf_state_632_10:
				((ZoneCultivateScheduleLockStateInfo)(this)).LockReason = (((ZoneCultivateScheduleLockStateInfo)(other)).LockReason);
				goto IL_018b;
			__obf_state_632_8:
				if (((ZoneCultivateScheduleLockStateInfo)(other)).ScheduleSubtype != 0)
				{
					goto __obf_state_632_0;
				}
				goto IL_0055;
			__obf_state_632_4:
				((ZoneCultivateScheduleLockStateInfo)(this)).ScheduleType = (((ZoneCultivateScheduleLockStateInfo)(other)).ScheduleType);
				goto IL_00b7;
			__obf_state_632_5:
				if (((ZoneCultivateScheduleLockStateInfo)(other)).LockReasonId != 0)
				{
					goto __obf_state_632_7;
				}
				goto IL_0085;
			__obf_state_632_2:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0085:
				goto __obf_state_632_2;
			IL_018b:
				goto __obf_state_632_5;
			IL_0055:
				goto __obf_state_632_1;
			IL_0123:
				goto __obf_state_632_3;
			IL_00b7:
				goto __obf_state_632_8;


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
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 10:
						((ZoneCultivateScheduleLockStateInfo)(this)).LockReasonId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						((ZoneCultivateScheduleLockStateInfo)(this)).LockStatus = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						num = ((num2 != (uint)32) ? 12 : 4);
						continue;
					case 12:
						if (num2 == (uint)(40))
						{
							num = 10;
							continue;
						}
						goto IL_00e4;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 8;
							continue;
						}
						return;
					case 9:
						if (num2 == (uint)16)
						{
							num = 11;
							continue;
						}
						goto IL_00e4;
					default:
						num = ((num2 > (uint)16) ? 5 : 1);
						continue;
					case 1:
						num = ((num2 == (uint)8) ? 7 : 9);
						continue;
					case 5:
						num = ((num2 != (uint)(24)) ? 6 : 2);
						continue;
					case 11:
						((ZoneCultivateScheduleLockStateInfo)(this)).ScheduleSubtype = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						((ZoneCultivateScheduleLockStateInfo)(this)).LockReason = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 7:
						{
							((ZoneCultivateScheduleLockStateInfo)(this)).ScheduleType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_00e4:
						num = 0;
						continue;
					}
					break;
				}
			}
		}
	}
}
