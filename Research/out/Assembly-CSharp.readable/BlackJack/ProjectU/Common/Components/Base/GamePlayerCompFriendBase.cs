using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;
using BlackJack.UtilityTools;
using Newtonsoft.Json;

namespace BlackJack.ProjectU.Common.Components.Base;

public class GamePlayerCompFriendBase(IGamePlayerCompOwner p1) : GamePlayerCompBase(p1), IGamePlayerCompFriendBase, IGamePlayerComp, IGamePlayerFriendBase
{
	protected IFriendDataContainerBase m_dcBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtx;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected IGamePlayerCompEventDispatcherBase m_compEventDispatcherBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	private IGamePlayerCompSummaryBase _0024dlb;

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
		m_dcBase = _0024NrB()._0024brd();
		m_compBasicCtx = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compCharacterBase = _0024NrB()._0024aQD<IGamePlayerCompCharacterBase>("Character");
		m_compBagBase = _0024NrB()._0024aQD<IGamePlayerCompBagBase>("Bag");
		m_compOperationalActivityBase = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compFuncOpenBase = _0024NrB()._0024aQD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		_0024dlb = _0024NrB()._0024aQD<IGamePlayerCompSummaryBase>("Summary");
		m_compBattleBase = _0024NrB()._0024aQD<IGamePlayerCompBattleBase>("Battle");
		m_compEventPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_operateLog = _0024NrB()._0024bQD().GetOperateLog();
		m_compBasicCtx.EventOnDailyRefresh += () =>
		{
			m_dcBase._0024jaE();
			m_dcBase._0024maE();
			m_dcBase._0024raE();
			m_askWordId = 0;
			m_receiveWordFromFriendList.Clear();
			m_dcBase._0024yaE();
			m_dcBase._0024aAE(0);
			m_dcBase._0024eAE();
		};
		m_compOperationalActivityBase.EventOnAddNewOperationActivity += (ILBOperationalActivityBase p1) =>
		{
			if (p1._0024fke() == OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious)
			{
				_0024OrB("GamePlayerCompFriendBase::OnAddWordsAuspiciousActivity activityId={0}", p1._0024eke());
				_0024CVD();
				m_dcBase._0024ZaE(p1._0024eke());
				int p2 = 0;
				if (_0024cUB(out p2))
				{
					CoupletsInfo coupletsInfo = new CoupletsInfo();
					coupletsInfo.m_coupletsId = p2;
					m_dcBase._0024vaE(coupletsInfo);
				}
				else
				{
					_0024qrB("GamePlayerCompFriendBase::OnAddWordsAuspiciousActivity GetNextWordsAuspiciousCouplets Fail.");
				}
			}
		};
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase p1) =>
		{
			if (p1._0024fke() == OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious && m_dcBase._0024zaE() == p1._0024eke())
			{
				_0024CVD();
			}
		};
		m_compBasicCtx.EventOnDailyRefresh += () =>
		{
			m_dcBase._0024jaE();
			m_dcBase._0024maE();
			m_dcBase._0024raE();
			m_askWordId = 0;
			m_receiveWordFromFriendList.Clear();
			m_dcBase._0024yaE();
			m_dcBase._0024aAE(0);
			m_dcBase._0024eAE();
		};
		return true;
	}

	public override bool _0024Mwd()
	{
		if (!base._0024Mwd())
		{
			return false;
		}
		m_compBasicCtx.EventOnPlayerLevelUp += (int p1) =>
		{
			_0024eUB();
		};
		return true;
	}

	public void _0024GvD(string p1)
	{
		_0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe")._0024StD(new GameEventDefault(GameEventIdDefine.FriendInvite, 1));
		m_operateLog.OutputWebActivityOperateLog("finishtask", WebActivityEventId.WebActivityEventId_SendFriendInvite);
	}

	public bool _0024hvD(string p1, out int p2)
	{
		p2 = 0;
		if (_0024HvD(p1))
		{
			p2 = 4136;
			return false;
		}
		if (m_dcBase._0024IaE().Count >= ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_DailyFriendLikeMaxCount))
		{
			p2 = 4137;
			return false;
		}
		return true;
	}

	public bool _0024HvD(string p1)
	{
		return m_dcBase._0024IaE().Contains(p1);
	}

	public bool _0024ivD(string p1)
	{
		if (_0024HvD(p1))
		{
			return false;
		}
		m_dcBase._0024JaE(p1);
		return true;
	}

	public bool _0024IvD(string p1, out int p2)
	{
		p2 = 0;
		if (p1.Length > ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_BusinessCardDescMaxLength))
		{
			p2 = 4138;
			return false;
		}
		return true;
	}

	public virtual bool _0024GXd(string p1)
	{
		return false;
	}

	public uint _0024jvD()
	{
		return m_dcBase._0024HaE();
	}

	public uint _0024JvD(uint p1)
	{
		return m_dcBase._0024iaE(p1);
	}

	public void _0024kvD(string p1)
	{
		m_dcBase._0024kaE(p1);
		_0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe")._0024StD(new GameEventDefault(GameEventIdDefine.BusinessCardSet));
	}

	public BusinessCardInfoSet _0024KvD()
	{
		return m_dcBase._0024KaE();
	}

	public bool _0024lvD(Dictionary<BusinessCardDisPlayCharacterSite, int> p1, out int p2)
	{
		p2 = 0;
		if (p1 == null || p1.Count != 5)
		{
			p2 = 4142;
			return false;
		}
		List<BusinessCardDisPlayCharacterSite> list = new List<BusinessCardDisPlayCharacterSite>(p1.Keys);
		if (list.Distinct().Count() != list.Count)
		{
			p2 = 4143;
			return false;
		}
		List<int> list2 = new List<int>(p1.Values);
		list2.RemoveAll((int num) => num == 0);
		if (list2.Distinct().Count() != list2.Count)
		{
			p2 = 4144;
			return false;
		}
		foreach (int item in list2)
		{
			if (m_compCharacterBase._0024snD(item) == null)
			{
				p2 = 4145;
				return false;
			}
		}
		return true;
	}

	public bool _0024LvD(string p1, out int p2)
	{
		p2 = 0;
		if (string.IsNullOrEmpty(p1))
		{
			p2 = -33;
			return false;
		}
		if (!_0024GXd(p1))
		{
			p2 = 4131;
			return false;
		}
		if (!_0024xuB(p1))
		{
			p2 = 4150;
			return false;
		}
		if (m_dcBase._0024LaE().Contains(p1))
		{
			p2 = 4151;
			return false;
		}
		return true;
	}

	public void _0024mvD(string p1)
	{
		_0024XuB(1);
		m_dcBase._0024MaE(p1);
	}

	public virtual void _0024PXd(int p1)
	{
		_0024XuB(p1);
	}

	public bool _0024MvD(string p1, out int p2)
	{
		p2 = 0;
		if (string.IsNullOrEmpty(p1))
		{
			p2 = -33;
			return false;
		}
		if (!_0024GXd(p1))
		{
			p2 = 4131;
			return false;
		}
		if (!m_dcBase._0024OaE().Contains(p1))
		{
			p2 = 4152;
			return false;
		}
		if (_0024yuB() <= 0)
		{
			p2 = 4156;
			return false;
		}
		return true;
	}

	public bool _0024nvD(string p1)
	{
		m_dcBase._0024paE(p1);
		return true;
	}

	public void _0024NvD(string p1)
	{
		_0024zuB(1);
		m_dcBase._0024RaE(1);
		m_dcBase._0024PaE(p1);
	}

	public bool _0024ovD(out int p1)
	{
		p1 = 0;
		if (m_dcBase._0024OaE().Count == 0)
		{
			p1 = 4160;
			return false;
		}
		if (_0024yuB() <= 0)
		{
			p1 = 4156;
			return false;
		}
		return true;
	}

	public void _0024OvD()
	{
		m_dcBase._0024maE();
	}

	public bool _0024pvD(CoupletsScrollType p1, int p2, int p3, out int p4)
	{
		if (!m_compOperationalActivityBase._0024mBe(OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious, out p4, ActivtyOpenLimitFlag.RewardEnd))
		{
			return false;
		}
		if (m_dcBase._0024waE() == null)
		{
			p4 = -33;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataWordsAuspiciousCoupletsInfo(m_dcBase._0024waE().m_coupletsId).GetWordFillInfos(p1).Find((WordFillInfo wordFillInfo) => wordFillInfo.WordId == p2 && wordFillInfo.WordIndex == p3) == null)
		{
			p4 = 4162;
			return false;
		}
		if (m_dcBase._0024TaE(p2) <= 0)
		{
			p4 = 4163;
			return false;
		}
		if (m_dcBase._0024UaE(p1).Contains(p3))
		{
			p4 = 4164;
			return false;
		}
		p4 = 0;
		return true;
	}

	public bool _0024PvD(out int p1)
	{
		if (!m_compOperationalActivityBase._0024mBe(OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious, out p1, ActivtyOpenLimitFlag.RewardEnd))
		{
			return false;
		}
		CoupletsInfo coupletsInfo = m_dcBase._0024waE();
		if (coupletsInfo == null)
		{
			p1 = -33;
			return false;
		}
		if (coupletsInfo.m_isReceiveReward)
		{
			p1 = 4173;
			return false;
		}
		if (!_0024ZuB())
		{
			p1 = 4165;
			return false;
		}
		if (m_compBagBase._0024TiD())
		{
			p1 = 3001;
			return false;
		}
		p1 = 0;
		return true;
	}

	public bool _0024qvD(int p1, out int p2)
	{
		if (!m_compOperationalActivityBase._0024mBe(OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious, out p2, ActivtyOpenLimitFlag.InOperation))
		{
			return false;
		}
		ConfigDataWordsAuspiciousInfo configDataWordsAuspiciousInfo = ConfigDataLoader.Instance.GetConfigDataWordsAuspiciousInfo(p1);
		if (configDataWordsAuspiciousInfo == null || !configDataWordsAuspiciousInfo.IsFillable)
		{
			p2 = -33;
			return false;
		}
		if (m_askWordId > 0)
		{
			p2 = 4166;
			return false;
		}
		p2 = 0;
		return true;
	}

	public bool _0024QvD(out int p1)
	{
		if (!m_compOperationalActivityBase._0024mBe(OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious, out p1, ActivtyOpenLimitFlag.RewardEnd))
		{
			return false;
		}
		int p2 = _0024XvD();
		if (ConfigDataLoader.Instance.GetConfigDataSpringFestivalInfo(p2) == null)
		{
			p1 = -111;
			return false;
		}
		if (m_receiveWordFromFriendList.Count <= 0 && m_dcBase._0024bAE().Count <= 0)
		{
			p1 = 4167;
			return false;
		}
		if (m_compBagBase._0024TiD())
		{
			p1 = 3001;
			return false;
		}
		p1 = 0;
		return true;
	}

	public bool _0024rvD(string p1, int p2, out int p3)
	{
		if (!m_compOperationalActivityBase._0024mBe(OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious, out p3, ActivtyOpenLimitFlag.InOperation))
		{
			return false;
		}
		ConfigDataWordsAuspiciousInfo configDataWordsAuspiciousInfo = ConfigDataLoader.Instance.GetConfigDataWordsAuspiciousInfo(p2);
		if (configDataWordsAuspiciousInfo == null || !configDataWordsAuspiciousInfo.IsFillable)
		{
			p3 = -33;
			return false;
		}
		int p4 = _0024XvD();
		ConfigDataSpringFestivalInfo configDataSpringFestivalInfo = ConfigDataLoader.Instance.GetConfigDataSpringFestivalInfo(p4);
		if (configDataSpringFestivalInfo == null)
		{
			p3 = -111;
			return false;
		}
		int wordsAuspiciousHasWord4GiveLimit = configDataSpringFestivalInfo.WordsAuspiciousHasWord4GiveLimit;
		if (m_dcBase._0024TaE(p2) < wordsAuspiciousHasWord4GiveLimit)
		{
			p3 = 4163;
			return false;
		}
		if (_0024vvD(p1))
		{
			p3 = 4168;
			return false;
		}
		int wordsAuspiciousGiveWordLimit = configDataSpringFestivalInfo.WordsAuspiciousGiveWordLimit;
		if (m_dcBase._0024YaE().Count >= wordsAuspiciousGiveWordLimit)
		{
			p3 = 4172;
			return false;
		}
		if (m_compBagBase._0024TiD())
		{
			p3 = 3001;
			return false;
		}
		p3 = 0;
		return true;
	}

	public CoupletsInfo _0024RvD()
	{
		return m_dcBase._0024waE();
	}

	public IEnumerable<int> _0024svD()
	{
		return m_dcBase._0024xaE();
	}

	public IEnumerable<KeyValuePair<int, int>> _0024SvD()
	{
		return m_dcBase._0024taE();
	}

	public int _0024tvD()
	{
		return m_askWordId;
	}

	public IEnumerable<ReceiveWordInfo> _0024TvD()
	{
		List<ReceiveWordInfo> list = new List<ReceiveWordInfo>();
		list.AddRange(m_receiveWordFromFriendList);
		foreach (int item in m_dcBase._0024bAE())
		{
			ReceiveWordInfo receiveWordInfo = new ReceiveWordInfo();
			receiveWordInfo.m_source = ReceiveWordSource.System;
			receiveWordInfo.m_wordId = item;
			list.Add(receiveWordInfo);
		}
		return list;
	}

	public IEnumerable<int> _0024uvD()
	{
		return m_dcBase._0024bAE();
	}

	public IEnumerable<string> _0024UvD()
	{
		return m_dcBase._0024YaE();
	}

	public bool _0024vvD(string p1)
	{
		return m_dcBase._0024YaE().Contains(p1);
	}

	public int _0024VvD()
	{
		return m_dcBase._0024AAE();
	}

	public void _0024wvD(int p1)
	{
		m_askWordId = p1;
	}

	public void _0024WvD(List<ReceiveWordInfo> p1)
	{
		List<int> list = new List<int>();
		foreach (ReceiveWordInfo item in p1)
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
		m_dcBase._0024BAE(list);
	}

	public void _0024xvD(int p1, List<ReceiveWordInfo> p2)
	{
		m_askWordId = p1;
		m_receiveWordFromFriendList.Clear();
		if (p2 != null)
		{
			m_receiveWordFromFriendList.AddRange(p2);
		}
	}

	public int _0024XvD()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024WZD(OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious, ActivtyOpenLimitFlag.InOperation);
		if (iLBOperationalActivityBase == null)
		{
			return 0;
		}
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(iLBOperationalActivityBase._0024eke());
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

	public List<int> _0024yvD()
	{
		return m_dcBase._0024dAE();
	}

	public bool _0024YvD(List<int> p1, out int p2)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_FriendAssistance, out p2))
		{
			return false;
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_FriendAssistanceSettingLimit);
		if (p1.Count > configDataConfigableConstInt)
		{
			p2 = 4174;
			return false;
		}
		if (p1.Distinct().Count() != Enumerable.Count(p1))
		{
			p2 = 4175;
			return false;
		}
		if (m_dcBase._0024dAE().Equal(p1, p3: true))
		{
			p2 = 0;
			return true;
		}
		foreach (int item in p1)
		{
			if (m_compCharacterBase._0024qnD(item) == null)
			{
				p2 = 4176;
				return false;
			}
		}
		p2 = 0;
		return true;
	}

	public bool _0024zvD(string p1, int p2, out int p3)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_FriendAssistance, out p3))
		{
			return false;
		}
		if (!m_compBattleBase._0024QKd(out p3))
		{
			return false;
		}
		if (p1 == m_compBasicCtx._0024qkD())
		{
			p3 = 4177;
			return false;
		}
		FriendAidBattleInfo friendAidBattleInfo = m_compBattleBase._0024pKd();
		if (friendAidBattleInfo != null && friendAidBattleInfo.m_isConfirm)
		{
			p3 = 4178;
			return false;
		}
		p3 = 0;
		return true;
	}

	public bool _0024ZvD(string p1, int p2, out int p3)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_FriendAssistance, out p3))
		{
			return false;
		}
		if (!m_compBattleBase._0024QKd(out p3))
		{
			return false;
		}
		FriendAidBattleInfo friendAidBattleInfo = m_compBattleBase._0024pKd();
		if (friendAidBattleInfo == null || friendAidBattleInfo.m_charInfo == null)
		{
			p3 = 4179;
			return false;
		}
		if (friendAidBattleInfo.m_isConfirm)
		{
			p3 = 4178;
			return false;
		}
		if (friendAidBattleInfo.m_userId != p1 || friendAidBattleInfo.m_charInfo.m_charId != p2)
		{
			p3 = 4180;
			return false;
		}
		p3 = 0;
		return true;
	}

	public long _0024aVD(long p1)
	{
		p1 = m_compBasicCtx._0024pJD(CurrencyType.CurrencyType_OldWorldCoin2, p1);
		if (p1 <= 0)
		{
			_0024OrB("OnFriendAidReputationReward, reputation:{0}", p1);
			return p1;
		}
		m_compBasicCtx._0024gJD(CurrencyType.CurrencyType_OldWorldCoin2, p1, GameFunctionType.GameFunctionType_FriendAssistance);
		m_dcBase._0024EAE((int)p1);
		Dictionary<string, string> p2 = new Dictionary<string, string> { 
		{
			"quantity",
			p1.ToString()
		} };
		m_operateLog.OutputWebActivityOperateLog("finishtask", WebActivityEventId.WebActivityEventId_GetOldWorldCoin2WithFriendAid, p2);
		return p1;
	}

	public int _0024AVD()
	{
		return m_dcBase._0024fAE();
	}

	public void _0024bVD(int p1, int p2)
	{
		int p3 = 0;
		if (!m_compOperationalActivityBase._0024mBe(OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious, out p3, ActivtyOpenLimitFlag.RewardEnd))
		{
			_0024OrB("AddWordsAuspiciousWord failed, errCode={0} wordId={1} addCount={2}", p3, p1, p2);
			return;
		}
		ConfigDataWordsAuspiciousInfo configDataWordsAuspiciousInfo = ConfigDataLoader.Instance.GetConfigDataWordsAuspiciousInfo(p1);
		if (configDataWordsAuspiciousInfo != null && configDataWordsAuspiciousInfo.IsFillable)
		{
			m_dcBase._0024SaE(p1, p2);
			_0024OrB("GamePlayerCompFriendBase::AddWordsAuspiciousWord wordId={0} addCount={1} count={2}", p1, p2, m_dcBase._0024TaE(p1));
		}
	}

	public virtual void _0024BVD(List<int> p1)
	{
		m_dcBase._0024DAE(p1);
		_0024dlb._0024JzD(p1);
	}

	public bool _0024WuB(UserSummary p1)
	{
		return _0024xuB(p1.UserId);
	}

	public bool _0024xuB(string p1)
	{
		int currChannelIdFromUserId = _0024NrB()._0024bQD().GetCurrChannelIdFromUserId(m_compBasicCtx._0024qkD());
		int currChannelIdFromUserId2 = _0024NrB()._0024bQD().GetCurrChannelIdFromUserId(p1);
		if (currChannelIdFromUserId != -1 && currChannelIdFromUserId2 != -1)
		{
			return currChannelIdFromUserId == currChannelIdFromUserId2;
		}
		return false;
	}

	protected virtual void _0024cVD()
	{
		m_dcBase._0024jaE();
		m_dcBase._0024maE();
		m_dcBase._0024raE();
		m_askWordId = 0;
		m_receiveWordFromFriendList.Clear();
		m_dcBase._0024yaE();
		m_dcBase._0024aAE(0);
		m_dcBase._0024eAE();
	}

	protected void _0024XuB(int p1)
	{
		int p2 = p1;
		ConfigableConstId p3 = ConfigableConstId.ConfigableConstId_FriendGainReputationCount;
		int num = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(p3) - m_dcBase._0024oaE();
		p1 = Math.Min(p1, num);
		_0024OrB("Try2GainReputation count={0} leftCount={1}", p1, num);
		if (p1 <= 0)
		{
			return;
		}
		p3 = ConfigableConstId.ConfigableConstId_FriendGainReputationValue;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(p3);
		long num2 = configDataConfigableConstInt * p1;
		long num3 = m_compBasicCtx._0024hJD(CurrencyType.CurrencyType_OldWorldCoin2);
		if (num3 <= 0)
		{
			m_compEventPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.FriendGiveReputation, 0, p2));
			return;
		}
		if (num3 < num2)
		{
			num2 = num3;
			p1 = (int)Math.Ceiling((double)num3 * 1.0 / (double)configDataConfigableConstInt);
		}
		m_compBasicCtx._0024gJD(CurrencyType.CurrencyType_OldWorldCoin2, num2, GameFunctionType.GameFunctionType_FriendshipGiving);
		m_dcBase._0024NaE(p1);
		GameEventDefault p4 = new GameEventDefault(GameEventIdDefine.FriendGiveReputation, (int)num2, p2);
		m_compEventPipeBase._0024StD(p4);
	}

	protected int _0024yuB()
	{
		ConfigableConstId p = ConfigableConstId.ConfigableConstId_FriendReceiveEnergyCount;
		return ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(p) - m_dcBase._0024saE();
	}

	protected void _0024YuB(List<string> p1)
	{
		_0024zuB(p1.Count);
		m_dcBase._0024RaE(p1.Count);
		m_dcBase._0024qaE(p1);
	}

	protected void _0024zuB(int p1)
	{
		ConfigableConstId p2 = ConfigableConstId.ConfigableConstId_FriendReceiveEnergyValue;
		int p3 = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(p2) * p1;
		m_compBasicCtx._0024DkD(p3, GameFunctionType.GameFunctionType_FriendshipGiving, p3: true);
	}

	protected bool _0024ZuB()
	{
		ConfigDataWordsAuspiciousCoupletsInfo configDataWordsAuspiciousCoupletsInfo = ConfigDataLoader.Instance.GetConfigDataWordsAuspiciousCoupletsInfo(m_dcBase._0024waE().m_coupletsId);
		foreach (CoupletsScrollType value in Enum.GetValues(typeof(CoupletsScrollType)))
		{
			List<WordFillInfo> wordFillInfos = configDataWordsAuspiciousCoupletsInfo.GetWordFillInfos(value);
			if (m_dcBase._0024UaE(value).Count() != wordFillInfos.Count)
			{
				return false;
			}
		}
		return true;
	}

	protected void _0024aUB(CoupletsScrollType p1, int p2, int p3)
	{
		int p4 = m_dcBase._0024TaE(p2);
		_0024bVD(p2, -1);
		m_dcBase._0024uaE(p1, p3);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("wordid", (object)p2.ToString());
		m_operateLog.OutputScoreChangeOperateLog(null, ScoreType.ScoreType_WordsAuspicious, null, ScoreChangeType.ScoreChangeType_WordsAuspiciousFillCouplets, p4, m_dcBase._0024TaE(p2), 0, 0, JsonConvert.SerializeObject(dictionary));
	}

	protected void _0024AUB()
	{
		m_dcBase._0024VaE();
		int coupletsId = m_dcBase._0024waE().m_coupletsId;
		m_dcBase._0024WaE(coupletsId);
		int p = 0;
		if (_0024cUB(out p))
		{
			CoupletsInfo coupletsInfo = new CoupletsInfo();
			coupletsInfo.m_coupletsId = p;
			m_dcBase._0024vaE(coupletsInfo);
		}
	}

	protected void _0024bUB(string p1, int p2)
	{
		m_dcBase._0024XaE(p1);
		int p3 = m_dcBase._0024TaE(p2);
		_0024bVD(p2, -1);
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("wordid", (object)p2.ToString());
		dictionary.set_Item("frienduserid", (object)p1);
		m_operateLog.OutputScoreChangeOperateLog(null, ScoreType.ScoreType_WordsAuspicious, null, ScoreChangeType.ScoreChangeType_WordsAuspiciousGiveWord, p3, m_dcBase._0024TaE(p2), 0, 0, JsonConvert.SerializeObject(dictionary));
	}

	protected void _0024BUB(List<int> p1)
	{
		m_receiveWordFromFriendList.Clear();
		m_dcBase._0024cAE();
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		foreach (int item in p1)
		{
			int p2 = m_dcBase._0024TaE(item);
			_0024bVD(item, 1);
			dictionary.Clear();
			dictionary.set_Item("wordid", (object)item.ToString());
			m_operateLog.OutputScoreChangeOperateLog(null, ScoreType.ScoreType_WordsAuspicious, null, ScoreChangeType.ScoreChangeType_WordsAuspiciousConfirmWord, p2, m_dcBase._0024TaE(item), 0, 0, JsonConvert.SerializeObject(dictionary));
		}
		int num = m_dcBase._0024AAE();
		num += p1.Count;
		m_dcBase._0024aAE(num);
	}

	protected bool _0024cUB(out int p1)
	{
		p1 = 0;
		List<int> list = m_dcBase._0024xaE();
		foreach (KeyValuePair<int, ConfigDataWordsAuspiciousCoupletsInfo> item in ConfigDataLoader.Instance.GetAllConfigDataWordsAuspiciousCoupletsInfo())
		{
			ConfigDataWordsAuspiciousCoupletsInfo value = item.Value;
			if (!list.Contains(value.ID) && (value.PreCouplets <= 0 || list.Contains(value.PreCouplets)))
			{
				p1 = value.ID;
				return true;
			}
		}
		return false;
	}

	protected virtual void _0024CVD()
	{
		if (m_dcBase._0024zaE() > 0)
		{
			_0024OrB("GamePlayerCompFriendBase::TryClearWordsAuspicious WordsAuspiciousInfo Clear. activityId={0}", m_dcBase._0024zaE());
			m_dcBase._0024CAE();
		}
	}

	protected void _0024CUB(ILBOperationalActivityBase p1)
	{
		if (p1._0024fke() == OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious)
		{
			_0024OrB("GamePlayerCompFriendBase::OnAddWordsAuspiciousActivity activityId={0}", p1._0024eke());
			_0024CVD();
			m_dcBase._0024ZaE(p1._0024eke());
			int p2 = 0;
			if (_0024cUB(out p2))
			{
				CoupletsInfo coupletsInfo = new CoupletsInfo();
				coupletsInfo.m_coupletsId = p2;
				m_dcBase._0024vaE(coupletsInfo);
			}
			else
			{
				_0024qrB("GamePlayerCompFriendBase::OnAddWordsAuspiciousActivity GetNextWordsAuspiciousCouplets Fail.");
			}
		}
	}

	private void _0024dUB(ILBOperationalActivityBase p1)
	{
		if (p1._0024fke() == OperationalActivityType.OperationalActivityType_SpringFestivalWordsAuspicious && m_dcBase._0024zaE() == p1._0024eke())
		{
			_0024CVD();
		}
	}

	private void _0024DUB(int p1)
	{
		_0024eUB();
	}

	protected void _0024eUB()
	{
		if (m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_FriendAssistance, out var _) && !m_dcBase._0024dAE().Any())
		{
			int item = m_compCharacterBase._0024JND();
			List<int> p2 = new List<int> { item };
			_0024BVD(p2);
		}
	}
}
