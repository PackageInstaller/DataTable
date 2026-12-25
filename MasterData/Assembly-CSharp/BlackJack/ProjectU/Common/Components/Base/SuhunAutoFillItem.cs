using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class SuhunAutoFillItem : IEquatable<SuhunAutoFillItem>, IComparable<SuhunAutoFillItem>
{
	[CompilerGenerated]
	private SoulItemInfo _0024qib;

	[CompilerGenerated]
	private int _0024Qib;

	[CompilerGenerated]
	private List<PropertiesId> _0024rib;

	[CompilerGenerated]
	private int _0024Rib;

	public SoulItemInfo SoulItem
	{
		[CompilerGenerated]
		get
		{
			return _0024qib;
		}
		[CompilerGenerated]
		private set
		{
			_0024qib = value;
		}
	}

	public int MatchPropertyCount
	{
		[CompilerGenerated]
		get
		{
			return _0024Qib;
		}
		[CompilerGenerated]
		private set
		{
			_0024Qib = value;
		}
	}

	public List<PropertiesId> Properties
	{
		[CompilerGenerated]
		get
		{
			return _0024rib;
		}
		[CompilerGenerated]
		private set
		{
			_0024rib = value;
		}
	}

	public int Priority
	{
		[CompilerGenerated]
		get
		{
			return _0024Rib;
		}
		[CompilerGenerated]
		set
		{
			_0024Rib = value;
		}
	}

	public SuhunAutoFillItem(SoulItemInfo p1, int p2)
	{
		SoulItem = p1;
		MatchPropertyCount = p2;
		Properties = new List<PropertiesId>();
		foreach (CommonPropertyInfo advanceProperty in p1.AdvanceProperties)
		{
			Properties.Add(advanceProperty.Id);
		}
	}

	public void _0024ZMB(int p1)
	{
		Priority = p1;
	}

	public int CompareTo(SuhunAutoFillItem p1)
	{
		if (this == p1)
		{
			return 0;
		}
		if (p1 == null)
		{
			return 1;
		}
		return Priority.CompareTo(p1.Priority);
	}

	public bool Equals(SuhunAutoFillItem p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (this == p1)
		{
			return true;
		}
		if (object.Equals(SoulItem, p1.SoulItem) && MatchPropertyCount == p1.MatchPropertyCount)
		{
			return Priority == p1.Priority;
		}
		return false;
	}

	public override bool Equals(object p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (this == p1)
		{
			return true;
		}
		if (p1.GetType() != GetType())
		{
			return false;
		}
		return Equals((SuhunAutoFillItem)p1);
	}

	public override int GetHashCode()
	{
		return (((((SoulItem != null) ? SoulItem.GetHashCode() : 0) * 397) ^ MatchPropertyCount) * 397) ^ Priority;
	}
}
