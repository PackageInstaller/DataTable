namespace Cfg.Glorymemory
{
	public sealed class CGloryMemoryBadge : IMessage<CGloryMemoryBadge>, IMessage, IEquatable<CGloryMemoryBadge>, IDeepCloneable<CGloryMemoryBadge>, IBufferMessage
	{
		private static readonly MessageParser<CGloryMemoryBadge> _parser = new MessageParser<CGloryMemoryBadge>(() => new CGloryMemoryBadge());

		private UnknownFieldSet _unknownFields;

		public const int BadgeIDFieldNumber = 1;

		private int badgeID_;

		public const int TeamIDFieldNumber = 2;

		private global::Cfg.Teamname.TeamID teamID_;

		public const int NameFieldNumber = 3;

		private string name_ = "";

		public const int IconNameFieldNumber = 4;

		private string iconName_ = "";

		public const int DescFieldNumber = 5;

		private string desc_ = "";

		public const int BadgeAwardTypeFieldNumber = 6;

		private EBadgeAwardType badgeAwardType_;

		public const int ItemTextIDFieldNumber = 7;

		private int itemTextID_;

		public const int OrderFieldNumber = 8;

		private int order_;

		public const int TaskListFieldNumber = 9;

		private static readonly FieldCodec<int> _repeated_taskList_codec = FieldCodec.ForInt32(((uint)(0x21E7AF9D ^ 568831959)));

		private readonly RepeatedField<int> taskList_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<CGloryMemoryBadge> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgGlorymemoryReflection.Descriptor)).MessageTypes[7];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Glorymemory.CGloryMemoryBadge.Descriptor;

		[DebuggerNonUserCode]
		public int BadgeID
		{
			get
			{
				return badgeID_;
			}
			set
			{
				badgeID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Teamname.TeamID TeamID
		{
			get
			{
				return teamID_;
			}
			set
			{
				teamID_ = value;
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
		public string IconName
		{
			get
			{
				return iconName_;
			}
			set
			{
				iconName_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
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
		public EBadgeAwardType BadgeAwardType
		{
			get
			{
				return badgeAwardType_;
			}
			set
			{
				badgeAwardType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ItemTextID
		{
			get
			{
				return itemTextID_;
			}
			set
			{
				itemTextID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Order
		{
			get
			{
				return order_;
			}
			set
			{
				order_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> TaskList => taskList_;

		[DebuggerNonUserCode]
		public CGloryMemoryBadge()
		{
		}

		[DebuggerNonUserCode]
		public CGloryMemoryBadge(CGloryMemoryBadge other)
			: this()
		{
			badgeID_ = other.badgeID_;
			teamID_ = other.teamID_;
			name_ = other.name_;
			iconName_ = other.iconName_;
			desc_ = other.desc_;
			badgeAwardType_ = other.badgeAwardType_;
			itemTextID_ = other.itemTextID_;
			order_ = other.order_;
			taskList_ = ((RepeatedField<int>)(other.taskList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CGloryMemoryBadge Clone()
		{
			return new CGloryMemoryBadge(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Glorymemory.CGloryMemoryBadge)(this)).Equals((Cfg.Glorymemory.CGloryMemoryBadge)(other as CGloryMemoryBadge));
		}

		[DebuggerNonUserCode]
		public bool Equals(CGloryMemoryBadge other)
		{
			int num = ((other != null) ? 9 : 19);
			while (true)
			{
				switch (num)
				{
				case 20:
					return (byte)(0) != 0;
				case 6:
					num = ((((Cfg.Glorymemory.CGloryMemoryBadge)(this)).ItemTextID == ((Cfg.Glorymemory.CGloryMemoryBadge)(other)).ItemTextID) ? 18 : 2);
					break;
				case 1:
					num = ((!(((Cfg.Glorymemory.CGloryMemoryBadge)(this)).IconName != ((Cfg.Glorymemory.CGloryMemoryBadge)(other)).IconName)) ? 3 : 15);
					break;
				case 13:
					num = ((((Cfg.Glorymemory.CGloryMemoryBadge)(this)).BadgeAwardType != ((Cfg.Glorymemory.CGloryMemoryBadge)(other)).BadgeAwardType) ? 20 : 6);
					break;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 9:
					num = ((other == this) ? 11 : 17);
					break;
				case 18:
					num = ((((Cfg.Glorymemory.CGloryMemoryBadge)(this)).Order != ((Cfg.Glorymemory.CGloryMemoryBadge)(other)).Order) ? 7 : 16);
					break;
				case 17:
					num = ((((Cfg.Glorymemory.CGloryMemoryBadge)(this)).BadgeID != ((Cfg.Glorymemory.CGloryMemoryBadge)(other)).BadgeID) ? 0 : 10);
					break;
				case 5:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 14:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 15:
					return (byte)(0) != 0;
				case 16:
					num = ((!((RepeatedField<int>)(taskList_)).Equals((RepeatedField<int>)(other.taskList_))) ? 14 : 12);
					break;
				case 8:
					return (byte)(0) != 0;
				case 11:
					return (byte)(1) != 0;
				case 3:
					num = ((!(((Cfg.Glorymemory.CGloryMemoryBadge)(this)).Desc != ((Cfg.Glorymemory.CGloryMemoryBadge)(other)).Desc)) ? 13 : 4);
					break;
				case 21:
					num = ((((Cfg.Glorymemory.CGloryMemoryBadge)(this)).Name != ((Cfg.Glorymemory.CGloryMemoryBadge)(other)).Name) ? 8 : 1);
					break;
				case 2:
					return (byte)(0) != 0;
				case 10:
					num = ((((Cfg.Glorymemory.CGloryMemoryBadge)(this)).TeamID != ((Cfg.Glorymemory.CGloryMemoryBadge)(other)).TeamID) ? 5 : 21);
					break;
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
				case 9:
					num2 = ExprUtility.Xor((num2), (taskList_.GetHashCode()));
					if (_unknownFields != null)
					{
						num = 14;
						continue;
					}
					break;
				case 2:
					num2 ^= ((Cfg.Glorymemory.CGloryMemoryBadge)(this)).IconName.GetHashCode();
					goto IL_023d;
				case 4:
					if (((Cfg.Glorymemory.CGloryMemoryBadge)(this)).TeamID != global::Cfg.Teamname.TeamID.None)
					{
						num = 6;
						continue;
					}
					goto IL_01b1;
				case 5:
					num2 ^= ((Cfg.Glorymemory.CGloryMemoryBadge)(this)).BadgeAwardType.GetHashCode();
					goto IL_017b;
				case 13:
					num2 ^= ((Cfg.Glorymemory.CGloryMemoryBadge)(this)).BadgeID.GetHashCode();
					goto IL_00af;
				default:
					num2 = 1;
					if (((Cfg.Glorymemory.CGloryMemoryBadge)(this)).BadgeID != 0)
					{
						num = 13;
						continue;
					}
					goto IL_00af;
				case 15:
					num2 ^= ((Cfg.Glorymemory.CGloryMemoryBadge)(this)).Order.GetHashCode();
					goto IL_0288;
				case 7:
					num2 ^= ((Cfg.Glorymemory.CGloryMemoryBadge)(this)).ItemTextID.GetHashCode();
					goto IL_00bb;
				case 6:
					num2 ^= ((Cfg.Glorymemory.CGloryMemoryBadge)(this)).TeamID.GetHashCode();
					goto IL_01b1;
				case 16:
					if (((Cfg.Glorymemory.CGloryMemoryBadge)(this)).BadgeAwardType != EBadgeAwardType.Item)
					{
						num = 5;
						continue;
					}
					goto IL_017b;
				case 17:
					if (((Cfg.Glorymemory.CGloryMemoryBadge)(this)).Desc.Length != 0)
					{
						num = 3;
						continue;
					}
					goto IL_010c;
				case 10:
					if (((Cfg.Glorymemory.CGloryMemoryBadge)(this)).Order != 0)
					{
						num = 15;
						continue;
					}
					goto IL_0288;
				case 12:
					if (((Cfg.Glorymemory.CGloryMemoryBadge)(this)).ItemTextID != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00bb;
				case 11:
					if (((Cfg.Glorymemory.CGloryMemoryBadge)(this)).Name.Length != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0213;
				case 14:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					num2 ^= ((Cfg.Glorymemory.CGloryMemoryBadge)(this)).Desc.GetHashCode();
					goto IL_010c;
				case 8:
					if (((Cfg.Glorymemory.CGloryMemoryBadge)(this)).IconName.Length != 0)
					{
						num = 2;
						continue;
					}
					goto IL_023d;
				case 0:
					{
						num2 ^= ((Cfg.Glorymemory.CGloryMemoryBadge)(this)).Name.GetHashCode();
						goto IL_0213;
					}
					IL_017b:
					num = 12;
					continue;
					IL_0213:
					num = 8;
					continue;
					IL_01b1:
					num = 11;
					continue;
					IL_010c:
					num = 16;
					continue;
					IL_00bb:
					num = 10;
					continue;
					IL_0288:
					num = 9;
					continue;
					IL_023d:
					num = 17;
					continue;
					IL_00af:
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
						goto __obf_state_875_default;
			__obf_state_875_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Glorymemory.CGloryMemoryBadge)(this)).TeamID));
				goto IL_0203;
			__obf_state_875_11:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_875_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Glorymemory.CGloryMemoryBadge)(this)).IconName));
				goto IL_0059;
			__obf_state_875_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-890109571), (890109613)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Glorymemory.CGloryMemoryBadge)(this)).Desc));
				goto IL_01ed;
			__obf_state_875_17:
				if (((Cfg.Glorymemory.CGloryMemoryBadge)(this)).Name.Length != 0)
				{
					goto __obf_state_875_6;
				}
				goto IL_02b8;
			__obf_state_875_4:
				((RepeatedField<int>)(taskList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_taskList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_875_11;
				}
				return;
			__obf_state_875_default:
				if (((Cfg.Glorymemory.CGloryMemoryBadge)(this)).BadgeID != 0)
				{
					goto __obf_state_875_7;
				}
				goto IL_0301;
			__obf_state_875_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Glorymemory.CGloryMemoryBadge)(this)).Name));
				goto IL_02b8;
			__obf_state_875_9:
				if (((Cfg.Glorymemory.CGloryMemoryBadge)(this)).ItemTextID != 0)
				{
					goto __obf_state_875_3;
				}
				goto IL_01f8;
			__obf_state_875_5:
				if (((Cfg.Glorymemory.CGloryMemoryBadge)(this)).TeamID != global::Cfg.Teamname.TeamID.None)
				{
					goto __obf_state_875_13;
				}
				goto IL_0203;
			__obf_state_875_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Glorymemory.CGloryMemoryBadge)(this)).BadgeAwardType));
				goto IL_0185;
			__obf_state_875_2:
				if (((Cfg.Glorymemory.CGloryMemoryBadge)(this)).BadgeAwardType != EBadgeAwardType.Item)
				{
					goto __obf_state_875_8;
				}
				goto IL_0185;
			__obf_state_875_0:
				if (((Cfg.Glorymemory.CGloryMemoryBadge)(this)).Order != 0)
				{
					goto __obf_state_875_15;
				}
				goto IL_01c1;
			__obf_state_875_14:
				if (((Cfg.Glorymemory.CGloryMemoryBadge)(this)).IconName.Length != 0)
				{
					goto __obf_state_875_10;
				}
				goto IL_0059;
			__obf_state_875_1:
				if (((Cfg.Glorymemory.CGloryMemoryBadge)(this)).Desc.Length != 0)
				{
					goto __obf_state_875_16;
				}
				goto IL_01ed;
			__obf_state_875_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Glorymemory.CGloryMemoryBadge)(this)).BadgeID));
				goto IL_0301;
			__obf_state_875_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Glorymemory.CGloryMemoryBadge)(this)).Order));
				goto IL_01c1;
			__obf_state_875_3:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Glorymemory.CGloryMemoryBadge)(this)).ItemTextID));
					goto IL_01f8;
				}
			IL_0203:
				goto __obf_state_875_17;
			IL_02b8:
				goto __obf_state_875_14;
			IL_01c1:
				goto __obf_state_875_4;
			IL_01ed:
				goto __obf_state_875_2;
			IL_0185:
				goto __obf_state_875_9;
			IL_0059:
				goto __obf_state_875_1;
			IL_01f8:
				goto __obf_state_875_0;
			IL_0301:
				goto __obf_state_875_5;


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
				case 17:
					if (((Cfg.Glorymemory.CGloryMemoryBadge)(this)).BadgeAwardType != EBadgeAwardType.Item)
					{
						num = 16;
						continue;
					}
					goto IL_02c8;
				case 12:
					if (((Cfg.Glorymemory.CGloryMemoryBadge)(this)).IconName.Length != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0161;
				case 4:
					if (((Cfg.Glorymemory.CGloryMemoryBadge)(this)).Order != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0090;
				case 16:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Glorymemory.CGloryMemoryBadge)(this)).BadgeAwardType));
					goto IL_02c8;
				case 8:
					if (((Cfg.Glorymemory.CGloryMemoryBadge)(this)).ItemTextID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_034b;
				case 1:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((Cfg.Glorymemory.CGloryMemoryBadge)(this)).IconName))));
					goto IL_0161;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Glorymemory.CGloryMemoryBadge)(this)).ItemTextID));
					goto IL_034b;
				case 7:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Glorymemory.CGloryMemoryBadge)(this)).Name))));
					goto IL_026b;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Glorymemory.CGloryMemoryBadge)(this)).BadgeID));
					goto IL_01fb;
				case 10:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Glorymemory.CGloryMemoryBadge)(this)).Order))));
					goto IL_0090;
				case 15:
					num2 += ((RepeatedField<int>)(taskList_)).CalculateSize((FieldCodec<int>)(_repeated_taskList_codec));
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 9:
					if (((Cfg.Glorymemory.CGloryMemoryBadge)(this)).TeamID != global::Cfg.Teamname.TeamID.None)
					{
						num = 13;
						continue;
					}
					goto IL_00e8;
				case 11:
					if (((Cfg.Glorymemory.CGloryMemoryBadge)(this)).Desc.Length != 0)
					{
						num = 14;
						continue;
					}
					goto IL_0260;
				default:
					num2 = 0;
					if (((Cfg.Glorymemory.CGloryMemoryBadge)(this)).BadgeID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_01fb;
				case 6:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 13:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Glorymemory.CGloryMemoryBadge)(this)).TeamID));
					goto IL_00e8;
				case 5:
					if (((Cfg.Glorymemory.CGloryMemoryBadge)(this)).Name.Length != 0)
					{
						num = 7;
						continue;
					}
					goto IL_026b;
				case 14:
					{
						num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeStringSize((string)(((Cfg.Glorymemory.CGloryMemoryBadge)(this)).Desc))));
						goto IL_0260;
					}
					IL_0090:
					num = 15;
					continue;
					IL_0260:
					num = 17;
					continue;
					IL_00e8:
					num = 5;
					continue;
					IL_02c8:
					num = 8;
					continue;
					IL_01fb:
					num = 9;
					continue;
					IL_026b:
					num = 12;
					continue;
					IL_0161:
					num = 11;
					continue;
					IL_034b:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CGloryMemoryBadge other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_876_default;
			__obf_state_876_12:
				((Cfg.Glorymemory.CGloryMemoryBadge)(this)).TeamID = (Cfg.Teamname.TeamID)((int)((Cfg.Glorymemory.CGloryMemoryBadge)(other)).TeamID);
				goto IL_01f9;
			__obf_state_876_15:
				if (((Cfg.Glorymemory.CGloryMemoryBadge)(other)).IconName.Length != 0)
				{
					goto __obf_state_876_13;
				}
				goto IL_0204;
			__obf_state_876_default:
				if (((Cfg.Glorymemory.CGloryMemoryBadge)(other)).BadgeID != 0)
				{
					goto __obf_state_876_8;
				}
				goto IL_01ee;
			__obf_state_876_6:
				((Cfg.Glorymemory.CGloryMemoryBadge)(this)).Order = (((Cfg.Glorymemory.CGloryMemoryBadge)(other)).Order);
				goto IL_0143;
			__obf_state_876_1:
				if (((Cfg.Glorymemory.CGloryMemoryBadge)(other)).Desc.Length != 0)
				{
					goto __obf_state_876_4;
				}
				goto IL_01b6;
			__obf_state_876_2:
				if (((Cfg.Glorymemory.CGloryMemoryBadge)(other)).ItemTextID != 0)
				{
					goto __obf_state_876_3;
				}
				goto IL_014e;
			__obf_state_876_8:
				((Cfg.Glorymemory.CGloryMemoryBadge)(this)).BadgeID = (((Cfg.Glorymemory.CGloryMemoryBadge)(other)).BadgeID);
				goto IL_01ee;
			__obf_state_876_9:
				if (((Cfg.Glorymemory.CGloryMemoryBadge)(other)).TeamID != global::Cfg.Teamname.TeamID.None)
				{
					goto __obf_state_876_12;
				}
				goto IL_01f9;
			__obf_state_876_11:
				((Cfg.Glorymemory.CGloryMemoryBadge)(this)).BadgeAwardType = (Cfg.Glorymemory.EBadgeAwardType)((int)((Cfg.Glorymemory.CGloryMemoryBadge)(other)).BadgeAwardType);
				goto IL_01c1;
			__obf_state_876_13:
				((Cfg.Glorymemory.CGloryMemoryBadge)(this)).IconName = (string)(((Cfg.Glorymemory.CGloryMemoryBadge)(other)).IconName);
				goto IL_0204;
			__obf_state_876_7:
				if (((Cfg.Glorymemory.CGloryMemoryBadge)(other)).BadgeAwardType != EBadgeAwardType.Item)
				{
					goto __obf_state_876_11;
				}
				goto IL_01c1;
			__obf_state_876_5:
				((Cfg.Glorymemory.CGloryMemoryBadge)(this)).Name = (string)(((Cfg.Glorymemory.CGloryMemoryBadge)(other)).Name);
				goto IL_0194;
			__obf_state_876_4:
				((Cfg.Glorymemory.CGloryMemoryBadge)(this)).Desc = (string)(((Cfg.Glorymemory.CGloryMemoryBadge)(other)).Desc);
				goto IL_01b6;
			__obf_state_876_16:
				if (((Cfg.Glorymemory.CGloryMemoryBadge)(other)).Name.Length != 0)
				{
					goto __obf_state_876_5;
				}
				goto IL_0194;
			__obf_state_876_3:
				((Cfg.Glorymemory.CGloryMemoryBadge)(this)).ItemTextID = (((Cfg.Glorymemory.CGloryMemoryBadge)(other)).ItemTextID);
				goto IL_014e;
			__obf_state_876_10:
				if (((Cfg.Glorymemory.CGloryMemoryBadge)(other)).Order != 0)
				{
					goto __obf_state_876_6;
				}
				goto IL_0143;
			__obf_state_876_0:
				{
					((RepeatedField<int>)(taskList_)).Add((IEnumerable<int>)(other.taskList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0194:
				goto __obf_state_876_15;
			IL_01ee:
				goto __obf_state_876_9;
			IL_01c1:
				goto __obf_state_876_2;
			IL_01f9:
				goto __obf_state_876_16;
			IL_014e:
				goto __obf_state_876_10;
			IL_0204:
				goto __obf_state_876_1;
			IL_01b6:
				goto __obf_state_876_7;
			IL_0143:
				goto __obf_state_876_0;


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
				int num = 19;
				while (true)
				{
					switch (num)
					{
					case 18:
						if (num2 != (uint)72)
						{
							num = 1;
							continue;
						}
						goto IL_02bb;
					case 4:
						num = ((num2 <= (uint)16) ? 22 : 11);
						continue;
					case 16:
						((Cfg.Glorymemory.CGloryMemoryBadge)(this)).IconName = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 19:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 15;
							continue;
						}
						return;
					case 13:
						if (num2 != (uint)16)
						{
							goto IL_0327;
						}
						num = 10;
						continue;
					case 0:
						((Cfg.Glorymemory.CGloryMemoryBadge)(this)).BadgeID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 10:
						((Cfg.Glorymemory.CGloryMemoryBadge)(this)).TeamID = (Cfg.Teamname.TeamID)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 11:
						num = ((num2 == (uint)(26)) ? 8 : 12);
						continue;
					case 21:
						((Cfg.Glorymemory.CGloryMemoryBadge)(this)).Order = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						num = ((num2 == (uint)ExprUtility.Xor((2107430259), (2107430211))) ? 7 : 9);
						continue;
					case 17:
						num = ((num2 != (uint)64) ? 18 : 21);
						continue;
					case 1:
						if (num2 == (uint)(0x21E7AF9D ^ 568831959))
						{
							goto IL_02bb;
						}
						goto IL_0327;
					case 2:
						if (num2 != (uint)(42))
						{
							goto IL_0327;
						}
						num = 6;
						continue;
					case 23:
						((RepeatedField<int>)(taskList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_taskList_codec));
						break;
					case 5:
						((Cfg.Glorymemory.CGloryMemoryBadge)(this)).ItemTextID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						((Cfg.Glorymemory.CGloryMemoryBadge)(this)).BadgeAwardType = (Cfg.Glorymemory.EBadgeAwardType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					default:
						num = ((num2 > (uint)ExprUtility.Add((-890109571), (890109613))) ? 14 : 4);
						continue;
					case 9:
						if (num2 != (uint)56)
						{
							goto IL_0327;
						}
						num = 5;
						continue;
					case 14:
						num = ((num2 > (uint)56) ? 17 : 3);
						continue;
					case 20:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 6:
						((Cfg.Glorymemory.CGloryMemoryBadge)(this)).Desc = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 22:
						num = ((num2 != (uint)8) ? 13 : 0);
						continue;
					case 12:
						num = ((num2 != (uint)34) ? 2 : 16);
						continue;
					case 8:
						{
							((Cfg.Glorymemory.CGloryMemoryBadge)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
							break;
						}
						IL_02bb:
						num = 23;
						continue;
						IL_0327:
						num = 20;
						continue;
					}
					break;
				}
			}
		}
	}
}
