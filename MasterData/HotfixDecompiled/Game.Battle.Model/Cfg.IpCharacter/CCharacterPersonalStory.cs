namespace Cfg.IpCharacter
{
	public sealed class CCharacterPersonalStory : IMessage<CCharacterPersonalStory>, IMessage, IEquatable<CCharacterPersonalStory>, IDeepCloneable<CCharacterPersonalStory>, IBufferMessage
	{
		private static readonly MessageParser<CCharacterPersonalStory> _parser = new MessageParser<CCharacterPersonalStory>(() => new CCharacterPersonalStory());

		private UnknownFieldSet _unknownFields;

		public const int IDFieldNumber = 1;

		private int iD_;

		public const int StoryIDFieldNumber = 2;

		private int storyID_;

		public const int IPIDFieldNumber = 3;

		private IPCharacterEnum iPID_;

		public const int TaskIDFieldNumber = 4;

		private int taskID_;

		public const int AvatarPerformIDFieldNumber = 5;

		private int avatarPerformID_;

		public const int AvatarGuideIconFieldNumber = 6;

		private string avatarGuideIcon_ = "";

		public const int TaskIDsFieldNumber = 7;

		private static readonly FieldCodec<int> _repeated_taskIDs_codec = FieldCodec.ForInt32(((uint)(58)));

		private readonly RepeatedField<int> taskIDs_ = new RepeatedField<int>();

		public const int SequenceFieldNumber = 8;

		private int sequence_;

		public const int AvatarTransitionLogicIDFieldNumber = 9;

		private int avatarTransitionLogicID_;

		[DebuggerNonUserCode]
		public static MessageParser<CCharacterPersonalStory> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgIpCharacterReflection.Descriptor)).MessageTypes[5];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.IpCharacter.CCharacterPersonalStory.Descriptor;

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
		public int StoryID
		{
			get
			{
				return storyID_;
			}
			set
			{
				storyID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public IPCharacterEnum IPID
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
		public int AvatarPerformID
		{
			get
			{
				return avatarPerformID_;
			}
			set
			{
				avatarPerformID_ = value;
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
		public RepeatedField<int> TaskIDs => taskIDs_;

		[DebuggerNonUserCode]
		public int Sequence
		{
			get
			{
				return sequence_;
			}
			set
			{
				sequence_ = value;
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
		public CCharacterPersonalStory()
		{
		}

		[DebuggerNonUserCode]
		public CCharacterPersonalStory(CCharacterPersonalStory other)
			: this()
		{
			iD_ = other.iD_;
			storyID_ = other.storyID_;
			iPID_ = other.iPID_;
			taskID_ = other.taskID_;
			avatarPerformID_ = other.avatarPerformID_;
			avatarGuideIcon_ = other.avatarGuideIcon_;
			taskIDs_ = ((RepeatedField<int>)(other.taskIDs_)).Clone();
			sequence_ = other.sequence_;
			avatarTransitionLogicID_ = other.avatarTransitionLogicID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CCharacterPersonalStory Clone()
		{
			return new CCharacterPersonalStory(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.IpCharacter.CCharacterPersonalStory)(this)).Equals((Cfg.IpCharacter.CCharacterPersonalStory)(other as CCharacterPersonalStory));
		}

		[DebuggerNonUserCode]
		public bool Equals(CCharacterPersonalStory other)
		{
			int num = ((other == null) ? 8 : 11);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((((Cfg.IpCharacter.CCharacterPersonalStory)(this)).AvatarPerformID != ((Cfg.IpCharacter.CCharacterPersonalStory)(other)).AvatarPerformID) ? 1 : 18);
					break;
				case 12:
					num = ((!((RepeatedField<int>)(taskIDs_)).Equals((RepeatedField<int>)(other.taskIDs_))) ? 21 : 9);
					break;
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((((Cfg.IpCharacter.CCharacterPersonalStory)(this)).TaskID != ((Cfg.IpCharacter.CCharacterPersonalStory)(other)).TaskID) ? 5 : 3);
					break;
				case 15:
					num = ((((Cfg.IpCharacter.CCharacterPersonalStory)(this)).StoryID == ((Cfg.IpCharacter.CCharacterPersonalStory)(other)).StoryID) ? 19 : 16);
					break;
				case 18:
					num = ((((Cfg.IpCharacter.CCharacterPersonalStory)(this)).AvatarGuideIcon != ((Cfg.IpCharacter.CCharacterPersonalStory)(other)).AvatarGuideIcon) ? 4 : 12);
					break;
				case 14:
					return (byte)(1) != 0;
				case 16:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = ((((Cfg.IpCharacter.CCharacterPersonalStory)(this)).AvatarTransitionLogicID != ((Cfg.IpCharacter.CCharacterPersonalStory)(other)).AvatarTransitionLogicID) ? 10 : 17);
					break;
				case 11:
					num = ((other == this) ? 14 : 0);
					break;
				case 0:
					num = ((((Cfg.IpCharacter.CCharacterPersonalStory)(this)).ID != ((Cfg.IpCharacter.CCharacterPersonalStory)(other)).ID) ? 7 : 15);
					break;
				case 21:
					return (byte)(0) != 0;
				case 9:
					num = ((((Cfg.IpCharacter.CCharacterPersonalStory)(this)).Sequence == ((Cfg.IpCharacter.CCharacterPersonalStory)(other)).Sequence) ? 6 : 20);
					break;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 7:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 20:
					return (byte)(0) != 0;
				case 5:
					return (byte)(0) != 0;
				case 19:
					num = ((((Cfg.IpCharacter.CCharacterPersonalStory)(this)).IPID != ((Cfg.IpCharacter.CCharacterPersonalStory)(other)).IPID) ? 13 : 2);
					break;
				case 17:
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
				case 12:
					num2 ^= taskIDs_.GetHashCode();
					if (((Cfg.IpCharacter.CCharacterPersonalStory)(this)).Sequence != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0097;
				case 17:
					num2 ^= ((Cfg.IpCharacter.CCharacterPersonalStory)(this)).AvatarTransitionLogicID.GetHashCode();
					goto IL_00ad;
				case 9:
					num2 ^= ((Cfg.IpCharacter.CCharacterPersonalStory)(this)).IPID.GetHashCode();
					goto IL_0247;
				case 15:
					if (((Cfg.IpCharacter.CCharacterPersonalStory)(this)).AvatarTransitionLogicID != 0)
					{
						num = 17;
						continue;
					}
					goto IL_00ad;
				case 6:
					num2 = ExprUtility.Xor((num2), (((Cfg.IpCharacter.CCharacterPersonalStory)(this)).ID.GetHashCode()));
					goto IL_0081;
				case 14:
					if (((Cfg.IpCharacter.CCharacterPersonalStory)(this)).IPID != IPCharacterEnum.None)
					{
						num = 9;
						continue;
					}
					goto IL_0247;
				default:
					num2 = 1;
					if (((Cfg.IpCharacter.CCharacterPersonalStory)(this)).ID != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0081;
				case 13:
					if (((Cfg.IpCharacter.CCharacterPersonalStory)(this)).StoryID != 0)
					{
						num = 10;
						continue;
					}
					goto IL_02d9;
				case 10:
					num2 ^= ((Cfg.IpCharacter.CCharacterPersonalStory)(this)).StoryID.GetHashCode();
					goto IL_02d9;
				case 11:
					num2 = ExprUtility.Xor((num2), (((Cfg.IpCharacter.CCharacterPersonalStory)(this)).AvatarPerformID.GetHashCode()));
					goto IL_008c;
				case 4:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 8:
					num2 ^= ((Cfg.IpCharacter.CCharacterPersonalStory)(this)).AvatarGuideIcon.GetHashCode();
					goto IL_00a2;
				case 5:
					if (((Cfg.IpCharacter.CCharacterPersonalStory)(this)).AvatarGuideIcon.Length != 0)
					{
						num = 8;
						continue;
					}
					goto IL_00a2;
				case 1:
					if (((Cfg.IpCharacter.CCharacterPersonalStory)(this)).TaskID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00fc;
				case 2:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 16:
					if (((Cfg.IpCharacter.CCharacterPersonalStory)(this)).AvatarPerformID != 0)
					{
						num = 11;
						continue;
					}
					goto IL_008c;
				case 0:
					num2 ^= ((Cfg.IpCharacter.CCharacterPersonalStory)(this)).TaskID.GetHashCode();
					goto IL_00fc;
				case 3:
					{
						num2 = ExprUtility.Xor((num2), (((Cfg.IpCharacter.CCharacterPersonalStory)(this)).Sequence.GetHashCode()));
						goto IL_0097;
					}
					IL_0097:
					num = 15;
					continue;
					IL_00fc:
					num = 16;
					continue;
					IL_0247:
					num = 1;
					continue;
					IL_00a2:
					num = 12;
					continue;
					IL_008c:
					num = 5;
					continue;
					IL_02d9:
					num = 14;
					continue;
					IL_00ad:
					num = 2;
					continue;
					IL_0081:
					num = 13;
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
			int num = 7;
			while (true)
			{
				switch (num)
				{
				case 13:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					return;
				case 11:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.IpCharacter.CCharacterPersonalStory)(this)).AvatarPerformID));
					goto IL_025a;
				case 5:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.IpCharacter.CCharacterPersonalStory)(this)).ID));
					goto IL_01c0;
				case 4:
					if (((Cfg.IpCharacter.CCharacterPersonalStory)(this)).AvatarPerformID != 0)
					{
						num = 11;
						continue;
					}
					goto IL_025a;
				case 16:
					if (((Cfg.IpCharacter.CCharacterPersonalStory)(this)).StoryID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0137;
				case 12:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.IpCharacter.CCharacterPersonalStory)(this)).Sequence));
					goto IL_0059;
				case 14:
					if (((Cfg.IpCharacter.CCharacterPersonalStory)(this)).TaskID != 0)
					{
						num = 17;
						continue;
					}
					goto IL_0079;
				case 1:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.IpCharacter.CCharacterPersonalStory)(this)).IPID));
					goto IL_01cb;
				case 2:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 8:
					if (((Cfg.IpCharacter.CCharacterPersonalStory)(this)).IPID != IPCharacterEnum.None)
					{
						num = 1;
						continue;
					}
					goto IL_01cb;
				case 0:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.IpCharacter.CCharacterPersonalStory)(this)).StoryID));
					goto IL_0137;
				case 10:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(50))));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.IpCharacter.CCharacterPersonalStory)(this)).AvatarGuideIcon));
					goto IL_0270;
				case 6:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.IpCharacter.CCharacterPersonalStory)(this)).AvatarTransitionLogicID));
					break;
				case 3:
					((RepeatedField<int>)(taskIDs_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_taskIDs_codec));
					if (((Cfg.IpCharacter.CCharacterPersonalStory)(this)).Sequence != 0)
					{
						num = 12;
						continue;
					}
					goto IL_0059;
				case 15:
					if (((Cfg.IpCharacter.CCharacterPersonalStory)(this)).AvatarTransitionLogicID != 0)
					{
						num = 6;
						continue;
					}
					break;
				case 9:
					if (((Cfg.IpCharacter.CCharacterPersonalStory)(this)).AvatarGuideIcon.Length != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0270;
				case 17:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.IpCharacter.CCharacterPersonalStory)(this)).TaskID));
					goto IL_0079;
				default:
					{
						if (((Cfg.IpCharacter.CCharacterPersonalStory)(this)).ID != 0)
						{
							num = 5;
							continue;
						}
						goto IL_01c0;
					}
					IL_0137:
					num = 8;
					continue;
					IL_0270:
					num = 3;
					continue;
					IL_01c0:
					num = 16;
					continue;
					IL_01cb:
					num = 14;
					continue;
					IL_0079:
					num = 4;
					continue;
					IL_0059:
					num = 15;
					continue;
					IL_025a:
					num = 9;
					continue;
				}
				num = 13;
			}
		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.IpCharacter.CCharacterPersonalStory)(this)).StoryID))));
					goto IL_01a6;
				case 4:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.IpCharacter.CCharacterPersonalStory)(this)).ID));
					goto IL_02d1;
				case 14:
					if (((Cfg.IpCharacter.CCharacterPersonalStory)(this)).IPID != IPCharacterEnum.None)
					{
						num = 11;
						continue;
					}
					goto IL_039d;
				case 3:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 11:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.IpCharacter.CCharacterPersonalStory)(this)).IPID))));
					goto IL_039d;
				case 17:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.IpCharacter.CCharacterPersonalStory)(this)).Sequence))));
					goto IL_00a1;
				case 7:
					if (((Cfg.IpCharacter.CCharacterPersonalStory)(this)).AvatarTransitionLogicID != 0)
					{
						num = 9;
						continue;
					}
					goto IL_008b;
				case 10:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((Cfg.IpCharacter.CCharacterPersonalStory)(this)).AvatarGuideIcon));
					goto IL_01b1;
				case 15:
					if (((Cfg.IpCharacter.CCharacterPersonalStory)(this)).AvatarGuideIcon.Length != 0)
					{
						num = 10;
						continue;
					}
					goto IL_01b1;
				case 16:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.IpCharacter.CCharacterPersonalStory)(this)).TaskID))));
					goto IL_0200;
				case 9:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.IpCharacter.CCharacterPersonalStory)(this)).AvatarTransitionLogicID))));
					goto IL_008b;
				case 8:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.IpCharacter.CCharacterPersonalStory)(this)).AvatarPerformID))));
					goto IL_034c;
				case 2:
					if (((Cfg.IpCharacter.CCharacterPersonalStory)(this)).AvatarPerformID != 0)
					{
						num = 8;
						continue;
					}
					goto IL_034c;
				case 6:
					num2 = ExprUtility.Add((num2), (((RepeatedField<int>)(taskIDs_)).CalculateSize((FieldCodec<int>)(_repeated_taskIDs_codec))));
					if (((Cfg.IpCharacter.CCharacterPersonalStory)(this)).Sequence != 0)
					{
						num = 17;
						continue;
					}
					goto IL_00a1;
				case 12:
					if (((Cfg.IpCharacter.CCharacterPersonalStory)(this)).TaskID != 0)
					{
						num = 16;
						continue;
					}
					goto IL_0200;
				case 13:
					if (((Cfg.IpCharacter.CCharacterPersonalStory)(this)).StoryID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_01a6;
				default:
					{
						num2 = 0;
						if (((Cfg.IpCharacter.CCharacterPersonalStory)(this)).ID != 0)
						{
							num = 5;
							continue;
						}
						goto IL_02d1;
					}
					IL_01a6:
					num = 14;
					continue;
					IL_039d:
					num = 12;
					continue;
					IL_034c:
					num = 15;
					continue;
					IL_0200:
					num = 2;
					continue;
					IL_02d1:
					num = 13;
					continue;
					IL_01b1:
					num = 6;
					continue;
					IL_008b:
					num = 3;
					continue;
					IL_00a1:
					num = 7;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CCharacterPersonalStory other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_814_default;
			__obf_state_814_2:
				if (((Cfg.IpCharacter.CCharacterPersonalStory)(other)).AvatarTransitionLogicID != 0)
				{
					goto __obf_state_814_6;
				}
				goto IL_0249;
			__obf_state_814_13:
				if (((Cfg.IpCharacter.CCharacterPersonalStory)(other)).TaskID != 0)
				{
					goto __obf_state_814_10;
				}
				goto IL_01a5;
			__obf_state_814_3:
				((Cfg.IpCharacter.CCharacterPersonalStory)(this)).ID = (((Cfg.IpCharacter.CCharacterPersonalStory)(other)).ID);
				goto IL_0077;
			__obf_state_814_14:
				if (((Cfg.IpCharacter.CCharacterPersonalStory)(other)).AvatarPerformID != 0)
				{
					goto __obf_state_814_7;
				}
				goto IL_007f;
			__obf_state_814_1:
				if (((Cfg.IpCharacter.CCharacterPersonalStory)(other)).AvatarGuideIcon.Length != 0)
				{
					goto __obf_state_814_15;
				}
				goto IL_012e;
			__obf_state_814_15:
				((Cfg.IpCharacter.CCharacterPersonalStory)(this)).AvatarGuideIcon = (string)(((Cfg.IpCharacter.CCharacterPersonalStory)(other)).AvatarGuideIcon);
				goto IL_012e;
			__obf_state_814_10:
				((Cfg.IpCharacter.CCharacterPersonalStory)(this)).TaskID = (((Cfg.IpCharacter.CCharacterPersonalStory)(other)).TaskID);
				goto IL_01a5;
			__obf_state_814_8:
				((RepeatedField<int>)(taskIDs_)).Add((IEnumerable<int>)(other.taskIDs_));
				if (((Cfg.IpCharacter.CCharacterPersonalStory)(other)).Sequence != 0)
				{
					goto __obf_state_814_11;
				}
				goto IL_00d1;
			__obf_state_814_9:
				((Cfg.IpCharacter.CCharacterPersonalStory)(this)).IPID = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.IpCharacter.CCharacterPersonalStory)(other)).IPID);
				goto IL_006f;
			__obf_state_814_6:
				((Cfg.IpCharacter.CCharacterPersonalStory)(this)).AvatarTransitionLogicID = (((Cfg.IpCharacter.CCharacterPersonalStory)(other)).AvatarTransitionLogicID);
				goto IL_0249;
			__obf_state_814_0:
				((Cfg.IpCharacter.CCharacterPersonalStory)(this)).StoryID = (((Cfg.IpCharacter.CCharacterPersonalStory)(other)).StoryID);
				goto IL_00b4;
			__obf_state_814_7:
				((Cfg.IpCharacter.CCharacterPersonalStory)(this)).AvatarPerformID = (((Cfg.IpCharacter.CCharacterPersonalStory)(other)).AvatarPerformID);
				goto IL_007f;
			__obf_state_814_16:
				if (((Cfg.IpCharacter.CCharacterPersonalStory)(other)).IPID != IPCharacterEnum.None)
				{
					goto __obf_state_814_9;
				}
				goto IL_006f;
			__obf_state_814_4:
				if (((Cfg.IpCharacter.CCharacterPersonalStory)(other)).StoryID != 0)
				{
					goto __obf_state_814_0;
				}
				goto IL_00b4;
			__obf_state_814_default:
				if (((Cfg.IpCharacter.CCharacterPersonalStory)(other)).ID != 0)
				{
					goto __obf_state_814_3;
				}
				goto IL_0077;
			__obf_state_814_11:
				((Cfg.IpCharacter.CCharacterPersonalStory)(this)).Sequence = (((Cfg.IpCharacter.CCharacterPersonalStory)(other)).Sequence);
				goto IL_00d1;
			__obf_state_814_12:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0077:
				goto __obf_state_814_4;
			IL_00b4:
				goto __obf_state_814_16;
			IL_006f:
				goto __obf_state_814_13;
			IL_0249:
				goto __obf_state_814_12;
			IL_00d1:
				goto __obf_state_814_2;
			IL_01a5:
				goto __obf_state_814_14;
			IL_012e:
				goto __obf_state_814_8;
			IL_007f:
				goto __obf_state_814_1;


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
				int num = 23;
				while (true)
				{
					switch (num)
					{
					case 12:
						num = ((num2 > (uint)56) ? 4 : 9);
						continue;
					case 13:
						((Cfg.IpCharacter.CCharacterPersonalStory)(this)).ID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						((Cfg.IpCharacter.CCharacterPersonalStory)(this)).AvatarGuideIcon = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 14:
						num = ((num2 == (uint)ExprUtility.Xor((-1461353317), (-1461353341))) ? 2 : 6);
						continue;
					case 2:
						((Cfg.IpCharacter.CCharacterPersonalStory)(this)).IPID = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 21:
						if (num2 == (uint)72)
						{
							num = 10;
							continue;
						}
						goto IL_027f;
					case 18:
						((Cfg.IpCharacter.CCharacterPersonalStory)(this)).Sequence = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 7:
						if (num2 != (uint)16)
						{
							goto IL_027f;
						}
						num = 1;
						continue;
					default:
						num = ((num2 > (uint)ExprUtility.Add((878968331), (-878968291))) ? 12 : 11);
						continue;
					case 9:
						num = ((num2 != (uint)(50)) ? 20 : 3);
						continue;
					case 1:
						((Cfg.IpCharacter.CCharacterPersonalStory)(this)).StoryID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 20:
						if (num2 == (uint)56)
						{
							goto IL_023b;
						}
						goto IL_027f;
					case 23:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 4:
						if (num2 != (uint)(58))
						{
							num = 19;
							continue;
						}
						goto IL_023b;
					case 11:
						num = ((num2 > (uint)16) ? 14 : 5);
						continue;
					case 22:
						if (num2 == (uint)(40))
						{
							num = 16;
							continue;
						}
						goto IL_027f;
					case 10:
						((Cfg.IpCharacter.CCharacterPersonalStory)(this)).AvatarTransitionLogicID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						num = ((num2 == (uint)32) ? 17 : 22);
						continue;
					case 15:
						((RepeatedField<int>)(taskIDs_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_taskIDs_codec));
						break;
					case 16:
						((Cfg.IpCharacter.CCharacterPersonalStory)(this)).AvatarPerformID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 17:
						((Cfg.IpCharacter.CCharacterPersonalStory)(this)).TaskID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						num = ((num2 == (uint)8) ? 13 : 7);
						continue;
					case 19:
						{
							num = ((num2 != (uint)64) ? 21 : 18);
							continue;
						}
						IL_027f:
						num = 8;
						continue;
						IL_023b:
						num = 15;
						continue;
					}
					break;
				}
			}
		}
	}
}
