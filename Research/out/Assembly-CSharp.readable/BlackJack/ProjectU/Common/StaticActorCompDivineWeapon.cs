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
	private readonly IStaticActorDivineWeaponDataContainer _0024DZA;

	private ConfigDataDivineWeaponInfo _0024eZA;

	private ICommonActorCompBasic _0024EZA;

	private IStaticActorCompAchievement _0024fZA;

	private IStaticActorCompWeapon _0024FZA;

	private ICommonActorCompWeapon _0024gZA;

	private ICommonActorCompDivineWeapon _0024GZA;

	private IStaticActorCompEventDispatcher _0024hZA;

	private ICommonActorCompStarCrystal _0024HZA;

	[CompilerGenerated]
	private Action<int, int, int> _0024iZA;

	public event Action<int, int, int> EventOnDivineWeaponSkillLevelChange
	{
		[CompilerGenerated]
		add
		{
			Action<int, int, int> action = _0024iZA;
			Action<int, int, int> action2;
			do
			{
				action2 = action;
				Action<int, int, int> value2 = (Action<int, int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024iZA, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, int, int> action = _0024iZA;
			Action<int, int, int> action2;
			do
			{
				action2 = action;
				Action<int, int, int> value2 = (Action<int, int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024iZA, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public StaticActorCompDivineWeapon(IStaticActorCompOwner p1, IStaticActorDivineWeaponDataContainer p2)
		: base(p1)
	{
		_0024DZA = p2;
	}

	public override bool _0024BoC()
	{
		if (!base._0024BoC())
		{
			return false;
		}
		_0024EZA = m_owner._0024UHd();
		_0024fZA = m_owner._0024rOd();
		_0024FZA = m_owner._0024UOd();
		_0024gZA = m_owner._0024uHd();
		_0024GZA = m_owner._0024BgC();
		_0024hZA = m_owner._0024SOd();
		_0024HZA = m_owner._0024JgC();
		_0024eZA = _0024DZA._0024zNd().Config;
		return true;
	}

	public override bool _0024coC()
	{
		if (!base._0024coC())
		{
			return false;
		}
		if (!_0024Tmd())
		{
			_0024hZA._0024SMd((int num) =>
			{
				// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
				if (_0024eRb())
				{
					_0024ERb();
					_0024hZA._0024tMd(_0024GRb);
					_0024esb("StaticActorCompDivineWeapon.OnWeaponEnhance DivineWeapon Unlock. charId:{0} divineWeaponId:{1} weaponEnhanceLevel:{2} userId:{3}", _0024EZA._0024IJC(), _0024eZA.ID, num, m_env._0024oOd());
				}
			});
		}
		if (_0024ymd() && !_0024zmd())
		{
			_0024hZA._0024PMd((int num, int num2) =>
			{
				if (_0024ymd() && num == _0024EZA._0024IJC())
				{
					RepeatedField<int> achievements = _0024eZA.Achievements;
					for (int i = 0; i < achievements.Count; i++)
					{
						if (achievements.get_Item(i) == num2)
						{
							if (ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(num2).DropReward == 0)
							{
								_0024FRb(num2);
							}
							break;
						}
					}
				}
			});
			_0024hZA._0024QMd((int num, int p3) =>
			{
				if (_0024ymd() && num == _0024EZA._0024IJC())
				{
					_0024FRb(p3);
				}
			});
		}
		_0024hZA._0024TMd((int num, int num2, int num3) =>
		{
			if (_0024Tmd() && num == _0024EZA._0024IJC())
			{
				int p3 = 0;
				int p4 = 0;
				if (_0024gRb(out p3, out p4))
				{
					_0024DZA._0024YNd(DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Skill, 0, p4);
					_0024GZA._0024dpC();
					_0024IRb(p3, p4);
				}
			}
		});
		_0024DRb();
		int p = 0;
		int p2 = 0;
		if (_0024gRb(out p, out p2))
		{
			_0024DZA._0024YNd(DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Skill, 0, p2);
		}
		return true;
	}

	protected void _0024DRb()
	{
		if (!_0024ymd() || !_0024Tmd() || _0024zmd())
		{
			return;
		}
		RepeatedField<int> achievements = _0024eZA.Achievements;
		for (int i = 0; i < achievements.Count; i++)
		{
			if (_0024fZA._0024mLd(achievements.get_Item(i)) == null)
			{
				_0024fZA._0024OLd(achievements.get_Item(i));
				break;
			}
			if (!_0024Zmd(achievements.get_Item(i)))
			{
				break;
			}
		}
	}

	public ConfigDataDivineWeaponInfo _0024wmd()
	{
		return _0024eZA;
	}

	public bool _0024Tmd()
	{
		return _0024eRb();
	}

	public bool _0024umd(DivineWeaponEnhanceGroupType p1, int p2, out int p3, bool p4 = true)
	{
		p3 = 0;
		if (!_0024Tmd())
		{
			p3 = 10300;
			return false;
		}
		if (!_0024zmd())
		{
			p3 = 10301;
			return false;
		}
		if (_0024gZA._0024NjC() < _0024eZA.WeaponGrade)
		{
			p3 = 10306;
			return false;
		}
		CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo = _0024DZA._0024ZNd(p1, p2);
		if (characterDivineWeaponEnhanceUnitInfo == null)
		{
			p3 = 10304;
			return false;
		}
		if (p4 && !_0024Xmd(characterDivineWeaponEnhanceUnitInfo))
		{
			p3 = 10302;
			return false;
		}
		if (_0024Ymd(characterDivineWeaponEnhanceUnitInfo))
		{
			p3 = 10303;
			return false;
		}
		return true;
	}

	public bool _0024Umd(DivineWeaponEnhanceGroupType p1, int p2, out int p3)
	{
		if (!_0024umd(p1, p2, out p3))
		{
			return false;
		}
		_0024DZA._0024XNd(p1, p2);
		int p4 = 0;
		int p5 = 0;
		if (_0024gRb(out p4, out p5))
		{
			_0024DZA._0024YNd(DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Skill, 0, p5);
		}
		_0024GZA._0024bpC(_0024DZA._0024ZNd(p1, p2));
		GameEventDefault p6 = new GameEventDefault(GameEventIdDefine.DivineWeaponEnhance, _0024EZA._0024IJC(), (int)p1, p2);
		m_env._0024HOd(p6);
		if (p1 == DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Skill)
		{
			_0024IRb(0, _0024DZA._0024CSC());
		}
		p3 = 0;
		return true;
	}

	public void _0024vmd(int p1, int p2)
	{
		_0024DZA._0024yNd(p1, p2);
		int p3 = 0;
		int p4 = 0;
		if (_0024gRb(out p3, out p4))
		{
			_0024DZA._0024YNd(DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Skill, 0, p4);
		}
		_0024DZA._0024bod(p1, out var p5, out var p6);
		_0024GZA._0024bpC(_0024DZA._0024ZNd(p6, p5));
		GameEventDefault p7 = new GameEventDefault(GameEventIdDefine.DivineWeaponEnhance, _0024EZA._0024IJC(), (int)p6, p5);
		m_env._0024HOd(p7);
		if (p6 == DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Skill)
		{
			_0024IRb(0, _0024DZA._0024CSC());
		}
	}

	public CharacterDivineWeaponEnhanceUnitInfo _0024Vmd(int p1)
	{
		return _0024DZA._0024aod(p1);
	}

	public ConfigDataDivineWeaponEnhanceUnitLevelInfo _0024Wmd(DivineWeaponEnhanceGroupType p1, int p2)
	{
		CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo = _0024DZA._0024ZNd(p1, p2);
		if (characterDivineWeaponEnhanceUnitInfo == null)
		{
			return null;
		}
		if (_0024Ymd(characterDivineWeaponEnhanceUnitInfo))
		{
			return null;
		}
		return characterDivineWeaponEnhanceUnitInfo.GetLevelConf(characterDivineWeaponEnhanceUnitInfo.Level + 1);
	}

	public bool _0024xmd(int p1, out int p2)
	{
		p2 = 0;
		if (!_0024Tmd())
		{
			p2 = 10300;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(p1) == null)
		{
			p2 = 4405;
			return false;
		}
		if (!_0024fRb(p1))
		{
			p2 = 10309;
			return false;
		}
		for (int i = 0; i < _0024eZA.Achievements.Count; i++)
		{
			int num = _0024eZA.Achievements.get_Item(i);
			ILBStaticActorProcessingAchievement iLBStaticActorProcessingAchievement = _0024fZA._0024mLd(num);
			if (iLBStaticActorProcessingAchievement == null)
			{
				p2 = 10308;
				return false;
			}
			if (num == p1)
			{
				if (iLBStaticActorProcessingAchievement._0024GLd())
				{
					p2 = 10307;
					return false;
				}
				return true;
			}
			if (!_0024Zmd(num))
			{
				p2 = 10308;
				return false;
			}
		}
		p2 = int.MinValue;
		return false;
	}

	public bool _0024Xmd(CharacterDivineWeaponEnhanceUnitInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		foreach (DivineWeaponEnhanceUnitUnlockCond unlockCondition in p1.Config.UnlockConditions)
		{
			CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo = _0024DZA._0024aod(unlockCondition.UnitId);
			if (characterDivineWeaponEnhanceUnitInfo == null || characterDivineWeaponEnhanceUnitInfo.Level < unlockCondition.Level)
			{
				return false;
			}
		}
		return true;
	}

	public Dictionary<int, bool> _0024dMd()
	{
		Dictionary<int, bool> dictionary = new Dictionary<int, bool>();
		foreach (KeyValuePair<DivineWeaponEnhanceGroupType, List<ConfigDataDivineWeaponEnhanceUnitInfo>> item in _0024eZA.EnhanceGroupInfoDic)
		{
			for (int i = 0; i < item.Value.Count; i++)
			{
				ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo = item.Value.get_Item(i);
				if (configDataDivineWeaponEnhanceUnitInfo.UnitType == DivineWeaponEnhanceUnitType.DivineWeaponEnhanceUnitType_StarCrystalUnit)
				{
					CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo = _0024DZA._0024ZNd(item.Key, i);
					dictionary.set_Item(configDataDivineWeaponEnhanceUnitInfo.ID, characterDivineWeaponEnhanceUnitInfo != null && characterDivineWeaponEnhanceUnitInfo.Level > 0);
				}
			}
		}
		return dictionary;
	}

	public bool _0024ymd()
	{
		if (_0024eZA == null || !_0024DZA._0024zNd().HaveDivineWeapon())
		{
			return false;
		}
		return true;
	}

	public bool _0024zmd()
	{
		for (int i = 0; i < _0024eZA.Achievements.Count; i++)
		{
			if (!_0024Zmd(_0024eZA.Achievements.get_Item(i)))
			{
				return false;
			}
		}
		return true;
	}

	public bool _0024Zmd(int p1)
	{
		if (!_0024fRb(p1))
		{
			return false;
		}
		ILBStaticActorProcessingAchievement iLBStaticActorProcessingAchievement = _0024fZA._0024mLd(p1);
		if (iLBStaticActorProcessingAchievement == null || !iLBStaticActorProcessingAchievement._0024GLd())
		{
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(p1).DropReward != 0 && !iLBStaticActorProcessingAchievement._0024hLd())
		{
			return false;
		}
		return true;
	}

	public CharacterDivineWeaponInfo _0024aMd()
	{
		return _0024DZA._0024zNd();
	}

	public bool _0024AMd(DivineWeaponEnhanceGroupType p1, int p2)
	{
		CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo = _0024DZA._0024ZNd(p1, p2);
		if (characterDivineWeaponEnhanceUnitInfo == null)
		{
			return false;
		}
		return characterDivineWeaponEnhanceUnitInfo.Level > 0;
	}

	public bool _0024bMd()
	{
		int p = 0;
		int p2 = 0;
		if (_0024gRb(out p, out p2))
		{
			_0024DZA._0024YNd(DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Skill, 0, p2);
			return true;
		}
		return false;
	}

	public bool _0024Ymd(CharacterDivineWeaponEnhanceUnitInfo p1)
	{
		if (p1.Config.GroupType == DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Skill)
		{
			return p1.Level > 0;
		}
		return p1.GetLevelConf(p1.Level + 1) == null;
	}

	protected bool _0024eRb()
	{
		if (!_0024ymd())
		{
			return false;
		}
		if (_0024FZA._0024JNd().EnhanceLevel < _0024eZA.UnlockWeaponEnhanceLevel)
		{
			return false;
		}
		return true;
	}

	protected void _0024ERb()
	{
		if (_0024eZA.Achievements.Count > 0)
		{
			_0024fZA._0024OLd(_0024eZA.Achievements.get_Item(0));
		}
	}

	protected bool _0024fRb(int p1)
	{
		if (!_0024ymd())
		{
			return false;
		}
		return _0024eZA.Achievements.Contains(p1);
	}

	protected void _0024FRb(int p1)
	{
		if (!_0024ymd())
		{
			return;
		}
		RepeatedField<int> achievements = _0024eZA.Achievements;
		for (int i = 0; i < achievements.Count; i++)
		{
			if (achievements.get_Item(i) != p1)
			{
				continue;
			}
			if (i >= achievements.Count - 1)
			{
				_0024hZA._0024qMd((int num, int num2) =>
				{
					if (_0024ymd() && num == _0024EZA._0024IJC())
					{
						RepeatedField<int> achievements2 = _0024eZA.Achievements;
						for (int j = 0; j < achievements2.Count; j++)
						{
							if (achievements2.get_Item(j) == num2)
							{
								if (ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(num2).DropReward == 0)
								{
									_0024FRb(num2);
								}
								break;
							}
						}
					}
				});
				_0024hZA._0024rMd((int num, int p2) =>
				{
					if (_0024ymd() && num == _0024EZA._0024IJC())
					{
						_0024FRb(p2);
					}
				});
				_0024esb("StaticActorCompDivineWeapon achievement allComplete. charId:{0} achId:{1} userId:{2}", _0024EZA._0024IJC(), p1, m_env._0024oOd());
			}
			else
			{
				_0024fZA._0024OLd(achievements.get_Item(i + 1));
			}
			break;
		}
	}

	protected bool _0024gRb(out int p1, out int p2)
	{
		p1 = _0024DZA._0024CSC();
		p2 = 0;
		if (!_0024Tmd())
		{
			return false;
		}
		if (p1 <= 0)
		{
			return false;
		}
		p2 = 1;
		int num = _0024HZA._0024dPC();
		foreach (KeyValuePair<int, ConfigDataDivineWeaponSkillLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataDivineWeaponSkillLevelInfo())
		{
			if (num >= item.Value.NeedStarCrystalLevelSum)
			{
				p2 = Math.Max(p2, item.Key);
			}
		}
		return p1 != p2;
	}

	protected void _0024GRb(int p1)
	{
		// Found self-referencing delegate construction. Abort transformation to avoid stack overflow.
		if (_0024eRb())
		{
			_0024ERb();
			_0024hZA._0024tMd(_0024GRb);
			_0024esb("StaticActorCompDivineWeapon.OnWeaponEnhance DivineWeapon Unlock. charId:{0} divineWeaponId:{1} weaponEnhanceLevel:{2} userId:{3}", _0024EZA._0024IJC(), _0024eZA.ID, p1, m_env._0024oOd());
		}
	}

	protected void _0024hRb(int p1, int p2)
	{
		if (!_0024ymd() || p1 != _0024EZA._0024IJC())
		{
			return;
		}
		RepeatedField<int> achievements = _0024eZA.Achievements;
		for (int i = 0; i < achievements.Count; i++)
		{
			if (achievements.get_Item(i) == p2)
			{
				if (ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(p2).DropReward == 0)
				{
					_0024FRb(p2);
				}
				break;
			}
		}
	}

	protected void _0024HRb(int p1, int p2)
	{
		if (_0024ymd() && p1 == _0024EZA._0024IJC())
		{
			_0024FRb(p2);
		}
	}

	protected void _0024iRb(int p1, int p2, int p3)
	{
		if (_0024Tmd() && p1 == _0024EZA._0024IJC())
		{
			int p4 = 0;
			int p5 = 0;
			if (_0024gRb(out p4, out p5))
			{
				_0024DZA._0024YNd(DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Skill, 0, p5);
				_0024GZA._0024dpC();
				_0024IRb(p4, p5);
			}
		}
	}

	protected void _0024IRb(int p1, int p2)
	{
		if (_0024iZA != null)
		{
			_0024iZA(_0024EZA._0024IJC(), p1, p2);
		}
	}

	public void _0024BMd(DivineWeaponEnhanceGroupType p1, int p2, int p3)
	{
		CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo = _0024DZA._0024ZNd(p1, p2);
		if (characterDivineWeaponEnhanceUnitInfo != null)
		{
			p3 = Math.Max(0, p3);
			p3 = Math.Min(p3, characterDivineWeaponEnhanceUnitInfo.Config.UnitLevelInfos.Count);
			if (p1 == DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Skill)
			{
				p3 = 1;
			}
			_0024DZA._0024YNd(p1, p2, p3);
			_0024GZA._0024bpC(characterDivineWeaponEnhanceUnitInfo);
		}
	}

	public void _0024cMd()
	{
		_0024DZA._0024Aod();
		foreach (KeyValuePair<DivineWeaponEnhanceGroupType, List<CharacterDivineWeaponEnhanceUnitInfo>> item in _0024DZA._0024zNd().GroupTypeUnitInfosDict)
		{
			for (int i = 0; i < item.Value.Count; i++)
			{
				_0024GZA._0024bpC(item.Value.get_Item(i));
			}
		}
	}

	public void _0024CMd(int p1)
	{
		if (!_0024ymd())
		{
			return;
		}
		int weaponGrade = _0024eZA.WeaponGrade;
		while (_0024FZA._0024JNd().Grade < weaponGrade)
		{
			_0024FZA._0024fNd();
		}
		int p2 = 0;
		int p3 = 0;
		if (_0024gZA._0024MjC() < ConfigDataWeaponEnhanceInfo.WeaponEnhanceMaxLv)
		{
			_0024FZA._0024dNd(ConfigDataWeaponEnhanceInfo.WeaponEnhanceMaxLv, ref p2, out p3);
		}
		foreach (int achievement in _0024eZA.Achievements)
		{
			_0024fZA._0024OLd(achievement);
			if (!_0024Zmd(achievement))
			{
				_0024fZA._0024nLd(achievement);
				_0024fZA._0024sLd(achievement);
			}
		}
		_0024cMd();
		if (p1 == 0)
		{
			return;
		}
		foreach (KeyValuePair<DivineWeaponEnhanceGroupType, List<CharacterDivineWeaponEnhanceUnitInfo>> item in _0024DZA._0024zNd().GroupTypeUnitInfosDict)
		{
			for (int i = 0; i < item.Value.Count; i++)
			{
				_0024BMd(item.Key, i, 99);
			}
		}
	}
}
