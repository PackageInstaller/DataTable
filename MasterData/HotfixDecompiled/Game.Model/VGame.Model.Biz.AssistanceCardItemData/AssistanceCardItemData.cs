namespace VGame.Model.Biz.AssistanceCardItemData
{
	[Serializable]
	public class AssistanceCardItemData
	{
		public int CardId;

		public string CardName;

		public int Level;

		public int StarLevel;

		public int Score;

		public int CurrentExp;

		public int MaxExp;

		public bool ison;

		public List<CardItemData> RelatedItems;
	}
}
