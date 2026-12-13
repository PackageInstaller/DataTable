using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompEquipSeparatorBase(IGamePlayerCompOwner _1) : GamePlayerCompBase(_1), IGamePlayerCompEquipSeparatorBase, IGamePlayerComp, IGamePlayerEquipSeparatorBase, IGameEventPipeListener, IEquipSeparatorEntityEnv
{
	protected Dictionary<EquipSeparatorType, IEquipSeparatorEntity> m_allEntitys = new Dictionary<EquipSeparatorType, IEquipSeparatorEntity>(EqualityComparer.s_equipSeparatorTypeComparer);

	protected Dictionary<int, IEquipSeparatorEntity> m_allNoForeverActivityEntitys = new Dictionary<int, IEquipSeparatorEntity>();

	private Dictionary<GameFunctionType, ICustomizedProviderForEquipSeparator> _0024UHb = new Dictionary<GameFunctionType, ICustomizedProviderForEquipSeparator>(EqualityComparer.s_funTypeComparer);

	private IEquipSeparatorDataContainerBase _0024vHb;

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
		_0024vHb = _0024kPB()._0024gmd();
		m_compCharacterBase = _0024kPB()._0024ikD<IGamePlayerCompCharacterBase>("Character");
		m_compPipeBase = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compBasicCtxBase = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compOperationalActivityBase = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compBagBase = _0024kPB()._0024ikD<IGamePlayerCompBagBase>("Bag");
		m_compFabaoBase = _0024kPB()._0024ikD<IGamePlayerCompFaBaoBase>("FaBao");
		m_compSoulPlanBase = _0024kPB()._0024ikD<IGamePlayerCompSoulPlanBase>("SoulPlan");
		m_compJewelryPlanBase = _0024kPB()._0024ikD<IGamePlayerCompJewelryPlanBase>("JewelryPlan");
		m_operateLog = _0024kPB()._0024jkD().GetOperateLog();
		m_compPipeBase._0024ZMD(this);
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		m_compOperationalActivityBase.EventOnOperationalActivityStarted += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024eCe() == OperationalActivityType.OperationalActivityType_RelicBattle)
			{
				_0024lPB("[ES] OnActiveTaskActivityStart trigge ESEntity:{0} delete.", EquipSeparatorType.EquipSeparatorType_RelicBattle);
				_0024vrB(EquipSeparatorType.EquipSeparatorType_RelicBattle);
			}
		};
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			IEquipSeparatorEntity equipSeparatorEntity = _0024wrB(iLBOperationalActivityBase._0024dCe());
			if (equipSeparatorEntity != null)
			{
				_0024lPB("[ES] OnActiveTaskActivityRemoved activityId:{0} trigge ESEntity delete.", iLBOperationalActivityBase._0024dCe());
				_0024vrB(equipSeparatorEntity._0024VLD());
			}
		};
		_0024TrB();
		return true;
	}

	public override bool _0024GQd()
	{
		if (!base._0024GQd())
		{
			return false;
		}
		return true;
	}

	public override void _0024Vrd()
	{
		base._0024Vrd();
		if (m_compOperationalActivityBase == null)
		{
			return;
		}
		m_compOperationalActivityBase.EventOnOperationalActivityStarted -= (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024eCe() == OperationalActivityType.OperationalActivityType_RelicBattle)
			{
				_0024lPB("[ES] OnActiveTaskActivityStart trigge ESEntity:{0} delete.", EquipSeparatorType.EquipSeparatorType_RelicBattle);
				_0024vrB(EquipSeparatorType.EquipSeparatorType_RelicBattle);
			}
		};
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity -= (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			IEquipSeparatorEntity equipSeparatorEntity = _0024wrB(iLBOperationalActivityBase._0024dCe());
			if (equipSeparatorEntity != null)
			{
				_0024lPB("[ES] OnActiveTaskActivityRemoved activityId:{0} trigge ESEntity delete.", iLBOperationalActivityBase._0024dCe());
				_0024vrB(equipSeparatorEntity._0024VLD());
			}
		};
	}

	public bool _0024IMD(EquipSeparatorType _1, out int _1)
	{
		if (!_0024jMD(_1, out _1))
		{
			return false;
		}
		return true;
	}

	public bool _0024jMD(EquipSeparatorType _1, out int _1)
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
			ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024eTD(num);
			if (iLBOperationalActivityBase == null)
			{
				_1 = 6906;
				return false;
			}
			if (!iLBOperationalActivityBase._0024hCe(m_compBasicCtxBase._0024Jpd()))
			{
				_1 = 6950;
				return false;
			}
		}
		return true;
	}

	protected bool _0024SrB(EquipSeparatorType _1, out int _1)
	{
		if (!_0024jMD(_1, out _1))
		{
			return false;
		}
		if (_0024VrB(_1) == null)
		{
			_1 = 14621;
			return false;
		}
		return true;
	}

	public bool _0024JMD(EquipSeparatorType _1, out int _1)
	{
		return _0024SrB(_1, out _1);
	}

	public bool _0024kMD(EquipSeparatorType _1, int _1, out int _1)
	{
		if (!_0024SrB(_1, out _1))
		{
			return false;
		}
		if (m_compCharacterBase._0024ahD(_1) == null)
		{
			_1 = 14623;
			return false;
		}
		if (!_0024VrB(_1)._0024yLD(_1, out _1))
		{
			return false;
		}
		return true;
	}

	public bool _0024KMD(EquipSeparatorType _1, int _1, int _1, bool _1, bool _1, out int _1)
	{
		if (!_0024SrB(_1, out _1))
		{
			return false;
		}
		return _0024VrB(_1)._0024amD(_1, _1, _1, _1, out _1);
	}

	public bool _0024lMD(EquipSeparatorType _1, int _1, out int _1, out int _1, out List<int> _1, out List<int> _1)
	{
		if (!_0024SrB(_1, out var _))
		{
			_1 = 0;
			_1 = 0;
			_1 = null;
			_1 = null;
			return false;
		}
		return _0024VrB(_1)._0024cmD(_1, out _1, out _1, out _1, out _1);
	}

	public bool _0024LMD(EquipSeparatorType _1, int _1)
	{
		if (!_0024SrB(_1, out var _))
		{
			return false;
		}
		return _0024VrB(_1)._0024CmD(_1);
	}

	public bool _0024mMD(EquipSeparatorType _1, int _1, int _1, long _1, bool _1, out int _1)
	{
		if (!_0024SrB(_1, out _1))
		{
			return false;
		}
		if (_1)
		{
			InstanceBagItem instanceBagItem = m_compBagBase._0024lcD<InstanceBagItem>(_1);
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
		return _0024VrB(_1)._0024DmD(_1, _1, _1, _1, out _1);
	}

	public bool _0024MMD(EquipSeparatorType _1, int _1, long _1, int _1, bool _1, out int _1)
	{
		if (!_0024SrB(_1, out _1))
		{
			return false;
		}
		if (_1)
		{
			SoulItemInfo soulItemInfo = m_compBagBase._0024lcD<SoulItemInfo>(_1);
			if (soulItemInfo == null || soulItemInfo.m_count < 1)
			{
				_1 = 3708;
				return false;
			}
		}
		return _0024VrB(_1)._0024EmD(_1, _1, _1, _1, out _1);
	}

	public bool _0024nMD(EquipSeparatorType _1, int _1, int _1, int _1, bool _1, out int _1)
	{
		if (!_0024SrB(_1, out _1))
		{
			return false;
		}
		if (!m_compFabaoBase._0024FnD(out _1))
		{
			return false;
		}
		IFaBaoActor faBaoActor = m_compFabaoBase._0024GnD(_1);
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
		if (!faBaoActor._0024DKd(_1, out _1))
		{
			return false;
		}
		return _0024VrB(_1)._0024FmD(_1, _1, _1, _1, out _1);
	}

	public bool _0024NMD(EquipSeparatorType _1, int _1, int _1, out int _1)
	{
		if (!_0024SrB(_1, out _1))
		{
			return false;
		}
		return _0024VrB(_1)._0024GmD(_1, _1, out _1);
	}

	public bool _0024oMD(EquipSeparatorType _1, int _1, int _1, out int _1)
	{
		if (!_0024SrB(_1, out _1))
		{
			return false;
		}
		if (m_compSoulPlanBase._0024AvD(_1) == null)
		{
			_1 = 9001;
			return false;
		}
		return _0024VrB(_1)._0024HmD(_1, _1, out _1);
	}

	public bool _0024OMD(EquipSeparatorType _1, int _1, int _1, out int _1)
	{
		if (!_0024SrB(_1, out _1))
		{
			return false;
		}
		if (m_compJewelryPlanBase._0024BWD(_1, _1) == null)
		{
			_1 = 12501;
			return false;
		}
		return _0024VrB(_1)._0024ImD(_1, _1, out _1);
	}

	public bool _0024pMD(EquipSeparatorType _1, int _1, bool _1, ref int _1, int _1, out int _1)
	{
		if (!_0024SrB(_1, out _1))
		{
			return false;
		}
		return _0024VrB(_1)._0024kmD(_1, _1, ref _1, _1, out _1);
	}

	public int _0024PMD(EquipSeparatorType _1, int _1)
	{
		if (!_0024SrB(_1, out var _))
		{
			return 0;
		}
		return _0024VrB(_1)._0024lmD(_1);
	}

	public InstanceBagItem _0024qMD(EquipSeparatorType _1, List<InstanceBagItem> _1)
	{
		if (!_0024SrB(_1, out var _))
		{
			return null;
		}
		return _0024VrB(_1)._0024jmD(_1);
	}

	public IStaticActor _0024QMD(EquipSeparatorType _1, int _1)
	{
		return _0024VrB(_1)?._0024LmD(_1);
	}

	public List<int> _0024rMD(EquipSeparatorType _1)
	{
		IEquipSeparatorEntity equipSeparatorEntity = _0024VrB(_1);
		if (equipSeparatorEntity == null)
		{
			return new List<int>();
		}
		return equipSeparatorEntity._0024omD().ToList();
	}

	public void _0024RMD(EquipSeparatorType _1)
	{
		_0024vrB(_1);
	}

	public bool _0024sMD(EquipSeparatorType _1)
	{
		return _0024VrB(_1) != null;
	}

	public IEnumerable<IStaticActor> _0024SMD(EquipSeparatorType _1)
	{
		IEquipSeparatorEntity equipSeparatorEntity = _0024VrB(_1);
		if (equipSeparatorEntity == null)
		{
			return new List<IStaticActor>();
		}
		return equipSeparatorEntity._0024rmD();
	}

	public bool _0024tMD(EquipSeparatorType _1, int _1)
	{
		return _0024VrB(_1)?._0024pmD(_1) ?? false;
	}

	public ConfigDataEquipSeparatorKongFuSetupInfo _0024TMD(EquipSeparatorType _1, int _1)
	{
		return _0024VrB(_1)?._0024qmD(_1);
	}

	public void _0024uMD(EquipSeparatorType _1, int _1)
	{
		_0024VrB(_1)?._0024dmD(_1);
	}

	public void _0024UMD(EquipSeparatorType _1, int _1, int _1, bool _1)
	{
		IEquipSeparatorEntity equipSeparatorEntity = _0024VrB(_1);
		if (equipSeparatorEntity != null && equipSeparatorEntity._0024CmD(_1) && ConfigDataLoader.Instance.IsInnerForceArcaneSkill(_1))
		{
			int innerForceArcaneSkillPreSkill = ConfigDataLoader.Instance.GetInnerForceArcaneSkillPreSkill(_1);
			if (ConfigDataLoader.Instance.IsInnerForceArcaneSkill(innerForceArcaneSkillPreSkill))
			{
				equipSeparatorEntity._0024tmD(_1, innerForceArcaneSkillPreSkill, _1, _1);
			}
		}
	}

	public void _0024vMD(ICustomizedProviderForEquipSeparator _1)
	{
		if (_1 != null)
		{
			GameFunctionType gameFunctionType = _1._0024WMD();
			if (gameFunctionType != GameFunctionType.GameFunctionType_None && !_0024UHb.ContainsKey(gameFunctionType))
			{
				_0024UHb.set_Item(gameFunctionType, _1);
			}
		}
	}

	public ICustomizedProviderForEquipSeparator _0024VMD(GameFunctionType _1)
	{
		if (!_0024UHb.TryGetValue(_1, out var value))
		{
			return null;
		}
		return value;
	}

	private void _0024trB(EquipSeparatorEntityInfo _1)
	{
		if (_1 != null)
		{
			_0024vHb._0024Sre(_1);
		}
	}

	private void _0024TrB()
	{
		m_allEntitys.Clear();
		m_allNoForeverActivityEntitys.Clear();
		foreach (EquipSeparatorEntityInfo item in _0024vHb._0024Qre())
		{
			_0024urB(item);
		}
	}

	protected IEquipSeparatorEntity _0024urB(EquipSeparatorEntityInfo _1)
	{
		EquipSeparatorEntity equipSeparatorEntity = EquipSeparatorEntity._0024WQB(_1, (EquipSeparatorEntityInfo equipSeparatorEntityInfo) =>
		{
			if (equipSeparatorEntityInfo != null)
			{
				_0024vHb._0024Sre(equipSeparatorEntityInfo);
			}
		}, this);
		if (equipSeparatorEntity == null)
		{
			return null;
		}
		m_allEntitys.set_Item(equipSeparatorEntity._0024VLD(), (IEquipSeparatorEntity)equipSeparatorEntity);
		int num = equipSeparatorEntity._0024xLD();
		if (num > 0)
		{
			m_allNoForeverActivityEntitys.set_Item(num, (IEquipSeparatorEntity)equipSeparatorEntity);
		}
		return equipSeparatorEntity;
	}

	protected IEquipSeparatorEntity _0024UrB(EquipSeparatorEntityInfo _1)
	{
		if (_0024VrB(_1.ESType) != null)
		{
			_0024MPB("[ES] AddESEntity:{0} already exist", _1.ESType);
			return null;
		}
		if (!_0024vHb._0024Rre(_1))
		{
			_0024MPB("[ES] AddESEntity:{0} add to DC failed", _1.ESType);
			return null;
		}
		return _0024urB(_1);
	}

	protected void _0024vrB(EquipSeparatorType _1)
	{
		IEquipSeparatorEntity equipSeparatorEntity = _0024VrB(_1);
		if (equipSeparatorEntity == null)
		{
			_0024lPB("[ES] DeleteESEntity:{0} not exist", _1);
			return;
		}
		if (equipSeparatorEntity._0024wLD())
		{
			_0024MPB("[ES] DeleteESEntity:{0} is a forever save entity, cant delete", _1);
			return;
		}
		_0024vHb._0024sre(_1);
		int num = equipSeparatorEntity._0024xLD();
		if (num > 0)
		{
			m_allNoForeverActivityEntitys.Remove(num);
		}
		m_allEntitys.Remove(_1);
		_0024lPB("[ES] DeleteESEntity:{0} success", _1);
	}

	protected IEquipSeparatorEntity _0024VrB(EquipSeparatorType _1)
	{
		IEquipSeparatorEntity value = null;
		if (!m_allEntitys.TryGetValue(_1, out value))
		{
			return null;
		}
		return value;
	}

	protected IEquipSeparatorEntity _0024wrB(int _1)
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

	public ICustomizedProviderForEquipSeparator _0024UmD(GameFunctionType _1)
	{
		return _0024VMD(_1);
	}

	public int _0024vmD()
	{
		return m_compBasicCtxBase._0024VdD();
	}

	public IStaticActor _0024VmD(int _1)
	{
		return m_compCharacterBase._0024ahD(_1);
	}

	public IEnumerable<IStaticActor> _0024wmD()
	{
		return m_compCharacterBase._0024AhD();
	}

	public IFaBaoActor _0024WmD(int _1)
	{
		return m_compFabaoBase._0024GnD(_1);
	}

	public T _0024xmD<T>(long _1) where T : BagItem
	{
		return m_compBagBase._0024lcD<T>(_1);
	}

	public IEnumerable<T> _0024XmD<T>(ItemType _1, int _1) where T : BagItem
	{
		return m_compBagBase._0024mcD<T>(_1, _1);
	}

	public SoulPlanInfo _0024ymD(int _1)
	{
		return m_compSoulPlanBase._0024AvD(_1);
	}

	public JewelryPlanInfo _0024YmD(int _1, int _1)
	{
		return m_compJewelryPlanBase._0024BWD(_1, _1);
	}

	public void _0024zmD(GameEventIdDefine _1, EquipSeparatorType _1, int _1, int _1)
	{
		if (_1 == GameEventIdDefine.EquipSeparator_Reset || _1 == GameEventIdDefine.EquipSeparator_CharChanged)
		{
			m_compPipeBase._0024AnD(new GameEventDefault(_1, (int)_1, _1, _1));
		}
	}

	protected void _0024WrB(ILBOperationalActivityBase _1)
	{
		if (_1._0024eCe() == OperationalActivityType.OperationalActivityType_RelicBattle)
		{
			_0024lPB("[ES] OnActiveTaskActivityStart trigge ESEntity:{0} delete.", EquipSeparatorType.EquipSeparatorType_RelicBattle);
			_0024vrB(EquipSeparatorType.EquipSeparatorType_RelicBattle);
		}
	}

	protected void _0024xrB(ILBOperationalActivityBase _1)
	{
		IEquipSeparatorEntity equipSeparatorEntity = _0024wrB(_1._0024dCe());
		if (equipSeparatorEntity != null)
		{
			_0024lPB("[ES] OnActiveTaskActivityRemoved activityId:{0} trigge ESEntity delete.", _1._0024dCe());
			_0024vrB(equipSeparatorEntity._0024VLD());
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
				_0024XrB(gameEventDefault3.m_p1);
			}
			break;
		case GameEventIdDefine.ItemRemove:
			if (_1 is ObjectGameEvent objectGameEvent)
			{
				int num = objectGameEvent._0024zGb<int>(0);
				int num2 = objectGameEvent._0024zGb<int>(1);
				long num3 = objectGameEvent._0024zGb<long>(2);
				if (num > 0 && num2 == 1 && num3 > 0)
				{
					_0024yrB(num3, num2, num);
				}
			}
			break;
		case GameEventIdDefine.CharacterLearnSkill:
			if (_1 is GameEventDefault gameEventDefault2)
			{
				_0024YrB(gameEventDefault2.m_p1, gameEventDefault2.m_p2, gameEventDefault2.m_p3 == 1);
			}
			break;
		case GameEventIdDefine.CharacterStarUp:
			if (_1 is GameEventDefault gameEventDefault)
			{
				_0024zrB(gameEventDefault.m_p1);
			}
			break;
		}
	}

	private void _0024XrB(int _1)
	{
		if (m_compCharacterBase._0024ahD(_1) == null)
		{
			return;
		}
		_0024lPB("[ES] OnNewCharacterNotify have a new character:{0}", _1);
		foreach (IEquipSeparatorEntity value in m_allEntitys.Values)
		{
			value._0024RmD(_1);
		}
	}

	protected void _0024yrB(long _1, int _1, int _1)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		if (configDataItemInfo == null || (configDataItemInfo.ItemType != ItemType.ItemType_Soul && configDataItemInfo.ItemType != ItemType.ItemType_EnchantmentScroll))
		{
			return;
		}
		_0024lPB("[ES] OnSoulOrScrollRemovedNotify recv a removed notification. type:{0} instanceId:{1}", configDataItemInfo.ItemType, _1);
		foreach (IEquipSeparatorEntity value in m_allEntitys.Values)
		{
			if (configDataItemInfo.ItemType == ItemType.ItemType_Soul)
			{
				value._0024smD(_1);
			}
			else
			{
				value._0024SmD(_1);
			}
		}
	}

	protected void _0024YrB(int _1, int _1, bool _1)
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
		_0024lPB("[ES] OnArcaneSkillLearn charId:{0} arcane skill from:{1} upgrade to:{2}", _1, innerForceArcaneSkillPreSkill, _1);
		foreach (IEquipSeparatorEntity value in m_allEntitys.Values)
		{
			value._0024tmD(_1, innerForceArcaneSkillPreSkill, _1, _1);
		}
	}

	protected void _0024zrB(int _1)
	{
		IStaticActor staticActor = m_compCharacterBase._0024ahD(_1);
		if (staticActor == null)
		{
			return;
		}
		foreach (IEquipSeparatorEntity value in m_allEntitys.Values)
		{
			value._0024TmD(_1, staticActor._0024FbC());
		}
	}

	public void _0024wMD(EquipSeparatorType _1)
	{
		IEquipSeparatorEntity equipSeparatorEntity = _0024VrB(_1);
		if (equipSeparatorEntity == null)
		{
			_0024MPB("[ES] DeleteESEntity:{0} not exist", _1);
			return;
		}
		_0024vHb._0024sre(_1);
		m_allNoForeverActivityEntitys.Remove(equipSeparatorEntity._0024xLD());
		m_allEntitys.Remove(_1);
		_0024lPB("[ES] DeleteESEntity:{0} success", _1);
	}
}
