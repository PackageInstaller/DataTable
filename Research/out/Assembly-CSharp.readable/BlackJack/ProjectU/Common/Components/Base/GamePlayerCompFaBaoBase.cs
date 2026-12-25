using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Common.Components.Base;

public class GamePlayerCompFaBaoBase(IGamePlayerCompOwner p1) : GamePlayerCompBase(p1), IGamePlayerCompFaBaoBase, IGamePlayerComp, IGamePlayerFaBaoBase, IGamePlayerFaBaoConditionBase, IGameEventPipeListener, IFaBaoActorEnv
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

	private IGamePlayerCompEventPipeBase _0024hKb;

	private IGamePlayerCompBasicCtxBase _0024HKb;

	protected IGamePlayerCompConditionBase m_compConditionBase;

	protected IOperateLog m_operateLog;

	[CompilerGenerated]
	private Action _0024iKb;

	public event Action EventOnFaBaoCompInitEnd
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024iKb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024iKb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024iKb;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024iKb, value2, action2);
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
		m_dcFaBao = _0024NrB()._0024gRd();
		m_compBagBase = _0024NrB()._0024aQD<IGamePlayerCompBagBase>("Bag");
		m_compCharacterBase = _0024NrB()._0024aQD<IGamePlayerCompCharacterBase>("Character");
		m_compFuncOpenBase = _0024NrB()._0024aQD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compCliqueChallengeBase = _0024NrB()._0024aQD<IGamePlayerCompCliqueChallengeBase>("CliqueChallenge");
		m_compBattleBase = _0024NrB()._0024aQD<IGamePlayerCompBattleBase>("Battle");
		m_compOperationalActivityBase = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compOldRegionBase = _0024NrB()._0024aQD<IGamePlayerCompOldRegionBase>("OldRegion");
		_0024hKb = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		_0024HKb = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compConditionBase = _0024NrB()._0024aQD<IGamePlayerCompConditionBase>("Condition");
		m_operateLog = _0024NrB()._0024bQD().GetOperateLog();
		_0024hKb._0024RtD(this);
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		return true;
	}

	public override bool _0024Mwd()
	{
		if (!base._0024Mwd())
		{
			return false;
		}
		_0024LtB();
		if (_0024iKb != null)
		{
			_0024iKb();
		}
		return true;
	}

	protected void _0024LtB()
	{
		m_fabaoId2Actors.Clear();
		List<int> list = new List<int>();
		foreach (FaBaoInfo item in m_dcFaBao._0024nze())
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
				IFaBaoActor faBaoActor = FaBaoActor._0024hsb(item, this, (FaBaoInfo p1) =>
				{
					if (p1 != null)
					{
						m_dcFaBao._0024mze(p1);
					}
				});
				m_fabaoId2Actors.Add(faBaoActor._0024qOC(), faBaoActor);
			}
		}
		foreach (int item2 in list)
		{
			bool flag = m_dcFaBao._0024Mze(item2);
			_0024qrB("[fabao] - 把不在配置中的法宝:{0} 从数据库中删除 result:{1}", item2, flag);
		}
	}

	private void _0024mtB(FaBaoInfo p1)
	{
		if (p1 != null)
		{
			m_dcFaBao._0024mze(p1);
		}
	}

	public bool _0024xtD(out int p1)
	{
		return m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_FaBaoLinBao2, out p1);
	}

	public bool _0024XtD(out int p1)
	{
		return m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_FaBaoEnchant2, out p1);
	}

	public IEnumerable<IFaBaoActor> _0024ytD()
	{
		List<IFaBaoActor> list = new List<IFaBaoActor>();
		foreach (KeyValuePair<int, ConfigDataFaBaoInfo> item in ConfigDataLoader.Instance.GetAllConfigDataFaBaoInfo())
		{
			if (item.Value.IsDevType())
			{
				IFaBaoActor faBaoActor = _0024YtD(item.Key);
				if (faBaoActor != null && faBaoActor._0024rOC())
				{
					list.Add(faBaoActor);
				}
			}
		}
		return list;
	}

	public IFaBaoActor _0024YtD(int p1)
	{
		IFaBaoActor value = null;
		if (!m_fabaoId2Actors.TryGetValue(p1, out value))
		{
			return null;
		}
		return value;
	}

	public bool _0024ztD(int p1, out int p2)
	{
		p2 = 0;
		IFaBaoActor faBaoActor = _0024YtD(p1);
		if (faBaoActor == null)
		{
			p2 = 13000;
			return false;
		}
		if (faBaoActor._0024rOC())
		{
			p2 = 13001;
			return false;
		}
		ConfigDataFaBaoInfo configDataFaBaoInfo = faBaoActor._0024Fqd();
		if (configDataFaBaoInfo.UnlockCondInfoList.Count > 0 && !_0024jTD(faBaoActor, configDataFaBaoInfo.UnlockCondInfoList, out p2))
		{
			return false;
		}
		if (configDataFaBaoInfo.UnlockNeedItems.Count > 0 && !m_compBagBase._0024UiD(configDataFaBaoInfo.UnlockNeedItems))
		{
			p2 = 13035;
			return false;
		}
		return true;
	}

	protected bool _0024MtB(IFaBaoActor p1, out int p2)
	{
		p2 = 0;
		int num = p1._0024hqd();
		if (!p1._0024Gqd())
		{
			p2 = 13002;
			return false;
		}
		ConfigDataFaBaoInfo configDataFaBaoInfo = p1._0024Fqd();
		if (configDataFaBaoInfo.UnlockNeedItems.Count > 0)
		{
			string p3 = $"D0037 magicid:{p1._0024qOC()} causeid:1 magiclevel:{p1._0024QOC()}";
			m_compBagBase._0024RiD(configDataFaBaoInfo.UnlockNeedItems, GameFunctionType.GameFunctionType_FaBao, p3);
		}
		int num2 = p1._0024hqd();
		m_operateLog.OutputFaBaoJuhuaOperateLog(p1._0024qOC(), 1, p1._0024QOC(), num2 - num, configDataFaBaoInfo.UnlockNeedItems);
		return true;
	}

	public bool _0024ZtD(int p1, int p2, out int p3)
	{
		p3 = 0;
		IFaBaoActor faBaoActor = _0024YtD(p1);
		if (faBaoActor == null)
		{
			p3 = 13000;
			return false;
		}
		if (!faBaoActor._0024rOC())
		{
			p3 = 13003;
			return false;
		}
		ConfigDataFaBaoForgeSlotInfo forgeSlotInfoById = faBaoActor._0024Fqd().GetLevelInfo(faBaoActor._0024QOC()).GetForgeSlotInfoById(p2);
		if (forgeSlotInfoById == null)
		{
			p3 = 13006;
			return false;
		}
		if (faBaoActor._0024ROC(p2))
		{
			p3 = 13005;
			return false;
		}
		if (!m_compBagBase._0024UiD(forgeSlotInfoById.ActiveNeedItems))
		{
			p3 = 13004;
			return false;
		}
		return true;
	}

	protected bool _0024ntB(IFaBaoActor p1, int p2, out int p3)
	{
		p3 = 0;
		if (!p1._0024Lqd(p2))
		{
			p3 = 13009;
			return false;
		}
		ConfigDataFaBaoForgeSlotInfo forgeSlotInfoById = p1._0024Fqd().GetLevelInfo(p1._0024QOC()).GetForgeSlotInfoById(p2);
		if (forgeSlotInfoById.ActiveNeedItems.Count > 0)
		{
			string p4 = $"D0037 magicid:{p1._0024qOC()} causeid:2 magiclevel:{p1._0024QOC()} slot:{p2}";
			m_compBagBase._0024RiD(forgeSlotInfoById.ActiveNeedItems, GameFunctionType.GameFunctionType_FaBao, p4);
		}
		m_operateLog.OutputFaBaoJuhuaOperateLog(p1._0024qOC(), 2, p1._0024QOC(), 0, forgeSlotInfoById.ActiveNeedItems);
		return true;
	}

	public bool _0024aTD(int p1, out int p2)
	{
		p2 = 0;
		IFaBaoActor faBaoActor = _0024YtD(p1);
		if (faBaoActor == null)
		{
			p2 = 13000;
			return false;
		}
		if (!faBaoActor._0024rOC())
		{
			p2 = 13003;
			return false;
		}
		if (!faBaoActor._0024mqd(out p2))
		{
			return false;
		}
		ConfigDataFaBaoLevelInfo levelInfo = faBaoActor._0024Fqd().GetLevelInfo(faBaoActor._0024QOC());
		if (!_0024jTD(faBaoActor, levelInfo.ForgeUnlockCondInfoList, out p2))
		{
			return false;
		}
		return true;
	}

	protected bool _0024NtB(IFaBaoActor p1, out int p2)
	{
		p2 = 0;
		int num = p1._0024hqd();
		if (!p1._0024Mqd(out p2))
		{
			return false;
		}
		int num2 = p1._0024qOC();
		foreach (int item in p1._0024Kqd())
		{
			IStaticActor staticActor = m_compCharacterBase._0024snD(item);
			if (staticActor == null)
			{
				continue;
			}
			WeaponOutSideEnhanceInfo weaponOutSideEnhanceInfo = staticActor._0024eNd();
			if (weaponOutSideEnhanceInfo != null && weaponOutSideEnhanceInfo.SourceExtInfo != null)
			{
				int value = 0;
				weaponOutSideEnhanceInfo.SourceExtInfo.TryGetValue(WeaponOutSideEnhanceExtKey.FaBaoEnhance_FaBaoId, out value);
				int value2 = 0;
				weaponOutSideEnhanceInfo.SourceExtInfo.TryGetValue(WeaponOutSideEnhanceExtKey.FaBaoEnhance_Level, out value2);
				int value3 = 0;
				weaponOutSideEnhanceInfo.SourceExtInfo.TryGetValue(WeaponOutSideEnhanceExtKey.FaBaoEnhance_EnhanceSlotId, out value3);
				if (value == num2 && value2 < p1._0024QOC())
				{
					ConfigDataFaBaoLevelInfo levelInfo = p1._0024Fqd().GetLevelInfo(p1._0024QOC());
					WeaponOutSideEnhanceInfo weaponOutSideEnhanceInfo2 = WeaponOutSideEnhanceInfo.BuildFromFaBao(num2, p1._0024QOC(), value3);
					weaponOutSideEnhanceInfo2.BufIds.AddRange(levelInfo.EnchantBufIds);
					staticActor._0024DNd(weaponOutSideEnhanceInfo2);
				}
			}
		}
		_0024hKb._0024StD(new GameEventDefault(GameEventIdDefine.FaBaoLevelUp, num2, p1._0024QOC()));
		int num3 = p1._0024hqd();
		m_operateLog.OutputFaBaoJuhuaOperateLog(p1._0024qOC(), 3, p1._0024QOC(), num3 - num, new List<ItemInfo>());
		return true;
	}

	public bool _0024ATD(int p1, int p2, out int p3)
	{
		p3 = 0;
		IFaBaoActor faBaoActor = _0024YtD(p1);
		if (faBaoActor == null)
		{
			p3 = 13000;
			return false;
		}
		if (!faBaoActor._0024rOC())
		{
			p3 = 13003;
			return false;
		}
		if (!faBaoActor._0024Nqd(p2, out var p4, out p3))
		{
			return false;
		}
		if (p4.PreCondInfoList.Count > 0 && !_0024jTD(faBaoActor, p4.PreCondInfoList, out p3))
		{
			return false;
		}
		if (p4 != null && p4.UnlockNeedItems.Count > 0 && !m_compBagBase._0024UiD(p4.UnlockNeedItems))
		{
			p3 = 13013;
			return false;
		}
		return true;
	}

	protected bool _0024otB(IFaBaoActor p1, int p2, out int p3)
	{
		p3 = 0;
		int num = p1._0024hqd();
		if (!p1._0024oqd(p2, out var p4, out p3))
		{
			return false;
		}
		FaBaoSoulSlotInfo faBaoSoulSlotInfo = p1._0024UOC(p2, out var _);
		if (p4 != null && p4.UnlockNeedItems.Count > 0)
		{
			string p6 = $"D0039 magicid:{p1._0024qOC()} causeid:1 holeid:{p2} holelevel:{faBaoSoulSlotInfo.PointLevel}";
			m_compBagBase._0024RiD(p4.UnlockNeedItems, GameFunctionType.GameFunctionType_FaBao, p6);
		}
		int num2 = p1._0024hqd();
		m_operateLog.OutputFaBaoJieqiOperateLog(p1._0024qOC(), 1, p2, 0, faBaoSoulSlotInfo.PointLevel, num - num2, (p4 == null) ? new List<ItemInfo>() : p4.UnlockNeedItems);
		return true;
	}

	public bool _0024bTD(int p1, int p2, out int p3)
	{
		p3 = 0;
		IFaBaoActor faBaoActor = _0024YtD(p1);
		if (faBaoActor == null)
		{
			p3 = 13000;
			return false;
		}
		if (!faBaoActor._0024rOC())
		{
			p3 = 13003;
			return false;
		}
		if (!faBaoActor._0024Oqd(p2, out var p4, out p3))
		{
			return false;
		}
		if (p4.PreCondInfoList.Count > 0 && !_0024jTD(faBaoActor, p4.PreCondInfoList, out p3))
		{
			return false;
		}
		if (p4 != null && p4.UnlockNeedItems.Count > 0 && !m_compBagBase._0024UiD(p4.UnlockNeedItems))
		{
			p3 = 13014;
			return false;
		}
		return true;
	}

	protected bool _0024OtB(IFaBaoActor p1, int p2, out int p3)
	{
		p3 = 0;
		int num = p1._0024hqd();
		if (!p1._0024pqd(p2, out var p4, out p3))
		{
			return false;
		}
		FaBaoSoulSlotInfo faBaoSoulSlotInfo = p1._0024UOC(p2, out var _);
		if (p4 != null && p4.UnlockNeedItems.Count > 0)
		{
			string p6 = $"D0039 magicid:{p1._0024qOC()} causeid:1 holeid:{p2} holelevel:{faBaoSoulSlotInfo.PointLevel}";
			m_compBagBase._0024RiD(p4.UnlockNeedItems, GameFunctionType.GameFunctionType_FaBao, p6);
		}
		int num2 = p1._0024hqd();
		m_operateLog.OutputFaBaoJieqiOperateLog(p1._0024qOC(), 1, p2, 0, faBaoSoulSlotInfo.PointLevel, num - num2, (p4 == null) ? new List<ItemInfo>() : p4.UnlockNeedItems);
		return true;
	}

	public bool _0024BTD(int p1, int p2, int p3, out int p4)
	{
		p4 = 0;
		IFaBaoActor faBaoActor = _0024YtD(p1);
		if (faBaoActor == null)
		{
			p4 = 13000;
			return false;
		}
		if (!faBaoActor._0024rOC())
		{
			p4 = 13003;
			return false;
		}
		FaBaoLinbaoHandBookInfo faBaoLinbaoHandBookInfo = null;
		if (p3 > 0)
		{
			faBaoLinbaoHandBookInfo = m_dcFaBao._0024oze(p3);
			if (faBaoLinbaoHandBookInfo == null)
			{
				p4 = 13018;
				return false;
			}
			if (faBaoLinbaoHandBookInfo.FaBaoId > 0)
			{
				p4 = 13019;
				return false;
			}
			ConfigDataFaBaoSoulSlotInfo soulSlotInfoById = faBaoActor._0024Fqd().GetSoulSlotInfoById(p2);
			if (soulSlotInfoById == null || soulSlotInfoById.SlotType != FaBaoSoulType.FaBaoSoulType_Linbao)
			{
				p4 = 13012;
				return false;
			}
			ConfigDataFaBaoSoulSlotExtInfo linbaoSlotExtInfo = soulSlotInfoById.GetLinbaoSlotExtInfo();
			if (linbaoSlotExtInfo == null || (linbaoSlotExtInfo.LinbaoType.Count > 0 && !linbaoSlotExtInfo.LinbaoType.Contains(faBaoLinbaoHandBookInfo.ConfHandBookInfo.LinbaoType)))
			{
				p4 = 13024;
				return false;
			}
		}
		if (!faBaoActor._0024Pqd(p2, faBaoLinbaoHandBookInfo, out p4))
		{
			return false;
		}
		return true;
	}

	protected bool _0024ptB(IFaBaoActor p1, int p2, int p3, out int p4)
	{
		p4 = 0;
		FaBaoLinbaoHandBookInfo faBaoLinbaoHandBookInfo = m_dcFaBao._0024oze(p2);
		if (!p1._0024qqd(p3, faBaoLinbaoHandBookInfo, out var p5, out p4))
		{
			return false;
		}
		m_dcFaBao._0024Pze(p2, p1._0024qOC());
		if (p5 > 0)
		{
			m_dcFaBao._0024Pze(p5, 0);
		}
		FaBaoSoulSlotInfo faBaoSoulSlotInfo = p1._0024UOC(p3, out var _);
		if (p2 > 0)
		{
			m_operateLog.OutputFaBaoJieqiOperateLog(p1._0024qOC(), 2, p3, faBaoLinbaoHandBookInfo.LinbaoId, faBaoSoulSlotInfo.PointLevel, 0, new List<ItemInfo>());
		}
		else
		{
			FaBaoLinbaoHandBookInfo faBaoLinbaoHandBookInfo2 = m_dcFaBao._0024oze(p5);
			m_operateLog.OutputFaBaoJieqiOperateLog(p1._0024qOC(), 3, p3, faBaoLinbaoHandBookInfo2?.LinbaoId ?? 0, faBaoSoulSlotInfo.PointLevel, 0, new List<ItemInfo>());
		}
		return true;
	}

	public int _0024cTD()
	{
		int configDataFaBaoLinbaoPerExtractNum = ConfigDataLoader.Instance.GetConfigDataFaBaoLinbaoPerExtractNum();
		int configDataFaBaoLinbaoExtractMaxCount = ConfigDataLoader.Instance.GetConfigDataFaBaoLinbaoExtractMaxCount();
		ConfigDataItemInfo configDataFabaoLinbaoDecomposeItem = ConfigDataLoader.Instance.GetConfigDataFabaoLinbaoDecomposeItem();
		BagItem bagItem = m_compBagBase._0024liD<BagItem>(configDataFabaoLinbaoDecomposeItem.ItemType, configDataFabaoLinbaoDecomposeItem.ID);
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

	public bool _0024CTD(int p1)
	{
		if (!_0024XtD(out var _))
		{
			return false;
		}
		IStaticActor staticActor = m_compCharacterBase._0024snD(p1);
		if (staticActor == null)
		{
			return false;
		}
		if (!staticActor._0024Tmd())
		{
			return false;
		}
		if (staticActor._0024JNd().EnhanceLevel < ConfigDataLoader.Instance.GetConfigDataFaBaoEnchantDivineWeaponLevel())
		{
			return false;
		}
		return true;
	}

	public bool _0024dTD(int p1, int p2, int p3, out int p4)
	{
		p4 = 0;
		IFaBaoActor faBaoActor = _0024YtD(p1);
		if (faBaoActor == null)
		{
			p4 = 13000;
			return false;
		}
		if (!faBaoActor._0024rOC())
		{
			p4 = 13003;
			return false;
		}
		if (p3 > 0)
		{
			IStaticActor staticActor = m_compCharacterBase._0024snD(p3);
			if (staticActor == null)
			{
				p4 = 4145;
				return false;
			}
			if (!_0024CTD(p3))
			{
				p4 = 13036;
				return false;
			}
			CareerType item = staticActor._0024ZgC();
			if (!faBaoActor._0024Fqd().CareerTypes.Contains(item))
			{
				p4 = 3222;
				return false;
			}
		}
		if (!faBaoActor._0024Jqd(p2, p3, out p4))
		{
			return false;
		}
		return true;
	}

	protected bool _0024PtB(IFaBaoActor p1, int p2, int p3, out int p4)
	{
		p4 = 0;
		int num = p1._0024jqd(p2);
		if (!p1._0024kqd(p2, p3, out p4))
		{
			return false;
		}
		if (num > 0)
		{
			IStaticActor staticActor = m_compCharacterBase._0024snD(num);
			if (staticActor != null)
			{
				staticActor._0024DNd(null);
				m_operateLog.OutputFaBaoLianFaOperateLog(p1._0024qOC(), 0, p2, num, p1._0024lqd());
			}
		}
		if (p3 > 0)
		{
			IStaticActor staticActor2 = m_compCharacterBase._0024snD(p3);
			if (staticActor2 != null)
			{
				ConfigDataFaBaoLevelInfo levelInfo = p1._0024Fqd().GetLevelInfo(p1._0024QOC());
				WeaponOutSideEnhanceInfo weaponOutSideEnhanceInfo = WeaponOutSideEnhanceInfo.BuildFromFaBao(p1._0024qOC(), p1._0024QOC(), p2);
				weaponOutSideEnhanceInfo.BufIds.AddRange(levelInfo.EnchantBufIds);
				staticActor2._0024DNd(weaponOutSideEnhanceInfo);
				m_operateLog.OutputFaBaoLianFaOperateLog(p1._0024qOC(), 1, p2, num, p1._0024lqd());
			}
		}
		return true;
	}

	public IEnumerable<FaBaoLinbaoHandBookInfo> _0024DTD()
	{
		return m_dcFaBao._0024Nze();
	}

	public IEnumerable<FaBaoLinbaoHandBookInfo> _0024eTD(FaBaoLinbaoType p1)
	{
		List<FaBaoLinbaoHandBookInfo> list = new List<FaBaoLinbaoHandBookInfo>();
		list.AddRange(m_dcFaBao._0024Nze());
		return list.FindAll((FaBaoLinbaoHandBookInfo faBaoLinbaoHandBookInfo) => faBaoLinbaoHandBookInfo.ConfHandBookInfo.LinbaoType == p1);
	}

	public IFaBaoActor _0024ETD(int p1)
	{
		foreach (IFaBaoActor value in m_fabaoId2Actors.Values)
		{
			if (value._0024Kqd().Contains(p1))
			{
				return value;
			}
		}
		return null;
	}

	public Dictionary<int, IFaBaoActor> _0024fTD()
	{
		Dictionary<int, IFaBaoActor> dictionary = new Dictionary<int, IFaBaoActor>();
		foreach (IFaBaoActor value in m_fabaoId2Actors.Values)
		{
			foreach (int item in value._0024Kqd())
			{
				dictionary.Add(item, value);
			}
		}
		return dictionary;
	}

	public bool _0024FTD(int p1)
	{
		ConfigDataFaBaoCarry configDataFaBaoCarry = m_dcFaBao._0024qze();
		if (configDataFaBaoCarry == null)
		{
			return false;
		}
		return _0024qtB(configDataFaBaoCarry, p1);
	}

	public int _0024gTD(int p1)
	{
		return m_dcFaBao._0024rze(p1);
	}

	private bool _0024qtB(ConfigDataFaBaoCarry p1, int p2)
	{
		ConfigDataFaBaoCarryInfo slotInfoOfCarry = p1.GetSlotInfoOfCarry(p2);
		if (slotInfoOfCarry == null)
		{
			return false;
		}
		if (slotInfoOfCarry.SlotConditions > 0 && !_0024qtB(p1, slotInfoOfCarry.SlotConditions))
		{
			return false;
		}
		if (Enumerable.Count(slotInfoOfCarry.UnlockCondInfoList) > 0 && !_0024jTD(null, slotInfoOfCarry.UnlockCondInfoList, out var _))
		{
			return false;
		}
		return true;
	}

	protected bool _0024QtB(int p1, int p2, out int p3)
	{
		p3 = 0;
		if (p2 > 0 && _0024YtD(p2) == null)
		{
			p3 = 13000;
			return false;
		}
		ConfigDataFaBaoCarry configDataFaBaoCarry = m_dcFaBao._0024qze();
		if (configDataFaBaoCarry == null)
		{
			p3 = 13040;
			return false;
		}
		foreach (ConfigDataFaBaoCarryInfo carrySlot in configDataFaBaoCarry.CarrySlots)
		{
			int num = m_dcFaBao._0024rze(carrySlot.SlotId);
			if (num > 0 && num == p2)
			{
				p3 = 13033;
				return false;
			}
			if (carrySlot.SlotId == p1 && p2 == 0 && num == 0)
			{
				return true;
			}
		}
		m_dcFaBao._0024Rze(p1, p2);
		return true;
	}

	protected void _0024rtB()
	{
		ConfigDataFaBaoCarry configDataFaBaoCarry = m_dcFaBao._0024qze();
		if (configDataFaBaoCarry == null)
		{
			return;
		}
		ConfigDataFaBaoCarryProcessInfo processOfCarryId = ConfigDataFaBaoCarryProcessInfo.GetProcessOfCarryId(configDataFaBaoCarry.CarryId);
		if (processOfCarryId == null)
		{
			_0024qrB("[FaBao] ConfigDataFaBaoCarryProcessInfo.GetProcessOfCarryId:{0} is null", configDataFaBaoCarry.CarryId);
			return;
		}
		int num = 100;
		ConfigDataFaBaoCarryProcessInfo configDataFaBaoCarryProcessInfo = processOfCarryId.NextProcess();
		int p;
		while (configDataFaBaoCarryProcessInfo != null && num > 0 && m_compConditionBase._0024cQD(configDataFaBaoCarryProcessInfo.UnlockConds, out p))
		{
			_0024Ixd(configDataFaBaoCarryProcessInfo.CarryInfo);
			configDataFaBaoCarryProcessInfo = configDataFaBaoCarryProcessInfo.NextProcess();
			num--;
		}
	}

	protected virtual void _0024Ixd(ConfigDataFaBaoCarry p1)
	{
		_0024OrB("[FaBao] UpgradeCarry:{0}", p1.CarryId);
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (ConfigDataFaBaoCarryInfo carrySlot in m_dcFaBao._0024qze().CarrySlots)
		{
			int value = m_dcFaBao._0024rze(carrySlot.SlotId);
			dictionary.set_Item(carrySlot.SlotId, value);
		}
		m_dcFaBao._0024Qze(p1);
		foreach (KeyValuePair<int, int> item in dictionary)
		{
			if (item.Value > 0 && !_0024FTD(item.Key))
			{
				m_dcFaBao._0024Rze(item.Key, 0);
				_0024OrB("[FaBao] UpgradeCarry:{0} fabaoId:{1} be unequiped", p1.CarryId, item.Value);
			}
		}
		_0024hKb._0024StD(new GameEventDefault(GameEventIdDefine.FaBaoCarryUpgrage, p1.CarryId));
	}

	public bool _0024GTD(int p1)
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p1);
		if (configDataBattleSceneInfo == null)
		{
			return false;
		}
		int p2 = 0;
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_FaBao, out p2))
		{
			return false;
		}
		if (configDataBattleSceneInfo.IsFaBaoSkillOpen)
		{
			return true;
		}
		if (_0024RtB(p1))
		{
			return true;
		}
		foreach (ILBOperationalActivityBase item in m_compOperationalActivityBase._0024wZD(OperationalActivityType.OperationalActivityType_FaBao, ActivtyOpenLimitFlag.InOperation))
		{
			if (_0024stB(item, p1))
			{
				return true;
			}
		}
		if (_0024TtB(_0024hTD(), p1))
		{
			return true;
		}
		if (_0024HTD(p1, out var _))
		{
			return true;
		}
		return false;
	}

	private bool _0024RtB(int p1)
	{
		Dictionary<int, ConfigDataFaBaoGlobalActivityConditionInfo> allConfigDataFaBaoGlobalActivityConditionInfo = ConfigDataLoader.Instance.GetAllConfigDataFaBaoGlobalActivityConditionInfo();
		if (allConfigDataFaBaoGlobalActivityConditionInfo == null || Enumerable.Count(allConfigDataFaBaoGlobalActivityConditionInfo) == 0)
		{
			return false;
		}
		BattleType battleType = m_compBattleBase._0024kKd();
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
		return _0024StB(configDataBattleTypeFaBaoActivityModeTypeInfo.ActivityMode, list, p1, battleType);
	}

	private bool _0024stB(ILBOperationalActivityBase p1, int p2)
	{
		BattleType battleType = m_compBattleBase._0024kKd();
		ConfigDataBattleTypeFaBaoActivityModeTypeInfo configDataBattleTypeFaBaoActivityModeTypeInfo = ConfigDataLoader.Instance.GetConfigDataBattleTypeFaBaoActivityModeTypeInfo((int)battleType);
		if (configDataBattleTypeFaBaoActivityModeTypeInfo == null)
		{
			return false;
		}
		List<ConfigDataFaBaoActivityConditionInfo> list = _0024ttB(p1._0024eke(), configDataBattleTypeFaBaoActivityModeTypeInfo.ActivityMode);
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
		return _0024StB(configDataBattleTypeFaBaoActivityModeTypeInfo.ActivityMode, list2, p2, battleType);
	}

	private bool _0024StB(FaBaoActivityModeType p1, List<FaBaoActivityConditionParamInfo> p2, int p3, BattleType p4)
	{
		switch (p1)
		{
		case FaBaoActivityModeType.FaBaoActivityModeType_WorldMapChapter:
		{
			int p8 = m_compBattleBase._0024KKd(1);
			ConfigDataWayPointEventInfo configDataWayPointEventInfo = ConfigDataLoader.Instance.GetConfigDataWayPointEventInfo(p8);
			if (configDataWayPointEventInfo == null || configDataWayPointEventInfo.BattleSceneId != p3)
			{
				return false;
			}
			if (p2.Count == 0)
			{
				return true;
			}
			int num = m_compBattleBase._0024KKd(0);
			ConfigDataWayPointInfo configDataWayPointInfo = ConfigDataLoader.Instance.GetConfigDataWayPointInfo(num);
			if (configDataWayPointInfo == null || !configDataWayPointEventInfo.WayPointIds.Contains(num))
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
			foreach (FaBaoActivityConditionParamInfo item in p2)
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
			int p11 = m_compBattleBase._0024KKd(0);
			ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(p11);
			if (configDataRiftSectionInfo == null || configDataRiftSectionInfo.RiftLevelInfo.BattleSceneId != p3)
			{
				return false;
			}
			if (p2.Count == 0)
			{
				return true;
			}
			int iD = configDataRiftSectionInfo.ChapterInfo.ID;
			foreach (FaBaoActivityConditionParamInfo item2 in p2)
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
			int p14 = m_compBattleBase._0024KKd(0);
			ConfigDataSpiritLightLevelInfo configDataSpiritLightLevelInfo = ConfigDataLoader.Instance.GetConfigDataSpiritLightLevelInfo(p14);
			if (configDataSpiritLightLevelInfo == null || configDataSpiritLightLevelInfo.BattleSceneId != p3)
			{
				return false;
			}
			return true;
		}
		case FaBaoActivityModeType.FaBaoActivityModeType_ArrestWarrant:
		{
			int p7 = m_compBattleBase._0024KKd(0);
			ConfigDataArrestWarrantLevelInfo configDataArrestWarrantLevelInfo = ConfigDataLoader.Instance.GetConfigDataArrestWarrantLevelInfo(p7);
			if (configDataArrestWarrantLevelInfo == null || configDataArrestWarrantLevelInfo.BattleSceneId != p3)
			{
				return false;
			}
			return true;
		}
		case FaBaoActivityModeType.FaBaoActivityModeType_CreateLife:
		{
			int p13 = m_compBattleBase._0024KKd(0);
			ConfigDataCreateLifeLevelInfo configDataCreateLifeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCreateLifeLevelInfo(p13);
			if (configDataCreateLifeLevelInfo == null || configDataCreateLifeLevelInfo.BattleSceneId != p3)
			{
				return false;
			}
			return true;
		}
		case FaBaoActivityModeType.FaBaoActivityModeType_ExpInstance:
		{
			int p6 = m_compBattleBase._0024KKd(0);
			ConfigDataExpInstanceLevelInfo configDataExpInstanceLevelInfo = ConfigDataLoader.Instance.GetConfigDataExpInstanceLevelInfo(p6);
			if (configDataExpInstanceLevelInfo == null || configDataExpInstanceLevelInfo.BattleSceneId != p3)
			{
				return false;
			}
			return true;
		}
		case FaBaoActivityModeType.FaBaoActivityModeType_CaveRaid:
			return true;
		case FaBaoActivityModeType.FaBaoActivityModeType_JiuruTower:
		{
			int p12 = m_compBattleBase._0024KKd(1);
			ConfigDataJiuruTowerLevelInfo configDataJiuruTowerLevelInfo = ConfigDataLoader.Instance.GetConfigDataJiuruTowerLevelInfo(p12);
			if (configDataJiuruTowerLevelInfo == null)
			{
				return false;
			}
			int num4 = configDataJiuruTowerLevelInfo.BattleSceneId;
			int num5 = m_compBattleBase._0024KKd(2);
			if (num5 > 0)
			{
				num4 = ConfigDataLoader.Instance.GetConfigDataJiuruSubLevelInfo(num5)?.BattleSceneId ?? (-1);
			}
			if (num4 != p3)
			{
				return false;
			}
			return true;
		}
		case FaBaoActivityModeType.FaBaoActivityModeType_AbysslChallenge:
		{
			int num2 = m_compBattleBase._0024KKd(0);
			ConfigDataAbysslChallengeLevelInfo configDataAbysslChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeLevelInfo(num2);
			if (configDataAbysslChallengeLevelInfo == null || configDataAbysslChallengeLevelInfo.BattleSceneId != p3)
			{
				return false;
			}
			if (p2.Count == 0)
			{
				return true;
			}
			foreach (FaBaoActivityConditionParamInfo item3 in p2)
			{
				if (item3.Params != null && item3.Params.Contains(num2))
				{
					return true;
				}
			}
			return false;
		}
		case FaBaoActivityModeType.FaBaoActivityModeType_OldRegionBattle:
		{
			int num3 = m_compBattleBase._0024KKd(0);
			ConfigDataOldRegionLevelInfo configDataOldRegionLevelInfo = ConfigDataLoader.Instance.GetConfigDataOldRegionLevelInfo(num3);
			if (configDataOldRegionLevelInfo == null || configDataOldRegionLevelInfo.BattleSceneId != p3)
			{
				return false;
			}
			if (p2.Count == 0)
			{
				return true;
			}
			foreach (FaBaoActivityConditionParamInfo item4 in p2)
			{
				if (item4.Params != null && item4.Params.Contains(num3))
				{
					return true;
				}
			}
			return false;
		}
		case FaBaoActivityModeType.FaBaoActivityModeType_BuddhaChallenge:
		{
			HashSet<int> hashSet = new HashSet<int>();
			foreach (FaBaoActivityConditionParamInfo item5 in p2)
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
			int p9 = m_compBattleBase._0024KKd(0);
			ConfigDataBuddhaAffixLevelInfo configDataBuddhaAffixLevelInfo = ConfigDataLoader.Instance.GetConfigDataBuddhaAffixLevelInfo(p9);
			if (configDataBuddhaAffixLevelInfo == null || configDataBuddhaAffixLevelInfo.BattleSceneId != p3 || configDataBuddhaAffixLevelInfo.BattleType != p4)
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
				if (m_compOldRegionBase._0024iJe(item7, out var _) && ConfigDataLoader.Instance.GetConfigDataOldRegionCopyInfo(item7).TypeParam == configDataBuddhaLevelGroupInfo.BuddhaId)
				{
					return true;
				}
			}
			return false;
		}
		case FaBaoActivityModeType.FaBaoActivityModeType_CliqueChallengeNormal:
		case FaBaoActivityModeType.FaBaoActivityModeType_CliqueChallengeChallenge:
		{
			int p5 = m_compBattleBase._0024KKd(1);
			ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(p5);
			if (configDataCliqueChallengeLevelInfo == null || configDataCliqueChallengeLevelInfo.BattleSceneId != p3)
			{
				return false;
			}
			foreach (FaBaoActivityConditionParamInfo item8 in p2)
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

	private List<ConfigDataFaBaoActivityConditionInfo> _0024ttB(int p1, FaBaoActivityModeType p2)
	{
		List<ConfigDataFaBaoActivityConditionInfo> list = new List<ConfigDataFaBaoActivityConditionInfo>();
		foreach (KeyValuePair<int, ConfigDataFaBaoActivityConditionInfo> item in ConfigDataLoader.Instance.GetAllConfigDataFaBaoActivityConditionInfo())
		{
			if (item.Value.ActivityId == p1 && item.Value.ActivityMode == p2)
			{
				list.Add(item.Value);
			}
		}
		return list;
	}

	private bool _0024TtB(IEnumerable<FaBaoModeLimitOpenInfo> p1, int p2)
	{
		BattleType battleType = m_compBattleBase._0024kKd();
		ConfigDataBattleTypeFaBaoActivityModeTypeInfo configDataBattleTypeFaBaoActivityModeTypeInfo = ConfigDataLoader.Instance.GetConfigDataBattleTypeFaBaoActivityModeTypeInfo((int)battleType);
		if (configDataBattleTypeFaBaoActivityModeTypeInfo == null)
		{
			return false;
		}
		List<FaBaoActivityConditionParamInfo> list = new List<FaBaoActivityConditionParamInfo>();
		foreach (FaBaoModeLimitOpenInfo item in p1)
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
		return _0024StB(configDataBattleTypeFaBaoActivityModeTypeInfo.ActivityMode, list, p2, battleType);
	}

	public IEnumerable<FaBaoModeLimitOpenInfo> _0024hTD()
	{
		List<FaBaoModeLimitOpenInfo> list = new List<FaBaoModeLimitOpenInfo>();
		List<FaBaoActivityModeType> list2 = new List<FaBaoActivityModeType>();
		DateTime p = _0024HKb._0024PUd();
		foreach (FaBaoModeLimitOpenInfo item in m_dcFaBao._0024sze())
		{
			if (item._0024iib(p))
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
			m_dcFaBao._0024Tze(item2);
		}
		return list;
	}

	public bool _0024HTD(int p1, out int p2)
	{
		p2 = 0;
		if (ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p1) == null)
		{
			return false;
		}
		IEnumerable<ILBOperationalActivityBase> enumerable = m_compOperationalActivityBase._0024wZD(OperationalActivityType.OperationalActivityType_FaBaoAttachEnergy, ActivtyOpenLimitFlag.InOperation);
		if (enumerable != null)
		{
			foreach (ILBOperationalActivityBase item in enumerable)
			{
				if (_0024UtB(item, p1, out p2))
				{
					return true;
				}
			}
		}
		return false;
	}

	protected List<ConfigDataFaBaoAttachEnergyActivityInfo> _0024utB(int p1, FaBaoActivityModeType p2, DateTime p3)
	{
		List<ConfigDataFaBaoAttachEnergyActivityInfo> list = new List<ConfigDataFaBaoAttachEnergyActivityInfo>();
		DateTime dateTime = _0024HKb._0024PUd();
		foreach (KeyValuePair<int, ConfigDataFaBaoAttachEnergyActivityInfo> item in ConfigDataLoader.Instance.GetAllConfigDataFaBaoAttachEnergyActivityInfo())
		{
			ConfigDataFaBaoAttachEnergyActivityInfo value = item.Value;
			if (value.ActivityId == p1 && value.ActivityMode == p2)
			{
				DateTime dateTime2 = DateTime.MinValue;
				DateTime dateTime3 = DateTime.MinValue;
				if (value.StartHours > 0)
				{
					dateTime2 = p3.AddHours(value.StartHours);
				}
				if (value.EndHours > 0)
				{
					dateTime3 = p3.AddHours(value.EndHours);
				}
				if ((!(dateTime2 != DateTime.MinValue) || !(dateTime < dateTime2)) && (!(dateTime3 != DateTime.MinValue) || !(dateTime > dateTime3)))
				{
					list.Add(value);
				}
			}
		}
		return list;
	}

	private bool _0024UtB(ILBOperationalActivityBase p1, int p2, out int p3)
	{
		p3 = 0;
		BattleType battleType = m_compBattleBase._0024kKd();
		ConfigDataBattleTypeFaBaoActivityModeTypeInfo configDataBattleTypeFaBaoActivityModeTypeInfo = ConfigDataLoader.Instance.GetConfigDataBattleTypeFaBaoActivityModeTypeInfo((int)battleType);
		if (configDataBattleTypeFaBaoActivityModeTypeInfo == null)
		{
			return false;
		}
		List<ConfigDataFaBaoAttachEnergyActivityInfo> list = _0024utB(p1._0024eke(), configDataBattleTypeFaBaoActivityModeTypeInfo.ActivityMode, p1._0024Gke());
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
			if (_0024StB(configDataBattleTypeFaBaoActivityModeTypeInfo.ActivityMode, list2, p2, battleType))
			{
				p3 = item.AttachEnergyId;
				return true;
			}
		}
		return false;
	}

	public bool _0024iTD(Dictionary<int, int> p1, out int p2)
	{
		p2 = 0;
		if (p1 == null || p1.Count == 0)
		{
			p2 = -33;
			return false;
		}
		foreach (KeyValuePair<int, int> item in p1)
		{
			ConfigDataFaBaoLinbaoFragmentExchangeInfo configDataFaBaoLinbaoFragmentExchangeInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoLinbaoFragmentExchangeInfo(item.Key);
			if (configDataFaBaoLinbaoFragmentExchangeInfo == null)
			{
				p2 = 3005;
				return false;
			}
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataFaBaoLinbaoFragmentExchangeInfo.ID);
			if (configDataItemInfo == null)
			{
				p2 = 3005;
				return false;
			}
			if (item.Value <= 0)
			{
				p2 = -33;
				return false;
			}
			if (!m_compBagBase._0024YiD(configDataItemInfo.ItemType, configDataItemInfo.ID, item.Value))
			{
				p2 = 3002;
				return false;
			}
		}
		return true;
	}

	protected void _0024vtB(Dictionary<int, int> p1, out int p2)
	{
		p2 = 0;
		foreach (KeyValuePair<int, int> item in p1)
		{
			ConfigDataFaBaoLinbaoFragmentExchangeInfo configDataFaBaoLinbaoFragmentExchangeInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoLinbaoFragmentExchangeInfo(item.Key);
			if (configDataFaBaoLinbaoFragmentExchangeInfo != null)
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item.Key);
				if (configDataItemInfo != null)
				{
					p2 += configDataFaBaoLinbaoFragmentExchangeInfo.ExchangeNum * item.Value;
					m_compBagBase._0024OiD(configDataItemInfo.ItemType, configDataItemInfo.ID, item.Value, GameFunctionType.GameFunctionType_FaBaoLinbaoFragmentExchange);
				}
			}
		}
	}

	public bool _0024ITD(IFaBaoActor p1, FaBaoCondInfo p2, out int p3)
	{
		p3 = 13034;
		if (p2 == null)
		{
			p3 = 0;
			return true;
		}
		switch (p2.Type)
		{
		case FaBaoConditionType.FaBaoConditionType_FaBaoLevel:
		{
			List<IFaBaoActor> list = new List<IFaBaoActor>();
			if (p2.P1 > 0)
			{
				IFaBaoActor faBaoActor = _0024YtD(p2.P1);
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
				int num2 = item._0024QOC();
				if (p2.P2 == 0)
				{
					if (num2 == p2.P3)
					{
						num++;
					}
				}
				else if (p2.P2 == 1)
				{
					if (num2 >= p2.P3)
					{
						num++;
					}
				}
				else if (num2 <= p2.P3)
				{
					num++;
				}
			}
			if (num < p2.P4)
			{
				return false;
			}
			break;
		}
		case FaBaoConditionType.FaBaoConditionType_SoulSlotUnlock:
			if (p1 == null || !p1._0024rOC())
			{
				return false;
			}
			if (!p1._0024TOC(p2.P1))
			{
				return false;
			}
			break;
		case FaBaoConditionType.FaBaoConditionType_SoulPointSlotReachLevel:
		{
			if (p1 == null || !p1._0024rOC())
			{
				return false;
			}
			FaBaoSoulSlotInfo faBaoSoulSlotInfo = p1._0024UOC(p2.P1, out var p4);
			if (faBaoSoulSlotInfo == null || p4 != FaBaoSoulType.FaBaoSoulType_Point)
			{
				return false;
			}
			if (faBaoSoulSlotInfo.PointLevel < p2.P2)
			{
				return false;
			}
			break;
		}
		case FaBaoConditionType.FaBaoConditionType_CliqueChallengeLevel:
			if (!m_compCliqueChallengeBase._0024oPD().IsLevelAlreayFirstPass(p2.P1))
			{
				return false;
			}
			break;
		case FaBaoConditionType.FaBaoConditionType_PlayerLevel:
			if (_0024HKb._0024wjD() < p2.P1)
			{
				return false;
			}
			break;
		default:
			return false;
		}
		p3 = 0;
		return true;
	}

	public bool _0024jTD(IFaBaoActor p1, List<FaBaoCondInfo> p2, out int p3)
	{
		p3 = 0;
		if (p2 == null || p2.Count == 0)
		{
			return true;
		}
		foreach (FaBaoCondInfo item in p2)
		{
			if (!_0024ITD(p1, item, out p3))
			{
				return false;
			}
		}
		return true;
	}

	public FaBaoLinbaoHandBookInfo _0024JTD(int p1)
	{
		return m_dcFaBao._0024oze(p1);
	}

	public void _0024kTD(int p1)
	{
		IFaBaoActor faBaoActor = _0024YtD(p1);
		if (faBaoActor != null && !faBaoActor._0024rOC())
		{
			faBaoActor._0024Gqd();
		}
	}

	public void _0024KTD(int p1, int p2)
	{
		_0024YtD(p1)?._0024Lqd(p2);
	}

	public void _0024lTD(int p1)
	{
		IFaBaoActor faBaoActor = _0024YtD(p1);
		if (faBaoActor != null)
		{
			_0024NtB(faBaoActor, out var _);
		}
	}

	public void _0024LTD()
	{
		foreach (KeyValuePair<int, IFaBaoActor> fabaoId2Actor in m_fabaoId2Actors)
		{
			IFaBaoActor value = fabaoId2Actor.Value;
			_0024kTD(value._0024qOC());
			ConfigDataFaBaoInfo configDataFaBaoInfo = value._0024Fqd();
			while (value._0024QOC() < configDataFaBaoInfo.GetLevelMax())
			{
				_0024lTD(value._0024qOC());
			}
		}
	}

	public void _0024mTD(int p1, int p2)
	{
		_0024YtD(p1)?._0024oqd(p2, out var _, out var _);
	}

	public void _0024MTD(int p1, int p2)
	{
		_0024YtD(p1)?._0024pqd(p2, out var _, out var _);
	}

	public void _0024nTD(int p1, int p2, int p3)
	{
		FaBaoLinbaoHandBookInfo faBaoLinbaoHandBookInfo = m_dcFaBao._0024oze(p3);
		IFaBaoActor faBaoActor = _0024YtD(p1);
		if (faBaoLinbaoHandBookInfo != null && faBaoActor != null)
		{
			_0024ptB(faBaoActor, p3, p2, out var _);
		}
	}

	public void _0024NTD(int p1, int p2, int p3)
	{
		IFaBaoActor faBaoActor = _0024YtD(p1);
		if (faBaoActor != null)
		{
			_0024PtB(faBaoActor, p2, p3, out var _);
		}
	}

	public virtual void _0024kxd(int p1, int p2)
	{
		_0024QtB(p1, p2, out var _);
	}

	public void _0024oTD()
	{
		m_dcFaBao._0024uze();
	}

	public void _0024OTD(List<int> p1, ref List<int> p2)
	{
		bool flag = false;
		foreach (int item in p1)
		{
			IFaBaoActor faBaoActor = _0024YtD(item);
			if (faBaoActor == null)
			{
				continue;
			}
			foreach (FaBaoSoulSlotInfo value in faBaoActor._0024BQd().SoulSlotInfos.Values)
			{
				if (value.Unlock && faBaoActor._0024vOC(value.SlotId, out var p3) && !p2.Contains(p3))
				{
					p2.Add(p3);
					flag = true;
				}
			}
		}
		if (flag)
		{
			p2.Sort();
		}
	}

	public bool _0024pTD(int p1, out int p2)
	{
		p2 = 0;
		IFaBaoActor faBaoActor = _0024YtD(p1);
		if (faBaoActor == null)
		{
			return false;
		}
		if (faBaoActor._0024rOC())
		{
			p2 = faBaoActor._0024QOC();
		}
		return true;
	}

	public bool _0024PTD(int p1, int p2)
	{
		int num = 0;
		foreach (FaBaoInfo item in m_dcFaBao._0024nze())
		{
			if (item.Level >= p2)
			{
				num++;
			}
		}
		return num >= p1;
	}

	public ConfigDataFaBaoCarry _0024qTD()
	{
		return m_dcFaBao._0024qze();
	}

	public void _0024QTD(int p1, int p2)
	{
		FaBaoInfo faBaoInfo = m_dcFaBao._0024lze(p1);
		if (faBaoInfo != null)
		{
			faBaoInfo.Points += p2;
			m_dcFaBao._0024mze(faBaoInfo);
		}
	}

	public void _0024rTD(int p1, int p2)
	{
		ConfigDataFaBaoLinbaoInfo configDataFaBaoLinbaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoLinbaoInfo(p1);
		if (configDataFaBaoLinbaoInfo != null)
		{
			BagItem p3 = new BagItem(configDataFaBaoLinbaoInfo.ItemInfo.ItemType, configDataFaBaoLinbaoInfo.ID, p2);
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			if (_0024VtB(p3, dictionary) && dictionary.Count > 0)
			{
				_0024wtB(dictionary, out var _);
			}
		}
	}

	protected bool _0024VtB(BagItem p1, Dictionary<int, int> p2)
	{
		if (p1 == null || p1.m_type != ItemType.ItemType_FabaoLinbao || p1.m_count <= 0)
		{
			return false;
		}
		ConfigDataFaBaoLinbaoInfo configDataFaBaoLinbaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoLinbaoInfo(p1.m_itemId);
		if (configDataFaBaoLinbaoInfo == null || configDataFaBaoLinbaoInfo.HandBook == null)
		{
			_0024qrB("[fabao] linbaoId:{0} 不存在 或者 没有配置对应的图鉴", p1.m_itemId);
			return false;
		}
		if (p1.m_count > 1)
		{
			if (p2.ContainsKey(p1.m_itemId))
			{
				int num = p2.get_Item(p1.m_itemId);
				p2.set_Item(p1.m_itemId, num + (p1.m_count - 1));
			}
			else
			{
				p2.Add(p1.m_itemId, p1.m_count - 1);
			}
		}
		FaBaoLinbaoHandBookInfo faBaoLinbaoHandBookInfo = m_dcFaBao._0024oze(configDataFaBaoLinbaoInfo.LinbaoHandbookId);
		if (faBaoLinbaoHandBookInfo == null)
		{
			m_dcFaBao._0024Oze(configDataFaBaoLinbaoInfo.LinbaoHandbookId, configDataFaBaoLinbaoInfo.ID);
		}
		else if (faBaoLinbaoHandBookInfo.LinbaoId == p1.m_itemId)
		{
			if (p2.ContainsKey(p1.m_itemId))
			{
				int num2 = p2.get_Item(p1.m_itemId);
				p2.set_Item(p1.m_itemId, num2 + 1);
			}
			else
			{
				p2.Add(p1.m_itemId, 1);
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
					_0024qrB("[fabao] linbaoId:{0} 不存在 容错处理直接替换", faBaoLinbaoHandBookInfo.LinbaoId);
					num3 = faBaoLinbaoHandBookInfo.LinbaoId;
				}
				else if (configDataFaBaoLinbaoInfo.Level <= linbaoInfoById.Level)
				{
					if (p2.ContainsKey(configDataFaBaoLinbaoInfo.ID))
					{
						int num4 = p2.get_Item(configDataFaBaoLinbaoInfo.ID);
						p2.set_Item(configDataFaBaoLinbaoInfo.ID, num4 + 1);
					}
					else
					{
						p2.Add(configDataFaBaoLinbaoInfo.ID, 1);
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
				m_dcFaBao._0024pze(faBaoLinbaoHandBookInfo.LinbaoHandBookId, configDataFaBaoLinbaoInfo.ID);
				if (faBaoLinbaoHandBookInfo.FaBaoId > 0)
				{
					IFaBaoActor faBaoActor = _0024YtD(faBaoLinbaoHandBookInfo.FaBaoId);
					int p3;
					if (faBaoActor == null)
					{
						_0024qrB("[fabao] fabaoActor:{0} 法宝对象不存在", faBaoLinbaoHandBookInfo.FaBaoId);
					}
					else if (!faBaoActor._0024Qqd(configDataFaBaoLinbaoInfo.LinbaoHandbookId, configDataFaBaoLinbaoInfo.ID, out p3))
					{
						_0024qrB("[fabao] fabaoActor:{0} FaBaoSoulSlotLinbaoLevelUp newLinbaoId:{1} 灵宝升级失败", faBaoLinbaoHandBookInfo.FaBaoId, num3);
					}
					else
					{
						_0024OrB("[fabao] handBook:{0} 升级灵宝 linbaoId:{1} ", configDataFaBaoLinbaoInfo.LinbaoHandbookId, configDataFaBaoLinbaoInfo.ID);
					}
				}
			}
		}
		return true;
	}

	protected void _0024wtB(Dictionary<int, int> p1, out int p2)
	{
		p2 = 0;
		ConfigDataItemInfo configDataFabaoLinbaoDecomposeItem = ConfigDataLoader.Instance.GetConfigDataFabaoLinbaoDecomposeItem();
		if (configDataFabaoLinbaoDecomposeItem == null)
		{
			_0024qrB("[fabao] 没有配置分解的材料");
			return;
		}
		foreach (KeyValuePair<int, int> item in p1)
		{
			ConfigDataFaBaoLinbaoInfo configDataFaBaoLinbaoInfo = ConfigDataLoader.Instance.GetConfigDataFaBaoLinbaoInfo(item.Key);
			if (configDataFaBaoLinbaoInfo != null)
			{
				int num = item.Value * configDataFaBaoLinbaoInfo.DecomposeNum;
				string p3 = $"D0040 decompose LinbaoId:{configDataFaBaoLinbaoInfo.ID}";
				m_compBagBase._0024oiD(configDataFabaoLinbaoDecomposeItem.ItemType, configDataFabaoLinbaoDecomposeItem.ID, num, GameFunctionType.GameFunctionType_FaBao, p3);
				_0024OrB("[fabao] handBook:{0} linbaoId:{1} count:{2} 被分解, 获得材料 count:{3}", configDataFaBaoLinbaoInfo.HandBook.ID, configDataFaBaoLinbaoInfo.ID, item.Value, num);
				p2 += num;
			}
		}
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024KHb()._0024mHb(GetSupportEventIds());
	}

	public virtual List<GameEventIdDefine> GetSupportEventIds()
	{
		return new List<GameEventIdDefine>
		{
			GameEventIdDefine.PlayerLevelUp,
			GameEventIdDefine.FaBaoLevelUp
		};
	}

	public virtual void OnEvent(GameEvent p1)
	{
		switch (p1.m_eventId)
		{
		case GameEventIdDefine.PlayerLevelUp:
			if (p1 is GameEventDefault gameEventDefault)
			{
				_0024WtB(gameEventDefault.m_p1);
			}
			break;
		case GameEventIdDefine.FaBaoLevelUp:
			_0024rtB();
			break;
		}
	}

	private void _0024WtB(int p1)
	{
		ConfigDataFaBaoLimitOpenInfo openLimitOfPlayerLevel = ConfigDataFaBaoLimitOpenInfo.GetOpenLimitOfPlayerLevel(p1);
		if (openLimitOfPlayerLevel != null)
		{
			_0024xtB(openLimitOfPlayerLevel);
		}
	}

	private void _0024xtB(ConfigDataFaBaoLimitOpenInfo p1)
	{
		DateTime p2 = _0024HKb._0024PUd();
		DateTime dateTime = p2.AddHours(p1.OpenHours);
		foreach (ConfigDataFaBaoLimitModeInfo limitMode in p1.LimitModes)
		{
			FaBaoModeLimitOpenInfo faBaoModeLimitOpenInfo = new FaBaoModeLimitOpenInfo(limitMode.ID, p2, dateTime, p1.ID);
			m_dcFaBao._0024Sze(faBaoModeLimitOpenInfo);
			_0024OrB("[FaBao] add LimitOpenInfo:{0} FaBaoActivityModeType:{1} enddate:{2} sourcefrom:{3}", limitMode.ID, faBaoModeLimitOpenInfo.ModeType, dateTime, p1.ID);
		}
	}

	private void _0024RTD(string p1, params object[] p2)
	{
		_0024OrB(p1, p2);
	}

	void IFaBaoActorEnv._0024pQd(string p1, params object[] p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $RTD
		this._0024RTD(p1, p2);
	}

	private void _0024sTD(string p1, params object[] p2)
	{
		_0024PrB(p1, p2);
	}

	void IFaBaoActorEnv._0024PQd(string p1, params object[] p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $sTD
		this._0024sTD(p1, p2);
	}

	private void _0024STD(string p1, params object[] p2)
	{
		_0024qrB(p1, p2);
	}

	void IFaBaoActorEnv._0024qQd(string p1, params object[] p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $STD
		this._0024STD(p1, p2);
	}
}
