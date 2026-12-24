namespace VGame.YIUI.CharacterUnlock
{
	public struct Evt_OpenUnlockCostPop
	{
		public int IP;

		public bool Unlockable;

		public List<(int, int)> CommonItemList;

		public List<(int, int)> SpecialItemList;

		public bool CommonEnough;

		public bool SpecialEnough;
	}
}
