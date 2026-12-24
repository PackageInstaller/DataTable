namespace Vcm.Protocol
{
	public sealed class PvpGameSetting : IMessage<PvpGameSetting>, IMessage, IEquatable<PvpGameSetting>, IDeepCloneable<PvpGameSetting>, IBufferMessage, IMsg
	{
		private static readonly MessageParser<PvpGameSetting> _parser = new MessageParser<PvpGameSetting>(() => new PvpGameSetting());

		private UnknownFieldSet _unknownFields;

		public const int GameIdFieldNumber = 1;

		private uint gameId_;

		public const int RandomSeedFieldNumber = 2;

		private int randomSeed_;

		public const int CsFrameFactorFieldNumber = 3;

		private uint csFrameFactor_;

		public const int ClientFrameCacheSizeFieldNumber = 4;

		private uint clientFrameCacheSize_;

		public const int GamesvrUrlFieldNumber = 5;

		private ByteString gamesvrUrl_;

		public const int UseChecksumFieldNumber = 6;

		private bool useChecksum_;

		public const int UseMnaSdkFieldNumber = 7;

		private bool useMnaSdk_;

		public const int FightTypeFieldNumber = 8;

		private int fightType_;

		public const int ClientLogSwitchFieldNumber = 10;

		private bool clientLogSwitch_;

		public const int FightStartSkillCdFieldNumber = 11;

		private int fightStartSkillCd_;

		public const int GameSidFieldNumber = 13;

		private ulong gameSid_;

		public const int DungeonSettingFieldNumber = 15;

		private PvpGameDungeonSetting dungeonSetting_;

		public const int PvpBusidFieldNumber = 17;

		private int pvpBusid_;

		public const int CustomParamListFieldNumber = 18;

		private static readonly FieldCodec<IntKV> _repeated_customParamList_codec = FieldCodec.ForMessage(((uint)(146)), (MessageParser<IntKV>)(IntKV.Parser));

		private readonly RepeatedField<IntKV> customParamList_;

		[DebuggerNonUserCode]
		public static MessageParser<PvpGameSetting> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CommonDataReflection.Descriptor)).MessageTypes[36];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => PvpGameSetting.Descriptor;

		[DebuggerNonUserCode]
		public uint GameId
		{
			get
			{
				return gameId_;
			}
			set
			{
				gameId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RandomSeed
		{
			get
			{
				return randomSeed_;
			}
			set
			{
				randomSeed_ = value;
			}
		}

		[DebuggerNonUserCode]
		public uint CsFrameFactor
		{
			get
			{
				return csFrameFactor_;
			}
			set
			{
				csFrameFactor_ = value;
			}
		}

		[DebuggerNonUserCode]
		public uint ClientFrameCacheSize
		{
			get
			{
				return clientFrameCacheSize_;
			}
			set
			{
				clientFrameCacheSize_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ByteString GamesvrUrl
		{
			get
			{
				return gamesvrUrl_;
			}
			set
			{
				gamesvrUrl_ = ProtoPreconditions.CheckNotNull((ByteString)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public bool UseChecksum
		{
			get
			{
				return useChecksum_;
			}
			set
			{
				useChecksum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool UseMnaSdk
		{
			get
			{
				return useMnaSdk_;
			}
			set
			{
				useMnaSdk_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int FightType
		{
			get
			{
				return fightType_;
			}
			set
			{
				fightType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public bool ClientLogSwitch
		{
			get
			{
				return clientLogSwitch_;
			}
			set
			{
				clientLogSwitch_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int FightStartSkillCd
		{
			get
			{
				return fightStartSkillCd_;
			}
			set
			{
				fightStartSkillCd_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ulong GameSid
		{
			get
			{
				return gameSid_;
			}
			set
			{
				gameSid_ = value;
			}
		}

		[DebuggerNonUserCode]
		public PvpGameDungeonSetting DungeonSetting
		{
			get
			{
				return dungeonSetting_;
			}
			set
			{
				dungeonSetting_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int PvpBusid
		{
			get
			{
				return pvpBusid_;
			}
			set
			{
				pvpBusid_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<IntKV> CustomParamList => customParamList_;

		[DebuggerNonUserCode]
		public PvpGameSetting()
		{
			gamesvrUrl_ = ByteString.Empty;
			customParamList_ = new RepeatedField<IntKV>();
			base..ctor();
		}

		[DebuggerNonUserCode]
		public PvpGameSetting(PvpGameSetting other)
		{
			int num = 1;
			PvpGameSetting pvpGameSetting3 = default;
			PvpGameSetting pvpGameSetting = default;
			object obj = default;
			while (true)
			{
				PvpGameSetting pvpGameSetting2;
				object obj2;
				switch (num)
				{
				case 3:
					pvpGameSetting2 = pvpGameSetting3;
					obj2 = null;
					goto IL_00f0;
				case 0:
					pvpGameSetting2 = pvpGameSetting3;
					obj2 = ((PvpGameDungeonSetting)(other.dungeonSetting_)).Clone();
					goto IL_00f0;
				case 2:
					{
						pvpGameSetting.dungeonSetting_ = (PvpGameDungeonSetting)obj;
						pvpBusid_ = other.pvpBusid_;
						customParamList_ = ((RepeatedField<IntKV>)(other.customParamList_)).Clone();
						_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
						return;
					}
					IL_00f0:
					obj = obj2;
					pvpGameSetting = pvpGameSetting2;
					num = 2;
					continue;
				}
				this..ctor();
				gameId_ = other.gameId_;
				randomSeed_ = other.randomSeed_;
				csFrameFactor_ = other.csFrameFactor_;
				clientFrameCacheSize_ = other.clientFrameCacheSize_;
				gamesvrUrl_ = other.gamesvrUrl_;
				useChecksum_ = other.useChecksum_;
				useMnaSdk_ = other.useMnaSdk_;
				fightType_ = other.fightType_;
				clientLogSwitch_ = other.clientLogSwitch_;
				fightStartSkillCd_ = other.fightStartSkillCd_;
				gameSid_ = other.gameSid_;
				if (other.dungeonSetting_ == null)
				{
					pvpGameSetting3 = this;
					num = 3;
				}
				else
				{
					pvpGameSetting3 = this;
					num = 0;
				}
			}
		}

		[DebuggerNonUserCode]
		public PvpGameSetting Clone()
		{
			return new PvpGameSetting(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((PvpGameSetting)(this)).Equals((PvpGameSetting)(other as PvpGameSetting));
		}

		[DebuggerNonUserCode]
		public bool Equals(PvpGameSetting other)
		{
			int num = ((other != null) ? 5 : 1);
			while (true)
			{
				switch (num)
				{
				case 28:
					num = ((((PvpGameSetting)(this)).GameSid != ((PvpGameSetting)(other)).GameSid) ? 10 : 2);
					break;
				default:
					return (byte)(0) != 0;
				case 14:
					num = ((((PvpGameSetting)(this)).UseChecksum != ((PvpGameSetting)(other)).UseChecksum) ? 8 : 11);
					break;
				case 15:
					num = ((((PvpGameSetting)(this)).FightStartSkillCd == ((PvpGameSetting)(other)).FightStartSkillCd) ? 28 : 30);
					break;
				case 3:
					return (byte)(0) != 0;
				case 0:
					num = ((((PvpGameSetting)(this)).CsFrameFactor == ((PvpGameSetting)(other)).CsFrameFactor) ? 22 : 19);
					break;
				case 17:
					num = (((RepeatedField<IntKV>)(customParamList_)).Equals((RepeatedField<IntKV>)(other.customParamList_)) ? 7 : 16);
					break;
				case 12:
					num = ((((PvpGameSetting)(this)).PvpBusid != ((PvpGameSetting)(other)).PvpBusid) ? 26 : 17);
					break;
				case 4:
					return (byte)(0) != 0;
				case 19:
					return (byte)(0) != 0;
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 21:
					num = ((((PvpGameSetting)(this)).FightType == ((PvpGameSetting)(other)).FightType) ? 9 : 20);
					break;
				case 22:
					num = ((((PvpGameSetting)(this)).ClientFrameCacheSize == ((PvpGameSetting)(other)).ClientFrameCacheSize) ? 31 : 29);
					break;
				case 29:
					return (byte)(0) != 0;
				case 9:
					num = ((((PvpGameSetting)(this)).ClientLogSwitch == ((PvpGameSetting)(other)).ClientLogSwitch) ? 15 : 13);
					break;
				case 25:
					return (byte)(0) != 0;
				case 20:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 30:
					return (byte)(0) != 0;
				case 31:
					num = ((!(ByteString)(((PvpGameSetting)(this)).GamesvrUrl) != (ByteString)(((PvpGameSetting)(other)).GamesvrUrl)) ? 14 : 6);
					break;
				case 16:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 23:
					num = ((((PvpGameSetting)(this)).GameId == ((PvpGameSetting)(other)).GameId) ? 27 : 4);
					break;
				case 6:
					return (byte)(0) != 0;
				case 10:
					return (byte)(0) != 0;
				case 2:
					num = (object.Equals(((PvpGameSetting)(this)).DungeonSetting, ((PvpGameSetting)(other)).DungeonSetting) ? 12 : 3);
					break;
				case 18:
					return (byte)(1) != 0;
				case 26:
					return (byte)(0) != 0;
				case 27:
					num = ((((PvpGameSetting)(this)).RandomSeed != ((PvpGameSetting)(other)).RandomSeed) ? 25 : 0);
					break;
				case 5:
					num = ((other == this) ? 18 : 23);
					break;
				case 24:
					return (byte)(0) != 0;
				case 11:
					num = ((((PvpGameSetting)(this)).UseMnaSdk != ((PvpGameSetting)(other)).UseMnaSdk) ? 24 : 21);
					break;
				case 7:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 12;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 27:
					if (((PvpGameSetting)(this)).ClientFrameCacheSize != 0)
					{
						num = 5;
						continue;
					}
					goto IL_018c;
				case 17:
					num2 = ExprUtility.Xor((num2), (((PvpGameSetting)(this)).UseChecksum.GetHashCode()));
					goto IL_0174;
				case 16:
					num2 ^= ((PvpGameSetting)(this)).GameSid.GetHashCode();
					goto IL_0367;
				case 15:
					if (((PvpGameSetting)(this)).RandomSeed != 0)
					{
						num = 21;
						continue;
					}
					goto IL_0255;
				case 22:
					num2 ^= ((PvpGameSetting)(this)).UseMnaSdk.GetHashCode();
					goto IL_0132;
				case 25:
					num2 ^= customParamList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 6:
					num2 ^= ((PvpGameSetting)(this)).GameId.GetHashCode();
					goto IL_0409;
				case 0:
					if (((PvpGameSetting)(this)).CsFrameFactor != 0)
					{
						num = 14;
						continue;
					}
					goto IL_01e0;
				case 7:
					if (((PvpGameSetting)(this)).ClientLogSwitch)
					{
						num = 13;
						continue;
					}
					goto IL_0180;
				case 2:
					if (((PvpGameSetting)(this)).UseChecksum)
					{
						num = 17;
						continue;
					}
					goto IL_0174;
				case 5:
					num2 ^= ((PvpGameSetting)(this)).ClientFrameCacheSize.GetHashCode();
					goto IL_018c;
				case 19:
					if (((PvpGameSetting)(this)).UseMnaSdk)
					{
						num = 22;
						continue;
					}
					goto IL_0132;
				case 21:
					num2 ^= ((PvpGameSetting)(this)).RandomSeed.GetHashCode();
					goto IL_0255;
				case 8:
					if (((PvpGameSetting)(this)).FightType != 0)
					{
						num = 10;
						continue;
					}
					goto IL_029a;
				case 26:
					if (((PvpGameSetting)(this)).FightStartSkillCd != 0)
					{
						num = 20;
						continue;
					}
					goto IL_0337;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 4:
					num2 ^= ((PvpGameSetting)(this)).GamesvrUrl.GetHashCode();
					goto IL_0249;
				case 20:
					num2 ^= ((PvpGameSetting)(this)).FightStartSkillCd.GetHashCode();
					goto IL_0337;
				case 1:
					if (((PvpGameSetting)(this)).PvpBusid != 0)
					{
						num = 24;
						continue;
					}
					goto IL_00ea;
				case 18:
					num2 ^= ((PvpGameSetting)(this)).DungeonSetting.GetHashCode();
					goto IL_011a;
				case 24:
					num2 ^= ((PvpGameSetting)(this)).PvpBusid.GetHashCode();
					goto IL_00ea;
				case 13:
					num2 = ExprUtility.Xor((num2), (((PvpGameSetting)(this)).ClientLogSwitch.GetHashCode()));
					goto IL_0180;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((PvpGameSetting)(this)).GameId != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0409;
				case 10:
					num2 ^= ((PvpGameSetting)(this)).FightType.GetHashCode();
					goto IL_029a;
				case 11:
					if (((PvpGameSetting)(this)).GameSid != 0L)
					{
						num = 16;
						continue;
					}
					goto IL_0367;
				case 23:
					if (((ByteString)(((PvpGameSetting)(this)).GamesvrUrl)).Length != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0249;
				case 14:
					num2 ^= ((PvpGameSetting)(this)).CsFrameFactor.GetHashCode();
					goto IL_01e0;
				case 9:
					{
						if (dungeonSetting_ != null)
						{
							num = 18;
							continue;
						}
						goto IL_011a;
					}
					IL_0132:
					num = 8;
					continue;
					IL_011a:
					num = 1;
					continue;
					IL_00ea:
					num = 25;
					continue;
					IL_0249:
					num = 2;
					continue;
					IL_018c:
					num = 23;
					continue;
					IL_0337:
					num = 11;
					continue;
					IL_0255:
					num = 0;
					continue;
					IL_029a:
					num = 7;
					continue;
					IL_0367:
					num = 9;
					continue;
					IL_0180:
					num = 26;
					continue;
					IL_0174:
					num = 19;
					continue;
					IL_01e0:
					num = 27;
					continue;
					IL_0409:
					num = 15;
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
						goto __obf_state_94_default;
			__obf_state_94_22:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PvpGameSetting)(this)).RandomSeed));
				goto IL_048f;
			__obf_state_94_26:
				if (((PvpGameSetting)(this)).CsFrameFactor != 0)
				{
					goto __obf_state_94_21;
				}
				goto IL_00ac;
			__obf_state_94_25:
				if (((PvpGameSetting)(this)).UseChecksum)
				{
					goto __obf_state_94_4;
				}
				goto IL_04b0;
			__obf_state_94_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(42))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBytes((ByteString)(((PvpGameSetting)(this)).GamesvrUrl));
				goto IL_016d;
			__obf_state_94_default:
				if (((PvpGameSetting)(this)).GameId != 0)
				{
					goto __obf_state_94_3;
				}
				goto IL_04e6;
			__obf_state_94_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(136))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PvpGameSetting)(this)).PvpBusid));
				goto IL_02dc;
			__obf_state_94_14:
				((RepeatedField<IntKV>)(customParamList_)).WriteTo(ref output, (FieldCodec<IntKV>)(_repeated_customParamList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_94_13;
				}
				return;
			__obf_state_94_23:
				if (((PvpGameSetting)(this)).ClientLogSwitch)
				{
					goto __obf_state_94_2;
				}
				goto IL_0371;
			__obf_state_94_19:
				if (((PvpGameSetting)(this)).UseMnaSdk)
				{
					goto __obf_state_94_16;
				}
				goto IL_019e;
			__obf_state_94_24:
				if (((PvpGameSetting)(this)).ClientFrameCacheSize != 0)
				{
					goto __obf_state_94_12;
				}
				goto IL_0472;
			__obf_state_94_15:
				if (((PvpGameSetting)(this)).RandomSeed != 0)
				{
					goto __obf_state_94_22;
				}
				goto IL_048f;
			__obf_state_94_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-1630708005), (1630708093)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PvpGameSetting)(this)).FightStartSkillCd));
				goto IL_02bb;
			__obf_state_94_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt32((((PvpGameSetting)(this)).ClientFrameCacheSize));
				goto IL_0472;
			__obf_state_94_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt32((((PvpGameSetting)(this)).GameId));
				goto IL_04e6;
			__obf_state_94_21:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt32((((PvpGameSetting)(this)).CsFrameFactor));
				goto IL_00ac;
			__obf_state_94_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(122))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteMessage((IMessage)(((PvpGameSetting)(this)).DungeonSetting));
				goto IL_0366;
			__obf_state_94_11:
				if (((PvpGameSetting)(this)).GameSid != 0L)
				{
					goto __obf_state_94_18;
				}
				goto IL_04f1;
			__obf_state_94_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((PvpGameSetting)(this)).UseChecksum ? ((byte)1) : ((byte)0))) != 0);
				goto IL_04b0;
			__obf_state_94_27:
				if (dungeonSetting_ != null)
				{
					goto __obf_state_94_7;
				}
				goto IL_0366;
			__obf_state_94_13:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_94_9:
				if (((PvpGameSetting)(this)).FightType != 0)
				{
					goto __obf_state_94_17;
				}
				goto IL_0434;
			__obf_state_94_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((PvpGameSetting)(this)).UseMnaSdk ? ((byte)1) : ((byte)0))) != 0);
				goto IL_019e;
			__obf_state_94_6:
				if (((ByteString)(((PvpGameSetting)(this)).GamesvrUrl)).Length != 0)
				{
					goto __obf_state_94_8;
				}
				goto IL_016d;
			__obf_state_94_17:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((PvpGameSetting)(this)).FightType));
				goto IL_0434;
			__obf_state_94_10:
				if (((PvpGameSetting)(this)).PvpBusid != 0)
				{
					goto __obf_state_94_0;
				}
				goto IL_02dc;
			__obf_state_94_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteBool(((((PvpGameSetting)(this)).ClientLogSwitch ? ((byte)1) : ((byte)0))) != 0);
				goto IL_0371;
			__obf_state_94_18:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)104)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteUInt64((((PvpGameSetting)(this)).GameSid));
				goto IL_04f1;
			__obf_state_94_5:
				{
					if (((PvpGameSetting)(this)).FightStartSkillCd != 0)
					{
						goto __obf_state_94_1;
					}
					goto IL_02bb;
				}
			IL_02dc:
				goto __obf_state_94_14;
			IL_00ac:
				goto __obf_state_94_24;
			IL_04e6:
				goto __obf_state_94_15;
			IL_0434:
				goto __obf_state_94_23;
			IL_016d:
				goto __obf_state_94_25;
			IL_04f1:
				goto __obf_state_94_27;
			IL_0366:
				goto __obf_state_94_10;
			IL_02bb:
				goto __obf_state_94_11;
			IL_0472:
				goto __obf_state_94_6;
			IL_04b0:
				goto __obf_state_94_19;
			IL_019e:
				goto __obf_state_94_9;
			IL_0371:
				goto __obf_state_94_5;
			IL_048f:
				goto __obf_state_94_26;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 11;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 17:
					num2 += (1) + CodedOutputStream.ComputeBytesSize((ByteString)(((PvpGameSetting)(this)).GamesvrUrl));
					goto IL_0372;
				case 21:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((PvpGameSetting)(this)).RandomSeed))));
					goto IL_04bf;
				case 26:
					if (((PvpGameSetting)(this)).CsFrameFactor != 0)
					{
						num = 5;
						continue;
					}
					goto IL_01e5;
				case 13:
					if (dungeonSetting_ != null)
					{
						num = 20;
						continue;
					}
					goto IL_04b4;
				case 20:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeMessageSize((IMessage)(((PvpGameSetting)(this)).DungeonSetting))));
					goto IL_04b4;
				case 10:
					if (((PvpGameSetting)(this)).FightStartSkillCd != 0)
					{
						num = 6;
						continue;
					}
					goto IL_040a;
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((PvpGameSetting)(this)).FightType))));
					goto IL_03d4;
				case 25:
					if (((PvpGameSetting)(this)).GameSid != 0L)
					{
						num = 1;
						continue;
					}
					goto IL_0112;
				case 14:
					if (((PvpGameSetting)(this)).UseChecksum)
					{
						num = 22;
						continue;
					}
					goto IL_048a;
				case 24:
					num2 = ExprUtility.Add((num2), (2));
					goto IL_0238;
				case 16:
					if (((PvpGameSetting)(this)).FightType != 0)
					{
						num = 0;
						continue;
					}
					goto IL_03d4;
				case 8:
					if (((PvpGameSetting)(this)).RandomSeed != 0)
					{
						num = 21;
						continue;
					}
					goto IL_04bf;
				case 27:
					if (((PvpGameSetting)(this)).ClientFrameCacheSize != 0)
					{
						num = 7;
						continue;
					}
					goto IL_047f;
				case 22:
					num2 += 2;
					goto IL_048a;
				case 6:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((PvpGameSetting)(this)).FightStartSkillCd));
					goto IL_040a;
				case 12:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 19:
					num2 += ((RepeatedField<IntKV>)(customParamList_)).CalculateSize((FieldCodec<IntKV>)(_repeated_customParamList_codec));
					if (_unknownFields != null)
					{
						num = 12;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((PvpGameSetting)(this)).GameId != 0)
					{
						num = 3;
						continue;
					}
					goto IL_03be;
				case 1:
					num2 += (1) + CodedOutputStream.ComputeUInt64Size((((PvpGameSetting)(this)).GameSid));
					goto IL_0112;
				case 9:
					if (((PvpGameSetting)(this)).UseMnaSdk)
					{
						num = 4;
						continue;
					}
					goto IL_03df;
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeUInt32Size((((PvpGameSetting)(this)).GameId));
					goto IL_03be;
				case 4:
					num2 += 2;
					goto IL_03df;
				case 5:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeUInt32Size((((PvpGameSetting)(this)).CsFrameFactor))))));
					goto IL_01e5;
				case 7:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeUInt32Size((((PvpGameSetting)(this)).ClientFrameCacheSize))));
					goto IL_047f;
				case 2:
					if (((ByteString)(((PvpGameSetting)(this)).GamesvrUrl)).Length != 0)
					{
						num = 17;
						continue;
					}
					goto IL_0372;
				case 23:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeInt32Size((((PvpGameSetting)(this)).PvpBusid))));
					goto IL_02ac;
				case 18:
					if (((PvpGameSetting)(this)).PvpBusid != 0)
					{
						num = 23;
						continue;
					}
					goto IL_02ac;
				case 15:
					{
						if (((PvpGameSetting)(this)).ClientLogSwitch)
						{
							num = 24;
							continue;
						}
						goto IL_0238;
					}
					IL_04bf:
					num = 26;
					continue;
					IL_02ac:
					num = 19;
					continue;
					IL_040a:
					num = 25;
					continue;
					IL_03df:
					num = 16;
					continue;
					IL_03be:
					num = 8;
					continue;
					IL_04b4:
					num = 18;
					continue;
					IL_047f:
					num = 2;
					continue;
					IL_0372:
					num = 14;
					continue;
					IL_0238:
					num = 10;
					continue;
					IL_01e5:
					num = 27;
					continue;
					IL_048a:
					num = 9;
					continue;
					IL_0112:
					num = 13;
					continue;
					IL_03d4:
					num = 15;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(PvpGameSetting other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_95_default;
			__obf_state_95_0:
				if (((PvpGameSetting)(other)).GameSid != 0L)
				{
					goto __obf_state_95_17;
				}
				goto IL_00b2;
			__obf_state_95_2:
				if (((PvpGameSetting)(other)).ClientLogSwitch)
				{
					goto __obf_state_95_18;
				}
				goto IL_03c4;
			__obf_state_95_18:
				((PvpGameSetting)(this)).ClientLogSwitch = ((((PvpGameSetting)(other)).ClientLogSwitch ? ((byte)1) : ((byte)0))) != 0;
				goto IL_03c4;
			__obf_state_95_28:
				((PvpGameSetting)(this)).UseMnaSdk = ((((PvpGameSetting)(other)).UseMnaSdk ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0304;
			__obf_state_95_26:
				if (((PvpGameSetting)(other)).RandomSeed != 0)
				{
					goto __obf_state_95_11;
				}
				goto IL_02f9;
			__obf_state_95_21:
				((PvpGameSetting)(this)).UseChecksum = ((((PvpGameSetting)(other)).UseChecksum ? ((byte)1) : ((byte)0))) != 0;
				goto IL_0161;
			__obf_state_95_5:
				if (((PvpGameSetting)(other)).FightStartSkillCd != 0)
				{
					goto __obf_state_95_14;
				}
				goto IL_0095;
			__obf_state_95_27:
				if (((ByteString)(((PvpGameSetting)(other)).GamesvrUrl)).Length != 0)
				{
					goto __obf_state_95_8;
				}
				goto IL_030f;
			__obf_state_95_1:
				if (((PvpGameSetting)(other)).ClientFrameCacheSize != 0)
				{
					goto __obf_state_95_9;
				}
				goto IL_0358;
			__obf_state_95_24:
				((PvpGameSetting)(this)).DungeonSetting = (PvpGameDungeonSetting)(new PvpGameDungeonSetting());
				goto IL_0330;
			__obf_state_95_13:
				if (((PvpGameSetting)(other)).PvpBusid != 0)
				{
					goto __obf_state_95_16;
				}
				goto IL_011e;
			__obf_state_95_12:
				((PvpGameDungeonSetting)(((PvpGameSetting)(this)).DungeonSetting)).MergeFrom((PvpGameDungeonSetting)(((PvpGameSetting)(other)).DungeonSetting));
				goto IL_02cb;
			__obf_state_95_14:
				((PvpGameSetting)(this)).FightStartSkillCd = (((PvpGameSetting)(other)).FightStartSkillCd);
				goto IL_0095;
			__obf_state_95_4:
				if (other.dungeonSetting_ != null)
				{
					goto __obf_state_95_10;
				}
				goto IL_02cb;
			__obf_state_95_22:
				((PvpGameSetting)(this)).FightType = (((PvpGameSetting)(other)).FightType);
				goto IL_013e;
			__obf_state_95_9:
				((PvpGameSetting)(this)).ClientFrameCacheSize = (((PvpGameSetting)(other)).ClientFrameCacheSize);
				goto IL_0358;
			__obf_state_95_10:
				if (dungeonSetting_ == null)
				{
					goto __obf_state_95_24;
				}
				goto IL_0330;
			__obf_state_95_3:
				if (((PvpGameSetting)(other)).FightType != 0)
				{
					goto __obf_state_95_22;
				}
				goto IL_013e;
			__obf_state_95_25:
				((PvpGameSetting)(this)).GameId = (((PvpGameSetting)(other)).GameId);
				goto IL_0108;
			__obf_state_95_15:
				if (((PvpGameSetting)(other)).CsFrameFactor != 0)
				{
					goto __obf_state_95_7;
				}
				goto IL_0194;
			__obf_state_95_17:
				((PvpGameSetting)(this)).GameSid = (((PvpGameSetting)(other)).GameSid);
				goto IL_00b2;
			__obf_state_95_23:
				if (((PvpGameSetting)(other)).UseMnaSdk)
				{
					goto __obf_state_95_28;
				}
				goto IL_0304;
			__obf_state_95_16:
				((PvpGameSetting)(this)).PvpBusid = (((PvpGameSetting)(other)).PvpBusid);
				goto IL_011e;
			__obf_state_95_19:
				if (((PvpGameSetting)(other)).UseChecksum)
				{
					goto __obf_state_95_21;
				}
				goto IL_0161;
			__obf_state_95_default:
				if (((PvpGameSetting)(other)).GameId != 0)
				{
					goto __obf_state_95_25;
				}
				goto IL_0108;
			__obf_state_95_11:
				((PvpGameSetting)(this)).RandomSeed = (((PvpGameSetting)(other)).RandomSeed);
				goto IL_02f9;
			__obf_state_95_8:
				((PvpGameSetting)(this)).GamesvrUrl = (ByteString)(((PvpGameSetting)(other)).GamesvrUrl);
				goto IL_030f;
			__obf_state_95_7:
				((PvpGameSetting)(this)).CsFrameFactor = (((PvpGameSetting)(other)).CsFrameFactor);
				goto IL_0194;
			__obf_state_95_6:
				{
					((RepeatedField<IntKV>)(customParamList_)).Add((IEnumerable<IntKV>)(other.customParamList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0161:
				goto __obf_state_95_23;
			IL_0194:
				goto __obf_state_95_1;
			IL_0108:
				goto __obf_state_95_26;
			IL_02f9:
				goto __obf_state_95_15;
			IL_013e:
				goto __obf_state_95_2;
			IL_0304:
				goto __obf_state_95_3;
			IL_02cb:
				goto __obf_state_95_13;
			IL_011e:
				goto __obf_state_95_6;
			IL_0330:
				goto __obf_state_95_12;
			IL_0358:
				goto __obf_state_95_27;
			IL_00b2:
				goto __obf_state_95_4;
			IL_030f:
				goto __obf_state_95_19;
			IL_03c4:
				goto __obf_state_95_5;
			IL_0095:
				goto __obf_state_95_0;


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
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						((PvpGameSetting)(this)).DungeonSetting = (PvpGameDungeonSetting)(new PvpGameDungeonSetting());
						goto IL_0356;
					case 23:
						((PvpGameSetting)(this)).FightType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 31:
						((RepeatedField<IntKV>)(customParamList_)).AddEntriesFrom(ref input, (FieldCodec<IntKV>)(_repeated_customParamList_codec));
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 35;
						continue;
					case 11:
						num = ((num2 != (uint)16) ? 18 : 6);
						continue;
					case 6:
						((PvpGameSetting)(this)).RandomSeed = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 29:
						if (num2 == (uint)ExprUtility.Add((-890109571), (890109613)))
						{
							num = 14;
							continue;
						}
						goto IL_0432;
					case 9:
						num = ((num2 != (uint)80) ? 30 : 22);
						continue;
					case 25:
						num = ((num2 != (uint)64) ? 9 : 23);
						continue;
					case 13:
						num = ((num2 == (uint)(136)) ? 3 : 24);
						continue;
					case 16:
						((PvpGameSetting)(this)).GameId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt32());
						break;
					case 19:
						if (num2 != (uint)ExprUtility.Add((-2075063251), (2075063373)))
						{
							goto IL_0432;
						}
						num = 32;
						continue;
					case 21:
						((PvpGameSetting)(this)).CsFrameFactor = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt32());
						break;
					case 17:
						((PvpGameSetting)(this)).ClientFrameCacheSize = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt32());
						break;
					case 34:
						((PvpGameSetting)(this)).UseMnaSdk = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 32:
						if (dungeonSetting_ == null)
						{
							num = 2;
							continue;
						}
						goto IL_0356;
					case 10:
						((PvpGameSetting)(this)).GameSid = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadUInt64());
						break;
					default:
						num = ((num2 <= (uint)56) ? 5 : 7);
						continue;
					case 18:
						if (num2 != (uint)(24))
						{
							goto IL_0432;
						}
						num = 21;
						continue;
					case 27:
						((PvpGameSetting)(this)).UseChecksum = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 4:
						num = ((num2 != (uint)32) ? 29 : 17);
						continue;
					case 7:
						num = ((num2 > (uint)(88)) ? 8 : 25);
						continue;
					case 15:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 8:
						num = ((num2 <= (uint)ExprUtility.Add((-2075063251), (2075063373))) ? 26 : 13);
						continue;
					case 24:
						if (num2 == (uint)(146))
						{
							num = 31;
							continue;
						}
						goto IL_0432;
					case 3:
						((PvpGameSetting)(this)).PvpBusid = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						num = ((num2 != (uint)8) ? 11 : 16);
						continue;
					case 33:
						num = ((num2 > (uint)ExprUtility.Add((-890109571), (890109613))) ? 20 : 4);
						continue;
					case 30:
						if (num2 != (uint)(88))
						{
							goto IL_0432;
						}
						num = 28;
						continue;
					case 12:
						if (num2 == (uint)56)
						{
							num = 34;
							continue;
						}
						goto IL_0432;
					case 5:
						num = ((num2 > (uint)(24)) ? 33 : 1);
						continue;
					case 14:
						((PvpGameSetting)(this)).GamesvrUrl = (ByteString)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBytes());
						break;
					case 36:
						((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadMessage((IMessage)(((PvpGameSetting)(this)).DungeonSetting));
						break;
					case 22:
						((PvpGameSetting)(this)).ClientLogSwitch = ((((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadBool() ? ((byte)1) : ((byte)0))) != 0;
						break;
					case 28:
						((PvpGameSetting)(this)).FightStartSkillCd = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 20:
						num = ((num2 != (uint)(2107430259 ^ 0x7D9CD543)) ? 12 : 27);
						continue;
					case 26:
						{
							num = ((num2 != (uint)104) ? 19 : 10);
							continue;
						}
						IL_0356:
						num = 36;
						continue;
						IL_0432:
						num = 15;
						continue;
					}
					break;
				}
			}
		}
	}
}
