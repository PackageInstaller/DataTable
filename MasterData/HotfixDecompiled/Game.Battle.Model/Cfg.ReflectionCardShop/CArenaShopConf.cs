namespace Cfg.ReflectionCardShop
{
	public sealed class CArenaShopConf : IMessage<CArenaShopConf>, IMessage, IEquatable<CArenaShopConf>, IDeepCloneable<CArenaShopConf>, IBufferMessage
	{
		private static readonly MessageParser<CArenaShopConf> _parser = new MessageParser<CArenaShopConf>(() => new CArenaShopConf());

		private UnknownFieldSet _unknownFields;

		public const int IDFieldNumber = 1;

		private int iD_;

		public const int ShopLevelListFieldNumber = 2;

		private static readonly FieldCodec<CShopLevel> _repeated_shopLevelList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<Cfg.ReflectionCardShop.CShopLevel>)(Cfg.ReflectionCardShop.CShopLevel.Parser));

		private readonly RepeatedField<CShopLevel> shopLevelList_ = new RepeatedField<CShopLevel>();

		[DebuggerNonUserCode]
		public static MessageParser<CArenaShopConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgReflectionCardShopReflection.Descriptor)).MessageTypes[2];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.ReflectionCardShop.CArenaShopConf.Descriptor;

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
			shopLevelList_ = ((RepeatedField<Cfg.ReflectionCardShop.CShopLevel>)(other.shopLevelList_)).Clone();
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
			return ((Cfg.ReflectionCardShop.CArenaShopConf)(this)).Equals((Cfg.ReflectionCardShop.CArenaShopConf)(other as CArenaShopConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(CArenaShopConf other)
		{
			int num = ((other == null) ? 1 : 5);
			while (true)
			{
				switch (num)
				{
				case 6:
					num = (((RepeatedField<Cfg.ReflectionCardShop.CShopLevel>)(shopLevelList_)).Equals((RepeatedField<Cfg.ReflectionCardShop.CShopLevel>)(other.shopLevelList_)) ? 3 : 4);
					break;
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 0:
					num = ((((Cfg.ReflectionCardShop.CArenaShopConf)(this)).ID != ((Cfg.ReflectionCardShop.CArenaShopConf)(other)).ID) ? 2 : 6);
					break;
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 7:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					num = ((other == this) ? 7 : 0);
					break;
				case 3:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 3:
					num2 = ExprUtility.Xor((num2), (((Cfg.ReflectionCardShop.CArenaShopConf)(this)).ID.GetHashCode()));
					goto IL_00a6;
				case 1:
					num2 ^= shopLevelList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 2;
						continue;
					}
					break;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (((Cfg.ReflectionCardShop.CArenaShopConf)(this)).ID != 0)
						{
							num = 3;
							continue;
						}
						goto IL_00a6;
					}
					IL_00a6:
					num = 1;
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
						goto __obf_state_581_default;
			__obf_state_581_3:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.ReflectionCardShop.CArenaShopConf)(this)).ID));
				goto IL_00a3;
			__obf_state_581_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_581_default:
				if (((Cfg.ReflectionCardShop.CArenaShopConf)(this)).ID != 0)
				{
					goto __obf_state_581_3;
				}
				goto IL_00a3;
			__obf_state_581_0:
				{
					((RepeatedField<Cfg.ReflectionCardShop.CShopLevel>)(shopLevelList_)).WriteTo(ref output, (FieldCodec<Cfg.ReflectionCardShop.CShopLevel>)(_repeated_shopLevelList_codec));
					if (_unknownFields != null)
					{
						goto __obf_state_581_1;
					}
					return;
				}
			IL_00a3:
				goto __obf_state_581_0;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 += ((RepeatedField<Cfg.ReflectionCardShop.CShopLevel>)(shopLevelList_)).CalculateSize((FieldCodec<Cfg.ReflectionCardShop.CShopLevel>)(_repeated_shopLevelList_codec));
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((Cfg.ReflectionCardShop.CArenaShopConf)(this)).ID != 0)
					{
						num = 3;
						continue;
					}
					goto IL_0026;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					{
						num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.ReflectionCardShop.CArenaShopConf)(this)).ID));
						goto IL_0026;
					}
					IL_0026:
					num = 0;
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
						goto __obf_state_582_default;
			__obf_state_582_default:
				if (((Cfg.ReflectionCardShop.CArenaShopConf)(other)).ID != 0)
				{
					goto __obf_state_582_1;
				}
				goto IL_0049;
			__obf_state_582_1:
				((Cfg.ReflectionCardShop.CArenaShopConf)(this)).ID = (((Cfg.ReflectionCardShop.CArenaShopConf)(other)).ID);
				goto IL_0049;
			__obf_state_582_0:
				{
					((RepeatedField<Cfg.ReflectionCardShop.CShopLevel>)(shopLevelList_)).Add((IEnumerable<Cfg.ReflectionCardShop.CShopLevel>)(other.shopLevelList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0049:
				goto __obf_state_582_0;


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
					case 3:
						((RepeatedField<Cfg.ReflectionCardShop.CShopLevel>)(shopLevelList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.ReflectionCardShop.CShopLevel>)(_repeated_shopLevelList_codec));
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 0;
							continue;
						}
						return;
					case 4:
						num = ((num2 != (uint)18) ? 2 : 3);
						continue;
					case 5:
						((Cfg.ReflectionCardShop.CArenaShopConf)(this)).ID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					default:
						num = ((num2 != (uint)8) ? 4 : 5);
						continue;
					}
					break;
				}
			}
		}
	}
}
