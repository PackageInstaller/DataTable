namespace cfg.StoryReward
{
	[Serializable]
	[Name("无", 0)]
	public sealed class RewardNone : RewardBase
	{
		public const int __ID__ = 1142572785;

		public RewardNone(ByteBuf _buf)
			: base(_buf)
		{
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
		}

		public static RewardNone DeserializeRewardNone(ByteBuf _buf)
		{
			return new RewardNone(_buf);
		}

		public override int GetTypeId()
		{
			return ExprUtility.Xor((94554074), (1102610731));
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.StoryReward.RewardBase)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.StoryReward.RewardBase)(this)).TranslateText((Func<string, string, string>)(translator));
		}

		public override string ToString()
		{
			return "{ }";
		}

		public new string DisplayName()
		{
			return ToString();
		}
	}
}
