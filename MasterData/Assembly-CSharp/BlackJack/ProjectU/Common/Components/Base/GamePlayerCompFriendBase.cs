using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;
using BlackJack.UtilityTools;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common.Components.Base;

public class GamePlayerCompFriendBase(IGamePlayerCompOwner _1) : GamePlayerCompBase(_1), IGamePlayerCompFriendBase, IGamePlayerComp, IGamePlayerFriendBase
{
	protected IFriendDataContainerBase m_dcBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtx;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected IGamePlayerCompEventDispatcherBase m_compEventDispatcherBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	private IGamePlayerCompSummaryBase _0024FKb;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected int m_askWordId;

	protected List<ReceiveWordInfo> m_receiveWordFromFriendList = new List<ReceiveWordInfo>();

	protected IOperateLog m_operateLog;

	public sealed override string GetName()
	{
		return "Friend";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_dcBase = _0024fQB()._0024zPd();
		m_compBasicCtx = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compCharacterBase = _0024fQB()._0024ypD<IGamePlayerCompCharacterBase>("Character");
		m_compBagBase = _0024fQB()._0024ypD<IGamePlayerCompBagBase>("Bag");
		m_compOperationalActivityBase = _0024fQB()._0024ypD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compFuncOpenBase = _0024fQB()._0024ypD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		_0024FKb = _0024fQB()._0024ypD<IGamePlayerCompSummaryBase>("Summary");
		m_compBattleBase = _0024fQB()._0024ypD<IGamePlayerCompBattleBase>("Battle");
		m_compEventPipeBase = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_operateLog = _0024fQB()._0024zpD().GetOperateLog();
		m_compBasicCtx.EventOnDailyRefresh += () =>
		{
			m_dcBase._0024uYe();
			m_dcBase._0024xYe();
			m_dcBase._0024cze();
			m_askWordId = 0;
			m_receiveWordFromFriendList.Clear();
			m_dcBase._0024jze();
			m_dcBase._0024lze(0);
			m_dcBase._0024pze();
		};
		m_compOperationalActivityBase.EventOnAddNewOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024qIe() == OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious)
			{
				_0024gQB("GamePlayerCompFriendBase::OnAddWordsAuspiciousActivity activityId={0}", iLBOperationalActivityBase._0024pIe());
				_0024AUD();
				m_dcBase._0024Kze(iLBOperationalActivityBase._0024pIe());
				int  = 0;
				if (_0024TTB(out ))
				{
					CoupletsInfo coupletsInfo = new CoupletsInfo();
					coupletsInfo.m_coupletsId = ;
					m_dcBase._0024gze(coupletsInfo);
				}
				else
				{
					_0024HQB("GamePlayerCompFriendBase::OnAddWordsAuspiciousActivity GetNextWordsAuspiciousCouplets Fail.");
				}
			}
		};
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024qIe() == OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious && m_dcBase._0024kze() == iLBOperationalActivityBase._0024pIe())
			{
				_0024AUD();
			}
		};
		m_compBasicCtx.EventOnDailyRefresh += () =>
		{
			m_dcBase._0024uYe();
			m_dcBase._0024xYe();
			m_dcBase._0024cze();
			m_askWordId = 0;
			m_receiveWordFromFriendList.Clear();
			m_dcBase._0024jze();
			m_dcBase._0024lze(0);
			m_dcBase._0024pze();
		};
		return true;
	}

	public override bool _0024Kvd()
	{
		if (!base._0024Kvd())
		{
			return false;
		}
		m_compBasicCtx.EventOnPlayerLevelUp += delegate
		{
			_0024VTB();
		};
		return true;
	}

	public void _0024EuD(string _1)
	{
		_0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe")._0024QsD(new GameEventDefault(GameEventIdDefine.FriendInvite, 1));
		m_operateLog.OutputWebActivityOperateLog("finishtask", WebActivityEventId.WebActivityEventId_SendFriendInvite);
	}

	public bool _0024fuD(string _1, out int _1)
	{
		_1 = 0;
		if (_0024FuD(_1))
		{
			_1 = 4136;
			return false;
		}
		if (m_dcBase._0024TYe().Count >= ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DailyFriendLikeMaxCount))
		{
			_1 = 4137;
			return false;
		}
		return true;
	}

	public bool _0024FuD(string _1)
	{
		return m_dcBase._0024TYe().Contains(_1);
	}

	public bool _0024guD(string _1)
	{
		if (_0024FuD(_1))
		{
			return false;
		}
		m_dcBase._0024UYe(_1);
		return true;
	}

	public bool _0024GuD(string _1, out int _1)
	{
		_1 = 0;
		if (_1.Length > ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_BusinessCardDescMaxLength))
		{
			_1 = 4138;
			return false;
		}
		return true;
	}

	public virtual bool _0024EWd(string _1)
	{
		return false;
	}

	public uint _0024huD()
	{
		return m_dcBase._0024SYe();
	}

	public uint _0024HuD(uint _1)
	{
		return m_dcBase._0024tYe(_1);
	}

	public void _0024iuD(string _1)
	{
		m_dcBase._0024vYe(_1);
		_0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe")._0024QsD(new GameEventDefault(GameEventIdDefine.BusinessCardSet));
	}

	public BusinessCardInfoSet _0024IuD()
	{
		return m_dcBase._0024VYe();
	}

	public bool _0024juD(Dictionary<BusinessCardDisPlayCharacterSite, int> _1, out int _1)
	{
		_1 = 0;
		if (_1 == null || _1.Count != 5)
		{
			_1 = 4142;
			return false;
		}
		List<BusinessCardDisPlayCharacterSite> list = new List<BusinessCardDisPlayCharacterSite>(_1.Keys);
		if (list.Distinct().Count() != list.Count)
		{
			_1 = 4143;
			return false;
		}
		List<int> list2 = new List<int>(_1.Values);
		list2.RemoveAll((int num) => num == 0);
		if (list2.Distinct().Count() != list2.Count)
		{
			_1 = 4144;
			return false;
		}
		foreach (int item in list2)
		{
			if (m_compCharacterBase._0024qmD(item) == null)
			{
				_1 = 4145;
				return false;
			}
		}
		return true;
	}

	public bool _0024JuD(string _1, out int _1)
	{
		_1 = 0;
		if (string.IsNullOrEmpty(_1))
		{
			_1 = -33;
			return false;
		}
		if (!_0024EWd(_1))
		{
			_1 = 4131;
			return false;
		}
		if (!_0024OTB(_1))
		{
			_1 = 4150;
			return false;
		}
		if (m_dcBase._0024WYe().Contains(_1))
		{
			_1 = 4151;
			return false;
		}
		return true;
	}

	public void _0024kuD(string _1)
	{
		_0024pTB(1);
		m_dcBase._0024XYe(_1);
	}

	public virtual void _0024NWd(int _1)
	{
		_0024pTB(_1);
	}

	public bool _0024KuD(string _1, out int _1)
	{
		_1 = 0;
		if (string.IsNullOrEmpty(_1))
		{
			_1 = -33;
			return false;
		}
		if (!_0024EWd(_1))
		{
			_1 = 4131;
			return false;
		}
		if (!m_dcBase._0024ZYe().Contains(_1))
		{
			_1 = 4152;
			return false;
		}
		if (_0024PTB() <= 0)
		{
			_1 = 4156;
			return false;
		}
		return true;
	}

	public bool _0024luD(string _1)
	{
		m_dcBase._0024aze(_1);
		return true;
	}

	public void _0024LuD(string _1)
	{
		_0024QTB(1);
		m_dcBase._0024Cze(1);
		m_dcBase._0024Aze(_1);
	}

	public bool _0024muD(out int _1)
	{
		_1 = 0;
		if (m_dcBase._0024ZYe().Count == 0)
		{
			_1 = 4160;
			return false;
		}
		if (_0024PTB() <= 0)
		{
			_1 = 4156;
			return false;
		}
		return true;
	}

	public void _0024MuD()
	{
		m_dcBase._0024xYe();
	}

	public bool _0024nuD(CoupletsScrollType _1, int _1, int _1, out int _1)
	{
		if (!m_compOperationalActivityBase._0024kAe(OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious, out _1, ActivtyOpenLimitFlag.RewardEnd))
		{
			return false;
		}
		if (m_dcBase._0024hze() == null)
		{
			_1 = -33;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataWordsAuspiciousCoupletsInfo(m_dcBase._0024hze().m_coupletsId).GetWordFillInfos(_1).Find((WordFillInfo wordFillInfo) => wordFillInfo.WordId == _1 && wordFillInfo.WordIndex == _1) == null)
		{
			_1 = 4162;
			return false;
		}
		if (m_dcBase._0024Eze(_1) <= 0)
		{
			_1 = 4163;
			return false;
		}
		if (m_dcBase._0024Fze(_1).Contains(_1))
		{
			_1 = 4164;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024NuD(out int _1)
	{
		if (!m_compOperationalActivityBase._0024kAe(OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious, out _1, ActivtyOpenLimitFlag.RewardEnd))
		{
			return false;
		}
		CoupletsInfo coupletsInfo = m_dcBase._0024hze();
		if (coupletsInfo == null)
		{
			_1 = -33;
			return false;
		}
		if (coupletsInfo.m_isReceiveReward)
		{
			_1 = 4173;
			return false;
		}
		if (!_0024rTB())
		{
			_1 = 4165;
			return false;
		}
		if (m_compBagBase._0024RhD())
		{
			_1 = 3001;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024ouD(int _1, out int _1)
	{
		if (!m_compOperationalActivityBase._0024kAe(OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious, out _1, ActivtyOpenLimitFlag.InOperation))
		{
			return false;
		}
		ConfigDataWordsAuspiciousInfo configDataWordsAuspiciousInfo = ConfigDataLoader.Instance.GetConfigDataWordsAuspiciousInfo(_1);
		if (configDataWordsAuspiciousInfo == null || !configDataWordsAuspiciousInfo.IsFillable)
		{
			_1 = -33;
			return false;
		}
		if (m_askWordId > 0)
		{
			_1 = 4166;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024OuD(out int _1)
	{
		if (!m_compOperationalActivityBase._0024kAe(OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious, out _1, ActivtyOpenLimitFlag.RewardEnd))
		{
			return false;
		}
		int num = _0024VuD();
		if (ConfigDataLoader.Instance.GetConfigDataSpringFestivalInfo(num) == null)
		{
			_1 = -111;
			return false;
		}
		if (m_receiveWordFromFriendList.Count <= 0 && m_dcBase._0024mze().Count <= 0)
		{
			_1 = 4167;
			return false;
		}
		if (m_compBagBase._0024RhD())
		{
			_1 = 3001;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024puD(string _1, int _1, out int _1)
	{
		if (!m_compOperationalActivityBase._0024kAe(OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious, out _1, ActivtyOpenLimitFlag.InOperation))
		{
			return false;
		}
		ConfigDataWordsAuspiciousInfo configDataWordsAuspiciousInfo = ConfigDataLoader.Instance.GetConfigDataWordsAuspiciousInfo(_1);
		if (configDataWordsAuspiciousInfo == null || !configDataWordsAuspiciousInfo.IsFillable)
		{
			_1 = -33;
			return false;
		}
		int num = _0024VuD();
		ConfigDataSpringFestivalInfo configDataSpringFestivalInfo = ConfigDataLoader.Instance.GetConfigDataSpringFestivalInfo(num);
		if (configDataSpringFestivalInfo == null)
		{
			_1 = -111;
			return false;
		}
		int wordsAuspiciousHasWord4GiveLimit = configDataSpringFestivalInfo.WordsAuspiciousHasWord4GiveLimit;
		if (m_dcBase._0024Eze(_1) < wordsAuspiciousHasWord4GiveLimit)
		{
			_1 = 4163;
			return false;
		}
		if (_0024tuD(_1))
		{
			_1 = 4168;
			return false;
		}
		int wordsAuspiciousGiveWordLimit = configDataSpringFestivalInfo.WordsAuspiciousGiveWordLimit;
		if (m_dcBase._0024Jze().Count >= wordsAuspiciousGiveWordLimit)
		{
			_1 = 4172;
			return false;
		}
		if (m_compBagBase._0024RhD())
		{
			_1 = 3001;
			return false;
		}
		_1 = 0;
		return true;
	}

	public CoupletsInfo _0024PuD()
	{
		return m_dcBase._0024hze();
	}

	public IEnumerable<int> _0024quD()
	{
		return m_dcBase._0024ize();
	}

	public IEnumerable<KeyValuePair<int, int>> _0024QuD()
	{
		return m_dcBase._0024eze();
	}

	public int _0024ruD()
	{
		return m_askWordId;
	}

	public IEnumerable<ReceiveWordInfo> _0024RuD()
	{
		List<ReceiveWordInfo> list = new List<ReceiveWordInfo>();
		list.AddRange(m_receiveWordFromFriendList);
		foreach (int item in m_dcBase._0024mze())
		{
			ReceiveWordInfo receiveWordInfo = new ReceiveWordInfo();
			receiveWordInfo.m_source = ReceiveWordSource.System;
			receiveWordInfo.m_wordId = item;
			list.Add(receiveWordInfo);
		}
		return list;
	}

	public IEnumerable<int> _0024suD()
	{
		return m_dcBase._0024mze();
	}

	public IEnumerable<string> _0024SuD()
	{
		return m_dcBase._0024Jze();
	}

	public bool _0024tuD(string _1)
	{
		return m_dcBase._0024Jze().Contains(_1);
	}

	public int _0024TuD()
	{
		return m_dcBase._0024Lze();
	}

	public void _0024uuD(int _1)
	{
		m_askWordId = _1;
	}

	public void _0024UuD(List<ReceiveWordInfo> _1)
	{
		List<int> list = new List<int>();
		foreach (ReceiveWordInfo item in _1)
		{
			if (item.m_source == ReceiveWordSource.System)
			{
				list.Add(item.m_wordId);
			}
			else if (item.m_source == ReceiveWordSource.Friend)
			{
				m_receiveWordFromFriendList.Add(item);
			}
		}
		m_dcBase._0024Mze(list);
	}

	public void _0024vuD(int _1, List<ReceiveWordInfo> _1)
	{
		m_askWordId = _1;
		m_receiveWordFromFriendList.Clear();
		if (_1 != null)
		{
			m_receiveWordFromFriendList.AddRange(_1);
		}
	}

	public int _0024VuD()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024UYD(OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious, ActivtyOpenLimitFlag.InOperation);
		if (iLBOperationalActivityBase == null)
		{
			return 0;
		}
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(iLBOperationalActivityBase._0024pIe());
		if (configDataOperationalActivityInfo == null)
		{
			return 0;
		}
		if (configDataOperationalActivityInfo.OperationalActivityParms.Count > 0)
		{
			return configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P2;
		}
		return 0;
	}

	public List<int> _0024wuD()
	{
		return m_dcBase._0024oze();
	}

	public bool _0024WuD(List<int> _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_FriendAssistance, out _1))
		{
			return false;
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_FriendAssistanceSettingLimit);
		if (_1.Count > configDataConfigableConstInt)
		{
			_1 = 4174;
			return false;
		}
		if (_1.Distinct().Count() != Enumerable.Count(_1))
		{
			_1 = 4175;
			return false;
		}
		if (m_dcBase._0024oze().Equal(_1, _1: true))
		{
			_1 = 0;
			return true;
		}
		foreach (int item in _1)
		{
			if (m_compCharacterBase._0024omD(item) == null)
			{
				_1 = 4176;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	public bool _0024xuD(string _1, int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_FriendAssistance, out _1))
		{
			return false;
		}
		if (!m_compBattleBase._0024OJd(out _1))
		{
			return false;
		}
		if (_1 == m_compBasicCtx._0024ojD())
		{
			_1 = 4177;
			return false;
		}
		FriendAidBattleInfo friendAidBattleInfo = m_compBattleBase._0024nJd();
		if (friendAidBattleInfo != null && friendAidBattleInfo.m_isConfirm)
		{
			_1 = 4178;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024XuD(string _1, int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_FriendAssistance, out _1))
		{
			return false;
		}
		if (!m_compBattleBase._0024OJd(out _1))
		{
			return false;
		}
		FriendAidBattleInfo friendAidBattleInfo = m_compBattleBase._0024nJd();
		if (friendAidBattleInfo == null || friendAidBattleInfo.m_charInfo == null)
		{
			_1 = 4179;
			return false;
		}
		if (friendAidBattleInfo.m_isConfirm)
		{
			_1 = 4178;
			return false;
		}
		if (friendAidBattleInfo.m_userId != _1 || friendAidBattleInfo.m_charInfo.m_charId != _1)
		{
			_1 = 4180;
			return false;
		}
		_1 = 0;
		return true;
	}

	public long _0024yuD(long _1)
	{
		_1 = m_compBasicCtx._0024nID(CurrencyType.CurrencyType_OldWorldCoin2, _1);
		if (_1 <= 0)
		{
			_0024gQB("OnFriendAidReputationReward, reputation:{0}", _1);
			return _1;
		}
		m_compBasicCtx._0024eID(CurrencyType.CurrencyType_OldWorldCoin2, _1, GameFunctionType.GameFunctionType_FriendAssistance);
		m_dcBase._0024Pze((int)_1);
		Dictionary<string, string> dictionary = new Dictionary<string, string> { 
		{
			"quantity",
			_1.ToString()
		} };
		m_operateLog.OutputWebActivityOperateLog("finishtask", WebActivityEventId.WebActivityEventId_GetOldWorldCoin2WithFriendAid, dictionary);
		return _1;
	}

	public int _0024YuD()
	{
		return m_dcBase._0024qze();
	}

	public void _0024zuD(int _1, int _1)
	{
		int _2 = 0;
		if (!m_compOperationalActivityBase._0024kAe(OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious, out _2, ActivtyOpenLimitFlag.RewardEnd))
		{
			_0024gQB("AddWordsAuspiciousWord failed, errCode={0} wordId={1} addCount={2}", _2, _1, _1);
			return;
		}
		ConfigDataWordsAuspiciousInfo configDataWordsAuspiciousInfo = ConfigDataLoader.Instance.GetConfigDataWordsAuspiciousInfo(_1);
		if (configDataWordsAuspiciousInfo != null && configDataWordsAuspiciousInfo.IsFillable)
		{
			m_dcBase._0024Dze(_1, _1);
			_0024gQB("GamePlayerCompFriendBase::AddWordsAuspiciousWord wordId={0} addCount={1} count={2}", _1, _1, m_dcBase._0024Eze(_1));
		}
	}

	public virtual void _0024ZuD(List<int> _1)
	{
		m_dcBase._0024Oze(_1);
		_0024FKb._0024HyD(_1);
	}

	public bool _0024oTB(UserSummary _1)
	{
		return _0024OTB(_1.UserId);
	}

	public bool _0024OTB(string _1)
	{
		int currChannelIdFromUserId = _0024fQB()._0024zpD().GetCurrChannelIdFromUserId(m_compBasicCtx._0024ojD());
		int currChannelIdFromUserId2 = _0024fQB()._0024zpD().GetCurrChannelIdFromUserId(_1);
		if (currChannelIdFromUserId != -1 && currChannelIdFromUserId2 != -1)
		{
			return currChannelIdFromUserId == currChannelIdFromUserId2;
		}
		return false;
	}

	protected virtual void _0024aUD()
	{
		m_dcBase._0024uYe();
		m_dcBase._0024xYe();
		m_dcBase._0024cze();
		m_askWordId = 0;
		m_receiveWordFromFriendList.Clear();
		m_dcBase._0024jze();
		m_dcBase._0024lze(0);
		m_dcBase._0024pze();
	}

	protected void _0024pTB(int _1)
	{
		int num = _1;
		ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_FriendGainReputationCount;
		int num2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId) - m_dcBase._0024zYe();
		_1 = Math.Min(_1, num2);
		_0024gQB("Try2GainReputation count={0} leftCount={1}", _1, num2);
		if (_1 <= 0)
		{
			return;
		}
		configableConstId = ConfigableConstId.ConfigableConstId_FriendGainReputationValue;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
		long num3 = configDataConfigableConstInt * _1;
		long num4 = m_compBasicCtx._0024fID(CurrencyType.CurrencyType_OldWorldCoin2);
		if (num4 <= 0)
		{
			m_compEventPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.FriendGiveReputation, 0, num));
			return;
		}
		if (num4 < num3)
		{
			num3 = num4;
			_1 = (int)Math.Ceiling((double)num4 * 1.0 / (double)configDataConfigableConstInt);
		}
		m_compBasicCtx._0024eID(CurrencyType.CurrencyType_OldWorldCoin2, num3, GameFunctionType.GameFunctionType_FriendshipGiving);
		m_dcBase._0024YYe(_1);
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.FriendGiveReputation, (int)num3, num);
		m_compEventPipeBase._0024QsD(gameEventDefault);
	}

	protected int _0024PTB()
	{
		ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_FriendReceiveEnergyCount;
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId) - m_dcBase._0024dze();
	}

	protected void _0024qTB(List<string> _1)
	{
		_0024QTB(_1.Count);
		m_dcBase._0024Cze(_1.Count);
		m_dcBase._0024bze(_1);
	}

	protected void _0024QTB(int _1)
	{
		ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_FriendReceiveEnergyValue;
		int num = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId) * _1;
		m_compBasicCtx._0024BjD(num, GameFunctionType.GameFunctionType_FriendshipGiving, true);
	}

	protected bool _0024rTB()
	{
		ConfigDataWordsAuspiciousCoupletsInfo configDataWordsAuspiciousCoupletsInfo = ConfigDataLoader.Instance.GetConfigDataWordsAuspiciousCoupletsInfo(m_dcBase._0024hze().m_coupletsId);
		foreach (CoupletsScrollType value in Enum.GetValues(typeof(CoupletsScrollType)))
		{
			List<WordFillInfo> wordFillInfos = configDataWordsAuspiciousCoupletsInfo.GetWordFillInfos(value);
			if (m_dcBase._0024Fze(value).Count() != wordFillInfos.Count)
			{
				return false;
			}
		}
		return true;
	}

	protected void _0024RTB(CoupletsScrollType _1, int _1, int _1)
	{
		int num = m_dcBase._0024Eze(_1);
		_0024zuD(_1, -1);
		m_dcBase._0024fze(_1, _1);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("wordid", (object)_1.ToString());
		m_operateLog.OutputScoreChangeOperateLog(null, ScoreType.ScoreType_WordsAuspicious, null, ScoreChangeType.ScoreChangeType_WordsAuspiciousFillCouplets, num, m_dcBase._0024Eze(_1), 0, 0, JsonConvert.SerializeObject(dictionary));
	}

	protected void _0024sTB()
	{
		m_dcBase._0024Gze();
		int coupletsId = m_dcBase._0024hze().m_coupletsId;
		m_dcBase._0024Hze(coupletsId);
		int  = 0;
		if (_0024TTB(out ))
		{
			CoupletsInfo coupletsInfo = new CoupletsInfo();
			coupletsInfo.m_coupletsId = ;
			m_dcBase._0024gze(coupletsInfo);
		}
	}

	protected void _0024STB(string _1, int _1)
	{
		m_dcBase._0024Ize(_1);
		int num = m_dcBase._0024Eze(_1);
		_0024zuD(_1, -1);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("wordid", (object)_1.ToString());
		dictionary.set_Item("frienduserid", (object)_1);
		m_operateLog.OutputScoreChangeOperateLog(null, ScoreType.ScoreType_WordsAuspicious, null, ScoreChangeType.ScoreChangeType_WordsAuspiciousGiveWord, num, m_dcBase._0024Eze(_1), 0, 0, JsonConvert.SerializeObject(dictionary));
	}

	protected void _0024tTB(List<int> _1)
	{
		m_receiveWordFromFriendList.Clear();
		m_dcBase._0024nze();
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		foreach (int item in _1)
		{
			int num = m_dcBase._0024Eze(item);
			_0024zuD(item, 1);
			dictionary.Clear();
			dictionary.set_Item("wordid", (object)item.ToString());
			m_operateLog.OutputScoreChangeOperateLog(null, ScoreType.ScoreType_WordsAuspicious, null, ScoreChangeType.ScoreChangeType_WordsAuspiciousConfirmWord, num, m_dcBase._0024Eze(item), 0, 0, JsonConvert.SerializeObject(dictionary));
		}
		int num2 = m_dcBase._0024Lze();
		num2 += _1.Count;
		m_dcBase._0024lze(num2);
	}

	protected bool _0024TTB(out int _1)
	{
		_1 = 0;
		List<int> list = m_dcBase._0024ize();
		foreach (KeyValuePair<int, ConfigDataWordsAuspiciousCoupletsInfo> item in ConfigDataLoader.Instance.GetAllConfigDataWordsAuspiciousCoupletsInfo())
		{
			ConfigDataWordsAuspiciousCoupletsInfo value = item.Value;
			if (!list.Contains(value.ID) && (value.PreCouplets <= 0 || list.Contains(value.PreCouplets)))
			{
				_1 = value.ID;
				return true;
			}
		}
		return false;
	}

	protected virtual void _0024AUD()
	{
		if (m_dcBase._0024kze() > 0)
		{
			_0024gQB("GamePlayerCompFriendBase::TryClearWordsAuspicious WordsAuspiciousInfo Clear. activityId={0}", m_dcBase._0024kze());
			m_dcBase._0024Nze();
		}
	}

	protected void _0024uTB(ILBOperationalActivityBase _1)
	{
		if (_1._0024qIe() == OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious)
		{
			_0024gQB("GamePlayerCompFriendBase::OnAddWordsAuspiciousActivity activityId={0}", _1._0024pIe());
			_0024AUD();
			m_dcBase._0024Kze(_1._0024pIe());
			int _2 = 0;
			if (_0024TTB(out _2))
			{
				CoupletsInfo coupletsInfo = new CoupletsInfo();
				coupletsInfo.m_coupletsId = _2;
				m_dcBase._0024gze(coupletsInfo);
			}
			else
			{
				_0024HQB("GamePlayerCompFriendBase::OnAddWordsAuspiciousActivity GetNextWordsAuspiciousCouplets Fail.");
			}
		}
	}

	private void _0024UTB(ILBOperationalActivityBase _1)
	{
		if (_1._0024qIe() == OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious && m_dcBase._0024kze() == _1._0024pIe())
		{
			_0024AUD();
		}
	}

	private void _0024vTB(int _1)
	{
		_0024VTB();
	}

	protected void _0024VTB()
	{
		if (m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_FriendAssistance, out var _) && !m_dcBase._0024oze().Any())
		{
			int item = m_compCharacterBase._0024HMD();
			List<int> list = new List<int> { item };
			_0024ZuD(list);
		}
	}
}
