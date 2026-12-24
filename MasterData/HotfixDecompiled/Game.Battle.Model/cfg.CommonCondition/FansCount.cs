namespace cfg.CommonCondition
{
	[Serializable]
	[Name("团队粉丝数", 0)]
	public sealed class FansCount : CultivationConditionBase
	{
		[fsSerializeAs("FansNum")]
		[LubanName("FansNum")]
		private int __FansNum;

		public const int __ID__ = 886965233;

		public int FansNum
		{
			get
			{
				return __FansNum;
			}
			set
			{
				__FansNum = value;
			}
		}

		public FansCount(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.FansCount)(this)).FansNum = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.FansCount)(this)).FansNum = (((ByteBuf)(_buf)).ReadInt());
		}

		public static FansCount DeserializeFansCount(ByteBuf _buf)
		{
			return new FansCount(_buf);
		}

		public override int GetTypeId()
		{
			return 886965233;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonCondition.CultivationConditionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonCondition.CultivationConditionBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			return "{ FansNum:" + ((cfg.CommonCondition.FansCount)(this)).FansNum + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
