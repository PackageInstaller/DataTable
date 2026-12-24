namespace VGame.YIUI.CharacterCreatTeam
{
	public abstract class TeamerItemBase : BaseComponent
	{
		public enum ESelectStatus
		{
			NoSelect,
			Selected
		}

		public enum ETeamer
		{
			Teamer,
			Member
		}

		public const string PkgName = "CharacterCreatTeam";

		public const string ResName = "TeamerItem";

		public const string ResLoadPath = "VGameUI/CharacterCreatTeam/Prefabs/DependentRes/TeamerItem.prefab";

		public Animator u_ComTeamerItemAnimator { get; private set; }

		public UIStateBinder u_ComSelectStatus { get; private set; }

		public UIStateBinder u_ComTeamer { get; private set; }

		public RectTransform u_ComNode_TeamRectTransform { get; private set; }

		public RectTransform u_ComIconRectTransform { get; private set; }

		public UIButton u_ComMaskUIButton { get; private set; }

		public Animator u_ComMaskAnimator { get; private set; }

		public Image u_ComIconImage { get; private set; }

		public UIEventP0 u_EventRemoveCharacter { get; private set; }

		protected UIEventHandleP0 u_EventRemoveCharacterHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((TeamerItemBase)(this)).u_ComTeamerItemAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComTeamerItemAnimator")));
			((TeamerItemBase)(this)).u_ComSelectStatus = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComSelectStatus")));
			((TeamerItemBase)(this)).u_ComTeamer = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComTeamer")));
			((TeamerItemBase)(this)).u_ComNode_TeamRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_TeamRectTransform")));
			((TeamerItemBase)(this)).u_ComIconRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComIconRectTransform")));
			((TeamerItemBase)(this)).u_ComMaskUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComMaskUIButton")));
			((TeamerItemBase)(this)).u_ComMaskAnimator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComMaskAnimator")));
			((TeamerItemBase)(this)).u_ComIconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComIconImage")));
			((TeamerItemBase)(this)).u_EventRemoveCharacter = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventRemoveCharacter")));
			((TeamerItemBase)(this)).u_EventRemoveCharacterHandle = (UIEventHandleP0)(((UIEventP0)(((TeamerItemBase)(this)).u_EventRemoveCharacter)).Add((UIEventDelegate)(new UIEventDelegate(OnEventRemoveCharacterAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((TeamerItemBase)(this)).u_EventRemoveCharacter)).Remove((UIEventHandleP0)(((TeamerItemBase)(this)).u_EventRemoveCharacterHandle));
		}

		protected virtual void OnEventRemoveCharacterAction()
		{
		}

		public virtual void ApplyStateSelectStatus(ESelectStatus stateEnum)
		{
			((UIStateBinder)(((TeamerItemBase)(this)).u_ComSelectStatus)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateTeamer(ETeamer stateEnum)
		{
			((UIStateBinder)(((TeamerItemBase)(this)).u_ComTeamer)).ApplyState(((int)stateEnum));
		}
	}
}
