namespace Cfg.Cultivation
{
	public sealed class Reward : IMessage<Reward>, IMessage, IEquatable<Reward>, IDeepCloneable<Reward>, IBufferMessage
	{
		private static readonly MessageParser<Reward> _parser = new MessageParser<Reward>(() => new Reward());

		private UnknownFieldSet _unknownFields;

		public const int TypeFieldNumber = 1;

		private ERewardType type_;

		public const int RarityFieldNumber = 2;

		private ERewardRarityType rarity_;

		public const int RewardIDFieldNumber = 3;

		private int rewardID_;

		public const int NumFieldNumber = 4;

		private int num_;

		public const int GainTypeFieldNumber = 5;

		private ERewardGainType gainType_;

		public const int GlobalFieldNumber = 6;

		private int global_;

		public const int TextIDFieldNumber = 7;

		private int textID_;

		[DebuggerNonUserCode]
		public static MessageParser<Reward> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCultivationReflection.Descriptor)).MessageTypes[17];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Cultivation.Reward.Descriptor;

		[DebuggerNonUserCode]
		public ERewardType Type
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
		public ERewardRarityType Rarity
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
		public int RewardID
		{
			get
			{
				return rewardID_;
			}
			set
			{
				rewardID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Num
		{
			get
			{
				return num_;
			}
			set
			{
				num_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ERewardGainType GainType
		{
			get
			{
				return gainType_;
			}
			set
			{
				gainType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Global
		{
			get
			{
				return global_;
			}
			set
			{
				global_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int TextID
		{
			get
			{
				return textID_;
			}
			set
			{
				textID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public Reward()
		{
		}

		[DebuggerNonUserCode]
		public Reward(Reward other)
			: this()
		{
			type_ = other.type_;
			rarity_ = other.rarity_;
			rewardID_ = other.rewardID_;
			num_ = other.num_;
			gainType_ = other.gainType_;
			global_ = other.global_;
			textID_ = other.textID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public Reward Clone()
		{
			return new Reward(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Cultivation.Reward)(this)).Equals((Cfg.Cultivation.Reward)(other as Reward));
		}

		[DebuggerNonUserCode]
		public bool Equals(Reward other)
		{
			int num = ((other != null) ? 5 : 6);
			while (true)
			{
				switch (num)
				{
				case 14:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 17:
					num = ((((Cfg.Cultivation.Reward)(this)).Rarity == ((Cfg.Cultivation.Reward)(other)).Rarity) ? 11 : 7);
					break;
				case 3:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 12:
					return (byte)(0) != 0;
				case 4:
					num = ((((Cfg.Cultivation.Reward)(this)).TextID != ((Cfg.Cultivation.Reward)(other)).TextID) ? 3 : 1);
					break;
				case 11:
					num = ((((Cfg.Cultivation.Reward)(this)).RewardID == ((Cfg.Cultivation.Reward)(other)).RewardID) ? 10 : 15);
					break;
				case 2:
					num = ((((Cfg.Cultivation.Reward)(this)).Type == ((Cfg.Cultivation.Reward)(other)).Type) ? 17 : 8);
					break;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 16:
					num = ((((Cfg.Cultivation.Reward)(this)).Global == ((Cfg.Cultivation.Reward)(other)).Global) ? 4 : 12);
					break;
				case 13:
					return (byte)(0) != 0;
				case 10:
					num = ((((Cfg.Cultivation.Reward)(this)).Num != ((Cfg.Cultivation.Reward)(other)).Num) ? 14 : 9);
					break;
				case 5:
					num = ((other != this) ? 2 : 0);
					break;
				case 15:
					return (byte)(0) != 0;
				case 9:
					num = ((((Cfg.Cultivation.Reward)(this)).GainType == ((Cfg.Cultivation.Reward)(other)).GainType) ? 16 : 13);
					break;
				case 7:
					return (byte)(0) != 0;
				case 1:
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
				case 8:
					if (((Cfg.Cultivation.Reward)(this)).Global != 0)
					{
						num = 12;
						continue;
					}
					goto IL_01c9;
				case 9:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 10:
					if (((Cfg.Cultivation.Reward)(this)).Num != 0)
					{
						num = 13;
						continue;
					}
					goto IL_011b;
				case 11:
					num2 ^= ((Cfg.Cultivation.Reward)(this)).TextID.GetHashCode();
					goto IL_0287;
				case 15:
					if (((Cfg.Cultivation.Reward)(this)).Rarity != ERewardRarityType.Rarity0)
					{
						num = 6;
						continue;
					}
					goto IL_010f;
				case 1:
					if (((Cfg.Cultivation.Reward)(this)).RewardID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0065;
				case 14:
					if (((Cfg.Cultivation.Reward)(this)).GainType != ERewardGainType.Increase)
					{
						num = 7;
						continue;
					}
					goto IL_005c;
				case 0:
					num2 ^= ((Cfg.Cultivation.Reward)(this)).RewardID.GetHashCode();
					goto IL_0065;
				case 6:
					num2 ^= ((Cfg.Cultivation.Reward)(this)).Rarity.GetHashCode();
					goto IL_010f;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.Cultivation.Reward)(this)).Type != ERewardType.Fans)
					{
						num = 3;
						continue;
					}
					goto IL_01e1;
				case 12:
					num2 ^= ((Cfg.Cultivation.Reward)(this)).Global.GetHashCode();
					goto IL_01c9;
				case 5:
					if (((Cfg.Cultivation.Reward)(this)).TextID != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0287;
				case 13:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.Reward)(this)).Num.GetHashCode()));
					goto IL_011b;
				case 7:
					num2 = ExprUtility.Xor((num2), (((Cfg.Cultivation.Reward)(this)).GainType.GetHashCode()));
					goto IL_005c;
				case 3:
					{
						num2 ^= ((Cfg.Cultivation.Reward)(this)).Type.GetHashCode();
						goto IL_01e1;
					}
					IL_011b:
					num = 14;
					continue;
					IL_01e1:
					num = 15;
					continue;
					IL_005c:
					num = 8;
					continue;
					IL_0065:
					num = 10;
					continue;
					IL_01c9:
					num = 5;
					continue;
					IL_010f:
					num = 1;
					continue;
					IL_0287:
					num = 9;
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
						goto __obf_state_935_default;
			__obf_state_935_0:
				if (_unknownFields != null)
				{
					goto __obf_state_935_1;
				}
				return;
			__obf_state_935_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((878968331), (-878968291)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Cultivation.Reward)(this)).GainType));
				goto IL_0255;
			__obf_state_935_12:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.Reward)(this)).RewardID));
				goto IL_0260;
			__obf_state_935_14:
				if (((Cfg.Cultivation.Reward)(this)).GainType != ERewardGainType.Increase)
				{
					goto __obf_state_935_7;
				}
				goto IL_0255;
			__obf_state_935_9:
				if (((Cfg.Cultivation.Reward)(this)).Num != 0)
				{
					goto __obf_state_935_8;
				}
				goto IL_0217;
			__obf_state_935_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((2107430259), (2107430211)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.Reward)(this)).Global));
				goto IL_00a6;
			__obf_state_935_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_935_10:
				if (((Cfg.Cultivation.Reward)(this)).RewardID != 0)
				{
					goto __obf_state_935_12;
				}
				goto IL_0260;
			__obf_state_935_5:
				if (((Cfg.Cultivation.Reward)(this)).TextID != 0)
				{
					goto __obf_state_935_11;
				}
				goto IL_009b;
			__obf_state_935_default:
				if (((Cfg.Cultivation.Reward)(this)).Type != ERewardType.Fans)
				{
					goto __obf_state_935_3;
				}
				goto IL_010a;
			__obf_state_935_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Cultivation.Reward)(this)).Rarity));
				goto IL_0185;
			__obf_state_935_15:
				if (((Cfg.Cultivation.Reward)(this)).Rarity != ERewardRarityType.Rarity0)
				{
					goto __obf_state_935_4;
				}
				goto IL_0185;
			__obf_state_935_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.Reward)(this)).Num));
				goto IL_0217;
			__obf_state_935_6:
				if (((Cfg.Cultivation.Reward)(this)).Global != 0)
				{
					goto __obf_state_935_13;
				}
				goto IL_00a6;
			__obf_state_935_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Cultivation.Reward)(this)).Type));
				goto IL_010a;
			__obf_state_935_11:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Cultivation.Reward)(this)).TextID));
					goto IL_009b;
				}
			IL_0185:
				goto __obf_state_935_10;
			IL_010a:
				goto __obf_state_935_15;
			IL_0260:
				goto __obf_state_935_9;
			IL_009b:
				goto __obf_state_935_0;
			IL_00a6:
				goto __obf_state_935_5;
			IL_0255:
				goto __obf_state_935_6;
			IL_0217:
				goto __obf_state_935_14;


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
				case 7:
					if (((Cfg.Cultivation.Reward)(this)).Rarity != ERewardRarityType.Rarity0)
					{
						num = 11;
						continue;
					}
					goto IL_027d;
				case 12:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.Reward)(this)).TextID))))));
					goto IL_01b3;
				case 10:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Cultivation.Reward)(this)).GainType))));
					goto IL_006e;
				case 0:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					if (((Cfg.Cultivation.Reward)(this)).Global != 0)
					{
						num = 5;
						continue;
					}
					goto IL_02fe;
				case 15:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 5:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.Reward)(this)).Global))));
					goto IL_02fe;
				case 11:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Cultivation.Reward)(this)).Rarity));
					goto IL_027d;
				case 9:
					if (((Cfg.Cultivation.Reward)(this)).GainType != ERewardGainType.Increase)
					{
						num = 10;
						continue;
					}
					goto IL_006e;
				case 8:
					if (((Cfg.Cultivation.Reward)(this)).Num != 0)
					{
						num = 6;
						continue;
					}
					goto IL_02e8;
				case 14:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.Reward)(this)).RewardID));
					goto IL_02b4;
				case 4:
					if (((Cfg.Cultivation.Reward)(this)).RewardID != 0)
					{
						num = 14;
						continue;
					}
					goto IL_02b4;
				case 3:
					if (((Cfg.Cultivation.Reward)(this)).TextID != 0)
					{
						num = 12;
						continue;
					}
					goto IL_01b3;
				case 6:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Cultivation.Reward)(this)).Num));
					goto IL_02e8;
				default:
					num2 = 0;
					if (((Cfg.Cultivation.Reward)(this)).Type != ERewardType.Fans)
					{
						num = 13;
						continue;
					}
					goto IL_0103;
				case 13:
					{
						num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Cultivation.Reward)(this)).Type));
						goto IL_0103;
					}
					IL_0103:
					num = 7;
					continue;
					IL_006e:
					num = 2;
					continue;
					IL_02b4:
					num = 8;
					continue;
					IL_02e8:
					num = 9;
					continue;
					IL_01b3:
					num = 15;
					continue;
					IL_027d:
					num = 4;
					continue;
					IL_02fe:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(Reward other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_936_default;
			__obf_state_936_13:
				((Cfg.Cultivation.Reward)(this)).Type = (Cfg.Cultivation.ERewardType)((int)((Cfg.Cultivation.Reward)(other)).Type);
				goto IL_01d4;
			__obf_state_936_5:
				((Cfg.Cultivation.Reward)(this)).Rarity = (Cfg.Cultivation.ERewardRarityType)((int)((Cfg.Cultivation.Reward)(other)).Rarity);
				goto IL_00c5;
			__obf_state_936_9:
				if (((Cfg.Cultivation.Reward)(other)).Rarity != ERewardRarityType.Rarity0)
				{
					goto __obf_state_936_5;
				}
				goto IL_00c5;
			__obf_state_936_12:
				((Cfg.Cultivation.Reward)(this)).RewardID = (((Cfg.Cultivation.Reward)(other)).RewardID);
				goto IL_01c1;
			__obf_state_936_2:
				if (((Cfg.Cultivation.Reward)(other)).RewardID != 0)
				{
					goto __obf_state_936_12;
				}
				goto IL_01c1;
			__obf_state_936_8:
				((Cfg.Cultivation.Reward)(this)).Num = (((Cfg.Cultivation.Reward)(other)).Num);
				goto IL_0101;
			__obf_state_936_4:
				((Cfg.Cultivation.Reward)(this)).TextID = (((Cfg.Cultivation.Reward)(other)).TextID);
				goto IL_0075;
			__obf_state_936_14:
				if (((Cfg.Cultivation.Reward)(other)).TextID != 0)
				{
					goto __obf_state_936_4;
				}
				goto IL_0075;
			__obf_state_936_3:
				if (((Cfg.Cultivation.Reward)(other)).Global != 0)
				{
					goto __obf_state_936_7;
				}
				goto IL_0175;
			__obf_state_936_default:
				if (((Cfg.Cultivation.Reward)(other)).Type != ERewardType.Fans)
				{
					goto __obf_state_936_13;
				}
				goto IL_01d4;
			__obf_state_936_7:
				((Cfg.Cultivation.Reward)(this)).Global = (((Cfg.Cultivation.Reward)(other)).Global);
				goto IL_0175;
			__obf_state_936_1:
				if (((Cfg.Cultivation.Reward)(other)).Num != 0)
				{
					goto __obf_state_936_8;
				}
				goto IL_0101;
			__obf_state_936_0:
				((Cfg.Cultivation.Reward)(this)).GainType = (Cfg.Cultivation.ERewardGainType)((int)((Cfg.Cultivation.Reward)(other)).GainType);
				goto IL_00af;
			__obf_state_936_11:
				if (((Cfg.Cultivation.Reward)(other)).GainType != ERewardGainType.Increase)
				{
					goto __obf_state_936_0;
				}
				goto IL_00af;
			__obf_state_936_6:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_01c1:
				goto __obf_state_936_1;
			IL_00af:
				goto __obf_state_936_3;
			IL_01d4:
				goto __obf_state_936_9;
			IL_0175:
				goto __obf_state_936_14;
			IL_00c5:
				goto __obf_state_936_2;
			IL_0075:
				goto __obf_state_936_6;
			IL_0101:
				goto __obf_state_936_11;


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
				int num = 7;
				while (true)
				{
					switch (num)
					{
					case 7:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 17;
						continue;
					case 13:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 3:
						num = ((num2 > (uint)(40)) ? 0 : 8);
						continue;
					case 9:
						((Cfg.Cultivation.Reward)(this)).Type = (Cfg.Cultivation.ERewardType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 0:
						num = ((num2 == (uint)(2107430259 ^ 0x7D9CD543)) ? 14 : 1);
						continue;
					case 15:
						num = ((num2 != (uint)8) ? 2 : 9);
						continue;
					case 5:
						if (num2 != (uint)(24))
						{
							goto IL_00f7;
						}
						num = 11;
						continue;
					case 6:
						((Cfg.Cultivation.Reward)(this)).Rarity = (Cfg.Cultivation.ERewardRarityType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 12:
						if (num2 == (uint)(40))
						{
							num = 16;
							continue;
						}
						goto IL_00f7;
					case 11:
						((Cfg.Cultivation.Reward)(this)).RewardID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						if (num2 == (uint)56)
						{
							num = 4;
							continue;
						}
						goto IL_00f7;
					case 16:
						((Cfg.Cultivation.Reward)(this)).GainType = (Cfg.Cultivation.ERewardGainType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					default:
						num = ((num2 > (uint)(24)) ? 3 : 15);
						continue;
					case 8:
						num = ((num2 != (uint)32) ? 12 : 10);
						continue;
					case 10:
						((Cfg.Cultivation.Reward)(this)).Num = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						num = ((num2 != (uint)16) ? 5 : 6);
						continue;
					case 4:
						((Cfg.Cultivation.Reward)(this)).TextID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 14:
						{
							((Cfg.Cultivation.Reward)(this)).Global = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_00f7:
						num = 13;
						continue;
					}
					break;
				}
			}
		}
	}
}
