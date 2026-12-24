namespace Cfg.Commoneffect
{
	public sealed class StockInvestmentEffect : IMessage<StockInvestmentEffect>, IMessage, IEquatable<StockInvestmentEffect>, IDeepCloneable<StockInvestmentEffect>, IBufferMessage
	{
		private static readonly MessageParser<StockInvestmentEffect> _parser = new MessageParser<StockInvestmentEffect>(() => new StockInvestmentEffect());

		private UnknownFieldSet _unknownFields;

		public const int WinPointsModifyTypeFieldNumber = 1;

		private global::Cfg.Cultivation.EValueModifierType winPointsModifyType_;

		public const int WinPointsValueFieldNumber = 2;

		private int winPointsValue_;

		public const int WinFansModifyTypeFieldNumber = 3;

		private global::Cfg.Cultivation.EValueModifierType winFansModifyType_;

		public const int WinFansValueFieldNumber = 4;

		private int winFansValue_;

		public const int LosePointsModifyTypeFieldNumber = 5;

		private global::Cfg.Cultivation.EValueModifierType losePointsModifyType_;

		public const int LosePointsValueFieldNumber = 6;

		private int losePointsValue_;

		public const int LoseFansModifyTypeFieldNumber = 7;

		private global::Cfg.Cultivation.EValueModifierType loseFansModifyType_;

		public const int LoseFansValueFieldNumber = 8;

		private int loseFansValue_;

		[DebuggerNonUserCode]
		public static MessageParser<StockInvestmentEffect> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[70];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.StockInvestmentEffect.Descriptor;

		[DebuggerNonUserCode]
		public global::Cfg.Cultivation.EValueModifierType WinPointsModifyType
		{
			get
			{
				return winPointsModifyType_;
			}
			set
			{
				winPointsModifyType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int WinPointsValue
		{
			get
			{
				return winPointsValue_;
			}
			set
			{
				winPointsValue_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Cultivation.EValueModifierType WinFansModifyType
		{
			get
			{
				return winFansModifyType_;
			}
			set
			{
				winFansModifyType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int WinFansValue
		{
			get
			{
				return winFansValue_;
			}
			set
			{
				winFansValue_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Cultivation.EValueModifierType LosePointsModifyType
		{
			get
			{
				return losePointsModifyType_;
			}
			set
			{
				losePointsModifyType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int LosePointsValue
		{
			get
			{
				return losePointsValue_;
			}
			set
			{
				losePointsValue_ = value;
			}
		}

		[DebuggerNonUserCode]
		public global::Cfg.Cultivation.EValueModifierType LoseFansModifyType
		{
			get
			{
				return loseFansModifyType_;
			}
			set
			{
				loseFansModifyType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int LoseFansValue
		{
			get
			{
				return loseFansValue_;
			}
			set
			{
				loseFansValue_ = value;
			}
		}

		[DebuggerNonUserCode]
		public StockInvestmentEffect()
		{
		}

		[DebuggerNonUserCode]
		public StockInvestmentEffect(StockInvestmentEffect other)
			: this()
		{
			winPointsModifyType_ = other.winPointsModifyType_;
			winPointsValue_ = other.winPointsValue_;
			winFansModifyType_ = other.winFansModifyType_;
			winFansValue_ = other.winFansValue_;
			losePointsModifyType_ = other.losePointsModifyType_;
			losePointsValue_ = other.losePointsValue_;
			loseFansModifyType_ = other.loseFansModifyType_;
			loseFansValue_ = other.loseFansValue_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public StockInvestmentEffect Clone()
		{
			return new StockInvestmentEffect(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.StockInvestmentEffect)(this)).Equals((Cfg.Commoneffect.StockInvestmentEffect)(other as StockInvestmentEffect));
		}

		[DebuggerNonUserCode]
		public bool Equals(StockInvestmentEffect other)
		{
			int num = ((other != null) ? 12 : 2);
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((((Cfg.Commoneffect.StockInvestmentEffect)(this)).LoseFansValue == ((Cfg.Commoneffect.StockInvestmentEffect)(other)).LoseFansValue) ? 14 : 17);
					break;
				case 15:
					num = ((((Cfg.Commoneffect.StockInvestmentEffect)(this)).LosePointsValue == ((Cfg.Commoneffect.StockInvestmentEffect)(other)).LosePointsValue) ? 16 : 9);
					break;
				case 10:
					return (byte)(0) != 0;
				case 7:
					num = ((((Cfg.Commoneffect.StockInvestmentEffect)(this)).WinFansModifyType != ((Cfg.Commoneffect.StockInvestmentEffect)(other)).WinFansModifyType) ? 0 : 5);
					break;
				case 11:
					return (byte)(0) != 0;
				case 18:
					num = ((((Cfg.Commoneffect.StockInvestmentEffect)(this)).WinPointsModifyType != ((Cfg.Commoneffect.StockInvestmentEffect)(other)).WinPointsModifyType) ? 10 : 6);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(0) != 0;
				case 19:
					return (byte)(1) != 0;
				case 13:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 9:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = ((((Cfg.Commoneffect.StockInvestmentEffect)(this)).WinPointsValue == ((Cfg.Commoneffect.StockInvestmentEffect)(other)).WinPointsValue) ? 7 : 13);
					break;
				case 12:
					num = ((other != this) ? 18 : 19);
					break;
				case 8:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					num = ((((Cfg.Commoneffect.StockInvestmentEffect)(this)).LosePointsModifyType == ((Cfg.Commoneffect.StockInvestmentEffect)(other)).LosePointsModifyType) ? 15 : 11);
					break;
				case 16:
					num = ((((Cfg.Commoneffect.StockInvestmentEffect)(this)).LoseFansModifyType != ((Cfg.Commoneffect.StockInvestmentEffect)(other)).LoseFansModifyType) ? 8 : 4);
					break;
				case 5:
					num = ((((Cfg.Commoneffect.StockInvestmentEffect)(this)).WinFansValue != ((Cfg.Commoneffect.StockInvestmentEffect)(other)).WinFansValue) ? 3 : 1);
					break;
				case 17:
					return (byte)(0) != 0;
				case 14:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 9;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 14:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoneffect.StockInvestmentEffect)(this)).LoseFansModifyType.GetHashCode()));
					goto IL_013e;
				case 15:
					num2 ^= ((Cfg.Commoneffect.StockInvestmentEffect)(this)).LosePointsValue.GetHashCode();
					goto IL_0206;
				case 7:
					num2 ^= ((Cfg.Commoneffect.StockInvestmentEffect)(this)).WinFansModifyType.GetHashCode();
					goto IL_00d2;
				case 3:
					num2 ^= ((Cfg.Commoneffect.StockInvestmentEffect)(this)).WinPointsValue.GetHashCode();
					goto IL_025d;
				case 16:
					if (((Cfg.Commoneffect.StockInvestmentEffect)(this)).LosePointsValue != 0)
					{
						num = 15;
						continue;
					}
					goto IL_0206;
				default:
					num2 = 1;
					if (((Cfg.Commoneffect.StockInvestmentEffect)(this)).WinPointsModifyType != global::Cfg.Cultivation.EValueModifierType.EmptyPlaceholder)
					{
						num = 2;
						continue;
					}
					goto IL_0211;
				case 2:
					num2 ^= ((Cfg.Commoneffect.StockInvestmentEffect)(this)).WinPointsModifyType.GetHashCode();
					goto IL_0211;
				case 10:
					num2 ^= ((Cfg.Commoneffect.StockInvestmentEffect)(this)).WinFansValue.GetHashCode();
					goto IL_00bc;
				case 4:
					if (((Cfg.Commoneffect.StockInvestmentEffect)(this)).WinFansModifyType != global::Cfg.Cultivation.EValueModifierType.EmptyPlaceholder)
					{
						num = 7;
						continue;
					}
					goto IL_00d2;
				case 1:
					if (((Cfg.Commoneffect.StockInvestmentEffect)(this)).LoseFansModifyType != global::Cfg.Cultivation.EValueModifierType.EmptyPlaceholder)
					{
						num = 14;
						continue;
					}
					goto IL_013e;
				case 6:
					num2 ^= ((Cfg.Commoneffect.StockInvestmentEffect)(this)).LoseFansValue.GetHashCode();
					goto IL_010a;
				case 0:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 5:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 11:
					if (((Cfg.Commoneffect.StockInvestmentEffect)(this)).LosePointsModifyType != global::Cfg.Cultivation.EValueModifierType.EmptyPlaceholder)
					{
						num = 12;
						continue;
					}
					goto IL_0268;
				case 8:
					if (((Cfg.Commoneffect.StockInvestmentEffect)(this)).WinPointsValue != 0)
					{
						num = 3;
						continue;
					}
					goto IL_025d;
				case 17:
					if (((Cfg.Commoneffect.StockInvestmentEffect)(this)).WinFansValue != 0)
					{
						num = 10;
						continue;
					}
					goto IL_00bc;
				case 13:
					if (((Cfg.Commoneffect.StockInvestmentEffect)(this)).LoseFansValue != 0)
					{
						num = 6;
						continue;
					}
					goto IL_010a;
				case 12:
					{
						num2 ^= ((Cfg.Commoneffect.StockInvestmentEffect)(this)).LosePointsModifyType.GetHashCode();
						goto IL_0268;
					}
					IL_013e:
					num = 13;
					continue;
					IL_025d:
					num = 4;
					continue;
					IL_0268:
					num = 16;
					continue;
					IL_00d2:
					num = 17;
					continue;
					IL_010a:
					num = 0;
					continue;
					IL_0206:
					num = 1;
					continue;
					IL_00bc:
					num = 11;
					continue;
					IL_0211:
					num = 8;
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
						goto __obf_state_1155_default;
			__obf_state_1155_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoneffect.StockInvestmentEffect)(this)).LoseFansModifyType));
				goto IL_009b;
			__obf_state_1155_17:
				if (((Cfg.Commoneffect.StockInvestmentEffect)(this)).LoseFansModifyType != global::Cfg.Cultivation.EValueModifierType.EmptyPlaceholder)
				{
					goto __obf_state_1155_16;
				}
				goto IL_009b;
			__obf_state_1155_11:
				if (((Cfg.Commoneffect.StockInvestmentEffect)(this)).LosePointsModifyType != global::Cfg.Cultivation.EValueModifierType.EmptyPlaceholder)
				{
					goto __obf_state_1155_1;
				}
				goto IL_0227;
			__obf_state_1155_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.StockInvestmentEffect)(this)).WinFansValue));
				goto IL_01d1;
			__obf_state_1155_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.StockInvestmentEffect)(this)).WinPointsValue));
				goto IL_0162;
			__obf_state_1155_5:
				if (((Cfg.Commoneffect.StockInvestmentEffect)(this)).WinFansModifyType != global::Cfg.Cultivation.EValueModifierType.EmptyPlaceholder)
				{
					goto __obf_state_1155_7;
				}
				goto IL_0059;
			__obf_state_1155_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoneffect.StockInvestmentEffect)(this)).WinFansModifyType));
				goto IL_0059;
			__obf_state_1155_default:
				if (((Cfg.Commoneffect.StockInvestmentEffect)(this)).WinPointsModifyType != global::Cfg.Cultivation.EValueModifierType.EmptyPlaceholder)
				{
					goto __obf_state_1155_10;
				}
				goto IL_020a;
			__obf_state_1155_3:
				if (_unknownFields != null)
				{
					goto __obf_state_1155_6;
				}
				return;
			__obf_state_1155_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoneffect.StockInvestmentEffect)(this)).LosePointsModifyType));
				goto IL_0227;
			__obf_state_1155_2:
				if (((Cfg.Commoneffect.StockInvestmentEffect)(this)).LoseFansValue != 0)
				{
					goto __obf_state_1155_4;
				}
				goto IL_00a6;
			__obf_state_1155_0:
				if (((Cfg.Commoneffect.StockInvestmentEffect)(this)).WinPointsValue != 0)
				{
					goto __obf_state_1155_8;
				}
				goto IL_0162;
			__obf_state_1155_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.StockInvestmentEffect)(this)).LoseFansValue));
				goto IL_00a6;
			__obf_state_1155_12:
				if (((Cfg.Commoneffect.StockInvestmentEffect)(this)).LosePointsValue != 0)
				{
					goto __obf_state_1155_15;
				}
				goto IL_0157;
			__obf_state_1155_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoneffect.StockInvestmentEffect)(this)).LosePointsValue));
				goto IL_0157;
			__obf_state_1155_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoneffect.StockInvestmentEffect)(this)).WinPointsModifyType));
				goto IL_020a;
			__obf_state_1155_14:
				if (((Cfg.Commoneffect.StockInvestmentEffect)(this)).WinFansValue != 0)
				{
					goto __obf_state_1155_13;
				}
				goto IL_01d1;
			__obf_state_1155_6:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_01d1:
				goto __obf_state_1155_11;
			IL_0157:
				goto __obf_state_1155_17;
			IL_00a6:
				goto __obf_state_1155_3;
			IL_0227:
				goto __obf_state_1155_12;
			IL_020a:
				goto __obf_state_1155_0;
			IL_009b:
				goto __obf_state_1155_2;
			IL_0059:
				goto __obf_state_1155_14;
			IL_0162:
				goto __obf_state_1155_5;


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
				case 7:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoneffect.StockInvestmentEffect)(this)).WinPointsModifyType));
					goto IL_0237;
				default:
					num2 = 0;
					if (((Cfg.Commoneffect.StockInvestmentEffect)(this)).WinPointsModifyType != global::Cfg.Cultivation.EValueModifierType.EmptyPlaceholder)
					{
						num = 7;
						continue;
					}
					goto IL_0237;
				case 16:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.StockInvestmentEffect)(this)).LosePointsValue));
					goto IL_005e;
				case 4:
					if (((Cfg.Commoneffect.StockInvestmentEffect)(this)).WinFansValue != 0)
					{
						num = 15;
						continue;
					}
					goto IL_02b2;
				case 14:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoneffect.StockInvestmentEffect)(this)).LosePointsModifyType))));
					goto IL_0279;
				case 12:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoneffect.StockInvestmentEffect)(this)).WinFansModifyType))));
					goto IL_00ad;
				case 2:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.StockInvestmentEffect)(this)).LoseFansValue));
					goto IL_0221;
				case 15:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.StockInvestmentEffect)(this)).WinFansValue))));
					goto IL_02b2;
				case 5:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 9:
					if (((Cfg.Commoneffect.StockInvestmentEffect)(this)).WinFansModifyType != global::Cfg.Cultivation.EValueModifierType.EmptyPlaceholder)
					{
						num = 12;
						continue;
					}
					goto IL_00ad;
				case 6:
					if (((Cfg.Commoneffect.StockInvestmentEffect)(this)).LoseFansModifyType != global::Cfg.Cultivation.EValueModifierType.EmptyPlaceholder)
					{
						num = 13;
						continue;
					}
					goto IL_0056;
				case 0:
					if (_unknownFields != null)
					{
						num = 5;
						continue;
					}
					break;
				case 10:
					if (((Cfg.Commoneffect.StockInvestmentEffect)(this)).WinPointsValue != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0258;
				case 8:
					if (((Cfg.Commoneffect.StockInvestmentEffect)(this)).LosePointsValue != 0)
					{
						num = 16;
						continue;
					}
					goto IL_005e;
				case 11:
					if (((Cfg.Commoneffect.StockInvestmentEffect)(this)).LosePointsModifyType != global::Cfg.Cultivation.EValueModifierType.EmptyPlaceholder)
					{
						num = 14;
						continue;
					}
					goto IL_0279;
				case 1:
					if (((Cfg.Commoneffect.StockInvestmentEffect)(this)).LoseFansValue != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0221;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoneffect.StockInvestmentEffect)(this)).WinPointsValue));
					goto IL_0258;
				case 13:
					{
						num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoneffect.StockInvestmentEffect)(this)).LoseFansModifyType));
						goto IL_0056;
					}
					IL_02b2:
					num = 11;
					continue;
					IL_0258:
					num = 9;
					continue;
					IL_005e:
					num = 6;
					continue;
					IL_0056:
					num = 1;
					continue;
					IL_0237:
					num = 10;
					continue;
					IL_0221:
					num = 0;
					continue;
					IL_00ad:
					num = 4;
					continue;
					IL_0279:
					num = 8;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(StockInvestmentEffect other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1156_default;
			__obf_state_1156_8:
				if (((Cfg.Commoneffect.StockInvestmentEffect)(other)).WinFansValue != 0)
				{
					goto __obf_state_1156_13;
				}
				goto IL_0220;
			__obf_state_1156_9:
				((Cfg.Commoneffect.StockInvestmentEffect)(this)).LoseFansValue = (((Cfg.Commoneffect.StockInvestmentEffect)(other)).LoseFansValue);
				goto IL_0160;
			__obf_state_1156_14:
				((Cfg.Commoneffect.StockInvestmentEffect)(this)).WinPointsModifyType = (Cfg.Cultivation.EValueModifierType)((int)((Cfg.Commoneffect.StockInvestmentEffect)(other)).WinPointsModifyType);
				goto IL_0097;
			__obf_state_1156_0:
				((Cfg.Commoneffect.StockInvestmentEffect)(this)).LoseFansModifyType = (Cfg.Cultivation.EValueModifierType)((int)((Cfg.Commoneffect.StockInvestmentEffect)(other)).LoseFansModifyType);
				goto IL_01e9;
			__obf_state_1156_15:
				if (((Cfg.Commoneffect.StockInvestmentEffect)(other)).LosePointsModifyType != global::Cfg.Cultivation.EValueModifierType.EmptyPlaceholder)
				{
					goto __obf_state_1156_7;
				}
				goto IL_01f4;
			__obf_state_1156_13:
				((Cfg.Commoneffect.StockInvestmentEffect)(this)).WinFansValue = (((Cfg.Commoneffect.StockInvestmentEffect)(other)).WinFansValue);
				goto IL_0220;
			__obf_state_1156_1:
				((Cfg.Commoneffect.StockInvestmentEffect)(this)).LosePointsValue = (((Cfg.Commoneffect.StockInvestmentEffect)(other)).LosePointsValue);
				goto IL_013b;
			__obf_state_1156_16:
				if (((Cfg.Commoneffect.StockInvestmentEffect)(other)).LoseFansValue != 0)
				{
					goto __obf_state_1156_9;
				}
				goto IL_0160;
			__obf_state_1156_11:
				((Cfg.Commoneffect.StockInvestmentEffect)(this)).WinFansModifyType = (Cfg.Cultivation.EValueModifierType)((int)((Cfg.Commoneffect.StockInvestmentEffect)(other)).WinFansModifyType);
				goto IL_0155;
			__obf_state_1156_7:
				((Cfg.Commoneffect.StockInvestmentEffect)(this)).LosePointsModifyType = (Cfg.Cultivation.EValueModifierType)((int)((Cfg.Commoneffect.StockInvestmentEffect)(other)).LosePointsModifyType);
				goto IL_01f4;
			__obf_state_1156_default:
				if (((Cfg.Commoneffect.StockInvestmentEffect)(other)).WinPointsModifyType != global::Cfg.Cultivation.EValueModifierType.EmptyPlaceholder)
				{
					goto __obf_state_1156_14;
				}
				goto IL_0097;
			__obf_state_1156_5:
				((Cfg.Commoneffect.StockInvestmentEffect)(this)).WinPointsValue = (((Cfg.Commoneffect.StockInvestmentEffect)(other)).WinPointsValue);
				goto IL_01bb;
			__obf_state_1156_2:
				if (((Cfg.Commoneffect.StockInvestmentEffect)(other)).WinFansModifyType != global::Cfg.Cultivation.EValueModifierType.EmptyPlaceholder)
				{
					goto __obf_state_1156_11;
				}
				goto IL_0155;
			__obf_state_1156_10:
				if (((Cfg.Commoneffect.StockInvestmentEffect)(other)).LoseFansModifyType != global::Cfg.Cultivation.EValueModifierType.EmptyPlaceholder)
				{
					goto __obf_state_1156_0;
				}
				goto IL_01e9;
			__obf_state_1156_3:
				if (((Cfg.Commoneffect.StockInvestmentEffect)(other)).WinPointsValue != 0)
				{
					goto __obf_state_1156_5;
				}
				goto IL_01bb;
			__obf_state_1156_4:
				if (((Cfg.Commoneffect.StockInvestmentEffect)(other)).LosePointsValue != 0)
				{
					goto __obf_state_1156_1;
				}
				goto IL_013b;
			__obf_state_1156_12:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_01e9:
				goto __obf_state_1156_16;
			IL_0097:
				goto __obf_state_1156_3;
			IL_01bb:
				goto __obf_state_1156_2;
			IL_0160:
				goto __obf_state_1156_12;
			IL_0155:
				goto __obf_state_1156_8;
			IL_013b:
				goto __obf_state_1156_10;
			IL_0220:
				goto __obf_state_1156_15;
			IL_01f4:
				goto __obf_state_1156_4;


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
				int num = 17;
				while (true)
				{
					switch (num)
					{
					case 14:
						((Cfg.Commoneffect.StockInvestmentEffect)(this)).LoseFansValue = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						num = ((num2 <= (uint)16) ? 19 : 6);
						continue;
					case 3:
						((Cfg.Commoneffect.StockInvestmentEffect)(this)).WinFansValue = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 13:
						if (num2 != (uint)64)
						{
							goto IL_014f;
						}
						num = 14;
						continue;
					case 6:
						num = ((num2 != (uint)(24)) ? 20 : 16);
						continue;
					case 5:
						((Cfg.Commoneffect.StockInvestmentEffect)(this)).LosePointsValue = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						num = ((num2 == (uint)56) ? 18 : 13);
						continue;
					case 11:
						((Cfg.Commoneffect.StockInvestmentEffect)(this)).WinPointsValue = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 15:
						((Cfg.Commoneffect.StockInvestmentEffect)(this)).WinPointsModifyType = (Cfg.Cultivation.EValueModifierType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 4:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 17:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 10;
						continue;
					case 12:
						if (num2 != (uint)16)
						{
							goto IL_014f;
						}
						num = 11;
						continue;
					case 19:
						num = ((num2 != (uint)8) ? 12 : 15);
						continue;
					case 18:
						((Cfg.Commoneffect.StockInvestmentEffect)(this)).LoseFansModifyType = (Cfg.Cultivation.EValueModifierType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 16:
						((Cfg.Commoneffect.StockInvestmentEffect)(this)).WinFansModifyType = (Cfg.Cultivation.EValueModifierType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					default:
						num = ((num2 <= (uint)32) ? 7 : 8);
						continue;
					case 1:
						num = ((num2 == (uint)ExprUtility.Add((878968331), (-878968291))) ? 9 : 0);
						continue;
					case 0:
						if (num2 != (uint)(2107430259 ^ 0x7D9CD543))
						{
							goto IL_014f;
						}
						num = 5;
						continue;
					case 8:
						num = ((num2 <= (uint)ExprUtility.Xor((2107430259), (2107430211))) ? 1 : 2);
						continue;
					case 9:
						((Cfg.Commoneffect.StockInvestmentEffect)(this)).LosePointsModifyType = (Cfg.Cultivation.EValueModifierType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 20:
						{
							if (num2 != (uint)32)
							{
								goto IL_014f;
							}
							num = 3;
							continue;
						}
						IL_014f:
						num = 4;
						continue;
					}
					break;
				}
			}
		}
	}
}
