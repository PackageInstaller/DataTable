using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ECLPJGHIIMA
{
	private COHDOLBACIH CDGEDHEMCBH;

	private IFJCCKIFPHC JPCDKDEOKMG;

	private Action<int, ECLPJGHIIMA> GMNFFFDBBEK;

	private int JJHBALPIMAP;

	private List<DCOPJDKKECA> OOFGLPPHKME = new List<DCOPJDKKECA>();

	private bool CHCLELNNHIM;

	private List<IFJCCKIFPHC> DCOBLPIOADJ = new List<IFJCCKIFPHC>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text ACHMCPDFFNM;

	private Text PCJFODDCAKF;

	private RectTransform BPANIINPJPH;

	private RectTransform GMJGMENDLDL;

	private Image DFPALKFMADL;

	private ScrollListChild NCGICAKDNNC;

	private RectTransform FMOKDPBPILJ;

	private GFButton BIGMPKEBFBK;

	private RectTransform FJEBMLCDIBK;

	private RectTransform JKGFPEAMHJH;

	public bool EHPNLPFLEPN => CHCLELNNHIM;

	private void PCHJACLDKCP()
	{
		ACHMCPDFFNM.text = JPCDKDEOKMG.LOFOELMBDBM;
		PCJFODDCAKF.text = HOMJKCMHFCE.OEFJKLGKDEC(112016).LDCKJACLBFO(CPCHHGOFGPK.EJFGEPCKBFA(JPCDKDEOKMG.GPBFNMIBNGM), CPCHHGOFGPK.EJFGEPCKBFA(JPCDKDEOKMG.GEHEJEKGCGI));
		PCJFODDCAKF.color = (JPCDKDEOKMG.PNPKGJGDIMB ? OGHFECDKBND.PFFBANLKLAO : OGHFECDKBND.BGOMBGMLEAC);
		DFPALKFMADL.fillAmount = JPCDKDEOKMG.DIKLJMOJEML();
		BPANIINPJPH.KJKHOEOBEPE(!JPCDKDEOKMG.PNPKGJGDIMB);
		GMJGMENDLDL.KJKHOEOBEPE(JPCDKDEOKMG.PNPKGJGDIMB);
	}

	public void GENMOOOCOLC()
	{
		FJEBMLCDIBK.localScale = new Vector3(FJEBMLCDIBK.localScale.x, 1f, FJEBMLCDIBK.localScale.z);
		NCGICAKDNNC.KJKHOEOBEPE(JLDANEKNAAH: false);
		CHCLELNNHIM = false;
	}

	public void MHEEICBDOEE()
	{
	}

	[CompilerGenerated]
	private void DOLFDADBOEH(GameObject PJIBLJBPEAO)
	{
		CHCLELNNHIM = !CHCLELNNHIM;
		NCGICAKDNNC.KJKHOEOBEPE(CHCLELNNHIM);
		if (CHCLELNNHIM)
		{
			FJEBMLCDIBK.localScale = new Vector3(FJEBMLCDIBK.localScale.x, -1f, FJEBMLCDIBK.localScale.z);
			if (GMNFFFDBBEK != null)
			{
				GMNFFFDBBEK(JJHBALPIMAP, this);
			}
		}
		else
		{
			FJEBMLCDIBK.localScale = new Vector3(FJEBMLCDIBK.localScale.x, 1f, FJEBMLCDIBK.localScale.z);
		}
	}

	public ECLPJGHIIMA(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void PKBKGFGNFBL(COHDOLBACIH NNDIEAFJEBN, IFJCCKIFPHC DMLAAAJAFLL, int OAHICAMOEAH, Action<int, ECLPJGHIIMA> KDDNINCFPPE)
	{
		JPCDKDEOKMG = DMLAAAJAFLL;
		CDGEDHEMCBH = NNDIEAFJEBN;
		GMNFFFDBBEK = KDDNINCFPPE;
		JJHBALPIMAP = OAHICAMOEAH;
		PCHJACLDKCP();
		GPJBJAOHCAO();
		BIGMPKEBFBK.KJKHOEOBEPE(DCOBLPIOADJ.Count != 0);
		FJEBMLCDIBK.localScale = new Vector3(FJEBMLCDIBK.localScale.x, 1f, FJEBMLCDIBK.localScale.z);
		MHCKECCEIAH.DCCGIKDBLPO(BIGMPKEBFBK).onClick = (GameObject PJIBLJBPEAO) =>
		{
			CHCLELNNHIM = !CHCLELNNHIM;
			NCGICAKDNNC.KJKHOEOBEPE(CHCLELNNHIM);
			if (CHCLELNNHIM)
			{
				FJEBMLCDIBK.localScale = new Vector3(FJEBMLCDIBK.localScale.x, -1f, FJEBMLCDIBK.localScale.z);
				if (GMNFFFDBBEK != null)
				{
					GMNFFFDBBEK(JJHBALPIMAP, this);
				}
			}
			else
			{
				FJEBMLCDIBK.localScale = new Vector3(FJEBMLCDIBK.localScale.x, 1f, FJEBMLCDIBK.localScale.z);
			}
		};
		NCGICAKDNNC.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void GPJBJAOHCAO()
	{
		LDAKDGIGNHA dataById = LKPKEOCIFAI.CNJCIFNIAEN.GetDataById(JPCDKDEOKMG.JKBFIAPPDKF.DBOHNGAAECE);
		if (dataById != null)
		{
			for (int i = 0; i < dataById.BJHIGAPDGBP.Length; i++)
			{
				uint num = dataById.BJHIGAPDGBP[i];
				IFJCCKIFPHC item = new IFJCCKIFPHC(LKPKEOCIFAI.KILMIAGCNLI.GetDataById(num), JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.WeeklyChallenge);
				DCOBLPIOADJ.Add(item);
			}
		}
		LFHCHPDIDPD(DCOBLPIOADJ);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		ACHMCPDFFNM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tittle");
		PCJFODDCAKF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Percent");
		BPANIINPJPH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Unfinish");
		GMJGMENDLDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finished");
		DFPALKFMADL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ProgressBar");
		NCGICAKDNNC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpSubTarget");
		FMOKDPBPILJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnSub");
		BIGMPKEBFBK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Sub");
		FJEBMLCDIBK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Sub");
		JKGFPEAMHJH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgIcon");
	}

	private void LFHCHPDIDPD(List<IFJCCKIFPHC> DCOBLPIOADJ)
	{
		Transform transform = NCGICAKDNNC.transform;
		for (int i = 0; i < transform.childCount; i++)
		{
			transform.GetChild(i).KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		int num = 0;
		foreach (IFJCCKIFPHC item in DCOBLPIOADJ)
		{
			Transform transform2 = null;
			transform2 = ((transform.childCount <= num) ? NCGICAKDNNC.GHHMGPGKEBD() : transform.GetChild(num));
			DCOPJDKKECA dCOPJDKKECA = null;
			if (num < OOFGLPPHKME.Count)
			{
				dCOPJDKKECA = OOFGLPPHKME.get_Item(num);
			}
			else
			{
				dCOPJDKKECA = new DCOPJDKKECA(transform2);
				OOFGLPPHKME.Add(dCOPJDKKECA);
			}
			dCOPJDKKECA.PKBKGFGNFBL(new DCOPJDKKECA.GCIIMABFCEN(num, item));
			transform2.KJKHOEOBEPE(JLDANEKNAAH: true);
			num++;
		}
	}
}
