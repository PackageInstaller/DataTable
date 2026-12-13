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

	private IGamePlayerCompEventPipeBase _0024Jib;

	private IGamePlayerCompBasicCtxBase _0024kib;

	protected IGamePlayerCompConditionBase m_compConditionBase;

	protected IOperateLog m_operateLog;

	[CompilerGenerated]
	private Action _0024Kib;

	public event Action EventOnFaBaoCompInitEnd
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024Kib;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Kib, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024Kib;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Kib, value2, action2);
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
		m_dcFaBao = _0024kPB()._0024bmd();
		m_compBagBase = _0024kPB()._0024ikD<IGamePlayerCompBagBase>("Bag");
		m_compCharacterBase = _0024kPB()._0024ikD<IGamePlayerCompCharacterBase>("Character");
		m_compFuncOpenBase = _0024kPB()._0024ikD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compCliqueChallengeBase = _0024kPB()._0024ikD<IGamePlayerCompCliqueChallengeBase>("CliqueChallenge");
		m_compBattleBase = _0024kPB()._0024ikD<IGamePlayerCompBattleBase>("Battle");
		m_compOperationalActivityBase = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compOldRegionBase = _0024kPB()._0024ikD<IGamePlayerCompOldRegionBase>("OldRegion");
		_0024Jib = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		_0024kib = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compConditionBase = _0024kPB()._0024ikD<IGamePlayerCompConditionBase>("Condition");
		m_operateLog = _0024kPB()._0024jkD().GetOperateLog();
		_0024Jib._0024ZMD(this);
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

	public override bool _0024GQd()
	{
		if (!base._0024GQd())
		{
			return false;
		}
		_0024iRB();
		if (_0024Kib != null)
		{
			_0024Kib();
		}
		return true;
	}

	protected void _0024iRB()
	{
		m_fabaoId2Actors.Clear();
		List<int> list = new List<int>();
		foreach (FaBaoInfo item in m_dcFaBao._0024eRe())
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
				IFaBaoActor faBaoActor = FaBaoActor._0024Wrb(item, this, (FaBaoInfo faBaoInfo) =>
				{
					if (faBaoInfo != null)
					{
						m_dcFaBao._0024dRe(faBaoInfo);
					}
				});
				m_fabaoId2Actors.Add(faBaoActor._0024vjC(), faBaoActor);
			}
		}
		foreach (int item2 in list)
		{
			bool flag = m_dcFaBao._0024DRe(item2);
			_0024MPB("[fabao] - 把不在配置中的法宝:{0} 从数据库中删除 result:{1}", item2, flag);
		}
	}

	private void _0024IRB(FaBaoInfo _1)
	{
		if (_1 != null)
		{
			m_dcFaBao._0024dRe(_1);
		}
	}

	public bool _0024fnD(out int _1)
	{
		return m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_FaBaoLinBao2, out _1);
	}

	public bool _0024FnD(out int _1)
	{
		return m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_FaBaoEnchant2, out _1);
	}

	public IEnumerable<IFaBaoActor> _0024gnD()
	{
		List<IFaBaoActor> list = new List<IFaBaoActor>();
		foreach (KeyValuePair<int, ConfigDataFaBaoInfo> item in ConfigDataLoader.Instance.GetAllConfigDataFaBaoInfo())
		{
			if (item.Value.IsDevType())
			{
				IFaBaoActor faBaoActor = _0024GnD(item.Key);
				if (faBaoActor != null && faBaoActor._0024wjC())
				{
					list.Add(faBaoActor);
				}
			}
		}
		return list;
	}

	public IFaBaoActor _0024GnD(int _1)
	{
		IFaBaoActor value = null;
		if (!m_fabaoId2Actors.TryGetValue(_1, out value))
		{
			return null;
		}
		return value;
	}

	public bool _0024hnD(int _1, out int _1)
	{
		_1 = 0;
		IFaBaoActor faBaoActor = _0024GnD(_1);
		if (faBaoActor == null)
		{
			_1 = 13000;
			return false;
		}
		if (faBaoActor._0024wjC())
		{
			_1 = 13001;
			return false;
		}
		ConfigDataFaBaoInfo configDataFaBaoInfo = faBaoActor._0024AKd();
		if (configDataFaBaoInfo.UnlockCondInfoList.Count > 0 && !_0024rnD(faBaoActor, configDataFaBaoInfo.UnlockCondInfoList, out _1))
		{
			return false;
		}
		if (configDataFaBaoInfo.UnlockNeedItems.Count > 0 && !m_compBagBase._0024ucD(configDataFaBaoInfo.UnlockNeedItems))
		{
			_1 = 13035;
			return false;
		}
		return true;
	}

	protected bool _0024jRB(IFaBaoActor _1, out int _1)
	{
		_1 = 0;
		int num = _1._0024cKd();
		if (!_1._0024BKd())
		{
			_1 = 13002;
			return false;
		}
		ConfigDataFaBaoInfo configDataFaBaoInfo = _1._0024AKd();
		if (configDataFaBaoInfo.UnlockNeedItems.Count > 0)
		{
			string text = $"D0037 magicid:{_1._0024vjC()} causeid:1 magiclevel:{_1._0024VjC()}";
			m_compBagBase._0024rcD(configDataFaBaoInfo.UnlockNeedItems, GameFunctionType.GameFunctionType_FaBao, text);
		}
		int num2 = _1._0024cKd();
		m_operateLog.OutputFaBaoJuhuaOperateLog(_1._0024vjC(), 1, _1._0024VjC(), num2 - num, configDataFaBaoInfo.UnlockNeedItems);
		return true;
	}

	public bool _0024HnD(int _1, int _1, out int _1)
	{
		_1 = 0;
		IFaBaoActor faBaoActor = _0024GnD(_1);
		if (faBaoActor == null)
		{
			_1 = 13000;
			return false;
		}
		if (!faBaoActor._0024wjC())
		{
			_1 = 13003;
			return false;
		}
		ConfigDataFaBaoForgeSlotInfo forgeSlotInfoById = faBaoActor._0024AKd().GetLevelInfo(faBaoActor._0024VjC()).GetForgeSlotInfoById(_1);
		if (forgeSlotInfoById == null)
		{
			_1 = 13006;
			return false;
		}
		if (faBaoActor._0024WjC(_1))
		{
			_1 = 13005;
			return false;
		}
		if (!m_compBagBase._0024ucD(forgeSlotInfoById.ActiveNeedItems))
		{
			_1 = 13004;
			return false;
		}
		return true;
	}

	protected bool _0024JRB(IFaBaoActor _1, int _1, out int _1)
	{
		_1 = 0;
		if (!_1._0024GKd(_1))
		{
			_1 = 13009;
			return false;
		}
		ConfigDataFaBaoForgeSlotInfo forgeSlotInfoById = _1._0024AKd().GetLevelInfo(_1._0024VjC()).GetForgeSlotInfoById(_1);
		if (forgeSlotInfoById.ActiveNeedItems.Count > 0)
		{
			string text = $"D0037 magicid:{_1._0024vjC()} causeid:2 magiclevel:{_1._0024VjC()} slot:{_1}";
			m_compBagBase._0024rcD(forgeSlotInfoById.ActiveNeedItems, GameFunctionType.GameFunctionType_FaBao, text);
		}
		m_operateLog.OutputFaBaoJuhuaOperateLog(_1._0024vjC(), 2, _1._0024VjC(), 0, forgeSlotInfoById.ActiveNeedItems);
		return true;
	}

	public bool _0024inD(int _1, out int _1)
	{
		_1 = 0;
		IFaBaoActor faBaoActor = _0024GnD(_1);
		if (faBaoActor == null)
		{
			_1 = 13000;
			return false;
		}
		if (!faBaoActor._0024wjC())
		{
			_1 = 13003;
			return false;
		}
		if (!faBaoActor._0024hKd(out _1))
		{
			return false;
		}
		ConfigDataFaBaoLevelInfo levelInfo = faBaoActor._0024AKd().GetLevelInfo(faBaoActor._0024VjC());
		if (!_0024rnD(faBaoActor, levelInfo.ForgeUnlockCondInfoList, out _1))
		{
			return false;
		}
		return true;
	}

	protected bool _0024kRB(IFaBaoActor _1, out int _1)
	{
		_1 = 0;
		int num = _1._0024cKd();
		if (!_1._0024HKd(out _1))
		{
			return false;
		}
		int num2 = _1._0024vjC();
		foreach (int item in _1._0024FKd())
		{
			IStaticActor staticActor = m_compCharacterBase._0024ahD(item);
			if (staticActor == null)
			{
				continue;
			}
			WeaponOutSideEnhanceInfo weaponOutSideEnhanceInfo = staticActor._0024ZHd();
			if (weaponOutSideEnhanceInfo != null && weaponOutSideEnhanceInfo.SourceExtInfo != null)
			{
				int value = 0;
				weaponOutSideEnhanceInfo.SourceExtInfo.TryGetValue(WeaponOutSideEnhanceExtKey.FaBaoEnhance_FaBaoId, out value);
				int value2 = 0;
				weaponOutSideEnhanceInfo.SourceExtInfo.TryGetValue(WeaponOutSideEnhanceExtKey.FaBaoEnhance_Level, out value2);
				int value3 = 0;
				weaponOutSideEnhanceInfo.SourceExtInfo.TryGetValue(WeaponOutSideEnhanceExtKey.FaBaoEnhance_EnhanceSlotId, out value3);
				if (value == num2 && value2 < _1._0024VjC())
				{
					ConfigDataFaBaoLevelInfo levelInfo = _1._0024AKd().GetLevelInfo(_1._0024VjC());
					WeaponOutSideEnhanceInfo weaponOutSideEnhanceInfo2 = WeaponOutSideEnhanceInfo.BuildFromFaBao(num2, _1._0024VjC(), value3);
					weaponOutSideEnhanceInfo2.BufIds.AddRange(levelInfo.EnchantBufIds);
					staticActor._0024zHd(weaponOutSideEnhanceInfo2);
				}
			}
		}
		_0024Jib._0024AnD(new GameEventDefault(GameEventIdDefine.FaBaoLevelUp, num2, _1._0024VjC()));
		int num3 = _1._0024cKd();
		m_operateLog.OutputFaBaoJuhuaOperateLog(_1._0024vjC(), 3, _1._0024VjC(), num3 - num, new List<ItemInfo>());
		return true;
	}

	public bool _0024InD(int _1, int _1, out int _1)
	{
		_1 = 0;
		IFaBaoActor faBaoActor = _0024GnD(_1);
		if (faBaoActor == null)
		{
			_1 = 13000;
			return false;
		}
		if (!faBaoActor._0024wjC())
		{
			_1 = 13003;
			return false;
		}
		if (!faBaoActor._0024IKd(_1, out var _2, out _1))
		{
			return false;
		}
		if (_2.PreCondInfoList.Count > 0 && !_0024rnD(faBaoActor, _2.PreCondInfoList, out _1))
		{
			return false;
		}
		if (_2 != null && _2.UnlockNeedItems.Count > 0 && !m_compBagBase._0024ucD(_2.UnlockNeedItems))
		{
			_1 = 13013;
			return false;
		}
		return true;
	}

	protected bool _0024KRB(IFaBaoActor _1, int _1, out int _1)
	{
		_1 = 0;
		int num = _1._0024cKd();
		if (!_1._0024jKd(_1, out var _2, out _1))
		{
			return false;
		}
		FaBaoSoulSlotInfo faBaoSoulSlotInfo = _1._0024ZjC(_1, out var _);
		if (_2 != null && _2.UnlockNeedItems.Count > 0)
		{
			string text = $"D0039 magicid:{_1._0024vjC()} causeid:1 holeid:{_1} holelevel:{faBaoSoulSlotInfo.PointLevel}";
			m_compBagBase._0024rcD(_2.UnlockNeedItems, GameFunctionType.GameFunctionType_FaBao, text);
		}
		int num2 = _1._0024cKd();
		m_operateLog.OutputFaBaoJieqiOperateLog(_1._0024vjC(), 1, _1, 0, faBaoSoulSlotInfo.PointLevel, num - num2, (_2 == null) ? new List<ItemInfo>() : _2.UnlockNeedItems);
		return true;
	}

	public bool _0024jnD(int _1, int _1, out int _1)
	{
		_1 = 0;
		IFaBaoActor faBaoActor = _0024GnD(_1);
		if (faBaoActor == null)
		{
			_1 = 13000;
			return false;
		}
		if (!faBaoActor._0024wjC())
		{
			_1 = 13003;
			return false;
		}
		if (!faBaoActor._0024JKd(_1, out var _2, out _1))
		{
			return false;
		}
		if (_2.PreCondInfoList.Count > 0 && !_0024rnD(faBaoActor, _2.PreCondInfoList, out _1))
		{
			return false;
		}
		if (_2 != null && _2.UnlockNeedItems.Count > 0 && !m_compBagBase._0024ucD(_2.UnlockNeedItems))
		{
			_1 = 13014;
			return false;
		}
		return true;
	}

	protected bool _0024lRB(IFaBaoActor _1, int _1, out int _1)
	{
		_1 = 0;
		int num = _1._0024cKd();
		if (!_1._0024kKd(_1, out var _2, out _1))
		{
			return false;
		}
		FaBaoSoulSlotInfo faBaoSoulSlotInfo = _1._0024ZjC(_1, out var _);
		if (_2 != null && _2.UnlockNeedItems.Count > 0)
		{
			string text = $"D0039 magicid:{_1._0024vjC()} causeid:1 holeid:{_1} holelevel:{faBaoSoulSlotInfo.PointLevel}";
			m_compBagBase._0024rcD(_2.UnlockNeedItems, GameFunctionType.GameFunctionType_FaBao, text);
		}
		int num2 = _1._0024cKd();
		m_operateLog.OutputFaBaoJieqiOperateLog(_1._0024vjC(), 1, _1, 0, faBaoSoulSlotInfo.PointLevel, num - num2, (_2 == null) ? new List<ItemInfo>() : _2.UnlockNeedItems);
		return true;
	}

	public bool _0024JnD(int _1, int _1, int _1, out int _1)
	{
		_1 = 0;
		IFaBaoActor faBaoActor = _0024GnD(_1);
		if (faBaoActor == null)
		{
			_1 = 13000;
			return false;
		}
		if (!faBaoActor._0024wjC())
		{
			_1 = 13003;
			return false;
		}
		FaBaoLinbaoHandBookInfo faBaoLinbaoHandBookInfo = null;
		if (_1 > 0)
		{
			faBaoLinbaoHandBookInfo = m_dcFaBao._0024fRe(_1);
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
			ConfigDataFaBaoSoulSlotInfo soulSlotInfoById = faBaoActor._0024AKd().GetSoulSlotInfoById(_1);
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
		if (!faBaoActor._0024KKd(_1, faBaoLinbaoHandBookInfo, out _1))
		{
			return false;
		}
		return true;
	}

	protected bool _0024LRB(IFaBaoActor _1, int _1, int _1, out int _1)
	{
		_1 = 0;
		FaBaoLinbaoHandBookInfo faBaoLinbaoHandBookInfo = m_dcFaBao._0024fRe(_1);
		if (!_1._0024lKd(_1, faBaoLinbaoHandBookInfo, out var _2, out _1))
		{
			return false;
		}
		m_dcFaBao._0024GRe(_1, _1._0024vjC());
		if (_2 > 0)
		{
			m_dcFaBao._0024GRe(_2, 0);
		}
		FaBaoSoulSlotInfo faBaoSoulSlotInfo = _1._0024ZjC(_1, out var _);
		if (_1 > 0)
		{
			m_operateLog.OutputFaBaoJieqiOperateLog(_1._0024vjC(), 2, _1, faBaoLinbaoHandBookInfo.LinbaoId, faBaoSoulSlotInfo.PointLevel, 0, new List<ItemInfo>());
		}
		else
		{
			FaBaoLinbaoHandBookInfo faBaoLinbaoHandBookInfo2 = m_dcFaBao._0024fRe(_2);
			m_operateLog.OutputFaBaoJieqiOperateLog(_1._0024vjC(), 3, _1, faBaoLinbaoHandBookInfo2?.LinbaoId ?? 0, faBaoSoulSlotInfo.PointLevel, 0, new List<ItemInfo>());
		}
		return true;
	}

	public int _0024knD()
	{
		int configDataFaBaoLinbaoPerExtractNum = ConfigDataLoader.Instance.GetConfigDataFaBaoLinbaoPerExtractNum();
		int configDataFaBaoLinbaoExtractMaxCount = ConfigDataLoader.Instance.GetConfigDataFaBaoLinbaoExtractMaxCount();
		ConfigDataItemInfo configDataFabaoLinbaoDecomposeItem = ConfigDataLoader.Instance.GetConfigDataFabaoLinbaoDecomposeItem();
		BagItem bagItem = m_compBagBase._0024KcD<BagItem>(configDataFabaoLinbaoDecomposeItem.ItemType, configDataFabaoLinbaoDecomposeItem.ID);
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

	public bool _0024KnD(int _1)
	{
		if (!_0024FnD(out var _))
		{
			return false;
		}
		IStaticActor staticActor = m_compCharacterBase._0024ahD(_1);
		if (staticActor == null)
		{
			return false;
		}
		if (!staticActor._0024pGd())
		{
			return false;
		}
		if (staticActor._0024fid().EnhanceLevel < ConfigDataLoader.Instance.GetConfigDataFaBaoEnchantDivineWeaponLevel())
		{
			return false;
		}
		return true;
	}

	public bool _0024lnD(int _1, int _1, int _1, out int _1)
	{
		_1 = 0;
		IFaBaoActor faBaoActor = _0024GnD(_1);
		if (faBaoActor == null)
		{
			_1 = 13000;
			return false;
		}
		if (!faBaoActor._0024wjC())
		{
			_1 = 13003;
			return false;
		}
		if (_1 > 0)
		{
			IStaticActor staticActor = m_compCharacterBase._0024ahD(_1);
			if (staticActor == null)
			{
				_1 = 4145;
				return false;
			}
			if (!_0024KnD(_1))
			{
				_1 = 13036;
				return false;
			}
			CareerType item = staticActor._0024ibC();
			if (!faBaoActor._0024AKd().CareerTypes.Contains(item))
			{
				_1 = 3222;
				return false;
			}
		}
		if (!faBaoActor._0024EKd(_1, _1, out _1))
		{
			return false;
		}
		return true;
	}

	protected bool _0024mRB(IFaBaoActor _1, int _1, int _1, out int _1)
	{
		_1 = 0;
		int num = _1._0024eKd(_1);
		if (!_1._0024fKd(_1, _1, out _1))
		{
			return false;
		}
		if (num > 0)
		{
			IStaticActor staticActor = m_compCharacterBase._0024ahD(num);
			if (staticActor != null)
			{
				staticActor._0024zHd(null);
				m_operateLog.OutputFaBaoLianFaOperateLog(_1._0024vjC(), 0, _1, num, _1._0024gKd());
			}
		}
		if (_1 > 0)
		{
			IStaticActor staticActor2 = m_compCharacterBase._0024ahD(_1);
			if (staticActor2 != null)
			{
				ConfigDataFaBaoLevelInfo levelInfo = _1._0024AKd().GetLevelInfo(_1._0024VjC());
				WeaponOutSideEnhanceInfo weaponOutSideEnhanceInfo = WeaponOutSideEnhanceInfo.BuildFromFaBao(_1._0024vjC(), _1._0024VjC(), _1);
				weaponOutSideEnhanceInfo.BufIds.AddRange(levelInfo.EnchantBufIds);
				staticActor2._0024zHd(weaponOutSideEnhanceInfo);
				m_operateLog.OutputFaBaoLianFaOperateLog(_1._0024vjC(), 1, _1, num, _1._0024gKd());
			}
		}
		return true;
	}

	public IEnumerable<FaBaoLinbaoHandBookInfo> _0024LnD()
	{
		return m_dcFaBao._0024ERe();
	}

	public IEnumerable<FaBaoLinbaoHandBookInfo> _0024mnD(FaBaoLinbaoType _1)
	{
		List<FaBaoLinbaoHandBookInfo> list = new List<FaBaoLinbaoHandBookInfo>();
		list.AddRange(m_dcFaBao._0024ERe());
		return list.FindAll((FaBaoLinbaoHandBookInfo faBaoLinbaoHandBookInfo) => faBaoLinbaoHandBookInfo.ConfHandBookInfo.LinbaoType == _1);
	}

	public IFaBaoActor _0024MnD(int _1)
	{
		foreach (IFaBaoActor value in m_fabaoId2Actors.Values)
		{
			if (value._0024FKd().Contains(_1))
			{
				return value;
			}
		}
		return null;
	}

	public Dictionary<int, IFaBaoActor> _0024nnD()
	{
		Dictionary<int, IFaBaoActor> dictionary = new Dictionary<int, IFaBaoActor>();
		foreach (IFaBaoActor value in m_fabaoId2Actors.Values)
		{
			foreach (int item in value._0024FKd())
			{
				dictionary.Add(item, value);
			}
		}
		return dictionary;
	}

	public bool _0024NnD(int _1)
	{
		ConfigDataFaBaoCarry configDataFaBaoCarry = m_dcFaBao._0024hRe();
		if (configDataFaBaoCarry == null)
		{
			return false;
		}
		return _0024MRB(configDataFaBaoCarry, _1);
	}

	public int _0024onD(int _1)
	{
		return m_dcFaBao._0024iRe(_1);
	}

	private bool _0024MRB(ConfigDataFaBaoCarry _1, int _1)
	{
		ConfigDataFaBaoCarryInfo slotInfoOfCarry = _1.GetSlotInfoOfCarry(_1);
		if (slotInfoOfCarry == null)
		{
			return false;
		}
		if (slotInfoOfCarry.SlotConditions > 0 && !_0024MRB(_1, slotInfoOfCarry.SlotConditions))
		{
			return false;
		}
		if (Enumerable.Count(slotInfoOfCarry.UnlockCondInfoList) > 0 && !_0024rnD(null, slotInfoOfCarry.UnlockCondInfoList, out var _))
		{
			return false;
		}
		return true;
	}

	protected bool _0024nRB(int _1, int _1, out int _1)
	{
		_1 = 0;
		if (_1 > 0 && _0024GnD(_1) == null)
		{
			_1 = 13000;
			return false;
		}
		ConfigDataFaBaoCarry configDataFaBaoCarry = m_dcFaBao._0024hRe();
		if (configDataFaBaoCarry == null)
		{
			_1 = 13040;
			return false;
		}
		foreach (ConfigDataFaBaoCarryInfo carrySlot in configDataFaBaoCarry.CarrySlots)
		{
			int num = m_dcFaBao._0024iRe(carrySlot.SlotId);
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
		m_dcFaBao._0024IRe(_1, _1);
		return true;
	}

	protected void _0024NRB()
	{
		ConfigDataFaBaoCarry configDataFaBaoCarry = m_dcFaBao._0024hRe();
		if (configDataFaBaoCarry == null)
		{
			return;
		}
		ConfigDataFaBaoCarryProcessInfo processOfCarryId = ConfigDataFaBaoCarryProcessInfo.GetProcessOfCarryId(configDataFaBaoCarry.CarryId);
		if (processOfCarryId == null)
		{
			_0024MPB("[FaBao] ConfigDataFaBaoCarryProcessInfo.GetProcessOfCarryId:{0} is null", configDataFaBaoCarry.CarryId);
			return;
		}
		int num = 100;
		ConfigDataFaBaoCarryProcessInfo configDataFaBaoCarryProcessInfo = processOfCarryId.NextProcess();
		int ;
		while (configDataFaBaoCarryProcessInfo != null && num > 0 && m_compConditionBase._0024kkD(configDataFaBaoCarryProcessInfo.UnlockConds, out ))
		{
			_0024CRd(configDataFaBaoCarryProcessInfo.CarryInfo);
			configDataFaBaoCarryProcessInfo = configDataFaBaoCarryProcessInfo.NextProcess();
			num--;
		}
	}

	protected virtual void _0024CRd(ConfigDataFaBaoCarry _1)
	{
		_0024lPB("[FaBao] UpgradeCarry:{0}", _1.CarryId);
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (ConfigDataFaBaoCarryInfo carrySlot in m_dcFaBao._0024hRe().CarrySlots)
		{
			int value = m_dcFaBao._0024iRe(carrySlot.SlotId);
			dictionary.set_Item(carrySlot.SlotId, value);
		}
		m_dcFaBao._0024HRe(_1);
		foreach (KeyValuePair<int, int> item in dictionary)
		{
			if (item.Value > 0 && !_0024NnD(item.Key))
			{
				m_dcFaBao._0024IRe(item.Key, 0);
				_0024lPB("[FaBao] UpgradeCarry:{0} fabaoId:{1} be unequiped", _1.CarryId, item.Value);
			}
		}
		_0024Jib._0024AnD(new GameEventDefault(GameEventIdDefine.FaBaoCarryUpgrage, _1.CarryId));
	}

	public bool _0024OnD(int _1)
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1);
		if (configDataBattleSceneInfo == null)
		{
			return false;
		}
		int _2 = 0;
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_FaBao, out _2))
		{
			return false;
		}
		if (configDataBattleSceneInfo.IsFaBaoSkillOpen)
		{
			return true;
		}
		if (_0024oRB(_1))
		{
			return true;
		}
		foreach (ILBOperationalActivityBase item in m_compOperationalActivityBase._0024CTD(OperationalActivityType.OperationalActivityType_FaBao, ActivtyOpenLimitFlag.InOperation))
		{
			if (_0024ORB(item, _1))
			{
				return true;
			}
		}
		if (_0024qRB(_0024pnD(), _1))
		{
			return true;
		}
		if (_0024PnD(_1, out var _))
		{
			return true;
		}
		return false;
	}

	private bool _0024oRB(int _1)
	{
		Dictionary<int, ConfigDataFaBaoGlobalActivityConditionInfo> allConfigDataFaBaoGlobalActivityConditionInfo = ConfigDataLoader.Instance.GetAllConfigDataFaBaoGlobalActivityConditionInfo();
		if (allConfigDataFaBaoGlobalActivityConditionInfo == null || Enumerable.Count(allConfigDataFaBaoGlobalActivityConditionInfo) == 0)
		{
			return false;
		}
		BattleType battleType = m_compBattleBase._0024gfd();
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
		return _0024pRB(configDataBattleTypeFaBaoActivityModeTypeInfo.ActivityMode, list, _1, battleType);
	}

	private bool _0024ORB(ILBOperationalActivityBase _1, int _1)
	{
		BattleType battleType = m_compBattleBase._0024gfd();
		ConfigDataBattleTypeFaBaoActivityModeTypeInfo configDataBattleTypeFaBaoActivityModeTypeInfo = ConfigDataLoader.Instance.GetConfigDataBattleTypeFaBaoActivityModeTypeInfo((int)battleType);
		if (configDataBattleTypeFaBaoActivityModeTypeInfo == null)
		{
			return false;
		}
		List<ConfigDataFaBaoActivityConditionInfo> list = _0024PRB(_1._0024dCe(), configDataBattleTypeFaBaoActivityModeTypeInfo.ActivityMode);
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
		return _0024pRB(configDataBattleTypeFaBaoActivityModeTypeInfo.ActivityMode, list2, _1, battleType);
	}

	private bool _0024pRB(FaBaoActivityModeType _1, List<FaBaoActivityConditionParamInfo> _1, int _1, BattleType _1)
	{
		switch (_1)
		{
		case FaBaoActivityModeType.FaBaoActivityModeType_WorldMapChapter:
		{
			int num4 = m_compBattleBase._0024Gfd(1);
			ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(num4);
			if (configDataWayPointEventInfo == null || configDataWayPointEventInfo.BattleSceneId != _1)
			{
				return false;
			}
			if (_1.Count == 0)
			{
				return true;
			}
			int num5 = m_compBattleBase._0024Gfd(0);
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
			int num9 = m_compBattleBase._0024Gfd(0);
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
			int num14 = m_compBattleBase._0024Gfd(0);
			ConfigDataSpiritLightLevelInfo configDataSpiritLightLevelInfo = ConfigDataLoader.Instance.GetConfigDataSpiritLightLevelInfo(num14);
			if (configDataSpiritLightLevelInfo == null || configDataSpiritLightLevelInfo.BattleSceneId != _1)
			{
				return false;
			}
			return true;
		}
		case FaBaoActivityModeType.FaBaoActivityModeType_ArrestWarrant:
		{
			int num3 = m_compBattleBase._0024Gfd(0);
			ConfigDataArrestWarrantLevelInfo configDataArrestWarrantLevelInfo = ConfigDataLoader.Instance.GetConfigDataArrestWarrantLevelInfo(num3);
			if (configDataArrestWarrantLevelInfo == null || configDataArrestWarrantLevelInfo.BattleSceneId != _1)
			{
				return false;
			}
			return true;
		}
		case FaBaoActivityModeType.FaBaoActivityModeType_CreateLife:
		{
			int num13 = m_compBattleBase._0024Gfd(0);
			ConfigDataCreateLifeLevelInfo configDataCreateLifeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCreateLifeLevelInfo(num13);
			if (configDataCreateLifeLevelInfo == null || configDataCreateLifeLevelInfo.BattleSceneId != _1)
			{
				return false;
			}
			return true;
		}
		case FaBaoActivityModeType.FaBaoActivityModeType_ExpInstance:
		{
			int num2 = m_compBattleBase._0024Gfd(0);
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
			int num10 = m_compBattleBase._0024Gfd(1);
			ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruTowerLevelInfo(num10);
			if (configDataJiuruTowerLevelInfo == null)
			{
				return false;
			}
			int num11 = configDataJiuruTowerLevelInfo.BattleSceneId;
			int num12 = m_compBattleBase._0024Gfd(2);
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
			int num6 = m_compBattleBase._0024Gfd(0);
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
			int num8 = m_compBattleBase._0024Gfd(0);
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
			int num7 = m_compBattleBase._0024Gfd(0);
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
				if (m_compOldRegionBase._0024hce(item7, out var _) && ConfigDataLoader.Instance.GetConfigDataOldRegionCopyInfo(item7).TypeParam == configDataBuddhaLevelGroupInfo.BuddhaId)
				{
					return true;
				}
			}
			return false;
		}
		case FaBaoActivityModeType.FaBaoActivityModeType_CliqueChallengeNormal:
		case FaBaoActivityModeType.FaBaoActivityModeType_CliqueChallengeChallenge:
		{
			int num = m_compBattleBase._0024Gfd(1);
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

	private List<ConfigDataFaBaoActivityConditionInfo> _0024PRB(int _1, FaBaoActivityModeType _1)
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

	private bool _0024qRB(IEnumerable<FaBaoModeLimitOpenInfo> _1, int _1)
	{
		BattleType battleType = m_compBattleBase._0024gfd();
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
		return _0024pRB(configDataBattleTypeFaBaoActivityModeTypeInfo.ActivityMode, list, _1, battleType);
	}

	public IEnumerable<FaBaoModeLimitOpenInfo> _0024pnD()
	{
		List<FaBaoModeLimitOpenInfo> list = new List<FaBaoModeLimitOpenInfo>();
		List<FaBaoActivityModeType> list2 = new List<FaBaoActivityModeType>();
		DateTime dateTime = _0024kib._0024Jpd();
		foreach (FaBaoModeLimitOpenInfo item in m_dcFaBao._0024jRe())
		{
			if (item._0024Zhb(dateTime))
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
			m_dcFaBao._0024KRe(item2);
		}
		return list;
	}

	public bool _0024PnD(int _1, out int _1)
	{
		_1 = 0;
		if (ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(_1) == null)
		{
			return false;
		}
		IEnumerable<ILBOperationalActivityBase> enumerable = m_compOperationalActivityBase._0024CTD(OperationalActivityType.OperationalActivityType_FaBaoAttachEnergy, ActivtyOpenLimitFlag.InOperation);
		if (enumerable != null)
		{
			foreach (ILBOperationalActivityBase item in enumerable)
			{
				if (_0024rRB(item, _1, out _1))
				{
					return true;
				}
			}
		}
		return false;
	}

	protected List<ConfigDataFaBaoAttachEnergyActivityInfo> _0024QRB(int _1, FaBaoActivityModeType _1, DateTime _1)
	{
		List<ConfigDataFaBaoAttachEnergyActivityInfo> list = new List<ConfigDataFaBaoAttachEnergyActivityInfo>();
		DateTime dateTime = _0024kib._0024Jpd();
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

	private bool _0024rRB(ILBOperationalActivityBase _1, int _1, out int _1)
	{
		_1 = 0;
		BattleType battleType = m_compBattleBase._0024gfd();
		ConfigDataBattleTypeFaBaoActivityModeTypeInfo configDataBattleTypeFaBaoActivityModeTypeInfo = ConfigDataLoader.Instance.GetConfigDataBattleTypeFaBaoActivityModeTypeInfo((int)battleType);
		if (configDataBattleTypeFaBaoActivityModeTypeInfo == null)
		{
			return false;
		}
		List<ConfigDataFaBaoAttachEnergyActivityInfo> list = _0024QRB(_1._0024dCe(), configDataBattleTypeFaBaoActivityModeTypeInfo.ActivityMode, _1._0024FCe());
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
			if (_0024pRB(configDataBattleTypeFaBaoActivityModeTypeInfo.ActivityMode, list2, _1, battleType))
			{
				_1 = item.AttachEnergyId;
				return true;
			}
		}
		return false;
	}

	public bool _0024qnD(Dictionary<int, int> _1, out int _1)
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
			if (!m_compBagBase._0024ycD(configDataItemInfo.ItemType, configDataItemInfo.ID, item.Value))
			{
				_1 = 3002;
				return false;
			}
		}
		return true;
	}

	protected void _0024RRB(Dictionary<int, int> _1, out int _1)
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
					m_compBagBase._0024ocD(configDataItemInfo.ItemType, configDataItemInfo.ID, item.Value, GameFunctionType.GameFunctionType_FaBaoLinbaoFragmentExchange);
				}
			}
		}
	}

	public bool _0024QnD(IFaBaoActor _1, FaBaoCondInfo _1, out int _1)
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
				IFaBaoActor faBaoActor = _0024GnD(_1.P1);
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
				int num2 = item._0024VjC();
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
			if (_1 == null || !_1._0024wjC())
			{
				return false;
			}
			if (!_1._0024YjC(_1.P1))
			{
				return false;
			}
			break;
		case FaBaoConditionType.FaBaoConditionType_SoulPointSlotReachLevel:
		{
			if (_1 == null || !_1._0024wjC())
			{
				return false;
			}
			FaBaoSoulSlotInfo faBaoSoulSlotInfo = _1._0024ZjC(_1.P1, out var _2);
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
			if (!m_compCliqueChallengeBase._0024wjD().IsLevelAlreayFirstPass(_1.P1))
			{
				return false;
			}
			break;
		case FaBaoConditionType.FaBaoConditionType_PlayerLevel:
			if (_0024kib._0024VdD() < _1.P1)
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

	public bool _0024rnD(IFaBaoActor _1, List<FaBaoCondInfo> _1, out int _1)
	{
		_1 = 0;
		if (_1 == null || _1.Count == 0)
		{
			return true;
		}
		foreach (FaBaoCondInfo item in _1)
		{
			if (!_0024QnD(_1, item, out _1))
			{
				return false;
			}
		}
		return true;
	}

	public FaBaoLinbaoHandBookInfo _0024RnD(int _1)
	{
		return m_dcFaBao._0024fRe(_1);
	}

	public void _0024snD(int _1)
	{
		IFaBaoActor faBaoActor = _0024GnD(_1);
		if (faBaoActor != null && !faBaoActor._0024wjC())
		{
			faBaoActor._0024BKd();
		}
	}

	public void _0024SnD(int _1, int _1)
	{
		_0024GnD(_1)?._0024GKd(_1);
	}

	public void _0024tnD(int _1)
	{
		IFaBaoActor faBaoActor = _0024GnD(_1);
		if (faBaoActor != null)
		{
			_0024kRB(faBaoActor, out var _);
		}
	}

	public void _0024TnD()
	{
		foreach (KeyValuePair<int, IFaBaoActor> fabaoId2Actor in m_fabaoId2Actors)
		{
			IFaBaoActor value = fabaoId2Actor.Value;
			_0024snD(value._0024vjC());
			ConfigDataFaBaoInfo configDataFaBaoInfo = value._0024AKd();
			while (value._0024VjC() < configDataFaBaoInfo.GetLevelMax())
			{
				_0024tnD(value._0024vjC());
			}
		}
	}

	public void _0024unD(int _1, int _1)
	{
		_0024GnD(_1)?._0024jKd(_1, out var _, out var _);
	}

	public void _0024UnD(int _1, int _1)
	{
		_0024GnD(_1)?._0024kKd(_1, out var _, out var _);
	}

	public void _0024vnD(int _1, int _1, int _1)
	{
		FaBaoLinbaoHandBookInfo faBaoLinbaoHandBookInfo = m_dcFaBao._0024fRe(_1);
		IFaBaoActor faBaoActor = _0024GnD(_1);
		if (faBaoLinbaoHandBookInfo != null && faBaoActor != null)
		{
			_0024LRB(faBaoActor, _1, _1, out var _);
		}
	}

	public void _0024VnD(int _1, int _1, int _1)
	{
		IFaBaoActor faBaoActor = _0024GnD(_1);
		if (faBaoActor != null)
		{
			_0024mRB(faBaoActor, _1, _1, out var _);
		}
	}

	public virtual void _0024eRd(int _1, int _1)
	{
		_0024nRB(_1, _1, out var _);
	}

	public void _0024wnD()
	{
		m_dcFaBao._0024lRe();
	}

	public void _0024WnD(List<int> _1, ref List<int> _1)
	{
		bool flag = false;
		foreach (int item in _1)
		{
			IFaBaoActor faBaoActor = _0024GnD(item);
			if (faBaoActor == null)
			{
				continue;
			}
			foreach (FaBaoSoulSlotInfo value in faBaoActor._0024WKd().SoulSlotInfos.Values)
			{
				if (value.Unlock && faBaoActor._0024aJC(value.SlotId, out var _2) && !_1.Contains(_2))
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

	public bool _0024xnD(int _1, out int _1)
	{
		_1 = 0;
		IFaBaoActor faBaoActor = _0024GnD(_1);
		if (faBaoActor == null)
		{
			return false;
		}
		if (faBaoActor._0024wjC())
		{
			_1 = faBaoActor._0024VjC();
		}
		return true;
	}

	public bool _0024XnD(int _1, int _1)
	{
		int num = 0;
		foreach (FaBaoInfo item in m_dcFaBao._0024eRe())
		{
			if (item.Level >= _1)
			{
				num++;
			}
		}
		return num >= _1;
	}

	public ConfigDataFaBaoCarry _0024ynD()
	{
		return m_dcFaBao._0024hRe();
	}

	public void _0024YnD(int _1, int _1)
	{
		FaBaoInfo faBaoInfo = m_dcFaBao._0024cRe(_1);
		if (faBaoInfo != null)
		{
			faBaoInfo.Points += _1;
			m_dcFaBao._0024dRe(faBaoInfo);
		}
	}

	public void _0024znD(int _1, int _1)
	{
		ConfigDataFaBaoLinbaoInfo configDataFaBaoLinbaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoLinbaoInfo(_1);
		if (configDataFaBaoLinbaoInfo != null)
		{
			BagItem bagItem = new BagItem(configDataFaBaoLinbaoInfo.ItemInfo.ItemType, configDataFaBaoLinbaoInfo.ID, _1);
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			if (_0024sRB(bagItem, dictionary) && dictionary.Count > 0)
			{
				_0024SRB(dictionary, out var _);
			}
		}
	}

	protected bool _0024sRB(BagItem _1, Dictionary<int, int> _1)
	{
		if (_1 == null || _1.m_type != ItemType.ItemType_FabaoLinbao || _1.m_count <= 0)
		{
			return false;
		}
		ConfigDataFaBaoLinbaoInfo configDataFaBaoLinbaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoLinbaoInfo(_1.m_itemId);
		if (configDataFaBaoLinbaoInfo == null || configDataFaBaoLinbaoInfo.HandBook == null)
		{
			_0024MPB("[fabao] linbaoId:{0} 不存在 或者 没有配置对应的图鉴", _1.m_itemId);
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
		FaBaoLinbaoHandBookInfo faBaoLinbaoHandBookInfo = m_dcFaBao._0024fRe(configDataFaBaoLinbaoInfo.LinbaoHandbookId);
		if (faBaoLinbaoHandBookInfo == null)
		{
			m_dcFaBao._0024FRe(configDataFaBaoLinbaoInfo.LinbaoHandbookId, configDataFaBaoLinbaoInfo.ID);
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
					_0024MPB("[fabao] linbaoId:{0} 不存在 容错处理直接替换", faBaoLinbaoHandBookInfo.LinbaoId);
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
				m_dcFaBao._0024gRe(faBaoLinbaoHandBookInfo.LinbaoHandBookId, configDataFaBaoLinbaoInfo.ID);
				if (faBaoLinbaoHandBookInfo.FaBaoId > 0)
				{
					IFaBaoActor faBaoActor = _0024GnD(faBaoLinbaoHandBookInfo.FaBaoId);
					int _2;
					if (faBaoActor == null)
					{
						_0024MPB("[fabao] fabaoActor:{0} 法宝对象不存在", faBaoLinbaoHandBookInfo.FaBaoId);
					}
					else if (!faBaoActor._0024LKd(configDataFaBaoLinbaoInfo.LinbaoHandbookId, configDataFaBaoLinbaoInfo.ID, out _2))
					{
						_0024MPB("[fabao] fabaoActor:{0} FaBaoSoulSlotLinbaoLevelUp newLinbaoId:{1} 灵宝升级失败", faBaoLinbaoHandBookInfo.FaBaoId, num3);
					}
					else
					{
						_0024lPB("[fabao] handBook:{0} 升级灵宝 linbaoId:{1} ", configDataFaBaoLinbaoInfo.LinbaoHandbookId, configDataFaBaoLinbaoInfo.ID);
					}
				}
			}
		}
		return true;
	}

	protected void _0024SRB(Dictionary<int, int> _1, out int _1)
	{
		_1 = 0;
		ConfigDataItemInfo configDataFabaoLinbaoDecomposeItem = ConfigDataLoader.Instance.GetConfigDataFabaoLinbaoDecomposeItem();
		if (configDataFabaoLinbaoDecomposeItem == null)
		{
			_0024MPB("[fabao] 没有配置分解的材料");
			return;
		}
		foreach (KeyValuePair<int, int> item in _1)
		{
			ConfigDataFaBaoLinbaoInfo configDataFaBaoLinbaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoLinbaoInfo(item.Key);
			if (configDataFaBaoLinbaoInfo != null)
			{
				int num = item.Value * configDataFaBaoLinbaoInfo.DecomposeNum;
				string text = $"D0040 decompose LinbaoId:{configDataFaBaoLinbaoInfo.ID}";
				m_compBagBase._0024NcD(configDataFabaoLinbaoDecomposeItem.ItemType, configDataFabaoLinbaoDecomposeItem.ID, num, GameFunctionType.GameFunctionType_FaBao, text);
				_0024lPB("[fabao] handBook:{0} linbaoId:{1} count:{2} 被分解, 获得材料 count:{3}", configDataFaBaoLinbaoInfo.HandBook.ID, configDataFaBaoLinbaoInfo.ID, item.Value, num);
				_1 += num;
			}
		}
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024chb()._0024Dhb(GetSupportEventIds());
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
				_0024tRB(gameEventDefault.m_p1);
			}
			break;
		case GameEventIdDefine.FaBaoLevelUp:
			_0024NRB();
			break;
		}
	}

	private void _0024tRB(int _1)
	{
		ConfigDataFaBaoLimitOpenInfo openLimitOfPlayerLevel = ConfigDataFaBaoLimitOpenInfo.GetOpenLimitOfPlayerLevel(_1);
		if (openLimitOfPlayerLevel != null)
		{
			_0024TRB(openLimitOfPlayerLevel);
		}
	}

	private void _0024TRB(ConfigDataFaBaoLimitOpenInfo _1)
	{
		DateTime dateTime = _0024kib._0024Jpd();
		DateTime dateTime2 = dateTime.AddHours(_1.OpenHours);
		foreach (ConfigDataFaBaoLimitModeInfo limitMode in _1.LimitModes)
		{
			FaBaoModeLimitOpenInfo faBaoModeLimitOpenInfo = new FaBaoModeLimitOpenInfo(limitMode.ID, dateTime, dateTime2, _1.ID);
			m_dcFaBao._0024JRe(faBaoModeLimitOpenInfo);
			_0024lPB("[FaBao] add LimitOpenInfo:{0} FaBaoActivityModeType:{1} enddate:{2} sourcefrom:{3}", limitMode.ID, faBaoModeLimitOpenInfo.ModeType, dateTime2, _1.ID);
		}
	}

	private void _0024ZnD(string _1, params object[] _1)
	{
		_0024lPB(_1, _1);
	}

	void IFaBaoActorEnv._0024kld(string _1, params object[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ZnD
		this._0024ZnD(_1, _1);
	}

	private void _0024aND(string _1, params object[] _1)
	{
		_0024mPB(_1, _1);
	}

	void IFaBaoActorEnv._0024Kld(string _1, params object[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $aND
		this._0024aND(_1, _1);
	}

	private void _0024AND(string _1, params object[] _1)
	{
		_0024MPB(_1, _1);
	}

	void IFaBaoActorEnv._0024lld(string _1, params object[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $AND
		this._0024AND(_1, _1);
	}
}
