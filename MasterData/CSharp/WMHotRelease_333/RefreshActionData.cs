public class RefreshActionData : BattlePerformData
{
	private bool _isEnemy;

	public static void Refresh(PerformData performData, bool isEnemy)
	{
		RefreshActionData battleData = BattleDataPool.Inst.GetBattleData<RefreshActionData>();
		battleData.HadDuration = true;
		battleData._isEnemy = isEnemy;
		performData.setNotActed = true;
		performData.AppendPerform(battleData);
	}

	public override void OnPerform()
	{
		if (!_isEnemy)
		{
			BattleUI.inst.SelectUnitUIAnim.HideSelectUnitUI();
			WMTimer.Delay(2f, () =>
			{
				BaseBattleScene.inst.SkillShow.ShowEnd();
				GameCamera.inst.RevertLookAtAndZoomIn(null);
				HadDuration = false;
			});
		}
	}

	public override void Clear()
	{
		base.Clear();
		HadDuration = true;
	}
}
