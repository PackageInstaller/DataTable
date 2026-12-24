namespace VGame.YIUI.BattleTeamEditor
{
	public interface IBattleTeamEditorNodes
	{
		Item_Role_Big MyBigRole { get; }

		Item_Role_Small MySmallRole2 { get; }

		Item_Role_Small MySmallRole3 { get; }

		Item_Role_Big EnemyBigRole { get; }

		Item_Role_Small EnemySmallRole2 { get; }

		Item_Role_Small EnemySmallRole3 { get; }

		Item_StrategySet MyStrategy { get; }

		Item_StrategySet EnemyStrategy { get; }

		DragItemGroup TeamDragGroup { get; }

		DragItemSlot[] MyTeamSlots { get; }

		Animator CountdownAnimator { get; }

		TextMeshProUGUI CountdownText { get; }

		RectTransform MyDetailWidget { get; }

		RectTransform EnemyNotObtained { get; }

		RectTransform EnemyDetailWidget { get; }

		StrategyDetailsTips StrategyDetailsTips { get; }

		RectTransform MyStrategyDetailsRoot { get; }

		RectTransform EnemyStrategyDetailsRoot { get; }

		RectTransform StrategyDetailsCloseButton { get; }

		TextMeshProUGUI RoundNumText { get; }

		TextMeshProUGUI ExplosiveNameText { get; }

		Image ExplosiveIcon { get; }

		TextMeshProUGUI ExplosiveDetailText { get; }

		UIStateBinder ExplosiveTitleStateBinder { get; }
	}
}
