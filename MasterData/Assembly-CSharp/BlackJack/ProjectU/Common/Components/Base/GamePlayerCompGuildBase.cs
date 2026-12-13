using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;

namespace BlackJack.ProjectU.Common.Components.Base;

public class GamePlayerCompGuildBase : GamePlayerCompBase, IGamePlayerCompGuildBase, IGamePlayerComp, IGamePlayerGuildBase
{
	protected IGuildDataContainerBase m_dcBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected IGamePlayerCompDelegateMissionBase m_compDelegateMissionBase;

	protected IGamePlayerCompDataStatisticsBase m_compDataStatisticsBase;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	protected IOperateLog m_operateLog;

	protected GamePlayerCompGuildBase(IGamePlayerCompOwner _1)
		: base(_1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_dcBase = _0024fQB()._0024jqd();
		m_compBasicCtxBase = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compBagBase = _0024fQB()._0024ypD<IGamePlayerCompBagBase>("Bag");
		m_compDelegateMissionBase = _0024fQB()._0024ypD<IGamePlayerCompDelegateMissionBase>("DelegateMission");
		m_compDataStatisticsBase = _0024fQB()._0024ypD<IGamePlayerCompDataStatisticsBase>("DataStatistics");
		m_compCharacterBase = _0024fQB()._0024ypD<IGamePlayerCompCharacterBase>("Character");
		m_compEventPipeBase = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compFuncOpenBase = _0024fQB()._0024ypD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_operateLog = _0024fQB()._0024zpD().GetOperateLog();
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		if (m_dcBase._0024uaE())
		{
			m_dcBase._0024TaE();
			GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.KickOutGuild);
			m_compEventPipeBase._0024QsD(gameEventDefault);
		}
		return true;
	}

	public override void _0024DUd(uint _1)
	{
		List<ulong> list = null;
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
		foreach (GuildInviteInfo item in _0024zyD())
		{
			if (item._0024bjb(dateTime))
			{
				if (list == null)
				{
					list = new List<ulong>();
				}
				list.Add(item.GuildId);
			}
		}
		if (list == null)
		{
			return;
		}
		foreach (ulong item2 in list)
		{
			m_dcBase._0024waE(item2);
		}
	}

	public override string GetName()
	{
		return "Guild";
	}

	public bool _0024qyD()
	{
		return _0024QyD() != 0;
	}

	public ulong _0024QyD()
	{
		return m_dcBase._0024raE();
	}

	public void _0024ryD(ulong _1)
	{
		m_dcBase._0024RaE(_1);
		m_dcBase._0024WaE();
		m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.JoinGuild));
		_0024gQB("UserId={0} Join Guild, GuildId={1}", m_compBasicCtxBase._0024ojD(), _1);
	}

	public void _0024RyD()
	{
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
		m_dcBase._0024RaE(0uL);
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildQuitCD);
		m_dcBase._0024SaE(dateTime.AddHours(configDataConfigableConstInt));
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.QuitGuild);
		m_compEventPipeBase._0024QsD(gameEventDefault);
	}

	public void _0024syD()
	{
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
		m_dcBase._0024RaE(0uL);
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildQuitCD);
		m_dcBase._0024SaE(dateTime.AddHours(configDataConfigableConstInt));
		m_dcBase._0024taE();
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.KickOutGuild);
		m_compEventPipeBase._0024QsD(gameEventDefault);
	}

	public bool _0024SyD(out int _1)
	{
		_1 = 0;
		if (_0024QyD() != 0)
		{
			_1 = 6104;
			return false;
		}
		if (!_0024XXB())
		{
			_1 = 6170;
			return false;
		}
		return true;
	}

	public void _0024tyD()
	{
		_0024yXB();
	}

	public bool _0024TyD(out int _1)
	{
		_1 = 0;
		if (_0024qyD())
		{
			_1 = 6104;
			return false;
		}
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
		if (_0024uyD() >= dateTime)
		{
			_1 = 6117;
			return false;
		}
		return true;
	}

	public DateTime _0024uyD()
	{
		return m_dcBase._0024saE();
	}

	public bool _0024UyD(int _1, int _1, out int _1)
	{
		_1 = 0;
		if (!_0024qyD())
		{
			_1 = 6105;
			return false;
		}
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(_1);
		if (configDataDelegateMissionInfo == null)
		{
			_1 = -33;
			return false;
		}
		if (_1 <= 0)
		{
			_1 = -33;
			return false;
		}
		if (m_compCharacterBase._0024qmD(_1) == null)
		{
			_1 = 3200;
			return false;
		}
		int num = (int)m_compDataStatisticsBase._0024oPD(StatisticalDataType.AssistCooperateDelegateMission);
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildAssistCooperateDelegateMissionCount);
		if (num >= configDataConfigableConstInt)
		{
			_1 = 6137;
			return false;
		}
		List<int> list = new List<int> { _1 };
		if (!m_compDelegateMissionBase._0024fqD(configDataDelegateMissionInfo.AssistCondList, list))
		{
			_1 = 6109;
			return false;
		}
		return true;
	}

	public bool _0024vyD(int _1, List<int> _1, out int _1)
	{
		_1 = 0;
		if (!_0024qyD())
		{
			_1 = 6105;
			return false;
		}
		ConfigDataGuildExpeditionBossInfo configDataGuildExpeditionBossInfo = ConfigDataLoader.Instance.GetConfigDataGuildExpeditionBossInfo(_1);
		if (configDataGuildExpeditionBossInfo == null)
		{
			_1 = -33;
			return false;
		}
		if (_1.Distinct().Count() != _1.Count)
		{
			_1 = 1088;
			return false;
		}
		if (_1.Count != configDataGuildExpeditionBossInfo.CharacterCount)
		{
			_1 = 6149;
			return false;
		}
		foreach (int item in _1)
		{
			if (m_compCharacterBase._0024qmD(item) == null)
			{
				_1 = 3200;
				return false;
			}
		}
		return true;
	}

	public bool _0024VyD(int _1, List<int> _1, out int _1, out int _1)
	{
		_1 = 0;
		_1 = 0;
		if (!_0024vyD(_1, _1, out _1))
		{
			return false;
		}
		_1 = _0024wyD(_1, _1);
		if (_1 <= 0)
		{
			_1 = 6133;
			return false;
		}
		return true;
	}

	public int _0024wyD(int _1, List<int> _1)
	{
		ConfigDataGuildExpeditionBossInfo configDataGuildExpeditionBossInfo = ConfigDataLoader.Instance.GetConfigDataGuildExpeditionBossInfo(_1);
		if (configDataGuildExpeditionBossInfo == null)
		{
			return 0;
		}
		int num = 0;
		foreach (int item in _1)
		{
			IStaticActor staticActor = m_compCharacterBase._0024qmD(item);
			num += staticActor._0024dJC();
		}
		int num2 = 0;
		List<IStaticActor> _2 = null;
		foreach (ExpeditionCondInfo condInfo in configDataGuildExpeditionBossInfo.CondList)
		{
			GuildExpeditionConditionType condType = condInfo.CondType;
			switch (condType)
			{
			case GuildExpeditionConditionType.GuildExpeditionConditionType_Sign:
				if (m_compCharacterBase._0024RmD((IStaticActor staticActor2) => staticActor2._0024cFC() == (ActorSign)condInfo.P1, out _2, _1: true, _1))
				{
					num2 += ConfigDataLoader.Instance.GetGuildExpeditionFight(condType);
				}
				break;
			case GuildExpeditionConditionType.GuildExpeditionConditionType_Career:
				if (m_compCharacterBase._0024RmD((IStaticActor staticActor2) => staticActor2._0024eFC() == (CareerType)condInfo.P1, out _2, _1: true, _1))
				{
					num2 += ConfigDataLoader.Instance.GetGuildExpeditionFight(condType);
				}
				break;
			case GuildExpeditionConditionType.GuildExpeditionConditionType_BattlePower:
				if (m_compCharacterBase._0024RmD((IStaticActor staticActor2) => staticActor2._0024dJC() >= condInfo.P1, out _2, _1: true, _1))
				{
					num2 += ConfigDataLoader.Instance.GetGuildExpeditionFight(condType);
				}
				break;
			case GuildExpeditionConditionType.GuildExpeditionConditionType_SpecifiedCharacter:
				if (m_compCharacterBase._0024RmD((IStaticActor staticActor2) => staticActor2._0024MIC() == condInfo.P1, out _2, _1: true, _1))
				{
					num2 += ConfigDataLoader.Instance.GetGuildExpeditionFight(condType);
				}
				break;
			}
		}
		return num + (int)Math.Ceiling((double)configDataGuildExpeditionBossInfo.Fight / (double)configDataGuildExpeditionBossInfo.PlayerNumber * (double)num2 / 10000.0);
	}

	public bool _0024WyD(out int _1)
	{
		_1 = 0;
		if (!_0024qyD())
		{
			_1 = 6105;
			return false;
		}
		int num = (int)m_compDataStatisticsBase._0024oPD(StatisticalDataType.AssistSharedDelegateMission);
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildAssistSharedDelegateMissionCount);
		if (num >= configDataConfigableConstInt)
		{
			_1 = 6136;
			return false;
		}
		return true;
	}

	public void _0024xyD()
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildAssistSharedDelegateMissionGuildGoldCount);
		m_compBasicCtxBase._0024eID(CurrencyType.CurrencyType_OldWorldCoin2, configDataConfigableConstInt, GameFunctionType.GameFunctionType_GuildAssistShared);
		m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.AssistSharedDelegateMission));
		m_operateLog.OutputWebActivityOperateLog("finishtask", WebActivityEventId.WebActivityEventId_GuildAssist);
	}

	public void _0024XyD()
	{
		m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.AssistCooperateDelegateMission));
	}

	public void _0024yyD()
	{
		m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.JoinGuildExpedition));
	}

	public void _0024YyD()
	{
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
		m_dcBase._0024RaE(0uL);
		m_dcBase._0024SaE(dateTime);
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.GuildDisband);
		m_compEventPipeBase._0024QsD(gameEventDefault);
	}

	public IEnumerable<GuildInviteInfo> _0024zyD()
	{
		return m_dcBase._0024UaE();
	}

	public GuildInviteInfo _0024ZyD(ulong _1)
	{
		return m_dcBase._0024UaE().Find((GuildInviteInfo guildInviteInfo) => guildInviteInfo.GuildId == _1);
	}

	public bool _0024aYD(ulong _1, out int _1)
	{
		if (!_0024bYD(_1, out _1))
		{
			return false;
		}
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildInviteExpiredTime);
		GuildInviteInfo guildInviteInfo = new GuildInviteInfo
		{
			GuildId = _1,
			ExpiredTime = dateTime.AddMinutes(configDataConfigableConstInt)
		};
		_0024AYD(guildInviteInfo);
		_0024gQB("AddGuildInviteInfo,UserId={0} GuildId={1}", m_compBasicCtxBase._0024ojD(), _1);
		return true;
	}

	public bool _0024AYD(GuildInviteInfo _1)
	{
		if (_0024ZyD(_1.GuildId) != null)
		{
			return false;
		}
		m_dcBase._0024VaE(_1);
		return true;
	}

	public bool _0024bYD(ulong _1, out int _1)
	{
		_1 = 0;
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_Guild, out var _))
		{
			_1 = 6175;
			return false;
		}
		if (_0024ZyD(_1) != null)
		{
			_1 = 6176;
			return false;
		}
		if (_0024qyD())
		{
			_1 = 6177;
			return false;
		}
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
		if (_0024uyD() >= dateTime)
		{
			_1 = 6178;
			return false;
		}
		return true;
	}

	public bool _0024BYD(out int _1)
	{
		_1 = 0;
		if (!_0024qyD())
		{
			_1 = 6105;
			return false;
		}
		return true;
	}

	public bool _0024cYD(ulong _1, out int _1)
	{
		_1 = 0;
		if (_1 == 0)
		{
			_1 = 6166;
			return false;
		}
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
		if (_0024qyD())
		{
			_1 = 6104;
			return false;
		}
		if (_0024uyD() >= dateTime)
		{
			_1 = 6117;
			return false;
		}
		GuildInviteInfo guildInviteInfo = _0024ZyD(_1);
		if (guildInviteInfo == null)
		{
			_1 = 6173;
			return false;
		}
		if (guildInviteInfo._0024bjb(dateTime))
		{
			_1 = 6173;
			return false;
		}
		return true;
	}

	public void _0024CYD(bool _1, ulong _1)
	{
		if (_1)
		{
			m_dcBase._0024WaE();
		}
		else
		{
			m_dcBase._0024waE(_1);
		}
	}

	public void _0024dYD(ulong _1)
	{
		if (_0024ZyD(_1) != null)
		{
			m_dcBase._0024waE(_1);
		}
	}

	public bool _0024DYD(out int _1)
	{
		_1 = 0;
		return true;
	}

	public void _0024zFe(DateTime _1)
	{
		m_dcBase._0024SaE(_1);
	}

	public virtual List<int> _0024nxd()
	{
		return EnumerableEmptyRefs.EmptyListInts;
	}

	private bool _0024XXB()
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ItemOnCreateGuild);
		return m_compBagBase._0024WhD(ItemType.ItemType_Item, configDataConfigableConstInt, 1);
	}

	private void _0024yXB()
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ItemOnCreateGuild);
		m_compBagBase._0024MhD(ItemType.ItemType_Item, configDataConfigableConstInt, 1, GameFunctionType.GameFunctionType_Guild);
	}
}
