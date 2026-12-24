namespace cfg.CommonCondition
{
	[Serializable]
	[Name("队伍变动类型", 0)]
	public sealed class TeamChangeType : CultivationStatusConditionBase
	{
		[fsSerializeAs("ChangeType")]
		[LubanName("ChangeType")]
		private int __ChangeType;

		public const int __ID__ = -695659579;

		public int ChangeType
		{
			get
			{
				return __ChangeType;
			}
			set
			{
				__ChangeType = value;
			}
		}

		public TeamChangeType(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.CommonCondition.TeamChangeType)(this)).ChangeType = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.CommonCondition.TeamChangeType)(this)).ChangeType = (((ByteBuf)(_buf)).ReadInt());
		}

		public static TeamChangeType DeserializeTeamChangeType(ByteBuf _buf)
		{
			return new TeamChangeType(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Multiply((-310616145), (2091060427));
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.CommonCondition.CultivationStatusConditionBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.CommonCondition.CultivationStatusConditionBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			return "{ ChangeType:" + ((cfg.CommonCondition.TeamChangeType)(this)).ChangeType + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
