namespace Cfg.Energy
{
	public sealed class CPurchaseConf : IMessage<CPurchaseConf>, IMessage, IEquatable<CPurchaseConf>, IDeepCloneable<CPurchaseConf>, IBufferMessage
	{
		private static readonly MessageParser<CPurchaseConf> _parser = new MessageParser<CPurchaseConf>(() => new CPurchaseConf());

		private UnknownFieldSet _unknownFields;

		public const int DailyPurchaseIndexFieldNumber = 1;

		private int dailyPurchaseIndex_;

		public const int MoneyItemIDFieldNumber = 2;

		private int moneyItemID_;

		public const int PriceFieldNumber = 3;

		private int price_;

		public const int EnergyIncAmountFieldNumber = 4;

		private int energyIncAmount_;

		[DebuggerNonUserCode]
		public static MessageParser<CPurchaseConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgEnergyReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CPurchaseConf.Descriptor;

		[DebuggerNonUserCode]
		public int DailyPurchaseIndex
		{
			get
			{
				return dailyPurchaseIndex_;
			}
			set
			{
				dailyPurchaseIndex_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int MoneyItemID
		{
			get
			{
				return moneyItemID_;
			}
			set
			{
				moneyItemID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int Price
		{
			get
			{
				return price_;
			}
			set
			{
				price_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int EnergyIncAmount
		{
			get
			{
				return energyIncAmount_;
			}
			set
			{
				energyIncAmount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CPurchaseConf()
		{
		}

		[DebuggerNonUserCode]
		public CPurchaseConf(CPurchaseConf other)
			: this()
		{
			dailyPurchaseIndex_ = other.dailyPurchaseIndex_;
			moneyItemID_ = other.moneyItemID_;
			price_ = other.price_;
			energyIncAmount_ = other.energyIncAmount_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CPurchaseConf Clone()
		{
			return new CPurchaseConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CPurchaseConf)(this)).Equals((CPurchaseConf)(other as CPurchaseConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(CPurchaseConf other)
		{
			int num = ((other != null) ? 0 : 8);
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((((CPurchaseConf)(this)).DailyPurchaseIndex == ((CPurchaseConf)(other)).DailyPurchaseIndex) ? 4 : 5);
					break;
				default:
					return (byte)(0) != 0;
				case 2:
					return (byte)(1) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)(0) != 0;
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((((CPurchaseConf)(this)).MoneyItemID != ((CPurchaseConf)(other)).MoneyItemID) ? 1 : 6);
					break;
				case 6:
					num = ((((CPurchaseConf)(this)).Price == ((CPurchaseConf)(other)).Price) ? 11 : 7);
					break;
				case 11:
					num = ((((CPurchaseConf)(this)).EnergyIncAmount != ((CPurchaseConf)(other)).EnergyIncAmount) ? 10 : 9);
					break;
				case 0:
					num = ((other != this) ? 3 : 2);
					break;
				case 9:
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
					num2 ^= ((CPurchaseConf)(this)).DailyPurchaseIndex.GetHashCode();
					goto IL_00fd;
				case 1:
					num2 = ExprUtility.Xor((num2), (_unknownFields.GetHashCode()));
					break;
				case 6:
					if (((CPurchaseConf)(this)).Price != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0113;
				case 9:
					if (((CPurchaseConf)(this)).MoneyItemID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0039;
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 3:
					num2 ^= ((CPurchaseConf)(this)).Price.GetHashCode();
					goto IL_0113;
				default:
					num2 = 1;
					if (((CPurchaseConf)(this)).DailyPurchaseIndex != 0)
					{
						num = 8;
						continue;
					}
					goto IL_00fd;
				case 5:
					num2 = ExprUtility.Xor((num2), (((CPurchaseConf)(this)).MoneyItemID.GetHashCode()));
					goto IL_0039;
				case 2:
					num2 ^= ((CPurchaseConf)(this)).EnergyIncAmount.GetHashCode();
					goto IL_005c;
				case 7:
					{
						if (((CPurchaseConf)(this)).EnergyIncAmount != 0)
						{
							num = 2;
							continue;
						}
						goto IL_005c;
					}
					IL_00fd:
					num = 9;
					continue;
					IL_005c:
					num = 0;
					continue;
					IL_0113:
					num = 7;
					continue;
					IL_0039:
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
						goto __obf_state_886_default;
			__obf_state_886_6:
				if (((CPurchaseConf)(this)).Price != 0)
				{
					goto __obf_state_886_5;
				}
				goto IL_0177;
			__obf_state_886_3:
				if (_unknownFields != null)
				{
					goto __obf_state_886_7;
				}
				return;
			__obf_state_886_4:
				if (((CPurchaseConf)(this)).MoneyItemID != 0)
				{
					goto __obf_state_886_8;
				}
				goto IL_00b3;
			__obf_state_886_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CPurchaseConf)(this)).Price));
				goto IL_0177;
			__obf_state_886_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CPurchaseConf)(this)).MoneyItemID));
				goto IL_00b3;
			__obf_state_886_9:
				if (((CPurchaseConf)(this)).EnergyIncAmount != 0)
				{
					goto __obf_state_886_2;
				}
				goto IL_016c;
			__obf_state_886_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CPurchaseConf)(this)).EnergyIncAmount));
				goto IL_016c;
			__obf_state_886_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CPurchaseConf)(this)).DailyPurchaseIndex));
				goto IL_00d4;
			__obf_state_886_7:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_886_default:
				{
					if (((CPurchaseConf)(this)).DailyPurchaseIndex != 0)
					{
						goto __obf_state_886_0;
					}
					goto IL_00d4;
				}
			IL_00d4:
				goto __obf_state_886_4;
			IL_0177:
				goto __obf_state_886_9;
			IL_016c:
				goto __obf_state_886_3;
			IL_00b3:
				goto __obf_state_886_6;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 4;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 8:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((CPurchaseConf)(this)).MoneyItemID))));
					goto IL_0065;
				default:
					num2 = 0;
					if (((CPurchaseConf)(this)).DailyPurchaseIndex != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00cd;
				case 1:
					if (((CPurchaseConf)(this)).EnergyIncAmount != 0)
					{
						num = 6;
						continue;
					}
					goto IL_009b;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 7:
					if (((CPurchaseConf)(this)).MoneyItemID != 0)
					{
						num = 8;
						continue;
					}
					goto IL_0065;
				case 0:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((CPurchaseConf)(this)).Price))))));
					goto IL_006d;
				case 6:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((CPurchaseConf)(this)).EnergyIncAmount))));
					goto IL_009b;
				case 3:
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((CPurchaseConf)(this)).DailyPurchaseIndex));
					goto IL_00cd;
				case 9:
					{
						if (((CPurchaseConf)(this)).Price != 0)
						{
							num = 0;
							continue;
						}
						goto IL_006d;
					}
					IL_0065:
					num = 9;
					continue;
					IL_006d:
					num = 1;
					continue;
					IL_00cd:
					num = 7;
					continue;
					IL_009b:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CPurchaseConf other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_887_default;
			__obf_state_887_5:
				((CPurchaseConf)(this)).EnergyIncAmount = (((CPurchaseConf)(other)).EnergyIncAmount);
				goto IL_010a;
			__obf_state_887_6:
				if (((CPurchaseConf)(other)).MoneyItemID != 0)
				{
					goto __obf_state_887_1;
				}
				goto IL_00f4;
			__obf_state_887_2:
				if (((CPurchaseConf)(other)).EnergyIncAmount != 0)
				{
					goto __obf_state_887_5;
				}
				goto IL_010a;
			__obf_state_887_default:
				if (((CPurchaseConf)(other)).DailyPurchaseIndex != 0)
				{
					goto __obf_state_887_4;
				}
				goto IL_00aa;
			__obf_state_887_4:
				((CPurchaseConf)(this)).DailyPurchaseIndex = (((CPurchaseConf)(other)).DailyPurchaseIndex);
				goto IL_00aa;
			__obf_state_887_1:
				((CPurchaseConf)(this)).MoneyItemID = (((CPurchaseConf)(other)).MoneyItemID);
				goto IL_00f4;
			__obf_state_887_0:
				if (((CPurchaseConf)(other)).Price != 0)
				{
					goto __obf_state_887_7;
				}
				goto IL_00ff;
			__obf_state_887_7:
				((CPurchaseConf)(this)).Price = (((CPurchaseConf)(other)).Price);
				goto IL_00ff;
			__obf_state_887_8:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_010a:
				goto __obf_state_887_8;
			IL_00ff:
				goto __obf_state_887_2;
			IL_00f4:
				goto __obf_state_887_0;
			IL_00aa:
				goto __obf_state_887_6;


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
					default:
						num = ((num2 > (uint)16) ? 2 : 10);
						continue;
					case 5:
						if (num2 != (uint)32)
						{
							goto IL_0116;
						}
						num = 1;
						continue;
					case 8:
						((CPurchaseConf)(this)).MoneyItemID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 4;
						continue;
					case 1:
						((CPurchaseConf)(this)).EnergyIncAmount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						num = ((num2 == (uint)(24)) ? 6 : 5);
						continue;
					case 10:
						num = ((num2 == (uint)8) ? 0 : 3);
						continue;
					case 3:
						if (num2 != (uint)16)
						{
							goto IL_0116;
						}
						num = 8;
						continue;
					case 0:
						((CPurchaseConf)(this)).DailyPurchaseIndex = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 6:
						{
							((CPurchaseConf)(this)).Price = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_0116:
						num = 7;
						continue;
					}
					break;
				}
			}
		}
	}
}
