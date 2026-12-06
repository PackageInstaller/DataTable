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

public class ACIIBLPPBCE : GBLPLBHLLMP
{
	[CompilerGenerated]
	private sealed class IPHEOCCFMAJ
	{
		public DNJBEJGCEKM message;

		internal void EGKPKFLBMBA(object obj)
		{
			PDOCNHDPILG.DBMKKEFBMDF((string)message.PGLIFEADPLM);
		}

		public IPHEOCCFMAJ()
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

	private Action BJMEJDHMALC;

	private DateTime FFMNOMPHCIB;

	private int AKIAOKHAPHL;

	private GFBBFMPFIAP CDMAKNJFINA = GFBBFMPFIAP.TaskDaily;

	private List<HAJINIBNOLG> PBMMNPPHNIE;

	private List<KKDKOCEFJLE> IDPAPGIIBKP = new List<KKDKOCEFJLE>();

	private long DFBNGFMIFPP;

	private bool IIKNHBLHEKC;

	private OJMNBGBFBMC DKEEDELPMHI;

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
	}

	private void JANJCJEIHJC(int JFDBEBMJNEE)
	{
		if (IDPAPGIIBKP.get_Item(AKIAOKHAPHL) != null)
		{
			IDPAPGIIBKP.get_Item(AKIAOKHAPHL).IGHBHNGFACP();
		}
		if (IDPAPGIIBKP.get_Item(JFDBEBMJNEE) != null)
		{
			IDPAPGIIBKP.get_Item(JFDBEBMJNEE).MLOGMAKDOEA();
		}
		AKIAOKHAPHL = JFDBEBMJNEE;
		CDMAKNJFINA = POPBKJOCPNH.PDLHKCHCCJC.get_Item(JFDBEBMJNEE);
		OOBMAFNFHCM(DBBDAAEOGJN: false);
	}

	public void MHEEICBDOEE()
	{
		MODICEEOPPK();
	}

	public void FJCKNDEFDKB(bool OFMJFDHMOBG)
	{
		if (IIKNHBLHEKC)
		{
			KNLOEPNJDIK.SetTrigger("FadeIn");
		}
		IIKNHBLHEKC = false;
		IDICBAKOKHA.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		MKMCNLGKGJO mKMCNLGKGJO = Singleton<KILGDGPEMBF>.Instance.AHJKCLKLJCJ(EAOCDGOHLLM.PlanFunctionBattlepass1);
		DFBNGFMIFPP = mKMCNLGKGJO.ONICPOLHFEP;
		uint num = Singleton<OPGCIHCJCFK>.Instance.KLKFILKBPDC;
		DFBNGFMIFPP = mKMCNLGKGJO.ONICPOLHFEP;
		AMONOMMLEJI dataById = LKPKEOCIFAI.GNFDBMFHKGC.GetDataById(num);
		if (dataById == null)
		{
			return;
		}
		if (OFMJFDHMOBG)
		{
			float dIDBIBDEBCA = (float)Singleton<OPGCIHCJCFK>.Instance.NAOHOCOFNIP * 1f / (float)dataById.POHKEEJENDH;
			float jGPBHDEDCMG = (float)Singleton<OPGCIHCJCFK>.Instance.BBMHAJNMJMA * 1f / (float)dataById.POHKEEJENDH;
			int num2 = Singleton<OPGCIHCJCFK>.Instance.LLFCBMABAKH;
			int cLIGHINIIHA = Singleton<OPGCIHCJCFK>.Instance.IAJPMJFHICB;
			if (num2 == Singleton<OPGCIHCJCFK>.Instance.MBIOLPEPLBM.BNMOFKOHMOO)
			{
				IDICBAKOKHA.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
				PEADFCKGJJF.fillAmount = 1f;
			}
			else if (Singleton<OPGCIHCJCFK>.Instance.IAJPMJFHICB > 0)
			{
				FLDPHCBCHLC.PJHILEPPGNO(PEADFCKGJJF, num2, cLIGHINIIHA, (int)Singleton<OPGCIHCJCFK>.Instance.NAOHOCOFNIP, (int)Singleton<OPGCIHCJCFK>.Instance.BBMHAJNMJMA, (int)dataById.POHKEEJENDH, KMMHBHLNEAB, IDICBAKOKHA, 1, dIDBIBDEBCA, jGPBHDEDCMG, HOMJKCMHFCE.OEFJKLGKDEC(192088) + "{0:D2}", () =>
				{
					//IL_0010: Unknown result type (might be due to invalid IL or missing references)
					if ((nuint)3u == 0)
					{
						if ((int)/*Error near IL_0009: Stack underflow*/ == 0)
						{
							/*Error: Invalid branch target*/;
						}
						if (/*Error near IL_000e: Stack underflow*/ <= /*Error near IL_000e: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						if (/*Error near IL_0010: Stack underflow*/ > /*Error near IL_0010: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						_ = /*Error near IL_0011: Stack underflow*/% /*Error near IL_0011: Stack underflow*/;
						/*Error near IL_0011: ldarg 2 (out-of-bounds)*/;
						/*Error near IL_0012: Unknown opcode: 0xF6*/;
					}
					/*Error near IL_0036: Invalid branch target*/;
				});
			}
			else
			{
				FLDPHCBCHLC.PJHILEPPGNO(PEADFCKGJJF, num2, cLIGHINIIHA, (int)Singleton<OPGCIHCJCFK>.Instance.NAOHOCOFNIP, (int)Singleton<OPGCIHCJCFK>.Instance.BBMHAJNMJMA, (int)dataById.POHKEEJENDH, KMMHBHLNEAB, IDICBAKOKHA, 1, dIDBIBDEBCA, jGPBHDEDCMG, HOMJKCMHFCE.OEFJKLGKDEC(192088), () =>
				{
					//IL_0010: Unknown result type (might be due to invalid IL or missing references)
					if ((nuint)3u == 0)
					{
						if ((int)/*Error near IL_0009: Stack underflow*/ == 0)
						{
							/*Error: Invalid branch target*/;
						}
						if (/*Error near IL_000e: Stack underflow*/ <= /*Error near IL_000e: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						if (/*Error near IL_0010: Stack underflow*/ > /*Error near IL_0010: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						_ = /*Error near IL_0011: Stack underflow*/% /*Error near IL_0011: Stack underflow*/;
						/*Error near IL_0011: ldarg 2 (out-of-bounds)*/;
						/*Error near IL_0012: Unknown opcode: 0xF6*/;
					}
					/*Error near IL_0036: Invalid branch target*/;
				});
			}
		}
		else
		{
			if (Singleton<OPGCIHCJCFK>.Instance.IAJPMJFHICB > 0)
			{
				KMMHBHLNEAB.text = HOMJKCMHFCE.OEFJKLGKDEC(192088) + $"{Singleton<OPGCIHCJCFK>.Instance.IAJPMJFHICB:D2}";
			}
			else
			{
				KMMHBHLNEAB.text = HOMJKCMHFCE.OEFJKLGKDEC(192088) + Singleton<OPGCIHCJCFK>.Instance.IAJPMJFHICB;
			}
			string text = "<color=#F0AF14>" + Singleton<OPGCIHCJCFK>.Instance.BBMHAJNMJMA + "</color>/" + Singleton<OPGCIHCJCFK>.Instance.MBIOLPEPLBM.POHKEEJENDH;
			IDICBAKOKHA.text = text;
			PEADFCKGJJF.fillAmount = (float)Singleton<OPGCIHCJCFK>.Instance.BBMHAJNMJMA * 1f / (float)dataById.POHKEEJENDH;
		}
		if (Singleton<OPGCIHCJCFK>.Instance.IAJPMJFHICB == Singleton<OPGCIHCJCFK>.Instance.MBIOLPEPLBM.BNMOFKOHMOO)
		{
			CGPMPDKEJLD.text = HOMJKCMHFCE.OEFJKLGKDEC(192097);
			IDICBAKOKHA.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			PEADFCKGJJF.fillAmount = 1f;
		}
		else
		{
			CGPMPDKEJLD.text = HOMJKCMHFCE.OEFJKLGKDEC(192087);
		}
		PBMMNPPHNIE = Singleton<OPGCIHCJCFK>.Instance.GGNKEKKJFPH(CDMAKNJFINA);
		for (int num3 = 0; num3 < POPBKJOCPNH.PDLHKCHCCJC.Count; num3++)
		{
			if (num3 >= IDPAPGIIBKP.Count)
			{
				KKDKOCEFJLE item = new KKDKOCEFJLE(IOBAHEKAEGC.GHHMGPGKEBD());
				IDPAPGIIBKP.Add(item);
			}
			MBNLPMOOFNJ dataById2 = LKPKEOCIFAI.BDHFMLHIPKA.GetDataById((uint)POPBKJOCPNH.PDLHKCHCCJC.get_Item(num3));
			IDPAPGIIBKP.get_Item(num3).POKBGJFONGD(dataById2, num3, (int JFDBEBMJNEE) =>
			{
				JANJCJEIHJC(JFDBEBMJNEE);
			});
			uint bIHGBDDFFIH = IDPAPGIIBKP.get_Item(num3).EPONAAMJCHJ();
			bool kGLHBNLBMMA = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(bIHGBDDFFIH) && Singleton<OPGCIHCJCFK>.Instance.EIFJHKHAKLF(IDPAPGIIBKP.get_Item(num3).EHDNNEELLOF());
			IDPAPGIIBKP.get_Item(num3).OHCIPMJEGKO(kGLHBNLBMMA);
		}
		JANJCJEIHJC(AKIAOKHAPHL);
		MNJHCKJCNPJ();
	}

	private void BCACMACNEJC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		OOBMAFNFHCM(DBBDAAEOGJN: true);
	}

	private void COACCANNEIF(GameObject PJIBLJBPEAO)
	{
		_ = 5;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}

	private void LBGLDLLKOME(GameObject PJIBLJBPEAO)
	{
		Singleton<OPGCIHCJCFK>.Instance.IEFFJBFOMHA();
	}

	public void AKPGFBCHOBE()
	{
		KNLOEPNJDIK.Rebind();
		KNLOEPNJDIK.SetTrigger("FadeOut");
	}

	[CompilerGenerated]
	private void OCMLKNIKHLP()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if ((nuint)3u == 0)
		{
			if ((int)/*Error near IL_0009: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000e: Stack underflow*/ <= /*Error near IL_000e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0010: Stack underflow*/ > /*Error near IL_0010: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_0011: Stack underflow*/% /*Error near IL_0011: Stack underflow*/;
			/*Error near IL_0011: ldarg 2 (out-of-bounds)*/;
			/*Error near IL_0012: Unknown opcode: 0xF6*/;
		}
		/*Error near IL_0036: Invalid branch target*/;
	}

	private void HJPKHBGFKMA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		IPHEOCCFMAJ CS_0024_003C_003E8__locals4 = new IPHEOCCFMAJ();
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

	private void MJDNIDLGHAD()
	{
		for (int i = 0; i < IDPAPGIIBKP.Count; i++)
		{
			KKDKOCEFJLE kKDKOCEFJLE = IDPAPGIIBKP.get_Item(i);
			uint bIHGBDDFFIH = kKDKOCEFJLE.EPONAAMJCHJ();
			bool kGLHBNLBMMA = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(bIHGBDDFFIH) && Singleton<OPGCIHCJCFK>.Instance.EIFJHKHAKLF(kKDKOCEFJLE.EHDNNEELLOF());
			kKDKOCEFJLE.OHCIPMJEGKO(kGLHBNLBMMA);
		}
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Activity/BattlePass");
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Activity/BattlePassTask");
		BJMEJDHMALC?.Invoke();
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

	private void MNJHCKJCNPJ()
	{
		Dictionary<JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP, List<HAJINIBNOLG>> dictionary = Singleton<OPGCIHCJCFK>.Instance.FJOGCONCJJI();
		bool active = false;
		foreach (KeyValuePair<JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP, List<HAJINIBNOLG>> item in dictionary)
		{
			if (item.Value.Count > 0)
			{
				active = true;
				break;
			}
		}
		LBGNJFCMKIK.gameObject.SetActive(active);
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

	private void GIPAKMKPCCA()
	{
		DBCPBBIGMJE();
	}

	private void BKLNOBHICGJ()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(41908u, JMLFFBGKAGN);
		Singleton<MessageSystemEx>.Instance.AddListener(41909u, BJHIDBPMKBN);
		Singleton<MessageSystemEx>.Instance.AddListener(41910u, BCACMACNEJC);
		Singleton<MessageSystemEx>.Instance.AddListener(41905u, HJPKHBGFKMA);
		Singleton<MessageSystemEx>.Instance.AddListener(41911u, BCACMACNEJC);
		Singleton<MessageSystemEx>.Instance.AddListener(41902u, FGEAOMPFKLD);
		Singleton<MessageSystemEx>.Instance.AddListener(41904u, FGEAOMPFKLD);
		Singleton<MessageSystemEx>.Instance.AddListener(41912u, FPFFJENAFKN);
		Singleton<MessageSystemEx>.Instance.AddListener(41906u, HJPKHBGFKMA);
	}

	private void MODICEEOPPK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(41908u, JMLFFBGKAGN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(41909u, BJHIDBPMKBN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(41910u, BCACMACNEJC);
		Singleton<MessageSystemEx>.Instance.RemoveListener(41905u, HJPKHBGFKMA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(41911u, BCACMACNEJC);
		Singleton<MessageSystemEx>.Instance.RemoveListener(41902u, FGEAOMPFKLD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(41904u, FGEAOMPFKLD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(41912u, FPFFJENAFKN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(41906u, HJPKHBGFKMA);
	}

	[CompilerGenerated]
	private void HFPCKAGNOMB(int JFDBEBMJNEE)
	{
		JANJCJEIHJC(JFDBEBMJNEE);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	[CompilerGenerated]
	private void DKMNDCCCODK()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if ((nuint)3u == 0)
		{
			if ((int)/*Error near IL_0009: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000e: Stack underflow*/ <= /*Error near IL_000e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0010: Stack underflow*/ > /*Error near IL_0010: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = /*Error near IL_0011: Stack underflow*/% /*Error near IL_0011: Stack underflow*/;
			/*Error near IL_0011: ldarg 2 (out-of-bounds)*/;
			/*Error near IL_0012: Unknown opcode: 0xF6*/;
		}
		/*Error near IL_0036: Invalid branch target*/;
	}

	private void LHHHPBKIBJF(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		HAJINIBNOLG jPJGJLAFKGL = PBMMNPPHNIE.get_Item(JFDBEBMJNEE);
		(OIAPNLFMIFI.DMLAAAJAFLL as NOJGEAGPBKH).PKBKGFGNFBL(jPJGJLAFKGL, JFDBEBMJNEE + 1, CJIEMCMEEHD, GIPAKMKPCCA, FFMNOMPHCIB);
	}

	private void DBCPBBIGMJE()
	{
		HFGHFMJGDEH.anchoredPosition = new Vector2(HFGHFMJGDEH.anchoredPosition.x, 0f);
	}

	private void JMLFFBGKAGN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		FFMNOMPHCIB = (DateTime)DKMPBDOFJNA.PGLIFEADPLM;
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
		PBMMNPPHNIE = Singleton<OPGCIHCJCFK>.Instance.GGNKEKKJFPH(CDMAKNJFINA);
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

	private void FGEAOMPFKLD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		FJCKNDEFDKB(OFMJFDHMOBG: true);
	}

	private void FPFFJENAFKN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		MJDNIDLGHAD();
		OJHHCMKPCDH.GDHKJHHKLAN((int)DKMPBDOFJNA.PGLIFEADPLM);
	}

	private void BJHIDBPMKBN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		OOBMAFNFHCM(DBBDAAEOGJN: false);
	}

	public void EEJMJGMPEBJ(Action EKKHGACDHMG)
	{
		BJMEJDHMALC = EKKHGACDHMG;
	}

	public void CCCEDIBMMAM()
	{
		KNLOEPNJDIK.Rebind();
		KNLOEPNJDIK.SetTrigger("FadeIn");
	}

	public ACIIBLPPBCE(Transform IIHMKDNGOAA, OJMNBGBFBMC AMNNMMFNHCM)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		DKEEDELPMHI = AMNNMMFNHCM;
		FFMNOMPHCIB = Singleton<OPGCIHCJCFK>.Instance.GMOJLPKNMAG();
		MHCKECCEIAH.DCCGIKDBLPO(KMKGNDAEPLG).onClick = COACCANNEIF;
		MHCKECCEIAH.DCCGIKDBLPO(LBGNJFCMKIK).onClick = LBGLDLLKOME;
		OJHHCMKPCDH.PLPAJEHLGFB = LHHHPBKIBJF;
		OJHHCMKPCDH.FNDPOPNPFMI = GKLOCCJHCMN;
		BKLNOBHICGJ();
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

	private void AGGDMCPAPCB()
	{
		/*Error: ldloca 172 (out-of-bounds)*/;
		/*Error near IL_0002: Unknown opcode: 0xFC*/;
	}

	private void CJIEMCMEEHD(HAJINIBNOLG DMLAAAJAFLL, int MHKAFCPGLBK)
	{
		AGGDMCPAPCB();
	}

	public void LKOLLIOIEBI()
	{
		if (!HNPDKPBBNJF.HKAJBNMPFNJ(IDNGDMEPEKD))
		{
			string text = Singleton<OPGCIHCJCFK>.Instance.KEFIPOBKKBI();
			IDNGDMEPEKD.text = text;
		}
	}

	private void GKLOCCJHCMN(LoopGridViewItem OIAPNLFMIFI)
	{
		NOJGEAGPBKH iMBDBDFDNLH = new NOJGEAGPBKH(OIAPNLFMIFI.transform, this);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
	}
}
