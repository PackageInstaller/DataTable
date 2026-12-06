using System;
using System.Collections.Generic;

[AKKEFECJKHH]
public sealed class KNKMJFCBJNF<T> : PJPKGHJDEOE, global::HNKLHDJFJJL<T> where T : class
{
	private T OGAHJJLDFAI;

	private readonly Dictionary<Type, global::LKIEDBJHDOG<T>> CPHJMNPNHJH;

	private readonly Dictionary<string, object> KPAIPHJAGNP;

	private global::LKIEDBJHDOG<T> MCNIJMNIIDI;

	private global::LKIEDBJHDOG<T> PMPFNGJLIOL;

	private global::LKIEDBJHDOG<T> JHBODHOPKHF;

	private global::EGPLJDNJKAD<T> EKAOCDINPMF;

	private float BEMDEHDHPLG;

	private bool DEKHOAPAIKI;

	public T GIHKAGKCKEL => OGAHJJLDFAI;

	public override Type CBAEONKPOGK => typeof(T);

	public override int PGIPELNKPDD => CPHJMNPNHJH.Count;

	public override bool PKDGPAJBEAC => PMPFNGJLIOL != null;

	public override bool MKLKIMEMKAM => DEKHOAPAIKI;

	public global::LKIEDBJHDOG<T> LNIBOOHEIAD => PMPFNGJLIOL;

	public global::LKIEDBJHDOG<T> LHGGJCBBHBA => MCNIJMNIIDI;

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

	public override void Update(float LPEDLCHNPJK, float AANEOANGHGB)
	{
		if (PMPFNGJLIOL != null)
		{
			BEMDEHDHPLG += LPEDLCHNPJK;
			PMPFNGJLIOL.LKOLLIOIEBI(this, LPEDLCHNPJK, AANEOANGHGB);
		}
	}

	public bool IMOGPMEDCFM(Type EPNADLJEHFK)
	{
		if (EPNADLJEHFK == null)
		{
			throw new Exception("State type is invalid.");
		}
		if (!typeof(global::LKIEDBJHDOG<T>).IsAssignableFrom(EPNADLJEHFK))
		{
			throw new Exception($"State type '{EPNADLJEHFK.FullName}' is invalid.");
		}
		return CPHJMNPNHJH.ContainsKey(EPNADLJEHFK);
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
		if (!typeof(global::LKIEDBJHDOG<T>).IsAssignableFrom(EPNADLJEHFK))
		{
			throw new Exception($"State type '{EPNADLJEHFK.FullName}' is invalid.");
		}
		global::LKIEDBJHDOG<T> lKIEDBJHDOG = JJJALFFELEN(EPNADLJEHFK);
		if (lKIEDBJHDOG == null)
		{
			throw new Exception($"FSM '{typeof(T)}.{MOLMKCBPIAH}' can not start state '{EPNADLJEHFK.FullName}' which is not exist.");
		}
		BEMDEHDHPLG = 0f;
		PMPFNGJLIOL = lKIEDBJHDOG;
		PMPFNGJLIOL.GDFIIIIBNKO(this, LCHDHKPOFMB);
	}

	public void Start<TState>(object LCHDHKPOFMB = null) where TState : global::LKIEDBJHDOG<T>
	{
		if (PKDGPAJBEAC)
		{
			throw new Exception("FSM is running, can not start again.");
		}
		global::LKIEDBJHDOG<T> lKIEDBJHDOG = JJJALFFELEN<TState>();
		if (lKIEDBJHDOG == null)
		{
			throw new Exception($"FSM '{typeof(T)}.{MOLMKCBPIAH}' can not start state '{typeof(TState).FullName}' which is not exist.");
		}
		BEMDEHDHPLG = 0f;
		PMPFNGJLIOL = lKIEDBJHDOG;
		PMPFNGJLIOL.GDFIIIIBNKO(this, LCHDHKPOFMB);
	}

	public static global::KNKMJFCBJNF<T> CPHAJOBJLKL(string LOFOELMBDBM, T AGFOOEIJDHF, global::EGPLJDNJKAD<T> DPCPNOJGPBI, params global::LKIEDBJHDOG<T>[] BJFADKFHDDO)
	{
		if (AGFOOEIJDHF == null)
		{
			throw new Exception("FSM owner is invalid.");
		}
		if (BJFADKFHDDO == null || BJFADKFHDDO.Length < 1)
		{
			throw new Exception("FSM states is invalid.");
		}
		global::KNKMJFCBJNF<T> kNKMJFCBJNF = new global::KNKMJFCBJNF<T>();
		kNKMJFCBJNF.MOLMKCBPIAH = LOFOELMBDBM;
		kNKMJFCBJNF.OGAHJJLDFAI = AGFOOEIJDHF;
		kNKMJFCBJNF.EKAOCDINPMF = DPCPNOJGPBI;
		foreach (global::LKIEDBJHDOG<T> lKIEDBJHDOG in BJFADKFHDDO)
		{
			if (lKIEDBJHDOG == null)
			{
				throw new Exception("FSM states is invalid.");
			}
			Type type = lKIEDBJHDOG.GetType();
			if (kNKMJFCBJNF.CPHJMNPNHJH.ContainsKey(type))
			{
				throw new Exception($"FSM '{typeof(T)}.{LOFOELMBDBM}' state '{type}' is already exist.");
			}
			kNKMJFCBJNF.CPHJMNPNHJH.Add(type, lKIEDBJHDOG);
			lKIEDBJHDOG.FAGHHFMMNLH(kNKMJFCBJNF);
		}
		kNKMJFCBJNF.DEKHOAPAIKI = false;
		return kNKMJFCBJNF;
	}

	public bool IMOGPMEDCFM<TState>() where TState : global::LKIEDBJHDOG<T>
	{
		return CPHJMNPNHJH.ContainsKey(typeof(TState));
	}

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

	public KNKMJFCBJNF()
	{
		OGAHJJLDFAI = null;
		CPHJMNPNHJH = new Dictionary<Type, global::LKIEDBJHDOG<T>>();
		KPAIPHJAGNP = new Dictionary<string, object>();
		MCNIJMNIIDI = null;
		PMPFNGJLIOL = null;
		BEMDEHDHPLG = 0f;
		DEKHOAPAIKI = true;
	}

	public global::LKIEDBJHDOG<T> JJJALFFELEN(Type EPNADLJEHFK)
	{
		if (EPNADLJEHFK == null)
		{
			throw new Exception("State type is invalid.");
		}
		if (!typeof(global::LKIEDBJHDOG<T>).IsAssignableFrom(EPNADLJEHFK))
		{
			throw new Exception($"State type '{EPNADLJEHFK.FullName}' is invalid.");
		}
		global::LKIEDBJHDOG<T> value = null;
		if (CPHJMNPNHJH.TryGetValue(EPNADLJEHFK, out value))
		{
			return value;
		}
		return null;
	}

	public object OBOONDNMPED(Type EPNADLJEHFK, object LCHDHKPOFMB = null)
	{
		if (PMPFNGJLIOL == null)
		{
			throw new Exception("Current state is invalid.");
		}
		global::LKIEDBJHDOG<T> lKIEDBJHDOG = JJJALFFELEN(EPNADLJEHFK);
		if (lKIEDBJHDOG == null)
		{
			throw new Exception($"FSM '{typeof(T)}.{MOLMKCBPIAH}' can not change state to '{EPNADLJEHFK.FullName}' which is not exist.");
		}
		PMPFNGJLIOL.FAHBAIGEDHJ(this, lKIEDBJHDOG);
		MCNIJMNIIDI = PMPFNGJLIOL;
		BEMDEHDHPLG = 0f;
		PMPFNGJLIOL = lKIEDBJHDOG;
		PMPFNGJLIOL.GDFIIIIBNKO(this, LCHDHKPOFMB);
		return PMPFNGJLIOL;
	}

	public TData GHMPEKMPECH<TData>(string LOFOELMBDBM)
	{
		object obj = GHMPEKMPECH(LOFOELMBDBM);
		if (obj != null)
		{
			return (TData)obj;
		}
		return default;
	}

	public global::LKIEDBJHDOG<T>[] ODBGFGMENNM()
	{
		int num = 0;
		global::LKIEDBJHDOG<T>[] array = new global::LKIEDBJHDOG<T>[CPHJMNPNHJH.Count];
		foreach (KeyValuePair<Type, global::LKIEDBJHDOG<T>> item in CPHJMNPNHJH)
		{
			array[num++] = item.Value;
		}
		return array;
	}

	public void PKBKGFGNFBL(string LOFOELMBDBM, object DMLAAAJAFLL)
	{
		if (string.IsNullOrEmpty(LOFOELMBDBM))
		{
			throw new Exception("Data name is invalid.");
		}
		KPAIPHJAGNP.set_Item(LOFOELMBDBM, DMLAAAJAFLL);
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

	public TState JJJALFFELEN<TState>() where TState : global::LKIEDBJHDOG<T>
	{
		global::LKIEDBJHDOG<T> value = null;
		if (CPHJMNPNHJH.TryGetValue(typeof(TState), out value))
		{
			return (TState)value;
		}
		return null;
	}

	public override void KDJGOAOGOLM()
	{
		if (PMPFNGJLIOL != null)
		{
			PMPFNGJLIOL.FAHBAIGEDHJ(this, null);
		}
		foreach (KeyValuePair<Type, global::LKIEDBJHDOG<T>> item in CPHJMNPNHJH)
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

	public void BCODCHKEJMG(object LCHDHKPOFMB = null)
	{
		if (PMPFNGJLIOL == null)
		{
			throw new Exception("Current state is invalid.");
		}
		global::LKIEDBJHDOG<T> lKIEDBJHDOG = LHGGJCBBHBA;
		PMPFNGJLIOL.FAHBAIGEDHJ(this, lKIEDBJHDOG);
		MCNIJMNIIDI = PMPFNGJLIOL;
		BEMDEHDHPLG = 0f;
		PMPFNGJLIOL = lKIEDBJHDOG;
		PMPFNGJLIOL.GDFIIIIBNKO(this, LCHDHKPOFMB);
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

	public void PKBKGFGNFBL<TData>(string LOFOELMBDBM, TData DMLAAAJAFLL)
	{
		if (string.IsNullOrEmpty(LOFOELMBDBM))
		{
			throw new Exception("Data name is invalid.");
		}
		KPAIPHJAGNP.set_Item(LOFOELMBDBM, (object)DMLAAAJAFLL);
	}

	public void ODBGFGMENNM(List<global::LKIEDBJHDOG<T>> JNPKKNPHAOK)
	{
		if (JNPKKNPHAOK == null)
		{
			throw new Exception("Results is invalid.");
		}
		JNPKKNPHAOK.Clear();
		foreach (KeyValuePair<Type, global::LKIEDBJHDOG<T>> item in CPHJMNPNHJH)
		{
			JNPKKNPHAOK.Add(item.Value);
		}
	}

	public bool HMCAMIAPLCE(string LOFOELMBDBM)
	{
		if (string.IsNullOrEmpty(LOFOELMBDBM))
		{
			throw new Exception("Data name is invalid.");
		}
		return KPAIPHJAGNP.ContainsKey(LOFOELMBDBM);
	}

	public bool DAOJPPHNMNE(string LOFOELMBDBM)
	{
		if (string.IsNullOrEmpty(LOFOELMBDBM))
		{
			throw new Exception("Data name is invalid.");
		}
		return KPAIPHJAGNP.Remove(LOFOELMBDBM);
	}

	public TState OBOONDNMPED<TState>(object LCHDHKPOFMB = null) where TState : global::LKIEDBJHDOG<T>
	{
		return OBOONDNMPED(typeof(TState), LCHDHKPOFMB) as TState;
	}
}
