using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FJBKPGJHANE
{
	public class PCCNDDMOBGI
	{
		private List<Animator> CFPMJLFHGOM = new List<Animator>();

		private List<JOILEGGLDJH> AINAMAPICHI = new List<JOILEGGLDJH>();

		private RectTransform HHBPNOPNBGI;

		public void FODNFEFPGJK(int FNABKCDNAAD)
		{
			for (int i = 0; i < CFPMJLFHGOM.Count; i++)
			{
				int value = ((i == FNABKCDNAAD) ? 1 : 0);
				CFPMJLFHGOM.get_Item(i).SetInteger("Switch", value);
			}
		}

		private PCCNDDMOBGI()
		{
		}

		public void CNIIGPCEEBF(List<(uint itemId, int num)> FJCKKPPFOEF)
		{
			for (int i = 0; i < AINAMAPICHI.Count; i++)
			{
				JOILEGGLDJH jOILEGGLDJH = AINAMAPICHI.get_Item(i);
				if (i < FJCKKPPFOEF.Count)
				{
					jOILEGGLDJH.AGHHMENBCAK(IDJOLHPECMD: true);
					(uint, int) tuple = FJCKKPPFOEF.get_Item(i);
					if (tuple.Item1 == 0)
					{
						jOILEGGLDJH.NBOILJEKBNC(ENGBAPFCJIJ: true);
						continue;
					}
					jOILEGGLDJH.NBOILJEKBNC(ENGBAPFCJIJ: false);
					Sprite hJANMMINPGN = APCFNMEIDEM.NKNPPPJIJLH(tuple.Item1);
					jOILEGGLDJH.HACMGHNIMIE(hJANMMINPGN);
					jOILEGGLDJH.CBHNBBGNINH(tuple.Item2.ToString());
				}
				else
				{
					jOILEGGLDJH.AGHHMENBCAK(IDJOLHPECMD: false);
				}
			}
		}

		public static PCCNDDMOBGI OINCEKJGNFF(LuaBindingNew PEGKPGKABMP)
		{
			PCCNDDMOBGI pCCNDDMOBGI = new PCCNDDMOBGI();
			List<ScrollListChild> list = new List<ScrollListChild>();
			list.Add(PEGKPGKABMP.GMBACJEEACH<ScrollListChild>("mChild_Table1"));
			list.Add(PEGKPGKABMP.GMBACJEEACH<ScrollListChild>("mChild_Table2"));
			list.Add(PEGKPGKABMP.GMBACJEEACH<ScrollListChild>("mChild_Table3"));
			list.Add(PEGKPGKABMP.GMBACJEEACH<ScrollListChild>("mChild_Table4"));
			list.Add(PEGKPGKABMP.GMBACJEEACH<ScrollListChild>("mChild_Table5"));
			list.Add(PEGKPGKABMP.GMBACJEEACH<ScrollListChild>("mChild_Table6"));
			list.Add(PEGKPGKABMP.GMBACJEEACH<ScrollListChild>("mChild_Table7"));
			list.Add(PEGKPGKABMP.GMBACJEEACH<ScrollListChild>("mChild_Table8"));
			foreach (ScrollListChild item2 in list)
			{
				Animator component = item2.JBJILGPFMHJ().GetComponent<Animator>();
				pCCNDDMOBGI.CFPMJLFHGOM.Add(component);
			}
			list.Clear();
			list.Add(PEGKPGKABMP.GMBACJEEACH<ScrollListChild>("mChild_Item1"));
			list.Add(PEGKPGKABMP.GMBACJEEACH<ScrollListChild>("mChild_Item2"));
			list.Add(PEGKPGKABMP.GMBACJEEACH<ScrollListChild>("mChild_Item3"));
			list.Add(PEGKPGKABMP.GMBACJEEACH<ScrollListChild>("mChild_Item4"));
			list.Add(PEGKPGKABMP.GMBACJEEACH<ScrollListChild>("mChild_Item5"));
			list.Add(PEGKPGKABMP.GMBACJEEACH<ScrollListChild>("mChild_Item6"));
			list.Add(PEGKPGKABMP.GMBACJEEACH<ScrollListChild>("mChild_Item7"));
			list.Add(PEGKPGKABMP.GMBACJEEACH<ScrollListChild>("mChild_Item8"));
			foreach (ScrollListChild item3 in list)
			{
				JOILEGGLDJH item = new JOILEGGLDJH(item3.JBJILGPFMHJ());
				pCCNDDMOBGI.AINAMAPICHI.Add(item);
			}
			pCCNDDMOBGI.HHBPNOPNBGI = PEGKPGKABMP.GMBACJEEACH<RectTransform>("mTrans_Point");
			return pCCNDDMOBGI;
		}

		public static PCCNDDMOBGI JOOCMEPHOHB(LuaBindingNew PEGKPGKABMP)
		{
			PCCNDDMOBGI pCCNDDMOBGI = new PCCNDDMOBGI();
			List<ScrollListChild> list = new List<ScrollListChild>();
			list.Add(PEGKPGKABMP.GMBACJEEACH<ScrollListChild>("mChild_Table1"));
			list.Add(PEGKPGKABMP.GMBACJEEACH<ScrollListChild>("mChild_Table2"));
			list.Add(PEGKPGKABMP.GMBACJEEACH<ScrollListChild>("mChild_Table3"));
			list.Add(PEGKPGKABMP.GMBACJEEACH<ScrollListChild>("mChild_Table4"));
			list.Add(PEGKPGKABMP.GMBACJEEACH<ScrollListChild>("mChild_Table5"));
			list.Add(PEGKPGKABMP.GMBACJEEACH<ScrollListChild>("mChild_Table6"));
			foreach (ScrollListChild item2 in list)
			{
				Animator component = item2.JBJILGPFMHJ().GetComponent<Animator>();
				pCCNDDMOBGI.CFPMJLFHGOM.Add(component);
			}
			list.Clear();
			list.Add(PEGKPGKABMP.GMBACJEEACH<ScrollListChild>("mChild_Item1"));
			list.Add(PEGKPGKABMP.GMBACJEEACH<ScrollListChild>("mChild_Item2"));
			list.Add(PEGKPGKABMP.GMBACJEEACH<ScrollListChild>("mChild_Item3"));
			list.Add(PEGKPGKABMP.GMBACJEEACH<ScrollListChild>("mChild_Item4"));
			list.Add(PEGKPGKABMP.GMBACJEEACH<ScrollListChild>("mChild_Item5"));
			list.Add(PEGKPGKABMP.GMBACJEEACH<ScrollListChild>("mChild_Item6"));
			foreach (ScrollListChild item3 in list)
			{
				JOILEGGLDJH item = new JOILEGGLDJH(item3.JBJILGPFMHJ());
				pCCNDDMOBGI.AINAMAPICHI.Add(item);
			}
			pCCNDDMOBGI.HHBPNOPNBGI = PEGKPGKABMP.GMBACJEEACH<RectTransform>("mTrans_Point");
			return pCCNDDMOBGI;
		}

		public void NKKEJDKGIKJ(int FNABKCDNAAD)
		{
			HHBPNOPNBGI.KJKHOEOBEPE(FNABKCDNAAD != -1);
		}

		public void FIHGILLKGGF(bool ECACABAAFDJ)
		{
			HHBPNOPNBGI.KJKHOEOBEPE(ECACABAAFDJ);
		}

		public static PCCNDDMOBGI MOOIEJOLHGH(LuaBindingNew PEGKPGKABMP)
		{
			PCCNDDMOBGI pCCNDDMOBGI = new PCCNDDMOBGI();
			List<ScrollListChild> list = new List<ScrollListChild>();
			list.Add(PEGKPGKABMP.GMBACJEEACH<ScrollListChild>("mChild_Table1"));
			list.Add(PEGKPGKABMP.GMBACJEEACH<ScrollListChild>("mChild_Table2"));
			list.Add(PEGKPGKABMP.GMBACJEEACH<ScrollListChild>("mChild_Table3"));
			foreach (ScrollListChild item2 in list)
			{
				Animator component = item2.JBJILGPFMHJ().GetComponent<Animator>();
				pCCNDDMOBGI.CFPMJLFHGOM.Add(component);
			}
			list.Clear();
			list.Add(PEGKPGKABMP.GMBACJEEACH<ScrollListChild>("mChild_Item1"));
			list.Add(PEGKPGKABMP.GMBACJEEACH<ScrollListChild>("mChild_Item2"));
			list.Add(PEGKPGKABMP.GMBACJEEACH<ScrollListChild>("mChild_Item3"));
			foreach (ScrollListChild item3 in list)
			{
				JOILEGGLDJH item = new JOILEGGLDJH(item3.JBJILGPFMHJ());
				pCCNDDMOBGI.AINAMAPICHI.Add(item);
			}
			pCCNDDMOBGI.HHBPNOPNBGI = PEGKPGKABMP.GMBACJEEACH<RectTransform>("mTrans_Point");
			return pCCNDDMOBGI;
		}

		public void EJJBGKOGCGC(float DHGMFPJDFNG)
		{
			HHBPNOPNBGI.transform.eulerAngles = new Vector3(0f, 0f, DHGMFPJDFNG);
		}
	}

	public const int MPABEGCHHOP = 1020054;

	public const int ANKDEIFPKPH = 1020033;

	private const int NNJFJGAGBLA = 1020379;

	private PCCNDDMOBGI DAMFKJJBDAG;

	private PCCNDDMOBGI FPMGKHNJKHL;

	private Vector2 NAFHJNMHMON;

	private int NKNKCKNBOAA;

	private List<(uint itemId, int num)> FCIADAHHHJE;

	private float FBMCENKJCMM = 200f;

	private float LLJBBCNBHAJ = 600f;

	private ADLCCKBEOEC PECEKHKEJDK;

	private Func<List<(uint itemId, int num)>, int, bool> DNABGJFLINH;

	private bool MGELHFIJJPP;

	private AJKNCHEJGEA OHMEADJFOEG;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text DCLHIBHKHKB;

	private Text ALECGJNLLNK;

	private GFButton AOOKBKEPAFP;

	private GFButton IDJANIIEFMD;

	private RectTransform DPFEIGDLDPD;

	private RectTransform HBGPONLAAKG;

	private LuaBindingNew PKBJJJBNEDO;

	private LuaBindingNew KAMDJILHDOJ;

	private RectTransform DBLPGCHHCGH;

	private RectTransform ENOCCJNCOLM;

	private RectTransform BPIECCJFNPL;

	private LuaBindingNew KNMLJDDDIDE;

	private Animator IIELBLPBLKC;

	public void OCCJGMCEKJB(Vector2 LNMBPJHDCHD)
	{
		NAFHJNMHMON += LNMBPJHDCHD;
		NAFHJNMHMON = DAEFAIGMMLL(NAFHJNMHMON);
		Vector2 vector = NAFHJNMHMON;
		if (NAFHJNMHMON.sqrMagnitude > FBMCENKJCMM * FBMCENKJCMM)
		{
			vector = NAFHJNMHMON.normalized * FBMCENKJCMM;
		}
		ENOCCJNCOLM.localPosition = new Vector3(vector.x, 0f - vector.y, 0f);
		int num = FCBMNGHAPLO(NAFHJNMHMON);
		if (num != NKNKCKNBOAA)
		{
			GNPEAJPFKJJ(num);
		}
	}

	public void MHPIJBGGNHC(string LOFOELMBDBM)
	{
		DCLHIBHKHKB.text = LOFOELMBDBM;
	}

	public void OFCHJEBIIKP(bool BBIDFCCAKMM)
	{
		if (!LBKIEKEGODH.KAKGOBDGHCI())
		{
			AGAKLCLLJEN.IHDPIKDLLLP(IDJANIIEFMD, GHPKLOLMHIP);
			AGAKLCLLJEN.IHDPIKDLLLP(AOOKBKEPAFP, ONJLEKOEEOL);
		}
		if (BBIDFCCAKMM)
		{
			KJBKNHJNDEM(NKNKCKNBOAA);
		}
		ENGADFKMDHK(LDFDKFBCNIF: true);
		CGBMGEDJEOK.GIHGGCIHBLK(1020033);
	}

	public void PGGIPMNNIKI(List<(uint itemId, int num)> FJCKKPPFOEF, int FNABKCDNAAD, ADLCCKBEOEC HDPAKJOJOMD, Func<List<(uint itemId, int num)>, int, bool> DNABGJFLINH)
	{
		CGBMGEDJEOK.GIHGGCIHBLK(1020054);
		this.DNABGJFLINH = DNABGJFLINH;
		FCIADAHHHJE = FJCKKPPFOEF;
		if (LBKIEKEGODH.KAKGOBDGHCI())
		{
			FBMCENKJCMM = 50f;
			LLJBBCNBHAJ = FBMCENKJCMM + 2f;
			AGAKLCLLJEN.FPNPPHIPMGF(DBLPGCHHCGH, ECACABAAFDJ: true);
			MGELHFIJJPP = false;
			AGAKLCLLJEN.FPNPPHIPMGF(HBGPONLAAKG, ECACABAAFDJ: false);
		}
		else
		{
			FBMCENKJCMM = 0f;
			LLJBBCNBHAJ = 200f;
			AGAKLCLLJEN.FPNPPHIPMGF(DBLPGCHHCGH, ECACABAAFDJ: false);
			MGELHFIJJPP = true;
			AGAKLCLLJEN.FPNPPHIPMGF(HBGPONLAAKG, ECACABAAFDJ: true);
			AGAKLCLLJEN.IBMAIAPBOFM(IDJANIIEFMD, GHPKLOLMHIP);
			AGAKLCLLJEN.IBMAIAPBOFM(AOOKBKEPAFP, ONJLEKOEEOL);
		}
		PECEKHKEJDK = HDPAKJOJOMD;
		NAFHJNMHMON = Vector2.zero;
		if (FNABKCDNAAD != -1)
		{
			if (PECEKHKEJDK == ADLCCKBEOEC.Bullet)
			{
				int num = 60 * FNABKCDNAAD;
				Vector3 vector = Quaternion.Euler(0f, 0f, -num) * Vector2.down;
				NAFHJNMHMON = vector * LLJBBCNBHAJ;
			}
			else if (PECEKHKEJDK == ADLCCKBEOEC.Item)
			{
				int num2 = 45 * FNABKCDNAAD;
				Vector3 vector2 = Quaternion.Euler(0f, 0f, -num2) * Vector2.down;
				NAFHJNMHMON = vector2 * LLJBBCNBHAJ;
			}
		}
		Vector2 vector3 = NAFHJNMHMON.normalized * FBMCENKJCMM;
		ENOCCJNCOLM.localPosition = new Vector3(vector3.x, 0f - vector3.y, 0f);
		CNIIGPCEEBF(FJCKKPPFOEF);
		GNPEAJPFKJJ(FNABKCDNAAD);
		PGGIPMNNIKI();
	}

	private void GHPKLOLMHIP()
	{
		DMAIBPDOCDD.NCNAIGCOEIB.GFNAAIIAOCK.BHGFJIGNHLI.ENGADFKMDHK(BBIDFCCAKMM: false);
	}

	public void ENGADFKMDHK(bool LDFDKFBCNIF = false)
	{
		if (!LDFDKFBCNIF)
		{
			AGHHMENBCAK(IDJOLHPECMD: false);
			return;
		}
		IIELBLPBLKC.NKHPKKDCCLA("FadeIn");
		IIELBLPBLKC.NPLHKJDDACM("FadeOut");
		OHMEADJFOEG = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object NAPOICNDPCB) =>
		{
			OHMEADJFOEG = null;
			AGHHMENBCAK(IDJOLHPECMD: false);
		});
	}

	public void PGGIPMNNIKI()
	{
		if (OHMEADJFOEG != null)
		{
			OHMEADJFOEG.OFCHJEBIIKP();
			IIELBLPBLKC.NKHPKKDCCLA("FadeOut");
			IIELBLPBLKC.NPLHKJDDACM("FadeIn");
		}
		else
		{
			AGHHMENBCAK(IDJOLHPECMD: true);
		}
	}

	public FJBKPGJHANE(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		KAMDJILHDOJ.KJKHOEOBEPE(JLDANEKNAAH: false);
		DAMFKJJBDAG = PCCNDDMOBGI.OINCEKJGNFF(PKBJJJBNEDO);
		FPMGKHNJKHL = PCCNDDMOBGI.JOOCMEPHOHB(KNMLJDDDIDE);
		if (LBKIEKEGODH.KAKGOBDGHCI())
		{
			DPFEIGDLDPD.KJKHOEOBEPE(JLDANEKNAAH: true);
			IDJANIIEFMD.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
			AOOKBKEPAFP.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		else
		{
			DPFEIGDLDPD.KJKHOEOBEPE(JLDANEKNAAH: false);
			IDJANIIEFMD.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
			AOOKBKEPAFP.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
			new PAJHHBEOKAA(AOOKBKEPAFP.transform).HACMGHNIMIE(APCFNMEIDEM.CBCCOEEJCOB("UIRes/Atlas/Icon/KeyIcon/Icon_KeyPC_Mouse1"));
			new PAJHHBEOKAA(IDJANIIEFMD.transform).HACMGHNIMIE(APCFNMEIDEM.CBCCOEEJCOB("UIRes/Atlas/Icon/KeyIcon/Icon_KeyPC_Mouse2"));
		}
	}

	private void GNPEAJPFKJJ(int FNABKCDNAAD)
	{
		if (FNABKCDNAAD != -1)
		{
			CGBMGEDJEOK.GIHGGCIHBLK(1020379);
		}
		NKNKCKNBOAA = FNABKCDNAAD;
		FODNFEFPGJK(FNABKCDNAAD);
		FPMGKHNJKHL.NKKEJDKGIKJ(FNABKCDNAAD);
		DAMFKJJBDAG.NKKEJDKGIKJ(FNABKCDNAAD);
		AGAKLCLLJEN.FPNPPHIPMGF(BPIECCJFNPL, FNABKCDNAAD == -1);
		if (FNABKCDNAAD < FCIADAHHHJE.Count && FNABKCDNAAD >= 0)
		{
			(uint, int) tuple = FCIADAHHHJE.get_Item(FNABKCDNAAD);
			MHPIJBGGNHC(HOMJKCMHFCE.OMFPOKKFHHO(tuple.Item1)?.LOFOELMBDBM.EFBNCCHMFCE ?? "");
			DAMHKOBHHGM(tuple.Item2.ToString());
			AGAKLCLLJEN.FPNPPHIPMGF(ALECGJNLLNK, ECACABAAFDJ: true);
			if (MGELHFIJJPP)
			{
				AGAKLCLLJEN.FPNPPHIPMGF(HBGPONLAAKG, ECACABAAFDJ: true);
			}
		}
		else
		{
			MHPIJBGGNHC(HOMJKCMHFCE.OEFJKLGKDEC(2003004));
			AGAKLCLLJEN.FPNPPHIPMGF(ALECGJNLLNK, ECACABAAFDJ: false);
			AGAKLCLLJEN.FPNPPHIPMGF(HBGPONLAAKG, ECACABAAFDJ: false);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		AOOKBKEPAFP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_PCConfirm");
		IDJANIIEFMD = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_PCCancel");
		DPFEIGDLDPD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_MobileCancel");
		HBGPONLAAKG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_CurInfo");
		PKBJJJBNEDO = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_Eight");
		KAMDJILHDOJ = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_Three");
		DBLPGCHHCGH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Area");
		ENOCCJNCOLM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Dot");
		BPIECCJFNPL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_MobileCancelLight");
		KNMLJDDDIDE = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_Six");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
	}

	private void CNIIGPCEEBF(List<(uint itemId, int num)> FJCKKPPFOEF)
	{
		if (PECEKHKEJDK == ADLCCKBEOEC.Bullet)
		{
			PKBJJJBNEDO.KJKHOEOBEPE(JLDANEKNAAH: true);
			KNMLJDDDIDE.KJKHOEOBEPE(JLDANEKNAAH: false);
			DAMFKJJBDAG.CNIIGPCEEBF(FJCKKPPFOEF);
		}
		else if (PECEKHKEJDK == ADLCCKBEOEC.Item)
		{
			PKBJJJBNEDO.KJKHOEOBEPE(JLDANEKNAAH: false);
			KNMLJDDDIDE.KJKHOEOBEPE(JLDANEKNAAH: true);
			FPMGKHNJKHL.CNIIGPCEEBF(FJCKKPPFOEF);
		}
	}

	public void KJBKNHJNDEM(int FNABKCDNAAD)
	{
		bool flag = FNABKCDNAAD < 0 || FNABKCDNAAD >= FCIADAHHHJE.Count;
		if (!flag)
		{
			(uint, int) tuple = FCIADAHHHJE.get_Item(FNABKCDNAAD);
			flag = tuple.Item1 == 0 || tuple.Item2 == 0;
		}
		DMAIBPDOCDD.NCNAIGCOEIB.GFNAAIIAOCK.BHGFJIGNHLI.JOKFCBCBNDE.KPOBJBNKLJP(flag);
		if (flag)
		{
			return;
		}
		Func<List<(uint itemId, int num)>, int, bool> dNABGJFLINH = DNABGJFLINH;
		if (dNABGJFLINH != null && dNABGJFLINH(FCIADAHHHJE, FNABKCDNAAD))
		{
			uint item = FCIADAHHHJE.get_Item(FNABKCDNAAD).Item1;
			BCIDMEPMAIE dataById = LKPKEOCIFAI.FILDPFFGOPC.GetDataById(item);
			if (dataById != null)
			{
				CGBMGEDJEOK.GIHGGCIHBLK((int)dataById.LMGFHGMABEJ);
			}
		}
	}

	public void MHEEICBDOEE()
	{
		if (OHMEADJFOEG != null)
		{
			OHMEADJFOEG.OFCHJEBIIKP();
		}
	}

	private Vector2 DAEFAIGMMLL(Vector2 NAFHJNMHMON)
	{
		if (NAFHJNMHMON.sqrMagnitude < LLJBBCNBHAJ * LLJBBCNBHAJ)
		{
			return NAFHJNMHMON;
		}
		NAFHJNMHMON = NAFHJNMHMON.normalized * LLJBBCNBHAJ;
		return NAFHJNMHMON;
	}

	private void FODNFEFPGJK(int FNABKCDNAAD)
	{
		DAMFKJJBDAG.FODNFEFPGJK(FNABKCDNAAD);
		FPMGKHNJKHL.FODNFEFPGJK(FNABKCDNAAD);
	}

	private void ONJLEKOEEOL()
	{
		DMAIBPDOCDD.NCNAIGCOEIB.GFNAAIIAOCK.BHGFJIGNHLI.ENGADFKMDHK(BBIDFCCAKMM: true);
	}

	[CompilerGenerated]
	private void FNAMJBPIMBA(object NAPOICNDPCB)
	{
		OHMEADJFOEG = null;
		AGHHMENBCAK(IDJOLHPECMD: false);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private int FCBMNGHAPLO(Vector2 NAFHJNMHMON)
	{
		float num = Mathf.Atan2(NAFHJNMHMON.y, NAFHJNMHMON.x) * 57.29578f;
		DAMFKJJBDAG.EJJBGKOGCGC(0f - num);
		FPMGKHNJKHL.EJJBGKOGCGC(0f - num);
		if (NAFHJNMHMON.sqrMagnitude < FBMCENKJCMM * FBMCENKJCMM)
		{
			return -1;
		}
		float num2 = (num + 90f + 360f) % 360f;
		float num3 = (360f - num2) % 360f;
		int result = -1;
		if (PECEKHKEJDK == ADLCCKBEOEC.Bullet)
		{
			int num4 = Mathf.FloorToInt((num3 + 22.5f) / 45f) % 8;
			result = (8 - num4) % 8;
		}
		else if (PECEKHKEJDK == ADLCCKBEOEC.Item)
		{
			int num5 = Mathf.FloorToInt(num3 / 60f) % 6;
			result = (6 - num5 - 1) % 6;
		}
		return result;
	}

	public void DAMHKOBHHGM(string INBEPFFJIJG)
	{
		ALECGJNLLNK.text = INBEPFFJIJG;
	}
}
