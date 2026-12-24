namespace VGame.YIUI.VtuberBlessMain
{
	public abstract class Item_Festival_MissionBase : BaseComponent
	{
		public const string PkgName = "VtuberBlessMain";

		public const string ResName = "Item_Festival_Mission";

		public const string ResLoadPath = "VGameUI/VtuberBlessMain/Prefabs/DependentRes/Item_Festival_Mission.prefab";

		public TextMeshProUGUI u_ComTxt_ContentTextMeshProUGUI { get; private set; }

		public RectTransform u_ComMaskRectTransform { get; private set; }

		public RectTransform u_ComImg_PrgRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_PrgTextMeshProUGUI { get; private set; }

		public YIUIMatchUIElementSlot u_ComRewardListYIUIMatchUIElementSlot { get; private set; }

		public RectTransform u_ComCompletedRectTransform { get; private set; }

		public Btn_Common_Small u_UIBtn_Common_Small { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Festival_MissionBase)(this)).u_ComTxt_ContentTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ContentTextMeshProUGUI")));
			((Item_Festival_MissionBase)(this)).u_ComMaskRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComMaskRectTransform")));
			((Item_Festival_MissionBase)(this)).u_ComImg_PrgRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_PrgRectTransform")));
			((Item_Festival_MissionBase)(this)).u_ComTxt_PrgTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_PrgTextMeshProUGUI")));
			((Item_Festival_MissionBase)(this)).u_ComRewardListYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComRewardListYIUIMatchUIElementSlot")));
			((Item_Festival_MissionBase)(this)).u_ComCompletedRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCompletedRectTransform")));
			((Item_Festival_MissionBase)(this)).u_UIBtn_Common_Small = (Btn_Common_Small)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Btn_Common_Small>((string)("Btn_Common_Small")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
