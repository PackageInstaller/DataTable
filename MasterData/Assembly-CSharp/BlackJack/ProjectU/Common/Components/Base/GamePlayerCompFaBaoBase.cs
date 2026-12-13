using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Common.Components.Base;

public class GamePlayerCompFaBaoBase(IGamePlayerCompOwner _1) : GamePlayerCompBase(_1), IGamePlayerCompFaBaoBase, IGamePlayerComp, IGamePlayerFaBaoBase, IGamePlayerFaBaoConditionBase, IGameEventPipeListener, IFaBaoActorEnv
{
	protected Dictionary<int, IFaBaoActor> m_fabaoId2Actors = new Dictionary<int, IFaBaoActor>();

	protected IFaBaoDataContainerBase m_dcFaBao;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	protected IGamePlayerCompCliqueChallengeBase m_compCliqueChallengeBase;

	protected IGamePlayerCompOldRegionBase m_compOldRegionBase;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	private IGamePlayerCompEventPipeBase _0024Jkb;

	private IGamePlayerCompBasicCtxBase _0024kkb;

	protected IGamePlayerCompConditionBase m_compConditionBase;

	protected IOperateLog m_operateLog;

	[CompilerGenerated]
	private Action _0024Kkb;

	public event Action EventOnFaBaoCompInitEnd
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024Kkb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Kkb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024Kkb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Kkb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public override string GetName()
	{
		return "FaBao";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_dcFaBao = _0024fQB()._0024eQd();
		m_compBagBase = _0024fQB()._0024ypD<IGamePlayerCompBagBase>("Bag");
		m_compCharacterBase = _0024fQB()._0024ypD<IGamePlayerCompCharacterBase>("Character");
		m_compFuncOpenBase = _0024fQB()._0024ypD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compCliqueChallengeBase = _0024fQB()._0024ypD<IGamePlayerCompCliqueChallengeBase>("CliqueChallenge");
		m_compBattleBase = _0024fQB()._0024ypD<IGamePlayerCompBattleBase>("Battle");
		m_compOperationalActivityBase = _0024fQB()._0024ypD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compOldRegionBase = _0024fQB()._0024ypD<IGamePlayerCompOldRegionBase>("OldRegion");
		_0024Jkb = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		_0024kkb = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compConditionBase = _0024fQB()._0024ypD<IGamePlayerCompConditionBase>("Condition");
		m_operateLog = _0024fQB()._0024zpD().GetOperateLog();
		_0024Jkb._0024PsD(this);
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

	public override bool _0024Kvd()
	{
		if (!base._0024Kvd())
		{
			return false;
		}
		_0024dSB();
		if (_0024Kkb != null)
		{
			_0024Kkb();
		}
		return true;
	}

	protected void _0024dSB()
	{
		m_fabaoId2Actors.Clear();
		List<int> list = new List<int>();
		foreach (FaBaoInfo item in m_dcFaBao._0024yXe())
		{
			if (ConfigDataLoader.Instance.GetConfigDataFaBaoInfo(item.FaBaoId) == null)
			{
				list.Add(item.FaBaoId);
			}
			else
			{
				if (m_fabaoId2Actors.ContainsKey(item.FaBaoId))
				{
					continue;
				}
				IFaBaoActor faBaoActor = FaBaoActor._0024Zrb(item, this, (FaBaoInfo faBaoInfo) =>
				{
					if (faBaoInfo != null)
					{
						m_dcFaBao._0024xXe(faBaoInfo);
					}
				});
				m_fabaoId2Actors.Add(faBaoActor._0024RNC(), faBaoActor);
			}
		}
		foreach (int item2 in list)
		{
			bool flag = m_dcFaBao._0024XXe(item2);
			_0024HQB("[fabao] - 把不在配置中的法宝:{0} 从数据库中删除 result:{1}", item2, flag);
		}
	}

	private void _0024DSB(FaBaoInfo _1)
	{
		if (_1 != null)
		{
			m_dcFaBao._0024xXe(_1);
		}
	}

	public bool _0024vsD(out int _1)
	{
		return m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_FaBaoLinBao2, out _1);
	}

	public bool _0024VsD(out int _1)
	{
		return m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_FaBaoEnchant2, out _1);
	}

	public IEnumerable<IFaBaoActor> _0024wsD()
	{
		List<IFaBaoActor> list = new List<IFaBaoActor>();
		foreach (KeyValuePair<int, ConfigDataFaBaoInfo> item in ConfigDataLoader.Instance.GetAllConfigDataFaBaoInfo())
		{
			if (item.Value.IsDevType())
			{
				IFaBaoActor faBaoActor = _0024WsD(item.Key);
				if (faBaoActor != null && faBaoActor._0024SNC())
				{
					list.Add(faBaoActor);
				}
			}
		}
		return list;
	}

	public IFaBaoActor _0024WsD(int _1)
	{
		IFaBaoActor value = null;
		if (!m_fabaoId2Actors.TryGetValue(_1, out value))
		{
			return null;
		}
		return value;
	}

	public bool _0024xsD(int _1, out int _1)
	{
		_1 = 0;
		IFaBaoActor faBaoActor = _0024WsD(_1);
		if (faBaoActor == null)
		{
			_1 = 13000;
			return false;
		}
		if (faBaoActor._0024SNC())
		{
			_1 = 13001;
			return false;
		}
		ConfigDataFaBaoInfo configDataFaBaoInfo = faBaoActor._0024Dpd();
		if (configDataFaBaoInfo.UnlockCondInfoList.Count > 0 && !_0024hSD(faBaoActor, configDataFaBaoInfo.UnlockCondInfoList, out _1))
		{
			return false;
		}
		if (configDataFaBaoInfo.UnlockNeedItems.Count > 0 && !m_compBagBase._0024ShD(configDataFaBaoInfo.UnlockNeedItems))
		{
			_1 = 13035;
			return false;
		}
		return true;
	}

	protected bool _0024eSB(IFaBaoActor _1, out int _1)
	{
		_1 = 0;
		int num = _1._0024fpd();
		if (!_1._0024Epd())
		{
			_1 = 13002;
			return false;
		}
		ConfigDataFaBaoInfo configDataFaBaoInfo = _1._0024Dpd();
		if (configDataFaBaoInfo.UnlockNeedItems.Count > 0)
		{
			string text = $"D0037 magicid:{_1._0024RNC()} causeid:1 magiclevel:{_1._0024sNC()}";
			m_compBagBase._0024PhD(configDataFaBaoInfo.UnlockNeedItems, GameFunctionType.GameFunctionType_FaBao, text);
		}
		int num2 = _1._0024fpd();
		m_operateLog.OutputFaBaoJuhuaOperateLog(_1._0024RNC(), 1, _1._0024sNC(), num2 - num, configDataFaBaoInfo.UnlockNeedItems);
		return true;
	}

	public bool _0024XsD(int _1, int _1, out int _1)
	{
		_1 = 0;
		IFaBaoActor faBaoActor = _0024WsD(_1);
		if (faBaoActor == null)
		{
			_1 = 13000;
			return false;
		}
		if (!faBaoActor._0024SNC())
		{
			_1 = 13003;
			return false;
		}
		ConfigDataFaBaoForgeSlotInfo forgeSlotInfoById = faBaoActor._0024Dpd().GetLevelInfo(faBaoActor._0024sNC()).GetForgeSlotInfoById(_1);
		if (forgeSlotInfoById == null)
		{
			_1 = 13006;
			return false;
		}
		if (faBaoActor._0024tNC(_1))
		{
			_1 = 13005;
			return false;
		}
		if (!m_compBagBase._0024ShD(forgeSlotInfoById.ActiveNeedItems))
		{
			_1 = 13004;
			return false;
		}
		return true;
	}

	protected bool _0024ESB(IFaBaoActor _1, int _1, out int _1)
	{
		_1 = 0;
		if (!_1._0024Jpd(_1))
		{
			_1 = 13009;
			return false;
		}
		ConfigDataFaBaoForgeSlotInfo forgeSlotInfoById = _1._0024Dpd().GetLevelInfo(_1._0024sNC()).GetForgeSlotInfoById(_1);
		if (forgeSlotInfoById.ActiveNeedItems.Count > 0)
		{
			string text = $"D0037 magicid:{_1._0024RNC()} causeid:2 magiclevel:{_1._0024sNC()} slot:{_1}";
			m_compBagBase._0024PhD(forgeSlotInfoById.ActiveNeedItems, GameFunctionType.GameFunctionType_FaBao, text);
		}
		m_operateLog.OutputFaBaoJuhuaOperateLog(_1._0024RNC(), 2, _1._0024sNC(), 0, forgeSlotInfoById.ActiveNeedItems);
		return true;
	}

	public bool _0024ysD(int _1, out int _1)
	{
		_1 = 0;
		IFaBaoActor faBaoActor = _0024WsD(_1);
		if (faBaoActor == null)
		{
			_1 = 13000;
			return false;
		}
		if (!faBaoActor._0024SNC())
		{
			_1 = 13003;
			return false;
		}
		if (!faBaoActor._0024kpd(out _1))
		{
			return false;
		}
		ConfigDataFaBaoLevelInfo levelInfo = faBaoActor._0024Dpd().GetLevelInfo(faBaoActor._0024sNC());
		if (!_0024hSD(faBaoActor, levelInfo.ForgeUnlockCondInfoList, out _1))
		{
			return false;
		}
		return true;
	}

	protected bool _0024fSB(IFaBaoActor _1, out int _1)
	{
		_1 = 0;
		int num = _1._0024fpd();
		if (!_1._0024Kpd(out _1))
		{
			return false;
		}
		int num2 = _1._0024RNC();
		foreach (int item in _1._0024Ipd())
		{
			IStaticActor staticActor = m_compCharacterBase._0024qmD(item);
			if (staticActor == null)
			{
				continue;
			}
			WeaponOutSideEnhanceInfo weaponOutSideEnhanceInfo = staticActor._0024cMd();
			if (weaponOutSideEnhanceInfo != null && weaponOutSideEnhanceInfo.SourceExtInfo != null)
			{
				int value = 0;
				weaponOutSideEnhanceInfo.SourceExtInfo.TryGetValue(WeaponOutSideEnhanceExtKey.FaBaoEnhance_FaBaoId, out value);
				int value2 = 0;
				weaponOutSideEnhanceInfo.SourceExtInfo.TryGetValue(WeaponOutSideEnhanceExtKey.FaBaoEnhance_Level, out value2);
				int value3 = 0;
				weaponOutSideEnhanceInfo.SourceExtInfo.TryGetValue(WeaponOutSideEnhanceExtKey.FaBaoEnhance_EnhanceSlotId, out value3);
				if (value == num2 && value2 < _1._0024sNC())
				{
					ConfigDataFaBaoLevelInfo levelInfo = _1._0024Dpd().GetLevelInfo(_1._0024sNC());
					WeaponOutSideEnhanceInfo weaponOutSideEnhanceInfo2 = WeaponOutSideEnhanceInfo.BuildFromFaBao(num2, _1._0024sNC(), value3);
					weaponOutSideEnhanceInfo2.BufIds.AddRange(levelInfo.EnchantBufIds);
					staticActor._0024BMd(weaponOutSideEnhanceInfo2);
				}
			}
		}
		_0024Jkb._0024QsD(new GameEventDefault(GameEventIdDefine.FaBaoLevelUp, num2, _1._0024sNC()));
		int num3 = _1._0024fpd();
		m_operateLog.OutputFaBaoJuhuaOperateLog(_1._0024RNC(), 3, _1._0024sNC(), num3 - num, new List<ItemInfo>());
		return true;
	}

	public bool _0024YsD(int _1, int _1, out int _1)
	{
		_1 = 0;
		IFaBaoActor faBaoActor = _0024WsD(_1);
		if (faBaoActor == null)
		{
			_1 = 13000;
			return false;
		}
		if (!faBaoActor._0024SNC())
		{
			_1 = 13003;
			return false;
		}
		if (!faBaoActor._0024Lpd(_1, out var _2, out _1))
		{
			return false;
		}
		if (_2.PreCondInfoList.Count > 0 && !_0024hSD(faBaoActor, _2.PreCondInfoList, out _1))
		{
			return false;
		}
		if (_2 != null && _2.UnlockNeedItems.Count > 0 && !m_compBagBase._0024ShD(_2.UnlockNeedItems))
		{
			_1 = 13013;
			return false;
		}
		return true;
	}

	protected bool _0024FSB(IFaBaoActor _1, int _1, out int _1)
	{
		_1 = 0;
		int num = _1._0024fpd();
		if (!_1._0024mpd(_1, out var _2, out _1))
		{
			return false;
		}
		FaBaoSoulSlotInfo faBaoSoulSlotInfo = _1._0024wNC(_1, out var _);
		if (_2 != null && _2.UnlockNeedItems.Count > 0)
		{
			string text = $"D0039 magicid:{_1._0024RNC()} causeid:1 holeid:{_1} holelevel:{faBaoSoulSlotInfo.PointLevel}";
			m_compBagBase._0024PhD(_2.UnlockNeedItems, GameFunctionType.GameFunctionType_FaBao, text);
		}
		int num2 = _1._0024fpd();
		m_operateLog.OutputFaBaoJieqiOperateLog(_1._0024RNC(), 1, _1, 0, faBaoSoulSlotInfo.PointLevel, num - num2, (_2 == null) ? new List<ItemInfo>() : _2.UnlockNeedItems);
		return true;
	}

	public bool _0024zsD(int _1, int _1, out int _1)
	{
		_1 = 0;
		IFaBaoActor faBaoActor = _0024WsD(_1);
		if (faBaoActor == null)
		{
			_1 = 13000;
			return false;
		}
		if (!faBaoActor._0024SNC())
		{
			_1 = 13003;
			return false;
		}
		if (!faBaoActor._0024Mpd(_1, out var _2, out _1))
		{
			return false;
		}
		if (_2.PreCondInfoList.Count > 0 && !_0024hSD(faBaoActor, _2.PreCondInfoList, out _1))
		{
			return false;
		}
		if (_2 != null && _2.UnlockNeedItems.Count > 0 && !m_compBagBase._0024ShD(_2.UnlockNeedItems))
		{
			_1 = 13014;
			return false;
		}
		return true;
	}

	protected bool _0024gSB(IFaBaoActor _1, int _1, out int _1)
	{
		_1 = 0;
		int num = _1._0024fpd();
		if (!_1._0024npd(_1, out var _2, out _1))
		{
			return false;
		}
		FaBaoSoulSlotInfo faBaoSoulSlotInfo = _1._0024wNC(_1, out var _);
		if (_2 != null && _2.UnlockNeedItems.Count > 0)
		{
			string text = $"D0039 magicid:{_1._0024RNC()} causeid:1 holeid:{_1} holelevel:{faBaoSoulSlotInfo.PointLevel}";
			m_compBagBase._0024PhD(_2.UnlockNeedItems, GameFunctionType.GameFunctionType_FaBao, text);
		}
		int num2 = _1._0024fpd();
		m_operateLog.OutputFaBaoJieqiOperateLog(_1._0024RNC(), 1, _1, 0, faBaoSoulSlotInfo.PointLevel, num - num2, (_2 == null) ? new List<ItemInfo>() : _2.UnlockNeedItems);
		return true;
	}

	public bool _0024ZsD(int _1, int _1, int _1, out int _1)
	{
		_1 = 0;
		IFaBaoActor faBaoActor = _0024WsD(_1);
		if (faBaoActor == null)
		{
			_1 = 13000;
			return false;
		}
		if (!faBaoActor._0024SNC())
		{
			_1 = 13003;
			return false;
		}
		FaBaoLinbaoHandBookInfo faBaoLinbaoHandBookInfo = null;
		if (_1 > 0)
		{
			faBaoLinbaoHandBookInfo = m_dcFaBao._0024zXe(_1);
			if (faBaoLinbaoHandBookInfo == null)
			{
				_1 = 13018;
				return false;
			}
			if (faBaoLinbaoHandBookInfo.FaBaoId > 0)
			{
				_1 = 13019;
				return false;
			}
			ConfigDataFaBaoSoulSlotInfo soulSlotInfoById = faBaoActor._0024Dpd().GetSoulSlotInfoById(_1);
			if (soulSlotInfoById == null || soulSlotInfoById.SlotType != FaBaoSoulType.FaBaoSoulType_Linbao)
			{
				_1 = 13012;
				return false;
			}
			ConfigDataFaBaoSoulSlotExtInfo linbaoSlotExtInfo = soulSlotInfoById.GetLinbaoSlotExtInfo();
			if (linbaoSlotExtInfo == null || (linbaoSlotExtInfo.LinbaoType.Count > 0 && !linbaoSlotExtInfo.LinbaoType.Contains(faBaoLinbaoHandBookInfo.ConfHandBookInfo.LinbaoType)))
			{
				_1 = 13024;
				return false;
			}
		}
		if (!faBaoActor._0024Npd(_1, faBaoLinbaoHandBookInfo, out _1))
		{
			return false;
		}
		return true;
	}

	protected bool _0024GSB(IFaBaoActor _1, int _1, int _1, out int _1)
	{
		_1 = 0;
		FaBaoLinbaoHandBookInfo faBaoLinbaoHandBookInfo = m_dcFaBao._0024zXe(_1);
		if (!_1._0024opd(_1, faBaoLinbaoHandBookInfo, out var _2, out _1))
		{
			return false;
		}
		m_dcFaBao._0024Aye(_1, _1._0024RNC());
		if (_2 > 0)
		{
			m_dcFaBao._0024Aye(_2, 0);
		}
		FaBaoSoulSlotInfo faBaoSoulSlotInfo = _1._0024wNC(_1, out var _);
		if (_1 > 0)
		{
			m_operateLog.OutputFaBaoJieqiOperateLog(_1._0024RNC(), 2, _1, faBaoLinbaoHandBookInfo.LinbaoId, faBaoSoulSlotInfo.PointLevel, 0, new List<ItemInfo>());
		}
		else
		{
			FaBaoLinbaoHandBookInfo faBaoLinbaoHandBookInfo2 = m_dcFaBao._0024zXe(_2);
			m_operateLog.OutputFaBaoJieqiOperateLog(_1._0024RNC(), 3, _1, faBaoLinbaoHandBookInfo2?.LinbaoId ?? 0, faBaoSoulSlotInfo.PointLevel, 0, new List<ItemInfo>());
		}
		return true;
	}

	public int _0024aSD()
	{
		int configDataFaBaoLinbaoPerExtractNum = ConfigDataLoader.Instance.GetConfigDataFaBaoLinbaoPerExtractNum();
		int configDataFaBaoLinbaoExtractMaxCount = ConfigDataLoader.Instance.GetConfigDataFaBaoLinbaoExtractMaxCount();
		ConfigDataItemInfo configDataFabaoLinbaoDecomposeItem = ConfigDataLoader.Instance.GetConfigDataFabaoLinbaoDecomposeItem();
		BagItem bagItem = m_compBagBase._0024jhD<BagItem>(configDataFabaoLinbaoDecomposeItem.ItemType, configDataFabaoLinbaoDecomposeItem.ID);
		if (bagItem == null)
		{
			return 0;
		}
		int num = bagItem.m_count / configDataFaBaoLinbaoPerExtractNum;
		if (num > configDataFaBaoLinbaoExtractMaxCount)
		{
			num = configDataFaBaoLinbaoExtractMaxCount;
		}
		return num;
	}

	public bool _0024ASD(int _1)
	{
		if (!_0024VsD(out var _))
		{
			return false;
		}
		IStaticActor staticActor = m_compCharacterBase._0024qmD(_1);
		if (staticActor == null)
		{
			return false;
		}
		if (!staticActor._0024Rld())
		{
			return false;
		}
		if (staticActor._0024HMd().EnhanceLevel < ConfigDataLoader.Instance.GetConfigDataFaBaoEnchantDivineWeaponLevel())
		{
			return false;
		}
		return true;
	}

	public bool _0024bSD(int _1, int _1, int _1, out int _1)
	{
		_1 = 0;
		IFaBaoActor faBaoActor = _0024WsD(_1);
		if (faBaoActor == null)
		{
			_1 = 13000;
			return false;
		}
		if (!faBaoActor._0024SNC())
		{
			_1 = 13003;
			return false;
		}
		if (_1 > 0)
		{
			IStaticActor staticActor = m_compCharacterBase._0024qmD(_1);
			if (staticActor == null)
			{
				_1 = 4145;
				return false;
			}
			if (!_0024ASD(_1))
			{
				_1 = 13036;
				return false;
			}
			CareerType item = staticActor._0024eFC();
			if (!faBaoActor._0024Dpd().CareerTypes.Contains(item))
			{
				_1 = 3222;
				return false;
			}
		}
		if (!faBaoActor._0024Hpd(_1, _1, out _1))
		{
			return false;
		}
		return true;
	}

	protected bool _0024hSB(IFaBaoActor _1, int _1, int _1, out int _1)
	{
		_1 = 0;
		int num = _1._0024hpd(_1);
		if (!_1._0024ipd(_1, _1, out _1))
		{
			return false;
		}
		if (num > 0)
		{
			IStaticActor staticActor = m_compCharacterBase._0024qmD(num);
			if (staticActor != null)
			{
				staticActor._0024BMd(null);
				m_operateLog.OutputFaBaoLianFaOperateLog(_1._0024RNC(), 0, _1, num, _1._0024jpd());
			}
		}
		if (_1 > 0)
		{
			IStaticActor staticActor2 = m_compCharacterBase._0024qmD(_1);
			if (staticActor2 != null)
			{
				ConfigDataFaBaoLevelInfo levelInfo = _1._0024Dpd().GetLevelInfo(_1._0024sNC());
				WeaponOutSideEnhanceInfo weaponOutSideEnhanceInfo = WeaponOutSideEnhanceInfo.BuildFromFaBao(_1._0024RNC(), _1._0024sNC(), _1);
				weaponOutSideEnhanceInfo.BufIds.AddRange(levelInfo.EnchantBufIds);
				staticActor2._0024BMd(weaponOutSideEnhanceInfo);
				m_operateLog.OutputFaBaoLianFaOperateLog(_1._0024RNC(), 1, _1, num, _1._0024jpd());
			}
		}
		return true;
	}

	public IEnumerable<FaBaoLinbaoHandBookInfo> _0024BSD()
	{
		return m_dcFaBao._0024YXe();
	}

	public IEnumerable<FaBaoLinbaoHandBookInfo> _0024cSD(FaBaoLinbaoType _1)
	{
		List<FaBaoLinbaoHandBookInfo> list = new List<FaBaoLinbaoHandBookInfo>();
		list.AddRange(m_dcFaBao._0024YXe());
		return list.FindAll((FaBaoLinbaoHandBookInfo faBaoLinbaoHandBookInfo) => faBaoLinbaoHandBookInfo.ConfHandBookInfo.LinbaoType == _1);
	}

	public IFaBaoActor _0024CSD(int _1)
	{
		foreach (IFaBaoActor value in m_fabaoId2Actors.Values)
		{
			if (value._0024Ipd().Contains(_1))
			{
				return value;
			}
		}
		return null;
	}

	public Dictionary<int, IFaBaoActor> _0024dSD()
	{
		Dictionary<int, IFaBaoActor> dictionary = new Dictionary<int, IFaBaoActor>();
		foreach (IFaBaoActor value in m_fabaoId2Actors.Values)
		{
			foreach (int item in value._0024Ipd())
			{
				dictionary.Add(item, value);
			}
		}
		return dictionary;
	}

	public bool _0024DSD(int _1)
	{
		ConfigDataFaBaoCarry configDataFaBaoCarry = m_dcFaBao._0024bye();
		if (configDataFaBaoCarry == null)
		{
			return false;
		}
		return _0024HSB(configDataFaBaoCarry, _1);
	}

	public int _0024eSD(int _1)
	{
		return m_dcFaBao._0024cye(_1);
	}

	private bool _0024HSB(ConfigDataFaBaoCarry _1, int _1)
	{
		ConfigDataFaBaoCarryInfo slotInfoOfCarry = _1.GetSlotInfoOfCarry(_1);
		if (slotInfoOfCarry == null)
		{
			return false;
		}
		if (slotInfoOfCarry.SlotConditions > 0 && !_0024HSB(_1, slotInfoOfCarry.SlotConditions))
		{
			return false;
		}
		if (Enumerable.Count(slotInfoOfCarry.UnlockCondInfoList) > 0 && !_0024hSD(null, slotInfoOfCarry.UnlockCondInfoList, out var _))
		{
			return false;
		}
		return true;
	}

	protected bool _0024iSB(int _1, int _1, out int _1)
	{
		_1 = 0;
		if (_1 > 0 && _0024WsD(_1) == null)
		{
			_1 = 13000;
			return false;
		}
		ConfigDataFaBaoCarry configDataFaBaoCarry = m_dcFaBao._0024bye();
		if (configDataFaBaoCarry == null)
		{
			_1 = 13040;
			return false;
		}
		foreach (ConfigDataFaBaoCarryInfo carrySlot in configDataFaBaoCarry.CarrySlots)
		{
			int num = m_dcFaBao._0024cye(carrySlot.SlotId);
			if (num > 0 && num == _1)
			{
				_1 = 13033;
				return false;
			}
			if (carrySlot.SlotId == _1 && _1 == 0 && num == 0)
			{
				return true;
			}
		}
		m_dcFaBao._0024Cye(_1, _1);
		return true;
	}

	protected void _0024ISB()
	{
		ConfigDataFaBaoCarry configDataFaBaoCarry = m_dcFaBao._0024bye();
		if (configDataFaBaoCarry == null)
		{
			return;
		}
		ConfigDataFaBaoCarryProcessInfo processOfCarryId = ConfigDataFaBaoCarryProcessInfo.GetProcessOfCarryId(configDataFaBaoCarry.CarryId);
		if (processOfCarryId == null)
		{
			_0024HQB("[FaBao] ConfigDataFaBaoCarryProcessInfo.GetProcessOfCarryId:{0} is null", configDataFaBaoCarry.CarryId);
			return;
		}
		int num = 100;
		ConfigDataFaBaoCarryProcessInfo configDataFaBaoCarryProcessInfo = processOfCarryId.NextProcess();
		int ;
		while (configDataFaBaoCarryProcessInfo != null && num > 0 && m_compConditionBase._0024aPD(configDataFaBaoCarryProcessInfo.UnlockConds, out ))
		{
			_0024Gwd(configDataFaBaoCarryProcessInfo.CarryInfo);
			configDataFaBaoCarryProcessInfo = configDataFaBaoCarryProcessInfo.NextProcess();
			num--;
		}
	}

	protected virtual void _0024Gwd(ConfigDataFaBaoCarry _1)
	{
		_0024gQB("[FaBao] UpgradeCarry:{0}", _1.CarryId);
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (ConfigDataFaBaoCarryInfo carrySlot in m_dcFaBao._0024bye().CarrySlots)
		{
			int value = m_dcFaBao._0024cye(carrySlot.SlotId);
			dictionary.set_Item(carrySlot.SlotId, value);
		}
		m_dcFaBao._0024Bye(_1);
		foreach (KeyValuePair<int, int> item in dictionary)
		{
			if (item.Value > 0 && !_0024DSD(item.Key))
			{
				m_dcFaBao._0024Cye(item.Key, 0);
				_0024gQB("[FaBao] UpgradeCarry:{0} fabaoId:{1} be unequiped", _1.CarryId, item.Value);
			}
		}
		_0024Jkb._0024QsD(new GameEventDefault(GameEventIdDefine.FaBaoCarryUpgrage, _1.CarryId));
	}

	public bool _0024ESD(int _1)
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1);
		if (configDataBattleSceneInfo == null)
		{
			return false;
		}
		int _2 = 0;
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_FaBao, out _2))
		{
			return false;
		}
		if (configDataBattleSceneInfo.IsFaBaoSkillOpen)
		{
			return true;
		}
		if (_0024jSB(_1))
		{
			return true;
		}
		foreach (ILBOperationalActivityBase item in m_compOperationalActivityBase._0024uYD(OperationalActivityType.OperationalActivityType_FaBao, ActivtyOpenLimitFlag.InOperation))
		{
			if (_0024JSB(item, _1))
			{
				return true;
			}
		}
		if (_0024lSB(_0024fSD(), _1))
		{
			return true;
		}
		if (_0024FSD(_1, out var _))
		{
			return true;
		}
		return false;
	}

	private bool _0024jSB(int _1)
	{
		Dictionary<int, ConfigDataFaBaoGlobalActivityConditionInfo> allConfigDataFaBaoGlobalActivityConditionInfo = ConfigDataLoader.Instance.GetAllConfigDataFaBaoGlobalActivityConditionInfo();
		if (allConfigDataFaBaoGlobalActivityConditionInfo == null || Enumerable.Count(allConfigDataFaBaoGlobalActivityConditionInfo) == 0)
		{
			return false;
		}
		BattleType battleType = m_compBattleBase._0024iJd();
		ConfigDataBattleTypeFaBaoActivityModeTypeInfo configDataBattleTypeFaBaoActivityModeTypeInfo = ConfigDataLoader.Instance.GetConfigDataBattleTypeFaBaoActivityModeTypeInfo((int)battleType);
		if (configDataBattleTypeFaBaoActivityModeTypeInfo == null)
		{
			return false;
		}
		List<FaBaoActivityConditionParamInfo> list = new List<FaBaoActivityConditionParamInfo>();
		foreach (KeyValuePair<int, ConfigDataFaBaoGlobalActivityConditionInfo> item in allConfigDataFaBaoGlobalActivityConditionInfo)
		{
			ConfigDataFaBaoGlobalActivityConditionInfo value = item.Value;
			if (value.ActivityMode == configDataBattleTypeFaBaoActivityModeTypeInfo.ActivityMode)
			{
				FaBaoActivityConditionParamInfo faBaoActivityConditionParamInfo = new FaBaoActivityConditionParamInfo();
				faBaoActivityConditionParamInfo.ActivityMode = value.ActivityMode;
				faBaoActivityConditionParamInfo.Params.AddRange(value.Params);
				list.Add(faBaoActivityConditionParamInfo);
			}
		}
		if (list.Count == 0)
		{
			return false;
		}
		return _0024kSB(configDataBattleTypeFaBaoActivityModeTypeInfo.ActivityMode, list, _1, battleType);
	}

	private bool _0024JSB(ILBOperationalActivityBase _1, int _1)
	{
		BattleType battleType = m_compBattleBase._0024iJd();
		ConfigDataBattleTypeFaBaoActivityModeTypeInfo configDataBattleTypeFaBaoActivityModeTypeInfo = ConfigDataLoader.Instance.GetConfigDataBattleTypeFaBaoActivityModeTypeInfo((int)battleType);
		if (configDataBattleTypeFaBaoActivityModeTypeInfo == null)
		{
			return false;
		}
		List<ConfigDataFaBaoActivityConditionInfo> list = _0024KSB(_1._0024pIe(), configDataBattleTypeFaBaoActivityModeTypeInfo.ActivityMode);
		if (list == null || list.Count == 0)
		{
			return false;
		}
		List<FaBaoActivityConditionParamInfo> list2 = new List<FaBaoActivityConditionParamInfo>();
		foreach (ConfigDataFaBaoActivityConditionInfo item in list)
		{
			FaBaoActivityConditionParamInfo faBaoActivityConditionParamInfo = new FaBaoActivityConditionParamInfo();
			faBaoActivityConditionParamInfo.ActivityMode = item.ActivityMode;
			faBaoActivityConditionParamInfo.Params.AddRange(item.Params);
			list2.Add(faBaoActivityConditionParamInfo);
		}
		return _0024kSB(configDataBattleTypeFaBaoActivityModeTypeInfo.ActivityMode, list2, _1, battleType);
	}

	private bool _0024kSB(FaBaoActivityModeType _1, List<FaBaoActivityConditionParamInfo> _1, int _1, BattleType _1)
	{
		switch (_1)
		{
		case FaBaoActivityModeType.FaBaoActivityModeType_WorldMapChapter:
		{
			int num4 = m_compBattleBase._0024IJd(1);
			ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(num4);
			if (configDataWayPointEventInfo == null || configDataWayPointEventInfo.BattleSceneId != _1)
			{
				return false;
			}
			if (_1.Count == 0)
			{
				return true;
			}
			int num5 = m_compBattleBase._0024IJd(0);
			ConfigDataWayPointInfo configDataWayPointInfo = ConfigDataLoader.Instance.GetConfigDataWayPointInfo(num5);
			if (configDataWayPointInfo == null || !configDataWayPointEventInfo.WayPointIds.Contains(num5))
			{
				return false;
			}
			ConfigDataWayPointChapterInfo configDataWayPointChapterInfo = ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(configDataWayPointInfo.Chapter);
			if (configDataWayPointChapterInfo == null)
			{
				return false;
			}
			ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(configDataWayPointChapterInfo.WorldMapID);
			if (configDataWorldMapInfo == null)
			{
				return false;
			}
			int groupId = configDataWorldMapInfo.GroupId;
			foreach (FaBaoActivityConditionParamInfo item in _1)
			{
				if (item.Params != null && item.Params.Contains(groupId))
				{
					return true;
				}
			}
			return false;
		}
		case FaBaoActivityModeType.FaBaoActivityModeType_Rift:
		{
			int num9 = m_compBattleBase._0024IJd(0);
			ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(num9);
			if (configDataRiftSectionInfo == null || configDataRiftSectionInfo.RiftLevelInfo.BattleSceneId != _1)
			{
				return false;
			}
			if (_1.Count == 0)
			{
				return true;
			}
			int iD = configDataRiftSectionInfo.ChapterInfo.ID;
			foreach (FaBaoActivityConditionParamInfo item2 in _1)
			{
				if (item2.Params != null && item2.Params.Contains(iD))
				{
					return true;
				}
			}
			return false;
		}
		case FaBaoActivityModeType.FaBaoActivityModeType_SpiritLight:
		{
			int num14 = m_compBattleBase._0024IJd(0);
			ConfigDataSpiritLightLevelInfo configDataSpiritLightLevelInfo = ConfigDataLoader.Instance.GetConfigDataSpiritLightLevelInfo(num14);
			if (configDataSpiritLightLevelInfo == null || configDataSpiritLightLevelInfo.BattleSceneId != _1)
			{
				return false;
			}
			return true;
		}
		case FaBaoActivityModeType.FaBaoActivityModeType_ArrestWarrant:
		{
			int num3 = m_compBattleBase._0024IJd(0);
			ConfigDataArrestWarrantLevelInfo configDataArrestWarrantLevelInfo = ConfigDataLoader.Instance.GetConfigDataArrestWarrantLevelInfo(num3);
			if (configDataArrestWarrantLevelInfo == null || configDataArrestWarrantLevelInfo.BattleSceneId != _1)
			{
				return false;
			}
			return true;
		}
		case FaBaoActivityModeType.FaBaoActivityModeType_CreateLife:
		{
			int num13 = m_compBattleBase._0024IJd(0);
			ConfigDataCreateLifeLevelInfo configDataCreateLifeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCreateLifeLevelInfo(num13);
			if (configDataCreateLifeLevelInfo == null || configDataCreateLifeLevelInfo.BattleSceneId != _1)
			{
				return false;
			}
			return true;
		}
		case FaBaoActivityModeType.FaBaoActivityModeType_ExpInstance:
		{
			int num2 = m_compBattleBase._0024IJd(0);
			ConfigDataExpInstanceLevelInfo configDataExpInstanceLevelInfo = ConfigDataLoader.Instance.GetConfigDataExpInstanceLevelInfo(num2);
			if (configDataExpInstanceLevelInfo == null || configDataExpInstanceLevelInfo.BattleSceneId != _1)
			{
				return false;
			}
			return true;
		}
		case FaBaoActivityModeType.FaBaoActivityModeType_CaveRaid:
			return true;
		case FaBaoActivityModeType.FaBaoActivityModeType_JiuruTower:
		{
			int num10 = m_compBattleBase._0024IJd(1);
			ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruTowerLevelInfo(num10);
			if (configDataJiuruTowerLevelInfo == null)
			{
				return false;
			}
			int num11 = configDataJiuruTowerLevelInfo.BattleSceneId;
			int num12 = m_compBattleBase._0024IJd(2);
			if (num12 > 0)
			{
				num11 = ConfigDataLoader.Instance.GetConfigDataJiuruSubLevelInfo(num12)?.BattleSceneId ?? (-1);
			}
			if (num11 != _1)
			{
				return false;
			}
			return true;
		}
		case FaBaoActivityModeType.FaBaoActivityModeType_AbysslChallenge:
		{
			int num6 = m_compBattleBase._0024IJd(0);
			ConfigDataAbysslChallengeLevelInfo configDataAbysslChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeLevelInfo(num6);
			if (configDataAbysslChallengeLevelInfo == null || configDataAbysslChallengeLevelInfo.BattleSceneId != _1)
			{
				return false;
			}
			if (_1.Count == 0)
			{
				return true;
			}
			foreach (FaBaoActivityConditionParamInfo item3 in _1)
			{
				if (item3.Params != null && item3.Params.Contains(num6))
				{
					return true;
				}
			}
			return false;
		}
		case FaBaoActivityModeType.FaBaoActivityModeType_OldRegionBattle:
		{
			int num8 = m_compBattleBase._0024IJd(0);
			ConfigDataOldRegionLevelInfo configDataOldRegionLevelInfo = ConfigDataLoader.Instance.GetConfigDataOldRegionLevelInfo(num8);
			if (configDataOldRegionLevelInfo == null || configDataOldRegionLevelInfo.BattleSceneId != _1)
			{
				return false;
			}
			if (_1.Count == 0)
			{
				return true;
			}
			foreach (FaBaoActivityConditionParamInfo item4 in _1)
			{
				if (item4.Params != null && item4.Params.Contains(num8))
				{
					return true;
				}
			}
			return false;
		}
		case FaBaoActivityModeType.FaBaoActivityModeType_BuddhaChallenge:
		{
			HashSet<int> hashSet = new HashSet<int>();
			foreach (FaBaoActivityConditionParamInfo item5 in _1)
			{
				foreach (int item6 in item5.Params)
				{
					hashSet.Add(item6);
				}
			}
			if (hashSet.Count == 0)
			{
				return false;
			}
			int num7 = m_compBattleBase._0024IJd(0);
			ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(num7);
			if (configDataBuddhaAffixLevelInfo == null || configDataBuddhaAffixLevelInfo.BattleSceneId != _1 || configDataBuddhaAffixLevelInfo.BattleType != _1)
			{
				return false;
			}
			ConfigDataBuddhaLevelGroupInfo configDataBuddhaLevelGroupInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaLevelGroupInfo(configDataBuddhaAffixLevelInfo.Group);
			if (configDataBuddhaLevelGroupInfo == null)
			{
				return false;
			}
			foreach (int item7 in hashSet)
			{
				if (m_compOldRegionBase._0024tie(item7, out var _) && ConfigDataLoader.Instance.GetConfigDataOldRegionCopyInfo(item7).TypeParam == configDataBuddhaLevelGroupInfo.BuddhaId)
				{
					return true;
				}
			}
			return false;
		}
		case FaBaoActivityModeType.FaBaoActivityModeType_CliqueChallengeNormal:
		case FaBaoActivityModeType.FaBaoActivityModeType_CliqueChallengeChallenge:
		{
			int num = m_compBattleBase._0024IJd(1);
			ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(num);
			if (configDataCliqueChallengeLevelInfo == null || configDataCliqueChallengeLevelInfo.BattleSceneId != _1)
			{
				return false;
			}
			foreach (FaBaoActivityConditionParamInfo item8 in _1)
			{
				if (item8.Params.Contains((int)configDataCliqueChallengeLevelInfo.CliqueType))
				{
					return true;
				}
			}
			return false;
		}
		default:
			return false;
		}
	}

	private List<ConfigDataFaBaoActivityConditionInfo> _0024KSB(int _1, FaBaoActivityModeType _1)
	{
		List<ConfigDataFaBaoActivityConditionInfo> list = new List<ConfigDataFaBaoActivityConditionInfo>();
		foreach (KeyValuePair<int, ConfigDataFaBaoActivityConditionInfo> item in ConfigDataLoader.Instance.GetAllConfigDataFaBaoActivityConditionInfo())
		{
			if (item.Value.ActivityId == _1 && item.Value.ActivityMode == _1)
			{
				list.Add(item.Value);
			}
		}
		return list;
	}

	private bool _0024lSB(IEnumerable<FaBaoModeLimitOpenInfo> _1, int _1)
	{
		BattleType battleType = m_compBattleBase._0024iJd();
		ConfigDataBattleTypeFaBaoActivityModeTypeInfo configDataBattleTypeFaBaoActivityModeTypeInfo = ConfigDataLoader.Instance.GetConfigDataBattleTypeFaBaoActivityModeTypeInfo((int)battleType);
		if (configDataBattleTypeFaBaoActivityModeTypeInfo == null)
		{
			return false;
		}
		List<FaBaoActivityConditionParamInfo> list = new List<FaBaoActivityConditionParamInfo>();
		foreach (FaBaoModeLimitOpenInfo item in _1)
		{
			ConfigDataFaBaoLimitModeInfo limitModeConf = item.LimitModeConf;
			if (limitModeConf != null && limitModeConf.ActivityMode == configDataBattleTypeFaBaoActivityModeTypeInfo.ActivityMode)
			{
				FaBaoActivityConditionParamInfo faBaoActivityConditionParamInfo = new FaBaoActivityConditionParamInfo();
				faBaoActivityConditionParamInfo.ActivityMode = limitModeConf.ActivityMode;
				faBaoActivityConditionParamInfo.Params.AddRange(limitModeConf.Params);
				list.Add(faBaoActivityConditionParamInfo);
			}
		}
		if (list.Count == 0)
		{
			return false;
		}
		return _0024kSB(configDataBattleTypeFaBaoActivityModeTypeInfo.ActivityMode, list, _1, battleType);
	}

	public IEnumerable<FaBaoModeLimitOpenInfo> _0024fSD()
	{
		List<FaBaoModeLimitOpenInfo> list = new List<FaBaoModeLimitOpenInfo>();
		List<FaBaoActivityModeType> list2 = new List<FaBaoActivityModeType>();
		DateTime dateTime = _0024kkb._0024NTd();
		foreach (FaBaoModeLimitOpenInfo item in m_dcFaBao._0024dye())
		{
			if (item._0024cHb(dateTime))
			{
				list.Add(item);
			}
			else
			{
				list2.Add(item.ModeType);
			}
		}
		foreach (FaBaoActivityModeType item2 in list2)
		{
			m_dcFaBao._0024Eye(item2);
		}
		return list;
	}

	public bool _0024FSD(int _1, out int _1)
	{
		_1 = 0;
		if (ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1) == null)
		{
			return false;
		}
		IEnumerable<ILBOperationalActivityBase> enumerable = m_compOperationalActivityBase._0024uYD(OperationalActivityType.OperationalActivityType_FaBaoAttachEnergy, ActivtyOpenLimitFlag.InOperation);
		if (enumerable != null)
		{
			foreach (ILBOperationalActivityBase item in enumerable)
			{
				if (_0024mSB(item, _1, out _1))
				{
					return true;
				}
			}
		}
		return false;
	}

	protected List<ConfigDataFaBaoAttachEnergyActivityInfo> _0024LSB(int _1, FaBaoActivityModeType _1, DateTime _1)
	{
		List<ConfigDataFaBaoAttachEnergyActivityInfo> list = new List<ConfigDataFaBaoAttachEnergyActivityInfo>();
		DateTime dateTime = _0024kkb._0024NTd();
		foreach (KeyValuePair<int, ConfigDataFaBaoAttachEnergyActivityInfo> item in ConfigDataLoader.Instance.GetAllConfigDataFaBaoAttachEnergyActivityInfo())
		{
			ConfigDataFaBaoAttachEnergyActivityInfo value = item.Value;
			if (value.ActivityId == _1 && value.ActivityMode == _1)
			{
				DateTime dateTime2 = DateTime.MinValue;
				DateTime dateTime3 = DateTime.MinValue;
				if (value.StartHours > 0)
				{
					dateTime2 = _1.AddHours(value.StartHours);
				}
				if (value.EndHours > 0)
				{
					dateTime3 = _1.AddHours(value.EndHours);
				}
				if ((!(dateTime2 != DateTime.MinValue) || !(dateTime < dateTime2)) && (!(dateTime3 != DateTime.MinValue) || !(dateTime > dateTime3)))
				{
					list.Add(value);
				}
			}
		}
		return list;
	}

	private bool _0024mSB(ILBOperationalActivityBase _1, int _1, out int _1)
	{
		_1 = 0;
		BattleType battleType = m_compBattleBase._0024iJd();
		ConfigDataBattleTypeFaBaoActivityModeTypeInfo configDataBattleTypeFaBaoActivityModeTypeInfo = ConfigDataLoader.Instance.GetConfigDataBattleTypeFaBaoActivityModeTypeInfo((int)battleType);
		if (configDataBattleTypeFaBaoActivityModeTypeInfo == null)
		{
			return false;
		}
		List<ConfigDataFaBaoAttachEnergyActivityInfo> list = _0024LSB(_1._0024pIe(), configDataBattleTypeFaBaoActivityModeTypeInfo.ActivityMode, _1._0024RIe());
		if (list == null || list.Count == 0)
		{
			return false;
		}
		foreach (ConfigDataFaBaoAttachEnergyActivityInfo item in list)
		{
			List<FaBaoActivityConditionParamInfo> list2 = new List<FaBaoActivityConditionParamInfo>();
			FaBaoActivityConditionParamInfo faBaoActivityConditionParamInfo = new FaBaoActivityConditionParamInfo();
			faBaoActivityConditionParamInfo.ActivityMode = item.ActivityMode;
			faBaoActivityConditionParamInfo.Params.AddRange(item.Params);
			list2.Add(faBaoActivityConditionParamInfo);
			if (_0024kSB(configDataBattleTypeFaBaoActivityModeTypeInfo.ActivityMode, list2, _1, battleType))
			{
				_1 = item.AttachEnergyId;
				return true;
			}
		}
		return false;
	}

	public bool _0024gSD(Dictionary<int, int> _1, out int _1)
	{
		_1 = 0;
		if (_1 == null || _1.Count == 0)
		{
			_1 = -33;
			return false;
		}
		foreach (KeyValuePair<int, int> item in _1)
		{
			ConfigDataFaBaoLinbaoFragmentExchangeInfo configDataFaBaoLinbaoFragmentExchangeInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoLinbaoFragmentExchangeInfo(item.Key);
			if (configDataFaBaoLinbaoFragmentExchangeInfo == null)
			{
				_1 = 3005;
				return false;
			}
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataFaBaoLinbaoFragmentExchangeInfo.ID);
			if (configDataItemInfo == null)
			{
				_1 = 3005;
				return false;
			}
			if (item.Value <= 0)
			{
				_1 = -33;
				return false;
			}
			if (!m_compBagBase._0024WhD(configDataItemInfo.ItemType, configDataItemInfo.ID, item.Value))
			{
				_1 = 3002;
				return false;
			}
		}
		return true;
	}

	protected void _0024MSB(Dictionary<int, int> _1, out int _1)
	{
		_1 = 0;
		foreach (KeyValuePair<int, int> item in _1)
		{
			ConfigDataFaBaoLinbaoFragmentExchangeInfo configDataFaBaoLinbaoFragmentExchangeInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoLinbaoFragmentExchangeInfo(item.Key);
			if (configDataFaBaoLinbaoFragmentExchangeInfo != null)
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item.Key);
				if (configDataItemInfo != null)
				{
					_1 += configDataFaBaoLinbaoFragmentExchangeInfo.ExchangeNum * item.Value;
					m_compBagBase._0024MhD(configDataItemInfo.ItemType, configDataItemInfo.ID, item.Value, GameFunctionType.GameFunctionType_FaBaoLinbaoFragmentExchange);
				}
			}
		}
	}

	public bool _0024GSD(IFaBaoActor _1, FaBaoCondInfo _1, out int _1)
	{
		_1 = 13034;
		if (_1 == null)
		{
			_1 = 0;
			return true;
		}
		switch (_1.Type)
		{
		case FaBaoConditionType.FaBaoConditionType_FaBaoLevel:
		{
			List<IFaBaoActor> list = new List<IFaBaoActor>();
			if (_1.P1 > 0)
			{
				IFaBaoActor faBaoActor = _0024WsD(_1.P1);
				if (faBaoActor != null)
				{
					list.Add(faBaoActor);
				}
			}
			else
			{
				list.AddRange(m_fabaoId2Actors.Values);
			}
			if (Enumerable.Count(list) == 0)
			{
				return false;
			}
			int num = 0;
			foreach (IFaBaoActor item in list)
			{
				int num2 = item._0024sNC();
				if (_1.P2 == 0)
				{
					if (num2 == _1.P3)
					{
						num++;
					}
				}
				else if (_1.P2 == 1)
				{
					if (num2 >= _1.P3)
					{
						num++;
					}
				}
				else if (num2 <= _1.P3)
				{
					num++;
				}
			}
			if (num < _1.P4)
			{
				return false;
			}
			break;
		}
		case FaBaoConditionType.FaBaoConditionType_SoulSlotUnlock:
			if (_1 == null || !_1._0024SNC())
			{
				return false;
			}
			if (!_1._0024vNC(_1.P1))
			{
				return false;
			}
			break;
		case FaBaoConditionType.FaBaoConditionType_SoulPointSlotReachLevel:
		{
			if (_1 == null || !_1._0024SNC())
			{
				return false;
			}
			FaBaoSoulSlotInfo faBaoSoulSlotInfo = _1._0024wNC(_1.P1, out var _2);
			if (faBaoSoulSlotInfo == null || _2 != FaBaoSoulType.FaBaoSoulType_Point)
			{
				return false;
			}
			if (faBaoSoulSlotInfo.PointLevel < _1.P2)
			{
				return false;
			}
			break;
		}
		case FaBaoConditionType.FaBaoConditionType_CliqueChallengeLevel:
			if (!m_compCliqueChallengeBase._0024mOD().IsLevelAlreayFirstPass(_1.P1))
			{
				return false;
			}
			break;
		case FaBaoConditionType.FaBaoConditionType_PlayerLevel:
			if (_0024kkb._0024uiD() < _1.P1)
			{
				return false;
			}
			break;
		default:
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024hSD(IFaBaoActor _1, List<FaBaoCondInfo> _1, out int _1)
	{
		_1 = 0;
		if (_1 == null || _1.Count == 0)
		{
			return true;
		}
		foreach (FaBaoCondInfo item in _1)
		{
			if (!_0024GSD(_1, item, out _1))
			{
				return false;
			}
		}
		return true;
	}

	public FaBaoLinbaoHandBookInfo _0024HSD(int _1)
	{
		return m_dcFaBao._0024zXe(_1);
	}

	public void _0024iSD(int _1)
	{
		IFaBaoActor faBaoActor = _0024WsD(_1);
		if (faBaoActor != null && !faBaoActor._0024SNC())
		{
			faBaoActor._0024Epd();
		}
	}

	public void _0024ISD(int _1, int _1)
	{
		_0024WsD(_1)?._0024Jpd(_1);
	}

	public void _0024jSD(int _1)
	{
		IFaBaoActor faBaoActor = _0024WsD(_1);
		if (faBaoActor != null)
		{
			_0024fSB(faBaoActor, out var _);
		}
	}

	public void _0024JSD()
	{
		foreach (KeyValuePair<int, IFaBaoActor> fabaoId2Actor in m_fabaoId2Actors)
		{
			IFaBaoActor value = fabaoId2Actor.Value;
			_0024iSD(value._0024RNC());
			ConfigDataFaBaoInfo configDataFaBaoInfo = value._0024Dpd();
			while (value._0024sNC() < configDataFaBaoInfo.GetLevelMax())
			{
				_0024jSD(value._0024RNC());
			}
		}
	}

	public void _0024kSD(int _1, int _1)
	{
		_0024WsD(_1)?._0024mpd(_1, out var _, out var _);
	}

	public void _0024KSD(int _1, int _1)
	{
		_0024WsD(_1)?._0024npd(_1, out var _, out var _);
	}

	public void _0024lSD(int _1, int _1, int _1)
	{
		FaBaoLinbaoHandBookInfo faBaoLinbaoHandBookInfo = m_dcFaBao._0024zXe(_1);
		IFaBaoActor faBaoActor = _0024WsD(_1);
		if (faBaoLinbaoHandBookInfo != null && faBaoActor != null)
		{
			_0024GSB(faBaoActor, _1, _1, out var _);
		}
	}

	public void _0024LSD(int _1, int _1, int _1)
	{
		IFaBaoActor faBaoActor = _0024WsD(_1);
		if (faBaoActor != null)
		{
			_0024hSB(faBaoActor, _1, _1, out var _);
		}
	}

	public virtual void _0024iwd(int _1, int _1)
	{
		_0024iSB(_1, _1, out var _);
	}

	public void _0024mSD()
	{
		m_dcFaBao._0024fye();
	}

	public void _0024MSD(List<int> _1, ref List<int> _1)
	{
		bool flag = false;
		foreach (int item in _1)
		{
			IFaBaoActor faBaoActor = _0024WsD(item);
			if (faBaoActor == null)
			{
				continue;
			}
			foreach (FaBaoSoulSlotInfo value in faBaoActor._0024Zpd().SoulSlotInfos.Values)
			{
				if (value.Unlock && faBaoActor._0024WNC(value.SlotId, out var _2) && !_1.Contains(_2))
				{
					_1.Add(_2);
					flag = true;
				}
			}
		}
		if (flag)
		{
			_1.Sort();
		}
	}

	public bool _0024nSD(int _1, out int _1)
	{
		_1 = 0;
		IFaBaoActor faBaoActor = _0024WsD(_1);
		if (faBaoActor == null)
		{
			return false;
		}
		if (faBaoActor._0024SNC())
		{
			_1 = faBaoActor._0024sNC();
		}
		return true;
	}

	public bool _0024NSD(int _1, int _1)
	{
		int num = 0;
		foreach (FaBaoInfo item in m_dcFaBao._0024yXe())
		{
			if (item.Level >= _1)
			{
				num++;
			}
		}
		return num >= _1;
	}

	public ConfigDataFaBaoCarry _0024oSD()
	{
		return m_dcFaBao._0024bye();
	}

	public void _0024OSD(int _1, int _1)
	{
		FaBaoInfo faBaoInfo = m_dcFaBao._0024wXe(_1);
		if (faBaoInfo != null)
		{
			faBaoInfo.Points += _1;
			m_dcFaBao._0024xXe(faBaoInfo);
		}
	}

	public void _0024pSD(int _1, int _1)
	{
		ConfigDataFaBaoLinbaoInfo configDataFaBaoLinbaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoLinbaoInfo(_1);
		if (configDataFaBaoLinbaoInfo != null)
		{
			BagItem bagItem = new BagItem(configDataFaBaoLinbaoInfo.ItemInfo.ItemType, configDataFaBaoLinbaoInfo.ID, _1);
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			if (_0024nSB(bagItem, dictionary) && dictionary.Count > 0)
			{
				_0024NSB(dictionary, out var _);
			}
		}
	}

	protected bool _0024nSB(BagItem _1, Dictionary<int, int> _1)
	{
		if (_1 == null || _1.m_type != ItemType.ItemType_FabaoLinbao || _1.m_count <= 0)
		{
			return false;
		}
		ConfigDataFaBaoLinbaoInfo configDataFaBaoLinbaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoLinbaoInfo(_1.m_itemId);
		if (configDataFaBaoLinbaoInfo == null || configDataFaBaoLinbaoInfo.HandBook == null)
		{
			_0024HQB("[fabao] linbaoId:{0} 不存在 或者 没有配置对应的图鉴", _1.m_itemId);
			return false;
		}
		if (_1.m_count > 1)
		{
			if (_1.ContainsKey(_1.m_itemId))
			{
				int num = _1.get_Item(_1.m_itemId);
				_1.set_Item(_1.m_itemId, num + (_1.m_count - 1));
			}
			else
			{
				_1.Add(_1.m_itemId, _1.m_count - 1);
			}
		}
		FaBaoLinbaoHandBookInfo faBaoLinbaoHandBookInfo = m_dcFaBao._0024zXe(configDataFaBaoLinbaoInfo.LinbaoHandbookId);
		if (faBaoLinbaoHandBookInfo == null)
		{
			m_dcFaBao._0024ZXe(configDataFaBaoLinbaoInfo.LinbaoHandbookId, configDataFaBaoLinbaoInfo.ID);
		}
		else if (faBaoLinbaoHandBookInfo.LinbaoId == _1.m_itemId)
		{
			if (_1.ContainsKey(_1.m_itemId))
			{
				int num2 = _1.get_Item(_1.m_itemId);
				_1.set_Item(_1.m_itemId, num2 + 1);
			}
			else
			{
				_1.Add(_1.m_itemId, 1);
			}
		}
		else
		{
			int num3 = 0;
			if (faBaoLinbaoHandBookInfo.LinbaoId > 0)
			{
				ConfigDataFaBaoLinbaoInfo linbaoInfoById = configDataFaBaoLinbaoInfo.HandBook.GetLinbaoInfoById(faBaoLinbaoHandBookInfo.LinbaoId);
				if (linbaoInfoById == null)
				{
					_0024HQB("[fabao] linbaoId:{0} 不存在 容错处理直接替换", faBaoLinbaoHandBookInfo.LinbaoId);
					num3 = faBaoLinbaoHandBookInfo.LinbaoId;
				}
				else if (configDataFaBaoLinbaoInfo.Level <= linbaoInfoById.Level)
				{
					if (_1.ContainsKey(configDataFaBaoLinbaoInfo.ID))
					{
						int num4 = _1.get_Item(configDataFaBaoLinbaoInfo.ID);
						_1.set_Item(configDataFaBaoLinbaoInfo.ID, num4 + 1);
					}
					else
					{
						_1.Add(configDataFaBaoLinbaoInfo.ID, 1);
					}
				}
				else
				{
					num3 = configDataFaBaoLinbaoInfo.ID;
				}
			}
			else
			{
				num3 = configDataFaBaoLinbaoInfo.ID;
			}
			if (num3 > 0)
			{
				m_dcFaBao._0024aye(faBaoLinbaoHandBookInfo.LinbaoHandBookId, configDataFaBaoLinbaoInfo.ID);
				if (faBaoLinbaoHandBookInfo.FaBaoId > 0)
				{
					IFaBaoActor faBaoActor = _0024WsD(faBaoLinbaoHandBookInfo.FaBaoId);
					int _2;
					if (faBaoActor == null)
					{
						_0024HQB("[fabao] fabaoActor:{0} 法宝对象不存在", faBaoLinbaoHandBookInfo.FaBaoId);
					}
					else if (!faBaoActor._0024Opd(configDataFaBaoLinbaoInfo.LinbaoHandbookId, configDataFaBaoLinbaoInfo.ID, out _2))
					{
						_0024HQB("[fabao] fabaoActor:{0} FaBaoSoulSlotLinbaoLevelUp newLinbaoId:{1} 灵宝升级失败", faBaoLinbaoHandBookInfo.FaBaoId, num3);
					}
					else
					{
						_0024gQB("[fabao] handBook:{0} 升级灵宝 linbaoId:{1} ", configDataFaBaoLinbaoInfo.LinbaoHandbookId, configDataFaBaoLinbaoInfo.ID);
					}
				}
			}
		}
		return true;
	}

	protected void _0024NSB(Dictionary<int, int> _1, out int _1)
	{
		_1 = 0;
		ConfigDataItemInfo configDataFabaoLinbaoDecomposeItem = ConfigDataLoader.Instance.GetConfigDataFabaoLinbaoDecomposeItem();
		if (configDataFabaoLinbaoDecomposeItem == null)
		{
			_0024HQB("[fabao] 没有配置分解的材料");
			return;
		}
		foreach (KeyValuePair<int, int> item in _1)
		{
			ConfigDataFaBaoLinbaoInfo configDataFaBaoLinbaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoLinbaoInfo(item.Key);
			if (configDataFaBaoLinbaoInfo != null)
			{
				int num = item.Value * configDataFaBaoLinbaoInfo.DecomposeNum;
				string text = $"D0040 decompose LinbaoId:{configDataFaBaoLinbaoInfo.ID}";
				m_compBagBase._0024mhD(configDataFabaoLinbaoDecomposeItem.ItemType, configDataFabaoLinbaoDecomposeItem.ID, num, GameFunctionType.GameFunctionType_FaBao, text);
				_0024gQB("[fabao] handBook:{0} linbaoId:{1} count:{2} 被分解, 获得材料 count:{3}", configDataFaBaoLinbaoInfo.HandBook.ID, configDataFaBaoLinbaoInfo.ID, item.Value, num);
				_1 += num;
			}
		}
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024Ehb()._0024ghb(GetSupportEventIds());
	}

	public virtual List<GameEventIdDefine> GetSupportEventIds()
	{
		return new List<GameEventIdDefine>
		{
			GameEventIdDefine.PlayerLevelUp,
			GameEventIdDefine.FaBaoLevelUp
		};
	}

	public virtual void OnEvent(GameEvent _1)
	{
		switch (_1.m_eventId)
		{
		case GameEventIdDefine.PlayerLevelUp:
			if (_1 is GameEventDefault gameEventDefault)
			{
				_0024oSB(gameEventDefault.m_p1);
			}
			break;
		case GameEventIdDefine.FaBaoLevelUp:
			_0024ISB();
			break;
		}
	}

	private void _0024oSB(int _1)
	{
		ConfigDataFaBaoLimitOpenInfo openLimitOfPlayerLevel = ConfigDataFaBaoLimitOpenInfo.GetOpenLimitOfPlayerLevel(_1);
		if (openLimitOfPlayerLevel != null)
		{
			_0024OSB(openLimitOfPlayerLevel);
		}
	}

	private void _0024OSB(ConfigDataFaBaoLimitOpenInfo _1)
	{
		DateTime dateTime = _0024kkb._0024NTd();
		DateTime dateTime2 = dateTime.AddHours(_1.OpenHours);
		foreach (ConfigDataFaBaoLimitModeInfo limitMode in _1.LimitModes)
		{
			FaBaoModeLimitOpenInfo faBaoModeLimitOpenInfo = new FaBaoModeLimitOpenInfo(limitMode.ID, dateTime, dateTime2, _1.ID);
			m_dcFaBao._0024Dye(faBaoModeLimitOpenInfo);
			_0024gQB("[FaBao] add LimitOpenInfo:{0} FaBaoActivityModeType:{1} enddate:{2} sourcefrom:{3}", limitMode.ID, faBaoModeLimitOpenInfo.ModeType, dateTime2, _1.ID);
		}
	}

	private void _0024PSD(string _1, params object[] _1)
	{
		_0024gQB(_1, _1);
	}

	void IFaBaoActorEnv._0024nPd(string _1, params object[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $PSD
		this._0024PSD(_1, _1);
	}

	private void _0024qSD(string _1, params object[] _1)
	{
		_0024hQB(_1, _1);
	}

	void IFaBaoActorEnv._0024NPd(string _1, params object[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $qSD
		this._0024qSD(_1, _1);
	}

	private void _0024QSD(string _1, params object[] _1)
	{
		_0024HQB(_1, _1);
	}

	void IFaBaoActorEnv._0024oPd(string _1, params object[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $QSD
		this._0024QSD(_1, _1);
	}
}
