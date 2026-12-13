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
	private readonly IStaticActorDivineWeaponDataContainer _0024pxA;

	private ConfigDataDivineWeaponInfo _0024PxA;

	private ICommonActorCompBasic _0024qxA;

	private IStaticActorCompAchievement _0024QxA;

	private IStaticActorCompWeapon _0024rxA;

	private ICommonActorCompWeapon _0024RxA;

	private ICommonActorCompDivineWeapon _0024sxA;

	private IStaticActorCompEventDispatcher _0024SxA;

	private ICommonActorCompStarCrystal _0024txA;

	[CompilerGenerated]
	private Action<int, int, int> _0024TxA;

	public event Action<int, int, int> EventOnDivineWeaponSkillLevelChange
	{
		[CompilerGenerated]
		add
		{
			Action<int, int, int> action = _0024TxA;
			Action<int, int, int> action2;
			do
			{
				action2 = action;
				Action<int, int, int> value2 = (Action<int, int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024TxA, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, int, int> action = _0024TxA;
			Action<int, int, int> action2;
			do
			{
				action2 = action;
				Action<int, int, int> value2 = (Action<int, int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024TxA, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public StaticActorCompDivineWeapon(IStaticActorCompOwner _1, IStaticActorDivineWeaponDataContainer _1)
		: base(_1)
	{
		_0024pxA = _1;
	}

	public override bool _0024GIC()
	{
		if (!base._0024GIC())
		{
			return false;
		}
		_0024qxA = m_owner._0024Qcd();
		_0024QxA = m_owner._0024mjd();
		_0024rxA = m_owner._0024Pjd();
		_0024RxA = m_owner._0024qcd();
		_0024sxA = m_owner._0024kAC();
		_0024SxA = m_owner._0024Njd();
		_0024txA = m_owner._0024sAC();
		_0024PxA = _0024pxA._0024uid().Config;
		return true;
	}

	public override bool _0024hIC()
	{
		if (!base._0024hIC())
		{
			return false;
		}
		if (!_0024pGd())
		{
			_0024SxA._0024ohd((int num) =>
			{
				// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
				if (_0024tQb())
				{
					_0024TQb();
					_0024SxA._0024Ohd(_0024VQb);
					_0024Trb("StaticActorCompDivineWeapon.OnWeaponEnhance DivineWeapon Unlock. charId:{0} divineWeaponId:{1} weaponEnhanceLevel:{2} userId:{3}", _0024qxA._0024QeC(), _0024PxA.ID, num, m_env._0024jjd());
				}
			});
		}
		if (_0024TGd() && !_0024UGd())
		{
			_0024SxA._0024lhd((int num, int num2) =>
			{
				if (_0024TGd() && num == _0024qxA._0024QeC())
				{
					RepeatedField<int> achievements = _0024PxA.Achievements;
					for (int i = 0; i < achievements.Count; i++)
					{
						if (achievements.get_Item(i) == num2)
						{
							if (ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(num2).DropReward == 0)
							{
								_0024UQb(num2);
							}
							break;
						}
					}
				}
			});
			_0024SxA._0024mhd((int num, int num2) =>
			{
				if (_0024TGd() && num == _0024qxA._0024QeC())
				{
					_0024UQb(num2);
				}
			});
		}
		_0024SxA._0024phd((int num, int num2, int num3) =>
		{
			if (_0024pGd() && num == _0024qxA._0024QeC())
			{
				int _3 = 0;
				int _4 = 0;
				if (_0024vQb(out _3, out _4))
				{
					_0024pxA._0024Tid(DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Skill, 0, _4);
					_0024sxA._0024iJC();
					_0024XQb(_3, _4);
				}
			}
		});
		_0024SQb();
		int  = 0;
		int _2 = 0;
		if (_0024vQb(out , out _2))
		{
			_0024pxA._0024Tid(DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Skill, 0, _2);
		}
		return true;
	}

	protected void _0024SQb()
	{
		if (!_0024TGd() || !_0024pGd() || _0024UGd())
		{
			return;
		}
		RepeatedField<int> achievements = _0024PxA.Achievements;
		for (int i = 0; i < achievements.Count; i++)
		{
			if (_0024QxA._0024Hgd(achievements.get_Item(i)) == null)
			{
				_0024QxA._0024kgd(achievements.get_Item(i));
				break;
			}
			if (!_0024vGd(achievements.get_Item(i)))
			{
				break;
			}
		}
	}

	public ConfigDataDivineWeaponInfo _0024RGd()
	{
		return _0024PxA;
	}

	public bool _0024pGd()
	{
		return _0024tQb();
	}

	public bool _0024PGd(DivineWeaponEnhanceGroupType _1, int _1, out int _1, bool _1 = true)
	{
		_1 = 0;
		if (!_0024pGd())
		{
			_1 = 10300;
			return false;
		}
		if (!_0024UGd())
		{
			_1 = 10301;
			return false;
		}
		if (_0024RxA._0024wDC() < _0024PxA.WeaponGrade)
		{
			_1 = 10306;
			return false;
		}
		CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo = _0024pxA._0024Uid(_1, _1);
		if (characterDivineWeaponEnhanceUnitInfo == null)
		{
			_1 = 10304;
			return false;
		}
		if (_1 && !_0024tGd(characterDivineWeaponEnhanceUnitInfo))
		{
			_1 = 10302;
			return false;
		}
		if (_0024uGd(characterDivineWeaponEnhanceUnitInfo))
		{
			_1 = 10303;
			return false;
		}
		return true;
	}

	public bool _0024qGd(DivineWeaponEnhanceGroupType _1, int _1, out int _1)
	{
		if (!_0024PGd(_1, _1, out _1))
		{
			return false;
		}
		_0024pxA._0024Sid(_1, _1);
		int _2 = 0;
		int _3 = 0;
		if (_0024vQb(out _2, out _3))
		{
			_0024pxA._0024Tid(DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Skill, 0, _3);
		}
		_0024sxA._0024gJC(_0024pxA._0024Uid(_1, _1));
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.DivineWeaponEnhance, _0024qxA._0024QeC(), (int)_1, _1);
		m_env._0024Cjd(gameEventDefault);
		if (_1 == DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Skill)
		{
			_0024XQb(0, _0024pxA._0024hnC());
		}
		_1 = 0;
		return true;
	}

	public void _0024QGd(int _1, int _1)
	{
		_0024pxA._0024tid(_1, _1);
		int _2 = 0;
		int _3 = 0;
		if (_0024vQb(out _2, out _3))
		{
			_0024pxA._0024Tid(DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Skill, 0, _3);
		}
		_0024pxA._0024wid(_1, out var _4, out var _5);
		_0024sxA._0024gJC(_0024pxA._0024Uid(_5, _4));
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.DivineWeaponEnhance, _0024qxA._0024QeC(), (int)_5, _4);
		m_env._0024Cjd(gameEventDefault);
		if (_5 == DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Skill)
		{
			_0024XQb(0, _0024pxA._0024hnC());
		}
	}

	public CharacterDivineWeaponEnhanceUnitInfo _0024rGd(int _1)
	{
		return _0024pxA._0024vid(_1);
	}

	public ConfigDataDivineWeaponEnhanceUnitLevelInfo _0024sGd(DivineWeaponEnhanceGroupType _1, int _1)
	{
		CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo = _0024pxA._0024Uid(_1, _1);
		if (characterDivineWeaponEnhanceUnitInfo == null)
		{
			return null;
		}
		if (_0024uGd(characterDivineWeaponEnhanceUnitInfo))
		{
			return null;
		}
		return characterDivineWeaponEnhanceUnitInfo.GetLevelConf(characterDivineWeaponEnhanceUnitInfo.Level + 1);
	}

	public bool _0024SGd(int _1, out int _1)
	{
		_1 = 0;
		if (!_0024pGd())
		{
			_1 = 10300;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(_1) == null)
		{
			_1 = 4405;
			return false;
		}
		if (!_0024uQb(_1))
		{
			_1 = 10309;
			return false;
		}
		for (int i = 0; i < _0024PxA.Achievements.Count; i++)
		{
			int num = _0024PxA.Achievements.get_Item(i);
			ILBStaticActorProcessingAchievement iLBStaticActorProcessingAchievement = _0024QxA._0024Hgd(num);
			if (iLBStaticActorProcessingAchievement == null)
			{
				_1 = 10308;
				return false;
			}
			if (num == _1)
			{
				if (iLBStaticActorProcessingAchievement._0024cgd())
				{
					_1 = 10307;
					return false;
				}
				return true;
			}
			if (!_0024vGd(num))
			{
				_1 = 10308;
				return false;
			}
		}
		_1 = int.MinValue;
		return false;
	}

	public bool _0024tGd(CharacterDivineWeaponEnhanceUnitInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		foreach (DivineWeaponEnhanceUnitUnlockCond unlockCondition in _1.Config.UnlockConditions)
		{
			CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo = _0024pxA._0024vid(unlockCondition.UnitId);
			if (characterDivineWeaponEnhanceUnitInfo == null || characterDivineWeaponEnhanceUnitInfo.Level < unlockCondition.Level)
			{
				return false;
			}
		}
		return true;
	}

	public Dictionary<int, bool> _0024YGd()
	{
		Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
		foreach (KeyValuePair<DivineWeaponEnhanceGroupType, List<ConfigDataDivineWeaponEnhanceUnitInfo>> item in _0024PxA.EnhanceGroupInfoDic)
		{
			for (int i = 0; i < item.Value.Count; i++)
			{
				ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo = item.Value.get_Item(i);
				if (configDataDivineWeaponEnhanceUnitInfo.UnitType == DivineWeaponEnhanceUnitType.DivineWeaponEnhanceUnitType_StarCrystalUnit)
				{
					CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo = _0024pxA._0024Uid(item.Key, i);
					dictionary.set_Item(configDataDivineWeaponEnhanceUnitInfo.ID, characterDivineWeaponEnhanceUnitInfo != null && characterDivineWeaponEnhanceUnitInfo.Level > 0);
				}
			}
		}
		return dictionary;
	}

	public bool _0024TGd()
	{
		if (_0024PxA == null || !_0024pxA._0024uid().HaveDivineWeapon())
		{
			return false;
		}
		return true;
	}

	public bool _0024UGd()
	{
		for (int i = 0; i < _0024PxA.Achievements.Count; i++)
		{
			if (!_0024vGd(_0024PxA.Achievements.get_Item(i)))
			{
				return false;
			}
		}
		return true;
	}

	public bool _0024vGd(int _1)
	{
		if (!_0024uQb(_1))
		{
			return false;
		}
		ILBStaticActorProcessingAchievement iLBStaticActorProcessingAchievement = _0024QxA._0024Hgd(_1);
		if (iLBStaticActorProcessingAchievement == null || !iLBStaticActorProcessingAchievement._0024cgd())
		{
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(_1).DropReward != 0 && !iLBStaticActorProcessingAchievement._0024Cgd())
		{
			return false;
		}
		return true;
	}

	public CharacterDivineWeaponInfo _0024VGd()
	{
		return _0024pxA._0024uid();
	}

	public bool _0024wGd(DivineWeaponEnhanceGroupType _1, int _1)
	{
		CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo = _0024pxA._0024Uid(_1, _1);
		if (characterDivineWeaponEnhanceUnitInfo == null)
		{
			return false;
		}
		return characterDivineWeaponEnhanceUnitInfo.Level > 0;
	}

	public bool _0024WGd()
	{
		int  = 0;
		int _2 = 0;
		if (_0024vQb(out , out _2))
		{
			_0024pxA._0024Tid(DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Skill, 0, _2);
			return true;
		}
		return false;
	}

	public bool _0024uGd(CharacterDivineWeaponEnhanceUnitInfo _1)
	{
		if (_1.Config.GroupType == DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Skill)
		{
			return _1.Level > 0;
		}
		return _1.GetLevelConf(_1.Level + 1) == null;
	}

	protected bool _0024tQb()
	{
		if (!_0024TGd())
		{
			return false;
		}
		if (_0024rxA._0024fid().EnhanceLevel < _0024PxA.UnlockWeaponEnhanceLevel)
		{
			return false;
		}
		return true;
	}

	protected void _0024TQb()
	{
		if (_0024PxA.Achievements.Count > 0)
		{
			_0024QxA._0024kgd(_0024PxA.Achievements.get_Item(0));
		}
	}

	protected bool _0024uQb(int _1)
	{
		if (!_0024TGd())
		{
			return false;
		}
		return _0024PxA.Achievements.Contains(_1);
	}

	protected void _0024UQb(int _1)
	{
		if (!_0024TGd())
		{
			return;
		}
		RepeatedField<int> achievements = _0024PxA.Achievements;
		for (int i = 0; i < achievements.Count; i++)
		{
			if (achievements.get_Item(i) != _1)
			{
				continue;
			}
			if (i >= achievements.Count - 1)
			{
				_0024SxA._0024Lhd((int num, int num2) =>
				{
					if (_0024TGd() && num == _0024qxA._0024QeC())
					{
						RepeatedField<int> achievements2 = _0024PxA.Achievements;
						for (int j = 0; j < achievements2.Count; j++)
						{
							if (achievements2.get_Item(j) == num2)
							{
								if (ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(num2).DropReward == 0)
								{
									_0024UQb(num2);
								}
								break;
							}
						}
					}
				});
				_0024SxA._0024Mhd((int num, int num2) =>
				{
					if (_0024TGd() && num == _0024qxA._0024QeC())
					{
						_0024UQb(num2);
					}
				});
				_0024Trb("StaticActorCompDivineWeapon achievement allComplete. charId:{0} achId:{1} userId:{2}", _0024qxA._0024QeC(), _1, m_env._0024jjd());
			}
			else
			{
				_0024QxA._0024kgd(achievements.get_Item(i + 1));
			}
			break;
		}
	}

	protected bool _0024vQb(out int _1, out int _1)
	{
		_1 = _0024pxA._0024hnC();
		_1 = 0;
		if (!_0024pGd())
		{
			return false;
		}
		if (_1 <= 0)
		{
			return false;
		}
		_1 = 1;
		int num = _0024txA._0024ikC();
		foreach (KeyValuePair<int, ConfigDataDivineWeaponSkillLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataDivineWeaponSkillLevelInfo())
		{
			if (num >= item.Value.NeedStarCrystalLevelSum)
			{
				_1 = Math.Max(_1, item.Key);
			}
		}
		return _1 != _1;
	}

	protected void _0024VQb(int _1)
	{
		// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
		if (_0024tQb())
		{
			_0024TQb();
			_0024SxA._0024Ohd(_0024VQb);
			_0024Trb("StaticActorCompDivineWeapon.OnWeaponEnhance DivineWeapon Unlock. charId:{0} divineWeaponId:{1} weaponEnhanceLevel:{2} userId:{3}", _0024qxA._0024QeC(), _0024PxA.ID, _1, m_env._0024jjd());
		}
	}

	protected void _0024wQb(int _1, int _1)
	{
		if (!_0024TGd() || _1 != _0024qxA._0024QeC())
		{
			return;
		}
		RepeatedField<int> achievements = _0024PxA.Achievements;
		for (int i = 0; i < achievements.Count; i++)
		{
			if (achievements.get_Item(i) == _1)
			{
				if (ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(_1).DropReward == 0)
				{
					_0024UQb(_1);
				}
				break;
			}
		}
	}

	protected void _0024WQb(int _1, int _1)
	{
		if (_0024TGd() && _1 == _0024qxA._0024QeC())
		{
			_0024UQb(_1);
		}
	}

	protected void _0024xQb(int _1, int _1, int _1)
	{
		if (_0024pGd() && _1 == _0024qxA._0024QeC())
		{
			int _2 = 0;
			int _3 = 0;
			if (_0024vQb(out _2, out _3))
			{
				_0024pxA._0024Tid(DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Skill, 0, _3);
				_0024sxA._0024iJC();
				_0024XQb(_2, _3);
			}
		}
	}

	protected void _0024XQb(int _1, int _1)
	{
		if (_0024TxA != null)
		{
			_0024TxA(_0024qxA._0024QeC(), _1, _1);
		}
	}

	public void _0024xGd(DivineWeaponEnhanceGroupType _1, int _1, int _1)
	{
		CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo = _0024pxA._0024Uid(_1, _1);
		if (characterDivineWeaponEnhanceUnitInfo != null)
		{
			_1 = Math.Max(0, _1);
			_1 = Math.Min(_1, characterDivineWeaponEnhanceUnitInfo.Config.UnitLevelInfos.Count);
			if (_1 == DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Skill)
			{
				_1 = 1;
			}
			_0024pxA._0024Tid(_1, _1, _1);
			_0024sxA._0024gJC(characterDivineWeaponEnhanceUnitInfo);
		}
	}

	public void _0024XGd()
	{
		_0024pxA._0024Vid();
		foreach (KeyValuePair<DivineWeaponEnhanceGroupType, List<CharacterDivineWeaponEnhanceUnitInfo>> item in _0024pxA._0024uid().GroupTypeUnitInfosDict)
		{
			for (int i = 0; i < item.Value.Count; i++)
			{
				_0024sxA._0024gJC(item.Value.get_Item(i));
			}
		}
	}

	public void _0024yGd(int _1)
	{
		if (!_0024TGd())
		{
			return;
		}
		int weaponGrade = _0024PxA.WeaponGrade;
		while (_0024rxA._0024fid().Grade < weaponGrade)
		{
			_0024rxA._0024Aid();
		}
		int _2 = 0;
		int _3 = 0;
		if (_0024RxA._0024vDC() < ConfigDataWeaponEnhanceInfo.WeaponEnhanceMaxLv)
		{
			_0024rxA._0024YHd(ConfigDataWeaponEnhanceInfo.WeaponEnhanceMaxLv, ref _2, out _3);
		}
		foreach (int achievement in _0024PxA.Achievements)
		{
			_0024QxA._0024kgd(achievement);
			if (!_0024vGd(achievement))
			{
				_0024QxA._0024Igd(achievement);
				_0024QxA._0024Ngd(achievement);
			}
		}
		_0024XGd();
		if (_1 == 0)
		{
			return;
		}
		foreach (KeyValuePair<DivineWeaponEnhanceGroupType, List<CharacterDivineWeaponEnhanceUnitInfo>> item in _0024pxA._0024uid().GroupTypeUnitInfosDict)
		{
			for (int i = 0; i < item.Value.Count; i++)
			{
				_0024xGd(item.Key, i, 99);
			}
		}
	}
}
