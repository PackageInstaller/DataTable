using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class SouShenCardGroupCharacterInfo
{
	[CompilerGenerated]
	private int _0024yRA;

	[CompilerGenerated]
	private List<int> _0024YRA;

	[CompilerGenerated]
	private List<int> _0024zRA;

	[CompilerGenerated]
	private int _0024ZRA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024yRA;
		}
		[CompilerGenerated]
		set
		{
			_0024yRA = value;
		}
	}

	public List<int> ActiveSkillIds
	{
		[CompilerGenerated]
		get
		{
			return _0024YRA;
		}
		[CompilerGenerated]
		set
		{
			_0024YRA = value;
		}
	}

	public List<int> PassiveSkillIds
	{
		[CompilerGenerated]
		get
		{
			return _0024zRA;
		}
		[CompilerGenerated]
		set
		{
			_0024zRA = value;
		}
	}

	public int SkinId
	{
		[CompilerGenerated]
		get
		{
			return _0024ZRA;
		}
		[CompilerGenerated]
		set
		{
			_0024ZRA = value;
		}
	}

	public SouShenCardGroupCharacterInfo()
	{
		ActiveSkillIds = new List<int>();
		PassiveSkillIds = new List<int>();
		SkinId = 0;
	}

	public SouShenCardGroupCharacterInfo _0024Imb()
	{
		SouShenCardGroupCharacterInfo souShenCardGroupCharacterInfo = new SouShenCardGroupCharacterInfo();
		souShenCardGroupCharacterInfo.Id = Id;
		souShenCardGroupCharacterInfo.ActiveSkillIds.AddRange(ActiveSkillIds);
		souShenCardGroupCharacterInfo.PassiveSkillIds.AddRange(PassiveSkillIds);
		souShenCardGroupCharacterInfo.SkinId = SkinId;
		return souShenCardGroupCharacterInfo;
	}

	public bool _0024jmb(SouShenCardGroupCharacterInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (Id != p1.Id)
		{
			return false;
		}
		if (ActiveSkillIds.Count != p1.ActiveSkillIds.Count || PassiveSkillIds.Count != p1.PassiveSkillIds.Count)
		{
			return false;
		}
		foreach (int activeSkillId in ActiveSkillIds)
		{
			if (!p1.ActiveSkillIds.Contains(activeSkillId))
			{
				return false;
			}
		}
		foreach (int passiveSkillId in PassiveSkillIds)
		{
			if (!p1.PassiveSkillIds.Contains(passiveSkillId))
			{
				return false;
			}
		}
		if (SkinId != p1.SkinId)
		{
			return false;
		}
		return true;
	}

	public int _0024Jmb()
	{
		int num = 0;
		foreach (int activeSkillId in ActiveSkillIds)
		{
			num += _0024kmb(activeSkillId, p2: true);
		}
		foreach (int passiveSkillId in PassiveSkillIds)
		{
			num += _0024kmb(passiveSkillId, p2: false);
		}
		return num;
	}

	public int _0024kmb(int p1, bool p2)
	{
		int result = 0;
		if (p2)
		{
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(p1);
			if (configDataSkillInfo != null)
			{
				result = configDataSkillInfo.SkillPointsCost;
			}
		}
		else
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(p1);
			if (configDataPassiveSkillInfo != null)
			{
				result = configDataPassiveSkillInfo.SkillPointsCost;
			}
		}
		return result;
	}

	public bool _0024Kmb(int p1)
	{
		if (ActiveSkillIds.Contains(p1))
		{
			return true;
		}
		if (PassiveSkillIds.Contains(p1))
		{
			return true;
		}
		return false;
	}

	public bool _0024lmb(int p1, int p2)
	{
		if (ActiveSkillIds.Remove(p1))
		{
			ActiveSkillIds.AddUnique(p2);
			return true;
		}
		if (PassiveSkillIds.Remove(p1))
		{
			PassiveSkillIds.AddUnique(p2);
			return true;
		}
		return false;
	}
}
