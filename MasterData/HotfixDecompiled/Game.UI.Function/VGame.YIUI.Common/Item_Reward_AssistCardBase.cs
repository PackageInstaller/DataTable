namespace VGame.YIUI.Common
{
	public abstract class Item_Reward_AssistCardBase : BaseComponent
	{
		public const string PkgName = "Common";

		public const string ResName = "Item_Reward_AssistCard";

		public const string ResLoadPath = "VGameUI/Common/Prefabs/Item/Item_Reward_AssistCard.prefab";

		public TextMeshProUGUI u_ComTxt_Level_BeforeTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_SymbolTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_Level_AfterTextMeshProUGUI { get; private set; }

		public RectTransform u_ComCardEffectLoopRectTransform { get; private set; }

		public UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect u_ComCardEffectLoopLoopVerticalScrollRect { get; private set; }

		public Panel_ExpBar u_UIPanel_ExpBar { get; private set; }

		public Item_AssistCard_Big u_UIItem_AssistCard_Big { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_Reward_AssistCardBase)(this)).u_ComTxt_Level_BeforeTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Level_BeforeTextMeshProUGUI")));
			((Item_Reward_AssistCardBase)(this)).u_ComTxt_SymbolTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_SymbolTextMeshProUGUI")));
			((Item_Reward_AssistCardBase)(this)).u_ComTxt_Level_AfterTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Level_AfterTextMeshProUGUI")));
			((Item_Reward_AssistCardBase)(this)).u_ComCardEffectLoopRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComCardEffectLoopRectTransform")));
			((Item_Reward_AssistCardBase)(this)).u_ComCardEffectLoopLoopVerticalScrollRect = (UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UnityEngine.UI.YIUILoopScrollRect.LoopVerticalScrollRect>((string)("u_ComCardEffectLoopLoopVerticalScrollRect")));
			((Item_Reward_AssistCardBase)(this)).u_UIPanel_ExpBar = (Panel_ExpBar)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Panel_ExpBar>((string)("Panel_ExpBar")));
			((Item_Reward_AssistCardBase)(this)).u_UIItem_AssistCard_Big = (Item_AssistCard_Big)(((UIBindCDETable)(((UIBase)(this)).CDETable)).FindUIBase<Item_AssistCard_Big>((string)("Item_AssistCard_Big")));
		}

		protected sealed override void UnUIBind()
		{
		}
	}
}
