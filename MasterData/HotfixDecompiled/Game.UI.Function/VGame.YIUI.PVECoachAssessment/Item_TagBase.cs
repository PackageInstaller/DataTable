namespace VGame.YIUI.PVECoachAssessment
{
	public abstract class Item_TagBase : BaseComponent
	{
		public enum ELabeledOrUnlabeled
		{
			State0_None,
			State1_Nomal
		}

		public const string PkgName = "PVECoachAssessment";

		public const string ResName = "Item_Tag";

		public const string ResLoadPath = "VGameUI/PVECoachAssessment/Prefabs/DependentRes/Item_Tag.prefab";

		public TextMeshProUGUI u_ComTxtTextMeshProUGUI { get; private set; }

		public UIStateBinder u_ComItem_TagUIStateBinder { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_TagBase)(this)).u_ComTxtTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxtTextMeshProUGUI")));
			((Item_TagBase)(this)).u_ComItem_TagUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComItem_TagUIStateBinder")));
		}

		protected sealed override void UnUIBind()
		{
		}

		protected virtual void ApplyStateLabeledOrUnlabeled(ELabeledOrUnlabeled stateEnum)
		{
			((UIStateBinder)(((Item_TagBase)(this)).u_ComItem_TagUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
