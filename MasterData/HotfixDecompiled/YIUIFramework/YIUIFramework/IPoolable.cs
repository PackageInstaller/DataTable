namespace YIUIFramework
{
	public interface IPoolable
	{
		bool IsRecycled { get; set; }

		void OnRecycled();
	}
}
