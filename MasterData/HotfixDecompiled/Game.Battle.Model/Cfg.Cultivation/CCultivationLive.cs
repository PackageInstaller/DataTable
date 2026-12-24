namespace Cfg.Cultivation
{
	public sealed class CCultivationLive : IMessage<CCultivationLive>, IMessage, IEquatable<CCultivationLive>, IDeepCloneable<CCultivationLive>, IBufferMessage
	{
		private static readonly MessageParser<CCultivationLive> _parser = new MessageParser<CCultivationLive>(() => new CCultivationLive());

		private UnknownFieldSet _unknownFields;

		public const int IDFieldNumber = 1;

		private int iD_;

		public const int PoolIDFieldNumber = 2;

		private int poolID_;

		public const int NameFieldNumber = 3;

		private string name_ = "";

		public const int IconFieldNumber = 4;

		private string icon_ = "";

		public const int TypeFieldNumber = 5;

		private ELiveType type_;

		public const int RandomTypeFieldNumber = 6;

		private ELiveRandomType randomType_;

		public const int DurationFieldNumber = 7;

		private int duration_;

		public const int RandomCountFieldNumber = 8;

		private int randomCount_;

		public const int RandomWeightFieldNumber = 9;

		private int randomWeight_;

		public const int BasicPressureFieldNumber = 10;

		private int basicPressure_;

		public const int RequiredSingLevelFieldNumber = 11;

		private int requiredSingLevel_;

		public const int RequiredDanceLevelFieldNumber = 12;

		private int requiredDanceLevel_;

		public const int RequiredGameLevelFieldNumber = 13;

		private int requiredGameLevel_;

		public const int RequiredTalkLevelFieldNumber = 14;

		private int requiredTalkLevel_;

		public const int BasicRewardListFieldNumber = 15;

		private static readonly FieldCodec<Reward> _repeated_basicRewardList_codec = FieldCodec.ForMessage(((uint)ExprUtility.Add((-2075063251), (2075063373))), (MessageParser<Cfg.Cultivation.Reward>)(Cfg.Cultivation.Reward.Parser));

		private readonly RepeatedField<Reward> basicRewardList_ = new RepeatedField<Reward>();

		public const int ExtraRewardListFieldNumber = 16;

		private static readonly FieldCodec<Reward> _repeated_extraRewardList_codec = FieldCodec.ForMessage(((uint)(130)), (MessageParser<Cfg.Cultivation.Reward>)(Cfg.Cultivation.Reward.Parser));

		private readonly RepeatedField<Reward> extraRewardList_ = new RepeatedField<Reward>();

		[DebuggerNonUserCode]
		public static MessageParser<CCultivationLive> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[16];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CCultivationLive.Descriptor;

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
		public int PoolID
		{
			get
			{
				return poolID_;
			}
			set
			{
				poolID_ = value;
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
		public ELiveType Type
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
		public ELiveRandomType RandomType
		{
			get
			{
				return randomType_;
			}
			set
			{
				randomType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Duration
		{
			get
			{
				return duration_;
			}
			set
			{
				duration_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RandomCount
		{
			get
			{
				return randomCount_;
			}
			set
			{
				randomCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RandomWeight
		{
			get
			{
				return randomWeight_;
			}
			set
			{
				randomWeight_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int BasicPressure
		{
			get
			{
				return basicPressure_;
			}
			set
			{
				basicPressure_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RequiredSingLevel
		{
			get
			{
				return requiredSingLevel_;
			}
			set
			{
				requiredSingLevel_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RequiredDanceLevel
		{
			get
			{
				return requiredDanceLevel_;
			}
			set
			{
				requiredDanceLevel_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RequiredGameLevel
		{
			get
			{
				return requiredGameLevel_;
			}
			set
			{
				requiredGameLevel_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RequiredTalkLevel
		{
			get
			{
				return requiredTalkLevel_;
			}
			set
			{
				requiredTalkLevel_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<Reward> BasicRewardList => basicRewardList_;

		[DebuggerNonUserCode]
		public RepeatedField<Reward> ExtraRewardList => extraRewardList_;

		[DebuggerNonUserCode]
		public CCultivationLive()
		{
		}

		[DebuggerNonUserCode]
		public CCultivationLive(CCultivationLive other)
			: this()
		{
			iD_ = other.iD_;
			poolID_ = other.poolID_;
			name_ = other.name_;
			icon_ = other.icon_;
			type_ = other.type_;
			randomType_ = other.randomType_;
			duration_ = other.duration_;
			randomCount_ = other.randomCount_;
			randomWeight_ = other.randomWeight_;
			basicPressure_ = other.basicPressure_;
			requiredSingLevel_ = other.requiredSingLevel_;
			requiredDanceLevel_ = other.requiredDanceLevel_;
			requiredGameLevel_ = other.requiredGameLevel_;
			requiredTalkLevel_ = other.requiredTalkLevel_;
			basicRewardList_ = ((RepeatedField<Cfg.Cultivation.Reward>)(other.basicRewardList_)).Clone();
			extraRewardList_ = ((RepeatedField<Cfg.Cultivation.Reward>)(other.extraRewardList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CCultivationLive Clone()
		{
			return new CCultivationLive(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CCultivationLive)(this)).Equals((CCultivationLive)(other as CCultivationLive));
		}

		[DebuggerNonUserCode]
		public bool Equals(CCultivationLive other)
		{
			int num = ((other != null) ? 26 : 18);
			while (true)
			{
				switch (num)
				{
				case 1:
					return (byte)(0) != 0;
				case 32:
					num = ((((CCultivationLive)(this)).RequiredGameLevel != ((CCultivationLive)(other)).RequiredGameLevel) ? 6 : 13);
					break;
				case 14:
					num = (((RepeatedField<Cfg.Cultivation.Reward>)(basicRewardList_)).Equals((RepeatedField<Cfg.Cultivation.Reward>)(other.basicRewardList_)) ? 15 : 19);
					break;
				case 23:
					num = ((((CCultivationLive)(this)).RandomType != ((CCultivationLive)(other)).RandomType) ? 1 : 31);
					break;
				case 20:
					return (byte)(0) != 0;
				case 31:
					num = ((((CCultivationLive)(this)).Duration != ((CCultivationLive)(other)).Duration) ? 5 : 21);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 5:
					return (byte)(0) != 0;
				case 29:
					num = ((((CCultivationLive)(this)).PoolID == ((CCultivationLive)(other)).PoolID) ? 25 : 7);
					break;
				case 2:
					num = ((((CCultivationLive)(this)).RequiredDanceLevel != ((CCultivationLive)(other)).RequiredDanceLevel) ? 9 : 32);
					break;
				case 35:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					num = ((((CCultivationLive)(this)).ID != ((CCultivationLive)(other)).ID) ? 17 : 29);
					break;
				case 3:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)(0) != 0;
				case 27:
					num = ((((CCultivationLive)(this)).BasicPressure != ((CCultivationLive)(other)).BasicPressure) ? 11 : 22);
					break;
				case 7:
					return (byte)(0) != 0;
				case 24:
					return (byte)(0) != 0;
				case 33:
					return (byte)(0) != 0;
				case 22:
					num = ((((CCultivationLive)(this)).RequiredSingLevel != ((CCultivationLive)(other)).RequiredSingLevel) ? 20 : 2);
					break;
				case 6:
					return (byte)(0) != 0;
				case 11:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 12:
					num = ((((CCultivationLive)(this)).Type != ((CCultivationLive)(other)).Type) ? 3 : 23);
					break;
				case 16:
					num = ((!(((CCultivationLive)(this)).Icon != ((CCultivationLive)(other)).Icon)) ? 12 : 24);
					break;
				case 19:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 15:
					num = (((RepeatedField<Cfg.Cultivation.Reward>)(extraRewardList_)).Equals((RepeatedField<Cfg.Cultivation.Reward>)(other.extraRewardList_)) ? 28 : 0);
					break;
				case 26:
					num = ((other == this) ? 4 : 8);
					break;
				case 4:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 13:
					num = ((((CCultivationLive)(this)).RequiredTalkLevel != ((CCultivationLive)(other)).RequiredTalkLevel) ? 33 : 14);
					break;
				case 10:
					return (byte)(0) != 0;
				case 21:
					num = ((((CCultivationLive)(this)).RandomCount != ((CCultivationLive)(other)).RandomCount) ? 30 : 34);
					break;
				case 30:
					return (byte)(0) != 0;
				case 9:
					return (byte)(0) != 0;
				case 34:
					num = ((((CCultivationLive)(this)).RandomWeight == ((CCultivationLive)(other)).RandomWeight) ? 27 : 10);
					break;
				case 17:
					return (byte)(0) != 0;
				case 25:
					num = ((((CCultivationLive)(this)).Name != ((CCultivationLive)(other)).Name) ? 35 : 16);
					break;
				case 28:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 5;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 10:
					num2 ^= ((CCultivationLive)(this)).RequiredSingLevel.GetHashCode();
					goto IL_01f4;
				case 28:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 15:
					num2 ^= ((CCultivationLive)(this)).RandomType.GetHashCode();
					goto IL_02d9;
				case 21:
					num2 ^= ((CCultivationLive)(this)).Name.GetHashCode();
					goto IL_03b1;
				case 20:
					if (((CCultivationLive)(this)).PoolID != 0)
					{
						num = 17;
						continue;
					}
					goto IL_04cd;
				case 16:
					num2 ^= ((CCultivationLive)(this)).Icon.GetHashCode();
					goto IL_0185;
				case 17:
					num2 ^= ((CCultivationLive)(this)).PoolID.GetHashCode();
					goto IL_04cd;
				case 13:
					num2 ^= ((CCultivationLive)(this)).BasicPressure.GetHashCode();
					goto IL_03d8;
				case 22:
					if (((CCultivationLive)(this)).Type != ELiveType.Talk)
					{
						num = 7;
						continue;
					}
					goto IL_048b;
				case 12:
					if (((CCultivationLive)(this)).Duration != 0)
					{
						num = 24;
						continue;
					}
					goto IL_019d;
				case 26:
					if (((CCultivationLive)(this)).RandomWeight != 0)
					{
						num = 29;
						continue;
					}
					goto IL_022a;
				case 29:
					num2 ^= ((CCultivationLive)(this)).RandomWeight.GetHashCode();
					goto IL_022a;
				case 27:
					if (((CCultivationLive)(this)).Icon.Length != 0)
					{
						num = 16;
						continue;
					}
					goto IL_0185;
				case 11:
					if (((CCultivationLive)(this)).Name.Length != 0)
					{
						num = 21;
						continue;
					}
					goto IL_03b1;
				case 23:
					if (((CCultivationLive)(this)).RequiredTalkLevel != 0)
					{
						num = 14;
						continue;
					}
					goto IL_0140;
				case 9:
					num2 = ExprUtility.Xor((num2), (((CCultivationLive)(this)).RandomCount.GetHashCode()));
					goto IL_04ee;
				case 1:
					num2 = ExprUtility.Xor((num2), (((CCultivationLive)(this)).RequiredGameLevel.GetHashCode()));
					goto IL_021e;
				case 19:
					if (((CCultivationLive)(this)).RandomCount != 0)
					{
						num = 9;
						continue;
					}
					goto IL_04ee;
				case 8:
					num2 ^= ((CCultivationLive)(this)).RequiredDanceLevel.GetHashCode();
					goto IL_011f;
				case 0:
					if (((CCultivationLive)(this)).RequiredDanceLevel != 0)
					{
						num = 8;
						continue;
					}
					goto IL_011f;
				case 24:
					num2 ^= ((CCultivationLive)(this)).Duration.GetHashCode();
					goto IL_019d;
				case 4:
					num2 ^= ((CCultivationLive)(this)).ID.GetHashCode();
					goto IL_0158;
				case 7:
					num2 ^= ((CCultivationLive)(this)).Type.GetHashCode();
					goto IL_048b;
				case 25:
					num2 ^= basicRewardList_.GetHashCode();
					num2 ^= extraRewardList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 28;
						continue;
					}
					break;
				case 14:
					num2 ^= ((CCultivationLive)(this)).RequiredTalkLevel.GetHashCode();
					goto IL_0140;
				case 3:
					if (((CCultivationLive)(this)).RequiredSingLevel != 0)
					{
						num = 10;
						continue;
					}
					goto IL_01f4;
				case 18:
					if (((CCultivationLive)(this)).RequiredGameLevel != 0)
					{
						num = 1;
						continue;
					}
					goto IL_021e;
				case 6:
					if (((CCultivationLive)(this)).RandomType != ELiveRandomType.Random)
					{
						num = 15;
						continue;
					}
					goto IL_02d9;
				default:
					num2 = 1;
					if (((CCultivationLive)(this)).ID != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0158;
				case 2:
					{
						if (((CCultivationLive)(this)).BasicPressure != 0)
						{
							num = 13;
							continue;
						}
						goto IL_03d8;
					}
					IL_03d8:
					num = 3;
					continue;
					IL_0185:
					num = 22;
					continue;
					IL_0158:
					num = 20;
					continue;
					IL_01f4:
					num = 0;
					continue;
					IL_011f:
					num = 18;
					continue;
					IL_04cd:
					num = 11;
					continue;
					IL_021e:
					num = 23;
					continue;
					IL_04ee:
					num = 26;
					continue;
					IL_0140:
					num = 25;
					continue;
					IL_03b1:
					num = 27;
					continue;
					IL_02d9:
					num = 12;
					continue;
					IL_022a:
					num = 2;
					continue;
					IL_019d:
					num = 19;
					continue;
					IL_048b:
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
						goto __obf_state_933_default;
			__obf_state_933_12:
				if (((CCultivationLive)(this)).Type != ELiveType.Talk)
				{
					goto __obf_state_933_7;
				}
				goto IL_044d;
			__obf_state_933_27:
				if (((CCultivationLive)(this)).RequiredDanceLevel != 0)
				{
					goto __obf_state_933_11;
				}
				goto IL_019b;
			__obf_state_933_29:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationLive)(this)).PoolID));
				goto IL_0190;
			__obf_state_933_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((CCultivationLive)(this)).RandomType));
				goto IL_01a6;
			__obf_state_933_13:
				if (((CCultivationLive)(this)).PoolID != 0)
				{
					goto __obf_state_933_29;
				}
				goto IL_0190;
			__obf_state_933_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(26))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CCultivationLive)(this)).Name));
				goto IL_02ab;
			__obf_state_933_6:
				if (((CCultivationLive)(this)).RequiredTalkLevel != 0)
				{
					goto __obf_state_933_4;
				}
				goto IL_055e;
			__obf_state_933_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(537900291 ^ 0x200FB563))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationLive)(this)).RequiredDanceLevel));
				goto IL_019b;
			__obf_state_933_9:
				if (((CCultivationLive)(this)).Name.Length != 0)
				{
					goto __obf_state_933_10;
				}
				goto IL_02ab;
			__obf_state_933_default:
				if (((CCultivationLive)(this)).ID != 0)
				{
					goto __obf_state_933_2;
				}
				goto IL_032c;
			__obf_state_933_26:
				if (((CCultivationLive)(this)).RandomWeight != 0)
				{
					goto __obf_state_933_5;
				}
				goto IL_05a9;
			__obf_state_933_25:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)104)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationLive)(this)).RequiredGameLevel));
				goto IL_0373;
			__obf_state_933_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)34)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CCultivationLive)(this)).Icon));
				goto IL_0185;
			__obf_state_933_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationLive)(this)).RandomCount));
				goto IL_03d1;
			__obf_state_933_20:
				if (((CCultivationLive)(this)).Duration != 0)
				{
					goto __obf_state_933_17;
				}
				goto IL_05bf;
			__obf_state_933_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((CCultivationLive)(this)).Type));
				goto IL_044d;
			__obf_state_933_8:
				if (((CCultivationLive)(this)).RequiredGameLevel != 0)
				{
					goto __obf_state_933_25;
				}
				goto IL_0373;
			__obf_state_933_17:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationLive)(this)).Duration));
				goto IL_05bf;
			__obf_state_933_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_933_21:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(88))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationLive)(this)).RequiredSingLevel));
				goto IL_00c9;
			__obf_state_933_3:
				if (((CCultivationLive)(this)).RequiredSingLevel != 0)
				{
					goto __obf_state_933_21;
				}
				goto IL_00c9;
			__obf_state_933_28:
				if (((CCultivationLive)(this)).RandomType != ELiveRandomType.Random)
				{
					goto __obf_state_933_15;
				}
				goto IL_01a6;
			__obf_state_933_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationLive)(this)).RandomWeight));
				goto IL_05a9;
			__obf_state_933_19:
				if (((CCultivationLive)(this)).BasicPressure != 0)
				{
					goto __obf_state_933_18;
				}
				goto IL_0200;
			__obf_state_933_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((-1283068237), (-1515113008)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationLive)(this)).RequiredTalkLevel));
				goto IL_055e;
			__obf_state_933_22:
				if (((CCultivationLive)(this)).Icon.Length != 0)
				{
					goto __obf_state_933_16;
				}
				goto IL_0185;
			__obf_state_933_24:
				((RepeatedField<Cfg.Cultivation.Reward>)(basicRewardList_)).WriteTo(ref output, (FieldCodec<Cfg.Cultivation.Reward>)(_repeated_basicRewardList_codec));
				((RepeatedField<Cfg.Cultivation.Reward>)(extraRewardList_)).WriteTo(ref output, (FieldCodec<Cfg.Cultivation.Reward>)(_repeated_extraRewardList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_933_0;
				}
				return;
			__obf_state_933_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationLive)(this)).ID));
				goto IL_032c;
			__obf_state_933_14:
				if (((CCultivationLive)(this)).RandomCount != 0)
				{
					goto __obf_state_933_1;
				}
				goto IL_03d1;
			__obf_state_933_18:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CCultivationLive)(this)).BasicPressure));
					goto IL_0200;
				}
			IL_055e:
				goto __obf_state_933_24;
			IL_02ab:
				goto __obf_state_933_22;
			IL_0200:
				goto __obf_state_933_3;
			IL_00c9:
				goto __obf_state_933_27;
			IL_01a6:
				goto __obf_state_933_20;
			IL_05bf:
				goto __obf_state_933_14;
			IL_03d1:
				goto __obf_state_933_26;
			IL_0185:
				goto __obf_state_933_12;
			IL_0373:
				goto __obf_state_933_6;
			IL_0190:
				goto __obf_state_933_9;
			IL_05a9:
				goto __obf_state_933_19;
			IL_032c:
				goto __obf_state_933_13;
			IL_044d:
				goto __obf_state_933_28;
			IL_019b:
				goto __obf_state_933_8;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 9;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 25:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeEnumSize(((int)((CCultivationLive)(this)).RandomType))))));
					goto IL_04f1;
				case 6:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((CCultivationLive)(this)).RequiredTalkLevel))));
					goto IL_0144;
				case 20:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((CCultivationLive)(this)).Icon));
					goto IL_0317;
				case 17:
					if (((CCultivationLive)(this)).RequiredDanceLevel != 0)
					{
						num = 2;
						continue;
					}
					goto IL_04a1;
				case 7:
					if (((CCultivationLive)(this)).RandomWeight != 0)
					{
						num = 4;
						continue;
					}
					goto IL_022d;
				case 1:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((CCultivationLive)(this)).PoolID))));
					goto IL_054e;
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CCultivationLive)(this)).ID));
					goto IL_03ff;
				case 29:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((CCultivationLive)(this)).Duration))));
					goto IL_0621;
				case 3:
					if (((CCultivationLive)(this)).Duration != 0)
					{
						num = 29;
						continue;
					}
					goto IL_0621;
				case 28:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CCultivationLive)(this)).RequiredSingLevel))));
					goto IL_016f;
				case 26:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((CCultivationLive)(this)).RequiredGameLevel))));
					goto IL_0516;
				case 13:
					if (((CCultivationLive)(this)).Type != ELiveType.Talk)
					{
						num = 16;
						continue;
					}
					goto IL_041f;
				case 4:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((CCultivationLive)(this)).RandomWeight))));
					goto IL_022d;
				case 10:
					num2 += ((RepeatedField<Cfg.Cultivation.Reward>)(basicRewardList_)).CalculateSize((FieldCodec<Cfg.Cultivation.Reward>)(_repeated_basicRewardList_codec));
					num2 += ((RepeatedField<Cfg.Cultivation.Reward>)(extraRewardList_)).CalculateSize((FieldCodec<Cfg.Cultivation.Reward>)(_repeated_extraRewardList_codec));
					if (_unknownFields != null)
					{
						num = 22;
						continue;
					}
					break;
				case 8:
					if (((CCultivationLive)(this)).Icon.Length != 0)
					{
						num = 20;
						continue;
					}
					goto IL_0317;
				case 23:
					if (((CCultivationLive)(this)).RequiredSingLevel != 0)
					{
						num = 28;
						continue;
					}
					goto IL_016f;
				case 24:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CCultivationLive)(this)).RandomCount));
					goto IL_0616;
				case 12:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeStringSize((string)(((CCultivationLive)(this)).Name))));
					goto IL_014f;
				case 27:
					if (((CCultivationLive)(this)).PoolID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_054e;
				case 19:
					if (((CCultivationLive)(this)).RandomCount != 0)
					{
						num = 24;
						continue;
					}
					goto IL_0616;
				case 15:
					if (((CCultivationLive)(this)).BasicPressure != 0)
					{
						num = 21;
						continue;
					}
					goto IL_050b;
				default:
					num2 = 0;
					if (((CCultivationLive)(this)).ID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_03ff;
				case 21:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((CCultivationLive)(this)).BasicPressure))));
					goto IL_050b;
				case 14:
					if (((CCultivationLive)(this)).RandomType != ELiveRandomType.Random)
					{
						num = 25;
						continue;
					}
					goto IL_04f1;
				case 22:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 5:
					if (((CCultivationLive)(this)).RequiredTalkLevel != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0144;
				case 2:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((CCultivationLive)(this)).RequiredDanceLevel))));
					goto IL_04a1;
				case 18:
					if (((CCultivationLive)(this)).RequiredGameLevel != 0)
					{
						num = 26;
						continue;
					}
					goto IL_0516;
				case 11:
					if (((CCultivationLive)(this)).Name.Length != 0)
					{
						num = 12;
						continue;
					}
					goto IL_014f;
				case 16:
					{
						num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((CCultivationLive)(this)).Type));
						goto IL_041f;
					}
					IL_03ff:
					num = 27;
					continue;
					IL_054e:
					num = 11;
					continue;
					IL_022d:
					num = 15;
					continue;
					IL_050b:
					num = 23;
					continue;
					IL_04f1:
					num = 3;
					continue;
					IL_014f:
					num = 8;
					continue;
					IL_0616:
					num = 7;
					continue;
					IL_04a1:
					num = 18;
					continue;
					IL_0317:
					num = 13;
					continue;
					IL_041f:
					num = 14;
					continue;
					IL_0516:
					num = 5;
					continue;
					IL_016f:
					num = 17;
					continue;
					IL_0144:
					num = 10;
					continue;
					IL_0621:
					num = 19;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CCultivationLive other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_934_default;
			__obf_state_934_23:
				((CCultivationLive)(this)).Type = (Cfg.Cultivation.ELiveType)((int)((CCultivationLive)(other)).Type);
				goto IL_036a;
			__obf_state_934_19:
				((CCultivationLive)(this)).BasicPressure = (((CCultivationLive)(other)).BasicPressure);
				goto IL_00c3;
			__obf_state_934_default:
				if (((CCultivationLive)(other)).ID != 0)
				{
					goto __obf_state_934_0;
				}
				goto IL_0228;
			__obf_state_934_10:
				((CCultivationLive)(this)).RandomCount = (((CCultivationLive)(other)).RandomCount);
				goto IL_01a1;
			__obf_state_934_26:
				if (((CCultivationLive)(other)).RequiredGameLevel != 0)
				{
					goto __obf_state_934_17;
				}
				goto IL_017e;
			__obf_state_934_18:
				if (((CCultivationLive)(other)).Icon.Length != 0)
				{
					goto __obf_state_934_3;
				}
				goto IL_0307;
			__obf_state_934_8:
				((CCultivationLive)(this)).Name = (string)(((CCultivationLive)(other)).Name);
				goto IL_02ac;
			__obf_state_934_17:
				((CCultivationLive)(this)).RequiredGameLevel = (((CCultivationLive)(other)).RequiredGameLevel);
				goto IL_017e;
			__obf_state_934_11:
				if (((CCultivationLive)(other)).RandomWeight != 0)
				{
					goto __obf_state_934_16;
				}
				goto IL_01fd;
			__obf_state_934_24:
				if (((CCultivationLive)(other)).PoolID != 0)
				{
					goto __obf_state_934_13;
				}
				goto IL_0173;
			__obf_state_934_12:
				if (((CCultivationLive)(other)).Type != ELiveType.Talk)
				{
					goto __obf_state_934_23;
				}
				goto IL_036a;
			__obf_state_934_21:
				if (((CCultivationLive)(other)).RandomType != ELiveRandomType.Random)
				{
					goto __obf_state_934_5;
				}
				goto IL_01b8;
			__obf_state_934_15:
				((CCultivationLive)(this)).RequiredDanceLevel = (((CCultivationLive)(other)).RequiredDanceLevel);
				goto IL_01c3;
			__obf_state_934_1:
				if (((CCultivationLive)(other)).Duration != 0)
				{
					goto __obf_state_934_6;
				}
				goto IL_0375;
			__obf_state_934_4:
				if (((CCultivationLive)(other)).RequiredSingLevel != 0)
				{
					goto __obf_state_934_27;
				}
				goto IL_0280;
			__obf_state_934_3:
				((CCultivationLive)(this)).Icon = (string)(((CCultivationLive)(other)).Icon);
				goto IL_0307;
			__obf_state_934_16:
				((CCultivationLive)(this)).RandomWeight = (((CCultivationLive)(other)).RandomWeight);
				goto IL_01fd;
			__obf_state_934_5:
				((CCultivationLive)(this)).RandomType = (Cfg.Cultivation.ELiveRandomType)((int)((CCultivationLive)(other)).RandomType);
				goto IL_01b8;
			__obf_state_934_6:
				((CCultivationLive)(this)).Duration = (((CCultivationLive)(other)).Duration);
				goto IL_0375;
			__obf_state_934_20:
				if (((CCultivationLive)(other)).Name.Length != 0)
				{
					goto __obf_state_934_8;
				}
				goto IL_02ac;
			__obf_state_934_28:
				if (((CCultivationLive)(other)).RequiredTalkLevel != 0)
				{
					goto __obf_state_934_2;
				}
				goto IL_02c9;
			__obf_state_934_0:
				((CCultivationLive)(this)).ID = (((CCultivationLive)(other)).ID);
				goto IL_0228;
			__obf_state_934_25:
				if (((CCultivationLive)(other)).RandomCount != 0)
				{
					goto __obf_state_934_10;
				}
				goto IL_01a1;
			__obf_state_934_22:
				if (((CCultivationLive)(other)).BasicPressure != 0)
				{
					goto __obf_state_934_19;
				}
				goto IL_00c3;
			__obf_state_934_13:
				((CCultivationLive)(this)).PoolID = (((CCultivationLive)(other)).PoolID);
				goto IL_0173;
			__obf_state_934_27:
				((CCultivationLive)(this)).RequiredSingLevel = (((CCultivationLive)(other)).RequiredSingLevel);
				goto IL_0280;
			__obf_state_934_2:
				((CCultivationLive)(this)).RequiredTalkLevel = (((CCultivationLive)(other)).RequiredTalkLevel);
				goto IL_02c9;
			__obf_state_934_9:
				if (((CCultivationLive)(other)).RequiredDanceLevel != 0)
				{
					goto __obf_state_934_15;
				}
				goto IL_01c3;
			__obf_state_934_14:
				{
					((RepeatedField<Cfg.Cultivation.Reward>)(basicRewardList_)).Add((IEnumerable<Cfg.Cultivation.Reward>)(other.basicRewardList_));
					((RepeatedField<Cfg.Cultivation.Reward>)(extraRewardList_)).Add((IEnumerable<Cfg.Cultivation.Reward>)(other.extraRewardList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00c3:
				goto __obf_state_934_4;
			IL_0307:
				goto __obf_state_934_12;
			IL_02c9:
				goto __obf_state_934_14;
			IL_017e:
				goto __obf_state_934_28;
			IL_0280:
				goto __obf_state_934_9;
			IL_01a1:
				goto __obf_state_934_11;
			IL_0375:
				goto __obf_state_934_25;
			IL_01c3:
				goto __obf_state_934_26;
			IL_01b8:
				goto __obf_state_934_1;
			IL_036a:
				goto __obf_state_934_21;
			IL_0228:
				goto __obf_state_934_24;
			IL_0173:
				goto __obf_state_934_20;
			IL_01fd:
				goto __obf_state_934_22;
			IL_02ac:
				goto __obf_state_934_18;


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
					case 26:
						if (num2 != (uint)ExprUtility.Multiply((-846042475), (-2037088262)))
						{
							goto IL_0188;
						}
						num = 25;
						continue;
					default:
						num = ((num2 <= (uint)64) ? 6 : 31);
						continue;
					case 3:
						num = ((num2 <= (uint)(2107430259 ^ 0x7D9CD543)) ? 4 : 12);
						continue;
					case 13:
						num = ((num2 > (uint)80) ? 0 : 23);
						continue;
					case 37:
						((CCultivationLive)(this)).Type = (Cfg.Cultivation.ELiveType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 23:
						num = ((num2 == (uint)72) ? 2 : 20);
						continue;
					case 2:
						((CCultivationLive)(this)).RandomWeight = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 19:
						((CCultivationLive)(this)).RequiredDanceLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 10:
						((CCultivationLive)(this)).RandomType = (Cfg.Cultivation.ELiveRandomType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 35:
						if (num2 == (uint)16)
						{
							num = 22;
							continue;
						}
						goto IL_0188;
					case 30:
						((RepeatedField<Cfg.Cultivation.Reward>)(basicRewardList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Cultivation.Reward>)(_repeated_basicRewardList_codec));
						break;
					case 4:
						num = ((num2 == (uint)ExprUtility.Add((878968331), (-878968291))) ? 37 : 33);
						continue;
					case 25:
						((RepeatedField<Cfg.Cultivation.Reward>)(extraRewardList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Cultivation.Reward>)(_repeated_extraRewardList_codec));
						break;
					case 27:
						num = ((num2 > (uint)(112)) ? 14 : 1);
						continue;
					case 7:
						((CCultivationLive)(this)).RandomCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 38:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 12:
						num = ((num2 == (uint)56) ? 29 : 36);
						continue;
					case 40:
						((CCultivationLive)(this)).RequiredGameLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 39:
						((CCultivationLive)(this)).ID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 14:
						num = ((num2 == (uint)(122)) ? 30 : 26);
						continue;
					case 22:
						((CCultivationLive)(this)).PoolID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 28:
						num = ((num2 == (uint)8) ? 39 : 35);
						continue;
					case 17:
						num = ((num2 > (uint)16) ? 18 : 28);
						continue;
					case 15:
						((CCultivationLive)(this)).Icon = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 33:
						if (num2 == (uint)(2107430259 ^ 0x7D9CD543))
						{
							num = 10;
							continue;
						}
						goto IL_0188;
					case 16:
						((CCultivationLive)(this)).RequiredSingLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						num = ((num2 > (uint)34) ? 3 : 17);
						continue;
					case 18:
						num = ((num2 != (uint)(26)) ? 9 : 32);
						continue;
					case 1:
						num = ((num2 != (uint)104) ? 24 : 40);
						continue;
					case 32:
						((CCultivationLive)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 11:
						((CCultivationLive)(this)).RequiredTalkLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 31:
						num = ((num2 <= (uint)(537900291 ^ 0x200FB563)) ? 13 : 27);
						continue;
					case 24:
						if (num2 != (uint)(112))
						{
							goto IL_0188;
						}
						num = 11;
						continue;
					case 29:
						((CCultivationLive)(this)).Duration = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 36:
						if (num2 != (uint)64)
						{
							goto IL_0188;
						}
						num = 7;
						continue;
					case 9:
						if (num2 != (uint)34)
						{
							goto IL_0188;
						}
						num = 15;
						continue;
					case 0:
						num = ((num2 != (uint)ExprUtility.Add((-1630708005), (1630708093))) ? 5 : 16);
						continue;
					case 8:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 21;
							continue;
						}
						return;
					case 34:
						((CCultivationLive)(this)).BasicPressure = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						if (num2 != (uint)ExprUtility.Xor((537900291), (537900387)))
						{
							goto IL_0188;
						}
						num = 19;
						continue;
					case 20:
						{
							if (num2 == (uint)80)
							{
								num = 34;
								continue;
							}
							goto IL_0188;
						}
						IL_0188:
						num = 38;
						continue;
					}
					break;
				}
			}
		}
	}
}
