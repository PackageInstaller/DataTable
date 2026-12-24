namespace VGame.Model
{
	public class MemoryCardStatusData
	{
		public int ID { get; set; }

		public int Grade { get; set; }

		public List<MemoryCardStatusEffectData> EffectList { get; set; }
	}
}
