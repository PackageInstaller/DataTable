namespace VGame.YIUI.CultivationSchedule
{
	public abstract class CultivationSpecialityBase : BaseComponent
	{
		public const string PkgName = "CultivationSchedule";

		public const string ResName = "CultivationSpeciality";

		public const string ResLoadPath = "VGameUI/CultivationSchedule/Prefabs/Items/CultivationSpeciality.prefab";

		public RectTransform u_ComImg_InactiveRectTransform { get; private set; }

		public RectTransform u_ComImg_ActiveRectTransform { get; private set; }

		public RectTransform u_ComIcon_DanceRectTransform { get; private set; }

		public RectTransform u_ComIcon_SingRectTransform { get; private set; }

		public RectTransform u_ComIcon_GameRectTransform { get; private set; }

		public RectTransform u_ComIcon_TalkRectTransform { get; private set; }

		public TextMeshProUGUI u_ComText_LevelTextMeshProUGUI { get; private set; }

		public UIEventP0 u_EventClick { get; private set; }

		protected UIEventHandleP0 u_EventClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((CultivationSpecialityBase)(this)).u_ComImg_InactiveRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_InactiveRectTransform")));
			((CultivationSpecialityBase)(this)).u_ComImg_ActiveRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_ActiveRectTransform")));
			((CultivationSpecialityBase)(this)).u_ComIcon_DanceRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComIcon_DanceRectTransform")));
			((CultivationSpecialityBase)(this)).u_ComIcon_SingRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComIcon_SingRectTransform")));
			((CultivationSpecialityBase)(this)).u_ComIcon_GameRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComIcon_GameRectTransform")));
			((CultivationSpecialityBase)(this)).u_ComIcon_TalkRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComIcon_TalkRectTransform")));
			((CultivationSpecialityBase)(this)).u_ComText_LevelTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_LevelTextMeshProUGUI")));
			((CultivationSpecialityBase)(this)).u_EventClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClick")));
			((CultivationSpecialityBase)(this)).u_EventClickHandle = (UIEventHandleP0)(((UIEventP0)(((CultivationSpecialityBase)(this)).u_EventClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((CultivationSpecialityBase)(this)).u_EventClick)).Remove((UIEventHandleP0)(((CultivationSpecialityBase)(this)).u_EventClickHandle));
		}

		protected virtual void OnEventClickAction()
		{
		}
	}
}
