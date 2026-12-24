namespace cfg.Coach
{
	[Serializable]
	[Name("荣耀回忆同队伍最大栏位数增加", 0)]
	public sealed class GloryMemoryTeamSlotLimitIncrease : CoachEvaluationPrivilegeBase
	{
		[fsSerializeAs("AddPoint")]
		[LubanName("AddPoint")]
		private int __AddPoint;

		public const int __ID__ = 202797764;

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

		public GloryMemoryTeamSlotLimitIncrease(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.Coach.GloryMemoryTeamSlotLimitIncrease)(this)).AddPoint = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.Coach.GloryMemoryTeamSlotLimitIncrease)(this)).AddPoint = (((ByteBuf)(_buf)).ReadInt());
		}

		public static GloryMemoryTeamSlotLimitIncrease DeserializeGloryMemoryTeamSlotLimitIncrease(ByteBuf _buf)
		{
			return new GloryMemoryTeamSlotLimitIncrease(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Xor((-700645113), (-634686525));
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
			return "{ AddPoint:" + ((cfg.Coach.GloryMemoryTeamSlotLimitIncrease)(this)).AddPoint + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
