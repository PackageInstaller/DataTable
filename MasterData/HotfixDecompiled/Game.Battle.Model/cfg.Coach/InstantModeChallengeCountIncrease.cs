namespace cfg.Coach
{
	[Serializable]
	[Name("现开模式可挑战次数增加", 0)]
	public sealed class InstantModeChallengeCountIncrease : CoachEvaluationPrivilegeBase
	{
		[fsSerializeAs("AddPoint")]
		[LubanName("AddPoint")]
		private int __AddPoint;

		public const int __ID__ = -1920202626;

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

		public InstantModeChallengeCountIncrease(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.Coach.InstantModeChallengeCountIncrease)(this)).AddPoint = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.Coach.InstantModeChallengeCountIncrease)(this)).AddPoint = (((ByteBuf)(_buf)).ReadInt());
		}

		public static InstantModeChallengeCountIncrease DeserializeInstantModeChallengeCountIncrease(ByteBuf _buf)
		{
			return new InstantModeChallengeCountIncrease(_buf);
		}

		public override int GetTypeId()
		{
			return -1920202626;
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
			return "{ AddPoint:" + ((cfg.Coach.InstantModeChallengeCountIncrease)(this)).AddPoint + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
