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

	private List<ILBStaticActorProcessingAchievement> _0024WzA = new List<ILBStaticActorProcessingAchievement>();

	private static readonly List<ILBStaticActorProcessingAchievement> _0024xzA = new List<ILBStaticActorProcessingAchievement>();

	private StaticActorSourceFromType _0024XzA;

	[CompilerGenerated]
	private Action<int, int> _0024yzA;

	[CompilerGenerated]
	private Action<int, int> _0024YzA;

	[CompilerGenerated]
	private Action<int> _0024zzA;

	public event Action<int, int> EventOnAchievementCompleted
	{
		[CompilerGenerated]
		add
		{
			Action<int, int> action = _0024yzA;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024yzA, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, int> action = _0024yzA;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024yzA, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int, int> EventOnAchievementGetReward
	{
		[CompilerGenerated]
		add
		{
			Action<int, int> action = _0024YzA;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024YzA, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, int> action = _0024YzA;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024YzA, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int> EventOnAchievementProgressUpdate
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024zzA;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024zzA, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024zzA;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024zzA, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public StaticActorCompAchievement(IStaticActorCompOwner p1, IStaticActorAchievementDataContainer p2, StaticActorSourceFromType p3)
		: base(p1)
	{
		m_dc = p2;
		_0024XzA = p3;
	}

	public override bool _0024BoC()
	{
		if (!base._0024BoC())
		{
			return false;
		}
		m_commonActorCompBasic = m_owner._0024UHd();
		m_commonActorCompEquip = m_owner._0024THd();
		return true;
	}

	public override bool _0024coC()
	{
		if (!base._0024coC())
		{
			return false;
		}
		_0024WzA.Clear();
		if (_0024qrb())
		{
			_0024Qrb();
			m_owner._0024SOd()._0024MMd(() =>
			{
				int p = m_owner._0024UHd()._0024IJC();
				ConfigDataCharacterFootprintAchievementInfo configDataCharacterFootprintAchievementInfo = ConfigDataLoader.Instance.GetConfigDataCharacterFootprintAchievementInfo(p);
				if (configDataCharacterFootprintAchievementInfo != null && configDataCharacterFootprintAchievementInfo.AchievementGroups.Count > 0)
				{
					foreach (int achievementGroup in configDataCharacterFootprintAchievementInfo.AchievementGroups)
					{
						ConfigDataFootprintAchievementGroupInfo configDataFootprintAchievementGroupInfo = ConfigDataLoader.Instance.GetConfigDataFootprintAchievementGroupInfo(achievementGroup);
						if (m_commonActorCompBasic._0024WgC() >= configDataFootprintAchievementGroupInfo.CharacterLevel)
						{
							foreach (int achievement in configDataFootprintAchievementGroupInfo.Achievements)
							{
								if (_0024mLd(achievement) == null)
								{
									_0024OLd(achievement);
								}
							}
						}
					}
				}
			});
		}
		return true;
	}

	private bool _0024qrb()
	{
		return _0024XzA == StaticActorSourceFromType.Character;
	}

	protected virtual LBStaticActorProcessingAchievement _0024SLd(CharacterAchievementInfo p1)
	{
		LBStaticActorProcessingAchievement lBStaticActorProcessingAchievement = new LBStaticActorProcessingAchievement(p1, this, m_owner._0024XOd(), m_owner._0024xOd());
		if (!p1.IsCompleted)
		{
			m_env._0024GOd(lBStaticActorProcessingAchievement);
		}
		return lBStaticActorProcessingAchievement;
	}

	protected virtual CharacterAchievementInfo _0024tLd(int p1, int p2 = 0)
	{
		return new CharacterAchievementInfo
		{
			AchievementId = p1,
			IsGetReward = false,
			IsCompleted = false,
			Progress = 0,
			ParentAchievementId = p2
		};
	}

	public void _0024KLd(int p1)
	{
		_0024mLd(p1)?._0024HLd();
	}

	public IEnumerable<ILBStaticActorProcessingAchievement> _0024lLd()
	{
		return _0024WzA;
	}

	public IEnumerable<ILBStaticActorProcessingAchievement> _0024LLd(CharacterAchievementType p1)
	{
		List<ILBStaticActorProcessingAchievement> list = null;
		foreach (ILBStaticActorProcessingAchievement item in _0024lLd())
		{
			if (item._0024ELd().Type == p1)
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
		return _0024xzA;
	}

	public ILBStaticActorProcessingAchievement _0024mLd(int p1)
	{
		foreach (ILBStaticActorProcessingAchievement item in _0024WzA)
		{
			if (item._0024eLd() == p1)
			{
				return item;
			}
		}
		return null;
	}

	public void _0024MLd()
	{
		List<int> list = new List<int>();
		foreach (ILBStaticActorProcessingAchievement item in _0024lLd())
		{
			if (!item._0024GLd())
			{
				list.Add(item._0024eLd());
			}
		}
		foreach (int item2 in list)
		{
			_0024mLd(item2)?._0024iLd();
		}
	}

	public bool _0024nLd(int p1)
	{
		ILBStaticActorProcessingAchievement iLBStaticActorProcessingAchievement = _0024mLd(p1);
		if (iLBStaticActorProcessingAchievement == null)
		{
			return false;
		}
		if (iLBStaticActorProcessingAchievement._0024GLd())
		{
			return false;
		}
		iLBStaticActorProcessingAchievement._0024iLd();
		return true;
	}

	public int _0024NLd()
	{
		return m_dc._0024QNd();
	}

	public void _0024oLd(int p1, GameFunctionType p2, string p3)
	{
		m_dc._0024rNd(p1);
		m_env._0024NOd().OutputMockMoneyOperateLog(MockCurrencyType.MockCurrencyType_Footprint, p1, m_dc._0024QNd(), p2, p3);
	}

	public bool _0024OLd(int p1, int p2 = 0)
	{
		if (!_0024qrb())
		{
			return false;
		}
		if (_0024mLd(p1) != null)
		{
			return false;
		}
		ConfigDataCharacterAchievementInfo configDataCharacterAchievementInfo = ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(p1);
		if (configDataCharacterAchievementInfo == null)
		{
			return false;
		}
		if (configDataCharacterAchievementInfo.CompleteType == CharacterAchievementCompleteType.CharacterAchievementCompleteType_AchievementComplete || configDataCharacterAchievementInfo.CompleteType == CharacterAchievementCompleteType.CharacterAchievementCompleteType_AchievementAnyComplete)
		{
			_0024trb(p1);
		}
		CharacterAchievementInfo p3 = _0024tLd(p1, p2);
		m_dc._0024oNd(p3);
		LBStaticActorProcessingAchievement lBStaticActorProcessingAchievement = _0024SLd(p3);
		_0024WzA.Add(lBStaticActorProcessingAchievement);
		lBStaticActorProcessingAchievement._0024jLd();
		return true;
	}

	public bool _0024pLd(int p1)
	{
		return _0024mLd(p1)?._0024ILd() ?? false;
	}

	public bool _0024PLd()
	{
		foreach (ILBStaticActorProcessingAchievement item in _0024lLd())
		{
			item._0024ILd();
		}
		return true;
	}

	public void _0024QLd()
	{
		foreach (ILBStaticActorProcessingAchievement item in _0024WzA)
		{
			m_env._0024hOd(item as IGameEventPipeListener);
			m_dc._0024NNd(item._0024eLd());
		}
		_0024WzA.Clear();
	}

	public bool _0024qLd(int p1)
	{
		ILBStaticActorProcessingAchievement iLBStaticActorProcessingAchievement = _0024mLd(p1);
		if (iLBStaticActorProcessingAchievement == null)
		{
			return false;
		}
		_0024WzA.Remove(iLBStaticActorProcessingAchievement);
		m_env._0024hOd(iLBStaticActorProcessingAchievement as IGameEventPipeListener);
		m_dc._0024NNd(p1);
		_0024esb("StaticActorCompAchievement.RemoveProcessingAchievement charId:{0} achievementId:{1} userId:{2}", m_commonActorCompBasic._0024IJC(), p1, m_env._0024oOd());
		return true;
	}

	private void _0024Qrb()
	{
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		foreach (CharacterAchievementInfo item in m_dc._0024nNd())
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
			m_dc._0024NNd(item2);
		}
		foreach (int item3 in list)
		{
			_0024Trb(item3);
		}
		foreach (CharacterAchievementInfo item4 in m_dc._0024nNd())
		{
			if (ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(item4.AchievementId) != null)
			{
				LBStaticActorProcessingAchievement lBStaticActorProcessingAchievement = _0024SLd(item4);
				_0024WzA.Add(lBStaticActorProcessingAchievement);
				lBStaticActorProcessingAchievement._0024jLd();
			}
		}
	}

	public virtual void _0024rLd(int p1)
	{
		m_dc._0024mNd(p1);
		ILBStaticActorProcessingAchievement iLBStaticActorProcessingAchievement = _0024mLd(p1);
		m_env._0024hOd(iLBStaticActorProcessingAchievement as IGameEventPipeListener);
		m_env._0024HOd(new GameEventDefault(GameEventIdDefine.CharacterAchievementReached, m_commonActorCompBasic._0024IJC(), p1));
		_0024rrb(m_commonActorCompBasic._0024IJC(), p1);
	}

	public virtual void _0024RLd(int p1, int p2)
	{
		m_dc._0024pNd(p1, p2);
		_0024srb(m_commonActorCompBasic._0024IJC());
	}

	public virtual void _0024sLd(int p1)
	{
		ConfigDataCharacterAchievementInfo configDataCharacterAchievementInfo = ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(p1);
		if (configDataCharacterAchievementInfo == null)
		{
			_0024fsb("Character AchievementId Invalid, id:{0}", p1);
			return;
		}
		m_dc._0024MNd(p1);
		if (configDataCharacterAchievementInfo.Footprint > 0)
		{
			string p2 = $"{m_commonActorCompBasic._0024IJC()}_{p1}";
			_0024oLd(configDataCharacterAchievementInfo.Footprint, GameFunctionType.GameFunctionType_CharacterStargazing, p2);
		}
		_0024Rrb(m_commonActorCompBasic._0024IJC(), p1);
		m_env._0024HOd(new GameEventDefault(GameEventIdDefine.CharacterAchievementGetReward, m_commonActorCompBasic._0024IJC(), p1));
		_0024esb("StaticActorCompAchievement.OnAchievementGetReward charId:{0} achievementId:{1} userId:{2}", m_commonActorCompBasic._0024IJC(), p1, m_env._0024oOd());
	}

	private void _0024rrb(int p1, int p2)
	{
		if (_0024yzA != null)
		{
			_0024yzA(p1, p2);
		}
	}

	private void _0024Rrb(int p1, int p2)
	{
		if (_0024YzA != null)
		{
			_0024YzA(p1, p2);
		}
	}

	private void _0024srb(int p1)
	{
		if (_0024zzA != null)
		{
			_0024zzA(p1);
		}
	}

	protected void _0024Srb()
	{
		int p = m_owner._0024UHd()._0024IJC();
		ConfigDataCharacterFootprintAchievementInfo configDataCharacterFootprintAchievementInfo = ConfigDataLoader.Instance.GetConfigDataCharacterFootprintAchievementInfo(p);
		if (configDataCharacterFootprintAchievementInfo == null || configDataCharacterFootprintAchievementInfo.AchievementGroups.Count <= 0)
		{
			return;
		}
		foreach (int achievementGroup in configDataCharacterFootprintAchievementInfo.AchievementGroups)
		{
			ConfigDataFootprintAchievementGroupInfo configDataFootprintAchievementGroupInfo = ConfigDataLoader.Instance.GetConfigDataFootprintAchievementGroupInfo(achievementGroup);
			if (m_commonActorCompBasic._0024WgC() < configDataFootprintAchievementGroupInfo.CharacterLevel)
			{
				continue;
			}
			foreach (int achievement in configDataFootprintAchievementGroupInfo.Achievements)
			{
				if (_0024mLd(achievement) == null)
				{
					_0024OLd(achievement);
				}
			}
		}
	}

	private void _0024trb(int p1)
	{
		ConfigDataCharacterAchievementInfo configDataCharacterAchievementInfo = ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(p1);
		if (configDataCharacterAchievementInfo != null && (configDataCharacterAchievementInfo.CompleteType == CharacterAchievementCompleteType.CharacterAchievementCompleteType_AchievementComplete || configDataCharacterAchievementInfo.CompleteType == CharacterAchievementCompleteType.CharacterAchievementCompleteType_AchievementAnyComplete))
		{
			if (configDataCharacterAchievementInfo.P1 != 0)
			{
				_0024OLd(configDataCharacterAchievementInfo.P1, p1);
			}
			if (configDataCharacterAchievementInfo.P2 != 0)
			{
				_0024OLd(configDataCharacterAchievementInfo.P2, p1);
			}
			if (configDataCharacterAchievementInfo.P3 != 0)
			{
				_0024OLd(configDataCharacterAchievementInfo.P3, p1);
			}
			if (configDataCharacterAchievementInfo.P4 != 0)
			{
				_0024OLd(configDataCharacterAchievementInfo.P4, p1);
			}
		}
	}

	private void _0024Trb(int p1)
	{
		ConfigDataCharacterAchievementInfo configDataCharacterAchievementInfo = ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(p1);
		if (configDataCharacterAchievementInfo != null && (configDataCharacterAchievementInfo.CompleteType == CharacterAchievementCompleteType.CharacterAchievementCompleteType_AchievementComplete || configDataCharacterAchievementInfo.CompleteType == CharacterAchievementCompleteType.CharacterAchievementCompleteType_AchievementAnyComplete))
		{
			if (configDataCharacterAchievementInfo.P1 != 0)
			{
				m_dc._0024qNd(configDataCharacterAchievementInfo.P1, p1);
			}
			if (configDataCharacterAchievementInfo.P2 != 0)
			{
				m_dc._0024qNd(configDataCharacterAchievementInfo.P2, p1);
			}
			if (configDataCharacterAchievementInfo.P3 != 0)
			{
				m_dc._0024qNd(configDataCharacterAchievementInfo.P3, p1);
			}
			if (configDataCharacterAchievementInfo.P4 != 0)
			{
				m_dc._0024qNd(configDataCharacterAchievementInfo.P4, p1);
			}
		}
	}
}
