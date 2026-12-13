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

	public LBGuildProcessingMissionBase(GuildMissionInfo _1, IGuildContextEnvBase _1)
	{
		m_readOnlyInfo = _1;
		m_config = ConfigDataLoader.Instance.GetConfigDataGuildMissionInfo(m_readOnlyInfo.MissionId);
		m_contextEnvBase = _1;
	}

	protected DateTime _0024JG()
	{
		return m_contextEnvBase.GetCurrDateTime();
	}

	public int _0024yxc()
	{
		return m_config.ID;
	}

	public int _0024Yxc()
	{
		return m_readOnlyInfo.FromScheduleId;
	}

	public DateTime _0024zxc()
	{
		return m_readOnlyInfo.EndTime;
	}

	public ConfigDataGuildMissionInfo _0024Zxc()
	{
		return m_config;
	}

	public bool _0024aXc()
	{
		return m_readOnlyInfo.IsCompleted;
	}

	public bool _0024AXc(string _1)
	{
		return m_readOnlyInfo.GetRewardMembers.Contains(_1);
	}

	public void _0024bXc()
	{
		if (_0024JG() > _0024zxc())
		{
			_0024LG();
		}
	}

	public int _0024BXc()
	{
		return _0024KG(0, m_config.CompleteCondList.get_Item(0));
	}

	public int _0024cXc()
	{
		return _0024lG(m_config.CompleteCondList.get_Item(0));
	}

	public void _0024CXc(int _1)
	{
		if (_0024Zxc().CompleteCondList.Count > 0)
		{
			GuildMissionCompleteCondInfo guildMissionCompleteCondInfo = _0024Zxc().CompleteCondList.get_Item(0);
			int num = _0024lG(guildMissionCompleteCondInfo);
			if (_1 > num)
			{
				_1 = num;
			}
			if (_1 < 0)
			{
				_1 = 0;
			}
			_0024MG(0, _1);
			if (_0024kG())
			{
				_0024mG();
			}
		}
	}

	public bool _0024kG()
	{
		for (int i = 0; i < m_config.CompleteCondList.Count; i++)
		{
			GuildMissionCompleteCondInfo guildMissionCompleteCondInfo = m_config.CompleteCondList.get_Item(i);
			if (_0024KG(i, guildMissionCompleteCondInfo) < _0024lG(guildMissionCompleteCondInfo))
			{
				return false;
			}
		}
		return true;
	}

	protected int _0024KG(int _1, GuildMissionCompleteCondInfo _1)
	{
		GuildMissionCompleteCondType condType = _1.CondType;
		if ((uint)(condType - 1) <= 8u)
		{
			return m_readOnlyInfo.CompleteCondProgress.get_Item(_1);
		}
		throw new ArgumentOutOfRangeException();
	}

	protected int _0024lG(GuildMissionCompleteCondInfo _1)
	{
		GuildMissionCompleteCondType condType = _1.CondType;
		if ((uint)(condType - 1) <= 8u)
		{
			return _1.P1;
		}
		throw new ArgumentOutOfRangeException();
	}

	protected void _0024LG()
	{
		if (_0024rf != null)
		{
			_0024rf(this);
		}
	}

	protected void _0024mG()
	{
		if (_0024sf != null)
		{
			_0024sf(this);
		}
	}

	protected void _0024MG(int _1, int _1)
	{
		if (_0024Rf != null)
		{
			_0024Rf(this, _1, _1);
		}
	}
}
