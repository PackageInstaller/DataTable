namespace VGame.YIUI.CultivationMain
{
	public abstract class CultivationCharacterScheduleStatusBase : BaseComponent
	{
		public const string PkgName = "CultivationMain";

		public const string ResName = "CultivationCharacterScheduleStatus";

		public const string ResLoadPath = "VGameUI/CultivationMain/Prefabs/Items/CultivationCharacterScheduleStatus.prefab";

		public RectTransform u_ComLiveNomalRectTransform { get; private set; }

		public RectTransform u_ComLiveSlectedRectTransform { get; private set; }

		public RectTransform u_ComTrainingNomalRectTransform { get; private set; }

		public RectTransform u_ComTrainingSlectedRectTransform { get; private set; }

		public RectTransform u_ComRestNomalRectTransform { get; private set; }

		public RectTransform u_ComRestSlectedRectTransform { get; private set; }

		public UIEventP0 u_EventOnClick { get; private set; }

		protected UIEventHandleP0 u_EventOnClickHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((CultivationCharacterScheduleStatusBase)(this)).u_ComLiveNomalRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLiveNomalRectTransform")));
			((CultivationCharacterScheduleStatusBase)(this)).u_ComLiveSlectedRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLiveSlectedRectTransform")));
			((CultivationCharacterScheduleStatusBase)(this)).u_ComTrainingNomalRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTrainingNomalRectTransform")));
			((CultivationCharacterScheduleStatusBase)(this)).u_ComTrainingSlectedRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComTrainingSlectedRectTransform")));
			((CultivationCharacterScheduleStatusBase)(this)).u_ComRestNomalRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRestNomalRectTransform")));
			((CultivationCharacterScheduleStatusBase)(this)).u_ComRestSlectedRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRestSlectedRectTransform")));
			((CultivationCharacterScheduleStatusBase)(this)).u_EventOnClick = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventOnClick")));
			((CultivationCharacterScheduleStatusBase)(this)).u_EventOnClickHandle = (UIEventHandleP0)(((UIEventP0)(((CultivationCharacterScheduleStatusBase)(this)).u_EventOnClick)).Add((UIEventDelegate)(new UIEventDelegate(OnEventOnClickAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((CultivationCharacterScheduleStatusBase)(this)).u_EventOnClick)).Remove((UIEventHandleP0)(((CultivationCharacterScheduleStatusBase)(this)).u_EventOnClickHandle));
		}

		protected virtual void OnEventOnClickAction()
		{
		}
	}
}
