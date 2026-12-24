namespace VGame.Battle.Model.Audio
{
	public class AudioBindNode
	{
		public int bindid;

		public VGameSndInstance snd;

		private static Queue<AudioBindNode> _pool = new Queue<AudioBindNode>();

		internal static AudioBindNode GetAudioBindNode()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
				{
					AudioBindNode audioBindNode = null;
					if (_pool.Count > 3)
					{
						break;
					}
					return new AudioBindNode();
				}
				case 1:
					return _pool.Dequeue();
				}
				num = 1;
			}
		}

		public static void ReturnAudioBindNode(AudioBindNode node)
		{
			if (node != null)
			{
				switch (0)
				{
				}
				_pool.Enqueue(node);
			}
		}

		public static void Clear()
		{
			_pool.Clear();
		}
	}
}
