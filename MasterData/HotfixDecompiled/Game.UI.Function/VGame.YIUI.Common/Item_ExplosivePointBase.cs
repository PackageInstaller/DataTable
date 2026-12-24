namespace VGame.YIUI.Common
{
	public abstract class Item_ExplosivePointBase : BaseComponent
	{
		public enum EUIState
		{
			Locked,
			Nomal,
			None
		}

		public const string PkgName = "Common";

		public const string ResName = "Item_ExplosivePoint";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_ExplosivePoint.prefab";

		public UIStateBinder u_ComItem_ExplosivePointUIStateBinder { get; private set; }

		public UIAnimationAdapter u_ComItem_ExplosivePointUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTxt_Round_NumTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_ExplosivePoint_1TextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_Explosive_DetailTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_ExplosivePointBase)(this)).u_ComItem_ExplosivePointUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_ExplosivePointUIStateBinder")));
			((Item_ExplosivePointBase)(this)).u_ComItem_ExplosivePointUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_ExplosivePointUIAnimationAdapter")));
			((Item_ExplosivePointBase)(this)).u_ComTxt_Round_NumTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Round_NumTextMeshProUGUI")));
			((Item_ExplosivePointBase)(this)).u_ComTxt_ExplosivePoint_1TextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ExplosivePoint_1TextMeshProUGUI")));
			((Item_ExplosivePointBase)(this)).u_ComTxt_Explosive_DetailTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Explosive_DetailTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateUIState(EUIState stateEnum)
		{
			((UIStateBinder)(((Item_ExplosivePointBase)(this)).u_ComItem_ExplosivePointUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
