namespace Cfg.Assist
{
	public sealed class CAssistConf : IMessage<CAssistConf>, IMessage, IEquatable<CAssistConf>, IDeepCloneable<CAssistConf>, IBufferMessage
	{
		private static readonly MessageParser<CAssistConf> _parser = new MessageParser<CAssistConf>(() => new CAssistConf());

		private UnknownFieldSet _unknownFields;

		public const int CardIdFieldNumber = 1;

		private int cardId_;

		public const int NameFieldNumber = 2;

		private string name_ = "";

		public const int CardArtworkFieldNumber = 3;

		private string cardArtwork_ = "";

		public const int RarityFieldNumber = 4;

		private CardRarityEnum rarity_;

		public const int MaxLevelFieldNumber = 5;

		private int maxLevel_;

		public const int DescFieldNumber = 6;

		private string desc_ = "";

		public const int EffectDescFieldNumber = 7;

		private string effectDesc_ = "";

		public const int ShouldPushFieldNumber = 8;

		private int shouldPush_;

		public const int ExchangeFieldNumber = 9;

		private int exchange_;

		public const int ExchangeCountFieldNumber = 10;

		private int exchangeCount_;

		public const int AssistEffectIdFieldNumber = 11;

		private int assistEffectId_;

		public const int AssistStarListFieldNumber = 12;

		private static readonly FieldCodec<CAssistStarCfg> _repeated_assistStarList_codec = FieldCodec.ForMessage(((uint)98), (MessageParser<Cfg.Assist.CAssistStarCfg>)(Cfg.Assist.CAssistStarCfg.Parser));

		private readonly RepeatedField<CAssistStarCfg> assistStarList_ = new RepeatedField<CAssistStarCfg>();

		[DebuggerNonUserCode]
		public static MessageParser<CAssistConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgAssistReflection.Descriptor)).MessageTypes[ExprUtility.Multiply((-1691519837), (0))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Assist.CAssistConf.Descriptor;

		[DebuggerNonUserCode]
		public int CardId
		{
			get
			{
				return cardId_;
			}
			set
			{
				cardId_ = value;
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
		public string CardArtwork
		{
			get
			{
				return cardArtwork_;
			}
			set
			{
				cardArtwork_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public CardRarityEnum Rarity
		{
			get
			{
				return rarity_;
			}
			set
			{
				rarity_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MaxLevel
		{
			get
			{
				return maxLevel_;
			}
			set
			{
				maxLevel_ = value;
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
		public string EffectDesc
		{
			get
			{
				return effectDesc_;
			}
			set
			{
				effectDesc_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int ShouldPush
		{
			get
			{
				return shouldPush_;
			}
			set
			{
				shouldPush_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Exchange
		{
			get
			{
				return exchange_;
			}
			set
			{
				exchange_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ExchangeCount
		{
			get
			{
				return exchangeCount_;
			}
			set
			{
				exchangeCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int AssistEffectId
		{
			get
			{
				return assistEffectId_;
			}
			set
			{
				assistEffectId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<CAssistStarCfg> AssistStarList => assistStarList_;

		[DebuggerNonUserCode]
		public CAssistConf()
		{
		}

		[DebuggerNonUserCode]
		public CAssistConf(CAssistConf other)
			: this()
		{
			cardId_ = other.cardId_;
			name_ = other.name_;
			cardArtwork_ = other.cardArtwork_;
			rarity_ = other.rarity_;
			maxLevel_ = other.maxLevel_;
			desc_ = other.desc_;
			effectDesc_ = other.effectDesc_;
			shouldPush_ = other.shouldPush_;
			exchange_ = other.exchange_;
			exchangeCount_ = other.exchangeCount_;
			assistEffectId_ = other.assistEffectId_;
			assistStarList_ = ((RepeatedField<Cfg.Assist.CAssistStarCfg>)(other.assistStarList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CAssistConf Clone()
		{
			return new CAssistConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Assist.CAssistConf)(this)).Equals((Cfg.Assist.CAssistConf)(other as CAssistConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(CAssistConf other)
		{
			int num = ((other == null) ? 17 : 2);
			while (true)
			{
				switch (num)
				{
				case 13:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 22:
					num = ((!(((Cfg.Assist.CAssistConf)(this)).CardArtwork != ((Cfg.Assist.CAssistConf)(other)).CardArtwork)) ? 15 : 24);
					break;
				case 19:
					num = ((((Cfg.Assist.CAssistConf)(this)).EffectDesc != ((Cfg.Assist.CAssistConf)(other)).EffectDesc) ? 21 : 7);
					break;
				case 18:
					num = ((((Cfg.Assist.CAssistConf)(this)).Name != ((Cfg.Assist.CAssistConf)(other)).Name) ? 10 : 22);
					break;
				case 15:
					num = ((((Cfg.Assist.CAssistConf)(this)).Rarity == ((Cfg.Assist.CAssistConf)(other)).Rarity) ? 6 : 0);
					break;
				case 24:
					return (byte)(0) != 0;
				case 10:
					return (byte)(0) != 0;
				case 4:
					num = ((((Cfg.Assist.CAssistConf)(this)).AssistEffectId == ((Cfg.Assist.CAssistConf)(other)).AssistEffectId) ? 27 : 26);
					break;
				case 25:
					num = ((((Cfg.Assist.CAssistConf)(this)).Desc != ((Cfg.Assist.CAssistConf)(other)).Desc) ? 16 : 19);
					break;
				case 21:
					return (byte)(0) != 0;
				case 7:
					num = ((((Cfg.Assist.CAssistConf)(this)).ShouldPush != ((Cfg.Assist.CAssistConf)(other)).ShouldPush) ? 9 : 23);
					break;
				case 14:
					num = ((((Cfg.Assist.CAssistConf)(this)).CardId != ((Cfg.Assist.CAssistConf)(other)).CardId) ? 1 : 18);
					break;
				case 23:
					num = ((((Cfg.Assist.CAssistConf)(this)).Exchange != ((Cfg.Assist.CAssistConf)(other)).Exchange) ? 13 : 11);
					break;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(1) != 0;
				case 16:
					return (byte)(0) != 0;
				case 6:
					num = ((((Cfg.Assist.CAssistConf)(this)).MaxLevel != ((Cfg.Assist.CAssistConf)(other)).MaxLevel) ? 12 : 25);
					break;
				case 20:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 8:
					return (byte)(0) != 0;
				case 26:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 2:
					num = ((other != this) ? 14 : 3);
					break;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 12:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 27:
					num = ((!((RepeatedField<Cfg.Assist.CAssistStarCfg>)(assistStarList_)).Equals((RepeatedField<Cfg.Assist.CAssistStarCfg>)(other.assistStarList_))) ? 20 : 5);
					break;
				case 11:
					num = ((((Cfg.Assist.CAssistConf)(this)).ExchangeCount != ((Cfg.Assist.CAssistConf)(other)).ExchangeCount) ? 8 : 4);
					break;
				case 5:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 20;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 17:
					if (((Cfg.Assist.CAssistConf)(this)).Exchange != 0)
					{
						num = 11;
						continue;
					}
					goto IL_00f7;
				case 18:
					if (((Cfg.Assist.CAssistConf)(this)).Name.Length != 0)
					{
						num = 6;
						continue;
					}
					goto IL_03ad;
				case 19:
					num2 ^= ((Cfg.Assist.CAssistConf)(this)).Rarity.GetHashCode();
					goto IL_01c4;
				case 7:
					num2 ^= ((Cfg.Assist.CAssistConf)(this)).CardArtwork.GetHashCode();
					goto IL_025e;
				case 15:
					num2 ^= ((Cfg.Assist.CAssistConf)(this)).Desc.GetHashCode();
					goto IL_0387;
				default:
					num2 = 1;
					if (((Cfg.Assist.CAssistConf)(this)).CardId != 0)
					{
						num = 16;
						continue;
					}
					goto IL_02a4;
				case 12:
					num2 ^= ((Cfg.Assist.CAssistConf)(this)).ShouldPush.GetHashCode();
					goto IL_00ec;
				case 0:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 11:
					num2 ^= ((Cfg.Assist.CAssistConf)(this)).Exchange.GetHashCode();
					goto IL_00f7;
				case 23:
					num2 ^= ((Cfg.Assist.CAssistConf)(this)).MaxLevel.GetHashCode();
					goto IL_015c;
				case 2:
					if (((Cfg.Assist.CAssistConf)(this)).ShouldPush != 0)
					{
						num = 12;
						continue;
					}
					goto IL_00ec;
				case 14:
					num2 ^= ((Cfg.Assist.CAssistConf)(this)).EffectDesc.GetHashCode();
					goto IL_023e;
				case 1:
					num2 = ExprUtility.Xor((num2), (((Cfg.Assist.CAssistConf)(this)).AssistEffectId.GetHashCode()));
					goto IL_0228;
				case 10:
					if (((Cfg.Assist.CAssistConf)(this)).Desc.Length != 0)
					{
						num = 15;
						continue;
					}
					goto IL_0387;
				case 6:
					num2 ^= ((Cfg.Assist.CAssistConf)(this)).Name.GetHashCode();
					goto IL_03ad;
				case 21:
					if (((Cfg.Assist.CAssistConf)(this)).MaxLevel != 0)
					{
						num = 23;
						continue;
					}
					goto IL_015c;
				case 8:
					if (((Cfg.Assist.CAssistConf)(this)).AssistEffectId != 0)
					{
						num = 1;
						continue;
					}
					goto IL_0228;
				case 5:
					if (((Cfg.Assist.CAssistConf)(this)).CardArtwork.Length != 0)
					{
						num = 7;
						continue;
					}
					goto IL_025e;
				case 3:
					if (((Cfg.Assist.CAssistConf)(this)).Rarity != CardRarityEnum.None)
					{
						num = 19;
						continue;
					}
					goto IL_01c4;
				case 4:
					num2 ^= assistStarList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 22:
					if (((Cfg.Assist.CAssistConf)(this)).EffectDesc.Length != 0)
					{
						num = 14;
						continue;
					}
					goto IL_023e;
				case 16:
					num2 = ExprUtility.Xor((num2), (((Cfg.Assist.CAssistConf)(this)).CardId.GetHashCode()));
					goto IL_02a4;
				case 13:
					num2 ^= ((Cfg.Assist.CAssistConf)(this)).ExchangeCount.GetHashCode();
					goto IL_0130;
				case 9:
					{
						if (((Cfg.Assist.CAssistConf)(this)).ExchangeCount != 0)
						{
							num = 13;
							continue;
						}
						goto IL_0130;
					}
					IL_0130:
					num = 8;
					continue;
					IL_0387:
					num = 22;
					continue;
					IL_025e:
					num = 3;
					continue;
					IL_01c4:
					num = 21;
					continue;
					IL_00f7:
					num = 9;
					continue;
					IL_0228:
					num = 4;
					continue;
					IL_023e:
					num = 2;
					continue;
					IL_03ad:
					num = 5;
					continue;
					IL_015c:
					num = 10;
					continue;
					IL_00ec:
					num = 17;
					continue;
					IL_02a4:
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
						goto __obf_state_1423_default;
			__obf_state_1423_3:
				if (((Cfg.Assist.CAssistConf)(this)).ShouldPush != 0)
				{
					goto __obf_state_1423_16;
				}
				goto IL_0265;
			__obf_state_1423_17:
				if (((Cfg.Assist.CAssistConf)(this)).MaxLevel != 0)
				{
					goto __obf_state_1423_5;
				}
				goto IL_033c;
			__obf_state_1423_7:
				if (((Cfg.Assist.CAssistConf)(this)).Exchange != 0)
				{
					goto __obf_state_1423_10;
				}
				goto IL_0347;
			__obf_state_1423_9:
				if (((Cfg.Assist.CAssistConf)(this)).CardArtwork.Length != 0)
				{
					goto __obf_state_1423_11;
				}
				goto IL_02f7;
			__obf_state_1423_4:
				((RepeatedField<Cfg.Assist.CAssistStarCfg>)(assistStarList_)).WriteTo(ref output, (FieldCodec<Cfg.Assist.CAssistStarCfg>)(_repeated_assistStarList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_1423_0;
				}
				return;
			__obf_state_1423_0:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1423_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(58))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Assist.CAssistConf)(this)).EffectDesc));
				goto IL_047a;
			__obf_state_1423_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((2138361805), (-2138361779)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Assist.CAssistConf)(this)).CardArtwork));
				goto IL_02f7;
			__obf_state_1423_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Assist.CAssistConf)(this)).ShouldPush));
				goto IL_0265;
			__obf_state_1423_22:
				if (((Cfg.Assist.CAssistConf)(this)).ExchangeCount != 0)
				{
					goto __obf_state_1423_19;
				}
				goto IL_0116;
			__obf_state_1423_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)18)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Assist.CAssistConf)(this)).Name));
				goto IL_0248;
			__obf_state_1423_14:
				if (((Cfg.Assist.CAssistConf)(this)).AssistEffectId != 0)
				{
					goto __obf_state_1423_20;
				}
				goto IL_0189;
			__obf_state_1423_default:
				if (((Cfg.Assist.CAssistConf)(this)).CardId != 0)
				{
					goto __obf_state_1423_23;
				}
				goto IL_02a1;
			__obf_state_1423_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Assist.CAssistConf)(this)).MaxLevel));
				goto IL_033c;
			__obf_state_1423_21:
				if (((Cfg.Assist.CAssistConf)(this)).EffectDesc.Length != 0)
				{
					goto __obf_state_1423_8;
				}
				goto IL_047a;
			__obf_state_1423_20:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(88))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Assist.CAssistConf)(this)).AssistEffectId));
				goto IL_0189;
			__obf_state_1423_2:
				if (((Cfg.Assist.CAssistConf)(this)).Rarity != CardRarityEnum.None)
				{
					goto __obf_state_1423_13;
				}
				goto IL_03c7;
			__obf_state_1423_1:
				if (((Cfg.Assist.CAssistConf)(this)).Name.Length != 0)
				{
					goto __obf_state_1423_12;
				}
				goto IL_0248;
			__obf_state_1423_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Assist.CAssistConf)(this)).Exchange));
				goto IL_0347;
			__obf_state_1423_6:
				if (((Cfg.Assist.CAssistConf)(this)).Desc.Length != 0)
				{
					goto __obf_state_1423_15;
				}
				goto IL_0302;
			__obf_state_1423_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Assist.CAssistConf)(this)).Rarity));
				goto IL_03c7;
			__obf_state_1423_23:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Assist.CAssistConf)(this)).CardId));
				goto IL_02a1;
			__obf_state_1423_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(50))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Assist.CAssistConf)(this)).Desc));
				goto IL_0302;
			__obf_state_1423_19:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Assist.CAssistConf)(this)).ExchangeCount));
					goto IL_0116;
				}
			IL_0302:
				goto __obf_state_1423_21;
			IL_033c:
				goto __obf_state_1423_6;
			IL_02f7:
				goto __obf_state_1423_2;
			IL_03c7:
				goto __obf_state_1423_17;
			IL_02a1:
				goto __obf_state_1423_1;
			IL_0347:
				goto __obf_state_1423_22;
			IL_0189:
				goto __obf_state_1423_4;
			IL_0248:
				goto __obf_state_1423_9;
			IL_0116:
				goto __obf_state_1423_14;
			IL_047a:
				goto __obf_state_1423_3;
			IL_0265:
				goto __obf_state_1423_7;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 17;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 14:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Assist.CAssistConf)(this)).EffectDesc))));
					goto IL_0187;
				case 23:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Assist.CAssistConf)(this)).AssistEffectId));
					goto IL_029d;
				case 0:
					if (((Cfg.Assist.CAssistConf)(this)).Desc.Length != 0)
					{
						num = 8;
						continue;
					}
					goto IL_00ed;
				case 22:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeStringSize((string)(((Cfg.Assist.CAssistConf)(this)).Name))));
					goto IL_0478;
				case 13:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((Cfg.Assist.CAssistConf)(this)).CardArtwork))));
					goto IL_02c8;
				case 16:
					if (((Cfg.Assist.CAssistConf)(this)).ExchangeCount != 0)
					{
						num = 15;
						continue;
					}
					goto IL_026a;
				case 8:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Assist.CAssistConf)(this)).Desc));
					goto IL_00ed;
				case 4:
					if (((Cfg.Assist.CAssistConf)(this)).EffectDesc.Length != 0)
					{
						num = 14;
						continue;
					}
					goto IL_0187;
				case 18:
					if (((Cfg.Assist.CAssistConf)(this)).ShouldPush != 0)
					{
						num = 19;
						continue;
					}
					goto IL_014a;
				case 21:
					if (((Cfg.Assist.CAssistConf)(this)).Exchange != 0)
					{
						num = 9;
						continue;
					}
					goto IL_00d7;
				case 3:
					if (((Cfg.Assist.CAssistConf)(this)).AssistEffectId != 0)
					{
						num = 23;
						continue;
					}
					goto IL_029d;
				case 11:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Assist.CAssistConf)(this)).MaxLevel));
					goto IL_00cc;
				case 12:
					num2 += ((RepeatedField<Cfg.Assist.CAssistStarCfg>)(assistStarList_)).CalculateSize((FieldCodec<Cfg.Assist.CAssistStarCfg>)(_repeated_assistStarList_codec));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 5:
					if (((Cfg.Assist.CAssistConf)(this)).MaxLevel != 0)
					{
						num = 11;
						continue;
					}
					goto IL_00cc;
				case 7:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Assist.CAssistConf)(this)).CardId))));
					goto IL_03fd;
				case 9:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Assist.CAssistConf)(this)).Exchange));
					goto IL_00d7;
				case 2:
					if (((Cfg.Assist.CAssistConf)(this)).Name.Length != 0)
					{
						num = 22;
						continue;
					}
					goto IL_0478;
				case 15:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Assist.CAssistConf)(this)).ExchangeCount))));
					goto IL_026a;
				case 6:
					if (((Cfg.Assist.CAssistConf)(this)).CardArtwork.Length != 0)
					{
						num = 13;
						continue;
					}
					goto IL_02c8;
				case 20:
					if (((Cfg.Assist.CAssistConf)(this)).Rarity != CardRarityEnum.None)
					{
						num = 10;
						continue;
					}
					goto IL_0408;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.Assist.CAssistConf)(this)).CardId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_03fd;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 19:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Assist.CAssistConf)(this)).ShouldPush));
					goto IL_014a;
				case 10:
					{
						num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Assist.CAssistConf)(this)).Rarity))));
						goto IL_0408;
					}
					IL_026a:
					num = 3;
					continue;
					IL_0408:
					num = 5;
					continue;
					IL_02c8:
					num = 20;
					continue;
					IL_03fd:
					num = 2;
					continue;
					IL_0478:
					num = 6;
					continue;
					IL_00cc:
					num = 0;
					continue;
					IL_0187:
					num = 18;
					continue;
					IL_00ed:
					num = 4;
					continue;
					IL_00d7:
					num = 16;
					continue;
					IL_014a:
					num = 21;
					continue;
					IL_029d:
					num = 12;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CAssistConf other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1424_default;
			__obf_state_1424_20:
				((Cfg.Assist.CAssistConf)(this)).CardId = (((Cfg.Assist.CAssistConf)(other)).CardId);
				goto IL_036d;
			__obf_state_1424_2:
				((Cfg.Assist.CAssistConf)(this)).Rarity = (Cfg.Assist.CardRarityEnum)((int)((Cfg.Assist.CAssistConf)(other)).Rarity);
				goto IL_0077;
			__obf_state_1424_default:
				if (((Cfg.Assist.CAssistConf)(other)).CardId != 0)
				{
					goto __obf_state_1424_20;
				}
				goto IL_036d;
			__obf_state_1424_13:
				if (((Cfg.Assist.CAssistConf)(other)).Name.Length != 0)
				{
					goto __obf_state_1424_10;
				}
				goto IL_02cb;
			__obf_state_1424_3:
				((Cfg.Assist.CAssistConf)(this)).ShouldPush = (((Cfg.Assist.CAssistConf)(other)).ShouldPush);
				goto IL_02ec;
			__obf_state_1424_7:
				if (((Cfg.Assist.CAssistConf)(other)).EffectDesc.Length != 0)
				{
					goto __obf_state_1424_19;
				}
				goto IL_02e1;
			__obf_state_1424_16:
				((Cfg.Assist.CAssistConf)(this)).ExchangeCount = (((Cfg.Assist.CAssistConf)(other)).ExchangeCount);
				goto IL_0122;
			__obf_state_1424_19:
				((Cfg.Assist.CAssistConf)(this)).EffectDesc = (string)(((Cfg.Assist.CAssistConf)(other)).EffectDesc);
				goto IL_02e1;
			__obf_state_1424_8:
				if (((Cfg.Assist.CAssistConf)(other)).AssistEffectId != 0)
				{
					goto __obf_state_1424_12;
				}
				goto IL_00f1;
			__obf_state_1424_9:
				if (((Cfg.Assist.CAssistConf)(other)).Rarity != CardRarityEnum.None)
				{
					goto __obf_state_1424_2;
				}
				goto IL_0077;
			__obf_state_1424_18:
				if (((Cfg.Assist.CAssistConf)(other)).MaxLevel != 0)
				{
					goto __obf_state_1424_15;
				}
				goto IL_007f;
			__obf_state_1424_21:
				if (((Cfg.Assist.CAssistConf)(other)).ExchangeCount != 0)
				{
					goto __obf_state_1424_16;
				}
				goto IL_0122;
			__obf_state_1424_14:
				((Cfg.Assist.CAssistConf)(this)).CardArtwork = (string)(((Cfg.Assist.CAssistConf)(other)).CardArtwork);
				goto IL_00a2;
			__obf_state_1424_0:
				if (((Cfg.Assist.CAssistConf)(other)).Exchange != 0)
				{
					goto __obf_state_1424_1;
				}
				goto IL_01b7;
			__obf_state_1424_4:
				if (((Cfg.Assist.CAssistConf)(other)).ShouldPush != 0)
				{
					goto __obf_state_1424_3;
				}
				goto IL_02ec;
			__obf_state_1424_10:
				((Cfg.Assist.CAssistConf)(this)).Name = (string)(((Cfg.Assist.CAssistConf)(other)).Name);
				goto IL_02cb;
			__obf_state_1424_15:
				((Cfg.Assist.CAssistConf)(this)).MaxLevel = (((Cfg.Assist.CAssistConf)(other)).MaxLevel);
				goto IL_007f;
			__obf_state_1424_22:
				if (((Cfg.Assist.CAssistConf)(other)).Desc.Length != 0)
				{
					goto __obf_state_1424_5;
				}
				goto IL_0272;
			__obf_state_1424_1:
				((Cfg.Assist.CAssistConf)(this)).Exchange = (((Cfg.Assist.CAssistConf)(other)).Exchange);
				goto IL_01b7;
			__obf_state_1424_5:
				((Cfg.Assist.CAssistConf)(this)).Desc = (string)(((Cfg.Assist.CAssistConf)(other)).Desc);
				goto IL_0272;
			__obf_state_1424_11:
				if (((Cfg.Assist.CAssistConf)(other)).CardArtwork.Length != 0)
				{
					goto __obf_state_1424_14;
				}
				goto IL_00a2;
			__obf_state_1424_12:
				((Cfg.Assist.CAssistConf)(this)).AssistEffectId = (((Cfg.Assist.CAssistConf)(other)).AssistEffectId);
				goto IL_00f1;
			__obf_state_1424_6:
				{
					((RepeatedField<Cfg.Assist.CAssistStarCfg>)(assistStarList_)).Add((IEnumerable<Cfg.Assist.CAssistStarCfg>)(other.assistStarList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_02ec:
				goto __obf_state_1424_0;
			IL_0272:
				goto __obf_state_1424_7;
			IL_01b7:
				goto __obf_state_1424_21;
			IL_00a2:
				goto __obf_state_1424_9;
			IL_02cb:
				goto __obf_state_1424_11;
			IL_007f:
				goto __obf_state_1424_22;
			IL_036d:
				goto __obf_state_1424_13;
			IL_00f1:
				goto __obf_state_1424_6;
			IL_0122:
				goto __obf_state_1424_8;
			IL_0077:
				goto __obf_state_1424_18;
			IL_02e1:
				goto __obf_state_1424_4;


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
				int num = 27;
				while (true)
				{
					switch (num)
					{
					case 28:
						((Cfg.Assist.CAssistConf)(this)).AssistEffectId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						((Cfg.Assist.CAssistConf)(this)).CardArtwork = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 1:
						((Cfg.Assist.CAssistConf)(this)).Exchange = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 8:
						num = ((num2 > (uint)72) ? 16 : 26);
						continue;
					case 3:
						num = ((num2 != (uint)(40)) ? 23 : 0);
						continue;
					case 10:
						((Cfg.Assist.CAssistConf)(this)).ShouldPush = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 27:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 6;
						continue;
					case 23:
						if (num2 == (uint)(50))
						{
							num = 12;
							continue;
						}
						goto IL_0176;
					case 21:
						if (num2 != (uint)72)
						{
							goto IL_0176;
						}
						num = 1;
						continue;
					case 18:
						((RepeatedField<Cfg.Assist.CAssistStarCfg>)(assistStarList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.Assist.CAssistStarCfg>)(_repeated_assistStarList_codec));
						break;
					case 12:
						((Cfg.Assist.CAssistConf)(this)).Desc = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 15:
						num = ((num2 > (uint)ExprUtility.Add((2138361805), (-2138361779))) ? 17 : 19);
						continue;
					case 2:
						if (num2 != (uint)(26))
						{
							goto IL_0176;
						}
						num = 4;
						continue;
					case 13:
						num = ((num2 == (uint)18) ? 24 : 2);
						continue;
					case 0:
						((Cfg.Assist.CAssistConf)(this)).MaxLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 17:
						num = ((num2 != (uint)32) ? 3 : 7);
						continue;
					case 7:
						((Cfg.Assist.CAssistConf)(this)).Rarity = (Cfg.Assist.CardRarityEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 25:
						if (num2 == (uint)98)
						{
							num = 18;
							continue;
						}
						goto IL_0176;
					default:
						num = ((num2 > (uint)ExprUtility.Multiply((204414885), (71198922))) ? 8 : 15);
						continue;
					case 9:
						num = ((num2 == (uint)64) ? 10 : 21);
						continue;
					case 26:
						num = ((num2 == (uint)(58)) ? 22 : 9);
						continue;
					case 22:
						((Cfg.Assist.CAssistConf)(this)).EffectDesc = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 11:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 16:
						num = ((num2 == (uint)80) ? 14 : 5);
						continue;
					case 5:
						num = ((num2 == (uint)ExprUtility.Add((-1630708005), (1630708093))) ? 28 : 25);
						continue;
					case 14:
						((Cfg.Assist.CAssistConf)(this)).ExchangeCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 20:
						((Cfg.Assist.CAssistConf)(this)).CardId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 24:
						((Cfg.Assist.CAssistConf)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 19:
						{
							num = ((num2 == (uint)8) ? 20 : 13);
							continue;
						}
						IL_0176:
						num = 11;
						continue;
					}
					break;
				}
			}
		}
	}
}
