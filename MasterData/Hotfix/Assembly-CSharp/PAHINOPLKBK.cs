using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PAHINOPLKBK
{
	public class MMNBKAPOFAK : global::EDELCGCIDME<int>
	{
		public int JGHOMMNALCB;

		public string MOLMKCBPIAH
		{
			get
			{
				if (JGHOMMNALCB != 0)
				{
					return HOMJKCMHFCE.OEFJKLGKDEC(596033);
				}
				return HOMJKCMHFCE.OEFJKLGKDEC(596032);
			}
		}

		public MMNBKAPOFAK(int JFDBEBMJNEE)
		{
			JGHOMMNALCB = JFDBEBMJNEE;
		}

		public void JDFJOKBIIHK(List<int> JPFCMHEDDEJ, bool JOOGCPECIOF)
		{
		}
	}

	public int MMABMKNFHBL;

	public global::LGNCCELJDJA<int> BPNAMLNEDMJ;

	public global::KKOINPFMOIF<int> LDKFAALMELB;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text BALPIFAECBK;

	private ScrollListChild LGFECFFAGDG;

	private Animator BDOHHLOOFPP;

	public void MHEEICBDOEE()
	{
	}

	[CompilerGenerated]
	private void HKLIPFHOBAL()
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}

	[CompilerGenerated]
	private void KLDGIADPJPH()
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		BALPIFAECBK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Des");
		LGFECFFAGDG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Screen");
		BDOHHLOOFPP = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Self");
	}

	public void BLIMOPENKNN()
	{
		DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(596037);
		bool flag = Singleton<JEJFJPOIEMN>.Instance.FNHILKKAINB(Singleton<JEJFJPOIEMN>.Instance.AJAMDKIGBBK());
		BALPIFAECBK.text = HOMJKCMHFCE.OEFJKLGKDEC(596043);
		BDOHHLOOFPP.SetBool("Bool", flag);
		if (!flag)
		{
			LGFECFFAGDG.KJKHOEOBEPE(JLDANEKNAAH: false);
			MMABMKNFHBL = Singleton<JEJFJPOIEMN>.Instance.CLONOENCNFM;
			return;
		}
		LGFECFFAGDG.KJKHOEOBEPE(JLDANEKNAAH: true);
		BPNAMLNEDMJ = new global::LGNCCELJDJA<int>(LGFECFFAGDG.JBJILGPFMHJ());
		BPNAMLNEDMJ.NPHECELDONK(JMIBAFKJDJF: false);
		BPNAMLNEDMJ.HFICKGOEBOK(JMIBAFKJDJF: false);
		BPNAMLNEDMJ.NKLIGFJCJCC(() =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Not a type handle*/;
		});
		LDKFAALMELB = new global::KKOINPFMOIF<int>();
		LDKFAALMELB.OMFFJCOCGIF(new MMNBKAPOFAK(0));
		LDKFAALMELB.OMFFJCOCGIF(new MMNBKAPOFAK(1));
		LDKFAALMELB.JLJGBFMEMMH(Singleton<JEJFJPOIEMN>.Instance.CLONOENCNFM, JOOGCPECIOF: true);
		BPNAMLNEDMJ.PJPEGLDDFMD(LDKFAALMELB);
		MMABMKNFHBL = Singleton<JEJFJPOIEMN>.Instance.CLONOENCNFM;
	}

	public void BHKKHKMGLIB()
	{
		DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(596034);
		BDOHHLOOFPP.SetBool("Bool", value: true);
		LGFECFFAGDG.KJKHOEOBEPE(JLDANEKNAAH: true);
		BPNAMLNEDMJ = new global::LGNCCELJDJA<int>(LGFECFFAGDG.JBJILGPFMHJ());
		BPNAMLNEDMJ.NKLIGFJCJCC(() =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Not a type handle*/;
		});
		BPNAMLNEDMJ.NPHECELDONK(JMIBAFKJDJF: false);
		BPNAMLNEDMJ.HFICKGOEBOK(JMIBAFKJDJF: false);
		LDKFAALMELB = new global::KKOINPFMOIF<int>();
		LDKFAALMELB.OMFFJCOCGIF(new MMNBKAPOFAK(0));
		LDKFAALMELB.OMFFJCOCGIF(new MMNBKAPOFAK(1));
		LDKFAALMELB.JLJGBFMEMMH(Singleton<JEJFJPOIEMN>.Instance.NNAEFHOJEJJ, JOOGCPECIOF: true);
		BPNAMLNEDMJ.PJPEGLDDFMD(LDKFAALMELB);
		MMABMKNFHBL = Singleton<JEJFJPOIEMN>.Instance.NNAEFHOJEJJ;
	}

	public PAHINOPLKBK(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void FAIBFHKOGIN()
	{
		DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(596036);
		BDOHHLOOFPP.SetBool("Bool", value: true);
		LGFECFFAGDG.KJKHOEOBEPE(JLDANEKNAAH: true);
		BPNAMLNEDMJ = new global::LGNCCELJDJA<int>(LGFECFFAGDG.JBJILGPFMHJ());
		BPNAMLNEDMJ.NKLIGFJCJCC(() =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Not a type handle*/;
		});
		BPNAMLNEDMJ.NPHECELDONK(JMIBAFKJDJF: false);
		BPNAMLNEDMJ.HFICKGOEBOK(JMIBAFKJDJF: false);
		LDKFAALMELB = new global::KKOINPFMOIF<int>();
		LDKFAALMELB.OMFFJCOCGIF(new MMNBKAPOFAK(0));
		LDKFAALMELB.OMFFJCOCGIF(new MMNBKAPOFAK(1));
		LDKFAALMELB.JLJGBFMEMMH(Singleton<JEJFJPOIEMN>.Instance.JGHOKAJKIJA, JOOGCPECIOF: true);
		BPNAMLNEDMJ.PJPEGLDDFMD(LDKFAALMELB);
		MMABMKNFHBL = Singleton<JEJFJPOIEMN>.Instance.JGHOKAJKIJA;
	}

	[CompilerGenerated]
	private void JENHCFGNIME()
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}

	public void IDGKLNMBIFO()
	{
		DCLHIBHKHKB.text = HOMJKCMHFCE.OEFJKLGKDEC(596035);
		BDOHHLOOFPP.SetBool("Bool", value: true);
		LGFECFFAGDG.KJKHOEOBEPE(JLDANEKNAAH: true);
		BPNAMLNEDMJ = new global::LGNCCELJDJA<int>(LGFECFFAGDG.JBJILGPFMHJ());
		BPNAMLNEDMJ.NKLIGFJCJCC(() =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Not a type handle*/;
		});
		BPNAMLNEDMJ.NPHECELDONK(JMIBAFKJDJF: false);
		BPNAMLNEDMJ.HFICKGOEBOK(JMIBAFKJDJF: false);
		LDKFAALMELB = new global::KKOINPFMOIF<int>();
		LDKFAALMELB.OMFFJCOCGIF(new MMNBKAPOFAK(0));
		LDKFAALMELB.OMFFJCOCGIF(new MMNBKAPOFAK(1));
		LDKFAALMELB.JLJGBFMEMMH(Singleton<JEJFJPOIEMN>.Instance.AFPHFKPJJGH, JOOGCPECIOF: true);
		BPNAMLNEDMJ.PJPEGLDDFMD(LDKFAALMELB);
		MMABMKNFHBL = Singleton<JEJFJPOIEMN>.Instance.AFPHFKPJJGH;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	[CompilerGenerated]
	private void LFHIMPHLKIG()
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}
}
