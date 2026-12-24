namespace VGame.YIUI.CultivationMain
{
	public sealed class CultivationRatingItem : CultivationRatingItemBase
	{
		public void UpdateRatingScore(int score)
		{
			((TMP_Text)(((CultivationRatingItemBase)(this)).u_ComText_RatingScoreTextMeshProUGUI)).text = (string)(score.ToString());
		}

		public void UpdateRatingGradeName(int nameTextID)
		{
			string text = YIUIL10N.GetText((nameTextID));
			((TMP_Text)(((CultivationRatingItemBase)(this)).u_ComText_RatingGradeTextMeshProUGUI)).text = (string)(text);
		}

		public void UpdateTeamNameAndIcon(string teamName, string teamIcon)
		{
			((TMP_Text)(((CultivationRatingItemBase)(this)).u_ComText_TeamNameTextMeshProUGUI)).text = (string)(teamName);
			((ETTask)(((Image)(((CultivationRatingItemBase)(this)).u_ComImg_IconImage)).SetImageSpriteByIconStr((string)(teamIcon), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
		}
	}
}
