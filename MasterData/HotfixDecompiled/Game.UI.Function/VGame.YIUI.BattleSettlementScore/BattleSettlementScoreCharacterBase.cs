namespace VGame.YIUI.BattleSettlementScore
{
	public abstract class BattleSettlementScoreCharacterBase : BaseComponent
	{
		public enum EIsMvp
		{
			normal,
			MVP,
			SVP
		}

		public enum ERank
		{
			First,
			Second,
			Third
		}

		public const string PkgName = "BattleSettlementScore";

		public const string ResName = "BattleSettlementScoreCharacter";

		public const string ResLoadPath = "VGameUI/BattleSettlementScore/Prefabs/Item/BattleSettlementScoreCharacter.prefab";

		public UIStateBinder u_ComIsMvp { get; private set; }

		public UIStateBinder u_ComRank { get; private set; }

		public UIAnimationAdapter u_ComBattleSettlementScoreCharacterUIAnimationAdapter { get; private set; }

		public TextMeshProUGUI u_ComText_ScoreTextMeshProUGUI { get; private set; }

		public RectTransform u_ComLayoutRectTransform { get; private set; }

		public TextMeshProUGUI u_ComText_OutputDamageTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComText_TotalTreatmentTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComText_ExplosivePointCountTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComText_TakeDamageTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComText_KillCountTextMeshProUGUI { get; private set; }

		protected sealed override void UIBind()
		{
			((BattleSettlementScoreCharacterBase)(this)).u_ComIsMvp = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComIsMvp")));
			((BattleSettlementScoreCharacterBase)(this)).u_ComRank = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComRank")));
			((BattleSettlementScoreCharacterBase)(this)).u_ComBattleSettlementScoreCharacterUIAnimationAdapter = (UIAnimationAdapter)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIAnimationAdapter>((string)("u_ComBattleSettlementScoreCharacterUIAnimationAdapter")));
			((BattleSettlementScoreCharacterBase)(this)).u_ComText_ScoreTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_ScoreTextMeshProUGUI")));
			((BattleSettlementScoreCharacterBase)(this)).u_ComLayoutRectTransform = (RectTransform)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<RectTransform>((string)("u_ComLayoutRectTransform")));
			((BattleSettlementScoreCharacterBase)(this)).u_ComText_OutputDamageTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_OutputDamageTextMeshProUGUI")));
			((BattleSettlementScoreCharacterBase)(this)).u_ComText_TotalTreatmentTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_TotalTreatmentTextMeshProUGUI")));
			((BattleSettlementScoreCharacterBase)(this)).u_ComText_ExplosivePointCountTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_ExplosivePointCountTextMeshProUGUI")));
			((BattleSettlementScoreCharacterBase)(this)).u_ComText_TakeDamageTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_TakeDamageTextMeshProUGUI")));
			((BattleSettlementScoreCharacterBase)(this)).u_ComText_KillCountTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComText_KillCountTextMeshProUGUI")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateIsMvp(EIsMvp stateEnum)
		{
			((UIStateBinder)(((BattleSettlementScoreCharacterBase)(this)).u_ComIsMvp)).ApplyState(((int)stateEnum));
		}

		public virtual void ApplyStateRank(ERank stateEnum)
		{
			((UIStateBinder)(((BattleSettlementScoreCharacterBase)(this)).u_ComRank)).ApplyState(((int)stateEnum));
		}
	}
}
