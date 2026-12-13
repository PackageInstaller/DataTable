using System.Collections.Generic;

namespace BlackJack.ProjectU.Common.Components.Base;

public class RandomStoresDataSectionBase : DataSection
{
	private readonly List<RandomStore> _0024Vqb = new List<RandomStore>();

	public override DataSectionId _0024GkD()
	{
		return DataSectionId.DataSectionId_FixedStore;
	}

	public override void ClearInitedData()
	{
		_0024Vqb.Clear();
	}

	public IEnumerable<RandomStore> _0024Mrc()
	{
		return _0024Vqb;
	}

	public void _0024nrc(RandomStore _1)
	{
		if (!_0024Vqb.Contains(_1))
		{
			_0024Vqb.Add(_1);
		}
	}

	public void _0024Nrc(RandomStore _1)
	{
		if (!_0024Vqb.Contains(_1))
		{
			_0024Vqb.Add(_1);
			_0024scd();
		}
	}

	public void _0024orc(RandomStore _1, IEnumerable<RandomStoreItem> _1)
	{
		_1.Items.AddRange(_1);
		_0024scd();
	}

	public void _0024Orc(RandomStore _1)
	{
		_1.Items.Clear();
		_0024scd();
	}

	public RandomStore _0024prc(int _1)
	{
		return _0024Vqb.Find((RandomStore randomStore) => randomStore.Id == _1);
	}

	public void _0024Prc(int _1)
	{
		_0024Vqb.RemoveAll((RandomStore randomStore) => randomStore.Id == _1);
		_0024scd();
	}

	public void _0024qrc(RandomStoreItem _1)
	{
		_1.Bought = true;
		_0024scd();
	}

	public void _0024Qrc()
	{
		_0024scd();
	}

	private void _0024rrc()
	{
		_0024scd();
	}
}
