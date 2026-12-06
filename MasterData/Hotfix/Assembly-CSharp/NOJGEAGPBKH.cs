using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NOJGEAGPBKH
{
	[CompilerGenerated]
	private sealed class IGMIGPJNLEC
	{
		public int jumpId;

		public NOJGEAGPBKH _003C_003E4__this;

		public Action _003C_003E9__1;

		internal void JKGKIHEGNIE()
		{
			_003C_003E4__this.DKEEDELPMHI.CIEBPENFJHC();
		}

		public IGMIGPJNLEC()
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

		internal void NCEKAFMDNJC(object obj)
		{
			Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(jumpId, NKMHJCKPONM: false, null, null, () =>
			{
				_003C_003E4__this.DKEEDELPMHI.CIEBPENFJHC();
			});
		}
	}

	private DateTime FFMNOMPHCIB;

	private ACIIBLPPBCE DKEEDELPMHI;

	private HAJINIBNOLG ODMDDCAPELF;

	private int GBFDGLCHEBG;

	private Action<HAJINIBNOLG, int> CFOCLPJGGHN;

	private Action HDODHOAJNLG;

	private List<MJHJCPICCOD> PKEPOIKEOGO = new List<MJHJCPICCOD>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image AGOKBDPADPF;

	private Text AMFPGGLMNAH;

	private Text ACHMCPDFFNM;

	private Button GLPJIOOPPGJ;

	private Button HHLCCPMCHCB;

	private Button BBFLFFAIFLJ;

	private RectTransform GMJGMENDLDL;

	private Text FDILEOBGLAC;

	private ScrollListChild BPNBHJPBGLK;

	private Button BJGBOJOEIOK;

	private Text GMDNGJAEOBJ;

	private Button LDCNPBDAFHA;

	private RectTransform EMFBHFFAOBC;

	private RectTransform FEPBPCBCDMD;

	private RectTransform HIOPHBGNIJC;

	private Text GBLILJPHLJP;

	private Image FDDLDACIDGD;

	private Image DIAMEGBJDHM;

	private Image EAMPHEEOBEN;

	private RectTransform CFBLNPNHJPG;

	private Animator IDLAJJAHAJI;

	private void OOBMAFNFHCM()
	{
		string text = "";
		switch (HNPDKPBBNJF.PKJPHFKJKFG(ODMDDCAPELF.PAPJDGEPNMB))
		{
		case 1:
		case 3:
			text = HOMJKCMHFCE.OEFJKLGKDEC(192073);
			break;
		case 2:
			text = HOMJKCMHFCE.OEFJKLGKDEC(192074);
			break;
		case 4:
			text = HOMJKCMHFCE.OEFJKLGKDEC(192075);
			break;
		}
		ACHMCPDFFNM.text = text + JPKBLHJDOAI.MEKONCAOKFG(ODMDDCAPELF.LOFOELMBDBM);
		if (ODMDDCAPELF.JFGFCAEPGNK != 0)
		{
			AMFPGGLMNAH.text = ODMDDCAPELF.MIEBFNKDPDE(AMFPGGLMNAH);
			AMFPGGLMNAH.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			FEPBPCBCDMD.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		}
		else
		{
			AMFPGGLMNAH.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			FEPBPCBCDMD.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		}
		AGOKBDPADPF.fillAmount = ODMDDCAPELF.DIKLJMOJEML();
		FDILEOBGLAC.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		HIOPHBGNIJC.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		FDILEOBGLAC.text = ODMDDCAPELF.JNKJGPLPKNN.EFBNCCHMFCE;
		if (PKEPOIKEOGO.Count > 0)
		{
			LHNGKALMHLN.FEGOPPKBHKH(BPNBHJPBGLK.transform);
		}
		PKEPOIKEOGO = new List<MJHJCPICCOD>();
		if (ODMDDCAPELF.NLDIEBOKMDP != null)
		{
			foreach (KeyValuePair<uint, uint> item in ODMDDCAPELF.NLDIEBOKMDP)
			{
				uint key = item.Key;
				uint value = item.Value;
				MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(BPNBHJPBGLK.GHHMGPGKEBD());
				mJHJCPICCOD.OEFDOBHINHI(key, (int)value, 0L);
				mJHJCPICCOD.IGPGPFPFPKL().SetAsLastSibling();
				if (ODMDDCAPELF.LCBKLHMIHLP)
				{
					if (ODMDDCAPELF.IGBDEHGIBJE.BFNMHCFDELN == 0)
					{
						mJHJCPICCOD.JPIOMFMLCHN().JMHGAPHAOEO(ECACABAAFDJ: false);
					}
					else if (ODMDDCAPELF.IGBDEHGIBJE.BFNMHCFDELN == 2)
					{
						mJHJCPICCOD.JPIOMFMLCHN().JMHGAPHAOEO(ECACABAAFDJ: true);
					}
					else if (ODMDDCAPELF.IGBDEHGIBJE.BFNMHCFDELN == 1)
					{
						mJHJCPICCOD.JPIOMFMLCHN().JMHGAPHAOEO(ECACABAAFDJ: false);
					}
				}
				else if (ODMDDCAPELF.EPOFLGPKPBM)
				{
					if (!ODMDDCAPELF.PNPKGJGDIMB)
					{
						mJHJCPICCOD.JPIOMFMLCHN().JMHGAPHAOEO(ECACABAAFDJ: false);
					}
					else if (ODMDDCAPELF.CEBFNMDHFAA)
					{
						mJHJCPICCOD.JPIOMFMLCHN().JMHGAPHAOEO(ECACABAAFDJ: true);
					}
					else if (ODMDDCAPELF.PNPKGJGDIMB && !ODMDDCAPELF.CEBFNMDHFAA)
					{
						mJHJCPICCOD.JPIOMFMLCHN().JMHGAPHAOEO(ECACABAAFDJ: false);
					}
				}
				else if (ODMDDCAPELF.AJOAACDBOFH)
				{
					mJHJCPICCOD.JPIOMFMLCHN().JMHGAPHAOEO(ECACABAAFDJ: false);
				}
				else if (ODMDDCAPELF.CEBFNMDHFAA)
				{
					mJHJCPICCOD.JPIOMFMLCHN().JMHGAPHAOEO(ECACABAAFDJ: true);
				}
				else
				{
					mJHJCPICCOD.JPIOMFMLCHN().JMHGAPHAOEO(ECACABAAFDJ: false);
				}
				OIJFLKHENML oEDJAIAEONJ = HOMJKCMHFCE.OMFPOKKFHHO(key);
				Singleton<KPCJJPMADCP>.Instance.LDLOOKIHCMO(mJHJCPICCOD.IGPGPFPFPKL().gameObject, oEDJAIAEONJ, 0, FHLACNJDNDM: false, NIIFDJDJMNP: false, 0uL);
				PKEPOIKEOGO.Add(mJHJCPICCOD);
			}
		}
		GMJGMENDLDL.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		CFBLNPNHJPG.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		GLPJIOOPPGJ.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		HHLCCPMCHCB.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		BBFLFFAIFLJ.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		BJGBOJOEIOK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		EMFBHFFAOBC.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		GLPJIOOPPGJ.transform.parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		HHLCCPMCHCB.transform.parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		BBFLFFAIFLJ.transform.parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		BJGBOJOEIOK.transform.parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		if (ODMDDCAPELF.LCBKLHMIHLP)
		{
			CFBLNPNHJPG.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			if (ODMDDCAPELF.IGBDEHGIBJE.BFNMHCFDELN == 0)
			{
				BJGBOJOEIOK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
				BJGBOJOEIOK.transform.parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			}
			else if (ODMDDCAPELF.IGBDEHGIBJE.BFNMHCFDELN == 2)
			{
				BJGBOJOEIOK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
				BJGBOJOEIOK.transform.parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			}
			else if (ODMDDCAPELF.IGBDEHGIBJE.BFNMHCFDELN == 1)
			{
				HHLCCPMCHCB.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
				HHLCCPMCHCB.transform.parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			}
			return;
		}
		if (ODMDDCAPELF.EPOFLGPKPBM)
		{
			if (ODMDDCAPELF.APLJBEBEKEL)
			{
				ODMDDCAPELF.APLJBEBEKEL = false;
				IDLAJJAHAJI.SetTrigger("New_Refresh");
				Singleton<OPGCIHCJCFK>.Instance.JEAEPKGOJNP.Remove(ODMDDCAPELF.MGAHONGEDDF.OAMJEAIBFKL.NCJEBBJBGDG);
			}
			if (!ODMDDCAPELF.PNPKGJGDIMB)
			{
				BJGBOJOEIOK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
				BJGBOJOEIOK.transform.parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			}
			else if (ODMDDCAPELF.CEBFNMDHFAA)
			{
				BJGBOJOEIOK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
				BJGBOJOEIOK.transform.parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			}
			else if (ODMDDCAPELF.PNPKGJGDIMB && !ODMDDCAPELF.CEBFNMDHFAA)
			{
				HHLCCPMCHCB.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
				HHLCCPMCHCB.transform.parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			}
			return;
		}
		if (ODMDDCAPELF.APLJBEBEKEL)
		{
			ODMDDCAPELF.APLJBEBEKEL = false;
			IDLAJJAHAJI.SetTrigger("New_Refresh");
			Singleton<OPGCIHCJCFK>.Instance.JEAEPKGOJNP.Remove(ODMDDCAPELF.BJHIGAPDGBP);
		}
		if (ODMDDCAPELF.CEBFNMDHFAA)
		{
			if (ODMDDCAPELF.AJOAACDBOFH)
			{
				CFBLNPNHJPG.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
				BJGBOJOEIOK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
				BJGBOJOEIOK.transform.parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			}
			else
			{
				GMJGMENDLDL.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			}
		}
		else if (ODMDDCAPELF.PNPKGJGDIMB)
		{
			if (ODMDDCAPELF.AJOAACDBOFH)
			{
				CFBLNPNHJPG.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
				HHLCCPMCHCB.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
				HHLCCPMCHCB.transform.parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
				BJGBOJOEIOK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
				BJGBOJOEIOK.transform.parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			}
			else
			{
				HHLCCPMCHCB.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
				HHLCCPMCHCB.transform.parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			}
		}
		else if (ODMDDCAPELF.AJOAACDBOFH)
		{
			CFBLNPNHJPG.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			EMFBHFFAOBC.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			BJGBOJOEIOK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			BJGBOJOEIOK.transform.parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		}
		else if (ODMDDCAPELF.HDJGHIGNODI == "" && ODMDDCAPELF.PAPJDGEPNMB != GFBBFMPFIAP.TaskWeekly)
		{
			EMFBHFFAOBC.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		}
		else
		{
			if (ODMDDCAPELF.PAPJDGEPNMB != GFBBFMPFIAP.TaskWeekly)
			{
				EMFBHFFAOBC.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			}
			GLPJIOOPPGJ.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			GLPJIOOPPGJ.transform.parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		AGOKBDPADPF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Progress");
		AMFPGGLMNAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Progress");
		ACHMCPDFFNM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tittle");
		GLPJIOOPPGJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnGoto");
		HHLCCPMCHCB = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Receive");
		BBFLFFAIFLJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Add");
		GMJGMENDLDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finished");
		FDILEOBGLAC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TaskDes");
		BPNBHJPBGLK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_AwardItem");
		BJGBOJOEIOK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_LookOver");
		GMDNGJAEOBJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Cost");
		LDCNPBDAFHA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Refresh");
		EMFBHFFAOBC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Refresh");
		FEPBPCBCDMD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Assist");
		HIOPHBGNIJC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Consume");
		GBLILJPHLJP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_CostStc");
		FDDLDACIDGD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Item");
		DIAMEGBJDHM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_AssistIcon");
		EAMPHEEOBEN = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_NewIcon");
		CFBLNPNHJPG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Released");
		IDLAJJAHAJI = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Refresh");
	}

	[CompilerGenerated]
	private void DELIONFJKDP(int FBALCCPOKGO)
	{
		JKDCJPCOPMH(FBALCCPOKGO);
	}

	public void PKBKGFGNFBL(HAJINIBNOLG JPJGJLAFKGL, int JFDBEBMJNEE, Action<HAJINIBNOLG, int> DEFDCKPGNPI, Action FDPFNHCNDJB, DateTime ANDIIOGBFIA)
	{
		ODMDDCAPELF = JPJGJLAFKGL;
		GBFDGLCHEBG = JFDBEBMJNEE;
		CFOCLPJGGHN = DEFDCKPGNPI;
		HDODHOAJNLG = FDPFNHCNDJB;
		FFMNOMPHCIB = ANDIIOGBFIA;
		OOBMAFNFHCM();
	}

	private void JMLFFBGKAGN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		FFMNOMPHCIB = (DateTime)DKMPBDOFJNA.PGLIFEADPLM;
	}

	private void JKDCJPCOPMH(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == HNPDKPBBNJF.PKJPHFKJKFG(OOBABDMOAKP.Success))
		{
			OOBMAFNFHCM();
			CFOCLPJGGHN?.Invoke(ODMDDCAPELF, GBFDGLCHEBG);
			Singleton<EEDEOLNDCFF>.Instance.KJHPHEEFAOK();
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private bool HOHFPBCKOCA(DateTime ANDIIOGBFIA)
	{
		if (DKPKAKAEJLO.ODOGCFLNIEM(DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD()) > ANDIIOGBFIA)
		{
			MessageBox.ShowMidBtn(HOMJKCMHFCE.OEFJKLGKDEC(208), HOMJKCMHFCE.OEFJKLGKDEC(192099), null, null, (object obj) =>
			{
				_ = 3;
				/*Error near IL_0001: Unknown opcode: 0xEC*/;
			});
			Singleton<OPGCIHCJCFK>.Instance.JJFNGIMNJJM();
			return true;
		}
		return false;
	}

	private void BBBDNDNIHNJ(GameObject PJIBLJBPEAO)
	{
		if (!HOHFPBCKOCA(FFMNOMPHCIB))
		{
			OJCCDAKGFGH();
		}
	}

	public void MHEEICBDOEE()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(41908u, JMLFFBGKAGN);
		ODMDDCAPELF = null;
		GBFDGLCHEBG = 0;
		CFOCLPJGGHN = null;
		HDODHOAJNLG = null;
	}

	public NOJGEAGPBKH(Transform IIHMKDNGOAA, ACIIBLPPBCE AMNNMMFNHCM)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		DKEEDELPMHI = AMNNMMFNHCM;
		MHCKECCEIAH.DCCGIKDBLPO(GLPJIOOPPGJ).onClick = EPPDILBOIKJ;
		MHCKECCEIAH.DCCGIKDBLPO(HHLCCPMCHCB).onClick = BBBDNDNIHNJ;
		Singleton<MessageSystemEx>.Instance.AddListener(41908u, JMLFFBGKAGN);
	}

	private void DPPLMCHMJPC()
	{
		IGMIGPJNLEC CS_0024_003C_003E8__locals4 = new IGMIGPJNLEC();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		uint num = LKPKEOCIFAI.DNAILGKOLMK.GetDataById(ODMDDCAPELF.HDJGHIGNODI.BGEHJPHGIKO()).IDFIBFNELBG;
		if (num != 0 && !Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(num))
		{
			MLKDHFOFLBM dataById = LKPKEOCIFAI.KLJENOKHPAH.GetDataById(num);
			if (dataById != null)
			{
				PDOCNHDPILG.DLPJCGHFIBL(MHCKECCEIAH.HIGIFJNJEGD(dataById));
				return;
			}
		}
		JIPGEIIMFKB dataById2 = LKPKEOCIFAI.DNAILGKOLMK.GetDataById(ODMDDCAPELF.HDJGHIGNODI.BGEHJPHGIKO());
		if (Singleton<KOOODOBOGBA>.Instance.NGCAGEAEIFE(dataById2))
		{
			return;
		}
		CS_0024_003C_003E8__locals4.jumpId = ODMDDCAPELF.HDJGHIGNODI.BGEHJPHGIKO();
		DKEEDELPMHI.FOEAPGNGJAG();
		Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(5, (object obj) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(CS_0024_003C_003E8__locals4.jumpId, NKMHJCKPONM: false, null, null, () =>
			{
				CS_0024_003C_003E8__locals4._003C_003E4__this.DKEEDELPMHI.CIEBPENFJHC();
			});
		});
	}

	private void EPPDILBOIKJ(GameObject PJIBLJBPEAO)
	{
		if (!HOHFPBCKOCA(FFMNOMPHCIB))
		{
			DPPLMCHMJPC();
		}
	}

	private void OJCCDAKGFGH()
	{
		Singleton<OPGCIHCJCFK>.Instance.KHDBCLJDKGA(ODMDDCAPELF.NKBCJCNDMPF, new uint[1] { ODMDDCAPELF.BJHIGAPDGBP }, (int FBALCCPOKGO) =>
		{
			JKDCJPCOPMH(FBALCCPOKGO);
		});
		foreach (KeyValuePair<uint, uint> item in ODMDDCAPELF.NLDIEBOKMDP)
		{
			uint key = item.Key;
			if (key < 601 || key > 612)
			{
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
			}
		}
	}
}
