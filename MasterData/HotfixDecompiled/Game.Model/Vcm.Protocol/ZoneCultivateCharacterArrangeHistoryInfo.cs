namespace Vcm.Protocol
{
	public sealed class ZoneCultivateCharacterArrangeHistoryInfo : IMessage<ZoneCultivateCharacterArrangeHistoryInfo>, IMessage, IEquatable<ZoneCultivateCharacterArrangeHistoryInfo>, IDeepCloneable<ZoneCultivateCharacterArrangeHistoryInfo>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<ZoneCultivateCharacterArrangeHistoryInfo> _parser = new MessageParser<ZoneCultivateCharacterArrangeHistoryInfo>(() => new ZoneCultivateCharacterArrangeHistoryInfo());

		private UnknownFieldSet _unknownFields;

		public const int ScheduleTypeFieldNumber = 1;

		private int scheduleType_;

		public const int ScheduleSubtypeFieldNumber = 2;

		private int scheduleSubtype_;

		public const int ScheduleIdFieldNumber = 3;

		private int scheduleId_;

		public const int StatusFieldNumber = 4;

		private int status_;

		[DebuggerNonUserCode]
		public static MessageParser<ZoneCultivateCharacterArrangeHistoryInfo> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(ModuleCultivateReflection.Descriptor)).MessageTypes[22];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => ZoneCultivateCharacterArrangeHistoryInfo.Descriptor;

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
		public int Status
		{
			get
			{
				return status_;
			}
			set
			{
				status_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCharacterArrangeHistoryInfo()
		{
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCharacterArrangeHistoryInfo(ZoneCultivateCharacterArrangeHistoryInfo other)
			: this()
		{
			scheduleType_ = other.scheduleType_;
			scheduleSubtype_ = other.scheduleSubtype_;
			scheduleId_ = other.scheduleId_;
			status_ = other.status_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ZoneCultivateCharacterArrangeHistoryInfo Clone()
		{
			return new ZoneCultivateCharacterArrangeHistoryInfo(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((ZoneCultivateCharacterArrangeHistoryInfo)(this)).Equals((ZoneCultivateCharacterArrangeHistoryInfo)(other as ZoneCultivateCharacterArrangeHistoryInfo));
		}

		[DebuggerNonUserCode]
		public bool Equals(ZoneCultivateCharacterArrangeHistoryInfo other)
		{
			int num = ((other == null) ? 3 : 1);
			while (true)
			{
				switch (num)
				{
				case 7:
					return (byte)(0) != 0;
				case 5:
					num = ((((ZoneCultivateCharacterArrangeHistoryInfo)(this)).ScheduleId != ((ZoneCultivateCharacterArrangeHistoryInfo)(other)).ScheduleId) ? 2 : 8);
					break;
				case 1:
					num = ((other != this) ? 10 : 9);
					break;
				case 10:
					num = ((((ZoneCultivateCharacterArrangeHistoryInfo)(this)).ScheduleType == ((ZoneCultivateCharacterArrangeHistoryInfo)(other)).ScheduleType) ? 6 : 0);
					break;
				case 11:
					return (byte)(0) != 0;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 9:
					return (byte)(1) != 0;
				case 8:
					num = ((((ZoneCultivateCharacterArrangeHistoryInfo)(this)).Status != ((ZoneCultivateCharacterArrangeHistoryInfo)(other)).Status) ? 7 : 4);
					break;
				case 6:
					num = ((((ZoneCultivateCharacterArrangeHistoryInfo)(this)).ScheduleSubtype != ((ZoneCultivateCharacterArrangeHistoryInfo)(other)).ScheduleSubtype) ? 11 : 5);
					break;
				case 4:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 8;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((ZoneCultivateCharacterArrangeHistoryInfo)(this)).ScheduleType != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0155;
				case 3:
					if (((ZoneCultivateCharacterArrangeHistoryInfo)(this)).Status != 0)
					{
						num = 2;
						continue;
					}
					goto IL_010c;
				case 5:
					num2 ^= ((ZoneCultivateCharacterArrangeHistoryInfo)(this)).ScheduleSubtype.GetHashCode();
					goto IL_0092;
				case 7:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 4:
					if (((ZoneCultivateCharacterArrangeHistoryInfo)(this)).ScheduleId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_009d;
				case 6:
					num2 ^= ((ZoneCultivateCharacterArrangeHistoryInfo)(this)).ScheduleType.GetHashCode();
					goto IL_0155;
				case 9:
					if (((ZoneCultivateCharacterArrangeHistoryInfo)(this)).ScheduleSubtype != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0092;
				case 2:
					num2 ^= ((ZoneCultivateCharacterArrangeHistoryInfo)(this)).Status.GetHashCode();
					goto IL_010c;
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 0:
					{
						num2 ^= ((ZoneCultivateCharacterArrangeHistoryInfo)(this)).ScheduleId.GetHashCode();
						goto IL_009d;
					}
					IL_0155:
					num = 9;
					continue;
					IL_010c:
					num = 7;
					continue;
					IL_009d:
					num = 3;
					continue;
					IL_0092:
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
						goto __obf_state_645_default;
			__obf_state_645_8:
				if (((ZoneCultivateCharacterArrangeHistoryInfo)(this)).ScheduleSubtype != 0)
				{
					goto __obf_state_645_5;
				}
				goto IL_00ba;
			__obf_state_645_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCharacterArrangeHistoryInfo)(this)).ScheduleId));
				goto IL_0128;
			__obf_state_645_7:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_645_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCharacterArrangeHistoryInfo)(this)).ScheduleSubtype));
				goto IL_00ba;
			__obf_state_645_6:
				if (((ZoneCultivateCharacterArrangeHistoryInfo)(this)).ScheduleId != 0)
				{
					goto __obf_state_645_0;
				}
				goto IL_0128;
			__obf_state_645_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCharacterArrangeHistoryInfo)(this)).ScheduleType));
				goto IL_00df;
			__obf_state_645_1:
				if (((ZoneCultivateCharacterArrangeHistoryInfo)(this)).Status != 0)
				{
					goto __obf_state_645_2;
				}
				goto IL_00f5;
			__obf_state_645_4:
				if (_unknownFields != null)
				{
					goto __obf_state_645_7;
				}
				return;
			__obf_state_645_default:
				if (((ZoneCultivateCharacterArrangeHistoryInfo)(this)).ScheduleType != 0)
				{
					goto __obf_state_645_3;
				}
				goto IL_00df;
			__obf_state_645_2:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((ZoneCultivateCharacterArrangeHistoryInfo)(this)).Status));
					goto IL_00f5;
				}
			IL_0128:
				goto __obf_state_645_1;
			IL_00f5:
				goto __obf_state_645_4;
			IL_00df:
				goto __obf_state_645_8;
			IL_00ba:
				goto __obf_state_645_6;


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
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateCharacterArrangeHistoryInfo)(this)).ScheduleType));
					goto IL_00e4;
				case 7:
					if (_unknownFields != null)
					{
						num = 8;
						continue;
					}
					break;
				case 0:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateCharacterArrangeHistoryInfo)(this)).ScheduleSubtype))));
					goto IL_00b1;
				case 1:
					if (((ZoneCultivateCharacterArrangeHistoryInfo)(this)).ScheduleSubtype != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00b1;
				case 8:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				default:
					num2 = 0;
					if (((ZoneCultivateCharacterArrangeHistoryInfo)(this)).ScheduleType != 0)
					{
						num = 6;
						continue;
					}
					goto IL_00e4;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateCharacterArrangeHistoryInfo)(this)).ScheduleId));
					goto IL_00a6;
				case 9:
					if (((ZoneCultivateCharacterArrangeHistoryInfo)(this)).ScheduleId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00a6;
				case 3:
					if (((ZoneCultivateCharacterArrangeHistoryInfo)(this)).Status != 0)
					{
						num = 4;
						continue;
					}
					goto IL_012d;
				case 4:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((ZoneCultivateCharacterArrangeHistoryInfo)(this)).Status));
						goto IL_012d;
					}
					IL_00b1:
					num = 9;
					continue;
					IL_012d:
					num = 7;
					continue;
					IL_00a6:
					num = 3;
					continue;
					IL_00e4:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ZoneCultivateCharacterArrangeHistoryInfo other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_646_default;
			__obf_state_646_3:
				((ZoneCultivateCharacterArrangeHistoryInfo)(this)).ScheduleType = (((ZoneCultivateCharacterArrangeHistoryInfo)(other)).ScheduleType);
				goto IL_00b1;
			__obf_state_646_2:
				if (((ZoneCultivateCharacterArrangeHistoryInfo)(other)).ScheduleSubtype != 0)
				{
					goto __obf_state_646_1;
				}
				goto IL_0042;
			__obf_state_646_0:
				if (((ZoneCultivateCharacterArrangeHistoryInfo)(other)).Status != 0)
				{
					goto __obf_state_646_4;
				}
				goto IL_004a;
			__obf_state_646_default:
				if (((ZoneCultivateCharacterArrangeHistoryInfo)(other)).ScheduleType != 0)
				{
					goto __obf_state_646_3;
				}
				goto IL_00b1;
			__obf_state_646_4:
				((ZoneCultivateCharacterArrangeHistoryInfo)(this)).Status = (((ZoneCultivateCharacterArrangeHistoryInfo)(other)).Status);
				goto IL_004a;
			__obf_state_646_1:
				((ZoneCultivateCharacterArrangeHistoryInfo)(this)).ScheduleSubtype = (((ZoneCultivateCharacterArrangeHistoryInfo)(other)).ScheduleSubtype);
				goto IL_0042;
			__obf_state_646_6:
				((ZoneCultivateCharacterArrangeHistoryInfo)(this)).ScheduleId = (((ZoneCultivateCharacterArrangeHistoryInfo)(other)).ScheduleId);
				goto IL_003a;
			__obf_state_646_5:
				if (((ZoneCultivateCharacterArrangeHistoryInfo)(other)).ScheduleId != 0)
				{
					goto __obf_state_646_6;
				}
				goto IL_003a;
			__obf_state_646_7:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00b1:
				goto __obf_state_646_2;
			IL_003a:
				goto __obf_state_646_0;
			IL_0042:
				goto __obf_state_646_5;
			IL_004a:
				goto __obf_state_646_7;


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
				int num = 4;
				while (true)
				{
					switch (num)
					{
					case 3:
						((ZoneCultivateCharacterArrangeHistoryInfo)(this)).ScheduleType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 5;
							continue;
						}
						return;
					case 9:
						((ZoneCultivateCharacterArrangeHistoryInfo)(this)).ScheduleSubtype = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						((ZoneCultivateCharacterArrangeHistoryInfo)(this)).Status = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						num = ((num2 != (uint)8) ? 0 : 3);
						continue;
					case 10:
						if (num2 != (uint)32)
						{
							goto IL_00af;
						}
						num = 2;
						continue;
					default:
						num = ((num2 > (uint)16) ? 7 : 1);
						continue;
					case 6:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 8:
						((ZoneCultivateCharacterArrangeHistoryInfo)(this)).ScheduleId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						if (num2 == (uint)16)
						{
							num = 9;
							continue;
						}
						goto IL_00af;
					case 7:
						{
							num = ((num2 != (uint)(24)) ? 10 : 8);
							continue;
						}
						IL_00af:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}
