using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.OperatorLog;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompEquipSeparatorBase(IGamePlayerCompOwner p1) : GamePlayerCompBase(p1), IGamePlayerCompEquipSeparatorBase, IGamePlayerComp, IGamePlayerEquipSeparatorBase, IGameEventPipeListener, IEquipSeparatorEntityEnv
{
	protected Dictionary<EquipSeparatorType, IEquipSeparatorEntity> m_allEntitys = new Dictionary<EquipSeparatorType, IEquipSeparatorEntity>(EqualityComparer.s_equipSeparatorTypeComparer);

	protected Dictionary<int, IEquipSeparatorEntity> m_allNoForeverActivityEntitys = new Dictionary<int, IEquipSeparatorEntity>();

	private Dictionary<GameFunctionType, ICustomizedProviderForEquipSeparator> _0024skb = new Dictionary<GameFunctionType, ICustomizedProviderForEquipSeparator>(EqualityComparer.s_funTypeComparer);

	private IEquipSeparatorDataContainerBase _0024Skb;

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
		_0024Skb = _0024NrB()._0024lRd();
		m_compCharacterBase = _0024NrB()._0024aQD<IGamePlayerCompCharacterBase>("Character");
		m_compPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compBasicCtxBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compOperationalActivityBase = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compBagBase = _0024NrB()._0024aQD<IGamePlayerCompBagBase>("Bag");
		m_compFabaoBase = _0024NrB()._0024aQD<IGamePlayerCompFaBaoBase>("FaBao");
		m_compSoulPlanBase = _0024NrB()._0024aQD<IGamePlayerCompSoulPlanBase>("SoulPlan");
		m_compJewelryPlanBase = _0024NrB()._0024aQD<IGamePlayerCompJewelryPlanBase>("JewelryPlan");
		m_operateLog = _0024NrB()._0024bQD().GetOperateLog();
		m_compPipeBase._0024RtD(this);
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		m_compOperationalActivityBase.EventOnOperationalActivityStarted += (ILBOperationalActivityBase p1) =>
		{
			if (p1._0024fke() == OperationalActivityType.OperationalActivityType_RelicBattle)
			{
				_0024OrB("[ES] OnActiveTaskActivityStart trigge ESEntity:{0} delete.", EquipSeparatorType.EquipSeparatorType_RelicBattle);
				_0024YSB(EquipSeparatorType.EquipSeparatorType_RelicBattle);
			}
		};
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity += (ILBOperationalActivityBase p1) =>
		{
			IEquipSeparatorEntity equipSeparatorEntity = _0024ZSB(p1._0024eke());
			if (equipSeparatorEntity != null)
			{
				_0024OrB("[ES] OnActiveTaskActivityRemoved activityId:{0} trigge ESEntity delete.", p1._0024eke());
				_0024YSB(equipSeparatorEntity._0024NsD());
			}
		};
		_0024xSB();
		return true;
	}

	public override bool _0024Mwd()
	{
		if (!base._0024Mwd())
		{
			return false;
		}
		return true;
	}

	public override void _0024Bxd()
	{
		base._0024Bxd();
		if (m_compOperationalActivityBase == null)
		{
			return;
		}
		m_compOperationalActivityBase.EventOnOperationalActivityStarted -= (ILBOperationalActivityBase p1) =>
		{
			if (p1._0024fke() == OperationalActivityType.OperationalActivityType_RelicBattle)
			{
				_0024OrB("[ES] OnActiveTaskActivityStart trigge ESEntity:{0} delete.", EquipSeparatorType.EquipSeparatorType_RelicBattle);
				_0024YSB(EquipSeparatorType.EquipSeparatorType_RelicBattle);
			}
		};
		m_compOperationalActivityBase.EventOnRuntimeRemoveOperationActivity -= (ILBOperationalActivityBase p1) =>
		{
			IEquipSeparatorEntity equipSeparatorEntity = _0024ZSB(p1._0024eke());
			if (equipSeparatorEntity != null)
			{
				_0024OrB("[ES] OnActiveTaskActivityRemoved activityId:{0} trigge ESEntity delete.", p1._0024eke());
				_0024YSB(equipSeparatorEntity._0024NsD());
			}
		};
	}

	public List<PlayerTeamBattleFormationInfo.ReInforceItem> _0024TOE(EquipSeparatorType p1)
	{
		EquipSeparatorEntityInfo equipSeparatorEntityInfo = _0024Skb._0024aze(p1);
		if (equipSeparatorEntityInfo != null)
		{
			return equipSeparatorEntityInfo.ReInforceItems.ConvertAll((PlayerTeamBattleFormationInfo.ReInforceItem reInforceItem) => reInforceItem._0024KKB());
		}
		return new List<PlayerTeamBattleFormationInfo.ReInforceItem>();
	}

	public void _0024uOE(EquipSeparatorType p1, List<PlayerTeamBattleFormationInfo.ReInforceItem> p2)
	{
		EquipSeparatorEntityInfo equipSeparatorEntityInfo = _0024Skb._0024aze(p1);
		if (equipSeparatorEntityInfo == null)
		{
			if (p2.Count == 0)
			{
				return;
			}
			equipSeparatorEntityInfo = new EquipSeparatorEntityInfo(p1);
			_0024ySB(equipSeparatorEntityInfo)._0024PsD();
		}
		equipSeparatorEntityInfo.ReInforceItems = p2.ConvertAll((PlayerTeamBattleFormationInfo.ReInforceItem reInforceItem) => reInforceItem._0024KKB());
		_0024Skb._0024Bze(equipSeparatorEntityInfo);
	}

	public bool _0024AtD(EquipSeparatorType p1, out int p2)
	{
		if (!_0024btD(p1, out p2))
		{
			return false;
		}
		return true;
	}

	public bool _0024btD(EquipSeparatorType p1, out int p2)
	{
		p2 = 0;
		ConfigDataEquipSeparatorTypeInfo configDataEquipSeparatorTypeInfo = ConfigDataLoader.Instance.GetConfigDataEquipSeparatorTypeInfo((int)p1);
		if (configDataEquipSeparatorTypeInfo == null)
		{
			p2 = 14620;
			return false;
		}
		if (configDataEquipSeparatorTypeInfo.SaveType == 1)
		{
			if (configDataEquipSeparatorTypeInfo.ActivityIds.Count <= 0)
			{
				p2 = 6906;
				return false;
			}
			int p3 = configDataEquipSeparatorTypeInfo.ActivityIds.get_Item(0);
			ILBOperationalActivityBase iLBOperationalActivityBase = m_compOperationalActivityBase._0024XZD(p3);
			if (iLBOperationalActivityBase == null)
			{
				p2 = 6906;
				return false;
			}
			if (!iLBOperationalActivityBase._0024ike(m_compBasicCtxBase._0024PUd()))
			{
				p2 = 6950;
				return false;
			}
		}
		return true;
	}

	protected bool _0024wSB(EquipSeparatorType p1, out int p2)
	{
		if (!_0024btD(p1, out p2))
		{
			return false;
		}
		if (_0024zSB(p1) == null)
		{
			p2 = 14621;
			return false;
		}
		return true;
	}

	public bool _0024BtD(EquipSeparatorType p1, out int p2)
	{
		return _0024wSB(p1, out p2);
	}

	public bool _0024ctD(EquipSeparatorType p1, int p2, out int p3)
	{
		if (!_0024wSB(p1, out p3))
		{
			return false;
		}
		if (m_compCharacterBase._0024snD(p2) == null)
		{
			p3 = 14623;
			return false;
		}
		if (!_0024zSB(p1)._0024qsD(p2, out p3))
		{
			return false;
		}
		return true;
	}

	public bool _0024CtD(EquipSeparatorType p1, int p2, int p3, bool p4, bool p5, out int p6)
	{
		if (!_0024wSB(p1, out p6))
		{
			return false;
		}
		return _0024zSB(p1)._0024ssD(p2, p3, p4, p5, out p6);
	}

	public bool _0024dtD(EquipSeparatorType p1, int p2, out int p3, out int p4, out List<int> p5, out List<int> p6)
	{
		if (!_0024wSB(p1, out var _))
		{
			p3 = 0;
			p4 = 0;
			p5 = null;
			p6 = null;
			return false;
		}
		return _0024zSB(p1)._0024usD(p2, out p3, out p4, out p5, out p6);
	}

	public bool _0024DtD(EquipSeparatorType p1, int p2)
	{
		if (!_0024wSB(p1, out var _))
		{
			return false;
		}
		return _0024zSB(p1)._0024UsD(p2);
	}

	public bool _0024etD(EquipSeparatorType p1, int p2, int p3, long p4, bool p5, out int p6)
	{
		if (!_0024wSB(p1, out p6))
		{
			return false;
		}
		if (p5)
		{
			InstanceBagItem instanceBagItem = m_compBagBase._0024LiD<InstanceBagItem>(p4);
			if (instanceBagItem == null)
			{
				p6 = 3504;
				return false;
			}
			if (instanceBagItem.m_count < 1)
			{
				p6 = 3502;
				return false;
			}
			if (ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(instanceBagItem.m_itemId) == null)
			{
				p6 = 3504;
				return false;
			}
		}
		return _0024zSB(p1)._0024VsD(p2, p3, p4, p5, out p6);
	}

	public bool _0024EtD(EquipSeparatorType p1, int p2, long p3, int p4, bool p5, out int p6)
	{
		if (!_0024wSB(p1, out p6))
		{
			return false;
		}
		if (p5)
		{
			SoulItemInfo soulItemInfo = m_compBagBase._0024LiD<SoulItemInfo>(p3);
			if (soulItemInfo == null || soulItemInfo.m_count < 1)
			{
				p6 = 3708;
				return false;
			}
		}
		return _0024zSB(p1)._0024WsD(p2, p3, p4, p5, out p6);
	}

	public bool _0024ftD(EquipSeparatorType p1, int p2, int p3, int p4, bool p5, out int p6)
	{
		if (!_0024wSB(p1, out p6))
		{
			return false;
		}
		if (!m_compFabaoBase._0024XtD(out p6))
		{
			return false;
		}
		IFaBaoActor faBaoActor = m_compFabaoBase._0024YtD(p3);
		if (faBaoActor == null)
		{
			p6 = 13000;
			return false;
		}
		if (!faBaoActor._0024rOC())
		{
			p6 = 13003;
			return false;
		}
		if (!faBaoActor._0024Iqd(p4, out p6))
		{
			return false;
		}
		return _0024zSB(p1)._0024XsD(p2, p3, p4, p5, out p6);
	}

	public bool _0024FtD(EquipSeparatorType p1, int p2, int p3, out int p4)
	{
		if (!_0024wSB(p1, out p4))
		{
			return false;
		}
		return _0024zSB(p1)._0024YsD(p2, p3, out p4);
	}

	public bool _0024gtD(EquipSeparatorType p1, int p2, int p3, out int p4)
	{
		if (!_0024wSB(p1, out p4))
		{
			return false;
		}
		if (m_compSoulPlanBase._0024ube(p3) == null)
		{
			p4 = 9001;
			return false;
		}
		return _0024zSB(p1)._0024ZsD(p2, p3, out p4);
	}

	public bool _0024GtD(EquipSeparatorType p1, int p2, int p3, out int p4)
	{
		if (!_0024wSB(p1, out p4))
		{
			return false;
		}
		if (m_compJewelryPlanBase._0024vCe(p2, p3) == null)
		{
			p4 = 12501;
			return false;
		}
		return _0024zSB(p1)._0024ASD(p2, p3, out p4);
	}

	public bool _0024htD(EquipSeparatorType p1, int p2, bool p3, ref int p4, int p5, out int p6)
	{
		if (!_0024wSB(p1, out p6))
		{
			return false;
		}
		return _0024zSB(p1)._0024cSD(p2, p3, ref p4, p5, out p6);
	}

	public int _0024HtD(EquipSeparatorType p1, int p2)
	{
		if (!_0024wSB(p1, out var _))
		{
			return 0;
		}
		return _0024zSB(p1)._0024dSD(p2);
	}

	public InstanceBagItem _0024itD(EquipSeparatorType p1, List<InstanceBagItem> p2)
	{
		if (!_0024wSB(p1, out var _))
		{
			return null;
		}
		return _0024zSB(p1)._0024bSD(p2);
	}

	public IStaticActor _0024ItD(EquipSeparatorType p1, int p2)
	{
		return _0024zSB(p1)?._0024DSD(p2);
	}

	public List<int> _0024jtD(EquipSeparatorType p1)
	{
		IEquipSeparatorEntity equipSeparatorEntity = _0024zSB(p1);
		if (equipSeparatorEntity == null)
		{
			return new List<int>();
		}
		return equipSeparatorEntity._0024gSD().ToList();
	}

	public void _0024JtD(EquipSeparatorType p1)
	{
		_0024YSB(p1);
	}

	public bool _0024ktD(EquipSeparatorType p1)
	{
		return _0024zSB(p1) != null;
	}

	public IEnumerable<IStaticActor> _0024KtD(EquipSeparatorType p1)
	{
		IEquipSeparatorEntity equipSeparatorEntity = _0024zSB(p1);
		if (equipSeparatorEntity == null)
		{
			return new List<IStaticActor>();
		}
		return equipSeparatorEntity._0024jSD();
	}

	public bool _0024ltD(EquipSeparatorType p1, int p2)
	{
		return _0024zSB(p1)?._0024hSD(p2) ?? false;
	}

	public ConfigDataEquipSeparatorKongFuSetupInfo _0024LtD(EquipSeparatorType p1, int p2)
	{
		return _0024zSB(p1)?._0024iSD(p2);
	}

	public void _0024mtD(EquipSeparatorType p1, int p2)
	{
		_0024zSB(p1)?._0024vsD(p2);
	}

	public void _0024MtD(EquipSeparatorType p1, int p2, int p3, bool p4)
	{
		IEquipSeparatorEntity equipSeparatorEntity = _0024zSB(p1);
		if (equipSeparatorEntity != null && equipSeparatorEntity._0024UsD(p2) && ConfigDataLoader.Instance.IsInnerForceArcaneSkill(p3))
		{
			int innerForceArcaneSkillPreSkill = ConfigDataLoader.Instance.GetInnerForceArcaneSkillPreSkill(p3);
			if (ConfigDataLoader.Instance.IsInnerForceArcaneSkill(innerForceArcaneSkillPreSkill))
			{
				equipSeparatorEntity._0024lSD(p2, innerForceArcaneSkillPreSkill, p3, p4);
			}
		}
	}

	public void _0024ntD(ICustomizedProviderForEquipSeparator p1)
	{
		if (p1 != null)
		{
			GameFunctionType gameFunctionType = p1._0024OtD();
			if (gameFunctionType != GameFunctionType.GameFunctionType_None && !_0024skb.ContainsKey(gameFunctionType))
			{
				_0024skb.set_Item(gameFunctionType, p1);
			}
		}
	}

	public ICustomizedProviderForEquipSeparator _0024NtD(GameFunctionType p1)
	{
		if (!_0024skb.TryGetValue(p1, out var value))
		{
			return null;
		}
		return value;
	}

	private void _0024WSB(EquipSeparatorEntityInfo p1)
	{
		if (p1 != null)
		{
			_0024Skb._0024Bze(p1);
		}
	}

	private void _0024xSB()
	{
		m_allEntitys.Clear();
		m_allNoForeverActivityEntitys.Clear();
		foreach (EquipSeparatorEntityInfo item in _0024Skb._0024ZYe())
		{
			_0024XSB(item);
		}
	}

	protected IEquipSeparatorEntity _0024XSB(EquipSeparatorEntityInfo p1)
	{
		EquipSeparatorEntity equipSeparatorEntity = EquipSeparatorEntity._0024aSB(p1, (EquipSeparatorEntityInfo equipSeparatorEntityInfo) =>
		{
			if (equipSeparatorEntityInfo != null)
			{
				_0024Skb._0024Bze(equipSeparatorEntityInfo);
			}
		}, this);
		if (equipSeparatorEntity == null)
		{
			return null;
		}
		m_allEntitys.set_Item(equipSeparatorEntity._0024NsD(), (IEquipSeparatorEntity)equipSeparatorEntity);
		int num = equipSeparatorEntity._0024psD();
		if (num > 0)
		{
			m_allNoForeverActivityEntitys.set_Item(num, (IEquipSeparatorEntity)equipSeparatorEntity);
		}
		return equipSeparatorEntity;
	}

	protected IEquipSeparatorEntity _0024ySB(EquipSeparatorEntityInfo p1)
	{
		if (_0024zSB(p1.ESType) != null)
		{
			_0024qrB("[ES] AddESEntity:{0} already exist", p1.ESType);
			return null;
		}
		if (!_0024Skb._0024Aze(p1))
		{
			_0024qrB("[ES] AddESEntity:{0} add to DC failed", p1.ESType);
			return null;
		}
		return _0024XSB(p1);
	}

	protected void _0024YSB(EquipSeparatorType p1)
	{
		IEquipSeparatorEntity equipSeparatorEntity = _0024zSB(p1);
		if (equipSeparatorEntity == null)
		{
			_0024OrB("[ES] DeleteESEntity:{0} not exist", p1);
			return;
		}
		if (equipSeparatorEntity._0024osD())
		{
			_0024qrB("[ES] DeleteESEntity:{0} is a forever save entity, cant delete", p1);
			return;
		}
		_0024Skb._0024bze(p1);
		int num = equipSeparatorEntity._0024psD();
		if (num > 0)
		{
			m_allNoForeverActivityEntitys.Remove(num);
		}
		m_allEntitys.Remove(p1);
		_0024OrB("[ES] DeleteESEntity:{0} success", p1);
	}

	protected IEquipSeparatorEntity _0024zSB(EquipSeparatorType p1)
	{
		IEquipSeparatorEntity value = null;
		if (!m_allEntitys.TryGetValue(p1, out value))
		{
			return null;
		}
		return value;
	}

	protected IEquipSeparatorEntity _0024ZSB(int p1)
	{
		if (p1 <= 0)
		{
			return null;
		}
		IEquipSeparatorEntity value = null;
		if (!m_allNoForeverActivityEntitys.TryGetValue(p1, out value))
		{
			return null;
		}
		return value;
	}

	public ICustomizedProviderForEquipSeparator _0024MSD(GameFunctionType p1)
	{
		return _0024NtD(p1);
	}

	public int _0024nSD()
	{
		return m_compBasicCtxBase._0024wjD();
	}

	public IStaticActor _0024NSD(int p1)
	{
		return m_compCharacterBase._0024snD(p1);
	}

	public IEnumerable<IStaticActor> _0024oSD()
	{
		return m_compCharacterBase._0024SnD();
	}

	public IFaBaoActor _0024OSD(int p1)
	{
		return m_compFabaoBase._0024YtD(p1);
	}

	public T _0024pSD<T>(long p1) where T : BagItem
	{
		return m_compBagBase._0024LiD<T>(p1);
	}

	public IEnumerable<T> _0024PSD<T>(ItemType p1, int p2) where T : BagItem
	{
		return m_compBagBase._0024MiD<T>(p1, p2);
	}

	public SoulPlanInfo _0024qSD(int p1)
	{
		return m_compSoulPlanBase._0024ube(p1);
	}

	public JewelryPlanInfo _0024QSD(int p1, int p2)
	{
		return m_compJewelryPlanBase._0024vCe(p1, p2);
	}

	public void _0024rSD(GameEventIdDefine p1, EquipSeparatorType p2, int p3, int p4)
	{
		if (p1 == GameEventIdDefine.EquipSeparator_Reset || p1 == GameEventIdDefine.EquipSeparator_CharChanged)
		{
			m_compPipeBase._0024StD(new GameEventDefault(p1, (int)p2, p3, p4));
		}
	}

	protected void _0024atB(ILBOperationalActivityBase p1)
	{
		if (p1._0024fke() == OperationalActivityType.OperationalActivityType_RelicBattle)
		{
			_0024OrB("[ES] OnActiveTaskActivityStart trigge ESEntity:{0} delete.", EquipSeparatorType.EquipSeparatorType_RelicBattle);
			_0024YSB(EquipSeparatorType.EquipSeparatorType_RelicBattle);
		}
	}

	protected void _0024AtB(ILBOperationalActivityBase p1)
	{
		IEquipSeparatorEntity equipSeparatorEntity = _0024ZSB(p1._0024eke());
		if (equipSeparatorEntity != null)
		{
			_0024OrB("[ES] OnActiveTaskActivityRemoved activityId:{0} trigge ESEntity delete.", p1._0024eke());
			_0024YSB(equipSeparatorEntity._0024NsD());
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
			GameEventIdDefine.CharacterAdd,
			GameEventIdDefine.ItemRemove,
			GameEventIdDefine.CharacterLearnSkill,
			GameEventIdDefine.CharacterStarUp
		};
	}

	public virtual void OnEvent(GameEvent p1)
	{
		switch (p1.m_eventId)
		{
		case GameEventIdDefine.CharacterAdd:
			if (p1 is GameEventDefault gameEventDefault3)
			{
				_0024btB(gameEventDefault3.m_p1);
			}
			break;
		case GameEventIdDefine.ItemRemove:
			if (p1 is ObjectGameEvent objectGameEvent)
			{
				int num = objectGameEvent._0024HHb<int>(0);
				int num2 = objectGameEvent._0024HHb<int>(1);
				long num3 = objectGameEvent._0024HHb<long>(2);
				if (num > 0 && num2 == 1 && num3 > 0)
				{
					_0024BtB(num3, num2, num);
				}
			}
			break;
		case GameEventIdDefine.CharacterLearnSkill:
			if (p1 is GameEventDefault gameEventDefault2)
			{
				_0024ctB(gameEventDefault2.m_p1, gameEventDefault2.m_p2, gameEventDefault2.m_p3 == 1);
			}
			break;
		case GameEventIdDefine.CharacterStarUp:
			if (p1 is GameEventDefault gameEventDefault)
			{
				_0024CtB(gameEventDefault.m_p1);
			}
			break;
		}
	}

	private void _0024btB(int p1)
	{
		if (m_compCharacterBase._0024snD(p1) == null)
		{
			return;
		}
		_0024OrB("[ES] OnNewCharacterNotify have a new character:{0}", p1);
		foreach (IEquipSeparatorEntity value in m_allEntitys.Values)
		{
			value._0024JSD(p1);
		}
	}

	protected void _0024BtB(long p1, int p2, int p3)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p3);
		if (configDataItemInfo == null || (configDataItemInfo.ItemType != ItemType.ItemType_Soul && configDataItemInfo.ItemType != ItemType.ItemType_EnchantmentScroll))
		{
			return;
		}
		_0024OrB("[ES] OnSoulOrScrollRemovedNotify recv a removed notification. type:{0} instanceId:{1}", configDataItemInfo.ItemType, p1);
		foreach (IEquipSeparatorEntity value in m_allEntitys.Values)
		{
			if (configDataItemInfo.ItemType == ItemType.ItemType_Soul)
			{
				value._0024kSD(p1);
			}
			else
			{
				value._0024KSD(p1);
			}
		}
	}

	protected void _0024ctB(int p1, int p2, bool p3)
	{
		if (!ConfigDataLoader.Instance.IsInnerForceArcaneSkill(p2))
		{
			return;
		}
		int innerForceArcaneSkillPreSkill = ConfigDataLoader.Instance.GetInnerForceArcaneSkillPreSkill(p2);
		if (!ConfigDataLoader.Instance.IsInnerForceArcaneSkill(innerForceArcaneSkillPreSkill))
		{
			return;
		}
		_0024OrB("[ES] OnArcaneSkillLearn charId:{0} arcane skill from:{1} upgrade to:{2}", p1, innerForceArcaneSkillPreSkill, p2);
		foreach (IEquipSeparatorEntity value in m_allEntitys.Values)
		{
			value._0024lSD(p1, innerForceArcaneSkillPreSkill, p2, p3);
		}
	}

	protected void _0024CtB(int p1)
	{
		IStaticActor staticActor = m_compCharacterBase._0024snD(p1);
		if (staticActor == null)
		{
			return;
		}
		foreach (IEquipSeparatorEntity value in m_allEntitys.Values)
		{
			value._0024LSD(p1, staticActor._0024xgC());
		}
	}

	public void _0024otD(EquipSeparatorType p1)
	{
		IEquipSeparatorEntity equipSeparatorEntity = _0024zSB(p1);
		if (equipSeparatorEntity == null)
		{
			_0024qrB("[ES] DeleteESEntity:{0} not exist", p1);
			return;
		}
		_0024Skb._0024bze(p1);
		m_allNoForeverActivityEntitys.Remove(equipSeparatorEntity._0024psD());
		m_allEntitys.Remove(p1);
		_0024OrB("[ES] DeleteESEntity:{0} success", p1);
	}
}
