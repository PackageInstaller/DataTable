namespace VGame.YIUI.Common
{
	public struct ConditionMetLineData(string text, bool isCondition = false, bool isMet = false)
	{
		public string Text = text;

		public bool IsCondition = isCondition;

		public bool IsMet = isMet;
	}
}
