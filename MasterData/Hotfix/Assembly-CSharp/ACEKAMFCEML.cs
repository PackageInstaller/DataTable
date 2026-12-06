using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ACEKAMFCEML
{
	[CompilerGenerated]
	private sealed class BBAEMCPNNKE
	{
		public int jumpId;

		public ACEKAMFCEML _003C_003E4__this;

		public Action _003C_003E9__1;

		internal void JKGKIHEGNIE()
		{
			_003C_003E4__this.DKEEDELPMHI.CIEBPENFJHC();
		}

		public BBAEMCPNNKE()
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

	private GOOEEODIOHN DKEEDELPMHI;

	private LHHIEGEICOE EKEMCADFGCB;

	private int GBFDGLCHEBG;

	private Action<LHHIEGEICOE, int> CFOCLPJGGHN;

	private Action HDODHOAJNLG;

	private List<MJHJCPICCOD> PKEPOIKEOGO = new List<MJHJCPICCOD>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Image AGOKBDPADPF;

	private Text AMFPGGLMNAH;

	private Text ACHMCPDFFNM;

	private GFButton GLPJIOOPPGJ;

	private RectTransform OPHCIJMCOLI;

	private GFButton HHLCCPMCHCB;

	private Text DCLHIBHKHKB;

	private Text LDIMAGLOLCN;

	private GFButton HJJAJDEFHFF;

	private RectTransform HDNOCBKKKCH;

	private GFButton BBFLFFAIFLJ;

	private Text ONBDFEMBCLN;

	private RectTransform GMJGMENDLDL;

	private Text FDILEOBGLAC;

	private ScrollListChild BPNBHJPBGLK;

	private GFButton BJGBOJOEIOK;

	private RectTransform HMKEDHOFFNJ;

	private Text GMDNGJAEOBJ;

	private GFButton LDCNPBDAFHA;

	private RectTransform EMFBHFFAOBC;

	private RectTransform FEPBPCBCDMD;

	private RectTransform HIOPHBGNIJC;

	private Text GBLILJPHLJP;

	private Image FDDLDACIDGD;

	private Image DIAMEGBJDHM;

	private Image EAMPHEEOBEN;

	private RectTransform CFBLNPNHJPG;

	private Animator IDLAJJAHAJI;

	public void PKBKGFGNFBL(LHHIEGEICOE JPJGJLAFKGL, int JFDBEBMJNEE, Action<LHHIEGEICOE, int> DEFDCKPGNPI, Action FDPFNHCNDJB, DateTime ANDIIOGBFIA)
	{
		EKEMCADFGCB = JPJGJLAFKGL;
		GBFDGLCHEBG = JFDBEBMJNEE;
		CFOCLPJGGHN = DEFDCKPGNPI;
		HDODHOAJNLG = FDPFNHCNDJB;
		FFMNOMPHCIB = ANDIIOGBFIA;
		OOBMAFNFHCM();
	}

	public ACEKAMFCEML(Transform IIHMKDNGOAA, GOOEEODIOHN AMNNMMFNHCM)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		DKEEDELPMHI = AMNNMMFNHCM;
		MHCKECCEIAH.DCCGIKDBLPO(GLPJIOOPPGJ).onClick = EPPDILBOIKJ;
		MHCKECCEIAH.DCCGIKDBLPO(HHLCCPMCHCB).onClick = BBBDNDNIHNJ;
		Singleton<MessageSystemEx>.Instance.AddListener(1192u, JMLFFBGKAGN);
	}

	[CompilerGenerated]
	private void FMFHLGKIDAJ(int FBALCCPOKGO)
	{
		JKDCJPCOPMH(FBALCCPOKGO);
	}

	private void DPPLMCHMJPC()
	{
		BBAEMCPNNKE CS_0024_003C_003E8__locals4 = new BBAEMCPNNKE();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		uint num = LKPKEOCIFAI.DNAILGKOLMK.GetDataById(EKEMCADFGCB.HDJGHIGNODI.BGEHJPHGIKO()).IDFIBFNELBG;
		if (num != 0 && !Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(num))
		{
			MLKDHFOFLBM dataById = LKPKEOCIFAI.KLJENOKHPAH.GetDataById(num);
			if (dataById != null)
			{
				PDOCNHDPILG.DLPJCGHFIBL(MHCKECCEIAH.HIGIFJNJEGD(dataById));
				return;
			}
		}
		JIPGEIIMFKB dataById2 = LKPKEOCIFAI.DNAILGKOLMK.GetDataById(EKEMCADFGCB.HDJGHIGNODI.BGEHJPHGIKO());
		if (Singleton<KOOODOBOGBA>.Instance.NGCAGEAEIFE(dataById2))
		{
			return;
		}
		CS_0024_003C_003E8__locals4.jumpId = EKEMCADFGCB.HDJGHIGNODI.BGEHJPHGIKO();
		DKEEDELPMHI.FOEAPGNGJAG();
		Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(5, (object obj) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NJFOFENMJHP(CS_0024_003C_003E8__locals4.jumpId, NKMHJCKPONM: false, null, null, () =>
			{
				CS_0024_003C_003E8__locals4._003C_003E4__this.DKEEDELPMHI.CIEBPENFJHC();
			});
		});
	}

	[CompilerGenerated]
	private void DELIONFJKDP(int FBALCCPOKGO)
	{
		JKDCJPCOPMH(FBALCCPOKGO);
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
			CFOCLPJGGHN?.Invoke(EKEMCADFGCB, GBFDGLCHEBG);
			Singleton<EEDEOLNDCFF>.Instance.KJHPHEEFAOK();
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void OJCCDAKGFGH()
	{
		EKEMCADFGCB.DHHGHKBONAK = false;
		string key = Singleton<AccountNetCmdHandler>.Instance.GetUID() + Singleton<AFAFONNFOPA>.Instance.KHGGJJIGLBB + EKEMCADFGCB.BJHIGAPDGBP;
		if (PlayerPrefs.HasKey(key))
		{
			HMKEDHOFFNJ.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			PlayerPrefs.DeleteKey(key);
			Singleton<MessageSystemEx>.Instance.SendMessage(1175u, Singleton<AFAFONNFOPA>.Instance.FKGAKODAEJD(EKEMCADFGCB));
		}
		ulong num = 0uL;
		if (EKEMCADFGCB.LCBKLHMIHLP)
		{
			num = EKEMCADFGCB.IGBDEHGIBJE.NCJEBBJBGDG;
			Singleton<AFAFONNFOPA>.Instance.ABJKMBAHODO(num, (int FBALCCPOKGO) =>
			{
				JKDCJPCOPMH(FBALCCPOKGO);
			});
		}
		else if (EKEMCADFGCB.EPOFLGPKPBM)
		{
			num = EKEMCADFGCB.MGAHONGEDDF.HCJPPENCLFB;
			Singleton<AFAFONNFOPA>.Instance.CCHEEELPFOM((uint)num, (int FBALCCPOKGO) =>
			{
				JKDCJPCOPMH(FBALCCPOKGO);
			});
		}
		else
		{
			Singleton<AFAFONNFOPA>.Instance.KHDBCLJDKGA(EKEMCADFGCB.NKBCJCNDMPF, new uint[1] { EKEMCADFGCB.BJHIGAPDGBP }, (int FBALCCPOKGO) =>
			{
				JKDCJPCOPMH(FBALCCPOKGO);
			});
		}
		foreach (KeyValuePair<uint, uint> item in EKEMCADFGCB.NLDIEBOKMDP)
		{
			uint key2 = item.Key;
			if (key2 < 601 || key2 > 612)
			{
				Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
			}
		}
	}

	public void MHEEICBDOEE()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1192u, JMLFFBGKAGN);
		EKEMCADFGCB = null;
		GBFDGLCHEBG = 0;
		CFOCLPJGGHN = null;
		HDODHOAJNLG = null;
	}

	[CompilerGenerated]
	private void NAJEIIMDDAN(int FBALCCPOKGO)
	{
		JKDCJPCOPMH(FBALCCPOKGO);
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
			Singleton<AFAFONNFOPA>.Instance.JJFNGIMNJJM();
			return true;
		}
		return false;
	}

	private void OOBMAFNFHCM()
	{
		string text = "";
		switch (HNPDKPBBNJF.PKJPHFKJKFG(EKEMCADFGCB.PAPJDGEPNMB))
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
		ACHMCPDFFNM.text = text + JPKBLHJDOAI.MEKONCAOKFG(EKEMCADFGCB.LOFOELMBDBM);
		if (EKEMCADFGCB.JFGFCAEPGNK != 0)
		{
			AMFPGGLMNAH.text = EKEMCADFGCB.MIEBFNKDPDE(AMFPGGLMNAH);
			AMFPGGLMNAH.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			FEPBPCBCDMD.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		}
		else
		{
			AMFPGGLMNAH.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			FEPBPCBCDMD.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		}
		AGOKBDPADPF.fillAmount = EKEMCADFGCB.DIKLJMOJEML();
		FDILEOBGLAC.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		HIOPHBGNIJC.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		FDILEOBGLAC.text = EKEMCADFGCB.JNKJGPLPKNN.EFBNCCHMFCE;
		if (PKEPOIKEOGO.Count > 0)
		{
			LHNGKALMHLN.FEGOPPKBHKH(BPNBHJPBGLK.transform);
		}
		PKEPOIKEOGO = new List<MJHJCPICCOD>();
		if (EKEMCADFGCB.NLDIEBOKMDP != null)
		{
			foreach (KeyValuePair<uint, uint> item in EKEMCADFGCB.NLDIEBOKMDP)
			{
				uint key = item.Key;
				uint value = item.Value;
				MJHJCPICCOD mJHJCPICCOD = new MJHJCPICCOD(BPNBHJPBGLK.GHHMGPGKEBD());
				mJHJCPICCOD.OEFDOBHINHI(key, (int)value, 0L);
				mJHJCPICCOD.IGPGPFPFPKL().SetAsLastSibling();
				if (EKEMCADFGCB.LCBKLHMIHLP)
				{
					if (EKEMCADFGCB.IGBDEHGIBJE.BFNMHCFDELN == 0)
					{
						mJHJCPICCOD.JPIOMFMLCHN().JMHGAPHAOEO(ECACABAAFDJ: false);
					}
					else if (EKEMCADFGCB.IGBDEHGIBJE.BFNMHCFDELN == 2)
					{
						mJHJCPICCOD.JPIOMFMLCHN().JMHGAPHAOEO(ECACABAAFDJ: true);
					}
					else if (EKEMCADFGCB.IGBDEHGIBJE.BFNMHCFDELN == 1)
					{
						mJHJCPICCOD.JPIOMFMLCHN().JMHGAPHAOEO(ECACABAAFDJ: false);
					}
				}
				else if (EKEMCADFGCB.EPOFLGPKPBM)
				{
					if (!EKEMCADFGCB.PNPKGJGDIMB)
					{
						mJHJCPICCOD.JPIOMFMLCHN().JMHGAPHAOEO(ECACABAAFDJ: false);
					}
					else if (EKEMCADFGCB.CEBFNMDHFAA)
					{
						mJHJCPICCOD.JPIOMFMLCHN().JMHGAPHAOEO(ECACABAAFDJ: true);
					}
					else if (EKEMCADFGCB.PNPKGJGDIMB && !EKEMCADFGCB.CEBFNMDHFAA)
					{
						mJHJCPICCOD.JPIOMFMLCHN().JMHGAPHAOEO(ECACABAAFDJ: false);
					}
				}
				else if (EKEMCADFGCB.AJOAACDBOFH)
				{
					mJHJCPICCOD.JPIOMFMLCHN().JMHGAPHAOEO(ECACABAAFDJ: false);
				}
				else if (EKEMCADFGCB.CEBFNMDHFAA)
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
		HMKEDHOFFNJ.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		GLPJIOOPPGJ.transform.parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		HHLCCPMCHCB.transform.parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		BBFLFFAIFLJ.transform.parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		BJGBOJOEIOK.transform.parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		if (EKEMCADFGCB.LCBKLHMIHLP)
		{
			CFBLNPNHJPG.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			if (EKEMCADFGCB.IGBDEHGIBJE.BFNMHCFDELN == 0)
			{
				BJGBOJOEIOK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
				BJGBOJOEIOK.transform.parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			}
			else if (EKEMCADFGCB.IGBDEHGIBJE.BFNMHCFDELN == 2)
			{
				BJGBOJOEIOK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
				BJGBOJOEIOK.transform.parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			}
			else if (EKEMCADFGCB.IGBDEHGIBJE.BFNMHCFDELN == 1)
			{
				HHLCCPMCHCB.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
				HHLCCPMCHCB.transform.parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			}
			return;
		}
		if (EKEMCADFGCB.EPOFLGPKPBM)
		{
			if (EKEMCADFGCB.APLJBEBEKEL)
			{
				EKEMCADFGCB.APLJBEBEKEL = false;
				IDLAJJAHAJI.SetTrigger("New_Refresh");
				Singleton<AFAFONNFOPA>.Instance.JEAEPKGOJNP.Remove(EKEMCADFGCB.MGAHONGEDDF.OAMJEAIBFKL.NCJEBBJBGDG);
			}
			if (EKEMCADFGCB.DHHGHKBONAK)
			{
				HMKEDHOFFNJ.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			}
			if (!EKEMCADFGCB.PNPKGJGDIMB)
			{
				BJGBOJOEIOK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
				BJGBOJOEIOK.transform.parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			}
			else if (EKEMCADFGCB.CEBFNMDHFAA)
			{
				BJGBOJOEIOK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
				BJGBOJOEIOK.transform.parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			}
			else if (EKEMCADFGCB.PNPKGJGDIMB && !EKEMCADFGCB.CEBFNMDHFAA)
			{
				HHLCCPMCHCB.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
				HHLCCPMCHCB.transform.parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			}
			return;
		}
		if (EKEMCADFGCB.APLJBEBEKEL)
		{
			EKEMCADFGCB.APLJBEBEKEL = false;
			IDLAJJAHAJI.SetTrigger("New_Refresh");
			Singleton<AFAFONNFOPA>.Instance.JEAEPKGOJNP.Remove(EKEMCADFGCB.BJHIGAPDGBP);
		}
		if (EKEMCADFGCB.CEBFNMDHFAA)
		{
			if (EKEMCADFGCB.AJOAACDBOFH)
			{
				CFBLNPNHJPG.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
				BJGBOJOEIOK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
				BJGBOJOEIOK.transform.parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			}
			else
			{
				GMJGMENDLDL.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			}
			return;
		}
		if (EKEMCADFGCB.PNPKGJGDIMB)
		{
			if (EKEMCADFGCB.AJOAACDBOFH)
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
		else if (EKEMCADFGCB.AJOAACDBOFH)
		{
			CFBLNPNHJPG.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			EMFBHFFAOBC.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			BJGBOJOEIOK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			BJGBOJOEIOK.transform.parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		}
		else if (EKEMCADFGCB.HDJGHIGNODI == "" && EKEMCADFGCB.PAPJDGEPNMB != GFBBFMPFIAP.TaskWeekly)
		{
			EMFBHFFAOBC.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		}
		else
		{
			if (EKEMCADFGCB.PAPJDGEPNMB != GFBBFMPFIAP.TaskWeekly)
			{
				EMFBHFFAOBC.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			}
			GLPJIOOPPGJ.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			GLPJIOOPPGJ.transform.parent.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		}
		if (EKEMCADFGCB.DHHGHKBONAK)
		{
			HMKEDHOFFNJ.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		}
	}

	private void EPPDILBOIKJ(GameObject PJIBLJBPEAO)
	{
		if (!HOHFPBCKOCA(FFMNOMPHCIB))
		{
			DPPLMCHMJPC();
		}
	}

	private void BBBDNDNIHNJ(GameObject PJIBLJBPEAO)
	{
		if (!HOHFPBCKOCA(FFMNOMPHCIB))
		{
			OJCCDAKGFGH();
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		AGOKBDPADPF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Progress");
		AMFPGGLMNAH = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Progress");
		ACHMCPDFFNM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Tittle");
		GLPJIOOPPGJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_BtnGoto");
		OPHCIJMCOLI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LookOverRedPoint");
		HHLCCPMCHCB = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Receive");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		LDIMAGLOLCN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Text");
		HJJAJDEFHFF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ComBtn3ItemR");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		BBFLFFAIFLJ = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Add");
		ONBDFEMBCLN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_NameSelf");
		GMJGMENDLDL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Finished");
		FDILEOBGLAC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TaskDes");
		BPNBHJPBGLK = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_AwardItem");
		BJGBOJOEIOK = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_LookOver");
		HMKEDHOFFNJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_LookOverRedPoint0");
		GMDNGJAEOBJ = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Cost");
		LDCNPBDAFHA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Refresh");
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
}
