namespace VGame.Battle.Model
{
	public struct BattleExternalLogic
	{
		public EBattleExternalLogicKind Kind;

		public int TeamId;

		public int UnitId;

		public int Id;

		public int Arg;

		public bool Flag;

		public bool Flag2;

		public FP Value;

		public TacticInfo Tactic;

		public TeamSaveData SaveData;

		public string Text;

		public object Payload;
	}
}
