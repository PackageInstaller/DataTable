using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public abstract class GuildCompMomentBase : GuildCompBase, IGuildCompMomentBase, IGuildCompBase, IGuildMomentBase
{
	protected IGuildMomentDataContainerBase m_dcBase;

	protected IGuildCompEventDispatcherBase m_compEventDispatcherBase;

	protected DateTime m_lastTickTime = DateTime.MinValue;

	[CompilerGenerated]
	private Action<string, MomentOfAssistDelegateMission> _0024Sf;

	[CompilerGenerated]
	private Action<string, MomentOfCooperateDelegateMission> _0024tf;

	public event Action<string, MomentOfAssistDelegateMission> EventOnAssistSharedDelegateMission
	{
		[CompilerGenerated]
		add
		{
			Action<string, MomentOfAssistDelegateMission> action = _0024Sf;
			Action<string, MomentOfAssistDelegateMission> action2;
			do
			{
				action2 = action;
				Action<string, MomentOfAssistDelegateMission> value2 = (Action<string, MomentOfAssistDelegateMission>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Sf, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string, MomentOfAssistDelegateMission> action = _0024Sf;
			Action<string, MomentOfAssistDelegateMission> action2;
			do
			{
				action2 = action;
				Action<string, MomentOfAssistDelegateMission> value2 = (Action<string, MomentOfAssistDelegateMission>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Sf, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<string, MomentOfCooperateDelegateMission> EventOnAssistCooperateDelegateMission
	{
		[CompilerGenerated]
		add
		{
			Action<string, MomentOfCooperateDelegateMission> action = _0024tf;
			Action<string, MomentOfCooperateDelegateMission> action2;
			do
			{
				action2 = action;
				Action<string, MomentOfCooperateDelegateMission> value2 = (Action<string, MomentOfCooperateDelegateMission>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024tf, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string, MomentOfCooperateDelegateMission> action = _0024tf;
			Action<string, MomentOfCooperateDelegateMission> action2;
			do
			{
				action2 = action;
				Action<string, MomentOfCooperateDelegateMission> value2 = (Action<string, MomentOfCooperateDelegateMission>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024tf, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	protected GuildCompMomentBase(IGuildCompOwner _1, IGuildMomentDataContainerBase _1)
		: base(_1)
	{
		m_dcBase = _1;
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_compEventDispatcherBase = m_owner._0024oXc();
		return true;
	}

	public override bool Tick()
	{
		DateTime dateTime = m_owner._0024lXc()._0024gWc();
		if (dateTime >= m_lastTickTime)
		{
			List<ulong> list = new List<ulong>();
			foreach (GuildMomentInfo item in _0024dXc())
			{
				if (_0024nG(item, dateTime))
				{
					list.Add(item.Seq);
				}
			}
			foreach (ulong item2 in list)
			{
				m_dcBase._0024tYc(item2);
			}
			m_lastTickTime = dateTime.AddSeconds(10.0);
		}
		return true;
	}

	public override bool PostInit()
	{
		if (!base.PostInit())
		{
			return false;
		}
		m_compEventDispatcherBase._0024QWc((GuildMemberInfo guildMemberInfo, GuildMemberQuitReasonType guildMemberQuitReasonType) =>
		{
			List<ulong> list = new List<ulong>();
			foreach (GuildMomentInfo item in _0024dXc())
			{
				if (item.UserId == guildMemberInfo.UserId)
				{
					list.Add(item.Seq);
				}
			}
			foreach (ulong item2 in list)
			{
				m_dcBase._0024tYc(item2);
			}
		});
		m_owner._0024oXc()._0024pWc(() =>
		{
		});
		return true;
	}

	public IEnumerable<GuildMomentInfo> _0024dXc()
	{
		return m_dcBase._0024TYc();
	}

	public GuildMomentInfo _0024DXc(ulong _1)
	{
		return m_dcBase._0024SYc(_1);
	}

	public MomentOfAssistDelegateMission _0024eXc(string _1, int _1)
	{
		foreach (GuildMomentInfo item in _0024dXc())
		{
			if (item.MomentType == GuildMomentType.AssistDelegateMission)
			{
				MomentOfAssistDelegateMission momentOfAssistDelegateMission = item as MomentOfAssistDelegateMission;
				if (momentOfAssistDelegateMission.UserId == _1 && momentOfAssistDelegateMission.DelegateMissionId == _1)
				{
					return momentOfAssistDelegateMission;
				}
			}
		}
		return null;
	}

	public MomentOfCooperateDelegateMission _0024EXc(string _1, int _1)
	{
		foreach (GuildMomentInfo item in _0024dXc())
		{
			if (item.MomentType == GuildMomentType.CooperateDelegateMission)
			{
				MomentOfCooperateDelegateMission momentOfCooperateDelegateMission = item as MomentOfCooperateDelegateMission;
				if (momentOfCooperateDelegateMission.UserId == _1 && momentOfCooperateDelegateMission.DelegateMissionId == _1)
				{
					return momentOfCooperateDelegateMission;
				}
			}
		}
		return null;
	}

	public int _0024fXc()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildAssistMaxCount);
	}

	public bool _0024FXc(MomentOfAssistDelegateMission _1)
	{
		return _1.AssistMembers.Count >= _0024fXc();
	}

	public bool _0024gXc(string _1, ulong _1, out int _1)
	{
		_1 = 0;
		GuildMomentInfo guildMomentInfo = m_dcBase._0024SYc(_1);
		if (guildMomentInfo == null)
		{
			_1 = 6135;
			return false;
		}
		if (guildMomentInfo.MomentType != GuildMomentType.AssistDelegateMission)
		{
			_1 = 6135;
			return false;
		}
		if (_1 == guildMomentInfo.UserId)
		{
			_1 = 6138;
			return false;
		}
		MomentOfAssistDelegateMission momentOfAssistDelegateMission = guildMomentInfo as MomentOfAssistDelegateMission;
		if (momentOfAssistDelegateMission.AssistMembers.Contains(_1))
		{
			_1 = 6143;
			return false;
		}
		if (_0024FXc(momentOfAssistDelegateMission))
		{
			_1 = 6144;
			return false;
		}
		m_dcBase._0024UYc(momentOfAssistDelegateMission.Seq, _1);
		if (_0024FXc(momentOfAssistDelegateMission))
		{
			m_dcBase._0024tYc(momentOfAssistDelegateMission.Seq);
		}
		m_owner._0024NXc()._0024vWc(new GameEventDefault(GameEventIdDefine.AssistSharedDelegateMission));
		if (_0024Sf != null)
		{
			_0024Sf(_1, momentOfAssistDelegateMission);
		}
		return true;
	}

	public bool _0024GXc(string _1, ulong _1, int _1, out int _1)
	{
		_1 = 0;
		GuildMomentInfo guildMomentInfo = _0024DXc(_1);
		if (guildMomentInfo == null)
		{
			_1 = 6108;
			return false;
		}
		if (!(guildMomentInfo is MomentOfCooperateDelegateMission momentOfCooperateDelegateMission))
		{
			_1 = 6108;
			return false;
		}
		if (momentOfCooperateDelegateMission.UserId == _1)
		{
			_1 = 6145;
			return false;
		}
		if (!string.IsNullOrEmpty(momentOfCooperateDelegateMission.AssistUser))
		{
			if (momentOfCooperateDelegateMission.AssistUser == _1)
			{
				_1 = 6164;
			}
			else
			{
				_1 = 6108;
			}
			return false;
		}
		m_dcBase._0024vYc(_1, _1);
		m_dcBase._0024tYc(_1);
		m_owner._0024NXc()._0024vWc(new GameEventDefault(GameEventIdDefine.AssistCooperateDelegateMission, _1));
		if (_0024tf != null)
		{
			_0024tf(_1, momentOfCooperateDelegateMission);
		}
		return true;
	}

	public bool _0024hXc(GuildMomentInfo _1)
	{
		_0024NG();
		if (!m_dcBase._0024sYc(_1))
		{
			return false;
		}
		DebugUtility._0024Odb("Guild AddMomentInfo GuildId={0} Type={1} Seq={2} UserId={3}", m_owner._0024lXc()._0024aWc(), _1.MomentType, _1.Seq, _1.UserId);
		return true;
	}

	protected bool _0024nG(GuildMomentInfo _1, DateTime _1)
	{
		if (_1.MomentType == GuildMomentType.AssistDelegateMission)
		{
			if (!(_1 is MomentOfAssistDelegateMission { IsPending: false } momentOfAssistDelegateMission))
			{
				return false;
			}
			ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(momentOfAssistDelegateMission.DelegateMissionId);
			if (configDataDelegateMissionInfo != null)
			{
				int completeTime = configDataDelegateMissionInfo.CompleteTime;
				int count = momentOfAssistDelegateMission.AssistMembers.Count;
				int num = completeTime - count * ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildAssistSharedDelegateMissionDesTime);
				if ((_1 - momentOfAssistDelegateMission.SendTime).TotalMinutes >= (double)(num - 3))
				{
					return true;
				}
			}
		}
		return false;
	}

	protected virtual void _0024HXc(GuildMemberInfo _1, GuildMemberQuitReasonType _1)
	{
		List<ulong> list = new List<ulong>();
		foreach (GuildMomentInfo item in _0024dXc())
		{
			if (item.UserId == _1.UserId)
			{
				list.Add(item.Seq);
			}
		}
		foreach (ulong item2 in list)
		{
			m_dcBase._0024tYc(item2);
		}
	}

	private void _0024NG()
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildMomentMaxCount);
		int num = 10;
		while (m_dcBase._0024TYc().Count >= configDataConfigableConstInt)
		{
			GuildMomentInfo guildMomentInfo = m_dcBase._0024TYc().FirstOrDefault();
			if (guildMomentInfo != null)
			{
				m_dcBase._0024tYc(guildMomentInfo.Seq);
				num--;
				if (num <= 0)
				{
					break;
				}
				continue;
			}
			break;
		}
	}

	protected void _0024oG()
	{
	}
}
