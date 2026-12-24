namespace Cfg.IpCharacter
{
	public sealed class CIPCharacter : IMessage<CIPCharacter>, IMessage, IEquatable<CIPCharacter>, IDeepCloneable<CIPCharacter>, IBufferMessage
	{
		private static readonly MessageParser<CIPCharacter> _parser = new MessageParser<CIPCharacter>(() => new CIPCharacter());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private IPCharacterEnum id_;

		public const int NameFieldNumber = 2;

		private string name_ = "";

		public const int CharacterNatureFieldNumber = 3;

		private CharacterNature characterNature_;

		public const int IconFieldNumber = 4;

		private string icon_ = "";

		public const int IllustrationFieldNumber = 5;

		private string illustration_ = "";

		public const int IllustrationFullFieldNumber = 6;

		private string illustrationFull_ = "";

		public const int LeaderStatuFieldNumber = 7;

		private int leaderStatu_;

		public const int AppearanceListFieldNumber = 8;

		private static readonly FieldCodec<int> _repeated_appearanceList_codec = FieldCodec.ForInt32(((uint)66));

		private readonly RepeatedField<int> appearanceList_ = new RepeatedField<int>();

		public const int VTypeIDListFieldNumber = 9;

		private static readonly FieldCodec<int> _repeated_vTypeIDList_codec = FieldCodec.ForInt32(((uint)(0x21E7AF9D ^ 568831959)));

		private readonly RepeatedField<int> vTypeIDList_ = new RepeatedField<int>();

		public const int ChessIDFieldNumber = 10;

		private int chessID_;

		public const int CharacterModuleTypeFieldNumber = 11;

		private ECharacterModuleType characterModuleType_;

		public const int InteractionHostWeightFieldNumber = 12;

		private int interactionHostWeight_;

		public const int InteractionGuestWeightFieldNumber = 13;

		private int interactionGuestWeight_;

		public const int RPTextIDFieldNumber = 14;

		private int rPTextID_;

		public const int PhoneIDFieldNumber = 15;

		private int phoneID_;

		[DebuggerNonUserCode]
		public static MessageParser<CIPCharacter> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgIpCharacterReflection.Descriptor)).MessageTypes[16];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.IpCharacter.CIPCharacter.Descriptor;

		[DebuggerNonUserCode]
		public IPCharacterEnum Id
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
		public CharacterNature CharacterNature
		{
			get
			{
				return characterNature_;
			}
			set
			{
				characterNature_ = value;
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
		public string Illustration
		{
			get
			{
				return illustration_;
			}
			set
			{
				illustration_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string IllustrationFull
		{
			get
			{
				return illustrationFull_;
			}
			set
			{
				illustrationFull_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int LeaderStatu
		{
			get
			{
				return leaderStatu_;
			}
			set
			{
				leaderStatu_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> AppearanceList => appearanceList_;

		[DebuggerNonUserCode]
		public RepeatedField<int> VTypeIDList => vTypeIDList_;

		[DebuggerNonUserCode]
		public int ChessID
		{
			get
			{
				return chessID_;
			}
			set
			{
				chessID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ECharacterModuleType CharacterModuleType
		{
			get
			{
				return characterModuleType_;
			}
			set
			{
				characterModuleType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int InteractionHostWeight
		{
			get
			{
				return interactionHostWeight_;
			}
			set
			{
				interactionHostWeight_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int InteractionGuestWeight
		{
			get
			{
				return interactionGuestWeight_;
			}
			set
			{
				interactionGuestWeight_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RPTextID
		{
			get
			{
				return rPTextID_;
			}
			set
			{
				rPTextID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int PhoneID
		{
			get
			{
				return phoneID_;
			}
			set
			{
				phoneID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CIPCharacter()
		{
		}

		[DebuggerNonUserCode]
		public CIPCharacter(CIPCharacter other)
			: this()
		{
			id_ = other.id_;
			name_ = other.name_;
			characterNature_ = other.characterNature_;
			icon_ = other.icon_;
			illustration_ = other.illustration_;
			illustrationFull_ = other.illustrationFull_;
			leaderStatu_ = other.leaderStatu_;
			appearanceList_ = ((RepeatedField<int>)(other.appearanceList_)).Clone();
			vTypeIDList_ = ((RepeatedField<int>)(other.vTypeIDList_)).Clone();
			chessID_ = other.chessID_;
			characterModuleType_ = other.characterModuleType_;
			interactionHostWeight_ = other.interactionHostWeight_;
			interactionGuestWeight_ = other.interactionGuestWeight_;
			rPTextID_ = other.rPTextID_;
			phoneID_ = other.phoneID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CIPCharacter Clone()
		{
			return new CIPCharacter(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.IpCharacter.CIPCharacter)(this)).Equals((Cfg.IpCharacter.CIPCharacter)(other as CIPCharacter));
		}

		[DebuggerNonUserCode]
		public bool Equals(CIPCharacter other)
		{
			int num = ((other == null) ? 11 : 5);
			while (true)
			{
				switch (num)
				{
				case 6:
					return (byte)(0) != 0;
				case 25:
					num = ((((Cfg.IpCharacter.CIPCharacter)(this)).ChessID == ((Cfg.IpCharacter.CIPCharacter)(other)).ChessID) ? 13 : 30);
					break;
				case 18:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((((Cfg.IpCharacter.CIPCharacter)(this)).Illustration != ((Cfg.IpCharacter.CIPCharacter)(other)).Illustration) ? 24 : 20);
					break;
				case 0:
					return (byte)(0) != 0;
				case 21:
					num = (((RepeatedField<int>)(vTypeIDList_)).Equals((RepeatedField<int>)(other.vTypeIDList_)) ? 25 : 4);
					break;
				case 2:
					num = ((((Cfg.IpCharacter.CIPCharacter)(this)).Icon != ((Cfg.IpCharacter.CIPCharacter)(other)).Icon) ? 27 : 1);
					break;
				case 8:
					num = ((((Cfg.IpCharacter.CIPCharacter)(this)).CharacterNature != ((Cfg.IpCharacter.CIPCharacter)(other)).CharacterNature) ? 32 : 2);
					break;
				case 5:
					num = ((other != this) ? 7 : 29);
					break;
				case 31:
					num = ((((Cfg.IpCharacter.CIPCharacter)(this)).InteractionGuestWeight != ((Cfg.IpCharacter.CIPCharacter)(other)).InteractionGuestWeight) ? 15 : 9);
					break;
				case 30:
					return (byte)(0) != 0;
				case 28:
					num = ((((Cfg.IpCharacter.CIPCharacter)(this)).LeaderStatu == ((Cfg.IpCharacter.CIPCharacter)(other)).LeaderStatu) ? 17 : 3);
					break;
				case 9:
					num = ((((Cfg.IpCharacter.CIPCharacter)(this)).RPTextID == ((Cfg.IpCharacter.CIPCharacter)(other)).RPTextID) ? 26 : 6);
					break;
				case 19:
					num = ((!(((Cfg.IpCharacter.CIPCharacter)(this)).Name != ((Cfg.IpCharacter.CIPCharacter)(other)).Name)) ? 8 : 16);
					break;
				case 4:
					return (byte)(0) != 0;
				case 3:
					return (byte)(0) != 0;
				case 13:
					num = ((((Cfg.IpCharacter.CIPCharacter)(this)).CharacterModuleType != ((Cfg.IpCharacter.CIPCharacter)(other)).CharacterModuleType) ? 18 : 23);
					break;
				case 7:
					num = ((((Cfg.IpCharacter.CIPCharacter)(this)).Id != ((Cfg.IpCharacter.CIPCharacter)(other)).Id) ? 22 : 19);
					break;
				case 27:
					return (byte)(0) != 0;
				case 24:
					return (byte)(0) != 0;
				case 26:
					num = ((((Cfg.IpCharacter.CIPCharacter)(this)).PhoneID == ((Cfg.IpCharacter.CIPCharacter)(other)).PhoneID) ? 14 : 33);
					break;
				case 23:
					num = ((((Cfg.IpCharacter.CIPCharacter)(this)).InteractionHostWeight == ((Cfg.IpCharacter.CIPCharacter)(other)).InteractionHostWeight) ? 31 : 0);
					break;
				case 15:
					return (byte)(0) != 0;
				case 32:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 29:
					return (byte)(1) != 0;
				default:
					return (byte)(0) != 0;
				case 20:
					num = ((((Cfg.IpCharacter.CIPCharacter)(this)).IllustrationFull != ((Cfg.IpCharacter.CIPCharacter)(other)).IllustrationFull) ? 10 : 28);
					break;
				case 16:
					return (byte)(0) != 0;
				case 12:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					return (byte)(0) != 0;
				case 17:
					num = (((RepeatedField<int>)(appearanceList_)).Equals((RepeatedField<int>)(other.appearanceList_)) ? 21 : 12);
					break;
				case 22:
					return (byte)(0) != 0;
				case 33:
					return (byte)(0) != 0;
				case 14:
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
				case 8:
					if (((Cfg.IpCharacter.CIPCharacter)(this)).Icon.Length != 0)
					{
						num = 25;
						continue;
					}
					goto IL_01d3;
				case 13:
					if (((Cfg.IpCharacter.CIPCharacter)(this)).InteractionHostWeight != 0)
					{
						num = 12;
						continue;
					}
					goto IL_02d3;
				case 1:
					if (((Cfg.IpCharacter.CIPCharacter)(this)).IllustrationFull.Length != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0383;
				case 6:
					num2 = ExprUtility.Xor((num2), (((Cfg.IpCharacter.CIPCharacter)(this)).Name.GetHashCode()));
					goto IL_02af;
				case 22:
					if (((Cfg.IpCharacter.CIPCharacter)(this)).InteractionGuestWeight != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0175;
				case 24:
					if (_unknownFields != null)
					{
						num = 15;
						continue;
					}
					break;
				case 12:
					num2 = ExprUtility.Xor((num2), (((Cfg.IpCharacter.CIPCharacter)(this)).InteractionHostWeight.GetHashCode()));
					goto IL_02d3;
				case 18:
					num2 ^= appearanceList_.GetHashCode();
					num2 ^= vTypeIDList_.GetHashCode();
					if (((Cfg.IpCharacter.CIPCharacter)(this)).ChessID != 0)
					{
						num = 27;
						continue;
					}
					goto IL_049a;
				case 7:
					if (((Cfg.IpCharacter.CIPCharacter)(this)).LeaderStatu != 0)
					{
						num = 2;
						continue;
					}
					goto IL_042b;
				case 27:
					num2 ^= ((Cfg.IpCharacter.CIPCharacter)(this)).ChessID.GetHashCode();
					goto IL_049a;
				case 26:
					if (((Cfg.IpCharacter.CIPCharacter)(this)).PhoneID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0218;
				case 25:
					num2 ^= ((Cfg.IpCharacter.CIPCharacter)(this)).Icon.GetHashCode();
					goto IL_01d3;
				case 5:
					num2 ^= ((Cfg.IpCharacter.CIPCharacter)(this)).InteractionGuestWeight.GetHashCode();
					goto IL_0175;
				default:
					num2 = 1;
					if (((Cfg.IpCharacter.CIPCharacter)(this)).Id != IPCharacterEnum.None)
					{
						num = 0;
						continue;
					}
					goto IL_048e;
				case 15:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 4:
					num2 ^= ((Cfg.IpCharacter.CIPCharacter)(this)).PhoneID.GetHashCode();
					goto IL_0218;
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.IpCharacter.CIPCharacter)(this)).Id.GetHashCode()));
					goto IL_048e;
				case 9:
					num2 ^= ((Cfg.IpCharacter.CIPCharacter)(this)).RPTextID.GetHashCode();
					goto IL_01df;
				case 19:
					if (((Cfg.IpCharacter.CIPCharacter)(this)).RPTextID != 0)
					{
						num = 9;
						continue;
					}
					goto IL_01df;
				case 16:
					if (((Cfg.IpCharacter.CIPCharacter)(this)).Illustration.Length != 0)
					{
						num = 11;
						continue;
					}
					goto IL_02eb;
				case 10:
					if (((Cfg.IpCharacter.CIPCharacter)(this)).Name.Length != 0)
					{
						num = 6;
						continue;
					}
					goto IL_02af;
				case 17:
					if (((Cfg.IpCharacter.CIPCharacter)(this)).CharacterModuleType != ECharacterModuleType.Story)
					{
						num = 20;
						continue;
					}
					goto IL_02c7;
				case 20:
					num2 = ExprUtility.Xor((num2), (((Cfg.IpCharacter.CIPCharacter)(this)).CharacterModuleType.GetHashCode()));
					goto IL_02c7;
				case 3:
					num2 ^= ((Cfg.IpCharacter.CIPCharacter)(this)).IllustrationFull.GetHashCode();
					goto IL_0383;
				case 23:
					num2 ^= ((Cfg.IpCharacter.CIPCharacter)(this)).CharacterNature.GetHashCode();
					goto IL_0126;
				case 14:
					if (((Cfg.IpCharacter.CIPCharacter)(this)).CharacterNature != CharacterNature.NtCom)
					{
						num = 23;
						continue;
					}
					goto IL_0126;
				case 11:
					num2 = ExprUtility.Xor((num2), (((Cfg.IpCharacter.CIPCharacter)(this)).Illustration.GetHashCode()));
					goto IL_02eb;
				case 2:
					{
						num2 ^= ((Cfg.IpCharacter.CIPCharacter)(this)).LeaderStatu.GetHashCode();
						goto IL_042b;
					}
					IL_0126:
					num = 8;
					continue;
					IL_02d3:
					num = 22;
					continue;
					IL_02c7:
					num = 13;
					continue;
					IL_0175:
					num = 19;
					continue;
					IL_02eb:
					num = 1;
					continue;
					IL_02af:
					num = 14;
					continue;
					IL_01df:
					num = 26;
					continue;
					IL_048e:
					num = 10;
					continue;
					IL_0218:
					num = 24;
					continue;
					IL_0383:
					num = 7;
					continue;
					IL_042b:
					num = 18;
					continue;
					IL_049a:
					num = 17;
					continue;
					IL_01d3:
					num = 16;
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
						goto __obf_state_834_default;
			__obf_state_834_25:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.IpCharacter.CIPCharacter)(this)).CharacterNature));
				goto IL_049c;
			__obf_state_834_20:
				if (_unknownFields != null)
				{
					goto __obf_state_834_1;
				}
				return;
			__obf_state_834_24:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.IpCharacter.CIPCharacter)(this)).Id));
				goto IL_0182;
			__obf_state_834_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-1630708005), (1630708093)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.IpCharacter.CIPCharacter)(this)).CharacterModuleType));
				goto IL_01a7;
			__obf_state_834_default:
				if (((Cfg.IpCharacter.CIPCharacter)(this)).Id != IPCharacterEnum.None)
				{
					goto __obf_state_834_24;
				}
				goto IL_0182;
			__obf_state_834_23:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)104)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.IpCharacter.CIPCharacter)(this)).InteractionGuestWeight));
				goto IL_044c;
			__obf_state_834_17:
				if (((Cfg.IpCharacter.CIPCharacter)(this)).CharacterNature != CharacterNature.NtCom)
				{
					goto __obf_state_834_25;
				}
				goto IL_049c;
			__obf_state_834_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_834_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((537900291), (537900387)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.IpCharacter.CIPCharacter)(this)).InteractionHostWeight));
				goto IL_02d8;
			__obf_state_834_7:
				if (((Cfg.IpCharacter.CIPCharacter)(this)).Icon.Length != 0)
				{
					goto __obf_state_834_5;
				}
				goto IL_01f3;
			__obf_state_834_2:
				if (((Cfg.IpCharacter.CIPCharacter)(this)).Name.Length != 0)
				{
					goto __obf_state_834_27;
				}
				goto IL_0303;
			__obf_state_834_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(42))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.IpCharacter.CIPCharacter)(this)).Illustration));
				goto IL_00e1;
			__obf_state_834_14:
				if (((Cfg.IpCharacter.CIPCharacter)(this)).LeaderStatu != 0)
				{
					goto __obf_state_834_18;
				}
				goto IL_00d6;
			__obf_state_834_8:
				if (((Cfg.IpCharacter.CIPCharacter)(this)).InteractionHostWeight != 0)
				{
					goto __obf_state_834_16;
				}
				goto IL_02d8;
			__obf_state_834_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(112))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.IpCharacter.CIPCharacter)(this)).RPTextID));
				goto IL_01e8;
			__obf_state_834_27:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.IpCharacter.CIPCharacter)(this)).Name));
				goto IL_0303;
			__obf_state_834_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(120))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.IpCharacter.CIPCharacter)(this)).PhoneID));
				goto IL_0213;
			__obf_state_834_15:
				if (((Cfg.IpCharacter.CIPCharacter)(this)).InteractionGuestWeight != 0)
				{
					goto __obf_state_834_23;
				}
				goto IL_044c;
			__obf_state_834_10:
				((RepeatedField<int>)(appearanceList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_appearanceList_codec));
				((RepeatedField<int>)(vTypeIDList_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_vTypeIDList_codec));
				if (((Cfg.IpCharacter.CIPCharacter)(this)).ChessID != 0)
				{
					goto __obf_state_834_26;
				}
				goto IL_0351;
			__obf_state_834_9:
				if (((Cfg.IpCharacter.CIPCharacter)(this)).CharacterModuleType != ECharacterModuleType.Story)
				{
					goto __obf_state_834_3;
				}
				goto IL_01a7;
			__obf_state_834_26:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.IpCharacter.CIPCharacter)(this)).ChessID));
				goto IL_0351;
			__obf_state_834_13:
				if (((Cfg.IpCharacter.CIPCharacter)(this)).IllustrationFull.Length != 0)
				{
					goto __obf_state_834_0;
				}
				goto IL_011f;
			__obf_state_834_6:
				if (((Cfg.IpCharacter.CIPCharacter)(this)).Illustration.Length != 0)
				{
					goto __obf_state_834_11;
				}
				goto IL_00e1;
			__obf_state_834_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((204414885), (71198922)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.IpCharacter.CIPCharacter)(this)).IllustrationFull));
				goto IL_011f;
			__obf_state_834_18:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.IpCharacter.CIPCharacter)(this)).LeaderStatu));
				goto IL_00d6;
			__obf_state_834_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.IpCharacter.CIPCharacter)(this)).Icon));
				goto IL_01f3;
			__obf_state_834_19:
				if (((Cfg.IpCharacter.CIPCharacter)(this)).RPTextID != 0)
				{
					goto __obf_state_834_12;
				}
				goto IL_01e8;
			__obf_state_834_22:
				{
					if (((Cfg.IpCharacter.CIPCharacter)(this)).PhoneID != 0)
					{
						goto __obf_state_834_4;
					}
					goto IL_0213;
				}
			IL_049c:
				goto __obf_state_834_7;
			IL_044c:
				goto __obf_state_834_19;
			IL_011f:
				goto __obf_state_834_14;
			IL_0351:
				goto __obf_state_834_9;
			IL_0213:
				goto __obf_state_834_20;
			IL_01e8:
				goto __obf_state_834_22;
			IL_01a7:
				goto __obf_state_834_8;
			IL_00d6:
				goto __obf_state_834_10;
			IL_00e1:
				goto __obf_state_834_13;
			IL_0182:
				goto __obf_state_834_2;
			IL_0303:
				goto __obf_state_834_17;
			IL_01f3:
				goto __obf_state_834_6;
			IL_02d8:
				goto __obf_state_834_15;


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
				case 10:
					num2 += ((RepeatedField<int>)(appearanceList_)).CalculateSize((FieldCodec<int>)(_repeated_appearanceList_codec));
					num2 = ExprUtility.Add((num2), (((RepeatedField<int>)(vTypeIDList_)).CalculateSize((FieldCodec<int>)(_repeated_vTypeIDList_codec))));
					if (((Cfg.IpCharacter.CIPCharacter)(this)).ChessID != 0)
					{
						num = 9;
						continue;
					}
					goto IL_03d4;
				case 24:
					if (((Cfg.IpCharacter.CIPCharacter)(this)).IllustrationFull.Length != 0)
					{
						num = 26;
						continue;
					}
					goto IL_04c5;
				case 6:
					if (((Cfg.IpCharacter.CIPCharacter)(this)).Icon.Length != 0)
					{
						num = 8;
						continue;
					}
					goto IL_04ba;
				case 27:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.IpCharacter.CIPCharacter)(this)).RPTextID))))));
					goto IL_05a3;
				case 4:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 11:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.IpCharacter.CIPCharacter)(this)).InteractionHostWeight));
					goto IL_028e;
				case 15:
					if (_unknownFields != null)
					{
						num = 4;
						continue;
					}
					break;
				case 21:
					if (((Cfg.IpCharacter.CIPCharacter)(this)).CharacterNature != CharacterNature.NtCom)
					{
						num = 19;
						continue;
					}
					goto IL_035e;
				case 9:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.IpCharacter.CIPCharacter)(this)).ChessID));
					goto IL_03d4;
				case 25:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.IpCharacter.CIPCharacter)(this)).InteractionGuestWeight))))));
					goto IL_02c4;
				case 22:
					if (((Cfg.IpCharacter.CIPCharacter)(this)).CharacterModuleType != ECharacterModuleType.Story)
					{
						num = 12;
						continue;
					}
					goto IL_008c;
				case 13:
					if (((Cfg.IpCharacter.CIPCharacter)(this)).RPTextID != 0)
					{
						num = 27;
						continue;
					}
					goto IL_05a3;
				case 20:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.IpCharacter.CIPCharacter)(this)).PhoneID))))));
					goto IL_02e1;
				case 7:
					if (((Cfg.IpCharacter.CIPCharacter)(this)).Name.Length != 0)
					{
						num = 2;
						continue;
					}
					goto IL_01ee;
				case 16:
					if (((Cfg.IpCharacter.CIPCharacter)(this)).InteractionGuestWeight != 0)
					{
						num = 25;
						continue;
					}
					goto IL_02c4;
				case 14:
					if (((Cfg.IpCharacter.CIPCharacter)(this)).Illustration.Length != 0)
					{
						num = 23;
						continue;
					}
					goto IL_0081;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.IpCharacter.CIPCharacter)(this)).Id));
					goto IL_0283;
				case 17:
					if (((Cfg.IpCharacter.CIPCharacter)(this)).LeaderStatu != 0)
					{
						num = 18;
						continue;
					}
					goto IL_0369;
				case 5:
					if (((Cfg.IpCharacter.CIPCharacter)(this)).InteractionHostWeight != 0)
					{
						num = 11;
						continue;
					}
					goto IL_028e;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.IpCharacter.CIPCharacter)(this)).Name));
					goto IL_01ee;
				case 1:
					if (((Cfg.IpCharacter.CIPCharacter)(this)).PhoneID != 0)
					{
						num = 20;
						continue;
					}
					goto IL_02e1;
				case 26:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((Cfg.IpCharacter.CIPCharacter)(this)).IllustrationFull));
					goto IL_04c5;
				case 8:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((Cfg.IpCharacter.CIPCharacter)(this)).Icon))))));
					goto IL_04ba;
				case 12:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.IpCharacter.CIPCharacter)(this)).CharacterModuleType));
					goto IL_008c;
				case 18:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.IpCharacter.CIPCharacter)(this)).LeaderStatu))));
					goto IL_0369;
				case 19:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.IpCharacter.CIPCharacter)(this)).CharacterNature))));
					goto IL_035e;
				case 23:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.IpCharacter.CIPCharacter)(this)).Illustration));
					goto IL_0081;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (((Cfg.IpCharacter.CIPCharacter)(this)).Id != IPCharacterEnum.None)
						{
							num = 0;
							continue;
						}
						goto IL_0283;
					}
					IL_028e:
					num = 16;
					continue;
					IL_0369:
					num = 10;
					continue;
					IL_0283:
					num = 7;
					continue;
					IL_05a3:
					num = 1;
					continue;
					IL_0081:
					num = 24;
					continue;
					IL_01ee:
					num = 21;
					continue;
					IL_02e1:
					num = 15;
					continue;
					IL_04ba:
					num = 14;
					continue;
					IL_008c:
					num = 5;
					continue;
					IL_02c4:
					num = 13;
					continue;
					IL_03d4:
					num = 22;
					continue;
					IL_035e:
					num = 6;
					continue;
					IL_04c5:
					num = 17;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CIPCharacter other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_835_default;
			__obf_state_835_26:
				((Cfg.IpCharacter.CIPCharacter)(this)).IllustrationFull = (string)(((Cfg.IpCharacter.CIPCharacter)(other)).IllustrationFull);
				goto IL_03d6;
			__obf_state_835_7:
				((Cfg.IpCharacter.CIPCharacter)(this)).Name = (string)(((Cfg.IpCharacter.CIPCharacter)(other)).Name);
				goto IL_01b3;
			__obf_state_835_16:
				if (((Cfg.IpCharacter.CIPCharacter)(other)).LeaderStatu != 0)
				{
					goto __obf_state_835_17;
				}
				goto IL_0274;
			__obf_state_835_4:
				if (((Cfg.IpCharacter.CIPCharacter)(other)).Illustration.Length != 0)
				{
					goto __obf_state_835_14;
				}
				goto IL_01a8;
			__obf_state_835_14:
				((Cfg.IpCharacter.CIPCharacter)(this)).Illustration = (string)(((Cfg.IpCharacter.CIPCharacter)(other)).Illustration);
				goto IL_01a8;
			__obf_state_835_6:
				((Cfg.IpCharacter.CIPCharacter)(this)).CharacterModuleType = (Cfg.IpCharacter.ECharacterModuleType)((int)((Cfg.IpCharacter.CIPCharacter)(other)).CharacterModuleType);
				goto IL_0126;
			__obf_state_835_20:
				if (((Cfg.IpCharacter.CIPCharacter)(other)).Name.Length != 0)
				{
					goto __obf_state_835_7;
				}
				goto IL_01b3;
			__obf_state_835_5:
				if (((Cfg.IpCharacter.CIPCharacter)(other)).InteractionGuestWeight != 0)
				{
					goto __obf_state_835_3;
				}
				goto IL_0238;
			__obf_state_835_17:
				((Cfg.IpCharacter.CIPCharacter)(this)).LeaderStatu = (((Cfg.IpCharacter.CIPCharacter)(other)).LeaderStatu);
				goto IL_0274;
			__obf_state_835_10:
				if (((Cfg.IpCharacter.CIPCharacter)(other)).Icon.Length != 0)
				{
					goto __obf_state_835_23;
				}
				goto IL_01f0;
			__obf_state_835_0:
				if (((Cfg.IpCharacter.CIPCharacter)(other)).CharacterNature != CharacterNature.NtCom)
				{
					goto __obf_state_835_25;
				}
				goto IL_02d8;
			__obf_state_835_default:
				if (((Cfg.IpCharacter.CIPCharacter)(other)).Id != IPCharacterEnum.None)
				{
					goto __obf_state_835_13;
				}
				goto IL_033e;
			__obf_state_835_12:
				if (((Cfg.IpCharacter.CIPCharacter)(other)).PhoneID != 0)
				{
					goto __obf_state_835_9;
				}
				goto IL_0243;
			__obf_state_835_13:
				((Cfg.IpCharacter.CIPCharacter)(this)).Id = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.IpCharacter.CIPCharacter)(other)).Id);
				goto IL_033e;
			__obf_state_835_9:
				((Cfg.IpCharacter.CIPCharacter)(this)).PhoneID = (((Cfg.IpCharacter.CIPCharacter)(other)).PhoneID);
				goto IL_0243;
			__obf_state_835_18:
				((RepeatedField<int>)(appearanceList_)).Add((IEnumerable<int>)(other.appearanceList_));
				((RepeatedField<int>)(vTypeIDList_)).Add((IEnumerable<int>)(other.vTypeIDList_));
				if (((Cfg.IpCharacter.CIPCharacter)(other)).ChessID != 0)
				{
					goto __obf_state_835_21;
				}
				goto IL_00f9;
			__obf_state_835_8:
				if (((Cfg.IpCharacter.CIPCharacter)(other)).RPTextID != 0)
				{
					goto __obf_state_835_1;
				}
				goto IL_042d;
			__obf_state_835_23:
				((Cfg.IpCharacter.CIPCharacter)(this)).Icon = (string)(((Cfg.IpCharacter.CIPCharacter)(other)).Icon);
				goto IL_01f0;
			__obf_state_835_2:
				if (((Cfg.IpCharacter.CIPCharacter)(other)).CharacterModuleType != ECharacterModuleType.Story)
				{
					goto __obf_state_835_6;
				}
				goto IL_0126;
			__obf_state_835_22:
				if (((Cfg.IpCharacter.CIPCharacter)(other)).InteractionHostWeight != 0)
				{
					goto __obf_state_835_11;
				}
				goto IL_0417;
			__obf_state_835_1:
				((Cfg.IpCharacter.CIPCharacter)(this)).RPTextID = (((Cfg.IpCharacter.CIPCharacter)(other)).RPTextID);
				goto IL_042d;
			__obf_state_835_19:
				if (((Cfg.IpCharacter.CIPCharacter)(other)).IllustrationFull.Length != 0)
				{
					goto __obf_state_835_26;
				}
				goto IL_03d6;
			__obf_state_835_11:
				((Cfg.IpCharacter.CIPCharacter)(this)).InteractionHostWeight = (((Cfg.IpCharacter.CIPCharacter)(other)).InteractionHostWeight);
				goto IL_0417;
			__obf_state_835_3:
				((Cfg.IpCharacter.CIPCharacter)(this)).InteractionGuestWeight = (((Cfg.IpCharacter.CIPCharacter)(other)).InteractionGuestWeight);
				goto IL_0238;
			__obf_state_835_21:
				((Cfg.IpCharacter.CIPCharacter)(this)).ChessID = (((Cfg.IpCharacter.CIPCharacter)(other)).ChessID);
				goto IL_00f9;
			__obf_state_835_25:
				((Cfg.IpCharacter.CIPCharacter)(this)).CharacterNature = (Cfg.IpCharacter.CharacterNature)((int)((Cfg.IpCharacter.CIPCharacter)(other)).CharacterNature);
				goto IL_02d8;
			__obf_state_835_24:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0126:
				goto __obf_state_835_22;
			IL_0417:
				goto __obf_state_835_5;
			IL_042d:
				goto __obf_state_835_12;
			IL_00f9:
				goto __obf_state_835_2;
			IL_01a8:
				goto __obf_state_835_19;
			IL_0243:
				goto __obf_state_835_24;
			IL_033e:
				goto __obf_state_835_20;
			IL_03d6:
				goto __obf_state_835_16;
			IL_02d8:
				goto __obf_state_835_10;
			IL_0274:
				goto __obf_state_835_18;
			IL_01f0:
				goto __obf_state_835_4;
			IL_0238:
				goto __obf_state_835_8;
			IL_01b3:
				goto __obf_state_835_0;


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
					case 31:
						((Cfg.IpCharacter.CIPCharacter)(this)).InteractionGuestWeight = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 32:
						if (num2 != (uint)ExprUtility.Add((-171522565), (171522685)))
						{
							goto IL_0322;
						}
						num = 0;
						continue;
					case 3:
						num = ((num2 > (uint)72) ? 4 : 37);
						continue;
					case 21:
						((Cfg.IpCharacter.CIPCharacter)(this)).ChessID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 18:
						num = ((num2 != (uint)8) ? 27 : 23);
						continue;
					case 20:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 29:
						num = ((num2 != (uint)(24)) ? 10 : 36);
						continue;
					case 7:
						num = ((num2 == (uint)(112)) ? 25 : 32);
						continue;
					case 19:
						((Cfg.IpCharacter.CIPCharacter)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 0:
						((Cfg.IpCharacter.CIPCharacter)(this)).PhoneID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 16:
						((Cfg.IpCharacter.CIPCharacter)(this)).LeaderStatu = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 39:
						num = ((num2 > (uint)(537900291 ^ 0x200FB563)) ? 5 : 40);
						continue;
					case 9:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 8;
						continue;
					case 14:
						if (num2 != (uint)72)
						{
							goto IL_0322;
						}
						goto IL_03e5;
					case 13:
						if (num2 == (uint)64)
						{
							goto IL_028f;
						}
						goto IL_0322;
					case 25:
						((Cfg.IpCharacter.CIPCharacter)(this)).RPTextID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 17:
						num = ((num2 <= (uint)80) ? 3 : 39);
						continue;
					case 28:
						((Cfg.IpCharacter.CIPCharacter)(this)).Illustration = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 11:
						((Cfg.IpCharacter.CIPCharacter)(this)).Icon = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 34:
						((Cfg.IpCharacter.CIPCharacter)(this)).InteractionHostWeight = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						if (num2 != (uint)(0x21E7AF9D ^ 568831959))
						{
							num = 6;
							continue;
						}
						goto IL_03e5;
					default:
						num = ((num2 <= (uint)64) ? 30 : 17);
						continue;
					case 30:
						num = ((num2 <= (uint)34) ? 35 : 24);
						continue;
					case 12:
						((Cfg.IpCharacter.CIPCharacter)(this)).IllustrationFull = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 27:
						if (num2 == (uint)18)
						{
							num = 19;
							continue;
						}
						goto IL_0322;
					case 40:
						num = ((num2 == (uint)(88)) ? 26 : 38);
						continue;
					case 35:
						num = ((num2 <= (uint)18) ? 18 : 29);
						continue;
					case 37:
						if (num2 != (uint)66)
						{
							num = 14;
							continue;
						}
						goto IL_028f;
					case 26:
						((Cfg.IpCharacter.CIPCharacter)(this)).CharacterModuleType = (Cfg.IpCharacter.ECharacterModuleType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 10:
						if (num2 == (uint)34)
						{
							num = 11;
							continue;
						}
						goto IL_0322;
					case 15:
						((RepeatedField<int>)(appearanceList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_appearanceList_codec));
						break;
					case 24:
						num = ((num2 > (uint)(50)) ? 2 : 1);
						continue;
					case 33:
						((RepeatedField<int>)(vTypeIDList_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_vTypeIDList_codec));
						break;
					case 38:
						if (num2 != (uint)(537900291 ^ 0x200FB563))
						{
							goto IL_0322;
						}
						num = 34;
						continue;
					case 36:
						((Cfg.IpCharacter.CIPCharacter)(this)).CharacterNature = (Cfg.IpCharacter.CharacterNature)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 1:
						num = ((num2 != (uint)(42)) ? 22 : 28);
						continue;
					case 22:
						if (num2 != (uint)ExprUtility.Multiply((204414885), (71198922)))
						{
							goto IL_0322;
						}
						num = 12;
						continue;
					case 6:
						if (num2 == (uint)80)
						{
							num = 21;
							continue;
						}
						goto IL_0322;
					case 2:
						num = ((num2 != (uint)56) ? 13 : 16);
						continue;
					case 23:
						((Cfg.IpCharacter.CIPCharacter)(this)).Id = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 5:
						{
							num = ((num2 != (uint)104) ? 7 : 31);
							continue;
						}
						IL_0322:
						num = 20;
						continue;
						IL_028f:
						num = 15;
						continue;
						IL_03e5:
						num = 33;
						continue;
					}
					break;
				}
			}
		}
	}
}
