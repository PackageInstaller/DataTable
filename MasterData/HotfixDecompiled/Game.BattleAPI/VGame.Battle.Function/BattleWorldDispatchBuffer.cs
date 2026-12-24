namespace VGame.Battle.Function
{
	internal sealed class BattleWorldDispatchBuffer<T> : BattleWorldEventBuffer
	{
		private T[] items = new T[8];

		private EventDispatcher[] targets = new EventDispatcher[8];

		private int[] viewIds = new int[8];

		private int count;

		public int Add(EventDispatcher target, int viewId, in T evt)
		{
			if (count == items.Length)
			{
				int newSize = count * 2;
				Array.Resize(ref items, newSize);
				Array.Resize(ref targets, newSize);
				Array.Resize(ref viewIds, newSize);
			}
			items[count] = evt;
			targets[count] = target;
			viewIds[count] = viewId;
			int num = count;
			count = ExprUtility.Add((num), (1));
			return num;
		}

		public override void Publish(Scene scene, int index)
		{
			targets[index]?.FireViewEvent(items[index]);
			if (viewIds[index] != 0)
			{
				ViewMirror.Fire(viewIds[index], items[index]);
			}
		}

		public override void Clear()
		{
			Array.Clear(items, 0, count);
			Array.Clear(targets, 0, count);
			count = 0;
		}
	}
}
