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
		m_dcBase = _0024kPB()._0024gLd();
		m_compBasicCtxBase = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compBagBase = _0024kPB()._0024ikD<IGamePlayerCompBagBase>("Bag");
		m_compDelegateMissionBase = _0024kPB()._0024ikD<IGamePlayerCompDelegateMissionBase>("DelegateMission");
		m_compDataStatisticsBase = _0024kPB()._0024ikD<IGamePlayerCompDataStatisticsBase>("DataStatistics");
		m_compCharacterBase = _0024kPB()._0024ikD<IGamePlayerCompCharacterBase>("Character");
		m_compEventPipeBase = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compFuncOpenBase = _0024kPB()._0024ikD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_operateLog = _0024kPB()._0024jkD().GetOperateLog();
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		if (m_dcBase._0024aue())
		{
			m_dcBase._0024ZTe();
			GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.KickOutGuild);
			m_compEventPipeBase._0024AnD(gameEventDefault);
		}
		return true;
	}

	public override void _0024ZPd(uint _1)
	{
		List<ulong> list = null;
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		foreach (GuildInviteInfo item in _0024HtD())
		{
			if (item._0024YIb(dateTime))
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
			m_dcBase._0024cue(item2);
		}
	}

	public override string GetName()
	{
		return "Guild";
	}

	public bool _0024YSD()
	{
		return _0024zSD() != 0;
	}

	public ulong _0024zSD()
	{
		return m_dcBase._0024xTe();
	}

	public void _0024ZSD(ulong _1)
	{
		m_dcBase._0024XTe(_1);
		m_dcBase._0024Cue();
		m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.JoinGuild));
		_0024lPB("UserId={0} Join Guild, GuildId={1}", m_compBasicCtxBase._0024PeD(), _1);
	}

	public void _0024atD()
	{
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		m_dcBase._0024XTe(0uL);
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildQuitCD);
		m_dcBase._0024YTe(dateTime.AddHours(configDataConfigableConstInt));
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.QuitGuild);
		m_compEventPipeBase._0024AnD(gameEventDefault);
	}

	public void _0024AtD()
	{
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		m_dcBase._0024XTe(0uL);
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildQuitCD);
		m_dcBase._0024YTe(dateTime.AddHours(configDataConfigableConstInt));
		m_dcBase._0024zTe();
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.KickOutGuild);
		m_compEventPipeBase._0024AnD(gameEventDefault);
	}

	public bool _0024btD(out int _1)
	{
		_1 = 0;
		if (_0024zSD() != 0)
		{
			_1 = 6104;
			return false;
		}
		if (!_0024XWB())
		{
			_1 = 6170;
			return false;
		}
		return true;
	}

	public void _0024BtD()
	{
		_0024yWB();
	}

	public bool _0024ctD(out int _1)
	{
		_1 = 0;
		if (_0024YSD())
		{
			_1 = 6104;
			return false;
		}
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		if (_0024CtD() >= dateTime)
		{
			_1 = 6117;
			return false;
		}
		return true;
	}

	public DateTime _0024CtD()
	{
		return m_dcBase._0024yTe();
	}

	public bool _0024dtD(int _1, int _1, out int _1)
	{
		_1 = 0;
		if (!_0024YSD())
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
		if (m_compCharacterBase._0024ahD(_1) == null)
		{
			_1 = 3200;
			return false;
		}
		int num = (int)m_compDataStatisticsBase._0024ykD(StatisticalDataType.AssistCooperateDelegateMission);
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildAssistCooperateDelegateMissionCount);
		if (num >= configDataConfigableConstInt)
		{
			_1 = 6137;
			return false;
		}
		List<int> list = new List<int> { _1 };
		if (!m_compDelegateMissionBase._0024pKD(configDataDelegateMissionInfo.AssistCondList, list))
		{
			_1 = 6109;
			return false;
		}
		return true;
	}

	public bool _0024DtD(int _1, List<int> _1, out int _1)
	{
		_1 = 0;
		if (!_0024YSD())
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
			if (m_compCharacterBase._0024ahD(item) == null)
			{
				_1 = 3200;
				return false;
			}
		}
		return true;
	}

	public bool _0024etD(int _1, List<int> _1, out int _1, out int _1)
	{
		_1 = 0;
		_1 = 0;
		if (!_0024DtD(_1, _1, out _1))
		{
			return false;
		}
		_1 = _0024EtD(_1, _1);
		if (_1 <= 0)
		{
			_1 = 6133;
			return false;
		}
		return true;
	}

	public int _0024EtD(int _1, List<int> _1)
	{
		ConfigDataGuildExpeditionBossInfo configDataGuildExpeditionBossInfo = ConfigDataLoader.Instance.GetConfigDataGuildExpeditionBossInfo(_1);
		if (configDataGuildExpeditionBossInfo == null)
		{
			return 0;
		}
		int num = 0;
		foreach (int item in _1)
		{
			IStaticActor staticActor = m_compCharacterBase._0024ahD(item);
			num += staticActor._0024GfC();
		}
		int num2 = 0;
		List<IStaticActor> _2 = null;
		foreach (ExpeditionCondInfo condInfo in configDataGuildExpeditionBossInfo.CondList)
		{
			GuildExpeditionConditionType condType = condInfo.CondType;
			switch (condType)
			{
			case GuildExpeditionConditionType.GuildExpeditionConditionType_Sign:
				if (m_compCharacterBase._0024BhD((IStaticActor staticActor2) => staticActor2._0024gbC() == (ActorSign)condInfo.P1, out _2, _1: true, _1))
				{
					num2 += ConfigDataLoader.Instance.GetGuildExpeditionFight(condType);
				}
				break;
			case GuildExpeditionConditionType.GuildExpeditionConditionType_Career:
				if (m_compCharacterBase._0024BhD((IStaticActor staticActor2) => staticActor2._0024ibC() == (CareerType)condInfo.P1, out _2, _1: true, _1))
				{
					num2 += ConfigDataLoader.Instance.GetGuildExpeditionFight(condType);
				}
				break;
			case GuildExpeditionConditionType.GuildExpeditionConditionType_BattlePower:
				if (m_compCharacterBase._0024BhD((IStaticActor staticActor2) => staticActor2._0024GfC() >= condInfo.P1, out _2, _1: true, _1))
				{
					num2 += ConfigDataLoader.Instance.GetGuildExpeditionFight(condType);
				}
				break;
			case GuildExpeditionConditionType.GuildExpeditionConditionType_SpecifiedCharacter:
				if (m_compCharacterBase._0024BhD((IStaticActor staticActor2) => staticActor2._0024QeC() == condInfo.P1, out _2, _1: true, _1))
				{
					num2 += ConfigDataLoader.Instance.GetGuildExpeditionFight(condType);
				}
				break;
			}
		}
		return num + (int)Math.Ceiling((double)configDataGuildExpeditionBossInfo.Fight / (double)configDataGuildExpeditionBossInfo.PlayerNumber * (double)num2 / 10000.0);
	}

	public bool _0024ftD(out int _1)
	{
		_1 = 0;
		if (!_0024YSD())
		{
			_1 = 6105;
			return false;
		}
		int num = (int)m_compDataStatisticsBase._0024ykD(StatisticalDataType.AssistSharedDelegateMission);
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildAssistSharedDelegateMissionCount);
		if (num >= configDataConfigableConstInt)
		{
			_1 = 6136;
			return false;
		}
		return true;
	}

	public void _0024FtD()
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildAssistSharedDelegateMissionGuildGoldCount);
		m_compBasicCtxBase._0024FDD(CurrencyType.CurrencyType_OldWorldCoin2, configDataConfigableConstInt, GameFunctionType.GameFunctionType_GuildAssistShared);
		m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.AssistSharedDelegateMission));
		m_operateLog.OutputWebActivityOperateLog("finishtask", WebActivityEventId.WebActivityEventId_GuildAssist);
	}

	public void _0024gtD()
	{
		m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.AssistCooperateDelegateMission));
	}

	public void _0024GtD()
	{
		m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.JoinGuildExpedition));
	}

	public void _0024htD()
	{
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		m_dcBase._0024XTe(0uL);
		m_dcBase._0024YTe(dateTime);
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.GuildDisband);
		m_compEventPipeBase._0024AnD(gameEventDefault);
	}

	public IEnumerable<GuildInviteInfo> _0024HtD()
	{
		return m_dcBase._0024Aue();
	}

	public GuildInviteInfo _0024itD(ulong _1)
	{
		return m_dcBase._0024Aue().Find((GuildInviteInfo guildInviteInfo) => guildInviteInfo.GuildId == _1);
	}

	public bool _0024ItD(ulong _1, out int _1)
	{
		if (!_0024JtD(_1, out _1))
		{
			return false;
		}
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GuildInviteExpiredTime);
		GuildInviteInfo guildInviteInfo = new GuildInviteInfo
		{
			GuildId = _1,
			ExpiredTime = dateTime.AddMinutes(configDataConfigableConstInt)
		};
		_0024jtD(guildInviteInfo);
		_0024lPB("AddGuildInviteInfo,UserId={0} GuildId={1}", m_compBasicCtxBase._0024PeD(), _1);
		return true;
	}

	public bool _0024jtD(GuildInviteInfo _1)
	{
		if (_0024itD(_1.GuildId) != null)
		{
			return false;
		}
		m_dcBase._0024Bue(_1);
		return true;
	}

	public bool _0024JtD(ulong _1, out int _1)
	{
		_1 = 0;
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_Guild, out var _))
		{
			_1 = 6175;
			return false;
		}
		if (_0024itD(_1) != null)
		{
			_1 = 6176;
			return false;
		}
		if (_0024YSD())
		{
			_1 = 6177;
			return false;
		}
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		if (_0024CtD() >= dateTime)
		{
			_1 = 6178;
			return false;
		}
		return true;
	}

	public bool _0024ktD(out int _1)
	{
		_1 = 0;
		if (!_0024YSD())
		{
			_1 = 6105;
			return false;
		}
		return true;
	}

	public bool _0024KtD(ulong _1, out int _1)
	{
		_1 = 0;
		if (_1 == 0)
		{
			_1 = 6166;
			return false;
		}
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		if (_0024YSD())
		{
			_1 = 6104;
			return false;
		}
		if (_0024CtD() >= dateTime)
		{
			_1 = 6117;
			return false;
		}
		GuildInviteInfo guildInviteInfo = _0024itD(_1);
		if (guildInviteInfo == null)
		{
			_1 = 6173;
			return false;
		}
		if (guildInviteInfo._0024YIb(dateTime))
		{
			_1 = 6173;
			return false;
		}
		return true;
	}

	public void _0024ltD(bool _1, ulong _1)
	{
		if (_1)
		{
			m_dcBase._0024Cue();
		}
		else
		{
			m_dcBase._0024cue(_1);
		}
	}

	public void _0024LtD(ulong _1)
	{
		if (_0024itD(_1) != null)
		{
			m_dcBase._0024cue(_1);
		}
	}

	public bool _0024mtD(out int _1)
	{
		_1 = 0;
		return true;
	}

	public void _0024cae(DateTime _1)
	{
		m_dcBase._0024YTe(_1);
	}

	public virtual List<int> _0024ISd()
	{
		return EnumerableEmptyRefs.EmptyListInts;
	}

	private bool _0024XWB()
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ItemOnCreateGuild);
		return m_compBagBase._0024ycD(ItemType.ItemType_Item, configDataConfigableConstInt, 1);
	}

	private void _0024yWB()
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_ItemOnCreateGuild);
		m_compBagBase._0024ocD(ItemType.ItemType_Item, configDataConfigableConstInt, 1, GameFunctionType.GameFunctionType_Guild);
	}
}
