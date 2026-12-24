namespace VGame.YIUI.CultivationPromotionResult
{
	public abstract class Item_ScoreMatchRecordBase : BaseComponent
	{
		public enum EResult
		{
			Deuce,
			Victory,
			Defeat,
			PerfectVictory,
			CrushingDefeat
		}

		public const string PkgName = "CultivationPromotionResult";

		public const string ResName = "Item_ScoreMatchRecord";

		public const string ResLoadPath = "VGameUI/CultivationPromotionResult/Prefabs/DependentRes/Item_ScoreMatchRecord.prefab";

		public UIStateBinder u_ComResult { get; private set; }

		public TextMeshProUGUI u_ComTxt_ResultTextMeshProUGUI { get; private set; }

		public TextMeshProUGUI u_ComTxt_WinningPointsTextMeshProUGUI { get; private set; }

		public UIDataValueInt u_DataNo { get; private set; }

		protected sealed override void UIBind()
		{
			((Item_ScoreMatchRecordBase)(this)).u_ComResult = (UIStateBinder)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<UIStateBinder>((string)("u_ComResult")));
			((Item_ScoreMatchRecordBase)(this)).u_ComTxt_ResultTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_ResultTextMeshProUGUI")));
			((Item_ScoreMatchRecordBase)(this)).u_ComTxt_WinningPointsTextMeshProUGUI = (TextMeshProUGUI)(((UIBindComponentTable)(((UIBase)(this)).ComponentTable)).FindComponent<TextMeshProUGUI>((string)("u_ComTxt_WinningPointsTextMeshProUGUI")));
			((Item_ScoreMatchRecordBase)(this)).u_DataNo = (UIDataValueInt)(((UIBindDataTable)(((UIBase)(this)).DataTable)).FindDataValue<UIDataValueInt>((string)("u_DataNo")));
		}

		protected sealed override void UnUIBind()
		{
		}

		public virtual void ApplyStateResult(EResult stateEnum)
		{
			((UIStateBinder)(((Item_ScoreMatchRecordBase)(this)).u_ComResult)).ApplyState(((int)stateEnum));
		}
	}
}
