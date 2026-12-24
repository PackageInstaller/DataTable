namespace Cfg.ChessCardShop
{
	public sealed class CCultivationShopRule : IMessage<CCultivationShopRule>, IMessage, IEquatable<CCultivationShopRule>, IDeepCloneable<CCultivationShopRule>, IBufferMessage
	{
		private static readonly MessageParser<CCultivationShopRule> _parser = new MessageParser<CCultivationShopRule>(() => new CCultivationShopRule());

		private UnknownFieldSet _unknownFields;

		public const int ScriptIDFieldNumber = 1;

		private int scriptID_;

		public const int ShopLevelListFieldNumber = 2;

		private static readonly FieldCodec<CShopLevel> _repeated_shopLevelList_codec = FieldCodec.ForMessage(((uint)18), (MessageParser<Cfg.ChessCardShop.CShopLevel>)(Cfg.ChessCardShop.CShopLevel.Parser));

		private readonly RepeatedField<CShopLevel> shopLevelList_ = new RepeatedField<CShopLevel>();

		[DebuggerNonUserCode]
		public static MessageParser<CCultivationShopRule> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgChessCardShopReflection.Descriptor)).MessageTypes[5];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.ChessCardShop.CCultivationShopRule.Descriptor;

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
			shopLevelList_ = ((RepeatedField<Cfg.ChessCardShop.CShopLevel>)(other.shopLevelList_)).Clone();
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
			return ((Cfg.ChessCardShop.CCultivationShopRule)(this)).Equals((Cfg.ChessCardShop.CCultivationShopRule)(other as CCultivationShopRule));
		}

		[DebuggerNonUserCode]
		public bool Equals(CCultivationShopRule other)
		{
			int num = ((other == null) ? 2 : 3);
			while (true)
			{
				switch (num)
				{
				default:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 3:
					num = ((other == this) ? 6 : 1);
					break;
				case 7:
					num = ((!((RepeatedField<Cfg.ChessCardShop.CShopLevel>)(shopLevelList_)).Equals((RepeatedField<Cfg.ChessCardShop.CShopLevel>)(other.shopLevelList_))) ? 4 : 0);
					break;
				case 5:
					return (byte)(0) != 0;
				case 6:
					return (byte)(1) != 0;
				case 1:
					num = ((((Cfg.ChessCardShop.CCultivationShopRule)(this)).ScriptID == ((Cfg.ChessCardShop.CCultivationShopRule)(other)).ScriptID) ? 7 : 5);
					break;
				case 4:
					return (byte)(0) != 0;
				case 0:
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
				case 3:
					num2 ^= _unknownFields.GetHashCode();
					break;
				default:
					num2 = ExprUtility.Xor((-2097817526), (-2097817525));
					if (((Cfg.ChessCardShop.CCultivationShopRule)(this)).ScriptID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_001e;
				case 0:
					num2 ^= shopLevelList_.GetHashCode();
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				case 1:
					{
						num2 ^= ((Cfg.ChessCardShop.CCultivationShopRule)(this)).ScriptID.GetHashCode();
						goto IL_001e;
					}
					IL_001e:
					num = 0;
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
						goto __obf_state_1373_default;
			__obf_state_1373_0:
				((RepeatedField<Cfg.ChessCardShop.CShopLevel>)(shopLevelList_)).WriteTo(ref output, (FieldCodec<Cfg.ChessCardShop.CShopLevel>)(_repeated_shopLevelList_codec));
				if (_unknownFields != null)
				{
					goto __obf_state_1373_3;
				}
				return;
			__obf_state_1373_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.ChessCardShop.CCultivationShopRule)(this)).ScriptID));
				goto IL_003e;
			__obf_state_1373_default:
				if (((Cfg.ChessCardShop.CCultivationShopRule)(this)).ScriptID != 0)
				{
					goto __obf_state_1373_1;
				}
				goto IL_003e;
			__obf_state_1373_3:
				{
					((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
					return;
				}
			IL_003e:
				goto __obf_state_1373_0;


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
					num2 += ((RepeatedField<Cfg.ChessCardShop.CShopLevel>)(shopLevelList_)).CalculateSize((FieldCodec<Cfg.ChessCardShop.CShopLevel>)(_repeated_shopLevelList_codec));
					if (_unknownFields != null)
					{
						num = 3;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (((Cfg.ChessCardShop.CCultivationShopRule)(this)).ScriptID != 0)
					{
						num = 1;
						continue;
					}
					goto IL_00be;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeInt32Size((((Cfg.ChessCardShop.CCultivationShopRule)(this)).ScriptID));
					goto IL_00be;
				case 3:
					{
						num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
						break;
					}
					IL_00be:
					num = 0;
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
						goto __obf_state_1374_default;
			__obf_state_1374_0:
				((Cfg.ChessCardShop.CCultivationShopRule)(this)).ScriptID = (((Cfg.ChessCardShop.CCultivationShopRule)(other)).ScriptID);
				goto IL_002a;
			__obf_state_1374_default:
				if (((Cfg.ChessCardShop.CCultivationShopRule)(other)).ScriptID != 0)
				{
					goto __obf_state_1374_0;
				}
				goto IL_002a;
			__obf_state_1374_2:
				{
					((RepeatedField<Cfg.ChessCardShop.CShopLevel>)(shopLevelList_)).Add((IEnumerable<Cfg.ChessCardShop.CShopLevel>)(other.shopLevelList_));
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_002a:
				goto __obf_state_1374_2;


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
					default:
						num = ((num2 != (uint)8) ? 5 : 3);
						continue;
					case 2:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 1:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 0;
						continue;
					case 4:
						((RepeatedField<Cfg.ChessCardShop.CShopLevel>)(shopLevelList_)).AddEntriesFrom(ref input, (FieldCodec<Cfg.ChessCardShop.CShopLevel>)(_repeated_shopLevelList_codec));
						break;
					case 3:
						((Cfg.ChessCardShop.CCultivationShopRule)(this)).ScriptID = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 5:
						num = ((num2 != (uint)18) ? 2 : 4);
						continue;
					}
					break;
				}
			}
		}
	}
}
