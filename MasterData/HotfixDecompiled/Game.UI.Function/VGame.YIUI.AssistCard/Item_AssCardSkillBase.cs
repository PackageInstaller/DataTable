namespace VGame.YIUI.AssistCard
{
	public abstract class Item_AssCardSkillBase : BaseComponent
	{
		public enum EIconStyle
		{
			green,
			blue,
			purple,
			orange,
			White
		}

		public enum ESkillStattus
		{
			Normal,
			Gray
		}

		public const string PkgName = "AssistCard";

		public const string ResName = "Item_AssCardSkill";

		public const string ResLoadPath = "VGameUI/AssistCard/Prefabs/DependentRes/Item_AssCardSkill.prefab";

		public UIStateBinder u_ComColor { get; private set; }

		public UIStateBinder u_ComSkillStattus { get; private set; }

		public Image u_ComImg_IconImage { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_AssCardSkillBase)(this)).u_ComColor = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComColor")));
			((Item_AssCardSkillBase)(this)).u_ComSkillStattus = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComSkillStattus")));
			((Item_AssCardSkillBase)(this)).u_ComImg_IconImage = (Image)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<Image>((string)("u_ComImg_IconImage")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateIconStyle(EIconStyle stateEnum)
		{
			((UIStateBinder)(((Item_AssCardSkillBase)(this)).u_ComColor)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateSkillStattus(ESkillStattus stateEnum)
		{
			((UIStateBinder)(((Item_AssCardSkillBase)(this)).u_ComSkillStattus)).ApplyState(((int)stateEnum));
		}
	}
}
