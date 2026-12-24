namespace Cfg.Act
{
	public sealed class CActConfig : IMessage<CActConfig>, IMessage, IEquatable<CActConfig>, IDeepCloneable<CActConfig>, IBufferMessage
	{
		private static readonly MessageParser<CActConfig> _parser = new MessageParser<CActConfig>(() => new CActConfig());

		private UnknownFieldSet _unknownFields;

		private int _hasBits0;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int ShowOrderFieldNumber = 2;

		private int showOrder_;

		public const int TypeFieldNumber = 3;

		private EActType type_;

		public const int ShowTypeFieldNumber = 4;

		private EActShowType showType_;

		public const int NameFieldNumber = 5;

		private int name_;

		public const int ShortNameFieldNumber = 6;

		private int shortName_;

		public const int IsOpenFieldNumber = 7;

		private int isOpen_;

		public const int BeginTimeFieldNumber = 8;

		private long beginTime_;

		public const int EndTimeFieldNumber = 9;

		private long endTime_;

		public const int OptBeginTimeFieldNumber = 10;

		private long optBeginTime_;

		public const int OptEndTimeFieldNumber = 11;

		private long optEndTime_;

		public const int OptWdayFieldNumber = 12;

		private static readonly FieldCodec<int> _repeated_optWday_codec = FieldCodec.ForInt32(((uint)98));

		private readonly RepeatedField<int> optWday_ = new RepeatedField<int>();

		public const int ServerOpenBeginFieldNumber = 13;

		private int serverOpenBegin_;

		public const int ServerOpenEndFieldNumber = 14;

		private int serverOpenEnd_;

		public const int RoleLoginBeginFieldNumber = 15;

		private int roleLoginBegin_;

		public const int RoleLoginEndFieldNumber = 16;

		private int roleLoginEnd_;

		public const int TimeTypeFieldNumber = 17;

		private int timeType_;

		public const int MinLevelFieldNumber = 18;

		private int minLevel_;

		public const int UnlockTaskIdFieldNumber = 19;

		private int unlockTaskId_;

		public const int DescFieldNumber = 20;

		private int desc_;

		public const int SubDescFieldNumber = 21;

		private int subDesc_;

		public const int ImgTypeFieldNumber = 22;

		private string imgType_ = "";

		public const int ImgBackgroundFieldNumber = 23;

		private string imgBackground_ = "";

		public const int PrefabBackgroundFieldNumber = 24;

		private string prefabBackground_ = "";

		public const int DisappearFieldNumber = 25;

		private int disappear_;

		public const int HiddenFieldNumber = 26;

		private int hidden_;

		public const int ActEndSendMailRewardFieldNumber = 27;

		private int actEndSendMailReward_;

		public const int AppVersionIosFieldNumber = 28;

		private int appVersionIos_;

		public const int ResVersionIosFieldNumber = 29;

		private int resVersionIos_;

		public const int AppVersionAndroidFieldNumber = 30;

		private int appVersionAndroid_;

		public const int ResVersionAndroidFieldNumber = 31;

		private int resVersionAndroid_;

		public const int CrossDayRefreshTimeFieldNumber = 32;

		private long crossDayRefreshTime_;

		[DebuggerNonUserCode]
		public static MessageParser<CActConfig> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgActReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1691519837), (0))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CActConfig.Descriptor;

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
		public int ShowOrder
		{
			get
			{
				return showOrder_;
			}
			set
			{
				showOrder_ = value;
			}
		}

		[DebuggerNonUserCode]
		public EActType Type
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
		public EActShowType ShowType
		{
			get
			{
				return showType_;
			}
			set
			{
				showType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Name
		{
			get
			{
				return name_;
			}
			set
			{
				name_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ShortName
		{
			get
			{
				return shortName_;
			}
			set
			{
				shortName_ = value;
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
		public long OptBeginTime
		{
			get
			{
				return optBeginTime_;
			}
			set
			{
				optBeginTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long OptEndTime
		{
			get
			{
				return optEndTime_;
			}
			set
			{
				optEndTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> OptWday => optWday_;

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
		public int TimeType
		{
			get
			{
				return timeType_;
			}
			set
			{
				timeType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MinLevel
		{
			get
			{
				return minLevel_;
			}
			set
			{
				minLevel_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int UnlockTaskId
		{
			get
			{
				return unlockTaskId_;
			}
			set
			{
				unlockTaskId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Desc
		{
			get
			{
				return desc_;
			}
			set
			{
				desc_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SubDesc
		{
			get
			{
				return subDesc_;
			}
			set
			{
				subDesc_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string ImgType
		{
			get
			{
				return imgType_;
			}
			set
			{
				imgType_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string ImgBackground
		{
			get
			{
				return imgBackground_;
			}
			set
			{
				imgBackground_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string PrefabBackground
		{
			get
			{
				return prefabBackground_;
			}
			set
			{
				prefabBackground_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int Disappear
		{
			get
			{
				return disappear_;
			}
			set
			{
				disappear_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Hidden
		{
			get
			{
				return hidden_;
			}
			set
			{
				hidden_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ActEndSendMailReward
		{
			get
			{
				return actEndSendMailReward_;
			}
			set
			{
				actEndSendMailReward_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int AppVersionIos
		{
			get
			{
				return appVersionIos_;
			}
			set
			{
				appVersionIos_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ResVersionIos
		{
			get
			{
				return resVersionIos_;
			}
			set
			{
				resVersionIos_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int AppVersionAndroid
		{
			get
			{
				return appVersionAndroid_;
			}
			set
			{
				appVersionAndroid_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ResVersionAndroid
		{
			get
			{
				return resVersionAndroid_;
			}
			set
			{
				resVersionAndroid_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long CrossDayRefreshTime
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 2:
						return crossDayRefreshTime_;
					case 0:
						return ExprUtility.Multiply((-1691519837), (0));
					}
					num = (((_hasBits0 & (1)) != 0) ? 2 : 0);
				}
			}
			set
			{
				_hasBits0 |= 1;
				crossDayRefreshTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool HasCrossDayRefreshTime => (uint)(_hasBits0 & (1)) > (uint)(0);

		[DebuggerNonUserCode]
		public CActConfig()
		{
		}

		[DebuggerNonUserCode]
		public CActConfig(CActConfig other)
			: this()
		{
			_hasBits0 = other._hasBits0;
			id_ = other.id_;
			showOrder_ = other.showOrder_;
			type_ = other.type_;
			showType_ = other.showType_;
			name_ = other.name_;
			shortName_ = other.shortName_;
			isOpen_ = other.isOpen_;
			beginTime_ = other.beginTime_;
			endTime_ = other.endTime_;
			optBeginTime_ = other.optBeginTime_;
			optEndTime_ = other.optEndTime_;
			optWday_ = ((RepeatedField<int>)(other.optWday_)).Clone();
			serverOpenBegin_ = other.serverOpenBegin_;
			serverOpenEnd_ = other.serverOpenEnd_;
			roleLoginBegin_ = other.roleLoginBegin_;
			roleLoginEnd_ = other.roleLoginEnd_;
			timeType_ = other.timeType_;
			minLevel_ = other.minLevel_;
			unlockTaskId_ = other.unlockTaskId_;
			desc_ = other.desc_;
			subDesc_ = other.subDesc_;
			imgType_ = other.imgType_;
			imgBackground_ = other.imgBackground_;
			prefabBackground_ = other.prefabBackground_;
			disappear_ = other.disappear_;
			hidden_ = other.hidden_;
			actEndSendMailReward_ = other.actEndSendMailReward_;
			appVersionIos_ = other.appVersionIos_;
			resVersionIos_ = other.resVersionIos_;
			appVersionAndroid_ = other.appVersionAndroid_;
			resVersionAndroid_ = other.resVersionAndroid_;
			crossDayRefreshTime_ = other.crossDayRefreshTime_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CActConfig Clone()
		{
			return new CActConfig(this);
		}

		[DebuggerNonUserCode]
		public void ClearCrossDayRefreshTime()
		{
			_hasBits0 &= -2;
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CActConfig)(this)).Equals((CActConfig)(other as CActConfig));
		}

		[DebuggerNonUserCode]
		public bool Equals(CActConfig other)
		{
			int num = ((other == null) ? 59 : 47);
			while (true)
			{
				switch (num)
				{
				case 27:
					return (byte)(0) != 0;
				case 23:
					return (byte)(0) != 0;
				case 16:
					num = ((((CActConfig)(this)).TimeType == ((CActConfig)(other)).TimeType) ? 22 : 8);
					break;
				case 46:
					num = ((((CActConfig)(this)).AppVersionAndroid != ((CActConfig)(other)).AppVersionAndroid) ? 4 : 14);
					break;
				case 42:
					return (byte)(0) != 0;
				case 29:
					num = ((((CActConfig)(this)).UnlockTaskId != ((CActConfig)(other)).UnlockTaskId) ? 45 : 63);
					break;
				case 43:
					num = ((((CActConfig)(this)).RoleLoginEnd != ((CActConfig)(other)).RoleLoginEnd) ? 25 : 16);
					break;
				case 39:
					num = ((!((RepeatedField<int>)(optWday_)).Equals((RepeatedField<int>)(other.optWday_))) ? 34 : 38);
					break;
				case 55:
					num = ((((CActConfig)(this)).EndTime != ((CActConfig)(other)).EndTime) ? 13 : 12);
					break;
				case 31:
					num = ((((CActConfig)(this)).CrossDayRefreshTime != ((CActConfig)(other)).CrossDayRefreshTime) ? 66 : 51);
					break;
				case 18:
					num = ((!(((CActConfig)(this)).ImgType != ((CActConfig)(other)).ImgType)) ? 65 : 62);
					break;
				case 37:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					num = ((((CActConfig)(this)).ShowType == ((CActConfig)(other)).ShowType) ? 50 : 32);
					break;
				case 3:
					num = ((((CActConfig)(this)).AppVersionIos == ((CActConfig)(other)).AppVersionIos) ? 36 : 5);
					break;
				case 5:
					return (byte)(0) != 0;
				case 14:
					num = ((((CActConfig)(this)).ResVersionAndroid == ((CActConfig)(other)).ResVersionAndroid) ? 31 : 28);
					break;
				case 8:
					return (byte)(0) != 0;
				case 10:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 12:
					num = ((((CActConfig)(this)).OptBeginTime == ((CActConfig)(other)).OptBeginTime) ? 19 : 21);
					break;
				case 25:
					return (byte)(0) != 0;
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 61:
					num = ((((CActConfig)(this)).RoleLoginBegin == ((CActConfig)(other)).RoleLoginBegin) ? 43 : 67);
					break;
				case 36:
					num = ((((CActConfig)(this)).ResVersionIos != ((CActConfig)(other)).ResVersionIos) ? 24 : 46);
					break;
				case 50:
					num = ((((CActConfig)(this)).Name == ((CActConfig)(other)).Name) ? 52 : 37);
					break;
				case 65:
					num = ((!(((CActConfig)(this)).ImgBackground != ((CActConfig)(other)).ImgBackground)) ? 33 : 60);
					break;
				case 60:
					return (byte)(0) != 0;
				case 67:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 41:
					num = ((((CActConfig)(this)).SubDesc != ((CActConfig)(other)).SubDesc) ? 1 : 18);
					break;
				case 62:
					return (byte)(0) != 0;
				case 40:
					num = ((((CActConfig)(this)).ActEndSendMailReward != ((CActConfig)(other)).ActEndSendMailReward) ? 54 : 3);
					break;
				case 56:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 53:
					return (byte)(0) != 0;
				case 2:
					num = ((((CActConfig)(this)).IsOpen == ((CActConfig)(other)).IsOpen) ? 44 : 23);
					break;
				case 47:
					num = ((other != this) ? 57 : 10);
					break;
				case 15:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 9:
					return (byte)(0) != 0;
				case 66:
					return (byte)(0) != 0;
				case 20:
					num = ((((CActConfig)(this)).ShowOrder != ((CActConfig)(other)).ShowOrder) ? 42 : 17);
					break;
				case 48:
					num = ((((CActConfig)(this)).Hidden == ((CActConfig)(other)).Hidden) ? 40 : 9);
					break;
				case 44:
					num = ((((CActConfig)(this)).BeginTime != ((CActConfig)(other)).BeginTime) ? 35 : 55);
					break;
				case 45:
					return (byte)(0) != 0;
				case 52:
					num = ((((CActConfig)(this)).ShortName != ((CActConfig)(other)).ShortName) ? 30 : 2);
					break;
				case 4:
					return (byte)(0) != 0;
				case 24:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 21:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 38:
					num = ((((CActConfig)(this)).ServerOpenBegin == ((CActConfig)(other)).ServerOpenBegin) ? 58 : 0);
					break;
				case 1:
					return (byte)(0) != 0;
				case 58:
					num = ((((CActConfig)(this)).ServerOpenEnd == ((CActConfig)(other)).ServerOpenEnd) ? 61 : 64);
					break;
				case 35:
					return (byte)(0) != 0;
				case 57:
					num = ((((CActConfig)(this)).Id == ((CActConfig)(other)).Id) ? 20 : 6);
					break;
				case 32:
					return (byte)(0) != 0;
				case 34:
					return (byte)(0) != 0;
				case 54:
					return (byte)(0) != 0;
				case 33:
					num = ((((CActConfig)(this)).PrefabBackground != ((CActConfig)(other)).PrefabBackground) ? 56 : 49);
					break;
				case 26:
					return (byte)(0) != 0;
				case 30:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				case 19:
					num = ((((CActConfig)(this)).OptEndTime == ((CActConfig)(other)).OptEndTime) ? 39 : 53);
					break;
				case 64:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 17:
					num = ((((CActConfig)(this)).Type == ((CActConfig)(other)).Type) ? 11 : 26);
					break;
				case 22:
					num = ((((CActConfig)(this)).MinLevel != ((CActConfig)(other)).MinLevel) ? 7 : 29);
					break;
				case 28:
					return (byte)(0) != 0;
				case 63:
					num = ((((CActConfig)(this)).Desc != ((CActConfig)(other)).Desc) ? 15 : 41);
					break;
				case 6:
					return (byte)(0) != 0;
				case 49:
					num = ((((CActConfig)(this)).Disappear == ((CActConfig)(other)).Disappear) ? 48 : 27);
					break;
				case 51:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 10;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 61:
					if (((CActConfig)(this)).ResVersionAndroid != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0630;
				case 41:
					if (((CActConfig)(this)).ResVersionIos != 0)
					{
						num = 52;
						continue;
					}
					goto IL_0729;
				case 51:
					if (((CActConfig)(this)).OptBeginTime != 0L)
					{
						num = 13;
						continue;
					}
					goto IL_0273;
				case 33:
					num2 = ExprUtility.Xor((num2), (((CActConfig)(this)).EndTime.GetHashCode()));
					goto IL_0735;
				case 40:
					if (((CActConfig)(this)).UnlockTaskId != 0)
					{
						num = 36;
						continue;
					}
					goto IL_0128;
				case 47:
					if (((CActConfig)(this)).Hidden != 0)
					{
						num = 45;
						continue;
					}
					goto IL_0569;
				case 43:
					if (((CActConfig)(this)).Desc != 0)
					{
						num = 37;
						continue;
					}
					goto IL_09ab;
				case 58:
					if (((CActConfig)(this)).SubDesc != 0)
					{
						num = 62;
						continue;
					}
					goto IL_0479;
				case 42:
					if (((CActConfig)(this)).BeginTime != 0L)
					{
						num = 48;
						continue;
					}
					goto IL_0684;
				case 32:
					if (((CActConfig)(this)).AppVersionIos != 0)
					{
						num = 29;
						continue;
					}
					goto IL_075a;
				case 3:
					if (((CActConfig)(this)).Name != 0)
					{
						num = 21;
						continue;
					}
					goto IL_0772;
				case 23:
					num2 ^= ((CActConfig)(this)).OptEndTime.GetHashCode();
					goto IL_0267;
				case 53:
					if (((CActConfig)(this)).ImgType.Length != 0)
					{
						num = 46;
						continue;
					}
					goto IL_07b1;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((CActConfig)(this)).Id != 0)
					{
						num = 8;
						continue;
					}
					goto IL_01a7;
				case 7:
					if (((CActConfig)(this)).RoleLoginBegin != 0)
					{
						num = 19;
						continue;
					}
					goto IL_02fd;
				case 1:
					num2 ^= ((CActConfig)(this)).RoleLoginEnd.GetHashCode();
					goto IL_0711;
				case 54:
					if (_unknownFields != null)
					{
						num = 49;
						continue;
					}
					break;
				case 37:
					num2 ^= ((CActConfig)(this)).Desc.GetHashCode();
					goto IL_09ab;
				case 46:
					num2 ^= ((CActConfig)(this)).ImgType.GetHashCode();
					goto IL_07b1;
				case 28:
					num2 ^= ((CActConfig)(this)).ShortName.GetHashCode();
					goto IL_0840;
				case 59:
					if (((CActConfig)(this)).EndTime != 0L)
					{
						num = 33;
						continue;
					}
					goto IL_0735;
				case 48:
					num2 ^= ((CActConfig)(this)).BeginTime.GetHashCode();
					goto IL_0684;
				case 15:
					if (((CActConfig)(this)).MinLevel != 0)
					{
						num = 26;
						continue;
					}
					goto IL_07a5;
				case 9:
					num2 = ExprUtility.Xor((num2), (((CActConfig)(this)).ResVersionAndroid.GetHashCode()));
					goto IL_0630;
				case 20:
					num2 ^= ((CActConfig)(this)).PrefabBackground.GetHashCode();
					goto IL_046d;
				case 5:
					num2 ^= ((CActConfig)(this)).AppVersionAndroid.GetHashCode();
					goto IL_060c;
				case 56:
					if (((CActConfig)(this)).ShortName != 0)
					{
						num = 28;
						continue;
					}
					goto IL_0840;
				case 19:
					num2 = ExprUtility.Xor((num2), (((CActConfig)(this)).RoleLoginBegin.GetHashCode()));
					goto IL_02fd;
				case 60:
					num2 ^= ((CActConfig)(this)).ShowType.GetHashCode();
					goto IL_01ec;
				case 16:
					num2 ^= ((CActConfig)(this)).IsOpen.GetHashCode();
					goto IL_01e0;
				case 62:
					num2 = ExprUtility.Xor((num2), (((CActConfig)(this)).SubDesc.GetHashCode()));
					goto IL_0479;
				case 31:
					num2 ^= ((CActConfig)(this)).ActEndSendMailReward.GetHashCode();
					goto IL_016a;
				case 50:
					if (((CActConfig)(this)).TimeType != 0)
					{
						num = 27;
						continue;
					}
					goto IL_02a9;
				case 18:
					num2 ^= optWday_.GetHashCode();
					if (((CActConfig)(this)).ServerOpenBegin != 0)
					{
						num = 25;
						continue;
					}
					goto IL_087f;
				case 6:
					if (((CActConfig)(this)).PrefabBackground.Length != 0)
					{
						num = 20;
						continue;
					}
					goto IL_046d;
				case 27:
					num2 ^= ((CActConfig)(this)).TimeType.GetHashCode();
					goto IL_02a9;
				case 35:
					if (((CActConfig)(this)).AppVersionAndroid != 0)
					{
						num = 5;
						continue;
					}
					goto IL_060c;
				case 21:
					num2 ^= ((CActConfig)(this)).Name.GetHashCode();
					goto IL_0772;
				case 36:
					num2 ^= ((CActConfig)(this)).UnlockTaskId.GetHashCode();
					goto IL_0128;
				case 24:
					if (((CActConfig)(this)).IsOpen != 0)
					{
						num = 16;
						continue;
					}
					goto IL_01e0;
				case 30:
					if (((CActConfig)(this)).Type != EActType.None)
					{
						num = 12;
						continue;
					}
					goto IL_07bd;
				case 22:
					num2 ^= ((CActConfig)(this)).CrossDayRefreshTime.GetHashCode();
					goto IL_071d;
				case 57:
					num2 ^= ((CActConfig)(this)).Disappear.GetHashCode();
					goto IL_0867;
				case 17:
					if (((CActConfig)(this)).ImgBackground.Length != 0)
					{
						num = 55;
						continue;
					}
					goto IL_0512;
				case 4:
					if (((CActConfig)(this)).ShowOrder != 0)
					{
						num = 39;
						continue;
					}
					goto IL_0149;
				case 34:
					if (((CActConfig)(this)).ShowType != EActShowType.None)
					{
						num = 60;
						continue;
					}
					goto IL_01ec;
				case 55:
					num2 ^= ((CActConfig)(this)).ImgBackground.GetHashCode();
					goto IL_0512;
				case 45:
					num2 ^= ((CActConfig)(this)).Hidden.GetHashCode();
					goto IL_0569;
				case 0:
					num2 ^= ((CActConfig)(this)).ServerOpenEnd.GetHashCode();
					goto IL_06c3;
				case 25:
					num2 ^= ((CActConfig)(this)).ServerOpenBegin.GetHashCode();
					goto IL_087f;
				case 29:
					num2 = ExprUtility.Xor((num2), (((CActConfig)(this)).AppVersionIos.GetHashCode()));
					goto IL_075a;
				case 12:
					num2 ^= ((CActConfig)(this)).Type.GetHashCode();
					goto IL_07bd;
				case 11:
					if (((CActConfig)(this)).RoleLoginEnd != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0711;
				case 52:
					num2 = ExprUtility.Xor((num2), (((CActConfig)(this)).ResVersionIos.GetHashCode()));
					goto IL_0729;
				case 38:
					if (((CActConfig)(this)).Disappear != 0)
					{
						num = 57;
						continue;
					}
					goto IL_0867;
				case 63:
					if (((CActConfig)(this)).ActEndSendMailReward != 0)
					{
						num = 31;
						continue;
					}
					goto IL_016a;
				case 44:
					if (((CActConfig)(this)).ServerOpenEnd != 0)
					{
						num = 0;
						continue;
					}
					goto IL_06c3;
				case 26:
					num2 ^= ((CActConfig)(this)).MinLevel.GetHashCode();
					goto IL_07a5;
				case 2:
					if (((CActConfig)(this)).OptEndTime != 0L)
					{
						num = 23;
						continue;
					}
					goto IL_0267;
				case 8:
					num2 ^= ((CActConfig)(this)).Id.GetHashCode();
					goto IL_01a7;
				case 49:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 39:
					num2 ^= ((CActConfig)(this)).ShowOrder.GetHashCode();
					goto IL_0149;
				case 13:
					num2 ^= ((CActConfig)(this)).OptBeginTime.GetHashCode();
					goto IL_0273;
				case 14:
					{
						if (((CActConfig)(this)).HasCrossDayRefreshTime)
						{
							num = 22;
							continue;
						}
						goto IL_071d;
					}
					IL_0735:
					num = 51;
					continue;
					IL_0772:
					num = 56;
					continue;
					IL_075a:
					num = 41;
					continue;
					IL_06c3:
					num = 7;
					continue;
					IL_0149:
					num = 30;
					continue;
					IL_0684:
					num = 59;
					continue;
					IL_0512:
					num = 6;
					continue;
					IL_0867:
					num = 47;
					continue;
					IL_071d:
					num = 54;
					continue;
					IL_07bd:
					num = 34;
					continue;
					IL_0273:
					num = 2;
					continue;
					IL_0479:
					num = 53;
					continue;
					IL_087f:
					num = 44;
					continue;
					IL_09ab:
					num = 58;
					continue;
					IL_02a9:
					num = 15;
					continue;
					IL_016a:
					num = 32;
					continue;
					IL_01e0:
					num = 42;
					continue;
					IL_01ec:
					num = 3;
					continue;
					IL_060c:
					num = 61;
					continue;
					IL_046d:
					num = 38;
					continue;
					IL_0630:
					num = 14;
					continue;
					IL_07a5:
					num = 40;
					continue;
					IL_0569:
					num = 63;
					continue;
					IL_0840:
					num = 24;
					continue;
					IL_0711:
					num = 50;
					continue;
					IL_0729:
					num = 35;
					continue;
					IL_02fd:
					num = 11;
					continue;
					IL_0128:
					num = 43;
					continue;
					IL_01a7:
					num = 4;
					continue;
					IL_07b1:
					num = 17;
					continue;
					IL_0267:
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
						goto __obf_state_1463_default;
			__obf_state_1463_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((CActConfig)(this)).BeginTime));
				goto IL_0b1f;
			__obf_state_1463_19:
				((RepeatedField<int>)(optWday_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_optWday_codec));
				if (((CActConfig)(this)).ServerOpenBegin != 0)
				{
					goto __obf_state_1463_37;
				}
				goto IL_09d9;
			__obf_state_1463_40:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((CActConfig)(this)).EndTime));
				goto IL_090d;
			__obf_state_1463_39:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)152)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CActConfig)(this)).UnlockTaskId));
				goto IL_0a97;
			__obf_state_1463_41:
				if (((CActConfig)(this)).ActEndSendMailReward != 0)
				{
					goto __obf_state_1463_62;
				}
				goto IL_01df;
			__obf_state_1463_21:
				if (((CActConfig)(this)).MinLevel != 0)
				{
					goto __obf_state_1463_14;
				}
				goto IL_0b2a;
			__obf_state_1463_51:
				if (((CActConfig)(this)).RoleLoginBegin != 0)
				{
					goto __obf_state_1463_55;
				}
				goto IL_0aad;
			__obf_state_1463_56:
				if (((CActConfig)(this)).PrefabBackground.Length != 0)
				{
					goto __obf_state_1463_31;
				}
				goto IL_09f9;
			__obf_state_1463_59:
				if (((CActConfig)(this)).IsOpen != 0)
				{
					goto __obf_state_1463_25;
				}
				goto IL_0c81;
			__obf_state_1463_47:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((1094467435), (-1094467299)))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CActConfig)(this)).TimeType));
				goto IL_02f7;
			__obf_state_1463_50:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(178))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CActConfig)(this)).ImgType));
				goto IL_09ce;
			__obf_state_1463_43:
				if (((CActConfig)(this)).RoleLoginEnd != 0)
				{
					goto __obf_state_1463_17;
				}
				goto IL_0a0f;
			__obf_state_1463_15:
				if (((CActConfig)(this)).ImgBackground.Length != 0)
				{
					goto __obf_state_1463_23;
				}
				goto IL_0639;
			__obf_state_1463_10:
				if (((CActConfig)(this)).Disappear != 0)
				{
					goto __obf_state_1463_22;
				}
				goto IL_04aa;
			__obf_state_1463_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)160)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CActConfig)(this)).Desc));
				goto IL_0cf2;
			__obf_state_1463_62:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(216))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CActConfig)(this)).ActEndSendMailReward));
				goto IL_01df;
			__obf_state_1463_58:
				if (((CActConfig)(this)).BeginTime != 0L)
				{
					goto __obf_state_1463_5;
				}
				goto IL_0b1f;
			__obf_state_1463_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(208))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CActConfig)(this)).Hidden));
				goto IL_0c76;
			__obf_state_1463_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CActConfig)(this)).Name));
				goto IL_09b8;
			__obf_state_1463_54:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(248))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CActConfig)(this)).ResVersionAndroid));
				goto IL_07ad;
			__obf_state_1463_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CActConfig)(this)).ShowOrder));
				goto IL_0782;
			__obf_state_1463_20:
				if (((CActConfig)(this)).OptEndTime != 0L)
				{
					goto __obf_state_1463_57;
				}
				goto IL_04fa;
			__obf_state_1463_26:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((CActConfig)(this)).OptBeginTime));
				goto IL_06fc;
			__obf_state_1463_36:
				if (((CActConfig)(this)).EndTime != 0L)
				{
					goto __obf_state_1463_40;
				}
				goto IL_090d;
			__obf_state_1463_45:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1463_7:
				if (((CActConfig)(this)).ResVersionIos != 0)
				{
					goto __obf_state_1463_2;
				}
				goto IL_0168;
			__obf_state_1463_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(112))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CActConfig)(this)).ServerOpenEnd));
				goto IL_015d;
			__obf_state_1463_48:
				if (((CActConfig)(this)).ResVersionAndroid != 0)
				{
					goto __obf_state_1463_54;
				}
				goto IL_07ad;
			__obf_state_1463_17:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((1057169443), (1866974592)))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CActConfig)(this)).RoleLoginEnd));
				goto IL_0a0f;
			__obf_state_1463_46:
				if (((CActConfig)(this)).Type != EActType.None)
				{
					goto __obf_state_1463_28;
				}
				goto IL_06e6;
			__obf_state_1463_60:
				if (((CActConfig)(this)).ShowType != EActShowType.None)
				{
					goto __obf_state_1463_33;
				}
				goto IL_0a8c;
			__obf_state_1463_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(232))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CActConfig)(this)).ResVersionIos));
				goto IL_0168;
			__obf_state_1463_30:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)240)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CActConfig)(this)).AppVersionAndroid));
				goto IL_0551;
			__obf_state_1463_42:
				if (((CActConfig)(this)).ShortName != 0)
				{
					goto __obf_state_1463_13;
				}
				goto IL_0659;
			__obf_state_1463_25:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CActConfig)(this)).IsOpen));
				goto IL_0c81;
			__obf_state_1463_33:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((CActConfig)(this)).ShowType));
				goto IL_0a8c;
			__obf_state_1463_57:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(88))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((CActConfig)(this)).OptEndTime));
				goto IL_04fa;
			__obf_state_1463_52:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(224))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CActConfig)(this)).AppVersionIos));
				goto IL_0152;
			__obf_state_1463_16:
				if (((CActConfig)(this)).Desc != 0)
				{
					goto __obf_state_1463_1;
				}
				goto IL_0cf2;
			__obf_state_1463_49:
				if (((CActConfig)(this)).Name != 0)
				{
					goto __obf_state_1463_12;
				}
				goto IL_09b8;
			__obf_state_1463_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CActConfig)(this)).ShortName));
				goto IL_0659;
			__obf_state_1463_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-1954998829), (1954998973)))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CActConfig)(this)).MinLevel));
				goto IL_0b2a;
			__obf_state_1463_61:
				if (((CActConfig)(this)).OptBeginTime != 0L)
				{
					goto __obf_state_1463_26;
				}
				goto IL_06fc;
			__obf_state_1463_63:
				if (((CActConfig)(this)).ShowOrder != 0)
				{
					goto __obf_state_1463_8;
				}
				goto IL_0782;
			__obf_state_1463_37:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)104)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CActConfig)(this)).ServerOpenBegin));
				goto IL_09d9;
			__obf_state_1463_3:
				if (((CActConfig)(this)).UnlockTaskId != 0)
				{
					goto __obf_state_1463_39;
				}
				goto IL_0a97;
			__obf_state_1463_32:
				if (_unknownFields != null)
				{
					goto __obf_state_1463_45;
				}
				return;
			__obf_state_1463_default:
				if (((CActConfig)(this)).Id != 0)
				{
					goto __obf_state_1463_34;
				}
				goto IL_0819;
			__obf_state_1463_44:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(168))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CActConfig)(this)).SubDesc));
				goto IL_0ac3;
			__obf_state_1463_6:
				if (((CActConfig)(this)).HasCrossDayRefreshTime)
				{
					goto __obf_state_1463_27;
				}
				goto IL_0567;
			__obf_state_1463_22:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(200))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CActConfig)(this)).Disappear));
				goto IL_04aa;
			__obf_state_1463_27:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(128))), (((byte)2)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((CActConfig)(this)).CrossDayRefreshTime));
				goto IL_0567;
			__obf_state_1463_38:
				if (((CActConfig)(this)).AppVersionIos != 0)
				{
					goto __obf_state_1463_52;
				}
				goto IL_0152;
			__obf_state_1463_31:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(194))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CActConfig)(this)).PrefabBackground));
				goto IL_09f9;
			__obf_state_1463_24:
				if (((CActConfig)(this)).ImgType.Length != 0)
				{
					goto __obf_state_1463_50;
				}
				goto IL_09ce;
			__obf_state_1463_35:
				if (((CActConfig)(this)).Hidden != 0)
				{
					goto __obf_state_1463_0;
				}
				goto IL_0c76;
			__obf_state_1463_11:
				if (((CActConfig)(this)).SubDesc != 0)
				{
					goto __obf_state_1463_44;
				}
				goto IL_0ac3;
			__obf_state_1463_23:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)186)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CActConfig)(this)).ImgBackground));
				goto IL_0639;
			__obf_state_1463_34:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CActConfig)(this)).Id));
				goto IL_0819;
			__obf_state_1463_4:
				if (((CActConfig)(this)).ServerOpenEnd != 0)
				{
					goto __obf_state_1463_9;
				}
				goto IL_015d;
			__obf_state_1463_53:
				if (((CActConfig)(this)).AppVersionAndroid != 0)
				{
					goto __obf_state_1463_30;
				}
				goto IL_0551;
			__obf_state_1463_18:
				if (((CActConfig)(this)).TimeType != 0)
				{
					goto __obf_state_1463_47;
				}
				goto IL_02f7;
			__obf_state_1463_55:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(120))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CActConfig)(this)).RoleLoginBegin));
				goto IL_0aad;
			__obf_state_1463_28:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((CActConfig)(this)).Type));
					goto IL_06e6;
				}
			IL_0639:
				goto __obf_state_1463_56;
			IL_0a0f:
				goto __obf_state_1463_18;
			IL_09ce:
				goto __obf_state_1463_15;
			IL_02f7:
				goto __obf_state_1463_21;
			IL_0567:
				goto __obf_state_1463_32;
			IL_0ac3:
				goto __obf_state_1463_24;
			IL_0819:
				goto __obf_state_1463_63;
			IL_090d:
				goto __obf_state_1463_61;
			IL_0c81:
				goto __obf_state_1463_58;
			IL_09f9:
				goto __obf_state_1463_10;
			IL_0152:
				goto __obf_state_1463_7;
			IL_0b1f:
				goto __obf_state_1463_36;
			IL_0659:
				goto __obf_state_1463_59;
			IL_0551:
				goto __obf_state_1463_48;
			IL_0aad:
				goto __obf_state_1463_43;
			IL_0a8c:
				goto __obf_state_1463_49;
			IL_06e6:
				goto __obf_state_1463_60;
			IL_09d9:
				goto __obf_state_1463_4;
			IL_015d:
				goto __obf_state_1463_51;
			IL_0b2a:
				goto __obf_state_1463_3;
			IL_0168:
				goto __obf_state_1463_53;
			IL_06fc:
				goto __obf_state_1463_20;
			IL_04fa:
				goto __obf_state_1463_19;
			IL_0782:
				goto __obf_state_1463_46;
			IL_07ad:
				goto __obf_state_1463_6;
			IL_09b8:
				goto __obf_state_1463_42;
			IL_0c76:
				goto __obf_state_1463_41;
			IL_01df:
				goto __obf_state_1463_38;
			IL_0cf2:
				goto __obf_state_1463_11;
			IL_04aa:
				goto __obf_state_1463_35;
			IL_0a97:
				goto __obf_state_1463_16;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 48:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CActConfig)(this)).ShortName));
					goto IL_083e;
				case 42:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeStringSize((string)(((CActConfig)(this)).PrefabBackground))));
					goto IL_0213;
				case 28:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((CActConfig)(this)).UnlockTaskId));
					goto IL_0145;
				case 12:
					num2 += 2 + CodedOutputStream.ComputeInt64Size((((CActConfig)(this)).CrossDayRefreshTime));
					goto IL_076e;
				case 17:
					if (((CActConfig)(this)).IsOpen != 0)
					{
						num = 26;
						continue;
					}
					goto IL_01e0;
				case 24:
					num2 += 2 + CodedOutputStream.ComputeStringSize((string)(((CActConfig)(this)).ImgBackground));
					goto IL_08d7;
				case 44:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CActConfig)(this)).RoleLoginBegin));
					goto IL_0b3a;
				case 55:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt64Size((((CActConfig)(this)).BeginTime))));
					goto IL_0b2f;
				case 18:
					if (((CActConfig)(this)).OptEndTime != 0L)
					{
						num = 37;
						continue;
					}
					goto IL_015b;
				case 63:
					if (((CActConfig)(this)).Disappear != 0)
					{
						num = 62;
						continue;
					}
					goto IL_08b6;
				case 25:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((CActConfig)(this)).SubDesc));
					goto IL_0716;
				case 23:
					if (((CActConfig)(this)).ActEndSendMailReward != 0)
					{
						num = 19;
						continue;
					}
					goto IL_01eb;
				case 50:
					num2 += (1) + CodedOutputStream.ComputeInt64Size((((CActConfig)(this)).EndTime));
					goto IL_09d9;
				case 33:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeInt32Size((((CActConfig)(this)).TimeType))));
					goto IL_0519;
				case 20:
					if (((CActConfig)(this)).ShortName != 0)
					{
						num = 48;
						continue;
					}
					goto IL_083e;
				case 52:
					if (((CActConfig)(this)).Desc != 0)
					{
						num = 57;
						continue;
					}
					goto IL_08cc;
				case 39:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CActConfig)(this)).ServerOpenBegin));
					goto IL_08ab;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((2), (CodedOutputStream.ComputeInt32Size((((CActConfig)(this)).Hidden))))));
					goto IL_0bab;
				case 16:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CActConfig)(this)).ShowOrder));
					goto IL_0a94;
				case 9:
					if (((CActConfig)(this)).UnlockTaskId != 0)
					{
						num = 28;
						continue;
					}
					goto IL_0145;
				case 47:
					if (((CActConfig)(this)).AppVersionAndroid != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0468;
				case 13:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((CActConfig)(this)).Name))))));
					goto IL_04d6;
				case 59:
					if (((CActConfig)(this)).RoleLoginEnd != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0872;
				case 61:
					if (((CActConfig)(this)).TimeType != 0)
					{
						num = 33;
						continue;
					}
					goto IL_0519;
				case 11:
					if (((CActConfig)(this)).ServerOpenEnd != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0bb6;
				case 37:
					num2 += (1) + CodedOutputStream.ComputeInt64Size((((CActConfig)(this)).OptEndTime));
					goto IL_015b;
				case 54:
					if (((CActConfig)(this)).ImgBackground.Length != 0)
					{
						num = 24;
						continue;
					}
					goto IL_08d7;
				case 56:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt64Size((((CActConfig)(this)).OptBeginTime))));
					goto IL_0192;
				case 34:
					if (((CActConfig)(this)).RoleLoginBegin != 0)
					{
						num = 44;
						continue;
					}
					goto IL_0b3a;
				case 21:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((CActConfig)(this)).ResVersionIos));
					goto IL_0452;
				case 29:
					if (((CActConfig)(this)).ShowOrder != 0)
					{
						num = 16;
						continue;
					}
					goto IL_0a94;
				case 60:
					if (((CActConfig)(this)).BeginTime != 0L)
					{
						num = 55;
						continue;
					}
					goto IL_0b2f;
				case 8:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((CActConfig)(this)).Type));
					goto IL_08c1;
				case 7:
					if (((CActConfig)(this)).Hidden != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0bab;
				case 14:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((CActConfig)(this)).MinLevel));
					goto IL_06d5;
				default:
					num2 = 0;
					if (((CActConfig)(this)).Id != 0)
					{
						num = 46;
						continue;
					}
					goto IL_0ade;
				case 57:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeInt32Size((((CActConfig)(this)).Desc))));
					goto IL_08cc;
				case 27:
					if (((CActConfig)(this)).ResVersionAndroid != 0)
					{
						num = 58;
						continue;
					}
					goto IL_0306;
				case 30:
					if (((CActConfig)(this)).Type != EActType.None)
					{
						num = 8;
						continue;
					}
					goto IL_08c1;
				case 58:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeInt32Size((((CActConfig)(this)).ResVersionAndroid))));
					goto IL_0306;
				case 26:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CActConfig)(this)).IsOpen))));
					goto IL_01e0;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CActConfig)(this)).ServerOpenEnd));
					goto IL_0bb6;
				case 0:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((CActConfig)(this)).AppVersionAndroid));
					goto IL_0468;
				case 2:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeInt32Size((((CActConfig)(this)).AppVersionIos))));
					goto IL_07b6;
				case 62:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeInt32Size((((CActConfig)(this)).Disappear))));
					goto IL_08b6;
				case 38:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 10:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeInt32Size((((CActConfig)(this)).RoleLoginEnd))));
					goto IL_0872;
				case 32:
					if (((CActConfig)(this)).HasCrossDayRefreshTime)
					{
						num = 12;
						continue;
					}
					goto IL_076e;
				case 22:
					if (_unknownFields != null)
					{
						num = 38;
						continue;
					}
					break;
				case 6:
					num2 += ((RepeatedField<int>)(optWday_)).CalculateSize((FieldCodec<int>)(_repeated_optWday_codec));
					if (((CActConfig)(this)).ServerOpenBegin != 0)
					{
						num = 39;
						continue;
					}
					goto IL_08ab;
				case 3:
					if (((CActConfig)(this)).SubDesc != 0)
					{
						num = 25;
						continue;
					}
					goto IL_0716;
				case 41:
					if (((CActConfig)(this)).PrefabBackground.Length != 0)
					{
						num = 42;
						continue;
					}
					goto IL_0213;
				case 15:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeStringSize((string)(((CActConfig)(this)).ImgType))));
					goto IL_0334;
				case 51:
					if (((CActConfig)(this)).OptBeginTime != 0L)
					{
						num = 56;
						continue;
					}
					goto IL_0192;
				case 43:
					if (((CActConfig)(this)).EndTime != 0L)
					{
						num = 50;
						continue;
					}
					goto IL_09d9;
				case 53:
					if (((CActConfig)(this)).ResVersionIos != 0)
					{
						num = 21;
						continue;
					}
					goto IL_0452;
				case 35:
					if (((CActConfig)(this)).ShowType != EActShowType.None)
					{
						num = 40;
						continue;
					}
					goto IL_07c1;
				case 31:
					if (((CActConfig)(this)).MinLevel != 0)
					{
						num = 14;
						continue;
					}
					goto IL_06d5;
				case 45:
					if (((CActConfig)(this)).AppVersionIos != 0)
					{
						num = 2;
						continue;
					}
					goto IL_07b6;
				case 36:
					if (((CActConfig)(this)).ImgType.Length != 0)
					{
						num = 15;
						continue;
					}
					goto IL_0334;
				case 19:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeInt32Size((((CActConfig)(this)).ActEndSendMailReward))));
					goto IL_01eb;
				case 40:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((CActConfig)(this)).ShowType))));
					goto IL_07c1;
				case 46:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CActConfig)(this)).Id));
					goto IL_0ade;
				case 49:
					{
						if (((CActConfig)(this)).Name != 0)
						{
							num = 13;
							continue;
						}
						goto IL_04d6;
					}
					IL_0519:
					num = 31;
					continue;
					IL_09d9:
					num = 51;
					continue;
					IL_07c1:
					num = 49;
					continue;
					IL_01eb:
					num = 45;
					continue;
					IL_0334:
					num = 54;
					continue;
					IL_0716:
					num = 36;
					continue;
					IL_0213:
					num = 63;
					continue;
					IL_08b6:
					num = 7;
					continue;
					IL_07b6:
					num = 53;
					continue;
					IL_015b:
					num = 6;
					continue;
					IL_0306:
					num = 32;
					continue;
					IL_0ade:
					num = 29;
					continue;
					IL_06d5:
					num = 9;
					continue;
					IL_0b2f:
					num = 43;
					continue;
					IL_08c1:
					num = 35;
					continue;
					IL_0b3a:
					num = 59;
					continue;
					IL_0452:
					num = 47;
					continue;
					IL_0192:
					num = 18;
					continue;
					IL_08d7:
					num = 41;
					continue;
					IL_0bb6:
					num = 34;
					continue;
					IL_083e:
					num = 17;
					continue;
					IL_01e0:
					num = 60;
					continue;
					IL_0872:
					num = 61;
					continue;
					IL_04d6:
					num = 20;
					continue;
					IL_0468:
					num = 27;
					continue;
					IL_076e:
					num = 22;
					continue;
					IL_0a94:
					num = 30;
					continue;
					IL_0bab:
					num = 23;
					continue;
					IL_08ab:
					num = 11;
					continue;
					IL_08cc:
					num = 3;
					continue;
					IL_0145:
					num = 52;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CActConfig other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1464_default;
			__obf_state_1464_16:
				if (((CActConfig)(other)).ResVersionAndroid != 0)
				{
					goto __obf_state_1464_60;
				}
				goto IL_011d;
			__obf_state_1464_34:
				((CActConfig)(this)).SubDesc = (((CActConfig)(other)).SubDesc);
				goto IL_053a;
			__obf_state_1464_50:
				((CActConfig)(this)).CrossDayRefreshTime = (((CActConfig)(other)).CrossDayRefreshTime);
				goto IL_0989;
			__obf_state_1464_23:
				((CActConfig)(this)).EndTime = (((CActConfig)(other)).EndTime);
				goto IL_04c8;
			__obf_state_1464_54:
				if (((CActConfig)(other)).IsOpen != 0)
				{
					goto __obf_state_1464_8;
				}
				goto IL_0791;
			__obf_state_1464_20:
				if (((CActConfig)(other)).AppVersionIos != 0)
				{
					goto __obf_state_1464_45;
				}
				goto IL_0895;
			__obf_state_1464_40:
				((CActConfig)(this)).Disappear = (((CActConfig)(other)).Disappear);
				goto IL_0854;
			__obf_state_1464_51:
				((CActConfig)(this)).AppVersionAndroid = (((CActConfig)(other)).AppVersionAndroid);
				goto IL_0199;
			__obf_state_1464_5:
				if (((CActConfig)(other)).UnlockTaskId != 0)
				{
					goto __obf_state_1464_35;
				}
				goto IL_02a8;
			__obf_state_1464_59:
				if (((CActConfig)(other)).ShowType != EActShowType.None)
				{
					goto __obf_state_1464_1;
				}
				goto IL_099f;
			__obf_state_1464_28:
				if (((CActConfig)(other)).HasCrossDayRefreshTime)
				{
					goto __obf_state_1464_50;
				}
				goto IL_0989;
			__obf_state_1464_46:
				((CActConfig)(this)).PrefabBackground = (string)(((CActConfig)(other)).PrefabBackground);
				goto IL_0545;
			__obf_state_1464_27:
				if (((CActConfig)(other)).ServerOpenEnd != 0)
				{
					goto __obf_state_1464_17;
				}
				goto IL_0994;
			__obf_state_1464_45:
				((CActConfig)(this)).AppVersionIos = (((CActConfig)(other)).AppVersionIos);
				goto IL_0895;
			__obf_state_1464_10:
				((CActConfig)(this)).MinLevel = (((CActConfig)(other)).MinLevel);
				goto IL_0310;
			__obf_state_1464_4:
				if (((CActConfig)(other)).Type != EActType.None)
				{
					goto __obf_state_1464_36;
				}
				goto IL_03ec;
			__obf_state_1464_24:
				if (((CActConfig)(other)).ActEndSendMailReward != 0)
				{
					goto __obf_state_1464_21;
				}
				goto IL_093d;
			__obf_state_1464_42:
				if (((CActConfig)(other)).OptBeginTime != 0L)
				{
					goto __obf_state_1464_52;
				}
				goto IL_01ff;
			__obf_state_1464_19:
				((CActConfig)(this)).ImgType = (string)(((CActConfig)(other)).ImgType);
				goto IL_0240;
			__obf_state_1464_15:
				if (((CActConfig)(other)).AppVersionAndroid != 0)
				{
					goto __obf_state_1464_51;
				}
				goto IL_0199;
			__obf_state_1464_61:
				if (((CActConfig)(other)).RoleLoginBegin != 0)
				{
					goto __obf_state_1464_30;
				}
				goto IL_0292;
			__obf_state_1464_56:
				((CActConfig)(this)).Hidden = (((CActConfig)(other)).Hidden);
				goto IL_06eb;
			__obf_state_1464_1:
				((CActConfig)(this)).ShowType = (EActShowType)((int)((CActConfig)(other)).ShowType);
				goto IL_099f;
			__obf_state_1464_default:
				if (((CActConfig)(other)).Id != 0)
				{
					goto __obf_state_1464_44;
				}
				goto IL_07fa;
			__obf_state_1464_21:
				((CActConfig)(this)).ActEndSendMailReward = (((CActConfig)(other)).ActEndSendMailReward);
				goto IL_093d;
			__obf_state_1464_35:
				((CActConfig)(this)).UnlockTaskId = (((CActConfig)(other)).UnlockTaskId);
				goto IL_02a8;
			__obf_state_1464_60:
				((CActConfig)(this)).ResVersionAndroid = (((CActConfig)(other)).ResVersionAndroid);
				goto IL_011d;
			__obf_state_1464_12:
				((CActConfig)(this)).Desc = (((CActConfig)(other)).Desc);
				goto IL_0716;
			__obf_state_1464_36:
				((CActConfig)(this)).Type = (EActType)((int)((CActConfig)(other)).Type);
				goto IL_03ec;
			__obf_state_1464_2:
				if (((CActConfig)(other)).TimeType != 0)
				{
					goto __obf_state_1464_37;
				}
				goto IL_04d3;
			__obf_state_1464_29:
				if (((CActConfig)(other)).ShortName != 0)
				{
					goto __obf_state_1464_55;
				}
				goto IL_0582;
			__obf_state_1464_17:
				((CActConfig)(this)).ServerOpenEnd = (((CActConfig)(other)).ServerOpenEnd);
				goto IL_0994;
			__obf_state_1464_52:
				((CActConfig)(this)).OptBeginTime = (((CActConfig)(other)).OptBeginTime);
				goto IL_01ff;
			__obf_state_1464_44:
				((CActConfig)(this)).Id = (((CActConfig)(other)).Id);
				goto IL_07fa;
			__obf_state_1464_37:
				((CActConfig)(this)).TimeType = (((CActConfig)(other)).TimeType);
				goto IL_04d3;
			__obf_state_1464_3:
				if (((CActConfig)(other)).ImgType.Length != 0)
				{
					goto __obf_state_1464_19;
				}
				goto IL_0240;
			__obf_state_1464_7:
				if (((CActConfig)(other)).OptEndTime != 0L)
				{
					goto __obf_state_1464_14;
				}
				goto IL_02fa;
			__obf_state_1464_48:
				if (((CActConfig)(other)).RoleLoginEnd != 0)
				{
					goto __obf_state_1464_39;
				}
				goto IL_07d9;
			__obf_state_1464_0:
				if (((CActConfig)(other)).ResVersionIos != 0)
				{
					goto __obf_state_1464_38;
				}
				goto IL_097e;
			__obf_state_1464_9:
				if (((CActConfig)(other)).SubDesc != 0)
				{
					goto __obf_state_1464_34;
				}
				goto IL_053a;
			__obf_state_1464_47:
				if (((CActConfig)(other)).Hidden != 0)
				{
					goto __obf_state_1464_56;
				}
				goto IL_06eb;
			__obf_state_1464_25:
				if (((CActConfig)(other)).BeginTime != 0L)
				{
					goto __obf_state_1464_6;
				}
				goto IL_02d9;
			__obf_state_1464_39:
				((CActConfig)(this)).RoleLoginEnd = (((CActConfig)(other)).RoleLoginEnd);
				goto IL_07d9;
			__obf_state_1464_31:
				if (((CActConfig)(other)).Disappear != 0)
				{
					goto __obf_state_1464_40;
				}
				goto IL_0854;
			__obf_state_1464_11:
				((CActConfig)(this)).Name = (((CActConfig)(other)).Name);
				goto IL_070b;
			__obf_state_1464_8:
				((CActConfig)(this)).IsOpen = (((CActConfig)(other)).IsOpen);
				goto IL_0791;
			__obf_state_1464_32:
				((CActConfig)(this)).ServerOpenBegin = (((CActConfig)(other)).ServerOpenBegin);
				goto IL_0514;
			__obf_state_1464_22:
				if (((CActConfig)(other)).ImgBackground.Length != 0)
				{
					goto __obf_state_1464_41;
				}
				goto IL_05f4;
			__obf_state_1464_13:
				if (((CActConfig)(other)).EndTime != 0L)
				{
					goto __obf_state_1464_23;
				}
				goto IL_04c8;
			__obf_state_1464_58:
				if (((CActConfig)(other)).Name != 0)
				{
					goto __obf_state_1464_11;
				}
				goto IL_070b;
			__obf_state_1464_43:
				if (((CActConfig)(other)).Desc != 0)
				{
					goto __obf_state_1464_12;
				}
				goto IL_0716;
			__obf_state_1464_26:
				if (((CActConfig)(other)).ShowOrder != 0)
				{
					goto __obf_state_1464_53;
				}
				goto IL_02e4;
			__obf_state_1464_57:
				if (((CActConfig)(other)).MinLevel != 0)
				{
					goto __obf_state_1464_10;
				}
				goto IL_0310;
			__obf_state_1464_62:
				if (((CActConfig)(other)).PrefabBackground.Length != 0)
				{
					goto __obf_state_1464_46;
				}
				goto IL_0545;
			__obf_state_1464_41:
				((CActConfig)(this)).ImgBackground = (string)(((CActConfig)(other)).ImgBackground);
				goto IL_05f4;
			__obf_state_1464_38:
				((CActConfig)(this)).ResVersionIos = (((CActConfig)(other)).ResVersionIos);
				goto IL_097e;
			__obf_state_1464_33:
				((RepeatedField<int>)(optWday_)).Add((IEnumerable<int>)(other.optWday_));
				if (((CActConfig)(other)).ServerOpenBegin != 0)
				{
					goto __obf_state_1464_32;
				}
				goto IL_0514;
			__obf_state_1464_14:
				((CActConfig)(this)).OptEndTime = (((CActConfig)(other)).OptEndTime);
				goto IL_02fa;
			__obf_state_1464_6:
				((CActConfig)(this)).BeginTime = (((CActConfig)(other)).BeginTime);
				goto IL_02d9;
			__obf_state_1464_53:
				((CActConfig)(this)).ShowOrder = (((CActConfig)(other)).ShowOrder);
				goto IL_02e4;
			__obf_state_1464_30:
				((CActConfig)(this)).RoleLoginBegin = (((CActConfig)(other)).RoleLoginBegin);
				goto IL_0292;
			__obf_state_1464_55:
				((CActConfig)(this)).ShortName = (((CActConfig)(other)).ShortName);
				goto IL_0582;
			__obf_state_1464_18:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0994:
				goto __obf_state_1464_61;
			IL_0545:
				goto __obf_state_1464_31;
			IL_02e4:
				goto __obf_state_1464_4;
			IL_0989:
				goto __obf_state_1464_18;
			IL_05f4:
				goto __obf_state_1464_62;
			IL_0514:
				goto __obf_state_1464_27;
			IL_070b:
				goto __obf_state_1464_29;
			IL_099f:
				goto __obf_state_1464_58;
			IL_02d9:
				goto __obf_state_1464_13;
			IL_053a:
				goto __obf_state_1464_3;
			IL_02a8:
				goto __obf_state_1464_43;
			IL_097e:
				goto __obf_state_1464_15;
			IL_0199:
				goto __obf_state_1464_16;
			IL_07d9:
				goto __obf_state_1464_2;
			IL_02fa:
				goto __obf_state_1464_33;
			IL_0854:
				goto __obf_state_1464_47;
			IL_0582:
				goto __obf_state_1464_54;
			IL_04d3:
				goto __obf_state_1464_57;
			IL_0716:
				goto __obf_state_1464_9;
			IL_0895:
				goto __obf_state_1464_0;
			IL_07fa:
				goto __obf_state_1464_26;
			IL_06eb:
				goto __obf_state_1464_24;
			IL_0292:
				goto __obf_state_1464_48;
			IL_011d:
				goto __obf_state_1464_28;
			IL_0240:
				goto __obf_state_1464_22;
			IL_0791:
				goto __obf_state_1464_25;
			IL_01ff:
				goto __obf_state_1464_7;
			IL_093d:
				goto __obf_state_1464_20;
			IL_04c8:
				goto __obf_state_1464_42;
			IL_03ec:
				goto __obf_state_1464_59;
			IL_0310:
				goto __obf_state_1464_5;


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
				int num = 9;
				while (true)
				{
					switch (num)
					{
					case 29:
						num = ((num2 != (uint)(128)) ? 70 : 40);
						continue;
					case 0:
						num = ((num2 != (uint)56) ? 5 : 74);
						continue;
					case 65:
						((CActConfig)(this)).ServerOpenEnd = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 44:
						num = ((num2 <= (uint)ExprUtility.Add((44239451), (-44239235))) ? 24 : 67);
						continue;
					case 33:
						if (num2 != (uint)(232))
						{
							goto IL_082c;
						}
						num = 23;
						continue;
					case 48:
						num = ((num2 <= (uint)ExprUtility.Add((1094467435), (-1094467299))) ? 29 : 10);
						continue;
					case 13:
						num = ((num2 <= (uint)80) ? 58 : 20);
						continue;
					case 70:
						if (num2 != (uint)(136))
						{
							goto IL_082c;
						}
						num = 27;
						continue;
					case 12:
						if (num2 != (uint)ExprUtility.Multiply((-1546547293), (589040384)))
						{
							goto IL_082c;
						}
						num = 38;
						continue;
					case 7:
						((CActConfig)(this)).AppVersionIos = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 19:
						num = ((num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 6 : 37);
						continue;
					case 35:
						num = ((num2 == (uint)(40)) ? 79 : 52);
						continue;
					case 23:
						((CActConfig)(this)).ResVersionIos = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 81:
						((CActConfig)(this)).ResVersionAndroid = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						num = ((num2 != (uint)240) ? 57 : 64);
						continue;
					case 38:
						((CActConfig)(this)).CrossDayRefreshTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 79:
						((CActConfig)(this)).Name = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 46:
						((CActConfig)(this)).OptBeginTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 73:
						((CActConfig)(this)).UnlockTaskId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 51:
						((CActConfig)(this)).BeginTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 4:
						((CActConfig)(this)).Desc = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 57:
						num = ((num2 == (uint)(248)) ? 81 : 12);
						continue;
					case 10:
						num = ((num2 == (uint)ExprUtility.Add((-1954998829), (1954998973))) ? 54 : 50);
						continue;
					case 6:
						((CActConfig)(this)).Type = (EActType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 37:
						if (num2 != (uint)32)
						{
							goto IL_082c;
						}
						num = 69;
						continue;
					case 55:
						if (num2 == (uint)(120))
						{
							num = 34;
							continue;
						}
						goto IL_082c;
					case 16:
						num = ((num2 != (uint)8) ? 49 : 21);
						continue;
					case 30:
						num = ((num2 == (uint)(194)) ? 75 : 72);
						continue;
					case 61:
						num = ((num2 == (uint)ExprUtility.Multiply((-1283068237), (-1515113008))) ? 65 : 55);
						continue;
					case 11:
						((CActConfig)(this)).ShortName = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 45;
						continue;
					case 5:
						if (num2 == (uint)64)
						{
							num = 51;
							continue;
						}
						goto IL_082c;
					case 17:
						if (num2 != (uint)(168))
						{
							goto IL_082c;
						}
						num = 56;
						continue;
					case 39:
						((CActConfig)(this)).Disappear = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 40:
						((CActConfig)(this)).RoleLoginEnd = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 62:
						if (num2 != (uint)80)
						{
							goto IL_082c;
						}
						num = 46;
						continue;
					case 78:
						num = ((num2 > (uint)64) ? 77 : 18);
						continue;
					case 69:
						((CActConfig)(this)).ShowType = (EActShowType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 63:
						((CActConfig)(this)).EndTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 26:
						((CActConfig)(this)).ShowOrder = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						num = ((num2 <= (uint)186) ? 1 : 44);
						continue;
					case 28:
						if (num2 != (uint)98)
						{
							num = 31;
							continue;
						}
						goto IL_0234;
					case 41:
						((CActConfig)(this)).ServerOpenBegin = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 > (uint)(120)) ? 8 : 78);
						continue;
					case 80:
						((CActConfig)(this)).ImgType = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 72:
						if (num2 != (uint)ExprUtility.Multiply((-1222258517), (-646131112)))
						{
							goto IL_082c;
						}
						num = 39;
						continue;
					case 52:
						if (num2 != (uint)(2107430259 ^ 0x7D9CD543))
						{
							goto IL_082c;
						}
						num = 11;
						continue;
					case 24:
						num = ((num2 <= (uint)(200)) ? 30 : 66);
						continue;
					case 77:
						num = ((num2 <= (uint)ExprUtility.Xor((537900291), (537900387))) ? 13 : 14);
						continue;
					case 59:
						num = ((num2 <= (uint)ExprUtility.Add((1479648651), (-1479648483))) ? 2 : 15);
						continue;
					case 66:
						num = ((num2 == (uint)(208)) ? 43 : 36);
						continue;
					case 56:
						((CActConfig)(this)).SubDesc = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 68:
						num = ((num2 <= (uint)ExprUtility.Xor((2107430259), (2107430211))) ? 35 : 0);
						continue;
					case 64:
						((CActConfig)(this)).AppVersionAndroid = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						num = ((num2 == (uint)160) ? 4 : 17);
						continue;
					case 76:
						((RepeatedField<int>)(optWday_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_optWday_codec));
						break;
					case 50:
						if (num2 == (uint)152)
						{
							num = 73;
							continue;
						}
						goto IL_082c;
					case 36:
						if (num2 != (uint)(216))
						{
							goto IL_082c;
						}
						num = 32;
						continue;
					case 49:
						if (num2 != (uint)16)
						{
							goto IL_082c;
						}
						num = 26;
						continue;
					case 43:
						((CActConfig)(this)).Hidden = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 75:
						((CActConfig)(this)).PrefabBackground = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 18:
						num = ((num2 > (uint)32) ? 68 : 53);
						continue;
					case 22:
						if (num2 != (uint)186)
						{
							goto IL_082c;
						}
						num = 60;
						continue;
					case 53:
						num = ((num2 > (uint)16) ? 19 : 16);
						continue;
					case 1:
						num = ((num2 > (uint)152) ? 59 : 48);
						continue;
					case 47:
						num = ((num2 == (uint)(224)) ? 7 : 33);
						continue;
					case 71:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 58:
						num = ((num2 == (uint)72) ? 63 : 62);
						continue;
					case 20:
						num = ((num2 == (uint)ExprUtility.Add((-1630708005), (1630708093))) ? 25 : 42);
						continue;
					case 54:
						((CActConfig)(this)).MinLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 31:
						if (num2 == (uint)104)
						{
							num = 41;
							continue;
						}
						goto IL_082c;
					case 74:
						((CActConfig)(this)).IsOpen = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 27:
						((CActConfig)(this)).TimeType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 60:
						((CActConfig)(this)).ImgBackground = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 32:
						((CActConfig)(this)).ActEndSendMailReward = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 34:
						((CActConfig)(this)).RoleLoginBegin = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 42:
						if (num2 == (uint)(537900291 ^ 0x200FB563))
						{
							goto IL_0234;
						}
						goto IL_082c;
					case 21:
						((CActConfig)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 25:
						((CActConfig)(this)).OptEndTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 14:
						num = ((num2 > (uint)104) ? 61 : 28);
						continue;
					case 15:
						num = ((num2 != (uint)(178)) ? 22 : 80);
						continue;
					case 67:
						{
							num = ((num2 > (uint)(232)) ? 3 : 47);
							continue;
						}
						IL_082c:
						num = 71;
						continue;
						IL_0234:
						num = 76;
						continue;
					}
					break;
				}
			}
		}
	}
}
