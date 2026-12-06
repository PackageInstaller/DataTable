using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Audio.Component;
using GF2.Message;
using Google.Protobuf.Collections;
using LogEngine;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class AFLGNMIKNBO : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public class DOMLIONKEHL
	{
		public RepeatedField<PGCEMCDNEJI> NBGJBKAKGMN = new RepeatedField<PGCEMCDNEJI>();

		public int DCLJEBEKAKP;

		public bool AMKFJDHFNHE;

		public Action MKCHHNAHDHC;

		public DOMLIONKEHL(RepeatedField<PGCEMCDNEJI> NMADCNHILHG, int AIBKLOOECFL, bool ILHKILMMMBA, Action EHOPGDOEALH)
		{
			NBGJBKAKGMN = NMADCNHILHG;
			MKCHHNAHDHC = EHOPGDOEALH;
			DCLJEBEKAKP = AIBKLOOECFL;
			AMKFJDHFNHE = ILHKILMMMBA;
		}
	}

	[CompilerGenerated]
	private sealed class LNGEBGIIBPH
	{
		public AFLGNMIKNBO _003C_003E4__this;

		public EJNIMGOPKGL weaponData;

		public EPNHOJCKGEP weaponTypeData;

		internal void KFFCPLEODCF(string s, UnityEngine.Object o, object arg)
		{
			if (o != null)
			{
				_003C_003E4__this.JIAHOEPHKNA.sprite = o as Sprite;
			}
			else
			{
				_003C_003E4__this.JIAHOEPHKNA.sprite = APCFNMEIDEM.GKAAFCCJKKI(weaponTypeData.HJANMMINPGN);
			}
			_003C_003E4__this.JIAHOEPHKNA.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
		}

		public LNGEBGIIBPH()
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

		internal void NFBCKKPJBEO(string s, UnityEngine.Object o, object arg)
		{
			if (o != null)
			{
				_003C_003E4__this.PIHHNALLFAB.sprite = o as Sprite;
			}
			else
			{
				_003C_003E4__this.PIHHNALLFAB.sprite = APCFNMEIDEM.OMHIIHAEJCI(weaponData.NOAHFPNCGBI);
			}
			_003C_003E4__this.PIHHNALLFAB.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
		}
	}

	[CompilerGenerated]
	private sealed class JOABFPGNIFP
	{
		public PCODPEIDJAH gunData;

		public AFLGNMIKNBO _003C_003E4__this;

		public PBFFJGGCJIH.HLIFPPDDBBE _003C_003E9__2;

		public Action _003C_003E9__1;

		public JOABFPGNIFP()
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

		internal void PCHAJHFLNLL()
		{
			_003C_003E4__this.HFKOONJAHGM.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
			if (Singleton<FBMILMFLJFI>.Instance.OIFHJLCBDCL == OPAIOHOAACK.GunGetShowSSR)
			{
				Singleton<FBMILMFLJFI>.Instance.JJAHGOLEEGG().AGICNPHEBMM(DFANHDMDPNE: false);
			}
			PBFFJGGCJIH.LLCFHNLCHIG(gunData.IBFFILGEKIN + ".usm", DMOMGLOICFB.eVideoPath, () =>
			{
				_003C_003E4__this.DHDDIAKBKOB();
				_003C_003E4__this.EIDPDFOLFJB();
			}, !_003C_003E4__this.LDIKKALICGJ, 1f, IJNGEGFKAHO: false, -1, 0, new uint[2] { gunData.KBPLKHOKBIM, gunData.CNABKHFNNCE });
			Singleton<MessageSystemEx>.Instance.SendMessage(120007u, GMGBEMGBALK.AGFDCMAILDC.Video, _003C_003E4__this.LDIKKALICGJ);
		}

		internal void CMJBEFONKGM()
		{
			if (!(gunData.IBFFILGEKIN != "") || _003C_003E4__this.BMKJICOAPAN.EJPJFEAICKE())
			{
				return;
			}
			if (Singleton<FBMILMFLJFI>.Instance.OIFHJLCBDCL == OPAIOHOAACK.GunGetShowSSR)
			{
				Singleton<FBMILMFLJFI>.Instance.JJAHGOLEEGG().AGICNPHEBMM(DFANHDMDPNE: true);
			}
			_003C_003E4__this.HFKOONJAHGM.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
			OFEGJINKBAE.GOMIBGBNPOP lCHDHKPOFMB = new OFEGJINKBAE.GOMIBGBNPOP(gunData, () =>
			{
				_003C_003E4__this.HFKOONJAHGM.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
				if (Singleton<FBMILMFLJFI>.Instance.OIFHJLCBDCL == OPAIOHOAACK.GunGetShowSSR)
				{
					Singleton<FBMILMFLJFI>.Instance.JJAHGOLEEGG().AGICNPHEBMM(DFANHDMDPNE: false);
				}
				PBFFJGGCJIH.LLCFHNLCHIG(gunData.IBFFILGEKIN + ".usm", DMOMGLOICFB.eVideoPath, () =>
				{
					_003C_003E4__this.DHDDIAKBKOB();
					_003C_003E4__this.EIDPDFOLFJB();
				}, !_003C_003E4__this.LDIKKALICGJ, 1f, IJNGEGFKAHO: false, -1, 0, new uint[2] { gunData.KBPLKHOKBIM, gunData.CNABKHFNNCE });
				Singleton<MessageSystemEx>.Instance.SendMessage(120007u, GMGBEMGBALK.AGFDCMAILDC.Video, _003C_003E4__this.LDIKKALICGJ);
			}, _003C_003E4__this.LDIKKALICGJ);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGachaDialogPanel, lCHDHKPOFMB);
		}

		internal void NOOOALGHLBA()
		{
			_003C_003E4__this.DHDDIAKBKOB();
			_003C_003E4__this.EIDPDFOLFJB();
		}
	}

	private RepeatedField<PGCEMCDNEJI> PBFMJFFHMKN = new RepeatedField<PGCEMCDNEJI>();

	private RepeatedField<PGCEMCDNEJI> NMADCNHILHG = new RepeatedField<PGCEMCDNEJI>();

	private int AIBKLOOECFL;

	private bool ILHKILMMMBA;

	private Action EHOPGDOEALH;

	private PGCEMCDNEJI EKFEKPBBOFK;

	private OIJFLKHENML GJKEAHFNCAC;

	private bool LDIKKALICGJ;

	private PCODPEIDJAH MELGHNJEAKL;

	private AnimatorStateInfo IDCGADDKJKE;

	private bool EKNLGADLNNF;

	private int LLHOLOLDGHL;

	private Action JOMAACOLCIK;

	private GameObject BMKJICOAPAN;

	private bool LMEKCMLJGGJ;

	private HashSet<uint> IOEJONFBMKK = new HashSet<uint>();

	private bool NGKDBDFLFAO;

	private Image HFDHCNKCJEO;

	private List<int> ICPAMOJIIHM = new List<int>();

	private bool MHEBOMKNJHD;

	private AJKNCHEJGEA HIBFGPGCGJK;

	private LuaBindingNew EBPOFLJGDIC;

	private Animator JODIKCJCEIP;

	private JumpToFrame DDBLGOFOJJE;

	private Animator LLPLFKIIEEE;

	private Animator MELKMDAJPCD;

	private RectTransform ALDJPLFBEFC;

	private RectTransform OGOJLFGNLMM;

	private RectTransform HPPEEMAPCCK;

	private RectTransform PKLKLICHFGG;

	private JumpToFrame IIGLOELJEDL;

	private Button GDAFPBPJKPG;

	private RectTransform HCNFKODHECA;

	private RectTransform CLBCJMKJDEP;

	private RectTransform ODPNMAGHCNP;

	private RectTransform MNDNKFNBEOM;

	private RectTransform MJJBMAJLNCM;

	private RectTransform DGKPIKPAONF;

	private RectTransform MDDPAHNADCB;

	private RectTransform HFKOONJAHGM;

	private Animator FMJKICAOABM;

	private UIAudioComponent MCNBCHODAPN;

	private RectTransform LAAFPKIIJNJ;

	private Image MCDNEPNODIM;

	private Image HNOOCDCPCFI;

	private RectTransform DLIGGJMAEEP;

	private RectTransform OKEOAAEFLHP;

	private RectTransform KIMLILFCADK;

	private TextFit ICIKGBPPLFH;

	private Text KKCAKFGEILN;

	private Text AMGBAIAJHDC;

	private Image FOBCCEGPHCE;

	private Animator LDOMLLJMCKI;

	private UIAudioComponent FLALJHHMHLH;

	private RectTransform KFNGKILPOML;

	private Image PIHHNALLFAB;

	private RectTransform LODGMPIEMJL;

	private Text KLDJONFHKHM;

	private Text CJCHBGKAHCO;

	private Image JIAHOEPHKNA;

	private Image JBDCAOMKPFF;

	private Text JOOFEJIOFPO;

	[CompilerGenerated]
	private void EBOEFBPANBG(object BPHHALPPCME)
	{
		HIBFGPGCGJK = null;
		LBCCEJJHPBL();
	}

	[CompilerGenerated]
	private void LKAMJJFCHJB(object BPHHALPPCME)
	{
		LLPLFKIIEEE.SetInteger("Color", LLHOLOLDGHL);
	}

	protected override void CBNHIAGIGNK()
	{
		base.CBNHIAGIGNK();
	}

	private void ONAPJFMEIFD(PCODPEIDJAH KHPNDKKKENF)
	{
		JOABFPGNIFP CS_0024_003C_003E8__locals24 = new JOABFPGNIFP();
		CS_0024_003C_003E8__locals24.gunData = KHPNDKKKENF;
		CS_0024_003C_003E8__locals24._003C_003E4__this = this;
		MELGHNJEAKL = CS_0024_003C_003E8__locals24.gunData;
		CLHFHGJABNF dataById = LKPKEOCIFAI.DBHBPOIKAPB.GetDataById(CS_0024_003C_003E8__locals24.gunData.HFEHAIICHFN);
		NJEACMNLNFB dataById2 = LKPKEOCIFAI.POFLOCECNIK.GetDataById(CS_0024_003C_003E8__locals24.gunData.NLICOIEBJDC);
		KKCAKFGEILN.text = CS_0024_003C_003E8__locals24.gunData.LOFOELMBDBM.EFBNCCHMFCE;
		MCDNEPNODIM.sprite = APCFNMEIDEM.CEDEKFNOHFJ(CS_0024_003C_003E8__locals24.gunData.CLPIBAHMDDP);
		if (dataById.PKALNCLNKHM != "")
		{
			FOBCCEGPHCE.sprite = APCFNMEIDEM.DJPIJMGCPPB("GashaponPic/Img_GashaponSignature_" + dataById.PKALNCLNKHM);
		}
		ICIKGBPPLFH.text = CS_0024_003C_003E8__locals24.gunData.ACCIGPJMFCH.EFBNCCHMFCE;
		AMGBAIAJHDC.text = "/" + EOICOPLMKAL.GADCCEIEKJH(CS_0024_003C_003E8__locals24.gunData.IHCHOJFOAAJ);
		if (HFDHCNKCJEO != null)
		{
			HFDHCNKCJEO.sprite = APCFNMEIDEM.EHPGOAAHIPF(dataById2.HJANMMINPGN);
		}
		LLPLFKIIEEE.SetInteger("Color", CS_0024_003C_003E8__locals24.gunData.LLHOLOLDGHL);
		OGOJLFGNLMM.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		DLIGGJMAEEP.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		LLPLFKIIEEE.ResetTrigger("FadeIn_2");
		HPPEEMAPCCK.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		EKNLGADLNNF = true;
		LLHOLOLDGHL = CS_0024_003C_003E8__locals24.gunData.LLHOLOLDGHL;
		JODIKCJCEIP.enabled = false;
		JOMAACOLCIK = () =>
		{
			if (CS_0024_003C_003E8__locals24.gunData.IBFFILGEKIN != "" && !CS_0024_003C_003E8__locals24._003C_003E4__this.BMKJICOAPAN.EJPJFEAICKE())
			{
				if (Singleton<FBMILMFLJFI>.Instance.OIFHJLCBDCL == OPAIOHOAACK.GunGetShowSSR)
				{
					Singleton<FBMILMFLJFI>.Instance.JJAHGOLEEGG().AGICNPHEBMM(DFANHDMDPNE: true);
				}
				CS_0024_003C_003E8__locals24._003C_003E4__this.HFKOONJAHGM.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
				OFEGJINKBAE.GOMIBGBNPOP lCHDHKPOFMB = new OFEGJINKBAE.GOMIBGBNPOP(CS_0024_003C_003E8__locals24.gunData, () =>
				{
					CS_0024_003C_003E8__locals24._003C_003E4__this.HFKOONJAHGM.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
					if (Singleton<FBMILMFLJFI>.Instance.OIFHJLCBDCL == OPAIOHOAACK.GunGetShowSSR)
					{
						Singleton<FBMILMFLJFI>.Instance.JJAHGOLEEGG().AGICNPHEBMM(DFANHDMDPNE: false);
					}
					PBFFJGGCJIH.LLCFHNLCHIG(CS_0024_003C_003E8__locals24.gunData.IBFFILGEKIN + ".usm", DMOMGLOICFB.eVideoPath, () =>
					{
						CS_0024_003C_003E8__locals24._003C_003E4__this.DHDDIAKBKOB();
						CS_0024_003C_003E8__locals24._003C_003E4__this.EIDPDFOLFJB();
					}, !CS_0024_003C_003E8__locals24._003C_003E4__this.LDIKKALICGJ, 1f, IJNGEGFKAHO: false, -1, 0, new uint[2]
					{
						CS_0024_003C_003E8__locals24.gunData.KBPLKHOKBIM,
						CS_0024_003C_003E8__locals24.gunData.CNABKHFNNCE
					});
					Singleton<MessageSystemEx>.Instance.SendMessage(120007u, GMGBEMGBALK.AGFDCMAILDC.Video, CS_0024_003C_003E8__locals24._003C_003E4__this.LDIKKALICGJ);
				}, CS_0024_003C_003E8__locals24._003C_003E4__this.LDIKKALICGJ);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGachaDialogPanel, lCHDHKPOFMB);
			}
		};
		if (BMKJICOAPAN != null)
		{
			JOMAACOLCIK();
			JOMAACOLCIK = null;
		}
	}

	[CompilerGenerated]
	private void JIGMKNGLGBB()
	{
		Singleton<KOOODOBOGBA>.Instance.GCMPDPMGDHN(this);
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIGachaSkipPanel, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		if (!ILHKILMMMBA)
		{
			Singleton<EEDEOLNDCFF>.Instance.EBPOEFEHLFC();
			Singleton<KOOODOBOGBA>.Instance.AJEOCGKFJEL();
		}
		if (LMEKCMLJGGJ)
		{
			Singleton<FBMILMFLJFI>.Instance.DKKLMFIKDFC();
			LMEKCMLJGGJ = false;
		}
		if (HIBFGPGCGJK != null)
		{
			HIBFGPGCGJK.OFCHJEBIIKP();
			HIBFGPGCGJK = null;
		}
		Singleton<MessageSystemEx>.Instance.RemoveListener(1215u, EDMOMFIAPFP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(120008u, IKHJIFKKNNN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(120009u, MCKPKPPBGHN);
	}

	private void DHDDIAKBKOB()
	{
		MLLNNPOCEDM.KLCJCELOAKB(JMIBAFKJDJF: true);
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.01f, (object BPHHALPPCME) =>
		{
			LLPLFKIIEEE.SetInteger("Color", LLHOLOLDGHL);
		});
		JODIKCJCEIP.enabled = true;
		JODIKCJCEIP.SetInteger("BGFadeIn", 0);
		HPPEEMAPCCK.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
		PKLKLICHFGG.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		LLPLFKIIEEE.ResetTrigger("FadeOut");
		LLPLFKIIEEE.Play("FadeIn_2");
		if (LDIKKALICGJ)
		{
			OGOJLFGNLMM.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		}
		else
		{
			OGOJLFGNLMM.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
			MELKMDAJPCD.ResetTrigger("FadeOut");
			MELKMDAJPCD.SetTrigger("FadeIn");
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(120007u, GMGBEMGBALK.AGFDCMAILDC.Info, LDIKKALICGJ);
	}

	private void GDFJOMOLFBK(EJNIMGOPKGL JPEAMCBKFNF)
	{
		LNGEBGIIBPH CS_0024_003C_003E8__locals17 = new LNGEBGIIBPH();
		CS_0024_003C_003E8__locals17._003C_003E4__this = this;
		CS_0024_003C_003E8__locals17.weaponData = JPEAMCBKFNF;
		CS_0024_003C_003E8__locals17.weaponTypeData = LKPKEOCIFAI.DDJCIOEBNLP.GetDataById(CS_0024_003C_003E8__locals17.weaponData.PAPJDGEPNMB);
		KLDJONFHKHM.text = CS_0024_003C_003E8__locals17.weaponData.LOFOELMBDBM.EFBNCCHMFCE;
		PIHHNALLFAB.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		APCFNMEIDEM.NAPOIKEJFPP("Icon/Weapon/" + CS_0024_003C_003E8__locals17.weaponData.NOAHFPNCGBI + "_1024", (string s, UnityEngine.Object o, object arg) =>
		{
			if (o != null)
			{
				CS_0024_003C_003E8__locals17._003C_003E4__this.PIHHNALLFAB.sprite = o as Sprite;
			}
			else
			{
				CS_0024_003C_003E8__locals17._003C_003E4__this.PIHHNALLFAB.sprite = APCFNMEIDEM.OMHIIHAEJCI(CS_0024_003C_003E8__locals17.weaponData.NOAHFPNCGBI);
			}
			CS_0024_003C_003E8__locals17._003C_003E4__this.PIHHNALLFAB.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
		});
		JIAHOEPHKNA.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		APCFNMEIDEM.NAPOIKEJFPP("Icon/GunTypeIcon/" + CS_0024_003C_003E8__locals17.weaponTypeData.HJANMMINPGN, (string s, UnityEngine.Object o, object arg) =>
		{
			if (o != null)
			{
				CS_0024_003C_003E8__locals17._003C_003E4__this.JIAHOEPHKNA.sprite = o as Sprite;
			}
			else
			{
				CS_0024_003C_003E8__locals17._003C_003E4__this.JIAHOEPHKNA.sprite = APCFNMEIDEM.GKAAFCCJKKI(CS_0024_003C_003E8__locals17.weaponTypeData.HJANMMINPGN);
			}
			CS_0024_003C_003E8__locals17._003C_003E4__this.JIAHOEPHKNA.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
		});
		CJCHBGKAHCO.text = "/" + CS_0024_003C_003E8__locals17.weaponTypeData.LOFOELMBDBM.EFBNCCHMFCE;
		LDOMLLJMCKI.SetInteger("Color", CS_0024_003C_003E8__locals17.weaponData.LLHOLOLDGHL);
		JODIKCJCEIP.SetInteger("BGFadeIn", 1);
		JODIKCJCEIP.Play("Weapon_FadeIn", 1, 0f);
		LDOMLLJMCKI.Play("FadeIn", 0, 0f);
	}

	private void JEJBLBDCFHK(int JFDBEBMJNEE = 0)
	{
		if (JFDBEBMJNEE == 1)
		{
			return;
		}
		if (ICPAMOJIIHM.Count == 0)
		{
			OFELCHAIOGD();
			return;
		}
		while (ICPAMOJIIHM.Count > 0 && PBFMJFFHMKN.Count - NMADCNHILHG.Count + 1 >= ICPAMOJIIHM.get_Item(0))
		{
			ICPAMOJIIHM.RemoveAt(0);
		}
		if (ICPAMOJIIHM.Count == 0)
		{
			OFELCHAIOGD();
			return;
		}
		while (PBFMJFFHMKN.Count - NMADCNHILHG.Count + 1 < ICPAMOJIIHM.get_Item(0))
		{
			NMADCNHILHG.RemoveAt(0);
		}
		if (NMADCNHILHG.Count > 0)
		{
			if (!MHEBOMKNJHD)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(120007u, GMGBEMGBALK.AGFDCMAILDC.None, false);
				CriWareAudioController.NIFKNICFMKK();
				HEIOIBOCHLK();
			}
			MHEBOMKNJHD = false;
		}
		else
		{
			OFELCHAIOGD();
		}
	}

	protected override void ALOHINJCNFG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*OpCode not supported: DebugBreak*/;
		((short[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/] = (short)/*Error near IL_0004: Stack underflow*/;
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void HPMKHHBEEJC(MapField<uint, uint> CBLCNGMBOAK)
	{
		foreach (KeyValuePair<uint, uint> item in CBLCNGMBOAK)
		{
			JBDCAOMKPFF.sprite = APCFNMEIDEM.JDOODAFMHIC(item.Key);
			JOOFEJIOFPO.text = $"+{item.Value}";
		}
	}

	private void MCKPKPPBGHN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		JEJBLBDCFHK();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		JODIKCJCEIP = EBPOFLJGDIC.GMBACJEEACH<Animator>("animator");
		DDBLGOFOJJE = EBPOFLJGDIC.GMBACJEEACH<JumpToFrame>("bgJump");
		LLPLFKIIEEE = EBPOFLJGDIC.GMBACJEEACH<Animator>("chrAnimator");
		MELKMDAJPCD = EBPOFLJGDIC.GMBACJEEACH<Animator>("extraGetAnimator");
		ALDJPLFBEFC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnSkip");
		OGOJLFGNLMM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ExtraGet");
		HPPEEMAPCCK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GunContent");
		PKLKLICHFGG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WeaponContent");
		IIGLOELJEDL = EBPOFLJGDIC.GMBACJEEACH<JumpToFrame>("weaponJump");
		GDAFPBPJKPG = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Close");
		HCNFKODHECA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WhiteMask1");
		CLBCJMKJDEP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WhiteMask2");
		ODPNMAGHCNP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BlackMask1");
		MNDNKFNBEOM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BlackMask2");
		MJJBMAJLNCM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Vignetting1");
		DGKPIKPAONF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Vignetting2");
		MDDPAHNADCB = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WhiteMask");
		HFKOONJAHGM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BlackMask");
		FMJKICAOABM = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Chr");
		MCNBCHODAPN = EBPOFLJGDIC.GMBACJEEACH<UIAudioComponent>("mAudio_Chr");
		LAAFPKIIJNJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Chr");
		MCDNEPNODIM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ChrAvatar");
		HNOOCDCPCFI = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ChrIconLeft");
		DLIGGJMAEEP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChrDialogBox");
		OKEOAAEFLHP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChrDuty");
		KIMLILFCADK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ChrNew");
		ICIKGBPPLFH = EBPOFLJGDIC.GMBACJEEACH<TextFit>("mText_ChrContent");
		KKCAKFGEILN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ChrName");
		AMGBAIAJHDC = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ChrType");
		FOBCCEGPHCE = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Pic");
		LDOMLLJMCKI = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Weapon");
		FLALJHHMHLH = EBPOFLJGDIC.GMBACJEEACH<UIAudioComponent>("mAudio_Weapon");
		KFNGKILPOML = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Weapon");
		PIHHNALLFAB = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_WeaponIcon");
		LODGMPIEMJL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_WeaponNew");
		KLDJONFHKHM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_WeaponName");
		CJCHBGKAHCO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_WeaponType");
		JIAHOEPHKNA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_WeaponType");
		JBDCAOMKPFF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ExtraIcon");
		JOOFEJIOFPO = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ExtraNum");
	}

	private void IKHJIFKKNNN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DKMPBDOFJNA.PGLIFEADPLM != null)
		{
			switch ((GMGBEMGBALK.AGFDCMAILDC)DKMPBDOFJNA.PGLIFEADPLM)
			{
			case GMGBEMGBALK.AGFDCMAILDC.Info:
				DNFHDMLGKPE();
				break;
			case GMGBEMGBALK.AGFDCMAILDC.Video:
				DNFHDMLGKPE();
				break;
			}
		}
	}

	private void EDMOMFIAPFP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		MLLNNPOCEDM.KLCJCELOAKB(JMIBAFKJDJF: true);
		NGKDBDFLFAO = false;
		GAHGHHKFNIL();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		DOMLIONKEHL dOMLIONKEHL = MMCIMBBDCPD.CEGOMBCLFEM as DOMLIONKEHL;
		PBFMJFFHMKN.Clear();
		foreach (PGCEMCDNEJI item in dOMLIONKEHL.NBGJBKAKGMN)
		{
			PBFMJFFHMKN.Add(item);
		}
		NMADCNHILHG = dOMLIONKEHL.NBGJBKAKGMN;
		AIBKLOOECFL = dOMLIONKEHL.DCLJEBEKAKP;
		ILHKILMMMBA = dOMLIONKEHL.AMKFJDHFNHE;
		EHOPGDOEALH = dOMLIONKEHL.MKCHHNAHDHC;
		CABFAEFNFJI();
		PEFEECLIDJG();
		MDDPAHNADCB.gameObject.KLCJCELOAKB(!ILHKILMMMBA);
		IOEJONFBMKK.Clear();
		if (!ILHKILMMMBA)
		{
			GMGBEMGBALK.EAOPHKOBHBM lCHDHKPOFMB = new GMGBEMGBALK.EAOPHKOBHBM(GMGBEMGBALK.AGFDCMAILDC.None, null, null, 0, NMADCNHILHG);
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGachaSkipPanel, lCHDHKPOFMB, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		}
		ScrollListChild component = OKEOAAEFLHP.GetComponent<ScrollListChild>();
		if (component != null)
		{
			Transform transform = component.GHHMGPGKEBD();
			HFDHCNKCJEO = transform.Find("Img_DutyIcon")?.GetComponent<Image>();
		}
		Singleton<FBMILMFLJFI>.Instance.NBFMCEFFAPD((GameObject BPHHALPPCME) =>
		{
			LMEKCMLJGGJ = true;
			CLBCJMKJDEP.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
			MNDNKFNBEOM.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
			DGKPIKPAONF.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
			BMKJICOAPAN = BPHHALPPCME;
			OPAIOHOAACK oPAIOHOAACK = Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB.OCBKAFDGGAJ();
			if (oPAIOHOAACK == OPAIOHOAACK.Gacha || oPAIOHOAACK == OPAIOHOAACK.HallScene)
			{
				SceneManager.SetActiveScene(BPHHALPPCME.scene);
			}
			if (JOMAACOLCIK != null)
			{
				JOMAACOLCIK();
				JOMAACOLCIK = null;
			}
		});
		GNGGGBJBAFK();
	}

	private void GAHGHHKFNIL()
	{
		if (EKFEKPBBOFK == null)
		{
			return;
		}
		HPPEEMAPCCK.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		PKLKLICHFGG.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		if (GJKEAHFNCAC.PAPJDGEPNMB == 10)
		{
			HPPEEMAPCCK.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
			PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GJKEAHFNCAC.FJOHFBDLKDH[0]);
			LDIKKALICGJ = Singleton<BJMKLHLNMJL>.Instance.JOHFAKLCDEM((uint)GJKEAHFNCAC.PAPJDGEPNMB, dataById.IHCHOJFOAAJ, LBPHALIGJNP: true);
			ONAPJFMEIFD(dataById);
			if (!LDIKKALICGJ)
			{
				HPMKHHBEEJC(dataById.ANJHFKGDCFP);
			}
			KIMLILFCADK.gameObject.KLCJCELOAKB(LDIKKALICGJ);
			OGOJLFGNLMM.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
			Singleton<MessageSystemEx>.Instance.SendMessage(120007u, GMGBEMGBALK.AGFDCMAILDC.Info, LDIKKALICGJ);
		}
		else
		{
			if (GJKEAHFNCAC.PAPJDGEPNMB != 20)
			{
				return;
			}
			PKLKLICHFGG.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
			EJNIMGOPKGL dataById2 = LKPKEOCIFAI.DGINJBPBGEM.GetDataById(GJKEAHFNCAC.FJOHFBDLKDH[0]);
			GDFJOMOLFBK(dataById2);
			LDIKKALICGJ = Singleton<BJMKLHLNMJL>.Instance.JOHFAKLCDEM((uint)GJKEAHFNCAC.PAPJDGEPNMB, dataById2.IHCHOJFOAAJ, !ILHKILMMMBA) && !IOEJONFBMKK.Contains(dataById2.IHCHOJFOAAJ);
			IOEJONFBMKK.Add(dataById2.IHCHOJFOAAJ);
			LODGMPIEMJL.gameObject.KLCJCELOAKB(LDIKKALICGJ);
			OGOJLFGNLMM.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
			Singleton<MessageSystemEx>.Instance.SendMessage(120007u, GMGBEMGBALK.AGFDCMAILDC.Info, LDIKKALICGJ);
			if (!ILHKILMMMBA)
			{
				List<PGCEMCDNEJI> list = Singleton<EEDEOLNDCFF>.Instance.HEEFPLBGCEH();
				if (list.Count > 0 && list.get_Item(0).MDDFBDBEDLO != 0)
				{
					PDOCNHDPILG.DPKEEBEJHHK(EKFEKPBBOFK.HFECNFHCGGM, 1);
				}
			}
		}
	}

	[CompilerGenerated]
	private void EEFAPNAHBHE(GameObject BPHHALPPCME)
	{
		LMEKCMLJGGJ = true;
		CLBCJMKJDEP.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
		MNDNKFNBEOM.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		DGKPIKPAONF.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		BMKJICOAPAN = BPHHALPPCME;
		OPAIOHOAACK oPAIOHOAACK = Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB.OCBKAFDGGAJ();
		if (oPAIOHOAACK == OPAIOHOAACK.Gacha || oPAIOHOAACK == OPAIOHOAACK.HallScene)
		{
			SceneManager.SetActiveScene(BPHHALPPCME.scene);
		}
		if (JOMAACOLCIK != null)
		{
			JOMAACOLCIK();
			JOMAACOLCIK = null;
		}
	}

	private void LBCCEJJHPBL()
	{
		if (Singleton<FBMILMFLJFI>.Instance.JJAHGOLEEGG() == null)
		{
			LoggerHelper.Error("[扭蛋] GunGetScene is loading！");
			HIBFGPGCGJK = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object BPHHALPPCME) =>
			{
				HIBFGPGCGJK = null;
				LBCCEJJHPBL();
			});
			return;
		}
		EKFEKPBBOFK = NMADCNHILHG[0];
		GJKEAHFNCAC = HOMJKCMHFCE.OMFPOKKFHHO(EKFEKPBBOFK.HFECNFHCGGM);
		if (GJKEAHFNCAC.PAPJDGEPNMB == 20 && GJKEAHFNCAC.LLHOLOLDGHL >= 5)
		{
			LDIKKALICGJ = Singleton<BJMKLHLNMJL>.Instance.JOHFAKLCDEM(20u, EKFEKPBBOFK.HFECNFHCGGM, !ILHKILMMMBA);
			Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(OPAIOHOAACK.GunGetShowSSR);
			Singleton<FBMILMFLJFI>.Instance.JJAHGOLEEGG().CHPFEGCIMAP(EKFEKPBBOFK.HFECNFHCGGM);
			NGKDBDFLFAO = true;
			Singleton<MessageSystemEx>.Instance.SendMessage(120007u, GMGBEMGBALK.AGFDCMAILDC.WeaponShow, LDIKKALICGJ);
		}
		else
		{
			MLLNNPOCEDM.KLCJCELOAKB(JMIBAFKJDJF: true);
			GAHGHHKFNIL();
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
	}

	protected override void EHGDEJNJBGA()
	{
		base.EHGDEJNJBGA();
		Singleton<KOOODOBOGBA>.Instance.CFPLPPJHHFG(NMBFAHLNFFF: true);
	}

	private void GNGGGBJBAFK()
	{
		ICPAMOJIIHM.Clear();
		MHEBOMKNJHD = false;
		HashSet<uint> hashSet = new HashSet<uint>();
		for (int i = 0; i < PBFMJFFHMKN.Count; i++)
		{
			PGCEMCDNEJI pGCEMCDNEJI = PBFMJFFHMKN[i];
			uint num = pGCEMCDNEJI.HFECNFHCGGM;
			OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(num);
			if (pGCEMCDNEJI.MBDABOECGJH != 0)
			{
				if (oIJFLKHENML.PAPJDGEPNMB == 10)
				{
					ICPAMOJIIHM.Add(i + 1);
				}
				else if (oIJFLKHENML.PAPJDGEPNMB == 20 && Singleton<BJMKLHLNMJL>.Instance.JOHFAKLCDEM((uint)oIJFLKHENML.PAPJDGEPNMB, num) && !hashSet.Contains(num))
				{
					ICPAMOJIIHM.Add(i + 1);
					hashSet.Add(num);
				}
			}
		}
		if (AIBKLOOECFL > 0)
		{
			MHEBOMKNJHD = AIBKLOOECFL != 1;
			JEJBLBDCFHK(AIBKLOOECFL);
		}
	}

	private void PEFEECLIDJG()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1215u, EDMOMFIAPFP);
		Singleton<MessageSystemEx>.Instance.AddListener(120008u, IKHJIFKKNNN);
		Singleton<MessageSystemEx>.Instance.AddListener(120009u, MCKPKPPBGHN);
	}

	protected override float JOAAKFCOFED()
	{
		return 0.01f;
	}

	private void DNFHDMLGKPE()
	{
		CLBCJMKJDEP.gameObject.KLCJCELOAKB(JMIBAFKJDJF: false);
		MNDNKFNBEOM.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
		DGKPIKPAONF.gameObject.KLCJCELOAKB(JMIBAFKJDJF: true);
		EKNLGADLNNF = false;
		NMADCNHILHG.RemoveAt(0);
		if (NMADCNHILHG.Count > 0)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(120007u, GMGBEMGBALK.AGFDCMAILDC.None, false);
			CriWareAudioController.NIFKNICFMKK();
			HEIOIBOCHLK();
		}
		else
		{
			OFELCHAIOGD();
		}
	}

	public AFLGNMIKNBO(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
	}

	private void OFELCHAIOGD()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(120007u, GMGBEMGBALK.AGFDCMAILDC.None, false);
		if (ILHKILMMMBA)
		{
			MMLBDFBPCML.FJJFEFPANIN lCHDHKPOFMB = new MMLBDFBPCML.FJJFEFPANIN(PBFMJFFHMKN, () =>
			{
				Singleton<KOOODOBOGBA>.Instance.GCMPDPMGDHN(this);
				Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIGachaSkipPanel, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
			});
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGachaResultPanel, lCHDHKPOFMB);
		}
		else
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(LODPNJFOIBN.UIGachaSkipPanel, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		}
		if (EHOPGDOEALH != null)
		{
			EHOPGDOEALH();
		}
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		MLLNNPOCEDM.KLCJCELOAKB(JMIBAFKJDJF: false);
		LBCCEJJHPBL();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
	}
}
