namespace Cfg.Syscommon
{
	public sealed class CSysConditionConf : IMessage<CSysConditionConf>, IMessage, IEquatable<CSysConditionConf>, IDeepCloneable<CSysConditionConf>, IBufferMessage
	{
		private static readonly MessageParser<CSysConditionConf> _parser = new MessageParser<CSysConditionConf>(() => new CSysConditionConf());

		private UnknownFieldSet _unknownFields;

		public const int ConditionIdFieldNumber = 1;

		private int conditionId_;

		public const int BeginTimeFieldNumber = 2;

		private long beginTime_;

		public const int EndTimeFieldNumber = 3;

		private long endTime_;

		public const int SysIdFieldNumber = 4;

		private int sysId_;

		public const int ZoneAllFieldNumber = 5;

		private int zoneAll_;

		public const int ZoneListFieldNumber = 6;

		private static readonly FieldCodec<global::Cfg.All.Vector2> _repeated_zoneList_codec = FieldCodec.ForMessage(((uint)(50)), (MessageParser<Cfg.All.Vector2>)(Cfg.All.Vector2.Parser));

		private readonly RepeatedField<global::Cfg.All.Vector2> zoneList_ = new RepeatedField<global::Cfg.All.Vector2>();

		[DebuggerNonUserCode]
		public static MessageParser<CSysConditionConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgSyscommonReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CSysConditionConf.Descriptor;

		[DebuggerNonUserCode]
		public int ConditionId
		{
			get
			{
				return conditionId_;
			}
			set
			{
				conditionId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long BeginTime
		{
			get
			{
				return beginTime_;
			}
			set
			{
				beginTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long EndTime
		{
			get
			{
				return endTime_;
			}
			set
			{
				endTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SysId
		{
			get
			{
				return sysId_;
			}
			set
			{
				sysId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ZoneAll
		{
			get
			{
				return zoneAll_;
			}
			set
			{
				zoneAll_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<global::Cfg.All.Vector2> ZoneList => zoneList_;

		[DebuggerNonUserCode]
		public CSysConditionConf()
		{
		}

		[DebuggerNonUserCode]
		public CSysConditionConf(CSysConditionConf other)
			: this()
		{
			conditionId_ = other.conditionId_;
			beginTime_ = other.beginTime_;
			endTime_ = other.endTime_;
			sysId_ = other.sysId_;
			zoneAll_ = other.zoneAll_;
			zoneList_ = ((RepeatedField<Cfg.All.Vector2>)(other.zoneList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CSysConditionConf Clone()
		{
			return new CSysConditionConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CSysConditionConf)(this)).Equals((CSysConditionConf)(other as CSysConditionConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(CSysConditionConf other)
		{
			int num = ((other == null) ? 10 : 11);
			while (true)
			{
				switch (num)
				{
				case 9:
					return (byte)(0) != 0;
				case 11:
					num = ((other != this) ? 8 : 1);
					break;
				case 3:
					return (byte)(0) != 0;
				case 8:
					num = ((((CSysConditionConf)(this)).ConditionId != ((CSysConditionConf)(other)).ConditionId) ? 15 : 5);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(1) != 0;
				case 12:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((((CSysConditionConf)(this)).EndTime != ((CSysConditionConf)(other)).EndTime) ? 9 : 6);
					break;
				case 13:
					num = ((!((RepeatedField<Cfg.All.Vector2>)(zoneList_)).Equals((RepeatedField<Cfg.All.Vector2>)(other.zoneList_))) ? 7 : 4);
					break;
				case 7:
					return (byte)(0) != 0;
				case 6:
					num = ((((CSysConditionConf)(this)).SysId != ((CSysConditionConf)(other)).SysId) ? 14 : 0);
					break;
				case 15:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 14:
					return (byte)(0) != 0;
				case 0:
					num = ((((CSysConditionConf)(this)).ZoneAll != ((CSysConditionConf)(other)).ZoneAll) ? 3 : 13);
					break;
				case 5:
					num = ((((CSysConditionConf)(this)).BeginTime != ((CSysConditionConf)(other)).BeginTime) ? 12 : 2);
					break;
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
				case 10:
					if (((CSysConditionConf)(this)).ZoneAll != 0)
					{
						num = 1;
						continue;
					}
					goto IL_003e;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((CSysConditionConf)(this)).ConditionId != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0084;
				case 11:
					num2 ^= zoneList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 8:
					num2 ^= ((CSysConditionConf)(this)).ConditionId.GetHashCode();
					goto IL_0084;
				case 6:
					if (((CSysConditionConf)(this)).BeginTime != 0L)
					{
						num = 0;
						continue;
					}
					goto IL_00d0;
				case 1:
					num2 ^= ((CSysConditionConf)(this)).ZoneAll.GetHashCode();
					goto IL_003e;
				case 9:
					if (((CSysConditionConf)(this)).SysId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_01cf;
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 5:
					num2 = ExprUtility.Xor((num2), (((CSysConditionConf)(this)).EndTime.GetHashCode()));
					goto IL_0135;
				case 7:
					num2 ^= ((CSysConditionConf)(this)).SysId.GetHashCode();
					goto IL_01cf;
				case 2:
					if (((CSysConditionConf)(this)).EndTime != 0L)
					{
						num = 5;
						continue;
					}
					goto IL_0135;
				case 0:
					{
						num2 ^= ((CSysConditionConf)(this)).BeginTime.GetHashCode();
						goto IL_00d0;
					}
					IL_0135:
					num = 9;
					continue;
					IL_003e:
					num = 11;
					continue;
					IL_01cf:
					num = 10;
					continue;
					IL_0084:
					num = 6;
					continue;
					IL_00d0:
					num = 2;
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
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 5:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 11:
					((RepeatedField<Cfg.All.Vector2>)(zoneList_)).WriteTo(ref output, (FieldCodec<Cfg.All.Vector2>)(_repeated_zoneList_codec));
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					return;
				case 9:
					if (((CSysConditionConf)(this)).ZoneAll != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0067;
				case 6:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((CSysConditionConf)(this)).BeginTime));
					goto IL_0041;
				case 10:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((CSysConditionConf)(this)).EndTime));
					goto IL_00b1;
				case 7:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CSysConditionConf)(this)).SysId));
					break;
				default:
					if (((CSysConditionConf)(this)).ConditionId != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0077;
				case 8:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CSysConditionConf)(this)).ConditionId));
					goto IL_0077;
				case 4:
					if (((CSysConditionConf)(this)).BeginTime != 0L)
					{
						num = 6;
						continue;
					}
					goto IL_0041;
				case 2:
					if (((CSysConditionConf)(this)).EndTime != 0L)
					{
						num = 10;
						continue;
					}
					goto IL_00b1;
				case 0:
					if (((CSysConditionConf)(this)).SysId != 0)
					{
						num = 7;
						continue;
					}
					break;
				case 1:
					{
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((878968331), (-878968291)))));
						((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CSysConditionConf)(this)).ZoneAll));
						goto IL_0067;
					}
					IL_0067:
					num = 11;
					continue;
					IL_0077:
					num = 4;
					continue;
					IL_00b1:
					num = 0;
					continue;
					IL_0041:
					num = 2;
					continue;
				}
				num = 9;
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
				case 1:
					if (((CSysConditionConf)(this)).ZoneAll != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0201;
				default:
					num2 = 0;
					if (((CSysConditionConf)(this)).ConditionId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_01e7;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CSysConditionConf)(this)).SysId));
					goto IL_0226;
				case 0:
					if (((CSysConditionConf)(this)).SysId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0226;
				case 8:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt64Size((((CSysConditionConf)(this)).EndTime))));
					goto IL_023c;
				case 10:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((CSysConditionConf)(this)).ConditionId))))));
					goto IL_01e7;
				case 11:
					num2 += ((RepeatedField<Cfg.All.Vector2>)(zoneList_)).CalculateSize((FieldCodec<Cfg.All.Vector2>)(_repeated_zoneList_codec));
					if (_unknownFields != null)
					{
						num = 10;
						continue;
					}
					break;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt64Size((((CSysConditionConf)(this)).BeginTime));
					goto IL_01a0;
				case 4:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CSysConditionConf)(this)).ZoneAll));
					goto IL_0201;
				case 6:
					if (((CSysConditionConf)(this)).EndTime != 0L)
					{
						num = 8;
						continue;
					}
					goto IL_023c;
				case 9:
					{
						if (((CSysConditionConf)(this)).BeginTime != 0L)
						{
							num = 7;
							continue;
						}
						goto IL_01a0;
					}
					IL_0201:
					num = 11;
					continue;
					IL_01a0:
					num = 6;
					continue;
					IL_01e7:
					num = 9;
					continue;
					IL_023c:
					num = 0;
					continue;
					IL_0226:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CSysConditionConf other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_371_default;
			__obf_state_371_0:
				if (((CSysConditionConf)(other)).EndTime != 0L)
				{
					goto __obf_state_371_2;
				}
				goto IL_00ee;
			__obf_state_371_default:
				if (((CSysConditionConf)(other)).ConditionId != 0)
				{
					goto __obf_state_371_6;
				}
				goto IL_003f;
			__obf_state_371_10:
				((CSysConditionConf)(this)).ZoneAll = (((CSysConditionConf)(other)).ZoneAll);
				goto IL_0079;
			__obf_state_371_3:
				if (((CSysConditionConf)(other)).BeginTime != 0L)
				{
					goto __obf_state_371_7;
				}
				goto IL_010e;
			__obf_state_371_2:
				((CSysConditionConf)(this)).EndTime = (((CSysConditionConf)(other)).EndTime);
				goto IL_00ee;
			__obf_state_371_1:
				if (((CSysConditionConf)(other)).ZoneAll != 0)
				{
					goto __obf_state_371_10;
				}
				goto IL_0079;
			__obf_state_371_4:
				((CSysConditionConf)(this)).SysId = (((CSysConditionConf)(other)).SysId);
				goto IL_00c6;
			__obf_state_371_8:
				if (((CSysConditionConf)(other)).SysId != 0)
				{
					goto __obf_state_371_4;
				}
				goto IL_00c6;
			__obf_state_371_7:
				((CSysConditionConf)(this)).BeginTime = (((CSysConditionConf)(other)).BeginTime);
				goto IL_010e;
			__obf_state_371_6:
				((CSysConditionConf)(this)).ConditionId = (((CSysConditionConf)(other)).ConditionId);
				goto IL_003f;
			__obf_state_371_9:
				{
					((RepeatedField<Cfg.All.Vector2>)(zoneList_)).Add((IEnumerable<Cfg.All.Vector2>)(other.zoneList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00ee:
				goto __obf_state_371_8;
			IL_00c6:
				goto __obf_state_371_1;
			IL_003f:
				goto __obf_state_371_3;
			IL_010e:
				goto __obf_state_371_0;
			IL_0079:
				goto __obf_state_371_9;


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
					case 10:
						if (num2 == (uint)(24))
						{
							num = 3;
							continue;
						}
						goto IL_017b;
					case 9:
						num = ((num2 != (uint)16) ? 10 : 2);
						continue;
					case 8:
						num = ((num2 != (uint)8) ? 9 : 12);
						continue;
					case 7:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 13;
						continue;
					case 0:
						num = ((num2 == (uint)(40)) ? 6 : 14);
						continue;
					case 1:
						((RepeatedField<Cfg.All.Vector2>)(zoneList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.All.Vector2>)(_repeated_zoneList_codec));
						break;
					default:
						num = ((num2 > (uint)(24)) ? 11 : 8);
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 11:
						num = ((num2 != (uint)32) ? 0 : 4);
						continue;
					case 6:
						((CSysConditionConf)(this)).ZoneAll = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						((CSysConditionConf)(this)).SysId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						((CSysConditionConf)(this)).EndTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 12:
						((CSysConditionConf)(this)).ConditionId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 14:
						if (num2 != (uint)(50))
						{
							goto IL_017b;
						}
						num = 1;
						continue;
					case 2:
						{
							((CSysConditionConf)(this)).BeginTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
							break;
						}
						IL_017b:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}
