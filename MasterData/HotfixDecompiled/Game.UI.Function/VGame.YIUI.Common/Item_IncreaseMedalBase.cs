namespace VGame.YIUI.Common
{
	public abstract class Item_IncreaseMedalBase : BaseComponent
	{
		public enum EIsActive
		{
			Is,
			No
		}

		public const string PkgName = "Common";

		public const string ResName = "Item_IncreaseMedal";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_IncreaseMedal.prefab";

		public UIStateBinder u_ComIsActive { get; private set; }

		public UIButton u_ComImg_BgUIButton { get; private set; }

		public RectTransform u_ComIcon_DanceRectTransform { get; private set; }

		public RectTransform u_ComIcon_SingRectTransform { get; private set; }

		public RectTransform u_ComIcon_GameRectTransform { get; private set; }

		public RectTransform u_ComIcon_TalkRectTransform { get; private set; }

		public RectTransform u_ComImg_NewRectTransform { get; private set; }

		public TextMeshProUGUI u_ComText_LevelTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComText_Level_1TextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComText_UpgradeTextMeshProUGUI { get; private set; }

		public UIEventP0 u_EventClick { get; private set; }

		protected UIEventHandleP0 u_EventClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_IncreaseMedalBase)(this)).u_ComIsActive = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsActive")));
			((Item_IncreaseMedalBase)(this)).u_ComImg_BgUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComImg_BgUIButton")));
			((Item_IncreaseMedalBase)(this)).u_ComIcon_DanceRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComIcon_DanceRectTransform")));
			((Item_IncreaseMedalBase)(this)).u_ComIcon_SingRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComIcon_SingRectTransform")));
			((Item_IncreaseMedalBase)(this)).u_ComIcon_GameRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComIcon_GameRectTransform")));
			((Item_IncreaseMedalBase)(this)).u_ComIcon_TalkRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComIcon_TalkRectTransform")));
			((Item_IncreaseMedalBase)(this)).u_ComImg_NewRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_NewRectTransform")));
			((Item_IncreaseMedalBase)(this)).u_ComText_LevelTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_LevelTextMeshProUGUI")));
			((Item_IncreaseMedalBase)(this)).u_ComText_Level_1TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_Level_1TextMeshProUGUI")));
			((Item_IncreaseMedalBase)(this)).u_ComText_UpgradeTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_UpgradeTextMeshProUGUI")));
			((Item_IncreaseMedalBase)(this)).u_EventClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClick")));
			((Item_IncreaseMedalBase)(this)).u_EventClickHandle = (UIEventHandleP0)(((UIEventP0)(((Item_IncreaseMedalBase)(this)).u_EventClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_IncreaseMedalBase)(this)).u_EventClick)).Remove((UIEventHandleP0)(((Item_IncreaseMedalBase)(this)).u_EventClickHandle));
		}

		protected virtual void OnEventClickAction()
		{
		}

		public virtual void ApplyStateIsActive(EIsActive stateEnum)
		{
			((UIStateBinder)(((Item_IncreaseMedalBase)(this)).u_ComIsActive)).ApplyState(((int)stateEnum));
		}
	}
}
