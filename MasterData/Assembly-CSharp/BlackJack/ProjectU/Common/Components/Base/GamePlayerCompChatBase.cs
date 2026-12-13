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

	private IOperateLog _0024Ghb;

	public override bool Init()
	{
		base.Init();
		m_dcBase = _0024kPB()._0024Vld();
		m_compBasicCtxBase = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		_0024Ghb = _0024kPB()._0024jkD().GetOperateLog();
		m_compGuildBase = _0024kPB()._0024ikD<IGamePlayerCompGuildBase>("Guild");
		m_compTeamBase = _0024kPB()._0024ikD<IGamePlayerCompTeamBase>("Team");
		m_compChatBase = _0024kPB()._0024ikD<IGamePlayerCompChatBase>("Chat");
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		return true;
	}

	public sealed override string GetName()
	{
		return "Chat";
	}

	public override void _0024ZPd(uint _1)
	{
		base._0024ZPd(_1);
		if (_0024IID() != DateTime.MinValue && m_compBasicCtxBase._0024Jpd() >= _0024IID())
		{
			_0024lID();
		}
	}

	public bool _0024HID(ChatChannelType _1, out int _1)
	{
		_1 = 0;
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		if (_0024JID())
		{
			_1 = 3900;
			return false;
		}
		switch (_1)
		{
		case ChatChannelType.World:
		{
			int configDataConfigableConstInt3 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_WorldAllowChatPlayerLevel);
			if (m_compBasicCtxBase._0024VdD() < configDataConfigableConstInt3)
			{
				_1 = 3909;
				return false;
			}
			int configDataConfigableConstInt4 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_WorldChatIntervalTimeLevelRange1Max);
			int configDataConfigableConstInt5 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_WorldChatIntervalTimeLevelRange2Max);
			if (m_compBasicCtxBase._0024VdD() <= configDataConfigableConstInt4)
			{
				int configDataConfigableConstInt6 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_WorldChatIntervalTimeLevelRange1);
				if (m_lastChatTimeInWorldChannel.AddMilliseconds(configDataConfigableConstInt6) >= dateTime)
				{
					_1 = 3901;
					return false;
				}
				break;
			}
			if (m_compBasicCtxBase._0024VdD() <= configDataConfigableConstInt5)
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
			if (m_compBasicCtxBase._0024VdD() < configDataConfigableConstInt8)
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
			if (!m_compGuildBase._0024YSD())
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
			if (!m_compTeamBase._0024VSD())
			{
				_1 = 6018;
				return false;
			}
			break;
		}
		}
		return true;
	}

	public void _0024iID(ChatChannelType _1, string _1 = null, string _1 = null)
	{
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		bool flag = !m_compChatBase._0024kID();
		switch (_1)
		{
		case ChatChannelType.Wisper:
			m_lastChatTimeInWisperChannel = dateTime;
			_0024nID(_1);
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
			_0024Ghb.OutputChatOperateLog(_1, _1, _1);
		}
	}

	public DateTime _0024IID()
	{
		return m_dcBase._0024xOe();
	}

	public string _0024jID()
	{
		return m_dcBase._0024XOe();
	}

	public bool _0024JID()
	{
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		if (m_dcBase._0024yOe() == 1)
		{
			return m_dcBase._0024xOe() >= dateTime;
		}
		return false;
	}

	public bool _0024kID()
	{
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		if (m_dcBase._0024yOe() == 2)
		{
			return m_dcBase._0024xOe() >= dateTime;
		}
		return false;
	}

	public void _0024KID(int _1, DateTime _1, string _1 = "")
	{
		m_dcBase._0024wOe(_1, _1, _1);
	}

	public void _0024lID()
	{
		m_dcBase._0024WOe();
	}

	public string _0024LID()
	{
		if (m_dcBase._0024ZOe().Count > 0)
		{
			return m_dcBase._0024ZOe().get_Item(0);
		}
		return string.Empty;
	}

	public void _0024mID(string _1, int _1, string _1)
	{
		ChatReportEntry chatReportEntry = new ChatReportEntry
		{
			UserId = _1,
			ReportItem = _1,
			ReportReason = _1,
			ReportTime = m_compBasicCtxBase._0024Jpd()
		};
		m_dcBase._0024YOe(chatReportEntry);
		m_reportTime = m_compBasicCtxBase._0024Jpd();
		_0024Ghb.OutputReportOperateLog(ReportRoom.Chat, _1, _1, _1);
	}

	public List<string> _0024MID()
	{
		return m_dcBase._0024ZOe();
	}

	public void _0024nID(string _1)
	{
		m_dcBase._0024ape(_1);
	}
}
