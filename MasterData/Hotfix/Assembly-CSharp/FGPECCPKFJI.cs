using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FGPECCPKFJI : global::ONKMKGKDLOA<GFGPCGCIAND>
{
	private uint LNELHJPOFHG;

	private List<HJBLMNHKGMG> MODBLPNBFGM = new List<HJBLMNHKGMG>();

	private List<HOEPHHKNBJD> MOLLBAIAKEA = new List<HOEPHHKNBJD>();

	private bool PJMJCOCCLEE;

	private bool IHLLCMMAOLP;

	private Transform LEALABKCKAE;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text CDHJIHNJICA;

	private Text ILOKKLLPBCH;

	private Button LJGMIJIELDI;

	private ScrollListChild FAALMOIFKAC;

	private ScrollRect ODDKEKFADEO;

	private Text LNJKOKGINAA;

	private SuperGridScrollerController CMKMNMPAKDE;

	private LoopGridView ALGAPJHFDDC;

	private RectTransform HFGHFMJGDEH;

	private void AOOBLNCCINM()
	{
		if (IHLLCMMAOLP || LNELHJPOFHG == 0)
		{
			LNJKOKGINAA.text = HOMJKCMHFCE.OEFJKLGKDEC(260525);
			return;
		}
		uint num = Singleton<IPEAKAMJFIH>.Instance.GHPIDHILCPA();
		if (num == 0)
		{
			LNJKOKGINAA.text = HOMJKCMHFCE.OEFJKLGKDEC(260525);
			return;
		}
		string text = NJLJGIPKOMP.DPNHHMCGAOC(num);
		IHLLCMMAOLP = MFOJJCADFLK.FNGCCMMKDEK(text);
		LNJKOKGINAA.text = (IHLLCMMAOLP ? HOMJKCMHFCE.OEFJKLGKDEC(260525) : string.Format(HOMJKCMHFCE.OEFJKLGKDEC(260524), text));
		if (IHLLCMMAOLP)
		{
			OOBMAFNFHCM();
		}
	}

	public void PDJNODCCDOL()
	{
		if (Singleton<IPEAKAMJFIH>.Instance.DOHBJNDAPME)
		{
			CDHJIHNJICA.text = Singleton<IPEAKAMJFIH>.Instance.GBLIKAILDAG().ToString();
			ILOKKLLPBCH.text = Singleton<IPEAKAMJFIH>.Instance.JLOPGGPIGBM().ToString();
		}
		else
		{
			CDHJIHNJICA.text = IPEAKAMJFIH.CHHIIJMLDOD();
			ILOKKLLPBCH.text = IPEAKAMJFIH.CHHIIJMLDOD();
		}
	}

	public void IBKHNIKNMJB(int JFDBEBMJNEE, LoopGridViewItem FDMMKGKDJHI)
	{
		if (JFDBEBMJNEE < MODBLPNBFGM.Count)
		{
			(FDMMKGKDJHI.DMLAAAJAFLL as HOEPHHKNBJD)?.PKBKGFGNFBL(MODBLPNBFGM.get_Item(JFDBEBMJNEE), JFDBEBMJNEE);
		}
	}

	public void EKIFFOHJCLB()
	{
		if (LNELHJPOFHG != 0 && !PJMJCOCCLEE)
		{
			PJMJCOCCLEE = true;
			EJMAFPADIFG();
			FDAHIOHIIDL().ForEach((uint HNPMAKOFEGO) =>
			{
				MODBLPNBFGM.Add(HJBLMNHKGMG.IHKLFBDIPGC(HNPMAKOFEGO));
			});
			RectTransform obj = CMKMNMPAKDE.transform as RectTransform;
			LayoutRebuilder.ForceRebuildLayoutImmediate(obj);
			LoopGridView loopGridView = CMKMNMPAKDE.CMDGJDNFBFF();
			float x = Mathf.Max(obj.rect.width - (float)loopGridView.HHNFJCNFFPH.left - (float)loopGridView.HHNFJCNFFPH.right, 0f);
			loopGridView.NNMEHCHAHPN = new Vector2(x, loopGridView.NNMEHCHAHPN.y);
			CMKMNMPAKDE.FNDPOPNPFMI = IMEGMNLEKDE;
			CMKMNMPAKDE.PLPAJEHLGFB = IBKHNIKNMJB;
		}
	}

	private uint LKECILNHAGD()
	{
		return LKPKEOCIFAI.PMHGDGJBHCI.GetDataById(LNELHJPOFHG)?.OLJNLKIMMFB ?? 0;
	}

	[CompilerGenerated]
	private void KALLMLIAGNO(uint HNPMAKOFEGO)
	{
		MODBLPNBFGM.Add(HJBLMNHKGMG.IHKLFBDIPGC(HNPMAKOFEGO));
	}

	public FGPECCPKFJI(RectTransform IIHMKDNGOAA, uint BBADBPKMNDA, KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF NMMILDIJDLE = null)
		: base(IIHMKDNGOAA, NMMILDIJDLE)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		LNELHJPOFHG = BBADBPKMNDA;
		ButtonEventTriggerListener.GMBACJEEACH(LJGMIJIELDI).onClick = (GameObject go) =>
		{
			//IL_0008: Invalid comparison between Unknown and I4
			sbyte b = (sbyte)3;
			if ((int)/*Error near IL_0002: ldloc 3 (out-of-bounds)*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000a: Stack underflow*/ != b)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 6;
			/*Error: End of method reached without returning.*/;
		};
		LJGMIJIELDI.transform.Find("Trans_RedPoint").KJKHOEOBEPE(JLDANEKNAAH: true);
		LEALABKCKAE = LJGMIJIELDI.transform.GetComponent<LuaBindingNew>().GMBACJEEACH<RectTransform>("mTrans_RedPoint");
	}

	public void BBAHFHJFANH()
	{
		MODBLPNBFGM.Sort((HJBLMNHKGMG a, HJBLMNHKGMG b) =>
		{
			bool flag = a.BFNMHCFDELN == PNJFNFMIEAA.Received;
			bool flag2 = b.BFNMHCFDELN == PNJFNFMIEAA.Received;
			return (flag != flag2) ? (flag ? 1 : (-1)) : a.BJHIGAPDGBP.CompareTo(b.BJHIGAPDGBP);
		});
		if (CMKMNMPAKDE.NDHGHLJMJKB <= 0)
		{
			CMKMNMPAKDE.NDHGHLJMJKB = MODBLPNBFGM.Count;
			CMKMNMPAKDE.OOBMAFNFHCM();
			CMKMNMPAKDE.GetComponentInChildren<AutoScrollFade>()?.EMIDGKKCKEG();
			return;
		}
		foreach (LoopGridViewItem item in CMKMNMPAKDE.MPMPDFCPKKC())
		{
			if (item.DMLAAAJAFLL is HOEPHHKNBJD hOEPHHKNBJD)
			{
				int num = hOEPHHKNBJD.CMHGEDJMCAC();
				if (num < MODBLPNBFGM.Count)
				{
					hOEPHHKNBJD.PKBKGFGNFBL(MODBLPNBFGM.get_Item(num), num);
				}
			}
		}
	}

	public void OHFINPJHGHO()
	{
		CMKMNMPAKDE.NDHGHLJMJKB = 0;
		BBAHFHJFANH();
	}

	protected override void MOMDEMJBBCE(bool JPPCPLHNDAK, bool IFBAPAGJAPD)
	{
		OOBMAFNFHCM();
		IIOABMACGMK.KJKHOEOBEPE(IFBAPAGJAPD);
		if (IFBAPAGJAPD)
		{
			ODDKEKFADEO.verticalNormalizedPosition = 1f;
		}
		OHFINPJHGHO();
	}

	public void IMEGMNLEKDE(LoopGridViewItem FJBGLHBOJJI)
	{
		HOEPHHKNBJD item = (HOEPHHKNBJD)(FJBGLHBOJJI.DMLAAAJAFLL = new HOEPHHKNBJD(FJBGLHBOJJI.HEBBAPGFALO, LNELHJPOFHG));
		MOLLBAIAKEA.Add(item);
	}

	public void LKOLLIOIEBI()
	{
		AOOBLNCCINM();
	}

	protected override void IBFLLHDMMKE()
	{
		base.IBFLLHDMMKE();
		foreach (HOEPHHKNBJD item in MOLLBAIAKEA)
		{
			item.MHEEICBDOEE();
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		CDHJIHNJICA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumRow1");
		ILOKKLLPBCH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NumRow2");
		LJGMIJIELDI = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnGo");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		ODDKEKFADEO = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_GrpList");
		LNJKOKGINAA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BottomTime");
		CMKMNMPAKDE = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mSuperGridScrollerController_GrpList");
		ALGAPJHFDDC = EBPOFLJGDIC.GMBACJEEACH<LoopGridView>("mLoopGridView_GrpList");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
	}

	public void EJMAFPADIFG(DNJBEJGCEKM IHIJNGMLPPK = null)
	{
		ALGAPJHFDDC.NNMEHCHAHPN = new Vector2(HFGHFMJGDEH.rect.width, ALGAPJHFDDC.NNMEHCHAHPN.y);
	}

	private List<uint> FDAHIOHIIDL()
	{
		List<uint> list = new List<uint>();
		uint num = LKECILNHAGD();
		NDCPOAPKKIG dataById = LKPKEOCIFAI.KCIADPGFGGO.GetDataById(num);
		if (dataById == null)
		{
			return list;
		}
		foreach (uint item in dataById.BJHIGAPDGBP)
		{
			list.Add(item);
		}
		list.Sort();
		return list;
	}

	public override void OOBMAFNFHCM()
	{
		EKIFFOHJCLB();
		if (MODBLPNBFGM.Count != 0)
		{
			BBAHFHJFANH();
			PDJNODCCDOL();
			JMIMJLGFKGJ();
		}
	}

	public void JMIMJLGFKGJ()
	{
		LEALABKCKAE.KJKHOEOBEPE(Singleton<IPEAKAMJFIH>.Instance.GOGEODBKPGJ(LNELHJPOFHG));
	}
}
