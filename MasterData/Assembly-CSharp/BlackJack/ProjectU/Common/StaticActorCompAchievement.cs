using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class StaticActorCompAchievement : StaticActorCompBase, IStaticActorCompAchievement, IStaticActorAchievement
{
	protected IStaticActorAchievementDataContainer m_dc;

	protected ICommonActorCompBasic m_commonActorCompBasic;

	protected ICommonActorCompEquip m_commonActorCompEquip;

	private List<ILBStaticActorProcessingAchievement> _0024ixA = new List<ILBStaticActorProcessingAchievement>();

	private static readonly List<ILBStaticActorProcessingAchievement> _0024IxA = new List<ILBStaticActorProcessingAchievement>();

	private StaticActorSourceFromType _0024jxA;

	[CompilerGenerated]
	private Action<int, int> _0024JxA;

	[CompilerGenerated]
	private Action<int, int> _0024kxA;

	[CompilerGenerated]
	private Action<int> _0024KxA;

	public event Action<int, int> EventOnAchievementCompleted
	{
		[CompilerGenerated]
		add
		{
			Action<int, int> action = _0024JxA;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024JxA, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, int> action = _0024JxA;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024JxA, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int, int> EventOnAchievementGetReward
	{
		[CompilerGenerated]
		add
		{
			Action<int, int> action = _0024kxA;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024kxA, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, int> action = _0024kxA;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024kxA, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int> EventOnAchievementProgressUpdate
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024KxA;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024KxA, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024KxA;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024KxA, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public StaticActorCompAchievement(IStaticActorCompOwner _1, IStaticActorAchievementDataContainer _1, StaticActorSourceFromType _1)
		: base(_1)
	{
		m_dc = _1;
		_0024jxA = _1;
	}

	public override bool _0024GIC()
	{
		if (!base._0024GIC())
		{
			return false;
		}
		m_commonActorCompBasic = m_owner._0024Qcd();
		m_commonActorCompEquip = m_owner._0024Pcd();
		return true;
	}

	public override bool _0024hIC()
	{
		if (!base._0024hIC())
		{
			return false;
		}
		_0024ixA.Clear();
		if (_0024fQb())
		{
			_0024FQb();
			m_owner._0024Njd()._0024ihd(() =>
			{
				int num = m_owner._0024Qcd()._0024QeC();
				ConfigDataCharacterFootprintAchievementInfo configDataCharacterFootprintAchievementInfo = ConfigDataLoader.Instance.GetConfigDataCharacterFootprintAchievementInfo(num);
				if (configDataCharacterFootprintAchievementInfo != null && configDataCharacterFootprintAchievementInfo.AchievementGroups.Count > 0)
				{
					foreach (int achievementGroup in configDataCharacterFootprintAchievementInfo.AchievementGroups)
					{
						ConfigDataFootprintAchievementGroupInfo configDataFootprintAchievementGroupInfo = ConfigDataLoader.Instance.GetConfigDataFootprintAchievementGroupInfo(achievementGroup);
						if (m_commonActorCompBasic._0024fbC() >= configDataFootprintAchievementGroupInfo.CharacterLevel)
						{
							foreach (int achievement in configDataFootprintAchievementGroupInfo.Achievements)
							{
								if (_0024Hgd(achievement) == null)
								{
									_0024kgd(achievement);
								}
							}
						}
					}
				}
			});
		}
		return true;
	}

	private bool _0024fQb()
	{
		return _0024jxA == StaticActorSourceFromType.Character;
	}

	protected virtual LBStaticActorProcessingAchievement _0024ogd(CharacterAchievementInfo _1)
	{
		LBStaticActorProcessingAchievement lBStaticActorProcessingAchievement = new LBStaticActorProcessingAchievement(_1, this, m_owner._0024Sjd(), m_owner._0024sjd());
		if (!_1.IsCompleted)
		{
			m_env._0024Bjd(lBStaticActorProcessingAchievement);
		}
		return lBStaticActorProcessingAchievement;
	}

	protected virtual CharacterAchievementInfo _0024Ogd(int _1, int _1 = 0)
	{
		return new CharacterAchievementInfo
		{
			AchievementId = _1,
			IsGetReward = false,
			IsCompleted = false,
			Progress = 0,
			ParentAchievementId = _1
		};
	}

	public void _0024ggd(int _1)
	{
		_0024Hgd(_1)?._0024dgd();
	}

	public IEnumerable<ILBStaticActorProcessingAchievement> _0024Ggd()
	{
		return _0024ixA;
	}

	public IEnumerable<ILBStaticActorProcessingAchievement> _0024hgd(CharacterAchievementType _1)
	{
		List<ILBStaticActorProcessingAchievement> list = null;
		foreach (ILBStaticActorProcessingAchievement item in _0024Ggd())
		{
			if (item._0024agd().Type == _1)
			{
				if (list == null)
				{
					list = new List<ILBStaticActorProcessingAchievement>();
				}
				list.Add(item);
			}
		}
		if (list != null)
		{
			return list;
		}
		return _0024IxA;
	}

	public ILBStaticActorProcessingAchievement _0024Hgd(int _1)
	{
		foreach (ILBStaticActorProcessingAchievement item in _0024ixA)
		{
			if (item._0024ZFd() == _1)
			{
				return item;
			}
		}
		return null;
	}

	public void _0024igd()
	{
		List<int> list = new List<int>();
		foreach (ILBStaticActorProcessingAchievement item in _0024Ggd())
		{
			if (!item._0024cgd())
			{
				list.Add(item._0024ZFd());
			}
		}
		foreach (int item2 in list)
		{
			_0024Hgd(item2)?._0024Dgd();
		}
	}

	public bool _0024Igd(int _1)
	{
		ILBStaticActorProcessingAchievement iLBStaticActorProcessingAchievement = _0024Hgd(_1);
		if (iLBStaticActorProcessingAchievement == null)
		{
			return false;
		}
		if (iLBStaticActorProcessingAchievement._0024cgd())
		{
			return false;
		}
		iLBStaticActorProcessingAchievement._0024Dgd();
		return true;
	}

	public int _0024jgd()
	{
		return m_dc._0024Lid();
	}

	public void _0024Jgd(int _1, GameFunctionType _1, string _1)
	{
		m_dc._0024mid(_1);
		m_env._0024Ijd().OutputMockMoneyOperateLog(MockCurrencyType.MockCurrencyType_Footprint, _1, m_dc._0024Lid(), _1, _1);
	}

	public bool _0024kgd(int _1, int _1 = 0)
	{
		if (!_0024fQb())
		{
			return false;
		}
		if (_0024Hgd(_1) != null)
		{
			return false;
		}
		ConfigDataCharacterAchievementInfo configDataCharacterAchievementInfo = ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(_1);
		if (configDataCharacterAchievementInfo == null)
		{
			return false;
		}
		if (configDataCharacterAchievementInfo.CompleteType == CharacterAchievementCompleteType.CharacterAchievementCompleteType_AchievementComplete || configDataCharacterAchievementInfo.CompleteType == CharacterAchievementCompleteType.CharacterAchievementCompleteType_AchievementAnyComplete)
		{
			_0024iQb(_1);
		}
		CharacterAchievementInfo characterAchievementInfo = _0024Ogd(_1, _1);
		m_dc._0024jid(characterAchievementInfo);
		LBStaticActorProcessingAchievement lBStaticActorProcessingAchievement = _0024ogd(characterAchievementInfo);
		_0024ixA.Add(lBStaticActorProcessingAchievement);
		lBStaticActorProcessingAchievement._0024Egd();
		return true;
	}

	public bool _0024Kgd(int _1)
	{
		return _0024Hgd(_1)?._0024egd() ?? false;
	}

	public bool _0024lgd()
	{
		foreach (ILBStaticActorProcessingAchievement item in _0024Ggd())
		{
			item._0024egd();
		}
		return true;
	}

	public void _0024mgd()
	{
		foreach (ILBStaticActorProcessingAchievement item in _0024ixA)
		{
			m_env._0024cjd(item as IGameEventPipeListener);
			m_dc._0024Iid(item._0024ZFd());
		}
		_0024ixA.Clear();
	}

	public bool _0024Lgd(int _1)
	{
		ILBStaticActorProcessingAchievement iLBStaticActorProcessingAchievement = _0024Hgd(_1);
		if (iLBStaticActorProcessingAchievement == null)
		{
			return false;
		}
		_0024ixA.Remove(iLBStaticActorProcessingAchievement);
		m_env._0024cjd(iLBStaticActorProcessingAchievement as IGameEventPipeListener);
		m_dc._0024Iid(_1);
		_0024Trb("StaticActorCompAchievement.RemoveProcessingAchievement charId:{0} achievementId:{1} userId:{2}", m_commonActorCompBasic._0024QeC(), _1, m_env._0024jjd());
		return true;
	}

	private void _0024FQb()
	{
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		foreach (CharacterAchievementInfo item in m_dc._0024iid())
		{
			ConfigDataCharacterAchievementInfo configDataCharacterAchievementInfo = ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(item.AchievementId);
			if (configDataCharacterAchievementInfo == null)
			{
				list2.Add(item.AchievementId);
			}
			else if (configDataCharacterAchievementInfo.CompleteType == CharacterAchievementCompleteType.CharacterAchievementCompleteType_AchievementComplete || configDataCharacterAchievementInfo.CompleteType == CharacterAchievementCompleteType.CharacterAchievementCompleteType_AchievementAnyComplete)
			{
				list.Add(item.AchievementId);
			}
		}
		foreach (int item2 in list2)
		{
			m_dc._0024Iid(item2);
		}
		foreach (int item3 in list)
		{
			_0024IQb(item3);
		}
		foreach (CharacterAchievementInfo item4 in m_dc._0024iid())
		{
			if (ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(item4.AchievementId) != null)
			{
				LBStaticActorProcessingAchievement lBStaticActorProcessingAchievement = _0024ogd(item4);
				_0024ixA.Add(lBStaticActorProcessingAchievement);
				lBStaticActorProcessingAchievement._0024Egd();
			}
		}
	}

	public virtual void _0024Mgd(int _1)
	{
		m_dc._0024hid(_1);
		ILBStaticActorProcessingAchievement iLBStaticActorProcessingAchievement = _0024Hgd(_1);
		m_env._0024cjd(iLBStaticActorProcessingAchievement as IGameEventPipeListener);
		m_env._0024Cjd(new GameEventDefault(GameEventIdDefine.CharacterAchievementReached, m_commonActorCompBasic._0024QeC(), _1));
		_0024gQb(m_commonActorCompBasic._0024QeC(), _1);
	}

	public virtual void _0024ngd(int _1, int _1)
	{
		m_dc._0024kid(_1, _1);
		_0024hQb(m_commonActorCompBasic._0024QeC());
	}

	public virtual void _0024Ngd(int _1)
	{
		ConfigDataCharacterAchievementInfo configDataCharacterAchievementInfo = ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(_1);
		if (configDataCharacterAchievementInfo == null)
		{
			_0024Urb("Character AchievementId Invalid, id:{0}", _1);
			return;
		}
		m_dc._0024Hid(_1);
		if (configDataCharacterAchievementInfo.Footprint > 0)
		{
			string text = $"{m_commonActorCompBasic._0024QeC()}_{_1}";
			_0024Jgd(configDataCharacterAchievementInfo.Footprint, GameFunctionType.GameFunctionType_CharacterStargazing, text);
		}
		_0024GQb(m_commonActorCompBasic._0024QeC(), _1);
		m_env._0024Cjd(new GameEventDefault(GameEventIdDefine.CharacterAchievementGetReward, m_commonActorCompBasic._0024QeC(), _1));
		_0024Trb("StaticActorCompAchievement.OnAchievementGetReward charId:{0} achievementId:{1} userId:{2}", m_commonActorCompBasic._0024QeC(), _1, m_env._0024jjd());
	}

	private void _0024gQb(int _1, int _1)
	{
		if (_0024JxA != null)
		{
			_0024JxA(_1, _1);
		}
	}

	private void _0024GQb(int _1, int _1)
	{
		if (_0024kxA != null)
		{
			_0024kxA(_1, _1);
		}
	}

	private void _0024hQb(int _1)
	{
		if (_0024KxA != null)
		{
			_0024KxA(_1);
		}
	}

	protected void _0024HQb()
	{
		int num = m_owner._0024Qcd()._0024QeC();
		ConfigDataCharacterFootprintAchievementInfo configDataCharacterFootprintAchievementInfo = ConfigDataLoader.Instance.GetConfigDataCharacterFootprintAchievementInfo(num);
		if (configDataCharacterFootprintAchievementInfo == null || configDataCharacterFootprintAchievementInfo.AchievementGroups.Count <= 0)
		{
			return;
		}
		foreach (int achievementGroup in configDataCharacterFootprintAchievementInfo.AchievementGroups)
		{
			ConfigDataFootprintAchievementGroupInfo configDataFootprintAchievementGroupInfo = ConfigDataLoader.Instance.GetConfigDataFootprintAchievementGroupInfo(achievementGroup);
			if (m_commonActorCompBasic._0024fbC() < configDataFootprintAchievementGroupInfo.CharacterLevel)
			{
				continue;
			}
			foreach (int achievement in configDataFootprintAchievementGroupInfo.Achievements)
			{
				if (_0024Hgd(achievement) == null)
				{
					_0024kgd(achievement);
				}
			}
		}
	}

	private void _0024iQb(int _1)
	{
		ConfigDataCharacterAchievementInfo configDataCharacterAchievementInfo = ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(_1);
		if (configDataCharacterAchievementInfo != null && (configDataCharacterAchievementInfo.CompleteType == CharacterAchievementCompleteType.CharacterAchievementCompleteType_AchievementComplete || configDataCharacterAchievementInfo.CompleteType == CharacterAchievementCompleteType.CharacterAchievementCompleteType_AchievementAnyComplete))
		{
			if (configDataCharacterAchievementInfo.P1 != 0)
			{
				_0024kgd(configDataCharacterAchievementInfo.P1, _1);
			}
			if (configDataCharacterAchievementInfo.P2 != 0)
			{
				_0024kgd(configDataCharacterAchievementInfo.P2, _1);
			}
			if (configDataCharacterAchievementInfo.P3 != 0)
			{
				_0024kgd(configDataCharacterAchievementInfo.P3, _1);
			}
			if (configDataCharacterAchievementInfo.P4 != 0)
			{
				_0024kgd(configDataCharacterAchievementInfo.P4, _1);
			}
		}
	}

	private void _0024IQb(int _1)
	{
		ConfigDataCharacterAchievementInfo configDataCharacterAchievementInfo = ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(_1);
		if (configDataCharacterAchievementInfo != null && (configDataCharacterAchievementInfo.CompleteType == CharacterAchievementCompleteType.CharacterAchievementCompleteType_AchievementComplete || configDataCharacterAchievementInfo.CompleteType == CharacterAchievementCompleteType.CharacterAchievementCompleteType_AchievementAnyComplete))
		{
			if (configDataCharacterAchievementInfo.P1 != 0)
			{
				m_dc._0024lid(configDataCharacterAchievementInfo.P1, _1);
			}
			if (configDataCharacterAchievementInfo.P2 != 0)
			{
				m_dc._0024lid(configDataCharacterAchievementInfo.P2, _1);
			}
			if (configDataCharacterAchievementInfo.P3 != 0)
			{
				m_dc._0024lid(configDataCharacterAchievementInfo.P3, _1);
			}
			if (configDataCharacterAchievementInfo.P4 != 0)
			{
				m_dc._0024lid(configDataCharacterAchievementInfo.P4, _1);
			}
		}
	}
}
