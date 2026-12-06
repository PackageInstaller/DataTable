using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public abstract class PMGFNCDEIDC : AGJEOIJMICO, EFLHNFKDIHH
{
	[CompilerGenerated]
	private bool OLFDAELEGNC__BackingField;

	[CompilerGenerated]
	private bool OAFGJFCIHMC__BackingField;

	[CompilerGenerated]
	private GameObject PIOBNLHKPKM__BackingField;

	[CompilerGenerated]
	private RectTransform JPNFDHOPBFD__BackingField;

	private Transform BPGHLBICNPO;

	private Transform KNAMIMPBGML;

	protected LuaBindingNew MANEBMKAMLM;

	private bool MNFAIGBOFKF;

	private bool KKDKBOMMJPF;

	private const string EKPALGJNNIE = "FadeIn";

	private const string JFDGPGHLCKL = "FadeOut";

	[CompilerGenerated]
	private EMGHOEPCKLH LDJGJFCNCPH__BackingField;

	protected Animator IOLNINABNNA;

	private int ECCLELMHFLP;

	private float HEPHHMAJEIN;

	private int NPHILEFOIIO;

	private float FFMDOFGAPIL;

	private bool IMHFADHFGBJ;

	private float BBNJGKDMFNP;

	private readonly List<AniTime> POFHNNDALNA = new List<AniTime>();

	private const float HKHINNAPJIN = 1f;

	[CompilerGenerated]
	private float PBLNFMIOJNP__BackingField;

	private const float ANMHKHEODOK = 0.33f;

	private float AAMPEFHFMIO;

	private bool BGDDCBAMHIC;

	private bool ENHAFHDKDAH;

	[CompilerGenerated]
	private HashSet<OMJIMOMDHDO> GNHAFPAMNLL__BackingField;

	private HashSet<OEHGDEILJEN> PJAIKLJAABF;

	private HashSet<Action<float>> PNCLLFFCBLC;

	private HashSet<Action> LIJIAGMBMIP;

	[CompilerGenerated]
	private BDFKKLCPFGI IGFACIHNPMN__BackingField;

	private bool HAGNJAONOHL;

	[CompilerGenerated]
	private APDHDNDBLFD ENHGDKGCFPP__BackingField;

	public bool MKLKIMEMKAM
	{
		[CompilerGenerated]
		get
		{
			return OLFDAELEGNC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OLFDAELEGNC__BackingField = value;
		}
	}

	public abstract int EMJFPDEDCPB { get; }

	public abstract string AJGKFGJFPIE { get; }

	public bool FDIOCHKGNKC
	{
		[CompilerGenerated]
		get
		{
			return OAFGJFCIHMC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OAFGJFCIHMC__BackingField = value;
		}
	}

	public bool NHINJBKIHMN
	{
		get
		{
			if (MNFAIGBOFKF && MFAEDABLJDB != null)
			{
				return MFAEDABLJDB.activeSelf;
			}
			return false;
		}
	}

	public GameObject MFAEDABLJDB
	{
		[CompilerGenerated]
		get
		{
			return PIOBNLHKPKM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PIOBNLHKPKM__BackingField = value;
		}
	}

	public RectTransform KLHFEKGGHDN
	{
		[CompilerGenerated]
		get
		{
			return JPNFDHOPBFD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JPNFDHOPBFD__BackingField = value;
		}
	}

	public EMGHOEPCKLH MLOFJMFNPON
	{
		[CompilerGenerated]
		get
		{
			return LDJGJFCNCPH__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			LDJGJFCNCPH__BackingField = value;
		}
	}

	public float AKBFDADOGHD
	{
		[CompilerGenerated]
		get
		{
			return PBLNFMIOJNP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PBLNFMIOJNP__BackingField = value;
		}
	}

	public HashSet<OMJIMOMDHDO> OEJMCBJKCPO
	{
		[CompilerGenerated]
		get
		{
			return GNHAFPAMNLL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GNHAFPAMNLL__BackingField = value;
		}
	}

	public BDFKKLCPFGI MDOEPDEILIN
	{
		[CompilerGenerated]
		get
		{
			return IGFACIHNPMN__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			IGFACIHNPMN__BackingField = value;
		}
	}

	public bool KGCFOODLHMC
	{
		get
		{
			if (HAGNJAONOHL)
			{
				return !(DMAIBPDOCDD.LCCKJLDEKND?.MEHMJEPCHEE ?? false);
			}
			return false;
		}
		protected set
		{
			HAGNJAONOHL = value;
		}
	}

	public APDHDNDBLFD ACAJCMJLKNO
	{
		[CompilerGenerated]
		get
		{
			return ENHGDKGCFPP__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			ENHGDKGCFPP__BackingField = value;
		}
	}

	public event Action<PMGFNCDEIDC> HGEDFCCBHAA;

	public event Action<PMGFNCDEIDC, string> GOBDBGNMAAJ;

	private void GLMNKMCJEJK(bool JLDANEKNAAH)
	{
		MFAEDABLJDB.SetActive(JLDANEKNAAH);
	}

	protected void HBOFFMCBFLO(KeyCode CLPIBAHMDDP)
	{
	}

	private void DJCFNIILJHO(bool NGFAJNGIJAP)
	{
		if (NGFAJNGIJAP)
		{
			return;
		}
		for (int i = 0; i < POFHNNDALNA.Count; i++)
		{
			AniTime aniTime = POFHNNDALNA.get_Item(i);
			if (aniTime == null)
			{
				continue;
			}
			Animator animator = aniTime.HOBEMOAPPDO;
			if (animator == null || animator.runtimeAnimatorController == null || !animator.gameObject.activeInHierarchy)
			{
				continue;
			}
			animator.enabled = true;
			AnimatorControllerParameter[] parameters = animator.parameters;
			foreach (AnimatorControllerParameter animatorControllerParameter in parameters)
			{
				if (animatorControllerParameter.type == AnimatorControllerParameterType.Trigger && animatorControllerParameter.name.EndsWith("FadeOut"))
				{
					animator.ResetTrigger(animatorControllerParameter.nameHash);
					animator.SetTrigger(animatorControllerParameter.nameHash);
				}
			}
		}
	}

	public void AKPGFBCHOBE(bool NGFAJNGIJAP = false)
	{
		if (NGFAJNGIJAP)
		{
			AAMPEFHFMIO = 0f;
		}
		else
		{
			AAMPEFHFMIO = AKBFDADOGHD;
			ENHAFHDKDAH = true;
		}
		DJCFNIILJHO(NGFAJNGIJAP);
		IOLNINABNNA.NKHPKKDCCLA("FadeIn");
		if (IMHFADHFGBJ)
		{
			IOLNINABNNA.NPLHKJDDACM("FadeOut");
		}
		else if (NPHILEFOIIO != 0)
		{
			if (NGFAJNGIJAP)
			{
				BBNJGKDMFNP = 0f;
				IOLNINABNNA.Play(NPHILEFOIIO, -1, 1f);
				IOLNINABNNA.Update(1f);
				MLOFJMFNPON = EMGHOEPCKLH.FadeOutFinish;
			}
			else
			{
				MLOFJMFNPON = EMGHOEPCKLH.FadeOut;
				BBNJGKDMFNP = FFMDOFGAPIL;
				IOLNINABNNA.enabled = true;
				IOLNINABNNA.Play(NPHILEFOIIO);
			}
		}
	}

	protected virtual void BNFHAFJAGEO(LuaBindingNew JFECKPKINIC)
	{
	}

	public virtual void IFEOEGOLKAI()
	{
		if (!FDIOCHKGNKC)
		{
			return;
		}
		foreach (Action item in LIJIAGMBMIP)
		{
			item();
		}
	}

	public virtual void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		if (!FDIOCHKGNKC)
		{
			return;
		}
		if (AAMPEFHFMIO > 0f)
		{
			AAMPEFHFMIO -= PHLIBECGKMO;
			if (AAMPEFHFMIO <= 0f && BGDDCBAMHIC)
			{
				BGDDCBAMHIC = false;
				if (MFAEDABLJDB != null)
				{
					GLMNKMCJEJK(JLDANEKNAAH: false);
				}
			}
		}
		foreach (Action<float> item in PNCLLFFCBLC)
		{
			item(PHLIBECGKMO);
		}
		if (!(BBNJGKDMFNP > 0f))
		{
			return;
		}
		BBNJGKDMFNP -= PHLIBECGKMO;
		if (BBNJGKDMFNP <= 0f)
		{
			switch (MLOFJMFNPON)
			{
			case EMGHOEPCKLH.FadeIn:
				MLOFJMFNPON = EMGHOEPCKLH.FadeInFinish;
				EHGDEJNJBGA();
				break;
			case EMGHOEPCKLH.FadeOut:
				MLOFJMFNPON = EMGHOEPCKLH.FadeOutFinish;
				AMCJGKHNAAD();
				break;
			}
		}
	}

	public void LPGHBBNLIFA()
	{
		MKLKIMEMKAM = false;
		OEJMCBJKCPO = new HashSet<OMJIMOMDHDO>();
		PNCLLFFCBLC = new HashSet<Action<float>>();
		LIJIAGMBMIP = new HashSet<Action>();
		PJAIKLJAABF = new HashSet<OEHGDEILJEN>();
		ACAJCMJLKNO = KDKIIMDDIBM(new APDHDNDBLFD());
		FAGHHFMMNLH();
	}

	protected virtual void FJDKBFGJDJG()
	{
	}

	private void AMINPJIBKAM()
	{
		if (IOLNINABNNA != null)
		{
			IOLNINABNNA.enabled = true;
			IOLNINABNNA.Rebind();
		}
		JELBEKIANEL(NGFAJNGIJAP: false);
		MLOFJMFNPON = EMGHOEPCKLH.FadeIn;
		BBNJGKDMFNP = HEPHHMAJEIN;
	}

	public void FJCKNDEFDKB(bool LAPECPONGPF)
	{
		MNFAIGBOFKF = true;
		BGDDCBAMHIC = false;
		AAMPEFHFMIO = 0f;
		ENHAFHDKDAH = false;
		if (FDIOCHKGNKC)
		{
			GLMNKMCJEJK(JLDANEKNAAH: true);
			OHFINPJHGHO(LAPECPONGPF);
			{
				foreach (OMJIMOMDHDO item in OEJMCBJKCPO)
				{
					item.OHFINPJHGHO(LAPECPONGPF);
				}
				return;
			}
		}
		KKDKBOMMJPF = true;
	}

	protected virtual void HNPFKHLMMMD(BDFKKLCPFGI DMLAAAJAFLL)
	{
	}

	public void PGNLGPIBOMP()
	{
		OMPEBCLAFBA();
		HPJINMPKBEM(NMBFAHLNFFF: true);
		foreach (OMJIMOMDHDO item in OEJMCBJKCPO)
		{
			item.OMPEBCLAFBA();
		}
	}

	public void MPCNKJNKGOL(BDFKKLCPFGI DMLAAAJAFLL)
	{
		MDOEPDEILIN = DMLAAAJAFLL;
		if (FDIOCHKGNKC)
		{
			KHKKOIACPJF(DMLAAAJAFLL);
		}
	}

	protected virtual void KHKKOIACPJF(BDFKKLCPFGI DMLAAAJAFLL)
	{
		foreach (OMJIMOMDHDO item in OEJMCBJKCPO)
		{
			if (item != null)
			{
				try
				{
					item.MPCNKJNKGOL(MDOEPDEILIN);
				}
				catch (Exception mHKAFCPGLBK)
				{
					ICGIBJMKKJL.HCACLDKOOCC("暗区UI组件[{0}]初始化异常: {1}", item.GetType().Name, mHKAFCPGLBK);
				}
			}
		}
	}

	public virtual void KMNADPMNPJA(int PAPJDGEPNMB, JJOEEGPJMJH FCMKJABEDAA)
	{
	}

	public void ALMBCFHECFE()
	{
		OIEOBHAPMEJ();
		HPJINMPKBEM(NMBFAHLNFFF: false);
		foreach (OMJIMOMDHDO item in OEJMCBJKCPO)
		{
			item.OIEOBHAPMEJ();
		}
	}

	protected virtual void IMMBAAMFMKB()
	{
	}

	public virtual void EFCHGDCELCG(List<int> JPFCMHEDDEJ, bool ADEACCHKJMC)
	{
	}

	protected virtual void OMPEBCLAFBA()
	{
	}

	protected virtual void OIEOBHAPMEJ()
	{
	}

	protected virtual void OHFINPJHGHO(bool LAPECPONGPF)
	{
		CCCEDIBMMAM();
	}

	public void ENGADFKMDHK(bool KOIOGLNOFPH = false)
	{
		foreach (OMJIMOMDHDO item in OEJMCBJKCPO)
		{
			item.FALCDMCOLAO(KOIOGLNOFPH);
		}
		FALCDMCOLAO(KOIOGLNOFPH);
	}

	protected abstract void OONPKLNIDAK();

	protected void CPABNECANMF(KeyCode CLPIBAHMDDP, Button ILBHDFODPJI, bool JAHJKNABLFO = false)
	{
	}

	public virtual void PHBGBJHIOGH(int CPLGBIHCNNA, IOEEGAIGBEJ CHLOOJCBMLD)
	{
	}

	public virtual void ONOINKGCHKO()
	{
	}

	public void BGEOHDGJPOC()
	{
		if (MKLKIMEMKAM)
		{
			return;
		}
		MKLKIMEMKAM = true;
		foreach (OMJIMOMDHDO item in OEJMCBJKCPO)
		{
			item.OONPKLNIDAK();
		}
		OONPKLNIDAK();
		HGEDFCCBHAA = null;
		GOBDBGNMAAJ = null;
	}

	protected virtual void FAGHHFMMNLH()
	{
	}

	public void CNOJEBGJKCK(BDFKKLCPFGI DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL.EMJFPDEDCPB != EMJFPDEDCPB)
		{
			return;
		}
		MDOEPDEILIN = DMLAAAJAFLL;
		HNPFKHLMMMD(DMLAAAJAFLL);
		foreach (OMJIMOMDHDO item in OEJMCBJKCPO)
		{
			item.CNOJEBGJKCK(MDOEPDEILIN);
		}
	}

	public void BNMIMODLHDJ()
	{
		MNFAIGBOFKF = false;
		if (!FDIOCHKGNKC)
		{
			return;
		}
		foreach (OMJIMOMDHDO item in OEJMCBJKCPO)
		{
			item.CBNHIAGIGNK();
		}
		CBNHIAGIGNK();
	}

	protected void OFDLEJHOCPA(KeyCode CLPIBAHMDDP, Action EKKHGACDHMG)
	{
	}

	protected virtual void AMCJGKHNAAD()
	{
	}

	public void GDCNKNLNPAN(GameObject FAICMKACIFL)
	{
		MFAEDABLJDB = FAICMKACIFL;
		IOLNINABNNA = MFAEDABLJDB.transform.GetChild(0).GetComponent<Animator>();
		if (IOLNINABNNA != null)
		{
			for (int i = 0; i < IOLNINABNNA.layerCount; i++)
			{
				AnimatorStateInfo currentAnimatorStateInfo = IOLNINABNNA.GetCurrentAnimatorStateInfo(i);
				if (currentAnimatorStateInfo.IsTag("FadeIn") || currentAnimatorStateInfo.IsName("FadeIn"))
				{
					ECCLELMHFLP = currentAnimatorStateInfo.shortNameHash;
					HEPHHMAJEIN = currentAnimatorStateInfo.length;
				}
				if (currentAnimatorStateInfo.IsTag("FadeOut") || currentAnimatorStateInfo.IsName("FadeOut"))
				{
					NPHILEFOIIO = currentAnimatorStateInfo.shortNameHash;
					FFMDOFGAPIL = currentAnimatorStateInfo.length;
				}
			}
			if (ECCLELMHFLP == 0 || NPHILEFOIIO == 0)
			{
				IMHFADHFGBJ = true;
			}
		}
		NIJBGOECOCM();
		if (MFAEDABLJDB.transform.childCount > 1)
		{
			BPGHLBICNPO = MFAEDABLJDB.transform.GetChild(1);
		}
		else
		{
			ICGIBJMKKJL.JDBICMFCDPD("View.transform.child can not get _windowRoot");
		}
		if (MFAEDABLJDB.transform.childCount > 2)
		{
			KNAMIMPBGML = MFAEDABLJDB.transform.GetChild(2);
		}
		else
		{
			ICGIBJMKKJL.JDBICMFCDPD("View.transform.child can not get _popupRoot");
		}
		KLHFEKGGHDN = MFAEDABLJDB.GetComponent<RectTransform>();
		LuaBindingNew component = MFAEDABLJDB.GetComponent<LuaBindingNew>();
		if (component != null)
		{
			MANEBMKAMLM = component;
			BNFHAFJAGEO(MANEBMKAMLM);
			foreach (OMJIMOMDHDO item in OEJMCBJKCPO)
			{
				item.GDCNKNLNPAN(MANEBMKAMLM);
			}
		}
		GLMNKMCJEJK(MNFAIGBOFKF);
		FDIOCHKGNKC = true;
		FJDKBFGJDJG();
		if (MDOEPDEILIN != null)
		{
			MPCNKJNKGOL(MDOEPDEILIN);
		}
		if (MNFAIGBOFKF && KKDKBOMMJPF)
		{
			KKDKBOMMJPF = false;
			OHFINPJHGHO(LAPECPONGPF: true);
			foreach (OMJIMOMDHDO item2 in OEJMCBJKCPO)
			{
				item2.OHFINPJHGHO(LAPECPONGPF: true);
			}
		}
		HGEDFCCBHAA?.Invoke(this);
	}

	protected virtual void EHGDEJNJBGA()
	{
	}

	private void NIJBGOECOCM()
	{
		POFHNNDALNA.Clear();
		MFAEDABLJDB.GetComponentsInChildren(includeInactive: true, POFHNNDALNA);
		for (int num = POFHNNDALNA.Count - 1; num >= 0; num--)
		{
			Animator animator = POFHNNDALNA.get_Item(num).HOBEMOAPPDO;
			if (animator == null || animator == IOLNINABNNA)
			{
				POFHNNDALNA.RemoveAt(num);
			}
		}
		AKBFDADOGHD = 0f;
		if (IOLNINABNNA != null)
		{
			if (NPHILEFOIIO != 0)
			{
				AKBFDADOGHD = FFMDOFGAPIL;
			}
			else
			{
				AKBFDADOGHD = 0.33f;
			}
		}
		for (int i = 0; i < POFHNNDALNA.Count; i++)
		{
			if (POFHNNDALNA.get_Item(i).m_FadeOutTime > AKBFDADOGHD)
			{
				AKBFDADOGHD = POFHNNDALNA.get_Item(i).m_FadeOutTime;
			}
		}
	}

	internal void PJNKLNAFPKI(string PGJKIKKCAPJ)
	{
		GOBDBGNMAAJ?.Invoke(this, PGJKIKKCAPJ);
	}

	private void JELBEKIANEL(bool NGFAJNGIJAP)
	{
		for (int i = 0; i < POFHNNDALNA.Count; i++)
		{
			AniTime aniTime = POFHNNDALNA.get_Item(i);
			if (aniTime == null)
			{
				continue;
			}
			Animator animator = aniTime.HOBEMOAPPDO;
			if (!(animator == null) && !(animator.runtimeAnimatorController == null) && animator.gameObject.activeInHierarchy)
			{
				animator.enabled = true;
				animator.Rebind();
				if (NGFAJNGIJAP)
				{
					animator.Update(Mathf.Max(aniTime.BOCJELACBBO, 1f));
				}
			}
		}
	}

	protected virtual void CBNHIAGIGNK()
	{
		AKPGFBCHOBE();
	}

	public void HPJINMPKBEM(bool NMBFAHLNFFF)
	{
		DMAIBPDOCDD.LCCKJLDEKND?.AGNOJJCLJPN(NMBFAHLNFFF);
		KGCFOODLHMC = NMBFAHLNFFF;
		ACAJCMJLKNO.JHPBPHNNDNB(NMBFAHLNFFF);
	}

	protected T KDKIIMDDIBM<T>(T EIKBPCDDPBM) where T : OMJIMOMDHDO
	{
		EIKBPCDDPBM.KEPGFKPHOJO(this);
		OEJMCBJKCPO.Add(EIKBPCDDPBM);
		if (EIKBPCDDPBM is OEHGDEILJEN item)
		{
			PJAIKLJAABF.Add(item);
		}
		if (EIKBPCDDPBM is AGJEOIJMICO aGJEOIJMICO)
		{
			PNCLLFFCBLC.Add(aGJEOIJMICO.LKOLLIOIEBI);
		}
		if (EIKBPCDDPBM is EFLHNFKDIHH eFLHNFKDIHH)
		{
			LIJIAGMBMIP.Add(eFLHNFKDIHH.IFEOEGOLKAI);
		}
		return EIKBPCDDPBM;
	}

	public void KOEBHNEGABE()
	{
		bool eNHAFHDKDAH = ENHAFHDKDAH;
		BGDDCBAMHIC = false;
		AAMPEFHFMIO = 0f;
		ENHAFHDKDAH = false;
		IMMBAAMFMKB();
		if (FDIOCHKGNKC)
		{
			GLMNKMCJEJK(MNFAIGBOFKF);
			if (!MNFAIGBOFKF)
			{
				IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.UI);
			}
			if (MNFAIGBOFKF & eNHAFHDKDAH)
			{
				AMINPJIBKAM();
			}
		}
		foreach (OMJIMOMDHDO item in OEJMCBJKCPO)
		{
			item.IMMBAAMFMKB();
		}
	}

	public void NBEFGIJIHBB(int EBIKBKEKOHI, IOEEGAIGBEJ CHLOOJCBMLD = null)
	{
		foreach (OEHGDEILJEN item in PJAIKLJAABF)
		{
			item.GADGPIKLDGC(EBIKBKEKOHI, CHLOOJCBMLD);
		}
	}

	public void CCCEDIBMMAM(bool NGFAJNGIJAP = false)
	{
		JELBEKIANEL(NGFAJNGIJAP);
		if (IMHFADHFGBJ)
		{
			IOLNINABNNA.NKHPKKDCCLA("FadeOut");
			IOLNINABNNA.NPLHKJDDACM("FadeIn");
		}
		else if (ECCLELMHFLP != 0)
		{
			if (NGFAJNGIJAP)
			{
				BBNJGKDMFNP = 0f;
				IOLNINABNNA.Play(ECCLELMHFLP, -1, 1f);
				IOLNINABNNA.Update(1f);
				MLOFJMFNPON = EMGHOEPCKLH.FadeInFinish;
			}
			else
			{
				MLOFJMFNPON = EMGHOEPCKLH.FadeIn;
				BBNJGKDMFNP = HEPHHMAJEIN;
				IOLNINABNNA.enabled = true;
				IOLNINABNNA.Play(ECCLELMHFLP);
			}
		}
	}

	protected virtual void FALCDMCOLAO(bool KOIOGLNOFPH)
	{
		AKPGFBCHOBE(KOIOGLNOFPH);
	}

	public virtual void HKHPGBEHBPO(int CPLGBIHCNNA)
	{
	}
}
