using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompEquipSeparatorBase(IGamePlayerCompOwner _1) : GamePlayerCompBase(_1), IGamePlayerCompEquipSeparatorBase, IGamePlayerComp, IGamePlayerEquipSeparatorBase, IGameEventPipeListener, IEquipSeparatorEntityEnv
{
	protected Dictionary<EquipSeparatorType, IEquipSeparatorEntity> m_allEntitys = new Dictionary<EquipSeparatorType, IEquipSeparatorEntity>(EqualityComparer.s_equipSeparatorTypeComparer);

	protected Dictionary<int, IEquipSeparatorEntity> m_allNoForeverActivityEntitys = new Dictionary<int, IEquipSeparatorEntity>();

	private Dictionary<GameFunctionType, ICustomizedProviderForEquipSeparator> _0024UJb = new Dictionary<GameFunctionType, ICustomizedProviderForEquipSeparator>(EqualityComparer.s_funTypeComparer);

	private IEquipSeparatorDataContainerBase _0024vJb;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IGamePlayerCompEventPipeBase m_compPipeBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected IGamePlayerCompFaBaoBase m_compFabaoBase;

	protected IGamePlayerCompSoulPlanBase m_compSoulPlanBase;

	protected IGamePlayerCompJewelryPlanBase m_compJewelryPlanBase;

	protected IOperateLog m_operateLog;

	public override string GetName()
	{
		return "EquipSeparator";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024vJb = _0024fQB()._0024jQd();
		m_compCharacterBase = _0024fQB()._0024ypD<IGamePlayerCompCharacterBase>("Character");
		m_compPipeBase = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compBasicCtxBase = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compOperationalActivityBase = _0024fQB()._0024ypD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compBagBase = _0024fQB()._0024ypD<IGamePlayerCompBagBase>("Bag");
		m_compFabaoBase = _0024fQB()._0024ypD<IGamePlayerCompFaBaoBase>("FaBao");
		m_compSoulPlanBase = _0024fQB()._0024ypD<IGamePlayerCompSoulPlanBase>("SoulPlan");
		m_compJewelryPlanBase = _0024fQB()._0024ypD<IGamePlayerCompJewelryPlanBase>("JewelryPlan");
		m_operateLog = _0024fQB()._0024zpD().GetOperateLog();
		m_compPipeBase._0024PsD(this);
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		m_compOperationalActivityBase.EventOnOperationalActivityStarted += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024qIe() == OperationalActivityType.OperationalActivityType_RelicBattle)
			{
				_0024gQB("[ES] OnActiveTaskActivityStart trigge ESEntity:{0} delete.", EquipSeparatorType.EquipSeparatorType_RelicBattle);
				_0024qsB(EquipSeparatorType.EquipSeparatorType_RelicBattle);
			}
		};
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			IEquipSeparatorEntity equipSeparatorEntity = _0024rsB(iLBOperationalActivityBase._0024pIe());
			if (equipSeparatorEntity != null)
			{
				_0024gQB("[ES] OnActiveTaskActivityRemoved activityId:{0} trigge ESEntity delete.", iLBOperationalActivityBase._0024pIe());
				_0024qsB(equipSeparatorEntity._0024LrD());
			}
		};
		_0024OsB();
		return true;
	}

	public override bool _0024Kvd()
	{
		if (!base._0024Kvd())
		{
			return false;
		}
		return true;
	}

	public override void _0024ZVd()
	{
		base._0024ZVd();
		if (m_compOperationalActivityBase == null)
		{
			return;
		}
		m_compOperationalActivityBase.EventOnOperationalActivityStarted -= (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024qIe() == OperationalActivityType.OperationalActivityType_RelicBattle)
			{
				_0024gQB("[ES] OnActiveTaskActivityStart trigge ESEntity:{0} delete.", EquipSeparatorType.EquipSeparatorType_RelicBattle);
				_0024qsB(EquipSeparatorType.EquipSeparatorType_RelicBattle);
			}
		};
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity -= (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			IEquipSeparatorEntity equipSeparatorEntity = _0024rsB(iLBOperationalActivityBase._0024pIe());
			if (equipSeparatorEntity != null)
			{
				_0024gQB("[ES] OnActiveTaskActivityRemoved activityId:{0} trigge ESEntity delete.", iLBOperationalActivityBase._0024pIe());
				_0024qsB(equipSeparatorEntity._0024LrD());
			}
		};
	}

	public bool _0024YRD(EquipSeparatorType _1, out int _1)
	{
		if (!_0024zRD(_1, out _1))
		{
			return false;
		}
		return true;
	}

	public bool _0024zRD(EquipSeparatorType _1, out int _1)
	{
		_1 = 0;
		ConfigDataEquipSeparatorTypeInfo configDataEquipSeparatorTypeInfo = ConfigDataLoader.Instance.GetConfigDataEquipSeparatorTypeInfo((int)_1);
		if (configDataEquipSeparatorTypeInfo == null)
		{
			_1 = 14620;
			return false;
		}
		if (configDataEquipSeparatorTypeInfo.SaveType == 1)
		{
			if (configDataEquipSeparatorTypeInfo.ActivityIds.Count <= 0)
			{
				_1 = 6906;
				return false;
			}
			int num = configDataEquipSeparatorTypeInfo.ActivityIds.get_Item(0);
			ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024VYD(num);
			if (iLBOperationalActivityBase == null)
			{
				_1 = 6906;
				return false;
			}
			if (!iLBOperationalActivityBase._0024tIe(m_compBasicCtxBase._0024NTd()))
			{
				_1 = 6950;
				return false;
			}
		}
		return true;
	}

	protected bool _0024NsB(EquipSeparatorType _1, out int _1)
	{
		if (!_0024zRD(_1, out _1))
		{
			return false;
		}
		if (_0024QsB(_1) == null)
		{
			_1 = 14621;
			return false;
		}
		return true;
	}

	public bool _0024ZRD(EquipSeparatorType _1, out int _1)
	{
		return _0024NsB(_1, out _1);
	}

	public bool _0024asD(EquipSeparatorType _1, int _1, out int _1)
	{
		if (!_0024NsB(_1, out _1))
		{
			return false;
		}
		if (m_compCharacterBase._0024qmD(_1) == null)
		{
			_1 = 14623;
			return false;
		}
		if (!_0024QsB(_1)._0024orD(_1, out _1))
		{
			return false;
		}
		return true;
	}

	public bool _0024AsD(EquipSeparatorType _1, int _1, int _1, bool _1, bool _1, out int _1)
	{
		if (!_0024NsB(_1, out _1))
		{
			return false;
		}
		return _0024QsB(_1)._0024qrD(_1, _1, _1, _1, out _1);
	}

	public bool _0024bsD(EquipSeparatorType _1, int _1, out int _1, out int _1, out List<int> _1, out List<int> _1)
	{
		if (!_0024NsB(_1, out var _))
		{
			_1 = 0;
			_1 = 0;
			_1 = null;
			_1 = null;
			return false;
		}
		return _0024QsB(_1)._0024srD(_1, out _1, out _1, out _1, out _1);
	}

	public bool _0024BsD(EquipSeparatorType _1, int _1)
	{
		if (!_0024NsB(_1, out var _))
		{
			return false;
		}
		return _0024QsB(_1)._0024SrD(_1);
	}

	public bool _0024csD(EquipSeparatorType _1, int _1, int _1, long _1, bool _1, out int _1)
	{
		if (!_0024NsB(_1, out _1))
		{
			return false;
		}
		if (_1)
		{
			InstanceBagItem instanceBagItem = m_compBagBase._0024JhD<InstanceBagItem>(_1);
			if (instanceBagItem == null)
			{
				_1 = 3504;
				return false;
			}
			if (instanceBagItem.m_count < 1)
			{
				_1 = 3502;
				return false;
			}
			if (ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(instanceBagItem.m_itemId) == null)
			{
				_1 = 3504;
				return false;
			}
		}
		return _0024QsB(_1)._0024TrD(_1, _1, _1, _1, out _1);
	}

	public bool _0024CsD(EquipSeparatorType _1, int _1, long _1, int _1, bool _1, out int _1)
	{
		if (!_0024NsB(_1, out _1))
		{
			return false;
		}
		if (_1)
		{
			SoulItemInfo soulItemInfo = m_compBagBase._0024JhD<SoulItemInfo>(_1);
			if (soulItemInfo == null || soulItemInfo.m_count < 1)
			{
				_1 = 3708;
				return false;
			}
		}
		return _0024QsB(_1)._0024UrD(_1, _1, _1, _1, out _1);
	}

	public bool _0024dsD(EquipSeparatorType _1, int _1, int _1, int _1, bool _1, out int _1)
	{
		if (!_0024NsB(_1, out _1))
		{
			return false;
		}
		if (!m_compFabaoBase._0024VsD(out _1))
		{
			return false;
		}
		IFaBaoActor faBaoActor = m_compFabaoBase._0024WsD(_1);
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
		if (!faBaoActor._0024Gpd(_1, out _1))
		{
			return false;
		}
		return _0024QsB(_1)._0024VrD(_1, _1, _1, _1, out _1);
	}

	public bool _0024DsD(EquipSeparatorType _1, int _1, int _1, out int _1)
	{
		if (!_0024NsB(_1, out _1))
		{
			return false;
		}
		return _0024QsB(_1)._0024WrD(_1, _1, out _1);
	}

	public bool _0024esD(EquipSeparatorType _1, int _1, int _1, out int _1)
	{
		if (!_0024NsB(_1, out _1))
		{
			return false;
		}
		if (m_compSoulPlanBase._0024sae(_1) == null)
		{
			_1 = 9001;
			return false;
		}
		return _0024QsB(_1)._0024XrD(_1, _1, out _1);
	}

	public bool _0024EsD(EquipSeparatorType _1, int _1, int _1, out int _1)
	{
		if (!_0024NsB(_1, out _1))
		{
			return false;
		}
		if (m_compJewelryPlanBase._0024tBe(_1, _1) == null)
		{
			_1 = 12501;
			return false;
		}
		return _0024QsB(_1)._0024YrD(_1, _1, out _1);
	}

	public bool _0024fsD(EquipSeparatorType _1, int _1, bool _1, ref int _1, int _1, out int _1)
	{
		if (!_0024NsB(_1, out _1))
		{
			return false;
		}
		return _0024QsB(_1)._0024aRD(_1, _1, ref _1, _1, out _1);
	}

	public int _0024FsD(EquipSeparatorType _1, int _1)
	{
		if (!_0024NsB(_1, out var _))
		{
			return 0;
		}
		return _0024QsB(_1)._0024bRD(_1);
	}

	public InstanceBagItem _0024gsD(EquipSeparatorType _1, List<InstanceBagItem> _1)
	{
		if (!_0024NsB(_1, out var _))
		{
			return null;
		}
		return _0024QsB(_1)._0024zrD(_1);
	}

	public IStaticActor _0024GsD(EquipSeparatorType _1, int _1)
	{
		return _0024QsB(_1)?._0024BRD(_1);
	}

	public List<int> _0024hsD(EquipSeparatorType _1)
	{
		IEquipSeparatorEntity equipSeparatorEntity = _0024QsB(_1);
		if (equipSeparatorEntity == null)
		{
			return new List<int>();
		}
		return equipSeparatorEntity._0024eRD().ToList();
	}

	public void _0024HsD(EquipSeparatorType _1)
	{
		_0024qsB(_1);
	}

	public bool _0024isD(EquipSeparatorType _1)
	{
		return _0024QsB(_1) != null;
	}

	public IEnumerable<IStaticActor> _0024IsD(EquipSeparatorType _1)
	{
		IEquipSeparatorEntity equipSeparatorEntity = _0024QsB(_1);
		if (equipSeparatorEntity == null)
		{
			return new List<IStaticActor>();
		}
		return equipSeparatorEntity._0024hRD();
	}

	public bool _0024jsD(EquipSeparatorType _1, int _1)
	{
		return _0024QsB(_1)?._0024fRD(_1) ?? false;
	}

	public ConfigDataEquipSeparatorKongFuSetupInfo _0024JsD(EquipSeparatorType _1, int _1)
	{
		return _0024QsB(_1)?._0024gRD(_1);
	}

	public void _0024ksD(EquipSeparatorType _1, int _1)
	{
		_0024QsB(_1)?._0024trD(_1);
	}

	public void _0024KsD(EquipSeparatorType _1, int _1, int _1, bool _1)
	{
		IEquipSeparatorEntity equipSeparatorEntity = _0024QsB(_1);
		if (equipSeparatorEntity != null && equipSeparatorEntity._0024SrD(_1) && ConfigDataLoader.Instance.IsInnerForceArcaneSkill(_1))
		{
			int innerForceArcaneSkillPreSkill = ConfigDataLoader.Instance.GetInnerForceArcaneSkillPreSkill(_1);
			if (ConfigDataLoader.Instance.IsInnerForceArcaneSkill(innerForceArcaneSkillPreSkill))
			{
				equipSeparatorEntity._0024jRD(_1, innerForceArcaneSkillPreSkill, _1, _1);
			}
		}
	}

	public void _0024lsD(ICustomizedProviderForEquipSeparator _1)
	{
		if (_1 != null)
		{
			GameFunctionType gameFunctionType = _1._0024MsD();
			if (gameFunctionType != GameFunctionType.GameFunctionType_None && !_0024UJb.ContainsKey(gameFunctionType))
			{
				_0024UJb.set_Item(gameFunctionType, _1);
			}
		}
	}

	public ICustomizedProviderForEquipSeparator _0024LsD(GameFunctionType _1)
	{
		if (!_0024UJb.TryGetValue(_1, out var value))
		{
			return null;
		}
		return value;
	}

	private void _0024osB(EquipSeparatorEntityInfo _1)
	{
		if (_1 != null)
		{
			_0024vJb._0024MXe(_1);
		}
	}

	private void _0024OsB()
	{
		m_allEntitys.Clear();
		m_allNoForeverActivityEntitys.Clear();
		foreach (EquipSeparatorEntityInfo item in _0024vJb._0024KXe())
		{
			_0024psB(item);
		}
	}

	protected IEquipSeparatorEntity _0024psB(EquipSeparatorEntityInfo _1)
	{
		EquipSeparatorEntity equipSeparatorEntity = EquipSeparatorEntity._0024RRB(_1, (EquipSeparatorEntityInfo equipSeparatorEntityInfo) =>
		{
			if (equipSeparatorEntityInfo != null)
			{
				_0024vJb._0024MXe(equipSeparatorEntityInfo);
			}
		}, this);
		if (equipSeparatorEntity == null)
		{
			return null;
		}
		m_allEntitys.set_Item(equipSeparatorEntity._0024LrD(), (IEquipSeparatorEntity)equipSeparatorEntity);
		int num = equipSeparatorEntity._0024nrD();
		if (num > 0)
		{
			m_allNoForeverActivityEntitys.set_Item(num, (IEquipSeparatorEntity)equipSeparatorEntity);
		}
		return equipSeparatorEntity;
	}

	protected IEquipSeparatorEntity _0024PsB(EquipSeparatorEntityInfo _1)
	{
		if (_0024QsB(_1.ESType) != null)
		{
			_0024HQB("[ES] AddESEntity:{0} already exist", _1.ESType);
			return null;
		}
		if (!_0024vJb._0024LXe(_1))
		{
			_0024HQB("[ES] AddESEntity:{0} add to DC failed", _1.ESType);
			return null;
		}
		return _0024psB(_1);
	}

	protected void _0024qsB(EquipSeparatorType _1)
	{
		IEquipSeparatorEntity equipSeparatorEntity = _0024QsB(_1);
		if (equipSeparatorEntity == null)
		{
			_0024gQB("[ES] DeleteESEntity:{0} not exist", _1);
			return;
		}
		if (equipSeparatorEntity._0024mrD())
		{
			_0024HQB("[ES] DeleteESEntity:{0} is a forever save entity, cant delete", _1);
			return;
		}
		_0024vJb._0024mXe(_1);
		int num = equipSeparatorEntity._0024nrD();
		if (num > 0)
		{
			m_allNoForeverActivityEntitys.Remove(num);
		}
		m_allEntitys.Remove(_1);
		_0024gQB("[ES] DeleteESEntity:{0} success", _1);
	}

	protected IEquipSeparatorEntity _0024QsB(EquipSeparatorType _1)
	{
		IEquipSeparatorEntity value = null;
		if (!m_allEntitys.TryGetValue(_1, out value))
		{
			return null;
		}
		return value;
	}

	protected IEquipSeparatorEntity _0024rsB(int _1)
	{
		if (_1 <= 0)
		{
			return null;
		}
		IEquipSeparatorEntity value = null;
		if (!m_allNoForeverActivityEntitys.TryGetValue(_1, out value))
		{
			return null;
		}
		return value;
	}

	public ICustomizedProviderForEquipSeparator _0024KRD(GameFunctionType _1)
	{
		return _0024LsD(_1);
	}

	public int _0024lRD()
	{
		return m_compBasicCtxBase._0024uiD();
	}

	public IStaticActor _0024LRD(int _1)
	{
		return m_compCharacterBase._0024qmD(_1);
	}

	public IEnumerable<IStaticActor> _0024mRD()
	{
		return m_compCharacterBase._0024QmD();
	}

	public IFaBaoActor _0024MRD(int _1)
	{
		return m_compFabaoBase._0024WsD(_1);
	}

	public T _0024nRD<T>(long _1) where T : BagItem
	{
		return m_compBagBase._0024JhD<T>(_1);
	}

	public IEnumerable<T> _0024NRD<T>(ItemType _1, int _1) where T : BagItem
	{
		return m_compBagBase._0024KhD<T>(_1, _1);
	}

	public SoulPlanInfo _0024oRD(int _1)
	{
		return m_compSoulPlanBase._0024sae(_1);
	}

	public JewelryPlanInfo _0024ORD(int _1, int _1)
	{
		return m_compJewelryPlanBase._0024tBe(_1, _1);
	}

	public void _0024pRD(GameEventIdDefine _1, EquipSeparatorType _1, int _1, int _1)
	{
		if (_1 == GameEventIdDefine.EquipSeparator_Reset || _1 == GameEventIdDefine.EquipSeparator_CharChanged)
		{
			m_compPipeBase._0024QsD(new GameEventDefault(_1, (int)_1, _1, _1));
		}
	}

	protected void _0024RsB(ILBOperationalActivityBase _1)
	{
		if (_1._0024qIe() == OperationalActivityType.OperationalActivityType_RelicBattle)
		{
			_0024gQB("[ES] OnActiveTaskActivityStart trigge ESEntity:{0} delete.", EquipSeparatorType.EquipSeparatorType_RelicBattle);
			_0024qsB(EquipSeparatorType.EquipSeparatorType_RelicBattle);
		}
	}

	protected void _0024ssB(ILBOperationalActivityBase _1)
	{
		IEquipSeparatorEntity equipSeparatorEntity = _0024rsB(_1._0024pIe());
		if (equipSeparatorEntity != null)
		{
			_0024gQB("[ES] OnActiveTaskActivityRemoved activityId:{0} trigge ESEntity delete.", _1._0024pIe());
			_0024qsB(equipSeparatorEntity._0024LrD());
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
			GameEventIdDefine.CharacterAdd,
			GameEventIdDefine.ItemRemove,
			GameEventIdDefine.CharacterLearnSkill,
			GameEventIdDefine.CharacterStarUp
		};
	}

	public virtual void OnEvent(GameEvent _1)
	{
		switch (_1.m_eventId)
		{
		case GameEventIdDefine.CharacterAdd:
			if (_1 is GameEventDefault gameEventDefault3)
			{
				_0024SsB(gameEventDefault3.m_p1);
			}
			break;
		case GameEventIdDefine.ItemRemove:
			if (_1 is ObjectGameEvent objectGameEvent)
			{
				int num = objectGameEvent._0024Bhb<int>(0);
				int num2 = objectGameEvent._0024Bhb<int>(1);
				long num3 = objectGameEvent._0024Bhb<long>(2);
				if (num > 0 && num2 == 1 && num3 > 0)
				{
					_0024tsB(num3, num2, num);
				}
			}
			break;
		case GameEventIdDefine.CharacterLearnSkill:
			if (_1 is GameEventDefault gameEventDefault2)
			{
				_0024TsB(gameEventDefault2.m_p1, gameEventDefault2.m_p2, gameEventDefault2.m_p3 == 1);
			}
			break;
		case GameEventIdDefine.CharacterStarUp:
			if (_1 is GameEventDefault gameEventDefault)
			{
				_0024usB(gameEventDefault.m_p1);
			}
			break;
		}
	}

	private void _0024SsB(int _1)
	{
		if (m_compCharacterBase._0024qmD(_1) == null)
		{
			return;
		}
		_0024gQB("[ES] OnNewCharacterNotify have a new character:{0}", _1);
		foreach (IEquipSeparatorEntity value in m_allEntitys.Values)
		{
			value._0024HRD(_1);
		}
	}

	protected void _0024tsB(long _1, int _1, int _1)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		if (configDataItemInfo == null || (configDataItemInfo.ItemType != ItemType.ItemType_Soul && configDataItemInfo.ItemType != ItemType.ItemType_EnchantmentScroll))
		{
			return;
		}
		_0024gQB("[ES] OnSoulOrScrollRemovedNotify recv a removed notification. type:{0} instanceId:{1}", configDataItemInfo.ItemType, _1);
		foreach (IEquipSeparatorEntity value in m_allEntitys.Values)
		{
			if (configDataItemInfo.ItemType == ItemType.ItemType_Soul)
			{
				value._0024iRD(_1);
			}
			else
			{
				value._0024IRD(_1);
			}
		}
	}

	protected void _0024TsB(int _1, int _1, bool _1)
	{
		if (!ConfigDataLoader.Instance.IsInnerForceArcaneSkill(_1))
		{
			return;
		}
		int innerForceArcaneSkillPreSkill = ConfigDataLoader.Instance.GetInnerForceArcaneSkillPreSkill(_1);
		if (!ConfigDataLoader.Instance.IsInnerForceArcaneSkill(innerForceArcaneSkillPreSkill))
		{
			return;
		}
		_0024gQB("[ES] OnArcaneSkillLearn charId:{0} arcane skill from:{1} upgrade to:{2}", _1, innerForceArcaneSkillPreSkill, _1);
		foreach (IEquipSeparatorEntity value in m_allEntitys.Values)
		{
			value._0024jRD(_1, innerForceArcaneSkillPreSkill, _1, _1);
		}
	}

	protected void _0024usB(int _1)
	{
		IStaticActor staticActor = m_compCharacterBase._0024qmD(_1);
		if (staticActor == null)
		{
			return;
		}
		foreach (IEquipSeparatorEntity value in m_allEntitys.Values)
		{
			value._0024JRD(_1, staticActor._0024BFC());
		}
	}

	public void _0024msD(EquipSeparatorType _1)
	{
		IEquipSeparatorEntity equipSeparatorEntity = _0024QsB(_1);
		if (equipSeparatorEntity == null)
		{
			_0024HQB("[ES] DeleteESEntity:{0} not exist", _1);
			return;
		}
		_0024vJb._0024mXe(_1);
		m_allNoForeverActivityEntitys.Remove(equipSeparatorEntity._0024nrD());
		m_allEntitys.Remove(_1);
		_0024gQB("[ES] DeleteESEntity:{0} success", _1);
	}
}
