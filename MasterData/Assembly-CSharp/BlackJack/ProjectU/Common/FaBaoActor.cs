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

	private IPropertiesCalculaterPool _0024QXA;

	protected ICommonActorCompFaBao m_compFaBaoCommon;

	protected ICommonActorCompExtraProperties m_compExtraProperties;

	protected IFaBaoActorCompBasic m_compFaBaoBasic;

	protected IFaBaoActorCompForge m_compFaBaoForge;

	protected IFaBaoActorCompSoul m_compFaBaoSoul;

	protected IFaBaoActorCompEnchant m_compFaBaoEnchant;

	public static IFaBaoActor _0024Wrb(FaBaoInfo _1, IFaBaoActorEnv _1, Action<FaBaoInfo> _1 = null)
	{
		FaBaoActorDataContainer faBaoActorDataContainer = new FaBaoActorDataContainer(_1);
		if (_1 != null)
		{
			faBaoActorDataContainer._0024Vrb(_1);
		}
		FaBaoActorDCProvider faBaoActorDCProvider = new FaBaoActorDCProvider(faBaoActorDataContainer);
		FaBaoActor faBaoActor = new FaBaoActor(_1, faBaoActorDCProvider, _1, PropertiesCalculaterPoolManager.Instance._0024sw(PropertiesCalculaterType.PropertiesCalculaterType_NoCache, _1: true));
		faBaoActor._0024xrb();
		return faBaoActor;
	}

	private FaBaoActor(FaBaoInfo _1, IFaBaoActorDCProvider _1, IFaBaoActorEnv _1, IPropertiesCalculaterPool _1)
	{
		m_fabaoInfo = _1;
		m_dcProvider = _1;
		m_env = _1;
		m_dc = m_dcProvider._0024PKd();
		_0024QXA = _1;
	}

	public bool _0024xrb()
	{
		_0024yrb();
		foreach (ICommonActorComp comp in m_comps)
		{
			if (!comp._0024GIC())
			{
				m_env._0024lld("Comp:{0} Init Error", comp.GetType());
				return false;
			}
		}
		foreach (ICommonActorComp comp2 in m_comps)
		{
			if (!comp2._0024hIC())
			{
				m_env._0024lld("Comp:{0} Init Error", comp2.GetType());
				return false;
			}
		}
		return true;
	}

	public FaBaoInstanceInfo _0024WKd()
	{
		return InstanceTransformer._0024JSb(m_fabaoInfo);
	}

	public void _0024xKd()
	{
		m_env._0024kld("[fabao] id:{0} unlock:{1} level:{2} points:{3} --------", _0024vjC(), _0024wjC(), _0024VjC(), _0024cKd());
		m_env._0024kld("[fabao] hpMax:{0} physicDefend:{1} magicDefend:{2} attach:{3} spirit:{4} criticalRate:{5}", _0024ubC(PropertiesId.PropertiesId_HpMax_F), _0024ubC(PropertiesId.PropertiesId_PhysicDefend_F), _0024ubC(PropertiesId.PropertiesId_MagicDefend_F), _0024ubC(PropertiesId.PropertiesId_Attack_F), _0024ubC(PropertiesId.PropertiesId_Spirit_F), _0024ubC(PropertiesId.PropertiesId_CriticalRate_F));
		foreach (ConfigDataFaBaoSoulSlotInfo soulSlotInfo in _0024AKd().SoulSlotInfos)
		{
			if (m_dc._0024kNC(soulSlotInfo.ID, out var , out var _2))
			{
				if (_2 == FaBaoSoulType.FaBaoSoulType_Point)
				{
					m_env._0024kld("[fabao]soul slotId:{0} unLock:{1} type:{2} pointLevel:{3}", .SlotId, .Unlock, _2, .PointLevel);
				}
				else
				{
					m_env._0024kld("[fabao] soul slotId:{0} unLock:{1} type:{2} linbaoHBId:{3} linbaoId:{4}", .SlotId, .Unlock, _2, .LinbaoHandBookId, .LinbaoId);
				}
			}
		}
		ConfigDataFaBaoLevelInfo levelInfo = _0024AKd().GetLevelInfo(_0024VjC());
		if (levelInfo != null)
		{
			foreach (ConfigDataFaBaoForgeSlotInfo forgeSlotInfo in levelInfo.ForgeSlotInfos)
			{
				bool flag = _0024WjC(forgeSlotInfo.ID);
				m_env._0024kld("[fabao] level slotId:{0} isActived:{1}", forgeSlotInfo.ID, flag);
			}
		}
		foreach (ConfigDataFaBaoEnchantSlotInfo enchantSlotInfo in _0024AKd().EnchantSlotInfos)
		{
			bool flag2 = _0024DKd(enchantSlotInfo.ID, out var _);
			int num = _0024eKd(enchantSlotInfo.ID);
			m_env._0024kld("[fabao] enchant slotId:{0} isActived:{1} enchant:{2}", enchantSlotInfo.ID, flag2, num);
		}
		m_env._0024kld("[fabao] --------------------------------");
	}

	public Fix64 _0024ubC(PropertiesId _1, PropertieDependency _1 = null)
	{
		return m_compPropertiesCalc._0024ubC(_1, _1);
	}

	public int _0024vjC()
	{
		return m_compFaBaoCommon._0024vjC();
	}

	public int _0024VjC()
	{
		return m_compFaBaoCommon._0024VjC();
	}

	public bool _0024wjC()
	{
		return m_compFaBaoCommon._0024wjC();
	}

	public bool _0024WjC(int _1)
	{
		return m_compFaBaoCommon._0024WjC(_1);
	}

	public FaBaoForgeSlotInfo _0024xjC(int _1)
	{
		return m_compFaBaoCommon._0024xjC(_1);
	}

	public bool _0024XjC(out ConfigDataSkillInfo _1, out ConfigDataFaBaoSkillInfo _1)
	{
		return m_compFaBaoCommon._0024XjC(out _1, out _1);
	}

	public int _0024yjC()
	{
		return m_compFaBaoCommon._0024yjC();
	}

	public bool _0024YjC(int _1)
	{
		return m_compFaBaoCommon._0024YjC(_1);
	}

	public bool _0024zjC(int _1, out FaBaoSoulType _1)
	{
		return m_compFaBaoCommon._0024zjC(_1, out _1);
	}

	public bool _0024aJC(int _1, out int _1)
	{
		return m_compFaBaoCommon._0024aJC(_1, out _1);
	}

	public FaBaoSoulSlotInfo _0024ZjC(int _1, out FaBaoSoulType _1)
	{
		return m_compFaBaoCommon._0024ZjC(_1, out _1);
	}

	public ConfigDataFaBaoInfo _0024AKd()
	{
		return m_compFaBaoBasic._0024AKd();
	}

	public bool _0024bKd()
	{
		return m_compFaBaoBasic._0024bKd();
	}

	public bool _0024BKd()
	{
		return m_compFaBaoBasic._0024BKd();
	}

	public int _0024cKd()
	{
		return m_compFaBaoBasic._0024cKd();
	}

	public bool _0024GKd(int _1)
	{
		return m_compFaBaoForge._0024GKd(_1);
	}

	public bool _0024hKd(out int _1)
	{
		return m_compFaBaoForge._0024hKd(out _1);
	}

	public bool _0024HKd(out int _1)
	{
		return m_compFaBaoForge._0024HKd(out _1);
	}

	public bool _0024Xrb()
	{
		return m_compFaBaoForge._0024iKd();
	}

	public bool _0024IKd(int _1, out ConfigDataFaBaoSoulSlotExtInfo _1, out int _1)
	{
		return m_compFaBaoSoul._0024IKd(_1, out _1, out _1);
	}

	public bool _0024jKd(int _1, out ConfigDataFaBaoSoulSlotExtInfo _1, out int _1)
	{
		return m_compFaBaoSoul._0024jKd(_1, out _1, out _1);
	}

	public bool _0024JKd(int _1, out ConfigDataFaBaoSoulSlotExtInfo _1, out int _1)
	{
		return m_compFaBaoSoul._0024JKd(_1, out _1, out _1);
	}

	public bool _0024kKd(int _1, out ConfigDataFaBaoSoulSlotExtInfo _1, out int _1)
	{
		return m_compFaBaoSoul._0024kKd(_1, out _1, out _1);
	}

	public bool _0024KKd(int _1, FaBaoLinbaoHandBookInfo _1, out int _1)
	{
		return m_compFaBaoSoul._0024KKd(_1, _1, out _1);
	}

	public bool _0024lKd(int _1, FaBaoLinbaoHandBookInfo _1, out int _1, out int _1)
	{
		return m_compFaBaoSoul._0024lKd(_1, _1, out _1, out _1);
	}

	public bool _0024LKd(int _1, int _1, out int _1)
	{
		return m_compFaBaoSoul._0024LKd(_1, _1, out _1);
	}

	public bool _0024mKd(int _1)
	{
		return m_compFaBaoSoul._0024mKd(_1);
	}

	public IEnumerable<int> _0024MKd()
	{
		return m_compFaBaoSoul._0024MKd();
	}

	public bool _0024DKd(int _1, out int _1)
	{
		return m_compFaBaoEnchant._0024DKd(_1, out _1);
	}

	public int _0024eKd(int _1)
	{
		return m_compFaBaoEnchant._0024eKd(_1);
	}

	public bool _0024EKd(int _1, int _1, out int _1)
	{
		return m_compFaBaoEnchant._0024EKd(_1, _1, out _1);
	}

	public bool _0024fKd(int _1, int _1, out int _1)
	{
		return m_compFaBaoEnchant._0024fKd(_1, _1, out _1);
	}

	public IEnumerable<int> _0024FKd()
	{
		return m_compFaBaoEnchant._0024FKd();
	}

	public Dictionary<int, int> _0024gKd()
	{
		return m_compFaBaoEnchant._0024gKd();
	}

	private IActorCompPropertiesCalc _0024XKd()
	{
		return m_compPropertiesCalc;
	}

	IActorCompPropertiesCalc ICommonActorCompOwner._0024Ocd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $XKd
		return this._0024XKd();
	}

	private ICommonActorCompBufContainer _0024yKd()
	{
		return m_compBufContainerCommon;
	}

	ICommonActorCompBufContainer ICommonActorCompOwner._0024pcd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $yKd
		return this._0024yKd();
	}

	private IActorCompPropertiesCalc _0024YKd()
	{
		throw new NotImplementedException();
	}

	IActorCompPropertiesCalc ICommonActorCompOwner._0024lAC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $YKd
		return this._0024YKd();
	}

	private ICommonActorCompEquip _0024zKd()
	{
		throw new NotImplementedException();
	}

	ICommonActorCompEquip ICommonActorCompOwner._0024Pcd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $zKd
		return this._0024zKd();
	}

	private ICommonActorCompWeapon _0024ZKd()
	{
		throw new NotImplementedException();
	}

	ICommonActorCompWeapon ICommonActorCompOwner._0024qcd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ZKd
		return this._0024ZKd();
	}

	private ICommonActorCompBasic _0024ald()
	{
		throw new NotImplementedException();
	}

	ICommonActorCompBasic ICommonActorCompOwner._0024Qcd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ald
		return this._0024ald();
	}

	private ICommonActorCompPropertiesEntry _0024Ald()
	{
		throw new NotImplementedException();
	}

	ICommonActorCompPropertiesEntry ICommonActorCompOwner._0024rcd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Ald
		return this._0024Ald();
	}

	private ICommonActorTalent _0024bld()
	{
		throw new NotImplementedException();
	}

	ICommonActorTalent ICommonActorCompOwner._0024gAC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $bld
		return this._0024bld();
	}

	private ICommonActorCompSkill _0024Bld()
	{
		throw new NotImplementedException();
	}

	ICommonActorCompSkill ICommonActorCompOwner._0024Rcd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Bld
		return this._0024Bld();
	}

	private ICommonActorCompPassiveSkill _0024cld()
	{
		throw new NotImplementedException();
	}

	ICommonActorCompPassiveSkill ICommonActorCompOwner._0024hAC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $cld
		return this._0024cld();
	}

	private ICommonActorCompStargazing _0024Cld()
	{
		throw new NotImplementedException();
	}

	ICommonActorCompStargazing ICommonActorCompOwner._0024HAC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Cld
		return this._0024Cld();
	}

	private ICommonActorCompInnerPower _0024dld()
	{
		throw new NotImplementedException();
	}

	ICommonActorCompInnerPower ICommonActorCompOwner._0024IAC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $dld
		return this._0024dld();
	}

	private ICommonActorCompFetterGroup _0024Dld()
	{
		throw new NotImplementedException();
	}

	ICommonActorCompFetterGroup ICommonActorCompOwner._0024jAC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Dld
		return this._0024Dld();
	}

	private ICommonActorCompStarCrystal _0024eld()
	{
		throw new NotImplementedException();
	}

	ICommonActorCompStarCrystal ICommonActorCompOwner._0024sAC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $eld
		return this._0024eld();
	}

	private ICommonActorCompShield _0024Eld()
	{
		throw new NotImplementedException();
	}

	ICommonActorCompShield ICommonActorCompOwner._0024SAC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Eld
		return this._0024Eld();
	}

	private ICommonActorCompDivineWeapon _0024fld()
	{
		throw new NotImplementedException();
	}

	ICommonActorCompDivineWeapon ICommonActorCompOwner._0024kAC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $fld
		return this._0024fld();
	}

	private ICommonActorCompBattlePower _0024Fld()
	{
		throw new NotImplementedException();
	}

	ICommonActorCompBattlePower ICommonActorCompOwner._0024iAC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Fld
		return this._0024Fld();
	}

	private IPropertiesCalculaterPool _0024gld()
	{
		if (_0024QXA != null)
		{
			return _0024QXA;
		}
		return new PropertiesCalculater.PropertiesCalculaterPoolFakeNormal();
	}

	IPropertiesCalculaterPool ICommonActorCompOwner._0024JAC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $gld
		return this._0024gld();
	}

	private ICommonActorCompFaBao _0024Gld()
	{
		return m_compFaBaoCommon;
	}

	ICommonActorCompFaBao ICommonActorCompOwner._0024tAC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Gld
		return this._0024Gld();
	}

	public ICommonActorCompExtraProperties _0024TAC()
	{
		return m_compExtraProperties;
	}

	private ICommonActorCompGodDemon _0024hld()
	{
		return new CommonActorCompGodDemonFake();
	}

	ICommonActorCompGodDemon ICommonActorCompOwner._0024uAC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $hld
		return this._0024hld();
	}

	public IFaBaoActorCompBasic _0024Hld()
	{
		return m_compFaBaoBasic;
	}

	public IFaBaoActorCompForge _0024ild()
	{
		return m_compFaBaoForge;
	}

	public IFaBaoActorCompSoul _0024Ild()
	{
		return m_compFaBaoSoul;
	}

	public IFaBaoActorCompEnchant _0024jld()
	{
		return m_compFaBaoEnchant;
	}

	public IFaBaoActorEnv _0024Jld()
	{
		return m_env;
	}

	private void _0024yrb()
	{
		m_compPropertiesCalc = new CommonActorCompPropertiesCalc(this);
		m_compBufContainerCommon = new CommonActorCompBufContainer(this);
		m_compFaBaoCommon = new CommonActorCompFaBao(this, m_dcProvider._0024nKd());
		m_compFaBaoBasic = new FaBaoActorCompBasic(this, m_dcProvider._0024NKd());
		m_compFaBaoForge = new FaBaoActorCompForge(this, m_dcProvider._0024oKd());
		m_compFaBaoSoul = new FaBaoActorCompSoul(this, m_dcProvider._0024OKd());
		m_compFaBaoEnchant = new FaBaoActorCompEnchant(this, m_dcProvider._0024pKd());
		m_comps.Add(m_compPropertiesCalc);
		m_comps.Add(m_compBufContainerCommon);
		m_comps.Add(m_compFaBaoCommon);
		m_comps.Add(m_compFaBaoBasic);
		m_comps.Add(m_compFaBaoForge);
		m_comps.Add(m_compFaBaoSoul);
		m_comps.Add(m_compFaBaoEnchant);
	}
}
