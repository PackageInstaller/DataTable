namespace VGame.YIUI.Common
{
	public abstract class Item_ConditionMetBase : BaseComponent
	{
		public enum EIsConditionMet
		{
			Satisfy,
			Dissatisfied
		}

		public const string PkgName = "Common";

		public const string ResName = "Item_ConditionMet";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_ConditionMet.prefab";

		public UIStateBinder u_ComNodeUIStateBinder { get; private set; }

		public RectTransform u_ComConditionMetRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxtTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_ConditionMetBase)(this)).u_ComNodeUIStateBinder = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComNodeUIStateBinder")));
			((Item_ConditionMetBase)(this)).u_ComConditionMetRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComConditionMetRectTransform")));
			((Item_ConditionMetBase)(this)).u_ComTxtTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxtTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateIsConditionMet(EIsConditionMet stateEnum)
		{
			((UIStateBinder)(((Item_ConditionMetBase)(this)).u_ComNodeUIStateBinder)).ApplyState(((int)stateEnum));
		}
	}
}
