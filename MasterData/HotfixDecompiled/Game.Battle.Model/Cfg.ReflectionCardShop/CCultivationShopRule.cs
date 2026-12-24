namespace Cfg.ReflectionCardShop
{
	public sealed class CCultivationShopRule : IMessage<CCultivationShopRule>, IMessage, IEquatable<CCultivationShopRule>, IDeepCloneable<CCultivationShopRule>, IBufferMessage
	{
		private static readonly MessageParser<CCultivationShopRule> _parser = new MessageParser<CCultivationShopRule>(() => new CCultivationShopRule());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIDFieldNumber = 1;

		private int scriptID_;

		public const int ShopLevelListFieldNumber = 2;

		private static readonly FieldCodec<CShopLevel> _repeated_shopLevelList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<Cfg.ReflectionCardShop.CShopLevel>)(Cfg.ReflectionCardShop.CShopLevel.Parser));

		private readonly RepeatedField<CShopLevel> shopLevelList_ = new RepeatedField<CShopLevel>();

		[DebuggerNonUserCode]
		public static MessageParser<CCultivationShopRule> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgReflectionCardShopReflection.Descriptor)).MessageTypes[5];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.ReflectionCardShop.CCultivationShopRule.Descriptor;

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
		public RepeatedField<CShopLevel> ShopLevelList => shopLevelList_;

		[DebuggerNonUserCode]
		public CCultivationShopRule()
		{
		}

		[DebuggerNonUserCode]
		public CCultivationShopRule(CCultivationShopRule other)
			: this()
		{
			scriptID_ = other.scriptID_;
			shopLevelList_ = ((RepeatedField<Cfg.ReflectionCardShop.CShopLevel>)(other.shopLevelList_)).Clone();
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CCultivationShopRule Clone()
		{
			return new CCultivationShopRule(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.ReflectionCardShop.CCultivationShopRule)(this)).Equals((Cfg.ReflectionCardShop.CCultivationShopRule)(other as CCultivationShopRule));
		}

		[DebuggerNonUserCode]
		public bool Equals(CCultivationShopRule other)
		{
			int num = ((other != null) ? 2 : 4);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((((Cfg.ReflectionCardShop.CCultivationShopRule)(this)).ScriptID == ((Cfg.ReflectionCardShop.CCultivationShopRule)(other)).ScriptID) ? 6 : 1);
					break;
				case 2:
					num = ((other == this) ? 3 : 5);
					break;
				case 7:
					return (byte)(0) != 0;
				default:
					return (byte)(0) != 0;
				case 1:
					return (byte)(0) != 0;
				case 6:
					num = (((RepeatedField<Cfg.ReflectionCardShop.CShopLevel>)(shopLevelList_)).Equals((RepeatedField<Cfg.ReflectionCardShop.CShopLevel>)(other.shopLevelList_)) ? 0 : 7);
					break;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 0:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 ^= shopLevelList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 0;
						continue;
					}
					break;
				case 2:
					num2 = ExprUtility.Xor((num2), (((Cfg.ReflectionCardShop.CCultivationShopRule)(this)).ScriptID.GetHashCode()));
					goto IL_007f;
				case 0:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					{
						num2 = ExprUtility.Xor((-2097817526), (-2097817525));
						if (((Cfg.ReflectionCardShop.CCultivationShopRule)(this)).ScriptID != 0)
						{
							num = 2;
							continue;
						}
						goto IL_007f;
					}
					IL_007f:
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
						goto __obf_state_587_default;
			__obf_state_587_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.ReflectionCardShop.CCultivationShopRule)(this)).ScriptID));
				goto IL_001e;
			__obf_state_587_1:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_587_3:
				((RepeatedField<Cfg.ReflectionCardShop.CShopLevel>)(shopLevelList_)).WriteTo(ref output, (FieldCodec<Cfg.ReflectionCardShop.CShopLevel>)(_repeated_shopLevelList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_587_1;
				}
				return;
			__obf_state_587_default:
				{
					if (((Cfg.ReflectionCardShop.CCultivationShopRule)(this)).ScriptID != 0)
					{
						goto __obf_state_587_0;
					}
					goto IL_001e;
				}
			IL_001e:
				goto __obf_state_587_3;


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
				case 0:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.ReflectionCardShop.CCultivationShopRule)(this)).ScriptID))));
					goto IL_0065;
				default:
					num2 = 0;
					if (((Cfg.ReflectionCardShop.CCultivationShopRule)(this)).ScriptID != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0065;
				case 2:
					num2 += ((UnknownFieldSet)(_unknownFields)).CalculateSize();
					break;
				case 3:
					{
						num2 += ((RepeatedField<Cfg.ReflectionCardShop.CShopLevel>)(shopLevelList_)).CalculateSize((FieldCodec<Cfg.ReflectionCardShop.CShopLevel>)(_repeated_shopLevelList_codec));
						if (_unknownFields != null)
						{
							num = 2;
							continue;
						}
						break;
					}
					IL_0065:
					num = 3;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CCultivationShopRule other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_588_default;
			__obf_state_588_default:
				if (((Cfg.ReflectionCardShop.CCultivationShopRule)(other)).ScriptID != 0)
				{
					goto __obf_state_588_1;
				}
				goto IL_0059;
			__obf_state_588_1:
				((Cfg.ReflectionCardShop.CCultivationShopRule)(this)).ScriptID = (((Cfg.ReflectionCardShop.CCultivationShopRule)(other)).ScriptID);
				goto IL_0059;
			__obf_state_588_2:
				{
					((RepeatedField<Cfg.ReflectionCardShop.CShopLevel>)(shopLevelList_)).Add((IEnumerable<Cfg.ReflectionCardShop.CShopLevel>)(other.shopLevelList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0059:
				goto __obf_state_588_2;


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
					case 4:
						((RepeatedField<Cfg.ReflectionCardShop.CShopLevel>)(shopLevelList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.ReflectionCardShop.CShopLevel>)(_repeated_shopLevelList_codec));
						break;
					case 1:
						((Cfg.ReflectionCardShop.CCultivationShopRule)(this)).ScriptID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					default:
						num = ((num2 != (uint)8) ? 0 : 1);
						continue;
					case 0:
						num = ((num2 == (uint)18) ? 4 : 5);
						continue;
					case 2:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 3;
						continue;
					case 5:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					}
					break;
				}
			}
		}
	}
}
