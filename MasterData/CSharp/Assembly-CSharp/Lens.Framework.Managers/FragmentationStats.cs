namespace Lens.Framework.Managers;

public class FragmentationStats
{
	public int totalFreeArea;

	public int totalUsedArea;

	public int freeBlockCount;

	public int usedBlockCount;

	public int smallestFreeBlock = int.MaxValue;

	public int largestFreeBlock;

	public float FragmentationRatio
	{
		get
		{
			if (freeBlockCount <= 0)
			{
				return 0f;
			}
			return (float)freeBlockCount / (float)(freeBlockCount + usedBlockCount);
		}
	}

	public float AverageFreeBlockSize
	{
		get
		{
			if (freeBlockCount <= 0)
			{
				return 0f;
			}
			return (float)totalFreeArea / (float)freeBlockCount;
		}
	}

	public float SpaceUtilization => (float)totalUsedArea / (float)(totalUsedArea + totalFreeArea);

	public float WasteRatio
	{
		get
		{
			if (totalFreeArea <= 0)
			{
				return 0f;
			}
			return 1f - SpaceUtilization;
		}
	}
}
