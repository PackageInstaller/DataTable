namespace Cfg.Banner
{
	public sealed class CBannerConfig : IMessage<CBannerConfig>, IMessage, IEquatable<CBannerConfig>, IDeepCloneable<CBannerConfig>, IBufferMessage
	{
		private static readonly MessageParser<CBannerConfig> _parser = new MessageParser<CBannerConfig>(() => new CBannerConfig());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int BannerTypeFieldNumber = 2;

		private EBannerType bannerType_;

		public const int PriorityFieldNumber = 3;

		private int priority_;

		public const int ImgIdFieldNumber = 4;

		private int imgId_;

		public const int JumpIdFieldNumber = 5;

		private int jumpId_;

		public const int IsOpenFieldNumber = 6;

		private int isOpen_;

		public const int BeginTimeFieldNumber = 7;

		private long beginTime_;

		public const int EndTimeFieldNumber = 8;

		private long endTime_;

		public const int OptWdayFieldNumber = 9;

		private static readonly FieldCodec<int> _repeated_optWday_codec = FieldCodec.ForInt32(((uint)(0x21E7AF9D ^ 568831959)));

		private readonly RepeatedField<int> optWday_ = new RepeatedField<int>();

		public const int RoleLoginBeginFieldNumber = 10;

		private int roleLoginBegin_;

		public const int RoleLoginEndFieldNumber = 11;

		private int roleLoginEnd_;

		public const int ServerOpenBeginFieldNumber = 12;

		private int serverOpenBegin_;

		public const int ServerOpenEndFieldNumber = 13;

		private int serverOpenEnd_;

		public const int RemarkFieldNumber = 14;

		private string remark_ = "";

		public const int ActIdFieldNumber = 15;

		private int actId_;

		[DebuggerNonUserCode]
		public static MessageParser<CBannerConfig> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgBannerReflection.Descriptor)).MessageTypes[0];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CBannerConfig.Descriptor;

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
		public EBannerType BannerType
		{
			get
			{
				return bannerType_;
			}
			set
			{
				bannerType_ = value;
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
		public int ImgId
		{
			get
			{
				return imgId_;
			}
			set
			{
				imgId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int JumpId
		{
			get
			{
				return jumpId_;
			}
			set
			{
				jumpId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int IsOpen
		{
			get
			{
				return isOpen_;
			}
			set
			{
				isOpen_ = value;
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
		public RepeatedField<int> OptWday => optWday_;

		[DebuggerNonUserCode]
		public int RoleLoginBegin
		{
			get
			{
				return roleLoginBegin_;
			}
			set
			{
				roleLoginBegin_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RoleLoginEnd
		{
			get
			{
				return roleLoginEnd_;
			}
			set
			{
				roleLoginEnd_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ServerOpenBegin
		{
			get
			{
				return serverOpenBegin_;
			}
			set
			{
				serverOpenBegin_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ServerOpenEnd
		{
			get
			{
				return serverOpenEnd_;
			}
			set
			{
				serverOpenEnd_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string Remark
		{
			get
			{
				return remark_;
			}
			set
			{
				remark_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int ActId
		{
			get
			{
				return actId_;
			}
			set
			{
				actId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CBannerConfig()
		{
		}

		[DebuggerNonUserCode]
		public CBannerConfig(CBannerConfig other)
			: this()
		{
			id_ = other.id_;
			bannerType_ = other.bannerType_;
			priority_ = other.priority_;
			imgId_ = other.imgId_;
			jumpId_ = other.jumpId_;
			isOpen_ = other.isOpen_;
			beginTime_ = other.beginTime_;
			endTime_ = other.endTime_;
			optWday_ = ((RepeatedField<int>)(other.optWday_)).Clone();
			roleLoginBegin_ = other.roleLoginBegin_;
			roleLoginEnd_ = other.roleLoginEnd_;
			serverOpenBegin_ = other.serverOpenBegin_;
			serverOpenEnd_ = other.serverOpenEnd_;
			remark_ = other.remark_;
			actId_ = other.actId_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CBannerConfig Clone()
		{
			return new CBannerConfig(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CBannerConfig)(this)).Equals((CBannerConfig)(other as CBannerConfig));
		}

		[DebuggerNonUserCode]
		public bool Equals(CBannerConfig other)
		{
			int num = ((other == null) ? 14 : 21);
			while (true)
			{
				switch (num)
				{
				case 26:
					num = ((((CBannerConfig)(this)).JumpId == ((CBannerConfig)(other)).JumpId) ? 30 : 33);
					break;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((((CBannerConfig)(this)).ServerOpenEnd != ((CBannerConfig)(other)).ServerOpenEnd) ? 5 : 16);
					break;
				case 12:
					return (byte)(0) != 0;
				case 18:
					return (byte)(0) != 0;
				case 13:
					return (byte)(0) != 0;
				case 19:
					num = ((((CBannerConfig)(this)).ImgId != ((CBannerConfig)(other)).ImgId) ? 9 : 26);
					break;
				case 5:
					return (byte)(0) != 0;
				case 16:
					num = ((!(((CBannerConfig)(this)).Remark != ((CBannerConfig)(other)).Remark)) ? 8 : 17);
					break;
				case 2:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 28:
					num = ((((CBannerConfig)(this)).BeginTime != ((CBannerConfig)(other)).BeginTime) ? 3 : 25);
					break;
				case 9:
					return (byte)(0) != 0;
				case 33:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					num = ((((CBannerConfig)(this)).ActId != ((CBannerConfig)(other)).ActId) ? 0 : 11);
					break;
				case 32:
					num = ((((CBannerConfig)(this)).BannerType != ((CBannerConfig)(other)).BannerType) ? 29 : 15);
					break;
				case 17:
					return (byte)(0) != 0;
				case 25:
					num = ((((CBannerConfig)(this)).EndTime != ((CBannerConfig)(other)).EndTime) ? 27 : 22);
					break;
				case 27:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 24:
					num = ((((CBannerConfig)(this)).RoleLoginEnd != ((CBannerConfig)(other)).RoleLoginEnd) ? 6 : 20);
					break;
				case 30:
					num = ((((CBannerConfig)(this)).IsOpen != ((CBannerConfig)(other)).IsOpen) ? 2 : 28);
					break;
				case 23:
					num = ((((CBannerConfig)(this)).RoleLoginBegin != ((CBannerConfig)(other)).RoleLoginBegin) ? 13 : 24);
					break;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 15:
					num = ((((CBannerConfig)(this)).Priority == ((CBannerConfig)(other)).Priority) ? 19 : 10);
					break;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 29:
					return (byte)(0) != 0;
				case 22:
					num = (((RepeatedField<int>)(optWday_)).Equals((RepeatedField<int>)(other.optWday_)) ? 23 : 7);
					break;
				case 20:
					num = ((((CBannerConfig)(this)).ServerOpenBegin == ((CBannerConfig)(other)).ServerOpenBegin) ? 4 : 18);
					break;
				case 7:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 31:
					num = ((((CBannerConfig)(this)).Id != ((CBannerConfig)(other)).Id) ? 12 : 32);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 21:
					num = ((other != this) ? 31 : 1);
					break;
				case 11:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 22;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (_unknownFields != null)
					{
						num = 10;
						continue;
					}
					break;
				default:
					num2 = 1;
					if (((CBannerConfig)(this)).Id != 0)
					{
						num = 21;
						continue;
					}
					goto IL_0272;
				case 26:
					if (((CBannerConfig)(this)).RoleLoginEnd != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0266;
				case 23:
					if (((CBannerConfig)(this)).IsOpen != 0)
					{
						num = 1;
						continue;
					}
					goto IL_043f;
				case 8:
					if (((CBannerConfig)(this)).Remark.Length != 0)
					{
						num = 6;
						continue;
					}
					goto IL_03cd;
				case 5:
					if (((CBannerConfig)(this)).JumpId != 0)
					{
						num = 17;
						continue;
					}
					goto IL_02f3;
				case 10:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 4:
					num2 ^= ((CBannerConfig)(this)).RoleLoginEnd.GetHashCode();
					goto IL_0266;
				case 0:
					if (((CBannerConfig)(this)).BeginTime != 0L)
					{
						num = 16;
						continue;
					}
					goto IL_030b;
				case 27:
					if (((CBannerConfig)(this)).ServerOpenBegin != 0)
					{
						num = 12;
						continue;
					}
					goto IL_00c5;
				case 3:
					num2 ^= ((CBannerConfig)(this)).Priority.GetHashCode();
					goto IL_041e;
				case 13:
					if (((CBannerConfig)(this)).Priority != 0)
					{
						num = 3;
						continue;
					}
					goto IL_041e;
				case 29:
					num2 = ExprUtility.Xor((num2), (((CBannerConfig)(this)).ImgId.GetHashCode()));
					goto IL_04ba;
				case 12:
					num2 ^= ((CBannerConfig)(this)).ServerOpenBegin.GetHashCode();
					goto IL_00c5;
				case 25:
					num2 ^= ((CBannerConfig)(this)).BannerType.GetHashCode();
					goto IL_04ae;
				case 15:
					num2 ^= ((CBannerConfig)(this)).RoleLoginBegin.GetHashCode();
					goto IL_0121;
				case 24:
					if (((CBannerConfig)(this)).ActId != 0)
					{
						num = 18;
						continue;
					}
					goto IL_044b;
				case 17:
					num2 ^= ((CBannerConfig)(this)).JumpId.GetHashCode();
					goto IL_02f3;
				case 20:
					num2 ^= ((CBannerConfig)(this)).EndTime.GetHashCode();
					goto IL_02ff;
				case 19:
					num2 ^= optWday_.GetHashCode();
					if (((CBannerConfig)(this)).RoleLoginBegin != 0)
					{
						num = 15;
						continue;
					}
					goto IL_0121;
				case 18:
					num2 = ExprUtility.Xor((num2), (((CBannerConfig)(this)).ActId.GetHashCode()));
					goto IL_044b;
				case 14:
					if (((CBannerConfig)(this)).ServerOpenEnd != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0317;
				case 7:
					if (((CBannerConfig)(this)).ImgId != 0)
					{
						num = 29;
						continue;
					}
					goto IL_04ba;
				case 11:
					num2 ^= ((CBannerConfig)(this)).ServerOpenEnd.GetHashCode();
					goto IL_0317;
				case 21:
					num2 = ExprUtility.Xor((num2), (((CBannerConfig)(this)).Id.GetHashCode()));
					goto IL_0272;
				case 28:
					if (((CBannerConfig)(this)).BannerType != EBannerType.EmptyPlaceholder)
					{
						num = 25;
						continue;
					}
					goto IL_04ae;
				case 9:
					if (((CBannerConfig)(this)).EndTime != 0L)
					{
						num = 20;
						continue;
					}
					goto IL_02ff;
				case 1:
					num2 ^= ((CBannerConfig)(this)).IsOpen.GetHashCode();
					goto IL_043f;
				case 6:
					num2 ^= ((CBannerConfig)(this)).Remark.GetHashCode();
					goto IL_03cd;
				case 16:
					{
						num2 ^= ((CBannerConfig)(this)).BeginTime.GetHashCode();
						goto IL_030b;
					}
					IL_02f3:
					num = 23;
					continue;
					IL_03cd:
					num = 24;
					continue;
					IL_0317:
					num = 8;
					continue;
					IL_02ff:
					num = 19;
					continue;
					IL_044b:
					num = 2;
					continue;
					IL_0121:
					num = 26;
					continue;
					IL_04ae:
					num = 13;
					continue;
					IL_04ba:
					num = 5;
					continue;
					IL_043f:
					num = 0;
					continue;
					IL_041e:
					num = 7;
					continue;
					IL_00c5:
					num = 14;
					continue;
					IL_0272:
					num = 28;
					continue;
					IL_030b:
					num = 9;
					continue;
					IL_0266:
					num = 27;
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
						goto __obf_state_1419_default;
			__obf_state_1419_default:
				if (((CBannerConfig)(this)).Id != 0)
				{
					goto __obf_state_1419_21;
				}
				goto IL_057f;
			__obf_state_1419_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CBannerConfig)(this)).IsOpen));
				goto IL_0387;
			__obf_state_1419_17:
				if (((CBannerConfig)(this)).ServerOpenBegin != 0)
				{
					goto __obf_state_1419_29;
				}
				goto IL_01de;
			__obf_state_1419_20:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CBannerConfig)(this)).Priority));
				goto IL_0247;
			__obf_state_1419_29:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(537900291 ^ 0x200FB563))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CBannerConfig)(this)).ServerOpenBegin));
				goto IL_01de;
			__obf_state_1419_3:
				if (_unknownFields != null)
				{
					goto __obf_state_1419_4;
				}
				return;
			__obf_state_1419_14:
				if (((CBannerConfig)(this)).ServerOpenEnd != 0)
				{
					goto __obf_state_1419_18;
				}
				goto IL_0296;
			__obf_state_1419_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1419_25:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((CBannerConfig)(this)).BannerType));
				goto IL_0227;
			__obf_state_1419_6:
				if (((CBannerConfig)(this)).BeginTime != 0L)
				{
					goto __obf_state_1419_28;
				}
				goto IL_033c;
			__obf_state_1419_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(114))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CBannerConfig)(this)).Remark));
				goto IL_02e7;
			__obf_state_1419_24:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(88))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CBannerConfig)(this)).RoleLoginEnd));
				goto IL_00f7;
			__obf_state_1419_27:
				if (((CBannerConfig)(this)).Priority != 0)
				{
					goto __obf_state_1419_20;
				}
				goto IL_0247;
			__obf_state_1419_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CBannerConfig)(this)).ImgId));
				goto IL_04fe;
			__obf_state_1419_10:
				if (((CBannerConfig)(this)).Remark.Length != 0)
				{
					goto __obf_state_1419_1;
				}
				goto IL_02e7;
			__obf_state_1419_23:
				if (((CBannerConfig)(this)).RoleLoginEnd != 0)
				{
					goto __obf_state_1419_24;
				}
				goto IL_00f7;
			__obf_state_1419_18:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)104)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CBannerConfig)(this)).ServerOpenEnd));
				goto IL_0296;
			__obf_state_1419_5:
				if (((CBannerConfig)(this)).ActId != 0)
				{
					goto __obf_state_1419_19;
				}
				goto IL_01a8;
			__obf_state_1419_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((CBannerConfig)(this)).EndTime));
				goto IL_0331;
			__obf_state_1419_7:
				if (((CBannerConfig)(this)).ImgId != 0)
				{
					goto __obf_state_1419_2;
				}
				goto IL_04fe;
			__obf_state_1419_12:
				((RepeatedField<int>)(optWday_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_optWday_codec));
				if (((CBannerConfig)(this)).RoleLoginBegin != 0)
				{
					goto __obf_state_1419_8;
				}
				goto IL_028b;
			__obf_state_1419_21:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CBannerConfig)(this)).Id));
				goto IL_057f;
			__obf_state_1419_11:
				if (((CBannerConfig)(this)).BannerType != EBannerType.EmptyPlaceholder)
				{
					goto __obf_state_1419_25;
				}
				goto IL_0227;
			__obf_state_1419_19:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-171522565), (171522685)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CBannerConfig)(this)).ActId));
				goto IL_01a8;
			__obf_state_1419_9:
				if (((CBannerConfig)(this)).IsOpen != 0)
				{
					goto __obf_state_1419_0;
				}
				goto IL_0387;
			__obf_state_1419_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CBannerConfig)(this)).JumpId));
				goto IL_0280;
			__obf_state_1419_13:
				if (((CBannerConfig)(this)).EndTime != 0L)
				{
					goto __obf_state_1419_16;
				}
				goto IL_0331;
			__obf_state_1419_28:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((CBannerConfig)(this)).BeginTime));
				goto IL_033c;
			__obf_state_1419_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CBannerConfig)(this)).RoleLoginBegin));
				goto IL_028b;
			__obf_state_1419_22:
				{
					if (((CBannerConfig)(this)).JumpId != 0)
					{
						goto __obf_state_1419_15;
					}
					goto IL_0280;
				}
			IL_0387:
				goto __obf_state_1419_6;
			IL_0296:
				goto __obf_state_1419_10;
			IL_0280:
				goto __obf_state_1419_9;
			IL_028b:
				goto __obf_state_1419_23;
			IL_0331:
				goto __obf_state_1419_12;
			IL_0247:
				goto __obf_state_1419_7;
			IL_01a8:
				goto __obf_state_1419_3;
			IL_057f:
				goto __obf_state_1419_11;
			IL_04fe:
				goto __obf_state_1419_22;
			IL_01de:
				goto __obf_state_1419_14;
			IL_00f7:
				goto __obf_state_1419_17;
			IL_02e7:
				goto __obf_state_1419_5;
			IL_033c:
				goto __obf_state_1419_13;
			IL_0227:
				goto __obf_state_1419_27;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 28;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 16:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((CBannerConfig)(this)).Remark))));
					goto IL_052d;
				case 12:
					if (((CBannerConfig)(this)).Priority != 0)
					{
						num = 18;
						continue;
					}
					goto IL_05c6;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((CBannerConfig)(this)).JumpId))))));
					goto IL_037a;
				case 19:
					if (((CBannerConfig)(this)).ActId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_017e;
				case 7:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 9:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 6:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((CBannerConfig)(this)).ServerOpenBegin))))));
					goto IL_01aa;
				case 25:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((CBannerConfig)(this)).BannerType));
					goto IL_0261;
				case 1:
					if (((CBannerConfig)(this)).ImgId != 0)
					{
						num = 17;
						continue;
					}
					goto IL_029e;
				case 22:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt64Size((((CBannerConfig)(this)).BeginTime));
					goto IL_0401;
				case 10:
					num2 += ((RepeatedField<int>)(optWday_)).CalculateSize((FieldCodec<int>)(_repeated_optWday_codec));
					if (((CBannerConfig)(this)).RoleLoginBegin != 0)
					{
						num = 24;
						continue;
					}
					goto IL_0105;
				case 13:
					if (((CBannerConfig)(this)).IsOpen != 0)
					{
						num = 29;
						continue;
					}
					goto IL_014b;
				case 0:
					if (((CBannerConfig)(this)).EndTime != 0L)
					{
						num = 21;
						continue;
					}
					goto IL_024b;
				case 24:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CBannerConfig)(this)).RoleLoginBegin));
					goto IL_0105;
				case 18:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((CBannerConfig)(this)).Priority))));
					goto IL_05c6;
				case 8:
					if (((CBannerConfig)(this)).RoleLoginEnd != 0)
					{
						num = 14;
						continue;
					}
					goto IL_02a9;
				case 20:
					if (((CBannerConfig)(this)).ServerOpenBegin != 0)
					{
						num = 6;
						continue;
					}
					goto IL_01aa;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CBannerConfig)(this)).ActId));
					goto IL_017e;
				case 15:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((CBannerConfig)(this)).ServerOpenEnd))));
					goto IL_0168;
				default:
					num2 = 0;
					if (((CBannerConfig)(this)).Id != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0538;
				case 5:
					if (((CBannerConfig)(this)).Remark.Length != 0)
					{
						num = 16;
						continue;
					}
					goto IL_052d;
				case 23:
					if (((CBannerConfig)(this)).ServerOpenEnd != 0)
					{
						num = 15;
						continue;
					}
					goto IL_0168;
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CBannerConfig)(this)).Id));
					goto IL_0538;
				case 26:
					if (((CBannerConfig)(this)).JumpId != 0)
					{
						num = 4;
						continue;
					}
					goto IL_037a;
				case 29:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CBannerConfig)(this)).IsOpen));
					goto IL_014b;
				case 21:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt64Size((((CBannerConfig)(this)).EndTime));
					goto IL_024b;
				case 17:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((CBannerConfig)(this)).ImgId))));
					goto IL_029e;
				case 27:
					if (((CBannerConfig)(this)).BeginTime != 0L)
					{
						num = 22;
						continue;
					}
					goto IL_0401;
				case 14:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CBannerConfig)(this)).RoleLoginEnd));
					goto IL_02a9;
				case 11:
					{
						if (((CBannerConfig)(this)).BannerType != EBannerType.EmptyPlaceholder)
						{
							num = 25;
							continue;
						}
						goto IL_0261;
					}
					IL_01aa:
					num = 23;
					continue;
					IL_05c6:
					num = 1;
					continue;
					IL_0538:
					num = 11;
					continue;
					IL_0168:
					num = 5;
					continue;
					IL_017e:
					num = 9;
					continue;
					IL_02a9:
					num = 20;
					continue;
					IL_024b:
					num = 10;
					continue;
					IL_037a:
					num = 13;
					continue;
					IL_014b:
					num = 27;
					continue;
					IL_0105:
					num = 8;
					continue;
					IL_0401:
					num = 0;
					continue;
					IL_052d:
					num = 19;
					continue;
					IL_029e:
					num = 26;
					continue;
					IL_0261:
					num = 12;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CBannerConfig other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1420_default;
			__obf_state_1420_20:
				if (((CBannerConfig)(other)).ServerOpenBegin != 0)
				{
					goto __obf_state_1420_14;
				}
				goto IL_03d5;
			__obf_state_1420_25:
				if (((CBannerConfig)(other)).Priority != 0)
				{
					goto __obf_state_1420_19;
				}
				goto IL_02c3;
			__obf_state_1420_3:
				if (((CBannerConfig)(other)).ServerOpenEnd != 0)
				{
					goto __obf_state_1420_15;
				}
				goto IL_0273;
			__obf_state_1420_23:
				((CBannerConfig)(this)).BannerType = (Cfg.Banner.EBannerType)((int)((CBannerConfig)(other)).BannerType);
				goto IL_0467;
			__obf_state_1420_22:
				if (((CBannerConfig)(other)).Remark.Length != 0)
				{
					goto __obf_state_1420_21;
				}
				goto IL_0446;
			__obf_state_1420_2:
				if (((CBannerConfig)(other)).RoleLoginEnd != 0)
				{
					goto __obf_state_1420_16;
				}
				goto IL_0347;
			__obf_state_1420_28:
				((CBannerConfig)(this)).ImgId = (((CBannerConfig)(other)).ImgId);
				goto IL_02ce;
			__obf_state_1420_26:
				((CBannerConfig)(this)).BeginTime = (((CBannerConfig)(other)).BeginTime);
				goto IL_0157;
			__obf_state_1420_7:
				((CBannerConfig)(this)).RoleLoginBegin = (((CBannerConfig)(other)).RoleLoginBegin);
				goto IL_03f2;
			__obf_state_1420_0:
				((CBannerConfig)(this)).Id = (((CBannerConfig)(other)).Id);
				goto IL_014c;
			__obf_state_1420_17:
				if (((CBannerConfig)(other)).BannerType != EBannerType.EmptyPlaceholder)
				{
					goto __obf_state_1420_23;
				}
				goto IL_0467;
			__obf_state_1420_18:
				((CBannerConfig)(this)).JumpId = (((CBannerConfig)(other)).JumpId);
				goto IL_0185;
			__obf_state_1420_14:
				((CBannerConfig)(this)).ServerOpenBegin = (((CBannerConfig)(other)).ServerOpenBegin);
				goto IL_03d5;
			__obf_state_1420_19:
				((CBannerConfig)(this)).Priority = (((CBannerConfig)(other)).Priority);
				goto IL_02c3;
			__obf_state_1420_11:
				if (((CBannerConfig)(other)).EndTime != 0L)
				{
					goto __obf_state_1420_8;
				}
				goto IL_035d;
			__obf_state_1420_16:
				((CBannerConfig)(this)).RoleLoginEnd = (((CBannerConfig)(other)).RoleLoginEnd);
				goto IL_0347;
			__obf_state_1420_1:
				if (((CBannerConfig)(other)).IsOpen != 0)
				{
					goto __obf_state_1420_12;
				}
				goto IL_0162;
			__obf_state_1420_27:
				((CBannerConfig)(this)).ActId = (((CBannerConfig)(other)).ActId);
				goto IL_043b;
			__obf_state_1420_24:
				if (((CBannerConfig)(other)).ActId != 0)
				{
					goto __obf_state_1420_27;
				}
				goto IL_043b;
			__obf_state_1420_8:
				((CBannerConfig)(this)).EndTime = (((CBannerConfig)(other)).EndTime);
				goto IL_035d;
			__obf_state_1420_12:
				((CBannerConfig)(this)).IsOpen = (((CBannerConfig)(other)).IsOpen);
				goto IL_0162;
			__obf_state_1420_10:
				if (((CBannerConfig)(other)).BeginTime != 0L)
				{
					goto __obf_state_1420_26;
				}
				goto IL_0157;
			__obf_state_1420_13:
				((RepeatedField<int>)(optWday_)).Add((IEnumerable<int>)(other.optWday_));
				if (((CBannerConfig)(other)).RoleLoginBegin != 0)
				{
					goto __obf_state_1420_7;
				}
				goto IL_03f2;
			__obf_state_1420_default:
				if (((CBannerConfig)(other)).Id != 0)
				{
					goto __obf_state_1420_0;
				}
				goto IL_014c;
			__obf_state_1420_6:
				if (((CBannerConfig)(other)).ImgId != 0)
				{
					goto __obf_state_1420_28;
				}
				goto IL_02ce;
			__obf_state_1420_4:
				if (((CBannerConfig)(other)).JumpId != 0)
				{
					goto __obf_state_1420_18;
				}
				goto IL_0185;
			__obf_state_1420_15:
				((CBannerConfig)(this)).ServerOpenEnd = (((CBannerConfig)(other)).ServerOpenEnd);
				goto IL_0273;
			__obf_state_1420_21:
				((CBannerConfig)(this)).Remark = (string)(((CBannerConfig)(other)).Remark);
				goto IL_0446;
			__obf_state_1420_5:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_02c3:
				goto __obf_state_1420_6;
			IL_0446:
				goto __obf_state_1420_24;
			IL_0467:
				goto __obf_state_1420_25;
			IL_043b:
				goto __obf_state_1420_5;
			IL_0162:
				goto __obf_state_1420_10;
			IL_0273:
				goto __obf_state_1420_22;
			IL_035d:
				goto __obf_state_1420_13;
			IL_0185:
				goto __obf_state_1420_1;
			IL_014c:
				goto __obf_state_1420_17;
			IL_03f2:
				goto __obf_state_1420_2;
			IL_0157:
				goto __obf_state_1420_11;
			IL_02ce:
				goto __obf_state_1420_4;
			IL_03d5:
				goto __obf_state_1420_3;
			IL_0347:
				goto __obf_state_1420_20;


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
				int num = 31;
				while (true)
				{
					switch (num)
					{
					case 26:
						if (num2 != (uint)64)
						{
							goto IL_0391;
						}
						num = 1;
						continue;
					case 20:
						num = ((num2 == (uint)56) ? 6 : 26);
						continue;
					case 2:
						((CBannerConfig)(this)).ActId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						if (num2 != (uint)32)
						{
							goto IL_0391;
						}
						num = 35;
						continue;
					case 10:
						if (num2 != (uint)104)
						{
							goto IL_0391;
						}
						num = 0;
						continue;
					case 22:
						if (num2 != (uint)(0x21E7AF9D ^ 568831959))
						{
							goto IL_0391;
						}
						goto IL_04fd;
					case 7:
						num = ((num2 <= (uint)(2107430259 ^ 0x7D9CD543)) ? 29 : 20);
						continue;
					case 38:
						num = ((num2 > (uint)ExprUtility.Add((-1630708005), (1630708093))) ? 39 : 30);
						continue;
					case 37:
						((CBannerConfig)(this)).RoleLoginBegin = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 34:
						if (num2 == (uint)(2107430259 ^ 0x7D9CD543))
						{
							num = 18;
							continue;
						}
						goto IL_0391;
					case 3:
						((CBannerConfig)(this)).RoleLoginEnd = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 23:
						((CBannerConfig)(this)).BannerType = (Cfg.Banner.EBannerType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 30:
						num = ((num2 <= (uint)ExprUtility.Xor((568831901), (568831959))) ? 4 : 15);
						continue;
					case 25:
						num = ((num2 <= (uint)16) ? 32 : 12);
						continue;
					case 36:
						((CBannerConfig)(this)).JumpId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 13:
						((RepeatedField<int>)(optWday_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_optWday_codec));
						break;
					case 17:
						((CBannerConfig)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						((CBannerConfig)(this)).BeginTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 32:
						num = ((num2 != (uint)8) ? 9 : 17);
						continue;
					case 28:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 9:
						if (num2 != (uint)16)
						{
							goto IL_0391;
						}
						num = 23;
						continue;
					case 31:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 33;
						continue;
					case 0:
						((CBannerConfig)(this)).ServerOpenEnd = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 21:
						if (num2 == (uint)(120))
						{
							num = 2;
							continue;
						}
						goto IL_0391;
					case 12:
						num = ((num2 != (uint)(24)) ? 8 : 24);
						continue;
					case 35:
						((CBannerConfig)(this)).ImgId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 <= (uint)64) ? 14 : 38);
						continue;
					case 4:
						if (num2 != (uint)72)
						{
							num = 22;
							continue;
						}
						goto IL_04fd;
					case 24:
						((CBannerConfig)(this)).Priority = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 18:
						((CBannerConfig)(this)).IsOpen = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 16:
						((CBannerConfig)(this)).Remark = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 11:
						((CBannerConfig)(this)).ServerOpenBegin = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 29:
						num = ((num2 == (uint)(40)) ? 36 : 34);
						continue;
					case 39:
						num = ((num2 <= (uint)104) ? 19 : 5);
						continue;
					case 5:
						num = ((num2 == (uint)(114)) ? 16 : 21);
						continue;
					case 15:
						num = ((num2 == (uint)80) ? 37 : 27);
						continue;
					case 19:
						num = ((num2 == (uint)(537900291 ^ 0x200FB563)) ? 11 : 10);
						continue;
					case 14:
						num = ((num2 > (uint)32) ? 7 : 25);
						continue;
					case 1:
						((CBannerConfig)(this)).EndTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 27:
						{
							if (num2 != (uint)(88))
							{
								goto IL_0391;
							}
							num = 3;
							continue;
						}
						IL_04fd:
						num = 13;
						continue;
						IL_0391:
						num = 28;
						continue;
					}
					break;
				}
			}
		}
	}
}
