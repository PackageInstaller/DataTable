namespace Cfg.ReflectionCardShop
{
	public sealed class CShopLevel : IMessage<CShopLevel>, IMessage, IEquatable<CShopLevel>, IDeepCloneable<CShopLevel>, IBufferMessage
	{
		private static readonly MessageParser<CShopLevel> _parser = new MessageParser<CShopLevel>(() => new CShopLevel());

		private UnknownFieldSet _unknownFields;

		public const int ShopLevelFieldNumber = 1;

		private int shopLevel_;

		public const int CardGroupIDFieldNumber = 2;

		private int cardGroupID_;

		public const int NumFieldNumber = 3;

		private int num_;

		public const int UsePTFieldNumber = 4;

		private static readonly FieldCodec<int> _repeated_usePT_codec = FieldCodec.ForInt32(((uint)34));

		private readonly RepeatedField<int> usePT_ = new RepeatedField<int>();

		[DebuggerNonUserCode]
		public static MessageParser<CShopLevel> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgReflectionCardShopReflection.Descriptor)).MessageTypes[3];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.ReflectionCardShop.CShopLevel.Descriptor;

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
		public RepeatedField<int> UsePT => usePT_;

		[DebuggerNonUserCode]
		public CShopLevel()
		{
		}

		[DebuggerNonUserCode]
		public CShopLevel(CShopLevel other)
			: this()
		{
			shopLevel_ = other.shopLevel_;
			cardGroupID_ = other.cardGroupID_;
			num_ = other.num_;
			usePT_ = ((RepeatedField<int>)(other.usePT_)).Clone();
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
			return ((Cfg.ReflectionCardShop.CShopLevel)(this)).Equals((Cfg.ReflectionCardShop.CShopLevel)(other as CShopLevel));
		}

		[DebuggerNonUserCode]
		public bool Equals(CShopLevel other)
		{
			int num = ((other != null) ? 2 : 9);
			while (true)
			{
				switch (num)
				{
				case 8:
					num = ((!((RepeatedField<int>)(usePT_)).Equals((RepeatedField<int>)(other.usePT_))) ? 11 : 7);
					break;
				case 10:
					num = ((((Cfg.ReflectionCardShop.CShopLevel)(this)).ShopLevel != ((Cfg.ReflectionCardShop.CShopLevel)(other)).ShopLevel) ? 0 : 4);
					break;
				case 1:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					num = ((((Cfg.ReflectionCardShop.CShopLevel)(this)).Num == ((Cfg.ReflectionCardShop.CShopLevel)(other)).Num) ? 8 : 6);
					break;
				case 3:
					return (byte)(0) != 0;
				case 0:
					return (byte)(0) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 4:
					num = ((((Cfg.ReflectionCardShop.CShopLevel)(this)).CardGroupID == ((Cfg.ReflectionCardShop.CShopLevel)(other)).CardGroupID) ? 5 : 3);
					break;
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 11:
					return (byte)(0) != 0;
				case 2:
					num = ((other == this) ? 1 : 10);
					break;
				case 7:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					num2 = ExprUtility.Xor((num2), (((Cfg.ReflectionCardShop.CShopLevel)(this)).Num.GetHashCode()));
					goto IL_0031;
				case 6:
					num2 ^= ((Cfg.ReflectionCardShop.CShopLevel)(this)).ShopLevel.GetHashCode();
					goto IL_009f;
				case 0:
					if (((Cfg.ReflectionCardShop.CShopLevel)(this)).CardGroupID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00fb;
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 2:
					num2 ^= usePT_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					num2 ^= ((Cfg.ReflectionCardShop.CShopLevel)(this)).CardGroupID.GetHashCode();
					goto IL_00fb;
				default:
					num2 = 1;
					if (((Cfg.ReflectionCardShop.CShopLevel)(this)).ShopLevel != 0)
					{
						num = 6;
						continue;
					}
					goto IL_009f;
				case 4:
					{
						if (((Cfg.ReflectionCardShop.CShopLevel)(this)).Num != 0)
						{
							num = 5;
							continue;
						}
						goto IL_0031;
					}
					IL_009f:
					num = 0;
					continue;
					IL_0031:
					num = 2;
					continue;
					IL_00fb:
					num = 4;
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
						goto __obf_state_583_default;
			__obf_state_583_5:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.ReflectionCardShop.CShopLevel)(this)).ShopLevel));
				goto IL_0150;
			__obf_state_583_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.ReflectionCardShop.CShopLevel)(this)).CardGroupID));
				goto IL_007c;
			__obf_state_583_2:
				((RepeatedField<int>)(usePT_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_usePT_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_583_3;
				}
				return;
			__obf_state_583_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.ReflectionCardShop.CShopLevel)(this)).Num));
				goto IL_0074;
			__obf_state_583_1:
				if (((Cfg.ReflectionCardShop.CShopLevel)(this)).CardGroupID != 0)
				{
					goto __obf_state_583_6;
				}
				goto IL_007c;
			__obf_state_583_default:
				if (((Cfg.ReflectionCardShop.CShopLevel)(this)).ShopLevel != 0)
				{
					goto __obf_state_583_5;
				}
				goto IL_0150;
			__obf_state_583_3:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_583_4:
				{
					if (((Cfg.ReflectionCardShop.CShopLevel)(this)).Num != 0)
					{
						goto __obf_state_583_0;
					}
					goto IL_0074;
				}
			IL_007c:
				goto __obf_state_583_4;
			IL_0074:
				goto __obf_state_583_2;
			IL_0150:
				goto __obf_state_583_1;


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
				case 5:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.ReflectionCardShop.CShopLevel)(this)).CardGroupID));
					goto IL_00fa;
				default:
					num2 = 0;
					if (((Cfg.ReflectionCardShop.CShopLevel)(this)).ShopLevel != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00ef;
				case 0:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.ReflectionCardShop.CShopLevel)(this)).ShopLevel));
					goto IL_00ef;
				case 7:
					if (((Cfg.ReflectionCardShop.CShopLevel)(this)).Num != 0)
					{
						num = 4;
						continue;
					}
					goto IL_008e;
				case 6:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					if (((Cfg.ReflectionCardShop.CShopLevel)(this)).CardGroupID != 0)
					{
						num = 5;
						continue;
					}
					goto IL_00fa;
				case 4:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.ReflectionCardShop.CShopLevel)(this)).Num));
					goto IL_008e;
				case 1:
					{
						num2 += ((RepeatedField<int>)(usePT_)).CalculateSize((FieldCodec<int>)(_repeated_usePT_codec));
						if (_unknownFields != null)
						{
							num = 6;
							continue;
						}
						break;
					}
					IL_00fa:
					num = 7;
					continue;
					IL_00ef:
					num = 2;
					continue;
					IL_008e:
					num = 1;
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
						goto __obf_state_584_default;
			__obf_state_584_1:
				((Cfg.ReflectionCardShop.CShopLevel)(this)).Num = (((Cfg.ReflectionCardShop.CShopLevel)(other)).Num);
				goto IL_0057;
			__obf_state_584_3:
				((Cfg.ReflectionCardShop.CShopLevel)(this)).ShopLevel = (((Cfg.ReflectionCardShop.CShopLevel)(other)).ShopLevel);
				goto IL_00a1;
			__obf_state_584_5:
				if (((Cfg.ReflectionCardShop.CShopLevel)(other)).Num != 0)
				{
					goto __obf_state_584_1;
				}
				goto IL_0057;
			__obf_state_584_6:
				if (((Cfg.ReflectionCardShop.CShopLevel)(other)).CardGroupID != 0)
				{
					goto __obf_state_584_0;
				}
				goto IL_0077;
			__obf_state_584_0:
				((Cfg.ReflectionCardShop.CShopLevel)(this)).CardGroupID = (((Cfg.ReflectionCardShop.CShopLevel)(other)).CardGroupID);
				goto IL_0077;
			__obf_state_584_default:
				if (((Cfg.ReflectionCardShop.CShopLevel)(other)).ShopLevel != 0)
				{
					goto __obf_state_584_3;
				}
				goto IL_00a1;
			__obf_state_584_2:
				{
					((RepeatedField<int>)(usePT_)).Add((IEnumerable<int>)(other.usePT_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_00a1:
				goto __obf_state_584_6;
			IL_0077:
				goto __obf_state_584_5;
			IL_0057:
				goto __obf_state_584_2;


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
				int num = 6;
				while (true)
				{
					switch (num)
					{
					case 3:
						((Cfg.ReflectionCardShop.CShopLevel)(this)).CardGroupID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 7:
						((RepeatedField<int>)(usePT_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_usePT_codec));
						break;
					case 9:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 10:
						if (num2 != (uint)32)
						{
							num = 11;
							continue;
						}
						goto IL_0071;
					case 11:
						if (num2 == (uint)34)
						{
							goto IL_0071;
						}
						goto IL_014f;
					case 6:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 8;
							continue;
						}
						return;
					case 0:
						if (num2 == (uint)16)
						{
							num = 3;
							continue;
						}
						goto IL_014f;
					case 2:
						((Cfg.ReflectionCardShop.CShopLevel)(this)).ShopLevel = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 1:
						num = ((num2 == (uint)(24)) ? 4 : 10);
						continue;
					default:
						num = ((num2 <= (uint)16) ? 5 : 1);
						continue;
					case 5:
						num = ((num2 == (uint)8) ? 2 : 0);
						continue;
					case 4:
						{
							((Cfg.ReflectionCardShop.CShopLevel)(this)).Num = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_014f:
						num = 9;
						continue;
						IL_0071:
						num = 7;
						continue;
					}
					break;
				}
			}
		}
	}
}
