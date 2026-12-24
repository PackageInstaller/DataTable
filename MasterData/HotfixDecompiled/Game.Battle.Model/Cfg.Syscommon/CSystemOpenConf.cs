namespace Cfg.Syscommon
{
	public sealed class CSystemOpenConf : IMessage<CSystemOpenConf>, IMessage, IEquatable<CSystemOpenConf>, IDeepCloneable<CSystemOpenConf>, IBufferMessage
	{
		private static readonly MessageParser<CSystemOpenConf> _parser = new MessageParser<CSystemOpenConf>(() => new CSystemOpenConf());

		private UnknownFieldSet _unknownFields;

		public const int TypeFieldNumber = 1;

		private ESystemType type_;

		public const int NameFieldNumber = 2;

		private string name_ = "";

		public const int BeginTimeFieldNumber = 3;

		private long beginTime_;

		public const int EndTimeFieldNumber = 4;

		private long endTime_;

		public const int RegBeginTimeFieldNumber = 5;

		private long regBeginTime_;

		public const int RegEndTimeFieldNumber = 6;

		private long regEndTime_;

		public const int ModuleCmdFieldNumber = 7;

		private string moduleCmd_ = "";

		public const int ZoneAllFieldNumber = 8;

		private int zoneAll_;

		public const int ZoneListFieldNumber = 9;

		private static readonly FieldCodec<global::Cfg.All.Vector2> _repeated_zoneList_codec = FieldCodec.ForMessage(((uint)(0x21E7AF9D ^ 568831959)), (MessageParser<Cfg.All.Vector2>)(Cfg.All.Vector2.Parser));

		private readonly RepeatedField<global::Cfg.All.Vector2> zoneList_ = new RepeatedField<global::Cfg.All.Vector2>();

		public const int MinClientVerFieldNumber = 10;

		private int minClientVer_;

		public const int MaxClientVerFieldNumber = 11;

		private int maxClientVer_;

		public const int IsCloseFieldNumber = 12;

		private int isClose_;

		[DebuggerNonUserCode]
		public static MessageParser<CSystemOpenConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgSyscommonReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Syscommon.CSystemOpenConf.Descriptor;

		[DebuggerNonUserCode]
		public ESystemType Type
		{
			get
			{
				return type_;
			}
			set
			{
				type_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string Name
		{
			get
			{
				return name_;
			}
			set
			{
				name_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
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
		public string ModuleCmd
		{
			get
			{
				return moduleCmd_;
			}
			set
			{
				moduleCmd_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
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
		public int IsClose
		{
			get
			{
				return isClose_;
			}
			set
			{
				isClose_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CSystemOpenConf()
		{
		}

		[DebuggerNonUserCode]
		public CSystemOpenConf(CSystemOpenConf other)
			: this()
		{
			type_ = other.type_;
			name_ = other.name_;
			beginTime_ = other.beginTime_;
			endTime_ = other.endTime_;
			regBeginTime_ = other.regBeginTime_;
			regEndTime_ = other.regEndTime_;
			moduleCmd_ = other.moduleCmd_;
			zoneAll_ = other.zoneAll_;
			zoneList_ = ((RepeatedField<Cfg.All.Vector2>)(other.zoneList_)).Clone();
			minClientVer_ = other.minClientVer_;
			maxClientVer_ = other.maxClientVer_;
			isClose_ = other.isClose_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CSystemOpenConf Clone()
		{
			return new CSystemOpenConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Syscommon.CSystemOpenConf)(this)).Equals((Cfg.Syscommon.CSystemOpenConf)(other as CSystemOpenConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(CSystemOpenConf other)
		{
			int num = ((other == null) ? 23 : 4);
			while (true)
			{
				switch (num)
				{
				case 27:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((((Cfg.Syscommon.CSystemOpenConf)(this)).RegBeginTime == ((Cfg.Syscommon.CSystemOpenConf)(other)).RegBeginTime) ? 24 : 16);
					break;
				case 26:
					return (byte)(0) != 0;
				case 22:
					return (byte)(0) != 0;
				case 21:
					num = (((RepeatedField<Cfg.All.Vector2>)(zoneList_)).Equals((RepeatedField<Cfg.All.Vector2>)(other.zoneList_)) ? 7 : 3);
					break;
				case 4:
					num = ((other == this) ? 0 : 13);
					break;
				case 16:
					return (byte)(0) != 0;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)(0) != 0;
				case 24:
					num = ((((Cfg.Syscommon.CSystemOpenConf)(this)).RegEndTime == ((Cfg.Syscommon.CSystemOpenConf)(other)).RegEndTime) ? 12 : 1);
					break;
				case 14:
					num = ((((Cfg.Syscommon.CSystemOpenConf)(this)).Name != ((Cfg.Syscommon.CSystemOpenConf)(other)).Name) ? 5 : 6);
					break;
				case 25:
					return (byte)(0) != 0;
				case 19:
					return (byte)(0) != 0;
				case 18:
					return (byte)(0) != 0;
				case 6:
					num = ((((Cfg.Syscommon.CSystemOpenConf)(this)).BeginTime != ((Cfg.Syscommon.CSystemOpenConf)(other)).BeginTime) ? 25 : 17);
					break;
				case 10:
					return (byte)(0) != 0;
				case 20:
					num = ((((Cfg.Syscommon.CSystemOpenConf)(this)).ZoneAll != ((Cfg.Syscommon.CSystemOpenConf)(other)).ZoneAll) ? 18 : 21);
					break;
				case 0:
					return (byte)(1) != 0;
				case 11:
					num = ((((Cfg.Syscommon.CSystemOpenConf)(this)).MaxClientVer != ((Cfg.Syscommon.CSystemOpenConf)(other)).MaxClientVer) ? 26 : 8);
					break;
				case 17:
					num = ((((Cfg.Syscommon.CSystemOpenConf)(this)).EndTime != ((Cfg.Syscommon.CSystemOpenConf)(other)).EndTime) ? 22 : 2);
					break;
				case 13:
					num = ((((Cfg.Syscommon.CSystemOpenConf)(this)).Type != ((Cfg.Syscommon.CSystemOpenConf)(other)).Type) ? 9 : 14);
					break;
				case 7:
					num = ((((Cfg.Syscommon.CSystemOpenConf)(this)).MinClientVer == ((Cfg.Syscommon.CSystemOpenConf)(other)).MinClientVer) ? 11 : 27);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 8:
					num = ((((Cfg.Syscommon.CSystemOpenConf)(this)).IsClose != ((Cfg.Syscommon.CSystemOpenConf)(other)).IsClose) ? 10 : 15);
					break;
				case 12:
					num = ((((Cfg.Syscommon.CSystemOpenConf)(this)).ModuleCmd != ((Cfg.Syscommon.CSystemOpenConf)(other)).ModuleCmd) ? 19 : 20);
					break;
				case 3:
					return (byte)(0) != 0;
				case 15:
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
				case 5:
					num2 = ExprUtility.Xor((num2), (((Cfg.Syscommon.CSystemOpenConf)(this)).Name.GetHashCode()));
					goto IL_0261;
				case 23:
					if (((Cfg.Syscommon.CSystemOpenConf)(this)).ZoneAll != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0202;
				case 1:
					num2 ^= ((Cfg.Syscommon.CSystemOpenConf)(this)).Type.GetHashCode();
					goto IL_00eb;
				case 9:
					if (((Cfg.Syscommon.CSystemOpenConf)(this)).IsClose != 0)
					{
						num = 12;
						continue;
					}
					goto IL_01f6;
				case 13:
					if (((Cfg.Syscommon.CSystemOpenConf)(this)).MaxClientVer != 0)
					{
						num = 4;
						continue;
					}
					goto IL_038a;
				case 22:
					num2 ^= ((Cfg.Syscommon.CSystemOpenConf)(this)).EndTime.GetHashCode();
					goto IL_00c7;
				case 6:
					num2 = ExprUtility.Xor((num2), (((Cfg.Syscommon.CSystemOpenConf)(this)).ZoneAll.GetHashCode()));
					goto IL_0202;
				case 10:
					num2 ^= ((Cfg.Syscommon.CSystemOpenConf)(this)).RegEndTime.GetHashCode();
					goto IL_033f;
				case 7:
					if (((Cfg.Syscommon.CSystemOpenConf)(this)).RegEndTime != 0L)
					{
						num = 10;
						continue;
					}
					goto IL_033f;
				case 20:
					num2 = ExprUtility.Xor((num2), (((Cfg.Syscommon.CSystemOpenConf)(this)).BeginTime.GetHashCode()));
					goto IL_03a2;
				case 12:
					num2 = ExprUtility.Xor((num2), (((Cfg.Syscommon.CSystemOpenConf)(this)).IsClose.GetHashCode()));
					goto IL_01f6;
				case 16:
					num2 ^= ((Cfg.Syscommon.CSystemOpenConf)(this)).ModuleCmd.GetHashCode();
					goto IL_036c;
				case 15:
					if (((Cfg.Syscommon.CSystemOpenConf)(this)).BeginTime != 0L)
					{
						num = 20;
						continue;
					}
					goto IL_03a2;
				case 2:
					if (((Cfg.Syscommon.CSystemOpenConf)(this)).ModuleCmd.Length != 0)
					{
						num = 16;
						continue;
					}
					goto IL_036c;
				case 21:
					num2 = ExprUtility.Xor((num2), (((Cfg.Syscommon.CSystemOpenConf)(this)).RegBeginTime.GetHashCode()));
					goto IL_0360;
				case 4:
					num2 = ExprUtility.Xor((num2), (((Cfg.Syscommon.CSystemOpenConf)(this)).MaxClientVer.GetHashCode()));
					goto IL_038a;
				case 0:
					if (_unknownFields != null)
					{
						num = 14;
						continue;
					}
					break;
				case 19:
					num2 ^= zoneList_.GetHashCode();
					if (((Cfg.Syscommon.CSystemOpenConf)(this)).MinClientVer != 0)
					{
						num = 17;
						continue;
					}
					goto IL_0255;
				case 17:
					num2 ^= ((Cfg.Syscommon.CSystemOpenConf)(this)).MinClientVer.GetHashCode();
					goto IL_0255;
				case 3:
					if (((Cfg.Syscommon.CSystemOpenConf)(this)).EndTime != 0L)
					{
						num = 22;
						continue;
					}
					goto IL_00c7;
				case 18:
					if (((Cfg.Syscommon.CSystemOpenConf)(this)).RegBeginTime != 0L)
					{
						num = 21;
						continue;
					}
					goto IL_0360;
				default:
					num2 = 1;
					if (((Cfg.Syscommon.CSystemOpenConf)(this)).Type != ESystemType.Unknown)
					{
						num = 1;
						continue;
					}
					goto IL_00eb;
				case 11:
					if (((Cfg.Syscommon.CSystemOpenConf)(this)).Name.Length != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0261;
				case 14:
					{
						num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
						break;
					}
					IL_0202:
					num = 19;
					continue;
					IL_038a:
					num = 9;
					continue;
					IL_01f6:
					num = 0;
					continue;
					IL_0255:
					num = 13;
					continue;
					IL_0360:
					num = 7;
					continue;
					IL_00eb:
					num = 11;
					continue;
					IL_036c:
					num = 23;
					continue;
					IL_03a2:
					num = 3;
					continue;
					IL_0261:
					num = 15;
					continue;
					IL_033f:
					num = 2;
					continue;
					IL_00c7:
					num = 18;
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
						goto __obf_state_372_default;
			__obf_state_372_23:
				if (_unknownFields != null)
				{
					goto __obf_state_372_5;
				}
				return;
			__obf_state_372_1:
				if (((Cfg.Syscommon.CSystemOpenConf)(this)).IsClose != 0)
				{
					goto __obf_state_372_12;
				}
				goto IL_00c3;
			__obf_state_372_22:
				if (((Cfg.Syscommon.CSystemOpenConf)(this)).EndTime != 0L)
				{
					goto __obf_state_372_4;
				}
				goto IL_019c;
			__obf_state_372_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((Cfg.Syscommon.CSystemOpenConf)(this)).RegEndTime));
				goto IL_034d;
			__obf_state_372_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((Cfg.Syscommon.CSystemOpenConf)(this)).BeginTime));
				goto IL_02f4;
			__obf_state_372_21:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Syscommon.CSystemOpenConf)(this)).MinClientVer));
				goto IL_00ce;
			__obf_state_372_17:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Syscommon.CSystemOpenConf)(this)).Type));
				goto IL_03cd;
			__obf_state_372_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-1630708005), (1630708093)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Syscommon.CSystemOpenConf)(this)).MaxClientVer));
				goto IL_01a7;
			__obf_state_372_default:
				if (((Cfg.Syscommon.CSystemOpenConf)(this)).Type != ESystemType.Unknown)
				{
					goto __obf_state_372_17;
				}
				goto IL_03cd;
			__obf_state_372_20:
				if (((Cfg.Syscommon.CSystemOpenConf)(this)).ModuleCmd.Length != 0)
				{
					goto __obf_state_372_9;
				}
				goto IL_0251;
			__obf_state_372_11:
				if (((Cfg.Syscommon.CSystemOpenConf)(this)).Name.Length != 0)
				{
					goto __obf_state_372_0;
				}
				goto IL_021c;
			__obf_state_372_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Syscommon.CSystemOpenConf)(this)).Name));
				goto IL_021c;
			__obf_state_372_15:
				if (((Cfg.Syscommon.CSystemOpenConf)(this)).MaxClientVer != 0)
				{
					goto __obf_state_372_8;
				}
				goto IL_01a7;
			__obf_state_372_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((Cfg.Syscommon.CSystemOpenConf)(this)).RegBeginTime));
				goto IL_0089;
			__obf_state_372_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(58))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Syscommon.CSystemOpenConf)(this)).ModuleCmd));
				goto IL_0251;
			__obf_state_372_13:
				if (((Cfg.Syscommon.CSystemOpenConf)(this)).RegEndTime != 0L)
				{
					goto __obf_state_372_7;
				}
				goto IL_034d;
			__obf_state_372_16:
				if (((Cfg.Syscommon.CSystemOpenConf)(this)).ZoneAll != 0)
				{
					goto __obf_state_372_2;
				}
				goto IL_0071;
			__obf_state_372_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Syscommon.CSystemOpenConf)(this)).ZoneAll));
				goto IL_0071;
			__obf_state_372_18:
				if (((Cfg.Syscommon.CSystemOpenConf)(this)).BeginTime != 0L)
				{
					goto __obf_state_372_6;
				}
				goto IL_02f4;
			__obf_state_372_3:
				if (((Cfg.Syscommon.CSystemOpenConf)(this)).RegBeginTime != 0L)
				{
					goto __obf_state_372_10;
				}
				goto IL_0089;
			__obf_state_372_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(537900291 ^ 0x200FB563))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Syscommon.CSystemOpenConf)(this)).IsClose));
				goto IL_00c3;
			__obf_state_372_19:
				((RepeatedField<Cfg.All.Vector2>)(zoneList_)).WriteTo(ref output, (FieldCodec<Cfg.All.Vector2>)(_repeated_zoneList_codec));
				if (((Cfg.Syscommon.CSystemOpenConf)(this)).MinClientVer != 0)
				{
					goto __obf_state_372_21;
				}
				goto IL_00ce;
			__obf_state_372_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((Cfg.Syscommon.CSystemOpenConf)(this)).EndTime));
				goto IL_019c;
			__obf_state_372_5:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_02f4:
				goto __obf_state_372_22;
			IL_034d:
				goto __obf_state_372_20;
			IL_0071:
				goto __obf_state_372_19;
			IL_0089:
				goto __obf_state_372_13;
			IL_00c3:
				goto __obf_state_372_23;
			IL_019c:
				goto __obf_state_372_3;
			IL_021c:
				goto __obf_state_372_18;
			IL_0251:
				goto __obf_state_372_16;
			IL_01a7:
				goto __obf_state_372_1;
			IL_03cd:
				goto __obf_state_372_11;
			IL_00ce:
				goto __obf_state_372_15;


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
				case 9:
					if (((Cfg.Syscommon.CSystemOpenConf)(this)).MaxClientVer != 0)
					{
						num = 15;
						continue;
					}
					goto IL_0282;
				case 2:
					num2 += ((RepeatedField<Cfg.All.Vector2>)(zoneList_)).CalculateSize((FieldCodec<Cfg.All.Vector2>)(_repeated_zoneList_codec));
					if (((Cfg.Syscommon.CSystemOpenConf)(this)).MinClientVer != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0079;
				case 19:
					if (((Cfg.Syscommon.CSystemOpenConf)(this)).RegBeginTime != 0L)
					{
						num = 20;
						continue;
					}
					goto IL_037d;
				case 14:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((Cfg.Syscommon.CSystemOpenConf)(this)).Name))));
					goto IL_020f;
				case 17:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt64Size((((Cfg.Syscommon.CSystemOpenConf)(this)).EndTime))));
					goto IL_0358;
				case 8:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Syscommon.CSystemOpenConf)(this)).ZoneAll));
					goto IL_0312;
				case 7:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt64Size((((Cfg.Syscommon.CSystemOpenConf)(this)).RegEndTime));
					goto IL_0194;
				case 18:
					if (((Cfg.Syscommon.CSystemOpenConf)(this)).ZoneAll != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0312;
				case 23:
					if (((Cfg.Syscommon.CSystemOpenConf)(this)).Name.Length != 0)
					{
						num = 14;
						continue;
					}
					goto IL_020f;
				case 11:
					if (((Cfg.Syscommon.CSystemOpenConf)(this)).EndTime != 0L)
					{
						num = 17;
						continue;
					}
					goto IL_0358;
				case 12:
					if (((Cfg.Syscommon.CSystemOpenConf)(this)).IsClose != 0)
					{
						num = 22;
						continue;
					}
					goto IL_0157;
				case 0:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt64Size((((Cfg.Syscommon.CSystemOpenConf)(this)).BeginTime))));
					goto IL_03b1;
				case 1:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Syscommon.CSystemOpenConf)(this)).Type))));
					goto IL_03c7;
				case 22:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Syscommon.CSystemOpenConf)(this)).IsClose))));
					goto IL_0157;
				case 15:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Syscommon.CSystemOpenConf)(this)).MaxClientVer))))));
					goto IL_0282;
				case 13:
					if (((Cfg.Syscommon.CSystemOpenConf)(this)).ModuleCmd.Length != 0)
					{
						num = 21;
						continue;
					}
					goto IL_0440;
				case 21:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Syscommon.CSystemOpenConf)(this)).ModuleCmd));
					goto IL_0440;
				case 16:
					if (((Cfg.Syscommon.CSystemOpenConf)(this)).BeginTime != 0L)
					{
						num = 0;
						continue;
					}
					goto IL_03b1;
				case 5:
					if (_unknownFields != null)
					{
						num = 10;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((Cfg.Syscommon.CSystemOpenConf)(this)).Type != ESystemType.Unknown)
					{
						num = 1;
						continue;
					}
					goto IL_03c7;
				case 10:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 4:
					if (((Cfg.Syscommon.CSystemOpenConf)(this)).RegEndTime != 0L)
					{
						num = 7;
						continue;
					}
					goto IL_0194;
				case 20:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt64Size((((Cfg.Syscommon.CSystemOpenConf)(this)).RegBeginTime))));
					goto IL_037d;
				case 6:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Syscommon.CSystemOpenConf)(this)).MinClientVer));
						goto IL_0079;
					}
					IL_0358:
					num = 19;
					continue;
					IL_020f:
					num = 16;
					continue;
					IL_0440:
					num = 18;
					continue;
					IL_03c7:
					num = 23;
					continue;
					IL_03b1:
					num = 11;
					continue;
					IL_037d:
					num = 4;
					continue;
					IL_0157:
					num = 5;
					continue;
					IL_0282:
					num = 12;
					continue;
					IL_0079:
					num = 9;
					continue;
					IL_0194:
					num = 13;
					continue;
					IL_0312:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CSystemOpenConf other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_373_default;
			__obf_state_373_3:
				if (((Cfg.Syscommon.CSystemOpenConf)(other)).RegEndTime != 0L)
				{
					goto __obf_state_373_6;
				}
				goto IL_0197;
			__obf_state_373_22:
				((Cfg.Syscommon.CSystemOpenConf)(this)).EndTime = (((Cfg.Syscommon.CSystemOpenConf)(other)).EndTime);
				goto IL_01ca;
			__obf_state_373_11:
				if (((Cfg.Syscommon.CSystemOpenConf)(other)).MaxClientVer != 0)
				{
					goto __obf_state_373_21;
				}
				goto IL_037f;
			__obf_state_373_6:
				((Cfg.Syscommon.CSystemOpenConf)(this)).RegEndTime = (((Cfg.Syscommon.CSystemOpenConf)(other)).RegEndTime);
				goto IL_0197;
			__obf_state_373_8:
				if (((Cfg.Syscommon.CSystemOpenConf)(other)).EndTime != 0L)
				{
					goto __obf_state_373_22;
				}
				goto IL_01ca;
			__obf_state_373_13:
				((Cfg.Syscommon.CSystemOpenConf)(this)).ModuleCmd = (string)(((Cfg.Syscommon.CSystemOpenConf)(other)).ModuleCmd);
				goto IL_00f7;
			__obf_state_373_18:
				if (((Cfg.Syscommon.CSystemOpenConf)(other)).IsClose != 0)
				{
					goto __obf_state_373_0;
				}
				goto IL_01e0;
			__obf_state_373_1:
				((Cfg.Syscommon.CSystemOpenConf)(this)).RegBeginTime = (((Cfg.Syscommon.CSystemOpenConf)(other)).RegBeginTime);
				goto IL_016a;
			__obf_state_373_4:
				((Cfg.Syscommon.CSystemOpenConf)(this)).MinClientVer = (((Cfg.Syscommon.CSystemOpenConf)(other)).MinClientVer);
				goto IL_01d5;
			__obf_state_373_20:
				if (((Cfg.Syscommon.CSystemOpenConf)(other)).ZoneAll != 0)
				{
					goto __obf_state_373_17;
				}
				goto IL_0374;
			__obf_state_373_7:
				if (((Cfg.Syscommon.CSystemOpenConf)(other)).BeginTime != 0L)
				{
					goto __obf_state_373_14;
				}
				goto IL_0180;
			__obf_state_373_14:
				((Cfg.Syscommon.CSystemOpenConf)(this)).BeginTime = (((Cfg.Syscommon.CSystemOpenConf)(other)).BeginTime);
				goto IL_0180;
			__obf_state_373_5:
				((Cfg.Syscommon.CSystemOpenConf)(this)).Name = (string)(((Cfg.Syscommon.CSystemOpenConf)(other)).Name);
				goto IL_0369;
			__obf_state_373_17:
				((Cfg.Syscommon.CSystemOpenConf)(this)).ZoneAll = (((Cfg.Syscommon.CSystemOpenConf)(other)).ZoneAll);
				goto IL_0374;
			__obf_state_373_16:
				((Cfg.Syscommon.CSystemOpenConf)(this)).Type = (Cfg.Syscommon.ESystemType)((int)((Cfg.Syscommon.CSystemOpenConf)(other)).Type);
				goto IL_029d;
			__obf_state_373_2:
				if (((Cfg.Syscommon.CSystemOpenConf)(other)).RegBeginTime != 0L)
				{
					goto __obf_state_373_1;
				}
				goto IL_016a;
			__obf_state_373_default:
				if (((Cfg.Syscommon.CSystemOpenConf)(other)).Type != ESystemType.Unknown)
				{
					goto __obf_state_373_16;
				}
				goto IL_029d;
			__obf_state_373_0:
				((Cfg.Syscommon.CSystemOpenConf)(this)).IsClose = (((Cfg.Syscommon.CSystemOpenConf)(other)).IsClose);
				goto IL_01e0;
			__obf_state_373_21:
				((Cfg.Syscommon.CSystemOpenConf)(this)).MaxClientVer = (((Cfg.Syscommon.CSystemOpenConf)(other)).MaxClientVer);
				goto IL_037f;
			__obf_state_373_9:
				((RepeatedField<Cfg.All.Vector2>)(zoneList_)).Add((IEnumerable<Cfg.All.Vector2>)(other.zoneList_));
				if (((Cfg.Syscommon.CSystemOpenConf)(other)).MinClientVer != 0)
				{
					goto __obf_state_373_4;
				}
				goto IL_01d5;
			__obf_state_373_15:
				if (((Cfg.Syscommon.CSystemOpenConf)(other)).ModuleCmd.Length != 0)
				{
					goto __obf_state_373_13;
				}
				goto IL_00f7;
			__obf_state_373_10:
				if (((Cfg.Syscommon.CSystemOpenConf)(other)).Name.Length != 0)
				{
					goto __obf_state_373_5;
				}
				goto IL_0369;
			__obf_state_373_12:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0197:
				goto __obf_state_373_15;
			IL_029d:
				goto __obf_state_373_10;
			IL_0369:
				goto __obf_state_373_7;
			IL_037f:
				goto __obf_state_373_18;
			IL_0180:
				goto __obf_state_373_8;
			IL_0374:
				goto __obf_state_373_9;
			IL_01d5:
				goto __obf_state_373_11;
			IL_016a:
				goto __obf_state_373_3;
			IL_01ca:
				goto __obf_state_373_2;
			IL_01e0:
				goto __obf_state_373_12;
			IL_00f7:
				goto __obf_state_373_20;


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
				int num = 24;
				while (true)
				{
					switch (num)
					{
					case 9:
						num = ((num2 != (uint)(88)) ? 17 : 12);
						continue;
					case 11:
						((Cfg.Syscommon.CSystemOpenConf)(this)).IsClose = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 13:
						num = ((num2 <= (uint)(0x21E7AF9D ^ 568831959)) ? 18 : 26);
						continue;
					case 18:
						num = ((num2 == (uint)(58)) ? 23 : 2);
						continue;
					case 4:
						num = ((num2 == (uint)(40)) ? 6 : 10);
						continue;
					case 3:
						num = ((num2 <= (uint)(24)) ? 22 : 1);
						continue;
					case 6:
						((Cfg.Syscommon.CSystemOpenConf)(this)).RegBeginTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 2:
						num = ((num2 != (uint)64) ? 0 : 8);
						continue;
					case 16:
						((Cfg.Syscommon.CSystemOpenConf)(this)).RegEndTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 1:
						num = ((num2 != (uint)32) ? 4 : 19);
						continue;
					case 8:
						((Cfg.Syscommon.CSystemOpenConf)(this)).ZoneAll = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						if (num2 == (uint)(0x21E7AF9D ^ 568831959))
						{
							num = 5;
							continue;
						}
						goto IL_00e7;
					case 19:
						((Cfg.Syscommon.CSystemOpenConf)(this)).EndTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 28:
						((Cfg.Syscommon.CSystemOpenConf)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					default:
						num = ((num2 <= (uint)(2107430259 ^ 0x7D9CD543)) ? 3 : 13);
						continue;
					case 25:
						((Cfg.Syscommon.CSystemOpenConf)(this)).MinClientVer = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 14:
						((Cfg.Syscommon.CSystemOpenConf)(this)).Type = (Cfg.Syscommon.ESystemType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 5:
						((RepeatedField<Cfg.All.Vector2>)(zoneList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.All.Vector2>)(_repeated_zoneList_codec));
						break;
					case 24:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 15;
							continue;
						}
						return;
					case 26:
						num = ((num2 == (uint)80) ? 25 : 9);
						continue;
					case 21:
						if (num2 == (uint)(24))
						{
							num = 20;
							continue;
						}
						goto IL_00e7;
					case 10:
						if (num2 != (uint)(2107430259 ^ 0x7D9CD543))
						{
							goto IL_00e7;
						}
						num = 16;
						continue;
					case 23:
						((Cfg.Syscommon.CSystemOpenConf)(this)).ModuleCmd = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 22:
						num = ((num2 == (uint)8) ? 14 : 7);
						continue;
					case 7:
						num = ((num2 == (uint)18) ? 28 : 21);
						continue;
					case 20:
						((Cfg.Syscommon.CSystemOpenConf)(this)).BeginTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 17:
						if (num2 == (uint)ExprUtility.Xor((537900291), (537900387)))
						{
							num = 11;
							continue;
						}
						goto IL_00e7;
					case 12:
						((Cfg.Syscommon.CSystemOpenConf)(this)).MaxClientVer = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 27:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_00e7:
						num = 27;
						continue;
					}
					break;
				}
			}
		}
	}
}
