namespace VirtualTexture.Clipmap;

public class ClipITModeResolver
{
	private int _autoAccumulatedCount;

	public bool Resolve(ClipConfigs configs, ClipPageTempDatas tempDatas, bool forceRebuild = false)
	{
		if (forceRebuild)
		{
			return true;
		}
		if (configs.ITUpdateMode != EClipITUpdateMode.Auto)
		{
			return configs.ITUpdateMode != EClipITUpdateMode.Incremental;
		}
		int num = tempDatas.AddPages.Length + tempDatas.ClearPages.Length + tempDatas.EvictPages.Length;
		_autoAccumulatedCount += num;
		bool num2 = configs.AutoRebuildFrameThreshold > 0 && num >= configs.AutoRebuildFrameThreshold;
		bool flag = configs.AutoRebuildAccumulatedThreshold > 0 && _autoAccumulatedCount >= configs.AutoRebuildAccumulatedThreshold;
		bool num3 = num2 | flag;
		if (num3)
		{
			_autoAccumulatedCount = 0;
		}
		return num3;
	}
}
