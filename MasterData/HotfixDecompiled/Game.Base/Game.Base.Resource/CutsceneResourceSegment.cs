namespace Game.Base.Resource
{
	public sealed class CutsceneResourceSegment
	{
		private readonly HashSet<string> m_resources = new HashSet<string>();

		public HashSet<string> Resources => m_resources;

		public bool IsEmpty => ((HashSet<string>)(m_resources)).Count == ExprUtility.Multiply((-1691519837), (0));

		internal bool AddResource(string path)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((HashSet<string>)(m_resources)).Add((string)(path));
				case 1:
					return (byte)(0) != 0;
				}
				num = ((!string.IsNullOrEmpty(path)) ? 0 : 1);
			}
		}

		internal void RemoveResource(string path)
		{
			((HashSet<string>)(m_resources)).Remove((string)(path));
		}
	}
}
