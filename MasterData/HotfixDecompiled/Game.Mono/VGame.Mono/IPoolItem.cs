namespace VGame.Mono
{
	public interface IPoolItem
	{
		void OnCreate<TItemSource>(TItemSource source);

		void Clear();

		void Recycle();

		void ConfigBySource<TItemSource>(TItemSource source);
	}
}
