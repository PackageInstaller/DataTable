namespace VGame.YIUI.ReflectionCardInherit
{
	public sealed class ReflectionInheritCardData
	{
		public long ClientInstanceID;

		public long? ServerInstanceID;

		public int ItemID;

		public int ChessID;

		public int Level;

		public int OriginalLevel;

		public int Rarity;

		public int Score;

		public string Name;

		public string Icon;

		public int IconStyle;

		public bool IsOriginal;

		public int OriginBagID = -1;

		public int OriginSlotIndex = -1;

		public long? UpgradeClientInstanceID;

		public bool ReplacedOriginal;

		public ReflectionInheritCardData Clone()
		{
			return (ReflectionInheritCardData)MemberwiseClone();
		}
	}
}
