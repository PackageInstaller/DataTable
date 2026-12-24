namespace ET
{
	public class StateMachineWrap<T> : IStateMachineWrap where T : IAsyncStateMachine
	{
		[StaticField]
		private static readonly Queue<StateMachineWrap<T>> queue = new Queue<StateMachineWrap<T>>();

		private readonly Action moveNext;

		private T StateMachine;

		public Action MoveNext => moveNext;

		public static StateMachineWrap<T> Fetch(ref T stateMachine)
		{
			StateMachineWrap<T> result;
			lock (queue)
			{
				if (!queue.TryDequeue(out result))
				{
					result = new StateMachineWrap<T>();
				}
			}
			result.StateMachine = stateMachine;
			return result;
		}

		public void Recycle()
		{
			lock (queue)
			{
				if (queue.Count <= 100)
				{
					StateMachine = default;
					queue.Enqueue(this);
				}
			}
		}

		private StateMachineWrap()
		{
			moveNext = Run;
		}

		private void Run()
		{
			StateMachine.MoveNext();
		}
	}
}
