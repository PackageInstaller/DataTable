namespace VGame.YIUI.CultivationSurvey
{
	public abstract class Item_SurveyAwardListBase : BaseComponent
	{
		public const string PkgName = "CultivationSurvey";

		public const string ResName = "Item_SurveyAwardList";

		public const string ResLoadPath = "VGameUI/CultivationSurvey/Prefabs/DependentRes/Item_SurveyAwardList.prefab";

		public RectTransform u_ComContentRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_TitleTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_SurveyAwardListBase)(this)).u_ComContentRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComContentRectTransform")));
			((Item_SurveyAwardListBase)(this)).u_ComTxt_TitleTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_TitleTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
