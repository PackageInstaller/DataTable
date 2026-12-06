using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class POPKBANMAOD
{
	[CompilerGenerated]
	private sealed class HLNJKNHMMLG
	{
		public POPKBANMAOD _003C_003E4__this;

		public bool visible;

		public HLNJKNHMMLG()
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

		internal void NOOBFJMCAJK(object o)
		{
			_003C_003E4__this.BIFPCONEBHA = null;
			if (!(_003C_003E4__this.EIIKAIMCBPC == null))
			{
				_003C_003E4__this.EIIKAIMCBPC.ResetTrigger("FadeIn");
				_003C_003E4__this.EIIKAIMCBPC.ResetTrigger("Fadeout");
				_003C_003E4__this.EIIKAIMCBPC.SetTrigger(visible ? "FadeIn" : "Fadeout");
			}
		}
	}

	[CompilerGenerated]
	private sealed class BFJKLPFFOFH
	{
		public POPKBANMAOD _003C_003E4__this;

		public uint skillId;

		internal void DIDDDNMBIGL()
		{
			_003C_003E4__this.PJAOMOFEDDP(skillId);
		}

		public BFJKLPFFOFH()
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
	private sealed class NGHGKPDDGPD
	{
		public uint clickSkillId;

		public POPKBANMAOD _003C_003E4__this;

		public NGHGKPDDGPD()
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

		internal void EJABBPKNAHA()
		{
			_003C_003E4__this.PJAOMOFEDDP(clickSkillId);
		}
	}

	[CompilerGenerated]
	private sealed class LGKJADBDANE
	{
		public POPKBANMAOD _003C_003E4__this;

		public ulong weaponUuid;

		public LGKJADBDANE()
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

		internal void HBAAHNFFAGE(int ret)
		{
			if (ret == -1000001)
			{
				_003C_003E4__this.LIHDKKBMBOD(weaponUuid);
			}
		}
	}

	private const string PEALMGMDJJF = "ESWeaponDetails_PartsAdditionVisible";

	private const uint HFOOJDFMAOC = 3u;

	public Action CEAAEIMIPFJ;

	public Action FDHOBMBJAFA;

	private uint GLMHFKJLMDP;

	private uint MPEHBAAAEGM;

	private uint BOKICILJFFG;

	private bool COEKAGFMAMN;

	private bool GJPMDDPMKDK;

	private UIWeaponModelParameters ADLKMGNCJNE;

	private readonly List<EGONJEGNNMP> NMIGDIACBMN = new List<EGONJEGNNMP>();

	private BJAGCONLNCK LJDFIKFOOBM;

	private EFABNLHEGMB GADGLCEEBEA;

	private KPMLGEEGNFP JHECIMBMKEC;

	private readonly List<KPMLGEEGNFP> JMNHECCBMEA = new List<KPMLGEEGNFP>();

	private bool DHELDLMJGMM;

	private AJKNCHEJGEA BIFPCONEBHA;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild LHHKFIFMPCB;

	private RectTransform DODAPLABOAF;

	private RectTransform JODBIBIHGOG;

	private RectTransform HIFAAOEDGHH;

	private RectTransform KMAAMMFBINM;

	private Text KLDJONFHKHM;

	private Image JOHIBGPDAMP;

	private Text KKCAKFGEILN;

	private Image OMOEOENHHBM;

	private GFButton DLGIJCBELIG;

	private Animator EIIKAIMCBPC;

	private GFButton DIAKDMMHKAE;

	private GFButton FAONOMHIOGC;

	private RectTransform AELAHPJHGMK;

	private RectTransform PMEBGIFNHIC;

	private Text OACFIOBAAIG;

	private GFButton JMKCOEHFBMP;

	private Image HJBMDJCFMCO;

	private Image KNEPLADMJJJ;

	private Image JFKBBCKJPND;

	private ScrollListChild DJCFMLCCOMG;

	private RectTransform HKEPNKIGGFK;

	private Button NOMEBDLKBKE;

	private Button MCKMLCMGICI;

	private RectTransform PFPFNGBICHF;

	private RectTransform GDLMBHBIEKA;

	private RectTransform HDNOCBKKKCH;

	private RectTransform DLKGNKNFGEA;

	private RectTransform OMMJMEOFBCC;

	private RectTransform PJLDELBBJOG;

	private Button FCECPNLLAIL;

	private RectTransform HALELKEENON;

	private Text FPPDNJLJJCP;

	private Text OMPLNECBMCD;

	private ScrollListChild JEPMALEIKPP;

	private ScrollListChild CACJNBKJEFM;

	private ScrollListChild KCFMOFNMFCF;

	private Animator KNLOEPNJDIK;

	private Button OEEINHEOHNM;

	private RectTransform MELKGOIMPBC;

	private Image HJJFKAAPBBD;

	private GFButton EOANKJIDJMN;

	private RectTransform GNFHEGJOLAO;

	private RectTransform ICDKFIIDHPI;

	private RectTransform LBJAMBJGDIO;

	private RectTransform EMPNLEGFMKA;

	private RectTransform OFCBCPLJACP;

	private RectTransform KCGIKAENBEF;

	private HFGECEDBIFI IADCFBGBEMO => Singleton<FBMILMFLJFI>.Instance.FCEJBCNIDFE(OPAIOHOAACK.DarKovTeamShow) as HFGECEDBIFI;

	public uint HHKIACNNHCK => MPEHBAAAEGM;

	public uint OMPKIALFHKL => GLMHFKJLMDP;

	private void OICBBCENBPF(uint EICKOKPLAJM, bool HHGKMHNIIMN)
	{
		if (EICKOKPLAJM == 0)
		{
			return;
		}
		if (MHJIIPMGNOD.PHGDEAIPMMI(EICKOKPLAJM))
		{
			MHJIIPMGNOD.EBBLGNNJMOO(EICKOKPLAJM);
			GJPJBFNJBPK();
		}
		if (MPEHBAAAEGM == EICKOKPLAJM)
		{
			if (HHGKMHNIIMN)
			{
				AIFJJKOPINP();
			}
			FIAJMGNDGGP(EICKOKPLAJM);
			CEAAEIMIPFJ?.Invoke();
			return;
		}
		foreach (EGONJEGNNMP item in NMIGDIACBMN)
		{
			item.PHDHBNPCAKB(item.EICKOKPLAJM == EICKOKPLAJM);
		}
		bool num = MPEHBAAAEGM != 0 && MPEHBAAAEGM != EICKOKPLAJM;
		MPEHBAAAEGM = EICKOKPLAJM;
		if (HHGKMHNIIMN)
		{
			AIFJJKOPINP();
		}
		FIAJMGNDGGP(EICKOKPLAJM);
		CEAAEIMIPFJ?.Invoke();
		if (num)
		{
			OHLDDIEAHLK();
			FDHOBMBJAFA?.Invoke();
		}
	}

	private void CHICFMHCLIP()
	{
		if (DIAKDMMHKAE != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(DIAKDMMHKAE).onClick = (GameObject BPHHALPPCME) =>
			{
				NMLFKHCMGIA(KGLHBNLBMMA: true);
			};
		}
		if (FAONOMHIOGC != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(FAONOMHIOGC).onClick = (GameObject BPHHALPPCME) =>
			{
				NMLFKHCMGIA(KGLHBNLBMMA: false);
			};
		}
		NMLFKHCMGIA(DGFKLNODEAM(), IBDDEPCJOAK: false);
	}

	private void HBGFLAGDGBM()
	{
		LGKJADBDANE CS_0024_003C_003E8__locals5 = new LGKJADBDANE();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		if (GLMHFKJLMDP == 0 || MPEHBAAAEGM == 0)
		{
			return;
		}
		NJEDNGHNLKB nJEDNGHNLKB = Singleton<MHJIIPMGNOD>.Instance.MCCIABBBANE(MPEHBAAAEGM);
		if (nJEDNGHNLKB == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals5.weaponUuid = nJEDNGHNLKB.MEGFONCMLPG;
		NJEDNGHNLKB nJEDNGHNLKB2 = Singleton<MHJIIPMGNOD>.Instance.EGMHLHNBHIH(GLMHFKJLMDP)?.OKPIFHHGFAN;
		if (nJEDNGHNLKB2 != null && nJEDNGHNLKB2.LPPNHNIELOA != 0 && nJEDNGHNLKB2.PLOJGEPEHHL > 0)
		{
			if (!Singleton<MHJIIPMGNOD>.Instance.CIGKLEIKNEM(HJIDLMLOJGF.Bag, nJEDNGHNLKB2.LPPNHNIELOA, nJEDNGHNLKB2.PLOJGEPEHHL, HJIDLMLOJGF.WeaponBullet))
			{
				PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(2002047));
				return;
			}
			Singleton<MHJIIPMGNOD>.Instance.CFCAHOGICMM(nJEDNGHNLKB2, 0u, HJIDLMLOJGF.WeaponBullet, HJIDLMLOJGF.Bag, HBGEGBEDIFP: false, (int ret) =>
			{
				if (ret == -1000001)
				{
					CS_0024_003C_003E8__locals5._003C_003E4__this.LIHDKKBMBOD(CS_0024_003C_003E8__locals5.weaponUuid);
				}
			}, 0uL);
		}
		else
		{
			LIHDKKBMBOD(CS_0024_003C_003E8__locals5.weaponUuid);
		}
	}

	public void LKOLLIOIEBI()
	{
		DPKABIAPHAD();
	}

	private void BODDEDPMIFA()
	{
		if (!(JEPMALEIKPP == null) && JHECIMBMKEC == null)
		{
			if (CACJNBKJEFM != null)
			{
				CACJNBKJEFM.childItem.KJKHOEOBEPE(JLDANEKNAAH: false);
				CACJNBKJEFM.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
			JHECIMBMKEC = new KPMLGEEGNFP(JEPMALEIKPP.GHHMGPGKEBD());
		}
	}

	private unsafe CCLIEPEBJPB HKBNEAIHIGM(uint EICKOKPLAJM, uint JCLIANGLPBP = 0u)
	{
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected I8, but got Unknown
		//IL_000e: Invalid comparison between Unknown and I4
		if ((int)/*Error near IL_0004: Stack underflow*/ > -32)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ != /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((long[])/*Error near IL_0008: Stack underflow*/)[/*Error near IL_0008: Stack underflow*/] = /*Error near IL_0007: Stack underflow*/% /*Error near IL_0007: Stack underflow*/;
		if ((int)/*Error near IL_000d: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0010: Stack underflow*/ >= 4)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(int*)(nint)/*Error near IL_0011: Stack underflow*/;
		/*Error near IL_0011: Unknown opcode: 0x24*/;
	}

	private void BODIOIIBGBF(bool KGLHBNLBMMA)
	{
		HLNJKNHMMLG CS_0024_003C_003E8__locals8 = new HLNJKNHMMLG();
		CS_0024_003C_003E8__locals8._003C_003E4__this = this;
		CS_0024_003C_003E8__locals8.visible = KGLHBNLBMMA;
		JFPFHDOBAKB();
		if (EIIKAIMCBPC == null)
		{
			return;
		}
		BIFPCONEBHA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object o) =>
		{
			CS_0024_003C_003E8__locals8._003C_003E4__this.BIFPCONEBHA = null;
			if (!(CS_0024_003C_003E8__locals8._003C_003E4__this.EIIKAIMCBPC == null))
			{
				CS_0024_003C_003E8__locals8._003C_003E4__this.EIIKAIMCBPC.ResetTrigger("FadeIn");
				CS_0024_003C_003E8__locals8._003C_003E4__this.EIIKAIMCBPC.ResetTrigger("Fadeout");
				CS_0024_003C_003E8__locals8._003C_003E4__this.EIIKAIMCBPC.SetTrigger(CS_0024_003C_003E8__locals8.visible ? "FadeIn" : "Fadeout");
			}
		});
	}

	private void PDOBPLCHBFF(uint EICKOKPLAJM)
	{
		if (!(KLDJONFHKHM == null))
		{
			OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(EICKOKPLAJM);
			if (dataById != null)
			{
				KLDJONFHKHM.text = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
			}
		}
	}

	private void DNNJGNDEJAL(uint EICKOKPLAJM, bool BDMDNPEEJEE, bool CBALGBINBKB)
	{
		HILCANFEOJL();
		CACJNBKJEFM.KJKHOEOBEPE(BDMDNPEEJEE);
		if (!BDMDNPEEJEE || CACJNBKJEFM == null)
		{
			return;
		}
		CKDBDGAELKE dataById = LKPKEOCIFAI.LJMPJECCEHB.GetDataById(EICKOKPLAJM, ignoreEmpty: true);
		RepeatedField<uint> repeatedField = dataById?.BBPAAABFDGM;
		if (repeatedField == null || repeatedField.Count == 0)
		{
			return;
		}
		uint num = 0u;
		NJEDNGHNLKB nJEDNGHNLKB = Singleton<MHJIIPMGNOD>.Instance.MCCIABBBANE(EICKOKPLAJM);
		if (nJEDNGHNLKB?.PEHCALJNMGF != null)
		{
			num = nJEDNGHNLKB.PEHCALJNMGF.MLCJMJCOHCL;
		}
		for (int i = 0; i < repeatedField.Count; i++)
		{
			NGHGKPDDGPD CS_0024_003C_003E8__locals4 = new NGHGKPDDGPD();
			CS_0024_003C_003E8__locals4._003C_003E4__this = this;
			uint num2 = repeatedField[i];
			uint num3 = 0u;
			if (dataById.MHDKLCMDDBA != null && i < dataById.MHDKLCMDDBA.Count)
			{
				num3 = dataById.MHDKLCMDDBA[i];
			}
			bool flag = !CBALGBINBKB && (num3 == 0 || Singleton<FOPPEEBGHKL>.Instance.ONFNJBPPOMK(num3));
			bool gNBHCCKEFNG = flag && num != 0 && num == num2;
			CS_0024_003C_003E8__locals4.clickSkillId = num2;
			KPMLGEEGNFP kPMLGEEGNFP = new KPMLGEEGNFP(CACJNBKJEFM.GHHMGPGKEBD());
			kPMLGEEGNFP.PKBKGFGNFBL(num2, !flag, gNBHCCKEFNG, () =>
			{
				CS_0024_003C_003E8__locals4._003C_003E4__this.PJAOMOFEDDP(CS_0024_003C_003E8__locals4.clickSkillId);
			}, GBNIFOIEFBI: true);
			JMNHECCBMEA.Add(kPMLGEEGNFP);
		}
	}

	public void MGOPHNFALDN(uint AJKCLLCOBJB)
	{
		if (AJKCLLCOBJB != 0 && AJKCLLCOBJB != GLMHFKJLMDP)
		{
			PKBKGFGNFBL(AJKCLLCOBJB);
			FDHOBMBJAFA?.Invoke();
			CEAAEIMIPFJ?.Invoke();
		}
	}

	private void EGJACJLPIGE(uint EICKOKPLAJM)
	{
		if (LJDFIKFOOBM != null)
		{
			NJEDNGHNLKB nJEDNGHNLKB = Singleton<MHJIIPMGNOD>.Instance.MCCIABBBANE(EICKOKPLAJM);
			if (nJEDNGHNLKB == null)
			{
				nJEDNGHNLKB = new NJEDNGHNLKB
				{
					LPPNHNIELOA = EICKOKPLAJM,
					PLOJGEPEHHL = 1
				};
			}
			LJDFIKFOOBM.LLKKLGIOMMI(nJEDNGHNLKB, IIHJOOOFPJD.FDODPNKJOIB.AdvanceGun, null, null);
			LJDFIKFOOBM.EGOFGKOKMDB(KGLHBNLBMMA: false);
			LJDFIKFOOBM.EHJEPNPMMLJ(KGLHBNLBMMA: false);
			LJDFIKFOOBM.GIOFLMPDLKM(KGLHBNLBMMA: false);
			LJDFIKFOOBM.GHLDBMEJCLN(KGLHBNLBMMA: false);
		}
	}

	public void BAIOJFFPONF()
	{
		OABCLMNGAPE(KGLHBNLBMMA: false);
	}

	private void IPHHABCGBED(uint EICKOKPLAJM)
	{
		if (!(FPPDNJLJJCP == null))
		{
			CKDBDGAELKE dataById = LKPKEOCIFAI.LJMPJECCEHB.GetDataById(EICKOKPLAJM, ignoreEmpty: true);
			int num = ((Singleton<MHJIIPMGNOD>.Instance.IFNJPNDEELF != null) ? Singleton<MHJIIPMGNOD>.Instance.IFNJPNDEELF.Count : 0);
			int num2 = ((dataById?.EFFEMOKMGEH != null) ? dataById.EFFEMOKMGEH.Count : 0);
			if (num < num2)
			{
				FPPDNJLJJCP.text = $"<color=#FF6637>{num}</color>/{num2}";
			}
			else
			{
				FPPDNJLJJCP.text = $"{num}/{num2}";
			}
		}
	}

	[CompilerGenerated]
	private void DLKBFFLOEBO(GameObject BPHHALPPCME)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESWeaponLvUpWindowDialog, new IMEOODLKAGA.GONFDDBMHLP
		{
			EICKOKPLAJM = MPEHBAAAEGM,
			GLMHFKJLMDP = GLMHFKJLMDP,
			AODAODMGHCN = GDHFCIODHMD
		});
	}

	private void KIKKGLGFMJE()
	{
		if (!(HKEPNKIGGFK == null))
		{
			LJDFIKFOOBM = new BJAGCONLNCK(HKEPNKIGGFK);
			HKEPNKIGGFK.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	private void OAJEIDIMEAC(uint EICKOKPLAJM)
	{
		CHJLEOIHEEN(EICKOKPLAJM);
		EGJACJLPIGE(EICKOKPLAJM);
	}

	private void GJPJBFNJBPK()
	{
		for (int i = 0; i < NMIGDIACBMN.Count; i++)
		{
			NMIGDIACBMN.get_Item(i).JMIMJLGFKGJ();
		}
		NPFNIPMDBEL();
	}

	private void NIABDMMMDAG()
	{
		bool jLDANEKNAAH = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.DarkovWeaponLevel);
		GNFHEGJOLAO.KJKHOEOBEPE(jLDANEKNAAH);
		ICDKFIIDHPI.KJKHOEOBEPE(jLDANEKNAAH);
		LBJAMBJGDIO.KJKHOEOBEPE(jLDANEKNAAH);
		EMPNLEGFMKA.KJKHOEOBEPE(jLDANEKNAAH);
	}

	public bool CMAPBAOODNH()
	{
		if (MPEHBAAAEGM == 0)
		{
			return false;
		}
		AFNLIALJFKH dataById = LKPKEOCIFAI.DKDJNIMAIJM.GetDataById(MPEHBAAAEGM, ignoreEmpty: true);
		if (dataById == null)
		{
			return false;
		}
		if (IADCFBGBEMO != null)
		{
			return IADCFBGBEMO.FDPEGNDMBKL(dataById.HPHLNJKNOOL);
		}
		return false;
	}

	private static void JGGNIBKOHIP(bool KGLHBNLBMMA)
	{
		PlayerPrefs.SetInt(PLJGBIAKEFH(), KGLHBNLBMMA ? 1 : 0);
		PlayerPrefs.Save();
	}

	private void HIGJDBBKKNG()
	{
		BOKICILJFFG = MPEHBAAAEGM;
		COEKAGFMAMN = true;
		GJPMDDPMKDK = IHLLHLJLGAL(MPEHBAAAEGM) == 0;
	}

	private void IIBLNPCBHIH(uint EICKOKPLAJM)
	{
		if (!Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.DarkovWeaponLevel) || !Singleton<MHJIIPMGNOD>.Instance.MAMFEAPPODC(EICKOKPLAJM))
		{
			PFPFNGBICHF.KJKHOEOBEPE(JLDANEKNAAH: false);
			GDLMBHBIEKA.KJKHOEOBEPE(JLDANEKNAAH: false);
			HDNOCBKKKCH.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		uint num = HEGFHAEKGFA(EICKOKPLAJM);
		NJEDNGHNLKB nJEDNGHNLKB = Singleton<MHJIIPMGNOD>.Instance.MCCIABBBANE(EICKOKPLAJM);
		uint num2 = ((nJEDNGHNLKB?.PEHCALJNMGF != null) ? nJEDNGHNLKB.PEHCALJNMGF.CBLHHMLLKCE : 0u);
		bool num3 = num != 0 && num2 >= num;
		bool flag = num != 0 && num2 < num;
		uint num4 = LKPKEOCIFAI.JIAIFKPNJCI.GetDataById(EICKOKPLAJM, ignoreEmpty: true)?.BMEIDPOBFAE ?? 0;
		bool flag2 = Singleton<MHJIIPMGNOD>.Instance.OIDHIDBPFNI(EICKOKPLAJM);
		bool flag3 = num3 && !flag2 && num4 >= 0 && num4 < 3;
		PFPFNGBICHF.KJKHOEOBEPE(flag);
		GDLMBHBIEKA.KJKHOEOBEPE(flag3);
		bool jLDANEKNAAH = (flag && MHJIIPMGNOD.APAEGMADBDC(EICKOKPLAJM)) || (flag3 && MHJIIPMGNOD.GPNOPFPDLFD(EICKOKPLAJM));
		HDNOCBKKKCH.KJKHOEOBEPE(jLDANEKNAAH);
	}

	private unsafe static uint HEGFHAEKGFA(uint EICKOKPLAJM)
	{
		//IL_0003: Invalid comparison between I4 and Unknown
		//IL_0045: Invalid comparison between Unknown and I4
		//IL_000c: Invalid comparison between Unknown and F4
		//IL_0048: Invalid comparison between Unknown and I8
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Invalid comparison between Unknown and I4
		//IL_0015->IL0048: Incompatible stack heights: 0 vs 1
		//IL_0046->IL0046: Incompatible stack heights: 5 vs 0
		long num;
		if (4 == (int)/*Error near IL_0001: ldloca 43 (out-of-bounds)*/)
		{
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (!((float)/*Error near IL_000e: Stack underflow*/ < 0.00015935063f))
			{
				if (/*Error near IL_0010: Stack underflow*/ >= /*Error near IL_0010: Stack underflow*/)
				{
					/*Error near IL_0024: Metadata token must be either a methoddef, memberref or methodspec*/;
				}
				if (/*Error near IL_0012: Stack underflow*/ <= /*Error near IL_0012: Stack underflow*/)
				{
					if ((int)/*Error near IL_0015: Stack underflow*/ < 4)
					{
						_ = 5;
						_ = null;
						/*Error near IL_0017: Metadata token must be either a methoddef, memberref or methodspec*/;
					}
					goto IL_0048;
				}
				*(_003F*)(nint)/*Error near IL_0034: Stack underflow*/ = /*Error near IL_0034: Stack underflow*/;
				_ = /*Error near IL_0036: Stack underflow*/% /*Error near IL_0034: Stack underflow*/;
				_ = 7;
				_ = 6214177071082388277L;
				_ = 7;
				_ = 840512306;
			}
			num = (long)/*Error near IL_0048: Stack underflow*/;
		}
		else
		{
			if ((int)/*Error near IL_0047: Stack underflow*/ < 3)
			{
				/*Error: Invalid branch target*/;
			}
			num = (long)/*Error near IL_0048: Stack underflow*/;
		}
		goto IL_0048;
		IL_0048:
		if ((long)/*Error near IL_004d: Stack underflow*/ <= num)
		{
			/*Error: Invalid branch target*/;
		}
		return (uint)/*Error near IL_004e: Stack underflow*/;
	}

	private void FIACAHDPHCC()
	{
		if (!(KCFMOFNMFCF == null) && GADGLCEEBEA == null)
		{
			GADGLCEEBEA = new EFABNLHEGMB(KCFMOFNMFCF.GHHMGPGKEBD());
			GADGLCEEBEA.AGHHMENBCAK(IDJOLHPECMD: true);
		}
	}

	private bool LLIODNIBKKP()
	{
		Dictionary<uint, GDHAKPPDOJN> dictionary = Singleton<MHJIIPMGNOD>.Instance?.MJBCLIGOCKL;
		if (dictionary == null)
		{
			return false;
		}
		foreach (KeyValuePair<uint, GDHAKPPDOJN> item in dictionary)
		{
			uint key = item.Key;
			if (key != 0 && key != GLMHFKJLMDP && MHJIIPMGNOD.EHKDFGMHFMF(key))
			{
				return true;
			}
		}
		return false;
	}

	private void JFPFHDOBAKB()
	{
		if (BIFPCONEBHA != null)
		{
			BIFPCONEBHA.OFCHJEBIIKP();
			BIFPCONEBHA = null;
		}
	}

	private void OICBBCENBPF(uint EICKOKPLAJM)
	{
		bool num = MPEHBAAAEGM != 0 && MPEHBAAAEGM != EICKOKPLAJM;
		OICBBCENBPF(EICKOKPLAJM, HHGKMHNIIMN: true);
		if (num)
		{
			CGBMGEDJEOK.GIHGGCIHBLK(1020036);
		}
	}

	private unsafe static uint IHLLHLJLGAL(uint EICKOKPLAJM)
	{
		//IL_0002: Expected Obj, but got I4
		//IL_000a: Invalid comparison between Unknown and Obj
		Unsafe.Write((void*)(nint)/*Error near IL_0002: Stack underflow*/, (object)4);
		if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0009: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		object obj = Unsafe.Read<object>((void*)(nint)/*Error near IL_000a: Stack underflow*/);
		if (Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_000c: Stack underflow*/) < Unsafe.As<object, UIntPtr>(ref obj))
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000c: Invalid branch target*/;
	}

	public void AIFJJKOPINP()
	{
		if (!COEKAGFMAMN && MPEHBAAAEGM != 0)
		{
			AFNLIALJFKH dataById = LKPKEOCIFAI.DKDJNIMAIJM.GetDataById(MPEHBAAAEGM);
			if (dataById != null)
			{
				uint eICKOKPLAJM = dataById.HPHLNJKNOOL;
				CKDBDGAELKE dataById2 = LKPKEOCIFAI.LJMPJECCEHB.GetDataById(MPEHBAAAEGM, ignoreEmpty: true);
				CCLIEPEBJPB gCJKPDLBMCJ = ((dataById2 == null) ? HKBNEAIHIGM(eICKOKPLAJM) : HKBNEAIHIGM(eICKOKPLAJM, dataById2.HPCACJFFBEO));
				UIWeaponModelParameters oIPNMIIEPGM = JFLACFJJPJJ(gCJKPDLBMCJ);
				IADCFBGBEMO?.AIFJJKOPINP(gCJKPDLBMCJ, oIPNMIIEPGM);
			}
		}
	}

	public void PKBKGFGNFBL(uint GLMHFKJLMDP, uint JJBCLCOGGMF = 0u, bool HHGKMHNIIMN = true)
	{
		this.GLMHFKJLMDP = GLMHFKJLMDP;
		OBOPBKDKHHB();
		GNPOLGCFCFN(LAPECPONGPF: true, JJBCLCOGGMF, HHGKMHNIIMN);
	}

	private void NOPIAMOMKLP(uint EICKOKPLAJM)
	{
		if (!(DODAPLABOAF == null))
		{
			bool flag = Singleton<MHJIIPMGNOD>.Instance.OIDHIDBPFNI(EICKOKPLAJM);
			bool flag2 = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.DarkovWeaponLevel);
			if (flag || !flag2)
			{
				DODAPLABOAF.KJKHOEOBEPE(JLDANEKNAAH: false);
				return;
			}
			uint num = LKPKEOCIFAI.JIAIFKPNJCI.GetDataById(EICKOKPLAJM, ignoreEmpty: true)?.BMEIDPOBFAE ?? 0;
			DODAPLABOAF.KJKHOEOBEPE(JLDANEKNAAH: true);
			JODBIBIHGOG.KJKHOEOBEPE(num >= 1);
			HIFAAOEDGHH.KJKHOEOBEPE(num >= 2);
			KMAAMMFBINM.KJKHOEOBEPE(num >= 3);
		}
	}

	public POPKBANMAOD(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		CHICFMHCLIP();
		KIKKGLGFMJE();
		FIACAHDPHCC();
		BODDEDPMIFA();
		if (DLGIJCBELIG != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(DLGIJCBELIG).onClick = (GameObject BPHHALPPCME) =>
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESWeaponLvExplainDialog, new PPPFPMJPBJI.APOPIEBBIBH
				{
					GLMHFKJLMDP = GLMHFKJLMDP,
					EICKOKPLAJM = MPEHBAAAEGM
				});
			};
		}
		if (MCKMLCMGICI != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(MCKMLCMGICI).onClick = (GameObject BPHHALPPCME) =>
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESWeaponLvUpWindowDialog, new IMEOODLKAGA.GONFDDBMHLP
				{
					EICKOKPLAJM = MPEHBAAAEGM,
					GLMHFKJLMDP = GLMHFKJLMDP,
					AODAODMGHCN = GDHFCIODHMD
				});
			};
		}
		if (NOMEBDLKBKE != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(NOMEBDLKBKE).onClick = (GameObject BPHHALPPCME) =>
			{
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESWeaponStarUpWindowDialog, new BOFKJJNDEHK.JCHDLALKKBM
				{
					EICKOKPLAJM = MPEHBAAAEGM,
					GLMHFKJLMDP = GLMHFKJLMDP,
					NMLEJEJOEKP = HIGJDBBKKNG,
					CDPNMIMEMFA = MAGNDPFPBMC
				});
			};
		}
		if (FCECPNLLAIL != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(FCECPNLLAIL).onClick = (GameObject BPHHALPPCME) =>
			{
				HBGFLAGDGBM();
			};
		}
		if (EOANKJIDJMN != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(EOANKJIDJMN).onClick = COPPBLPHCKG;
		}
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		LHHKFIFMPCB = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_WeaponList");
		DODAPLABOAF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpStarList");
		JODBIBIHGOG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Star1");
		HIFAAOEDGHH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Star2");
		KMAAMMFBINM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Star3");
		KLDJONFHKHM = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_WeaponName");
		JOHIBGPDAMP = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ChrHead");
		KKCAKFGEILN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ChrName");
		OMOEOENHHBM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_ChrQuality");
		DLGIJCBELIG = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Details");
		EIIKAIMCBPC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_GrpInfoDetails");
		DIAKDMMHKAE = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_DetailOpen");
		FAONOMHIOGC = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_DetailClose");
		AELAHPJHGMK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpPartsAdditionInfo");
		PMEBGIFNHIC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpDurability");
		OACFIOBAAIG = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Dur");
		JMKCOEHFBMP = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_DurDetails");
		HJBMDJCFMCO = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_MaxBar");
		KNEPLADMJJJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_DurabilityCurrentMax");
		JFKBBCKJPND = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_DurabilityCurrent");
		DJCFMLCCOMG = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_DurabilityTips");
		HKEPNKIGGFK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpListNew");
		NOMEBDLKBKE = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnStarUp");
		MCKMLCMGICI = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnLevelUp");
		PFPFNGBICHF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnLevelUp");
		GDLMBHBIEKA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnStarUp");
		HDNOCBKKKCH = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint");
		DLKGNKNFGEA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Lock");
		OMMJMEOFBCC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_AlreadyEquip");
		PJLDELBBJOG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_BtnEquip");
		FCECPNLLAIL = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnEquip");
		HALELKEENON = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_AdvanceProgress");
		FPPDNJLJJCP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_AdvanceGunNum");
		OMPLNECBMCD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TextSkill");
		JEPMALEIKPP = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpSkilMain");
		CACJNBKJEFM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpSkillSub");
		KCFMOFNMFCF = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpQualityItem");
		KNLOEPNJDIK = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Root");
		OEEINHEOHNM = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_RedPoint");
		MELKGOIMPBC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_AdvanceGun");
		HJJFKAAPBBD = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Quality");
		EOANKJIDJMN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_ChangeChr");
		GNFHEGJOLAO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpLeft");
		ICDKFIIDHPI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpQuality");
		LBJAMBJGDIO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ImgLine");
		EMPNLEGFMKA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpWeaponSkill");
		OFCBCPLJACP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpText");
		KCGIKAENBEF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPoint_Chr");
	}

	private static uint FIHMBGLGAMI(uint EKAICMDIJDF)
	{
		NHMAOOLKLMK dataById = LKPKEOCIFAI.OHPJOJFJNIA.GetDataById(EKAICMDIJDF, ignoreEmpty: true);
		if (dataById?.BJHIGAPDGBP == null)
		{
			return 0u;
		}
		uint num = 0u;
		uint result = 0u;
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			PPGOHCILCML dataById2 = LKPKEOCIFAI.JIAIFKPNJCI.GetDataById(dataById.BJHIGAPDGBP[i], ignoreEmpty: true);
			if (dataById2 != null)
			{
				AFNLIALJFKH dataById3 = LKPKEOCIFAI.DKDJNIMAIJM.GetDataById(dataById2.BJHIGAPDGBP, ignoreEmpty: true);
				if (dataById3 != null && dataById3.KNBHFLHNPHF != 0 && dataById2.BMEIDPOBFAE >= num)
				{
					num = dataById2.BMEIDPOBFAE;
					result = dataById3.KNBHFLHNPHF;
				}
			}
		}
		return result;
	}

	[CompilerGenerated]
	private void OGEFDIACILB(GameObject BPHHALPPCME)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESWeaponLvExplainDialog, new PPPFPMJPBJI.APOPIEBBIBH
		{
			GLMHFKJLMDP = GLMHFKJLMDP,
			EICKOKPLAJM = MPEHBAAAEGM
		});
	}

	[CompilerGenerated]
	private void LBABDJBCMHE(GameObject BPHHALPPCME)
	{
		HBGFLAGDGBM();
	}

	[CompilerGenerated]
	private void HCDELGNMDPJ(GameObject BPHHALPPCME)
	{
		NMLFKHCMGIA(KGLHBNLBMMA: true);
	}

	private void NMLFKHCMGIA(bool KGLHBNLBMMA, bool IBDDEPCJOAK = true)
	{
		if (IBDDEPCJOAK)
		{
			JGGNIBKOHIP(KGLHBNLBMMA);
		}
		AELAHPJHGMK.KJKHOEOBEPE(KGLHBNLBMMA);
		DIAKDMMHKAE.KJKHOEOBEPE(!KGLHBNLBMMA);
		FAONOMHIOGC.KJKHOEOBEPE(KGLHBNLBMMA);
		BODIOIIBGBF(KGLHBNLBMMA);
		if (KGLHBNLBMMA && MPEHBAAAEGM != 0)
		{
			OAJEIDIMEAC(MPEHBAAAEGM);
		}
	}

	private static string PLJGBIAKEFH()
	{
		return Singleton<AccountNetCmdHandler>.Instance.GKADDKCAKHN("ESWeaponDetails_PartsAdditionVisible");
	}

	private static bool DGFKLNODEAM()
	{
		return PlayerPrefs.GetInt(PLJGBIAKEFH(), 0) == 1;
	}

	private void DPKABIAPHAD()
	{
		if (DJCFMLCCOMG == null || !DJCFMLCCOMG.gameObject.activeSelf)
		{
			return;
		}
		if (DHELDLMJGMM)
		{
			DHELDLMJGMM = false;
		}
		else
		{
			if (!Input.GetMouseButtonUp(0))
			{
				return;
			}
			Camera cam = ((Singleton<KOOODOBOGBA>.Instance != null && Singleton<KOOODOBOGBA>.Instance.PKOABFKOMGC != null) ? Singleton<KOOODOBOGBA>.Instance.PKOABFKOMGC.worldCamera : null);
			RectTransform rectTransform = DJCFMLCCOMG.transform as RectTransform;
			if (!(rectTransform != null) || !RectTransformUtility.RectangleContainsScreenPoint(rectTransform, Input.mousePosition, cam))
			{
				RectTransform rectTransform2 = ((JMKCOEHFBMP != null) ? (JMKCOEHFBMP.transform as RectTransform) : null);
				if (!(rectTransform2 != null) || !RectTransformUtility.RectangleContainsScreenPoint(rectTransform2, Input.mousePosition, cam))
				{
					DJCFMLCCOMG.EJIOKCJNFOL(JMIBAFKJDJF: false);
				}
			}
		}
	}

	private void NDNGNNAAEJA(uint EICKOKPLAJM, int BPHDHMKLHNF)
	{
		if (DJCFMLCCOMG == null)
		{
			return;
		}
		CMEANPILAEG dataById = LKPKEOCIFAI.AAADHKPKHFM.GetDataById(EICKOKPLAJM);
		if (dataById == null || dataById.GFEEDLACBNG == 0)
		{
			return;
		}
		AFNLIALJFKH dataById2 = LKPKEOCIFAI.DKDJNIMAIJM.GetDataById(EICKOKPLAJM);
		if (dataById2 == null)
		{
			return;
		}
		int num = (int)dataById.GFEEDLACBNG;
		foreach (Transform item in DJCFMLCCOMG.transform)
		{
			if (item.gameObject.activeSelf && !(item.transform.GetComponent<Image>() != null) && !(item.transform.GetComponent<RawImage>() != null))
			{
				UnityEngine.Object.Destroy(item.gameObject);
			}
		}
		new CPNAKADKNGE(DJCFMLCCOMG.GHHMGPGKEBD()).MEGBENKDIPG(KOKKONFAHHP: $"{Mathf.FloorToInt((float)(num - BPHDHMKLHNF) / (float)num * 100f)}%", MDANKFBCFDK: HOMJKCMHFCE.OEFJKLGKDEC(2001032));
		int pNHEMMHBIFO = Mathf.CeilToInt((float)BPHDHMKLHNF / (float)num * 100f);
		FEEHJGJCFAJ fEEHJGJCFAJ = MHJIIPMGNOD.MKBILNNBFLD(dataById2.DCECEBIHNBH, pNHEMMHBIFO);
		bool flag = false;
		if (fEEHJGJCFAJ != null)
		{
			for (int i = 0; i < fEEHJGJCFAJ.KNDCNDBDGCM.OMLJOLDNBOE.Count; i++)
			{
				uint num2 = fEEHJGJCFAJ.KNDCNDBDGCM.OMLJOLDNBOE[i];
				uint num3 = fEEHJGJCFAJ.KNDCNDBDGCM.DNKINNAGKKE[i];
				if (num3 != 10000)
				{
					HEOKCNMKBJH dataById3 = LKPKEOCIFAI.JOADBBHMNJO.GetDataById(num2);
					if (dataById3 != null)
					{
						flag = true;
						new CPNAKADKNGE(DJCFMLCCOMG.GHHMGPGKEBD()).MEGBENKDIPG(dataById3.LNCOPPOEFLL.EFBNCCHMFCE, $"-{100 - num3 / 100}%");
					}
				}
			}
		}
		if (!flag)
		{
			new CPNAKADKNGE(DJCFMLCCOMG.GHHMGPGKEBD()).FDBOHKEIMPP(HOMJKCMHFCE.OEFJKLGKDEC(2001040));
		}
	}

	private void KCODJIBMEJB()
	{
		if (!(DJCFMLCCOMG == null))
		{
			bool flag = !DJCFMLCCOMG.gameObject.activeSelf;
			DJCFMLCCOMG.EJIOKCJNFOL(flag);
			if (flag)
			{
				DHELDLMJGMM = true;
			}
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD, bool LKPFMLDKMPE = false)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
		if (!LKPFMLDKMPE)
		{
			if (IDJOLHPECMD)
			{
				AIFJJKOPINP();
			}
			else
			{
				IADCFBGBEMO?.LDKOOJIPNPH();
			}
		}
	}

	public void GDHFCIODHMD()
	{
		uint mPEHBAAAEGM = MPEHBAAAEGM;
		FKMEFPLGPKO();
		if (mPEHBAAAEGM != MPEHBAAAEGM)
		{
			GNPOLGCFCFN(LAPECPONGPF: false, 0u, !COEKAGFMAMN);
		}
		else if (MPEHBAAAEGM != 0)
		{
			FIAJMGNDGGP(MPEHBAAAEGM);
		}
		GJPJBFNJBPK();
	}

	private UIWeaponModelParameters JFLACFJJPJJ(CCLIEPEBJPB GCJKPDLBMCJ)
	{
		UIWeaponModelParametersController.FDCLJMGBONH fDCLJMGBONH = (UIWeaponModelParametersController.FDCLJMGBONH)GCJKPDLBMCJ.NLCEOGLCJCH;
		uint num = GCJKPDLBMCJ.HGMCBKNLAEM.LIAKJDDNDCD();
		string lJOKKHADJFE = string.Concat(UIWeaponModelParametersController.parametersSavePath, fDCLJMGBONH, "_", num, ".asset");
		if (ADLKMGNCJNE != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(ADLKMGNCJNE);
		}
		ADLKMGNCJNE = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<UIWeaponModelParameters>(lJOKKHADJFE);
		return ADLKMGNCJNE;
	}

	private static uint JKFEGHJOECF(uint EICKOKPLAJM)
	{
		if (EICKOKPLAJM == 0)
		{
			return 0u;
		}
		return LKPKEOCIFAI.DKDJNIMAIJM.GetDataById(EICKOKPLAJM, ignoreEmpty: true)?.GCFKKMGPNHF ?? 0;
	}

	private void FKMEFPLGPKO()
	{
		if ((MPEHBAAAEGM == 0 || !Singleton<MHJIIPMGNOD>.Instance.MAMFEAPPODC(MPEHBAAAEGM)) && (MPEHBAAAEGM == 0 || !Singleton<MHJIIPMGNOD>.Instance.OIDHIDBPFNI(MPEHBAAAEGM)))
		{
			uint num = MHJIIPMGNOD.JCNKCJOKEDO(GLMHFKJLMDP);
			if (num != 0)
			{
				MPEHBAAAEGM = num;
			}
		}
	}

	private uint JCNKCJOKEDO()
	{
		return MHJIIPMGNOD.JCNKCJOKEDO(GLMHFKJLMDP);
	}

	private void NPFNIPMDBEL()
	{
		if (!(KCGIKAENBEF == null))
		{
			KCGIKAENBEF.KJKHOEOBEPE(LLIODNIBKKP());
		}
	}

	private void COPPBLPHCKG(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESWeaponSkinChrChangeDialog, new NBDOLFOBKKP.KNOKMELACEA
		{
			GLMHFKJLMDP = GLMHFKJLMDP,
			FGAIOFJIJOA = true,
			FLLFACFFEFA = MGOPHNFALDN
		});
	}

	[CompilerGenerated]
	private void BMPHFKJNELA(GameObject BPHHALPPCME)
	{
		NMLFKHCMGIA(KGLHBNLBMMA: false);
	}

	private void AEBKJNHOGNE(uint EICKOKPLAJM)
	{
		bool flag = Singleton<MHJIIPMGNOD>.Instance.OIDHIDBPFNI(EICKOKPLAJM);
		MELKGOIMPBC.KJKHOEOBEPE(flag);
		if (HJJFKAAPBBD == null)
		{
			return;
		}
		if (flag)
		{
			HJJFKAAPBBD.color = new Color32(239, 204, 64, byte.MaxValue);
			return;
		}
		OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(EICKOKPLAJM, ignoreEmpty: true);
		if (dataById != null)
		{
			HJJFKAAPBBD.color = APCFNMEIDEM.DIEPFFBDJAJ(dataById.LLHOLOLDGHL);
		}
	}

	private void HILCANFEOJL()
	{
		for (int i = 0; i < JMNHECCBMEA.Count; i++)
		{
			JMNHECCBMEA.get_Item(i)?.MHEEICBDOEE();
		}
		JMNHECCBMEA.Clear();
	}

	private void CDFIJMLHHGD()
	{
		if (!(ADLKMGNCJNE == null))
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(ADLKMGNCJNE);
			ADLKMGNCJNE = null;
		}
	}

	[CompilerGenerated]
	private void NBDGHJIEAMH()
	{
		JAHGDBMBAFI(MPEHBAAAEGM);
	}

	private void OBOPBKDKHHB()
	{
		NPFNIPMDBEL();
		if (GLMHFKJLMDP == 0)
		{
			return;
		}
		JOHIBGPDAMP.NOKAKOLECDM(APCFNMEIDEM.CDALNEDOMKA(GLMHFKJLMDP));
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP);
		if (dataById != null)
		{
			if (KKCAKFGEILN != null)
			{
				KKCAKFGEILN.text = dataById.MOLMKCBPIAH.EFBNCCHMFCE;
			}
			if (OMOEOENHHBM != null)
			{
				OMOEOENHHBM.color = HOMJKCMHFCE.BNKHNBLJLLJ(dataById.LLHOLOLDGHL);
			}
		}
	}

	private void MMILPLIBNFC(uint EICKOKPLAJM)
	{
		if (!(DLGIJCBELIG == null))
		{
			bool flag = Singleton<MHJIIPMGNOD>.Instance.OIDHIDBPFNI(EICKOKPLAJM);
			DLGIJCBELIG.KJKHOEOBEPE(!flag);
		}
	}

	private void JAHGDBMBAFI(uint EICKOKPLAJM)
	{
		BFJKLPFFOFH CS_0024_003C_003E8__locals7 = new BFJKLPFFOFH();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		BODDEDPMIFA();
		if (JHECIMBMKEC != null)
		{
			bool flag = Singleton<MHJIIPMGNOD>.Instance.OIDHIDBPFNI(EICKOKPLAJM);
			bool flag2 = Singleton<MHJIIPMGNOD>.Instance.EGMHLHNBHIH(GLMHFKJLMDP) == null || !Singleton<MHJIIPMGNOD>.Instance.MAMFEAPPODC(EICKOKPLAJM);
			CS_0024_003C_003E8__locals7.skillId = IHLLHLJLGAL(EICKOKPLAJM);
			bool flag3 = !flag && CS_0024_003C_003E8__locals7.skillId == 0;
			if (flag3)
			{
				CS_0024_003C_003E8__locals7.skillId = FIHMBGLGAMI(GLMHFKJLMDP);
			}
			bool flag4 = flag2 | flag3;
			bool pHHGBEHKPLC = GJPMDDPMKDK && !flag4;
			JHECIMBMKEC.PKBKGFGNFBL(CS_0024_003C_003E8__locals7.skillId, flag4, !flag4, () =>
			{
				CS_0024_003C_003E8__locals7._003C_003E4__this.PJAOMOFEDDP(CS_0024_003C_003E8__locals7.skillId);
			}, GBNIFOIEFBI: false, pHHGBEHKPLC);
			DNNJGNDEJAL(EICKOKPLAJM, flag, flag2);
		}
	}

	private void CHJLEOIHEEN(uint EICKOKPLAJM)
	{
		if (PMEBGIFNHIC == null)
		{
			return;
		}
		CMEANPILAEG dataById = LKPKEOCIFAI.AAADHKPKHFM.GetDataById(EICKOKPLAJM, ignoreEmpty: true);
		if (dataById == null || dataById.GFEEDLACBNG == 0)
		{
			PMEBGIFNHIC.EJIOKCJNFOL(JMIBAFKJDJF: false);
			return;
		}
		if (!Singleton<MHJIIPMGNOD>.Instance.MAMFEAPPODC(EICKOKPLAJM))
		{
			PMEBGIFNHIC.EJIOKCJNFOL(JMIBAFKJDJF: false);
			return;
		}
		NJEDNGHNLKB nJEDNGHNLKB = Singleton<MHJIIPMGNOD>.Instance.MCCIABBBANE(EICKOKPLAJM);
		if (nJEDNGHNLKB == null || nJEDNGHNLKB.PEHCALJNMGF == null)
		{
			PMEBGIFNHIC.EJIOKCJNFOL(JMIBAFKJDJF: false);
			return;
		}
		if (!BJAGCONLNCK.MHHFJOCPBBF(nJEDNGHNLKB, OACFIOBAAIG, JFKBBCKJPND, KNEPLADMJJJ))
		{
			PMEBGIFNHIC.EJIOKCJNFOL(JMIBAFKJDJF: false);
			return;
		}
		PMEBGIFNHIC.EJIOKCJNFOL(JMIBAFKJDJF: true);
		NDNGNNAAEJA(EICKOKPLAJM, nJEDNGHNLKB.PEHCALJNMGF.FGJNLDPGLHB);
		if (JMKCOEHFBMP != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(JMKCOEHFBMP).onClick = (GameObject BPHHALPPCME) =>
			{
				KCODJIBMEJB();
			};
		}
	}

	private void PJAOMOFEDDP(uint CMIJCFHPPEM)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESWeaponSkillInfoDialog, new EGDPJDFOHPK.EGBFNDNDGIM
		{
			EICKOKPLAJM = MPEHBAAAEGM,
			GLMHFKJLMDP = GLMHFKJLMDP,
			CMIJCFHPPEM = CMIJCFHPPEM,
			OBEDKLNBJGK = () =>
			{
				JAHGDBMBAFI(MPEHBAAAEGM);
			}
		});
	}

	private void GNPOLGCFCFN(bool LAPECPONGPF, uint JJBCLCOGGMF = 0u, bool HHGKMHNIIMN = true)
	{
		if (LHHKFIFMPCB == null)
		{
			return;
		}
		List<uint> list = new List<uint>();
		LKMMKJBBGOL dataById = LKPKEOCIFAI.GEMJPDLAIME.GetDataById(GLMHFKJLMDP);
		if (dataById != null)
		{
			if (dataById.JLIBOCHGJIE != 0)
			{
				uint num = JCNKCJOKEDO();
				list.Add((num != 0) ? num : dataById.JLIBOCHGJIE);
			}
			uint num2 = 0u;
			uint num3 = Singleton<MHJIIPMGNOD>.Instance.EHOLMGBGPDD();
			uint num4 = Singleton<MHJIIPMGNOD>.Instance.GFAKONEELAL();
			if (num3 != 0 && num4 == GLMHFKJLMDP)
			{
				num2 = num3;
			}
			if (num2 != 0 && !list.Contains(num2))
			{
				list.Add(num2);
			}
		}
		foreach (Transform item in LHHKFIFMPCB.transform)
		{
			UnityEngine.Object.Destroy(item.gameObject);
		}
		NMIGDIACBMN.Clear();
		uint num5 = 0u;
		for (int i = 0; i < list.Count; i++)
		{
			uint num6 = list.get_Item(i);
			if (num5 == 0)
			{
				num5 = num6;
			}
			EGONJEGNNMP eGONJEGNNMP = new EGONJEGNNMP(LHHKFIFMPCB.GHHMGPGKEBD());
			eGONJEGNNMP.PKBKGFGNFBL(num6, OICBBCENBPF);
			eGONJEGNNMP.PHDHBNPCAKB(num6 == MPEHBAAAEGM);
			NMIGDIACBMN.Add(eGONJEGNNMP);
		}
		if (num5 == 0)
		{
			return;
		}
		uint eICKOKPLAJM = MPEHBAAAEGM;
		if (LAPECPONGPF)
		{
			eICKOKPLAJM = num5;
			uint num7 = Singleton<MHJIIPMGNOD>.Instance.EBHGMHPHHAE(GLMHFKJLMDP, out var _)?.LPPNHNIELOA ?? 0;
			if (num7 != 0 && list.Contains(num7))
			{
				eICKOKPLAJM = num7;
			}
			if (JJBCLCOGGMF != 0 && list.Contains(JJBCLCOGGMF))
			{
				eICKOKPLAJM = JJBCLCOGGMF;
			}
		}
		OICBBCENBPF(eICKOKPLAJM, HHGKMHNIIMN);
	}

	private void MAGNDPFPBMC()
	{
		uint eICKOKPLAJM = ((BOKICILJFFG != 0) ? BOKICILJFFG : MPEHBAAAEGM);
		uint num = IHLLHLJLGAL(eICKOKPLAJM);
		COEKAGFMAMN = false;
		BOKICILJFFG = 0u;
		FKMEFPLGPKO();
		bool flag = (GJPMDDPMKDK = num == 0 && IHLLHLJLGAL(MPEHBAAAEGM) != 0);
		bool flag2 = JKFEGHJOECF(eICKOKPLAJM) != JKFEGHJOECF(MPEHBAAAEGM);
		GNPOLGCFCFN(LAPECPONGPF: false, 0u, flag2);
		if (flag2)
		{
			IADCFBGBEMO?.EMNENMJDMDH();
		}
		if (flag)
		{
			JHECIMBMKEC?.HNHCKEJLNBH(1);
		}
		GJPMDDPMKDK = false;
	}

	public void MHEEICBDOEE()
	{
		JFPFHDOBAKB();
		GJPMDDPMKDK = false;
		IADCFBGBEMO?.LDKOOJIPNPH();
		CDFIJMLHHGD();
		LJDFIKFOOBM?.MHEEICBDOEE();
		LJDFIKFOOBM = null;
		JHECIMBMKEC?.MHEEICBDOEE();
		JHECIMBMKEC = null;
		GADGLCEEBEA?.MHEEICBDOEE();
		GADGLCEEBEA = null;
		HILCANFEOJL();
		for (int i = 0; i < NMIGDIACBMN.Count; i++)
		{
			NMIGDIACBMN.get_Item(i)?.MHEEICBDOEE();
		}
		NMIGDIACBMN.Clear();
	}

	private void OHLDDIEAHLK()
	{
		if (!(KNLOEPNJDIK == null))
		{
			KNLOEPNJDIK.ResetTrigger("Switch");
			KNLOEPNJDIK.SetTrigger("Switch");
		}
	}

	[CompilerGenerated]
	private void OCPDBCACLAO(GameObject BPHHALPPCME)
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIESWeaponStarUpWindowDialog, new BOFKJJNDEHK.JCHDLALKKBM
		{
			EICKOKPLAJM = MPEHBAAAEGM,
			GLMHFKJLMDP = GLMHFKJLMDP,
			NMLEJEJOEKP = HIGJDBBKKNG,
			CDPNMIMEMFA = MAGNDPFPBMC
		});
	}

	[CompilerGenerated]
	private void LCGDDOIIOMF(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			GNPOLGCFCFN(LAPECPONGPF: false, 0u, HHGKMHNIIMN: false);
		}
	}

	private void ACDNDILCJOL(uint EICKOKPLAJM)
	{
		FIACAHDPHCC();
		if (GADGLCEEBEA != null)
		{
			bool pAKENBFMBAL = Singleton<MHJIIPMGNOD>.Instance.MAMFEAPPODC(EICKOKPLAJM);
			GADGLCEEBEA.PKBKGFGNFBL(EICKOKPLAJM, pAKENBFMBAL);
		}
	}

	private void FIAJMGNDGGP(uint EICKOKPLAJM)
	{
		PDOBPLCHBFF(EICKOKPLAJM);
		ACDNDILCJOL(EICKOKPLAJM);
		NOPIAMOMKLP(EICKOKPLAJM);
		AEBKJNHOGNE(EICKOKPLAJM);
		MMILPLIBNFC(EICKOKPLAJM);
		IIBLNPCBHIH(EICKOKPLAJM);
		IKCHKBDOHGI(EICKOKPLAJM);
		JAHGDBMBAFI(EICKOKPLAJM);
		OAJEIDIMEAC(EICKOKPLAJM);
		IGFFADOCADG(EICKOKPLAJM);
		NIABDMMMDAG();
	}

	private void LIHDKKBMBOD(ulong KDPAHBCGJBA)
	{
		Singleton<MHJIIPMGNOD>.Instance.EMMECKFFDGK(GLMHFKJLMDP, KDPAHBCGJBA, (int FBALCCPOKGO) =>
		{
			if (FBALCCPOKGO == -1000001)
			{
				GNPOLGCFCFN(LAPECPONGPF: false, 0u, HHGKMHNIIMN: false);
			}
		});
	}

	private void IKCHKBDOHGI(uint EICKOKPLAJM)
	{
		if (!(OMPLNECBMCD == null))
		{
			bool flag = Singleton<MHJIIPMGNOD>.Instance.OIDHIDBPFNI(EICKOKPLAJM);
			OMPLNECBMCD.text = HOMJKCMHFCE.OEFJKLGKDEC(flag ? 2028012 : 2028009);
		}
	}

	private void IGFFADOCADG(uint EICKOKPLAJM)
	{
		bool flag = Singleton<MHJIIPMGNOD>.Instance.EGMHLHNBHIH(GLMHFKJLMDP) != null;
		bool flag2 = Singleton<MHJIIPMGNOD>.Instance.MAMFEAPPODC(EICKOKPLAJM);
		bool flag3 = Singleton<MHJIIPMGNOD>.Instance.OIDHIDBPFNI(EICKOKPLAJM);
		bool jLDANEKNAAH = false;
		bool jLDANEKNAAH2 = false;
		bool jLDANEKNAAH3 = false;
		bool jLDANEKNAAH4 = false;
		if (!flag)
		{
			jLDANEKNAAH = true;
		}
		else if (!flag2 & flag3)
		{
			jLDANEKNAAH2 = true;
			IPHHABCGBED(EICKOKPLAJM);
		}
		else if (!flag2)
		{
			jLDANEKNAAH = true;
		}
		else
		{
			NJEDNGHNLKB nJEDNGHNLKB = Singleton<MHJIIPMGNOD>.Instance.MCCIABBBANE(EICKOKPLAJM);
			GDHAKPPDOJN gDHAKPPDOJN = Singleton<MHJIIPMGNOD>.Instance.EGMHLHNBHIH(GLMHFKJLMDP);
			if (gDHAKPPDOJN != null && nJEDNGHNLKB != null && gDHAKPPDOJN.HHKIACNNHCK == nJEDNGHNLKB.MEGFONCMLPG)
			{
				jLDANEKNAAH3 = true;
			}
			else
			{
				jLDANEKNAAH4 = true;
			}
		}
		DLKGNKNFGEA.KJKHOEOBEPE(jLDANEKNAAH);
		HALELKEENON.KJKHOEOBEPE(jLDANEKNAAH2);
		OMMJMEOFBCC.KJKHOEOBEPE(jLDANEKNAAH3);
		PJLDELBBJOG.KJKHOEOBEPE(jLDANEKNAAH4);
	}

	[CompilerGenerated]
	private void KLILPJCFKDO(GameObject BPHHALPPCME)
	{
		KCODJIBMEJB();
	}

	public void OABCLMNGAPE(bool KGLHBNLBMMA)
	{
		if (!(KNLOEPNJDIK == null))
		{
			KNLOEPNJDIK.ResetTrigger("FadeIn");
			KNLOEPNJDIK.ResetTrigger("FadeOut");
			KNLOEPNJDIK.SetTrigger(KGLHBNLBMMA ? "FadeIn" : "FadeOut");
		}
	}
}
