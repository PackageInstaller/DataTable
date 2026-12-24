namespace cfg.LogicCondition
{
	[Serializable]
	[Name("判断是否触发钓鱼", 0)]
	public sealed class ConditionFishingSC : ConditionBase
	{
		[fsSerializeAs("MustFishing")]
		[LubanName("MustFishing")]
		private bool __MustFishing;

		public const int __ID__ = -168232528;

		public bool MustFishing
		{
			get
			{
				return __MustFishing;
			}
			set
			{
				__MustFishing = value;
			}
		}

		public ConditionFishingSC(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.LogicCondition.ConditionFishingSC)(this)).MustFishing = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.LogicCondition.ConditionFishingSC)(this)).MustFishing = ((((ByteBuf)(_buf)).ReadBool() ? ((byte)1) : ((byte)0))) != 0;
		}

		public static ConditionFishingSC DeserializeConditionFishingSC(ByteBuf _buf)
		{
			return new ConditionFishingSC(_buf);
		}

		public override int GetTypeId()
		{
			return -168232528;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.LogicCondition.ConditionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.LogicCondition.ConditionBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			return "{ MustFishing:" + ((cfg.LogicCondition.ConditionFishingSC)(this)).MustFishing + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
