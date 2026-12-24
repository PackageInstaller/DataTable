namespace Cfg.ChessCardShop
{
	public sealed class CArenaShopConf : IMessage<CArenaShopConf>, IMessage, IEquatable<CArenaShopConf>, IDeepCloneable<CArenaShopConf>, IBufferMessage
	{
		private static readonly MessageParser<CArenaShopConf> _parser = new MessageParser<CArenaShopConf>(() => new CArenaShopConf());

		private UnknownFieldSet _unknownFields;

		public const int IDFieldNumber = 1;

		private int iD_;

		public const int ShopLevelListFieldNumber = 2;

		private static readonly FieldCodec<CShopLevel> _repeated_shopLevelList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<Cfg.ChessCardShop.CShopLevel>)(Cfg.ChessCardShop.CShopLevel.Parser));

		private readonly RepeatedField<CShopLevel> shopLevelList_ = new RepeatedField<CShopLevel>();

		[DebuggerNonUserCode]
		public static MessageParser<CArenaShopConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgChessCardShopReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.ChessCardShop.CArenaShopConf.Descriptor;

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
		public RepeatedField<CShopLevel> ShopLevelList => shopLevelList_;

		[DebuggerNonUserCode]
		public CArenaShopConf()
		{
		}

		[DebuggerNonUserCode]
		public CArenaShopConf(CArenaShopConf other)
			: this()
		{
			iD_ = other.iD_;
			shopLevelList_ = ((RepeatedField<Cfg.ChessCardShop.CShopLevel>)(other.shopLevelList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CArenaShopConf Clone()
		{
			return new CArenaShopConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.ChessCardShop.CArenaShopConf)(this)).Equals((Cfg.ChessCardShop.CArenaShopConf)(other as CArenaShopConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(CArenaShopConf other)
		{
			int num = ((other != null) ? 6 : 7);
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				case 0:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 1:
					num = ((((Cfg.ChessCardShop.CArenaShopConf)(this)).ID != ((Cfg.ChessCardShop.CArenaShopConf)(other)).ID) ? 2 : 4);
					break;
				case 5:
					return (byte)(0) != 0;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 6:
					num = ((other != this) ? 1 : 0);
					break;
				case 4:
					num = ((!((RepeatedField<Cfg.ChessCardShop.CShopLevel>)(shopLevelList_)).Equals((RepeatedField<Cfg.ChessCardShop.CShopLevel>)(other.shopLevelList_))) ? 5 : 3);
					break;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					num2 ^= shopLevelList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				case 0:
					num2 = ExprUtility.Xor((num2), (((Cfg.ChessCardShop.CArenaShopConf)(this)).ID.GetHashCode()));
					goto IL_0082;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (((Cfg.ChessCardShop.CArenaShopConf)(this)).ID != 0)
						{
							num = 0;
							continue;
						}
						goto IL_0082;
					}
					IL_0082:
					num = 3;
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
						goto __obf_state_1367_default;
			__obf_state_1367_3:
				((RepeatedField<Cfg.ChessCardShop.CShopLevel>)(shopLevelList_)).WriteTo(ref output, (FieldCodec<Cfg.ChessCardShop.CShopLevel>)(_repeated_shopLevelList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_1367_1;
				}
				return;
			__obf_state_1367_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.ChessCardShop.CArenaShopConf)(this)).ID));
				goto IL_0056;
			__obf_state_1367_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_1367_default:
				{
					if (((Cfg.ChessCardShop.CArenaShopConf)(this)).ID != 0)
					{
						goto __obf_state_1367_0;
					}
					goto IL_0056;
				}
			IL_0056:
				goto __obf_state_1367_3;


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
				default:
					num2 = 0;
					if (((Cfg.ChessCardShop.CArenaShopConf)(this)).ID != 0)
					{
						num = 2;
						continue;
					}
					goto IL_0026;
				case 0:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 2:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.ChessCardShop.CArenaShopConf)(this)).ID));
					goto IL_0026;
				case 3:
					{
						num2 += ((RepeatedField<Cfg.ChessCardShop.CShopLevel>)(shopLevelList_)).CalculateSize((FieldCodec<Cfg.ChessCardShop.CShopLevel>)(_repeated_shopLevelList_codec));
						if (_unknownFields != null)
						{
							num = 0;
							continue;
						}
						break;
					}
					IL_0026:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CArenaShopConf other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1368_default;
			__obf_state_1368_default:
				if (((Cfg.ChessCardShop.CArenaShopConf)(other)).ID != 0)
				{
					goto __obf_state_1368_1;
				}
				goto IL_0024;
			__obf_state_1368_1:
				((Cfg.ChessCardShop.CArenaShopConf)(this)).ID = (((Cfg.ChessCardShop.CArenaShopConf)(other)).ID);
				goto IL_0024;
			__obf_state_1368_2:
				{
					((RepeatedField<Cfg.ChessCardShop.CShopLevel>)(shopLevelList_)).Add((IEnumerable<Cfg.ChessCardShop.CShopLevel>)(other.shopLevelList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0024:
				goto __obf_state_1368_2;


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
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 5:
						((RepeatedField<Cfg.ChessCardShop.CShopLevel>)(shopLevelList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.ChessCardShop.CShopLevel>)(_repeated_shopLevelList_codec));
						break;
					default:
						num = ((num2 == (uint)8) ? 1 : 4);
						continue;
					case 1:
						((Cfg.ChessCardShop.CArenaShopConf)(this)).ID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 4:
						num = ((num2 == (uint)18) ? 5 : 0);
						continue;
					case 0:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					}
					break;
				}
			}
		}
	}
}
