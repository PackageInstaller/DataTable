using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class RandomStoresDataSectionBase : DataSection
{
	private readonly List<RandomStore> _0024Stb = new List<RandomStore>();

	public override DataSectionId _0024WpD()
	{
		return DataSectionId.DataSectionId_FixedStore;
	}

	public override void ClearInitedData()
	{
		_0024Stb.Clear();
	}

	public IEnumerable<RandomStore> _0024HVc()
	{
		return _0024Stb;
	}

	public void _0024iVc(RandomStore _1)
	{
		if (!_0024Stb.Contains(_1))
		{
			_0024Stb.Add(_1);
		}
	}

	public void _0024IVc(RandomStore _1)
	{
		if (!_0024Stb.Contains(_1))
		{
			_0024Stb.Add(_1);
			_0024uGd();
		}
	}

	public void _0024jVc(RandomStore _1, IEnumerable<RandomStoreItem> _1)
	{
		_1.Items.AddRange(_1);
		_0024uGd();
	}

	public void _0024JVc(RandomStore _1)
	{
		_1.Items.Clear();
		_0024uGd();
	}

	public RandomStore _0024kVc(int _1)
	{
		return _0024Stb.Find((RandomStore randomStore) => randomStore.Id == _1);
	}

	public void _0024KVc(int _1)
	{
		_0024Stb.RemoveAll((RandomStore randomStore) => randomStore.Id == _1);
		_0024uGd();
	}

	public void _0024lVc(RandomStoreItem _1)
	{
		_1.Bought = true;
		_0024uGd();
	}

	public void _0024LVc()
	{
		_0024uGd();
	}

	private void _0024mVc()
	{
		_0024uGd();
	}
}
