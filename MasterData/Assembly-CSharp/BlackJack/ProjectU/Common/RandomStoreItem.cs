using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class RandomStoreItem
{
	[CompilerGenerated]
	private int _0024joA;

	[CompilerGenerated]
	private bool _0024JoA;

	private ConfigDataRandomStoreItemInfo _0024koA;

	private ItemInfo _0024KoA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024joA;
		}
		[CompilerGenerated]
		set
		{
			_0024joA = value;
		}
	}

	public bool Bought
	{
		[CompilerGenerated]
		get
		{
			return _0024JoA;
		}
		[CompilerGenerated]
		set
		{
			_0024JoA = value;
		}
	}

	private ConfigDataRandomStoreItemInfo _0024Wkb()
	{
		if (_0024koA == null)
		{
			_0024koA = ConfigDataLoader.Instance.GetConfigDataRandomStoreItemInfo(Id);
		}
		return _0024koA;
	}

	public CurrencyType _0024xkb()
	{
		return _0024Wkb().CurrencyType;
	}

	public int _0024Xkb()
	{
		return _0024Wkb().Price;
	}

	public ItemInfo _0024ykb()
	{
		if (_0024KoA == null)
		{
			_0024KoA = new ItemInfo();
			_0024KoA.ItemType = _0024koA.ItemType;
			_0024KoA.ItemId = _0024koA.ItemId;
			_0024KoA.Count = _0024koA.Count;
		}
		return _0024KoA;
	}
}
