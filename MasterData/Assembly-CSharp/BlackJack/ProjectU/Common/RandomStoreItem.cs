using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class RandomStoreItem
{
	[CompilerGenerated]
	private int _0024cOA;

	[CompilerGenerated]
	private bool _0024COA;

	private ConfigDataRandomStoreItemInfo _0024dOA;

	private ItemInfo _0024DOA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024cOA;
		}
		[CompilerGenerated]
		set
		{
			_0024cOA = value;
		}
	}

	public bool Bought
	{
		[CompilerGenerated]
		get
		{
			return _0024COA;
		}
		[CompilerGenerated]
		set
		{
			_0024COA = value;
		}
	}

	private ConfigDataRandomStoreItemInfo _0024Clb()
	{
		if (_0024dOA == null)
		{
			_0024dOA = ConfigDataLoader.Instance.GetConfigDataRandomStoreItemInfo(Id);
		}
		return _0024dOA;
	}

	public CurrencyType _0024dlb()
	{
		return _0024Clb().CurrencyType;
	}

	public int _0024Dlb()
	{
		return _0024Clb().Price;
	}

	public ItemInfo _0024elb()
	{
		if (_0024DOA == null)
		{
			_0024DOA = new ItemInfo();
			_0024DOA.ItemType = _0024dOA.ItemType;
			_0024DOA.ItemId = _0024dOA.ItemId;
			_0024DOA.Count = _0024dOA.Count;
		}
		return _0024DOA;
	}
}
