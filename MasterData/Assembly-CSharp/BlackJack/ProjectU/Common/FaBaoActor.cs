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

	private IPropertiesCalculaterPool _0024HZA;

	protected ICommonActorCompFaBao m_compFaBaoCommon;

	protected ICommonActorCompExtraProperties m_compExtraProperties;

	protected IFaBaoActorCompBasic m_compFaBaoBasic;

	protected IFaBaoActorCompForge m_compFaBaoForge;

	protected IFaBaoActorCompSoul m_compFaBaoSoul;

	protected IFaBaoActorCompEnchant m_compFaBaoEnchant;

	public static IFaBaoActor _0024Zrb(FaBaoInfo _1, IFaBaoActorEnv _1, Action<FaBaoInfo> _1 = null)
	{
		FaBaoActorDataContainer faBaoActorDataContainer = new FaBaoActorDataContainer(_1);
		if (_1 != null)
		{
			faBaoActorDataContainer._0024Yrb(_1);
		}
		FaBaoActorDCProvider faBaoActorDCProvider = new FaBaoActorDCProvider(faBaoActorDataContainer);
		FaBaoActor faBaoActor = new FaBaoActor(_1, faBaoActorDCProvider, _1, PropertiesCalculaterPoolManager.Instance._0024Rw(PropertiesCalculaterType.PropertiesCalculaterType_NoCache, _1: true));
		faBaoActor._0024aRb();
		return faBaoActor;
	}

	private FaBaoActor(FaBaoInfo _1, IFaBaoActorDCProvider _1, IFaBaoActorEnv _1, IPropertiesCalculaterPool _1)
	{
		m_fabaoInfo = _1;
		m_dcProvider = _1;
		m_env = _1;
		m_dc = m_dcProvider._0024Spd();
		_0024HZA = _1;
	}

	public bool _0024aRb()
	{
		_0024bRb();
		foreach (ICommonActorComp comp in m_comps)
		{
			if (!comp._0024dnC())
			{
				m_env._0024oPd("Comp:{0} Init Error", comp.GetType());
				return false;
			}
		}
		foreach (ICommonActorComp comp2 in m_comps)
		{
			if (!comp2._0024DnC())
			{
				m_env._0024oPd("Comp:{0} Init Error", comp2.GetType());
				return false;
			}
		}
		return true;
	}

	public FaBaoInstanceInfo _0024Zpd()
	{
		return InstanceTransformer._0024oSb(m_fabaoInfo);
	}

	public void _0024aPd()
	{
		m_env._0024nPd("[fabao] id:{0} unlock:{1} level:{2} points:{3} --------", _0024RNC(), _0024SNC(), _0024sNC(), _0024fpd());
		m_env._0024nPd("[fabao] hpMax:{0} physicDefend:{1} magicDefend:{2} attach:{3} spirit:{4} criticalRate:{5}", _0024qFC(PropertiesId.PropertiesId_HpMax_F), _0024qFC(PropertiesId.PropertiesId_PhysicDefend_F), _0024qFC(PropertiesId.PropertiesId_MagicDefend_F), _0024qFC(PropertiesId.PropertiesId_Attack_F), _0024qFC(PropertiesId.PropertiesId_Spirit_F), _0024qFC(PropertiesId.PropertiesId_CriticalRate_F));
		foreach (ConfigDataFaBaoSoulSlotInfo soulSlotInfo in _0024Dpd().SoulSlotInfos)
		{
			if (m_dc._0024hsC(soulSlotInfo.ID, out var , out var _2))
			{
				if (_2 == FaBaoSoulType.FaBaoSoulType_Point)
				{
					m_env._0024nPd("[fabao]soul slotId:{0} unLock:{1} type:{2} pointLevel:{3}", .SlotId, .Unlock, _2, .PointLevel);
				}
				else
				{
					m_env._0024nPd("[fabao] soul slotId:{0} unLock:{1} type:{2} linbaoHBId:{3} linbaoId:{4}", .SlotId, .Unlock, _2, .LinbaoHandBookId, .LinbaoId);
				}
			}
		}
		ConfigDataFaBaoLevelInfo levelInfo = _0024Dpd().GetLevelInfo(_0024sNC());
		if (levelInfo != null)
		{
			foreach (ConfigDataFaBaoForgeSlotInfo forgeSlotInfo in levelInfo.ForgeSlotInfos)
			{
				bool flag = _0024tNC(forgeSlotInfo.ID);
				m_env._0024nPd("[fabao] level slotId:{0} isActived:{1}", forgeSlotInfo.ID, flag);
			}
		}
		foreach (ConfigDataFaBaoEnchantSlotInfo enchantSlotInfo in _0024Dpd().EnchantSlotInfos)
		{
			bool flag2 = _0024Gpd(enchantSlotInfo.ID, out var _);
			int num = _0024hpd(enchantSlotInfo.ID);
			m_env._0024nPd("[fabao] enchant slotId:{0} isActived:{1} enchant:{2}", enchantSlotInfo.ID, flag2, num);
		}
		m_env._0024nPd("[fabao] --------------------------------");
	}

	public Fix64 _0024qFC(PropertiesId _1, PropertieDependency _1 = null)
	{
		return m_compPropertiesCalc._0024qFC(_1, _1);
	}

	public int _0024RNC()
	{
		return m_compFaBaoCommon._0024RNC();
	}

	public int _0024sNC()
	{
		return m_compFaBaoCommon._0024sNC();
	}

	public bool _0024SNC()
	{
		return m_compFaBaoCommon._0024SNC();
	}

	public bool _0024tNC(int _1)
	{
		return m_compFaBaoCommon._0024tNC(_1);
	}

	public FaBaoForgeSlotInfo _0024TNC(int _1)
	{
		return m_compFaBaoCommon._0024TNC(_1);
	}

	public bool _0024uNC(out ConfigDataSkillInfo _1, out ConfigDataFaBaoSkillInfo _1)
	{
		return m_compFaBaoCommon._0024uNC(out _1, out _1);
	}

	public int _0024UNC()
	{
		return m_compFaBaoCommon._0024UNC();
	}

	public bool _0024vNC(int _1)
	{
		return m_compFaBaoCommon._0024vNC(_1);
	}

	public bool _0024VNC(int _1, out FaBaoSoulType _1)
	{
		return m_compFaBaoCommon._0024VNC(_1, out _1);
	}

	public bool _0024WNC(int _1, out int _1)
	{
		return m_compFaBaoCommon._0024WNC(_1, out _1);
	}

	public FaBaoSoulSlotInfo _0024wNC(int _1, out FaBaoSoulType _1)
	{
		return m_compFaBaoCommon._0024wNC(_1, out _1);
	}

	public ConfigDataFaBaoInfo _0024Dpd()
	{
		return m_compFaBaoBasic._0024Dpd();
	}

	public bool _0024epd()
	{
		return m_compFaBaoBasic._0024epd();
	}

	public bool _0024Epd()
	{
		return m_compFaBaoBasic._0024Epd();
	}

	public int _0024fpd()
	{
		return m_compFaBaoBasic._0024fpd();
	}

	public bool _0024Jpd(int _1)
	{
		return m_compFaBaoForge._0024Jpd(_1);
	}

	public bool _0024kpd(out int _1)
	{
		return m_compFaBaoForge._0024kpd(out _1);
	}

	public bool _0024Kpd(out int _1)
	{
		return m_compFaBaoForge._0024Kpd(out _1);
	}

	public bool _0024ARb()
	{
		return m_compFaBaoForge._0024lpd();
	}

	public bool _0024Lpd(int _1, out ConfigDataFaBaoSoulSlotExtInfo _1, out int _1)
	{
		return m_compFaBaoSoul._0024Lpd(_1, out _1, out _1);
	}

	public bool _0024mpd(int _1, out ConfigDataFaBaoSoulSlotExtInfo _1, out int _1)
	{
		return m_compFaBaoSoul._0024mpd(_1, out _1, out _1);
	}

	public bool _0024Mpd(int _1, out ConfigDataFaBaoSoulSlotExtInfo _1, out int _1)
	{
		return m_compFaBaoSoul._0024Mpd(_1, out _1, out _1);
	}

	public bool _0024npd(int _1, out ConfigDataFaBaoSoulSlotExtInfo _1, out int _1)
	{
		return m_compFaBaoSoul._0024npd(_1, out _1, out _1);
	}

	public bool _0024Npd(int _1, FaBaoLinbaoHandBookInfo _1, out int _1)
	{
		return m_compFaBaoSoul._0024Npd(_1, _1, out _1);
	}

	public bool _0024opd(int _1, FaBaoLinbaoHandBookInfo _1, out int _1, out int _1)
	{
		return m_compFaBaoSoul._0024opd(_1, _1, out _1, out _1);
	}

	public bool _0024Opd(int _1, int _1, out int _1)
	{
		return m_compFaBaoSoul._0024Opd(_1, _1, out _1);
	}

	public bool _0024ppd(int _1)
	{
		return m_compFaBaoSoul._0024ppd(_1);
	}

	public IEnumerable<int> _0024Ppd()
	{
		return m_compFaBaoSoul._0024Ppd();
	}

	public bool _0024Gpd(int _1, out int _1)
	{
		return m_compFaBaoEnchant._0024Gpd(_1, out _1);
	}

	public int _0024hpd(int _1)
	{
		return m_compFaBaoEnchant._0024hpd(_1);
	}

	public bool _0024Hpd(int _1, int _1, out int _1)
	{
		return m_compFaBaoEnchant._0024Hpd(_1, _1, out _1);
	}

	public bool _0024ipd(int _1, int _1, out int _1)
	{
		return m_compFaBaoEnchant._0024ipd(_1, _1, out _1);
	}

	public IEnumerable<int> _0024Ipd()
	{
		return m_compFaBaoEnchant._0024Ipd();
	}

	public Dictionary<int, int> _0024jpd()
	{
		return m_compFaBaoEnchant._0024jpd();
	}

	private IActorCompPropertiesCalc _0024APd()
	{
		return m_compPropertiesCalc;
	}

	IActorCompPropertiesCalc ICommonActorCompOwner._0024QGd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $APd
		return this._0024APd();
	}

	private ICommonActorCompBufContainer _0024bPd()
	{
		return m_compBufContainerCommon;
	}

	ICommonActorCompBufContainer ICommonActorCompOwner._0024rGd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $bPd
		return this._0024bPd();
	}

	private IActorCompPropertiesCalc _0024BPd()
	{
		throw new NotImplementedException();
	}

	IActorCompPropertiesCalc ICommonActorCompOwner._0024hfC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $BPd
		return this._0024BPd();
	}

	private ICommonActorCompEquip _0024cPd()
	{
		throw new NotImplementedException();
	}

	ICommonActorCompEquip ICommonActorCompOwner._0024RGd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $cPd
		return this._0024cPd();
	}

	private ICommonActorCompWeapon _0024CPd()
	{
		throw new NotImplementedException();
	}

	ICommonActorCompWeapon ICommonActorCompOwner._0024sGd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $CPd
		return this._0024CPd();
	}

	private ICommonActorCompBasic _0024dPd()
	{
		throw new NotImplementedException();
	}

	ICommonActorCompBasic ICommonActorCompOwner._0024SGd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $dPd
		return this._0024dPd();
	}

	private ICommonActorCompPropertiesEntry _0024DPd()
	{
		throw new NotImplementedException();
	}

	ICommonActorCompPropertiesEntry ICommonActorCompOwner._0024tGd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $DPd
		return this._0024DPd();
	}

	private ICommonActorTalent _0024ePd()
	{
		throw new NotImplementedException();
	}

	ICommonActorTalent ICommonActorCompOwner._0024cfC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ePd
		return this._0024ePd();
	}

	private ICommonActorCompSkill _0024EPd()
	{
		throw new NotImplementedException();
	}

	ICommonActorCompSkill ICommonActorCompOwner._0024TGd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $EPd
		return this._0024EPd();
	}

	private ICommonActorCompPassiveSkill _0024fPd()
	{
		throw new NotImplementedException();
	}

	ICommonActorCompPassiveSkill ICommonActorCompOwner._0024dfC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $fPd
		return this._0024fPd();
	}

	private ICommonActorCompStargazing _0024FPd()
	{
		throw new NotImplementedException();
	}

	ICommonActorCompStargazing ICommonActorCompOwner._0024DfC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $FPd
		return this._0024FPd();
	}

	private ICommonActorCompInnerPower _0024gPd()
	{
		throw new NotImplementedException();
	}

	ICommonActorCompInnerPower ICommonActorCompOwner._0024EfC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $gPd
		return this._0024gPd();
	}

	private ICommonActorCompFetterGroup _0024GPd()
	{
		throw new NotImplementedException();
	}

	ICommonActorCompFetterGroup ICommonActorCompOwner._0024ffC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $GPd
		return this._0024GPd();
	}

	private ICommonActorCompStarCrystal _0024hPd()
	{
		throw new NotImplementedException();
	}

	ICommonActorCompStarCrystal ICommonActorCompOwner._0024ofC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $hPd
		return this._0024hPd();
	}

	private ICommonActorCompShield _0024HPd()
	{
		throw new NotImplementedException();
	}

	ICommonActorCompShield ICommonActorCompOwner._0024OfC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $HPd
		return this._0024HPd();
	}

	private ICommonActorCompDivineWeapon _0024iPd()
	{
		throw new NotImplementedException();
	}

	ICommonActorCompDivineWeapon ICommonActorCompOwner._0024gfC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $iPd
		return this._0024iPd();
	}

	private ICommonActorCompBattlePower _0024IPd()
	{
		throw new NotImplementedException();
	}

	ICommonActorCompBattlePower ICommonActorCompOwner._0024efC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $IPd
		return this._0024IPd();
	}

	private IPropertiesCalculaterPool _0024jPd()
	{
		if (_0024HZA != null)
		{
			return _0024HZA;
		}
		return new PropertiesCalculater.PropertiesCalculaterPoolFakeNormal();
	}

	IPropertiesCalculaterPool ICommonActorCompOwner._0024FfC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jPd
		return this._0024jPd();
	}

	private ICommonActorCompFaBao _0024JPd()
	{
		return m_compFaBaoCommon;
	}

	ICommonActorCompFaBao ICommonActorCompOwner._0024pfC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $JPd
		return this._0024JPd();
	}

	public ICommonActorCompExtraProperties _0024PfC()
	{
		return m_compExtraProperties;
	}

	private ICommonActorCompGodDemon _0024kPd()
	{
		return new CommonActorCompGodDemonFake();
	}

	ICommonActorCompGodDemon ICommonActorCompOwner._0024qfC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $kPd
		return this._0024kPd();
	}

	public IFaBaoActorCompBasic _0024KPd()
	{
		return m_compFaBaoBasic;
	}

	public IFaBaoActorCompForge _0024lPd()
	{
		return m_compFaBaoForge;
	}

	public IFaBaoActorCompSoul _0024LPd()
	{
		return m_compFaBaoSoul;
	}

	public IFaBaoActorCompEnchant _0024mPd()
	{
		return m_compFaBaoEnchant;
	}

	public IFaBaoActorEnv _0024MPd()
	{
		return m_env;
	}

	private void _0024bRb()
	{
		m_compPropertiesCalc = new CommonActorCompPropertiesCalc(this);
		m_compBufContainerCommon = new CommonActorCompBufContainer(this);
		m_compFaBaoCommon = new CommonActorCompFaBao(this, m_dcProvider._0024qpd());
		m_compFaBaoBasic = new FaBaoActorCompBasic(this, m_dcProvider._0024Qpd());
		m_compFaBaoForge = new FaBaoActorCompForge(this, m_dcProvider._0024rpd());
		m_compFaBaoSoul = new FaBaoActorCompSoul(this, m_dcProvider._0024Rpd());
		m_compFaBaoEnchant = new FaBaoActorCompEnchant(this, m_dcProvider._0024spd());
		m_comps.Add(m_compPropertiesCalc);
		m_comps.Add(m_compBufContainerCommon);
		m_comps.Add(m_compFaBaoCommon);
		m_comps.Add(m_compFaBaoBasic);
		m_comps.Add(m_compFaBaoForge);
		m_comps.Add(m_compFaBaoSoul);
		m_comps.Add(m_compFaBaoEnchant);
	}
}
