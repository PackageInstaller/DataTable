namespace VGame.YIUI.CultivationNightHealing
{
	public abstract class Item_SubNightBattleOptionBase : BaseComponent
	{
		public enum Estate
		{
			Challengeable,
			Unchallengeable
		}

		public enum EbattleResult
		{
			success,
			fail
		}

		public const string PkgName = "CultivationNightHealing";

		public const string ResName = "Item_SubNightBattleOption";

		public const string ResLoadPath = "VGameUI/CultivationNightHealing/Prefabs/Item/Item_SubNightBattleOption.prefab";

		public UIStateBinder u_ComState { get; private set; }

		public UIStateBinder u_ComBattleResult { get; private set; }

		public UIAnimationAdapter u_ComUIAnimationAdapter { get; private set; }

		public RectTransform u_ComImg_SelectFrameRectTransform { get; private set; }

		public TextMeshProUGUI u_ComTxt_Diffcult { get; private set; }

		public TextMeshProUGUI u_ComTxt_StarNum { get; private set; }

		public TextMeshProUGUI u_ComTxt_ContentTextMeshProUGUI { get; private set; }

		public RectTransform u_ComImg_DisableMaskRectTransform { get; private set; }

		public UIButton u_ComClickUIButton { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_SubNightBattleOptionBase)(this)).u_ComState = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComState")));
			((Item_SubNightBattleOptionBase)(this)).u_ComBattleResult = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComBattleResult")));
			((Item_SubNightBattleOptionBase)(this)).u_ComUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComUIAnimationAdapter")));
			((Item_SubNightBattleOptionBase)(this)).u_ComImg_SelectFrameRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_SelectFrameRectTransform")));
			((Item_SubNightBattleOptionBase)(this)).u_ComTxt_Diffcult = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_Diffcult")));
			((Item_SubNightBattleOptionBase)(this)).u_ComTxt_StarNum = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_StarNum")));
			((Item_SubNightBattleOptionBase)(this)).u_ComTxt_ContentTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ContentTextMeshProUGUI")));
			((Item_SubNightBattleOptionBase)(this)).u_ComImg_DisableMaskRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComImg_DisableMaskRectTransform")));
			((Item_SubNightBattleOptionBase)(this)).u_ComClickUIButton = (UIButton)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIButton>((string)("u_ComClickUIButton")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStatestate(Estate stateEnum)
		{
			((UIStateBinder)(((Item_SubNightBattleOptionBase)(this)).u_ComState)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStatebattleResult(EbattleResult stateEnum)
		{
			((UIStateBinder)(((Item_SubNightBattleOptionBase)(this)).u_ComBattleResult)).ApplyState(((int)stateEnum));
		}
	}
}
