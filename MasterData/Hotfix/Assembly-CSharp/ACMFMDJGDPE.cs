using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class ACMFMDJGDPE : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class BKPLKJOOCCK
	{
		public bool PKDHIGMHEEB;

		public MIJGPIOECCC LEBGHLNENGK;

		public INPHGBFBBLC IOHGPCEDBGC;

		public List<uint> AIAFMIHKIAJ;

		public Action LBICNHFEIDA;

		public BKPLKJOOCCK()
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
	private sealed class KFCGJKPNIIE
	{
		public ACMFMDJGDPE _003C_003E4__this;

		public string enemySpline;

		public string gunSpline;

		public KFCGJKPNIIE()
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

		internal void FCMFIEPMNHD(string s, UnityEngine.Object o, object arg)
		{
			if (o is GameObject gameObject)
			{
				GFSpineUI component = gameObject.GetComponent<GFSpineUI>();
				if (component != null)
				{
					_003C_003E4__this.LGHBDFADPPD(_003C_003E4__this.JNFDLBNGJIF);
					_003C_003E4__this.JNFDLBNGJIF.PKBOPPHBMCE(component);
					component.DJIOLGHPPHJ = false;
					component.spine.enabled = true;
					component.DFGBMGNIAOB(NMBFAHLNFFF: true);
					try
					{
						component.PBEDHJLFBHF(gunSpline);
					}
					catch (Exception)
					{
						component.PBEDHJLFBHF("default");
					}
					component.PADJHECFOCO("wait", EIJJJNEBLLN: true);
				}
				else
				{
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
				}
			}
			_003C_003E4__this.PMMIGGMNDFE();
		}

		internal void EFPIJDLNBHC(string s, UnityEngine.Object o, object arg)
		{
			if (o is GameObject gameObject)
			{
				GFSpineUI component = gameObject.GetComponent<GFSpineUI>();
				if (component != null)
				{
					_003C_003E4__this.LGHBDFADPPD(_003C_003E4__this.CNLDHBDJFMA);
					_003C_003E4__this.CNLDHBDJFMA.PKBOPPHBMCE(component);
					component.DJIOLGHPPHJ = false;
					component.spine.enabled = true;
					component.DFGBMGNIAOB(NMBFAHLNFFF: true);
					try
					{
						component.PBEDHJLFBHF(enemySpline);
					}
					catch (Exception)
					{
						component.PBEDHJLFBHF("default");
					}
					component.PADJHECFOCO("wait", EIJJJNEBLLN: true);
				}
				else
				{
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
				}
			}
			_003C_003E4__this.PMMIGGMNDFE();
		}
	}

	private BKPLKJOOCCK LOCOPFKAMLB;

	private int PAPDOGPBICF;

	private int OPBPMPAKIOE;

	private bool JIIHMBBKFEO;

	private List<EKJAFBKGECE> AICCBHJIFAF = new List<EKJAFBKGECE>();

	private bool MGFFLJELDAK;

	private IONNCKCMKIG AOCHKCNFDJI;

	private GBAEGKICLLE PJMOJEJANJK;

	private Vector3 KGKBHOOBKDN;

	private static readonly int HMLDIDAPAKL = Animator.StringToHash("FadeIn_Win");

	private static readonly int PPADDIKPNDE = Animator.StringToHash("FadeIn_Defeat");

	private static readonly int MCHDLFOLIFB = Animator.StringToHash("Next");

	private LuaBindingNew EBPOFLJGDIC;

	private Button OMBLGEKENFA;

	private Button JDCJPNLPLOJ;

	private UIGuildWarFastBattleSpineAnimation JNFDLBNGJIF;

	private UIGuildWarFastBattleSpineAnimation CNLDHBDJFMA;

	private Text AMJFKBMEBHB;

	private Text OPGGJELHJCM;

	private Text DEJKFIGFNIF;

	private Text KCLFHENPKNC;

	private Text IDLGOEBLMJB;

	private ShowPreChangeSlider FHBFFMOFEDP;

	private RectTransform DEEOOIADHMM;

	private RectTransform DFCPKIPNNPC;

	private RectTransform HLFNNEMGKGE;

	private ScrollListChild BJKPBBOFCPH;

	private RectTransform FEPBPCBCDMD;

	private Animator IIELBLPBLKC;

	private Text CHEKEDCGKBI;

	private Button KJMFIAGDHOE;

	private RectTransform HHBBOCAIHHJ;

	private Button KCAIEFAFLJP;

	private Image CFJGKJLBEHC;

	private void AHOAHCPOAGF(GameObject ILBHDFODPJI)
	{
		LLCKFCGHGLN();
	}

	private void DMFHPHNGILN(GameObject ILBHDFODPJI)
	{
		if (!LOCOPFKAMLB.PKDHIGMHEEB)
		{
			Singleton<EJNANJKMKOA>.Instance.BJJFAFHIHNM(LOCOPFKAMLB.LEBGHLNENGK.EEKPIJAHOFK, LOCOPFKAMLB.IOHGPCEDBGC.EEKPIJAHOFK, PIHDFLGADAC);
		}
		HLFNNEMGKGE.KJKHOEOBEPE(JLDANEKNAAH: true);
		DFCPKIPNNPC.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void PIHDFLGADAC(bool DMABCFMOFHP)
	{
		if (!DMABCFMOFHP)
		{
			HLFNNEMGKGE.KJKHOEOBEPE(JLDANEKNAAH: false);
			DFCPKIPNNPC.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else
		{
			AMGLMHFEKFF();
		}
	}

	private void LGHBDFADPPD(UIGuildWarFastBattleSpineAnimation KEDNIANDCPA)
	{
		GFSpineUI gFSpineUI = KEDNIANDCPA.KBDKKIBILPH();
		if (gFSpineUI != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gFSpineUI.gameObject);
			KEDNIANDCPA.LGHBDFADPPD();
		}
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		IIELBLPBLKC.SetTrigger(MGFFLJELDAK ? HMLDIDAPAKL : PPADDIKPNDE);
	}

	public ACMFMDJGDPE(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		LOCOPFKAMLB = BLBAOLKJKLI.CEGOMBCLFEM as BKPLKJOOCCK;
	}

	protected override void FALCDMCOLAO()
	{
		GIJKHKOKNJF();
		JIIHMBBKFEO = false;
		LGHBDFADPPD(JNFDLBNGJIF);
		LGHBDFADPPD(CNLDHBDJFMA);
		LOCOPFKAMLB.LBICNHFEIDA?.Invoke();
		for (int i = 0; i < AICCBHJIFAF.Count; i++)
		{
			EKJAFBKGECE eKJAFBKGECE = AICCBHJIFAF.get_Item(i);
			eKJAFBKGECE.MHEEICBDOEE();
			BJKPBBOFCPH.HPHCNHJIOMP(eKJAFBKGECE.IIOABMACGMK);
		}
		AICCBHJIFAF.Clear();
		if (PJMOJEJANJK != null)
		{
			LLCKFCGHGLN();
			PJMOJEJANJK.MHEEICBDOEE();
			PJMOJEJANJK = null;
		}
		CNLDHBDJFMA.transform.localScale = KGKBHOOBKDN;
		base.FALCDMCOLAO();
	}

	[CompilerGenerated]
	private void LMKEDNILGIP(LLLAEFENGBB DOOKDDOEPED)
	{
		DOOKDDOEPED.ICNMKMECJGP(LOCOPFKAMLB.LEBGHLNENGK.EEKPIJAHOFK, GBNDFPALCPA: true);
	}

	[CompilerGenerated]
	private void GNPCGEPIFNI(bool NAPOICNDPCB)
	{
		PLCJACLMOMK content = new PLCJACLMOMK
		{
			EPEJJECNEBJ = (LLLAEFENGBB DOOKDDOEPED) =>
			{
				DOOKDDOEPED.ICNMKMECJGP(LOCOPFKAMLB.LEBGHLNENGK.EEKPIJAHOFK, GBNDFPALCPA: true);
			},
			OPPJLAANDMD = 40
		};
		Singleton<MessageSystemEx>.Instance.SendMessage(HEODNAMEOGK.OnGuildWarExploreTask, null, content);
	}

	private void KPOGGFPAODN()
	{
		if (MGFFLJELDAK)
		{
			JNFDLBNGJIF.KIIGADALIKD(HMNMPANNJAG);
			CNLDHBDJFMA.KFPPMHFFKPK(HMNMPANNJAG);
		}
		else
		{
			JNFDLBNGJIF.KFPPMHFFKPK(HMNMPANNJAG);
			CNLDHBDJFMA.KIIGADALIKD(HMNMPANNJAG);
		}
		FHBFFMOFEDP.KHHAIAPMDAF(HMNMPANNJAG);
	}

	private void GIJKHKOKNJF()
	{
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(JDCJPNLPLOJ).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(KJMFIAGDHOE).onClick = null;
		MHCKECCEIAH.DCCGIKDBLPO(KCAIEFAFLJP).onClick = null;
		FHBFFMOFEDP.AFCECCHEKAL(null);
	}

	private void AMGLMHFEKFF()
	{
		JIIHMBBKFEO = true;
		HLFNNEMGKGE.KJKHOEOBEPE(JLDANEKNAAH: true);
		DFCPKIPNNPC.KJKHOEOBEPE(JLDANEKNAAH: false);
		IIELBLPBLKC.SetTrigger(MCHDLFOLIFB);
		PAPDOGPBICF = 3;
		if (OPBPMPAKIOE <= 0)
		{
			KPOGGFPAODN();
		}
	}

	[CompilerGenerated]
	private void LPPEBKMKIBB(object BPHHALPPCME)
	{
		Singleton<EJNANJKMKOA>.Instance.PHKPFFBJOJG(LOCOPFKAMLB.LEBGHLNENGK.EEKPIJAHOFK, LOCOPFKAMLB.IOHGPCEDBGC.EEKPIJAHOFK, (bool NAPOICNDPCB) =>
		{
			PLCJACLMOMK content2 = new PLCJACLMOMK
			{
				EPEJJECNEBJ = (LLLAEFENGBB DOOKDDOEPED) =>
				{
					DOOKDDOEPED.ICNMKMECJGP(LOCOPFKAMLB.LEBGHLNENGK.EEKPIJAHOFK, GBNDFPALCPA: true);
				},
				OPPJLAANDMD = 40
			};
			Singleton<MessageSystemEx>.Instance.SendMessage(HEODNAMEOGK.OnGuildWarExploreTask, null, content2);
		});
		JADAGHJHCNA content = new JADAGHJHCNA
		{
			PIIFNEGIGBD = LOCOPFKAMLB.LEBGHLNENGK.EEKPIJAHOFK,
			AOOILNFMBNF = LOCOPFKAMLB.IOHGPCEDBGC.EEKPIJAHOFK
		};
		Singleton<MessageSystemEx>.Instance.SendMessage(HEODNAMEOGK.OnGuildWarExploreTask, null, content);
		OBBAHOMKLNP();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		OMBLGEKENFA = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Back");
		JDCJPNLPLOJ = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBattle");
		JNFDLBNGJIF = EBPOFLJGDIC.GMBACJEEACH<UIGuildWarFastBattleSpineAnimation>("mSpine_PlayerSplineRoot");
		CNLDHBDJFMA = EBPOFLJGDIC.GMBACJEEACH<UIGuildWarFastBattleSpineAnimation>("mSpine_EnemySplineRoot");
		AMJFKBMEBHB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_PlayerPower");
		OPGGJELHJCM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_EnemyPower");
		DEJKFIGFNIF = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ResultPreview");
		KCLFHENPKNC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SupplyValue");
		IDLGOEBLMJB = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_SupplyCost");
		FHBFFMOFEDP = EBPOFLJGDIC.GMBACJEEACH<ShowPreChangeSlider>("mSlider_Supply");
		DEEOOIADHMM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_EvacuateTip");
		DFCPKIPNNPC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WaitCombatButtonState");
		HLFNNEMGKGE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PlayingCombatButtonState");
		BJKPBBOFCPH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollChild_AssistGuns");
		FEPBPCBCDMD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Assist");
		IIELBLPBLKC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAni_Root");
		CHEKEDCGKBI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ComatTip");
		KJMFIAGDHOE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_SupplyCostDetail");
		HHBBOCAIHHJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SupplyCostDetailContent");
		KCAIEFAFLJP = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_SupplyDetailClose");
		CFJGKJLBEHC = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Force");
	}

	private void MMLKGEJFGGL(string NDOGKDJCBGJ, string EOLFAEMALIK)
	{
		KFCGJKPNIIE CS_0024_003C_003E8__locals17 = new KFCGJKPNIIE();
		CS_0024_003C_003E8__locals17._003C_003E4__this = this;
		CS_0024_003C_003E8__locals17.enemySpline = NDOGKDJCBGJ;
		CS_0024_003C_003E8__locals17.gunSpline = EOLFAEMALIK;
		if (!string.IsNullOrEmpty(CS_0024_003C_003E8__locals17.enemySpline))
		{
			OPBPMPAKIOE++;
			Singleton<JIHMNDGPNMF>.Instance.CDEMICMKGBD(CS_0024_003C_003E8__locals17.enemySpline, (string s, UnityEngine.Object o, object arg) =>
			{
				if (o is GameObject gameObject)
				{
					GFSpineUI component = gameObject.GetComponent<GFSpineUI>();
					if (component != null)
					{
						CS_0024_003C_003E8__locals17._003C_003E4__this.LGHBDFADPPD(CS_0024_003C_003E8__locals17._003C_003E4__this.CNLDHBDJFMA);
						CS_0024_003C_003E8__locals17._003C_003E4__this.CNLDHBDJFMA.PKBOPPHBMCE(component);
						component.DJIOLGHPPHJ = false;
						component.spine.enabled = true;
						component.DFGBMGNIAOB(NMBFAHLNFFF: true);
						try
						{
							component.PBEDHJLFBHF(CS_0024_003C_003E8__locals17.enemySpline);
						}
						catch (Exception)
						{
							component.PBEDHJLFBHF("default");
						}
						component.PADJHECFOCO("wait", EIJJJNEBLLN: true);
					}
					else
					{
						Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
					}
				}
				CS_0024_003C_003E8__locals17._003C_003E4__this.PMMIGGMNDFE();
			});
		}
		if (string.IsNullOrEmpty(CS_0024_003C_003E8__locals17.gunSpline))
		{
			return;
		}
		OPBPMPAKIOE++;
		Singleton<JIHMNDGPNMF>.Instance.FNKKNOJAHDD(CS_0024_003C_003E8__locals17.gunSpline, (string s, UnityEngine.Object o, object arg) =>
		{
			if (o is GameObject gameObject)
			{
				GFSpineUI component = gameObject.GetComponent<GFSpineUI>();
				if (component != null)
				{
					CS_0024_003C_003E8__locals17._003C_003E4__this.LGHBDFADPPD(CS_0024_003C_003E8__locals17._003C_003E4__this.JNFDLBNGJIF);
					CS_0024_003C_003E8__locals17._003C_003E4__this.JNFDLBNGJIF.PKBOPPHBMCE(component);
					component.DJIOLGHPPHJ = false;
					component.spine.enabled = true;
					component.DFGBMGNIAOB(NMBFAHLNFFF: true);
					try
					{
						component.PBEDHJLFBHF(CS_0024_003C_003E8__locals17.gunSpline);
					}
					catch (Exception)
					{
						component.PBEDHJLFBHF("default");
					}
					component.PADJHECFOCO("wait", EIJJJNEBLLN: true);
				}
				else
				{
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(gameObject);
				}
			}
			CS_0024_003C_003E8__locals17._003C_003E4__this.PMMIGGMNDFE();
		});
	}

	private void EIONBINDFLE(GameObject ILBHDFODPJI)
	{
		if (JIIHMBBKFEO)
		{
			return;
		}
		if (!LOCOPFKAMLB.PKDHIGMHEEB)
		{
			MessageBox.DAMHDGAOLMP(HOMJKCMHFCE.OEFJKLGKDEC(399383), HOMJKCMHFCE.OEFJKLGKDEC(399374), null, (object BPHHALPPCME) =>
			{
				Singleton<EJNANJKMKOA>.Instance.PHKPFFBJOJG(LOCOPFKAMLB.LEBGHLNENGK.EEKPIJAHOFK, LOCOPFKAMLB.IOHGPCEDBGC.EEKPIJAHOFK, (bool NAPOICNDPCB) =>
				{
					PLCJACLMOMK content2 = new PLCJACLMOMK
					{
						EPEJJECNEBJ = (LLLAEFENGBB DOOKDDOEPED) =>
						{
							DOOKDDOEPED.ICNMKMECJGP(LOCOPFKAMLB.LEBGHLNENGK.EEKPIJAHOFK, GBNDFPALCPA: true);
						},
						OPPJLAANDMD = 40
					};
					Singleton<MessageSystemEx>.Instance.SendMessage(HEODNAMEOGK.OnGuildWarExploreTask, null, content2);
				});
				JADAGHJHCNA content = new JADAGHJHCNA
				{
					PIIFNEGIGBD = LOCOPFKAMLB.LEBGHLNENGK.EEKPIJAHOFK,
					AOOILNFMBNF = LOCOPFKAMLB.IOHGPCEDBGC.EEKPIJAHOFK
				};
				Singleton<MessageSystemEx>.Instance.SendMessage(HEODNAMEOGK.OnGuildWarExploreTask, null, content);
				OBBAHOMKLNP();
			}, (object o) =>
			{
			}, KOOODOBOGBA.OFPKOLFGBEM.Default);
		}
		else
		{
			OBBAHOMKLNP();
		}
	}

	private void LLCKFCGHGLN()
	{
		PJMOJEJANJK?.AGHHMENBCAK(IDJOLHPECMD: false);
		KCAIEFAFLJP.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void EBIJPDEAILN(float IMBDBDFDNLH)
	{
		KCLFHENPKNC.text = HOMJKCMHFCE.OEFJKLGKDEC(399371, Mathf.RoundToInt(IMBDBDFDNLH * (float)LOCOPFKAMLB.LEBGHLNENGK.LJHELKJOAOD), LOCOPFKAMLB.LEBGHLNENGK.LJHELKJOAOD);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		KGKBHOOBKDN = CNLDHBDJFMA.transform.localScale;
		BAPLPIKFMKH();
		if (LOCOPFKAMLB == null)
		{
			return;
		}
		DHFFBIKGGHF dataById = LKPKEOCIFAI.KHJOKHNKAKK.GetDataById(LOCOPFKAMLB.IOHGPCEDBGC.HDEKOGOEOCI);
		PCODPEIDJAH dataById2 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(LOCOPFKAMLB.LEBGHLNENGK.IEENCDAKLJJ.get_Item(0));
		CLHFHGJABNF dataById3 = LKPKEOCIFAI.DBHBPOIKAPB.GetDataById(dataById2.HFEHAIICHFN);
		MMLKGEJFGGL(dataById.ENLMGGLOEFO, dataById3.ENLMGGLOEFO);
		float num = 1f;
		if (dataById.BEEEBCFONMP != 0)
		{
			num = (float)dataById.BEEEBCFONMP / 1000f;
		}
		CNLDHBDJFMA.transform.localScale = new Vector3(KGKBHOOBKDN.x * num, KGKBHOOBKDN.y * num, 1f);
		OPGGJELHJCM.text = LOCOPFKAMLB.IOHGPCEDBGC.JNOOCBHKNPD.ToString();
		KCLHJMIBIGJ dataById4 = LKPKEOCIFAI.NCJNKAMDEOH.GetDataById(Singleton<DJPFBGFCPHG>.Instance.IOANCMCDCJG());
		if (dataById4 != null)
		{
			CFJGKJLBEHC.sprite = APCFNMEIDEM.GNJPECGNGKP(dataById4.HJANMMINPGN);
		}
		uint num2 = LOCOPFKAMLB.LEBGHLNENGK.JNOOCBHKNPD;
		if (LOCOPFKAMLB.AIAFMIHKIAJ != null)
		{
			num2 += EFBEMALADAI.LLKNKMMEJBI(LOCOPFKAMLB.AIAFMIHKIAJ);
		}
		AMJFKBMEBHB.text = num2.ToString();
		AOCHKCNFDJI = EFBEMALADAI.LDABIJGHFGK(num2, LOCOPFKAMLB.IOHGPCEDBGC.JNOOCBHKNPD);
		CHEKEDCGKBI.text = AOCHKCNFDJI.BFMLOLHOLPC.EFBNCCHMFCE;
		uint num3 = AOCHKCNFDJI.IMHGDOMAEPL;
		MGFFLJELDAK = AOCHKCNFDJI.PLDNADKNAIA != 0 && LOCOPFKAMLB.LEBGHLNENGK.OMDOIKFEDDI != 0;
		uint num4 = 0u;
		if (num3 < LOCOPFKAMLB.LEBGHLNENGK.OMDOIKFEDDI)
		{
			num4 = LOCOPFKAMLB.LEBGHLNENGK.OMDOIKFEDDI - num3;
		}
		KCLFHENPKNC.text = HOMJKCMHFCE.OEFJKLGKDEC(399371, LOCOPFKAMLB.LEBGHLNENGK.OMDOIKFEDDI, LOCOPFKAMLB.LEBGHLNENGK.LJHELKJOAOD);
		FHBFFMOFEDP.HEFNMPNECFI((float)LOCOPFKAMLB.LEBGHLNENGK.OMDOIKFEDDI / (float)LOCOPFKAMLB.LEBGHLNENGK.LJHELKJOAOD, (float)num4 / (float)LOCOPFKAMLB.LEBGHLNENGK.LJHELKJOAOD);
		IDLGOEBLMJB.text = (0L - (long)num3).ToString();
		DEJKFIGFNIF.text = (MGFFLJELDAK ? HOMJKCMHFCE.OEFJKLGKDEC(399215) : HOMJKCMHFCE.OEFJKLGKDEC(399222));
		DEEOOIADHMM.KJKHOEOBEPE(!MGFFLJELDAK || num3 > LOCOPFKAMLB.LEBGHLNENGK.OMDOIKFEDDI);
		HLFNNEMGKGE.KJKHOEOBEPE(LOCOPFKAMLB.PKDHIGMHEEB);
		DFCPKIPNNPC.KJKHOEOBEPE(!LOCOPFKAMLB.PKDHIGMHEEB);
		if (LOCOPFKAMLB.AIAFMIHKIAJ != null)
		{
			FEPBPCBCDMD.KJKHOEOBEPE(LOCOPFKAMLB.AIAFMIHKIAJ.Count > 0);
			for (int i = 0; i < LOCOPFKAMLB.AIAFMIHKIAJ.Count; i++)
			{
				EKJAFBKGECE eKJAFBKGECE = null;
				if (i < AICCBHJIFAF.Count)
				{
					eKJAFBKGECE = AICCBHJIFAF.get_Item(i);
				}
				else
				{
					eKJAFBKGECE = new EKJAFBKGECE(BJKPBBOFCPH.JBJILGPFMHJ());
					AICCBHJIFAF.Add(eKJAFBKGECE);
				}
				eKJAFBKGECE.AGHHMENBCAK(IDJOLHPECMD: true);
				MIJGPIOECCC mIJGPIOECCC = Singleton<EJNANJKMKOA>.Instance.MKFFJFGCEEI(LOCOPFKAMLB.AIAFMIHKIAJ.get_Item(i));
				eKJAFBKGECE.ILPPGLBPLAA(mIJGPIOECCC.IEENCDAKLJJ.get_Item(0));
			}
			for (int j = LOCOPFKAMLB.AIAFMIHKIAJ.Count; j < AICCBHJIFAF.Count; j++)
			{
				AICCBHJIFAF.get_Item(j).AGHHMENBCAK(IDJOLHPECMD: false);
			}
		}
		else
		{
			FEPBPCBCDMD.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	private void HMNMPANNJAG()
	{
		PAPDOGPBICF--;
		if (PAPDOGPBICF <= 0)
		{
			JIIHMBBKFEO = false;
			OBBAHOMKLNP();
		}
	}

	private void PMMIGGMNDFE()
	{
		OPBPMPAKIOE--;
		if (OPBPMPAKIOE <= 0 && PAPDOGPBICF > 0)
		{
			KPOGGFPAODN();
		}
	}

	private void IPFPAJDKMHA(GameObject ILBHDFODPJI)
	{
		if (PJMOJEJANJK == null)
		{
			PJMOJEJANJK = new GBAEGKICLLE(HHBBOCAIHHJ);
			PJMOJEJANJK.LPGHBBNLIFA();
		}
		KCAIEFAFLJP.KJKHOEOBEPE(JLDANEKNAAH: true);
		PJMOJEJANJK.AGHHMENBCAK(IDJOLHPECMD: true);
		PJMOJEJANJK.OCJHPGDFPFE(AOCHKCNFDJI.IHCHOJFOAAJ);
	}

	protected override void ALOHINJCNFG()
	{
		if (LOCOPFKAMLB.PKDHIGMHEEB)
		{
			AMGLMHFEKFF();
		}
		base.ALOHINJCNFG();
	}

	private void BAPLPIKFMKH()
	{
		MHCKECCEIAH.DCCGIKDBLPO(OMBLGEKENFA).onClick = EIONBINDFLE;
		MHCKECCEIAH.DCCGIKDBLPO(JDCJPNLPLOJ).onClick = DMFHPHNGILN;
		MHCKECCEIAH.DCCGIKDBLPO(KJMFIAGDHOE).onClick = IPFPAJDKMHA;
		MHCKECCEIAH.DCCGIKDBLPO(KCAIEFAFLJP).onClick = AHOAHCPOAGF;
		FHBFFMOFEDP.AFCECCHEKAL(EBIJPDEAILN);
	}
}
