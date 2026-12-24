namespace VGame.Model
{
	public struct Evt_BackpackItemUsed
	{
		public int ItemID;

		public int UseCount;

		public AwardNotify AwardNotify;

		public long PrevEnergyCount;
	}
}
