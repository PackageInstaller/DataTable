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

	protected GuildCompMissionBase(IGuildCompOwner _1, IGuildMissionDataContainerBase _1, IGuildContextEnvBase _1)
		: base(_1)
	{
		m_dcBase = _1;
		m_contextEnvBase = _1;
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_compEventPipeBase = m_owner._0024JcC();
		m_compBasicBase = m_owner._0024hcC();
		m_compMembersBase = m_owner._0024HcC();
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
		foreach (GuildMissionInfo item in m_dcBase._0024KdC())
		{
			if (ConfigDataLoader.Instance.GetConfigDataGuildMissionInfo(item.MissionId) == null)
			{
				DebugUtility._0024Qdb("Guild GetConfigDataGuildMissionInfo Failed,ID={0}", item.MissionId);
				list.Add(item.MissionId);
			}
			else
			{
				ILBGuildProcessingMissionBase iLBGuildProcessingMissionBase = _0024sBC(item);
				_0024iG(iLBGuildProcessingMissionBase);
			}
		}
		foreach (int item2 in list)
		{
			m_dcBase._0024LdC(item2);
		}
		return true;
	}

	public override bool Tick()
	{
		m_tickGuildMission.Clear();
		foreach (ILBGuildProcessingMissionBase processingMission in m_processingMissions)
		{
			m_tickGuildMission.Add(processingMission._0024uBC());
		}
		foreach (int item in m_tickGuildMission)
		{
			_0024jG(item)?._0024xBC();
		}
		return true;
	}

	public List<ILBGuildProcessingMissionBase> _0024PBC()
	{
		return m_processingMissions;
	}

	public bool _0024qBC(string _1, int _1, bool _1, out int _1)
	{
		_1 = 0;
		if (ConfigDataLoader.Instance.GetConfigDataGuildMissionInfo(_1) == null)
		{
			_1 = -33;
			return false;
		}
		GuildMemberInfo guildMemberInfo = m_compMembersBase._0024FBC(_1);
		if (guildMemberInfo == null)
		{
			_1 = 6110;
			return false;
		}
		if (!_1)
		{
			DateTime dateTime = m_compBasicBase._0024cbC();
			DateTime joinTime = guildMemberInfo.JoinTime;
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildMissionGetCD);
			if (joinTime.AddMinutes(configDataConfigableConstInt) >= dateTime)
			{
				_1 = 6169;
				return false;
			}
		}
		ILBGuildProcessingMissionBase iLBGuildProcessingMissionBase = _0024jG(_1);
		if (iLBGuildProcessingMissionBase == null)
		{
			_1 = 6132;
			return false;
		}
		if (!iLBGuildProcessingMissionBase._0024wBC())
		{
			_1 = 6146;
			return false;
		}
		if (iLBGuildProcessingMissionBase._0024WBC(_1))
		{
			_1 = 6147;
			return false;
		}
		return true;
	}

	public void _0024QBC(int _1, string _1)
	{
		m_dcBase._0024ndC(_1, _1);
	}

	public bool _0024rBC(int _1, DateTime _1, int _1, int _1, out int _1, out ILBGuildProcessingMissionBase _1)
	{
		_1 = 0;
		_1 = _0024jG(_1);
		if (_1 != null)
		{
			_1 = 6159;
			return false;
		}
		ConfigDataGuildMissionInfo configDataGuildMissionInfo = ConfigDataLoader.Instance.GetConfigDataGuildMissionInfo(_1);
		if (configDataGuildMissionInfo == null)
		{
			DebugUtility._0024rdb("Invalid MissionId:{0}", _1);
			_1 = -33;
			return false;
		}
		GuildMissionInfo guildMissionInfo = new GuildMissionInfo
		{
			MissionId = _1,
			EndTime = _1.AddMinutes(_1),
			IsCompleted = false,
			FromScheduleId = _1
		};
		guildMissionInfo.CompleteCondProgress.AddRange(Enumerable.Repeat(0, configDataGuildMissionInfo.CompleteCondList.Count));
		DebugUtility._0024qdb("Guild Accept Mission, GuildId={0} ScheduleId={1} GuildMissionId={2} startTime={3} EndTime={4}", m_compBasicBase._0024wAC(), _1, _1, _1, guildMissionInfo.EndTime);
		m_dcBase._0024ldC(guildMissionInfo);
		_1 = _0024sBC(guildMissionInfo);
		_0024iG(_1);
		return true;
	}

	public bool _0024RBC(int _1, out int _1)
	{
		_1 = 0;
		ILBGuildProcessingMissionBase iLBGuildProcessingMissionBase = _0024jG(_1);
		if (iLBGuildProcessingMissionBase == null)
		{
			_1 = 6158;
			return false;
		}
		_0024IG(iLBGuildProcessingMissionBase);
		return true;
	}

	protected virtual ILBGuildProcessingMissionBase _0024sBC(GuildMissionInfo _1)
	{
		return new LBGuildProcessingMissionBase(_1, m_contextEnvBase);
	}

	protected void _0024iG(ILBGuildProcessingMissionBase _1)
	{
		LBGuildProcessingMissionBase obj = _1 as LBGuildProcessingMissionBase;
		obj.EventOnGuildMissionCompleted += (ILBGuildProcessingMissionBase iLBGuildProcessingMissionBase) =>
		{
			m_dcBase._0024MdC(iLBGuildProcessingMissionBase._0024uBC());
		};
		obj.EventOnGuildMissionProgressUpdate += (ILBGuildProcessingMissionBase iLBGuildProcessingMissionBase, int num, int num2) =>
		{
			m_dcBase._0024mdC(iLBGuildProcessingMissionBase._0024uBC(), num, num2);
		};
		obj.EventOnGuildMissionEnd += (ILBGuildProcessingMissionBase iLBGuildProcessingMissionBase) =>
		{
			_0024IG(iLBGuildProcessingMissionBase);
		};
		m_processingMissions.Add(_1);
	}

	protected void _0024IG(ILBGuildProcessingMissionBase _1)
	{
		m_processingMissions.Remove(_1);
		m_dcBase._0024LdC(_1._0024uBC());
		m_compEventPipeBase._0024QbC(_1 as IGameEventPipeListener);
	}

	protected ILBGuildProcessingMissionBase _0024jG(int _1)
	{
		return m_processingMissions.Find((ILBGuildProcessingMissionBase iLBGuildProcessingMissionBase) => iLBGuildProcessingMissionBase._0024uBC() == _1);
	}

	protected virtual void _0024SBC(ILBGuildProcessingMissionBase _1, int _1, int _1)
	{
		m_dcBase._0024mdC(_1._0024uBC(), _1, _1);
	}

	protected virtual void _0024tBC(ILBGuildProcessingMissionBase _1)
	{
		m_dcBase._0024MdC(_1._0024uBC());
	}

	protected virtual void _0024TBC(ILBGuildProcessingMissionBase _1)
	{
		_0024IG(_1);
	}
}
