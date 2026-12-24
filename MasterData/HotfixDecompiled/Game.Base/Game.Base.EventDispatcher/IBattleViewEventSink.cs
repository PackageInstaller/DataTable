namespace Game.Base.EventDispatcher
{
	public interface IBattleViewEventSink
	{
		bool TryEnqueue<T>(EventDispatcher target, int viewId, in T evt);
	}
}
