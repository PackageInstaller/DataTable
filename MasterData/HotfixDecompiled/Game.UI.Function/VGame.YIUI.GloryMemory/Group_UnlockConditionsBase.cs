namespace VGame.YIUI.GloryMemory
{
	public abstract class Group_UnlockConditionsBase : BaseComponent
	{
		public const string PkgName = "GloryMemory";

		public const string ResName = "Group_UnlockConditions";

		public const string ResLoadPath = "VGameUI/GloryMemory/Prefabs/DependentRes/Group_UnlockConditions.prefab";

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComTxt_MainTextMeshProUGUI { get; private set; }

		public YIUIMatchUIElementSlot u_ComConditionYIUIMatchUIElementSlot { get; private set; }

		protected sealed override void UIBind()
		{
			((Group_UnlockConditionsBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((Group_UnlockConditionsBase)(this)).u_ComTxt_MainTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_MainTextMeshProUGUI")));
			((Group_UnlockConditionsBase)(this)).u_ComConditionYIUIMatchUIElementSlot = (YIUIMatchUIElementSlot)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<YIUIMatchUIElementSlot>((string)("u_ComConditionYIUIMatchUIElementSlot")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
