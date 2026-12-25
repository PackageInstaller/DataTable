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

	protected GamePlayerCompGuildBase(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_dcBase = _0024NrB()._0024lrd();
		m_compBasicCtxBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compBagBase = _0024NrB()._0024aQD<IGamePlayerCompBagBase>("Bag");
		m_compDelegateMissionBase = _0024NrB()._0024aQD<IGamePlayerCompDelegateMissionBase>("DelegateMission");
		m_compDataStatisticsBase = _0024NrB()._0024aQD<IGamePlayerCompDataStatisticsBase>("DataStatistics");
		m_compCharacterBase = _0024NrB()._0024aQD<IGamePlayerCompCharacterBase>("Character");
		m_compEventPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compFuncOpenBase = _0024NrB()._0024aQD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_operateLog = _0024NrB()._0024bQD().GetOperateLog();
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		if (m_dcBase._0024jBE())
		{
			m_dcBase._0024IBE();
			GameEventDefault p = new GameEventDefault(GameEventIdDefine.KickOutGuild);
			m_compEventPipeBase._0024StD(p);
		}
		return true;
	}

	public override void _0024FVd(uint p1)
	{
		List<ulong> list = null;
		DateTime p2 = m_compBasicCtxBase._0024PUd();
		foreach (GuildInviteInfo item in _0024bZD())
		{
			if (item._0024hJb(p2))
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
			m_dcBase._0024lBE(item2);
		}
	}

	public override string GetName()
	{
		return "Guild";
	}

	public bool _0024szD()
	{
		return _0024SzD() != 0;
	}

	public ulong _0024SzD()
	{
		return m_dcBase._0024gBE();
	}

	public void _0024tzD(ulong p1)
	{
		m_dcBase._0024GBE(p1);
		m_dcBase._0024LBE();
		m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.JoinGuild));
		_0024OrB("UserId={0} Join Guild, GuildId={1}", m_compBasicCtxBase._0024qkD(), p1);
	}

	public void _0024TzD()
	{
		DateTime dateTime = m_compBasicCtxBase._0024PUd();
		m_dcBase._0024GBE(0uL);
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildQuitCD);
		m_dcBase._0024HBE(dateTime.AddHours(configDataConfigableConstInt));
		GameEventDefault p = new GameEventDefault(GameEventIdDefine.QuitGuild);
		m_compEventPipeBase._0024StD(p);
	}

	public void _0024uzD()
	{
		DateTime dateTime = m_compBasicCtxBase._0024PUd();
		m_dcBase._0024GBE(0uL);
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildQuitCD);
		m_dcBase._0024HBE(dateTime.AddHours(configDataConfigableConstInt));
		m_dcBase._0024iBE();
		GameEventDefault p = new GameEventDefault(GameEventIdDefine.KickOutGuild);
		m_compEventPipeBase._0024StD(p);
	}

	public bool _0024UzD(out int p1)
	{
		p1 = 0;
		if (_0024SzD() != 0)
		{
			p1 = 6104;
			return false;
		}
		if (!_0024jYB())
		{
			p1 = 6170;
			return false;
		}
		return true;
	}

	public void _0024vzD()
	{
		_0024JYB();
	}

	public bool _0024VzD(out int p1)
	{
		p1 = 0;
		if (_0024szD())
		{
			p1 = 6104;
			return false;
		}
		DateTime dateTime = m_compBasicCtxBase._0024PUd();
		if (_0024wzD() >= dateTime)
		{
			p1 = 6117;
			return false;
		}
		return true;
	}

	public DateTime _0024wzD()
	{
		return m_dcBase._0024hBE();
	}

	public bool _0024WzD(int p1, int p2, out int p3)
	{
		p3 = 0;
		if (!_0024szD())
		{
			p3 = 6105;
			return false;
		}
		ConfigDataDelegateMissionInfo configDataDelegateMissionInfo = ConfigDataLoader.Instance.GetConfigDataDelegateMissionInfo(p1);
		if (configDataDelegateMissionInfo == null)
		{
			p3 = -33;
			return false;
		}
		if (p2 <= 0)
		{
			p3 = -33;
			return false;
		}
		if (m_compCharacterBase._0024snD(p2) == null)
		{
			p3 = 3200;
			return false;
		}
		int num = (int)m_compDataStatisticsBase._0024qQD(StatisticalDataType.AssistCooperateDelegateMission);
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildAssistCooperateDelegateMissionCount);
		if (num >= configDataConfigableConstInt)
		{
			p3 = 6137;
			return false;
		}
		List<int> p4 = new List<int> { p2 };
		if (!m_compDelegateMissionBase._0024hrD(configDataDelegateMissionInfo.AssistCondList, p4))
		{
			p3 = 6109;
			return false;
		}
		return true;
	}

	public bool _0024xzD(int p1, List<int> p2, out int p3)
	{
		p3 = 0;
		if (!_0024szD())
		{
			p3 = 6105;
			return false;
		}
		ConfigDataGuildExpeditionBossInfo configDataGuildExpeditionBossInfo = ConfigDataLoader.Instance.GetConfigDataGuildExpeditionBossInfo(p1);
		if (configDataGuildExpeditionBossInfo == null)
		{
			p3 = -33;
			return false;
		}
		if (p2.Distinct().Count() != p2.Count)
		{
			p3 = 1088;
			return false;
		}
		if (p2.Count != configDataGuildExpeditionBossInfo.CharacterCount)
		{
			p3 = 6149;
			return false;
		}
		foreach (int item in p2)
		{
			if (m_compCharacterBase._0024snD(item) == null)
			{
				p3 = 3200;
				return false;
			}
		}
		return true;
	}

	public bool _0024XzD(int p1, List<int> p2, out int p3, out int p4)
	{
		p3 = 0;
		p4 = 0;
		if (!_0024xzD(p1, p2, out p3))
		{
			return false;
		}
		p4 = _0024yzD(p1, p2);
		if (p4 <= 0)
		{
			p3 = 6133;
			return false;
		}
		return true;
	}

	public int _0024yzD(int p1, List<int> p2)
	{
		ConfigDataGuildExpeditionBossInfo configDataGuildExpeditionBossInfo = ConfigDataLoader.Instance.GetConfigDataGuildExpeditionBossInfo(p1);
		if (configDataGuildExpeditionBossInfo == null)
		{
			return 0;
		}
		int num = 0;
		foreach (int item in p2)
		{
			IStaticActor staticActor = m_compCharacterBase._0024snD(item);
			num += staticActor._0024AKC();
		}
		int num2 = 0;
		List<IStaticActor> p3 = null;
		foreach (ExpeditionCondInfo condInfo in configDataGuildExpeditionBossInfo.CondList)
		{
			GuildExpeditionConditionType condType = condInfo.CondType;
			switch (condType)
			{
			case GuildExpeditionConditionType.GuildExpeditionConditionType_Sign:
				if (m_compCharacterBase._0024TnD((IStaticActor staticActor2) => staticActor2._0024XgC() == (ActorSign)condInfo.P1, out p3, p3: true, p2))
				{
					num2 += ConfigDataLoader.Instance.GetGuildExpeditionFight(condType);
				}
				break;
			case GuildExpeditionConditionType.GuildExpeditionConditionType_Career:
				if (m_compCharacterBase._0024TnD((IStaticActor staticActor2) => staticActor2._0024ZgC() == (CareerType)condInfo.P1, out p3, p3: true, p2))
				{
					num2 += ConfigDataLoader.Instance.GetGuildExpeditionFight(condType);
				}
				break;
			case GuildExpeditionConditionType.GuildExpeditionConditionType_BattlePower:
				if (m_compCharacterBase._0024TnD((IStaticActor staticActor2) => staticActor2._0024AKC() >= condInfo.P1, out p3, p3: true, p2))
				{
					num2 += ConfigDataLoader.Instance.GetGuildExpeditionFight(condType);
				}
				break;
			case GuildExpeditionConditionType.GuildExpeditionConditionType_SpecifiedCharacter:
				if (m_compCharacterBase._0024TnD((IStaticActor staticActor2) => staticActor2._0024IJC() == condInfo.P1, out p3, p3: true, p2))
				{
					num2 += ConfigDataLoader.Instance.GetGuildExpeditionFight(condType);
				}
				break;
			}
		}
		return num + (int)Math.Ceiling((double)configDataGuildExpeditionBossInfo.Fight / (double)configDataGuildExpeditionBossInfo.PlayerNumber * (double)num2 / 10000.0);
	}

	public bool _0024YzD(out int p1)
	{
		p1 = 0;
		if (!_0024szD())
		{
			p1 = 6105;
			return false;
		}
		int num = (int)m_compDataStatisticsBase._0024qQD(StatisticalDataType.AssistSharedDelegateMission);
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildAssistSharedDelegateMissionCount);
		if (num >= configDataConfigableConstInt)
		{
			p1 = 6136;
			return false;
		}
		return true;
	}

	public void _0024zzD()
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildAssistSharedDelegateMissionGuildGoldCount);
		m_compBasicCtxBase._0024gJD(CurrencyType.CurrencyType_OldWorldCoin2, configDataConfigableConstInt, GameFunctionType.GameFunctionType_GuildAssistShared);
		m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.AssistSharedDelegateMission));
		m_operateLog.OutputWebActivityOperateLog("finishtask", WebActivityEventId.WebActivityEventId_GuildAssist);
	}

	public void _0024ZzD()
	{
		m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.AssistCooperateDelegateMission));
	}

	public void _0024aZD()
	{
		m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.JoinGuildExpedition));
	}

	public void _0024AZD()
	{
		DateTime p = m_compBasicCtxBase._0024PUd();
		m_dcBase._0024GBE(0uL);
		m_dcBase._0024HBE(p);
		GameEventDefault p2 = new GameEventDefault(GameEventIdDefine.GuildDisband);
		m_compEventPipeBase._0024StD(p2);
	}

	public IEnumerable<GuildInviteInfo> _0024bZD()
	{
		return m_dcBase._0024JBE();
	}

	public GuildInviteInfo _0024BZD(ulong p1)
	{
		return m_dcBase._0024JBE().Find((GuildInviteInfo guildInviteInfo) => guildInviteInfo.GuildId == p1);
	}

	public bool _0024cZD(ulong p1, out int p2)
	{
		if (!_0024dZD(p1, out p2))
		{
			return false;
		}
		DateTime dateTime = m_compBasicCtxBase._0024PUd();
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildInviteExpiredTime);
		GuildInviteInfo p3 = new GuildInviteInfo
		{
			GuildId = p1,
			ExpiredTime = dateTime.AddMinutes(configDataConfigableConstInt)
		};
		_0024CZD(p3);
		_0024OrB("AddGuildInviteInfo,UserId={0} GuildId={1}", m_compBasicCtxBase._0024qkD(), p1);
		return true;
	}

	public bool _0024CZD(GuildInviteInfo p1)
	{
		if (_0024BZD(p1.GuildId) != null)
		{
			return false;
		}
		m_dcBase._0024KBE(p1);
		return true;
	}

	public bool _0024dZD(ulong p1, out int p2)
	{
		p2 = 0;
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_Guild, out var _))
		{
			p2 = 6175;
			return false;
		}
		if (_0024BZD(p1) != null)
		{
			p2 = 6176;
			return false;
		}
		if (_0024szD())
		{
			p2 = 6177;
			return false;
		}
		DateTime dateTime = m_compBasicCtxBase._0024PUd();
		if (_0024wzD() >= dateTime)
		{
			p2 = 6178;
			return false;
		}
		return true;
	}

	public bool _0024DZD(out int p1)
	{
		p1 = 0;
		if (!_0024szD())
		{
			p1 = 6105;
			return false;
		}
		return true;
	}

	public bool _0024eZD(ulong p1, out int p2)
	{
		p2 = 0;
		if (p1 == 0)
		{
			p2 = 6166;
			return false;
		}
		DateTime dateTime = m_compBasicCtxBase._0024PUd();
		if (_0024szD())
		{
			p2 = 6104;
			return false;
		}
		if (_0024wzD() >= dateTime)
		{
			p2 = 6117;
			return false;
		}
		GuildInviteInfo guildInviteInfo = _0024BZD(p1);
		if (guildInviteInfo == null)
		{
			p2 = 6173;
			return false;
		}
		if (guildInviteInfo._0024hJb(dateTime))
		{
			p2 = 6173;
			return false;
		}
		return true;
	}

	public void _0024EZD(bool p1, ulong p2)
	{
		if (p1)
		{
			m_dcBase._0024LBE();
		}
		else
		{
			m_dcBase._0024lBE(p2);
		}
	}

	public void _0024fZD(ulong p1)
	{
		if (_0024BZD(p1) != null)
		{
			m_dcBase._0024lBE(p1);
		}
	}

	public bool _0024FZD(out int p1)
	{
		p1 = 0;
		return true;
	}

	public void _0024Jhe(DateTime p1)
	{
		m_dcBase._0024HBE(p1);
	}

	public virtual List<int> _0024pyd()
	{
		return EnumerableEmptyRefs.EmptyListInts;
	}

	private bool _0024jYB()
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ItemOnCreateGuild);
		return m_compBagBase._0024YiD(ItemType.ItemType_Item, configDataConfigableConstInt, 1);
	}

	private void _0024JYB()
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ItemOnCreateGuild);
		m_compBagBase._0024OiD(ItemType.ItemType_Item, configDataConfigableConstInt, 1, GameFunctionType.GameFunctionType_Guild);
	}
}
