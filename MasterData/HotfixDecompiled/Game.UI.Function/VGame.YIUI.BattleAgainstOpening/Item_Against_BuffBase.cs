namespace VGame.YIUI.BattleAgainstOpening
{
	public abstract class Item_Against_BuffBase : BaseComponent
	{
		public enum Erarity
		{
			黄色,
			紫色,
			蓝色,
			绿色,
			白色
		}

		public enum EIsRight
		{
			Left,
			Right
		}

		public const string PkgName = "BattleAgainstOpening";

		public const string ResName = "Item_Against_Buff";

		public const string ResLoadPath = "VGameUI/BattleAgainstOpening/Prefabs/DependentRes/Item_Against_Buff.prefab";

		public UIStateBinder u_ComRarity { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public UIStateBinder u_ComIsRight { get; private set; }

		public Image u_ComImg_IconImage { get; private set; }

		public ProceduralImage u_ComImg_RarityProceduralImage { get; private set; }

		public RectTransform u_ComRootRectTransform { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Against_BuffBase)(this)).u_ComRarity = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComRarity")));
			((Item_Against_BuffBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((Item_Against_BuffBase)(this)).u_ComIsRight = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsRight")));
			((Item_Against_BuffBase)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((Item_Against_BuffBase)(this)).u_ComImg_RarityProceduralImage = (ProceduralImage)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<ProceduralImage>((string)("u_ComImg_RarityProceduralImage")));
			((Item_Against_BuffBase)(this)).u_ComRootRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComRootRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStaterarity(Erarity stateEnum)
		{
			((UIStateBinder)(((Item_Against_BuffBase)(this)).u_ComRarity)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateIsRight(EIsRight stateEnum)
		{
			((UIStateBinder)(((Item_Against_BuffBase)(this)).u_ComIsRight)).ApplyState(((int)stateEnum));
		}
	}
}
