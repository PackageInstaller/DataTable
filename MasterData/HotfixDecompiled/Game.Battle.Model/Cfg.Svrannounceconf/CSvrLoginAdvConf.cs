namespace Cfg.Svrannounceconf
{
	public sealed class CSvrLoginAdvConf : IMessage<CSvrLoginAdvConf>, IMessage, IEquatable<CSvrLoginAdvConf>, IDeepCloneable<CSvrLoginAdvConf>, IBufferMessage
	{
		private static readonly MessageParser<CSvrLoginAdvConf> _parser = new MessageParser<CSvrLoginAdvConf>(() => new CSvrLoginAdvConf());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int PriorityFieldNumber = 2;

		private int priority_;

		public const int SysIdFieldNumber = 3;

		private int sysId_;

		public const int WeekDayFieldNumber = 4;

		private string weekDay_ = "";

		public const int BeginTimeFieldNumber = 5;

		private long beginTime_;

		public const int EndTimeFieldNumber = 6;

		private long endTime_;

		public const int RegBeginTimeFieldNumber = 7;

		private long regBeginTime_;

		public const int RegEndTimeFieldNumber = 8;

		private long regEndTime_;

		public const int ShowTimeFieldNumber = 9;

		private int showTime_;

		public const int ShowStartTimeFieldNumber = 10;

		private long showStartTime_;

		public const int ShowEndTimeFieldNumber = 11;

		private long showEndTime_;

		public const int WhiteListFieldNumber = 12;

		private string whiteList_ = "";

		public const int ZoneAllFieldNumber = 13;

		private int zoneAll_;

		public const int ZoneListFieldNumber = 14;

		private static readonly FieldCodec<global::Cfg.All.Vector2> _repeated_zoneList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((1108619749), (-1108619635))), (MessageParser<Cfg.All.Vector2>)(Cfg.All.Vector2.Parser));

		private readonly RepeatedField<global::Cfg.All.Vector2> zoneList_ = new RepeatedField<global::Cfg.All.Vector2>();

		public const int MinClientVerFieldNumber = 15;

		private int minClientVer_;

		public const int MaxClientVerFieldNumber = 16;

		private int maxClientVer_;

		public const int SysJumpFieldNumber = 17;

		private int sysJump_;

		public const int ClientWebJumpFieldNumber = 18;

		private string clientWebJump_ = "";

		[DebuggerNonUserCode]
		public static MessageParser<CSvrLoginAdvConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgSvrannounceconfReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1691519837), (0))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CSvrLoginAdvConf.Descriptor;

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
		public int Priority
		{
			get
			{
				return priority_;
			}
			set
			{
				priority_ = value;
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
		public string WeekDay
		{
			get
			{
				return weekDay_;
			}
			set
			{
				weekDay_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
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
		public long RegBeginTime
		{
			get
			{
				return regBeginTime_;
			}
			set
			{
				regBeginTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long RegEndTime
		{
			get
			{
				return regEndTime_;
			}
			set
			{
				regEndTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ShowTime
		{
			get
			{
				return showTime_;
			}
			set
			{
				showTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long ShowStartTime
		{
			get
			{
				return showStartTime_;
			}
			set
			{
				showStartTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long ShowEndTime
		{
			get
			{
				return showEndTime_;
			}
			set
			{
				showEndTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string WhiteList
		{
			get
			{
				return whiteList_;
			}
			set
			{
				whiteList_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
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
		public int MinClientVer
		{
			get
			{
				return minClientVer_;
			}
			set
			{
				minClientVer_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MaxClientVer
		{
			get
			{
				return maxClientVer_;
			}
			set
			{
				maxClientVer_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SysJump
		{
			get
			{
				return sysJump_;
			}
			set
			{
				sysJump_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string ClientWebJump
		{
			get
			{
				return clientWebJump_;
			}
			set
			{
				clientWebJump_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public CSvrLoginAdvConf()
		{
		}

		[DebuggerNonUserCode]
		public CSvrLoginAdvConf(CSvrLoginAdvConf other)
			: this()
		{
			id_ = other.id_;
			priority_ = other.priority_;
			sysId_ = other.sysId_;
			weekDay_ = other.weekDay_;
			beginTime_ = other.beginTime_;
			endTime_ = other.endTime_;
			regBeginTime_ = other.regBeginTime_;
			regEndTime_ = other.regEndTime_;
			showTime_ = other.showTime_;
			showStartTime_ = other.showStartTime_;
			showEndTime_ = other.showEndTime_;
			whiteList_ = other.whiteList_;
			zoneAll_ = other.zoneAll_;
			zoneList_ = ((RepeatedField<Cfg.All.Vector2>)(other.zoneList_)).Clone();
			minClientVer_ = other.minClientVer_;
			maxClientVer_ = other.maxClientVer_;
			sysJump_ = other.sysJump_;
			clientWebJump_ = other.clientWebJump_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CSvrLoginAdvConf Clone()
		{
			return new CSvrLoginAdvConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CSvrLoginAdvConf)(this)).Equals((CSvrLoginAdvConf)(other as CSvrLoginAdvConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(CSvrLoginAdvConf other)
		{
			int num = ((other != null) ? 1 : 24);
			while (true)
			{
				switch (num)
				{
				case 17:
					num = ((((CSvrLoginAdvConf)(this)).SysId == ((CSvrLoginAdvConf)(other)).SysId) ? 21 : 18);
					break;
				case 1:
					num = ((other == this) ? 3 : 2);
					break;
				case 9:
					return (byte)(0) != 0;
				case 21:
					num = ((!(((CSvrLoginAdvConf)(this)).WeekDay != ((CSvrLoginAdvConf)(other)).WeekDay)) ? 34 : 11);
					break;
				case 27:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 35:
					num = ((((CSvrLoginAdvConf)(this)).ShowTime != ((CSvrLoginAdvConf)(other)).ShowTime) ? 13 : 36);
					break;
				case 28:
					return (byte)(0) != 0;
				case 26:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 12:
					return (byte)(0) != 0;
				case 7:
					num = ((!(((CSvrLoginAdvConf)(this)).WhiteList != ((CSvrLoginAdvConf)(other)).WhiteList)) ? 38 : 27);
					break;
				case 0:
					return (byte)(0) != 0;
				case 38:
					num = ((((CSvrLoginAdvConf)(this)).ZoneAll != ((CSvrLoginAdvConf)(other)).ZoneAll) ? 10 : 22);
					break;
				case 25:
					num = ((!(((CSvrLoginAdvConf)(this)).ClientWebJump != ((CSvrLoginAdvConf)(other)).ClientWebJump)) ? 31 : 9);
					break;
				case 29:
					return (byte)(0) != 0;
				case 13:
					return (byte)(0) != 0;
				case 18:
					return (byte)(0) != 0;
				case 39:
					num = ((((CSvrLoginAdvConf)(this)).ShowEndTime == ((CSvrLoginAdvConf)(other)).ShowEndTime) ? 7 : 28);
					break;
				case 16:
					return (byte)(0) != 0;
				case 23:
					num = ((((CSvrLoginAdvConf)(this)).RegBeginTime != ((CSvrLoginAdvConf)(other)).RegBeginTime) ? 30 : 33);
					break;
				case 34:
					num = ((((CSvrLoginAdvConf)(this)).BeginTime == ((CSvrLoginAdvConf)(other)).BeginTime) ? 4 : 19);
					break;
				case 33:
					num = ((((CSvrLoginAdvConf)(this)).RegEndTime == ((CSvrLoginAdvConf)(other)).RegEndTime) ? 35 : 20);
					break;
				case 10:
					return (byte)(0) != 0;
				case 8:
					num = ((((CSvrLoginAdvConf)(this)).MaxClientVer == ((CSvrLoginAdvConf)(other)).MaxClientVer) ? 32 : 16);
					break;
				case 30:
					return (byte)(0) != 0;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
					num = ((((CSvrLoginAdvConf)(this)).EndTime == ((CSvrLoginAdvConf)(other)).EndTime) ? 23 : 6);
					break;
				case 19:
					return (byte)(0) != 0;
				case 37:
					num = ((((CSvrLoginAdvConf)(this)).Priority == ((CSvrLoginAdvConf)(other)).Priority) ? 17 : 29);
					break;
				case 5:
					return (byte)(0) != 0;
				case 11:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					num = ((((CSvrLoginAdvConf)(this)).Id != ((CSvrLoginAdvConf)(other)).Id) ? 26 : 37);
					break;
				case 22:
					num = ((!((RepeatedField<Cfg.All.Vector2>)(zoneList_)).Equals((RepeatedField<Cfg.All.Vector2>)(other.zoneList_))) ? 12 : 15);
					break;
				case 6:
					return (byte)(0) != 0;
				case 36:
					num = ((((CSvrLoginAdvConf)(this)).ShowStartTime != ((CSvrLoginAdvConf)(other)).ShowStartTime) ? 14 : 39);
					break;
				case 14:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 32:
					num = ((((CSvrLoginAdvConf)(this)).SysJump == ((CSvrLoginAdvConf)(other)).SysJump) ? 25 : 5);
					break;
				case 15:
					num = ((((CSvrLoginAdvConf)(this)).MinClientVer == ((CSvrLoginAdvConf)(other)).MinClientVer) ? 8 : 0);
					break;
				case 20:
					return (byte)(0) != 0;
				case 31:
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
					num2 ^= ((CSvrLoginAdvConf)(this)).ShowTime.GetHashCode();
					goto IL_0552;
				case 18:
					num2 = ExprUtility.Xor((num2), (((CSvrLoginAdvConf)(this)).ClientWebJump.GetHashCode()));
					goto IL_0462;
				case 13:
					num2 ^= ((CSvrLoginAdvConf)(this)).Priority.GetHashCode();
					goto IL_04c8;
				case 25:
					num2 ^= ((CSvrLoginAdvConf)(this)).RegBeginTime.GetHashCode();
					goto IL_0237;
				case 19:
					num2 = ExprUtility.Xor((num2), (((CSvrLoginAdvConf)(this)).ShowEndTime.GetHashCode()));
					goto IL_04ff;
				case 16:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 32:
					num2 ^= ((CSvrLoginAdvConf)(this)).SysJump.GetHashCode();
					goto IL_03b1;
				case 33:
					if (((CSvrLoginAdvConf)(this)).RegBeginTime != 0L)
					{
						num = 25;
						continue;
					}
					goto IL_0237;
				case 27:
					num2 ^= ((CSvrLoginAdvConf)(this)).EndTime.GetHashCode();
					goto IL_013a;
				case 1:
					if (((CSvrLoginAdvConf)(this)).ShowEndTime != 0L)
					{
						num = 19;
						continue;
					}
					goto IL_04ff;
				case 20:
					if (((CSvrLoginAdvConf)(this)).WhiteList.Length != 0)
					{
						num = 14;
						continue;
					}
					goto IL_038e;
				case 23:
					num2 = ExprUtility.Xor((num2), (((CSvrLoginAdvConf)(this)).MaxClientVer.GetHashCode()));
					goto IL_04d3;
				case 35:
					if (((CSvrLoginAdvConf)(this)).WeekDay.Length != 0)
					{
						num = 21;
						continue;
					}
					goto IL_01de;
				case 12:
					if (((CSvrLoginAdvConf)(this)).SysJump != 0)
					{
						num = 32;
						continue;
					}
					goto IL_03b1;
				case 30:
					num2 = ExprUtility.Xor((num2), (((CSvrLoginAdvConf)(this)).MinClientVer.GetHashCode()));
					goto IL_0457;
				case 6:
					if (((CSvrLoginAdvConf)(this)).BeginTime != 0L)
					{
						num = 31;
						continue;
					}
					goto IL_0145;
				case 4:
					if (((CSvrLoginAdvConf)(this)).SysId != 0)
					{
						num = 9;
						continue;
					}
					goto IL_00fe;
				case 10:
					if (((CSvrLoginAdvConf)(this)).ZoneAll != 0)
					{
						num = 11;
						continue;
					}
					goto IL_04f4;
				case 9:
					num2 = ExprUtility.Xor((num2), (((CSvrLoginAdvConf)(this)).SysId.GetHashCode()));
					goto IL_00fe;
				case 34:
					num2 ^= ((CSvrLoginAdvConf)(this)).Id.GetHashCode();
					goto IL_00f3;
				case 26:
					if (((CSvrLoginAdvConf)(this)).Priority != 0)
					{
						num = 13;
						continue;
					}
					goto IL_04c8;
				case 21:
					num2 ^= ((CSvrLoginAdvConf)(this)).WeekDay.GetHashCode();
					goto IL_01de;
				case 15:
					if (((CSvrLoginAdvConf)(this)).ShowTime != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0552;
				case 17:
					num2 = ExprUtility.Xor((num2), (zoneList_.GetHashCode()));
					if (((CSvrLoginAdvConf)(this)).MinClientVer != 0)
					{
						num = 30;
						continue;
					}
					goto IL_0457;
				case 5:
					if (_unknownFields != null)
					{
						num = 16;
						continue;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (((CSvrLoginAdvConf)(this)).RegEndTime.GetHashCode()));
					goto IL_01fb;
				default:
					num2 = 1;
					if (((CSvrLoginAdvConf)(this)).Id != 0)
					{
						num = 34;
						continue;
					}
					goto IL_00f3;
				case 11:
					num2 = ExprUtility.Xor((num2), (((CSvrLoginAdvConf)(this)).ZoneAll.GetHashCode()));
					goto IL_04f4;
				case 2:
					if (((CSvrLoginAdvConf)(this)).MaxClientVer != 0)
					{
						num = 23;
						continue;
					}
					goto IL_04d3;
				case 24:
					if (((CSvrLoginAdvConf)(this)).RegEndTime != 0L)
					{
						num = 0;
						continue;
					}
					goto IL_01fb;
				case 3:
					if (((CSvrLoginAdvConf)(this)).ShowStartTime != 0L)
					{
						num = 29;
						continue;
					}
					goto IL_01b8;
				case 22:
					if (((CSvrLoginAdvConf)(this)).EndTime != 0L)
					{
						num = 27;
						continue;
					}
					goto IL_013a;
				case 29:
					num2 ^= ((CSvrLoginAdvConf)(this)).ShowStartTime.GetHashCode();
					goto IL_01b8;
				case 14:
					num2 = ExprUtility.Xor((num2), (((CSvrLoginAdvConf)(this)).WhiteList.GetHashCode()));
					goto IL_038e;
				case 28:
					if (((CSvrLoginAdvConf)(this)).ClientWebJump.Length != 0)
					{
						num = 18;
						continue;
					}
					goto IL_0462;
				case 31:
					{
						num2 ^= ((CSvrLoginAdvConf)(this)).BeginTime.GetHashCode();
						goto IL_0145;
					}
					IL_013a:
					num = 33;
					continue;
					IL_01b8:
					num = 1;
					continue;
					IL_0552:
					num = 3;
					continue;
					IL_01fb:
					num = 15;
					continue;
					IL_03b1:
					num = 28;
					continue;
					IL_04ff:
					num = 20;
					continue;
					IL_00f3:
					num = 26;
					continue;
					IL_04f4:
					num = 17;
					continue;
					IL_0237:
					num = 24;
					continue;
					IL_00fe:
					num = 35;
					continue;
					IL_0145:
					num = 22;
					continue;
					IL_0457:
					num = 2;
					continue;
					IL_04c8:
					num = 4;
					continue;
					IL_01de:
					num = 6;
					continue;
					IL_04d3:
					num = 12;
					continue;
					IL_0462:
					num = 5;
					continue;
					IL_038e:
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
						goto __obf_state_397_default;
			__obf_state_397_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)98)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CSvrLoginAdvConf)(this)).WhiteList));
				goto IL_02d1;
			__obf_state_397_35:
				if (((CSvrLoginAdvConf)(this)).WeekDay.Length != 0)
				{
					goto __obf_state_397_29;
				}
				goto IL_00ac;
			__obf_state_397_8:
				if (((CSvrLoginAdvConf)(this)).SysJump != 0)
				{
					goto __obf_state_397_26;
				}
				goto IL_0458;
			__obf_state_397_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((CSvrLoginAdvConf)(this)).BeginTime));
				goto IL_0251;
			__obf_state_397_34:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((CSvrLoginAdvConf)(this)).RegBeginTime));
				goto IL_0312;
			__obf_state_397_15:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_397_31:
				if (((CSvrLoginAdvConf)(this)).ClientWebJump.Length != 0)
				{
					goto __obf_state_397_14;
				}
				goto IL_0193;
			__obf_state_397_29:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CSvrLoginAdvConf)(this)).WeekDay));
				goto IL_00ac;
			__obf_state_397_5:
				((RepeatedField<Cfg.All.Vector2>)(zoneList_)).WriteTo(ref output, (FieldCodec<Cfg.All.Vector2>)(_repeated_zoneList_codec));
				if (((CSvrLoginAdvConf)(this)).MinClientVer != 0)
				{
					goto __obf_state_397_24;
				}
				goto IL_01eb;
			__obf_state_397_33:
				if (((CSvrLoginAdvConf)(this)).ShowEndTime != 0L)
				{
					goto __obf_state_397_28;
				}
				goto IL_0230;
			__obf_state_397_28:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(88))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((CSvrLoginAdvConf)(this)).ShowEndTime));
				goto IL_0230;
			__obf_state_397_23:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((CSvrLoginAdvConf)(this)).EndTime));
				goto IL_05a1;
			__obf_state_397_27:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((CSvrLoginAdvConf)(this)).ShowStartTime));
				goto IL_00a1;
			__obf_state_397_30:
				if (((CSvrLoginAdvConf)(this)).EndTime != 0L)
				{
					goto __obf_state_397_23;
				}
				goto IL_05a1;
			__obf_state_397_32:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)104)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CSvrLoginAdvConf)(this)).ZoneAll));
				goto IL_0634;
			__obf_state_397_24:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-171522565), (171522685)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CSvrLoginAdvConf)(this)).MinClientVer));
				goto IL_01eb;
			__obf_state_397_12:
				if (((CSvrLoginAdvConf)(this)).SysId != 0)
				{
					goto __obf_state_397_6;
				}
				goto IL_0629;
			__obf_state_397_21:
				if (_unknownFields != null)
				{
					goto __obf_state_397_15;
				}
				return;
			__obf_state_397_16:
				if (((CSvrLoginAdvConf)(this)).RegEndTime != 0L)
				{
					goto __obf_state_397_3;
				}
				goto IL_031d;
			__obf_state_397_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CSvrLoginAdvConf)(this)).ShowTime));
				goto IL_028a;
			__obf_state_397_20:
				if (((CSvrLoginAdvConf)(this)).ZoneAll != 0)
				{
					goto __obf_state_397_32;
				}
				goto IL_0634;
			__obf_state_397_13:
				if (((CSvrLoginAdvConf)(this)).ShowTime != 0)
				{
					goto __obf_state_397_2;
				}
				goto IL_028a;
			__obf_state_397_22:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CSvrLoginAdvConf)(this)).Priority));
				goto IL_069c;
			__obf_state_397_26:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((1094467435), (-1094467299)))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CSvrLoginAdvConf)(this)).SysJump));
				goto IL_0458;
			__obf_state_397_19:
				if (((CSvrLoginAdvConf)(this)).WhiteList.Length != 0)
				{
					goto __obf_state_397_11;
				}
				goto IL_02d1;
			__obf_state_397_25:
				if (((CSvrLoginAdvConf)(this)).MaxClientVer != 0)
				{
					goto __obf_state_397_4;
				}
				goto IL_0437;
			__obf_state_397_18:
				if (((CSvrLoginAdvConf)(this)).ShowStartTime != 0L)
				{
					goto __obf_state_397_27;
				}
				goto IL_00a1;
			__obf_state_397_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((1057169443), (1866974592)))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CSvrLoginAdvConf)(this)).MaxClientVer));
				goto IL_0437;
			__obf_state_397_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CSvrLoginAdvConf)(this)).Id));
				goto IL_03cf;
			__obf_state_397_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(146))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CSvrLoginAdvConf)(this)).ClientWebJump));
				goto IL_0193;
			__obf_state_397_default:
				if (((CSvrLoginAdvConf)(this)).Id != 0)
				{
					goto __obf_state_397_9;
				}
				goto IL_03cf;
			__obf_state_397_17:
				if (((CSvrLoginAdvConf)(this)).Priority != 0)
				{
					goto __obf_state_397_22;
				}
				goto IL_069c;
			__obf_state_397_10:
				if (((CSvrLoginAdvConf)(this)).BeginTime != 0L)
				{
					goto __obf_state_397_0;
				}
				goto IL_0251;
			__obf_state_397_1:
				if (((CSvrLoginAdvConf)(this)).RegBeginTime != 0L)
				{
					goto __obf_state_397_34;
				}
				goto IL_0312;
			__obf_state_397_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((CSvrLoginAdvConf)(this)).RegEndTime));
				goto IL_031d;
			__obf_state_397_6:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CSvrLoginAdvConf)(this)).SysId));
					goto IL_0629;
				}
			IL_01eb:
				goto __obf_state_397_25;
			IL_00ac:
				goto __obf_state_397_10;
			IL_03cf:
				goto __obf_state_397_17;
			IL_0193:
				goto __obf_state_397_21;
			IL_0437:
				goto __obf_state_397_8;
			IL_069c:
				goto __obf_state_397_12;
			IL_0312:
				goto __obf_state_397_16;
			IL_028a:
				goto __obf_state_397_18;
			IL_0251:
				goto __obf_state_397_30;
			IL_031d:
				goto __obf_state_397_13;
			IL_0629:
				goto __obf_state_397_35;
			IL_0634:
				goto __obf_state_397_5;
			IL_0458:
				goto __obf_state_397_31;
			IL_00a1:
				goto __obf_state_397_33;
			IL_05a1:
				goto __obf_state_397_1;
			IL_0230:
				goto __obf_state_397_19;
			IL_02d1:
				goto __obf_state_397_20;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 16;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 27:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CSvrLoginAdvConf)(this)).Priority));
					goto IL_0612;
				case 32:
					if (((CSvrLoginAdvConf)(this)).ShowEndTime != 0L)
					{
						num = 31;
						continue;
					}
					goto IL_05dc;
				case 0:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((CSvrLoginAdvConf)(this)).MaxClientVer));
					goto IL_02c5;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((CSvrLoginAdvConf)(this)).Id))))));
					goto IL_022f;
				case 22:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeStringSize((string)(((CSvrLoginAdvConf)(this)).WeekDay))));
					goto IL_044c;
				case 6:
					if (((CSvrLoginAdvConf)(this)).ZoneAll != 0)
					{
						num = 11;
						continue;
					}
					goto IL_063a;
				case 5:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 34:
					num2 += (1) + CodedOutputStream.ComputeInt64Size((((CSvrLoginAdvConf)(this)).ShowStartTime));
					goto IL_04c0;
				case 24:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 12:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt64Size((((CSvrLoginAdvConf)(this)).BeginTime));
					goto IL_0697;
				case 20:
					if (((CSvrLoginAdvConf)(this)).SysId != 0)
					{
						num = 30;
						continue;
					}
					goto IL_025b;
				case 23:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((CSvrLoginAdvConf)(this)).WhiteList));
					goto IL_05fc;
				case 13:
					if (((CSvrLoginAdvConf)(this)).ShowStartTime != 0L)
					{
						num = 34;
						continue;
					}
					goto IL_04c0;
				case 19:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((CSvrLoginAdvConf)(this)).MinClientVer))));
					goto IL_0417;
				case 7:
					if (((CSvrLoginAdvConf)(this)).ClientWebJump.Length != 0)
					{
						num = 21;
						continue;
					}
					goto IL_00df;
				case 11:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((CSvrLoginAdvConf)(this)).ZoneAll))));
					goto IL_063a;
				case 18:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt64Size((((CSvrLoginAdvConf)(this)).EndTime))));
					goto IL_03fa;
				case 17:
					if (((CSvrLoginAdvConf)(this)).ShowTime != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0322;
				case 15:
					if (((CSvrLoginAdvConf)(this)).EndTime != 0L)
					{
						num = 18;
						continue;
					}
					goto IL_03fa;
				case 26:
					if (((CSvrLoginAdvConf)(this)).BeginTime != 0L)
					{
						num = 12;
						continue;
					}
					goto IL_0697;
				case 9:
					if (((CSvrLoginAdvConf)(this)).RegBeginTime != 0L)
					{
						num = 25;
						continue;
					}
					goto IL_00ea;
				case 3:
					num2 += ((RepeatedField<Cfg.All.Vector2>)(zoneList_)).CalculateSize((FieldCodec<Cfg.All.Vector2>)(_repeated_zoneList_codec));
					if (((CSvrLoginAdvConf)(this)).MinClientVer != 0)
					{
						num = 19;
						continue;
					}
					goto IL_0417;
				case 10:
					num2 += (1) + CodedOutputStream.ComputeInt64Size((((CSvrLoginAdvConf)(this)).RegEndTime));
					goto IL_0245;
				case 1:
					if (((CSvrLoginAdvConf)(this)).Priority != 0)
					{
						num = 27;
						continue;
					}
					goto IL_0612;
				case 21:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeStringSize((string)(((CSvrLoginAdvConf)(this)).ClientWebJump))));
					goto IL_00df;
				case 35:
					if (((CSvrLoginAdvConf)(this)).WeekDay.Length != 0)
					{
						num = 22;
						continue;
					}
					goto IL_044c;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CSvrLoginAdvConf)(this)).ShowTime));
					goto IL_0322;
				case 30:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CSvrLoginAdvConf)(this)).SysId));
					goto IL_025b;
				case 25:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt64Size((((CSvrLoginAdvConf)(this)).RegBeginTime))));
					goto IL_00ea;
				case 8:
					if (((CSvrLoginAdvConf)(this)).MaxClientVer != 0)
					{
						num = 0;
						continue;
					}
					goto IL_02c5;
				case 28:
					if (((CSvrLoginAdvConf)(this)).SysJump != 0)
					{
						num = 29;
						continue;
					}
					goto IL_0123;
				case 14:
					if (((CSvrLoginAdvConf)(this)).RegEndTime != 0L)
					{
						num = 10;
						continue;
					}
					goto IL_0245;
				default:
					num2 = 0;
					if (((CSvrLoginAdvConf)(this)).Id != 0)
					{
						num = 4;
						continue;
					}
					goto IL_022f;
				case 31:
					num2 += (1) + CodedOutputStream.ComputeInt64Size((((CSvrLoginAdvConf)(this)).ShowEndTime));
					goto IL_05dc;
				case 33:
					if (((CSvrLoginAdvConf)(this)).WhiteList.Length != 0)
					{
						num = 23;
						continue;
					}
					goto IL_05fc;
				case 29:
					{
						num2 += 2 + CodedOutputStream.ComputeInt32Size((((CSvrLoginAdvConf)(this)).SysJump));
						goto IL_0123;
					}
					IL_05dc:
					num = 33;
					continue;
					IL_04c0:
					num = 32;
					continue;
					IL_0123:
					num = 7;
					continue;
					IL_063a:
					num = 3;
					continue;
					IL_0245:
					num = 17;
					continue;
					IL_044c:
					num = 26;
					continue;
					IL_00ea:
					num = 14;
					continue;
					IL_022f:
					num = 1;
					continue;
					IL_0322:
					num = 13;
					continue;
					IL_03fa:
					num = 9;
					continue;
					IL_02c5:
					num = 28;
					continue;
					IL_00df:
					num = 24;
					continue;
					IL_0417:
					num = 8;
					continue;
					IL_05fc:
					num = 6;
					continue;
					IL_0612:
					num = 20;
					continue;
					IL_025b:
					num = 35;
					continue;
					IL_0697:
					num = 15;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CSvrLoginAdvConf other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_398_default;
			__obf_state_398_22:
				((CSvrLoginAdvConf)(this)).Id = (((CSvrLoginAdvConf)(other)).Id);
				goto IL_03fd;
			__obf_state_398_32:
				((CSvrLoginAdvConf)(this)).ShowStartTime = (((CSvrLoginAdvConf)(other)).ShowStartTime);
				goto IL_02a6;
			__obf_state_398_16:
				if (((CSvrLoginAdvConf)(other)).ShowStartTime != 0L)
				{
					goto __obf_state_398_32;
				}
				goto IL_02a6;
			__obf_state_398_18:
				((CSvrLoginAdvConf)(this)).BeginTime = (((CSvrLoginAdvConf)(other)).BeginTime);
				goto IL_03ac;
			__obf_state_398_15:
				((CSvrLoginAdvConf)(this)).RegBeginTime = (((CSvrLoginAdvConf)(other)).RegBeginTime);
				goto IL_04c6;
			__obf_state_398_27:
				if (((CSvrLoginAdvConf)(other)).ShowEndTime != 0L)
				{
					goto __obf_state_398_12;
				}
				goto IL_055b;
			__obf_state_398_14:
				if (((CSvrLoginAdvConf)(other)).WhiteList.Length != 0)
				{
					goto __obf_state_398_33;
				}
				goto IL_053a;
			__obf_state_398_31:
				((CSvrLoginAdvConf)(this)).WeekDay = (string)(((CSvrLoginAdvConf)(other)).WeekDay);
				goto IL_017e;
			__obf_state_398_17:
				if (((CSvrLoginAdvConf)(other)).WeekDay.Length != 0)
				{
					goto __obf_state_398_31;
				}
				goto IL_017e;
			__obf_state_398_20:
				if (((CSvrLoginAdvConf)(other)).ClientWebJump.Length != 0)
				{
					goto __obf_state_398_7;
				}
				goto IL_03d7;
			__obf_state_398_default:
				if (((CSvrLoginAdvConf)(other)).Id != 0)
				{
					goto __obf_state_398_22;
				}
				goto IL_03fd;
			__obf_state_398_11:
				((CSvrLoginAdvConf)(this)).ShowTime = (((CSvrLoginAdvConf)(other)).ShowTime);
				goto IL_00c8;
			__obf_state_398_9:
				if (((CSvrLoginAdvConf)(other)).SysId != 0)
				{
					goto __obf_state_398_24;
				}
				goto IL_0103;
			__obf_state_398_10:
				((CSvrLoginAdvConf)(this)).Priority = (((CSvrLoginAdvConf)(other)).Priority);
				goto IL_01cb;
			__obf_state_398_12:
				((CSvrLoginAdvConf)(this)).ShowEndTime = (((CSvrLoginAdvConf)(other)).ShowEndTime);
				goto IL_055b;
			__obf_state_398_13:
				if (((CSvrLoginAdvConf)(other)).ZoneAll != 0)
				{
					goto __obf_state_398_28;
				}
				goto IL_0550;
			__obf_state_398_33:
				((CSvrLoginAdvConf)(this)).WhiteList = (string)(((CSvrLoginAdvConf)(other)).WhiteList);
				goto IL_053a;
			__obf_state_398_3:
				((CSvrLoginAdvConf)(this)).SysJump = (((CSvrLoginAdvConf)(other)).SysJump);
				goto IL_0396;
			__obf_state_398_28:
				((CSvrLoginAdvConf)(this)).ZoneAll = (((CSvrLoginAdvConf)(other)).ZoneAll);
				goto IL_0550;
			__obf_state_398_34:
				((CSvrLoginAdvConf)(this)).RegEndTime = (((CSvrLoginAdvConf)(other)).RegEndTime);
				goto IL_038b;
			__obf_state_398_21:
				if (((CSvrLoginAdvConf)(other)).BeginTime != 0L)
				{
					goto __obf_state_398_18;
				}
				goto IL_03ac;
			__obf_state_398_5:
				if (((CSvrLoginAdvConf)(other)).EndTime != 0L)
				{
					goto __obf_state_398_2;
				}
				goto IL_0508;
			__obf_state_398_30:
				if (((CSvrLoginAdvConf)(other)).RegBeginTime != 0L)
				{
					goto __obf_state_398_15;
				}
				goto IL_04c6;
			__obf_state_398_2:
				((CSvrLoginAdvConf)(this)).EndTime = (((CSvrLoginAdvConf)(other)).EndTime);
				goto IL_0508;
			__obf_state_398_4:
				if (((CSvrLoginAdvConf)(other)).MaxClientVer != 0)
				{
					goto __obf_state_398_19;
				}
				goto IL_01b5;
			__obf_state_398_7:
				((CSvrLoginAdvConf)(this)).ClientWebJump = (string)(((CSvrLoginAdvConf)(other)).ClientWebJump);
				goto IL_03d7;
			__obf_state_398_19:
				((CSvrLoginAdvConf)(this)).MaxClientVer = (((CSvrLoginAdvConf)(other)).MaxClientVer);
				goto IL_01b5;
			__obf_state_398_25:
				if (((CSvrLoginAdvConf)(other)).SysJump != 0)
				{
					goto __obf_state_398_3;
				}
				goto IL_0396;
			__obf_state_398_1:
				if (((CSvrLoginAdvConf)(other)).Priority != 0)
				{
					goto __obf_state_398_10;
				}
				goto IL_01cb;
			__obf_state_398_26:
				((RepeatedField<Cfg.All.Vector2>)(zoneList_)).Add((IEnumerable<Cfg.All.Vector2>)(other.zoneList_));
				if (((CSvrLoginAdvConf)(other)).MinClientVer != 0)
				{
					goto __obf_state_398_0;
				}
				goto IL_0408;
			__obf_state_398_0:
				((CSvrLoginAdvConf)(this)).MinClientVer = (((CSvrLoginAdvConf)(other)).MinClientVer);
				goto IL_0408;
			__obf_state_398_24:
				((CSvrLoginAdvConf)(this)).SysId = (((CSvrLoginAdvConf)(other)).SysId);
				goto IL_0103;
			__obf_state_398_23:
				if (((CSvrLoginAdvConf)(other)).ShowTime != 0)
				{
					goto __obf_state_398_11;
				}
				goto IL_00c8;
			__obf_state_398_29:
				if (((CSvrLoginAdvConf)(other)).RegEndTime != 0L)
				{
					goto __obf_state_398_34;
				}
				goto IL_038b;
			__obf_state_398_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_017e:
				goto __obf_state_398_21;
			IL_02a6:
				goto __obf_state_398_27;
			IL_0408:
				goto __obf_state_398_4;
			IL_053a:
				goto __obf_state_398_13;
			IL_01b5:
				goto __obf_state_398_25;
			IL_055b:
				goto __obf_state_398_14;
			IL_0508:
				goto __obf_state_398_30;
			IL_04c6:
				goto __obf_state_398_29;
			IL_038b:
				goto __obf_state_398_23;
			IL_0396:
				goto __obf_state_398_20;
			IL_0550:
				goto __obf_state_398_26;
			IL_01cb:
				goto __obf_state_398_9;
			IL_03ac:
				goto __obf_state_398_5;
			IL_0103:
				goto __obf_state_398_17;
			IL_00c8:
				goto __obf_state_398_16;
			IL_03fd:
				goto __obf_state_398_1;
			IL_03d7:
				goto __obf_state_398_6;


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
					case 6:
						((CSvrLoginAdvConf)(this)).RegBeginTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 29:
						if (num2 != (uint)(120))
						{
							goto IL_00fb;
						}
						num = 30;
						continue;
					case 26:
						((CSvrLoginAdvConf)(this)).ShowStartTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 30:
						((CSvrLoginAdvConf)(this)).MinClientVer = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 10:
						((RepeatedField<Cfg.All.Vector2>)(zoneList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.All.Vector2>)(_repeated_zoneList_codec));
						break;
					case 44:
						if (num2 != (uint)34)
						{
							goto IL_00fb;
						}
						num = 21;
						continue;
					case 17:
						((CSvrLoginAdvConf)(this)).RegEndTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 7:
						num = ((num2 == (uint)56) ? 6 : 24);
						continue;
					case 13:
						num = ((num2 <= (uint)34) ? 11 : 12);
						continue;
					case 24:
						num = ((num2 == (uint)64) ? 17 : 38);
						continue;
					case 28:
						if (num2 != (uint)ExprUtility.Add((1493720069), (-1493719923)))
						{
							goto IL_00fb;
						}
						num = 19;
						continue;
					case 25:
						((CSvrLoginAdvConf)(this)).WhiteList = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 1:
						num = ((num2 != (uint)(40)) ? 5 : 2);
						continue;
					case 9:
						num = ((num2 != (uint)98) ? 42 : 25);
						continue;
					case 32:
						num = ((num2 != (uint)(114)) ? 29 : 10);
						continue;
					case 37:
						((CSvrLoginAdvConf)(this)).Priority = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 31:
						num = ((num2 == (uint)8) ? 8 : 22);
						continue;
					case 39:
						num = ((num2 > (uint)104) ? 0 : 14);
						continue;
					case 8:
						((CSvrLoginAdvConf)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 16:
						num = ((num2 == (uint)(128)) ? 4 : 18);
						continue;
					case 40:
						((CSvrLoginAdvConf)(this)).SysJump = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 19:
						((CSvrLoginAdvConf)(this)).ClientWebJump = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 34:
						((CSvrLoginAdvConf)(this)).ShowEndTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 3:
						((CSvrLoginAdvConf)(this)).ZoneAll = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 11:
						num = ((num2 > (uint)16) ? 33 : 31);
						continue;
					case 21:
						((CSvrLoginAdvConf)(this)).WeekDay = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 12:
						num = ((num2 <= (uint)ExprUtility.Xor((2107430259), (2107430211))) ? 1 : 7);
						continue;
					case 41:
						((CSvrLoginAdvConf)(this)).SysId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 15:
						num = ((num2 == (uint)80) ? 26 : 36);
						continue;
					case 0:
						num = ((num2 <= (uint)(120)) ? 32 : 16);
						continue;
					default:
						num = ((num2 <= (uint)72) ? 13 : 39);
						continue;
					case 5:
						if (num2 == (uint)(2107430259 ^ 0x7D9CD543))
						{
							num = 43;
							continue;
						}
						goto IL_00fb;
					case 38:
						if (num2 == (uint)72)
						{
							num = 23;
							continue;
						}
						goto IL_00fb;
					case 23:
						((CSvrLoginAdvConf)(this)).ShowTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						((CSvrLoginAdvConf)(this)).MaxClientVer = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 42:
						if (num2 == (uint)104)
						{
							num = 3;
							continue;
						}
						goto IL_00fb;
					case 33:
						num = ((num2 != (uint)(24)) ? 44 : 41);
						continue;
					case 22:
						if (num2 != (uint)16)
						{
							goto IL_00fb;
						}
						num = 37;
						continue;
					case 18:
						num = ((num2 == (uint)ExprUtility.Add((1094467435), (-1094467299))) ? 40 : 28);
						continue;
					case 36:
						if (num2 != (uint)ExprUtility.Add((-1630708005), (1630708093)))
						{
							goto IL_00fb;
						}
						num = 34;
						continue;
					case 35:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						((CSvrLoginAdvConf)(this)).BeginTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 14:
						num = ((num2 <= (uint)(88)) ? 15 : 9);
						continue;
					case 43:
						((CSvrLoginAdvConf)(this)).EndTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 27:
						{
							if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
							{
								num = 20;
								continue;
							}
							return;
						}
						IL_00fb:
						num = 35;
						continue;
					}
					break;
				}
			}
		}
	}
}
