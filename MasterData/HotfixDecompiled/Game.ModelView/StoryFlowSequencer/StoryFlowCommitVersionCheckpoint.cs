namespace StoryFlowSequencer
{
	public sealed class StoryFlowCommitVersionCheckpoint
	{
		private const int UnconsumedVersion = -1;

		private int _lastVersion = -1;

		public bool TryBegin(int commitVersion)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (byte)(0) != 0;
				default:
					num = ((_lastVersion != commitVersion) ? 2 : 0);
					break;
				case 2:
					_lastVersion = commitVersion;
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
		}

		public void Reset()
		{
			_lastVersion = -1;
		}
	}
}
