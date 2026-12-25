using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.Guild.Base;

public abstract class GuildCompMissionBase : GuildCompBase, IGuildCompMissionBase, IGuildCompBase, IGuildMissionBase
{
	protected List<ILBGuildProcessingMissionBase> m_processingMissions = new List<ILBGuildProcessingMissionBase>();

	protected List<int> m_tickGuildMission = new List<int>();

	protected IGuildMissionDataContainerBase m_dcBase;

	protected IGuildContextEnvBase m_contextEnvBase;

	protected IGuildCompEventPipeBase m_compEventPipeBase;

	protected IGuildCompBasicBase m_compBasicBase;

	protected IGuildCompMembersBase m_compMembersBase;

	protected GuildCompMissionBase(IGuildCompOwner p1, IGuildMissionDataContainerBase p2, IGuildContextEnvBase p3)
		: base(p1)
	{
		m_dcBase = p2;
		m_contextEnvBase = p3;
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_compEventPipeBase = m_owner._0024EdC();
		m_compBasicBase = m_owner._0024cdC();
		m_compMembersBase = m_owner._0024CdC();
		return true;
	}

	public override bool PostInit()
	{
		if (!base.PostInit())
		{
			return false;
		}
		m_processingMissions.Clear();
		List<int> list = new List<int>();
		foreach (GuildMissionInfo item in m_dcBase._0024FeC())
		{
			if (ConfigDataLoader.Instance.GetConfigDataGuildMissionInfo(item.MissionId) == null)
			{
				DebugUtility._0024wDb("Guild GetConfigDataGuildMissionInfo Failed,ID={0}", item.MissionId);
				list.Add(item.MissionId);
			}
			else
			{
				ILBGuildProcessingMissionBase p = _0024nCC(item);
				_0024iG(p);
			}
		}
		foreach (int item2 in list)
		{
			m_dcBase._0024GeC(item2);
		}
		return true;
	}

	public override bool Tick()
	{
		m_tickGuildMission.Clear();
		foreach (ILBGuildProcessingMissionBase processingMission in m_processingMissions)
		{
			m_tickGuildMission.Add(processingMission._0024pCC());
		}
		foreach (int item in m_tickGuildMission)
		{
			_0024jG(item)?._0024sCC();
		}
		return true;
	}

	public List<ILBGuildProcessingMissionBase> _0024KCC()
	{
		return m_processingMissions;
	}

	public bool _0024lCC(string p1, int p2, bool p3, out int p4)
	{
		p4 = 0;
		if (ConfigDataLoader.Instance.GetConfigDataGuildMissionInfo(p2) == null)
		{
			p4 = -33;
			return false;
		}
		GuildMemberInfo guildMemberInfo = m_compMembersBase._0024ACC(p1);
		if (guildMemberInfo == null)
		{
			p4 = 6110;
			return false;
		}
		if (!p3)
		{
			DateTime dateTime = m_compBasicBase._0024xBC();
			DateTime joinTime = guildMemberInfo.JoinTime;
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildMissionGetCD);
			if (joinTime.AddMinutes(configDataConfigableConstInt) >= dateTime)
			{
				p4 = 6169;
				return false;
			}
		}
		ILBGuildProcessingMissionBase iLBGuildProcessingMissionBase = _0024jG(p2);
		if (iLBGuildProcessingMissionBase == null)
		{
			p4 = 6132;
			return false;
		}
		if (!iLBGuildProcessingMissionBase._0024rCC())
		{
			p4 = 6146;
			return false;
		}
		if (iLBGuildProcessingMissionBase._0024RCC(p1))
		{
			p4 = 6147;
			return false;
		}
		return true;
	}

	public void _0024LCC(int p1, string p2)
	{
		m_dcBase._0024ieC(p1, p2);
	}

	public bool _0024mCC(int p1, DateTime p2, int p3, int p4, out int p5, out ILBGuildProcessingMissionBase p6)
	{
		p5 = 0;
		p6 = _0024jG(p1);
		if (p6 != null)
		{
			p5 = 6159;
			return false;
		}
		ConfigDataGuildMissionInfo configDataGuildMissionInfo = ConfigDataLoader.Instance.GetConfigDataGuildMissionInfo(p1);
		if (configDataGuildMissionInfo == null)
		{
			DebugUtility._0024WDb("Invalid MissionId:{0}", p1);
			p5 = -33;
			return false;
		}
		GuildMissionInfo guildMissionInfo = new GuildMissionInfo
		{
			MissionId = p1,
			EndTime = p2.AddMinutes(p3),
			IsCompleted = false,
			FromScheduleId = p4
		};
		guildMissionInfo.CompleteCondProgress.AddRange(Enumerable.Repeat(0, configDataGuildMissionInfo.CompleteCondList.Count));
		DebugUtility._0024VDb("Guild Accept Mission, GuildId={0} ScheduleId={1} GuildMissionId={2} startTime={3} EndTime={4}", m_compBasicBase._0024rBC(), p4, p1, p2, guildMissionInfo.EndTime);
		m_dcBase._0024geC(guildMissionInfo);
		p6 = _0024nCC(guildMissionInfo);
		_0024iG(p6);
		return true;
	}

	public bool _0024MCC(int p1, out int p2)
	{
		p2 = 0;
		ILBGuildProcessingMissionBase iLBGuildProcessingMissionBase = _0024jG(p1);
		if (iLBGuildProcessingMissionBase == null)
		{
			p2 = 6158;
			return false;
		}
		_0024IG(iLBGuildProcessingMissionBase);
		return true;
	}

	protected virtual ILBGuildProcessingMissionBase _0024nCC(GuildMissionInfo p1)
	{
		return new LBGuildProcessingMissionBase(p1, m_contextEnvBase);
	}

	protected void _0024iG(ILBGuildProcessingMissionBase p1)
	{
		LBGuildProcessingMissionBase obj = p1 as LBGuildProcessingMissionBase;
		obj.EventOnGuildMissionCompleted += (ILBGuildProcessingMissionBase iLBGuildProcessingMissionBase) =>
		{
			m_dcBase._0024HeC(iLBGuildProcessingMissionBase._0024pCC());
		};
		obj.EventOnGuildMissionProgressUpdate += (ILBGuildProcessingMissionBase iLBGuildProcessingMissionBase, int p2, int p3) =>
		{
			m_dcBase._0024heC(iLBGuildProcessingMissionBase._0024pCC(), p2, p3);
		};
		obj.EventOnGuildMissionEnd += (ILBGuildProcessingMissionBase p2) =>
		{
			_0024IG(p2);
		};
		m_processingMissions.Add(p1);
	}

	protected void _0024IG(ILBGuildProcessingMissionBase p1)
	{
		m_processingMissions.Remove(p1);
		m_dcBase._0024GeC(p1._0024pCC());
		m_compEventPipeBase._0024LcC(p1 as IGameEventPipeListener);
	}

	protected ILBGuildProcessingMissionBase _0024jG(int p1)
	{
		return m_processingMissions.Find((ILBGuildProcessingMissionBase iLBGuildProcessingMissionBase) => iLBGuildProcessingMissionBase._0024pCC() == p1);
	}

	protected virtual void _0024NCC(ILBGuildProcessingMissionBase p1, int p2, int p3)
	{
		m_dcBase._0024heC(p1._0024pCC(), p2, p3);
	}

	protected virtual void _0024oCC(ILBGuildProcessingMissionBase p1)
	{
		m_dcBase._0024HeC(p1._0024pCC());
	}

	protected virtual void _0024OCC(ILBGuildProcessingMissionBase p1)
	{
		_0024IG(p1);
	}
}
