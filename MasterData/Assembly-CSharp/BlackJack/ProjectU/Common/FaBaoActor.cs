using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.BattlePower;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class FaBaoActor : IFaBaoActor, ICommonActorFaBao, ICommonActorFaBaoBasic, ICommonActorFaBaoForge, ICommonActorFaBaoSoul, IPropertiesCalculater, IFaBaoActorBasic, IFaBaoActorForge, IFaBaoActorSoul, IFaBaoActorEnchant, IFaBaoActorCompOwner, ICommonActorCompOwner
{
	protected List<ICommonActorComp> m_comps = new List<ICommonActorComp>();

	protected readonly FaBaoInfo m_fabaoInfo;

	protected readonly IFaBaoActorDataContainer m_dc;

	protected readonly IFaBaoActorDCProvider m_dcProvider;

	protected readonly IFaBaoActorEnv m_env;

	protected IActorCompPropertiesCalc m_compPropertiesCalc;

	protected ICommonActorCompBufContainer m_compBufContainerCommon;

	private IPropertiesCalculaterPool _0024fab;

	protected ICommonActorCompFaBao m_compFaBaoCommon;

	protected ICommonActorCompExtraProperties m_compExtraProperties;

	protected IFaBaoActorCompBasic m_compFaBaoBasic;

	protected IFaBaoActorCompForge m_compFaBaoForge;

	protected IFaBaoActorCompSoul m_compFaBaoSoul;

	protected IFaBaoActorCompEnchant m_compFaBaoEnchant;

	public static IFaBaoActor _0024hsb(FaBaoInfo p1, IFaBaoActorEnv p2, Action<FaBaoInfo> p3 = null)
	{
		FaBaoActorDataContainer faBaoActorDataContainer = new FaBaoActorDataContainer(p1);
		if (p3 != null)
		{
			faBaoActorDataContainer._0024gsb(p3);
		}
		FaBaoActorDCProvider p4 = new FaBaoActorDCProvider(faBaoActorDataContainer);
		FaBaoActor faBaoActor = new FaBaoActor(p1, p4, p2, PropertiesCalculaterPoolManager.Instance._0024tw(PropertiesCalculaterType.PropertiesCalculaterType_NoCache, p2: true));
		faBaoActor._0024Hsb();
		return faBaoActor;
	}

	private FaBaoActor(FaBaoInfo p1, IFaBaoActorDCProvider p2, IFaBaoActorEnv p3, IPropertiesCalculaterPool p4)
	{
		m_fabaoInfo = p1;
		m_dcProvider = p2;
		m_env = p3;
		m_dc = m_dcProvider._0024Uqd();
		_0024fab = p4;
	}

	public bool _0024Hsb()
	{
		_0024Isb();
		foreach (ICommonActorComp comp in m_comps)
		{
			if (!comp._0024BoC())
			{
				m_env._0024qQd("Comp:{0} Init Error", comp.GetType());
				return false;
			}
		}
		foreach (ICommonActorComp comp2 in m_comps)
		{
			if (!comp2._0024coC())
			{
				m_env._0024qQd("Comp:{0} Init Error", comp2.GetType());
				return false;
			}
		}
		return true;
	}

	public FaBaoInstanceInfo _0024BQd()
	{
		return InstanceTransformer._0024Vtb(m_fabaoInfo);
	}

	public void _0024cQd()
	{
		m_env._0024pQd("[fabao] id:{0} unlock:{1} level:{2} points:{3} --------", _0024qOC(), _0024rOC(), _0024QOC(), _0024hqd());
		m_env._0024pQd("[fabao] hpMax:{0} physicDefend:{1} magicDefend:{2} attach:{3} spirit:{4} criticalRate:{5}", _0024LGC(PropertiesId.PropertiesId_HpMax_F), _0024LGC(PropertiesId.PropertiesId_PhysicDefend_F), _0024LGC(PropertiesId.PropertiesId_MagicDefend_F), _0024LGC(PropertiesId.PropertiesId_Attack_F), _0024LGC(PropertiesId.PropertiesId_Spirit_F), _0024LGC(PropertiesId.PropertiesId_CriticalRate_F));
		foreach (ConfigDataFaBaoSoulSlotInfo soulSlotInfo in _0024Fqd().SoulSlotInfos)
		{
			if (m_dc._0024FtC(soulSlotInfo.ID, out var p, out var p2))
			{
				if (p2 == FaBaoSoulType.FaBaoSoulType_Point)
				{
					m_env._0024pQd("[fabao]soul slotId:{0} unLock:{1} type:{2} pointLevel:{3}", p.SlotId, p.Unlock, p2, p.PointLevel);
				}
				else
				{
					m_env._0024pQd("[fabao] soul slotId:{0} unLock:{1} type:{2} linbaoHBId:{3} linbaoId:{4}", p.SlotId, p.Unlock, p2, p.LinbaoHandBookId, p.LinbaoId);
				}
			}
		}
		ConfigDataFaBaoLevelInfo levelInfo = _0024Fqd().GetLevelInfo(_0024QOC());
		if (levelInfo != null)
		{
			foreach (ConfigDataFaBaoForgeSlotInfo forgeSlotInfo in levelInfo.ForgeSlotInfos)
			{
				bool flag = _0024ROC(forgeSlotInfo.ID);
				m_env._0024pQd("[fabao] level slotId:{0} isActived:{1}", forgeSlotInfo.ID, flag);
			}
		}
		foreach (ConfigDataFaBaoEnchantSlotInfo enchantSlotInfo in _0024Fqd().EnchantSlotInfos)
		{
			bool flag2 = _0024Iqd(enchantSlotInfo.ID, out var _);
			int num = _0024jqd(enchantSlotInfo.ID);
			m_env._0024pQd("[fabao] enchant slotId:{0} isActived:{1} enchant:{2}", enchantSlotInfo.ID, flag2, num);
		}
		m_env._0024pQd("[fabao] --------------------------------");
	}

	public Fix64 _0024LGC(PropertiesId p1, PropertieDependency p2 = null)
	{
		return m_compPropertiesCalc._0024LGC(p1, p2);
	}

	public int _0024qOC()
	{
		return m_compFaBaoCommon._0024qOC();
	}

	public int _0024QOC()
	{
		return m_compFaBaoCommon._0024QOC();
	}

	public bool _0024rOC()
	{
		return m_compFaBaoCommon._0024rOC();
	}

	public bool _0024ROC(int p1)
	{
		return m_compFaBaoCommon._0024ROC(p1);
	}

	public FaBaoForgeSlotInfo _0024sOC(int p1)
	{
		return m_compFaBaoCommon._0024sOC(p1);
	}

	public bool _0024SOC(out ConfigDataSkillInfo p1, out ConfigDataFaBaoSkillInfo p2)
	{
		return m_compFaBaoCommon._0024SOC(out p1, out p2);
	}

	public int _0024tOC()
	{
		return m_compFaBaoCommon._0024tOC();
	}

	public bool _0024TOC(int p1)
	{
		return m_compFaBaoCommon._0024TOC(p1);
	}

	public bool _0024uOC(int p1, out FaBaoSoulType p2)
	{
		return m_compFaBaoCommon._0024uOC(p1, out p2);
	}

	public bool _0024vOC(int p1, out int p2)
	{
		return m_compFaBaoCommon._0024vOC(p1, out p2);
	}

	public FaBaoSoulSlotInfo _0024UOC(int p1, out FaBaoSoulType p2)
	{
		return m_compFaBaoCommon._0024UOC(p1, out p2);
	}

	public ConfigDataFaBaoInfo _0024Fqd()
	{
		return m_compFaBaoBasic._0024Fqd();
	}

	public bool _0024gqd()
	{
		return m_compFaBaoBasic._0024gqd();
	}

	public bool _0024Gqd()
	{
		return m_compFaBaoBasic._0024Gqd();
	}

	public int _0024hqd()
	{
		return m_compFaBaoBasic._0024hqd();
	}

	public bool _0024Lqd(int p1)
	{
		return m_compFaBaoForge._0024Lqd(p1);
	}

	public bool _0024mqd(out int p1)
	{
		return m_compFaBaoForge._0024mqd(out p1);
	}

	public bool _0024Mqd(out int p1)
	{
		return m_compFaBaoForge._0024Mqd(out p1);
	}

	public bool _0024isb()
	{
		return m_compFaBaoForge._0024nqd();
	}

	public bool _0024Nqd(int p1, out ConfigDataFaBaoSoulSlotExtInfo p2, out int p3)
	{
		return m_compFaBaoSoul._0024Nqd(p1, out p2, out p3);
	}

	public bool _0024oqd(int p1, out ConfigDataFaBaoSoulSlotExtInfo p2, out int p3)
	{
		return m_compFaBaoSoul._0024oqd(p1, out p2, out p3);
	}

	public bool _0024Oqd(int p1, out ConfigDataFaBaoSoulSlotExtInfo p2, out int p3)
	{
		return m_compFaBaoSoul._0024Oqd(p1, out p2, out p3);
	}

	public bool _0024pqd(int p1, out ConfigDataFaBaoSoulSlotExtInfo p2, out int p3)
	{
		return m_compFaBaoSoul._0024pqd(p1, out p2, out p3);
	}

	public bool _0024Pqd(int p1, FaBaoLinbaoHandBookInfo p2, out int p3)
	{
		return m_compFaBaoSoul._0024Pqd(p1, p2, out p3);
	}

	public bool _0024qqd(int p1, FaBaoLinbaoHandBookInfo p2, out int p3, out int p4)
	{
		return m_compFaBaoSoul._0024qqd(p1, p2, out p3, out p4);
	}

	public bool _0024Qqd(int p1, int p2, out int p3)
	{
		return m_compFaBaoSoul._0024Qqd(p1, p2, out p3);
	}

	public bool _0024rqd(int p1)
	{
		return m_compFaBaoSoul._0024rqd(p1);
	}

	public IEnumerable<int> _0024Rqd()
	{
		return m_compFaBaoSoul._0024Rqd();
	}

	public bool _0024Iqd(int p1, out int p2)
	{
		return m_compFaBaoEnchant._0024Iqd(p1, out p2);
	}

	public int _0024jqd(int p1)
	{
		return m_compFaBaoEnchant._0024jqd(p1);
	}

	public bool _0024Jqd(int p1, int p2, out int p3)
	{
		return m_compFaBaoEnchant._0024Jqd(p1, p2, out p3);
	}

	public bool _0024kqd(int p1, int p2, out int p3)
	{
		return m_compFaBaoEnchant._0024kqd(p1, p2, out p3);
	}

	public IEnumerable<int> _0024Kqd()
	{
		return m_compFaBaoEnchant._0024Kqd();
	}

	public Dictionary<int, int> _0024lqd()
	{
		return m_compFaBaoEnchant._0024lqd();
	}

	private IActorCompPropertiesCalc _0024CQd()
	{
		return m_compPropertiesCalc;
	}

	IActorCompPropertiesCalc ICommonActorCompOwner._0024SHd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $CQd
		return this._0024CQd();
	}

	private ICommonActorCompBufContainer _0024dQd()
	{
		return m_compBufContainerCommon;
	}

	ICommonActorCompBufContainer ICommonActorCompOwner._0024tHd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $dQd
		return this._0024dQd();
	}

	private IActorCompPropertiesCalc _0024DQd()
	{
		throw new NotImplementedException();
	}

	IActorCompPropertiesCalc ICommonActorCompOwner._0024CgC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $DQd
		return this._0024DQd();
	}

	private ICommonActorCompEquip _0024eQd()
	{
		throw new NotImplementedException();
	}

	ICommonActorCompEquip ICommonActorCompOwner._0024THd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $eQd
		return this._0024eQd();
	}

	private ICommonActorCompWeapon _0024EQd()
	{
		throw new NotImplementedException();
	}

	ICommonActorCompWeapon ICommonActorCompOwner._0024uHd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $EQd
		return this._0024EQd();
	}

	private ICommonActorCompBasic _0024fQd()
	{
		throw new NotImplementedException();
	}

	ICommonActorCompBasic ICommonActorCompOwner._0024UHd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $fQd
		return this._0024fQd();
	}

	private ICommonActorCompPropertiesEntry _0024FQd()
	{
		throw new NotImplementedException();
	}

	ICommonActorCompPropertiesEntry ICommonActorCompOwner._0024vHd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $FQd
		return this._0024FQd();
	}

	private ICommonActorTalent _0024gQd()
	{
		throw new NotImplementedException();
	}

	ICommonActorTalent ICommonActorCompOwner._0024XFC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $gQd
		return this._0024gQd();
	}

	private ICommonActorCompSkill _0024GQd()
	{
		throw new NotImplementedException();
	}

	ICommonActorCompSkill ICommonActorCompOwner._0024VHd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $GQd
		return this._0024GQd();
	}

	private ICommonActorCompPassiveSkill _0024hQd()
	{
		throw new NotImplementedException();
	}

	ICommonActorCompPassiveSkill ICommonActorCompOwner._0024YFC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $hQd
		return this._0024hQd();
	}

	private ICommonActorCompStargazing _0024HQd()
	{
		throw new NotImplementedException();
	}

	ICommonActorCompStargazing ICommonActorCompOwner._0024zFC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $HQd
		return this._0024HQd();
	}

	private ICommonActorCompInnerPower _0024iQd()
	{
		throw new NotImplementedException();
	}

	ICommonActorCompInnerPower ICommonActorCompOwner._0024agC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $iQd
		return this._0024iQd();
	}

	private ICommonActorCompFetterGroup _0024IQd()
	{
		throw new NotImplementedException();
	}

	ICommonActorCompFetterGroup ICommonActorCompOwner._0024AgC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $IQd
		return this._0024IQd();
	}

	private ICommonActorCompStarCrystal _0024jQd()
	{
		throw new NotImplementedException();
	}

	ICommonActorCompStarCrystal ICommonActorCompOwner._0024JgC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jQd
		return this._0024jQd();
	}

	private ICommonActorCompShield _0024JQd()
	{
		throw new NotImplementedException();
	}

	ICommonActorCompShield ICommonActorCompOwner._0024kgC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $JQd
		return this._0024JQd();
	}

	private ICommonActorCompDivineWeapon _0024kQd()
	{
		throw new NotImplementedException();
	}

	ICommonActorCompDivineWeapon ICommonActorCompOwner._0024BgC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $kQd
		return this._0024kQd();
	}

	private ICommonActorCompBattlePower _0024KQd()
	{
		throw new NotImplementedException();
	}

	ICommonActorCompBattlePower ICommonActorCompOwner._0024ZFC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $KQd
		return this._0024KQd();
	}

	private IPropertiesCalculaterPool _0024lQd()
	{
		if (_0024fab != null)
		{
			return _0024fab;
		}
		return new PropertiesCalculater.PropertiesCalculaterPoolFakeNormal();
	}

	IPropertiesCalculaterPool ICommonActorCompOwner._0024bgC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $lQd
		return this._0024lQd();
	}

	private ICommonActorCompFaBao _0024LQd()
	{
		return m_compFaBaoCommon;
	}

	ICommonActorCompFaBao ICommonActorCompOwner._0024KgC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $LQd
		return this._0024LQd();
	}

	public ICommonActorCompExtraProperties _0024lgC()
	{
		return m_compExtraProperties;
	}

	private ICommonActorCompGodDemon _0024mQd()
	{
		return new CommonActorCompGodDemonFake();
	}

	ICommonActorCompGodDemon ICommonActorCompOwner._0024LgC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $mQd
		return this._0024mQd();
	}

	public IFaBaoActorCompBasic _0024MQd()
	{
		return m_compFaBaoBasic;
	}

	public IFaBaoActorCompForge _0024nQd()
	{
		return m_compFaBaoForge;
	}

	public IFaBaoActorCompSoul _0024NQd()
	{
		return m_compFaBaoSoul;
	}

	public IFaBaoActorCompEnchant _0024oQd()
	{
		return m_compFaBaoEnchant;
	}

	public IFaBaoActorEnv _0024OQd()
	{
		return m_env;
	}

	private void _0024Isb()
	{
		m_compPropertiesCalc = new CommonActorCompPropertiesCalc(this);
		m_compBufContainerCommon = new CommonActorCompBufContainer(this);
		m_compFaBaoCommon = new CommonActorCompFaBao(this, m_dcProvider._0024sqd());
		m_compFaBaoBasic = new FaBaoActorCompBasic(this, m_dcProvider._0024Sqd());
		m_compFaBaoForge = new FaBaoActorCompForge(this, m_dcProvider._0024tqd());
		m_compFaBaoSoul = new FaBaoActorCompSoul(this, m_dcProvider._0024Tqd());
		m_compFaBaoEnchant = new FaBaoActorCompEnchant(this, m_dcProvider._0024uqd());
		m_comps.Add(m_compPropertiesCalc);
		m_comps.Add(m_compBufContainerCommon);
		m_comps.Add(m_compFaBaoCommon);
		m_comps.Add(m_compFaBaoBasic);
		m_comps.Add(m_compFaBaoForge);
		m_comps.Add(m_compFaBaoSoul);
		m_comps.Add(m_compFaBaoEnchant);
	}
}
