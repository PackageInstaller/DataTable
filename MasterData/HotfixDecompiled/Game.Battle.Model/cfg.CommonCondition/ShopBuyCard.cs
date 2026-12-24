namespace cfg.CommonCondition
{
	[Serializable]
	[Name("购买心得卡", 0)]
	public sealed class ShopBuyCard : CultivationConditionBase
	{
		[fsSerializeAs("ScriptID")]
		[LubanName("ScriptID")]
		private int __ScriptID;

		[fsSerializeAs("FinishTaskType")]
		[LubanName("FinishTaskType")]
		private int __FinishTaskType;

		[fsSerializeAs("CardQuality")]
		[LubanName("CardQuality")]
		private int __CardQuality;

		[fsSerializeAs("FinishNum")]
		[LubanName("FinishNum")]
		private int __FinishNum;

		[fsSerializeAs("CardID")]
		[LubanName("CardID")]
		private int __CardID;

		public const int __ID__ = -450342622;

		public int ScriptID
		{
			get
			{
				return __ScriptID;
			}
			set
			{
				__ScriptID = value;
			}
		}

		public cfg.Cultivation.CCultivationScript ScriptID_Ref { get; private set; }

		public int FinishTaskType
		{
			get
			{
				return __FinishTaskType;
			}
			set
			{
				__FinishTaskType = value;
			}
		}

		public int CardQuality
		{
			get
			{
				return __CardQuality;
			}
			set
			{
				__CardQuality = value;
			}
		}

		public int FinishNum
		{
			get
			{
				return __FinishNum;
			}
			set
			{
				__FinishNum = value;
			}
		}

		public int CardID
		{
			get
			{
				return __CardID;
			}
			set
			{
				__CardID = value;
			}
		}

		public ShopBuyCard(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.ShopBuyCard)(this)).ScriptID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.ShopBuyCard)(this)).FinishTaskType = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.ShopBuyCard)(this)).CardQuality = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.ShopBuyCard)(this)).FinishNum = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.ShopBuyCard)(this)).CardID = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.ShopBuyCard)(this)).ScriptID = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.ShopBuyCard)(this)).FinishTaskType = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.ShopBuyCard)(this)).CardQuality = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.ShopBuyCard)(this)).FinishNum = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonCondition.ShopBuyCard)(this)).CardID = (((ByteBuf)(_buf)).ReadInt());
		}

		public static ShopBuyCard DeserializeShopBuyCard(ByteBuf _buf)
		{
			return new ShopBuyCard(_buf);
		}

		public override int GetTypeId()
		{
			return -450342622;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonCondition.CultivationConditionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
			((cfg.CommonCondition.ShopBuyCard)(this)).ScriptID_Ref = (cfg.Cultivation.CCultivationScript)(((cfg.Cultivation.TbCultivationScript)(_tables["Cultivation.TbCultivationScript"] as cfg.Cultivation.TbCultivationScript)).GetOrDefault((((cfg.CommonCondition.ShopBuyCard)(this)).ScriptID)));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonCondition.CultivationConditionBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[11];
			array[0] = "{ ScriptID:";
			array[1] = ((cfg.CommonCondition.ShopBuyCard)(this)).ScriptID.ToString();
			array[2] = ",FinishTaskType:";
			array[3] = ((cfg.CommonCondition.ShopBuyCard)(this)).FinishTaskType.ToString();
			array[ExprUtility.Add((2018297415), (-2018297411))] = ",CardQuality:";
			array[5] = ((cfg.CommonCondition.ShopBuyCard)(this)).CardQuality.ToString();
			array[6] = ",FinishNum:";
			array[7] = ((cfg.CommonCondition.ShopBuyCard)(this)).FinishNum.ToString();
			array[8] = ",CardID:";
			array[9] = ((cfg.CommonCondition.ShopBuyCard)(this)).CardID.ToString();
			array[ExprUtility.Add((-201418147), (201418157))] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
