namespace VGame.YIUI.ReflectionCardInherit
{
	public sealed class Item_InheritRating : Item_InheritRatingBase
	{
		public void SetData(int score, int level)
		{
			((TMP_Text)(((Item_InheritRatingBase)(this)).u_ComTxt_PercentageTextMeshProUGUI)).text = (string)(score.ToString());
			((UIStateBinder)(((Item_InheritRatingBase)(this)).u_ComDifferentGrades)).ApplyState((level));
		}
	}
}
