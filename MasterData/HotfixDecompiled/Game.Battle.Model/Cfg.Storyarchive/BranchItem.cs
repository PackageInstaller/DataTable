namespace Cfg.Storyarchive
{
	public sealed class BranchItem : IMessage<BranchItem>, IMessage, IEquatable<BranchItem>, IDeepCloneable<BranchItem>, IBufferMessage
	{
		private static readonly MessageParser<BranchItem> _parser = new MessageParser<BranchItem>(() => new BranchItem());

		private UnknownFieldSet _unknownFields;

		public const int BranchIDFieldNumber = 1;

		private int branchID_;

		public const int NodeIDFieldNumber = 2;

		private static readonly FieldCodec<int> _repeated_nodeID_codec = FieldCodec.ForInt32(((uint)18));

		private readonly RepeatedField<int> nodeID_ = new RepeatedField<int>();

		public const int NodeTitleFieldNumber = 3;

		private int nodeTitle_;

		public const int IconFieldNumber = 4;

		private string icon_ = "";

		public const int SubtitleFieldNumber = 5;

		private int subtitle_;

		public const int IpIdsFieldNumber = 6;

		private static readonly FieldCodec<global::Cfg.IpCharacter.IPCharacterEnum> _repeated_ipIds_codec = FieldCodec.ForEnum(((uint)(2107430259 ^ 0x7D9CD543)), (Func<Cfg.IpCharacter.IPCharacterEnum, int>)((Func<global::Cfg.IpCharacter.IPCharacterEnum, int>)((global::Cfg.IpCharacter.IPCharacterEnum x) => (int)x)), (Func<int, Cfg.IpCharacter.IPCharacterEnum>)((Func<int, global::Cfg.IpCharacter.IPCharacterEnum>)((int x) => (global::Cfg.IpCharacter.IPCharacterEnum)x)));

		private readonly RepeatedField<global::Cfg.IpCharacter.IPCharacterEnum> ipIds_ = new RepeatedField<global::Cfg.IpCharacter.IPCharacterEnum>();

		public const int StoryTitleFieldNumber = 7;

		private int storyTitle_;

		public const int StoryDesFieldNumber = 8;

		private int storyDes_;

		public const int LockedTitleFieldNumber = 9;

		private int lockedTitle_;

		public const int LockedTextFieldNumber = 10;

		private int lockedText_;

		[DebuggerNonUserCode]
		public static MessageParser<BranchItem> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgStoryarchiveReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Storyarchive.BranchItem.Descriptor;

		[DebuggerNonUserCode]
		public int BranchID
		{
			get
			{
				return branchID_;
			}
			set
			{
				branchID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> NodeID => nodeID_;

		[DebuggerNonUserCode]
		public int NodeTitle
		{
			get
			{
				return nodeTitle_;
			}
			set
			{
				nodeTitle_ = value;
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
		public int Subtitle
		{
			get
			{
				return subtitle_;
			}
			set
			{
				subtitle_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<global::Cfg.IpCharacter.IPCharacterEnum> IpIds => ipIds_;

		[DebuggerNonUserCode]
		public int StoryTitle
		{
			get
			{
				return storyTitle_;
			}
			set
			{
				storyTitle_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int StoryDes
		{
			get
			{
				return storyDes_;
			}
			set
			{
				storyDes_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int LockedTitle
		{
			get
			{
				return lockedTitle_;
			}
			set
			{
				lockedTitle_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int LockedText
		{
			get
			{
				return lockedText_;
			}
			set
			{
				lockedText_ = value;
			}
		}

		[DebuggerNonUserCode]
		public BranchItem()
		{
		}

		[DebuggerNonUserCode]
		public BranchItem(BranchItem other)
			: this()
		{
			branchID_ = other.branchID_;
			nodeID_ = ((RepeatedField<int>)(other.nodeID_)).Clone();
			nodeTitle_ = other.nodeTitle_;
			icon_ = other.icon_;
			subtitle_ = other.subtitle_;
			ipIds_ = ((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(other.ipIds_)).Clone();
			storyTitle_ = other.storyTitle_;
			storyDes_ = other.storyDes_;
			lockedTitle_ = other.lockedTitle_;
			lockedText_ = other.lockedText_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public BranchItem Clone()
		{
			return new BranchItem(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Storyarchive.BranchItem)(this)).Equals((Cfg.Storyarchive.BranchItem)(other as BranchItem));
		}

		[DebuggerNonUserCode]
		public bool Equals(BranchItem other)
		{
			int num = ((other == null) ? 14 : 9);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((((Cfg.Storyarchive.BranchItem)(this)).LockedTitle != ((Cfg.Storyarchive.BranchItem)(other)).LockedTitle) ? 17 : 21);
					break;
				case 0:
					num = ((((Cfg.Storyarchive.BranchItem)(this)).BranchID != ((Cfg.Storyarchive.BranchItem)(other)).BranchID) ? 19 : 5);
					break;
				case 1:
					return (byte)(0) != 0;
				case 19:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 22:
					num = ((((Cfg.Storyarchive.BranchItem)(this)).StoryDes == ((Cfg.Storyarchive.BranchItem)(other)).StoryDes) ? 2 : 12);
					break;
				case 16:
					num = ((((Cfg.Storyarchive.BranchItem)(this)).NodeTitle == ((Cfg.Storyarchive.BranchItem)(other)).NodeTitle) ? 18 : 1);
					break;
				default:
					return (byte)(0) != 0;
				case 9:
					num = ((other == this) ? 10 : 0);
					break;
				case 21:
					num = ((((Cfg.Storyarchive.BranchItem)(this)).LockedText != ((Cfg.Storyarchive.BranchItem)(other)).LockedText) ? 7 : 3);
					break;
				case 10:
					return (byte)(1) != 0;
				case 23:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					return (byte)(0) != 0;
				case 13:
					num = ((((Cfg.Storyarchive.BranchItem)(this)).StoryTitle != ((Cfg.Storyarchive.BranchItem)(other)).StoryTitle) ? 4 : 22);
					break;
				case 15:
					return (byte)(0) != 0;
				case 17:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 18:
					num = ((((Cfg.Storyarchive.BranchItem)(this)).Icon != ((Cfg.Storyarchive.BranchItem)(other)).Icon) ? 11 : 20);
					break;
				case 6:
					num = ((!((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(ipIds_)).Equals((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(other.ipIds_))) ? 23 : 13);
					break;
				case 5:
					num = ((!((RepeatedField<int>)(nodeID_)).Equals((RepeatedField<int>)(other.nodeID_))) ? 8 : 16);
					break;
				case 4:
					return (byte)(0) != 0;
				case 7:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 20:
					num = ((((Cfg.Storyarchive.BranchItem)(this)).Subtitle != ((Cfg.Storyarchive.BranchItem)(other)).Subtitle) ? 15 : 6);
					break;
				case 12:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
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
				case 17:
					num2 ^= ipIds_.GetHashCode();
					if (((Cfg.Storyarchive.BranchItem)(this)).StoryTitle != 0)
					{
						num = 10;
						continue;
					}
					goto IL_027b;
				case 2:
					num2 ^= nodeID_.GetHashCode();
					if (((Cfg.Storyarchive.BranchItem)(this)).NodeTitle != 0)
					{
						num = 15;
						continue;
					}
					goto IL_01b3;
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.Storyarchive.BranchItem)(this)).Subtitle.GetHashCode()));
					goto IL_0059;
				case 13:
					num2 ^= ((Cfg.Storyarchive.BranchItem)(this)).Icon.GetHashCode();
					goto IL_008c;
				case 5:
					num2 ^= ((Cfg.Storyarchive.BranchItem)(this)).StoryDes.GetHashCode();
					goto IL_01a8;
				case 14:
					if (((Cfg.Storyarchive.BranchItem)(this)).Icon.Length != 0)
					{
						num = 13;
						continue;
					}
					goto IL_008c;
				case 8:
					if (((Cfg.Storyarchive.BranchItem)(this)).StoryDes != 0)
					{
						num = 5;
						continue;
					}
					goto IL_01a8;
				case 6:
					if (((Cfg.Storyarchive.BranchItem)(this)).LockedTitle != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00a2;
				case 16:
					if (_unknownFields != null)
					{
						num = 11;
						continue;
					}
					break;
				case 12:
					num2 ^= ((Cfg.Storyarchive.BranchItem)(this)).LockedText.GetHashCode();
					goto IL_01d0;
				case 3:
					if (((Cfg.Storyarchive.BranchItem)(this)).Subtitle != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0059;
				case 4:
					num2 ^= ((Cfg.Storyarchive.BranchItem)(this)).BranchID.GetHashCode();
					goto IL_01f3;
				case 11:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((Cfg.Storyarchive.BranchItem)(this)).BranchID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_01f3;
				case 9:
					if (((Cfg.Storyarchive.BranchItem)(this)).LockedText != 0)
					{
						num = 12;
						continue;
					}
					goto IL_01d0;
				case 10:
					num2 ^= ((Cfg.Storyarchive.BranchItem)(this)).StoryTitle.GetHashCode();
					goto IL_027b;
				case 7:
					num2 = ExprUtility.Xor((num2), (((Cfg.Storyarchive.BranchItem)(this)).LockedTitle.GetHashCode()));
					goto IL_00a2;
				case 15:
					{
						num2 ^= ((Cfg.Storyarchive.BranchItem)(this)).NodeTitle.GetHashCode();
						goto IL_01b3;
					}
					IL_008c:
					num = 3;
					continue;
					IL_01f3:
					num = 2;
					continue;
					IL_0059:
					num = 17;
					continue;
					IL_01d0:
					num = 16;
					continue;
					IL_027b:
					num = 8;
					continue;
					IL_00a2:
					num = 9;
					continue;
					IL_01b3:
					num = 14;
					continue;
					IL_01a8:
					num = 6;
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
						goto __obf_state_422_default;
			__obf_state_422_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Storyarchive.BranchItem)(this)).LockedTitle));
				goto IL_00e8;
			__obf_state_422_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Storyarchive.BranchItem)(this)).Subtitle));
				goto IL_0229;
			__obf_state_422_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Storyarchive.BranchItem)(this)).Icon));
				goto IL_02a1;
			__obf_state_422_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Storyarchive.BranchItem)(this)).StoryDes));
				goto IL_0315;
			__obf_state_422_9:
				if (((Cfg.Storyarchive.BranchItem)(this)).Subtitle != 0)
				{
					goto __obf_state_422_1;
				}
				goto IL_0229;
			__obf_state_422_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Storyarchive.BranchItem)(this)).BranchID));
				goto IL_026e;
			__obf_state_422_17:
				if (((Cfg.Storyarchive.BranchItem)(this)).Icon.Length != 0)
				{
					goto __obf_state_422_12;
				}
				goto IL_02a1;
			__obf_state_422_10:
				if (((Cfg.Storyarchive.BranchItem)(this)).StoryDes != 0)
				{
					goto __obf_state_422_2;
				}
				goto IL_0315;
			__obf_state_422_11:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_422_4:
				if (((Cfg.Storyarchive.BranchItem)(this)).LockedText != 0)
				{
					goto __obf_state_422_13;
				}
				goto IL_02b7;
			__obf_state_422_6:
				((RepeatedField<int>)(nodeID_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_nodeID_codec));
				if (((Cfg.Storyarchive.BranchItem)(this)).NodeTitle != 0)
				{
					goto __obf_state_422_15;
				}
				goto IL_032b;
			__obf_state_422_default:
				if (((Cfg.Storyarchive.BranchItem)(this)).BranchID != 0)
				{
					goto __obf_state_422_16;
				}
				goto IL_026e;
			__obf_state_422_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Storyarchive.BranchItem)(this)).NodeTitle));
				goto IL_032b;
			__obf_state_422_5:
				((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(ipIds_)).WriteTo(ref output, (FieldCodec<Cfg.IpCharacter.IPCharacterEnum>)(_repeated_ipIds_codec));
				if (((Cfg.Storyarchive.BranchItem)(this)).StoryTitle != 0)
				{
					goto __obf_state_422_0;
				}
				goto IL_0340;
			__obf_state_422_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Storyarchive.BranchItem)(this)).LockedText));
				goto IL_02b7;
			__obf_state_422_7:
				if (((Cfg.Storyarchive.BranchItem)(this)).LockedTitle != 0)
				{
					goto __obf_state_422_3;
				}
				goto IL_00e8;
			__obf_state_422_14:
				if (_unknownFields != null)
				{
					goto __obf_state_422_11;
				}
				return;
			__obf_state_422_0:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Storyarchive.BranchItem)(this)).StoryTitle));
					goto IL_0340;
				}
			IL_00e8:
				goto __obf_state_422_4;
			IL_0315:
				goto __obf_state_422_7;
			IL_0340:
				goto __obf_state_422_10;
			IL_02a1:
				goto __obf_state_422_9;
			IL_032b:
				goto __obf_state_422_17;
			IL_02b7:
				goto __obf_state_422_14;
			IL_0229:
				goto __obf_state_422_5;
			IL_026e:
				goto __obf_state_422_6;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 8;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 17:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 7:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Storyarchive.BranchItem)(this)).BranchID))));
					goto IL_02ef;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Storyarchive.BranchItem)(this)).StoryTitle));
					goto IL_0299;
				case 10:
					num2 += ((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(ipIds_)).CalculateSize((FieldCodec<Cfg.IpCharacter.IPCharacterEnum>)(_repeated_ipIds_codec));
					if (((Cfg.Storyarchive.BranchItem)(this)).StoryTitle != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0299;
				case 15:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Storyarchive.BranchItem)(this)).LockedText))));
					goto IL_0257;
				case 14:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Storyarchive.BranchItem)(this)).Subtitle))));
					goto IL_01b5;
				case 9:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Storyarchive.BranchItem)(this)).StoryDes));
					goto IL_0314;
				case 3:
					if (((Cfg.Storyarchive.BranchItem)(this)).LockedTitle != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0262;
				case 4:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Storyarchive.BranchItem)(this)).LockedTitle))));
					goto IL_0262;
				case 13:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Storyarchive.BranchItem)(this)).Icon));
					goto IL_0163;
				case 6:
					if (((Cfg.Storyarchive.BranchItem)(this)).StoryDes != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0314;
				case 5:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 0:
					num2 += ((RepeatedField<int>)(nodeID_)).CalculateSize((FieldCodec<int>)(_repeated_nodeID_codec));
					if (((Cfg.Storyarchive.BranchItem)(this)).NodeTitle != 0)
					{
						num = 12;
						continue;
					}
					goto IL_02af;
				case 11:
					if (((Cfg.Storyarchive.BranchItem)(this)).Icon.Length != 0)
					{
						num = 13;
						continue;
					}
					goto IL_0163;
				case 2:
					if (((Cfg.Storyarchive.BranchItem)(this)).LockedText != 0)
					{
						num = 15;
						continue;
					}
					goto IL_0257;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Storyarchive.BranchItem)(this)).BranchID != 0)
					{
						num = 7;
						continue;
					}
					goto IL_02ef;
				case 16:
					if (((Cfg.Storyarchive.BranchItem)(this)).Subtitle != 0)
					{
						num = 14;
						continue;
					}
					goto IL_01b5;
				case 12:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Storyarchive.BranchItem)(this)).NodeTitle));
						goto IL_02af;
					}
					IL_0257:
					num = 17;
					continue;
					IL_0299:
					num = 6;
					continue;
					IL_02af:
					num = 11;
					continue;
					IL_0163:
					num = 16;
					continue;
					IL_02ef:
					num = 0;
					continue;
					IL_0262:
					num = 2;
					continue;
					IL_0314:
					num = 3;
					continue;
					IL_01b5:
					num = 10;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(BranchItem other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_423_default;
			__obf_state_423_8:
				if (((Cfg.Storyarchive.BranchItem)(other)).LockedTitle != 0)
				{
					goto __obf_state_423_5;
				}
				goto IL_006c;
			__obf_state_423_9:
				if (((Cfg.Storyarchive.BranchItem)(other)).StoryDes != 0)
				{
					goto __obf_state_423_1;
				}
				goto IL_0146;
			__obf_state_423_1:
				((Cfg.Storyarchive.BranchItem)(this)).StoryDes = (((Cfg.Storyarchive.BranchItem)(other)).StoryDes);
				goto IL_0146;
			__obf_state_423_5:
				((Cfg.Storyarchive.BranchItem)(this)).LockedTitle = (((Cfg.Storyarchive.BranchItem)(other)).LockedTitle);
				goto IL_006c;
			__obf_state_423_2:
				((RepeatedField<int>)(nodeID_)).Add((IEnumerable<int>)(other.nodeID_));
				if (((Cfg.Storyarchive.BranchItem)(other)).NodeTitle != 0)
				{
					goto __obf_state_423_10;
				}
				goto IL_018f;
			__obf_state_423_3:
				((Cfg.Storyarchive.BranchItem)(this)).Subtitle = (((Cfg.Storyarchive.BranchItem)(other)).Subtitle);
				goto IL_0294;
			__obf_state_423_12:
				((Cfg.Storyarchive.BranchItem)(this)).LockedText = (((Cfg.Storyarchive.BranchItem)(other)).LockedText);
				goto IL_015c;
			__obf_state_423_default:
				if (((Cfg.Storyarchive.BranchItem)(other)).BranchID != 0)
				{
					goto __obf_state_423_6;
				}
				goto IL_0184;
			__obf_state_423_14:
				((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(ipIds_)).Add((IEnumerable<Cfg.IpCharacter.IPCharacterEnum>)(other.ipIds_));
				if (((Cfg.Storyarchive.BranchItem)(other)).StoryTitle != 0)
				{
					goto __obf_state_423_7;
				}
				goto IL_0281;
			__obf_state_423_11:
				if (((Cfg.Storyarchive.BranchItem)(other)).LockedText != 0)
				{
					goto __obf_state_423_12;
				}
				goto IL_015c;
			__obf_state_423_4:
				if (((Cfg.Storyarchive.BranchItem)(other)).Subtitle != 0)
				{
					goto __obf_state_423_3;
				}
				goto IL_0294;
			__obf_state_423_0:
				if (((Cfg.Storyarchive.BranchItem)(other)).Icon.Length != 0)
				{
					goto __obf_state_423_16;
				}
				goto IL_0151;
			__obf_state_423_10:
				((Cfg.Storyarchive.BranchItem)(this)).NodeTitle = (((Cfg.Storyarchive.BranchItem)(other)).NodeTitle);
				goto IL_018f;
			__obf_state_423_6:
				((Cfg.Storyarchive.BranchItem)(this)).BranchID = (((Cfg.Storyarchive.BranchItem)(other)).BranchID);
				goto IL_0184;
			__obf_state_423_16:
				((Cfg.Storyarchive.BranchItem)(this)).Icon = (string)(((Cfg.Storyarchive.BranchItem)(other)).Icon);
				goto IL_0151;
			__obf_state_423_7:
				((Cfg.Storyarchive.BranchItem)(this)).StoryTitle = (((Cfg.Storyarchive.BranchItem)(other)).StoryTitle);
				goto IL_0281;
			__obf_state_423_15:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0151:
				goto __obf_state_423_4;
			IL_006c:
				goto __obf_state_423_11;
			IL_0281:
				goto __obf_state_423_9;
			IL_0146:
				goto __obf_state_423_8;
			IL_0184:
				goto __obf_state_423_2;
			IL_015c:
				goto __obf_state_423_15;
			IL_0294:
				goto __obf_state_423_14;
			IL_018f:
				goto __obf_state_423_0;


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
					case 15:
						if (num2 != (uint)80)
						{
							goto IL_02ec;
						}
						num = 19;
						continue;
					case 7:
						num = ((num2 != (uint)34) ? 22 : 13);
						continue;
					case 0:
						num = ((num2 == (uint)64) ? 8 : 20);
						continue;
					case 14:
						((Cfg.Storyarchive.BranchItem)(this)).StoryTitle = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 <= (uint)(40)) ? 1 : 5);
						continue;
					case 6:
						if (num2 != (uint)(2107430259 ^ 0x7D9CD543))
						{
							num = 16;
							continue;
						}
						goto IL_027e;
					case 18:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 26:
						((RepeatedField<Cfg.IpCharacter.IPCharacterEnum>)(ipIds_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.IpCharacter.IPCharacterEnum>)(_repeated_ipIds_codec));
						break;
					case 19:
						((Cfg.Storyarchive.BranchItem)(this)).LockedText = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						if (num2 != (uint)18)
						{
							goto IL_02ec;
						}
						goto IL_0344;
					case 25:
						num = ((num2 == (uint)(24)) ? 10 : 7);
						continue;
					case 4:
						((Cfg.Storyarchive.BranchItem)(this)).BranchID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 12:
						if (num2 != (uint)16)
						{
							num = 3;
							continue;
						}
						goto IL_0344;
					case 8:
						((Cfg.Storyarchive.BranchItem)(this)).StoryDes = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						num = ((num2 > (uint)18) ? 25 : 9);
						continue;
					case 11:
						((Cfg.Storyarchive.BranchItem)(this)).LockedTitle = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 20:
						num = ((num2 == (uint)72) ? 11 : 15);
						continue;
					case 21:
						((RepeatedField<int>)(nodeID_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_nodeID_codec));
						break;
					case 2:
						((Cfg.Storyarchive.BranchItem)(this)).Subtitle = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 24:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 17;
						continue;
					case 16:
						if (num2 != (uint)(50))
						{
							num = 23;
							continue;
						}
						goto IL_027e;
					case 13:
						((Cfg.Storyarchive.BranchItem)(this)).Icon = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 10:
						((Cfg.Storyarchive.BranchItem)(this)).NodeTitle = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						num = ((num2 != (uint)8) ? 12 : 4);
						continue;
					case 5:
						num = ((num2 <= (uint)56) ? 6 : 0);
						continue;
					case 23:
						if (num2 == (uint)56)
						{
							num = 14;
							continue;
						}
						goto IL_02ec;
					case 22:
						{
							if (num2 != (uint)(40))
							{
								goto IL_02ec;
							}
							num = 2;
							continue;
						}
						IL_0344:
						num = 21;
						continue;
						IL_027e:
						num = 26;
						continue;
						IL_02ec:
						num = 18;
						continue;
					}
					break;
				}
			}
		}
	}
}
