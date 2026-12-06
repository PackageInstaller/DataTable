using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KAGFOMLJAAK
{
	private uint LNELHJPOFHG;

	private uint DLAPGBMEGJK;

	private Action GPFGJJDEEFE;

	private Action BNBAMBGBFCC;

	private List<MJHJCPICCOD> CANOAFMBLPC = new List<MJHJCPICCOD>();

	private List<OLDEEANKNNL> OHMPPOAEAIP = new List<OLDEEANKNNL>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Button PMOMCKJIOIF;

	private ScrollListChild FAALMOIFKAC;

	private Text EONAMPEDIMK;

	private Text ALECGJNLLNK;

	private RectTransform FHJNIKFPBDH;

	private RectTransform KGILIDGCPDL;

	private RectTransform GNKBEFFADIE;

	private GFButton ALOLIDFICAG;

	private ScrollListChild KAJIADBBMCL;

	private RectTransform LCHOKIFFKMP;

	public void PKBKGFGNFBL(uint BBADBPKMNDA, uint HNPMAKOFEGO, Action GPFGJJDEEFE, Action BNBAMBGBFCC)
	{
		LNELHJPOFHG = BBADBPKMNDA;
		DLAPGBMEGJK = HNPMAKOFEGO;
		MHCKECCEIAH.DCCGIKDBLPO(PMOMCKJIOIF).onClick = LNABCJFJFMA;
		this.GPFGJJDEEFE = GPFGJJDEEFE;
		this.BNBAMBGBFCC = BNBAMBGBFCC;
		MHPDIFDHDHL();
		OOBMAFNFHCM();
	}

	private void ONEOMLKHLKK()
	{
		bool cEBFNMDHFAA = Singleton<JIOGEJPBIEP>.Instance.JHGJPHCBHMA(70u, DLAPGBMEGJK) == 2;
		foreach (MJHJCPICCOD item in CANOAFMBLPC)
		{
			item.OEHACFHOMIH(cEBFNMDHFAA);
		}
	}

	public KAGFOMLJAAK(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		ButtonEventTriggerListener.GMBACJEEACH(ALOLIDFICAG).onClick = (GameObject BPHHALPPCME) =>
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIEndlessTowerClearDetailsDialog, new DLOOBAJHIOJ.GJJGMLNLCPI
			{
				HADLJHNHFNC = LNELHJPOFHG,
				NCJEBBJBGDG = DLAPGBMEGJK
			});
		};
	}

	private void LILLIBNDLGM()
	{
		IFOGAEMDMCK dataById = LKPKEOCIFAI.NNOEJELBJMA.GetDataById(DLAPGBMEGJK);
		if (dataById != null)
		{
			uint num = Singleton<JIOGEJPBIEP>.Instance.MFFAEPKEHON(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.EventEndlessTower, DLAPGBMEGJK);
			uint num2 = dataById.JANBCAGKDBA;
			bool flag = Singleton<JIOGEJPBIEP>.Instance.JHGJPHCBHMA(70u, DLAPGBMEGJK) == 2;
			EONAMPEDIMK.text = dataById.LFGKLDPELDJ.EFBNCCHMFCE;
			ColorUtility.TryParseHtmlString("#efefef", out var color);
			ColorUtility.TryParseHtmlString("#ffc000", out var color2);
			if (num > num2)
			{
				num = num2;
			}
			ALECGJNLLNK.text = $"{num}/{num2}";
			if (num < num2)
			{
				ALECGJNLLNK.color = color;
			}
			else
			{
				ALECGJNLLNK.color = color2;
			}
			KGILIDGCPDL.EJIOKCJNFOL(!flag && num >= num2);
			FHJNIKFPBDH.EJIOKCJNFOL(!flag && num < num2);
			GNKBEFFADIE.EJIOKCJNFOL(flag);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		PMOMCKJIOIF = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnGet");
		FAALMOIFKAC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		EONAMPEDIMK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NameName");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		FHJNIKFPBDH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_UnGet");
		KGILIDGCPDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnGet");
		GNKBEFFADIE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finish");
		ALOLIDFICAG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_PlayerDetails");
		KAJIADBBMCL = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpList");
		LCHOKIFFKMP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PlayerDetails");
	}

	public void OOBMAFNFHCM()
	{
		LILLIBNDLGM();
		CNMNIHDKMOM();
		ONEOMLKHLKK();
	}

	private void LNABCJFJFMA(GameObject BPHHALPPCME)
	{
		if (DLAPGBMEGJK == 0)
		{
			return;
		}
		Singleton<JIOGEJPBIEP>.Instance.KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.EventEndlessTower, DLAPGBMEGJK, (int CLPIBAHMDDP) =>
		{
			if (CLPIBAHMDDP != -1000001)
			{
				BNBAMBGBFCC?.Invoke();
			}
			else
			{
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
				OOBMAFNFHCM();
				GPFGJJDEEFE?.Invoke();
			}
		});
	}

	public void MHEEICBDOEE()
	{
		foreach (MJHJCPICCOD item in CANOAFMBLPC)
		{
			item.MHEEICBDOEE();
		}
		CANOAFMBLPC.Clear();
		foreach (OLDEEANKNNL item2 in OHMPPOAEAIP)
		{
			item2.MHEEICBDOEE();
		}
		OHMPPOAEAIP.Clear();
		UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
	}

	private void MHPDIFDHDHL()
	{
		IFOGAEMDMCK dataById = LKPKEOCIFAI.NNOEJELBJMA.GetDataById(DLAPGBMEGJK);
		if (dataById?.BAAFFGEDLBK == null)
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < dataById.BAAFFGEDLBK.OMLJOLDNBOE.Count; i++)
		{
			if (num >= CANOAFMBLPC.Count)
			{
				CANOAFMBLPC.Add(new MJHJCPICCOD(FAALMOIFKAC.GHHMGPGKEBD()));
			}
			CANOAFMBLPC.get_Item(num).OEFDOBHINHI(dataById.BAAFFGEDLBK.OMLJOLDNBOE[i], (int)dataById.BAAFFGEDLBK.DNKINNAGKKE[i], 0L);
			CANOAFMBLPC.get_Item(num).FPNPPHIPMGF(JMIBAFKJDJF: true);
			num++;
		}
		for (int j = num; j < CANOAFMBLPC.Count; j++)
		{
			CANOAFMBLPC.get_Item(j).FPNPPHIPMGF(JMIBAFKJDJF: false);
		}
		ONEOMLKHLKK();
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CNMNIHDKMOM()
	{
		uint num = Singleton<EFEPLNMFCBB>.Instance.KENOIEPMJFP();
		if (num == 0)
		{
			LCHOKIFFKMP.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		IFOGAEMDMCK dataById = LKPKEOCIFAI.NNOEJELBJMA.GetDataById(DLAPGBMEGJK);
		if (dataById == null)
		{
			LCHOKIFFKMP.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		List<LMCGALJOELI> list = Singleton<EFEPLNMFCBB>.Instance.NNDDPOHDLIF(num, dataById.NMILCOEHABC);
		int num2 = 0;
		foreach (LMCGALJOELI item in list)
		{
			if (num2 >= 3)
			{
				break;
			}
			if (num2 >= OHMPPOAEAIP.Count)
			{
				OHMPPOAEAIP.Add(new OLDEEANKNNL(KAJIADBBMCL.GHHMGPGKEBD()));
			}
			OHMPPOAEAIP.get_Item(num2).HGLGGKOKINM(DOPNDNCHIAB: false);
			OHMPPOAEAIP.get_Item(num2).ILIHPGHBMPM(item.KNMOONJHJPI.ELNACDAMPEL.GDCAAELMKBE, item.KNMOONJHJPI.ELNACDAMPEL.FNECFFMCLPM == CKAPHICAFCE.Female);
			OHMPPOAEAIP.get_Item(num2).LPIAEEAFBBO((item.KNMOONJHJPI.ELNACDAMPEL.KAPPEHLAOFG != 0) ? item.KNMOONJHJPI.ELNACDAMPEL.KAPPEHLAOFG : LKPKEOCIFAI.HJEOEEHIBHG.NLAOMNEIFFE);
			OHMPPOAEAIP.get_Item(num2).AGHHMENBCAK(IDJOLHPECMD: true);
			num2++;
		}
		for (int i = num2; i < OHMPPOAEAIP.Count; i++)
		{
			OHMPPOAEAIP.get_Item(i).AGHHMENBCAK(IDJOLHPECMD: false);
		}
		LCHOKIFFKMP.KJKHOEOBEPE(list.Count > 0);
	}

	[CompilerGenerated]
	private void MDEOPLJMOLO(GameObject BPHHALPPCME)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIEndlessTowerClearDetailsDialog, new DLOOBAJHIOJ.GJJGMLNLCPI
		{
			HADLJHNHFNC = LNELHJPOFHG,
			NCJEBBJBGDG = DLAPGBMEGJK
		});
	}

	[CompilerGenerated]
	private void HKHKONJFLOF(int CLPIBAHMDDP)
	{
		if (CLPIBAHMDDP != -1000001)
		{
			BNBAMBGBFCC?.Invoke();
			return;
		}
		Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
		OOBMAFNFHCM();
		GPFGJJDEEFE?.Invoke();
	}
}
