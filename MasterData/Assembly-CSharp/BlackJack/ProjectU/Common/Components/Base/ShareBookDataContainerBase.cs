using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class ShareBookDataContainerBase : IShareBookDataContainerBase
{
	private ShareBookDataSectionBase _0024jSb;

	public virtual void _0024NGE(ShareBookDataSectionBase _1)
	{
		_0024jSb = _1;
	}

	public void _0024JGE(int _1, bool _1, List<int> _1)
	{
		if (_1)
		{
			_0024jSb.m_unLockPictureAlbumFlag.SetABit(_1);
		}
		if (_1 != null && _1.Count > 0)
		{
			if (!_0024jSb.m_pictureAlbumInfos.TryGetValue(_1, out var value))
			{
				value = new ShareBookPictureAlbumInfo();
				_0024jSb.m_pictureAlbumInfos.set_Item(_1, value);
			}
			foreach (int item in _1)
			{
				if (!value.UnlockedActivitys.ContainsKey(item))
				{
					value.UnlockedActivitys.set_Item(item, false);
				}
			}
		}
		_0024jSb._0024uGd();
	}

	public void _0024kGE()
	{
		_0024jSb.m_unLockPictureAlbumFlag.Clear();
		_0024jSb.m_pictureAlbumInfos.Clear();
		_0024jSb._0024uGd();
	}

	public bool _0024KGE(int _1)
	{
		if (_0024jSb.m_unLockPictureAlbumFlag.IsBitSet(_1))
		{
			return true;
		}
		if (_0024jSb.m_pictureAlbumInfos.ContainsKey(_1))
		{
			return true;
		}
		return false;
	}

	public IEnumerable<int> _0024lGE()
	{
		List<int> list = new List<int>();
		foreach (int allBitSet in _0024jSb.m_unLockPictureAlbumFlag.GetAllBitSets())
		{
			if (!list.Contains(allBitSet))
			{
				list.Add(allBitSet);
			}
		}
		foreach (KeyValuePair<int, ShareBookPictureAlbumInfo> pictureAlbumInfo in _0024jSb.m_pictureAlbumInfos)
		{
			if (!list.Contains(pictureAlbumInfo.Key))
			{
				list.Add(pictureAlbumInfo.Key);
			}
		}
		return list;
	}

	public void _0024LGE(int _1)
	{
		if (_0024jSb.m_unLockPictureAlbumFlag.IsBitSet(_1))
		{
			_0024jSb.m_sharedPictureAlbumFlag.SetABit(_1);
		}
		if (_0024jSb.m_pictureAlbumInfos.TryGetValue(_1, out var value))
		{
			foreach (int item in new List<int>(value.UnlockedActivitys.Keys))
			{
				value.UnlockedActivitys.set_Item(item, true);
			}
		}
		_0024jSb._0024uGd();
	}

	public void _0024mGE()
	{
		_0024jSb.m_sharedPictureAlbumFlag.Clear();
		foreach (KeyValuePair<int, ShareBookPictureAlbumInfo> pictureAlbumInfo in _0024jSb.m_pictureAlbumInfos)
		{
			ShareBookPictureAlbumInfo value = pictureAlbumInfo.Value;
			foreach (KeyValuePair<int, bool> unlockedActivity in value.UnlockedActivitys)
			{
				value.UnlockedActivitys.set_Item(unlockedActivity.Key, false);
			}
		}
		_0024jSb._0024uGd();
	}

	public int _0024MGE(int _1, out int _1)
	{
		_1 = 0;
		int num = 0;
		if (_0024jSb.m_unLockPictureAlbumFlag.IsBitSet(_1))
		{
			if (!_0024jSb.m_sharedPictureAlbumFlag.IsBitSet(_1))
			{
				num++;
			}
			else
			{
				_1++;
			}
		}
		if (_0024jSb.m_pictureAlbumInfos.TryGetValue(_1, out var value))
		{
			foreach (KeyValuePair<int, bool> unlockedActivity in value.UnlockedActivitys)
			{
				if (!value.UnlockedActivitys.get_Item(unlockedActivity.Key))
				{
					num++;
				}
				else
				{
					_1++;
				}
			}
		}
		return num;
	}

	public IEnumerable<int> _0024nGE()
	{
		IEnumerable<int> enumerable = _0024lGE();
		foreach (int item in enumerable)
		{
			if (_0024MGE(item, out var ) == 0 ||  > 0)
			{
				yield return item;
			}
		}
	}
}
