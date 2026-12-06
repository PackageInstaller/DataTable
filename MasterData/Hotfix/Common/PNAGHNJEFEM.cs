using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using GF2.BattleRecorder;
using ProtoCsmsg;
using ProtoObject;

[AKKEFECJKHH]
public abstract class PNAGHNJEFEM : FPKJNKJODNN, EJNPNLJPIGJ
{
	protected INNEPKDCCGK PEIMNEINELE;

	[CompilerGenerated]
	private StageSide AFMKONIKEIO__BackingField = StageSide.Player1;

	[CompilerGenerated]
	private StageSide HGFNOIDJIAK__BackingField = StageSide.Player2;

	[CompilerGenerated]
	private COEAFFDHKOD OHMHPLDGJMM__BackingField;

	[CompilerGenerated]
	private long DGBLJHAIIAG__BackingField;

	[CompilerGenerated]
	private NBCRecorder COFNAIHLEEL__BackingField;

	[CompilerGenerated]
	private StageOther KEGLIGEOMAB__BackingField;

	[CompilerGenerated]
	private readonly object CGHMJHJAPDO__BackingField;

	private NFFBAGPNLOF FIEPLELLKAI;

	[CompilerGenerated]
	private readonly HashSet<KAPDDFHCLLF> AJKANMNLBHO__BackingField = new HashSet<KAPDDFHCLLF>();

	[AKKEFECJKHH]
	protected Dictionary<Type, KFINOEEEPJJ> MKKJIJANGCM = new Dictionary<Type, KFINOEEEPJJ>();

	[AKKEFECJKHH]
	protected Dictionary<Type, GBGKODMIKAO> FOAFOAKABGJ = new Dictionary<Type, GBGKODMIKAO>();

	[AKKEFECJKHH]
	protected Dictionary<Type, GBGKODMIKAO> BDBCEACCJFM = new Dictionary<Type, GBGKODMIKAO>();

	[AKKEFECJKHH]
	protected Dictionary<Type, HashSet<Type>> IPJEHPFDJLD = new Dictionary<Type, HashSet<Type>>();

	[AKKEFECJKHH]
	private Dictionary<Type, HashSet<Action<GBGKODMIKAO>>> FBIDFJEBAEN = new Dictionary<Type, HashSet<Action<GBGKODMIKAO>>>();

	[AKKEFECJKHH]
	private global::CBJBMMNFNCJ<List<Action<GBGKODMIKAO>>> MAFKJAEOEAK = new global::CBJBMMNFNCJ<List<Action<GBGKODMIKAO>>>(4);

	[CompilerGenerated]
	private LAGDGBCOLJP MAMPFILAKOP__BackingField;

	protected IServiceProvider EDAEJICEOLN;

	public StageSide PLPMIMIMGCB
	{
		[CompilerGenerated]
		get
		{
			return AFMKONIKEIO__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			AFMKONIKEIO__BackingField = value;
		}
	}

	public StageSide PEMKBPECDED
	{
		[CompilerGenerated]
		get
		{
			return HGFNOIDJIAK__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			HGFNOIDJIAK__BackingField = value;
		}
	}

	public COEAFFDHKOD OMNMBGLKBOL
	{
		[CompilerGenerated]
		get
		{
			return OHMHPLDGJMM__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			OHMHPLDGJMM__BackingField = value;
		}
	}

	public long JBKAGNAHCPG
	{
		[CompilerGenerated]
		get
		{
			return DGBLJHAIIAG__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			DGBLJHAIIAG__BackingField = value;
		}
	}

	public virtual NBCRecorder HDLLEENHECA
	{
		[CompilerGenerated]
		get
		{
			return COFNAIHLEEL__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			COFNAIHLEEL__BackingField = value;
		}
	}

	public virtual StageOther HANLLKICLBO
	{
		[CompilerGenerated]
		get
		{
			return KEGLIGEOMAB__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			KEGLIGEOMAB__BackingField = value;
		}
	}

	public virtual object PGHFDOKFGJO
	{
		[CompilerGenerated]
		get
		{
			return CGHMJHJAPDO__BackingField;
		}
	}

	public NFFBAGPNLOF CHOJENMFDCM => FIEPLELLKAI;

	[AKKEFECJKHH]
	public HashSet<KAPDDFHCLLF> NIBAGKCFBHC
	{
		[CompilerGenerated]
		get
		{
			return AJKANMNLBHO__BackingField;
		}
	}

	[AKKEFECJKHH]
	public LAGDGBCOLJP EDJONGGPIBN
	{
		[CompilerGenerated]
		get
		{
			return MAMPFILAKOP__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			MAMPFILAKOP__BackingField = value;
		}
	}

	public virtual void OFCHJEBIIKP()
	{
		if (OMNMBGLKBOL != COEAFFDHKOD.Stop)
		{
			OMNMBGLKBOL = COEAFFDHKOD.Stop;
		}
	}

	protected PNAGHNJEFEM(INNEPKDCCGK LBAGFFMFJLC, HNOIJIAPLAD PLIAKPIMEOB)
	{
		PEIMNEINELE = LBAGFFMFJLC;
		LBAGFFMFJLC.EEJDOMEICDN.GJPJLECLPHJ = PLIAKPIMEOB;
	}

	public void AAOGPAHNNHK(NFFBAGPNLOF FLFDCHOOANI)
	{
		FIEPLELLKAI = FLFDCHOOANI;
	}

	public IT CDEIPCNEAHL<IT>(IT AEBBHGHLLHC) where IT : GBGKODMIKAO
	{
		PEIMNEINELE.JMIJKFHFCBK(AEBBHGHLLHC);
		NFEDKHEPKNI<IT>(AEBBHGHLLHC);
		return AEBBHGHLLHC;
	}

	public void EMHJDPDCEHC<IT>(IT AEBBHGHLLHC) where IT : GBGKODMIKAO
	{
		IT val = PEIMNEINELE.NKGFNBPBCGI<IT>();
		bool flag = FOAFOAKABGJ.ContainsKey(typeof(IT));
		DPJJKIIPOOP<IT>();
		JMIJKFHFCBK(AEBBHGHLLHC);
		MONIEJHFIIF(typeof(IT), AEBBHGHLLHC);
		if ((val != null) & flag)
		{
			val.Release();
		}
	}

	public virtual void IJMGEPACICN()
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public virtual void OIDGFPIENGH(Action<IABCJINPGJE> MGCKAAFJNKF)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	private void HIFACCBGMMP()
	{
		Dictionary<Type, int> dictionary = new Dictionary<Type, int>();
		foreach (KeyValuePair<Type, HashSet<Type>> item in IPJEHPFDJLD)
		{
			if (!BDBCEACCJFM.ContainsKey(item.Key))
			{
				continue;
			}
			if (BDBCEACCJFM.ContainsKey(item.Key) && !dictionary.ContainsKey(item.Key))
			{
				dictionary.Add(item.Key, 0);
			}
			foreach (Type item2 in item.Value)
			{
				if (BDBCEACCJFM.ContainsKey(item2))
				{
					if (!dictionary.ContainsKey(item2))
					{
						dictionary.Add(item2, 0);
					}
					dictionary.get_Item(item2)++;
				}
			}
		}
		Queue<Type> queue = new Queue<Type>();
		foreach (KeyValuePair<Type, int> item3 in dictionary)
		{
			if (item3.Value == 0)
			{
				queue.Enqueue(item3.Key);
			}
		}
		while (queue.Count != 0)
		{
			Type key = queue.Dequeue();
			if (BDBCEACCJFM.ContainsKey(key))
			{
				BDBCEACCJFM.get_Item(key).Init(PEIMNEINELE);
			}
			foreach (Type item4 in IPJEHPFDJLD.get_Item(key))
			{
				if (BDBCEACCJFM.ContainsKey(item4))
				{
					dictionary.get_Item(item4)--;
					if (dictionary.get_Item(item4) == 0)
					{
						queue.Enqueue(item4);
					}
				}
			}
		}
	}

	public abstract void BFDANJGANNM(StageBattle LJCJKHOPPEL, StageOther AKBBDBGCBGD);

	public virtual void GCOIBHGFMOC()
	{
		MKKJIJANGCM.Clear();
		BDBCEACCJFM.Clear();
		foreach (KeyValuePair<Type, GBGKODMIKAO> item in FOAFOAKABGJ)
		{
			if (item.Value is MIOAPIMMMDB mIOAPIMMMDB)
			{
				mIOAPIMMMDB.HDIFHAOMDAO();
			}
		}
		foreach (KeyValuePair<Type, GBGKODMIKAO> item2 in FOAFOAKABGJ)
		{
			item2.Value.Release();
		}
		FOAFOAKABGJ.Clear();
		IPJEHPFDJLD.Clear();
		FBIDFJEBAEN.Clear();
		MAFKJAEOEAK.FCPGOMPBDOK(0);
		OMNMBGLKBOL = COEAFFDHKOD.End;
		HDLLEENHECA = null;
		NIBAGKCFBHC.Clear();
		PEIMNEINELE.GCOIBHGFMOC();
		PEIMNEINELE = null;
	}

	public abstract void BLFPGCKKFLE(StageBattle LJCJKHOPPEL, StageOther AKBBDBGCBGD);

	public INNEPKDCCGK EMLACPILNKI()
	{
		return PEIMNEINELE;
	}

	public virtual void EAALKIIMEHK(PCIINAAEJCL PFLGFEHHHDO)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public virtual void BGEIFPKJBJP(NBCRecorder BGJCLEHHLPN)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public PNAGHNJEFEM()
	{
	}

	public virtual void JPAEJOILPNH()
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	protected virtual void OOEIEEAOFGE()
	{
		HIFACCBGMMP();
		OMNMBGLKBOL = COEAFFDHKOD.Init;
	}

	public virtual void PKLCIDMAGMO()
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public virtual void GGMBBFPLMHH()
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	private void MONIEJHFIIF(Type PAPJDGEPNMB, GBGKODMIKAO LKMMLCMLMIN)
	{
		if (!FBIDFJEBAEN.TryGetValue(PAPJDGEPNMB, out var value))
		{
			return;
		}
		List<Action<GBGKODMIKAO>> list = MAFKJAEOEAK.KIOMHMGBHLJ();
		list.AddRange(value);
		foreach (Action<GBGKODMIKAO> item in list)
		{
			item(LKMMLCMLMIN);
		}
		list.Clear();
		MAFKJAEOEAK.GCOIBHGFMOC(list);
	}

	public virtual void EOFFLOAGNEJ(MLFDMFHLKCJ NAMCBNHFBKP)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public bool FAJGLFIGNEJ(KAPDDFHCLLF PHCHPJFAKBB)
	{
		return NIBAGKCFBHC.Add(PHCHPJFAKBB);
	}

	public virtual void Start()
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public virtual PCIINAAEJCL NCHAOPMPIGE()
	{
		/*Error: Read out of bounds.*/;
	}

	public void PHKCPLAPDCO(params StageSide[] LEFLLFJHLNH)
	{
		PLPMIMIMGCB = LEFLLFJHLNH[0];
		PEMKBPECDED = StageSide.Player2;
	}

	private void DPJJKIIPOOP<IT>() where IT : GBGKODMIKAO
	{
		PEIMNEINELE.DPJJKIIPOOP<IT>();
		ECDIAGALEIB<IT>();
	}

	public virtual void KJIKBJOPADB(Action<Exception> AKKLOFIIDKE)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public void PBOOBKKNOKB(IServiceProvider MBEAKNLJDEM)
	{
		EDAEJICEOLN = MBEAKNLJDEM;
	}

	public virtual void NMMPIBKFIDE(NBCOP OBAIPGKGPAH)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public virtual void Update()
	{
		COEAFFDHKOD cOEAFFDHKOD = OMNMBGLKBOL;
		if ((uint)(cOEAFFDHKOD - 1) > 1u)
		{
			return;
		}
		foreach (KeyValuePair<Type, KFINOEEEPJJ> item in MKKJIJANGCM)
		{
			item.Value.Update();
		}
	}

	public void JMIJKFHFCBK<IT>(IT AEBBHGHLLHC) where IT : GBGKODMIKAO
	{
		PEIMNEINELE.JMIJKFHFCBK(AEBBHGHLLHC);
		NFEDKHEPKNI<IT>(AEBBHGHLLHC);
	}

	public virtual void DJGEAPEIENO(NBCOP OBAIPGKGPAH, StageSide ECPLMNIMDGH)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public virtual IBNIPDLJNJP PIHMDJCIJOG()
	{
		/*Error: Read out of bounds.*/;
	}

	protected virtual void NFEDKHEPKNI<IT>(GBGKODMIKAO AEBBHGHLLHC) where IT : GBGKODMIKAO
	{
		MethodInfo method;
		if (AEBBHGHLLHC is KFINOEEEPJJ kFINOEEEPJJ)
		{
			method = new Action(kFINOEEEPJJ.Update).Method;
			if (method.GetCustomAttribute<EGCLIHFPAFF>() == null && !MKKJIJANGCM.ContainsValue(kFINOEEEPJJ))
			{
				MKKJIJANGCM.Add(typeof(IT), kFINOEEEPJJ);
			}
		}
		method = new Action(AEBBHGHLLHC.Release).Method;
		if (method.GetCustomAttribute<EGCLIHFPAFF>() == null && !FOAFOAKABGJ.ContainsValue(AEBBHGHLLHC))
		{
			FOAFOAKABGJ.Add(typeof(IT), AEBBHGHLLHC);
		}
		method = new Action<INNEPKDCCGK>(AEBBHGHLLHC.Init).Method;
		if (method.GetCustomAttribute<EGCLIHFPAFF>() != null)
		{
			return;
		}
		if (!BDBCEACCJFM.ContainsValue(AEBBHGHLLHC))
		{
			BDBCEACCJFM.Add(typeof(IT), AEBBHGHLLHC);
		}
		IEnumerable<IOMHNDKNGCG> customAttributes = method.GetCustomAttributes<IOMHNDKNGCG>(inherit: true);
		if (!IPJEHPFDJLD.ContainsKey(typeof(IT)))
		{
			IPJEHPFDJLD.Add(typeof(IT), new HashSet<Type>());
		}
		foreach (IOMHNDKNGCG item in customAttributes)
		{
			Type[] aDILKPLJCGD = item.ADILKPLJCGD;
			foreach (Type key in aDILKPLJCGD)
			{
				if (!IPJEHPFDJLD.ContainsKey(key))
				{
					IPJEHPFDJLD.Add(key, new HashSet<Type>());
				}
				IPJEHPFDJLD.get_Item(key).Add(typeof(IT));
			}
		}
	}

	public bool ABHFEEKFBIH(KAPDDFHCLLF PHCHPJFAKBB)
	{
		return NIBAGKCFBHC.Remove(PHCHPJFAKBB);
	}

	public virtual void JBCMECONGJG(Exception ACBCOICCOFJ)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	private void ECDIAGALEIB<IT>() where IT : GBGKODMIKAO
	{
		MKKJIJANGCM.Remove(typeof(IT));
		FOAFOAKABGJ.Remove(typeof(IT));
		BDBCEACCJFM.Remove(typeof(IT));
	}
}
