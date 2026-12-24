namespace Cfg.Mall
{
	public sealed class CMall : IMessage<CMall>, IMessage, IEquatable<CMall>, IDeepCloneable<CMall>, IBufferMessage
	{
		private static readonly MessageParser<CMall> _parser = new MessageParser<CMall>(() => new CMall());

		private UnknownFieldSet _unknownFields;

		public const int CommodityIDFieldNumber = 1;

		private int commodityID_;

		public const int ItemIDFieldNumber = 2;

		private int itemID_;

		public const int ItemNumFieldNumber = 3;

		private int itemNum_;

		public const int TabFieldNumber = 4;

		private ETab tab_;

		public const int CommodityNameFieldNumber = 5;

		private string commodityName_ = "";

		public const int CommodityDescFieldNumber = 6;

		private string commodityDesc_ = "";

		public const int PurchaseLimitFieldNumber = 7;

		private int purchaseLimit_;

		public const int CurrencyTypeFieldNumber = 8;

		private int currencyType_;

		public const int PriceFieldNumber = 9;

		private int price_;

		[DebuggerNonUserCode]
		public static MessageParser<CMall> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgMallReflection.Descriptor)).MessageTypes[0];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => CMall.Descriptor;

		[DebuggerNonUserCode]
		public int CommodityID
		{
			get
			{
				return commodityID_;
			}
			set
			{
				commodityID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ItemID
		{
			get
			{
				return itemID_;
			}
			set
			{
				itemID_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ItemNum
		{
			get
			{
				return itemNum_;
			}
			set
			{
				itemNum_ = value;
			}
		}

		[DebuggerNonUserCode]
		public ETab Tab
		{
			get
			{
				return tab_;
			}
			set
			{
				tab_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string CommodityName
		{
			get
			{
				return commodityName_;
			}
			set
			{
				commodityName_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string CommodityDesc
		{
			get
			{
				return commodityDesc_;
			}
			set
			{
				commodityDesc_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public int PurchaseLimit
		{
			get
			{
				return purchaseLimit_;
			}
			set
			{
				purchaseLimit_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CurrencyType
		{
			get
			{
				return currencyType_;
			}
			set
			{
				currencyType_ = value;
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
		public CMall()
		{
		}

		[DebuggerNonUserCode]
		public CMall(CMall other)
			: this()
		{
			commodityID_ = other.commodityID_;
			itemID_ = other.itemID_;
			itemNum_ = other.itemNum_;
			tab_ = other.tab_;
			commodityName_ = other.commodityName_;
			commodityDesc_ = other.commodityDesc_;
			purchaseLimit_ = other.purchaseLimit_;
			currencyType_ = other.currencyType_;
			price_ = other.price_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CMall Clone()
		{
			return new CMall(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((CMall)(this)).Equals((CMall)(other as CMall));
		}

		[DebuggerNonUserCode]
		public bool Equals(CMall other)
		{
			int num = ((other == null) ? 11 : 9);
			while (true)
			{
				switch (num)
				{
				case 15:
					return (byte)(0) != 0;
				case 4:
					num = ((((CMall)(this)).ItemID == ((CMall)(other)).ItemID) ? 13 : 0);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					return (byte)(0) != 0;
				case 14:
					num = ((!(((CMall)(this)).CommodityDesc != ((CMall)(other)).CommodityDesc)) ? 1 : 19);
					break;
				case 18:
					num = ((((CMall)(this)).CurrencyType != ((CMall)(other)).CurrencyType) ? 10 : 5);
					break;
				case 2:
					num = ((((CMall)(this)).CommodityID == ((CMall)(other)).CommodityID) ? 4 : 8);
					break;
				case 21:
					num = ((((CMall)(this)).CommodityName != ((CMall)(other)).CommodityName) ? 3 : 14);
					break;
				case 12:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 16:
					num = ((((CMall)(this)).Tab == ((CMall)(other)).Tab) ? 21 : 12);
					break;
				case 5:
					num = ((((CMall)(this)).Price == ((CMall)(other)).Price) ? 17 : 7);
					break;
				case 19:
					return (byte)(0) != 0;
				case 20:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 13:
					num = ((((CMall)(this)).ItemNum == ((CMall)(other)).ItemNum) ? 16 : 15);
					break;
				case 9:
					num = ((other != this) ? 2 : 6);
					break;
				case 1:
					num = ((((CMall)(this)).PurchaseLimit != ((CMall)(other)).PurchaseLimit) ? 20 : 18);
					break;
				case 6:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 7:
					return (byte)(0) != 0;
				case 17:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 16;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 12:
					if (((CMall)(this)).PurchaseLimit != 0)
					{
						num = 9;
						continue;
					}
					goto IL_029e;
				case 8:
					num2 = ExprUtility.Xor((num2), (((CMall)(this)).CommodityID.GetHashCode()));
					goto IL_013f;
				case 10:
					num2 = ExprUtility.Xor((num2), (((CMall)(this)).Price.GetHashCode()));
					goto IL_0315;
				case 7:
					num2 ^= ((CMall)(this)).ItemNum.GetHashCode();
					goto IL_0229;
				case 14:
					if (((CMall)(this)).ItemNum != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0229;
				case 5:
					if (((CMall)(this)).CurrencyType != 0)
					{
						num = 15;
						continue;
					}
					goto IL_016b;
				case 15:
					num2 = ExprUtility.Xor((num2), (((CMall)(this)).CurrencyType.GetHashCode()));
					goto IL_016b;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 6:
					if (((CMall)(this)).ItemID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0122;
				case 3:
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					num2 ^= ((CMall)(this)).ItemID.GetHashCode();
					goto IL_0122;
				case 4:
					if (((CMall)(this)).CommodityDesc.Length != 0)
					{
						num = 11;
						continue;
					}
					goto IL_019f;
				case 17:
					num2 ^= ((CMall)(this)).CommodityName.GetHashCode();
					goto IL_00b8;
				case 11:
					num2 ^= ((CMall)(this)).CommodityDesc.GetHashCode();
					goto IL_019f;
				case 18:
					num2 ^= ((CMall)(this)).Tab.GetHashCode();
					goto IL_02c3;
				default:
					num2 = 1;
					if (((CMall)(this)).CommodityID != 0)
					{
						num = 8;
						continue;
					}
					goto IL_013f;
				case 13:
					if (((CMall)(this)).CommodityName.Length != 0)
					{
						num = 17;
						continue;
					}
					goto IL_00b8;
				case 1:
					if (((CMall)(this)).Tab != ETab.Recommend)
					{
						num = 18;
						continue;
					}
					goto IL_02c3;
				case 19:
					if (((CMall)(this)).Price != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0315;
				case 9:
					{
						num2 ^= ((CMall)(this)).PurchaseLimit.GetHashCode();
						goto IL_029e;
					}
					IL_029e:
					num = 5;
					continue;
					IL_0229:
					num = 1;
					continue;
					IL_02c3:
					num = 13;
					continue;
					IL_00b8:
					num = 4;
					continue;
					IL_0315:
					num = 3;
					continue;
					IL_019f:
					num = 12;
					continue;
					IL_013f:
					num = 6;
					continue;
					IL_0122:
					num = 14;
					continue;
					IL_016b:
					num = 19;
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
						goto __obf_state_720_default;
			__obf_state_720_4:
				if (((CMall)(this)).CommodityDesc.Length != 0)
				{
					goto __obf_state_720_0;
				}
				goto IL_0193;
			__obf_state_720_16:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)56)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CMall)(this)).PurchaseLimit));
				goto IL_00ae;
			__obf_state_720_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)64)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CMall)(this)).CurrencyType));
				goto IL_02d7;
			__obf_state_720_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CMall)(this)).ItemID));
				goto IL_0179;
			__obf_state_720_18:
				if (((CMall)(this)).PurchaseLimit != 0)
				{
					goto __obf_state_720_16;
				}
				goto IL_00ae;
			__obf_state_720_14:
				if (((CMall)(this)).Tab != ETab.Recommend)
				{
					goto __obf_state_720_11;
				}
				goto IL_0332;
			__obf_state_720_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_720_19:
				if (((CMall)(this)).ItemNum != 0)
				{
					goto __obf_state_720_17;
				}
				goto IL_00a3;
			__obf_state_720_default:
				if (((CMall)(this)).CommodityID != 0)
				{
					goto __obf_state_720_8;
				}
				goto IL_0151;
			__obf_state_720_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((204414885), (71198922)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CMall)(this)).CommodityDesc));
				goto IL_0193;
			__obf_state_720_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CMall)(this)).CommodityID));
				goto IL_0151;
			__obf_state_720_12:
				if (_unknownFields != null)
				{
					goto __obf_state_720_2;
				}
				return;
			__obf_state_720_13:
				if (((CMall)(this)).ItemID != 0)
				{
					goto __obf_state_720_1;
				}
				goto IL_0179;
			__obf_state_720_17:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CMall)(this)).ItemNum));
				goto IL_00a3;
			__obf_state_720_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-890109571), (890109613)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((CMall)(this)).CommodityName));
				goto IL_039c;
			__obf_state_720_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((CMall)(this)).Tab));
				goto IL_0332;
			__obf_state_720_9:
				if (((CMall)(this)).Price != 0)
				{
					goto __obf_state_720_7;
				}
				goto IL_01eb;
			__obf_state_720_3:
				if (((CMall)(this)).CommodityName.Length != 0)
				{
					goto __obf_state_720_5;
				}
				goto IL_039c;
			__obf_state_720_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)72)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((CMall)(this)).Price));
				goto IL_01eb;
			__obf_state_720_6:
				{
					if (((CMall)(this)).CurrencyType != 0)
					{
						goto __obf_state_720_15;
					}
					goto IL_02d7;
				}
			IL_0193:
				goto __obf_state_720_18;
			IL_0179:
				goto __obf_state_720_19;
			IL_01eb:
				goto __obf_state_720_12;
			IL_039c:
				goto __obf_state_720_4;
			IL_02d7:
				goto __obf_state_720_9;
			IL_0151:
				goto __obf_state_720_13;
			IL_00ae:
				goto __obf_state_720_6;
			IL_00a3:
				goto __obf_state_720_14;
			IL_0332:
				goto __obf_state_720_3;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 19;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 18:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 12:
					if (((CMall)(this)).CommodityDesc.Length != 0)
					{
						num = 11;
						continue;
					}
					goto IL_0216;
				case 5:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((CMall)(this)).CommodityName));
					goto IL_00c7;
				case 11:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((CMall)(this)).CommodityDesc))));
					goto IL_0216;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CMall)(this)).CommodityID));
					goto IL_01e5;
				case 6:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CMall)(this)).Price));
					goto IL_0353;
				case 4:
					if (((CMall)(this)).CommodityName.Length != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00c7;
				case 10:
					if (_unknownFields != null)
					{
						num = 18;
						continue;
					}
					break;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((CMall)(this)).Tab));
					goto IL_037f;
				case 16:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CMall)(this)).ItemID));
					goto IL_01a6;
				case 2:
					if (((CMall)(this)).CurrencyType != 0)
					{
						num = 1;
						continue;
					}
					goto IL_038a;
				case 17:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CMall)(this)).PurchaseLimit));
					goto IL_00bc;
				case 0:
					if (((CMall)(this)).ItemID != 0)
					{
						num = 16;
						continue;
					}
					goto IL_01a6;
				case 1:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((CMall)(this)).CurrencyType))));
					goto IL_038a;
				case 14:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((CMall)(this)).ItemNum));
					goto IL_02ea;
				case 15:
					if (((CMall)(this)).Price != 0)
					{
						num = 6;
						continue;
					}
					goto IL_0353;
				case 13:
					if (((CMall)(this)).PurchaseLimit != 0)
					{
						num = 17;
						continue;
					}
					goto IL_00bc;
				case 8:
					if (((CMall)(this)).Tab != ETab.Recommend)
					{
						num = 3;
						continue;
					}
					goto IL_037f;
				case 9:
					if (((CMall)(this)).ItemNum != 0)
					{
						num = 14;
						continue;
					}
					goto IL_02ea;
				default:
					{
						num2 = 0;
						if (((CMall)(this)).CommodityID != 0)
						{
							num = 7;
							continue;
						}
						goto IL_01e5;
					}
					IL_0353:
					num = 10;
					continue;
					IL_01e5:
					num = 0;
					continue;
					IL_02ea:
					num = 8;
					continue;
					IL_00c7:
					num = 12;
					continue;
					IL_00bc:
					num = 2;
					continue;
					IL_038a:
					num = 15;
					continue;
					IL_01a6:
					num = 9;
					continue;
					IL_037f:
					num = 4;
					continue;
					IL_0216:
					num = 13;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CMall other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_721_default;
			__obf_state_721_9:
				if (((CMall)(other)).ItemID != 0)
				{
					goto __obf_state_721_10;
				}
				goto IL_01e7;
			__obf_state_721_17:
				((CMall)(this)).CurrencyType = (((CMall)(other)).CurrencyType);
				goto IL_00ac;
			__obf_state_721_13:
				if (((CMall)(other)).PurchaseLimit != 0)
				{
					goto __obf_state_721_8;
				}
				goto IL_0133;
			__obf_state_721_8:
				((CMall)(this)).PurchaseLimit = (((CMall)(other)).PurchaseLimit);
				goto IL_0133;
			__obf_state_721_14:
				((CMall)(this)).CommodityName = (string)(((CMall)(other)).CommodityName);
				goto IL_0248;
			__obf_state_721_7:
				((CMall)(this)).Tab = (ETab)((int)((CMall)(other)).Tab);
				goto IL_020f;
			__obf_state_721_1:
				((CMall)(this)).ItemNum = (((CMall)(other)).ItemNum);
				goto IL_029d;
			__obf_state_721_4:
				if (((CMall)(other)).CommodityDesc.Length != 0)
				{
					goto __obf_state_721_2;
				}
				goto IL_0232;
			__obf_state_721_3:
				if (((CMall)(other)).Tab != ETab.Recommend)
				{
					goto __obf_state_721_7;
				}
				goto IL_020f;
			__obf_state_721_18:
				if (((CMall)(other)).CurrencyType != 0)
				{
					goto __obf_state_721_17;
				}
				goto IL_00ac;
			__obf_state_721_6:
				((CMall)(this)).Price = (((CMall)(other)).Price);
				goto IL_010d;
			__obf_state_721_16:
				if (((CMall)(other)).ItemNum != 0)
				{
					goto __obf_state_721_1;
				}
				goto IL_029d;
			__obf_state_721_15:
				if (((CMall)(other)).Price != 0)
				{
					goto __obf_state_721_6;
				}
				goto IL_010d;
			__obf_state_721_10:
				((CMall)(this)).ItemID = (((CMall)(other)).ItemID);
				goto IL_01e7;
			__obf_state_721_0:
				if (((CMall)(other)).CommodityName.Length != 0)
				{
					goto __obf_state_721_14;
				}
				goto IL_0248;
			__obf_state_721_default:
				if (((CMall)(other)).CommodityID != 0)
				{
					goto __obf_state_721_12;
				}
				goto IL_0179;
			__obf_state_721_12:
				((CMall)(this)).CommodityID = (((CMall)(other)).CommodityID);
				goto IL_0179;
			__obf_state_721_2:
				((CMall)(this)).CommodityDesc = (string)(((CMall)(other)).CommodityDesc);
				goto IL_0232;
			__obf_state_721_11:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0179:
				goto __obf_state_721_9;
			IL_01e7:
				goto __obf_state_721_16;
			IL_0133:
				goto __obf_state_721_18;
			IL_010d:
				goto __obf_state_721_11;
			IL_00ac:
				goto __obf_state_721_15;
			IL_0232:
				goto __obf_state_721_13;
			IL_029d:
				goto __obf_state_721_3;
			IL_020f:
				goto __obf_state_721_0;
			IL_0248:
				goto __obf_state_721_4;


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
				int num = 3;
				while (true)
				{
					switch (num)
					{
					case 22:
						num = ((num2 != (uint)(24)) ? 6 : 19);
						continue;
					case 20:
						((CMall)(this)).Tab = (ETab)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 19:
						((CMall)(this)).ItemNum = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						num = ((num2 > (uint)16) ? 22 : 9);
						continue;
					case 6:
						if (num2 != (uint)32)
						{
							goto IL_0272;
						}
						num = 20;
						continue;
					case 9:
						num = ((num2 != (uint)8) ? 15 : 16);
						continue;
					case 3:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 8;
						continue;
					case 11:
						if (num2 != (uint)ExprUtility.Multiply((204414885), (71198922)))
						{
							goto IL_0272;
						}
						num = 5;
						continue;
					case 17:
						((CMall)(this)).CommodityName = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 0:
						num = ((num2 == (uint)(42)) ? 17 : 11);
						continue;
					case 10:
						num = ((num2 == (uint)64) ? 18 : 21);
						continue;
					case 13:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 14:
						((CMall)(this)).ItemID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 12:
						num = ((num2 <= (uint)(50)) ? 0 : 7);
						continue;
					case 7:
						num = ((num2 != (uint)56) ? 10 : 2);
						continue;
					case 15:
						if (num2 != (uint)16)
						{
							goto IL_0272;
						}
						num = 14;
						continue;
					case 1:
						((CMall)(this)).Price = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						((CMall)(this)).CommodityDesc = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					default:
						num = ((num2 <= (uint)32) ? 4 : 12);
						continue;
					case 18:
						((CMall)(this)).CurrencyType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						((CMall)(this)).PurchaseLimit = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 21:
						if (num2 != (uint)72)
						{
							goto IL_0272;
						}
						num = 1;
						continue;
					case 16:
						{
							((CMall)(this)).CommodityID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_0272:
						num = 13;
						continue;
					}
					break;
				}
			}
		}
	}
}
