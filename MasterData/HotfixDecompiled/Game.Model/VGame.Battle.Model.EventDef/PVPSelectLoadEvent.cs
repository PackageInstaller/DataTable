namespace VGame.Battle.Model.EventDef
{
	public struct PVPSelectLoadEvent
	{
		public int slotIndex;

		public PVPBattleCharacterData data;

		public bool bSilent;

		public bool bPreloadBackupOnly;
	}
}
