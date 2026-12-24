namespace cfg.CommonCondition
{
	[Serializable]
	[Name("本次完成指定气泡剧情", 0)]
	public sealed class CompleteBubbleLogic : CultivationStatusConditionBase
	{
		[fsSerializeAs("LogicId")]
		[LubanName("LogicId")]
		private int __LogicId;

		public const int __ID__ = -381713541;

		public int LogicId
		{
			get
			{
				return __LogicId;
			}
			set
			{
				__LogicId = value;
			}
		}

		public CompleteBubbleLogic(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.CompleteBubbleLogic)(this)).LogicId = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.CompleteBubbleLogic)(this)).LogicId = (((ByteBuf)(_buf)).ReadInt());
		}

		public static CompleteBubbleLogic DeserializeCompleteBubbleLogic(ByteBuf _buf)
		{
			return new CompleteBubbleLogic(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Multiply((958100725), (-1703522129));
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
			return "{ LogicId:" + ((cfg.CommonCondition.CompleteBubbleLogic)(this)).LogicId + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
