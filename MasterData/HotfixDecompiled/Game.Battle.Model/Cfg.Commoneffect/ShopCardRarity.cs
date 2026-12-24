namespace Cfg.Commoneffect
{
	public sealed class ShopCardRarity : IMessage<ShopCardRarity>, IMessage, IEquatable<ShopCardRarity>, IDeepCloneable<ShopCardRarity>, IBufferMessage
	{
		private static readonly MessageParser<ShopCardRarity> _parser = new MessageParser<ShopCardRarity>(() => new ShopCardRarity());

		private UnknownFieldSet _unknownFields;

		public const int RarityFieldNumber = 1;

		private global::Cfg.Board.ERarityType rarity_;

		[DebuggerNonUserCode]
		public static MessageParser<ShopCardRarity> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgCommoneffectReflection.Descriptor)).MessageTypes[13];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Commoneffect.ShopCardRarity.Descriptor;

		[DebuggerNonUserCode]
		public global::Cfg.Board.ERarityType Rarity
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
		public ShopCardRarity()
		{
		}

		[DebuggerNonUserCode]
		public ShopCardRarity(ShopCardRarity other)
			: this()
		{
			rarity_ = other.rarity_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public ShopCardRarity Clone()
		{
			return new ShopCardRarity(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Commoneffect.ShopCardRarity)(this)).Equals((Cfg.Commoneffect.ShopCardRarity)(other as ShopCardRarity));
		}

		[DebuggerNonUserCode]
		public bool Equals(ShopCardRarity other)
		{
			int num = ((other != null) ? 3 : 2);
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((other != this) ? 4 : 0);
					break;
				case 4:
					num = ((((Cfg.Commoneffect.ShopCardRarity)(this)).Rarity == ((Cfg.Commoneffect.ShopCardRarity)(other)).Rarity) ? 1 : 5);
					break;
				default:
					return (byte)(0) != 0;
				case 0:
					return (byte)(1) != 0;
				case 1:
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
				default:
					num2 = 1;
					if (((Cfg.Commoneffect.ShopCardRarity)(this)).Rarity != global::Cfg.Board.ERarityType.Nan)
					{
						num = 3;
						continue;
					}
					goto IL_0089;
				case 3:
					num2 ^= ((Cfg.Commoneffect.ShopCardRarity)(this)).Rarity.GetHashCode();
					goto IL_0089;
				case 2:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 1:
					{
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_0089:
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
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (_unknownFields != null)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				case 3:
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
					((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Commoneffect.ShopCardRarity)(this)).Rarity));
					break;
				default:
					if (((Cfg.Commoneffect.ShopCardRarity)(this)).Rarity != global::Cfg.Board.ERarityType.Nan)
					{
						num = 3;
						continue;
					}
					break;
				}
				num = 0;
			}
		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Commoneffect.ShopCardRarity)(this)).Rarity));
					goto IL_0078;
				default:
					num2 = 0;
					if (((Cfg.Commoneffect.ShopCardRarity)(this)).Rarity != global::Cfg.Board.ERarityType.Nan)
					{
						num = 3;
						continue;
					}
					goto IL_0078;
				case 1:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 2:
					{
						if (_unknownFields != null)
						{
							num = 1;
							continue;
						}
						break;
					}
					IL_0078:
					num = 2;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(ShopCardRarity other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_1070_default;
			__obf_state_1070_2:
				((Cfg.Commoneffect.ShopCardRarity)(this)).Rarity = (Cfg.Board.ERarityType)((int)((Cfg.Commoneffect.ShopCardRarity)(other)).Rarity);
				goto IL_0059;
			__obf_state_1070_default:
				if (((Cfg.Commoneffect.ShopCardRarity)(other)).Rarity != global::Cfg.Board.ERarityType.Nan)
				{
					goto __obf_state_1070_2;
				}
				goto IL_0059;
			__obf_state_1070_0:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0059:
				goto __obf_state_1070_0;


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
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						((Cfg.Commoneffect.ShopCardRarity)(this)).Rarity = (Cfg.Board.ERarityType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 0:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) != 0)
						{
							num = 3;
							continue;
						}
						return;
					default:
						num = ((num2 == (uint)8) ? 1 : 2);
						continue;
					}
					break;
				}
			}
		}
	}
}
