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

	protected GuildCompMomentBase(IGuildCompOwner p1, IGuildMomentDataContainerBase p2)
		: base(p1)
	{
		m_dcBase = p2;
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_compEventDispatcherBase = m_owner._0024fdC();
		return true;
	}

	public override bool Tick()
	{
		DateTime dateTime = m_owner._0024cdC()._0024xBC();
		if (dateTime >= m_lastTickTime)
		{
			List<ulong> list = new List<ulong>();
			foreach (GuildMomentInfo item in _0024uCC())
			{
				if (_0024NG(item, dateTime))
				{
					list.Add(item.Seq);
				}
			}
			foreach (ulong item2 in list)
			{
				m_dcBase._0024keC(item2);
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
		m_compEventDispatcherBase._0024HcC((GuildMemberInfo p1, GuildMemberQuitReasonType p2) =>
		{
			List<ulong> list = new List<ulong>();
			foreach (GuildMomentInfo item in _0024uCC())
			{
				if (item.UserId == p1.UserId)
				{
					list.Add(item.Seq);
				}
			}
			foreach (ulong item2 in list)
			{
				m_dcBase._0024keC(item2);
			}
		});
		m_owner._0024fdC()._0024gcC(() =>
		{
		});
		return true;
	}

	public IEnumerable<GuildMomentInfo> _0024uCC()
	{
		return m_dcBase._0024KeC();
	}

	public GuildMomentInfo _0024UCC(ulong p1)
	{
		return m_dcBase._0024JeC(p1);
	}

	public MomentOfAssistDelegateMission _0024vCC(string p1, int p2)
	{
		foreach (GuildMomentInfo item in _0024uCC())
		{
			if (item.MomentType == GuildMomentType.AssistDelegateMission)
			{
				MomentOfAssistDelegateMission momentOfAssistDelegateMission = item as MomentOfAssistDelegateMission;
				if (momentOfAssistDelegateMission.UserId == p1 && momentOfAssistDelegateMission.DelegateMissionId == p2)
				{
					return momentOfAssistDelegateMission;
				}
			}
		}
		return null;
	}

	public MomentOfCooperateDelegateMission _0024VCC(string p1, int p2)
	{
		foreach (GuildMomentInfo item in _0024uCC())
		{
			if (item.MomentType == GuildMomentType.CooperateDelegateMission)
			{
				MomentOfCooperateDelegateMission momentOfCooperateDelegateMission = item as MomentOfCooperateDelegateMission;
				if (momentOfCooperateDelegateMission.UserId == p1 && momentOfCooperateDelegateMission.DelegateMissionId == p2)
				{
					return momentOfCooperateDelegateMission;
				}
			}
		}
		return null;
	}

	public int _0024wCC()
	{
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildAssistMaxCount);
	}

	public bool _0024WCC(MomentOfAssistDelegateMission p1)
	{
		return p1.AssistMembers.Count >= _0024wCC();
	}

	public bool _0024xCC(string p1, ulong p2, out int p3)
	{
		p3 = 0;
		GuildMomentInfo guildMomentInfo = m_dcBase._0024JeC(p2);
		if (guildMomentInfo == null)
		{
			p3 = 6135;
			return false;
		}
		if (guildMomentInfo.MomentType != GuildMomentType.AssistDelegateMission)
		{
			p3 = 6135;
			return false;
		}
		if (p1 == guildMomentInfo.UserId)
		{
			p3 = 6138;
			return false;
		}
		MomentOfAssistDelegateMission momentOfAssistDelegateMission = guildMomentInfo as MomentOfAssistDelegateMission;
		if (momentOfAssistDelegateMission.AssistMembers.Contains(p1))
		{
			p3 = 6143;
			return false;
		}
		if (_0024WCC(momentOfAssistDelegateMission))
		{
			p3 = 6144;
			return false;
		}
		m_dcBase._0024LeC(momentOfAssistDelegateMission.Seq, p1);
		if (_0024WCC(momentOfAssistDelegateMission))
		{
			m_dcBase._0024keC(momentOfAssistDelegateMission.Seq);
		}
		m_owner._0024EdC()._0024mcC(new GameEventDefault(GameEventIdDefine.AssistSharedDelegateMission));
		if (_0024Sf != null)
		{
			_0024Sf(p1, momentOfAssistDelegateMission);
		}
		return true;
	}

	public bool _0024XCC(string p1, ulong p2, int p3, out int p4)
	{
		p4 = 0;
		GuildMomentInfo guildMomentInfo = _0024UCC(p2);
		if (guildMomentInfo == null)
		{
			p4 = 6108;
			return false;
		}
		if (!(guildMomentInfo is MomentOfCooperateDelegateMission momentOfCooperateDelegateMission))
		{
			p4 = 6108;
			return false;
		}
		if (momentOfCooperateDelegateMission.UserId == p1)
		{
			p4 = 6145;
			return false;
		}
		if (!string.IsNullOrEmpty(momentOfCooperateDelegateMission.AssistUser))
		{
			if (momentOfCooperateDelegateMission.AssistUser == p1)
			{
				p4 = 6164;
			}
			else
			{
				p4 = 6108;
			}
			return false;
		}
		m_dcBase._0024meC(p2, p1);
		m_dcBase._0024keC(p2);
		m_owner._0024EdC()._0024mcC(new GameEventDefault(GameEventIdDefine.AssistCooperateDelegateMission, p3));
		if (_0024tf != null)
		{
			_0024tf(p1, momentOfCooperateDelegateMission);
		}
		return true;
	}

	public bool _0024yCC(GuildMomentInfo p1)
	{
		_0024oG();
		if (!m_dcBase._0024jeC(p1))
		{
			return false;
		}
		DebugUtility._0024VDb("Guild AddMomentInfo GuildId={0} Type={1} Seq={2} UserId={3}", m_owner._0024cdC()._0024rBC(), p1.MomentType, p1.Seq, p1.UserId);
		return true;
	}

	protected bool _0024NG(GuildMomentInfo p1, DateTime p2)
	{
		if (p1.MomentType == GuildMomentType.AssistDelegateMission)
		{
			if (!(p1 is MomentOfAssistDelegateMission { IsPending: false } momentOfAssistDelegateMission))
			{
				return false;
			}
			ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(momentOfAssistDelegateMission.DelegateMissionId);
			if (configDataDelegateMissionInfo != null)
			{
				int completeTime = configDataDelegateMissionInfo.CompleteTime;
				int count = momentOfAssistDelegateMission.AssistMembers.Count;
				int num = completeTime - count * ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildAssistSharedDelegateMissionDesTime);
				if ((p2 - momentOfAssistDelegateMission.SendTime).TotalMinutes >= (double)(num - 3))
				{
					return true;
				}
			}
		}
		return false;
	}

	protected virtual void _0024YCC(GuildMemberInfo p1, GuildMemberQuitReasonType p2)
	{
		List<ulong> list = new List<ulong>();
		foreach (GuildMomentInfo item in _0024uCC())
		{
			if (item.UserId == p1.UserId)
			{
				list.Add(item.Seq);
			}
		}
		foreach (ulong item2 in list)
		{
			m_dcBase._0024keC(item2);
		}
	}

	private void _0024oG()
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildMomentMaxCount);
		int num = 10;
		while (m_dcBase._0024KeC().Count >= configDataConfigableConstInt)
		{
			GuildMomentInfo guildMomentInfo = m_dcBase._0024KeC().FirstOrDefault();
			if (guildMomentInfo != null)
			{
				m_dcBase._0024keC(guildMomentInfo.Seq);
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

	protected void _0024OG()
	{
	}
}
