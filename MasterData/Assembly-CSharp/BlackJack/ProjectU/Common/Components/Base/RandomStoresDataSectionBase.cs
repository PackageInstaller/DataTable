using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class RandomStoresDataSectionBase : DataSection
{
	private readonly List<RandomStore> _0024pTb = new List<RandomStore>();

	public override DataSectionId _0024YqD()
	{
		return DataSectionId.DataSectionId_FixedStore;
	}

	public override void ClearInitedData()
	{
		_0024pTb.Clear();
	}

	public IEnumerable<RandomStore> _0024CWc()
	{
		return _0024pTb;
	}

	public void _0024dWc(RandomStore p1)
	{
		if (!_0024pTb.Contains(p1))
		{
			_0024pTb.Add(p1);
		}
	}

	public void _0024DWc(RandomStore p1)
	{
		if (!_0024pTb.Contains(p1))
		{
			_0024pTb.Add(p1);
			_0024wHd();
		}
	}

	public void _0024eWc(RandomStore p1, IEnumerable<RandomStoreItem> p2)
	{
		p1.Items.AddRange(p2);
		_0024wHd();
	}

	public void _0024EWc(RandomStore p1)
	{
		p1.Items.Clear();
		_0024wHd();
	}

	public RandomStore _0024fWc(int p1)
	{
		return _0024pTb.Find((RandomStore randomStore) => randomStore.Id == p1);
	}

	public void _0024FWc(int p1)
	{
		_0024pTb.RemoveAll((RandomStore randomStore) => randomStore.Id == p1);
		_0024wHd();
	}

	public void _0024gWc(RandomStoreItem p1)
	{
		p1.Bought = true;
		_0024wHd();
	}

	public void _0024GWc()
	{
		_0024wHd();
	}

	private void _0024hWc()
	{
		_0024wHd();
	}
}
