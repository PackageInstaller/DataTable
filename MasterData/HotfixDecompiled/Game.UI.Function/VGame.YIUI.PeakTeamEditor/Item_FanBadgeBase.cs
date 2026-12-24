namespace VGame.YIUI.PeakTeamEditor
{
	public abstract class Item_FanBadgeBase : BaseComponent
	{
		public enum EState
		{
			Selected,
			Unselected,
			Streamer
		}

		public const string PkgName = "PeakTeamEditor";

		public const string ResName = "Item_FanBadge";

		public const string ResLoadPath = "VGameUI/PeakTeamEditor/Prefabs/DependentRes/Item_FanBadge.prefab";

		public UIStateBinder u_ComItem_FanBadgeUIStateBinder { get; private set; }

		public Image u_ComLeft_IconImage { get; private set; }

		public TextMeshProUGUI u_ComLeft_NameTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_FanBadgeBase)(this)).u_ComItem_FanBadgeUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_FanBadgeUIStateBinder")));
			((Item_FanBadgeBase)(this)).u_ComLeft_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComLeft_IconImage")));
			((Item_FanBadgeBase)(this)).u_ComLeft_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComLeft_NameTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateState(EState stateEnum)
		{
			((UIStateBinder)(((Item_FanBadgeBase)(this)).u_ComItem_FanBadgeUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
