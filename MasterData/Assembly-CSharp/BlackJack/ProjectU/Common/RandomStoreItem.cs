using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class RandomStoreItem
{
	[CompilerGenerated]
	private int _0024YnA;

	[CompilerGenerated]
	private bool _0024znA;

	private ConfigDataRandomStoreItemInfo _0024ZnA;

	private ItemInfo _0024aNA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024YnA;
		}
		[CompilerGenerated]
		set
		{
			_0024YnA = value;
		}
	}

	public bool Bought
	{
		[CompilerGenerated]
		get
		{
			return _0024znA;
		}
		[CompilerGenerated]
		set
		{
			_0024znA = value;
		}
	}

	private ConfigDataRandomStoreItemInfo _0024tkb()
	{
		if (_0024ZnA == null)
		{
			_0024ZnA = ConfigDataLoader.Instance.GetConfigDataRandomStoreItemInfo(Id);
		}
		return _0024ZnA;
	}

	public CurrencyType _0024Tkb()
	{
		return _0024tkb().CurrencyType;
	}

	public int _0024ukb()
	{
		return _0024tkb().Price;
	}

	public ItemInfo _0024Ukb()
	{
		if (_0024aNA == null)
		{
			_0024aNA = new ItemInfo();
			_0024aNA.ItemType = _0024ZnA.ItemType;
			_0024aNA.ItemId = _0024ZnA.ItemId;
			_0024aNA.Count = _0024ZnA.Count;
		}
		return _0024aNA;
	}
}
