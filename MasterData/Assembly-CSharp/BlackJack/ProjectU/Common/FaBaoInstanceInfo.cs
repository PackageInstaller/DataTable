using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class FaBaoInstanceInfo
{
	[CompilerGenerated]
	private int _0024GfA;

	[CompilerGenerated]
	private FaBaoLevelInfo _0024hfA;

	[CompilerGenerated]
	private Dictionary<int, FaBaoSoulSlotInfo> _0024HfA;

	[CompilerGenerated]
	private int _0024ifA;

	[CompilerGenerated]
	private Dictionary<int, FaBaoEnchantSlotInfo> _0024IfA;

	private ConfigDataFaBaoInfo _0024jfA;

	public int FaBaoId
	{
		[CompilerGenerated]
		get
		{
			return _0024GfA;
		}
		[CompilerGenerated]
		set
		{
			_0024GfA = value;
		}
	}

	public string BtName => _0024a.DefaultBtName;

	public FaBaoLevelInfo CurLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024hfA;
		}
		[CompilerGenerated]
		set
		{
			_0024hfA = value;
		}
	}

	public Dictionary<int, FaBaoSoulSlotInfo> SoulSlotInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024HfA;
		}
		[CompilerGenerated]
		set
		{
			_0024HfA = value;
		}
	}

	public int Points
	{
		[CompilerGenerated]
		get
		{
			return _0024ifA;
		}
		[CompilerGenerated]
		set
		{
			_0024ifA = value;
		}
	}

	public Dictionary<int, FaBaoEnchantSlotInfo> EnchantSlotInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024IfA;
		}
		[CompilerGenerated]
		set
		{
			_0024IfA = value;
		}
	}

	public IEnumerable<int> SkillIds
	{
		get
		{
			if (CurLevel != null)
			{
				ConfigDataFaBaoLevelInfo levelInfo = _0024a.GetLevelInfo(CurLevel.Level);
				if (levelInfo != null)
				{
					return levelInfo.ActiveSkillIds;
				}
			}
			return Enumerable.Empty<int>();
		}
	}

	private ConfigDataFaBaoInfo _0024a
	{
		get
		{
			if (_0024jfA == null)
			{
				_0024jfA = ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(FaBaoId);
			}
			return _0024jfA;
		}
	}

	public FaBaoInstanceInfo()
	{
		_0024CHb();
	}

	public FaBaoInstanceInfo(int _1)
	{
		_0024CHb();
		FaBaoId = _1;
	}

	private void _0024CHb()
	{
		SoulSlotInfos = new Dictionary<int, FaBaoSoulSlotInfo>();
		EnchantSlotInfos = new Dictionary<int, FaBaoEnchantSlotInfo>();
	}

	public override bool Equals(object _1)
	{
		if (!(_1 is FaBaoInstanceInfo faBaoInstanceInfo))
		{
			return false;
		}
		if (FaBaoId != faBaoInstanceInfo.FaBaoId)
		{
			return false;
		}
		if (Points != faBaoInstanceInfo.Points)
		{
			return false;
		}
		if (CurLevel == null || faBaoInstanceInfo.CurLevel == null)
		{
			return false;
		}
		if (!CurLevel.Equals(faBaoInstanceInfo.CurLevel))
		{
			return false;
		}
		if (SoulSlotInfos == null)
		{
			if (faBaoInstanceInfo.SoulSlotInfos != null && faBaoInstanceInfo.SoulSlotInfos.Count > 0)
			{
				return false;
			}
		}
		else if (!SoulSlotInfos.DictionaryEquals(faBaoInstanceInfo.SoulSlotInfos))
		{
			return false;
		}
		if (EnchantSlotInfos == null)
		{
			if (faBaoInstanceInfo.EnchantSlotInfos != null && faBaoInstanceInfo.EnchantSlotInfos.Count > 0)
			{
				return false;
			}
		}
		else if (!EnchantSlotInfos.DictionaryEquals(faBaoInstanceInfo.EnchantSlotInfos))
		{
			return false;
		}
		return true;
	}

	public override int GetHashCode()
	{
		return FaBaoId.GetHashCode();
	}

	public bool _0024DHb()
	{
		return !_0024a.IsDevType();
	}
}
