namespace VGame.YIUI.SideHud
{
	public abstract class Item_BrustPoint_ScoreBase : BaseComponent
	{
		public const string PkgName = "SideHud";

		public const string ResName = "Item_BrustPoint_Score";

		public const string ResLoadPath = "VGameUI/SideHud/Prefabs/Item_BrustPoint_Score.prefab";

		public Image u_ComImg_Prg_BlueImage { get; private set; }

		public Image u_ComImg_Prg_RedImage { get; private set; }

		public Image u_ComImg_IconImage { get; private set; }

		public RectTransform u_ComNode_MoveAreaRectTransform { get; private set; }

		public UIButton u_ComImg_IconButton { get; private set; }

		public UIDataValueInt u_DataMinePoint { get; private set; }

		public UIDataValueInt u_DataEnemyPoint { get; private set; }

		public UIDataValueFloat u_DataMineBarValue { get; private set; }

		public UIDataValueFloat u_DataEnemyBarValue { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_BrustPoint_ScoreBase)(this)).u_ComImg_Prg_BlueImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_Prg_BlueImage")));
			((Item_BrustPoint_ScoreBase)(this)).u_ComImg_Prg_RedImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_Prg_RedImage")));
			((Item_BrustPoint_ScoreBase)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
			((Item_BrustPoint_ScoreBase)(this)).u_ComNode_MoveAreaRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNode_MoveAreaRectTransform")));
			((Item_BrustPoint_ScoreBase)(this)).u_ComImg_IconButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComImg_IconButton")));
			((Item_BrustPoint_ScoreBase)(this)).u_DataMinePoint = (UIDataValueInt)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueInt>((string)("u_DataMinePoint")));
			((Item_BrustPoint_ScoreBase)(this)).u_DataEnemyPoint = (UIDataValueInt)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueInt>((string)("u_DataEnemyPoint")));
			((Item_BrustPoint_ScoreBase)(this)).u_DataMineBarValue = (UIDataValueFloat)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueFloat>((string)("u_DataMineBarValue")));
			((Item_BrustPoint_ScoreBase)(this)).u_DataEnemyBarValue = (UIDataValueFloat)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueFloat>((string)("u_DataEnemyBarValue")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
