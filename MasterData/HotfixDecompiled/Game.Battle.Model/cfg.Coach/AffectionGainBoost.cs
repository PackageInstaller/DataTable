namespace cfg.Coach
{
	[Serializable]
	[Name("好感度获得加速", 0)]
	public sealed class AffectionGainBoost : CoachEvaluationPrivilegeBase
	{
		[fsSerializeAs("AddPoint")]
		[LubanName("AddPoint")]
		private int __AddPoint;

		public const int __ID__ = 1853919717;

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

		public AffectionGainBoost(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.Coach.AffectionGainBoost)(this)).AddPoint = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.Coach.AffectionGainBoost)(this)).AddPoint = (((ByteBuf)(_buf)).ReadInt());
		}

		public static AffectionGainBoost DeserializeAffectionGainBoost(ByteBuf _buf)
		{
			return new AffectionGainBoost(_buf);
		}

		public override int GetTypeId()
		{
			return 1853919717;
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
			return "{ AddPoint:" + ((cfg.Coach.AffectionGainBoost)(this)).AddPoint + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
