namespace cfg.Coach
{
	[Serializable]
	[Name("体力恢复速度", 0)]
	public sealed class PhysicalRecoverSpeed : CoachEvaluationPrivilegeBase
	{
		[fsSerializeAs("SpeedParam")]
		[LubanName("SpeedParam")]
		private int __SpeedParam;

		public const int __ID__ = -241829682;

		public int SpeedParam
		{
			get
			{
				return __SpeedParam;
			}
			set
			{
				__SpeedParam = value;
			}
		}

		public PhysicalRecoverSpeed(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.Coach.PhysicalRecoverSpeed)(this)).SpeedParam = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.Coach.PhysicalRecoverSpeed)(this)).SpeedParam = (((ByteBuf)(_buf)).ReadInt());
		}

		public static PhysicalRecoverSpeed DeserializePhysicalRecoverSpeed(ByteBuf _buf)
		{
			return new PhysicalRecoverSpeed(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Xor((1270230177), (-1172056977));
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
			return "{ SpeedParam:" + ((cfg.Coach.PhysicalRecoverSpeed)(this)).SpeedParam + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
