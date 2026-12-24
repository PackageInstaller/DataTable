namespace VGame.ModelView
{
	public class StoryDialogueNode
	{
		public string nodeGuid;

		public int storyID;

		public int dialogueID;

		public List<RangeData> rangeDatas = new List<RangeData>();

		public void Selected()
		{
		}

		public List<StoryMetaData> GetAllData()
		{
			switch (0)
			{
			default:
			{
				List<StoryMetaData> list = new List<StoryMetaData>();
				List<RangeData>.Enumerator enumerator = rangeDatas.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 1;
						while (true)
						{
							switch (num)
							{
							case 1:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								return list;
							}
							break;
						}
						RangeData current = enumerator.Current;
						list.AddRange(current.storyMetaDatas);
					}
				}
				finally
				{
					switch (0)
					{
					default:
						((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						break;
					}
				}
			}
			}
		}
	}
}
