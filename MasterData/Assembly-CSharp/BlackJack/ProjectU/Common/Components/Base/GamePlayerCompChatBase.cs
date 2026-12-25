using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompChatBase(IGamePlayerCompOwner p1) : GamePlayerCompBase(p1), IGamePlayerCompChatBase, IGamePlayerComp, IGamePlayerChatBase
{
	protected DateTime m_reportTime = DateTime.MinValue;

	protected IChatDataContainerBase m_dcBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IGamePlayerCompGuildBase m_compGuildBase;

	protected IGamePlayerCompTeamBase m_compTeamBase;

	protected IGamePlayerCompChatBase m_compChatBase;

	protected DateTime m_lastChatTimeInWorldChannel = DateTime.MinValue;

	protected DateTime m_lastChatTimeInWisperChannel = DateTime.MinValue;

	protected DateTime m_lastChatTimeInGuildChannel = DateTime.MinValue;

	protected DateTime m_lastChatTimeInTeamChannel = DateTime.MinValue;

	private IOperateLog _0024eJb;

	public override bool Init()
	{
		base.Init();
		m_dcBase = _0024NrB()._0024Ard();
		m_compBasicCtxBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		_0024eJb = _0024NrB()._0024bQD().GetOperateLog();
		m_compGuildBase = _0024NrB()._0024aQD<IGamePlayerCompGuildBase>("Guild");
		m_compTeamBase = _0024NrB()._0024aQD<IGamePlayerCompTeamBase>("Team");
		m_compChatBase = _0024NrB()._0024aQD<IGamePlayerCompChatBase>("Chat");
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		return true;
	}

	public sealed override string GetName()
	{
		return "Chat";
	}

	public override void _0024FVd(uint p1)
	{
		base._0024FVd(p1);
		if (_0024ApD() != DateTime.MinValue && m_compBasicCtxBase._0024PUd() >= _0024ApD())
		{
			_0024dpD();
		}
	}

	public bool _0024ZOD(ChatChannelType p1, out int p2)
	{
		p2 = 0;
		DateTime dateTime = m_compBasicCtxBase._0024PUd();
		if (_0024BpD())
		{
			p2 = 3900;
			return false;
		}
		switch (p1)
		{
		case ChatChannelType.World:
		{
			int configDataConfigableConstInt3 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_WorldAllowChatPlayerLevel);
			if (m_compBasicCtxBase._0024wjD() < configDataConfigableConstInt3)
			{
				p2 = 3909;
				return false;
			}
			int configDataConfigableConstInt4 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_WorldChatIntervalTimeLevelRange1Max);
			int configDataConfigableConstInt5 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_WorldChatIntervalTimeLevelRange2Max);
			if (m_compBasicCtxBase._0024wjD() <= configDataConfigableConstInt4)
			{
				int configDataConfigableConstInt6 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_WorldChatIntervalTimeLevelRange1);
				if (m_lastChatTimeInWorldChannel.AddMilliseconds(configDataConfigableConstInt6) >= dateTime)
				{
					p2 = 3901;
					return false;
				}
				break;
			}
			if (m_compBasicCtxBase._0024wjD() <= configDataConfigableConstInt5)
			{
				int configDataConfigableConstInt7 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_WorldChatIntervalTimeLevelRange2);
				if (m_lastChatTimeInWorldChannel.AddMilliseconds(configDataConfigableConstInt7) >= dateTime)
				{
					p2 = 3901;
					return false;
				}
				break;
			}
			p2 = 3901;
			return false;
		}
		case ChatChannelType.Wisper:
		{
			int configDataConfigableConstInt8 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_WisperAllowChatPlayerLevel);
			if (m_compBasicCtxBase._0024wjD() < configDataConfigableConstInt8)
			{
				p2 = 3920;
				return false;
			}
			int configDataConfigableConstInt9 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_WisperChatIntervalTime);
			if (m_lastChatTimeInWisperChannel.AddMilliseconds(configDataConfigableConstInt9) >= dateTime)
			{
				p2 = 3901;
				return false;
			}
			break;
		}
		case ChatChannelType.Guild:
		{
			int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildChatIntervalTime);
			if (m_lastChatTimeInGuildChannel.AddMilliseconds(configDataConfigableConstInt2) >= dateTime)
			{
				p2 = 3901;
				return false;
			}
			if (!m_compGuildBase._0024szD())
			{
				p2 = 6105;
				return false;
			}
			break;
		}
		case ChatChannelType.Team:
		{
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_TeamChatIntervalTime);
			if (m_lastChatTimeInTeamChannel.AddMilliseconds(configDataConfigableConstInt) >= dateTime)
			{
				p2 = 3901;
				return false;
			}
			if (!m_compTeamBase._0024pzD())
			{
				p2 = 6018;
				return false;
			}
			break;
		}
		}
		return true;
	}

	public void _0024apD(ChatChannelType p1, string p2 = null, string p3 = null)
	{
		DateTime dateTime = m_compBasicCtxBase._0024PUd();
		bool flag = !m_compChatBase._0024cpD();
		switch (p1)
		{
		case ChatChannelType.Wisper:
			m_lastChatTimeInWisperChannel = dateTime;
			_0024fpD(p3);
			break;
		case ChatChannelType.World:
			m_lastChatTimeInWorldChannel = dateTime;
			break;
		case ChatChannelType.Guild:
			m_lastChatTimeInGuildChannel = dateTime;
			break;
		case ChatChannelType.Team:
			m_lastChatTimeInTeamChannel = dateTime;
			break;
		default:
			flag = false;
			break;
		}
		if (flag)
		{
			_0024eJb.OutputChatOperateLog(p1, p2, p3);
		}
	}

	public DateTime _0024ApD()
	{
		return m_dcBase._0024gWe();
	}

	public string _0024bpD()
	{
		return m_dcBase._0024GWe();
	}

	public bool _0024BpD()
	{
		DateTime dateTime = m_compBasicCtxBase._0024PUd();
		if (m_dcBase._0024hWe() == 1)
		{
			return m_dcBase._0024gWe() >= dateTime;
		}
		return false;
	}

	public bool _0024cpD()
	{
		DateTime dateTime = m_compBasicCtxBase._0024PUd();
		if (m_dcBase._0024hWe() == 2)
		{
			return m_dcBase._0024gWe() >= dateTime;
		}
		return false;
	}

	public void _0024CpD(int p1, DateTime p2, string p3 = "")
	{
		m_dcBase._0024fWe(p1, p2, p3);
	}

	public void _0024dpD()
	{
		m_dcBase._0024FWe();
	}

	public string _0024DpD()
	{
		if (m_dcBase._0024IWe().Count > 0)
		{
			return m_dcBase._0024IWe().get_Item(0);
		}
		return string.Empty;
	}

	public void _0024epD(string p1, int p2, string p3)
	{
		ChatReportEntry p4 = new ChatReportEntry
		{
			UserId = p1,
			ReportItem = p2,
			ReportReason = p3,
			ReportTime = m_compBasicCtxBase._0024PUd()
		};
		m_dcBase._0024HWe(p4);
		m_reportTime = m_compBasicCtxBase._0024PUd();
		_0024eJb.OutputReportOperateLog(ReportRoom.Chat, p1, p2, p3);
	}

	public List<string> _0024EpD()
	{
		return m_dcBase._0024IWe();
	}

	public void _0024fpD(string p1)
	{
		m_dcBase._0024jWe(p1);
	}
}
