using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.UI;
using SuperScrollView;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class CGDAGBPAAHB : GBLPLBHLLMP
{
	private Action BJMEJDHMALC;

	private DateTime FFMNOMPHCIB;

	private int AKIAOKHAPHL;

	private List<CNDEDCDMLAG.PGLEPDPAEFN> PBMMNPPHNIE;

	private List<KKDKOCEFJLE> IDPAPGIIBKP = new List<KKDKOCEFJLE>();

	private List<string> JEHFPCHNFJJ = new List<string>
	{
		HOMJKCMHFCE.OEFJKLGKDEC(394041),
		HOMJKCMHFCE.OEFJKLGKDEC(394042)
	};

	private List<uint> DFFGLNJDONJ = new List<uint> { 1u, 2u };

	private long DFBNGFMIFPP;

	private bool IIKNHBLHEKC;

	private PKBHHGBHEAG DKEEDELPMHI;

	public Transform IIOABMACGMK;

	private LuaBindingNew NFOHEPHCHGM;

	private Text KMMHBHLNEAB;

	private Text IDICBAKOKHA;

	private Image PEADFCKGJJF;

	private ScrollListChild IOBAHEKAEGC;

	private Text IDNGDMEPEKD;

	private SuperGridScrollerController OJHHCMKPCDH;

	private RectTransform HBPJGBEGOLG;

	private Animator KNLOEPNJDIK;

	private RectTransform HFGHFMJGDEH;

	private Button LBGNJFCMKIK;

	public unsafe void FJCKNDEFDKB(bool OFMJFDHMOBG)
	{
		if (IIKNHBLHEKC)
		{
			KNLOEPNJDIK.SetTrigger("FadeIn");
		}
		IIKNHBLHEKC = false;
		IDICBAKOKHA.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
		DFBNGFMIFPP = Singleton<CNDEDCDMLAG>.Instance.ONICPOLHFEP;
		if (OFMJFDHMOBG)
		{
			float dIDBIBDEBCA = (float)Singleton<CNDEDCDMLAG>.Instance.NAOHOCOFNIP * 1f / (float)Singleton<CNDEDCDMLAG>.Instance.MBIOLPEPLBM.POHKEEJENDH;
			float jGPBHDEDCMG = (float)Singleton<CNDEDCDMLAG>.Instance.BBMHAJNMJMA * 1f / (float)Singleton<CNDEDCDMLAG>.Instance.MBIOLPEPLBM.POHKEEJENDH;
			int num = (int)Singleton<CNDEDCDMLAG>.Instance.LLFCBMABAKH;
			int cLIGHINIIHA = (int)Singleton<CNDEDCDMLAG>.Instance.IAJPMJFHICB;
			if (num == Singleton<CNDEDCDMLAG>.Instance.MBIOLPEPLBM.BNMOFKOHMOO)
			{
				IDICBAKOKHA.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
				PEADFCKGJJF.fillAmount = 1f;
			}
			else if (Singleton<CNDEDCDMLAG>.Instance.IAJPMJFHICB != 0)
			{
				FLDPHCBCHLC.PJHILEPPGNO(PEADFCKGJJF, num, cLIGHINIIHA, (int)Singleton<CNDEDCDMLAG>.Instance.NAOHOCOFNIP, (int)Singleton<CNDEDCDMLAG>.Instance.BBMHAJNMJMA, (int)Singleton<CNDEDCDMLAG>.Instance.MBIOLPEPLBM.POHKEEJENDH, KMMHBHLNEAB, IDICBAKOKHA, 1, dIDBIBDEBCA, jGPBHDEDCMG, HOMJKCMHFCE.OEFJKLGKDEC(192088) + "{0:D2}", () =>
				{
					//IL_0004: Invalid comparison between Unknown and I4
					//IL_0029: Unknown result type (might be due to invalid IL or missing references)
					if ((int)/*Error near IL_0001: ldarg 1 (out-of-bounds)*/ == 0)
					{
						if (3u != 0)
						{
							/*Error: Invalid branch target*/;
						}
						_ = 2;
						/*Error: End of method reached without returning.*/;
					}
					if ((int)/*Error near IL_0006: Stack underflow*/ != 3)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0008: Stack underflow*/ >= /*Error near IL_0008: Stack underflow*/)
					{
						if (/*Error near IL_000a: Stack underflow*/ != /*Error near IL_000a: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						_ = 6;
						/*Error near IL_000b: ldarg 3 (out-of-bounds)*/;
						_ = -1017431503;
						/*Error near IL_0011: Invalid metadata token*/;
					}
					if (/*Error near IL_002c: Stack underflow*/ > /*Error near IL_002a: Stack underflow*/* /*Error near IL_002a: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_002e: Stack underflow*/ > /*Error near IL_002e: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = *(double*)(nint)/*Error near IL_002f: Stack underflow*/;
					/*Error near IL_002f: Unknown opcode: 0xF1*/;
				});
			}
			else
			{
				FLDPHCBCHLC.PJHILEPPGNO(PEADFCKGJJF, num, cLIGHINIIHA, (int)Singleton<CNDEDCDMLAG>.Instance.NAOHOCOFNIP, (int)Singleton<CNDEDCDMLAG>.Instance.BBMHAJNMJMA, (int)Singleton<CNDEDCDMLAG>.Instance.MBIOLPEPLBM.POHKEEJENDH, KMMHBHLNEAB, IDICBAKOKHA, 1, dIDBIBDEBCA, jGPBHDEDCMG, HOMJKCMHFCE.OEFJKLGKDEC(192088), () =>
				{
					//IL_0004: Invalid comparison between Unknown and I4
					//IL_0029: Unknown result type (might be due to invalid IL or missing references)
					if ((int)/*Error near IL_0001: ldarg 1 (out-of-bounds)*/ == 0)
					{
						if (3u != 0)
						{
							/*Error: Invalid branch target*/;
						}
						_ = 2;
						/*Error: End of method reached without returning.*/;
					}
					if ((int)/*Error near IL_0006: Stack underflow*/ != 3)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0008: Stack underflow*/ >= /*Error near IL_0008: Stack underflow*/)
					{
						if (/*Error near IL_000a: Stack underflow*/ != /*Error near IL_000a: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						_ = 6;
						/*Error near IL_000b: ldarg 3 (out-of-bounds)*/;
						_ = -1017431503;
						/*Error near IL_0011: Invalid metadata token*/;
					}
					if (/*Error near IL_002c: Stack underflow*/ > /*Error near IL_002a: Stack underflow*/* /*Error near IL_002a: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_002e: Stack underflow*/ > /*Error near IL_002e: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = *(double*)(nint)/*Error near IL_002f: Stack underflow*/;
					/*Error near IL_002f: Unknown opcode: 0xF1*/;
				});
			}
		}
		else
		{
			if (Singleton<CNDEDCDMLAG>.Instance.IAJPMJFHICB != 0)
			{
				KMMHBHLNEAB.text = HOMJKCMHFCE.OEFJKLGKDEC(192088) + $"{Singleton<CNDEDCDMLAG>.Instance.IAJPMJFHICB:D2}";
			}
			else
			{
				KMMHBHLNEAB.text = HOMJKCMHFCE.OEFJKLGKDEC(192088) + Singleton<CNDEDCDMLAG>.Instance.IAJPMJFHICB;
			}
			string text = "<color=#F0AF14>" + Singleton<CNDEDCDMLAG>.Instance.BBMHAJNMJMA + "</color>/" + Singleton<CNDEDCDMLAG>.Instance.MBIOLPEPLBM.POHKEEJENDH;
			IDICBAKOKHA.text = text;
			PEADFCKGJJF.fillAmount = (float)Singleton<CNDEDCDMLAG>.Instance.BBMHAJNMJMA * 1f / (float)Singleton<CNDEDCDMLAG>.Instance.MBIOLPEPLBM.POHKEEJENDH;
		}
		if (Singleton<CNDEDCDMLAG>.Instance.IAJPMJFHICB == Singleton<CNDEDCDMLAG>.Instance.MBIOLPEPLBM.BNMOFKOHMOO)
		{
			IDICBAKOKHA.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			PEADFCKGJJF.fillAmount = 1f;
		}
		PBMMNPPHNIE = Singleton<CNDEDCDMLAG>.Instance.KEIBOFHLFDC(AKIAOKHAPHL + 1);
		LKPKEOCIFAI.BDHFMLHIPKA.GetList();
		for (int num2 = 0; num2 < 2; num2++)
		{
			if (num2 >= IDPAPGIIBKP.Count)
			{
				KKDKOCEFJLE item = new KKDKOCEFJLE(IOBAHEKAEGC.GHHMGPGKEBD());
				IDPAPGIIBKP.Add(item);
			}
			KKDKOCEFJLE kKDKOCEFJLE = IDPAPGIIBKP.get_Item(num2);
			kKDKOCEFJLE.MEGBENKDIPG(JEHFPCHNFJJ.get_Item(num2));
			kKDKOCEFJLE.CEJLOKCKGEN(DFFGLNJDONJ.get_Item(num2));
			kKDKOCEFJLE.LPGHBBNLIFA(num2, (int JFDBEBMJNEE) =>
			{
				JANJCJEIHJC(JFDBEBMJNEE);
			});
			uint bIHGBDDFFIH = kKDKOCEFJLE.EPONAAMJCHJ();
			bool kGLHBNLBMMA = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(bIHGBDDFFIH) && Singleton<CNDEDCDMLAG>.Instance.EIFJHKHAKLF(kKDKOCEFJLE.EHDNNEELLOF());
			kKDKOCEFJLE.OHCIPMJEGKO(kGLHBNLBMMA);
		}
		JANJCJEIHJC(AKIAOKHAPHL);
		MNJHCKJCNPJ();
	}

	public void OOBMAFNFHCM(bool DBBDAAEOGJN)
	{
		if (!DBBDAAEOGJN)
		{
			KNLOEPNJDIK.SetTrigger("Tab_FadeIn");
		}
		_ = FFMNOMPHCIB;
		PBMMNPPHNIE = Singleton<CNDEDCDMLAG>.Instance.KEIBOFHLFDC(AKIAOKHAPHL + 1);
		MJDNIDLGHAD();
		Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object BPNAMLNEDMJ) =>
		{
			OJHHCMKPCDH.NDHGHLJMJKB = PBMMNPPHNIE.Count;
			OJHHCMKPCDH.OOBMAFNFHCM();
		});
		MNJHCKJCNPJ();
	}

	public void LKOLLIOIEBI()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void LBGLDLLKOME(GameObject PJIBLJBPEAO)
	{
		Singleton<CNDEDCDMLAG>.Instance.IEFFJBFOMHA((int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO == -1000001)
			{
				AGGDMCPAPCB();
			}
		});
	}

	private void MNJHCKJCNPJ()
	{
		List<CNDEDCDMLAG.PGLEPDPAEFN> list = Singleton<CNDEDCDMLAG>.Instance.FJOGCONCJJI();
		LBGNJFCMKIK.transform.parent.gameObject.SetActive(list.Count > 0);
	}

	public void EEJMJGMPEBJ(Action EKKHGACDHMG)
	{
		BJMEJDHMALC = EKKHGACDHMG;
	}

	[CompilerGenerated]
	private void CDKNFOOKBLI(int JFDBEBMJNEE)
	{
		JANJCJEIHJC(JFDBEBMJNEE);
	}

	private void LHHHPBKIBJF(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		CNDEDCDMLAG.PGLEPDPAEFN jPJGJLAFKGL = PBMMNPPHNIE.get_Item(JFDBEBMJNEE);
		(OIAPNLFMIFI.DMLAAAJAFLL as KKLIAEACDHN).PKBKGFGNFBL(jPJGJLAFKGL, JFDBEBMJNEE + 1, CJIEMCMEEHD, GIPAKMKPCCA, FFMNOMPHCIB);
	}

	private void AGGDMCPAPCB()
	{
		FJCKNDEFDKB(OFMJFDHMOBG: true);
		PDOCNHDPILG.DBMKKEFBMDF(HOMJKCMHFCE.OEFJKLGKDEC(903323));
	}

	[CompilerGenerated]
	private unsafe void LMDOMBIIENP()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if ((int)/*Error near IL_0001: ldarg 1 (out-of-bounds)*/ != 0)
		{
			if ((int)/*Error near IL_0006: Stack underflow*/ != 3)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0008: Stack underflow*/ >= /*Error near IL_0008: Stack underflow*/)
			{
				if (/*Error near IL_000a: Stack underflow*/ != /*Error near IL_000a: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 6;
				/*Error near IL_000b: ldarg 3 (out-of-bounds)*/;
				_ = -1017431503;
				/*Error near IL_0011: Invalid metadata token*/;
			}
			if (/*Error near IL_002c: Stack underflow*/ > /*Error near IL_002a: Stack underflow*/* /*Error near IL_002a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_002e: Stack underflow*/ > /*Error near IL_002e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(double*)(nint)/*Error near IL_002f: Stack underflow*/;
			/*Error near IL_002f: Unknown opcode: 0xF1*/;
		}
		if (3u != 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	public void CCCEDIBMMAM()
	{
	}

	[CompilerGenerated]
	private void NIOEBPEBGEH(object BPNAMLNEDMJ)
	{
		OJHHCMKPCDH.NDHGHLJMJKB = PBMMNPPHNIE.Count;
		OJHHCMKPCDH.OOBMAFNFHCM();
	}

	private void DBCPBBIGMJE()
	{
		HFGHFMJGDEH.anchoredPosition = new Vector2(HFGHFMJGDEH.anchoredPosition.x, 0f);
	}

	public void AKPGFBCHOBE()
	{
	}

	private void GKLOCCJHCMN(LoopGridViewItem OIAPNLFMIFI)
	{
		KKLIAEACDHN iMBDBDFDNLH = new KKLIAEACDHN(OIAPNLFMIFI.transform, this);
		OIAPNLFMIFI.DMLAAAJAFLL = iMBDBDFDNLH;
	}

	private void MJDNIDLGHAD()
	{
		for (int i = 0; i < IDPAPGIIBKP.Count; i++)
		{
			KKDKOCEFJLE kKDKOCEFJLE = IDPAPGIIBKP.get_Item(i);
			uint bIHGBDDFFIH = kKDKOCEFJLE.EPONAAMJCHJ();
			bool kGLHBNLBMMA = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(bIHGBDDFFIH) && Singleton<CNDEDCDMLAG>.Instance.EIFJHKHAKLF(kKDKOCEFJLE.EHDNNEELLOF());
			kKDKOCEFJLE.OHCIPMJEGKO(kGLHBNLBMMA);
		}
		BJMEJDHMALC?.Invoke();
	}

	private void GIPAKMKPCCA()
	{
		DBCPBBIGMJE();
	}

	[CompilerGenerated]
	private void LNPPACFCPCP(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			AGGDMCPAPCB();
		}
	}

	private void CJIEMCMEEHD(CNDEDCDMLAG.PGLEPDPAEFN DMLAAAJAFLL, int MHKAFCPGLBK)
	{
		AGGDMCPAPCB();
	}

	public void MHEEICBDOEE()
	{
	}

	public CGDAGBPAAHB(Transform IIHMKDNGOAA, PKBHHGBHEAG AMNNMMFNHCM)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		DKEEDELPMHI = AMNNMMFNHCM;
		FFMNOMPHCIB = Singleton<CNDEDCDMLAG>.Instance.GMOJLPKNMAG();
		MHCKECCEIAH.DCCGIKDBLPO(LBGNJFCMKIK).onClick = LBGLDLLKOME;
		OJHHCMKPCDH.PLPAJEHLGFB = LHHHPBKIBJF;
		OJHHCMKPCDH.FNDPOPNPFMI = GKLOCCJHCMN;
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
		OOBMAFNFHCM(DBBDAAEOGJN: false);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		NFOHEPHCHGM = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		KMMHBHLNEAB = NFOHEPHCHGM.GMBACJEEACH<Text>("mText_lv");
		IDICBAKOKHA = NFOHEPHCHGM.GMBACJEEACH<Text>("mText_exp");
		PEADFCKGJJF = NFOHEPHCHGM.GMBACJEEACH<Image>("mImg_expBar");
		IOBAHEKAEGC = NFOHEPHCHGM.GMBACJEEACH<ScrollListChild>("mTrans_leftTab");
		IDNGDMEPEKD = NFOHEPHCHGM.GMBACJEEACH<Text>("mText_countDown");
		OJHHCMKPCDH = NFOHEPHCHGM.GMBACJEEACH<SuperGridScrollerController>("mVirtualListEx");
		HBPJGBEGOLG = NFOHEPHCHGM.GMBACJEEACH<RectTransform>("mTrans_TopTip");
		KNLOEPNJDIK = NFOHEPHCHGM.GMBACJEEACH<Animator>("mAnimator_Root");
		HFGHFMJGDEH = NFOHEPHCHGM.GMBACJEEACH<RectTransform>("mTrans_Content");
		LBGNJFCMKIK = NFOHEPHCHGM.GMBACJEEACH<Button>("mBtnReceiveAll");
	}

	[CompilerGenerated]
	private unsafe void EFAPJBHJJNC()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if ((int)/*Error near IL_0001: ldarg 1 (out-of-bounds)*/ != 0)
		{
			if ((int)/*Error near IL_0006: Stack underflow*/ != 3)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0008: Stack underflow*/ >= /*Error near IL_0008: Stack underflow*/)
			{
				if (/*Error near IL_000a: Stack underflow*/ != /*Error near IL_000a: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 6;
				/*Error near IL_000b: ldarg 3 (out-of-bounds)*/;
				_ = -1017431503;
				/*Error near IL_0011: Invalid metadata token*/;
			}
			if (/*Error near IL_002c: Stack underflow*/ > /*Error near IL_002a: Stack underflow*/* /*Error near IL_002a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_002e: Stack underflow*/ > /*Error near IL_002e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(double*)(nint)/*Error near IL_002f: Stack underflow*/;
			/*Error near IL_002f: Unknown opcode: 0xF1*/;
		}
		if (3u != 0)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	public void FOEAPGNGJAG()
	{
		KNLOEPNJDIK.SetTrigger("FadeOut");
		if (DKEEDELPMHI != null)
		{
			DKEEDELPMHI.FOEAPGNGJAG();
		}
		IIKNHBLHEKC = true;
	}

	private void COACCANNEIF(GameObject PJIBLJBPEAO)
	{
		_ = 5;
		/*Error near IL_0001: Unknown opcode: 0xED*/;
	}
}
