namespace VGame.YIUI.Common
{
	public sealed class DescriptionItem : DescriptionItemBase
	{
		public void SetData(string attr)
		{
			((TMP_Text)(((DescriptionItemBase)(this)).u_ComTxt_LabelTextMeshProUGUI)).text = (string)(attr);
		}
	}
}
