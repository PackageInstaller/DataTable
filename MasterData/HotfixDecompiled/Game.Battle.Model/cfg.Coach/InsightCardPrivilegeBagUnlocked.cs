namespace cfg.Coach
{
	[Serializable]
	[Name("心得卡专属特权背包开启", 0)]
	public sealed class InsightCardPrivilegeBagUnlocked : CoachEvaluationPrivilegeBase
	{
		[fsSerializeAs("AddPoint")]
		[LubanName("AddPoint")]
		private int __AddPoint;

		public const int __ID__ = -781285138;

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

		public InsightCardPrivilegeBagUnlocked(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.Coach.InsightCardPrivilegeBagUnlocked)(this)).AddPoint = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.Coach.InsightCardPrivilegeBagUnlocked)(this)).AddPoint = (((ByteBuf)(_buf)).ReadInt());
		}

		public static InsightCardPrivilegeBagUnlocked DeserializeInsightCardPrivilegeBagUnlocked(ByteBuf _buf)
		{
			return new InsightCardPrivilegeBagUnlocked(_buf);
		}

		public override int GetTypeId()
		{
			return -781285138;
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
			return "{ AddPoint:" + ((cfg.Coach.InsightCardPrivilegeBagUnlocked)(this)).AddPoint + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
