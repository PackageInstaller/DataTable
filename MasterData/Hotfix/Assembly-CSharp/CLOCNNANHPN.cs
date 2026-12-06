using System;
using System.Runtime.CompilerServices;
using Activities.ActivityKittyCafe;
using CommonFrameWork;
using LogEngine;
using Spine;
using Spine.Unity;
using UnityEngine;
using UnityEngine.EventSystems;

public class CLOCNNANHPN
{
	[CompilerGenerated]
	private sealed class GFDJGIMHAOB
	{
		public CLOCNNANHPN _003C_003E4__this;

		public string targetAni;

		internal void OKNNPAIBAAM(TrackEntry trackEntry)
		{
			_003C_003E4__this.FBHEDLJLFOJ(targetAni);
		}

		public GFDJGIMHAOB()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private const string IMKHDGEPFCC = "KittyCafeCollectPanel_NewCat";

	private const string DCBPJPDHGPB = "KittyCafe_VFX_Switch";

	private uint IGOGFNALFKJ;

	private string HHELNLGHMJN;

	private bool KPCEJLCABCI;

	private GFSpine EAIAFLHHAKI;

	private SkeletonAnimation EMMPIGOBGGB;

	private GameObject AAFLPOEJELP;

	private GameObject CMMEBPDBMED;

	private GameObject PLMLDEMLBJM;

	private GameObject BAKFJLGFEFJ;

	private Transform JMEKFDBFBDE;

	private Transform IPAJGAFJMOD;

	public string EFGBOBEHCGC = MFACDEPEBID.MOAPPNEMJEO;

	private Vector2 JKFLDECMCDI;

	private bool IJBFBCOCHDN;

	private Camera LBIENJNLDJC;

	private bool ICIMEGEECII;

	public bool ACJOBJIEFBO;

	public Action<CLOCNNANHPN, PointerEventData> KCBJEEABHAM;

	public Action<CLOCNNANHPN, PointerEventData> HOIFFIIGKMB;

	public Action<CLOCNNANHPN, PointerEventData> HNHGEIBBBEJ;

	private Action<string, UnityEngine.Object, object> MEJDNLCMHPF;

	public uint LIBHHKGMPDG => IGOGFNALFKJ;

	public bool JHPBPHNNDNB => ICIMEGEECII;

	private void AIBFDPFPCIB(string LJOKKHADJFE, UnityEngine.Object BPNAMLNEDMJ, object KFGMKBJHBGB)
	{
		HCKNCFIMBOF(BPNAMLNEDMJ);
		if (MEJDNLCMHPF != null)
		{
			MEJDNLCMHPF(LJOKKHADJFE, BPNAMLNEDMJ, KFGMKBJHBGB);
		}
	}

	public bool MMLKGEJFGGL()
	{
		if (KPCEJLCABCI)
		{
			return true;
		}
		KGNGHEFCHIO(UnityEngine.Object.Instantiate(Singleton<JIHMNDGPNMF>.Instance.JGELCNKLOBF("Cat"), JMEKFDBFBDE));
		return true;
	}

	private void KGNGHEFCHIO(UnityEngine.Object BPNAMLNEDMJ)
	{
		HCKNCFIMBOF(BPNAMLNEDMJ);
		if (MEJDNLCMHPF != null)
		{
			MEJDNLCMHPF("", BPNAMLNEDMJ, null);
		}
	}

	private string GPMLDDFOLHB()
	{
		if (IGOGFNALFKJ == 0)
		{
			return string.Empty;
		}
		FNMBMMLEPIP dataById = LKPKEOCIFAI.IBOCFMLNHCO.GetDataById(IGOGFNALFKJ);
		if (dataById != null)
		{
			return dataById.MFEKAPNJEPA;
		}
		return string.Empty;
	}

	public void CDGBJPIFIIN(Transform NMMILDIJDLE)
	{
		if (!(NMMILDIJDLE == null))
		{
			JMEKFDBFBDE = NMMILDIJDLE;
			if (!(IPAJGAFJMOD == null))
			{
				IPAJGAFJMOD.SetParent(NMMILDIJDLE, worldPositionStays: false);
			}
		}
	}

	public void FNJBELJGJFD(bool MGAENHIMKNK)
	{
		if (!(EAIAFLHHAKI == null))
		{
			if (BAKFJLGFEFJ == null)
			{
				BAKFJLGFEFJ = Singleton<JIHMNDGPNMF>.Instance.HGAELDHMNFC("KittyCafe_VFX_Switch");
				BAKFJLGFEFJ.transform.SetParent(EAIAFLHHAKI.transform, worldPositionStays: false);
				BAKFJLGFEFJ.EOKOHGMAPGK(KBEBLHEANKM.EKCHDEJJGGA);
			}
			BAKFJLGFEFJ.KJKHOEOBEPE(JLDANEKNAAH: false);
			if (MGAENHIMKNK)
			{
				BAKFJLGFEFJ.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
		}
	}

	public void BDFLGNPDBEC(bool MGAENHIMKNK)
	{
		if (!(EAIAFLHHAKI == null))
		{
			if (PLMLDEMLBJM == null)
			{
				PLMLDEMLBJM = Singleton<JIHMNDGPNMF>.Instance.ICLGPIHGEBI("KittyCafeCollectPanel_NewCat");
				PLMLDEMLBJM.transform.SetParent(EAIAFLHHAKI.transform, worldPositionStays: false);
				PLMLDEMLBJM.EOKOHGMAPGK(KBEBLHEANKM.EKCHDEJJGGA);
			}
			PLMLDEMLBJM.KJKHOEOBEPE(JLDANEKNAAH: false);
			if (MGAENHIMKNK)
			{
				PLMLDEMLBJM.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
		}
	}

	public void JPGNMHPJGCI(Action<string, UnityEngine.Object, object> JJKNCOLEFOO)
	{
		MEJDNLCMHPF = JJKNCOLEFOO;
	}

	public void HIMPGBGDHKP(string LNIBCLPDDKN)
	{
		if (!(EAIAFLHHAKI == null))
		{
			EFGBOBEHCGC = LNIBCLPDDKN;
			FBHEDLJLFOJ(EFGBOBEHCGC);
		}
	}

	public void JDLBFOOIJEC(bool NMBFAHLNFFF)
	{
		if (!(EAIAFLHHAKI == null))
		{
			BoxCollider component = EAIAFLHHAKI.GetComponent<BoxCollider>();
			if (component != null)
			{
				component.enabled = NMBFAHLNFFF;
			}
		}
	}

	public void IBHLNCGFODE(int MOOIAKONNFG)
	{
		if (ICIMEGEECII && KPCEJLCABCI && !(AAFLPOEJELP == null))
		{
			AAFLPOEJELP.EOKOHGMAPGK(KBEBLHEANKM.EKCHDEJJGGA);
		}
	}

	public float PJJNEDBFLAF()
	{
		if (null == AAFLPOEJELP)
		{
			return float.MaxValue;
		}
		BoxCollider component = AAFLPOEJELP.GetComponent<BoxCollider>();
		if (null == component)
		{
			return float.MaxValue;
		}
		ActivityKittyCafePlayer activityKittyCafePlayer = MonoSingleton<ActivityKittyCafeHelper>.IMEHFOJFKKB.ModelManager.IOJEAFJFLEL;
		if (null == activityKittyCafePlayer)
		{
			return float.MaxValue;
		}
		Vector3 vector = activityKittyCafePlayer.DIGBPALPCIE();
		Vector3 b = component.ClosestPointOnBounds(vector);
		return Vector3.Distance(vector, b);
	}

	public void HKFFJMDINEM(string LNIBCLPDDKN, bool ABIFNFEAIOP)
	{
		if (!(EAIAFLHHAKI == null))
		{
			EFGBOBEHCGC = LNIBCLPDDKN;
			EAIAFLHHAKI.PADJHECFOCO(EFGBOBEHCGC, ABIFNFEAIOP);
		}
	}

	private void FBHEDLJLFOJ(string LNIBCLPDDKN)
	{
		GFDJGIMHAOB CS_0024_003C_003E8__locals5 = new GFDJGIMHAOB();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.targetAni = LNIBCLPDDKN;
		try
		{
			TrackEntry trackEntry = EAIAFLHHAKI.PGDLEPENCMN.SetAnimation(0, CS_0024_003C_003E8__locals5.targetAni, loop: false);
			float animationEnd = trackEntry.AnimationEnd;
			float num = 6f;
			float num2 = animationEnd - num;
			if (num2 < 0f)
			{
				num2 = 0f;
			}
			trackEntry.TrackTime = num2;
			trackEntry.Complete += (TrackEntry trackEntry2) =>
			{
				CS_0024_003C_003E8__locals5._003C_003E4__this.FBHEDLJLFOJ(CS_0024_003C_003E8__locals5.targetAni);
			};
		}
		catch (Exception)
		{
		}
	}

	public Transform MPBNLKINNMC()
	{
		if (EAIAFLHHAKI != null)
		{
			return MMJCJHGDHGJ.ELKJBCBJPNG(EAIAFLHHAKI.transform, "Ui_Upper");
		}
		return null;
	}

	public void ABDJHMBFMBN(bool NMBFAHLNFFF)
	{
		ICIMEGEECII = NMBFAHLNFFF;
		if (IPAJGAFJMOD != null)
		{
			IPAJGAFJMOD.gameObject.SetActive(NMBFAHLNFFF);
		}
	}

	public float LDLIOMMPMLA(string LNIBCLPDDKN)
	{
		if (EAIAFLHHAKI == null)
		{
			return 0f;
		}
		return EAIAFLHHAKI.LDLIOMMPMLA(LNIBCLPDDKN)?.Duration ?? 0f;
	}

	public void BKAIIPJBKLL(Vector3 HIBJHKBGELE)
	{
		if (!(IPAJGAFJMOD == null))
		{
			IPAJGAFJMOD.position = HIBJHKBGELE;
		}
	}

	public void GCOMOJDHOPL(bool OCIDBBHAIGP)
	{
		if (!(EAIAFLHHAKI == null))
		{
			IPAJGAFJMOD.localScale = new Vector3(OCIDBBHAIGP ? (-1.3f) : 1.3f, 1.3f, 1.3f);
		}
	}

	public void GCOIBHGFMOC()
	{
		if (PLMLDEMLBJM != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(PLMLDEMLBJM.transform.gameObject);
			PLMLDEMLBJM = null;
		}
		if (BAKFJLGFEFJ != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(BAKFJLGFEFJ.transform.gameObject);
			BAKFJLGFEFJ = null;
		}
		if (AAFLPOEJELP != null)
		{
			UnityEngine.Object.Destroy(AAFLPOEJELP.transform.gameObject);
			AAFLPOEJELP = null;
		}
		CMMEBPDBMED = null;
		KPCEJLCABCI = false;
		KCBJEEABHAM = null;
		HOIFFIIGKMB = null;
		HNHGEIBBBEJ = null;
		MEJDNLCMHPF = null;
		IGOGFNALFKJ = 0u;
		HHELNLGHMJN = "";
		EAIAFLHHAKI = null;
		EMMPIGOBGGB = null;
		JMEKFDBFBDE = null;
		IPAJGAFJMOD = null;
		EFGBOBEHCGC = MFACDEPEBID.MOAPPNEMJEO;
		JKFLDECMCDI = Vector2.zero;
		IJBFBCOCHDN = false;
		LBIENJNLDJC = null;
		ICIMEGEECII = false;
		ACJOBJIEFBO = false;
	}

	public void BLKEKEBECPI()
	{
		Vector3 hIBJHKBGELE = Singleton<LMAIIFAKIDH>.Instance.DNAPMHGODMK();
		BKAIIPJBKLL(hIBJHKBGELE);
	}

	public CLOCNNANHPN(uint LIBHHKGMPDG, Transform NMMILDIJDLE = null)
	{
		IGOGFNALFKJ = LIBHHKGMPDG;
		HHELNLGHMJN = GPMLDDFOLHB();
		JMEKFDBFBDE = NMMILDIJDLE;
		LBIENJNLDJC = Singleton<KOOODOBOGBA>.Instance.HJHBDOIFGHJ(KOOODOBOGBA.OFPKOLFGBEM.Default);
		KPCEJLCABCI = false;
		ABDJHMBFMBN(NMBFAHLNFFF: true);
	}

	public void BKAIIPJBKLL(Vector2 HIBJHKBGELE)
	{
		if (!(IPAJGAFJMOD == null))
		{
			IPAJGAFJMOD.position = HIBJHKBGELE;
		}
	}

	public bool BKEKONHMMOE()
	{
		if (KPCEJLCABCI)
		{
			return true;
		}
		Singleton<JIHMNDGPNMF>.Instance.INAMAANCGNF("Cat", AIBFDPFPCIB, JMEKFDBFBDE);
		return true;
	}

	private void HCKNCFIMBOF(UnityEngine.Object BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ == null)
		{
			return;
		}
		AAFLPOEJELP = BPNAMLNEDMJ as GameObject;
		if (AAFLPOEJELP == null)
		{
			return;
		}
		if (JMEKFDBFBDE == null)
		{
			UnityEngine.Object.Destroy(AAFLPOEJELP.transform.gameObject);
			return;
		}
		OCPKOJOMJJE.IBHLNCGFODE(AAFLPOEJELP, KBEBLHEANKM.HFBHJCMDEBI + 1, DEGIKJNDPNE: true);
		IPAJGAFJMOD = AAFLPOEJELP.GetComponent<Transform>();
		IPAJGAFJMOD.localScale = new Vector3(1.3f, 1.3f, 1.3f);
		Vector3 position = IPAJGAFJMOD.position;
		position.z -= 0.1f;
		IPAJGAFJMOD.position = position;
		IPAJGAFJMOD.SetAsLastSibling();
		if (ACJOBJIEFBO)
		{
			BLKEKEBECPI();
		}
		EAIAFLHHAKI = AAFLPOEJELP.GetComponent<GFSpine>();
		if (EAIAFLHHAKI == null)
		{
			LoggerHelper.Error("m_Spine 还未加载完成");
			return;
		}
		EAIAFLHHAKI.DFGBMGNIAOB(NMBFAHLNFFF: true);
		EAIAFLHHAKI.PBEDHJLFBHF(HHELNLGHMJN);
		if (IJBFBCOCHDN)
		{
			BKAIIPJBKLL(JKFLDECMCDI);
			IJBFBCOCHDN = false;
		}
		ABDJHMBFMBN(ICIMEGEECII);
		KPCEJLCABCI = true;
		if (PLMLDEMLBJM != null)
		{
			PLMLDEMLBJM.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		if (BAKFJLGFEFJ != null)
		{
			BAKFJLGFEFJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	public void PBEDHJLFBHF(uint PJMBHGEABBN)
	{
		if (ICIMEGEECII && KPCEJLCABCI)
		{
			IGOGFNALFKJ = PJMBHGEABBN;
			HHELNLGHMJN = GPMLDDFOLHB();
			EAIAFLHHAKI.PBEDHJLFBHF(HHELNLGHMJN);
		}
	}
}
