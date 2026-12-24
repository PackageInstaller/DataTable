namespace VGame.Battle.Model
{
	public struct BattleDirectInput
	{
		public EBattleDirectInputKind Kind;

		public int TeamId;

		public int UnitId;

		public EInputKey Key;

		public bool Value;

		public bool Tap;

		public bool ForceToMain;

		public int ExtraInfo;

		public TSVector Vector;
	}
}
