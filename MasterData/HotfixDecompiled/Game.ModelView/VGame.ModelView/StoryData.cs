namespace VGame.ModelView
{
	public class StoryData
	{
		public int storyID;

		public List<StoryDialogueNode> storyDialogueDatas = new List<StoryDialogueNode>();

		public bool AddData(StoryDialogueNode data)
		{
			switch (0)
			{
			default:
			{
				List<StoryDialogueNode>.Enumerator enumerator = storyDialogueDatas.GetEnumerator();
				try
				{
					StoryDialogueNode current = default;
					while (true)
					{
						IL_009c:
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 2:
								UnityEngine.Debug.LogError((ZString.Format((string)("AddData:DialogueNode {0} already exists"), (current.dialogueID))));
								return (byte)(0) != 0;
							case 0:
								if (enumerator.MoveNext())
								{
									num = 1;
									continue;
								}
								goto end_IL_002e;
							}
							current = enumerator.Current;
							if (current.dialogueID == data.dialogueID)
							{
								num = 2;
								continue;
							}
							goto IL_009c;
							continue;
							end_IL_002e:
							break;
						}
						break;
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
				switch (0)
				{
				default:
					storyDialogueDatas.Add(data);
					return (byte)(1) != 0;
				}
			}
			}
		}

		public bool RemoveData(StoryDialogueNode data)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = (storyDialogueDatas.Contains(data) ? 2 : 1);
					break;
				case 2:
					storyDialogueDatas.Remove(data);
					return (byte)(1) != 0;
				case 1:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}
	}
}
