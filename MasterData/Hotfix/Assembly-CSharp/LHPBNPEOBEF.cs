using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class LHPBNPEOBEF
{
	[CompilerGenerated]
	private sealed class OANGJDMFBOL
	{
		public BAIINIMIFJF gunItem;

		public LHPBNPEOBEF _003C_003E4__this;

		public OANGJDMFBOL()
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

		internal void BKCCEEPOPLL()
		{
			_003C_003E4__this.CLADADELILG(gunItem);
		}
	}

	private static int IMAPCBNIDGM = 3;

	private LBOIMNHJOBI PHCJCGCABNA;

	private readonly BAIINIMIFJF[] GNDDBFCGKMN;

	private readonly JCNEPDCCNND[] BDFCOLAPMEF;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton NDHIFOCIDBK;

	private Image FDDLDACIDGD;

	private Text OJELFINIIEG;

	private Text KJNEGEKADLI;

	private RectTransform JJGICLFADDA;

	private ScrollListChild JJPPFKJBLOO;

	private ScrollListChild IBKBOAKNFBH;

	private RectTransform OLOGEPBAGOD;

	private GFButton EIDEMCNCNAI;

	private RectTransform OPHCIJMCOLI;

	private RectTransform EGKPMCIGMGF;

	private void CAHGECBMKAM()
	{
		List<uint> list = new List<uint>();
		List<uint> list2 = new List<uint>();
		foreach (JNGHCLDEGDI item in PHCJCGCABNA.EAIDKDPDABO)
		{
			if (item != null)
			{
				list.Add(item.LKOCAJICBBD.BJHIGAPDGBP);
				list2.Add(item.LKOCAJICBBD.BOFNDDFNGMD);
			}
		}
		AMENCPODOPH.FBKOAPDFICO lCHDHKPOFMB = new AMENCPODOPH.FBKOAPDFICO(MMJNLDEKKJH: true, list, list2, async (IList<uint> EGEPAPIPAOE, IList<uint> NDIKEFMDNGC) =>
		{
			if (EGEPAPIPAOE != null && NDIKEFMDNGC != null && (await Singleton<JGOFFJBHLNJ>.Instance.CBHPMFIBHOE(EGEPAPIPAOE, NDIKEFMDNGC)).FFLPOHGNOJL())
			{
				OOBMAFNFHCM();
			}
		}, 3u, HOMJKCMHFCE.OEFJKLGKDEC(391089));
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIMultiAssistChrDialog, lCHDHKPOFMB);
	}

	[CompilerGenerated]
	private async void BPLHDGFNEME(IList<uint> EGEPAPIPAOE, IList<uint> NDIKEFMDNGC)
	{
		if (EGEPAPIPAOE != null && NDIKEFMDNGC != null && (await Singleton<JGOFFJBHLNJ>.Instance.CBHPMFIBHOE(EGEPAPIPAOE, NDIKEFMDNGC)).FFLPOHGNOJL())
		{
			OOBMAFNFHCM();
		}
	}

	private void PPIKLOGCINN()
	{
		if (PHCJCGCABNA != null && PHCJCGCABNA.COLCLFFJDDI)
		{
			UIRedPointWatcher.FNHOIPPPNIL(OPHCIJMCOLI, "Main/NameCardDetail/PlayerInfoTab/Assist");
			return;
		}
		UIRedPointWatcher.PHPOGLMNDIG(OPHCIJMCOLI);
		OPHCIJMCOLI.gameObject.SetActive(value: false);
	}

	public LHPBNPEOBEF(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		MHCKECCEIAH.DCCGIKDBLPO(NDHIFOCIDBK).onClick = BGAKILBBPDA;
		MHCKECCEIAH.DCCGIKDBLPO(EIDEMCNCNAI).onClick = OJCCDAKGFGH;
		BDFCOLAPMEF = new JCNEPDCCNND[3];
		GNDDBFCGKMN = new BAIINIMIFJF[3];
		for (int i = 0; i < IMAPCBNIDGM; i++)
		{
			OANGJDMFBOL CS_0024_003C_003E8__locals7 = new OANGJDMFBOL();
			CS_0024_003C_003E8__locals7._003C_003E4__this = this;
			JCNEPDCCNND jCNEPDCCNND = new JCNEPDCCNND(JJPPFKJBLOO.JBJILGPFMHJ() as RectTransform);
			jCNEPDCCNND.FCHGPGONDMM(KGLHBNLBMMA: false);
			jCNEPDCCNND.OFGHPEHAJFA(AIALNDHJMDH);
			BDFCOLAPMEF[i] = jCNEPDCCNND;
			CS_0024_003C_003E8__locals7.gunItem = new BAIINIMIFJF(IBKBOAKNFBH.JBJILGPFMHJ() as RectTransform);
			CS_0024_003C_003E8__locals7.gunItem.FCHGPGONDMM(KGLHBNLBMMA: false);
			CS_0024_003C_003E8__locals7.gunItem.OFGHPEHAJFA(() =>
			{
				CS_0024_003C_003E8__locals7._003C_003E4__this.CLADADELILG(CS_0024_003C_003E8__locals7.gunItem);
			});
			GNDDBFCGKMN[i] = CS_0024_003C_003E8__locals7.gunItem;
		}
	}

	private void CLADADELILG(BAIINIMIFJF AHIMLLJCLLP)
	{
		if (PHCJCGCABNA == null)
		{
			return;
		}
		if (PHCJCGCABNA.COLCLFFJDDI)
		{
			if (PHCJCGCABNA.DDNEBKNOAPK)
			{
				CAHGECBMKAM();
			}
			return;
		}
		JNGHCLDEGDI jNGHCLDEGDI = AHIMLLJCLLP.BNPFPFMGHMC;
		if (jNGHCLDEGDI?.LKOCAJICBBD != null)
		{
			Singleton<JGOFFJBHLNJ>.Instance.ABHOEMAOEBL(PHCJCGCABNA.FMMHLGLPKKM, jNGHCLDEGDI.LKOCAJICBBD.BJHIGAPDGBP, jNGHCLDEGDI.LKOCAJICBBD.BOFNDDFNGMD);
		}
	}

	private void CKNFHPAFFMM()
	{
		if (PHCJCGCABNA == null || !PHCJCGCABNA.COLCLFFJDDI || !PHCJCGCABNA.DDNEBKNOAPK)
		{
			EGKPMCIGMGF.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.NFHGNKKDPII.ACLCABNIBIL;
		if (repeatedField.Count == 2)
		{
			uint num = repeatedField[0];
			uint num2 = repeatedField[1];
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num);
			if (dataById != null)
			{
				FDDLDACIDGD.sprite = APCFNMEIDEM.JJGIPFFFDLA(dataById.HJANMMINPGN);
				uint num3 = Singleton<JGOFFJBHLNJ>.Instance.PGLEBAJPLKF * num2;
				long num4 = LKPKEOCIFAI.NFHGNKKDPII.MEOCOOJJPJI * num2;
				OJELFINIIEG.text = num3.ToString();
				KJNEGEKADLI.text = "/" + num4;
			}
		}
		bool flag = Singleton<JGOFFJBHLNJ>.Instance.DCJCLCLFKEO();
		EIDEMCNCNAI.NPHPGCCJMMO(PHCJCGCABNA.COLCLFFJDDI & flag);
	}

	public void OOBMAFNFHCM()
	{
		if (PHCJCGCABNA != null)
		{
			IDPLBNHBINH();
			CKNFHPAFFMM();
			NDHIFOCIDBK.KJKHOEOBEPE(PHCJCGCABNA.COLCLFFJDDI && PHCJCGCABNA.DDNEBKNOAPK);
		}
	}

	[CompilerGenerated]
	private void DELIONFJKDP()
	{
		CKNFHPAFFMM();
	}

	private async void OJCCDAKGFGH(GameObject PJIBLJBPEAO)
	{
		if (Singleton<JGOFFJBHLNJ>.Instance.DCJCLCLFKEO() && (await Singleton<JGOFFJBHLNJ>.Instance.BLGNOCKKDMJ()).FFLPOHGNOJL())
		{
			PBAGCMJFFDJ hEOHPEAKKPJ = new PBAGCMJFFDJ(null, () =>
			{
				CKNFHPAFFMM();
			});
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL(hEOHPEAKKPJ);
		}
	}

	private void AIALNDHJMDH()
	{
		if (PHCJCGCABNA != null && PHCJCGCABNA.DDNEBKNOAPK)
		{
			CAHGECBMKAM();
		}
	}

	public void MHEEICBDOEE()
	{
		UIRedPointWatcher.PHPOGLMNDIG(OPHCIJMCOLI);
		BAIINIMIFJF[] gNDDBFCGKMN = GNDDBFCGKMN;
		for (int i = 0; i < gNDDBFCGKMN.Length; i++)
		{
			gNDDBFCGKMN[i].GCOIBHGFMOC();
		}
		JCNEPDCCNND[] bDFCOLAPMEF = BDFCOLAPMEF;
		for (int i = 0; i < bDFCOLAPMEF.Length; i++)
		{
			bDFCOLAPMEF[i].GCOIBHGFMOC();
		}
		JJPPFKJBLOO.PNIJEOPHBEE();
		IBKBOAKNFBH.PNIJEOPHBEE();
		MHCKECCEIAH.DCCGIKDBLPO(NDHIFOCIDBK).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(EIDEMCNCNAI).onClick = null;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		NDHIFOCIDBK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Help");
		FDDLDACIDGD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Item");
		OJELFINIIEG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ItemHave");
		KJNEGEKADLI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ItemCost");
		JJGICLFADDA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpInfo");
		JJPPFKJBLOO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_GrpAssistAdd");
		IBKBOAKNFBH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_GrpAssistAvatar");
		OLOGEPBAGOD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnReceive");
		EIDEMCNCNAI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_AssistReceive");
		OPHCIJMCOLI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LookOverRedPoint");
		EGKPMCIGMGF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_AssistReward");
	}

	private void IDPLBNHBINH()
	{
		IList<JNGHCLDEGDI> list = PHCJCGCABNA.EAIDKDPDABO;
		for (int i = 0; i < IMAPCBNIDGM; i++)
		{
			JNGHCLDEGDI jNGHCLDEGDI = ((list != null) ? list.PIDHLKAKPIE(i) : null);
			BDFCOLAPMEF[i].FCHGPGONDMM(jNGHCLDEGDI == null);
			GNDDBFCGKMN[i].FCHGPGONDMM(jNGHCLDEGDI != null);
			if (jNGHCLDEGDI == null)
			{
				JCNEPDCCNND obj = BDFCOLAPMEF[i];
				obj.JHFBPLPLKDN(PHCJCGCABNA.DDNEBKNOAPK);
				obj.OOBMAFNFHCM();
			}
			else
			{
				BAIINIMIFJF obj2 = GNDDBFCGKMN[i];
				obj2.PKBKGFGNFBL(jNGHCLDEGDI);
				obj2.OOBMAFNFHCM();
				obj2.AMHNIEDCMCM(PHCJCGCABNA.DDNEBKNOAPK || !PHCJCGCABNA.COLCLFFJDDI);
			}
		}
	}

	private void BGAKILBBPDA(GameObject PJIBLJBPEAO)
	{
		/*Error near IL_0002: Not a type handle*/;
	}

	public void PKBKGFGNFBL(LBOIMNHJOBI DMLAAAJAFLL)
	{
		PHCJCGCABNA = DMLAAAJAFLL;
		PPIKLOGCINN();
		OOBMAFNFHCM();
	}

	public void PKMBMEGGPAJ(uint LCHBIFICKIB)
	{
		for (int i = 0; i < BDFCOLAPMEF.Length; i++)
		{
			BDFCOLAPMEF[i].PKMBMEGGPAJ(LCHBIFICKIB);
		}
	}
}
