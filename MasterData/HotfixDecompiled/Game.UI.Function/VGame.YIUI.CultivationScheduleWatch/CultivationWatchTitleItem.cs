namespace VGame.YIUI.CultivationScheduleWatch
{
	public sealed class CultivationWatchTitleItem : CultivationWatchTitleItemBase
	{
		public void Update(CultivationWatchTitleData data)
		{
			((UIBase)(this)).SetActive((((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
			((TMP_Text)(((CultivationWatchTitleItemBase)(this)).u_ComText_TitleTextMeshProUGUI)).text = (string)(data.Title);
			((GameObject)(((UnityEngine.Component)(((CultivationWatchTitleItemBase)(this)).u_ComImg_NormalBgImage)).gameObject)).Active(((((data.GreatSuccess ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((CultivationWatchTitleItemBase)(this)).u_ComImg_ExtraBgImage)).gameObject)).Active(((data.GreatSuccess ? ((byte)1) : ((byte)0))) != 0);
		}
	}
}
