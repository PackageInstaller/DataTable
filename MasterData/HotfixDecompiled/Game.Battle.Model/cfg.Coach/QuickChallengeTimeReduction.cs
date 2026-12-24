namespace cfg.Coach
{
	[Serializable]
	[Name("快速挑战耗时减少", 0)]
	public sealed class QuickChallengeTimeReduction : CoachEvaluationPrivilegeBase
	{
		[fsSerializeAs("AddPoint")]
		[LubanName("AddPoint")]
		private int __AddPoint;

		public const int __ID__ = -770594500;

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

		public QuickChallengeTimeReduction(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.Coach.QuickChallengeTimeReduction)(this)).AddPoint = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.Coach.QuickChallengeTimeReduction)(this)).AddPoint = (((ByteBuf)(_buf)).ReadInt());
		}

		public static QuickChallengeTimeReduction DeserializeQuickChallengeTimeReduction(ByteBuf _buf)
		{
			return new QuickChallengeTimeReduction(_buf);
		}

		public override int GetTypeId()
		{
			return -770594500;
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
			return "{ AddPoint:" + ((cfg.Coach.QuickChallengeTimeReduction)(this)).AddPoint + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
