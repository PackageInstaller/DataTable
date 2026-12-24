namespace VGame.Mono
{
	public interface IGamePlayFactory<TItem, TItemSource> : IGamePlayFactory
	{
		Type GetType(TItemSource source);

		string GetKey(TItemSource source);
	}
}
