using System;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public class LBGuildProcessingMissionBase : ILBGuildProcessingMissionBase
{
	protected readonly ConfigDataGuildMissionInfo m_config;

	protected readonly GuildMissionInfo m_readOnlyInfo;

	protected IGuildContextEnvBase m_contextEnvBase;

	[CompilerGenerated]
	private Action<ILBGuildProcessingMissionBase> _0024rf;

	[CompilerGenerated]
	private Action<ILBGuildProcessingMissionBase, int, int> _0024Rf;

	[CompilerGenerated]
	private Action<ILBGuildProcessingMissionBase> _0024sf;

	public event Action<ILBGuildProcessingMissionBase> EventOnGuildMissionEnd
	{
		[CompilerGenerated]
		add
		{
			Action<ILBGuildProcessingMissionBase> action = _0024rf;
			Action<ILBGuildProcessingMissionBase> action2;
			do
			{
				action2 = action;
				Action<ILBGuildProcessingMissionBase> value2 = (Action<ILBGuildProcessingMissionBase>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024rf, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ILBGuildProcessingMissionBase> action = _0024rf;
			Action<ILBGuildProcessingMissionBase> action2;
			do
			{
				action2 = action;
				Action<ILBGuildProcessingMissionBase> value2 = (Action<ILBGuildProcessingMissionBase>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024rf, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ILBGuildProcessingMissionBase, int, int> EventOnGuildMissionProgressUpdate
	{
		[CompilerGenerated]
		add
		{
			Action<ILBGuildProcessingMissionBase, int, int> action = _0024Rf;
			Action<ILBGuildProcessingMissionBase, int, int> action2;
			do
			{
				action2 = action;
				Action<ILBGuildProcessingMissionBase, int, int> value2 = (Action<ILBGuildProcessingMissionBase, int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Rf, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ILBGuildProcessingMissionBase, int, int> action = _0024Rf;
			Action<ILBGuildProcessingMissionBase, int, int> action2;
			do
			{
				action2 = action;
				Action<ILBGuildProcessingMissionBase, int, int> value2 = (Action<ILBGuildProcessingMissionBase, int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Rf, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<ILBGuildProcessingMissionBase> EventOnGuildMissionCompleted
	{
		[CompilerGenerated]
		add
		{
			Action<ILBGuildProcessingMissionBase> action = _0024sf;
			Action<ILBGuildProcessingMissionBase> action2;
			do
			{
				action2 = action;
				Action<ILBGuildProcessingMissionBase> value2 = (Action<ILBGuildProcessingMissionBase>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024sf, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ILBGuildProcessingMissionBase> action = _0024sf;
			Action<ILBGuildProcessingMissionBase> action2;
			do
			{
				action2 = action;
				Action<ILBGuildProcessingMissionBase> value2 = (Action<ILBGuildProcessingMissionBase>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024sf, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public LBGuildProcessingMissionBase(GuildMissionInfo p1, IGuildContextEnvBase p2)
	{
		m_readOnlyInfo = p1;
		m_config = ConfigDataLoader.Instance.GetConfigDataGuildMissionInfo(m_readOnlyInfo.MissionId);
		m_contextEnvBase = p2;
	}

	protected DateTime _0024kG()
	{
		return m_contextEnvBase.GetCurrDateTime();
	}

	public int _0024pCC()
	{
		return m_config.ID;
	}

	public int _0024PCC()
	{
		return m_readOnlyInfo.FromScheduleId;
	}

	public DateTime _0024qCC()
	{
		return m_readOnlyInfo.EndTime;
	}

	public ConfigDataGuildMissionInfo _0024QCC()
	{
		return m_config;
	}

	public bool _0024rCC()
	{
		return m_readOnlyInfo.IsCompleted;
	}

	public bool _0024RCC(string p1)
	{
		return m_readOnlyInfo.GetRewardMembers.Contains(p1);
	}

	public void _0024sCC()
	{
		if (_0024kG() > _0024qCC())
		{
			_0024mG();
		}
	}

	public int _0024SCC()
	{
		return _0024lG(0, m_config.CompleteCondList.get_Item(0));
	}

	public int _0024tCC()
	{
		return _0024LG(m_config.CompleteCondList.get_Item(0));
	}

	public void _0024TCC(int p1)
	{
		if (_0024QCC().CompleteCondList.Count > 0)
		{
			GuildMissionCompleteCondInfo p2 = _0024QCC().CompleteCondList.get_Item(0);
			int num = _0024LG(p2);
			if (p1 > num)
			{
				p1 = num;
			}
			if (p1 < 0)
			{
				p1 = 0;
			}
			_0024nG(0, p1);
			if (_0024KG())
			{
				_0024MG();
			}
		}
	}

	public bool _0024KG()
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			GuildMissionCompleteCondInfo guildMissionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (_0024lG(i, guildMissionCompleteCondInfo) < _0024LG(guildMissionCompleteCondInfo))
			{
				return false;
			}
		}
		return true;
	}

	protected int _0024lG(int p1, GuildMissionCompleteCondInfo p2)
	{
		GuildMissionCompleteCondType condType = p2.CondType;
		if ((uint)(condType - 1) <= 8u)
		{
			return m_readOnlyInfo.CompleteCondProgress.get_Item(p1);
		}
		throw new ArgumentOutOfRangeException();
	}

	protected int _0024LG(GuildMissionCompleteCondInfo p1)
	{
		GuildMissionCompleteCondType condType = p1.CondType;
		if ((uint)(condType - 1) <= 8u)
		{
			return p1.P1;
		}
		throw new ArgumentOutOfRangeException();
	}

	protected void _0024mG()
	{
		if (_0024rf != null)
		{
			_0024rf(this);
		}
	}

	protected void _0024MG()
	{
		if (_0024sf != null)
		{
			_0024sf(this);
		}
	}

	protected void _0024nG(int p1, int p2)
	{
		if (_0024Rf != null)
		{
			_0024Rf(this, p1, p2);
		}
	}
}
