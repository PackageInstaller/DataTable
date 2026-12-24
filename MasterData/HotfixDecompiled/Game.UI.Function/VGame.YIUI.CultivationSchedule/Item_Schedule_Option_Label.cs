namespace VGame.YIUI.CultivationSchedule
{
	public sealed class Item_Schedule_Option_Label : Item_Schedule_Option_LabelBase
	{
		public void Update(int style, string content)
		{
			((UIStateBinder)(((Item_Schedule_Option_LabelBase)(this)).u_ComLabelStyleStateBinder)).ApplyState((style));
			((TMP_Text)(((Item_Schedule_Option_LabelBase)(this)).u_ComTxt_ContentTextMeshProUGUI)).text = (string)(content);
		}
	}
}
