namespace VGame.YIUI.CultivationMain
{
	public abstract class Item_WinningPointsContentBase : BaseComponent
	{
		public enum EPromotion
		{
			Achieved,
			NotAchieved,
			FinalMatch
		}

		public const string PkgName = "CultivationMain";

		public const string ResName = "Item_WinningPointsContent";

		public const string ResLoadPath = "VGameUI/CultivationMain/Prefabs/Items/Item_WinningPointsContent.prefab";

		public UIStateBinder u_ComPromotion { get; private set; }

		public TextMeshProUGUI u_ComStatus { get; private set; }

		public TextMeshProUGUI u_ComPointsLabel { get; private set; }

		public TextMeshProUGUI u_ComPoints { get; private set; }

		public TextMeshProUGUI u_ComThreshold { get; private set; }

		public TextMeshProUGUI u_ComRemainingLabel { get; private set; }

		public TextMeshProUGUI u_ComRemaining { get; private set; }

		public TextMeshProUGUI u_ComUnit { get; private set; }

		public TextMeshProUGUI u_ComDescription { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_WinningPointsContentBase)(this)).u_ComPromotion = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComPromotion")));
			((Item_WinningPointsContentBase)(this)).u_ComStatus = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComStatus")));
			((Item_WinningPointsContentBase)(this)).u_ComPointsLabel = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComPointsLabel")));
			((Item_WinningPointsContentBase)(this)).u_ComPoints = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComPoints")));
			((Item_WinningPointsContentBase)(this)).u_ComThreshold = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComThreshold")));
			((Item_WinningPointsContentBase)(this)).u_ComRemainingLabel = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComRemainingLabel")));
			((Item_WinningPointsContentBase)(this)).u_ComRemaining = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComRemaining")));
			((Item_WinningPointsContentBase)(this)).u_ComUnit = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComUnit")));
			((Item_WinningPointsContentBase)(this)).u_ComDescription = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComDescription")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStatePromotion(EPromotion stateEnum)
		{
			((UIStateBinder)(((Item_WinningPointsContentBase)(this)).u_ComPromotion)).ApplyState(((int)stateEnum));
		}
	}
}
