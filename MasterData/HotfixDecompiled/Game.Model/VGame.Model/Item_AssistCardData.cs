namespace VGame.Model
{
	public class Item_AssistCardData
	{
		public bool isSelected;

		public bool isOn;

		public bool isHave;

		public bool isOccupied;

		public int id;

		public int level;

		public int exp;

		public int star = ExprUtility.Xor((-2097817526), (-2097817525));

		public int rarity;

		public int EquipCostEnergy;

		public List<AssistCardEffectData> CardEffects;
	}
}
