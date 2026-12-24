namespace Cfg.Commoneffect
{
	public sealed class LiveGuestAssistEffect : IMessage<LiveGuestAssistEffect>, IMessage, IEquatable<LiveGuestAssistEffect>, IDeepCloneable<LiveGuestAssistEffect>, IBufferMessage
	{
		private static readonly MessageParser<LiveGuestAssistEffect> _parser = new MessageParser<LiveGuestAssistEffect>(() => new LiveGuestAssistEffect());

		private UnknownFieldSet _unknownFields;

		public const int IpIdFieldNumber = 1;

		private global::Cfg.IpCharacter.IPCharacterEnum ipId_;

		public const int ThanksStoryLogicIdFieldNumber = 2;

		private int thanksStoryLogicId_;

		public const int PigeonStoryLogicIdFieldNumber = 3;

		private int pigeonStoryLogicId_;

		public const int DebutStoryLogicIdFieldNumber = 4;

		private int debutStoryLogicId_;

		public const int MedalGameFieldNumber = 5;

		private int medalGame_;

		public const int MedalTalkFieldNumber = 6;

		private int medalTalk_;

		public const int MedalSingFieldNumber = 7;

		private int medalSing_;

		public const int MedalDanceFieldNumber = 8;

		private int medalDance_;

		[DebuggerNonUserCode]
		public static MessageParser<LiveGuestAssistEffect> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[ExprUtility.Xor((-1372218489), (-1372218429))];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.LiveGuestAssistEffect.Descriptor;

		[DebuggerNonUserCode]
		public global::Cfg.IpCharacter.IPCharacterEnum IpId
		{
			get
			{
				return ipId_;
			}
			set
			{
				ipId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ThanksStoryLogicId
		{
			get
			{
				return thanksStoryLogicId_;
			}
			set
			{
				thanksStoryLogicId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int PigeonStoryLogicId
		{
			get
			{
				return pigeonStoryLogicId_;
			}
			set
			{
				pigeonStoryLogicId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int DebutStoryLogicId
		{
			get
			{
				return debutStoryLogicId_;
			}
			set
			{
				debutStoryLogicId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MedalGame
		{
			get
			{
				return medalGame_;
			}
			set
			{
				medalGame_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MedalTalk
		{
			get
			{
				return medalTalk_;
			}
			set
			{
				medalTalk_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MedalSing
		{
			get
			{
				return medalSing_;
			}
			set
			{
				medalSing_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MedalDance
		{
			get
			{
				return medalDance_;
			}
			set
			{
				medalDance_ = value;
			}
		}

		[DebuggerNonUserCode]
		public LiveGuestAssistEffect()
		{
		}

		[DebuggerNonUserCode]
		public LiveGuestAssistEffect(LiveGuestAssistEffect other)
			: this()
		{
			ipId_ = other.ipId_;
			thanksStoryLogicId_ = other.thanksStoryLogicId_;
			pigeonStoryLogicId_ = other.pigeonStoryLogicId_;
			debutStoryLogicId_ = other.debutStoryLogicId_;
			medalGame_ = other.medalGame_;
			medalTalk_ = other.medalTalk_;
			medalSing_ = other.medalSing_;
			medalDance_ = other.medalDance_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public LiveGuestAssistEffect Clone()
		{
			return new LiveGuestAssistEffect(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).Equals((Cfg.Commoneffect.LiveGuestAssistEffect)(other as LiveGuestAssistEffect));
		}

		[DebuggerNonUserCode]
		public bool Equals(LiveGuestAssistEffect other)
		{
			int num = ((other == null) ? 7 : 0);
			while (true)
			{
				switch (num)
				{
				case 14:
					num = ((((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).MedalTalk == ((Cfg.Commoneffect.LiveGuestAssistEffect)(other)).MedalTalk) ? 6 : 17);
					break;
				case 9:
					num = ((((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).MedalDance == ((Cfg.Commoneffect.LiveGuestAssistEffect)(other)).MedalDance) ? 16 : 10);
					break;
				case 0:
					num = ((other != this) ? 8 : 15);
					break;
				case 2:
					num = ((((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).ThanksStoryLogicId == ((Cfg.Commoneffect.LiveGuestAssistEffect)(other)).ThanksStoryLogicId) ? 4 : 1);
					break;
				case 18:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).PigeonStoryLogicId == ((Cfg.Commoneffect.LiveGuestAssistEffect)(other)).PigeonStoryLogicId) ? 19 : 5);
					break;
				case 12:
					return (byte)(0) != 0;
				case 17:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 6:
					num = ((((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).MedalSing == ((Cfg.Commoneffect.LiveGuestAssistEffect)(other)).MedalSing) ? 9 : 13);
					break;
				case 5:
					return (byte)(0) != 0;
				case 8:
					num = ((((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).IpId != ((Cfg.Commoneffect.LiveGuestAssistEffect)(other)).IpId) ? 18 : 2);
					break;
				case 3:
					num = ((((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).MedalGame != ((Cfg.Commoneffect.LiveGuestAssistEffect)(other)).MedalGame) ? 12 : 14);
					break;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 13:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 15:
					return (byte)(1) != 0;
				case 11:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 19:
					num = ((((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).DebutStoryLogicId != ((Cfg.Commoneffect.LiveGuestAssistEffect)(other)).DebutStoryLogicId) ? 11 : 3);
					break;
				case 16:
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
				case 10:
					if (((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).MedalTalk != 0)
					{
						num = 8;
						continue;
					}
					goto IL_008e;
				case 4:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).MedalSing.GetHashCode()));
					goto IL_0156;
				case 15:
					num2 ^= ((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).IpId.GetHashCode();
					goto IL_00a9;
				default:
					num2 = 1;
					if (((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 15;
						continue;
					}
					goto IL_00a9;
				case 11:
					if (((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).ThanksStoryLogicId != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0205;
				case 17:
					if (((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).MedalSing != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0156;
				case 5:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 14:
					num2 ^= ((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).MedalDance.GetHashCode();
					goto IL_007b;
				case 8:
					num2 ^= ((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).MedalTalk.GetHashCode();
					goto IL_008e;
				case 16:
					num2 ^= ((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).PigeonStoryLogicId.GetHashCode();
					goto IL_0083;
				case 3:
					if (((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).MedalDance != 0)
					{
						num = 14;
						continue;
					}
					goto IL_007b;
				case 12:
					if (((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).PigeonStoryLogicId != 0)
					{
						num = 16;
						continue;
					}
					goto IL_0083;
				case 2:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).ThanksStoryLogicId.GetHashCode()));
					goto IL_0205;
				case 13:
					num2 ^= ((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).MedalGame.GetHashCode();
					goto IL_023c;
				case 7:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).DebutStoryLogicId.GetHashCode()));
					goto IL_00eb;
				case 6:
					if (((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).DebutStoryLogicId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_00eb;
				case 9:
					{
						if (((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).MedalGame != 0)
						{
							num = 13;
							continue;
						}
						goto IL_023c;
					}
					IL_00a9:
					num = 11;
					continue;
					IL_00eb:
					num = 9;
					continue;
					IL_023c:
					num = 10;
					continue;
					IL_0156:
					num = 3;
					continue;
					IL_0083:
					num = 6;
					continue;
					IL_007b:
					num = 4;
					continue;
					IL_008e:
					num = 17;
					continue;
					IL_0205:
					num = 12;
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
						goto __obf_state_1151_default;
			__obf_state_1151_0:
				if (((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).ThanksStoryLogicId != 0)
				{
					goto __obf_state_1151_14;
				}
				goto IL_01ae;
			__obf_state_1151_4:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1151_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((878968331), (-878968291)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).MedalGame));
				goto IL_00e6;
			__obf_state_1151_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).DebutStoryLogicId));
				goto IL_02bb;
			__obf_state_1151_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).IpId));
				goto IL_0107;
			__obf_state_1151_11:
				if (((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).MedalTalk != 0)
				{
					goto __obf_state_1151_6;
				}
				goto IL_031f;
			__obf_state_1151_default:
				if (((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_1151_15;
				}
				goto IL_0107;
			__obf_state_1151_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).MedalSing));
				goto IL_015e;
			__obf_state_1151_12:
				if (((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).DebutStoryLogicId != 0)
				{
					goto __obf_state_1151_7;
				}
				goto IL_02bb;
			__obf_state_1151_9:
				if (((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).MedalSing != 0)
				{
					goto __obf_state_1151_16;
				}
				goto IL_015e;
			__obf_state_1151_13:
				if (((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).MedalDance != 0)
				{
					goto __obf_state_1151_10;
				}
				goto IL_01f0;
			__obf_state_1151_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).PigeonStoryLogicId));
				goto IL_024a;
			__obf_state_1151_5:
				if (((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).MedalGame != 0)
				{
					goto __obf_state_1151_3;
				}
				goto IL_00e6;
			__obf_state_1151_17:
				if (_unknownFields != null)
				{
					goto __obf_state_1151_4;
				}
				return;
			__obf_state_1151_14:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).ThanksStoryLogicId));
				goto IL_01ae;
			__obf_state_1151_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).MedalDance));
				goto IL_01f0;
			__obf_state_1151_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).MedalTalk));
				goto IL_031f;
			__obf_state_1151_2:
				{
					if (((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).PigeonStoryLogicId != 0)
					{
						goto __obf_state_1151_1;
					}
					goto IL_024a;
				}
			IL_0107:
				goto __obf_state_1151_0;
			IL_02bb:
				goto __obf_state_1151_5;
			IL_024a:
				goto __obf_state_1151_12;
			IL_01f0:
				goto __obf_state_1151_17;
			IL_00e6:
				goto __obf_state_1151_11;
			IL_015e:
				goto __obf_state_1151_13;
			IL_01ae:
				goto __obf_state_1151_2;
			IL_031f:
				goto __obf_state_1151_9;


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
				case 8:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).MedalTalk));
					goto IL_0232;
				default:
					num2 = 0;
					if (((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
					{
						num = 6;
						continue;
					}
					goto IL_00a6;
				case 6:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).IpId))));
					goto IL_00a6;
				case 5:
					if (((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).ThanksStoryLogicId != 0)
					{
						num = 7;
						continue;
					}
					goto IL_02b8;
				case 13:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).MedalGame))));
					goto IL_032d;
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).DebutStoryLogicId));
					goto IL_0186;
				case 3:
					if (((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).PigeonStoryLogicId != 0)
					{
						num = 14;
						continue;
					}
					goto IL_01e6;
				case 9:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).ThanksStoryLogicId));
					goto IL_02b8;
				case 14:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).PigeonStoryLogicId));
					goto IL_01e6;
				case 17:
					if (((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).MedalGame != 0)
					{
						num = 13;
						continue;
					}
					goto IL_032d;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).MedalDance))))));
					goto IL_01b2;
				case 12:
					if (((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).MedalSing != 0)
					{
						num = 15;
						continue;
					}
					goto IL_0338;
				case 15:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).MedalSing));
					goto IL_0338;
				case 16:
					if (((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).DebutStoryLogicId != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0186;
				case 2:
					if (((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).MedalDance != 0)
					{
						num = 4;
						continue;
					}
					goto IL_01b2;
				case 10:
					if (((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).MedalTalk != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0232;
				case 11:
					{
						if (_unknownFields != null)
						{
							num = 9;
							continue;
						}
						break;
					}
					IL_02b8:
					num = 3;
					continue;
					IL_0338:
					num = 2;
					continue;
					IL_01b2:
					num = 11;
					continue;
					IL_0232:
					num = 12;
					continue;
					IL_00a6:
					num = 5;
					continue;
					IL_01e6:
					num = 16;
					continue;
					IL_0186:
					num = 17;
					continue;
					IL_032d:
					num = 10;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(LiveGuestAssistEffect other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1152_default;
			__obf_state_1152_6:
				((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).DebutStoryLogicId = (((Cfg.Commoneffect.LiveGuestAssistEffect)(other)).DebutStoryLogicId);
				goto IL_01c9;
			__obf_state_1152_13:
				if (((Cfg.Commoneffect.LiveGuestAssistEffect)(other)).MedalTalk != 0)
				{
					goto __obf_state_1152_4;
				}
				goto IL_0266;
			__obf_state_1152_7:
				((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).ThanksStoryLogicId = (((Cfg.Commoneffect.LiveGuestAssistEffect)(other)).ThanksStoryLogicId);
				goto IL_005a;
			__obf_state_1152_10:
				((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).MedalDance = (((Cfg.Commoneffect.LiveGuestAssistEffect)(other)).MedalDance);
				goto IL_0179;
			__obf_state_1152_9:
				if (((Cfg.Commoneffect.LiveGuestAssistEffect)(other)).MedalDance != 0)
				{
					goto __obf_state_1152_10;
				}
				goto IL_0179;
			__obf_state_1152_12:
				((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).MedalGame = (((Cfg.Commoneffect.LiveGuestAssistEffect)(other)).MedalGame);
				goto IL_008d;
			__obf_state_1152_8:
				if (((Cfg.Commoneffect.LiveGuestAssistEffect)(other)).MedalSing != 0)
				{
					goto __obf_state_1152_0;
				}
				goto IL_015e;
			__obf_state_1152_0:
				((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).MedalSing = (((Cfg.Commoneffect.LiveGuestAssistEffect)(other)).MedalSing);
				goto IL_015e;
			__obf_state_1152_15:
				((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).PigeonStoryLogicId = (((Cfg.Commoneffect.LiveGuestAssistEffect)(other)).PigeonStoryLogicId);
				goto IL_006a;
			__obf_state_1152_default:
				if (((Cfg.Commoneffect.LiveGuestAssistEffect)(other)).IpId != global::Cfg.IpCharacter.IPCharacterEnum.None)
				{
					goto __obf_state_1152_14;
				}
				goto IL_0238;
			__obf_state_1152_16:
				if (((Cfg.Commoneffect.LiveGuestAssistEffect)(other)).PigeonStoryLogicId != 0)
				{
					goto __obf_state_1152_15;
				}
				goto IL_006a;
			__obf_state_1152_1:
				if (((Cfg.Commoneffect.LiveGuestAssistEffect)(other)).ThanksStoryLogicId != 0)
				{
					goto __obf_state_1152_7;
				}
				goto IL_005a;
			__obf_state_1152_4:
				((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).MedalTalk = (((Cfg.Commoneffect.LiveGuestAssistEffect)(other)).MedalTalk);
				goto IL_0266;
			__obf_state_1152_3:
				if (((Cfg.Commoneffect.LiveGuestAssistEffect)(other)).DebutStoryLogicId != 0)
				{
					goto __obf_state_1152_6;
				}
				goto IL_01c9;
			__obf_state_1152_11:
				if (((Cfg.Commoneffect.LiveGuestAssistEffect)(other)).MedalGame != 0)
				{
					goto __obf_state_1152_12;
				}
				goto IL_008d;
			__obf_state_1152_14:
				((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)((int)((Cfg.Commoneffect.LiveGuestAssistEffect)(other)).IpId);
				goto IL_0238;
			__obf_state_1152_5:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0179:
				goto __obf_state_1152_5;
			IL_005a:
				goto __obf_state_1152_16;
			IL_01c9:
				goto __obf_state_1152_11;
			IL_0238:
				goto __obf_state_1152_1;
			IL_006a:
				goto __obf_state_1152_3;
			IL_0266:
				goto __obf_state_1152_8;
			IL_015e:
				goto __obf_state_1152_9;
			IL_008d:
				goto __obf_state_1152_13;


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
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 15:
						((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).MedalGame = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						if (num2 != (uint)16)
						{
							goto IL_02d2;
						}
						num = 9;
						continue;
					case 11:
						((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).MedalDance = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						if (num2 == (uint)(2107430259 ^ 0x7D9CD543))
						{
							num = 18;
							continue;
						}
						goto IL_02d2;
					case 19:
						num = ((num2 == (uint)(24)) ? 16 : 17);
						continue;
					case 9:
						((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).ThanksStoryLogicId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 > (uint)32) ? 13 : 3);
						continue;
					case 8:
						((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).DebutStoryLogicId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						num = ((num2 <= (uint)16) ? 0 : 19);
						continue;
					case 17:
						if (num2 != (uint)32)
						{
							goto IL_02d2;
						}
						num = 8;
						continue;
					case 10:
						((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).MedalSing = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 20:
						((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).IpId = (Cfg.IpCharacter.IPCharacterEnum)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 5:
						if (num2 == (uint)64)
						{
							num = 11;
							continue;
						}
						goto IL_02d2;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 2;
							continue;
						}
						return;
					case 18:
						((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).MedalTalk = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 13:
						num = ((num2 <= (uint)(2107430259 ^ 0x7D9CD543)) ? 4 : 12);
						continue;
					case 14:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 4:
						num = ((num2 != (uint)(40)) ? 6 : 15);
						continue;
					case 0:
						num = ((num2 == (uint)8) ? 20 : 7);
						continue;
					case 12:
						num = ((num2 != (uint)56) ? 5 : 10);
						continue;
					case 16:
						{
							((Cfg.Commoneffect.LiveGuestAssistEffect)(this)).PigeonStoryLogicId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_02d2:
						num = 14;
						continue;
					}
					break;
				}
			}
		}
	}
}
