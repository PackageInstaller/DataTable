namespace VGame.YIUI.CharacterDetails
{
	public abstract class StarItemBase : BaseComponent
	{
		public const string PkgName = "CharacterDetails";

		public const string ResName = "StarItem";

		public const string ResLoadPath = "VGameUI/CharacterDetails/Prefabs/DependentRes/StarItem.prefab";

		public UIDataValueBool u_DataLight { get; private set; }

		protected sealed override void UIBind()
		{
			((VGame.YIUI.CharacterDetails.StarItemBase)(this)).u_DataLight = (UIDataValueBool)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueBool>((string)("u_DataLight")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
