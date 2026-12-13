using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class CloudGalleryDataContainerBase : ICloudGalleryDataContainerBase
{
	private CloudGalleryDataSectionBase _0024uOb;

	public virtual void _0024FZd(CloudGalleryDataSectionBase _1)
	{
		_0024uOb = _1;
	}

	public void _0024kPe(int _1)
	{
		CloudGalleryEntryInfo cloudGalleryEntryInfo = _0024pOc(_1);
		if (cloudGalleryEntryInfo == null)
		{
			cloudGalleryEntryInfo = new CloudGalleryEntryInfo(_1);
			_0024uOb.m_entryInfoDict.Add(_1, cloudGalleryEntryInfo);
			_0024uOb._0024scd();
		}
	}

	public void _0024KPe(int _1)
	{
		if (_0024pOc(_1) != null)
		{
			_0024uOb.m_entryInfoDict.Remove(_1);
			_0024uOb._0024scd();
		}
	}

	public void _0024lPe(int _1)
	{
		CloudGalleryEntryInfo cloudGalleryEntryInfo = _0024pOc(_1);
		if (cloudGalleryEntryInfo != null)
		{
			cloudGalleryEntryInfo.DifficultyId = 0;
			cloudGalleryEntryInfo.LevelInfoList.Clear();
			_0024uOb._0024scd();
		}
	}

	public void _0024LPe(int _1, int _1, List<CloudGalleryLevelInfo> _1)
	{
		CloudGalleryEntryInfo cloudGalleryEntryInfo = _0024pOc(_1);
		if (cloudGalleryEntryInfo != null)
		{
			cloudGalleryEntryInfo.DifficultyId = _1;
			cloudGalleryEntryInfo.LevelInfoList.Clear();
			if (_1 != null)
			{
				cloudGalleryEntryInfo.LevelInfoList.AddRange(_1);
			}
			_0024uOb._0024scd();
		}
	}

	public IEnumerable<CloudGalleryLevelInfo> _0024mPe(int _1)
	{
		CloudGalleryEntryInfo cloudGalleryEntryInfo = _0024pOc(_1);
		if (cloudGalleryEntryInfo == null)
		{
			yield break;
		}
		foreach (CloudGalleryLevelInfo levelInfo in cloudGalleryEntryInfo.LevelInfoList)
		{
			yield return levelInfo;
		}
	}

	public CloudGalleryLevelInfo _0024MPe(int _1, int _1)
	{
		return _0024pOc(_1)?.LevelInfoList.Find((CloudGalleryLevelInfo cloudGalleryLevelInfo) => cloudGalleryLevelInfo.LevelId == _1);
	}

	public void _0024nPe(int _1, CloudGalleryLevelInfo _1)
	{
		CloudGalleryEntryInfo cloudGalleryEntryInfo = _0024pOc(_1);
		if (cloudGalleryEntryInfo != null)
		{
			CloudGalleryLevelInfo cloudGalleryLevelInfo = cloudGalleryEntryInfo.LevelInfoList.Find((CloudGalleryLevelInfo cloudGalleryLevelInfo2) => cloudGalleryLevelInfo2.LevelId == _1.LevelId);
			if (cloudGalleryLevelInfo != null)
			{
				int index = cloudGalleryEntryInfo.LevelInfoList.IndexOf(cloudGalleryLevelInfo);
				cloudGalleryEntryInfo.LevelInfoList.set_Item(index, _1);
				_0024uOb._0024scd();
			}
		}
	}

	public void _0024NPe(int _1, int _1)
	{
		CloudGalleryEntryInfo cloudGalleryEntryInfo = _0024pOc(_1);
		if (cloudGalleryEntryInfo != null && !cloudGalleryEntryInfo.CompletedDifficultyIdList.Contains(_1))
		{
			cloudGalleryEntryInfo.CompletedDifficultyIdList.Add(_1);
			_0024uOb._0024scd();
		}
	}

	public int _0024oPe(int _1)
	{
		return _0024pOc(_1)?.DifficultyId ?? 0;
	}

	public IEnumerable<int> _0024OPe(int _1)
	{
		CloudGalleryEntryInfo cloudGalleryEntryInfo = _0024pOc(_1);
		if (cloudGalleryEntryInfo == null)
		{
			yield break;
		}
		foreach (int completedDifficultyId in cloudGalleryEntryInfo.CompletedDifficultyIdList)
		{
			yield return completedDifficultyId;
		}
	}

	public int _0024pPe(int _1)
	{
		return _0024pOc(_1)?.ClaimedTopScoreRewardId ?? 0;
	}

	public void _0024PPe(int _1, int _1)
	{
		CloudGalleryEntryInfo cloudGalleryEntryInfo = _0024pOc(_1);
		if (cloudGalleryEntryInfo != null)
		{
			cloudGalleryEntryInfo.ClaimedTopScoreRewardId = _1;
			_0024uOb._0024scd();
		}
	}

	public int _0024qPe(int _1)
	{
		return _0024pOc(_1)?.TotalScore ?? 0;
	}

	public void _0024QPe(int _1, int _1)
	{
		CloudGalleryEntryInfo cloudGalleryEntryInfo = _0024pOc(_1);
		if (cloudGalleryEntryInfo != null)
		{
			cloudGalleryEntryInfo.TotalScore += _1;
			_0024uOb._0024scd();
		}
	}

	protected CloudGalleryEntryInfo _0024pOc(int _1)
	{
		_0024uOb.m_entryInfoDict.TryGetValue(_1, out var value);
		return value;
	}
}
