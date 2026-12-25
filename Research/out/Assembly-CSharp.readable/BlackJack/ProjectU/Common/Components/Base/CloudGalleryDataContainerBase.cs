using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class CloudGalleryDataContainerBase : ICloudGalleryDataContainerBase
{
	private CloudGalleryDataSectionBase _0024nsb;

	public virtual void _0024fFD(CloudGalleryDataSectionBase p1)
	{
		_0024nsb = p1;
	}

	public void _0024txe(int p1)
	{
		CloudGalleryEntryInfo cloudGalleryEntryInfo = _0024bTc(p1);
		if (cloudGalleryEntryInfo == null)
		{
			cloudGalleryEntryInfo = new CloudGalleryEntryInfo(p1);
			_0024nsb.m_entryInfoDict.Add(p1, cloudGalleryEntryInfo);
			_0024nsb._0024wHd();
		}
	}

	public void _0024Txe(int p1)
	{
		if (_0024bTc(p1) != null)
		{
			_0024nsb.m_entryInfoDict.Remove(p1);
			_0024nsb._0024wHd();
		}
	}

	public void _0024uxe(int p1)
	{
		CloudGalleryEntryInfo cloudGalleryEntryInfo = _0024bTc(p1);
		if (cloudGalleryEntryInfo != null)
		{
			cloudGalleryEntryInfo.DifficultyId = 0;
			cloudGalleryEntryInfo.LevelInfoList.Clear();
			_0024nsb._0024wHd();
		}
	}

	public void _0024Uxe(int p1, int p2, List<CloudGalleryLevelInfo> p3)
	{
		CloudGalleryEntryInfo cloudGalleryEntryInfo = _0024bTc(p1);
		if (cloudGalleryEntryInfo != null)
		{
			cloudGalleryEntryInfo.DifficultyId = p2;
			cloudGalleryEntryInfo.LevelInfoList.Clear();
			if (p3 != null)
			{
				cloudGalleryEntryInfo.LevelInfoList.AddRange(p3);
			}
			_0024nsb._0024wHd();
		}
	}

	public IEnumerable<CloudGalleryLevelInfo> _0024vxe(int p1)
	{
		CloudGalleryEntryInfo cloudGalleryEntryInfo = _0024bTc(p1);
		if (cloudGalleryEntryInfo == null)
		{
			yield break;
		}
		foreach (CloudGalleryLevelInfo levelInfo in cloudGalleryEntryInfo.LevelInfoList)
		{
			yield return levelInfo;
		}
	}

	public CloudGalleryLevelInfo _0024Vxe(int p1, int p2)
	{
		return _0024bTc(p1)?.LevelInfoList.Find((CloudGalleryLevelInfo cloudGalleryLevelInfo) => cloudGalleryLevelInfo.LevelId == p2);
	}

	public void _0024wxe(int p1, CloudGalleryLevelInfo p2)
	{
		CloudGalleryEntryInfo cloudGalleryEntryInfo = _0024bTc(p1);
		if (cloudGalleryEntryInfo != null)
		{
			CloudGalleryLevelInfo cloudGalleryLevelInfo = cloudGalleryEntryInfo.LevelInfoList.Find((CloudGalleryLevelInfo cloudGalleryLevelInfo2) => cloudGalleryLevelInfo2.LevelId == p2.LevelId);
			if (cloudGalleryLevelInfo != null)
			{
				int index = cloudGalleryEntryInfo.LevelInfoList.IndexOf(cloudGalleryLevelInfo);
				cloudGalleryEntryInfo.LevelInfoList.set_Item(index, p2);
				_0024nsb._0024wHd();
			}
		}
	}

	public void _0024Wxe(int p1, int p2)
	{
		CloudGalleryEntryInfo cloudGalleryEntryInfo = _0024bTc(p1);
		if (cloudGalleryEntryInfo != null && !cloudGalleryEntryInfo.CompletedDifficultyIdList.Contains(p2))
		{
			cloudGalleryEntryInfo.CompletedDifficultyIdList.Add(p2);
			_0024nsb._0024wHd();
		}
	}

	public int _0024xxe(int p1)
	{
		return _0024bTc(p1)?.DifficultyId ?? 0;
	}

	public IEnumerable<int> _0024Xxe(int p1)
	{
		CloudGalleryEntryInfo cloudGalleryEntryInfo = _0024bTc(p1);
		if (cloudGalleryEntryInfo == null)
		{
			yield break;
		}
		foreach (int completedDifficultyId in cloudGalleryEntryInfo.CompletedDifficultyIdList)
		{
			yield return completedDifficultyId;
		}
	}

	public int _0024yxe(int p1)
	{
		return _0024bTc(p1)?.ClaimedTopScoreRewardId ?? 0;
	}

	public void _0024Yxe(int p1, int p2)
	{
		CloudGalleryEntryInfo cloudGalleryEntryInfo = _0024bTc(p1);
		if (cloudGalleryEntryInfo != null)
		{
			cloudGalleryEntryInfo.ClaimedTopScoreRewardId = p2;
			_0024nsb._0024wHd();
		}
	}

	public int _0024zxe(int p1)
	{
		return _0024bTc(p1)?.TotalScore ?? 0;
	}

	public void _0024Zxe(int p1, int p2)
	{
		CloudGalleryEntryInfo cloudGalleryEntryInfo = _0024bTc(p1);
		if (cloudGalleryEntryInfo != null)
		{
			cloudGalleryEntryInfo.TotalScore += p2;
			_0024nsb._0024wHd();
		}
	}

	protected CloudGalleryEntryInfo _0024bTc(int p1)
	{
		_0024nsb.m_entryInfoDict.TryGetValue(p1, out var value);
		return value;
	}
}
