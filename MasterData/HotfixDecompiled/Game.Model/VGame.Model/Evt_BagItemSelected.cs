namespace VGame.Model
{
	public struct Evt_BagItemSelected
	{
		public cfg.item.CItemConf ItemConf;

		public int ItemId;

		public int Pos;

		public long TotalCount;

		public bool FromClick;
	}
}
