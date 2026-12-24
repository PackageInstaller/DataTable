namespace VGame.YIUI.CultivationMain
{
	public abstract class CultivationCharacterScheduleSatatusBase : BaseComponent
	{
		public const string PkgName = "CultivationMain";

		public const string ResName = "CultivationCharacterScheduleSatatus";

		public const string ResLoadPath = "VGameUI/CultivationMain/Prefabs/Items/CultivationCharacterScheduleSatatus.prefab";

		public RectTransform u_ComImage_StatusLiveRectTransform { get; private set; }

		public RectTransform u_ComImage_StatusTrainingRectTransform { get; private set; }

		public RectTransform u_ComImage_StatusRestRectTransform { get; private set; }

		protected sealed override void UIBind()
		{
			((CultivationCharacterScheduleSatatusBase)(this)).u_ComImage_StatusLiveRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImage_StatusLiveRectTransform")));
			((CultivationCharacterScheduleSatatusBase)(this)).u_ComImage_StatusTrainingRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImage_StatusTrainingRectTransform")));
			((CultivationCharacterScheduleSatatusBase)(this)).u_ComImage_StatusRestRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImage_StatusRestRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
