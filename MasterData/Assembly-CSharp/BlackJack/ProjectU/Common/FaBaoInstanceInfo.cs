using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class FaBaoInstanceInfo
{
	[CompilerGenerated]
	private int _0024DfA;

	[CompilerGenerated]
	private FaBaoLevelInfo _0024efA;

	[CompilerGenerated]
	private Dictionary<int, FaBaoSoulSlotInfo> _0024EfA;

	[CompilerGenerated]
	private int _0024ffA;

	[CompilerGenerated]
	private Dictionary<int, FaBaoEnchantSlotInfo> _0024FfA;

	private ConfigDataFaBaoInfo _0024gfA;

	public int FaBaoId
	{
		[CompilerGenerated]
		get
		{
			return _0024DfA;
		}
		[CompilerGenerated]
		set
		{
			_0024DfA = value;
		}
	}

	public string BtName => _0024a.DefaultBtName;

	public FaBaoLevelInfo CurLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024efA;
		}
		[CompilerGenerated]
		set
		{
			_0024efA = value;
		}
	}

	public Dictionary<int, FaBaoSoulSlotInfo> SoulSlotInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024EfA;
		}
		[CompilerGenerated]
		set
		{
			_0024EfA = value;
		}
	}

	public int Points
	{
		[CompilerGenerated]
		get
		{
			return _0024ffA;
		}
		[CompilerGenerated]
		set
		{
			_0024ffA = value;
		}
	}

	public Dictionary<int, FaBaoEnchantSlotInfo> EnchantSlotInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024FfA;
		}
		[CompilerGenerated]
		set
		{
			_0024FfA = value;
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
			if (_0024gfA == null)
			{
				_0024gfA = ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(FaBaoId);
			}
			return _0024gfA;
		}
	}

	public FaBaoInstanceInfo()
	{
		_0024aHb();
	}

	public FaBaoInstanceInfo(int _1)
	{
		_0024aHb();
		FaBaoId = _1;
	}

	private void _0024aHb()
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

	public bool _0024bHb()
	{
		return !_0024a.IsDevType();
	}
}
