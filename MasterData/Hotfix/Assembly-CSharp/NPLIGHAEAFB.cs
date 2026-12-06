using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DG.Tweening;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class NPLIGHAEAFB
{
	[CompilerGenerated]
	private sealed class FJNFAIPAKOC
	{
		public bool diaryUnLock;

		public MLIJHIJMPPP diaryData;

		public NPLIGHAEAFB _003C_003E4__this;

		internal void ELJIMMOMEOK(GameObject x)
		{
			if (diaryUnLock)
			{
				Singleton<CBKFICBBIIB>.Instance.CNNIKNKOHKP(0);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDormChrRecordDialog, diaryData);
				MBOBPGJHGOF mBOBPGJHGOF = new MBOBPGJHGOF(Singleton<CBKFICBBIIB>.Instance.DKIGAHEKDIH(), 1u, diaryData.IHCHOJFOAAJ, 0u);
				Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.LoungeRecordLog, null, mBOBPGJHGOF);
			}
			else
			{
				PDOCNHDPILG.DLPJCGHFIBL(_003C_003E4__this.IEOBONLAGDI);
			}
		}

		public FJNFAIPAKOC()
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

	[CompilerGenerated]
	private sealed class AOLKMNBJMMD
	{
		public bool avgUnLock;

		public AHBNJLPOPOA avgData;

		public NPLIGHAEAFB _003C_003E4__this;

		public uint needLevel;

		public Action<Action, bool> _003C_003E9__1;

		public AOLKMNBJMMD()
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

		internal void FHECKCBKPII(GameObject x)
		{
			if (avgUnLock)
			{
				Singleton<CBKFICBBIIB>.Instance.CNNIKNKOHKP(1);
				KECMOMBLHJL.CJCFMJDCPML(avgData.IHCHOJFOAAJ, (Action callBack, bool skip) =>
				{
					int iGFDKGHPMNP = Singleton<CBKFICBBIIB>.Instance.GMKFAFLGHPB(avgData.IHCHOJFOAAJ);
					MBOBPGJHGOF mBOBPGJHGOF = new MBOBPGJHGOF(Singleton<CBKFICBBIIB>.Instance.DKIGAHEKDIH(), 2u, avgData.IHCHOJFOAAJ, (uint)iGFDKGHPMNP);
					Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.LoungeRecordLog, null, mBOBPGJHGOF);
					Singleton<CBKFICBBIIB>.Instance.NFILMEDBOAF(avgData.IHCHOJFOAAJ);
				});
			}
			else
			{
				_003C_003E4__this.IEOBONLAGDI = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(300009), needLevel);
				PDOCNHDPILG.DLPJCGHFIBL(_003C_003E4__this.IEOBONLAGDI);
			}
		}

		internal void MIODANIFHLA(Action callBack, bool skip)
		{
			int iGFDKGHPMNP = Singleton<CBKFICBBIIB>.Instance.GMKFAFLGHPB(avgData.IHCHOJFOAAJ);
			MBOBPGJHGOF mBOBPGJHGOF = new MBOBPGJHGOF(Singleton<CBKFICBBIIB>.Instance.DKIGAHEKDIH(), 2u, avgData.IHCHOJFOAAJ, (uint)iGFDKGHPMNP);
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.LoungeRecordLog, null, mBOBPGJHGOF);
			Singleton<CBKFICBBIIB>.Instance.NFILMEDBOAF(avgData.IHCHOJFOAAJ);
		}
	}

	private EOICOPLMKAL MJIOEDAMNJH;

	private EBOKHIFNPPP GBABMABCIOM;

	private string IEOBONLAGDI;

	public NPMNHFOAPPF AEAEHDGCPHH;

	public uint PGFEKLHPLBL;

	private float BKAHDCCPEHL;

	private float JIOKLLGBMKC;

	private AJKNCHEJGEA PEGHNLFOCIL;

	private string[] CCMLDGNKANK;

	private Tweener NPCHHNHDMCO;

	private Action LBMGENDDBAI;

	public int JFDBEBMJNEE;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton OJFLGPAEEIC;

	private Animator JAKKNLKBBPN;

	private Text ALECGJNLLNK;

	private Image GCLAMIDCKEG;

	private RectTransform NDKDJMEBOGA;

	private Text DCLHIBHKHKB;

	private Image HBIICEPNCLH;

	public GFButton MJGMEBDEONK => OJFLGPAEEIC;

	public void GJOMIIPCOOI(bool JMIBAFKJDJF)
	{
		HBIICEPNCLH.gameObject.SetActive(JMIBAFKJDJF);
	}

	public void DKHJHPCBNON(Action LBMGENDDBAI)
	{
		this.LBMGENDDBAI = LBMGENDDBAI;
		PGFEKLHPLBL = AEAEHDGCPHH.BJHIGAPDGBP;
		PBFHMIAFLMF dataById = LKPKEOCIFAI.KFHLCPMNANK.GetDataById(AEAEHDGCPHH.FCKECCJMLBP);
		CCMLDGNKANK = dataById.OALBLBHCHJH.Split('/');
		CriWareAudioController.BDMJNEDNEBM(CCMLDGNKANK[0], CCMLDGNKANK[1]);
		string text = CriWareAudioController.POCDNCEIBAI();
		string eMMOGKMBEIP = CCMLDGNKANK[0] + "_" + text;
		long FOKONLPKFEG = 0L;
		if (CriWareAudioController.DLGFEHLGDPI(eMMOGKMBEIP, CCMLDGNKANK[1], out FOKONLPKFEG))
		{
			BKAHDCCPEHL = 0f;
			JIOKLLGBMKC = (float)FOKONLPKFEG * 0.001f;
			LPGLMNFLDEG();
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public void HNELDMJCEGP(AHBNJLPOPOA LOFIJDPCMDE, int JFDBEBMJNEE, EOICOPLMKAL MJIOEDAMNJH)
	{
		AOLKMNBJMMD CS_0024_003C_003E8__locals18 = new AOLKMNBJMMD();
		CS_0024_003C_003E8__locals18.avgData = LOFIJDPCMDE;
		CS_0024_003C_003E8__locals18._003C_003E4__this = this;
		DCLHIBHKHKB.text = CS_0024_003C_003E8__locals18.avgData.LOFOELMBDBM.EFBNCCHMFCE;
		this.MJIOEDAMNJH = MJIOEDAMNJH;
		GCLAMIDCKEG.sprite = APCFNMEIDEM.AHPLGKIEBKA("Dorm", "Icon_DormArchivesCenter_Remember");
		if (JFDBEBMJNEE > 9)
		{
			ALECGJNLLNK.text = CS_0024_003C_003E8__locals18.avgData.LLDNGHMDOKF.ToString();
		}
		else
		{
			ALECGJNLLNK.text = $"{0}{JFDBEBMJNEE}";
		}
		if (GBABMABCIOM == null)
		{
			GBABMABCIOM = LKPKEOCIFAI.MDMCPGJELFF.GetDataById(MJIOEDAMNJH.GNJKHHNHNDO.IKFEJIEOGIP);
		}
		CS_0024_003C_003E8__locals18.needLevel = Singleton<CBKFICBBIIB>.Instance.GENBHBIHKDN(2u, CS_0024_003C_003E8__locals18.avgData.LLDNGHMDOKF);
		CS_0024_003C_003E8__locals18.avgUnLock = false;
		if (MJIOEDAMNJH.GNJKHHNHNDO.IKFEJIEOGIP >= CS_0024_003C_003E8__locals18.needLevel)
		{
			CS_0024_003C_003E8__locals18.avgUnLock = true;
			JAKKNLKBBPN.SetBool("UnLock", value: true);
			NDKDJMEBOGA.gameObject.SetActive(Singleton<CBKFICBBIIB>.Instance.HKBPGGCLPLO(MJIOEDAMNJH.OMPKIALFHKL, CS_0024_003C_003E8__locals18.avgData.IHCHOJFOAAJ));
		}
		else
		{
			JAKKNLKBBPN.SetBool("UnLock", value: false);
			NDKDJMEBOGA.gameObject.SetActive(value: false);
		}
		MHCKECCEIAH.DCCGIKDBLPO(OJFLGPAEEIC).onClick = (GameObject x) =>
		{
			if (CS_0024_003C_003E8__locals18.avgUnLock)
			{
				Singleton<CBKFICBBIIB>.Instance.CNNIKNKOHKP(1);
				KECMOMBLHJL.CJCFMJDCPML(CS_0024_003C_003E8__locals18.avgData.IHCHOJFOAAJ, (Action callBack, bool skip) =>
				{
					int iGFDKGHPMNP = Singleton<CBKFICBBIIB>.Instance.GMKFAFLGHPB(CS_0024_003C_003E8__locals18.avgData.IHCHOJFOAAJ);
					MBOBPGJHGOF mBOBPGJHGOF = new MBOBPGJHGOF(Singleton<CBKFICBBIIB>.Instance.DKIGAHEKDIH(), 2u, CS_0024_003C_003E8__locals18.avgData.IHCHOJFOAAJ, (uint)iGFDKGHPMNP);
					Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.LoungeRecordLog, null, mBOBPGJHGOF);
					Singleton<CBKFICBBIIB>.Instance.NFILMEDBOAF(CS_0024_003C_003E8__locals18.avgData.IHCHOJFOAAJ);
				});
			}
			else
			{
				CS_0024_003C_003E8__locals18._003C_003E4__this.IEOBONLAGDI = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(300009), CS_0024_003C_003E8__locals18.needLevel);
				PDOCNHDPILG.DLPJCGHFIBL(CS_0024_003C_003E8__locals18._003C_003E4__this.IEOBONLAGDI);
			}
		};
	}

	public void MHEEICBDOEE()
	{
		OMODPDLPGIE();
		KIGGLBFMIML();
		LBMGENDDBAI = null;
		if (IIOABMACGMK != null)
		{
			UnityEngine.Object.Destroy(IIOABMACGMK.gameObject);
		}
	}

	[CompilerGenerated]
	private void JCMMJKFODIL(object MDLJCPCEJCM)
	{
		if (HBIICEPNCLH == null || IIOABMACGMK == null || !IIOABMACGMK.gameObject.activeInHierarchy)
		{
			OMODPDLPGIE();
			KIGGLBFMIML();
			return;
		}
		BKAHDCCPEHL++;
		if (BKAHDCCPEHL >= JIOKLLGBMKC)
		{
			HBIICEPNCLH.fillAmount = 0f;
			OMODPDLPGIE();
			LBMGENDDBAI?.Invoke();
			LBMGENDDBAI = null;
			MBOBPGJHGOF mBOBPGJHGOF = new MBOBPGJHGOF(Singleton<CBKFICBBIIB>.Instance.DKIGAHEKDIH(), 3u, AEAEHDGCPHH.BJHIGAPDGBP, 0u);
			Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.LoungeRecordLog, null, mBOBPGJHGOF);
		}
		else
		{
			KIGGLBFMIML();
			NPCHHNHDMCO = UITweenManager.IHLDOMCGNIF(HBIICEPNCLH, BKAHDCCPEHL / JIOKLLGBMKC, (BKAHDCCPEHL + 1f) / JIOKLLGBMKC, 1f);
		}
	}

	private void LPGLMNFLDEG()
	{
		OMODPDLPGIE();
		KIGGLBFMIML();
		NPCHHNHDMCO = UITweenManager.IHLDOMCGNIF(HBIICEPNCLH, 0f, (BKAHDCCPEHL + 1f) / JIOKLLGBMKC, 1f);
		PEGHNLFOCIL = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object MDLJCPCEJCM) =>
		{
			if (HBIICEPNCLH == null || IIOABMACGMK == null || !IIOABMACGMK.gameObject.activeInHierarchy)
			{
				OMODPDLPGIE();
				KIGGLBFMIML();
			}
			else
			{
				BKAHDCCPEHL++;
				if (BKAHDCCPEHL >= JIOKLLGBMKC)
				{
					HBIICEPNCLH.fillAmount = 0f;
					OMODPDLPGIE();
					LBMGENDDBAI?.Invoke();
					LBMGENDDBAI = null;
					MBOBPGJHGOF mBOBPGJHGOF = new MBOBPGJHGOF(Singleton<CBKFICBBIIB>.Instance.DKIGAHEKDIH(), 3u, AEAEHDGCPHH.BJHIGAPDGBP, 0u);
					Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.LoungeRecordLog, null, mBOBPGJHGOF);
				}
				else
				{
					KIGGLBFMIML();
					NPCHHNHDMCO = UITweenManager.IHLDOMCGNIF(HBIICEPNCLH, BKAHDCCPEHL / JIOKLLGBMKC, (BKAHDCCPEHL + 1f) / JIOKLLGBMKC, 1f);
				}
			}
		}, null, -1);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		OJFLGPAEEIC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_DormArchivesCenterSelectItem");
		JAKKNLKBBPN = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_DormArchivesCenterSelectItem");
		ALECGJNLLNK = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Num");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		NDKDJMEBOGA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_New");
		DCLHIBHKHKB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Name");
		HBIICEPNCLH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Bar");
	}

	private void OMODPDLPGIE()
	{
		if (PEGHNLFOCIL != null)
		{
			PEGHNLFOCIL.OFCHJEBIIKP();
			PEGHNLFOCIL = null;
		}
	}

	public void FDOMLCKCNDO()
	{
		GJOMIIPCOOI(JMIBAFKJDJF: false);
		HBIICEPNCLH.fillAmount = 0f;
		OMODPDLPGIE();
		CriWareAudioController.NIFKNICFMKK();
		MBOBPGJHGOF mBOBPGJHGOF = new MBOBPGJHGOF(Singleton<CBKFICBBIIB>.Instance.DKIGAHEKDIH(), 3u, AEAEHDGCPHH.BJHIGAPDGBP, 0u);
		Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.LoungeRecordLog, null, mBOBPGJHGOF);
	}

	public void PNCEMLBJKCN(MLIJHIJMPPP FBOPMLIMLFL, EOICOPLMKAL MJIOEDAMNJH)
	{
		FJNFAIPAKOC CS_0024_003C_003E8__locals14 = new FJNFAIPAKOC();
		CS_0024_003C_003E8__locals14.diaryData = FBOPMLIMLFL;
		CS_0024_003C_003E8__locals14._003C_003E4__this = this;
		this.MJIOEDAMNJH = MJIOEDAMNJH;
		DCLHIBHKHKB.text = JPKBLHJDOAI.MEKONCAOKFG(CS_0024_003C_003E8__locals14.diaryData.FGEANDDHBBM);
		GCLAMIDCKEG.sprite = APCFNMEIDEM.AHPLGKIEBKA("Dorm", "Icon_DormArchivesCenter_Story");
		if (CS_0024_003C_003E8__locals14.diaryData.IHLBHNFAMGG > 9)
		{
			ALECGJNLLNK.text = CS_0024_003C_003E8__locals14.diaryData.IHLBHNFAMGG.ToString();
		}
		else
		{
			ALECGJNLLNK.text = $"{0}{CS_0024_003C_003E8__locals14.diaryData.IHLBHNFAMGG}";
		}
		uint num = Singleton<CBKFICBBIIB>.Instance.GENBHBIHKDN(1u, CS_0024_003C_003E8__locals14.diaryData.IHLBHNFAMGG);
		IEOBONLAGDI = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(300009), num);
		GBABMABCIOM = LKPKEOCIFAI.MDMCPGJELFF.GetDataById(MJIOEDAMNJH.GNJKHHNHNDO.IKFEJIEOGIP);
		CS_0024_003C_003E8__locals14.diaryUnLock = MJIOEDAMNJH.GNJKHHNHNDO.IKFEJIEOGIP >= num;
		if (CS_0024_003C_003E8__locals14.diaryUnLock)
		{
			JAKKNLKBBPN.SetBool("UnLock", value: true);
			NDKDJMEBOGA.gameObject.SetActive(Singleton<CBKFICBBIIB>.Instance.HKBPGGCLPLO(MJIOEDAMNJH.OMPKIALFHKL, CS_0024_003C_003E8__locals14.diaryData.IHCHOJFOAAJ));
		}
		else
		{
			JAKKNLKBBPN.SetBool("UnLock", value: false);
			NDKDJMEBOGA.gameObject.SetActive(value: false);
		}
		MHCKECCEIAH.DCCGIKDBLPO(OJFLGPAEEIC).onClick = (GameObject x) =>
		{
			if (CS_0024_003C_003E8__locals14.diaryUnLock)
			{
				Singleton<CBKFICBBIIB>.Instance.CNNIKNKOHKP(0);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIDormChrRecordDialog, CS_0024_003C_003E8__locals14.diaryData);
				MBOBPGJHGOF mBOBPGJHGOF = new MBOBPGJHGOF(Singleton<CBKFICBBIIB>.Instance.DKIGAHEKDIH(), 1u, CS_0024_003C_003E8__locals14.diaryData.IHCHOJFOAAJ, 0u);
				Singleton<MessageSystemEx>.Instance.SendMessage(LPHEALCCDFF.LoungeRecordLog, null, mBOBPGJHGOF);
			}
			else
			{
				PDOCNHDPILG.DLPJCGHFIBL(CS_0024_003C_003E8__locals14._003C_003E4__this.IEOBONLAGDI);
			}
		};
	}

	public void ABJKMMNKIAB(uint IMBDBDFDNLH)
	{
		HBIICEPNCLH.fillAmount = IMBDBDFDNLH;
	}

	public void KHEIKIFJDMF(bool JMIBAFKJDJF)
	{
		NDKDJMEBOGA.gameObject.SetActive(JMIBAFKJDJF);
	}

	public NPLIGHAEAFB(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void ANICMDGGFIC(NPMNHFOAPPF AEAEHDGCPHH, int JFDBEBMJNEE, EOICOPLMKAL MJIOEDAMNJH)
	{
		this.MJIOEDAMNJH = MJIOEDAMNJH;
		this.AEAEHDGCPHH = AEAEHDGCPHH;
		this.JFDBEBMJNEE = JFDBEBMJNEE;
		DCLHIBHKHKB.text = AEAEHDGCPHH.HCOFMKGEPLK.EFBNCCHMFCE;
		GCLAMIDCKEG.sprite = APCFNMEIDEM.AHPLGKIEBKA("Dorm", "Icon_DormArchivesCenter_Audio");
		if (JFDBEBMJNEE > 9)
		{
			ALECGJNLLNK.text = string.Concat(JFDBEBMJNEE);
		}
		else
		{
			ALECGJNLLNK.text = $"{0}{JFDBEBMJNEE}";
		}
		if (GBABMABCIOM == null)
		{
			GBABMABCIOM = LKPKEOCIFAI.MDMCPGJELFF.GetDataById(MJIOEDAMNJH.GNJKHHNHNDO.IKFEJIEOGIP);
		}
		uint num = Singleton<CBKFICBBIIB>.Instance.GENBHBIHKDN(3u, AEAEHDGCPHH.CFOCGEJILOI);
		if (GBABMABCIOM.CFOCGEJILOI == 0 || MJIOEDAMNJH.GNJKHHNHNDO.IKFEJIEOGIP >= num)
		{
			JAKKNLKBBPN.SetBool("UnLock", value: true);
			NDKDJMEBOGA.gameObject.SetActive(Singleton<CBKFICBBIIB>.Instance.HKBPGGCLPLO(MJIOEDAMNJH.OMPKIALFHKL, AEAEHDGCPHH.IHCHOJFOAAJ));
		}
		else
		{
			JAKKNLKBBPN.SetBool("UnLock", value: false);
			NDKDJMEBOGA.gameObject.SetActive(value: false);
		}
	}

	public void KIGGLBFMIML()
	{
		if (NPCHHNHDMCO != null)
		{
			UITweenManager.KIGGLBFMIML(NPCHHNHDMCO);
			NPCHHNHDMCO = null;
		}
	}
}
