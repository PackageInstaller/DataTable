namespace VGame.Battle.Function
{
	internal sealed class BattleWorldEventBuffer<T> : BattleWorldEventBuffer where T : struct
	{
		private T[] items = new T[8];

		private int count;

		public int Add(in T evt)
		{
			if (count == items.Length)
			{
				Array.Resize(ref items, ExprUtility.Multiply((count), (2)));
			}
			items[count] = evt;
			int num = count;
			count = num + (1);
			return num;
		}

		public override void Publish(Scene scene, int index)
		{
			Singleton<EventSystem>.Instance.Publish(scene, items[index]);
		}

		public override void Clear()
		{
			count = 0;
		}
	}
}
