namespace cfg.Coach
{
	[Serializable]
	[Name("协议卡技能专属能量上限", 0)]
	public sealed class ProtocolCardSkillExclusiveEnergyLimit : CoachEvaluationPrivilegeBase
	{
		[fsSerializeAs("AddPoint")]
		[LubanName("AddPoint")]
		private int __AddPoint;

		public const int __ID__ = 73335050;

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

		public ProtocolCardSkillExclusiveEnergyLimit(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.Coach.ProtocolCardSkillExclusiveEnergyLimit)(this)).AddPoint = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.Coach.ProtocolCardSkillExclusiveEnergyLimit)(this)).AddPoint = (((ByteBuf)(_buf)).ReadInt());
		}

		public static ProtocolCardSkillExclusiveEnergyLimit DeserializeProtocolCardSkillExclusiveEnergyLimit(ByteBuf _buf)
		{
			return new ProtocolCardSkillExclusiveEnergyLimit(_buf);
		}

		public override int GetTypeId()
		{
			return 73335050;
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
			return "{ AddPoint:" + ((cfg.Coach.ProtocolCardSkillExclusiveEnergyLimit)(this)).AddPoint + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
