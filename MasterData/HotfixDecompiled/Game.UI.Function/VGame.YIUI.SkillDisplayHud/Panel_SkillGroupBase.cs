namespace VGame.YIUI.SkillDisplayHud
{
	public abstract class Panel_SkillGroupBase : BaseComponent
	{
		public const string PkgName = "SkillDisplayHud";

		public const string ResName = "Panel_SkillGroup";

		public const string ResLoadPath = "VGameUI/SkillDisplayHud/Prefabs/Panel_SkillGroup.prefab";

		public RectTransform u_ComSkillList_1RectTransform { get; private set; }

		public RectTransform u_ComSkillList_2RectTransform { get; private set; }

		public UIStateBinder u_ComIsActiveTriger { get; private set; }

		protected sealed override void UIBind()
		{
			((Panel_SkillGroupBase)(this)).u_ComSkillList_1RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSkillList_1RectTransform")));
			((Panel_SkillGroupBase)(this)).u_ComSkillList_2RectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComSkillList_2RectTransform")));
			((Panel_SkillGroupBase)(this)).u_ComIsActiveTriger = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsActiveTriger")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
