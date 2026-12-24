namespace Cfg.Achievement
{
	public sealed class CAchievement : IMessage<CAchievement>, IMessage, IEquatable<CAchievement>, IDeepCloneable<CAchievement>, IBufferMessage
	{
		private static readonly MessageParser<CAchievement> _parser = new MessageParser<CAchievement>(() => new CAchievement());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int IconFieldNumber = 2;

		private string icon_ = "";

		public const int StatusLevelFieldNumber = 3;

		private ERarity statusLevel_;

		public const int NameFieldNumber = 4;

		private string name_ = "";

		public const int DescFieldNumber = 5;

		private string desc_ = "";

		public const int ShowTypeFieldNumber = 6;

		private EShowType showType_;

		public const int NextIdFieldNumber = 7;

		private int nextId_;

		public const int IsHideStateFieldNumber = 8;

		private int isHideState_;

		public const int TaskIDFieldNumber = 9;

		private int taskID_;

		public const int SysIdFieldNumber = 10;

		private int sysId_;

		public const int SysJumpFieldNumber = 11;

		private string sysJump_ = "";

		[DebuggerNonUserCode]
		public static MessageParser<CAchievement> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgAchievementReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1691519837), (0))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Achievement.CAchievement.Descriptor;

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
		public string Icon
		{
			get
			{
				return icon_;
			}
			set
			{
				icon_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public ERarity StatusLevel
		{
			get
			{
				return statusLevel_;
			}
			set
			{
				statusLevel_ = value;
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
		public string Desc
		{
			get
			{
				return desc_;
			}
			set
			{
				desc_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public EShowType ShowType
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
		public int NextId
		{
			get
			{
				return nextId_;
			}
			set
			{
				nextId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int IsHideState
		{
			get
			{
				return isHideState_;
			}
			set
			{
				isHideState_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TaskID
		{
			get
			{
				return taskID_;
			}
			set
			{
				taskID_ = value;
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
		public string SysJump
		{
			get
			{
				return sysJump_;
			}
			set
			{
				sysJump_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public CAchievement()
		{
		}

		[DebuggerNonUserCode]
		public CAchievement(CAchievement other)
			: this()
		{
			id_ = other.id_;
			icon_ = other.icon_;
			statusLevel_ = other.statusLevel_;
			name_ = other.name_;
			desc_ = other.desc_;
			showType_ = other.showType_;
			nextId_ = other.nextId_;
			isHideState_ = other.isHideState_;
			taskID_ = other.taskID_;
			sysId_ = other.sysId_;
			sysJump_ = other.sysJump_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CAchievement Clone()
		{
			return new CAchievement(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Achievement.CAchievement)(this)).Equals((Cfg.Achievement.CAchievement)(other as CAchievement));
		}

		[DebuggerNonUserCode]
		public bool Equals(CAchievement other)
		{
			int num = ((other == null) ? 7 : 18);
			while (true)
			{
				switch (num)
				{
				case 15:
					return (byte)(0) != 0;
				case 11:
					return (byte)(0) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 14:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 16:
					return (byte)(0) != 0;
				case 4:
					num = ((((Cfg.Achievement.CAchievement)(this)).NextId == ((Cfg.Achievement.CAchievement)(other)).NextId) ? 9 : 1);
					break;
				case 8:
					num = ((!(((Cfg.Achievement.CAchievement)(this)).Desc != ((Cfg.Achievement.CAchievement)(other)).Desc)) ? 24 : 23);
					break;
				case 3:
					num = ((((Cfg.Achievement.CAchievement)(this)).Icon != ((Cfg.Achievement.CAchievement)(other)).Icon) ? 14 : 21);
					break;
				case 23:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 12:
					num = ((((Cfg.Achievement.CAchievement)(this)).SysId == ((Cfg.Achievement.CAchievement)(other)).SysId) ? 25 : 20);
					break;
				case 24:
					num = ((((Cfg.Achievement.CAchievement)(this)).ShowType == ((Cfg.Achievement.CAchievement)(other)).ShowType) ? 4 : 2);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(0) != 0;
				case 22:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 18:
					num = ((other != this) ? 10 : 22);
					break;
				case 25:
					num = ((!(((Cfg.Achievement.CAchievement)(this)).SysJump != ((Cfg.Achievement.CAchievement)(other)).SysJump)) ? 6 : 5);
					break;
				case 17:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 20:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 21:
					num = ((((Cfg.Achievement.CAchievement)(this)).StatusLevel == ((Cfg.Achievement.CAchievement)(other)).StatusLevel) ? 19 : 16);
					break;
				case 9:
					num = ((((Cfg.Achievement.CAchievement)(this)).IsHideState == ((Cfg.Achievement.CAchievement)(other)).IsHideState) ? 13 : 17);
					break;
				case 10:
					num = ((((Cfg.Achievement.CAchievement)(this)).Id == ((Cfg.Achievement.CAchievement)(other)).Id) ? 3 : 15);
					break;
				case 13:
					num = ((((Cfg.Achievement.CAchievement)(this)).TaskID == ((Cfg.Achievement.CAchievement)(other)).TaskID) ? 12 : 11);
					break;
				case 19:
					num = ((!(((Cfg.Achievement.CAchievement)(this)).Name != ((Cfg.Achievement.CAchievement)(other)).Name)) ? 8 : 0);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 21;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 7:
					num2 ^= ((Cfg.Achievement.CAchievement)(this)).StatusLevel.GetHashCode();
					goto IL_0230;
				case 12:
					if (((Cfg.Achievement.CAchievement)(this)).IsHideState != 0)
					{
						num = 19;
						continue;
					}
					goto IL_01e5;
				case 11:
					if (((Cfg.Achievement.CAchievement)(this)).NextId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00fd;
				case 2:
					if (((Cfg.Achievement.CAchievement)(this)).Name.Length != 0)
					{
						num = 6;
						continue;
					}
					goto IL_036b;
				case 23:
					num2 = ExprUtility.Xor((num2), (((Cfg.Achievement.CAchievement)(this)).TaskID.GetHashCode()));
					goto IL_0315;
				case 16:
					if (((Cfg.Achievement.CAchievement)(this)).SysJump.Length != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0073;
				case 15:
					num2 = ExprUtility.Xor((num2), (((Cfg.Achievement.CAchievement)(this)).ShowType.GetHashCode()));
					goto IL_02e5;
				case 10:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 4:
					if (((Cfg.Achievement.CAchievement)(this)).Desc.Length != 0)
					{
						num = 14;
						continue;
					}
					goto IL_007c;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Achievement.CAchievement)(this)).Id != 0)
					{
						num = 13;
						continue;
					}
					goto IL_00b2;
				case 6:
					num2 ^= ((Cfg.Achievement.CAchievement)(this)).Name.GetHashCode();
					goto IL_036b;
				case 8:
					num2 = ExprUtility.Xor((num2), (((Cfg.Achievement.CAchievement)(this)).SysId.GetHashCode()));
					goto IL_02cc;
				case 0:
					num2 ^= ((Cfg.Achievement.CAchievement)(this)).NextId.GetHashCode();
					goto IL_00fd;
				case 19:
					num2 = ExprUtility.Xor((num2), (((Cfg.Achievement.CAchievement)(this)).IsHideState.GetHashCode()));
					goto IL_01e5;
				case 22:
					if (_unknownFields != null)
					{
						num = 10;
						continue;
					}
					break;
				case 20:
					if (((Cfg.Achievement.CAchievement)(this)).ShowType != EShowType.None)
					{
						num = 15;
						continue;
					}
					goto IL_02e5;
				case 9:
					if (((Cfg.Achievement.CAchievement)(this)).TaskID != 0)
					{
						num = 23;
						continue;
					}
					goto IL_0315;
				case 18:
					if (((Cfg.Achievement.CAchievement)(this)).StatusLevel != ERarity.None)
					{
						num = 7;
						continue;
					}
					goto IL_0230;
				case 13:
					num2 ^= ((Cfg.Achievement.CAchievement)(this)).Id.GetHashCode();
					goto IL_00b2;
				case 1:
					if (((Cfg.Achievement.CAchievement)(this)).Icon.Length != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0085;
				case 14:
					num2 ^= ((Cfg.Achievement.CAchievement)(this)).Desc.GetHashCode();
					goto IL_007c;
				case 17:
					if (((Cfg.Achievement.CAchievement)(this)).SysId != 0)
					{
						num = 8;
						continue;
					}
					goto IL_02cc;
				case 5:
					num2 = ExprUtility.Xor((num2), (((Cfg.Achievement.CAchievement)(this)).SysJump.GetHashCode()));
					goto IL_0073;
				case 3:
					{
						num2 ^= ((Cfg.Achievement.CAchievement)(this)).Icon.GetHashCode();
						goto IL_0085;
					}
					IL_0315:
					num = 17;
					continue;
					IL_0085:
					num = 18;
					continue;
					IL_01e5:
					num = 9;
					continue;
					IL_036b:
					num = 4;
					continue;
					IL_02cc:
					num = 16;
					continue;
					IL_00fd:
					num = 12;
					continue;
					IL_00b2:
					num = 1;
					continue;
					IL_007c:
					num = 20;
					continue;
					IL_02e5:
					num = 11;
					continue;
					IL_0230:
					num = 2;
					continue;
					IL_0073:
					num = 22;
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
						goto __obf_state_1469_default;
			__obf_state_1469_10:
				if (((Cfg.Achievement.CAchievement)(this)).ShowType != EShowType.None)
				{
					goto __obf_state_1469_15;
				}
				goto IL_02c5;
			__obf_state_1469_20:
				if (((Cfg.Achievement.CAchievement)(this)).SysId != 0)
				{
					goto __obf_state_1469_19;
				}
				goto IL_029b;
			__obf_state_1469_9:
				if (((Cfg.Achievement.CAchievement)(this)).TaskID != 0)
				{
					goto __obf_state_1469_23;
				}
				goto IL_0088;
			__obf_state_1469_default:
				if (((Cfg.Achievement.CAchievement)(this)).Id != 0)
				{
					goto __obf_state_1469_8;
				}
				goto IL_02f5;
			__obf_state_1469_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Achievement.CAchievement)(this)).IsHideState));
				goto IL_0290;
			__obf_state_1469_3:
				if (((Cfg.Achievement.CAchievement)(this)).IsHideState != 0)
				{
					goto __obf_state_1469_13;
				}
				goto IL_0290;
			__obf_state_1469_22:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)90)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Achievement.CAchievement)(this)).SysJump));
				goto IL_02a6;
			__obf_state_1469_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((2107430259), (2107430211)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Achievement.CAchievement)(this)).ShowType));
				goto IL_02c5;
			__obf_state_1469_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Achievement.CAchievement)(this)).StatusLevel));
				goto IL_02d0;
			__obf_state_1469_17:
				if (((Cfg.Achievement.CAchievement)(this)).Name.Length != 0)
				{
					goto __obf_state_1469_6;
				}
				goto IL_019d;
			__obf_state_1469_18:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Achievement.CAchievement)(this)).NextId));
				goto IL_0192;
			__obf_state_1469_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Achievement.CAchievement)(this)).Id));
				goto IL_02f5;
			__obf_state_1469_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1469_21:
				if (((Cfg.Achievement.CAchievement)(this)).SysJump.Length != 0)
				{
					goto __obf_state_1469_22;
				}
				goto IL_02a6;
			__obf_state_1469_16:
				if (((Cfg.Achievement.CAchievement)(this)).Icon.Length != 0)
				{
					goto __obf_state_1469_14;
				}
				goto IL_0455;
			__obf_state_1469_23:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Achievement.CAchievement)(this)).TaskID));
				goto IL_0088;
			__obf_state_1469_4:
				if (((Cfg.Achievement.CAchievement)(this)).Desc.Length != 0)
				{
					goto __obf_state_1469_11;
				}
				goto IL_0414;
			__obf_state_1469_5:
				if (((Cfg.Achievement.CAchievement)(this)).StatusLevel != ERarity.None)
				{
					goto __obf_state_1469_7;
				}
				goto IL_02d0;
			__obf_state_1469_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Achievement.CAchievement)(this)).Name));
				goto IL_019d;
			__obf_state_1469_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-890109571), (890109613)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Achievement.CAchievement)(this)).Desc));
				goto IL_0414;
			__obf_state_1469_0:
				if (_unknownFields != null)
				{
					goto __obf_state_1469_2;
				}
				return;
			__obf_state_1469_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Achievement.CAchievement)(this)).Icon));
				goto IL_0455;
			__obf_state_1469_1:
				if (((Cfg.Achievement.CAchievement)(this)).NextId != 0)
				{
					goto __obf_state_1469_18;
				}
				goto IL_0192;
			__obf_state_1469_19:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Achievement.CAchievement)(this)).SysId));
					goto IL_029b;
				}
			IL_029b:
				goto __obf_state_1469_21;
			IL_02f5:
				goto __obf_state_1469_16;
			IL_0414:
				goto __obf_state_1469_10;
			IL_0455:
				goto __obf_state_1469_5;
			IL_0088:
				goto __obf_state_1469_20;
			IL_0192:
				goto __obf_state_1469_3;
			IL_019d:
				goto __obf_state_1469_4;
			IL_02d0:
				goto __obf_state_1469_17;
			IL_02a6:
				goto __obf_state_1469_0;
			IL_02c5:
				goto __obf_state_1469_1;
			IL_0290:
				goto __obf_state_1469_9;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 15:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Achievement.CAchievement)(this)).IsHideState));
					goto IL_02dc;
				case 5:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Achievement.CAchievement)(this)).ShowType))));
					goto IL_027a;
				case 14:
					if (((Cfg.Achievement.CAchievement)(this)).SysId != 0)
					{
						num = 19;
						continue;
					}
					goto IL_0322;
				case 23:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Achievement.CAchievement)(this)).StatusLevel))))));
					goto IL_01d3;
				case 8:
					if (((Cfg.Achievement.CAchievement)(this)).SysJump.Length != 0)
					{
						num = 0;
						continue;
					}
					goto IL_02a5;
				case 18:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Achievement.CAchievement)(this)).Icon));
					goto IL_01de;
				case 3:
					if (((Cfg.Achievement.CAchievement)(this)).ShowType != EShowType.None)
					{
						num = 5;
						continue;
					}
					goto IL_027a;
				default:
					num2 = 0;
					if (((Cfg.Achievement.CAchievement)(this)).Id != 0)
					{
						num = 16;
						continue;
					}
					goto IL_01ad;
				case 2:
					if (_unknownFields != null)
					{
						num = 22;
						continue;
					}
					break;
				case 12:
					if (((Cfg.Achievement.CAchievement)(this)).NextId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_01f4;
				case 16:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Achievement.CAchievement)(this)).Id));
					goto IL_01ad;
				case 20:
					if (((Cfg.Achievement.CAchievement)(this)).IsHideState != 0)
					{
						num = 15;
						continue;
					}
					goto IL_02dc;
				case 13:
					if (((Cfg.Achievement.CAchievement)(this)).TaskID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_039b;
				case 21:
					if (((Cfg.Achievement.CAchievement)(this)).Name.Length != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0252;
				case 10:
					if (((Cfg.Achievement.CAchievement)(this)).StatusLevel != ERarity.None)
					{
						num = 23;
						continue;
					}
					goto IL_01d3;
				case 7:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Achievement.CAchievement)(this)).NextId))));
					goto IL_01f4;
				case 9:
					if (((Cfg.Achievement.CAchievement)(this)).Icon.Length != 0)
					{
						num = 18;
						continue;
					}
					goto IL_01de;
				case 17:
					if (((Cfg.Achievement.CAchievement)(this)).Desc.Length != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0071;
				case 4:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Achievement.CAchievement)(this)).TaskID))));
					goto IL_039b;
				case 11:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Achievement.CAchievement)(this)).Desc))));
					goto IL_0071;
				case 19:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Achievement.CAchievement)(this)).SysId))))));
					goto IL_0322;
				case 6:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((Cfg.Achievement.CAchievement)(this)).Name))))));
					goto IL_0252;
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Achievement.CAchievement)(this)).SysJump));
					goto IL_02a5;
				case 22:
					{
						num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
						break;
					}
					IL_0071:
					num = 3;
					continue;
					IL_02a5:
					num = 2;
					continue;
					IL_0252:
					num = 17;
					continue;
					IL_01d3:
					num = 21;
					continue;
					IL_039b:
					num = 14;
					continue;
					IL_02dc:
					num = 13;
					continue;
					IL_01f4:
					num = 20;
					continue;
					IL_0322:
					num = 8;
					continue;
					IL_01ad:
					num = 9;
					continue;
					IL_027a:
					num = 12;
					continue;
					IL_01de:
					num = 10;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CAchievement other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1470_default;
			__obf_state_1470_3:
				if (((Cfg.Achievement.CAchievement)(other)).SysId != 0)
				{
					goto __obf_state_1470_7;
				}
				goto IL_034c;
			__obf_state_1470_18:
				if (((Cfg.Achievement.CAchievement)(other)).TaskID != 0)
				{
					goto __obf_state_1470_22;
				}
				goto IL_0321;
			__obf_state_1470_8:
				if (((Cfg.Achievement.CAchievement)(other)).StatusLevel != ERarity.None)
				{
					goto __obf_state_1470_0;
				}
				goto IL_028d;
			__obf_state_1470_11:
				if (((Cfg.Achievement.CAchievement)(other)).Name.Length != 0)
				{
					goto __obf_state_1470_4;
				}
				goto IL_02f5;
			__obf_state_1470_6:
				((Cfg.Achievement.CAchievement)(this)).Desc = (string)(((Cfg.Achievement.CAchievement)(other)).Desc);
				goto IL_01b5;
			__obf_state_1470_4:
				((Cfg.Achievement.CAchievement)(this)).Name = (string)(((Cfg.Achievement.CAchievement)(other)).Name);
				goto IL_02f5;
			__obf_state_1470_19:
				((Cfg.Achievement.CAchievement)(this)).IsHideState = (((Cfg.Achievement.CAchievement)(other)).IsHideState);
				goto IL_0153;
			__obf_state_1470_7:
				((Cfg.Achievement.CAchievement)(this)).SysId = (((Cfg.Achievement.CAchievement)(other)).SysId);
				goto IL_034c;
			__obf_state_1470_15:
				((Cfg.Achievement.CAchievement)(this)).Icon = (string)(((Cfg.Achievement.CAchievement)(other)).Icon);
				goto IL_00ae;
			__obf_state_1470_22:
				((Cfg.Achievement.CAchievement)(this)).TaskID = (((Cfg.Achievement.CAchievement)(other)).TaskID);
				goto IL_0321;
			__obf_state_1470_21:
				if (((Cfg.Achievement.CAchievement)(other)).Desc.Length != 0)
				{
					goto __obf_state_1470_6;
				}
				goto IL_01b5;
			__obf_state_1470_16:
				((Cfg.Achievement.CAchievement)(this)).Id = (((Cfg.Achievement.CAchievement)(other)).Id);
				goto IL_010a;
			__obf_state_1470_13:
				if (((Cfg.Achievement.CAchievement)(other)).NextId != 0)
				{
					goto __obf_state_1470_2;
				}
				goto IL_02af;
			__obf_state_1470_14:
				if (((Cfg.Achievement.CAchievement)(other)).IsHideState != 0)
				{
					goto __obf_state_1470_19;
				}
				goto IL_0153;
			__obf_state_1470_10:
				if (((Cfg.Achievement.CAchievement)(other)).SysJump.Length != 0)
				{
					goto __obf_state_1470_17;
				}
				goto IL_01aa;
			__obf_state_1470_0:
				((Cfg.Achievement.CAchievement)(this)).StatusLevel = (Cfg.Achievement.ERarity)((int)((Cfg.Achievement.CAchievement)(other)).StatusLevel);
				goto IL_028d;
			__obf_state_1470_9:
				if (((Cfg.Achievement.CAchievement)(other)).Icon.Length != 0)
				{
					goto __obf_state_1470_15;
				}
				goto IL_00ae;
			__obf_state_1470_1:
				if (((Cfg.Achievement.CAchievement)(other)).ShowType != EShowType.None)
				{
					goto __obf_state_1470_20;
				}
				goto IL_0230;
			__obf_state_1470_17:
				((Cfg.Achievement.CAchievement)(this)).SysJump = (string)(((Cfg.Achievement.CAchievement)(other)).SysJump);
				goto IL_01aa;
			__obf_state_1470_default:
				if (((Cfg.Achievement.CAchievement)(other)).Id != 0)
				{
					goto __obf_state_1470_16;
				}
				goto IL_010a;
			__obf_state_1470_2:
				((Cfg.Achievement.CAchievement)(this)).NextId = (((Cfg.Achievement.CAchievement)(other)).NextId);
				goto IL_02af;
			__obf_state_1470_20:
				((Cfg.Achievement.CAchievement)(this)).ShowType = (Cfg.Achievement.EShowType)((int)((Cfg.Achievement.CAchievement)(other)).ShowType);
				goto IL_0230;
			__obf_state_1470_5:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0321:
				goto __obf_state_1470_3;
			IL_02f5:
				goto __obf_state_1470_21;
			IL_0230:
				goto __obf_state_1470_13;
			IL_01aa:
				goto __obf_state_1470_5;
			IL_028d:
				goto __obf_state_1470_11;
			IL_02af:
				goto __obf_state_1470_14;
			IL_010a:
				goto __obf_state_1470_9;
			IL_034c:
				goto __obf_state_1470_10;
			IL_00ae:
				goto __obf_state_1470_8;
			IL_0153:
				goto __obf_state_1470_18;
			IL_01b5:
				goto __obf_state_1470_1;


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
				int num = 17;
				while (true)
				{
					switch (num)
					{
					case 1:
						((Cfg.Achievement.CAchievement)(this)).Desc = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 14:
						num = ((num2 != (uint)(2107430259 ^ 0x7D9CD543)) ? 12 : 18);
						continue;
					case 15:
						((Cfg.Achievement.CAchievement)(this)).StatusLevel = (Cfg.Achievement.ERarity)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 19:
						((Cfg.Achievement.CAchievement)(this)).SysId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 <= (uint)(42)) ? 0 : 7);
						continue;
					case 2:
						if (num2 != (uint)90)
						{
							goto IL_00a2;
						}
						num = 3;
						continue;
					case 7:
						num = ((num2 <= (uint)64) ? 14 : 9);
						continue;
					case 16:
						if (num2 != (uint)64)
						{
							goto IL_00a2;
						}
						num = 25;
						continue;
					case 24:
						num = ((num2 != (uint)(24)) ? 8 : 15);
						continue;
					case 25:
						((Cfg.Achievement.CAchievement)(this)).IsHideState = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						((Cfg.Achievement.CAchievement)(this)).TaskID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						num = ((num2 == (uint)72) ? 6 : 11);
						continue;
					case 0:
						num = ((num2 > (uint)18) ? 24 : 23);
						continue;
					case 3:
						((Cfg.Achievement.CAchievement)(this)).SysJump = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 18:
						((Cfg.Achievement.CAchievement)(this)).ShowType = (Cfg.Achievement.EShowType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 21:
						((Cfg.Achievement.CAchievement)(this)).Icon = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 22:
						((Cfg.Achievement.CAchievement)(this)).NextId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 26:
						((Cfg.Achievement.CAchievement)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 23:
						num = ((num2 == (uint)8) ? 26 : 20);
						continue;
					case 12:
						num = ((num2 != (uint)56) ? 16 : 22);
						continue;
					case 8:
						num = ((num2 == (uint)34) ? 10 : 13);
						continue;
					case 20:
						if (num2 != (uint)18)
						{
							goto IL_00a2;
						}
						num = 21;
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 17:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 4;
							continue;
						}
						return;
					case 11:
						num = ((num2 != (uint)80) ? 2 : 19);
						continue;
					case 13:
						if (num2 == (uint)ExprUtility.Add((-890109571), (890109613)))
						{
							num = 1;
							continue;
						}
						goto IL_00a2;
					case 10:
						{
							((Cfg.Achievement.CAchievement)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
							break;
						}
						IL_00a2:
						num = 5;
						continue;
					}
					break;
				}
			}
		}
	}
}
