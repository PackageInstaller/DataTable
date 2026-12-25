using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class FaBaoInstanceInfo
{
	[CompilerGenerated]
	private int _0024YfA;

	[CompilerGenerated]
	private FaBaoLevelInfo _0024zfA;

	[CompilerGenerated]
	private Dictionary<int, FaBaoSoulSlotInfo> _0024ZfA;

	[CompilerGenerated]
	private int _0024aFA;

	[CompilerGenerated]
	private Dictionary<int, FaBaoEnchantSlotInfo> _0024AFA;

	private ConfigDataFaBaoInfo _0024bFA;

	public int FaBaoId
	{
		[CompilerGenerated]
		get
		{
			return _0024YfA;
		}
		[CompilerGenerated]
		set
		{
			_0024YfA = value;
		}
	}

	public string BtName => _0024a.DefaultBtName;

	public FaBaoLevelInfo CurLevel
	{
		[CompilerGenerated]
		get
		{
			return _0024zfA;
		}
		[CompilerGenerated]
		set
		{
			_0024zfA = value;
		}
	}

	public Dictionary<int, FaBaoSoulSlotInfo> SoulSlotInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024ZfA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZfA = value;
		}
	}

	public int Points
	{
		[CompilerGenerated]
		get
		{
			return _0024aFA;
		}
		[CompilerGenerated]
		set
		{
			_0024aFA = value;
		}
	}

	public Dictionary<int, FaBaoEnchantSlotInfo> EnchantSlotInfos
	{
		[CompilerGenerated]
		get
		{
			return _0024AFA;
		}
		[CompilerGenerated]
		set
		{
			_0024AFA = value;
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
			if (_0024bFA == null)
			{
				_0024bFA = ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(FaBaoId);
			}
			return _0024bFA;
		}
	}

	public FaBaoInstanceInfo()
	{
		_0024Iib();
	}

	public FaBaoInstanceInfo(int p1)
	{
		_0024Iib();
		FaBaoId = p1;
	}

	private void _0024Iib()
	{
		SoulSlotInfos = new Dictionary<int, FaBaoSoulSlotInfo>();
		EnchantSlotInfos = new Dictionary<int, FaBaoEnchantSlotInfo>();
	}

	public override bool Equals(object p1)
	{
		if (!(p1 is FaBaoInstanceInfo faBaoInstanceInfo))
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

	public bool _0024Jib()
	{
		return !_0024a.IsDevType();
	}
}
