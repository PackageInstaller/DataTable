namespace VGame.YIUI.MatchRecord
{
	public abstract class PopUpTipsItemBase : BaseComponent
	{
		public const string PkgName = "MatchRecord";

		public const string ResName = "PopUpTipsItem";

		public const string ResLoadPath = "VGameUI/MatchRecord/Prefabs/DependentRes/PopUpTipsItem.prefab";

		public YIUIPrefabSlot u_ComSlot_DropYIUIPrefabSlot { get; private set; }

		public TextMeshProUGUI u_ComTxt_CurrentNumTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxtTextMeshProUGUI { get; private set; }

		public DropDetailItem u_UIDropDetailItem { get; private set; }

		protected sealed override void UIBind()
		{
			((PopUpTipsItemBase)(this)).u_ComSlot_DropYIUIPrefabSlot = (YIUIPrefabSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIPrefabSlot>((string)("u_ComSlot_DropYIUIPrefabSlot")));
			((PopUpTipsItemBase)(this)).u_ComTxt_CurrentNumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_CurrentNumTextMeshProUGUI")));
			((PopUpTipsItemBase)(this)).u_ComTxtTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxtTextMeshProUGUI")));
			((PopUpTipsItemBase)(this)).u_UIDropDetailItem = (DropDetailItem)(YIUIFactory.InstantiateResetToFullScreen<DropDetailItem>((RectTransform)(((PopUpTipsItemBase)(this)).u_ComSlot_DropYIUIPrefabSlot.rectTransform)));
			((UIBase)(this)).AddUIBase((string)("u_UIDropDetailItem"), (UIBase)(((PopUpTipsItemBase)(this)).u_UIDropDetailItem));
			((PopUpTipsItemBase)(this)).u_ComSlot_DropYIUIPrefabSlot.rumTimeChildUIBase = ((PopUpTipsItemBase)(this)).u_UIDropDetailItem;
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
