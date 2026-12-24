namespace VGame.Battle.Model.EventDef
{
	public struct Evt_PreTokenModify
	{
		public Unit Owner;

		public cfg.token.ETokenType Type;

		public int Num;
	}
}
