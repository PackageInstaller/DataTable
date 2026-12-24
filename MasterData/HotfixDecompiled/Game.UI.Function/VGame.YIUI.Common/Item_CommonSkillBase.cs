namespace VGame.YIUI.Common
{
	public abstract class Item_CommonSkillBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_CommonSkill";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_CommonSkill.prefab";

		public RectTransform u_ComIcon_lockRectTransform { get; private set; }

		public UIButton u_ComItem_CommonSkillUIButton { get; private set; }

		public RectTransform u_ComDisRectTransform { get; private set; }

		public RectTransform u_ComNormalRectTransform { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_CommonSkillBase)(this)).u_ComIcon_lockRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComIcon_lockRectTransform")));
			((Item_CommonSkillBase)(this)).u_ComItem_CommonSkillUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComItem_CommonSkillUIButton")));
			((Item_CommonSkillBase)(this)).u_ComDisRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComDisRectTransform")));
			((Item_CommonSkillBase)(this)).u_ComNormalRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComNormalRectTransform")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
