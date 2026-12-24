namespace cfg.CommonEffect
{
	[Serializable]
	[Name("投资股票", 0)]
	public sealed class StockInvestmentEffect : CultivationEffectBase
	{
		[fsSerializeAs("WinPointsModifyType")]
		[LubanName("WinPointsModifyType")]
		private cfg.Cultivation.EValueModifierType __WinPointsModifyType;

		[fsSerializeAs("WinPointsValue")]
		[LubanName("WinPointsValue")]
		private int __WinPointsValue;

		[fsSerializeAs("WinFansModifyType")]
		[LubanName("WinFansModifyType")]
		private cfg.Cultivation.EValueModifierType __WinFansModifyType;

		[fsSerializeAs("WinFansValue")]
		[LubanName("WinFansValue")]
		private int __WinFansValue;

		[fsSerializeAs("LosePointsModifyType")]
		[LubanName("LosePointsModifyType")]
		private cfg.Cultivation.EValueModifierType __LosePointsModifyType;

		[fsSerializeAs("LosePointsValue")]
		[LubanName("LosePointsValue")]
		private int __LosePointsValue;

		[fsSerializeAs("LoseFansModifyType")]
		[LubanName("LoseFansModifyType")]
		private cfg.Cultivation.EValueModifierType __LoseFansModifyType;

		[fsSerializeAs("LoseFansValue")]
		[LubanName("LoseFansValue")]
		private int __LoseFansValue;

		public const int __ID__ = -42919832;

		public cfg.Cultivation.EValueModifierType WinPointsModifyType
		{
			get
			{
				return __WinPointsModifyType;
			}
			set
			{
				__WinPointsModifyType = value;
			}
		}

		public int WinPointsValue
		{
			get
			{
				return __WinPointsValue;
			}
			set
			{
				__WinPointsValue = value;
			}
		}

		public cfg.Cultivation.EValueModifierType WinFansModifyType
		{
			get
			{
				return __WinFansModifyType;
			}
			set
			{
				__WinFansModifyType = value;
			}
		}

		public int WinFansValue
		{
			get
			{
				return __WinFansValue;
			}
			set
			{
				__WinFansValue = value;
			}
		}

		public cfg.Cultivation.EValueModifierType LosePointsModifyType
		{
			get
			{
				return __LosePointsModifyType;
			}
			set
			{
				__LosePointsModifyType = value;
			}
		}

		public int LosePointsValue
		{
			get
			{
				return __LosePointsValue;
			}
			set
			{
				__LosePointsValue = value;
			}
		}

		public cfg.Cultivation.EValueModifierType LoseFansModifyType
		{
			get
			{
				return __LoseFansModifyType;
			}
			set
			{
				__LoseFansModifyType = value;
			}
		}

		public int LoseFansValue
		{
			get
			{
				return __LoseFansValue;
			}
			set
			{
				__LoseFansValue = value;
			}
		}

		public StockInvestmentEffect(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonEffect.StockInvestmentEffect)(this)).WinPointsModifyType = (cfg.Cultivation.EValueModifierType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.StockInvestmentEffect)(this)).WinPointsValue = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.StockInvestmentEffect)(this)).WinFansModifyType = (cfg.Cultivation.EValueModifierType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.StockInvestmentEffect)(this)).WinFansValue = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.StockInvestmentEffect)(this)).LosePointsModifyType = (cfg.Cultivation.EValueModifierType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.StockInvestmentEffect)(this)).LosePointsValue = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.StockInvestmentEffect)(this)).LoseFansModifyType = (cfg.Cultivation.EValueModifierType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.StockInvestmentEffect)(this)).LoseFansValue = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonEffect.StockInvestmentEffect)(this)).WinPointsModifyType = (cfg.Cultivation.EValueModifierType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.StockInvestmentEffect)(this)).WinPointsValue = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.StockInvestmentEffect)(this)).WinFansModifyType = (cfg.Cultivation.EValueModifierType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.StockInvestmentEffect)(this)).WinFansValue = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.StockInvestmentEffect)(this)).LosePointsModifyType = (cfg.Cultivation.EValueModifierType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.StockInvestmentEffect)(this)).LosePointsValue = (((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.StockInvestmentEffect)(this)).LoseFansModifyType = (cfg.Cultivation.EValueModifierType)(((ByteBuf)(_buf)).ReadInt());
			((cfg.CommonEffect.StockInvestmentEffect)(this)).LoseFansValue = (((ByteBuf)(_buf)).ReadInt());
		}

		public static StockInvestmentEffect DeserializeStockInvestmentEffect(ByteBuf _buf)
		{
			return new StockInvestmentEffect(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Xor((906229835), (-881663965));
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonEffect.CultivationEffectBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonEffect.CultivationEffectBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			string[] array = new string[17];
			array[ExprUtility.Multiply((-1691519837), (0))] = "{ WinPointsModifyType:";
			array[ExprUtility.Xor((-2097817526), (-2097817525))] = ((cfg.CommonEffect.StockInvestmentEffect)(this)).WinPointsModifyType.ToString();
			array[2] = ",WinPointsValue:";
			array[3] = ((cfg.CommonEffect.StockInvestmentEffect)(this)).WinPointsValue.ToString();
			array[4] = ",WinFansModifyType:";
			array[5] = ((cfg.CommonEffect.StockInvestmentEffect)(this)).WinFansModifyType.ToString();
			array[6] = ",WinFansValue:";
			array[7] = ((cfg.CommonEffect.StockInvestmentEffect)(this)).WinFansValue.ToString();
			array[8] = ",LosePointsModifyType:";
			array[9] = ((cfg.CommonEffect.StockInvestmentEffect)(this)).LosePointsModifyType.ToString();
			array[10] = ",LosePointsValue:";
			array[11] = ((cfg.CommonEffect.StockInvestmentEffect)(this)).LosePointsValue.ToString();
			array[12] = ",LoseFansModifyType:";
			array[13] = ((cfg.CommonEffect.StockInvestmentEffect)(this)).LoseFansModifyType.ToString();
			array[14] = ",LoseFansValue:";
			array[0x7FE0CA88 ^ 2145438343] = ((cfg.CommonEffect.StockInvestmentEffect)(this)).LoseFansValue.ToString();
			array[16] = ",}";
			return string.Concat(array);
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
