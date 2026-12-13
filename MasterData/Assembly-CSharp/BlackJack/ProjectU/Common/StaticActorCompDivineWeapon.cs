using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;
using Google.Protobuf.Collections;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Common;

public class StaticActorCompDivineWeapon : StaticActorCompBase, IStaticActorCompDivineWeapon, ICommonActorComp, IStaticActorDivineWeapon
{
	private readonly IStaticActorDivineWeaponDataContainer _0024gzA;

	private ConfigDataDivineWeaponInfo _0024GzA;

	private ICommonActorCompBasic _0024hzA;

	private IStaticActorCompAchievement _0024HzA;

	private IStaticActorCompWeapon _0024izA;

	private ICommonActorCompWeapon _0024IzA;

	private ICommonActorCompDivineWeapon _0024jzA;

	private IStaticActorCompEventDispatcher _0024JzA;

	private ICommonActorCompStarCrystal _0024kzA;

	[CompilerGenerated]
	private Action<int, int, int> _0024KzA;

	public event Action<int, int, int> EventOnDivineWeaponSkillLevelChange
	{
		[CompilerGenerated]
		add
		{
			Action<int, int, int> action = _0024KzA;
			Action<int, int, int> action2;
			do
			{
				action2 = action;
				Action<int, int, int> value2 = (Action<int, int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024KzA, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, int, int> action = _0024KzA;
			Action<int, int, int> action2;
			do
			{
				action2 = action;
				Action<int, int, int> value2 = (Action<int, int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024KzA, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public StaticActorCompDivineWeapon(IStaticActorCompOwner _1, IStaticActorDivineWeaponDataContainer _1)
		: base(_1)
	{
		_0024gzA = _1;
	}

	public override bool _0024dnC()
	{
		if (!base._0024dnC())
		{
			return false;
		}
		_0024hzA = m_owner._0024SGd();
		_0024HzA = m_owner._0024pNd();
		_0024izA = m_owner._0024SNd();
		_0024IzA = m_owner._0024sGd();
		_0024jzA = m_owner._0024gfC();
		_0024JzA = m_owner._0024QNd();
		_0024kzA = m_owner._0024ofC();
		_0024GzA = _0024gzA._0024xMd().Config;
		return true;
	}

	public override bool _0024DnC()
	{
		if (!base._0024DnC())
		{
			return false;
		}
		if (!_0024Rld())
		{
			_0024JzA._0024QLd((int num) =>
			{
				// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
				if (_0024WQb())
				{
					_0024xQb();
					_0024JzA._0024rLd(_0024zQb);
					_0024Wrb("StaticActorCompDivineWeapon.OnWeaponEnhance DivineWeapon Unlock. charId:{0} divineWeaponId:{1} weaponEnhanceLevel:{2} userId:{3}", _0024hzA._0024MIC(), _0024GzA.ID, num, m_env._0024mNd());
				}
			});
		}
		if (_0024wld() && !_0024xld())
		{
			_0024JzA._0024NLd((int num, int num2) =>
			{
				if (_0024wld() && num == _0024hzA._0024MIC())
				{
					RepeatedField<int> achievements = _0024GzA.Achievements;
					for (int i = 0; i < achievements.Count; i++)
					{
						if (achievements.get_Item(i) == num2)
						{
							if (ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(num2).DropReward == 0)
							{
								_0024yQb(num2);
							}
							break;
						}
					}
				}
			});
			_0024JzA._0024OLd((int num, int num2) =>
			{
				if (_0024wld() && num == _0024hzA._0024MIC())
				{
					_0024yQb(num2);
				}
			});
		}
		_0024JzA._0024RLd((int num, int num2, int num3) =>
		{
			if (_0024Rld() && num == _0024hzA._0024MIC())
			{
				int _3 = 0;
				int _4 = 0;
				if (_0024YQb(out _3, out _4))
				{
					_0024gzA._0024WMd(DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Skill, 0, _4);
					_0024jzA._0024EoC();
					_0024brb(_3, _4);
				}
			}
		});
		_0024wQb();
		int  = 0;
		int _2 = 0;
		if (_0024YQb(out , out _2))
		{
			_0024gzA._0024WMd(DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Skill, 0, _2);
		}
		return true;
	}

	protected void _0024wQb()
	{
		if (!_0024wld() || !_0024Rld() || _0024xld())
		{
			return;
		}
		RepeatedField<int> achievements = _0024GzA.Achievements;
		for (int i = 0; i < achievements.Count; i++)
		{
			if (_0024HzA._0024kKd(achievements.get_Item(i)) == null)
			{
				_0024HzA._0024MKd(achievements.get_Item(i));
				break;
			}
			if (!_0024Xld(achievements.get_Item(i)))
			{
				break;
			}
		}
	}

	public ConfigDataDivineWeaponInfo _0024uld()
	{
		return _0024GzA;
	}

	public bool _0024Rld()
	{
		return _0024WQb();
	}

	public bool _0024sld(DivineWeaponEnhanceGroupType _1, int _1, out int _1, bool _1 = true)
	{
		_1 = 0;
		if (!_0024Rld())
		{
			_1 = 10300;
			return false;
		}
		if (!_0024xld())
		{
			_1 = 10301;
			return false;
		}
		if (_0024IzA._0024RiC() < _0024GzA.WeaponGrade)
		{
			_1 = 10306;
			return false;
		}
		CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo = _0024gzA._0024XMd(_1, _1);
		if (characterDivineWeaponEnhanceUnitInfo == null)
		{
			_1 = 10304;
			return false;
		}
		if (_1 && !_0024Vld(characterDivineWeaponEnhanceUnitInfo))
		{
			_1 = 10302;
			return false;
		}
		if (_0024Wld(characterDivineWeaponEnhanceUnitInfo))
		{
			_1 = 10303;
			return false;
		}
		return true;
	}

	public bool _0024Sld(DivineWeaponEnhanceGroupType _1, int _1, out int _1)
	{
		if (!_0024sld(_1, _1, out _1))
		{
			return false;
		}
		_0024gzA._0024VMd(_1, _1);
		int _2 = 0;
		int _3 = 0;
		if (_0024YQb(out _2, out _3))
		{
			_0024gzA._0024WMd(DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Skill, 0, _3);
		}
		_0024jzA._0024CoC(_0024gzA._0024XMd(_1, _1));
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.DivineWeaponEnhance, _0024hzA._0024MIC(), (int)_1, _1);
		m_env._0024FNd(gameEventDefault);
		if (_1 == DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Skill)
		{
			_0024brb(0, _0024gzA._0024eRC());
		}
		_1 = 0;
		return true;
	}

	public void _0024tld(int _1, int _1)
	{
		_0024gzA._0024wMd(_1, _1);
		int _2 = 0;
		int _3 = 0;
		if (_0024YQb(out _2, out _3))
		{
			_0024gzA._0024WMd(DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Skill, 0, _3);
		}
		_0024gzA._0024zMd(_1, out var _4, out var _5);
		_0024jzA._0024CoC(_0024gzA._0024XMd(_5, _4));
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.DivineWeaponEnhance, _0024hzA._0024MIC(), (int)_5, _4);
		m_env._0024FNd(gameEventDefault);
		if (_5 == DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Skill)
		{
			_0024brb(0, _0024gzA._0024eRC());
		}
	}

	public CharacterDivineWeaponEnhanceUnitInfo _0024Tld(int _1)
	{
		return _0024gzA._0024yMd(_1);
	}

	public ConfigDataDivineWeaponEnhanceUnitLevelInfo _0024Uld(DivineWeaponEnhanceGroupType _1, int _1)
	{
		CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo = _0024gzA._0024XMd(_1, _1);
		if (characterDivineWeaponEnhanceUnitInfo == null)
		{
			return null;
		}
		if (_0024Wld(characterDivineWeaponEnhanceUnitInfo))
		{
			return null;
		}
		return characterDivineWeaponEnhanceUnitInfo.GetLevelConf(characterDivineWeaponEnhanceUnitInfo.Level + 1);
	}

	public bool _0024vld(int _1, out int _1)
	{
		_1 = 0;
		if (!_0024Rld())
		{
			_1 = 10300;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(_1) == null)
		{
			_1 = 4405;
			return false;
		}
		if (!_0024XQb(_1))
		{
			_1 = 10309;
			return false;
		}
		for (int i = 0; i < _0024GzA.Achievements.Count; i++)
		{
			int num = _0024GzA.Achievements.get_Item(i);
			ILBStaticActorProcessingAchievement iLBStaticActorProcessingAchievement = _0024HzA._0024kKd(num);
			if (iLBStaticActorProcessingAchievement == null)
			{
				_1 = 10308;
				return false;
			}
			if (num == _1)
			{
				if (iLBStaticActorProcessingAchievement._0024EKd())
				{
					_1 = 10307;
					return false;
				}
				return true;
			}
			if (!_0024Xld(num))
			{
				_1 = 10308;
				return false;
			}
		}
		_1 = int.MinValue;
		return false;
	}

	public bool _0024Vld(CharacterDivineWeaponEnhanceUnitInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		foreach (DivineWeaponEnhanceUnitUnlockCond unlockCondition in _1.Config.UnlockConditions)
		{
			CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo = _0024gzA._0024yMd(unlockCondition.UnitId);
			if (characterDivineWeaponEnhanceUnitInfo == null || characterDivineWeaponEnhanceUnitInfo.Level < unlockCondition.Level)
			{
				return false;
			}
		}
		return true;
	}

	public Dictionary<int, bool> _0024bLd()
	{
		Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
		foreach (KeyValuePair<DivineWeaponEnhanceGroupType, List<ConfigDataDivineWeaponEnhanceUnitInfo>> item in _0024GzA.EnhanceGroupInfoDic)
		{
			for (int i = 0; i < item.Value.Count; i++)
			{
				ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo = item.Value.get_Item(i);
				if (configDataDivineWeaponEnhanceUnitInfo.UnitType == DivineWeaponEnhanceUnitType.DivineWeaponEnhanceUnitType_StarCrystalUnit)
				{
					CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo = _0024gzA._0024XMd(item.Key, i);
					dictionary.set_Item(configDataDivineWeaponEnhanceUnitInfo.ID, characterDivineWeaponEnhanceUnitInfo != null && characterDivineWeaponEnhanceUnitInfo.Level > 0);
				}
			}
		}
		return dictionary;
	}

	public bool _0024wld()
	{
		if (_0024GzA == null || !_0024gzA._0024xMd().HaveDivineWeapon())
		{
			return false;
		}
		return true;
	}

	public bool _0024xld()
	{
		for (int i = 0; i < _0024GzA.Achievements.Count; i++)
		{
			if (!_0024Xld(_0024GzA.Achievements.get_Item(i)))
			{
				return false;
			}
		}
		return true;
	}

	public bool _0024Xld(int _1)
	{
		if (!_0024XQb(_1))
		{
			return false;
		}
		ILBStaticActorProcessingAchievement iLBStaticActorProcessingAchievement = _0024HzA._0024kKd(_1);
		if (iLBStaticActorProcessingAchievement == null || !iLBStaticActorProcessingAchievement._0024EKd())
		{
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(_1).DropReward != 0 && !iLBStaticActorProcessingAchievement._0024fKd())
		{
			return false;
		}
		return true;
	}

	public CharacterDivineWeaponInfo _0024yld()
	{
		return _0024gzA._0024xMd();
	}

	public bool _0024Yld(DivineWeaponEnhanceGroupType _1, int _1)
	{
		CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo = _0024gzA._0024XMd(_1, _1);
		if (characterDivineWeaponEnhanceUnitInfo == null)
		{
			return false;
		}
		return characterDivineWeaponEnhanceUnitInfo.Level > 0;
	}

	public bool _0024zld()
	{
		int  = 0;
		int _2 = 0;
		if (_0024YQb(out , out _2))
		{
			_0024gzA._0024WMd(DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Skill, 0, _2);
			return true;
		}
		return false;
	}

	public bool _0024Wld(CharacterDivineWeaponEnhanceUnitInfo _1)
	{
		if (_1.Config.GroupType == DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Skill)
		{
			return _1.Level > 0;
		}
		return _1.GetLevelConf(_1.Level + 1) == null;
	}

	protected bool _0024WQb()
	{
		if (!_0024wld())
		{
			return false;
		}
		if (_0024izA._0024HMd().EnhanceLevel < _0024GzA.UnlockWeaponEnhanceLevel)
		{
			return false;
		}
		return true;
	}

	protected void _0024xQb()
	{
		if (_0024GzA.Achievements.Count > 0)
		{
			_0024HzA._0024MKd(_0024GzA.Achievements.get_Item(0));
		}
	}

	protected bool _0024XQb(int _1)
	{
		if (!_0024wld())
		{
			return false;
		}
		return _0024GzA.Achievements.Contains(_1);
	}

	protected void _0024yQb(int _1)
	{
		if (!_0024wld())
		{
			return;
		}
		RepeatedField<int> achievements = _0024GzA.Achievements;
		for (int i = 0; i < achievements.Count; i++)
		{
			if (achievements.get_Item(i) != _1)
			{
				continue;
			}
			if (i >= achievements.Count - 1)
			{
				_0024JzA._0024oLd((int num, int num2) =>
				{
					if (_0024wld() && num == _0024hzA._0024MIC())
					{
						RepeatedField<int> achievements2 = _0024GzA.Achievements;
						for (int j = 0; j < achievements2.Count; j++)
						{
							if (achievements2.get_Item(j) == num2)
							{
								if (ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(num2).DropReward == 0)
								{
									_0024yQb(num2);
								}
								break;
							}
						}
					}
				});
				_0024JzA._0024pLd((int num, int num2) =>
				{
					if (_0024wld() && num == _0024hzA._0024MIC())
					{
						_0024yQb(num2);
					}
				});
				_0024Wrb("StaticActorCompDivineWeapon achievement allComplete. charId:{0} achId:{1} userId:{2}", _0024hzA._0024MIC(), _1, m_env._0024mNd());
			}
			else
			{
				_0024HzA._0024MKd(achievements.get_Item(i + 1));
			}
			break;
		}
	}

	protected bool _0024YQb(out int _1, out int _1)
	{
		_1 = _0024gzA._0024eRC();
		_1 = 0;
		if (!_0024Rld())
		{
			return false;
		}
		if (_1 <= 0)
		{
			return false;
		}
		_1 = 1;
		int num = _0024kzA._0024EOC();
		foreach (KeyValuePair<int, ConfigDataDivineWeaponSkillLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataDivineWeaponSkillLevelInfo())
		{
			if (num >= item.Value.NeedStarCrystalLevelSum)
			{
				_1 = Math.Max(_1, item.Key);
			}
		}
		return _1 != _1;
	}

	protected void _0024zQb(int _1)
	{
		// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
		if (_0024WQb())
		{
			_0024xQb();
			_0024JzA._0024rLd(_0024zQb);
			_0024Wrb("StaticActorCompDivineWeapon.OnWeaponEnhance DivineWeapon Unlock. charId:{0} divineWeaponId:{1} weaponEnhanceLevel:{2} userId:{3}", _0024hzA._0024MIC(), _0024GzA.ID, _1, m_env._0024mNd());
		}
	}

	protected void _0024ZQb(int _1, int _1)
	{
		if (!_0024wld() || _1 != _0024hzA._0024MIC())
		{
			return;
		}
		RepeatedField<int> achievements = _0024GzA.Achievements;
		for (int i = 0; i < achievements.Count; i++)
		{
			if (achievements.get_Item(i) == _1)
			{
				if (ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(_1).DropReward == 0)
				{
					_0024yQb(_1);
				}
				break;
			}
		}
	}

	protected void _0024arb(int _1, int _1)
	{
		if (_0024wld() && _1 == _0024hzA._0024MIC())
		{
			_0024yQb(_1);
		}
	}

	protected void _0024Arb(int _1, int _1, int _1)
	{
		if (_0024Rld() && _1 == _0024hzA._0024MIC())
		{
			int _2 = 0;
			int _3 = 0;
			if (_0024YQb(out _2, out _3))
			{
				_0024gzA._0024WMd(DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Skill, 0, _3);
				_0024jzA._0024EoC();
				_0024brb(_2, _3);
			}
		}
	}

	protected void _0024brb(int _1, int _1)
	{
		if (_0024KzA != null)
		{
			_0024KzA(_0024hzA._0024MIC(), _1, _1);
		}
	}

	public void _0024Zld(DivineWeaponEnhanceGroupType _1, int _1, int _1)
	{
		CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo = _0024gzA._0024XMd(_1, _1);
		if (characterDivineWeaponEnhanceUnitInfo != null)
		{
			_1 = Math.Max(0, _1);
			_1 = Math.Min(_1, characterDivineWeaponEnhanceUnitInfo.Config.UnitLevelInfos.Count);
			if (_1 == DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Skill)
			{
				_1 = 1;
			}
			_0024gzA._0024WMd(_1, _1, _1);
			_0024jzA._0024CoC(characterDivineWeaponEnhanceUnitInfo);
		}
	}

	public void _0024aLd()
	{
		_0024gzA._0024YMd();
		foreach (KeyValuePair<DivineWeaponEnhanceGroupType, List<CharacterDivineWeaponEnhanceUnitInfo>> item in _0024gzA._0024xMd().GroupTypeUnitInfosDict)
		{
			for (int i = 0; i < item.Value.Count; i++)
			{
				_0024jzA._0024CoC(item.Value.get_Item(i));
			}
		}
	}

	public void _0024ALd(int _1)
	{
		if (!_0024wld())
		{
			return;
		}
		int weaponGrade = _0024GzA.WeaponGrade;
		while (_0024izA._0024HMd().Grade < weaponGrade)
		{
			_0024izA._0024dMd();
		}
		int _2 = 0;
		int _3 = 0;
		if (_0024IzA._0024QiC() < ConfigDataWeaponEnhanceInfo.WeaponEnhanceMaxLv)
		{
			_0024izA._0024bMd(ConfigDataWeaponEnhanceInfo.WeaponEnhanceMaxLv, ref _2, out _3);
		}
		foreach (int achievement in _0024GzA.Achievements)
		{
			_0024HzA._0024MKd(achievement);
			if (!_0024Xld(achievement))
			{
				_0024HzA._0024lKd(achievement);
				_0024HzA._0024qKd(achievement);
			}
		}
		_0024aLd();
		if (_1 == 0)
		{
			return;
		}
		foreach (KeyValuePair<DivineWeaponEnhanceGroupType, List<CharacterDivineWeaponEnhanceUnitInfo>> item in _0024gzA._0024xMd().GroupTypeUnitInfosDict)
		{
			for (int i = 0; i < item.Value.Count; i++)
			{
				_0024Zld(item.Key, i, 99);
			}
		}
	}
}
