namespace cfg.Loading
{
	[Serializable]
	[Name("养成日夜转换界面参数", 0)]
	public sealed class CultivationDayEntryParam : LoadingPanelParamBase
	{
		[fsSerializeAs("TargetStage")]
		[LubanName("TargetStage")]
		private cfg.Cultivation.EActionStage __TargetStage;

		public const int __ID__ = 550848539;

		public cfg.Cultivation.EActionStage TargetStage
		{
			get
			{
				return __TargetStage;
			}
			set
			{
				__TargetStage = value;
			}
		}

		public CultivationDayEntryParam(ByteBuf _buf)
			: base(_buf)
		{
			((CultivationDayEntryParam)(this)).TargetStage = (cfg.Cultivation.EActionStage)(((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((CultivationDayEntryParam)(this)).TargetStage = (cfg.Cultivation.EActionStage)(((ByteBuf)(_buf)).ReadInt());
		}

		public static CultivationDayEntryParam DeserializeCultivationDayEntryParam(ByteBuf _buf)
		{
			return new CultivationDayEntryParam(_buf);
		}

		public override int GetTypeId()
		{
			return 550848539;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((LoadingPanelParamBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((LoadingPanelParamBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			return "{ TargetStage:" + ((CultivationDayEntryParam)(this)).TargetStage.ToString() + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
