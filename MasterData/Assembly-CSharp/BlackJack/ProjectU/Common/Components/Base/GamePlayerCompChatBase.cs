using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompChatBase(IGamePlayerCompOwner _1) : GamePlayerCompBase(_1), IGamePlayerCompChatBase, IGamePlayerComp, IGamePlayerChatBase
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

	private IOperateLog _0024Gjb;

	public override bool Init()
	{
		base.Init();
		m_dcBase = _0024fQB()._0024YPd();
		m_compBasicCtxBase = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		_0024Gjb = _0024fQB()._0024zpD().GetOperateLog();
		m_compGuildBase = _0024fQB()._0024ypD<IGamePlayerCompGuildBase>("Guild");
		m_compTeamBase = _0024fQB()._0024ypD<IGamePlayerCompTeamBase>("Team");
		m_compChatBase = _0024fQB()._0024ypD<IGamePlayerCompChatBase>("Chat");
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		return true;
	}

	public sealed override string GetName()
	{
		return "Chat";
	}

	public override void _0024DUd(uint _1)
	{
		base._0024DUd(_1);
		if (_0024YND() != DateTime.MinValue && m_compBasicCtxBase._0024NTd() >= _0024YND())
		{
			_0024boD();
		}
	}

	public bool _0024XND(ChatChannelType _1, out int _1)
	{
		_1 = 0;
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
		if (_0024ZND())
		{
			_1 = 3900;
			return false;
		}
		switch (_1)
		{
		case ChatChannelType.World:
		{
			int configDataConfigableConstInt3 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_WorldAllowChatPlayerLevel);
			if (m_compBasicCtxBase._0024uiD() < configDataConfigableConstInt3)
			{
				_1 = 3909;
				return false;
			}
			int configDataConfigableConstInt4 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_WorldChatIntervalTimeLevelRange1Max);
			int configDataConfigableConstInt5 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_WorldChatIntervalTimeLevelRange2Max);
			if (m_compBasicCtxBase._0024uiD() <= configDataConfigableConstInt4)
			{
				int configDataConfigableConstInt6 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_WorldChatIntervalTimeLevelRange1);
				if (m_lastChatTimeInWorldChannel.AddMilliseconds(configDataConfigableConstInt6) >= dateTime)
				{
					_1 = 3901;
					return false;
				}
				break;
			}
			if (m_compBasicCtxBase._0024uiD() <= configDataConfigableConstInt5)
			{
				int configDataConfigableConstInt7 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_WorldChatIntervalTimeLevelRange2);
				if (m_lastChatTimeInWorldChannel.AddMilliseconds(configDataConfigableConstInt7) >= dateTime)
				{
					_1 = 3901;
					return false;
				}
				break;
			}
			_1 = 3901;
			return false;
		}
		case ChatChannelType.Wisper:
		{
			int configDataConfigableConstInt8 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_WisperAllowChatPlayerLevel);
			if (m_compBasicCtxBase._0024uiD() < configDataConfigableConstInt8)
			{
				_1 = 3920;
				return false;
			}
			int configDataConfigableConstInt9 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_WisperChatIntervalTime);
			if (m_lastChatTimeInWisperChannel.AddMilliseconds(configDataConfigableConstInt9) >= dateTime)
			{
				_1 = 3901;
				return false;
			}
			break;
		}
		case ChatChannelType.Guild:
		{
			int configDataConfigableConstInt2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildChatIntervalTime);
			if (m_lastChatTimeInGuildChannel.AddMilliseconds(configDataConfigableConstInt2) >= dateTime)
			{
				_1 = 3901;
				return false;
			}
			if (!m_compGuildBase._0024qyD())
			{
				_1 = 6105;
				return false;
			}
			break;
		}
		case ChatChannelType.Team:
		{
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_TeamChatIntervalTime);
			if (m_lastChatTimeInTeamChannel.AddMilliseconds(configDataConfigableConstInt) >= dateTime)
			{
				_1 = 3901;
				return false;
			}
			if (!m_compTeamBase._0024nyD())
			{
				_1 = 6018;
				return false;
			}
			break;
		}
		}
		return true;
	}

	public void _0024yND(ChatChannelType _1, string _1 = null, string _1 = null)
	{
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
		bool flag = !m_compChatBase._0024aoD();
		switch (_1)
		{
		case ChatChannelType.Wisper:
			m_lastChatTimeInWisperChannel = dateTime;
			_0024doD(_1);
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
			_0024Gjb.OutputChatOperateLog(_1, _1, _1);
		}
	}

	public DateTime _0024YND()
	{
		return m_dcBase._0024rve();
	}

	public string _0024zND()
	{
		return m_dcBase._0024Rve();
	}

	public bool _0024ZND()
	{
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
		if (m_dcBase._0024sve() == 1)
		{
			return m_dcBase._0024rve() >= dateTime;
		}
		return false;
	}

	public bool _0024aoD()
	{
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
		if (m_dcBase._0024sve() == 2)
		{
			return m_dcBase._0024rve() >= dateTime;
		}
		return false;
	}

	public void _0024AoD(int _1, DateTime _1, string _1 = "")
	{
		m_dcBase._0024qve(_1, _1, _1);
	}

	public void _0024boD()
	{
		m_dcBase._0024Qve();
	}

	public string _0024BoD()
	{
		if (m_dcBase._0024Tve().Count > 0)
		{
			return m_dcBase._0024Tve().get_Item(0);
		}
		return string.Empty;
	}

	public void _0024coD(string _1, int _1, string _1)
	{
		ChatReportEntry chatReportEntry = new ChatReportEntry
		{
			UserId = _1,
			ReportItem = _1,
			ReportReason = _1,
			ReportTime = m_compBasicCtxBase._0024NTd()
		};
		m_dcBase._0024Sve(chatReportEntry);
		m_reportTime = m_compBasicCtxBase._0024NTd();
		_0024Gjb.OutputReportOperateLog(ReportRoom.Chat, _1, _1, _1);
	}

	public List<string> _0024CoD()
	{
		return m_dcBase._0024Tve();
	}

	public void _0024doD(string _1)
	{
		m_dcBase._0024uve(_1);
	}
}
