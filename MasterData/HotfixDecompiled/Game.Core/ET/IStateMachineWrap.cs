namespace ET
{
	public interface IStateMachineWrap
	{
		Action MoveNext { get; }

		void Recycle();
	}
}
