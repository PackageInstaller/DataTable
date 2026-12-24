namespace cfg.CommonCondition
{
	[Serializable]
	[Name("新增指定增减益类型状态", 0)]
	public sealed class HasStatusByBuffType : CultivationStatusConditionBase
	{
		[fsSerializeAs("BuffType")]
		[LubanName("BuffType")]
		private cfg.Cultivation.EStatusBuffType __BuffType;

		public const int __ID__ = 1356921906;

		public cfg.Cultivation.EStatusBuffType BuffType
		{
			get
			{
				return __BuffType;
			}
			set
			{
				__BuffType = value;
			}
		}

		public HasStatusByBuffType(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.HasStatusByBuffType)(this)).BuffType = (cfg.Cultivation.EStatusBuffType)(((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.HasStatusByBuffType)(this)).BuffType = (cfg.Cultivation.EStatusBuffType)(((ByteBuf)(_buf)).ReadInt());
		}

		public static HasStatusByBuffType DeserializeHasStatusByBuffType(ByteBuf _buf)
		{
			return new HasStatusByBuffType(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Multiply((-216677467), (-1030787894));
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonCondition.CultivationStatusConditionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonCondition.CultivationStatusConditionBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			return "{ BuffType:" + ((cfg.CommonCondition.HasStatusByBuffType)(this)).BuffType.ToString() + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
