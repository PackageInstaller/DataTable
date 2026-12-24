namespace VGame.Battle.API.Progress
{
	public sealed class ProgressSegment
	{
		public readonly string Name;

		public ProgressSegment(string name)
		{
			int num = 2;
			ProgressSegment progressSegment3 = default;
			ProgressSegment progressSegment = default;
			object name2 = default;
			while (true)
			{
				ProgressSegment progressSegment2;
				string text;
				switch (num)
				{
				case 3:
					progressSegment2 = progressSegment3;
					text = name;
					goto IL_0055;
				case 1:
					progressSegment2 = progressSegment3;
					text = "(unnamed)";
					goto IL_0055;
				case 0:
					{
						progressSegment.Name = (string)name2;
						return;
					}
					IL_0055:
					name2 = text;
					progressSegment = progressSegment2;
					num = 0;
					continue;
				}
				base..ctor();
				if (!string.IsNullOrEmpty(name))
				{
					progressSegment3 = this;
					num = 3;
				}
				else
				{
					progressSegment3 = this;
					num = 1;
				}
			}
		}

		public override string ToString()
		{
			return Name;
		}
	}
}
