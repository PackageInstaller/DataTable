using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class ShareBookDataContainerBase : IShareBookDataContainerBase
{
	private ShareBookDataSectionBase _0024Ftb;

	public virtual void _0024eiE(ShareBookDataSectionBase p1)
	{
		_0024Ftb = p1;
	}

	public void _0024aiE(int p1, bool p2, List<int> p3)
	{
		if (p2)
		{
			_0024Ftb.m_unLockPictureAlbumFlag.SetABit(p1);
		}
		if (p3 != null && p3.Count > 0)
		{
			if (!_0024Ftb.m_pictureAlbumInfos.TryGetValue(p1, out var value))
			{
				value = new ShareBookPictureAlbumInfo();
				_0024Ftb.m_pictureAlbumInfos.set_Item(p1, value);
			}
			foreach (int item in p3)
			{
				if (!value.UnlockedActivitys.ContainsKey(item))
				{
					value.UnlockedActivitys.set_Item(item, false);
				}
			}
		}
		_0024Ftb._0024wHd();
	}

	public void _0024AiE()
	{
		_0024Ftb.m_unLockPictureAlbumFlag.Clear();
		_0024Ftb.m_pictureAlbumInfos.Clear();
		_0024Ftb._0024wHd();
	}

	public bool _0024biE(int p1)
	{
		if (_0024Ftb.m_unLockPictureAlbumFlag.IsBitSet(p1))
		{
			return true;
		}
		if (_0024Ftb.m_pictureAlbumInfos.ContainsKey(p1))
		{
			return true;
		}
		return false;
	}

	public IEnumerable<int> _0024BiE()
	{
		List<int> list = new List<int>();
		foreach (int allBitSet in _0024Ftb.m_unLockPictureAlbumFlag.GetAllBitSets())
		{
			if (!list.Contains(allBitSet))
			{
				list.Add(allBitSet);
			}
		}
		foreach (KeyValuePair<int, ShareBookPictureAlbumInfo> pictureAlbumInfo in _0024Ftb.m_pictureAlbumInfos)
		{
			if (!list.Contains(pictureAlbumInfo.Key))
			{
				list.Add(pictureAlbumInfo.Key);
			}
		}
		return list;
	}

	public void _0024ciE(int p1)
	{
		if (_0024Ftb.m_unLockPictureAlbumFlag.IsBitSet(p1))
		{
			_0024Ftb.m_sharedPictureAlbumFlag.SetABit(p1);
		}
		if (_0024Ftb.m_pictureAlbumInfos.TryGetValue(p1, out var value))
		{
			foreach (int item in new List<int>(value.UnlockedActivitys.Keys))
			{
				value.UnlockedActivitys.set_Item(item, true);
			}
		}
		_0024Ftb._0024wHd();
	}

	public void _0024CiE()
	{
		_0024Ftb.m_sharedPictureAlbumFlag.Clear();
		foreach (KeyValuePair<int, ShareBookPictureAlbumInfo> pictureAlbumInfo in _0024Ftb.m_pictureAlbumInfos)
		{
			ShareBookPictureAlbumInfo value = pictureAlbumInfo.Value;
			foreach (KeyValuePair<int, bool> unlockedActivity in value.UnlockedActivitys)
			{
				value.UnlockedActivitys.set_Item(unlockedActivity.Key, false);
			}
		}
		_0024Ftb._0024wHd();
	}

	public int _0024diE(int p1, out int p2)
	{
		p2 = 0;
		int num = 0;
		if (_0024Ftb.m_unLockPictureAlbumFlag.IsBitSet(p1))
		{
			if (!_0024Ftb.m_sharedPictureAlbumFlag.IsBitSet(p1))
			{
				num++;
			}
			else
			{
				p2++;
			}
		}
		if (_0024Ftb.m_pictureAlbumInfos.TryGetValue(p1, out var value))
		{
			foreach (KeyValuePair<int, bool> unlockedActivity in value.UnlockedActivitys)
			{
				if (!value.UnlockedActivitys.get_Item(unlockedActivity.Key))
				{
					num++;
				}
				else
				{
					p2++;
				}
			}
		}
		return num;
	}

	public IEnumerable<int> _0024DiE()
	{
		IEnumerable<int> enumerable = _0024BiE();
		foreach (int item in enumerable)
		{
			if (_0024diE(item, out var p) == 0 || p > 0)
			{
				yield return item;
			}
		}
	}
}
