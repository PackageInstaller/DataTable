namespace VGame.YIUI.Common
{
	public abstract class Item_LayoutStarBase : BaseComponent
	{
		public enum ENum
		{
			One,
			Two,
			Three,
			Four,
			Five
		}

		public enum ENumWithEmpty
		{
			Zero,
			One,
			Two,
			Three,
			Four,
			Five
		}

		public const string PkgName = "Common";

		public const string ResName = "Item_LayoutStar";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_LayoutStar.prefab";

		public UIStateBinder u_ComItem_LayoutStarUIStateBinder { get; private set; }

		public UIStateBinder u_ComNumWithEmpty { get; private set; }

		public UIAnimationAdapter u_ComItem_LayoutStarUIAnimationAdapter { get; private set; }

		public UIAnimationAdapter u_ComIten_AssistStarUIAnimationAdapter { get; private set; }

		public UIAnimationAdapter u_ComIten_AssistStar_1UIAnimationAdapter { get; private set; }

		public UIAnimationAdapter u_ComIten_AssistStar_2UIAnimationAdapter { get; private set; }

		public UIAnimationAdapter u_ComIten_AssistStar_3UIAnimationAdapter { get; private set; }

		public UIAnimationAdapter u_ComIten_AssistStar_4UIAnimationAdapter { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_LayoutStarBase)(this)).u_ComItem_LayoutStarUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_LayoutStarUIStateBinder")));
			((Item_LayoutStarBase)(this)).u_ComNumWithEmpty = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComNumWithEmpty")));
			((Item_LayoutStarBase)(this)).u_ComItem_LayoutStarUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComItem_LayoutStarUIAnimationAdapter")));
			((Item_LayoutStarBase)(this)).u_ComIten_AssistStarUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComIten_AssistStarUIAnimationAdapter")));
			UIAnimationAdapter[] array = new UIAnimationAdapter[1];
			array[0] = ((Item_LayoutStarBase)(this)).u_ComIten_AssistStarUIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array));
			((Item_LayoutStarBase)(this)).u_ComIten_AssistStar_1UIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComIten_AssistStar_1UIAnimationAdapter")));
			UIAnimationAdapter[] array2 = new UIAnimationAdapter[ExprUtility.Xor((-2097817526), (-2097817525))];
			array2[0] = ((Item_LayoutStarBase)(this)).u_ComIten_AssistStar_1UIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array2));
			((Item_LayoutStarBase)(this)).u_ComIten_AssistStar_2UIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComIten_AssistStar_2UIAnimationAdapter")));
			UIAnimationAdapter[] array3 = new UIAnimationAdapter[1];
			array3[0] = ((Item_LayoutStarBase)(this)).u_ComIten_AssistStar_2UIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array3));
			((Item_LayoutStarBase)(this)).u_ComIten_AssistStar_3UIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComIten_AssistStar_3UIAnimationAdapter")));
			UIAnimationAdapter[] array4 = new UIAnimationAdapter[1];
			array4[ExprUtility.Multiply((-1691519837), (0))] = ((Item_LayoutStarBase)(this)).u_ComIten_AssistStar_3UIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array4));
			((Item_LayoutStarBase)(this)).u_ComIten_AssistStar_4UIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComIten_AssistStar_4UIAnimationAdapter")));
			UIAnimationAdapter[] array5 = new UIAnimationAdapter[1];
			array5[0] = ((Item_LayoutStarBase)(this)).u_ComIten_AssistStar_4UIAnimationAdapter;
			((UIBase)(this)).AddExtraAnimAdapter((array5));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateNum(ENum stateEnum)
		{
			((UIStateBinder)(((Item_LayoutStarBase)(this)).u_ComItem_LayoutStarUIStateBinder)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateNumWithEmpty(ENumWithEmpty stateEnum)
		{
			((UIStateBinder)(((Item_LayoutStarBase)(this)).u_ComNumWithEmpty)).ApplyState(((int)stateEnum));
		}
	}
}
