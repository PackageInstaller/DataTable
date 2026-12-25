namespace BlackJack.ProjectU.UI;

public class SixXuanXuCompletionInfo
{
	public int CompletedCount;

	public int TotalCount;

	public float Percent
	{
		get
		{
			if (TotalCount <= 0)
			{
				return 0f;
			}
			return (float)CompletedCount / (float)TotalCount;
		}
	}
}
