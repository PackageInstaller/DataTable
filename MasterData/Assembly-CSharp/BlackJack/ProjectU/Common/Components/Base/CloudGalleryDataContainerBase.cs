using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class CloudGalleryDataContainerBase : ICloudGalleryDataContainerBase
{
	private CloudGalleryDataSectionBase _0024QRb;

	public virtual void _0024dED(CloudGalleryDataSectionBase _1)
	{
		_0024QRb = _1;
	}

	public void _0024ewe(int _1)
	{
		CloudGalleryEntryInfo cloudGalleryEntryInfo = _0024hSc(_1);
		if (cloudGalleryEntryInfo == null)
		{
			cloudGalleryEntryInfo = new CloudGalleryEntryInfo(_1);
			_0024QRb.m_entryInfoDict.Add(_1, cloudGalleryEntryInfo);
			_0024QRb._0024uGd();
		}
	}

	public void _0024Ewe(int _1)
	{
		if (_0024hSc(_1) != null)
		{
			_0024QRb.m_entryInfoDict.Remove(_1);
			_0024QRb._0024uGd();
		}
	}

	public void _0024fwe(int _1)
	{
		CloudGalleryEntryInfo cloudGalleryEntryInfo = _0024hSc(_1);
		if (cloudGalleryEntryInfo != null)
		{
			cloudGalleryEntryInfo.DifficultyId = 0;
			cloudGalleryEntryInfo.LevelInfoList.Clear();
			_0024QRb._0024uGd();
		}
	}

	public void _0024Fwe(int _1, int _1, List<CloudGalleryLevelInfo> _1)
	{
		CloudGalleryEntryInfo cloudGalleryEntryInfo = _0024hSc(_1);
		if (cloudGalleryEntryInfo != null)
		{
			cloudGalleryEntryInfo.DifficultyId = _1;
			cloudGalleryEntryInfo.LevelInfoList.Clear();
			if (_1 != null)
			{
				cloudGalleryEntryInfo.LevelInfoList.AddRange(_1);
			}
			_0024QRb._0024uGd();
		}
	}

	public IEnumerable<CloudGalleryLevelInfo> _0024gwe(int _1)
	{
		CloudGalleryEntryInfo cloudGalleryEntryInfo = _0024hSc(_1);
		if (cloudGalleryEntryInfo == null)
		{
			yield break;
		}
		foreach (CloudGalleryLevelInfo levelInfo in cloudGalleryEntryInfo.LevelInfoList)
		{
			yield return levelInfo;
		}
	}

	public CloudGalleryLevelInfo _0024Gwe(int _1, int _1)
	{
		return _0024hSc(_1)?.LevelInfoList.Find((CloudGalleryLevelInfo cloudGalleryLevelInfo) => cloudGalleryLevelInfo.LevelId == _1);
	}

	public void _0024hwe(int _1, CloudGalleryLevelInfo _1)
	{
		CloudGalleryEntryInfo cloudGalleryEntryInfo = _0024hSc(_1);
		if (cloudGalleryEntryInfo != null)
		{
			CloudGalleryLevelInfo cloudGalleryLevelInfo = cloudGalleryEntryInfo.LevelInfoList.Find((CloudGalleryLevelInfo cloudGalleryLevelInfo2) => cloudGalleryLevelInfo2.LevelId == _1.LevelId);
			if (cloudGalleryLevelInfo != null)
			{
				int index = cloudGalleryEntryInfo.LevelInfoList.IndexOf(cloudGalleryLevelInfo);
				cloudGalleryEntryInfo.LevelInfoList.set_Item(index, _1);
				_0024QRb._0024uGd();
			}
		}
	}

	public void _0024Hwe(int _1, int _1)
	{
		CloudGalleryEntryInfo cloudGalleryEntryInfo = _0024hSc(_1);
		if (cloudGalleryEntryInfo != null && !cloudGalleryEntryInfo.CompletedDifficultyIdList.Contains(_1))
		{
			cloudGalleryEntryInfo.CompletedDifficultyIdList.Add(_1);
			_0024QRb._0024uGd();
		}
	}

	public int _0024iwe(int _1)
	{
		return _0024hSc(_1)?.DifficultyId ?? 0;
	}

	public IEnumerable<int> _0024Iwe(int _1)
	{
		CloudGalleryEntryInfo cloudGalleryEntryInfo = _0024hSc(_1);
		if (cloudGalleryEntryInfo == null)
		{
			yield break;
		}
		foreach (int completedDifficultyId in cloudGalleryEntryInfo.CompletedDifficultyIdList)
		{
			yield return completedDifficultyId;
		}
	}

	public int _0024jwe(int _1)
	{
		return _0024hSc(_1)?.ClaimedTopScoreRewardId ?? 0;
	}

	public void _0024Jwe(int _1, int _1)
	{
		CloudGalleryEntryInfo cloudGalleryEntryInfo = _0024hSc(_1);
		if (cloudGalleryEntryInfo != null)
		{
			cloudGalleryEntryInfo.ClaimedTopScoreRewardId = _1;
			_0024QRb._0024uGd();
		}
	}

	public int _0024kwe(int _1)
	{
		return _0024hSc(_1)?.TotalScore ?? 0;
	}

	public void _0024Kwe(int _1, int _1)
	{
		CloudGalleryEntryInfo cloudGalleryEntryInfo = _0024hSc(_1);
		if (cloudGalleryEntryInfo != null)
		{
			cloudGalleryEntryInfo.TotalScore += _1;
			_0024QRb._0024uGd();
		}
	}

	protected CloudGalleryEntryInfo _0024hSc(int _1)
	{
		_0024QRb.m_entryInfoDict.TryGetValue(_1, out var value);
		return value;
	}
}
