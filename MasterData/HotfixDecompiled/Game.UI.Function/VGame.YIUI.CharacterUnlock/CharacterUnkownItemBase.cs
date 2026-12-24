namespace VGame.YIUI.CharacterUnlock
{
	public abstract class CharacterUnkownItemBase : BaseComponent
	{
		public const string PkgName = "CharacterUnlock";

		public const string ResName = "CharacterUnkownItem";

		public const string ResLoadPath = "VGameUI/CharacterUnlock/Prefabs/DependentRes/CharacterUnkownItem.prefab";

		public RectTransform u_ComHeadUnkownRectTransform { get; private set; }

		public RectTransform u_ComHeadUnkown_1RectTransform { get; private set; }

		public UIEventP0 u_EventClickCharacter { get; private set; }

		protected UIEventHandleP0 u_EventClickCharacterHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((CharacterUnkownItemBase)(this)).u_ComHeadUnkownRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComHeadUnkownRectTransform")));
			((CharacterUnkownItemBase)(this)).u_ComHeadUnkown_1RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComHeadUnkown_1RectTransform")));
			((CharacterUnkownItemBase)(this)).u_EventClickCharacter = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickCharacter")));
			((CharacterUnkownItemBase)(this)).u_EventClickCharacterHandle = (UIEventHandleP0)(((UIEventP0)(((CharacterUnkownItemBase)(this)).u_EventClickCharacter)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickCharacterAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((CharacterUnkownItemBase)(this)).u_EventClickCharacter)).Remove((UIEventHandleP0)(((CharacterUnkownItemBase)(this)).u_EventClickCharacterHandle));
		}

		protected virtual void OnEventClickCharacterAction()
		{
		}
	}
}
