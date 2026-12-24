namespace Cfg.ChessCardShop
{
	public sealed class CShopLevel : IMessage<CShopLevel>, IMessage, IEquatable<CShopLevel>, IDeepCloneable<CShopLevel>, IBufferMessage
	{
		private static readonly MessageParser<CShopLevel> _parser = new MessageParser<CShopLevel>(() => new CShopLevel());

		private UnknownFieldSet _unknownFields;

		public const int ShopLevelFieldNumber = 1;

		private int shopLevel_;

		public const int RefreshTimesFieldNumber = 2;

		private int refreshTimes_;

		public const int UpgradeTimesFieldNumber = 3;

		private int upgradeTimes_;

		public const int CardGroupIDFieldNumber = 4;

		private int cardGroupID_;

		public const int NumFieldNumber = 5;

		private int num_;

		public const int CardLevelMaxFieldNumber = 6;

		private int cardLevelMax_;

		[DebuggerNonUserCode]
		public static MessageParser<CShopLevel> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgChessCardShopReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.ChessCardShop.CShopLevel.Descriptor;

		[DebuggerNonUserCode]
		public int ShopLevel
		{
			get
			{
				return shopLevel_;
			}
			set
			{
				shopLevel_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RefreshTimes
		{
			get
			{
				return refreshTimes_;
			}
			set
			{
				refreshTimes_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int UpgradeTimes
		{
			get
			{
				return upgradeTimes_;
			}
			set
			{
				upgradeTimes_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CardGroupID
		{
			get
			{
				return cardGroupID_;
			}
			set
			{
				cardGroupID_ = value;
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
		public int CardLevelMax
		{
			get
			{
				return cardLevelMax_;
			}
			set
			{
				cardLevelMax_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CShopLevel()
		{
		}

		[DebuggerNonUserCode]
		public CShopLevel(CShopLevel other)
			: this()
		{
			shopLevel_ = other.shopLevel_;
			refreshTimes_ = other.refreshTimes_;
			upgradeTimes_ = other.upgradeTimes_;
			cardGroupID_ = other.cardGroupID_;
			num_ = other.num_;
			cardLevelMax_ = other.cardLevelMax_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CShopLevel Clone()
		{
			return new CShopLevel(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.ChessCardShop.CShopLevel)(this)).Equals((Cfg.ChessCardShop.CShopLevel)(other as CShopLevel));
		}

		[DebuggerNonUserCode]
		public bool Equals(CShopLevel other)
		{
			int num = ((other == null) ? 14 : 7);
			while (true)
			{
				switch (num)
				{
				case 2:
					num = ((((Cfg.ChessCardShop.CShopLevel)(this)).UpgradeTimes == ((Cfg.ChessCardShop.CShopLevel)(other)).UpgradeTimes) ? 1 : 11);
					break;
				case 11:
					return (byte)(0) != 0;
				case 15:
					num = ((((Cfg.ChessCardShop.CShopLevel)(this)).CardLevelMax != ((Cfg.ChessCardShop.CShopLevel)(other)).CardLevelMax) ? 0 : 12);
					break;
				case 3:
					return (byte)(0) != 0;
				case 6:
					num = ((((Cfg.ChessCardShop.CShopLevel)(this)).Num == ((Cfg.ChessCardShop.CShopLevel)(other)).Num) ? 15 : 3);
					break;
				case 8:
					return (byte)(1) != 0;
				case 4:
					num = ((((Cfg.ChessCardShop.CShopLevel)(this)).ShopLevel != ((Cfg.ChessCardShop.CShopLevel)(other)).ShopLevel) ? 5 : 10);
					break;
				case 9:
					return (byte)(0) != 0;
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 10:
					num = ((((Cfg.ChessCardShop.CShopLevel)(this)).RefreshTimes == ((Cfg.ChessCardShop.CShopLevel)(other)).RefreshTimes) ? 2 : 13);
					break;
				case 7:
					num = ((other == this) ? 8 : 4);
					break;
				case 1:
					num = ((((Cfg.ChessCardShop.CShopLevel)(this)).CardGroupID != ((Cfg.ChessCardShop.CShopLevel)(other)).CardGroupID) ? 9 : 6);
					break;
				case 5:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 12:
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
				case 2:
					if (((Cfg.ChessCardShop.CShopLevel)(this)).UpgradeTimes != 0)
					{
						num = 5;
						continue;
					}
					goto IL_0189;
				case 6:
					if (((Cfg.ChessCardShop.CShopLevel)(this)).RefreshTimes != 0)
					{
						num = 11;
						continue;
					}
					goto IL_00e9;
				case 4:
					if (_unknownFields != null)
					{
						num = 7;
						continue;
					}
					break;
				case 7:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 13:
					num2 ^= ((Cfg.ChessCardShop.CShopLevel)(this)).CardGroupID.GetHashCode();
					goto IL_007a;
				case 5:
					num2 = ExprUtility.Xor((num2), (((Cfg.ChessCardShop.CShopLevel)(this)).UpgradeTimes.GetHashCode()));
					goto IL_0189;
				case 12:
					num2 ^= ((Cfg.ChessCardShop.CShopLevel)(this)).CardLevelMax.GetHashCode();
					goto IL_0204;
				default:
					num2 = 1;
					if (((Cfg.ChessCardShop.CShopLevel)(this)).ShopLevel != 0)
					{
						num = 0;
						continue;
					}
					goto IL_01f9;
				case 3:
					if (((Cfg.ChessCardShop.CShopLevel)(this)).CardLevelMax != 0)
					{
						num = 12;
						continue;
					}
					goto IL_0204;
				case 10:
					num2 ^= ((Cfg.ChessCardShop.CShopLevel)(this)).Num.GetHashCode();
					goto IL_0063;
				case 0:
					num2 ^= ((Cfg.ChessCardShop.CShopLevel)(this)).ShopLevel.GetHashCode();
					goto IL_01f9;
				case 1:
					if (((Cfg.ChessCardShop.CShopLevel)(this)).CardGroupID != 0)
					{
						num = 13;
						continue;
					}
					goto IL_007a;
				case 8:
					if (((Cfg.ChessCardShop.CShopLevel)(this)).Num != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0063;
				case 11:
					{
						num2 ^= ((Cfg.ChessCardShop.CShopLevel)(this)).RefreshTimes.GetHashCode();
						goto IL_00e9;
					}
					IL_0063:
					num = 3;
					continue;
					IL_0189:
					num = 1;
					continue;
					IL_00e9:
					num = 2;
					continue;
					IL_01f9:
					num = 6;
					continue;
					IL_0204:
					num = 4;
					continue;
					IL_007a:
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
						goto __obf_state_1369_default;
			__obf_state_1369_10:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((878968331), (-878968291)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.ChessCardShop.CShopLevel)(this)).Num));
				goto IL_00b0;
			__obf_state_1369_6:
				if (((Cfg.ChessCardShop.CShopLevel)(this)).CardLevelMax != 0)
				{
					goto __obf_state_1369_1;
				}
				goto IL_00d8;
			__obf_state_1369_2:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1369_9:
				if (((Cfg.ChessCardShop.CShopLevel)(this)).Num != 0)
				{
					goto __obf_state_1369_10;
				}
				goto IL_00b0;
			__obf_state_1369_0:
				if (((Cfg.ChessCardShop.CShopLevel)(this)).RefreshTimes != 0)
				{
					goto __obf_state_1369_11;
				}
				goto IL_01a3;
			__obf_state_1369_3:
				if (((Cfg.ChessCardShop.CShopLevel)(this)).UpgradeTimes != 0)
				{
					goto __obf_state_1369_13;
				}
				goto IL_0080;
			__obf_state_1369_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.ChessCardShop.CShopLevel)(this)).ShopLevel));
				goto IL_0210;
			__obf_state_1369_default:
				if (((Cfg.ChessCardShop.CShopLevel)(this)).ShopLevel != 0)
				{
					goto __obf_state_1369_5;
				}
				goto IL_0210;
			__obf_state_1369_4:
				if (((Cfg.ChessCardShop.CShopLevel)(this)).CardGroupID != 0)
				{
					goto __obf_state_1369_7;
				}
				goto IL_0282;
			__obf_state_1369_8:
				if (_unknownFields != null)
				{
					goto __obf_state_1369_2;
				}
				return;
			__obf_state_1369_13:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Xor((-1461353317), (-1461353341)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.ChessCardShop.CShopLevel)(this)).UpgradeTimes));
				goto IL_0080;
			__obf_state_1369_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)32)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.ChessCardShop.CShopLevel)(this)).CardGroupID));
				goto IL_0282;
			__obf_state_1369_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(2107430259 ^ 0x7D9CD543))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.ChessCardShop.CShopLevel)(this)).CardLevelMax));
				goto IL_00d8;
			__obf_state_1369_11:
				{
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.ChessCardShop.CShopLevel)(this)).RefreshTimes));
					goto IL_01a3;
				}
			IL_0282:
				goto __obf_state_1369_9;
			IL_0210:
				goto __obf_state_1369_0;
			IL_00b0:
				goto __obf_state_1369_6;
			IL_0080:
				goto __obf_state_1369_4;
			IL_00d8:
				goto __obf_state_1369_8;
			IL_01a3:
				goto __obf_state_1369_3;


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
				case 2:
					if (_unknownFields != null)
					{
						num = 13;
						continue;
					}
					break;
				case 8:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.ChessCardShop.CShopLevel)(this)).CardGroupID));
					goto IL_017e;
				case 10:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.ChessCardShop.CShopLevel)(this)).Num))));
					goto IL_0173;
				case 11:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.ChessCardShop.CShopLevel)(this)).RefreshTimes));
					goto IL_00f8;
				case 7:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.ChessCardShop.CShopLevel)(this)).CardLevelMax));
					goto IL_0059;
				case 12:
					if (((Cfg.ChessCardShop.CShopLevel)(this)).RefreshTimes != 0)
					{
						num = 11;
						continue;
					}
					goto IL_00f8;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					if (((Cfg.ChessCardShop.CShopLevel)(this)).ShopLevel != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00e2;
				case 6:
					if (((Cfg.ChessCardShop.CShopLevel)(this)).CardGroupID != 0)
					{
						num = 8;
						continue;
					}
					goto IL_017e;
				case 1:
					if (((Cfg.ChessCardShop.CShopLevel)(this)).Num != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0173;
				case 4:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.ChessCardShop.CShopLevel)(this)).UpgradeTimes))));
					goto IL_01e4;
				case 0:
					if (((Cfg.ChessCardShop.CShopLevel)(this)).CardLevelMax != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0059;
				case 9:
					if (((Cfg.ChessCardShop.CShopLevel)(this)).UpgradeTimes != 0)
					{
						num = 4;
						continue;
					}
					goto IL_01e4;
				case 5:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.ChessCardShop.CShopLevel)(this)).ShopLevel))))));
					goto IL_00e2;
				case 13:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_00f8:
					num = 9;
					continue;
					IL_01e4:
					num = 6;
					continue;
					IL_0173:
					num = 0;
					continue;
					IL_017e:
					num = 1;
					continue;
					IL_00e2:
					num = 12;
					continue;
					IL_0059:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CShopLevel other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1370_default;
			__obf_state_1370_7:
				if (((Cfg.ChessCardShop.CShopLevel)(other)).CardLevelMax != 0)
				{
					goto __obf_state_1370_3;
				}
				goto IL_00c3;
			__obf_state_1370_3:
				((Cfg.ChessCardShop.CShopLevel)(this)).CardLevelMax = (((Cfg.ChessCardShop.CShopLevel)(other)).CardLevelMax);
				goto IL_00c3;
			__obf_state_1370_5:
				((Cfg.ChessCardShop.CShopLevel)(this)).RefreshTimes = (((Cfg.ChessCardShop.CShopLevel)(other)).RefreshTimes);
				goto IL_00da;
			__obf_state_1370_9:
				((Cfg.ChessCardShop.CShopLevel)(this)).UpgradeTimes = (((Cfg.ChessCardShop.CShopLevel)(other)).UpgradeTimes);
				goto IL_00ff;
			__obf_state_1370_8:
				if (((Cfg.ChessCardShop.CShopLevel)(other)).CardGroupID != 0)
				{
					goto __obf_state_1370_11;
				}
				goto IL_018f;
			__obf_state_1370_1:
				if (((Cfg.ChessCardShop.CShopLevel)(other)).RefreshTimes != 0)
				{
					goto __obf_state_1370_5;
				}
				goto IL_00da;
			__obf_state_1370_default:
				if (((Cfg.ChessCardShop.CShopLevel)(other)).ShopLevel != 0)
				{
					goto __obf_state_1370_4;
				}
				goto IL_0127;
			__obf_state_1370_2:
				if (((Cfg.ChessCardShop.CShopLevel)(other)).Num != 0)
				{
					goto __obf_state_1370_0;
				}
				goto IL_0132;
			__obf_state_1370_11:
				((Cfg.ChessCardShop.CShopLevel)(this)).CardGroupID = (((Cfg.ChessCardShop.CShopLevel)(other)).CardGroupID);
				goto IL_018f;
			__obf_state_1370_10:
				if (((Cfg.ChessCardShop.CShopLevel)(other)).UpgradeTimes != 0)
				{
					goto __obf_state_1370_9;
				}
				goto IL_00ff;
			__obf_state_1370_4:
				((Cfg.ChessCardShop.CShopLevel)(this)).ShopLevel = (((Cfg.ChessCardShop.CShopLevel)(other)).ShopLevel);
				goto IL_0127;
			__obf_state_1370_0:
				((Cfg.ChessCardShop.CShopLevel)(this)).Num = (((Cfg.ChessCardShop.CShopLevel)(other)).Num);
				goto IL_0132;
			__obf_state_1370_12:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00da:
				goto __obf_state_1370_10;
			IL_0132:
				goto __obf_state_1370_7;
			IL_0127:
				goto __obf_state_1370_1;
			IL_00c3:
				goto __obf_state_1370_12;
			IL_018f:
				goto __obf_state_1370_2;
			IL_00ff:
				goto __obf_state_1370_8;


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
					case 10:
						((Cfg.ChessCardShop.CShopLevel)(this)).Num = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 6:
						if (num2 == (uint)(24))
						{
							num = 4;
							continue;
						}
						goto IL_00e5;
					case 12:
						((Cfg.ChessCardShop.CShopLevel)(this)).CardGroupID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 <= (uint)(24)) ? 3 : 7);
						continue;
					case 11:
						if (num2 != (uint)ExprUtility.Xor((2107430259), (2107430211)))
						{
							goto IL_00e5;
						}
						num = 5;
						continue;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 9;
						continue;
					case 1:
						num = ((num2 == (uint)16) ? 2 : 6);
						continue;
					case 4:
						((Cfg.ChessCardShop.CShopLevel)(this)).UpgradeTimes = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 13:
						((Cfg.ChessCardShop.CShopLevel)(this)).ShopLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 3:
						num = ((num2 != (uint)8) ? 1 : 13);
						continue;
					case 14:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 8:
						num = ((num2 == (uint)(40)) ? 10 : 11);
						continue;
					case 2:
						((Cfg.ChessCardShop.CShopLevel)(this)).RefreshTimes = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						num = ((num2 == (uint)32) ? 12 : 8);
						continue;
					case 5:
						{
							((Cfg.ChessCardShop.CShopLevel)(this)).CardLevelMax = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_00e5:
						num = 14;
						continue;
					}
					break;
				}
			}
		}
	}
}
