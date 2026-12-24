namespace VGame.YIUI.BattleSettlementOutcome
{
	public sealed class BattleSettlementOutcomeUnlockItem : BattleSettlementOutcomeUnlockItemBase
	{
		public void Update(string unlockName)
		{
			((TMP_Text)(((BattleSettlementOutcomeUnlockItemBase)(this)).u_ComText_UnlockNameTextMeshProUGUI)).text = (string)(unlockName);
		}
	}
}
