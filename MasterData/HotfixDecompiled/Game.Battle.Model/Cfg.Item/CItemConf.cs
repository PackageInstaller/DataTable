namespace Cfg.Item
{
	public sealed class CItemConf : IMessage<CItemConf>, IMessage, IEquatable<CItemConf>, IDeepCloneable<CItemConf>, IBufferMessage
	{
		private static readonly MessageParser<CItemConf> _parser = new MessageParser<CItemConf>(() => new CItemConf());

		private UnknownFieldSet _unknownFields;

		public const int IdFieldNumber = 1;

		private int id_;

		public const int TypeFieldNumber = 2;

		private EItemType type_;

		public const int ShowTypeFieldNumber = 3;

		private EItemShowType showType_;

		public const int ReferenceIdFieldNumber = 4;

		private static readonly FieldCodec<int> _repeated_referenceId_codec = FieldCodec.ForInt32(((uint)34));

		private readonly RepeatedField<int> referenceId_ = new RepeatedField<int>();

		public const int MaxStackFieldNumber = 5;

		private int maxStack_;

		public const int NameFieldNumber = 6;

		private string name_ = "";

		public const int DescFieldNumber = 7;

		private string desc_ = "";

		public const int ItemIconNameFieldNumber = 8;

		private string itemIconName_ = "";

		public const int CurrencySmallIconNameFieldNumber = 9;

		private string currencySmallIconName_ = "";

		public const int QualityFieldNumber = 10;

		private EItemQualityType quality_;

		public const int AwardAutoExpandFieldNumber = 11;

		private int awardAutoExpand_;

		public const int BatchUseFieldNumber = 12;

		private int batchUse_;

		public const int FuncIdFieldNumber = 13;

		private int funcId_;

		public const int ConditionIdFieldNumber = 14;

		private int conditionId_;

		public const int UseCountLimitFieldNumber = 15;

		private EItemUseCountLimitType useCountLimit_;

		public const int UseCountFieldNumber = 16;

		private int useCount_;

		public const int CanSellFieldNumber = 17;

		private int canSell_;

		public const int SellToItemidFieldNumber = 18;

		private int sellToItemid_;

		public const int SellItemCountFieldNumber = 19;

		private int sellItemCount_;

		public const int ExpireTypeFieldNumber = 20;

		private int expireType_;

		public const int RelExpireTimeFieldNumber = 21;

		private int relExpireTime_;

		public const int AbsExpireTimeFieldNumber = 22;

		private long absExpireTime_;

		[DebuggerNonUserCode]
		public static MessageParser<CItemConf> Parser => _parser;

		[DebuggerNonUserCode]
		public static MessageDescriptor Descriptor => ((FileDescriptor)(CfgItemReflection.Descriptor)).MessageTypes[1];

		[DebuggerNonUserCode]
		MessageDescriptor IMessage.Descriptor => Cfg.Item.CItemConf.Descriptor;

		[DebuggerNonUserCode]
		public int Id
		{
			get
			{
				return id_;
			}
			set
			{
				id_ = value;
			}
		}

		[DebuggerNonUserCode]
		public EItemType Type
		{
			get
			{
				return type_;
			}
			set
			{
				type_ = value;
			}
		}

		[DebuggerNonUserCode]
		public EItemShowType ShowType
		{
			get
			{
				return showType_;
			}
			set
			{
				showType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public RepeatedField<int> ReferenceId => referenceId_;

		[DebuggerNonUserCode]
		public int MaxStack
		{
			get
			{
				return maxStack_;
			}
			set
			{
				maxStack_ = value;
			}
		}

		[DebuggerNonUserCode]
		public string Name
		{
			get
			{
				return name_;
			}
			set
			{
				name_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string Desc
		{
			get
			{
				return desc_;
			}
			set
			{
				desc_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string ItemIconName
		{
			get
			{
				return itemIconName_;
			}
			set
			{
				itemIconName_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public string CurrencySmallIconName
		{
			get
			{
				return currencySmallIconName_;
			}
			set
			{
				currencySmallIconName_ = ProtoPreconditions.CheckNotNull((string)(value), (string)("value"));
			}
		}

		[DebuggerNonUserCode]
		public EItemQualityType Quality
		{
			get
			{
				return quality_;
			}
			set
			{
				quality_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int AwardAutoExpand
		{
			get
			{
				return awardAutoExpand_;
			}
			set
			{
				awardAutoExpand_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int BatchUse
		{
			get
			{
				return batchUse_;
			}
			set
			{
				batchUse_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int FuncId
		{
			get
			{
				return funcId_;
			}
			set
			{
				funcId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ConditionId
		{
			get
			{
				return conditionId_;
			}
			set
			{
				conditionId_ = value;
			}
		}

		[DebuggerNonUserCode]
		public EItemUseCountLimitType UseCountLimit
		{
			get
			{
				return useCountLimit_;
			}
			set
			{
				useCountLimit_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int UseCount
		{
			get
			{
				return useCount_;
			}
			set
			{
				useCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int CanSell
		{
			get
			{
				return canSell_;
			}
			set
			{
				canSell_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SellToItemid
		{
			get
			{
				return sellToItemid_;
			}
			set
			{
				sellToItemid_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int SellItemCount
		{
			get
			{
				return sellItemCount_;
			}
			set
			{
				sellItemCount_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int ExpireType
		{
			get
			{
				return expireType_;
			}
			set
			{
				expireType_ = value;
			}
		}

		[DebuggerNonUserCode]
		public int RelExpireTime
		{
			get
			{
				return relExpireTime_;
			}
			set
			{
				relExpireTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public long AbsExpireTime
		{
			get
			{
				return absExpireTime_;
			}
			set
			{
				absExpireTime_ = value;
			}
		}

		[DebuggerNonUserCode]
		public CItemConf()
		{
		}

		[DebuggerNonUserCode]
		public CItemConf(CItemConf other)
			: this()
		{
			id_ = other.id_;
			type_ = other.type_;
			showType_ = other.showType_;
			referenceId_ = ((RepeatedField<int>)(other.referenceId_)).Clone();
			maxStack_ = other.maxStack_;
			name_ = other.name_;
			desc_ = other.desc_;
			itemIconName_ = other.itemIconName_;
			currencySmallIconName_ = other.currencySmallIconName_;
			quality_ = other.quality_;
			awardAutoExpand_ = other.awardAutoExpand_;
			batchUse_ = other.batchUse_;
			funcId_ = other.funcId_;
			conditionId_ = other.conditionId_;
			useCountLimit_ = other.useCountLimit_;
			useCount_ = other.useCount_;
			canSell_ = other.canSell_;
			sellToItemid_ = other.sellToItemid_;
			sellItemCount_ = other.sellItemCount_;
			expireType_ = other.expireType_;
			relExpireTime_ = other.relExpireTime_;
			absExpireTime_ = other.absExpireTime_;
			_unknownFields = UnknownFieldSet.Clone((UnknownFieldSet)(other._unknownFields));
		}

		[DebuggerNonUserCode]
		public CItemConf Clone()
		{
			return new CItemConf(this);
		}

		[DebuggerNonUserCode]
		public override bool Equals(object other)
		{
			return ((Cfg.Item.CItemConf)(this)).Equals((Cfg.Item.CItemConf)(other as CItemConf));
		}

		[DebuggerNonUserCode]
		public bool Equals(CItemConf other)
		{
			int num = ((other != null) ? 5 : 7);
			while (true)
			{
				switch (num)
				{
				case 12:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 27:
					num = ((((Cfg.Item.CItemConf)(this)).AbsExpireTime == ((Cfg.Item.CItemConf)(other)).AbsExpireTime) ? 44 : 30);
					break;
				case 37:
					return (byte)(0) != 0;
				case 38:
					num = ((((Cfg.Item.CItemConf)(this)).CurrencySmallIconName != ((Cfg.Item.CItemConf)(other)).CurrencySmallIconName) ? 29 : 11);
					break;
				case 9:
					num = ((((Cfg.Item.CItemConf)(this)).SellToItemid == ((Cfg.Item.CItemConf)(other)).SellToItemid) ? 21 : 3);
					break;
				case 41:
					return (byte)(0) != 0;
				case 19:
					return (byte)(0) != 0;
				case 15:
					num = (((RepeatedField<int>)(referenceId_)).Equals((RepeatedField<int>)(other.referenceId_)) ? 39 : 35);
					break;
				case 26:
					return (byte)(0) != 0;
				case 5:
					num = ((other == this) ? 4 : 25);
					break;
				case 18:
					return (byte)(0) != 0;
				case 8:
					return (byte)(0) != 0;
				case 47:
					num = ((((Cfg.Item.CItemConf)(this)).FuncId != ((Cfg.Item.CItemConf)(other)).FuncId) ? 37 : 36);
					break;
				case 3:
					return (byte)(0) != 0;
				case 0:
					num = ((!(((Cfg.Item.CItemConf)(this)).ItemIconName != ((Cfg.Item.CItemConf)(other)).ItemIconName)) ? 38 : 17);
					break;
				case 24:
					num = ((((Cfg.Item.CItemConf)(this)).Name != ((Cfg.Item.CItemConf)(other)).Name) ? 20 : 10);
					break;
				case 30:
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 1:
					num = ((((Cfg.Item.CItemConf)(this)).UseCountLimit != ((Cfg.Item.CItemConf)(other)).UseCountLimit) ? 26 : 45);
					break;
				case 43:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 40:
					num = ((((Cfg.Item.CItemConf)(this)).ShowType != ((Cfg.Item.CItemConf)(other)).ShowType) ? 19 : 15);
					break;
				case 34:
					num = ((((Cfg.Item.CItemConf)(this)).AwardAutoExpand != ((Cfg.Item.CItemConf)(other)).AwardAutoExpand) ? 13 : 31);
					break;
				case 33:
					return (byte)(0) != 0;
				case 23:
					num = ((((Cfg.Item.CItemConf)(this)).ExpireType == ((Cfg.Item.CItemConf)(other)).ExpireType) ? 22 : 41);
					break;
				case 39:
					num = ((((Cfg.Item.CItemConf)(this)).MaxStack != ((Cfg.Item.CItemConf)(other)).MaxStack) ? 43 : 24);
					break;
				case 46:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 35:
					return (byte)(0) != 0;
				case 25:
					num = ((((Cfg.Item.CItemConf)(this)).Id != ((Cfg.Item.CItemConf)(other)).Id) ? 16 : 14);
					break;
				case 45:
					num = ((((Cfg.Item.CItemConf)(this)).UseCount != ((Cfg.Item.CItemConf)(other)).UseCount) ? 8 : 32);
					break;
				case 16:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 13:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				default:
					return (byte)(0) != 0;
				case 4:
					return (byte)(1) != 0;
				case 28:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 21:
					num = ((((Cfg.Item.CItemConf)(this)).SellItemCount != ((Cfg.Item.CItemConf)(other)).SellItemCount) ? 2 : 23);
					break;
				case 22:
					num = ((((Cfg.Item.CItemConf)(this)).RelExpireTime != ((Cfg.Item.CItemConf)(other)).RelExpireTime) ? 42 : 27);
					break;
				case 29:
					return (byte)(0) != 0;
				case 31:
					num = ((((Cfg.Item.CItemConf)(this)).BatchUse == ((Cfg.Item.CItemConf)(other)).BatchUse) ? 47 : 12);
					break;
				case 14:
					num = ((((Cfg.Item.CItemConf)(this)).Type == ((Cfg.Item.CItemConf)(other)).Type) ? 40 : 33);
					break;
				case 20:
					return (byte)(0) != 0;
				case 36:
					num = ((((Cfg.Item.CItemConf)(this)).ConditionId == ((Cfg.Item.CItemConf)(other)).ConditionId) ? 1 : 6);
					break;
				case 10:
					num = ((!(((Cfg.Item.CItemConf)(this)).Desc != ((Cfg.Item.CItemConf)(other)).Desc)) ? 0 : 28);
					break;
				case 32:
					num = ((((Cfg.Item.CItemConf)(this)).CanSell != ((Cfg.Item.CItemConf)(other)).CanSell) ? 46 : 9);
					break;
				case 17:
					return (byte)(0) != 0;
				case 42:
					return (byte)(0) != 0;
				case 11:
					num = ((((Cfg.Item.CItemConf)(this)).Quality != ((Cfg.Item.CItemConf)(other)).Quality) ? 18 : 34);
					break;
				case 6:
					return (byte)(0) != 0;
				case 44:
					return object.Equals(_unknownFields, other._unknownFields);
				}
			}
		}

		[DebuggerNonUserCode]
		public override int GetHashCode()
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 38:
					num2 ^= ((Cfg.Item.CItemConf)(this)).FuncId.GetHashCode();
					goto IL_0744;
				case 27:
					if (((Cfg.Item.CItemConf)(this)).UseCountLimit != EItemUseCountLimitType.None)
					{
						num = 9;
						continue;
					}
					goto IL_0159;
				case 31:
					num2 ^= ((Cfg.Item.CItemConf)(this)).ItemIconName.GetHashCode();
					goto IL_02e1;
				case 40:
					if (((Cfg.Item.CItemConf)(this)).ExpireType != 0)
					{
						num = 17;
						continue;
					}
					goto IL_0630;
				case 21:
					num2 ^= ((Cfg.Item.CItemConf)(this)).ConditionId.GetHashCode();
					goto IL_0120;
				case 4:
					num2 = ExprUtility.Xor((num2), (((Cfg.Item.CItemConf)(this)).AbsExpireTime.GetHashCode()));
					goto IL_053c;
				case 24:
					num2 = ExprUtility.Xor((num2), (((Cfg.Item.CItemConf)(this)).SellToItemid.GetHashCode()));
					goto IL_05a8;
				case 41:
					num2 ^= ((Cfg.Item.CItemConf)(this)).SellItemCount.GetHashCode();
					goto IL_06a1;
				case 35:
					if (((Cfg.Item.CItemConf)(this)).Type != EItemType.None)
					{
						num = 16;
						continue;
					}
					goto IL_0296;
				case 17:
					num2 ^= ((Cfg.Item.CItemConf)(this)).ExpireType.GetHashCode();
					goto IL_0630;
				case 12:
					if (((Cfg.Item.CItemConf)(this)).Name.Length != 0)
					{
						num = 10;
						continue;
					}
					goto IL_04ac;
				case 22:
					if (((Cfg.Item.CItemConf)(this)).AwardAutoExpand != 0)
					{
						num = 11;
						continue;
					}
					goto IL_072c;
				case 9:
					num2 = ExprUtility.Xor((num2), (((Cfg.Item.CItemConf)(this)).UseCountLimit.GetHashCode()));
					goto IL_0159;
				case 32:
					num2 ^= ((Cfg.Item.CItemConf)(this)).Quality.GetHashCode();
					goto IL_0530;
				case 33:
					if (((Cfg.Item.CItemConf)(this)).Quality != EItemQualityType.Test)
					{
						num = 32;
						continue;
					}
					goto IL_0530;
				case 8:
					if (((Cfg.Item.CItemConf)(this)).BatchUse != 0)
					{
						num = 28;
						continue;
					}
					goto IL_04eb;
				case 43:
					if (((Cfg.Item.CItemConf)(this)).CanSell != 0)
					{
						num = 26;
						continue;
					}
					goto IL_02ed;
				case 36:
					num2 ^= ((Cfg.Item.CItemConf)(this)).RelExpireTime.GetHashCode();
					goto IL_04d3;
				case 15:
					if (((Cfg.Item.CItemConf)(this)).SellToItemid != 0)
					{
						num = 24;
						continue;
					}
					goto IL_05a8;
				case 19:
					num2 ^= ((Cfg.Item.CItemConf)(this)).UseCount.GetHashCode();
					goto IL_0114;
				case 16:
					num2 = ExprUtility.Xor((num2), (((Cfg.Item.CItemConf)(this)).Type.GetHashCode()));
					goto IL_0296;
				case 5:
					if (((Cfg.Item.CItemConf)(this)).UseCount != 0)
					{
						num = 19;
						continue;
					}
					goto IL_0114;
				case 18:
					if (((Cfg.Item.CItemConf)(this)).ShowType != EItemShowType.Misc)
					{
						num = 7;
						continue;
					}
					goto IL_059c;
				case 25:
					num2 = ExprUtility.Xor((num2), (((Cfg.Item.CItemConf)(this)).CurrencySmallIconName.GetHashCode()));
					goto IL_02c3;
				case 7:
					num2 ^= ((Cfg.Item.CItemConf)(this)).ShowType.GetHashCode();
					goto IL_059c;
				case 11:
					num2 ^= ((Cfg.Item.CItemConf)(this)).AwardAutoExpand.GetHashCode();
					goto IL_072c;
				case 37:
					if (((Cfg.Item.CItemConf)(this)).AbsExpireTime != 0L)
					{
						num = 4;
						continue;
					}
					goto IL_053c;
				case 28:
					num2 ^= ((Cfg.Item.CItemConf)(this)).BatchUse.GetHashCode();
					goto IL_04eb;
				case 26:
					num2 ^= ((Cfg.Item.CItemConf)(this)).CanSell.GetHashCode();
					goto IL_02ed;
				case 23:
					num2 ^= _unknownFields.GetHashCode();
					break;
				case 13:
					if (((Cfg.Item.CItemConf)(this)).ItemIconName.Length != 0)
					{
						num = 31;
						continue;
					}
					goto IL_02e1;
				case 30:
					if (((Cfg.Item.CItemConf)(this)).SellItemCount != 0)
					{
						num = 41;
						continue;
					}
					goto IL_06a1;
				case 42:
					num2 ^= ((Cfg.Item.CItemConf)(this)).MaxStack.GetHashCode();
					goto IL_04a0;
				case 1:
					if (((Cfg.Item.CItemConf)(this)).RelExpireTime != 0)
					{
						num = 36;
						continue;
					}
					goto IL_04d3;
				default:
					num2 = 1;
					if (((Cfg.Item.CItemConf)(this)).Id != 0)
					{
						num = 2;
						continue;
					}
					goto IL_05d5;
				case 2:
					num2 = ExprUtility.Xor((num2), (((Cfg.Item.CItemConf)(this)).Id.GetHashCode()));
					goto IL_05d5;
				case 34:
					if (_unknownFields != null)
					{
						num = 23;
						continue;
					}
					break;
				case 10:
					num2 = ExprUtility.Xor((num2), (((Cfg.Item.CItemConf)(this)).Name.GetHashCode()));
					goto IL_04ac;
				case 14:
					num2 ^= referenceId_.GetHashCode();
					if (((Cfg.Item.CItemConf)(this)).MaxStack != 0)
					{
						num = 42;
						continue;
					}
					goto IL_04a0;
				case 29:
					if (((Cfg.Item.CItemConf)(this)).ConditionId != 0)
					{
						num = 21;
						continue;
					}
					goto IL_0120;
				case 39:
					num2 = ExprUtility.Xor((num2), (((Cfg.Item.CItemConf)(this)).Desc.GetHashCode()));
					goto IL_0275;
				case 6:
					if (((Cfg.Item.CItemConf)(this)).Desc.Length != 0)
					{
						num = 39;
						continue;
					}
					goto IL_0275;
				case 20:
					if (((Cfg.Item.CItemConf)(this)).FuncId != 0)
					{
						num = 38;
						continue;
					}
					goto IL_0744;
				case 0:
					{
						if (((Cfg.Item.CItemConf)(this)).CurrencySmallIconName.Length != 0)
						{
							num = 25;
							continue;
						}
						goto IL_02c3;
					}
					IL_0159:
					num = 5;
					continue;
					IL_0275:
					num = 13;
					continue;
					IL_0296:
					num = 18;
					continue;
					IL_06a1:
					num = 40;
					continue;
					IL_05d5:
					num = 35;
					continue;
					IL_05a8:
					num = 30;
					continue;
					IL_04a0:
					num = 12;
					continue;
					IL_053c:
					num = 34;
					continue;
					IL_02c3:
					num = 33;
					continue;
					IL_0120:
					num = 27;
					continue;
					IL_059c:
					num = 14;
					continue;
					IL_0114:
					num = 43;
					continue;
					IL_04d3:
					num = 37;
					continue;
					IL_0630:
					num = 1;
					continue;
					IL_02ed:
					num = 15;
					continue;
					IL_04eb:
					num = 20;
					continue;
					IL_02e1:
					num = 0;
					continue;
					IL_0530:
					num = 22;
					continue;
					IL_072c:
					num = 8;
					continue;
					IL_0744:
					num = 29;
					continue;
					IL_04ac:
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
						goto __obf_state_794_default;
			__obf_state_794_33:
				((UnknownFieldSet)(_unknownFields)).WriteTo(ref output);
				return;
			__obf_state_794_11:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(112))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Item.CItemConf)(this)).ConditionId));
				goto IL_08c3;
			__obf_state_794_9:
				if (((Cfg.Item.CItemConf)(this)).ExpireType != 0)
				{
					goto __obf_state_794_6;
				}
				goto IL_05d3;
			__obf_state_794_14:
				if (((Cfg.Item.CItemConf)(this)).Desc.Length != 0)
				{
					goto __obf_state_794_39;
				}
				goto IL_0733;
			__obf_state_794_2:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(120))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Item.CItemConf)(this)).UseCountLimit));
				goto IL_07c1;
			__obf_state_794_41:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)104)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Item.CItemConf)(this)).FuncId));
				goto IL_05bd;
			__obf_state_794_38:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)8)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Item.CItemConf)(this)).Id));
				goto IL_04c7;
			__obf_state_794_42:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(88))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Item.CItemConf)(this)).AwardAutoExpand));
				goto IL_0339;
			__obf_state_794_4:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)176)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt64((((Cfg.Item.CItemConf)(this)).AbsExpireTime));
				goto IL_083c;
			__obf_state_794_35:
				if (((Cfg.Item.CItemConf)(this)).AbsExpireTime != 0L)
				{
					goto __obf_state_794_4;
				}
				goto IL_083c;
			__obf_state_794_25:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(40))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Item.CItemConf)(this)).MaxStack));
				goto IL_00cc;
			__obf_state_794_31:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(128))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Item.CItemConf)(this)).UseCount));
				goto IL_059c;
			__obf_state_794_28:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Multiply((204414885), (71198922)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Item.CItemConf)(this)).Name));
				goto IL_04d2;
			__obf_state_794_8:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((-1954998829), (1954998973)))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Item.CItemConf)(this)).SellToItemid));
				goto IL_05a7;
			__obf_state_794_26:
				if (((Cfg.Item.CItemConf)(this)).Quality != EItemQualityType.Test)
				{
					goto __obf_state_794_15;
				}
				goto IL_02f2;
			__obf_state_794_3:
				if (_unknownFields != null)
				{
					goto __obf_state_794_33;
				}
				return;
			__obf_state_794_1:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)16)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Item.CItemConf)(this)).Type));
				goto IL_0551;
			__obf_state_794_34:
				((RepeatedField<int>)(referenceId_)).WriteTo(ref output, (FieldCodec<int>)(_repeated_referenceId_codec));
				if (((Cfg.Item.CItemConf)(this)).MaxStack != 0)
				{
					goto __obf_state_794_25;
				}
				goto IL_00cc;
			__obf_state_794_18:
				if (((Cfg.Item.CItemConf)(this)).Type != EItemType.None)
				{
					goto __obf_state_794_1;
				}
				goto IL_0551;
			__obf_state_794_23:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(0x21E7AF9D ^ 568831959))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Item.CItemConf)(this)).CurrencySmallIconName));
				goto IL_08e3;
			__obf_state_794_29:
				if (((Cfg.Item.CItemConf)(this)).ItemIconName.Length != 0)
				{
					goto __obf_state_794_0;
				}
				goto IL_0728;
			__obf_state_794_39:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(58))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Item.CItemConf)(this)).Desc));
				goto IL_0733;
			__obf_state_794_21:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(537900291 ^ 0x200FB563))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Item.CItemConf)(this)).BatchUse));
				goto IL_06fd;
			__obf_state_794_19:
				if (((Cfg.Item.CItemConf)(this)).CanSell != 0)
				{
					goto __obf_state_794_24;
				}
				goto IL_05b2;
			__obf_state_794_22:
				if (((Cfg.Item.CItemConf)(this)).ShowType != EItemShowType.Misc)
				{
					goto __obf_state_794_7;
				}
				goto IL_013f;
			__obf_state_794_13:
				if (((Cfg.Item.CItemConf)(this)).AwardAutoExpand != 0)
				{
					goto __obf_state_794_42;
				}
				goto IL_0339;
			__obf_state_794_20:
				if (((Cfg.Item.CItemConf)(this)).Name.Length != 0)
				{
					goto __obf_state_794_28;
				}
				goto IL_04d2;
			__obf_state_794_5:
				if (((Cfg.Item.CItemConf)(this)).RelExpireTime != 0)
				{
					goto __obf_state_794_17;
				}
				goto IL_028a;
			__obf_state_794_37:
				if (((Cfg.Item.CItemConf)(this)).UseCount != 0)
				{
					goto __obf_state_794_31;
				}
				goto IL_059c;
			__obf_state_794_24:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)ExprUtility.Add((1094467435), (-1094467299)))), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Item.CItemConf)(this)).CanSell));
				goto IL_05b2;
			__obf_state_794_0:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)66)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteString((string)(((Cfg.Item.CItemConf)(this)).ItemIconName));
				goto IL_0728;
			__obf_state_794_17:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(168))), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Item.CItemConf)(this)).RelExpireTime));
				goto IL_028a;
			__obf_state_794_40:
				if (((Cfg.Item.CItemConf)(this)).FuncId != 0)
				{
					goto __obf_state_794_41;
				}
				goto IL_05bd;
			__obf_state_794_6:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)160)), (((byte)(1))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Item.CItemConf)(this)).ExpireType));
				goto IL_05d3;
			__obf_state_794_15:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)80)));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Item.CItemConf)(this)).Quality));
				goto IL_02f2;
			__obf_state_794_43:
				if (((Cfg.Item.CItemConf)(this)).CurrencySmallIconName.Length != 0)
				{
					goto __obf_state_794_23;
				}
				goto IL_08e3;
			__obf_state_794_7:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)(24))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteEnum(((int)((Cfg.Item.CItemConf)(this)).ShowType));
				goto IL_013f;
			__obf_state_794_27:
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteRawTag((((byte)152)), (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))));
				((WriteContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref output)))->WriteInt32((((Cfg.Item.CItemConf)(this)).SellItemCount));
				goto IL_02d1;
			__obf_state_794_30:
				if (((Cfg.Item.CItemConf)(this)).BatchUse != 0)
				{
					goto __obf_state_794_21;
				}
				goto IL_06fd;
			__obf_state_794_12:
				if (((Cfg.Item.CItemConf)(this)).SellToItemid != 0)
				{
					goto __obf_state_794_8;
				}
				goto IL_05a7;
			__obf_state_794_36:
				if (((Cfg.Item.CItemConf)(this)).SellItemCount != 0)
				{
					goto __obf_state_794_27;
				}
				goto IL_02d1;
			__obf_state_794_32:
				if (((Cfg.Item.CItemConf)(this)).UseCountLimit != EItemUseCountLimitType.None)
				{
					goto __obf_state_794_2;
				}
				goto IL_07c1;
			__obf_state_794_16:
				if (((Cfg.Item.CItemConf)(this)).ConditionId != 0)
				{
					goto __obf_state_794_11;
				}
				goto IL_08c3;
			__obf_state_794_default:
				{
					if (((Cfg.Item.CItemConf)(this)).Id != 0)
					{
						goto __obf_state_794_38;
					}
					goto IL_04c7;
				}
			IL_00cc:
				goto __obf_state_794_20;
			IL_083c:
				goto __obf_state_794_3;
			IL_02d1:
				goto __obf_state_794_9;
			IL_0339:
				goto __obf_state_794_30;
			IL_04c7:
				goto __obf_state_794_18;
			IL_028a:
				goto __obf_state_794_35;
			IL_05bd:
				goto __obf_state_794_16;
			IL_07c1:
				goto __obf_state_794_37;
			IL_013f:
				goto __obf_state_794_34;
			IL_05b2:
				goto __obf_state_794_12;
			IL_06fd:
				goto __obf_state_794_40;
			IL_08c3:
				goto __obf_state_794_32;
			IL_0728:
				goto __obf_state_794_43;
			IL_08e3:
				goto __obf_state_794_26;
			IL_0733:
				goto __obf_state_794_29;
			IL_0551:
				goto __obf_state_794_22;
			IL_05d3:
				goto __obf_state_794_5;
			IL_02f2:
				goto __obf_state_794_13;
			IL_05a7:
				goto __obf_state_794_36;
			IL_04d2:
				goto __obf_state_794_14;
			IL_059c:
				goto __obf_state_794_19;


		}

		[DebuggerNonUserCode]
		public int CalculateSize()
		{
			int num = 6;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 43:
					if (((Cfg.Item.CItemConf)(this)).Desc.Length != 0)
					{
						num = 23;
						continue;
					}
					goto IL_0518;
				case 16:
					if (((Cfg.Item.CItemConf)(this)).SellToItemid != 0)
					{
						num = 27;
						continue;
					}
					goto IL_0325;
				case 22:
					num2 += 2 + CodedOutputStream.ComputeInt64Size((((Cfg.Item.CItemConf)(this)).AbsExpireTime));
					goto IL_02d9;
				case 24:
					if (((Cfg.Item.CItemConf)(this)).CurrencySmallIconName.Length != 0)
					{
						num = 30;
						continue;
					}
					goto IL_084a;
				case 36:
					if (((Cfg.Item.CItemConf)(this)).Quality != EItemQualityType.Test)
					{
						num = 21;
						continue;
					}
					goto IL_0718;
				case 18:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525)) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Item.CItemConf)(this)).ItemIconName));
					goto IL_011e;
				case 31:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Item.CItemConf)(this)).Name));
					goto IL_02e4;
				case 17:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Item.CItemConf)(this)).Id));
					goto IL_030f;
				case 14:
					if (((Cfg.Item.CItemConf)(this)).ExpireType != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0391;
				case 20:
					if (((Cfg.Item.CItemConf)(this)).ItemIconName.Length != 0)
					{
						num = 18;
						continue;
					}
					goto IL_011e;
				case 34:
					if (((Cfg.Item.CItemConf)(this)).AwardAutoExpand != 0)
					{
						num = 2;
						continue;
					}
					goto IL_07e2;
				case 7:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeInt32Size((((Cfg.Item.CItemConf)(this)).BatchUse))));
					goto IL_0681;
				case 42:
					if (((Cfg.Item.CItemConf)(this)).FuncId != 0)
					{
						num = 39;
						continue;
					}
					goto IL_072e;
				case 32:
					if (((Cfg.Item.CItemConf)(this)).UseCountLimit != EItemUseCountLimitType.None)
					{
						num = 3;
						continue;
					}
					goto IL_02ef;
				case 35:
					if (((Cfg.Item.CItemConf)(this)).SellItemCount != 0)
					{
						num = 40;
						continue;
					}
					goto IL_016b;
				case 39:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Item.CItemConf)(this)).FuncId));
					goto IL_072e;
				case 33:
					num2 += ((RepeatedField<int>)(referenceId_)).CalculateSize((FieldCodec<int>)(_repeated_referenceId_codec));
					if (((Cfg.Item.CItemConf)(this)).MaxStack != 0)
					{
						num = 28;
						continue;
					}
					goto IL_0802;
				case 5:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeInt32Size((((Cfg.Item.CItemConf)(this)).ConditionId))));
					goto IL_050d;
				case 11:
					num2 = ExprUtility.Add((num2), ((1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Item.CItemConf)(this)).Type))));
					goto IL_056f;
				case 37:
					if (((Cfg.Item.CItemConf)(this)).Type != EItemType.None)
					{
						num = 11;
						continue;
					}
					goto IL_056f;
				case 1:
					if (_unknownFields != null)
					{
						num = 12;
						continue;
					}
					break;
				case 23:
					num2 += ExprUtility.Add((1), (CodedOutputStream.ComputeStringSize((string)(((Cfg.Item.CItemConf)(this)).Desc))));
					goto IL_0518;
				case 2:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeInt32Size((((Cfg.Item.CItemConf)(this)).AwardAutoExpand))))));
					goto IL_07e2;
				case 8:
					num2 += ExprUtility.Add((ExprUtility.Xor((-2097817526), (-2097817525))), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Item.CItemConf)(this)).ShowType))));
					goto IL_0876;
				case 26:
					if (((Cfg.Item.CItemConf)(this)).AbsExpireTime != 0L)
					{
						num = 22;
						continue;
					}
					goto IL_02d9;
				case 41:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeInt32Size((((Cfg.Item.CItemConf)(this)).RelExpireTime))));
					goto IL_0765;
				case 15:
					if (((Cfg.Item.CItemConf)(this)).CanSell != 0)
					{
						num = 0;
						continue;
					}
					goto IL_039c;
				case 3:
					num2 += (1) + CodedOutputStream.ComputeEnumSize(((int)((Cfg.Item.CItemConf)(this)).UseCountLimit));
					goto IL_02ef;
				case 4:
					if (((Cfg.Item.CItemConf)(this)).BatchUse != 0)
					{
						num = 7;
						continue;
					}
					goto IL_0681;
				case 28:
					num2 += (1) + CodedOutputStream.ComputeInt32Size((((Cfg.Item.CItemConf)(this)).MaxStack));
					goto IL_0802;
				case 38:
					if (((Cfg.Item.CItemConf)(this)).ShowType != EItemShowType.Misc)
					{
						num = 8;
						continue;
					}
					goto IL_0876;
				case 30:
					num2 += (1) + CodedOutputStream.ComputeStringSize((string)(((Cfg.Item.CItemConf)(this)).CurrencySmallIconName));
					goto IL_084a;
				case 12:
					num2 = ExprUtility.Add((num2), (((UnknownFieldSet)(_unknownFields)).CalculateSize()));
					break;
				case 27:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeInt32Size((((Cfg.Item.CItemConf)(this)).SellToItemid))));
					goto IL_0325;
				case 9:
					if (((Cfg.Item.CItemConf)(this)).ConditionId != 0)
					{
						num = 5;
						continue;
					}
					goto IL_050d;
				case 29:
					if (((Cfg.Item.CItemConf)(this)).RelExpireTime != 0)
					{
						num = 41;
						continue;
					}
					goto IL_0765;
				case 40:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Item.CItemConf)(this)).SellItemCount));
					goto IL_016b;
				case 10:
					num2 += ExprUtility.Add((2), (CodedOutputStream.ComputeInt32Size((((Cfg.Item.CItemConf)(this)).ExpireType))));
					goto IL_0391;
				case 19:
					num2 = ExprUtility.Add((num2), (2 + CodedOutputStream.ComputeInt32Size((((Cfg.Item.CItemConf)(this)).UseCount))));
					goto IL_029c;
				case 21:
					num2 = ExprUtility.Add((num2), (ExprUtility.Add((1), (CodedOutputStream.ComputeEnumSize(((int)((Cfg.Item.CItemConf)(this)).Quality))))));
					goto IL_0718;
				case 25:
					if (((Cfg.Item.CItemConf)(this)).UseCount != 0)
					{
						num = 19;
						continue;
					}
					goto IL_029c;
				case 13:
					if (((Cfg.Item.CItemConf)(this)).Name.Length != 0)
					{
						num = 31;
						continue;
					}
					goto IL_02e4;
				case 0:
					num2 += 2 + CodedOutputStream.ComputeInt32Size((((Cfg.Item.CItemConf)(this)).CanSell));
					goto IL_039c;
				default:
					{
						num2 = 0;
						if (((Cfg.Item.CItemConf)(this)).Id != 0)
						{
							num = 17;
							continue;
						}
						goto IL_030f;
					}
					IL_0518:
					num = 20;
					continue;
					IL_0391:
					num = 29;
					continue;
					IL_029c:
					num = 15;
					continue;
					IL_030f:
					num = 37;
					continue;
					IL_02e4:
					num = 43;
					continue;
					IL_011e:
					num = 24;
					continue;
					IL_039c:
					num = 16;
					continue;
					IL_0765:
					num = 26;
					continue;
					IL_0876:
					num = 33;
					continue;
					IL_0325:
					num = 35;
					continue;
					IL_0718:
					num = 34;
					continue;
					IL_056f:
					num = 38;
					continue;
					IL_050d:
					num = 32;
					continue;
					IL_0802:
					num = 13;
					continue;
					IL_016b:
					num = 14;
					continue;
					IL_084a:
					num = 36;
					continue;
					IL_02ef:
					num = 25;
					continue;
					IL_072e:
					num = 9;
					continue;
					IL_0681:
					num = 42;
					continue;
					IL_02d9:
					num = 1;
					continue;
					IL_07e2:
					num = 4;
					continue;
				}
				break;
			}
			return num2;
		}

		[DebuggerNonUserCode]
		public void MergeFrom(CItemConf other)
		{
			if (other == null)
			{
				return;
			}
						goto __obf_state_795_default;
			__obf_state_795_6:
				((Cfg.Item.CItemConf)(this)).FuncId = (((Cfg.Item.CItemConf)(other)).FuncId);
				goto IL_0662;
			__obf_state_795_40:
				((RepeatedField<int>)(referenceId_)).Add((IEnumerable<int>)(other.referenceId_));
				if (((Cfg.Item.CItemConf)(other)).MaxStack != 0)
				{
					goto __obf_state_795_2;
				}
				goto IL_066d;
			__obf_state_795_22:
				if (((Cfg.Item.CItemConf)(other)).BatchUse != 0)
				{
					goto __obf_state_795_3;
				}
				goto IL_031f;
			__obf_state_795_32:
				if (((Cfg.Item.CItemConf)(other)).UseCountLimit != EItemUseCountLimitType.None)
				{
					goto __obf_state_795_24;
				}
				goto IL_04a6;
			__obf_state_795_41:
				if (((Cfg.Item.CItemConf)(other)).RelExpireTime != 0)
				{
					goto __obf_state_795_23;
				}
				goto IL_0594;
			__obf_state_795_33:
				((Cfg.Item.CItemConf)(this)).AbsExpireTime = (((Cfg.Item.CItemConf)(other)).AbsExpireTime);
				goto IL_0438;
			__obf_state_795_15:
				((Cfg.Item.CItemConf)(this)).ExpireType = (((Cfg.Item.CItemConf)(other)).ExpireType);
				goto IL_069e;
			__obf_state_795_25:
				if (((Cfg.Item.CItemConf)(other)).FuncId != 0)
				{
					goto __obf_state_795_6;
				}
				goto IL_0662;
			__obf_state_795_3:
				((Cfg.Item.CItemConf)(this)).BatchUse = (((Cfg.Item.CItemConf)(other)).BatchUse);
				goto IL_031f;
			__obf_state_795_17:
				((Cfg.Item.CItemConf)(this)).UseCount = (((Cfg.Item.CItemConf)(other)).UseCount);
				goto IL_047b;
			__obf_state_795_16:
				if (((Cfg.Item.CItemConf)(other)).AbsExpireTime != 0L)
				{
					goto __obf_state_795_33;
				}
				goto IL_0438;
			__obf_state_795_29:
				((Cfg.Item.CItemConf)(this)).ConditionId = (((Cfg.Item.CItemConf)(other)).ConditionId);
				goto IL_0509;
			__obf_state_795_13:
				((Cfg.Item.CItemConf)(this)).Name = (string)(((Cfg.Item.CItemConf)(other)).Name);
				goto IL_0422;
			__obf_state_795_19:
				((Cfg.Item.CItemConf)(this)).Id = (((Cfg.Item.CItemConf)(other)).Id);
				goto IL_02d3;
			__obf_state_795_38:
				if (((Cfg.Item.CItemConf)(other)).ExpireType != 0)
				{
					goto __obf_state_795_15;
				}
				goto IL_069e;
			__obf_state_795_30:
				if (((Cfg.Item.CItemConf)(other)).Quality != EItemQualityType.Test)
				{
					goto __obf_state_795_5;
				}
				goto IL_054f;
			__obf_state_795_31:
				if (((Cfg.Item.CItemConf)(other)).SellItemCount != 0)
				{
					goto __obf_state_795_9;
				}
				goto IL_0486;
			__obf_state_795_4:
				((Cfg.Item.CItemConf)(this)).Type = (Cfg.Item.EItemType)((int)((Cfg.Item.CItemConf)(other)).Type);
				goto IL_04f3;
			__obf_state_795_2:
				((Cfg.Item.CItemConf)(this)).MaxStack = (((Cfg.Item.CItemConf)(other)).MaxStack);
				goto IL_066d;
			__obf_state_795_1:
				if (((Cfg.Item.CItemConf)(other)).AwardAutoExpand != 0)
				{
					goto __obf_state_795_37;
				}
				goto IL_029e;
			__obf_state_795_21:
				((Cfg.Item.CItemConf)(this)).Desc = (string)(((Cfg.Item.CItemConf)(other)).Desc);
				goto IL_015e;
			__obf_state_795_5:
				((Cfg.Item.CItemConf)(this)).Quality = (Cfg.Item.EItemQualityType)((int)((Cfg.Item.CItemConf)(other)).Quality);
				goto IL_054f;
			__obf_state_795_23:
				((Cfg.Item.CItemConf)(this)).RelExpireTime = (((Cfg.Item.CItemConf)(other)).RelExpireTime);
				goto IL_0594;
			__obf_state_795_8:
				if (((Cfg.Item.CItemConf)(other)).ItemIconName.Length != 0)
				{
					goto __obf_state_795_0;
				}
				goto IL_032a;
			__obf_state_795_37:
				((Cfg.Item.CItemConf)(this)).AwardAutoExpand = (((Cfg.Item.CItemConf)(other)).AwardAutoExpand);
				goto IL_029e;
			__obf_state_795_0:
				((Cfg.Item.CItemConf)(this)).ItemIconName = (string)(((Cfg.Item.CItemConf)(other)).ItemIconName);
				goto IL_032a;
			__obf_state_795_14:
				if (((Cfg.Item.CItemConf)(other)).Type != EItemType.None)
				{
					goto __obf_state_795_4;
				}
				goto IL_04f3;
			__obf_state_795_9:
				((Cfg.Item.CItemConf)(this)).SellItemCount = (((Cfg.Item.CItemConf)(other)).SellItemCount);
				goto IL_0486;
			__obf_state_795_11:
				if (((Cfg.Item.CItemConf)(other)).ShowType != EItemShowType.Misc)
				{
					goto __obf_state_795_26;
				}
				goto IL_0370;
			__obf_state_795_7:
				if (((Cfg.Item.CItemConf)(other)).ConditionId != 0)
				{
					goto __obf_state_795_29;
				}
				goto IL_0509;
			__obf_state_795_36:
				if (((Cfg.Item.CItemConf)(other)).UseCount != 0)
				{
					goto __obf_state_795_17;
				}
				goto IL_047b;
			__obf_state_795_12:
				if (((Cfg.Item.CItemConf)(other)).Name.Length != 0)
				{
					goto __obf_state_795_13;
				}
				goto IL_0422;
			__obf_state_795_18:
				if (((Cfg.Item.CItemConf)(other)).CurrencySmallIconName.Length != 0)
				{
					goto __obf_state_795_10;
				}
				goto IL_0113;
			__obf_state_795_28:
				if (((Cfg.Item.CItemConf)(other)).SellToItemid != 0)
				{
					goto __obf_state_795_39;
				}
				goto IL_04bc;
			__obf_state_795_26:
				((Cfg.Item.CItemConf)(this)).ShowType = (Cfg.Item.EItemShowType)((int)((Cfg.Item.CItemConf)(other)).ShowType);
				goto IL_0370;
			__obf_state_795_10:
				((Cfg.Item.CItemConf)(this)).CurrencySmallIconName = (string)(((Cfg.Item.CItemConf)(other)).CurrencySmallIconName);
				goto IL_0113;
			__obf_state_795_42:
				if (((Cfg.Item.CItemConf)(other)).Desc.Length != 0)
				{
					goto __obf_state_795_21;
				}
				goto IL_015e;
			__obf_state_795_default:
				if (((Cfg.Item.CItemConf)(other)).Id != 0)
				{
					goto __obf_state_795_19;
				}
				goto IL_02d3;
			__obf_state_795_39:
				((Cfg.Item.CItemConf)(this)).SellToItemid = (((Cfg.Item.CItemConf)(other)).SellToItemid);
				goto IL_04bc;
			__obf_state_795_20:
				if (((Cfg.Item.CItemConf)(other)).CanSell != 0)
				{
					goto __obf_state_795_27;
				}
				goto IL_0539;
			__obf_state_795_24:
				((Cfg.Item.CItemConf)(this)).UseCountLimit = (Cfg.Item.EItemUseCountLimitType)((int)((Cfg.Item.CItemConf)(other)).UseCountLimit);
				goto IL_04a6;
			__obf_state_795_27:
				((Cfg.Item.CItemConf)(this)).CanSell = (((Cfg.Item.CItemConf)(other)).CanSell);
				goto IL_0539;
			__obf_state_795_35:
				{
					_unknownFields = UnknownFieldSet.MergeFrom((UnknownFieldSet)(_unknownFields), (UnknownFieldSet)(other._unknownFields));
					return;
				}
			IL_0539:
				goto __obf_state_795_28;
			IL_04bc:
				goto __obf_state_795_31;
			IL_069e:
				goto __obf_state_795_41;
			IL_0113:
				goto __obf_state_795_30;
			IL_0438:
				goto __obf_state_795_35;
			IL_0662:
				goto __obf_state_795_7;
			IL_0370:
				goto __obf_state_795_40;
			IL_0594:
				goto __obf_state_795_16;
			IL_032a:
				goto __obf_state_795_18;
			IL_015e:
				goto __obf_state_795_8;
			IL_066d:
				goto __obf_state_795_12;
			IL_029e:
				goto __obf_state_795_22;
			IL_04f3:
				goto __obf_state_795_11;
			IL_04a6:
				goto __obf_state_795_36;
			IL_0486:
				goto __obf_state_795_38;
			IL_054f:
				goto __obf_state_795_1;
			IL_02d3:
				goto __obf_state_795_14;
			IL_0422:
				goto __obf_state_795_42;
			IL_0509:
				goto __obf_state_795_32;
			IL_031f:
				goto __obf_state_795_25;
			IL_047b:
				goto __obf_state_795_20;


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
				int num = 18;
				while (true)
				{
					switch (num)
					{
					case 29:
						if (num2 != (uint)16)
						{
							goto IL_03b8;
						}
						num = 39;
						continue;
					case 31:
						((Cfg.Item.CItemConf)(this)).Quality = (Cfg.Item.EItemQualityType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 12:
						if (num2 != (uint)176)
						{
							goto IL_03b8;
						}
						num = 14;
						continue;
					case 41:
						((Cfg.Item.CItemConf)(this)).CanSell = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 2:
						if (num2 != (uint)104)
						{
							goto IL_03b8;
						}
						num = 1;
						continue;
					case 18:
						if ((num2 = ((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadTag()) == 0)
						{
							return;
						}
						num = 10;
						continue;
					case 7:
						if (num2 != (uint)32)
						{
							num = 4;
							continue;
						}
						goto IL_05c1;
					default:
						num = ((num2 > (uint)80) ? 19 : 22);
						continue;
					case 21:
						num = ((num2 > (uint)104) ? 11 : 3);
						continue;
					case 35:
						num = ((num2 != (uint)(120)) ? 47 : 6);
						continue;
					case 5:
						((Cfg.Item.CItemConf)(this)).ItemIconName = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 16:
						((Cfg.Item.CItemConf)(this)).Id = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 9:
						((Cfg.Item.CItemConf)(this)).SellToItemid = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 28:
						((Cfg.Item.CItemConf)(this)).MaxStack = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 33:
						if (num2 != (uint)(58))
						{
							goto IL_03b8;
						}
						num = 53;
						continue;
					case 23:
						num = ((num2 == (uint)(537900291 ^ 0x200FB563)) ? 25 : 2);
						continue;
					case 44:
						num = ((num2 <= (uint)16) ? 8 : 30);
						continue;
					case 47:
						if (num2 != (uint)(128))
						{
							goto IL_03b8;
						}
						num = 45;
						continue;
					case 8:
						num = ((num2 == (uint)8) ? 16 : 29);
						continue;
					case 32:
						num = ((num2 == (uint)66) ? 5 : 17);
						continue;
					case 22:
						num = ((num2 <= (uint)34) ? 44 : 48);
						continue;
					case 45:
						((Cfg.Item.CItemConf)(this)).UseCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 51:
						if (num2 != (uint)152)
						{
							goto IL_03b8;
						}
						num = 49;
						continue;
					case 4:
						if (num2 != (uint)34)
						{
							goto IL_03b8;
						}
						goto IL_05c1;
					case 14:
						((Cfg.Item.CItemConf)(this)).AbsExpireTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt64());
						break;
					case 52:
						num = ((num2 == (uint)160) ? 38 : 24);
						continue;
					case 49:
						((Cfg.Item.CItemConf)(this)).SellItemCount = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 0:
						num = ((num2 == (uint)(50)) ? 50 : 33);
						continue;
					case 3:
						num = ((num2 != (uint)ExprUtility.Add((-1630708005), (1630708093))) ? 23 : 37);
						continue;
					case 6:
						((Cfg.Item.CItemConf)(this)).UseCountLimit = (Cfg.Item.EItemUseCountLimitType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 39:
						((Cfg.Item.CItemConf)(this)).Type = (Cfg.Item.EItemType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 24:
						num = ((num2 != (uint)ExprUtility.Add((1479648651), (-1479648483))) ? 12 : 34);
						continue;
					case 43:
						((Cfg.Item.CItemConf)(this)).ShowType = (Cfg.Item.EItemShowType)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadEnum());
						break;
					case 13:
						((Cfg.Item.CItemConf)(this)).CurrencySmallIconName = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 20:
						_unknownFields = UnknownFieldSet.MergeFieldFrom((UnknownFieldSet)(_unknownFields), ref input);
						break;
					case 34:
						((Cfg.Item.CItemConf)(this)).RelExpireTime = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 50:
						((Cfg.Item.CItemConf)(this)).Name = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 1:
						((Cfg.Item.CItemConf)(this)).FuncId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 53:
						((Cfg.Item.CItemConf)(this)).Desc = (string)(((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadString());
						break;
					case 42:
						num = ((num2 != (uint)(40)) ? 0 : 28);
						continue;
					case 46:
						num = ((num2 != (uint)(144)) ? 51 : 9);
						continue;
					case 15:
						num = ((num2 > (uint)152) ? 52 : 26);
						continue;
					case 25:
						((Cfg.Item.CItemConf)(this)).BatchUse = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 26:
						num = ((num2 == (uint)(136)) ? 41 : 46);
						continue;
					case 19:
						num = ((num2 > (uint)(128)) ? 15 : 21);
						continue;
					case 11:
						num = ((num2 == (uint)ExprUtility.Multiply((-1283068237), (-1515113008))) ? 40 : 35);
						continue;
					case 27:
						((RepeatedField<int>)(referenceId_)).AddEntriesFrom(ref input, (FieldCodec<int>)(_repeated_referenceId_codec));
						break;
					case 30:
						num = ((num2 != (uint)(24)) ? 7 : 43);
						continue;
					case 38:
						((Cfg.Item.CItemConf)(this)).ExpireType = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 40:
						((Cfg.Item.CItemConf)(this)).ConditionId = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
						break;
					case 48:
						num = ((num2 > (uint)(58)) ? 32 : 42);
						continue;
					case 36:
						if (num2 != (uint)80)
						{
							goto IL_03b8;
						}
						num = 31;
						continue;
					case 17:
						num = ((num2 == (uint)(0x21E7AF9D ^ 568831959)) ? 13 : 36);
						continue;
					case 37:
						{
							((Cfg.Item.CItemConf)(this)).AwardAutoExpand = (((ParseContext*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref input)))->ReadInt32());
							break;
						}
						IL_03b8:
						num = 20;
						continue;
						IL_05c1:
						num = 27;
						continue;
					}
					break;
				}
			}
		}
	}
}
