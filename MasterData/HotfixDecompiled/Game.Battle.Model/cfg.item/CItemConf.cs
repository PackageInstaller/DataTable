namespace cfg.item
{
	[Serializable]
	[Name("", 0)]
	public sealed class CItemConf : BeanBase
	{
		[fsSerializeAs("id")]
		[LubanName("id")]
		private int __id;

		[fsSerializeAs("type")]
		[LubanName("type")]
		private EItemType __type;

		[fsSerializeAs("show_type")]
		[LubanName("show_type")]
		private EItemShowType __show_type;

		[fsSerializeAs("reference_id")]
		[LubanName("reference_id")]
		private List<int> __reference_id;

		[fsSerializeAs("name")]
		[LubanName("name")]
		private string __name;

		[fsSerializeAs("desc")]
		[LubanName("desc")]
		private string __desc;

		[fsSerializeAs("item_icon_name")]
		[LubanName("item_icon_name")]
		private string __item_icon_name;

		[fsSerializeAs("currency_small_icon_name")]
		[LubanName("currency_small_icon_name")]
		private string __currency_small_icon_name;

		[fsSerializeAs("quality")]
		[LubanName("quality")]
		private EItemQualityType __quality;

		[fsSerializeAs("award_auto_expand")]
		[LubanName("award_auto_expand")]
		private int __award_auto_expand;

		[fsSerializeAs("batch_use")]
		[LubanName("batch_use")]
		private int __batch_use;

		[fsSerializeAs("func_id")]
		[LubanName("func_id")]
		private int __func_id;

		[fsSerializeAs("condition_id")]
		[LubanName("condition_id")]
		private int __condition_id;

		[fsSerializeAs("use_count")]
		[LubanName("use_count")]
		private int __use_count;

		[fsSerializeAs("can_sell")]
		[LubanName("can_sell")]
		private int __can_sell;

		[fsSerializeAs("sell_to_itemid")]
		[LubanName("sell_to_itemid")]
		private int __sell_to_itemid;

		[fsSerializeAs("sell_item_count")]
		[LubanName("sell_item_count")]
		private int __sell_item_count;

		public const int __ID__ = 585802015;

		public int Id
		{
			get
			{
				return __id;
			}
			set
			{
				__id = value;
			}
		}

		public EItemType Type
		{
			get
			{
				return __type;
			}
			set
			{
				__type = value;
			}
		}

		public EItemShowType ShowType
		{
			get
			{
				return __show_type;
			}
			set
			{
				__show_type = value;
			}
		}

		public List<int> ReferenceId
		{
			get
			{
				return __reference_id;
			}
			set
			{
				__reference_id = value;
			}
		}

		public string Name
		{
			get
			{
				return __name;
			}
			set
			{
				__name = value;
			}
		}

		public string Desc
		{
			get
			{
				return __desc;
			}
			set
			{
				__desc = value;
			}
		}

		public string ItemIconName
		{
			get
			{
				return __item_icon_name;
			}
			set
			{
				__item_icon_name = value;
			}
		}

		public string CurrencySmallIconName
		{
			get
			{
				return __currency_small_icon_name;
			}
			set
			{
				__currency_small_icon_name = value;
			}
		}

		public EItemQualityType Quality
		{
			get
			{
				return __quality;
			}
			set
			{
				__quality = value;
			}
		}

		public int AwardAutoExpand
		{
			get
			{
				return __award_auto_expand;
			}
			set
			{
				__award_auto_expand = value;
			}
		}

		public int BatchUse
		{
			get
			{
				return __batch_use;
			}
			set
			{
				__batch_use = value;
			}
		}

		public int FuncId
		{
			get
			{
				return __func_id;
			}
			set
			{
				__func_id = value;
			}
		}

		public int ConditionId
		{
			get
			{
				return __condition_id;
			}
			set
			{
				__condition_id = value;
			}
		}

		public int UseCount
		{
			get
			{
				return __use_count;
			}
			set
			{
				__use_count = value;
			}
		}

		public int CanSell
		{
			get
			{
				return __can_sell;
			}
			set
			{
				__can_sell = value;
			}
		}

		public int SellToItemid
		{
			get
			{
				return __sell_to_itemid;
			}
			set
			{
				__sell_to_itemid = value;
			}
		}

		public int SellItemCount
		{
			get
			{
				return __sell_item_count;
			}
			set
			{
				__sell_item_count = value;
			}
		}

		public CItemConf(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.item.CItemConf)(this)).ReferenceId.Add(item);
					num3 += 1;
					goto IL_002e;
				}
				case 3:
					num = ((num3 < num2) ? 1 : 2);
					break;
				default:
					base..ctor();
					((cfg.item.CItemConf)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((cfg.item.CItemConf)(this)).Type = (cfg.item.EItemType)(((ByteBuf)(_buf)).ReadInt());
					((cfg.item.CItemConf)(this)).ShowType = (cfg.item.EItemShowType)(((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.item.CItemConf)(this)).ReferenceId = (List<int>)(new List<int>(num2));
					num3 = 0;
					goto IL_002e;
				case 2:
					{
						((cfg.item.CItemConf)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
						((cfg.item.CItemConf)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
						((cfg.item.CItemConf)(this)).ItemIconName = (string)(((ByteBuf)(_buf)).ReadString());
						((cfg.item.CItemConf)(this)).CurrencySmallIconName = (string)(((ByteBuf)(_buf)).ReadString());
						((cfg.item.CItemConf)(this)).Quality = (cfg.item.EItemQualityType)(((ByteBuf)(_buf)).ReadInt());
						((cfg.item.CItemConf)(this)).AwardAutoExpand = (((ByteBuf)(_buf)).ReadInt());
						((cfg.item.CItemConf)(this)).BatchUse = (((ByteBuf)(_buf)).ReadInt());
						((cfg.item.CItemConf)(this)).FuncId = (((ByteBuf)(_buf)).ReadInt());
						((cfg.item.CItemConf)(this)).ConditionId = (((ByteBuf)(_buf)).ReadInt());
						((cfg.item.CItemConf)(this)).UseCount = (((ByteBuf)(_buf)).ReadInt());
						((cfg.item.CItemConf)(this)).CanSell = (((ByteBuf)(_buf)).ReadInt());
						((cfg.item.CItemConf)(this)).SellToItemid = (((ByteBuf)(_buf)).ReadInt());
						((cfg.item.CItemConf)(this)).SellItemCount = (((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_002e:
					num = 3;
					break;
				}
			}
		}

		public void ReDeserialize(ByteBuf _buf)
		{
			int num = 0;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
				{
					int item = ((ByteBuf)(_buf)).ReadInt();
					((cfg.item.CItemConf)(this)).ReferenceId.Add(item);
					num3 = ExprUtility.Add((num3), (1));
					goto IL_0036;
				}
				case 3:
					num = ((num3 >= num2) ? 2 : 1);
					break;
				default:
					((cfg.item.CItemConf)(this)).Id = (((ByteBuf)(_buf)).ReadInt());
					((cfg.item.CItemConf)(this)).Type = (cfg.item.EItemType)(((ByteBuf)(_buf)).ReadInt());
					((cfg.item.CItemConf)(this)).ShowType = (cfg.item.EItemShowType)(((ByteBuf)(_buf)).ReadInt());
					num2 = Math.Min(((ByteBuf)(_buf)).ReadSize(), ((ByteBuf)(_buf)).Size);
					((cfg.item.CItemConf)(this)).ReferenceId = (List<int>)(new List<int>(num2));
					num3 = 0;
					goto IL_0036;
				case 2:
					{
						((cfg.item.CItemConf)(this)).Name = (string)(((ByteBuf)(_buf)).ReadString());
						((cfg.item.CItemConf)(this)).Desc = (string)(((ByteBuf)(_buf)).ReadString());
						((cfg.item.CItemConf)(this)).ItemIconName = (string)(((ByteBuf)(_buf)).ReadString());
						((cfg.item.CItemConf)(this)).CurrencySmallIconName = (string)(((ByteBuf)(_buf)).ReadString());
						((cfg.item.CItemConf)(this)).Quality = (cfg.item.EItemQualityType)(((ByteBuf)(_buf)).ReadInt());
						((cfg.item.CItemConf)(this)).AwardAutoExpand = (((ByteBuf)(_buf)).ReadInt());
						((cfg.item.CItemConf)(this)).BatchUse = (((ByteBuf)(_buf)).ReadInt());
						((cfg.item.CItemConf)(this)).FuncId = (((ByteBuf)(_buf)).ReadInt());
						((cfg.item.CItemConf)(this)).ConditionId = (((ByteBuf)(_buf)).ReadInt());
						((cfg.item.CItemConf)(this)).UseCount = (((ByteBuf)(_buf)).ReadInt());
						((cfg.item.CItemConf)(this)).CanSell = (((ByteBuf)(_buf)).ReadInt());
						((cfg.item.CItemConf)(this)).SellToItemid = (((ByteBuf)(_buf)).ReadInt());
						((cfg.item.CItemConf)(this)).SellItemCount = (((ByteBuf)(_buf)).ReadInt());
						return;
					}
					IL_0036:
					num = 3;
					break;
				}
			}
		}

		public static CItemConf DeserializeCItemConf(ByteBuf _buf)
		{
			return new CItemConf(_buf);
		}

		public override int GetTypeId()
		{
			return 585802015;
		}

		public void Resolve(Dictionary<string, object> _tables)
		{
		}

		public void TranslateText(Func<string, string, string> translator)
		{
		}

		public override string ToString()
		{
			string[] array = new string[35];
			array[0] = "{ Id:";
			array[1] = ((cfg.item.CItemConf)(this)).Id.ToString();
			array[2] = ",Type:";
			array[3] = ((cfg.item.CItemConf)(this)).Type.ToString();
			array[4] = ",ShowType:";
			array[5] = ((cfg.item.CItemConf)(this)).ShowType.ToString();
			array[6] = ",ReferenceId:";
			array[7] = StringUtil.CollectionToString((IEnumerable<int>)(((cfg.item.CItemConf)(this)).ReferenceId));
			array[8] = ",Name:";
			array[9] = ((cfg.item.CItemConf)(this)).Name;
			array[10] = ",Desc:";
			array[11] = ((cfg.item.CItemConf)(this)).Desc;
			array[12] = ",ItemIconName:";
			array[13] = ((cfg.item.CItemConf)(this)).ItemIconName;
			array[ExprUtility.Add((1343776737), (-1343776723))] = ",CurrencySmallIconName:";
			array[0x7FE0CA88 ^ 2145438343] = ((cfg.item.CItemConf)(this)).CurrencySmallIconName;
			array[16] = ",Quality:";
			array[17] = ((cfg.item.CItemConf)(this)).Quality.ToString();
			array[18] = ",AwardAutoExpand:";
			array[19] = ((cfg.item.CItemConf)(this)).AwardAutoExpand.ToString();
			array[20] = ",BatchUse:";
			array[21] = ((cfg.item.CItemConf)(this)).BatchUse.ToString();
			array[22] = ",FuncId:";
			array[23] = ((cfg.item.CItemConf)(this)).FuncId.ToString();
			array[24] = ",ConditionId:";
			array[25] = ((cfg.item.CItemConf)(this)).ConditionId.ToString();
			array[26] = ",UseCount:";
			array[0x663CB294 ^ 1715253903] = ((cfg.item.CItemConf)(this)).UseCount.ToString();
			array[28] = ",CanSell:";
			array[29] = ((cfg.item.CItemConf)(this)).CanSell.ToString();
			array[0x23965891 ^ 597055631] = ",SellToItemid:";
			array[ExprUtility.Add((-883016648), (883016679))] = ((cfg.item.CItemConf)(this)).SellToItemid.ToString();
			array[32] = ",SellItemCount:";
			array[ExprUtility.Add((-1712765078), (1712765111))] = ((cfg.item.CItemConf)(this)).SellItemCount.ToString();
			array[34] = ",}";
			return string.Concat(array);
		}

		public string DisplayName()
		{
			return ((cfg.item.CItemConf)(this)).Name.ToString();
		}
	}
}
