namespace Cfg.Maininterface
{
	public sealed class CMainActivityPerformance : IMessage<CMainActivityPerformance>, IMessage, IEquatable<CMainActivityPerformance>, IDeepCloneable<CMainActivityPerformance>, IBufferMessage
	{
		private static readonly MessageParser<CMainActivityPerformance> _parser = new MessageParser<CMainActivityPerformance>(() => new CMainActivityPerformance());

		private UnknownFieldSet _unknownFields;

		public const int IDFieldNumber = 1;

		private int iD_;

		public const int ActIDFieldNumber = 2;

		private int actID_;

		public const int IPIDFieldNumber = 3;

		private global::Cfg.IpCharacter.IPCharacterEnum iPID_;

		public const int RepelIdlePerformFieldNumber = 4;

		private bool repelIdlePerform_;

		public const int RepelPersonalPerformFieldNumber = 5;

		private bool repelPersonalPerform_;

		public const int BitSetFieldNumber = 6;

		private int bitSet_;

		public const int PriorityFieldNumber = 7;

		private int priority_;

		public const int PerformanceIDFieldNumber = 8;

		private int performanceID_;

		public const int AvatarPerformLogicIDFieldNumber = 9;

		private int avatarPerformLogicID_;

		public const int AvatarTransitionLogicIDFieldNumber = 10;

		private int avatarTransitionLogicID_;

		public const int StoryLogicIdFieldNumber = 11;

		private int storyLogicId_;

		public const int AvatarGuideIconFieldNumber = 12;

		private string avatarGuideIcon_ = "";

		public const int JudgeListFieldNumber = 13;

		private static readonly FieldCodec<CMainPerformJudgeBaseItem> _repeated_judgeList_codec = FieldCodec.ForMessage(((uint)106), (MessageParser<Cfg.Maininterface.CMainPerformJudgeBaseItem>)(Cfg.Maininterface.CMainPerformJudgeBaseItem.Parser));

		private readonly RepeatedField<CMainPerformJudgeBaseItem> judgeList_ = new RepeatedField<CMainPerformJudgeBaseItem>();

		[DebuggerNonUserCode]
		public static MessageParser<CMainActivityPerformance> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgMaininterfaceReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Maininterface.CMainActivityPerformance.Descriptor;

		[DebuggerNonUserCode]
		public int ID
		{
			get
			{
				return iD_;
			}
			set
			{
				iD_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ActID
		{
			get
			{
				return actID_;
			}
			set
			{
				actID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.IpCharacter.IPCharacterEnum IPID
		{
			get
			{
				return iPID_;
			}
			set
			{
				iPID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool RepelIdlePerform
		{
			get
			{
				return repelIdlePerform_;
			}
			set
			{
				repelIdlePerform_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool RepelPersonalPerform
		{
			get
			{
				return repelPersonalPerform_;
			}
			set
			{
				repelPersonalPerform_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int BitSet
		{
			get
			{
				return bitSet_;
			}
			set
			{
				bitSet_ = value;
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
		public int PerformanceID
		{
			get
			{
				return performanceID_;
			}
			set
			{
				performanceID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int AvatarPerformLogicID
		{
			get
			{
				return avatarPerformLogicID_;
			}
			set
			{
				avatarPerformLogicID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int AvatarTransitionLogicID
		{
			get
			{
				return avatarTransitionLogicID_;
			}
			set
			{
				avatarTransitionLogicID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int StoryLogicId
		{
			get
			{
				return storyLogicId_;
			}
			set
			{
				storyLogicId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string AvatarGuideIcon
		{
			get
			{
				return avatarGuideIcon_;
			}
			set
			{
				avatarGuideIcon_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<CMainPerformJudgeBaseItem> JudgeList => judgeList_;

		[DebuggerNonUserCode]
		public CMainActivityPerformance()
		{
		}

		[DebuggerNonUserCode]
		public CMainActivityPerformance(CMainActivityPerformance other)
			: this()
		{
			iD_ = other.iD_;
			actID_ = other.actID_;
			iPID_ = other.iPID_;
			repelIdlePerform_ = other.repelIdlePerform_;
			repelPersonalPerform_ = other.repelPersonalPerform_;
			bitSet_ = other.bitSet_;
			priority_ = other.priority_;
			performanceID_ = other.performanceID_;
			avatarPerformLogicID_ = other.avatarPerformLogicID_;
			avatarTransitionLogicID_ = other.avatarTransitionLogicID_;
			storyLogicId_ = other.storyLogicId_;
			avatarGuideIcon_ = other.avatarGuideIcon_;
			judgeList_ = ((RepeatedField<Cfg.Maininterface.CMainPerformJudgeBaseItem>)(other.judgeList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CMainActivityPerformance Clone()
		{
			return new CMainActivityPerformance(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Maininterface.CMainActivityPerformance)(this)).Equals((Cfg.Maininterface.CMainActivityPerformance)(other as CMainActivityPerformance));
		}

		[DebuggerNonUserCode]
		public bool Equals(CMainActivityPerformance other)
		{
			int num = ((other == null) ? 16 : 25);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 11:
					return (byte)(0) != 0;
				case 23:
					return (byte)(0) != 0;
				case 26:
					return (byte)(0) != 0;
				case 21:
					return (byte)(0) != 0;
				case 10:
					num = ((((Cfg.Maininterface.CMainActivityPerformance)(this)).StoryLogicId != ((Cfg.Maininterface.CMainActivityPerformance)(other)).StoryLogicId) ? 23 : 4);
					break;
				case 12:
					num = ((((Cfg.Maininterface.CMainActivityPerformance)(this)).BitSet == ((Cfg.Maininterface.CMainActivityPerformance)(other)).BitSet) ? 18 : 1);
					break;
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((((Cfg.Maininterface.CMainActivityPerformance)(this)).IPID != ((Cfg.Maininterface.CMainActivityPerformance)(other)).IPID) ? 28 : 17);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 17:
					num = ((((Cfg.Maininterface.CMainActivityPerformance)(this)).RepelIdlePerform != ((Cfg.Maininterface.CMainActivityPerformance)(other)).RepelIdlePerform) ? 11 : 20);
					break;
				case 6:
					return (byte)(0) != 0;
				case 15:
					num = ((((Cfg.Maininterface.CMainActivityPerformance)(this)).PerformanceID != ((Cfg.Maininterface.CMainActivityPerformance)(other)).PerformanceID) ? 5 : 0);
					break;
				case 7:
					return (byte)(0) != 0;
				case 18:
					num = ((((Cfg.Maininterface.CMainActivityPerformance)(this)).Priority == ((Cfg.Maininterface.CMainActivityPerformance)(other)).Priority) ? 15 : 6);
					break;
				case 25:
					num = ((other == this) ? 24 : 29);
					break;
				default:
					return (byte)(0) != 0;
				case 22:
					num = ((((Cfg.Maininterface.CMainActivityPerformance)(this)).ActID != ((Cfg.Maininterface.CMainActivityPerformance)(other)).ActID) ? 13 : 3);
					break;
				case 20:
					num = ((((Cfg.Maininterface.CMainActivityPerformance)(this)).RepelPersonalPerform != ((Cfg.Maininterface.CMainActivityPerformance)(other)).RepelPersonalPerform) ? 7 : 12);
					break;
				case 29:
					num = ((((Cfg.Maininterface.CMainActivityPerformance)(this)).ID == ((Cfg.Maininterface.CMainActivityPerformance)(other)).ID) ? 22 : 19);
					break;
				case 8:
					num = ((!((RepeatedField<Cfg.Maininterface.CMainPerformJudgeBaseItem>)(judgeList_)).Equals((RepeatedField<Cfg.Maininterface.CMainPerformJudgeBaseItem>)(other.judgeList_))) ? 27 : 14);
					break;
				case 0:
					num = ((((Cfg.Maininterface.CMainActivityPerformance)(this)).AvatarPerformLogicID == ((Cfg.Maininterface.CMainActivityPerformance)(other)).AvatarPerformLogicID) ? 2 : 26);
					break;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 27:
					return (byte)(0) != 0;
				case 19:
					return (byte)(0) != 0;
				case 2:
					num = ((((Cfg.Maininterface.CMainActivityPerformance)(this)).AvatarTransitionLogicID == ((Cfg.Maininterface.CMainActivityPerformance)(other)).AvatarTransitionLogicID) ? 10 : 21);
					break;
				case 4:
					num = ((!(((Cfg.Maininterface.CMainActivityPerformance)(this)).AvatarGuideIcon != ((Cfg.Maininterface.CMainActivityPerformance)(other)).AvatarGuideIcon)) ? 8 : 9);
					break;
				case 28:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 24:
					return (byte)(1) != 0;
				case 14:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					num2 = ExprUtility.Xor((num2), (((Cfg.Maininterface.CMainActivityPerformance)(this)).ID.GetHashCode()));
					goto IL_016e;
				case 0:
					num2 ^= ((Cfg.Maininterface.CMainActivityPerformance)(this)).AvatarTransitionLogicID.GetHashCode();
					goto IL_02e9;
				case 25:
					num2 ^= ((Cfg.Maininterface.CMainActivityPerformance)(this)).AvatarGuideIcon.GetHashCode();
					goto IL_0120;
				default:
					num2 = 1;
					if (((Cfg.Maininterface.CMainActivityPerformance)(this)).ID != 0)
					{
						num = 9;
						continue;
					}
					goto IL_016e;
				case 16:
					if (((Cfg.Maininterface.CMainActivityPerformance)(this)).RepelPersonalPerform)
					{
						num = 21;
						continue;
					}
					goto IL_02c1;
				case 14:
					if (((Cfg.Maininterface.CMainActivityPerformance)(this)).Priority != 0)
					{
						num = 17;
						continue;
					}
					goto IL_041a;
				case 11:
					if (((Cfg.Maininterface.CMainActivityPerformance)(this)).AvatarPerformLogicID != 0)
					{
						num = 8;
						continue;
					}
					goto IL_00b7;
				case 7:
					if (((Cfg.Maininterface.CMainActivityPerformance)(this)).AvatarTransitionLogicID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_02e9;
				case 18:
					if (((Cfg.Maininterface.CMainActivityPerformance)(this)).ActID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_019e;
				case 19:
					num2 ^= ((Cfg.Maininterface.CMainActivityPerformance)(this)).BitSet.GetHashCode();
					goto IL_0186;
				case 2:
					if (((Cfg.Maininterface.CMainActivityPerformance)(this)).IPID != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 24;
						continue;
					}
					goto IL_017a;
				case 13:
					num2 ^= ((Cfg.Maininterface.CMainActivityPerformance)(this)).StoryLogicId.GetHashCode();
					goto IL_012c;
				case 6:
					num2 ^= judgeList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 20;
						continue;
					}
					break;
				case 1:
					if (((Cfg.Maininterface.CMainActivityPerformance)(this)).BitSet != 0)
					{
						num = 19;
						continue;
					}
					goto IL_0186;
				case 3:
					num2 = ExprUtility.Xor((num2), (((Cfg.Maininterface.CMainActivityPerformance)(this)).PerformanceID.GetHashCode()));
					goto IL_0255;
				case 20:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 8:
					num2 ^= ((Cfg.Maininterface.CMainActivityPerformance)(this)).AvatarPerformLogicID.GetHashCode();
					goto IL_00b7;
				case 24:
					num2 ^= ((Cfg.Maininterface.CMainActivityPerformance)(this)).IPID.GetHashCode();
					goto IL_017a;
				case 5:
					num2 ^= ((Cfg.Maininterface.CMainActivityPerformance)(this)).ActID.GetHashCode();
					goto IL_019e;
				case 17:
					num2 = ExprUtility.Xor((num2), (((Cfg.Maininterface.CMainActivityPerformance)(this)).Priority.GetHashCode()));
					goto IL_041a;
				case 22:
					if (((Cfg.Maininterface.CMainActivityPerformance)(this)).AvatarGuideIcon.Length != 0)
					{
						num = 25;
						continue;
					}
					goto IL_0120;
				case 21:
					num2 ^= ((Cfg.Maininterface.CMainActivityPerformance)(this)).RepelPersonalPerform.GetHashCode();
					goto IL_02c1;
				case 10:
					num2 = ExprUtility.Xor((num2), (((Cfg.Maininterface.CMainActivityPerformance)(this)).RepelIdlePerform.GetHashCode()));
					goto IL_043b;
				case 12:
					if (((Cfg.Maininterface.CMainActivityPerformance)(this)).RepelIdlePerform)
					{
						num = 10;
						continue;
					}
					goto IL_043b;
				case 23:
					if (((Cfg.Maininterface.CMainActivityPerformance)(this)).PerformanceID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0255;
				case 15:
					{
						if (((Cfg.Maininterface.CMainActivityPerformance)(this)).StoryLogicId != 0)
						{
							num = 13;
							continue;
						}
						goto IL_012c;
					}
					IL_02e9:
					num = 15;
					continue;
					IL_041a:
					num = 23;
					continue;
					IL_043b:
					num = 16;
					continue;
					IL_0255:
					num = 11;
					continue;
					IL_02c1:
					num = 1;
					continue;
					IL_012c:
					num = 22;
					continue;
					IL_016e:
					num = 18;
					continue;
					IL_017a:
					num = 12;
					continue;
					IL_0186:
					num = 14;
					continue;
					IL_019e:
					num = 2;
					continue;
					IL_0120:
					num = 6;
					continue;
					IL_00b7:
					num = 7;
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
						goto __obf_state_724_default;
			__obf_state_724_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Maininterface.CMainActivityPerformance)(this)).ID));
				goto IL_02b5;
			__obf_state_724_15:
				if (((Cfg.Maininterface.CMainActivityPerformance)(this)).PerformanceID != 0)
				{
					goto __obf_state_724_16;
				}
				goto IL_0079;
			__obf_state_724_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Maininterface.CMainActivityPerformance)(this)).IPID));
				goto IL_04a9;
			__obf_state_724_14:
				if (((Cfg.Maininterface.CMainActivityPerformance)(this)).BitSet != 0)
				{
					goto __obf_state_724_12;
				}
				goto IL_038b;
			__obf_state_724_9:
				if (((Cfg.Maininterface.CMainActivityPerformance)(this)).AvatarTransitionLogicID != 0)
				{
					goto __obf_state_724_18;
				}
				goto IL_036b;
			__obf_state_724_6:
				((RepeatedField<Cfg.Maininterface.CMainPerformJudgeBaseItem>)(judgeList_)).WriteTo(ref output, (FieldCodec<Cfg.Maininterface.CMainPerformJudgeBaseItem>)(_repeated_judgeList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_724_2;
				}
				return;
			__obf_state_724_8:
				if (((Cfg.Maininterface.CMainActivityPerformance)(this)).RepelIdlePerform)
				{
					goto __obf_state_724_25;
				}
				goto IL_02eb;
			__obf_state_724_17:
				if (((Cfg.Maininterface.CMainActivityPerformance)(this)).StoryLogicId != 0)
				{
					goto __obf_state_724_3;
				}
				goto IL_03d7;
			__obf_state_724_24:
				if (((Cfg.Maininterface.CMainActivityPerformance)(this)).Priority != 0)
				{
					goto __obf_state_724_22;
				}
				goto IL_0097;
			__obf_state_724_25:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Maininterface.CMainActivityPerformance)(this)).RepelIdlePerform ? ((byte)1) : ((byte)0))) != 0);
				goto IL_02eb;
			__obf_state_724_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)98)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Maininterface.CMainActivityPerformance)(this)).AvatarGuideIcon));
				goto IL_0126;
			__obf_state_724_4:
				if (((Cfg.Maininterface.CMainActivityPerformance)(this)).RepelPersonalPerform)
				{
					goto __obf_state_724_21;
				}
				goto IL_00d8;
			__obf_state_724_20:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Maininterface.CMainActivityPerformance)(this)).AvatarPerformLogicID));
				goto IL_008c;
			__obf_state_724_22:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Maininterface.CMainActivityPerformance)(this)).Priority));
				goto IL_0097;
			__obf_state_724_1:
				if (((Cfg.Maininterface.CMainActivityPerformance)(this)).IPID != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_724_5;
				}
				goto IL_04a9;
			__obf_state_724_7:
				if (((Cfg.Maininterface.CMainActivityPerformance)(this)).ActID != 0)
				{
					goto __obf_state_724_19;
				}
				goto IL_01d3;
			__obf_state_724_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_724_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((2107430259), (2107430211)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Maininterface.CMainActivityPerformance)(this)).BitSet));
				goto IL_038b;
			__obf_state_724_0:
				if (((Cfg.Maininterface.CMainActivityPerformance)(this)).AvatarPerformLogicID != 0)
				{
					goto __obf_state_724_20;
				}
				goto IL_008c;
			__obf_state_724_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Maininterface.CMainActivityPerformance)(this)).PerformanceID));
				goto IL_0079;
			__obf_state_724_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-1630708005), (1630708093)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Maininterface.CMainActivityPerformance)(this)).StoryLogicId));
				goto IL_03d7;
			__obf_state_724_default:
				if (((Cfg.Maininterface.CMainActivityPerformance)(this)).ID != 0)
				{
					goto __obf_state_724_13;
				}
				goto IL_02b5;
			__obf_state_724_18:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Maininterface.CMainActivityPerformance)(this)).AvatarTransitionLogicID));
				goto IL_036b;
			__obf_state_724_23:
				if (((Cfg.Maininterface.CMainActivityPerformance)(this)).AvatarGuideIcon.Length != 0)
				{
					goto __obf_state_724_10;
				}
				goto IL_0126;
			__obf_state_724_19:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Maininterface.CMainActivityPerformance)(this)).ActID));
				goto IL_01d3;
			__obf_state_724_21:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((Cfg.Maininterface.CMainActivityPerformance)(this)).RepelPersonalPerform ? ((byte)1) : ((byte)0))) != 0);
					goto IL_00d8;
				}
			IL_0079:
				goto __obf_state_724_0;
			IL_036b:
				goto __obf_state_724_17;
			IL_01d3:
				goto __obf_state_724_1;
			IL_008c:
				goto __obf_state_724_9;
			IL_038b:
				goto __obf_state_724_24;
			IL_00d8:
				goto __obf_state_724_14;
			IL_0126:
				goto __obf_state_724_6;
			IL_0097:
				goto __obf_state_724_15;
			IL_04a9:
				goto __obf_state_724_8;
			IL_03d7:
				goto __obf_state_724_23;
			IL_02eb:
				goto __obf_state_724_4;
			IL_02b5:
				goto __obf_state_724_7;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 12;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 9:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Maininterface.CMainActivityPerformance)(this)).ID));
					goto IL_029f;
				case 16:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Maininterface.CMainActivityPerformance)(this)).AvatarTransitionLogicID));
					goto IL_0424;
				case 0:
					if (((Cfg.Maininterface.CMainActivityPerformance)(this)).PerformanceID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_043a;
				case 22:
					if (((Cfg.Maininterface.CMainActivityPerformance)(this)).RepelPersonalPerform)
					{
						num = 8;
						continue;
					}
					goto IL_0097;
				case 17:
					num2 = ExprUtility.Add((num2), (((RepeatedField<Cfg.Maininterface.CMainPerformJudgeBaseItem>)(judgeList_)).CalculateSize((FieldCodec<Cfg.Maininterface.CMainPerformJudgeBaseItem>)(_repeated_judgeList_codec))));
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 15:
					if (((Cfg.Maininterface.CMainActivityPerformance)(this)).ActID != 0)
					{
						num = 13;
						continue;
					}
					goto IL_0383;
				case 23:
					if (((Cfg.Maininterface.CMainActivityPerformance)(this)).AvatarTransitionLogicID != 0)
					{
						num = 16;
						continue;
					}
					goto IL_0424;
				case 21:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Maininterface.CMainActivityPerformance)(this)).AvatarPerformLogicID))))));
					goto IL_0294;
				case 4:
					if (((Cfg.Maininterface.CMainActivityPerformance)(this)).AvatarPerformLogicID != 0)
					{
						num = 21;
						continue;
					}
					goto IL_0294;
				case 24:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Maininterface.CMainActivityPerformance)(this)).Priority));
					goto IL_04bb;
				case 5:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 18:
					if (((Cfg.Maininterface.CMainActivityPerformance)(this)).IPID != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 25;
						continue;
					}
					goto IL_02c0;
				case 19:
					num2 += 2;
					goto IL_0158;
				case 7:
					if (((Cfg.Maininterface.CMainActivityPerformance)(this)).RepelIdlePerform)
					{
						num = 19;
						continue;
					}
					goto IL_0158;
				case 14:
					if (((Cfg.Maininterface.CMainActivityPerformance)(this)).AvatarGuideIcon.Length != 0)
					{
						num = 3;
						continue;
					}
					goto IL_02b5;
				case 13:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Maininterface.CMainActivityPerformance)(this)).ActID));
					goto IL_0383;
				case 11:
					if (((Cfg.Maininterface.CMainActivityPerformance)(this)).Priority != 0)
					{
						num = 24;
						continue;
					}
					goto IL_04bb;
				case 6:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Maininterface.CMainActivityPerformance)(this)).StoryLogicId))));
					goto IL_04c6;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Maininterface.CMainActivityPerformance)(this)).BitSet));
					goto IL_0081;
				case 10:
					if (((Cfg.Maininterface.CMainActivityPerformance)(this)).BitSet != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0081;
				case 20:
					if (((Cfg.Maininterface.CMainActivityPerformance)(this)).StoryLogicId != 0)
					{
						num = 6;
						continue;
					}
					goto IL_04c6;
				case 2:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Maininterface.CMainActivityPerformance)(this)).PerformanceID))));
					goto IL_043a;
				case 25:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Maininterface.CMainActivityPerformance)(this)).IPID));
					goto IL_02c0;
				case 3:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Maininterface.CMainActivityPerformance)(this)).AvatarGuideIcon))));
					goto IL_02b5;
				case 8:
					num2 += 2;
					goto IL_0097;
				default:
					{
						num2 = 0;
						if (((Cfg.Maininterface.CMainActivityPerformance)(this)).ID != 0)
						{
							num = 9;
							continue;
						}
						goto IL_029f;
					}
					IL_0383:
					num = 18;
					continue;
					IL_0424:
					num = 20;
					continue;
					IL_0081:
					num = 11;
					continue;
					IL_04c6:
					num = 14;
					continue;
					IL_02b5:
					num = 17;
					continue;
					IL_0097:
					num = 10;
					continue;
					IL_0158:
					num = 22;
					continue;
					IL_02c0:
					num = 7;
					continue;
					IL_04bb:
					num = 0;
					continue;
					IL_029f:
					num = 15;
					continue;
					IL_0294:
					num = 23;
					continue;
					IL_043a:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CMainActivityPerformance other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_725_default;
			__obf_state_725_8:
				((Cfg.Maininterface.CMainActivityPerformance)(this)).AvatarGuideIcon = (string)(((Cfg.Maininterface.CMainActivityPerformance)(other)).AvatarGuideIcon);
				goto IL_01a9;
			__obf_state_725_0:
				if (((Cfg.Maininterface.CMainActivityPerformance)(other)).AvatarTransitionLogicID != 0)
				{
					goto __obf_state_725_22;
				}
				goto IL_0364;
			__obf_state_725_1:
				if (((Cfg.Maininterface.CMainActivityPerformance)(other)).AvatarGuideIcon.Length != 0)
				{
					goto __obf_state_725_8;
				}
				goto IL_01a9;
			__obf_state_725_default:
				if (((Cfg.Maininterface.CMainActivityPerformance)(other)).ID != 0)
				{
					goto __obf_state_725_21;
				}
				goto IL_0292;
			__obf_state_725_2:
				((Cfg.Maininterface.CMainActivityPerformance)(this)).RepelPersonalPerform = ((((Cfg.Maininterface.CMainActivityPerformance)(other)).RepelPersonalPerform ? ((byte)1) : ((byte)0))) != 0;
				goto IL_027c;
			__obf_state_725_17:
				if (((Cfg.Maininterface.CMainActivityPerformance)(other)).Priority != 0)
				{
					goto __obf_state_725_12;
				}
				goto IL_02d2;
			__obf_state_725_11:
				((Cfg.Maininterface.CMainActivityPerformance)(this)).PerformanceID = (((Cfg.Maininterface.CMainActivityPerformance)(other)).PerformanceID);
				goto IL_02c7;
			__obf_state_725_16:
				((Cfg.Maininterface.CMainActivityPerformance)(this)).AvatarPerformLogicID = (((Cfg.Maininterface.CMainActivityPerformance)(other)).AvatarPerformLogicID);
				goto IL_0210;
			__obf_state_725_12:
				((Cfg.Maininterface.CMainActivityPerformance)(this)).Priority = (((Cfg.Maininterface.CMainActivityPerformance)(other)).Priority);
				goto IL_02d2;
			__obf_state_725_21:
				((Cfg.Maininterface.CMainActivityPerformance)(this)).ID = (((Cfg.Maininterface.CMainActivityPerformance)(other)).ID);
				goto IL_0292;
			__obf_state_725_4:
				if (((Cfg.Maininterface.CMainActivityPerformance)(other)).ActID != 0)
				{
					goto __obf_state_725_9;
				}
				goto IL_0310;
			__obf_state_725_6:
				if (((Cfg.Maininterface.CMainActivityPerformance)(other)).PerformanceID != 0)
				{
					goto __obf_state_725_11;
				}
				goto IL_02c7;
			__obf_state_725_20:
				if (((Cfg.Maininterface.CMainActivityPerformance)(other)).RepelPersonalPerform)
				{
					goto __obf_state_725_2;
				}
				goto IL_027c;
			__obf_state_725_5:
				((Cfg.Maininterface.CMainActivityPerformance)(this)).IPID = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Maininterface.CMainActivityPerformance)(other)).IPID);
				goto IL_0147;
			__obf_state_725_24:
				((Cfg.Maininterface.CMainActivityPerformance)(this)).BitSet = (((Cfg.Maininterface.CMainActivityPerformance)(other)).BitSet);
				goto IL_00a4;
			__obf_state_725_14:
				if (((Cfg.Maininterface.CMainActivityPerformance)(other)).IPID != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_725_5;
				}
				goto IL_0147;
			__obf_state_725_10:
				((Cfg.Maininterface.CMainActivityPerformance)(this)).StoryLogicId = (((Cfg.Maininterface.CMainActivityPerformance)(other)).StoryLogicId);
				goto IL_0333;
			__obf_state_725_23:
				if (((Cfg.Maininterface.CMainActivityPerformance)(other)).StoryLogicId != 0)
				{
					goto __obf_state_725_10;
				}
				goto IL_0333;
			__obf_state_725_13:
				((Cfg.Maininterface.CMainActivityPerformance)(this)).RepelIdlePerform = ((((Cfg.Maininterface.CMainActivityPerformance)(other)).RepelIdlePerform ? ((byte)1) : ((byte)0))) != 0;
				goto IL_019e;
			__obf_state_725_22:
				((Cfg.Maininterface.CMainActivityPerformance)(this)).AvatarTransitionLogicID = (((Cfg.Maininterface.CMainActivityPerformance)(other)).AvatarTransitionLogicID);
				goto IL_0364;
			__obf_state_725_9:
				((Cfg.Maininterface.CMainActivityPerformance)(this)).ActID = (((Cfg.Maininterface.CMainActivityPerformance)(other)).ActID);
				goto IL_0310;
			__obf_state_725_19:
				if (((Cfg.Maininterface.CMainActivityPerformance)(other)).AvatarPerformLogicID != 0)
				{
					goto __obf_state_725_16;
				}
				goto IL_0210;
			__obf_state_725_3:
				if (((Cfg.Maininterface.CMainActivityPerformance)(other)).RepelIdlePerform)
				{
					goto __obf_state_725_13;
				}
				goto IL_019e;
			__obf_state_725_15:
				if (((Cfg.Maininterface.CMainActivityPerformance)(other)).BitSet != 0)
				{
					goto __obf_state_725_24;
				}
				goto IL_00a4;
			__obf_state_725_18:
				{
					((RepeatedField<Cfg.Maininterface.CMainPerformJudgeBaseItem>)(judgeList_)).Add((IEnumerable<Cfg.Maininterface.CMainPerformJudgeBaseItem>)(other.judgeList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_027c:
				goto __obf_state_725_15;
			IL_019e:
				goto __obf_state_725_20;
			IL_0364:
				goto __obf_state_725_23;
			IL_0333:
				goto __obf_state_725_1;
			IL_0292:
				goto __obf_state_725_4;
			IL_00a4:
				goto __obf_state_725_17;
			IL_0147:
				goto __obf_state_725_3;
			IL_0310:
				goto __obf_state_725_14;
			IL_0210:
				goto __obf_state_725_0;
			IL_02c7:
				goto __obf_state_725_19;
			IL_01a9:
				goto __obf_state_725_18;
			IL_02d2:
				goto __obf_state_725_6;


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
				int num = 8;
				while (true)
				{
					switch (num)
					{
					case 28:
						num = ((num2 > (uint)ExprUtility.Add((-1630708005), (1630708093))) ? 27 : 15);
						continue;
					case 11:
						if (num2 != (uint)(88))
						{
							goto IL_0483;
						}
						num = 16;
						continue;
					case 2:
						num = ((num2 != (uint)64) ? 18 : 30);
						continue;
					case 24:
						if (num2 != (uint)106)
						{
							goto IL_0483;
						}
						num = 1;
						continue;
					case 6:
						num = ((num2 == (uint)56) ? 17 : 2);
						continue;
					case 1:
						((RepeatedField<Cfg.Maininterface.CMainPerformJudgeBaseItem>)(judgeList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Maininterface.CMainPerformJudgeBaseItem>)(_repeated_judgeList_codec));
						break;
					case 19:
						((Cfg.Maininterface.CMainActivityPerformance)(this)).BitSet = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 22:
						((Cfg.Maininterface.CMainActivityPerformance)(this)).ActID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 26:
						((Cfg.Maininterface.CMainActivityPerformance)(this)).AvatarTransitionLogicID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						num = ((num2 != (uint)8) ? 12 : 0);
						continue;
					case 8:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 9;
							continue;
						}
						return;
					case 25:
						((Cfg.Maininterface.CMainActivityPerformance)(this)).AvatarPerformLogicID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 23:
						((Cfg.Maininterface.CMainActivityPerformance)(this)).RepelIdlePerform = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 13:
						num = ((num2 <= (uint)72) ? 6 : 28);
						continue;
					case 15:
						num = ((num2 != (uint)80) ? 11 : 26);
						continue;
					case 14:
						if (num2 == (uint)(24))
						{
							num = 10;
							continue;
						}
						goto IL_0483;
					case 12:
						num = ((num2 == (uint)16) ? 22 : 14);
						continue;
					case 0:
						((Cfg.Maininterface.CMainActivityPerformance)(this)).ID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 > (uint)(2107430259 ^ 0x7D9CD543)) ? 13 : 3);
						continue;
					case 17:
						((Cfg.Maininterface.CMainActivityPerformance)(this)).Priority = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 21:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 30:
						((Cfg.Maininterface.CMainActivityPerformance)(this)).PerformanceID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 20:
						((Cfg.Maininterface.CMainActivityPerformance)(this)).RepelPersonalPerform = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 31:
						num = ((num2 != (uint)32) ? 29 : 23);
						continue;
					case 3:
						num = ((num2 > (uint)(24)) ? 31 : 4);
						continue;
					case 27:
						num = ((num2 != (uint)98) ? 24 : 7);
						continue;
					case 5:
						if (num2 != (uint)ExprUtility.Xor((2107430259), (2107430211)))
						{
							goto IL_0483;
						}
						num = 19;
						continue;
					case 10:
						((Cfg.Maininterface.CMainActivityPerformance)(this)).IPID = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 29:
						num = ((num2 == (uint)(40)) ? 20 : 5);
						continue;
					case 7:
						((Cfg.Maininterface.CMainActivityPerformance)(this)).AvatarGuideIcon = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 16:
						((Cfg.Maininterface.CMainActivityPerformance)(this)).StoryLogicId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 18:
						{
							if (num2 == (uint)72)
							{
								num = 25;
								continue;
							}
							goto IL_0483;
						}
						IL_0483:
						num = 21;
						continue;
					}
					break;
				}
			}
		}
	}
}
