namespace cfg.Coach
{
	[Serializable]
	[Name("协议卡经验获得加速", 0)]
	public sealed class ProtocolCardExpGainBoost : CoachEvaluationPrivilegeBase
	{
		[fsSerializeAs("AddPoint")]
		[LubanName("AddPoint")]
		private int __AddPoint;

		public const int __ID__ = -1863171389;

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

		public ProtocolCardExpGainBoost(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.Coach.ProtocolCardExpGainBoost)(this)).AddPoint = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.Coach.ProtocolCardExpGainBoost)(this)).AddPoint = (((ByteBuf)(_buf)).ReadInt());
		}

		public static ProtocolCardExpGainBoost DeserializeProtocolCardExpGainBoost(ByteBuf _buf)
		{
			return new ProtocolCardExpGainBoost(_buf);
		}

		public override int GetTypeId()
		{
			return -1863171389;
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
			return "{ AddPoint:" + ((cfg.Coach.ProtocolCardExpGainBoost)(this)).AddPoint + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
