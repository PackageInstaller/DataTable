namespace VGame.YIUI.RubbingAssist
{
	public class RubbingAssistCardData : IComparable<RubbingAssistCardData>
	{
		public int Id;

		public EEquipState EquipState;

		public CardRarityEnum Rarity;

		public int StarLevel;

		public string CardName;

		public int Level;

		public string Describe;

		public int Expend;

		public int ConsumeItemId1;

		public int ConsumeItemCount1;

		public int ConsumeItemId2;

		public int ConsumeItemCount2;

		public bool IsNew;

		public int CompareTo(RubbingAssistCardData other)
		{
			int num = ((other != null) ? 6 : 1);
			while (true)
			{
				switch (num)
				{
				case 5:
					num = ((Rarity == other.Rarity) ? 2 : 3);
					break;
				case 2:
					num = ((Expend != other.Expend) ? 7 : 0);
					break;
				case 6:
					num = ((EquipState == other.EquipState) ? 5 : 4);
					break;
				case 3:
					return other.Rarity.CompareTo(Rarity);
				case 4:
					return other.EquipState.CompareTo(EquipState);
				default:
					return 1;
				case 7:
					return other.Expend.CompareTo(Expend);
				case 0:
					return Id.CompareTo(other.Id);
				}
			}
		}
	}
}
