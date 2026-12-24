namespace VGame.YIUI.GloryMemory
{
	public abstract class Item_TeamStoryCharacterBase : BaseComponent
	{
		public enum ECharacterStates
		{
			Normal,
			Lock
		}

		public enum EAny
		{
			Yes,
			No
		}

		public const string PkgName = "GloryMemory";

		public const string ResName = "Item_TeamStoryCharacter";

		public const string ResLoadPath = "VGameUI/GloryMemory/Prefabs/DependentRes/Item_TeamStoryCharacter.prefab";

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public UIStateBinder u_ComCharacterStates { get; private set; }

		public UIStateBinder u_ComIsDefault { get; private set; }

		public CanvasRenderer u_ComImg_CharaCanvasRenderer { get; private set; }

		public RawImage u_ComImg_CharaImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		public UIEventP0 u_EventClickDetails { get; private set; }

		protected UIEventHandleP0 u_EventClickDetailsHandle { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_TeamStoryCharacterBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((Item_TeamStoryCharacterBase)(this)).u_ComCharacterStates = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComCharacterStates")));
			((Item_TeamStoryCharacterBase)(this)).u_ComIsDefault = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsDefault")));
			((Item_TeamStoryCharacterBase)(this)).u_ComImg_CharaCanvasRenderer = (CanvasRenderer)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<CanvasRenderer>((string)("u_ComImg_CharaCanvasRenderer")));
			((Item_TeamStoryCharacterBase)(this)).u_ComImg_CharaImage = (RawImage)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RawImage>((string)("u_ComImg_CharaImage")));
			((Item_TeamStoryCharacterBase)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
			((Item_TeamStoryCharacterBase)(this)).u_EventClickDetails = (UIEventP0)(((UIBindEventTable)(((UIBase)(this)).EventTable)).FindEvent<UIEventP0>((string)("u_EventClickDetails")));
			((Item_TeamStoryCharacterBase)(this)).u_EventClickDetailsHandle = (UIEventHandleP0)(((UIEventP0)(((Item_TeamStoryCharacterBase)(this)).u_EventClickDetails)).Add((UIEventDelegate)(new UIEventDelegate(OnEventClickDetailsAction))));
		}

		protected sealed override void UnUIBind()
		{
			((UIEventP0)(((Item_TeamStoryCharacterBase)(this)).u_EventClickDetails)).Remove((UIEventHandleP0)(((Item_TeamStoryCharacterBase)(this)).u_EventClickDetailsHandle));
		}

		protected virtual void OnEventClickDetailsAction()
		{
		}

		public virtual void ApplyStateCharacterStates(ECharacterStates stateEnum)
		{
			((UIStateBinder)(((Item_TeamStoryCharacterBase)(this)).u_ComCharacterStates)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateAny(EAny stateEnum)
		{
			((UIStateBinder)(((Item_TeamStoryCharacterBase)(this)).u_ComIsDefault)).ApplyState(((int)stateEnum));
		}
	}
}
