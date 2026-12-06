using System;
using System.Collections.Generic;

public class PMHLCLKODFC : PJPKGHJDEOE, global::OHILBDMFAGG<BDMBBEEBBJP, JCHOHHNPDKG>, OILJBHGCHPF
{
	protected BDMBBEEBBJP OGAHJJLDFAI;

	private readonly Dictionary<Type, JCHOHHNPDKG> CPHJMNPNHJH;

	private readonly Dictionary<string, object> KPAIPHJAGNP;

	protected JCHOHHNPDKG MCNIJMNIIDI;

	private JCHOHHNPDKG PMPFNGJLIOL;

	private JCHOHHNPDKG JHBODHOPKHF;

	private global::DPNKJOFDJKP<OILJBHGCHPF> EKAOCDINPMF;

	private float BEMDEHDHPLG;

	private bool DEKHOAPAIKI;

	private Dictionary<int, Type> ODGEDCCLHIO;

	public BDMBBEEBBJP GIHKAGKCKEL => OGAHJJLDFAI;

	public override Type CBAEONKPOGK => typeof(BDMBBEEBBJP);

	public override int PGIPELNKPDD => CPHJMNPNHJH.Count;

	public override bool PKDGPAJBEAC => PMPFNGJLIOL != null;

	public override bool MKLKIMEMKAM => DEKHOAPAIKI;

	public JCHOHHNPDKG LNIBOOHEIAD => PMPFNGJLIOL;

	public virtual JCHOHHNPDKG LHGGJCBBHBA => MCNIJMNIIDI;

	public override string IGECLPDNNLG
	{
		get
		{
			if (PMPFNGJLIOL == null)
			{
				return null;
			}
			return PMPFNGJLIOL.GetType().FullName;
		}
	}

	public override float LMDEBAECPNC => BEMDEHDHPLG;

	public object GHMPEKMPECH(string LOFOELMBDBM)
	{
		if (string.IsNullOrEmpty(LOFOELMBDBM))
		{
			throw new Exception("Data name is invalid.");
		}
		object value = null;
		if (KPAIPHJAGNP.TryGetValue(LOFOELMBDBM, out value))
		{
			return value;
		}
		return null;
	}

	public TData GHMPEKMPECH<TData>(string LOFOELMBDBM)
	{
		return (TData)GHMPEKMPECH(LOFOELMBDBM);
	}

	public bool IMOGPMEDCFM<T>() where T : JCHOHHNPDKG
	{
		return CPHJMNPNHJH.ContainsKey(typeof(T));
	}

	public bool DAOJPPHNMNE(string LOFOELMBDBM)
	{
		if (string.IsNullOrEmpty(LOFOELMBDBM))
		{
			throw new Exception("Data name is invalid.");
		}
		return KPAIPHJAGNP.Remove(LOFOELMBDBM);
	}

	public void PKBKGFGNFBL<TData>(string LOFOELMBDBM, TData DMLAAAJAFLL)
	{
		if (string.IsNullOrEmpty(LOFOELMBDBM))
		{
			throw new Exception("Data name is invalid.");
		}
		KPAIPHJAGNP.set_Item(LOFOELMBDBM, (object)DMLAAAJAFLL);
	}

	public override void KDJGOAOGOLM()
	{
		if (PMPFNGJLIOL != null)
		{
			PMPFNGJLIOL.FAHBAIGEDHJ(this, null);
		}
		foreach (KeyValuePair<Type, JCHOHHNPDKG> item in CPHJMNPNHJH)
		{
			item.Value.OONPKLNIDAK(this);
		}
		MOLMKCBPIAH = null;
		OGAHJJLDFAI = null;
		CPHJMNPNHJH?.Clear();
		KPAIPHJAGNP?.Clear();
		MCNIJMNIIDI = null;
		PMPFNGJLIOL = null;
		BEMDEHDHPLG = 0f;
		DEKHOAPAIKI = true;
	}

	public bool CLOIGAPKOJL(object KLEKEKBHFIK, int EBIKBKEKOHI)
	{
		if (PMPFNGJLIOL == null)
		{
			throw new Exception("Current state is invalid.");
		}
		if (!PMPFNGJLIOL.GADGPIKLDGC(this, KLEKEKBHFIK, EBIKBKEKOHI, null))
		{
			if (EKAOCDINPMF != null)
			{
				EKAOCDINPMF.GADGPIKLDGC(this, KLEKEKBHFIK, EBIKBKEKOHI, null);
			}
			return false;
		}
		return true;
	}

	public bool CFDOAINLGKB(int DEBFDDJHJMG, out JCHOHHNPDKG DCNCKLOKFJM)
	{
		DCNCKLOKFJM = null;
		if (ODGEDCCLHIO == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("Steta = {0} 调用时机异常 fsmMap 还未创建", DEBFDDJHJMG);
			return false;
		}
		if (!ODGEDCCLHIO.TryGetValue(DEBFDDJHJMG, out var value))
		{
			ICGIBJMKKJL.HCACLDKOOCC("Steta = {0} 调用时机异常 {1} 还未创建", DEBFDDJHJMG, value);
			return false;
		}
		DCNCKLOKFJM = JJJALFFELEN(value);
		return DCNCKLOKFJM != null;
	}

	public void BCODCHKEJMG(object LCHDHKPOFMB = null)
	{
		if (PMPFNGJLIOL == null)
		{
			throw new Exception("Current state is invalid.");
		}
		JCHOHHNPDKG jCHOHHNPDKG = LHGGJCBBHBA;
		PMPFNGJLIOL.FAHBAIGEDHJ(this, jCHOHHNPDKG);
		MCNIJMNIIDI = PMPFNGJLIOL;
		BEMDEHDHPLG = 0f;
		PMPFNGJLIOL = jCHOHHNPDKG;
		PMPFNGJLIOL.GDFIIIIBNKO(this, LCHDHKPOFMB);
	}

	protected bool CGNINGFFNHK(int JJHIEGJDPCP, JCHOHHNPDKG DCNCKLOKFJM)
	{
		if (ODGEDCCLHIO == null)
		{
			ODGEDCCLHIO = new Dictionary<int, Type>();
		}
		if (ODGEDCCLHIO.ContainsKey(JJHIEGJDPCP))
		{
			return false;
		}
		bool flag = CGNINGFFNHK(DCNCKLOKFJM);
		if (flag)
		{
			ODGEDCCLHIO.Add(JJHIEGJDPCP, DCNCKLOKFJM.GetType());
		}
		return flag;
	}

	public static PMHLCLKODFC AGNJJNCMIHB(BDMBBEEBBJP AGFOOEIJDHF)
	{
		Dictionary<int, Type> dictionary = ICLLBBIKDNF.JIFKEPJCKEG(AGFOOEIJDHF);
		if (dictionary == null)
		{
			return null;
		}
		PMHLCLKODFC pMHLCLKODFC = IAHFALKILHI<PMHLCLKODFC>("DarkUnitFSM", AGFOOEIJDHF, null);
		if (pMHLCLKODFC == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("{0} 状态机创建失败，？基本不可能发生，发生了,检查一下改动项吧", AGFOOEIJDHF.EJNJEKKMDMC);
			return null;
		}
		foreach (KeyValuePair<int, Type> item in dictionary)
		{
			if (Activator.CreateInstance(item.Value) is JCHOHHNPDKG jCHOHHNPDKG)
			{
				jCHOHHNPDKG.DCNCKLOKFJM = (uint)item.Key;
				pMHLCLKODFC.CGNINGFFNHK(item.Key, jCHOHHNPDKG);
			}
			else
			{
				ICGIBJMKKJL.HCACLDKOOCC("{0} 不满足于 FsmState<AbsDarkUnit> 继承关系", item.Value);
			}
		}
		return pMHLCLKODFC;
	}

	public bool HMCAMIAPLCE(string LOFOELMBDBM)
	{
		if (string.IsNullOrEmpty(LOFOELMBDBM))
		{
			throw new Exception("Data name is invalid.");
		}
		return KPAIPHJAGNP.ContainsKey(LOFOELMBDBM);
	}

	public static TNewFsm IAHFALKILHI<TNewFsm>(string LOFOELMBDBM, BDMBBEEBBJP AGFOOEIJDHF, global::DPNKJOFDJKP<OILJBHGCHPF> DPCPNOJGPBI) where TNewFsm : PMHLCLKODFC
	{
		TNewFsm val = Activator.CreateInstance(typeof(TNewFsm)) as TNewFsm;
		val.MOLMKCBPIAH = LOFOELMBDBM;
		val.OGAHJJLDFAI = AGFOOEIJDHF;
		val.EKAOCDINPMF = DPCPNOJGPBI;
		val.DEKHOAPAIKI = false;
		return val;
	}

	public void PKBKGFGNFBL(string LOFOELMBDBM, object DMLAAAJAFLL)
	{
		if (string.IsNullOrEmpty(LOFOELMBDBM))
		{
			throw new Exception("Data name is invalid.");
		}
		KPAIPHJAGNP.set_Item(LOFOELMBDBM, DMLAAAJAFLL);
	}

	public bool IMOGPMEDCFM(Type EPNADLJEHFK)
	{
		if (EPNADLJEHFK == null)
		{
			throw new Exception("State type is invalid.");
		}
		if (!typeof(JCHOHHNPDKG).IsAssignableFrom(EPNADLJEHFK))
		{
			throw new Exception($"State type '{EPNADLJEHFK.FullName}' is invalid.");
		}
		return CPHJMNPNHJH.ContainsKey(EPNADLJEHFK);
	}

	public bool DCDDLBHKNMN(int DEBFDDJHJMG, out Type PAPJDGEPNMB)
	{
		PAPJDGEPNMB = null;
		if (ODGEDCCLHIO == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("Steta = {0} 调用时机异常 fsmMap 还未创建", DEBFDDJHJMG);
			return false;
		}
		if (!ODGEDCCLHIO.TryGetValue(DEBFDDJHJMG, out PAPJDGEPNMB))
		{
			ICGIBJMKKJL.HCACLDKOOCC("Steta = {0} 调用时机异常 {1} 还未创建", DEBFDDJHJMG, PAPJDGEPNMB);
			return false;
		}
		return true;
	}

	public void ODBGFGMENNM(List<JCHOHHNPDKG> JNPKKNPHAOK)
	{
		if (JNPKKNPHAOK == null)
		{
			throw new Exception("Results is invalid.");
		}
		JNPKKNPHAOK.Clear();
		foreach (KeyValuePair<Type, JCHOHHNPDKG> item in CPHJMNPNHJH)
		{
			JNPKKNPHAOK.Add(item.Value);
		}
	}

	public JCHOHHNPDKG OBOONDNMPED<T>(object LCHDHKPOFMB = null) where T : JCHOHHNPDKG
	{
		return OBOONDNMPED(typeof(T), LCHDHKPOFMB) as JCHOHHNPDKG;
	}

	public void Start(Type EPNADLJEHFK, object LCHDHKPOFMB = null)
	{
		if (PKDGPAJBEAC)
		{
			throw new Exception("FSM is running, can not start again.");
		}
		if (EPNADLJEHFK == null)
		{
			throw new Exception("State type is invalid.");
		}
		if (!typeof(JCHOHHNPDKG).IsAssignableFrom(EPNADLJEHFK))
		{
			throw new Exception($"State type '{EPNADLJEHFK.FullName}' is invalid.");
		}
		JCHOHHNPDKG jCHOHHNPDKG = JJJALFFELEN(EPNADLJEHFK);
		if (jCHOHHNPDKG == null)
		{
			throw new Exception($"FSM '{typeof(JCHOHHNPDKG)}.{MOLMKCBPIAH}' can not start state '{EPNADLJEHFK.FullName}' which is not exist.");
		}
		BEMDEHDHPLG = 0f;
		PMPFNGJLIOL = jCHOHHNPDKG;
		PMPFNGJLIOL.GDFIIIIBNKO(this, LCHDHKPOFMB);
	}

	public JCHOHHNPDKG[] ODBGFGMENNM()
	{
		int num = 0;
		JCHOHHNPDKG[] array = new JCHOHHNPDKG[CPHJMNPNHJH.Count];
		foreach (KeyValuePair<Type, JCHOHHNPDKG> item in CPHJMNPNHJH)
		{
			array[num++] = item.Value;
		}
		return array;
	}

	public JCHOHHNPDKG JJJALFFELEN<T>() where T : JCHOHHNPDKG
	{
		JCHOHHNPDKG value = null;
		if (CPHJMNPNHJH.TryGetValue(typeof(T), out value))
		{
			return value;
		}
		return null;
	}

	public bool CGNINGFFNHK(JCHOHHNPDKG DCNCKLOKFJM)
	{
		Type type = DCNCKLOKFJM.GetType();
		if (CPHJMNPNHJH.ContainsKey(type))
		{
			ICGIBJMKKJL.HCACLDKOOCC("FSM '{0}.{1}' state '{2}' is already exist.", typeof(JCHOHHNPDKG), MOLMKCBPIAH, type);
			return false;
		}
		CPHJMNPNHJH.Add(type, DCNCKLOKFJM);
		DCNCKLOKFJM.FAGHHFMMNLH(this);
		return true;
	}

	public void Start<T>(object LCHDHKPOFMB = null) where T : JCHOHHNPDKG
	{
		if (PKDGPAJBEAC)
		{
			throw new Exception("FSM is running, can not start again.");
		}
		JCHOHHNPDKG jCHOHHNPDKG = JJJALFFELEN<T>();
		if (jCHOHHNPDKG == null)
		{
			throw new Exception($"FSM '{typeof(T)}.{MOLMKCBPIAH}' can not start state '{typeof(T).FullName}' which is not exist.");
		}
		BEMDEHDHPLG = 0f;
		PMPFNGJLIOL = jCHOHHNPDKG;
		PMPFNGJLIOL.GDFIIIIBNKO(this, LCHDHKPOFMB);
	}

	public override void Update(float LPEDLCHNPJK, float AANEOANGHGB)
	{
		if (PMPFNGJLIOL != null)
		{
			BEMDEHDHPLG += LPEDLCHNPJK;
			PMPFNGJLIOL.LKOLLIOIEBI(this, LPEDLCHNPJK, AANEOANGHGB);
		}
	}

	public object OBOONDNMPED(Type EPNADLJEHFK, object LCHDHKPOFMB = null)
	{
		if (PMPFNGJLIOL == null)
		{
			throw new Exception("Current state is invalid.");
		}
		JCHOHHNPDKG jCHOHHNPDKG = JJJALFFELEN(EPNADLJEHFK);
		if (jCHOHHNPDKG == null)
		{
			throw new Exception($"FSM '{typeof(JCHOHHNPDKG)}.{MOLMKCBPIAH}' can not change state to '{EPNADLJEHFK.FullName}' which is not exist.");
		}
		PMPFNGJLIOL.FAHBAIGEDHJ(this, jCHOHHNPDKG);
		MCNIJMNIIDI = PMPFNGJLIOL;
		BEMDEHDHPLG = 0f;
		PMPFNGJLIOL = jCHOHHNPDKG;
		PMPFNGJLIOL.GDFIIIIBNKO(this, LCHDHKPOFMB);
		return PMPFNGJLIOL;
	}

	public PMHLCLKODFC()
	{
		OGAHJJLDFAI = null;
		CPHJMNPNHJH = new Dictionary<Type, JCHOHHNPDKG>();
		KPAIPHJAGNP = new Dictionary<string, object>();
		MCNIJMNIIDI = null;
		PMPFNGJLIOL = null;
		BEMDEHDHPLG = 0f;
		DEKHOAPAIKI = true;
	}

	public bool CLOIGAPKOJL(object KLEKEKBHFIK, int EBIKBKEKOHI, object LCHDHKPOFMB)
	{
		if (PMPFNGJLIOL == null)
		{
			throw new Exception("Current state is invalid.");
		}
		if (!PMPFNGJLIOL.GADGPIKLDGC(this, KLEKEKBHFIK, EBIKBKEKOHI, LCHDHKPOFMB))
		{
			if (EKAOCDINPMF != null)
			{
				EKAOCDINPMF.GADGPIKLDGC(this, KLEKEKBHFIK, EBIKBKEKOHI, LCHDHKPOFMB);
			}
			return false;
		}
		return true;
	}

	public JCHOHHNPDKG JJJALFFELEN(Type EPNADLJEHFK)
	{
		if (EPNADLJEHFK == null)
		{
			throw new Exception("State type is invalid.");
		}
		if (!typeof(JCHOHHNPDKG).IsAssignableFrom(EPNADLJEHFK))
		{
			throw new Exception($"State type '{EPNADLJEHFK.FullName}' is invalid.");
		}
		JCHOHHNPDKG value = null;
		if (CPHJMNPNHJH.TryGetValue(EPNADLJEHFK, out value))
		{
			return value;
		}
		return null;
	}
}
