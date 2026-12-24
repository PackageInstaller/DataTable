namespace VGame.Model
{
	public interface ICultivationWatchItem
	{
		ICultivationWatchItemData Data { get; set; }

		GameObject Owner { get; }

		void Update(int idx);
	}
}
