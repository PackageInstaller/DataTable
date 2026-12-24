namespace VGame.Battle.Model.Audio
{
	public interface IPoolItem
	{
		void OnCreate<TItemSource>(TItemSource source);

		void Clear();

		void Recycle();

		void ConfigBySource<TItemSource>(TItemSource source);
	}
}
