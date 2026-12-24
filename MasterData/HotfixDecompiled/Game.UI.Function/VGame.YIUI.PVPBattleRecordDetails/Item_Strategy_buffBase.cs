namespace VGame.YIUI.PVPBattleRecordDetails
{
	public abstract class Item_Strategy_buffBase : BaseComponent
	{
		public enum EBuffSide
		{
			Blue,
			Red
		}

		public enum EBuffRarity
		{
			Yellow,
			Purple,
			Blue,
			Green,
			Grey
		}

		public const string PkgName = "PVPBattleRecordDetails";

		public const string ResName = "Item_Strategy_buff";

		public const string ResLoadPath = "VGameUI/PVPBattleRecordDetails/Prefabs/DependentRes/Item_Strategy_buff.prefab";

		public UIStateBinder u_ComItem_Strategy_buffUIStateBinder { get; private set; }

		public UIStateBinder u_ComItem_Strategy_buffUIStateBinder_1 { get; private set; }

		public Image u_ComImg_IconImage { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Strategy_buffBase)(this)).u_ComItem_Strategy_buffUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_Strategy_buffUIStateBinder")));
			((Item_Strategy_buffBase)(this)).u_ComItem_Strategy_buffUIStateBinder_1 = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_Strategy_buffUIStateBinder_1")));
			((Item_Strategy_buffBase)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateBuffSide(EBuffSide stateEnum)
		{
			((UIStateBinder)(((Item_Strategy_buffBase)(this)).u_ComItem_Strategy_buffUIStateBinder)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateBuffRarity(EBuffRarity stateEnum)
		{
			((UIStateBinder)(((Item_Strategy_buffBase)(this)).u_ComItem_Strategy_buffUIStateBinder_1)).ApplyState(((int)stateEnum));
		}
	}
}
