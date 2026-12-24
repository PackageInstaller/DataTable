namespace cfg.Coach
{
	[Serializable]
	[Name("体力增加上限", 0)]
	public sealed class PhysicalMaxLimit : CoachEvaluationPrivilegeBase
	{
		[fsSerializeAs("AddPoint")]
		[LubanName("AddPoint")]
		private int __AddPoint;

		public const int __ID__ = 735594946;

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

		public PhysicalMaxLimit(ByteBuf _buf)
			: base(_buf)
		{
			((cfg.Coach.PhysicalMaxLimit)(this)).AddPoint = (((ByteBuf)(_buf)).ReadInt());
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
			((cfg.Coach.PhysicalMaxLimit)(this)).AddPoint = (((ByteBuf)(_buf)).ReadInt());
		}

		public static PhysicalMaxLimit DeserializePhysicalMaxLimit(ByteBuf _buf)
		{
			return new PhysicalMaxLimit(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Xor((1484246997), (1940882967));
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
			return "{ AddPoint:" + ((cfg.Coach.PhysicalMaxLimit)(this)).AddPoint + ",}";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
