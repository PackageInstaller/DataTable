using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class SouShenCharacterCard : SouShenCardBase
{
	[CompilerGenerated]
	private ConfigDataSouShenCharacterCardInfo _0024qdb;

	private List<int> _0024Qdb = new List<int>();

	private List<int> _0024rdb = new List<int>();

	private List<int> _0024Rdb = new List<int>();

	private List<int> _0024sdb = new List<int>();

	public List<int> ActiveSkillIds => _0024Qdb;

	public List<int> PassiveSkillIds => _0024rdb;

	public List<int> AllActiveSkillIds => _0024Rdb;

	public List<int> AllPassiveSkillIds => _0024sdb;

	public ConfigDataSouShenCharacterCardInfo CharacterCardConf
	{
		[CompilerGenerated]
		get
		{
			return _0024qdb;
		}
		[CompilerGenerated]
		set
		{
			_0024qdb = value;
		}
	}

	public SouShenCharacterCard(ConfigDataSouShenCharacterCardInfo _1)
		: base(_1.ID)
	{
		CharacterCardConf = _1;
	}

	public void _0024JIB(SouShenCardGroupCharacterInfo _1, IStaticActor _1)
	{
		if (_1 == null || _1 == null)
		{
			return;
		}
		_0024Qdb.Clear();
		_0024Qdb.AddRange(_1.ActiveSkillIds);
		_0024rdb.Clear();
		_0024rdb.AddRange(_1.PassiveSkillIds);
		_0024sdb.Clear();
		_0024sdb.AddRange(_1._0024vCC());
		_0024Rdb.Clear();
		foreach (int item in _1._0024rCC())
		{
			if (!_0024sdb.Contains(item))
			{
				_0024Rdb.Add(item);
			}
		}
	}

	public void _0024kIB(IStaticActor _1, List<int> _1)
	{
		if (_1 == null)
		{
			return;
		}
		_0024sdb.Clear();
		_0024sdb.AddRange(_1._0024vCC());
		_0024Rdb.Clear();
		foreach (int item in _1._0024rCC())
		{
			if (!_0024sdb.Contains(item))
			{
				_0024Rdb.Add(item);
			}
		}
		_0024Qdb.Clear();
		_0024rdb.Clear();
		if (_1 == null)
		{
			return;
		}
		foreach (int item2 in _1)
		{
			if (_0024Rdb.Contains(item2))
			{
				_0024Qdb.Add(item2);
			}
			else
			{
				_0024rdb.Add(item2);
			}
		}
	}

	public override int _0024FXd()
	{
		return CharacterCardConf.CharacterId;
	}

	public override int _0024GXd()
	{
		return base._0024GXd() + _0024LIB() * 100 / ConfigDataSouShenConstInfo.ConstValue.SkillPoint2Cost;
	}

	public bool _0024KIB(int _1, bool _1)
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
		if (_0024lIB())
		{
			return false;
		}
		if ((base._0024GXd() + (_0024LIB() + _0024mIB(_1, _1)) * 100 / ConfigDataSouShenConstInfo.ConstValue.SkillPoint2Cost) / 100 > ConfigDataSouShenConstInfo.ConstValue.CardGroupCostMax)
		{
			return false;
		}
		return true;
	}

	public bool _0024lIB()
	{
		int num = ActiveSkillIds.Count + PassiveSkillIds.Count;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CanEquipSkillCountMax);
		return num >= configDataConfigableConstInt;
	}

	public int _0024LIB()
	{
		int num = 0;
		foreach (int activeSkillId in ActiveSkillIds)
		{
			num += _0024mIB(activeSkillId, _1: true);
		}
		foreach (int passiveSkillId in PassiveSkillIds)
		{
			num += _0024mIB(passiveSkillId, _1: false);
		}
		return num;
	}

	private int _0024mIB(int _1, bool _1)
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
