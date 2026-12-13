using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class SouShenCardGroupCharacterInfo
{
	[CompilerGenerated]
	private int _0024fRA;

	[CompilerGenerated]
	private List<int> _0024FRA;

	[CompilerGenerated]
	private List<int> _0024gRA;

	[CompilerGenerated]
	private int _0024GRA;

	public int Id
	{
		[CompilerGenerated]
		get
		{
			return _0024fRA;
		}
		[CompilerGenerated]
		set
		{
			_0024fRA = value;
		}
	}

	public List<int> ActiveSkillIds
	{
		[CompilerGenerated]
		get
		{
			return _0024FRA;
		}
		[CompilerGenerated]
		set
		{
			_0024FRA = value;
		}
	}

	public List<int> PassiveSkillIds
	{
		[CompilerGenerated]
		get
		{
			return _0024gRA;
		}
		[CompilerGenerated]
		set
		{
			_0024gRA = value;
		}
	}

	public int SkinId
	{
		[CompilerGenerated]
		get
		{
			return _0024GRA;
		}
		[CompilerGenerated]
		set
		{
			_0024GRA = value;
		}
	}

	public SouShenCardGroupCharacterInfo()
	{
		ActiveSkillIds = new List<int>();
		PassiveSkillIds = new List<int>();
		SkinId = 0;
	}

	public SouShenCardGroupCharacterInfo _0024CLb()
	{
		SouShenCardGroupCharacterInfo souShenCardGroupCharacterInfo = new SouShenCardGroupCharacterInfo();
		souShenCardGroupCharacterInfo.Id = Id;
		souShenCardGroupCharacterInfo.ActiveSkillIds.AddRange(ActiveSkillIds);
		souShenCardGroupCharacterInfo.PassiveSkillIds.AddRange(PassiveSkillIds);
		souShenCardGroupCharacterInfo.SkinId = SkinId;
		return souShenCardGroupCharacterInfo;
	}

	public bool _0024dLb(SouShenCardGroupCharacterInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (Id != _1.Id)
		{
			return false;
		}
		if (ActiveSkillIds.Count != _1.ActiveSkillIds.Count || PassiveSkillIds.Count != _1.PassiveSkillIds.Count)
		{
			return false;
		}
		foreach (int activeSkillId in ActiveSkillIds)
		{
			if (!_1.ActiveSkillIds.Contains(activeSkillId))
			{
				return false;
			}
		}
		foreach (int passiveSkillId in PassiveSkillIds)
		{
			if (!_1.PassiveSkillIds.Contains(passiveSkillId))
			{
				return false;
			}
		}
		if (SkinId != _1.SkinId)
		{
			return false;
		}
		return true;
	}

	public int _0024DLb()
	{
		int num = 0;
		foreach (int activeSkillId in ActiveSkillIds)
		{
			num += _0024eLb(activeSkillId, _1: true);
		}
		foreach (int passiveSkillId in PassiveSkillIds)
		{
			num += _0024eLb(passiveSkillId, _1: false);
		}
		return num;
	}

	public int _0024eLb(int _1, bool _1)
	{
		int result = 0;
		if (_1)
		{
			ConfigDataSkillInfo configDataSkillInfo = ConfigDataLoader.Instance.GetConfigDataSkillInfo(_1);
			if (configDataSkillInfo != null)
			{
				result = configDataSkillInfo.SkillPointsCost;
			}
		}
		else
		{
			ConfigDataPassiveSkillInfo configDataPassiveSkillInfo = ConfigDataLoader.Instance.GetConfigDataPassiveSkillInfo(_1);
			if (configDataPassiveSkillInfo != null)
			{
				result = configDataPassiveSkillInfo.SkillPointsCost;
			}
		}
		return result;
	}

	public bool _0024ELb(int _1)
	{
		if (ActiveSkillIds.Contains(_1))
		{
			return true;
		}
		if (PassiveSkillIds.Contains(_1))
		{
			return true;
		}
		return false;
	}

	public bool _0024fLb(int _1, int _1)
	{
		if (ActiveSkillIds.Remove(_1))
		{
			ActiveSkillIds.AddUnique(_1);
			return true;
		}
		if (PassiveSkillIds.Remove(_1))
		{
			PassiveSkillIds.AddUnique(_1);
			return true;
		}
		return false;
	}
}
