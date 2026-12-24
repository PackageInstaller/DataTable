namespace VGame.YIUI.ActivityCenter
{
	public abstract class Item_Active_AssistCardBase : BaseComponent
	{
		public enum ECardRarity
		{
			N,
			R,
			SR,
			SSR
		}

		public const string PkgName = "ActivityCenter";

		public const string ResName = "Item_Active_AssistCard";

		public const string ResLoadPath = "VGameUI/ActivityCenter/Prefabs/DependentRes/Item_Active_AssistCard.prefab";

		public UIStateBinder u_ComNodeUIStateBinder { get; private set; }

		public UIButton u_ComImg_BgUIButton { get; private set; }

		public Image u_ComImg_CharacterImage { get; private set; }

		public TextMeshProUGUI u_ComTxt_NameTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Active_AssistCardBase)(this)).u_ComNodeUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComNodeUIStateBinder")));
			((Item_Active_AssistCardBase)(this)).u_ComImg_BgUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComImg_BgUIButton")));
			((Item_Active_AssistCardBase)(this)).u_ComImg_CharacterImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_CharacterImage")));
			((Item_Active_AssistCardBase)(this)).u_ComTxt_NameTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_NameTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateCardRarity(ECardRarity stateEnum)
		{
			((UIStateBinder)(((Item_Active_AssistCardBase)(this)).u_ComNodeUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
