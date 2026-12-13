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

	private IGamePlayerCompSummaryBase _0024FIb;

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
		m_dcBase = _0024kPB()._0024wld();
		m_compBasicCtx = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compCharacterBase = _0024kPB()._0024ikD<IGamePlayerCompCharacterBase>("Character");
		m_compBagBase = _0024kPB()._0024ikD<IGamePlayerCompBagBase>("Bag");
		m_compOperationalActivityBase = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compFuncOpenBase = _0024kPB()._0024ikD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		_0024FIb = _0024kPB()._0024ikD<IGamePlayerCompSummaryBase>("Summary");
		m_compBattleBase = _0024kPB()._0024ikD<IGamePlayerCompBattleBase>("Battle");
		m_compEventPipeBase = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_operateLog = _0024kPB()._0024jkD().GetOperateLog();
		m_compBasicCtx.EventOnDailyRefresh += () =>
		{
			m_dcBase._0024aSe();
			m_dcBase._0024dSe();
			m_dcBase._0024iSe();
			m_askWordId = 0;
			m_receiveWordFromFriendList.Clear();
			m_dcBase._0024pSe();
			m_dcBase._0024rSe(0);
			m_dcBase._0024vSe();
		};
		m_compOperationalActivityBase.EventOnAddNewOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024eCe() == OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious)
			{
				_0024lPB("GamePlayerCompFriendBase::OnAddWordsAuspiciousActivity activityId={0}", iLBOperationalActivityBase._0024dCe());
				_0024KpD();
				m_dcBase._0024QSe(iLBOperationalActivityBase._0024dCe());
				int  = 0;
				if (_0024YSB(out ))
				{
					CoupletsInfo coupletsInfo = new CoupletsInfo();
					coupletsInfo.m_coupletsId = ;
					m_dcBase._0024mSe(coupletsInfo);
				}
				else
				{
					_0024MPB("GamePlayerCompFriendBase::OnAddWordsAuspiciousActivity GetNextWordsAuspiciousCouplets Fail.");
				}
			}
		};
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024eCe() == OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious && m_dcBase._0024qSe() == iLBOperationalActivityBase._0024dCe())
			{
				_0024KpD();
			}
		};
		m_compBasicCtx.EventOnDailyRefresh += () =>
		{
			m_dcBase._0024aSe();
			m_dcBase._0024dSe();
			m_dcBase._0024iSe();
			m_askWordId = 0;
			m_receiveWordFromFriendList.Clear();
			m_dcBase._0024pSe();
			m_dcBase._0024rSe(0);
			m_dcBase._0024vSe();
		};
		return true;
	}

	public override bool _0024GQd()
	{
		if (!base._0024GQd())
		{
			return false;
		}
		m_compBasicCtx.EventOnPlayerLevelUp += delegate
		{
			_0024AtB();
		};
		return true;
	}

	public void _0024OOD(string _1)
	{
		_0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe")._0024AnD(new GameEventDefault(GameEventIdDefine.FriendInvite, 1));
		m_operateLog.OutputWebActivityOperateLog("finishtask", WebActivityEventId.WebActivityEventId_SendFriendInvite);
	}

	public bool _0024pOD(string _1, out int _1)
	{
		_1 = 0;
		if (_0024POD(_1))
		{
			_1 = 4136;
			return false;
		}
		if (m_dcBase._0024Zse().Count >= ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DailyFriendLikeMaxCount))
		{
			_1 = 4137;
			return false;
		}
		return true;
	}

	public bool _0024POD(string _1)
	{
		return m_dcBase._0024Zse().Contains(_1);
	}

	public bool _0024qOD(string _1)
	{
		if (_0024POD(_1))
		{
			return false;
		}
		m_dcBase._0024ASe(_1);
		return true;
	}

	public bool _0024QOD(string _1, out int _1)
	{
		_1 = 0;
		if (_1.Length > ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_BusinessCardDescMaxLength))
		{
			_1 = 4138;
			return false;
		}
		return true;
	}

	public virtual bool _0024Asd(string _1)
	{
		return false;
	}

	public uint _0024rOD()
	{
		return m_dcBase._0024Yse();
	}

	public uint _0024ROD(uint _1)
	{
		return m_dcBase._0024zse(_1);
	}

	public void _0024sOD(string _1)
	{
		m_dcBase._0024bSe(_1);
		_0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe")._0024AnD(new GameEventDefault(GameEventIdDefine.BusinessCardSet));
	}

	public BusinessCardInfoSet _0024SOD()
	{
		return m_dcBase._0024BSe();
	}

	public bool _0024tOD(Dictionary<BusinessCardDisPlayCharacterSite, int> _1, out int _1)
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
			if (m_compCharacterBase._0024ahD(item) == null)
			{
				_1 = 4145;
				return false;
			}
		}
		return true;
	}

	public bool _0024TOD(string _1, out int _1)
	{
		_1 = 0;
		if (string.IsNullOrEmpty(_1))
		{
			_1 = -33;
			return false;
		}
		if (!_0024Asd(_1))
		{
			_1 = 4131;
			return false;
		}
		if (!_0024TSB(_1))
		{
			_1 = 4150;
			return false;
		}
		if (m_dcBase._0024CSe().Contains(_1))
		{
			_1 = 4151;
			return false;
		}
		return true;
	}

	public void _0024uOD(string _1)
	{
		_0024uSB(1);
		m_dcBase._0024DSe(_1);
	}

	public virtual void _0024Jsd(int _1)
	{
		_0024uSB(_1);
	}

	public bool _0024UOD(string _1, out int _1)
	{
		_1 = 0;
		if (string.IsNullOrEmpty(_1))
		{
			_1 = -33;
			return false;
		}
		if (!_0024Asd(_1))
		{
			_1 = 4131;
			return false;
		}
		if (!m_dcBase._0024FSe().Contains(_1))
		{
			_1 = 4152;
			return false;
		}
		if (_0024USB() <= 0)
		{
			_1 = 4156;
			return false;
		}
		return true;
	}

	public bool _0024vOD(string _1)
	{
		m_dcBase._0024gSe(_1);
		return true;
	}

	public void _0024VOD(string _1)
	{
		_0024VSB(1);
		m_dcBase._0024ISe(1);
		m_dcBase._0024GSe(_1);
	}

	public bool _0024wOD(out int _1)
	{
		_1 = 0;
		if (m_dcBase._0024FSe().Count == 0)
		{
			_1 = 4160;
			return false;
		}
		if (_0024USB() <= 0)
		{
			_1 = 4156;
			return false;
		}
		return true;
	}

	public void _0024WOD()
	{
		m_dcBase._0024dSe();
	}

	public bool _0024xOD(CoupletsScrollType _1, int _1, int _1, out int _1)
	{
		if (!m_compOperationalActivityBase._0024SvD(OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious, out _1, ActivtyOpenLimitFlag.RewardEnd))
		{
			return false;
		}
		if (m_dcBase._0024nSe() == null)
		{
			_1 = -33;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataWordsAuspiciousCoupletsInfo(m_dcBase._0024nSe().m_coupletsId).GetWordFillInfos(_1).Find((WordFillInfo wordFillInfo) => wordFillInfo.WordId == _1 && wordFillInfo.WordIndex == _1) == null)
		{
			_1 = 4162;
			return false;
		}
		if (m_dcBase._0024KSe(_1) <= 0)
		{
			_1 = 4163;
			return false;
		}
		if (m_dcBase._0024LSe(_1).Contains(_1))
		{
			_1 = 4164;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024XOD(out int _1)
	{
		if (!m_compOperationalActivityBase._0024SvD(OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious, out _1, ActivtyOpenLimitFlag.RewardEnd))
		{
			return false;
		}
		CoupletsInfo coupletsInfo = m_dcBase._0024nSe();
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
		if (!_0024wSB())
		{
			_1 = 4165;
			return false;
		}
		if (m_compBagBase._0024tcD())
		{
			_1 = 3001;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024yOD(int _1, out int _1)
	{
		if (!m_compOperationalActivityBase._0024SvD(OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious, out _1, ActivtyOpenLimitFlag.InOperation))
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

	public bool _0024YOD(out int _1)
	{
		if (!m_compOperationalActivityBase._0024SvD(OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious, out _1, ActivtyOpenLimitFlag.RewardEnd))
		{
			return false;
		}
		int num = _0024FpD();
		if (ConfigDataLoader.Instance.GetConfigDataSpringFestivalInfo(num) == null)
		{
			_1 = -111;
			return false;
		}
		if (m_receiveWordFromFriendList.Count <= 0 && m_dcBase._0024sSe().Count <= 0)
		{
			_1 = 4167;
			return false;
		}
		if (m_compBagBase._0024tcD())
		{
			_1 = 3001;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024zOD(string _1, int _1, out int _1)
	{
		if (!m_compOperationalActivityBase._0024SvD(OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious, out _1, ActivtyOpenLimitFlag.InOperation))
		{
			return false;
		}
		ConfigDataWordsAuspiciousInfo configDataWordsAuspiciousInfo = ConfigDataLoader.Instance.GetConfigDataWordsAuspiciousInfo(_1);
		if (configDataWordsAuspiciousInfo == null || !configDataWordsAuspiciousInfo.IsFillable)
		{
			_1 = -33;
			return false;
		}
		int num = _0024FpD();
		ConfigDataSpringFestivalInfo configDataSpringFestivalInfo = ConfigDataLoader.Instance.GetConfigDataSpringFestivalInfo(num);
		if (configDataSpringFestivalInfo == null)
		{
			_1 = -111;
			return false;
		}
		int wordsAuspiciousHasWord4GiveLimit = configDataSpringFestivalInfo.WordsAuspiciousHasWord4GiveLimit;
		if (m_dcBase._0024KSe(_1) < wordsAuspiciousHasWord4GiveLimit)
		{
			_1 = 4163;
			return false;
		}
		if (_0024dpD(_1))
		{
			_1 = 4168;
			return false;
		}
		int wordsAuspiciousGiveWordLimit = configDataSpringFestivalInfo.WordsAuspiciousGiveWordLimit;
		if (m_dcBase._0024PSe().Count >= wordsAuspiciousGiveWordLimit)
		{
			_1 = 4172;
			return false;
		}
		if (m_compBagBase._0024tcD())
		{
			_1 = 3001;
			return false;
		}
		_1 = 0;
		return true;
	}

	public CoupletsInfo _0024ZOD()
	{
		return m_dcBase._0024nSe();
	}

	public IEnumerable<int> _0024apD()
	{
		return m_dcBase._0024oSe();
	}

	public IEnumerable<KeyValuePair<int, int>> _0024ApD()
	{
		return m_dcBase._0024kSe();
	}

	public int _0024bpD()
	{
		return m_askWordId;
	}

	public IEnumerable<ReceiveWordInfo> _0024BpD()
	{
		List<ReceiveWordInfo> list = new List<ReceiveWordInfo>();
		list.AddRange(m_receiveWordFromFriendList);
		foreach (int item in m_dcBase._0024sSe())
		{
			ReceiveWordInfo receiveWordInfo = new ReceiveWordInfo();
			receiveWordInfo.m_source = ReceiveWordSource.System;
			receiveWordInfo.m_wordId = item;
			list.Add(receiveWordInfo);
		}
		return list;
	}

	public IEnumerable<int> _0024cpD()
	{
		return m_dcBase._0024sSe();
	}

	public IEnumerable<string> _0024CpD()
	{
		return m_dcBase._0024PSe();
	}

	public bool _0024dpD(string _1)
	{
		return m_dcBase._0024PSe().Contains(_1);
	}

	public int _0024DpD()
	{
		return m_dcBase._0024RSe();
	}

	public void _0024epD(int _1)
	{
		m_askWordId = _1;
	}

	public void _0024EpD(List<ReceiveWordInfo> _1)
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
		m_dcBase._0024SSe(list);
	}

	public void _0024fpD(int _1, List<ReceiveWordInfo> _1)
	{
		m_askWordId = _1;
		m_receiveWordFromFriendList.Clear();
		if (_1 != null)
		{
			m_receiveWordFromFriendList.AddRange(_1);
		}
	}

	public int _0024FpD()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024dTD(OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious, ActivtyOpenLimitFlag.InOperation);
		if (iLBOperationalActivityBase == null)
		{
			return 0;
		}
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(iLBOperationalActivityBase._0024dCe());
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

	public List<int> _0024gpD()
	{
		return m_dcBase._0024uSe();
	}

	public bool _0024GpD(List<int> _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_FriendAssistance, out _1))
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
		if (m_dcBase._0024uSe().Equal(_1, _1: true))
		{
			_1 = 0;
			return true;
		}
		foreach (int item in _1)
		{
			if (m_compCharacterBase._0024yGD(item) == null)
			{
				_1 = 4176;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	public bool _0024hpD(string _1, int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_FriendAssistance, out _1))
		{
			return false;
		}
		if (!m_compBattleBase._0024Mfd(out _1))
		{
			return false;
		}
		if (_1 == m_compBasicCtx._0024PeD())
		{
			_1 = 4177;
			return false;
		}
		FriendAidBattleInfo friendAidBattleInfo = m_compBattleBase._0024lfd();
		if (friendAidBattleInfo != null && friendAidBattleInfo.m_isConfirm)
		{
			_1 = 4178;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024HpD(string _1, int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_FriendAssistance, out _1))
		{
			return false;
		}
		if (!m_compBattleBase._0024Mfd(out _1))
		{
			return false;
		}
		FriendAidBattleInfo friendAidBattleInfo = m_compBattleBase._0024lfd();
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

	public long _0024ipD(long _1)
	{
		_1 = m_compBasicCtx._0024ODD(CurrencyType.CurrencyType_OldWorldCoin2, _1);
		if (_1 <= 0)
		{
			_0024lPB("OnFriendAidReputationReward, reputation:{0}", _1);
			return _1;
		}
		m_compBasicCtx._0024FDD(CurrencyType.CurrencyType_OldWorldCoin2, _1, GameFunctionType.GameFunctionType_FriendAssistance);
		m_dcBase._0024VSe((int)_1);
		Dictionary<string, string> dictionary = new Dictionary<string, string> { 
		{
			"quantity",
			_1.ToString()
		} };
		m_operateLog.OutputWebActivityOperateLog("finishtask", WebActivityEventId.WebActivityEventId_GetOldWorldCoin2WithFriendAid, dictionary);
		return _1;
	}

	public int _0024IpD()
	{
		return m_dcBase._0024wSe();
	}

	public void _0024jpD(int _1, int _1)
	{
		int _2 = 0;
		if (!m_compOperationalActivityBase._0024SvD(OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious, out _2, ActivtyOpenLimitFlag.RewardEnd))
		{
			_0024lPB("AddWordsAuspiciousWord failed, errCode={0} wordId={1} addCount={2}", _2, _1, _1);
			return;
		}
		ConfigDataWordsAuspiciousInfo configDataWordsAuspiciousInfo = ConfigDataLoader.Instance.GetConfigDataWordsAuspiciousInfo(_1);
		if (configDataWordsAuspiciousInfo != null && configDataWordsAuspiciousInfo.IsFillable)
		{
			m_dcBase._0024JSe(_1, _1);
			_0024lPB("GamePlayerCompFriendBase::AddWordsAuspiciousWord wordId={0} addCount={1} count={2}", _1, _1, m_dcBase._0024KSe(_1));
		}
	}

	public virtual void _0024JpD(List<int> _1)
	{
		m_dcBase._0024USe(_1);
		_0024FIb._0024qSD(_1);
	}

	public bool _0024tSB(UserSummary _1)
	{
		return _0024TSB(_1.UserId);
	}

	public bool _0024TSB(string _1)
	{
		int currChannelIdFromUserId = _0024kPB()._0024jkD().GetCurrChannelIdFromUserId(m_compBasicCtx._0024PeD());
		int currChannelIdFromUserId2 = _0024kPB()._0024jkD().GetCurrChannelIdFromUserId(_1);
		if (currChannelIdFromUserId != -1 && currChannelIdFromUserId2 != -1)
		{
			return currChannelIdFromUserId == currChannelIdFromUserId2;
		}
		return false;
	}

	protected virtual void _0024kpD()
	{
		m_dcBase._0024aSe();
		m_dcBase._0024dSe();
		m_dcBase._0024iSe();
		m_askWordId = 0;
		m_receiveWordFromFriendList.Clear();
		m_dcBase._0024pSe();
		m_dcBase._0024rSe(0);
		m_dcBase._0024vSe();
	}

	protected void _0024uSB(int _1)
	{
		int num = _1;
		ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_FriendGainReputationCount;
		int num2 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId) - m_dcBase._0024fSe();
		_1 = Math.Min(_1, num2);
		_0024lPB("Try2GainReputation count={0} leftCount={1}", _1, num2);
		if (_1 <= 0)
		{
			return;
		}
		configableConstId = ConfigableConstId.ConfigableConstId_FriendGainReputationValue;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
		long num3 = configDataConfigableConstInt * _1;
		long num4 = m_compBasicCtx._0024GDD(CurrencyType.CurrencyType_OldWorldCoin2);
		if (num4 <= 0)
		{
			m_compEventPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.FriendGiveReputation, 0, num));
			return;
		}
		if (num4 < num3)
		{
			num3 = num4;
			_1 = (int)Math.Ceiling((double)num4 * 1.0 / (double)configDataConfigableConstInt);
		}
		m_compBasicCtx._0024FDD(CurrencyType.CurrencyType_OldWorldCoin2, num3, GameFunctionType.GameFunctionType_FriendshipGiving);
		m_dcBase._0024ESe(_1);
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.FriendGiveReputation, (int)num3, num);
		m_compEventPipeBase._0024AnD(gameEventDefault);
	}

	protected int _0024USB()
	{
		ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_FriendReceiveEnergyCount;
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId) - m_dcBase._0024jSe();
	}

	protected void _0024vSB(List<string> _1)
	{
		_0024VSB(_1.Count);
		m_dcBase._0024ISe(_1.Count);
		m_dcBase._0024hSe(_1);
	}

	protected void _0024VSB(int _1)
	{
		ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_FriendReceiveEnergyValue;
		int num = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId) * _1;
		m_compBasicCtx._0024deD(num, GameFunctionType.GameFunctionType_FriendshipGiving, true);
	}

	protected bool _0024wSB()
	{
		ConfigDataWordsAuspiciousCoupletsInfo configDataWordsAuspiciousCoupletsInfo = ConfigDataLoader.Instance.GetConfigDataWordsAuspiciousCoupletsInfo(m_dcBase._0024nSe().m_coupletsId);
		foreach (CoupletsScrollType value in Enum.GetValues(typeof(CoupletsScrollType)))
		{
			List<WordFillInfo> wordFillInfos = configDataWordsAuspiciousCoupletsInfo.GetWordFillInfos(value);
			if (m_dcBase._0024LSe(value).Count() != wordFillInfos.Count)
			{
				return false;
			}
		}
		return true;
	}

	protected void _0024WSB(CoupletsScrollType _1, int _1, int _1)
	{
		int num = m_dcBase._0024KSe(_1);
		_0024jpD(_1, -1);
		m_dcBase._0024lSe(_1, _1);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("wordid", (object)_1.ToString());
		m_operateLog.OutputScoreChangeOperateLog(null, ScoreType.ScoreType_WordsAuspicious, null, ScoreChangeType.ScoreChangeType_WordsAuspiciousFillCouplets, num, m_dcBase._0024KSe(_1), 0, 0, JsonConvert.SerializeObject(dictionary));
	}

	protected void _0024xSB()
	{
		m_dcBase._0024MSe();
		int coupletsId = m_dcBase._0024nSe().m_coupletsId;
		m_dcBase._0024NSe(coupletsId);
		int  = 0;
		if (_0024YSB(out ))
		{
			CoupletsInfo coupletsInfo = new CoupletsInfo();
			coupletsInfo.m_coupletsId = ;
			m_dcBase._0024mSe(coupletsInfo);
		}
	}

	protected void _0024XSB(string _1, int _1)
	{
		m_dcBase._0024OSe(_1);
		int num = m_dcBase._0024KSe(_1);
		_0024jpD(_1, -1);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("wordid", (object)_1.ToString());
		dictionary.set_Item("frienduserid", (object)_1);
		m_operateLog.OutputScoreChangeOperateLog(null, ScoreType.ScoreType_WordsAuspicious, null, ScoreChangeType.ScoreChangeType_WordsAuspiciousGiveWord, num, m_dcBase._0024KSe(_1), 0, 0, JsonConvert.SerializeObject(dictionary));
	}

	protected void _0024ySB(List<int> _1)
	{
		m_receiveWordFromFriendList.Clear();
		m_dcBase._0024tSe();
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		foreach (int item in _1)
		{
			int num = m_dcBase._0024KSe(item);
			_0024jpD(item, 1);
			dictionary.Clear();
			dictionary.set_Item("wordid", (object)item.ToString());
			m_operateLog.OutputScoreChangeOperateLog(null, ScoreType.ScoreType_WordsAuspicious, null, ScoreChangeType.ScoreChangeType_WordsAuspiciousConfirmWord, num, m_dcBase._0024KSe(item), 0, 0, JsonConvert.SerializeObject(dictionary));
		}
		int num2 = m_dcBase._0024RSe();
		num2 += _1.Count;
		m_dcBase._0024rSe(num2);
	}

	protected bool _0024YSB(out int _1)
	{
		_1 = 0;
		List<int> list = m_dcBase._0024oSe();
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

	protected virtual void _0024KpD()
	{
		if (m_dcBase._0024qSe() > 0)
		{
			_0024lPB("GamePlayerCompFriendBase::TryClearWordsAuspicious WordsAuspiciousInfo Clear. activityId={0}", m_dcBase._0024qSe());
			m_dcBase._0024TSe();
		}
	}

	protected void _0024zSB(ILBOperationalActivityBase _1)
	{
		if (_1._0024eCe() == OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious)
		{
			_0024lPB("GamePlayerCompFriendBase::OnAddWordsAuspiciousActivity activityId={0}", _1._0024dCe());
			_0024KpD();
			m_dcBase._0024QSe(_1._0024dCe());
			int _2 = 0;
			if (_0024YSB(out _2))
			{
				CoupletsInfo coupletsInfo = new CoupletsInfo();
				coupletsInfo.m_coupletsId = _2;
				m_dcBase._0024mSe(coupletsInfo);
			}
			else
			{
				_0024MPB("GamePlayerCompFriendBase::OnAddWordsAuspiciousActivity GetNextWordsAuspiciousCouplets Fail.");
			}
		}
	}

	private void _0024ZSB(ILBOperationalActivityBase _1)
	{
		if (_1._0024eCe() == OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious && m_dcBase._0024qSe() == _1._0024dCe())
		{
			_0024KpD();
		}
	}

	private void _0024atB(int _1)
	{
		_0024AtB();
	}

	protected void _0024AtB()
	{
		if (m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_FriendAssistance, out var _) && !m_dcBase._0024uSe().Any())
		{
			int item = m_compCharacterBase._0024RhD();
			List<int> list = new List<int> { item };
			_0024JpD(list);
		}
	}
}
