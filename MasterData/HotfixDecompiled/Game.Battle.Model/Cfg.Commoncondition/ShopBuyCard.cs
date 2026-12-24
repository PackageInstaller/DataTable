namespace Cfg.Commoncondition
{
	public sealed class ShopBuyCard : IMessage<ShopBuyCard>, IMessage, IEquatable<ShopBuyCard>, IDeepCloneable<ShopBuyCard>, IBufferMessage
	{
		private static readonly MessageParser<ShopBuyCard> _parser = new MessageParser<ShopBuyCard>(() => new ShopBuyCard());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIDFieldNumber = 1;

		private int scriptID_;

		public const int FinishTaskTypeFieldNumber = 2;

		private int finishTaskType_;

		public const int CardQualityFieldNumber = 3;

		private int cardQuality_;

		public const int FinishNumFieldNumber = 4;

		private int finishNum_;

		public const int CardIDFieldNumber = 5;

		private int cardID_;

		[DebuggerNonUserCode]
		public static MessageParser<ShopBuyCard> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommonconditionReflection.Descriptor)).MessageTypes[7];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoncondition.ShopBuyCard.Descriptor;

		[DebuggerNonUserCode]
		public int ScriptID
		{
			get
			{
				return scriptID_;
			}
			set
			{
				scriptID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int FinishTaskType
		{
			get
			{
				return finishTaskType_;
			}
			set
			{
				finishTaskType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CardQuality
		{
			get
			{
				return cardQuality_;
			}
			set
			{
				cardQuality_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int FinishNum
		{
			get
			{
				return finishNum_;
			}
			set
			{
				finishNum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CardID
		{
			get
			{
				return cardID_;
			}
			set
			{
				cardID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ShopBuyCard()
		{
		}

		[DebuggerNonUserCode]
		public ShopBuyCard(ShopBuyCard other)
			: this()
		{
			scriptID_ = other.scriptID_;
			finishTaskType_ = other.finishTaskType_;
			cardQuality_ = other.cardQuality_;
			finishNum_ = other.finishNum_;
			cardID_ = other.cardID_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ShopBuyCard Clone()
		{
			return new ShopBuyCard(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoncondition.ShopBuyCard)(this)).Equals((Cfg.Commoncondition.ShopBuyCard)(other as ShopBuyCard));
		}

		[DebuggerNonUserCode]
		public bool Equals(ShopBuyCard other)
		{
			int num = ((other == null) ? 9 : 8);
			while (true)
			{
				switch (num)
				{
				case 4:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 0:
					return (byte)(1) != 0;
				case 11:
					num = ((((Cfg.Commoncondition.ShopBuyCard)(this)).ScriptID != ((Cfg.Commoncondition.ShopBuyCard)(other)).ScriptID) ? 2 : 6);
					break;
				case 12:
					num = ((((Cfg.Commoncondition.ShopBuyCard)(this)).CardID == ((Cfg.Commoncondition.ShopBuyCard)(other)).CardID) ? 7 : 10);
					break;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((((Cfg.Commoncondition.ShopBuyCard)(this)).FinishNum == ((Cfg.Commoncondition.ShopBuyCard)(other)).FinishNum) ? 12 : 1);
					break;
				case 13:
					num = ((((Cfg.Commoncondition.ShopBuyCard)(this)).CardQuality != ((Cfg.Commoncondition.ShopBuyCard)(other)).CardQuality) ? 5 : 3);
					break;
				case 6:
					num = ((((Cfg.Commoncondition.ShopBuyCard)(this)).FinishTaskType == ((Cfg.Commoncondition.ShopBuyCard)(other)).FinishTaskType) ? 13 : 4);
					break;
				case 8:
					num = ((other == this) ? 0 : 11);
					break;
				case 10:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 7:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 8;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (((Cfg.Commoncondition.ShopBuyCard)(this)).CardQuality != 0)
					{
						num = 4;
						continue;
					}
					goto IL_016a;
				case 7:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 1:
					if (((Cfg.Commoncondition.ShopBuyCard)(this)).FinishTaskType != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0154;
				case 10:
					if (((Cfg.Commoncondition.ShopBuyCard)(this)).CardID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_015f;
				case 5:
					num2 ^= ((Cfg.Commoncondition.ShopBuyCard)(this)).FinishNum.GetHashCode();
					goto IL_0041;
				case 3:
					num2 ^= ((Cfg.Commoncondition.ShopBuyCard)(this)).CardID.GetHashCode();
					goto IL_015f;
				case 11:
					num2 = ExprUtility.Xor((num2), (((Cfg.Commoncondition.ShopBuyCard)(this)).ScriptID.GetHashCode()));
					goto IL_00bf;
				case 4:
					num2 ^= ((Cfg.Commoncondition.ShopBuyCard)(this)).CardQuality.GetHashCode();
					goto IL_016a;
				case 9:
					num2 ^= ((Cfg.Commoncondition.ShopBuyCard)(this)).FinishTaskType.GetHashCode();
					goto IL_0154;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = 1;
					if (((Cfg.Commoncondition.ShopBuyCard)(this)).ScriptID != 0)
					{
						num = 11;
						continue;
					}
					goto IL_00bf;
				case 6:
					{
						if (((Cfg.Commoncondition.ShopBuyCard)(this)).FinishNum != 0)
						{
							num = 5;
							continue;
						}
						goto IL_0041;
					}
					IL_0154:
					num = 2;
					continue;
					IL_00bf:
					num = 1;
					continue;
					IL_0041:
					num = 10;
					continue;
					IL_016a:
					num = 6;
					continue;
					IL_015f:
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
						goto __obf_state_1189_default;
			__obf_state_1189_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.ShopBuyCard)(this)).ScriptID));
				goto IL_017a;
			__obf_state_1189_5:
				if (((Cfg.Commoncondition.ShopBuyCard)(this)).FinishTaskType != 0)
				{
					goto __obf_state_1189_4;
				}
				goto IL_01fa;
			__obf_state_1189_10:
				if (((Cfg.Commoncondition.ShopBuyCard)(this)).FinishNum != 0)
				{
					goto __obf_state_1189_9;
				}
				goto IL_0127;
			__obf_state_1189_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.ShopBuyCard)(this)).FinishTaskType));
				goto IL_01fa;
			__obf_state_1189_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1189_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((878968331), (-878968291)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.ShopBuyCard)(this)).CardID));
				goto IL_01d9;
			__obf_state_1189_9:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.ShopBuyCard)(this)).FinishNum));
				goto IL_0127;
			__obf_state_1189_3:
				if (((Cfg.Commoncondition.ShopBuyCard)(this)).CardQuality != 0)
				{
					goto __obf_state_1189_6;
				}
				goto IL_00c1;
			__obf_state_1189_0:
				if (((Cfg.Commoncondition.ShopBuyCard)(this)).CardID != 0)
				{
					goto __obf_state_1189_11;
				}
				goto IL_01d9;
			__obf_state_1189_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Commoncondition.ShopBuyCard)(this)).CardQuality));
				goto IL_00c1;
			__obf_state_1189_default:
				if (((Cfg.Commoncondition.ShopBuyCard)(this)).ScriptID != 0)
				{
					goto __obf_state_1189_2;
				}
				goto IL_017a;
			__obf_state_1189_8:
				{
					if (_unknownFields != null)
					{
						goto __obf_state_1189_1;
					}
					return;
				}
			IL_0127:
				goto __obf_state_1189_0;
			IL_017a:
				goto __obf_state_1189_5;
			IL_01fa:
				goto __obf_state_1189_3;
			IL_00c1:
				goto __obf_state_1189_10;
			IL_01d9:
				goto __obf_state_1189_8;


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
				case 5:
					if (((Cfg.Commoncondition.ShopBuyCard)(this)).FinishTaskType != 0)
					{
						num = 4;
						continue;
					}
					goto IL_011d;
				case 8:
					if (((Cfg.Commoncondition.ShopBuyCard)(this)).CardQuality != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0183;
				case 10:
					if (_unknownFields != null)
					{
						num = 6;
						continue;
					}
					break;
				case 0:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.ShopBuyCard)(this)).ScriptID))));
					goto IL_01cb;
				case 9:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.ShopBuyCard)(this)).FinishNum));
					goto IL_0107;
				case 3:
					if (((Cfg.Commoncondition.ShopBuyCard)(this)).FinishNum != 0)
					{
						num = 9;
						continue;
					}
					goto IL_0107;
				case 4:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.ShopBuyCard)(this)).FinishTaskType))))));
					goto IL_011d;
				case 11:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.ShopBuyCard)(this)).CardID))));
					goto IL_0128;
				case 7:
					if (((Cfg.Commoncondition.ShopBuyCard)(this)).CardID != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0128;
				case 6:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 2:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Commoncondition.ShopBuyCard)(this)).CardQuality))));
					goto IL_0183;
				default:
					{
						num2 = ExprUtility.Multiply((-1691519837), (0));
						if (((Cfg.Commoncondition.ShopBuyCard)(this)).ScriptID != 0)
						{
							num = 0;
							continue;
						}
						goto IL_01cb;
					}
					IL_011d:
					num = 8;
					continue;
					IL_0128:
					num = 10;
					continue;
					IL_0183:
					num = 3;
					continue;
					IL_0107:
					num = 7;
					continue;
					IL_01cb:
					num = 5;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ShopBuyCard other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1190_default;
			__obf_state_1190_5:
				if (((Cfg.Commoncondition.ShopBuyCard)(other)).CardQuality != 0)
				{
					goto __obf_state_1190_10;
				}
				goto IL_00f3;
			__obf_state_1190_default:
				if (((Cfg.Commoncondition.ShopBuyCard)(other)).ScriptID != 0)
				{
					goto __obf_state_1190_1;
				}
				goto IL_0052;
			__obf_state_1190_6:
				((Cfg.Commoncondition.ShopBuyCard)(this)).FinishTaskType = (((Cfg.Commoncondition.ShopBuyCard)(other)).FinishTaskType);
				goto IL_0137;
			__obf_state_1190_8:
				if (((Cfg.Commoncondition.ShopBuyCard)(other)).FinishTaskType != 0)
				{
					goto __obf_state_1190_6;
				}
				goto IL_0137;
			__obf_state_1190_0:
				if (((Cfg.Commoncondition.ShopBuyCard)(other)).FinishNum != 0)
				{
					goto __obf_state_1190_4;
				}
				goto IL_0114;
			__obf_state_1190_10:
				((Cfg.Commoncondition.ShopBuyCard)(this)).CardQuality = (((Cfg.Commoncondition.ShopBuyCard)(other)).CardQuality);
				goto IL_00f3;
			__obf_state_1190_1:
				((Cfg.Commoncondition.ShopBuyCard)(this)).ScriptID = (((Cfg.Commoncondition.ShopBuyCard)(other)).ScriptID);
				goto IL_0052;
			__obf_state_1190_4:
				((Cfg.Commoncondition.ShopBuyCard)(this)).FinishNum = (((Cfg.Commoncondition.ShopBuyCard)(other)).FinishNum);
				goto IL_0114;
			__obf_state_1190_2:
				if (((Cfg.Commoncondition.ShopBuyCard)(other)).CardID != 0)
				{
					goto __obf_state_1190_9;
				}
				goto IL_005a;
			__obf_state_1190_9:
				((Cfg.Commoncondition.ShopBuyCard)(this)).CardID = (((Cfg.Commoncondition.ShopBuyCard)(other)).CardID);
				goto IL_005a;
			__obf_state_1190_7:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00f3:
				goto __obf_state_1190_0;
			IL_005a:
				goto __obf_state_1190_7;
			IL_0052:
				goto __obf_state_1190_8;
			IL_0114:
				goto __obf_state_1190_2;
			IL_0137:
				goto __obf_state_1190_5;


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
				int num = 5;
				while (true)
				{
					switch (num)
					{
					case 12:
						if (num2 != (uint)(40))
						{
							goto IL_004a;
						}
						num = 8;
						continue;
					case 8:
						((Cfg.Commoncondition.ShopBuyCard)(this)).CardID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 10:
						((Cfg.Commoncondition.ShopBuyCard)(this)).FinishNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						((Cfg.Commoncondition.ShopBuyCard)(this)).ScriptID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						num = ((num2 != (uint)8) ? 11 : 4);
						continue;
					case 1:
						num = ((num2 == (uint)(24)) ? 3 : 9);
						continue;
					case 11:
						if (num2 == (uint)16)
						{
							num = 2;
							continue;
						}
						goto IL_004a;
					case 2:
						((Cfg.Commoncondition.ShopBuyCard)(this)).FinishTaskType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 <= (uint)16) ? 7 : 1);
						continue;
					case 9:
						num = ((num2 == (uint)32) ? 10 : 12);
						continue;
					case 3:
						((Cfg.Commoncondition.ShopBuyCard)(this)).CardQuality = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						{
							_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
							break;
						}
						IL_004a:
						num = 6;
						continue;
					}
					break;
				}
			}
		}
	}
}
