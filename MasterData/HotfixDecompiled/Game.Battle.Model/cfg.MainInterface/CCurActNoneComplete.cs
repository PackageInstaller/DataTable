namespace cfg.MainInterface
{
	[Serializable]
	[Name("此活动未完成任一表演", 0)]
	public sealed class CCurActNoneComplete : CMainPerformJudgeBaseItem
	{
		public const int __ID__ = 1479145976;

		public CCurActNoneComplete(ByteBuf _buf)
			: base(_buf)
		{
		}

		public new void ReDeserialize(ByteBuf _buf)
		{
		}

		public static CCurActNoneComplete DeserializeCCurActNoneComplete(ByteBuf _buf)
		{
			return new CCurActNoneComplete(_buf);
		}

		public override int GetTypeId()
		{
			return 1479145976;
		}

		public override void Resolve(Dictionary<string, object> _tables)
		{
			((cfg.MainInterface.CMainPerformJudgeBaseItem)(this)).Resolve((Dictionary<string, object>)(_tables));
		}

		public override void TranslateText(Func<string, string, string> translator)
		{
			((cfg.MainInterface.CMainPerformJudgeBaseItem)(this)).TranslateText((Func<string, string, string>)(translator));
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
