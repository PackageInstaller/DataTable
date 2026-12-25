using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;

namespace BlackJack.ProjectU.Common.Components.Client;

public class SouShenCharacterCard : SouShenCardBase
{
	[CompilerGenerated]
	private ConfigDataSouShenCharacterCardInfo _0024kFb;

	private List<int> _0024KFb = new List<int>();

	private List<int> _0024lFb = new List<int>();

	private List<int> _0024LFb = new List<int>();

	private List<int> _0024mFb = new List<int>();

	public List<int> ActiveSkillIds => _0024KFb;

	public List<int> PassiveSkillIds => _0024lFb;

	public List<int> AllActiveSkillIds => _0024LFb;

	public List<int> AllPassiveSkillIds => _0024mFb;

	public ConfigDataSouShenCharacterCardInfo CharacterCardConf
	{
		[CompilerGenerated]
		get
		{
			return _0024kFb;
		}
		[CompilerGenerated]
		set
		{
			_0024kFb = value;
		}
	}

	public SouShenCharacterCard(ConfigDataSouShenCharacterCardInfo p1)
		: base(p1.ID)
	{
		CharacterCardConf = p1;
	}

	public void _0024ekB(SouShenCardGroupCharacterInfo p1, IStaticActor p2)
	{
		if (p1 == null || p2 == null)
		{
			return;
		}
		_0024KFb.Clear();
		_0024KFb.AddRange(p1.ActiveSkillIds);
		_0024lFb.Clear();
		_0024lFb.AddRange(p1.PassiveSkillIds);
		_0024mFb.Clear();
		_0024mFb.AddRange(p2._0024MiC());
		_0024LFb.Clear();
		foreach (int item in p2._0024IiC())
		{
			if (!_0024mFb.Contains(item))
			{
				_0024LFb.Add(item);
			}
		}
	}

	public void _0024EkB(IStaticActor p1, List<int> p2)
	{
		if (p1 == null)
		{
			return;
		}
		_0024mFb.Clear();
		_0024mFb.AddRange(p1._0024MiC());
		_0024LFb.Clear();
		foreach (int item in p1._0024IiC())
		{
			if (!_0024mFb.Contains(item))
			{
				_0024LFb.Add(item);
			}
		}
		_0024KFb.Clear();
		_0024lFb.Clear();
		if (p2 == null)
		{
			return;
		}
		foreach (int item2 in p2)
		{
			if (_0024LFb.Contains(item2))
			{
				_0024KFb.Add(item2);
			}
			else
			{
				_0024lFb.Add(item2);
			}
		}
	}

	public override int _0024RdD()
	{
		return CharacterCardConf.CharacterId;
	}

	public override int _0024SdD()
	{
		return base._0024SdD() + _0024gkB() * 100 / ConfigDataSouShenConstInfo.ConstValue.SkillPoint2Cost;
	}

	public bool _0024fkB(int p1, bool p2)
	{
		if (p2)
		{
			if (ActiveSkillIds.Contains(p1))
			{
				return false;
			}
		}
		else if (PassiveSkillIds.Contains(p1))
		{
			return false;
		}
		if (_0024FkB())
		{
			return false;
		}
		if ((base._0024SdD() + (_0024gkB() + _0024GkB(p1, p2)) * 100 / ConfigDataSouShenConstInfo.ConstValue.SkillPoint2Cost) / 100 > ConfigDataSouShenConstInfo.ConstValue.CardGroupCostMax)
		{
			return false;
		}
		return true;
	}

	public bool _0024FkB()
	{
		int num = ActiveSkillIds.Count + PassiveSkillIds.Count;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CanEquipSkillCountMax);
		return num >= configDataConfigableConstInt;
	}

	public int _0024gkB()
	{
		int num = 0;
		foreach (int activeSkillId in ActiveSkillIds)
		{
			num += _0024GkB(activeSkillId, p2: true);
		}
		foreach (int passiveSkillId in PassiveSkillIds)
		{
			num += _0024GkB(passiveSkillId, p2: false);
		}
		return num;
	}

	private int _0024GkB(int p1, bool p2)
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
}
