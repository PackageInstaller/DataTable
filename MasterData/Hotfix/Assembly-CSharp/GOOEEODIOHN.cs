using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GOOEEODIOHN : GBLPLBHLLMP
{
	[CompilerGenerated]
	private sealed class LIODAHJGEII
	{
		public DNJBEJGCEKM message;

		public LIODAHJGEII()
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

		internal void EGKPKFLBMBA(object obj)
		{
			PDOCNHDPILG.DBMKKEFBMDF((string)message.PGLIFEADPLM);
		}
	}

	private Action BJMEJDHMALC;

	private DateTime FFMNOMPHCIB;

	private int AKIAOKHAPHL;

	private GFBBFMPFIAP CDMAKNJFINA = GFBBFMPFIAP.TaskDaily;

	private List<LHHIEGEICOE> PBMMNPPHNIE;

	private List<KKDKOCEFJLE> IDPAPGIIBKP = new List<KKDKOCEFJLE>();

	private long DFBNGFMIFPP;

	private bool IIKNHBLHEKC;

	private OHIOJGDIDFF DKEEDELPMHI;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private Text KMMHBHLNEAB;

	private Text IDICBAKOKHA;

	private Image PEADFCKGJJF;

	private GFButton KMKGNDAEPLG;

	private ScrollListChild IOBAHEKAEGC;

	private Text IDNGDMEPEKD;

	private ScrollListChild IJOFGJPDIHM;

	private SuperGridScrollerController OJHHCMKPCDH;

	private RectTransform HBPJGBEGOLG;

	private Animator KNLOEPNJDIK;

	private RectTransform HFGHFMJGDEH;

	private AutoScrollFade LGLPHJJJALJ;

	private Text CGPMPDKEJLD;

	private Button LBGNJFCMKIK;

	private GFPSNavigableGrid NGGKNLHLKEK;

	[CompilerGenerated]
	private void DKMNDCCCODK()
	{
		//IL_0001: Invalid comparison between Unknown and I4
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		if ((int)/*Error near IL_0003: Stack underflow*/ > 3)
		{
			if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/)
			{
				_ = /*Error near IL_0006: Stack underflow*// /*Error near IL_0006: Stack underflow*/;
				/*Error near IL_0006: Unknown opcode: 0xF3*/;
			}
			/*Error near IL_003e: Read out of bounds.*/;
		}
		if (/*Error near IL_0037: Stack underflow*/ > /*Error near IL_0037: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0037: Unknown opcode: 0xB2*/;
	}

	private void DBCPBBIGMJE()
	{
		HFGHFMJGDEH.anchoredPosition = new Vector2(HFGHFMJGDEH.anchoredPosition.x, 0f);
	}

	private void JANJCJEIHJC(int JFDBEBMJNEE)
	{
		NGGKNLHLKEK?.DKLIENKLLPF();
		if (IDPAPGIIBKP.get_Item(AKIAOKHAPHL) != null)
		{
			IDPAPGIIBKP.get_Item(AKIAOKHAPHL).IGHBHNGFACP();
		}
		if (IDPAPGIIBKP.get_Item(JFDBEBMJNEE) != null)
		{
			IDPAPGIIBKP.get_Item(JFDBEBMJNEE).MLOGMAKDOEA();
		}
		AKIAOKHAPHL = JFDBEBMJNEE;
		CDMAKNJFINA = CBLGHACLOKH.PDLHKCHCCJC.get_Item(JFDBEBMJNEE);
		OOBMAFNFHCM(DBBDAAEOGJN: false);
	}

	[CompilerGenerated]
	private void OCMLKNIKHLP()
	{
		//IL_0001: Invalid comparison between Unknown and I4
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		if ((int)/*Error near IL_0003: Stack underflow*/ > 3)
		{
			if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/)
			{
				_ = /*Error near IL_0006: Stack underflow*// /*Error near IL_0006: Stack underflow*/;
				/*Error near IL_0006: Unknown opcode: 0xF3*/;
			}
			/*Error near IL_003e: Read out of bounds.*/;
		}
		if (/*Error near IL_0037: Stack underflow*/ > /*Error near IL_0037: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0037: Unknown opcode: 0xB2*/;
	}

	private void MNJHCKJCNPJ()
	{
		Dictionary<JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP, List<LHHIEGEICOE>> dictionary = Singleton<AFAFONNFOPA>.Instance.FJOGCONCJJI();
		bool active = false;
		foreach (KeyValuePair<JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP, List<LHHIEGEICOE>> item in dictionary)
		{
			if (item.Value.Count > 0)
			{
				active = true;
				break;
			}
		}
		LBGNJFCMKIK.gameObject.SetActive(active);
	}

	[CompilerGenerated]
	private void OINNOHFCMOD()
	{
		DKEEDELPMHI?.NDGGLFMDHID(710018);
	}

	private void BCACMACNEJC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		OOBMAFNFHCM(DBBDAAEOGJN: true);
	}

	public void CIEBPENFJHC()
	{
		if (IIKNHBLHEKC)
		{
			KNLOEPNJDIK.Rebind();
			KNLOEPNJDIK.SetTrigger("FadeIn");
			if (DKEEDELPMHI != null)
			{
				DKEEDELPMHI.CIEBPENFJHC();
			}
			IIKNHBLHEKC = false;
		}
	}

	private void JMLFFBGKAGN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		FFMNOMPHCIB = (DateTime)DKMPBDOFJNA.PGLIFEADPLM;
	}

	private void BKLNOBHICGJ()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1192u, JMLFFBGKAGN);
		Singleton<MessageSystemEx>.Instance.AddListener(1193u, BJHIDBPMKBN);
		Singleton<MessageSystemEx>.Instance.AddListener(1182u, BCACMACNEJC);
		Singleton<MessageSystemEx>.Instance.AddListener(1154u, HJPKHBGFKMA);
		Singleton<MessageSystemEx>.Instance.AddListener(1159u, BCACMACNEJC);
		Singleton<MessageSystemEx>.Instance.AddListener(1158u, FGEAOMPFKLD);
		Singleton<MessageSystemEx>.Instance.AddListener(1185u, FGEAOMPFKLD);
		Singleton<MessageSystemEx>.Instance.AddListener(1175u, FPFFJENAFKN);
		Singleton<MessageSystemEx>.Instance.AddListener(1153u, HJPKHBGFKMA);
	}

	private void FPFFJENAFKN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		MJDNIDLGHAD();
		OJHHCMKPCDH.GDHKJHHKLAN((int)DKMPBDOFJNA.PGLIFEADPLM);
	}

	public void AKPGFBCHOBE()
	{
		KNLOEPNJDIK.Rebind();
		KNLOEPNJDIK.SetTrigger("FadeOut");
	}

	public void LKOLLIOIEBI()
	{
		if (!HNPDKPBBNJF.HKAJBNMPFNJ(IDNGDMEPEKD))
		{
			string text = Singleton<AFAFONNFOPA>.Instance.KEFIPOBKKBI();
			IDNGDMEPEKD.text = text;
		}
	}

	private void AGGDMCPAPCB()
	{
		/*Error: ldloca 172 (out-of-bounds)*/;
		/*Error near IL_0002: Unknown opcode: 0xFC*/;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KMMHBHLNEAB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_lv");
		IDICBAKOKHA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_exp");
		PEADFCKGJJF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_expBar");
		KMKGNDAEPLG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_addExp");
		IOBAHEKAEGC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mTrans_leftTab");
		IDNGDMEPEKD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_countDown");
		IJOFGJPDIHM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mTrans_MissionList");
		OJHHCMKPCDH = EBPOFLJGDIC.GMBACJEEACH<SuperGridScrollerController>("mVirtualListEx");
		HBPJGBEGOLG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TopTip");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		HFGHFMJGDEH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Content");
		LGLPHJJJALJ = EBPOFLJGDIC.GMBACJEEACH<AutoScrollFade>("mMonoScrollerFadeManager_Content");
		CGPMPDKEJLD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_expFull");
		LBGNJFCMKIK = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtnReceiveAll");
		NGGKNLHLKEK = EBPOFLJGDIC.GMBACJEEACH<GFPSNavigableGrid>("mNav_Content");
	}

	private void FGEAOMPFKLD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		FJCKNDEFDKB(OFMJFDHMOBG: true);
	}

	public void EEJMJGMPEBJ(Action EKKHGACDHMG)
	{
		BJMEJDHMALC = EKKHGACDHMG;
	}

	private void MODICEEOPPK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1192u, JMLFFBGKAGN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1193u, BJHIDBPMKBN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1182u, BCACMACNEJC);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1154u, HJPKHBGFKMA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1159u, BCACMACNEJC);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1158u, FGEAOMPFKLD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1185u, FGEAOMPFKLD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1175u, FPFFJENAFKN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1153u, HJPKHBGFKMA);
	}

	private void BJHIDBPMKBN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		OOBMAFNFHCM(DBBDAAEOGJN: false);
	}

	private void COACCANNEIF(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIBattlePassBoughtDialogV3);
	}

	[CompilerGenerated]
	private void NLNAJAICMGD()
	{
		DKEEDELPMHI?.NDGGLFMDHID(710014);
	}

	private void CJIEMCMEEHD(LHHIEGEICOE DMLAAAJAFLL, int MHKAFCPGLBK)
	{
		AGGDMCPAPCB();
	}

	public void FJCKNDEFDKB(bool OFMJFDHMOBG)
	{
		if (IIKNHBLHEKC)
		{
			KNLOEPNJDIK.SetTrigger("FadeIn");
		}
		IIKNHBLHEKC = false;
		IDICBAKOKHA.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		MKMCNLGKGJO mKMCNLGKGJO = Singleton<KILGDGPEMBF>.Instance.AHJKCLKLJCJ(EAOCDGOHLLM.PlanFunctionBattlepass);
		DFBNGFMIFPP = mKMCNLGKGJO.ONICPOLHFEP;
		uint num = Singleton<AFAFONNFOPA>.Instance.KLKFILKBPDC;
		DFBNGFMIFPP = mKMCNLGKGJO.ONICPOLHFEP;
		AMONOMMLEJI dataById = LKPKEOCIFAI.GNFDBMFHKGC.GetDataById(num);
		if (dataById == null)
		{
			return;
		}
		if (OFMJFDHMOBG)
		{
			float dIDBIBDEBCA = (float)Singleton<AFAFONNFOPA>.Instance.NAOHOCOFNIP * 1f / (float)dataById.POHKEEJENDH;
			float jGPBHDEDCMG = (float)Singleton<AFAFONNFOPA>.Instance.BBMHAJNMJMA * 1f / (float)dataById.POHKEEJENDH;
			int num2 = Singleton<AFAFONNFOPA>.Instance.LLFCBMABAKH;
			int cLIGHINIIHA = Singleton<AFAFONNFOPA>.Instance.IAJPMJFHICB;
			if (num2 == Singleton<AFAFONNFOPA>.Instance.MBIOLPEPLBM.BNMOFKOHMOO)
			{
				IDICBAKOKHA.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
				PEADFCKGJJF.fillAmount = 1f;
			}
			else if (Singleton<AFAFONNFOPA>.Instance.IAJPMJFHICB > 0)
			{
				FLDPHCBCHLC.PJHILEPPGNO(PEADFCKGJJF, num2, cLIGHINIIHA, (int)Singleton<AFAFONNFOPA>.Instance.NAOHOCOFNIP, (int)Singleton<AFAFONNFOPA>.Instance.BBMHAJNMJMA, (int)dataById.POHKEEJENDH, KMMHBHLNEAB, IDICBAKOKHA, 1, dIDBIBDEBCA, jGPBHDEDCMG, HOMJKCMHFCE.OEFJKLGKDEC(192088) + "{0:D2}", () =>
				{
					//IL_0001: Invalid comparison between Unknown and I4
					//IL_0005: Unknown result type (might be due to invalid IL or missing references)
					if ((int)/*Error near IL_0003: Stack underflow*/ <= 3)
					{
						if (/*Error near IL_0037: Stack underflow*/ > /*Error near IL_0037: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						/*Error near IL_0037: Unknown opcode: 0xB2*/;
					}
					if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/)
					{
						_ = /*Error near IL_0006: Stack underflow*// /*Error near IL_0006: Stack underflow*/;
						/*Error near IL_0006: Unknown opcode: 0xF3*/;
					}
					/*Error near IL_003e: Read out of bounds.*/;
				});
			}
			else
			{
				FLDPHCBCHLC.PJHILEPPGNO(PEADFCKGJJF, num2, cLIGHINIIHA, (int)Singleton<AFAFONNFOPA>.Instance.NAOHOCOFNIP, (int)Singleton<AFAFONNFOPA>.Instance.BBMHAJNMJMA, (int)dataById.POHKEEJENDH, KMMHBHLNEAB, IDICBAKOKHA, 1, dIDBIBDEBCA, jGPBHDEDCMG, HOMJKCMHFCE.OEFJKLGKDEC(192088), () =>
				{
					//IL_0001: Invalid comparison between Unknown and I4
					//IL_0005: Unknown result type (might be due to invalid IL or missing references)
					if ((int)/*Error near IL_0003: Stack underflow*/ <= 3)
					{
						if (/*Error near IL_0037: Stack underflow*/ > /*Error near IL_0037: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						/*Error near IL_0037: Unknown opcode: 0xB2*/;
					}
					if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/)
					{
						_ = /*Error near IL_0006: Stack underflow*// /*Error near IL_0006: Stack underflow*/;
						/*Error near IL_0006: Unknown opcode: 0xF3*/;
					}
					/*Error near IL_003e: Read out of bounds.*/;
				});
			}
		}
		else
		{
			if (Singleton<AFAFONNFOPA>.Instance.IAJPMJFHICB > 0)
			{
				KMMHBHLNEAB.text = HOMJKCMHFCE.OEFJKLGKDEC(192088) + $"{Singleton<AFAFONNFOPA>.Instance.IAJPMJFHICB:D2}";
			}
			else
			{
				KMMHBHLNEAB.text = HOMJKCMHFCE.OEFJKLGKDEC(192088) + Singleton<AFAFONNFOPA>.Instance.IAJPMJFHICB;
			}
			string text = "<color=#F0AF14>" + Singleton<AFAFONNFOPA>.Instance.BBMHAJNMJMA + "</color>/" + Singleton<AFAFONNFOPA>.Instance.MBIOLPEPLBM.POHKEEJENDH;
			IDICBAKOKHA.text = text;
			PEADFCKGJJF.fillAmount = (float)Singleton<AFAFONNFOPA>.Instance.BBMHAJNMJMA * 1f / (float)dataById.POHKEEJENDH;
		}
		if (Singleton<AFAFONNFOPA>.Instance.IAJPMJFHICB == Singleton<AFAFONNFOPA>.Instance.MBIOLPEPLBM.BNMOFKOHMOO)
		{
			CGPMPDKEJLD.text = HOMJKCMHFCE.OEFJKLGKDEC(192097);
			IDICBAKOKHA.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			PEADFCKGJJF.fillAmount = 1f;
		}
		else
		{
			CGPMPDKEJLD.text = HOMJKCMHFCE.OEFJKLGKDEC(192087);
		}
		PBMMNPPHNIE = Singleton<AFAFONNFOPA>.Instance.GGNKEKKJFPH(CDMAKNJFINA);
		for (int num3 = 0; num3 < CBLGHACLOKH.PDLHKCHCCJC.Count; num3++)
		{
			if (num3 >= IDPAPGIIBKP.Count)
			{
				KKDKOCEFJLE item = new KKDKOCEFJLE(IOBAHEKAEGC.GHHMGPGKEBD());
				IDPAPGIIBKP.Add(item);
			}
			MBNLPMOOFNJ dataById2 = LKPKEOCIFAI.BDHFMLHIPKA.GetDataById((uint)CBLGHACLOKH.PDLHKCHCCJC.get_Item(num3));
			IDPAPGIIBKP.get_Item(num3).POKBGJFONGD(dataById2, num3, (int JFDBEBMJNEE) =>
			{
				JANJCJEIHJC(JFDBEBMJNEE);
			});
			uint bIHGBDDFFIH = IDPAPGIIBKP.get_Item(num3).EPONAAMJCHJ();
			bool kGLHBNLBMMA = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(bIHGBDDFFIH) && Singleton<AFAFONNFOPA>.Instance.EIFJHKHAKLF(IDPAPGIIBKP.get_Item(num3).EHDNNEELLOF());
			IDPAPGIIBKP.get_Item(num3).OHCIPMJEGKO(kGLHBNLBMMA);
		}
		JANJCJEIHJC(AKIAOKHAPHL);
		MNJHCKJCNPJ();
	}

	[CompilerGenerated]
	private void LGCDGGEKBPD(object BPNAMLNEDMJ)
	{
		if (!(OJHHCMKPCDH.NGKDJOAJPGD == null) && !(OJHHCMKPCDH.CMDGJDNFBFF() == null) && !(OJHHCMKPCDH.CMDGJDNFBFF().DCMALHLEMIC() == null))
		{
			OJHHCMKPCDH.NDHGHLJMJKB = PBMMNPPHNIE.Count;
			OJHHCMKPCDH.OOBMAFNFHCM();
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void LBGLDLLKOME(GameObject PJIBLJBPEAO)
	{
		Singleton<AFAFONNFOPA>.Instance.IEFFJBFOMHA();
	}

	public void OOBMAFNFHCM(bool DBBDAAEOGJN)
	{
		if (!DBBDAAEOGJN)
		{
			LGLPHJJJALJ.enabled = false;
			LGLPHJJJALJ.enabled = true;
			KNLOEPNJDIK.SetTrigger("Tab_FadeIn");
		}
		_ = FFMNOMPHCIB;
		PBMMNPPHNIE = Singleton<AFAFONNFOPA>.Instance.GGNKEKKJFPH(CDMAKNJFINA);
		MJDNIDLGHAD();
		HBPJGBEGOLG.gameObject.JMHGAPHAOEO(AKIAOKHAPHL + 1 == 2);
		Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object BPNAMLNEDMJ) =>
		{
			if (!(OJHHCMKPCDH.NGKDJOAJPGD == null) && !(OJHHCMKPCDH.CMDGJDNFBFF() == null) && !(OJHHCMKPCDH.CMDGJDNFBFF().DCMALHLEMIC() == null))
			{
				OJHHCMKPCDH.NDHGHLJMJKB = PBMMNPPHNIE.Count;
				OJHHCMKPCDH.OOBMAFNFHCM();
			}
		});
		MNJHCKJCNPJ();
	}

	private void GIPAKMKPCCA()
	{
		DBCPBBIGMJE();
	}

	public GOOEEODIOHN(Transform IIHMKDNGOAA, OHIOJGDIDFF AMNNMMFNHCM)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		DKEEDELPMHI = AMNNMMFNHCM;
		FFMNOMPHCIB = Singleton<AFAFONNFOPA>.Instance.GMOJLPKNMAG();
		MHCKECCEIAH.DCCGIKDBLPO(KMKGNDAEPLG).onClick = COACCANNEIF;
		MHCKECCEIAH.DCCGIKDBLPO(LBGNJFCMKIK).onClick = LBGLDLLKOME;
		OJHHCMKPCDH.PLPAJEHLGFB = LHHHPBKIBJF;
		OJHHCMKPCDH.FNDPOPNPFMI = GKLOCCJHCMN;
		BKLNOBHICGJ();
		if (LBGNJFCMKIK != null)
		{
			Transform transform = LBGNJFCMKIK.transform.Find("BtnKey_PS");
			if (transform != null)
			{
				EBPOFLJGDIC.PCADGMCDCHB(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Square, LBGNJFCMKIK, transform.GetComponent<RectTransform>());
			}
		}
		if (NGGKNLHLKEK != null)
		{
			EBPOFLJGDIC.BBHACHIMJDN(NGGKNLHLKEK.transform, () =>
			{
				DKEEDELPMHI?.NDGGLFMDHID(710014);
			});
			EBPOFLJGDIC.LPFGCBMGACF(NGGKNLHLKEK.transform, () =>
			{
				DKEEDELPMHI?.NDGGLFMDHID(710018);
			});
		}
	}

	private void LHHHPBKIBJF(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		LHHIEGEICOE jPJGJLAFKGL = PBMMNPPHNIE.get_Item(JFDBEBMJNEE);
		(OIAPNLFMIFI.DMLAAAJAFLL as ACEKAMFCEML).PKBKGFGNFBL(jPJGJLAFKGL, JFDBEBMJNEE + 1, CJIEMCMEEHD, GIPAKMKPCCA, FFMNOMPHCIB);
	}

	public void CCCEDIBMMAM()
	{
		KNLOEPNJDIK.Rebind();
		KNLOEPNJDIK.SetTrigger("FadeIn");
	}

	private void MJDNIDLGHAD()
	{
		for (int i = 0; i < IDPAPGIIBKP.Count; i++)
		{
			KKDKOCEFJLE kKDKOCEFJLE = IDPAPGIIBKP.get_Item(i);
			uint bIHGBDDFFIH = kKDKOCEFJLE.EPONAAMJCHJ();
			bool kGLHBNLBMMA = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(bIHGBDDFFIH) && Singleton<AFAFONNFOPA>.Instance.EIFJHKHAKLF(kKDKOCEFJLE.EHDNNEELLOF());
			kKDKOCEFJLE.OHCIPMJEGKO(kGLHBNLBMMA);
		}
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/BattlePass");
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/BattlePass/Task");
		BJMEJDHMALC?.Invoke();
	}

	public void MHEEICBDOEE()
	{
		MODICEEOPPK();
	}

	private void GKLOCCJHCMN(LoopGridViewItem OIAPNLFMIFI)
	{
		ACEKAMFCEML iMBDBDFDNLH = new ACEKAMFCEML(OIAPNLFMIFI.transform, this);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	[CompilerGenerated]
	private void HFPCKAGNOMB(int JFDBEBMJNEE)
	{
		JANJCJEIHJC(JFDBEBMJNEE);
	}

	private void HJPKHBGFKMA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		LIODAHJGEII CS_0024_003C_003E8__locals4 = new LIODAHJGEII();
		CS_0024_003C_003E8__locals4.message = DKMPBDOFJNA;
		OOBMAFNFHCM(DBBDAAEOGJN: true);
		if (CS_0024_003C_003E8__locals4.message != null && CS_0024_003C_003E8__locals4.message.PGLIFEADPLM != null)
		{
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.1f, (object obj) =>
			{
				PDOCNHDPILG.DBMKKEFBMDF((string)CS_0024_003C_003E8__locals4.message.PGLIFEADPLM);
			});
		}
	}

	public void FOEAPGNGJAG()
	{
		KNLOEPNJDIK.Rebind();
		KNLOEPNJDIK.SetTrigger("FadeOut");
		if (DKEEDELPMHI != null)
		{
			DKEEDELPMHI.FOEAPGNGJAG();
		}
		IIKNHBLHEKC = true;
	}
}
