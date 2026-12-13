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

	private List<ILBStaticActorProcessingAchievement> _0024zYA = new List<ILBStaticActorProcessingAchievement>();

	private static readonly List<ILBStaticActorProcessingAchievement> _0024ZYA = new List<ILBStaticActorProcessingAchievement>();

	private StaticActorSourceFromType _0024azA;

	[CompilerGenerated]
	private Action<int, int> _0024AzA;

	[CompilerGenerated]
	private Action<int, int> _0024bzA;

	[CompilerGenerated]
	private Action<int> _0024BzA;

	public event Action<int, int> EventOnAchievementCompleted
	{
		[CompilerGenerated]
		add
		{
			Action<int, int> action = _0024AzA;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024AzA, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, int> action = _0024AzA;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024AzA, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int, int> EventOnAchievementGetReward
	{
		[CompilerGenerated]
		add
		{
			Action<int, int> action = _0024bzA;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024bzA, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, int> action = _0024bzA;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024bzA, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int> EventOnAchievementProgressUpdate
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024BzA;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024BzA, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024BzA;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024BzA, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public StaticActorCompAchievement(IStaticActorCompOwner _1, IStaticActorAchievementDataContainer _1, StaticActorSourceFromType _1)
		: base(_1)
	{
		m_dc = _1;
		_0024azA = _1;
	}

	public override bool _0024dnC()
	{
		if (!base._0024dnC())
		{
			return false;
		}
		m_commonActorCompBasic = m_owner._0024SGd();
		m_commonActorCompEquip = m_owner._0024RGd();
		return true;
	}

	public override bool _0024DnC()
	{
		if (!base._0024DnC())
		{
			return false;
		}
		_0024zYA.Clear();
		if (_0024IQb())
		{
			_0024jQb();
			m_owner._0024QNd()._0024KLd(() =>
			{
				int num = m_owner._0024SGd()._0024MIC();
				ConfigDataCharacterFootprintAchievementInfo configDataCharacterFootprintAchievementInfo = ConfigDataLoader.Instance.GetConfigDataCharacterFootprintAchievementInfo(num);
				if (configDataCharacterFootprintAchievementInfo != null && configDataCharacterFootprintAchievementInfo.AchievementGroups.Count > 0)
				{
					foreach (int achievementGroup in configDataCharacterFootprintAchievementInfo.AchievementGroups)
					{
						ConfigDataFootprintAchievementGroupInfo configDataFootprintAchievementGroupInfo = ConfigDataLoader.Instance.GetConfigDataFootprintAchievementGroupInfo(achievementGroup);
						if (m_commonActorCompBasic._0024bFC() >= configDataFootprintAchievementGroupInfo.CharacterLevel)
						{
							foreach (int achievement in configDataFootprintAchievementGroupInfo.Achievements)
							{
								if (_0024kKd(achievement) == null)
								{
									_0024MKd(achievement);
								}
							}
						}
					}
				}
			});
		}
		return true;
	}

	private bool _0024IQb()
	{
		return _0024azA == StaticActorSourceFromType.Character;
	}

	protected virtual LBStaticActorProcessingAchievement _0024QKd(CharacterAchievementInfo _1)
	{
		LBStaticActorProcessingAchievement lBStaticActorProcessingAchievement = new LBStaticActorProcessingAchievement(_1, this, m_owner._0024VNd(), m_owner._0024vNd());
		if (!_1.IsCompleted)
		{
			m_env._0024ENd(lBStaticActorProcessingAchievement);
		}
		return lBStaticActorProcessingAchievement;
	}

	protected virtual CharacterAchievementInfo _0024rKd(int _1, int _1 = 0)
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

	public void _0024IKd(int _1)
	{
		_0024kKd(_1)?._0024FKd();
	}

	public IEnumerable<ILBStaticActorProcessingAchievement> _0024jKd()
	{
		return _0024zYA;
	}

	public IEnumerable<ILBStaticActorProcessingAchievement> _0024JKd(CharacterAchievementType _1)
	{
		List<ILBStaticActorProcessingAchievement> list = null;
		foreach (ILBStaticActorProcessingAchievement item in _0024jKd())
		{
			if (item._0024CKd().Type == _1)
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
		return _0024ZYA;
	}

	public ILBStaticActorProcessingAchievement _0024kKd(int _1)
	{
		foreach (ILBStaticActorProcessingAchievement item in _0024zYA)
		{
			if (item._0024cKd() == _1)
			{
				return item;
			}
		}
		return null;
	}

	public void _0024KKd()
	{
		List<int> list = new List<int>();
		foreach (ILBStaticActorProcessingAchievement item in _0024jKd())
		{
			if (!item._0024EKd())
			{
				list.Add(item._0024cKd());
			}
		}
		foreach (int item2 in list)
		{
			_0024kKd(item2)?._0024gKd();
		}
	}

	public bool _0024lKd(int _1)
	{
		ILBStaticActorProcessingAchievement iLBStaticActorProcessingAchievement = _0024kKd(_1);
		if (iLBStaticActorProcessingAchievement == null)
		{
			return false;
		}
		if (iLBStaticActorProcessingAchievement._0024EKd())
		{
			return false;
		}
		iLBStaticActorProcessingAchievement._0024gKd();
		return true;
	}

	public int _0024LKd()
	{
		return m_dc._0024OMd();
	}

	public void _0024mKd(int _1, GameFunctionType _1, string _1)
	{
		m_dc._0024pMd(_1);
		m_env._0024LNd().OutputMockMoneyOperateLog(MockCurrencyType.MockCurrencyType_Footprint, _1, m_dc._0024OMd(), _1, _1);
	}

	public bool _0024MKd(int _1, int _1 = 0)
	{
		if (!_0024IQb())
		{
			return false;
		}
		if (_0024kKd(_1) != null)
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
			_0024LQb(_1);
		}
		CharacterAchievementInfo characterAchievementInfo = _0024rKd(_1, _1);
		m_dc._0024mMd(characterAchievementInfo);
		LBStaticActorProcessingAchievement lBStaticActorProcessingAchievement = _0024QKd(characterAchievementInfo);
		_0024zYA.Add(lBStaticActorProcessingAchievement);
		lBStaticActorProcessingAchievement._0024hKd();
		return true;
	}

	public bool _0024nKd(int _1)
	{
		return _0024kKd(_1)?._0024GKd() ?? false;
	}

	public bool _0024NKd()
	{
		foreach (ILBStaticActorProcessingAchievement item in _0024jKd())
		{
			item._0024GKd();
		}
		return true;
	}

	public void _0024OKd()
	{
		foreach (ILBStaticActorProcessingAchievement item in _0024zYA)
		{
			m_env._0024fNd(item as IGameEventPipeListener);
			m_dc._0024LMd(item._0024cKd());
		}
		_0024zYA.Clear();
	}

	public bool _0024oKd(int _1)
	{
		ILBStaticActorProcessingAchievement iLBStaticActorProcessingAchievement = _0024kKd(_1);
		if (iLBStaticActorProcessingAchievement == null)
		{
			return false;
		}
		_0024zYA.Remove(iLBStaticActorProcessingAchievement);
		m_env._0024fNd(iLBStaticActorProcessingAchievement as IGameEventPipeListener);
		m_dc._0024LMd(_1);
		_0024Wrb("StaticActorCompAchievement.RemoveProcessingAchievement charId:{0} achievementId:{1} userId:{2}", m_commonActorCompBasic._0024MIC(), _1, m_env._0024mNd());
		return true;
	}

	private void _0024jQb()
	{
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		foreach (CharacterAchievementInfo item in m_dc._0024lMd())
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
			m_dc._0024LMd(item2);
		}
		foreach (int item3 in list)
		{
			_0024mQb(item3);
		}
		foreach (CharacterAchievementInfo item4 in m_dc._0024lMd())
		{
			if (ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(item4.AchievementId) != null)
			{
				LBStaticActorProcessingAchievement lBStaticActorProcessingAchievement = _0024QKd(item4);
				_0024zYA.Add(lBStaticActorProcessingAchievement);
				lBStaticActorProcessingAchievement._0024hKd();
			}
		}
	}

	public virtual void _0024pKd(int _1)
	{
		m_dc._0024kMd(_1);
		ILBStaticActorProcessingAchievement iLBStaticActorProcessingAchievement = _0024kKd(_1);
		m_env._0024fNd(iLBStaticActorProcessingAchievement as IGameEventPipeListener);
		m_env._0024FNd(new GameEventDefault(GameEventIdDefine.CharacterAchievementReached, m_commonActorCompBasic._0024MIC(), _1));
		_0024JQb(m_commonActorCompBasic._0024MIC(), _1);
	}

	public virtual void _0024PKd(int _1, int _1)
	{
		m_dc._0024nMd(_1, _1);
		_0024KQb(m_commonActorCompBasic._0024MIC());
	}

	public virtual void _0024qKd(int _1)
	{
		ConfigDataCharacterAchievementInfo configDataCharacterAchievementInfo = ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(_1);
		if (configDataCharacterAchievementInfo == null)
		{
			_0024Xrb("Character AchievementId Invalid, id:{0}", _1);
			return;
		}
		m_dc._0024KMd(_1);
		if (configDataCharacterAchievementInfo.Footprint > 0)
		{
			string text = $"{m_commonActorCompBasic._0024MIC()}_{_1}";
			_0024mKd(configDataCharacterAchievementInfo.Footprint, GameFunctionType.GameFunctionType_CharacterStargazing, text);
		}
		_0024kQb(m_commonActorCompBasic._0024MIC(), _1);
		m_env._0024FNd(new GameEventDefault(GameEventIdDefine.CharacterAchievementGetReward, m_commonActorCompBasic._0024MIC(), _1));
		_0024Wrb("StaticActorCompAchievement.OnAchievementGetReward charId:{0} achievementId:{1} userId:{2}", m_commonActorCompBasic._0024MIC(), _1, m_env._0024mNd());
	}

	private void _0024JQb(int _1, int _1)
	{
		if (_0024AzA != null)
		{
			_0024AzA(_1, _1);
		}
	}

	private void _0024kQb(int _1, int _1)
	{
		if (_0024bzA != null)
		{
			_0024bzA(_1, _1);
		}
	}

	private void _0024KQb(int _1)
	{
		if (_0024BzA != null)
		{
			_0024BzA(_1);
		}
	}

	protected void _0024lQb()
	{
		int num = m_owner._0024SGd()._0024MIC();
		ConfigDataCharacterFootprintAchievementInfo configDataCharacterFootprintAchievementInfo = ConfigDataLoader.Instance.GetConfigDataCharacterFootprintAchievementInfo(num);
		if (configDataCharacterFootprintAchievementInfo == null || configDataCharacterFootprintAchievementInfo.AchievementGroups.Count <= 0)
		{
			return;
		}
		foreach (int achievementGroup in configDataCharacterFootprintAchievementInfo.AchievementGroups)
		{
			ConfigDataFootprintAchievementGroupInfo configDataFootprintAchievementGroupInfo = ConfigDataLoader.Instance.GetConfigDataFootprintAchievementGroupInfo(achievementGroup);
			if (m_commonActorCompBasic._0024bFC() < configDataFootprintAchievementGroupInfo.CharacterLevel)
			{
				continue;
			}
			foreach (int achievement in configDataFootprintAchievementGroupInfo.Achievements)
			{
				if (_0024kKd(achievement) == null)
				{
					_0024MKd(achievement);
				}
			}
		}
	}

	private void _0024LQb(int _1)
	{
		ConfigDataCharacterAchievementInfo configDataCharacterAchievementInfo = ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(_1);
		if (configDataCharacterAchievementInfo != null && (configDataCharacterAchievementInfo.CompleteType == CharacterAchievementCompleteType.CharacterAchievementCompleteType_AchievementComplete || configDataCharacterAchievementInfo.CompleteType == CharacterAchievementCompleteType.CharacterAchievementCompleteType_AchievementAnyComplete))
		{
			if (configDataCharacterAchievementInfo.P1 != 0)
			{
				_0024MKd(configDataCharacterAchievementInfo.P1, _1);
			}
			if (configDataCharacterAchievementInfo.P2 != 0)
			{
				_0024MKd(configDataCharacterAchievementInfo.P2, _1);
			}
			if (configDataCharacterAchievementInfo.P3 != 0)
			{
				_0024MKd(configDataCharacterAchievementInfo.P3, _1);
			}
			if (configDataCharacterAchievementInfo.P4 != 0)
			{
				_0024MKd(configDataCharacterAchievementInfo.P4, _1);
			}
		}
	}

	private void _0024mQb(int _1)
	{
		ConfigDataCharacterAchievementInfo configDataCharacterAchievementInfo = ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(_1);
		if (configDataCharacterAchievementInfo != null && (configDataCharacterAchievementInfo.CompleteType == CharacterAchievementCompleteType.CharacterAchievementCompleteType_AchievementComplete || configDataCharacterAchievementInfo.CompleteType == CharacterAchievementCompleteType.CharacterAchievementCompleteType_AchievementAnyComplete))
		{
			if (configDataCharacterAchievementInfo.P1 != 0)
			{
				m_dc._0024oMd(configDataCharacterAchievementInfo.P1, _1);
			}
			if (configDataCharacterAchievementInfo.P2 != 0)
			{
				m_dc._0024oMd(configDataCharacterAchievementInfo.P2, _1);
			}
			if (configDataCharacterAchievementInfo.P3 != 0)
			{
				m_dc._0024oMd(configDataCharacterAchievementInfo.P3, _1);
			}
			if (configDataCharacterAchievementInfo.P4 != 0)
			{
				m_dc._0024oMd(configDataCharacterAchievementInfo.P4, _1);
			}
		}
	}
}
