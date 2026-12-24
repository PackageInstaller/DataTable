namespace VGame.YIUI.PVPTreasureChest
{
	public class YIUI_PVPTreasureChestComponent : Entity, IAwake, IDestroy
	{
		public int WinBattleCnt;

		public int TotalBattleCnt;

		public BindableProperty<List<ZoneArenaBattleInfo>> BattleInfoList = new BindableProperty<List<ZoneArenaBattleInfo>>(new List<ZoneArenaBattleInfo>());

		public bool Busy;

		public bool MatchingUi;

		public bool MatchSuccessUi;

		public int LastCountdownSec = -1;
	}
}
