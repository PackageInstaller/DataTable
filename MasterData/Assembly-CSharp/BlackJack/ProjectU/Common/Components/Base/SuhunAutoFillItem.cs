using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class SuhunAutoFillItem : IEquatable<SuhunAutoFillItem>, IComparable<SuhunAutoFillItem>
{
	[CompilerGenerated]
	private SoulItemInfo _0024SHb;

	[CompilerGenerated]
	private int _0024tHb;

	[CompilerGenerated]
	private List<PropertiesId> _0024THb;

	[CompilerGenerated]
	private int _0024uHb;

	public SoulItemInfo SoulItem
	{
		[CompilerGenerated]
		get
		{
			return _0024SHb;
		}
		[CompilerGenerated]
		private set
		{
			_0024SHb = value;
		}
	}

	public int MatchPropertyCount
	{
		[CompilerGenerated]
		get
		{
			return _0024tHb;
		}
		[CompilerGenerated]
		private set
		{
			_0024tHb = value;
		}
	}

	public List<PropertiesId> Properties
	{
		[CompilerGenerated]
		get
		{
			return _0024THb;
		}
		[CompilerGenerated]
		private set
		{
			_0024THb = value;
		}
	}

	public int Priority
	{
		[CompilerGenerated]
		get
		{
			return _0024uHb;
		}
		[CompilerGenerated]
		set
		{
			_0024uHb = value;
		}
	}

	public SuhunAutoFillItem(SoulItemInfo _1, int _1)
	{
		SoulItem = _1;
		MatchPropertyCount = _1;
		Properties = new List<PropertiesId>();
		foreach (CommonPropertyInfo advanceProperty in _1.AdvanceProperties)
		{
			Properties.Add(advanceProperty.Id);
		}
	}

	public void _0024rmB(int _1)
	{
		Priority = _1;
	}

	public int CompareTo(SuhunAutoFillItem _1)
	{
		if (this == _1)
		{
			return 0;
		}
		if (_1 == null)
		{
			return 1;
		}
		return Priority.CompareTo(_1.Priority);
	}

	public bool Equals(SuhunAutoFillItem _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (this == _1)
		{
			return true;
		}
		if (object.Equals(SoulItem, _1.SoulItem) && MatchPropertyCount == _1.MatchPropertyCount)
		{
			return Priority == _1.Priority;
		}
		return false;
	}

	public override bool Equals(object _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (this == _1)
		{
			return true;
		}
		if (_1.GetType() != GetType())
		{
			return false;
		}
		return Equals((SuhunAutoFillItem)_1);
	}

	public override int GetHashCode()
	{
		return (((((SoulItem != null) ? SoulItem.GetHashCode() : 0) * 397) ^ MatchPropertyCount) * 397) ^ Priority;
	}
}
