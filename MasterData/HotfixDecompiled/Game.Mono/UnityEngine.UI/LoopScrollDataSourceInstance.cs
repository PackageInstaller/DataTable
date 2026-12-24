namespace UnityEngine.UI
{
	public class LoopScrollDataSourceInstance : LoopScrollDataSource
	{
		public Action<Transform, int> scrollMoveEvent;

		public Action<Transform> releaseEvent;

		public void ProvideData(Transform transform, int idx)
		{
			int num = 1;
			Action<Transform, int> action = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 0:
					action(transform, idx);
					return;
				}
				Action<Transform, int> action2 = scrollMoveEvent;
				if (action2 == null)
				{
					action = action2;
					num = 2;
				}
				else
				{
					action = action2;
					num = 0;
				}
			}
		}

		public void ReleaseData(Transform transform)
		{
			int num = 2;
			Action<Transform> action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					action(transform);
					return;
				}
				Action<Transform> action2 = releaseEvent;
				if (action2 == null)
				{
					action = action2;
					num = 0;
				}
				else
				{
					action = action2;
					num = 1;
				}
			}
		}
	}
}
