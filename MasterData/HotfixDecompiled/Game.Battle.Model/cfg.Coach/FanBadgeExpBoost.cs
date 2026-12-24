namespace cfg.Coach
{
	[Serializable]
	[Name("粉丝牌经验加速", 0)]
	public sealed class FanBadgeExpBoost : CoachEvaluationPrivilegeBase
	{
		[fsSerializeAs("AddPoint")]
		[LubanName("AddPoint")]
		private int __AddPoint;

		public const int __ID__ = 36696842;

		public int AddPoint
		{
			get
			{
				return __AddPoint;
			}
			set
			{
				__AddPoint = value;
			}
		}

		public FanBadgeExpBoost(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.Coach.FanBadgeExpBoost)(this)).AddPoint = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.Coach.FanBadgeExpBoost)(this)).AddPoint = (((ByteBuf)(_buf)).ReadInt());
		}

		public static FanBadgeExpBoost DeserializeFanBadgeExpBoost(ByteBuf _buf)
		{
			return new FanBadgeExpBoost(_buf);
		}

		public override int GetTypeId()
		{
			return 36696842;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.Coach.CoachEvaluationPrivilegeBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.Coach.CoachEvaluationPrivilegeBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			return "{ AddPoint:" + ((cfg.Coach.FanBadgeExpBoost)(this)).AddPoint + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
