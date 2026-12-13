using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class SouShenCharacterCard : SouShenCardBase
{
	[CompilerGenerated]
	private ConfigDataSouShenCharacterCardInfo _0024Mfb;

	private List<int> _0024nfb = new List<int>();

	private List<int> _0024Nfb = new List<int>();

	private List<int> _0024ofb = new List<int>();

	private List<int> _0024Ofb = new List<int>();

	public List<int> ActiveSkillIds => _0024nfb;

	public List<int> PassiveSkillIds => _0024Nfb;

	public List<int> AllActiveSkillIds => _0024ofb;

	public List<int> AllPassiveSkillIds => _0024Ofb;

	public ConfigDataSouShenCharacterCardInfo CharacterCardConf
	{
		[CompilerGenerated]
		get
		{
			return _0024Mfb;
		}
		[CompilerGenerated]
		set
		{
			_0024Mfb = value;
		}
	}

	public SouShenCharacterCard(ConfigDataSouShenCharacterCardInfo _1)
		: base(_1.ID)
	{
		CharacterCardConf = _1;
	}

	public void _0024VjB(SouShenCardGroupCharacterInfo _1, IStaticActor _1)
	{
		if (_1 == null || _1 == null)
		{
			return;
		}
		_0024nfb.Clear();
		_0024nfb.AddRange(_1.ActiveSkillIds);
		_0024Nfb.Clear();
		_0024Nfb.AddRange(_1.PassiveSkillIds);
		_0024Ofb.Clear();
		_0024Ofb.AddRange(_1._0024QhC());
		_0024ofb.Clear();
		foreach (int item in _1._0024MhC())
		{
			if (!_0024Ofb.Contains(item))
			{
				_0024ofb.Add(item);
			}
		}
	}

	public void _0024wjB(IStaticActor _1, List<int> _1)
	{
		if (_1 == null)
		{
			return;
		}
		_0024Ofb.Clear();
		_0024Ofb.AddRange(_1._0024QhC());
		_0024ofb.Clear();
		foreach (int item in _1._0024MhC())
		{
			if (!_0024Ofb.Contains(item))
			{
				_0024ofb.Add(item);
			}
		}
		_0024nfb.Clear();
		_0024Nfb.Clear();
		if (_1 == null)
		{
			return;
		}
		foreach (int item2 in _1)
		{
			if (_0024ofb.Contains(item2))
			{
				_0024nfb.Add(item2);
			}
			else
			{
				_0024Nfb.Add(item2);
			}
		}
	}

	public override int _0024PcD()
	{
		return CharacterCardConf.CharacterId;
	}

	public override int _0024QcD()
	{
		return base._0024QcD() + _0024XjB() * 100 / ConfigDataSouShenConstInfo.ConstValue.SkillPoint2Cost;
	}

	public bool _0024WjB(int _1, bool _1)
	{
		if (_1)
		{
			if (ActiveSkillIds.Contains(_1))
			{
				return false;
			}
		}
		else if (PassiveSkillIds.Contains(_1))
		{
			return false;
		}
		if (_0024xjB())
		{
			return false;
		}
		if ((base._0024QcD() + (_0024XjB() + _0024yjB(_1, _1)) * 100 / ConfigDataSouShenConstInfo.ConstValue.SkillPoint2Cost) / 100 > ConfigDataSouShenConstInfo.ConstValue.CardGroupCostMax)
		{
			return false;
		}
		return true;
	}

	public bool _0024xjB()
	{
		int num = ActiveSkillIds.Count + PassiveSkillIds.Count;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CanEquipSkillCountMax);
		return num >= configDataConfigableConstInt;
	}

	public int _0024XjB()
	{
		int num = 0;
		foreach (int activeSkillId in ActiveSkillIds)
		{
			num += _0024yjB(activeSkillId, _1: true);
		}
		foreach (int passiveSkillId in PassiveSkillIds)
		{
			num += _0024yjB(passiveSkillId, _1: false);
		}
		return num;
	}

	private int _0024yjB(int _1, bool _1)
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
}
