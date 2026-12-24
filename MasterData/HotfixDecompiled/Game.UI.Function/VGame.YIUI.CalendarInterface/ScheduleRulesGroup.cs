namespace VGame.YIUI.CalendarInterface
{
	public sealed class ScheduleRulesGroup : ScheduleRulesGroupBase
	{
		public void SetData(string content)
		{
			content = content.Replace("\\\"", "\"");
			((TMP_Text)(((ScheduleRulesGroupBase)(this)).u_ComTxt_ContentTextMeshProUGUI)).text = (string)(content);
			((TMP_Text)(((ScheduleRulesGroupBase)(this)).u_ComTxt_ContentTextMeshProUGUI)).SetTextWithStyle((ETextStyle)(1), (string)(null), (((byte)(1))) != 0);
		}
	}
}
