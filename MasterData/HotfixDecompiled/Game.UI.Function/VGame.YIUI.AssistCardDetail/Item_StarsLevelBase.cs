namespace VGame.YIUI.AssistCardDetail
{
	public abstract class Item_StarsLevelBase : BaseComponent
	{
		public const string PkgName = "AssistCardDetail";

		public const string ResName = "Item_StarsLevel";

		public const string ResLoadPath = "VGameUI/AssistCardDetail/Prefabs/DependentRes/Item_StarsLevel.prefab";

		public Animator u_ComStar_1Animator { get; private set; }

		public Animator u_ComStar_2Animator { get; private set; }

		public Animator u_ComStar_3Animator { get; private set; }

		public Animator u_ComStar_4Animator { get; private set; }

		public Animator u_ComStar_5Animator { get; private set; }

		public UIStateBinder u_ComStarLevel { get; private set; }

		public UIStateBinder u_ComStarRarity { get; private set; }

		public UIStateBinder u_ComMaxStarLv { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_StarsLevelBase)(this)).u_ComStar_1Animator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComStar_1Animator")));
			((Item_StarsLevelBase)(this)).u_ComStar_2Animator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComStar_2Animator")));
			((Item_StarsLevelBase)(this)).u_ComStar_3Animator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComStar_3Animator")));
			((Item_StarsLevelBase)(this)).u_ComStar_4Animator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComStar_4Animator")));
			((Item_StarsLevelBase)(this)).u_ComStar_5Animator = (Animator)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Animator>((string)("u_ComStar_5Animator")));
			((Item_StarsLevelBase)(this)).u_ComStarLevel = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComStarLevel")));
			((Item_StarsLevelBase)(this)).u_ComStarRarity = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComStarRarity")));
			((Item_StarsLevelBase)(this)).u_ComMaxStarLv = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComMaxStarLv")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
