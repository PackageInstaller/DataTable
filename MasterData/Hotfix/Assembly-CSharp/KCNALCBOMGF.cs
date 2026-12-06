using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using CommonFrameWork;
using DG.Tweening;
using GF2.Audio.Component;
using GF2.Data;
using GF2.FixedMath;
using GF2.Message;
using GF2.UI;
using Google.Protobuf.Collections;
using LogEngine;
using ProtoObject;
using SuperScrollView;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class KCNALCBOMGF : KOOODOBOGBA.CEPFGOGEGON.AMMMICDLGBJ
{
	[Flags]
	public enum PDAHMLIGIEB
	{
		None = 0,
		Panel = 1,
		ChrDialog = 2,
		ALL = Panel | ChrDialog
	}

	public abstract class ADIBEHEMGPC : global::LKIEDBJHDOG<KCNALCBOMGF>
	{
		protected KCNALCBOMGF JMCIPLKBBGP;

		protected global::KNKMJFCBJNF<KCNALCBOMGF> INEKKKBCCKI;

		private global::HNKLHDJFJJL<ADIBEHEMGPC> DACIMCBEFAL;

		[CompilerGenerated]
		private PDAHMLIGIEB DOFHCHHOFCB__BackingField;

		protected OGNDAJIEOHA IMGJCKONECM => Singleton<OGNDAJIEOHA>.Instance;

		public KCNALCBOMGF IFGFPEEOAAO => JMCIPLKBBGP;

		private KMPMBPGNKBN LBPMHODEKFN => JMCIPLKBBGP.LBPMHODEKFN;

		protected DIBGEDDONGB FCFOFBFAFKK => JMCIPLKBBGP.FCFOFBFAFKK;

		public virtual PDAHMLIGIEB JPGAJPAOPHC
		{
			[CompilerGenerated]
			get
			{
				return DOFHCHHOFCB__BackingField;
			}
			[CompilerGenerated]
			protected set
			{
				DOFHCHHOFCB__BackingField = value;
			}
		}

		protected void LKLPABHHLLM(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, object LCHDHKPOFMB)
		{
			JMCIPLKBBGP.MFAEDABLJDB.FLJBBMABMHJ.CICFIDPHPJN.IAGEGINOOBB.onClick.Invoke();
			AAHMMNAAPOM<JGPOJMHKCDB>();
		}

		public void AAHMMNAAPOM<TSubState>(object LCHDHKPOFMB = null) where TSubState : global::LKIEDBJHDOG<ADIBEHEMGPC>
		{
			if (!typeof(DCCDEJMMBHC).IsAssignableFrom(typeof(TSubState)))
			{
				LBPMHODEKFN.HJKOMFCNEKL();
			}
			DACIMCBEFAL.OBOONDNMPED<TSubState>(LCHDHKPOFMB);
			if (typeof(DCCDEJMMBHC).IsAssignableFrom(typeof(TSubState)))
			{
				NADJLGBDPEA();
				HJFCFCPHICI();
			}
		}

		public void GNPMEPJBKBM(NDLPBGGFIIO.HACJFDKDGEB CJDMLLCOCGH, GBFLNANHCNI MGECHKNIMJO = null, GFPSHintContainer MLIFPOFBLAD = null, PPMBNIEFEDN IEPCALCJBLM = PPMBNIEFEDN.None, object LCHDHKPOFMB = null)
		{
			if (MLIFPOFBLAD == null)
			{
				MLIFPOFBLAD = JMCIPLKBBGP.OMEGLGGIHJC?.LLFILOPOEAI(IEPCALCJBLM);
			}
			LBPMHODEKFN.GNPMEPJBKBM(CJDMLLCOCGH, MLIFPOFBLAD, MGECHKNIMJO, LCHDHKPOFMB);
		}

		public override void GDFIIIIBNKO(global::HNKLHDJFJJL<KCNALCBOMGF> FFFGAJGEOLP, object LCHDHKPOFMB = null)
		{
			INEKKKBCCKI = FFFGAJGEOLP as global::KNKMJFCBJNF<KCNALCBOMGF>;
			base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
			NADJLGBDPEA();
			HJFCFCPHICI();
		}

		public void DIDAICHPOHG()
		{
			_ = 4;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		}

		public void CHODNIJENFO(NDLPBGGFIIO.HACJFDKDGEB CJDMLLCOCGH)
		{
			LBPMHODEKFN.CHODNIJENFO(CJDMLLCOCGH);
		}

		public void PLNBMPIHMFL(Vector2 MAFGBGEHLBJ, object LCHDHKPOFMB)
		{
			//IL_0003: Invalid comparison between Unknown and I4
			if ((int)/*Error near IL_0005: Stack underflow*/ < (int)(short)/*Error: ldloc 185 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ <= /*Error near IL_0007: Stack underflow*/)
			{
				/*Error near IL_0007: Unknown opcode: 0xE5*/;
			}
			_ = 8;
			/*Error near IL_0020: Unknown opcode: 0xE3*/;
		}

		public void IKEIIIOPHIG(NDLPBGGFIIO.HACJFDKDGEB CJDMLLCOCGH, Action MKGKKJDCGHO, GBFLNANHCNI MGECHKNIMJO = null, object LCHDHKPOFMB = null, GFPSHintContainer MEDBFFEIMGC = null, float CPNBFNGJGGM = 0f, float APBMMBCMFLF = 0f)
		{
			LBPMHODEKFN.IKEIIIOPHIG(CJDMLLCOCGH, CPNBFNGJGGM, APBMMBCMFLF, MKGKKJDCGHO, MGECHKNIMJO, LCHDHKPOFMB, MEDBFFEIMGC);
		}

		public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<KCNALCBOMGF> FFFGAJGEOLP, global::LKIEDBJHDOG<KCNALCBOMGF> PPDCFMMNJGJ)
		{
			if (DACIMCBEFAL != null && !(DACIMCBEFAL.LNIBOOHEIAD is DCCDEJMMBHC) && PPDCFMMNJGJ != null)
			{
				UnityEngine.Debug.LogError("切换状态时 子状态未清除 " + GetType().FullName + "  subState:" + DACIMCBEFAL.LNIBOOHEIAD.GetType().FullName);
				AAHMMNAAPOM<DCCDEJMMBHC>();
			}
			base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
			LBPMHODEKFN.HJKOMFCNEKL();
		}

		protected void OJAJCFAFDHK(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, object LCHDHKPOFMB)
		{
			AAHMMNAAPOM<PEAGOKLLFMB>();
		}

		public void DLABKOKAJFO(LFIFFNBAGPJ FNLGMCFAJHB, FLPKJEKIMAL AMHPDHGLKIM, FLPKJEKIMAL CPPLMJNHOAK, Action AOEBMFHPIOO, OHAMIDKEPBF ADDMDBCAGBB, object LCHDHKPOFMB = null, GFPSHintContainer MLIFPOFBLAD = null)
		{
			LBPMHODEKFN.PNBLFNKLLPM(FNLGMCFAJHB, AMHPDHGLKIM, CPPLMJNHOAK, AOEBMFHPIOO, ADDMDBCAGBB, LCHDHKPOFMB, MLIFPOFBLAD);
		}

		private void HJFCFCPHICI()
		{
			JMCIPLKBBGP.CEIPHGHOONF((JPGAJPAOPHC & PDAHMLIGIEB.Panel) == 0);
			JMCIPLKBBGP.LNCHIOOMOIC?.CEIPHGHOONF((JPGAJPAOPHC & PDAHMLIGIEB.ChrDialog) == 0);
		}

		protected virtual void NADJLGBDPEA()
		{
		}

		protected virtual void OOHMKIGBIOM()
		{
			DACIMCBEFAL = global::KNKMJFCBJNF<ADIBEHEMGPC>.CPHAJOBJLKL("UISubFsm", this, null, new PEAGOKLLFMB(), new DCCDEJMMBHC(), new JGPOJMHKCDB(), new FBJCNEDOFBD(), new ENINOMGHBAA());
			DACIMCBEFAL.Start<DCCDEJMMBHC>();
		}

		public override void OONPKLNIDAK(global::HNKLHDJFJJL<KCNALCBOMGF> FFFGAJGEOLP)
		{
			base.OONPKLNIDAK(FFFGAJGEOLP);
			if (DACIMCBEFAL != null)
			{
				DACIMCBEFAL.KDJGOAOGOLM();
				DACIMCBEFAL = null;
			}
		}

		public unsafe void MBHGBKGONFE(Vector2 MAFGBGEHLBJ, object LCHDHKPOFMB)
		{
			//IL_0002: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Invalid comparison between Unknown and I4
			checked
			{
				if (/*Error near IL_0005: Stack underflow*/ >= (/*Error near IL_0003: Stack underflow*/ | 3L))
				{
					if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
					{
						/*Error near IL_0007: Unknown opcode: 0xEA*/;
					}
					_ = (long)(*unchecked((uint*)(nint)/*Error near IL_0020: Stack underflow*/));
					/*Error near IL_0021: Invalid branch target*/;
				}
				if (/*Error near IL_0039: Stack underflow*/ >= /*Error near IL_0039: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_003b: Stack underflow*/ <= /*Error near IL_003b: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_003f: Stack underflow*/ != /*Error near IL_003b: ldarga 55 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				_003F val = unchecked(/*Error near IL_0040: Stack underflow*/ + /*Error near IL_0040: Stack underflow*/);
				if (unchecked((int)/*Error near IL_0044: Stack underflow*/) != (sbyte)unchecked((nint)val))
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0044: Read out of bounds.*/;
			}
		}

		public override void FAGHHFMMNLH(global::HNKLHDJFJJL<KCNALCBOMGF> FFFGAJGEOLP)
		{
			JMCIPLKBBGP = FFFGAJGEOLP.GIHKAGKCKEL;
			OOHMKIGBIOM();
		}
	}

	public class DGPODAHBEMC : ADIBEHEMGPC
	{
		public override void GDFIIIIBNKO(global::HNKLHDJFJJL<KCNALCBOMGF> FFFGAJGEOLP, object LCHDHKPOFMB = null)
		{
			base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
			Singleton<MessageSystemEx>.Instance.AddListener(110011u, PAMDCNDLOKI);
		}

		public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<KCNALCBOMGF> FFFGAJGEOLP, global::LKIEDBJHDOG<KCNALCBOMGF> PPDCFMMNJGJ)
		{
			Singleton<MessageSystemEx>.Instance.RemoveListener(110011u, PAMDCNDLOKI);
			base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
		}

		private void PAMDCNDLOKI(DNJBEJGCEKM DKMPBDOFJNA)
		{
			if (((GCGBHHKAGEM)DKMPBDOFJNA.PGLIFEADPLM).FNHGFHMBMMB)
			{
				OBOONDNMPED<DFNGPPHLCDG>(INEKKKBCCKI);
			}
			else
			{
				OBOONDNMPED<PONMMFFCAKB>(INEKKKBCCKI);
			}
		}
	}

	public abstract class IIBIELAOHPC : ADIBEHEMGPC
	{
		[CompilerGenerated]
		private PDAHMLIGIEB DOFHCHHOFCB__BackingField = PDAHMLIGIEB.ALL;

		protected LNLPANGIKFA NOCDKCCEMKL;

		private PIPGKGFNGHF HPDBJKGJCGO;

		private LFALJOKFAAA KHGBPEGKANO;

		protected List<LNLPANGIKFA> LBLIBFDCMJO;

		public override PDAHMLIGIEB JPGAJPAOPHC
		{
			[CompilerGenerated]
			get
			{
				return DOFHCHHOFCB__BackingField;
			}
			[CompilerGenerated]
			protected set
			{
				DOFHCHHOFCB__BackingField = value;
			}
		}

		public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<KCNALCBOMGF> FFFGAJGEOLP, global::LKIEDBJHDOG<KCNALCBOMGF> PPDCFMMNJGJ)
		{
			FCFOFBFAFKK?.IHKGKNLGPFO?.FCHGPGONDMM(IMBDBDFDNLH: false);
			FCFOFBFAFKK?.CNACEGNMNHM?.FPNPPHIPMGF(JLDANEKNAAH: false);
			NOCDKCCEMKL = null;
			if (JMCIPLKBBGP != null)
			{
				JMCIPLKBBGP.MINOJGHKJKJ = 0;
				JMCIPLKBBGP.FJAAPGPEEHJ = 0u;
			}
			if (HPDBJKGJCGO != null)
			{
				HPDBJKGJCGO.FKBEHNIDJED();
				HPDBJKGJCGO = null;
			}
			if (LBLIBFDCMJO != null)
			{
				LBLIBFDCMJO.Clear();
				LBLIBFDCMJO = null;
			}
			base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
		}

		[CompilerGenerated]
		private bool OFCKFJKDJBE(LNLPANGIKFA JCMPGFFGENB)
		{
			return JCMPGFFGENB.HBHJPAJAFIH == JMCIPLKBBGP.GDLGDLNPJIL.GPNEDNDNELJ;
		}

		protected virtual void CLMDLJCNIFA(Vector3 OPADFCOKLIM)
		{
		}

		private void OnSelect(JDNNDBKCCHO OIAPNLFMIFI)
		{
			Transform pPJGFEAOAKE = OIAPNLFMIFI.PPJGFEAOAKE;
			uint aDGAEJOCILH = KHGBPEGKANO.HDMCPNJFPGA(pPJGFEAOAKE.gameObject);
			LNLPANGIKFA lNLPANGIKFA = JMCIPLKBBGP.MKHLOGLFHHO((int)aDGAEJOCILH);
			if (lNLPANGIKFA != null)
			{
				LNLPANGIKFA nOCDKCCEMKL = NOCDKCCEMKL;
				NOCDKCCEMKL = lNLPANGIKFA;
				NCNLJOAEJGK nCNLJOAEJGK = IMGJCKONECM.IMGJCKONECM.JINMJKMEGOE.KEAOCKHLLPJ().EFNOKNLJFLE((uint)nOCDKCCEMKL.HBHJPAJAFIH);
				NCNLJOAEJGK nCNLJOAEJGK2 = IMGJCKONECM.IMGJCKONECM.JINMJKMEGOE.KEAOCKHLLPJ().EFNOKNLJFLE((uint)NOCDKCCEMKL.HBHJPAJAFIH);
				ALPGPMGMIMO(NOCDKCCEMKL.HBHJPAJAFIH, NOCDKCCEMKL.IHCHOJFOAAJ <= 0);
				float eOKNOOMLGOK = (float)LKPKEOCIFAI.CAHFMCNKGKL.GHJPKINJJJB[0];
				float fMPEEBGGHIL = (float)LKPKEOCIFAI.CAHFMCNKGKL.GHJPKINJJJB[1];
				if (!LAPHFPGPNCG.POBNCHMKFBM(nCNLJOAEJGK, NKKIJGDCLGA.NKAPEHMHMDB, eOKNOOMLGOK, fMPEEBGGHIL) && !LAPHFPGPNCG.POBNCHMKFBM(nCNLJOAEJGK2, NKKIJGDCLGA.NKAPEHMHMDB, eOKNOOMLGOK, fMPEEBGGHIL))
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(110017u, nCNLJOAEJGK2.DNDDFBCEICN, (float)LKPKEOCIFAI.CAHFMCNKGKL.NACHECBLMME);
				}
				else if (!LAPHFPGPNCG.POBNCHMKFBM(nCNLJOAEJGK2, NKKIJGDCLGA.NKAPEHMHMDB, eOKNOOMLGOK, fMPEEBGGHIL))
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(110005u, nCNLJOAEJGK2.DNDDFBCEICN - nCNLJOAEJGK.DNDDFBCEICN);
				}
			}
		}

		protected virtual void PIIIOBPKCJC(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, object LCHDHKPOFMB)
		{
		}

		protected virtual void ALPGPMGMIMO(int ADGAEJOCILH, bool GKKEBGIDMEF)
		{
			NCNLJOAEJGK nCNLJOAEJGK = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.KEAOCKHLLPJ().EFNOKNLJFLE((uint)ADGAEJOCILH);
			JMCIPLKBBGP.JOFHAADKPEI(ADGAEJOCILH);
			FCFOFBFAFKK.CNACEGNMNHM.PPJGFEAOAKE.position = nCNLJOAEJGK.DNDDFBCEICN;
			FCFOFBFAFKK.CNACEGNMNHM.FPNPPHIPMGF(JLDANEKNAAH: true);
			FCFOFBFAFKK.IHKGKNLGPFO.FCHGPGONDMM(GKKEBGIDMEF);
			if (GKKEBGIDMEF)
			{
				CLMDLJCNIFA(nCNLJOAEJGK.DNDDFBCEICN);
			}
			KLHOKKFGCAN();
		}

		private void KLHOKKFGCAN()
		{
			CHODNIJENFO(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Submit);
			if (NOCDKCCEMKL != null && NOCDKCCEMKL.IHCHOJFOAAJ > 0)
			{
				GNPMEPJBKBM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Submit, PNBKEKBEALL, JMCIPLKBBGP.MFAEDABLJDB.KCNDPIBDCJD);
			}
			else
			{
				GNPMEPJBKBM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Submit, PNBKEKBEALL, JMCIPLKBBGP.MFAEDABLJDB.PHIAIKBGJFF);
			}
		}

		protected void EEKJOGPGJKA(Vector2 MAFGBGEHLBJ, object LCHDHKPOFMB)
		{
			switch (GMBKLJBHHCF.AJMONHPIMIK(NKKIJGDCLGA.NKAPEHMHMDB, MAFGBGEHLBJ))
			{
			case BCMOLLNFFII.Dir_Right:
				HPDBJKGJCGO.BNPCNOGADAN();
				break;
			case BCMOLLNFFII.Dir_Left:
				HPDBJKGJCGO.APMKNMMDMPM();
				break;
			case BCMOLLNFFII.Dir_Forward:
				HPDBJKGJCGO.JMMADKIFBGG();
				break;
			case BCMOLLNFFII.Dir_Back:
				HPDBJKGJCGO.CJBLFODDPPP();
				break;
			}
		}

		protected void CFNFOHEIHAM()
		{
			if (LBLIBFDCMJO == null)
			{
				return;
			}
			if (JMCIPLKBBGP.GDLGDLNPJIL != null)
			{
				NOCDKCCEMKL = LBLIBFDCMJO.PFFIPLADGEL((LNLPANGIKFA JCMPGFFGENB) => JCMPGFFGENB.HBHJPAJAFIH == JMCIPLKBBGP.GDLGDLNPJIL.GPNEDNDNELJ);
				JMCIPLKBBGP.GDLGDLNPJIL = null;
			}
			if (NOCDKCCEMKL == null)
			{
				NOCDKCCEMKL = LBLIBFDCMJO.PFFIPLADGEL((LNLPANGIKFA grid) => grid.IHCHOJFOAAJ <= 0) ?? LBLIBFDCMJO.get_Item(0);
			}
		}

		protected virtual void PNBKEKBEALL(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, object LCHDHKPOFMB)
		{
			JMCIPLKBBGP.AJFFIPEEMKH.CELCJNLKPAD.onClick.Invoke();
		}

		protected override void NADJLGBDPEA()
		{
			KLHOKKFGCAN();
			DLABKOKAJFO(LFIFFNBAGPJ.LeftStick, EEKJOGPGJKA, EEKJOGPGJKA, null, OHAMIDKEPBF.KFEPNBEHGIC);
			DLABKOKAJFO(LFIFFNBAGPJ.RightStick, PLNBMPIHMFL, MBHGBKGONFE, DIDAICHPOHG, default);
			GNPMEPJBKBM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_R3, OJAJCFAFDHK, JMCIPLKBBGP.MFAEDABLJDB.OPBANNEMKIO);
			GNPMEPJBKBM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Cancel, PIIIOBPKCJC, JMCIPLKBBGP.MFAEDABLJDB.GAFPNLJOFPE);
		}

		protected virtual void FEGBFJOMGAA(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, object LCHDHKPOFMB)
		{
			JMCIPLKBBGP.AJFFIPEEMKH.LHOBHINFLFO.onClick.Invoke();
		}

		public override void GDFIIIIBNKO(global::HNKLHDJFJJL<KCNALCBOMGF> FFFGAJGEOLP, object LCHDHKPOFMB = null)
		{
			base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
			ALPGPMGMIMO(NOCDKCCEMKL.HBHJPAJAFIH, NOCDKCCEMKL.IHCHOJFOAAJ <= 0);
			if (HPDBJKGJCGO != null)
			{
				HPDBJKGJCGO.FKBEHNIDJED();
				HPDBJKGJCGO = null;
			}
			HPDBJKGJCGO = new PIPGKGFNGHF();
			foreach (LNLPANGIKFA item in LBLIBFDCMJO)
			{
				if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is NPJHBDMNFLC)
				{
					KHGBPEGKANO = ((NPJHBDMNFLC)Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB).OCCCBMACGKD;
					HPDBJKGJCGO.LANOHJBHLHJ(KHGBPEGKANO.MFLGGGPIADC((uint)item.HBHJPAJAFIH).transform, (uint)item.HBHJPAJAFIH);
				}
			}
			HPDBJKGJCGO.MAFGBGEHLBJ = IPGHHHPFLLB.XZ;
			HPDBJKGJCGO.IILIHAJGFOP = OnSelect;
			HPDBJKGJCGO.OCJHPGDFPFE(KHGBPEGKANO.MFLGGGPIADC((uint)NOCDKCCEMKL.HBHJPAJAFIH).transform);
		}
	}

	public class HILNLPHBDPF : ADIBEHEMGPC
	{
		private NCNLJOAEJGK BBMIFELDJBO;

		private float MAEMPFMMMGF = (float)LKPKEOCIFAI.CAHFMCNKGKL.GHJPKINJJJB[0];

		private float MENNGKPDEBM = (float)LKPKEOCIFAI.CAHFMCNKGKL.GHJPKINJJJB[1];

		[CompilerGenerated]
		private PDAHMLIGIEB DOFHCHHOFCB__BackingField = PDAHMLIGIEB.ChrDialog;

		private bool CACGDEEPOMJ;

		public override PDAHMLIGIEB JPGAJPAOPHC
		{
			[CompilerGenerated]
			get
			{
				return DOFHCHHOFCB__BackingField;
			}
			[CompilerGenerated]
			protected set
			{
				DOFHCHHOFCB__BackingField = value;
			}
		}

		protected virtual void ALACFFOACMH(NCNLJOAEJGK AHPBDLGGLLM)
		{
			CHODNIJENFO(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Submit);
			if (JMCIPLKBBGP.MKHLOGLFHHO((int)AHPBDLGGLLM.GPNEDNDNELJ) != null)
			{
				GNPMEPJBKBM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Submit, LAJKOMECPKF, JMCIPLKBBGP.MFAEDABLJDB.FPKAEPFDPHH);
			}
			CPBGCJGNJFC();
		}

		protected override void NADJLGBDPEA()
		{
			DLABKOKAJFO(LFIFFNBAGPJ.LeftStick, EEKJOGPGJKA, EEKJOGPGJKA, null, OHAMIDKEPBF.KFEPNBEHGIC);
			DLABKOKAJFO(LFIFFNBAGPJ.RightStick, PLNBMPIHMFL, MBHGBKGONFE, DIDAICHPOHG, default);
			GNPMEPJBKBM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_DPad_Left, LAJKOMECPKF, JMCIPLKBBGP.MFAEDABLJDB.IBKNDFCFACF);
			GNPMEPJBKBM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_R3, OJAJCFAFDHK, JMCIPLKBBGP.MFAEDABLJDB.OPBANNEMKIO);
			CPBGCJGNJFC();
		}

		protected virtual bool BODJACPHOAD(NCNLJOAEJGK AHPBDLGGLLM)
		{
			if (Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.KEAOCKHLLPJ().NDINPIDCIKK(AHPBDLGGLLM))
			{
				return Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.KEAOCKHLLPJ().BJLHJLFKMMM(AHPBDLGGLLM);
			}
			return false;
		}

		protected void EEKJOGPGJKA(Vector2 MAFGBGEHLBJ, object LCHDHKPOFMB)
		{
			BCMOLLNFFII bCMOLLNFFII = GMBKLJBHHCF.CGOFIEGEMJP(NKKIJGDCLGA.NKAPEHMHMDB, MAFGBGEHLBJ);
			if (bCMOLLNFFII == BCMOLLNFFII.Dir_Invalid)
			{
				return;
			}
			NCNLJOAEJGK bBMIFELDJBO = BBMIFELDJBO;
			NCNLJOAEJGK nCNLJOAEJGK = PFJANLCDNIM(bBMIFELDJBO, bCMOLLNFFII);
			if (nCNLJOAEJGK == null)
			{
				return;
			}
			if (!LAPHFPGPNCG.POBNCHMKFBM(bBMIFELDJBO, NKKIJGDCLGA.NKAPEHMHMDB, MAEMPFMMMGF, MENNGKPDEBM) && !LAPHFPGPNCG.POBNCHMKFBM(nCNLJOAEJGK, NKKIJGDCLGA.NKAPEHMHMDB, MAEMPFMMMGF, MENNGKPDEBM))
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(110017u, nCNLJOAEJGK.DNDDFBCEICN, (float)LKPKEOCIFAI.CAHFMCNKGKL.NACHECBLMME);
			}
			else if (!LAPHFPGPNCG.POBNCHMKFBM(nCNLJOAEJGK, NKKIJGDCLGA.NKAPEHMHMDB, MAEMPFMMMGF, MENNGKPDEBM))
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(110005u, nCNLJOAEJGK.DNDDFBCEICN - bBMIFELDJBO.DNDDFBCEICN);
			}
			if (BBMIFELDJBO != null)
			{
				LNLPANGIKFA lNLPANGIKFA = JMCIPLKBBGP.MKHLOGLFHHO((int)BBMIFELDJBO.GPNEDNDNELJ);
				if (lNLPANGIKFA != null && lNLPANGIKFA.IHCHOJFOAAJ > 0 && lNLPANGIKFA.FPGEFLMBLHH != null)
				{
					lNLPANGIKFA.FPGEFLMBLHH.NLJCOKAEMOP();
				}
			}
			BBMIFELDJBO = nCNLJOAEJGK;
			JMCIPLKBBGP.GNGMMJFNFOC(nCNLJOAEJGK, out CACGDEEPOMJ);
			JMCIPLKBBGP.GDLGDLNPJIL = BBMIFELDJBO;
			JMCIPLKBBGP.EEBCMLHBDEE = BBMIFELDJBO;
			CGBMGEDJEOK.MMHPCCHOEDP(LKPKEOCIFAI.MIMNIEJBLCO.IIFMBBNKOKF, GCKPICGHAPN: true);
			ALACFFOACMH(BBMIFELDJBO);
		}

		protected virtual NCNLJOAEJGK PFJANLCDNIM(NCNLJOAEJGK GFLKPJLMHPH, BCMOLLNFFII MAFGBGEHLBJ)
		{
			return LAPHFPGPNCG.PFJANLCDNIM(IMGJCKONECM.IMGJCKONECM.JINMJKMEGOE.KEAOCKHLLPJ(), GFLKPJLMHPH, MAFGBGEHLBJ, BODJACPHOAD);
		}

		public override void GDFIIIIBNKO(global::HNKLHDJFJJL<KCNALCBOMGF> FFFGAJGEOLP, object LCHDHKPOFMB = null)
		{
			if (LCHDHKPOFMB is NCNLJOAEJGK bBMIFELDJBO)
			{
				BBMIFELDJBO = bBMIFELDJBO;
			}
			else if (JMCIPLKBBGP.EEBCMLHBDEE != null && LAPHFPGPNCG.POBNCHMKFBM(JMCIPLKBBGP.EEBCMLHBDEE, NKKIJGDCLGA.NKAPEHMHMDB, MAEMPFMMMGF, MENNGKPDEBM))
			{
				BBMIFELDJBO = JMCIPLKBBGP.EEBCMLHBDEE;
			}
			else
			{
				Vector2 vector = new Vector2((float)Screen.width / 2f, (float)Screen.height / 2f);
				NCNLJOAEJGK bBMIFELDJBO2 = FCFOFBFAFKK.OFMKJKAFLOP.EBENBDHIDGB(vector.x, vector.y, out var _);
				BBMIFELDJBO = bBMIFELDJBO2;
			}
			JMCIPLKBBGP.GNGMMJFNFOC(BBMIFELDJBO, out CACGDEEPOMJ);
			JMCIPLKBBGP.GDLGDLNPJIL = BBMIFELDJBO;
			JMCIPLKBBGP.EEBCMLHBDEE = BBMIFELDJBO;
			ALACFFOACMH(BBMIFELDJBO);
			base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
		}

		private void LAJKOMECPKF(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, object LCHDHKPOFMB)
		{
			LNLPANGIKFA lNLPANGIKFA = JMCIPLKBBGP.NCLGCMHLNNA.PFFIPLADGEL((LNLPANGIKFA PLBJLNMMDCI) => PLBJLNMMDCI.HBHJPAJAFIH == BBMIFELDJBO.GPNEDNDNELJ);
			bool flag = false;
			if (lNLPANGIKFA != null)
			{
				if (lNLPANGIKFA.OJHDNPCFBLE)
				{
					flag = true;
					JMCIPLKBBGP.EFILIPALENI(DMMKAGLKBOI.Robot);
				}
				else
				{
					JMCIPLKBBGP.EFILIPALENI(DMMKAGLKBOI.Gun);
				}
			}
			JMCIPLKBBGP.MFAEDABLJDB.CKOIGEIIOGA.onClick.Invoke();
			if (!flag)
			{
				if (JMCIPLKBBGP.KGADIKBCIMD != null && JMCIPLKBBGP.KGADIKBCIMD.FNHGFHMBMMB)
				{
					INEKKKBCCKI.OBOONDNMPED<DFNGPPHLCDG>(JMCIPLKBBGP.KGADIKBCIMD);
				}
				else
				{
					INEKKKBCCKI.OBOONDNMPED<PONMMFFCAKB>(JMCIPLKBBGP.KGADIKBCIMD);
				}
			}
			else if (JMCIPLKBBGP.DLEKDEEIJFM != null && JMCIPLKBBGP.DLEKDEEIJFM.FNHGFHMBMMB)
			{
				INEKKKBCCKI.OBOONDNMPED<MNNHGJFBPOK>(JMCIPLKBBGP.DLEKDEEIJFM);
			}
			else
			{
				INEKKKBCCKI.OBOONDNMPED<OKDFLGPPPPG>(JMCIPLKBBGP.DLEKDEEIJFM);
			}
		}

		[CompilerGenerated]
		private bool LPJNHLHFPNC(LNLPANGIKFA PLBJLNMMDCI)
		{
			return PLBJLNMMDCI.HBHJPAJAFIH == BBMIFELDJBO.GPNEDNDNELJ;
		}

		private void CPBGCJGNJFC()
		{
			if (CACGDEEPOMJ)
			{
				CHODNIJENFO(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_L3);
				GNPMEPJBKBM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_L3, LKLPABHHLLM, JMCIPLKBBGP.MFAEDABLJDB.FLJBBMABMHJ.CICFIDPHPJN.MMAJLGKFDCO);
			}
		}

		public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<KCNALCBOMGF> FFFGAJGEOLP, global::LKIEDBJHDOG<KCNALCBOMGF> PPDCFMMNJGJ)
		{
			CACGDEEPOMJ = false;
			BBMIFELDJBO = null;
			FCFOFBFAFKK?.CNACEGNMNHM?.FPNPPHIPMGF(JLDANEKNAAH: false);
			Singleton<BACPBJAAMDE>.Instance.GALBCODFEAH();
			base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
		}
	}

	public class MNNHGJFBPOK : DFDPODGPJOF
	{
		public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<KCNALCBOMGF> FFFGAJGEOLP, global::LKIEDBJHDOG<KCNALCBOMGF> PPDCFMMNJGJ)
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0004: Unknown opcode: 0xB2*/;
		}

		private void MIJNNMKFJJM(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, object LCHDHKPOFMB)
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = (double)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Invalid field token*/;
		}

		protected override void NADJLGBDPEA()
		{
			base.NADJLGBDPEA();
			GNPMEPJBKBM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Submit, FDEEOHKDLPE, JMCIPLKBBGP.MFAEDABLJDB.IPBPKIOAKOB);
			GNPMEPJBKBM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Triangle, MIJNNMKFJJM, JMCIPLKBBGP.MFAEDABLJDB.OIHFKCFNEDG);
		}

		public MNNHGJFBPOK()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xB2*/;
		}

		private void FDEEOHKDLPE(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, object LCHDHKPOFMB)
		{
			foreach (LNLPANGIKFA item in JMCIPLKBBGP.NCLGCMHLNNA)
			{
				if (item.LFCGFHACPDA == IGBCPIIHJGB.GLMHFKJLMDP)
				{
					FCFOFBFAFKK.AGMFHEIEBCA();
					JMCIPLKBBGP.OBAPLCGPDEO(item.HBHJPAJAFIH);
					JMCIPLKBBGP.LAPJKEEMGFK();
					JMCIPLKBBGP.OOBMAFNFHCM();
					JMCIPLKBBGP.LFPLEHFHLGF();
					break;
				}
			}
		}

		public override void GDFIIIIBNKO(global::HNKLHDJFJJL<KCNALCBOMGF> FFFGAJGEOLP, object LCHDHKPOFMB = null)
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			checked
			{
				if ((int)unchecked((uint)checked((short)/*Error near IL_0005: Stack underflow*/)) != 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0009: Stack underflow*/ >= /*Error near IL_0009: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}
		}
	}

	public class DFNGPPHLCDG : GOCADLKGLJN
	{
		public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<KCNALCBOMGF> FFFGAJGEOLP, global::LKIEDBJHDOG<KCNALCBOMGF> PPDCFMMNJGJ)
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((float[])/*Error near IL_0005: Stack underflow*/)[/*Error near IL_0005: Stack underflow*/] = (float)/*Error near IL_0005: Stack underflow*/;
			if (checked((int)/*Error near IL_0006: Stack underflow*/) != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ >= /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		private void MIJNNMKFJJM(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, object LCHDHKPOFMB)
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = (double)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Invalid field token*/;
		}

		protected override void NADJLGBDPEA()
		{
			base.NADJLGBDPEA();
			GNPMEPJBKBM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Submit, JEEEHANJIAD, JMCIPLKBBGP.MFAEDABLJDB.IPBPKIOAKOB);
			GNPMEPJBKBM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Triangle, MIJNNMKFJJM, JMCIPLKBBGP.MFAEDABLJDB.OIHFKCFNEDG);
		}

		public override void GDFIIIIBNKO(global::HNKLHDJFJJL<KCNALCBOMGF> FFFGAJGEOLP, object LCHDHKPOFMB = null)
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0004: Unknown opcode: 0xBE*/;
		}

		private void JEEEHANJIAD(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, object LCHDHKPOFMB)
		{
			foreach (LNLPANGIKFA item in JMCIPLKBBGP.NCLGCMHLNNA)
			{
				if (item.GLMHFKJLMDP == NLKGHOLPGPK.DJMLEGOINFB)
				{
					FCFOFBFAFKK.AGMFHEIEBCA();
					JMCIPLKBBGP.OBAPLCGPDEO(item.HBHJPAJAFIH);
					JMCIPLKBBGP.LAPJKEEMGFK();
					JMCIPLKBBGP.OOBMAFNFHCM();
					JMCIPLKBBGP.LFPLEHFHLGF();
					break;
				}
			}
		}

		public DFNGPPHLCDG()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Not a type handle*/;
		}
	}

	public abstract class DFDPODGPJOF : ADIBEHEMGPC
	{
		protected NFIPBFEBNPG IGBCPIIHJGB;

		public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<KCNALCBOMGF> FFFGAJGEOLP, global::LKIEDBJHDOG<KCNALCBOMGF> PPDCFMMNJGJ)
		{
			base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
			Singleton<MessageSystemEx>.Instance.RemoveListener(110012u, HOMPKLMBPKP);
			Singleton<MessageSystemEx>.Instance.RemoveListener(110013u, HOBBIHHGLAD);
			IGBCPIIHJGB = null;
		}

		public override void GDFIIIIBNKO(global::HNKLHDJFJJL<KCNALCBOMGF> FFFGAJGEOLP, object LCHDHKPOFMB = null)
		{
			base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
			Singleton<MessageSystemEx>.Instance.AddListener(110012u, HOMPKLMBPKP);
			Singleton<MessageSystemEx>.Instance.AddListener(110013u, HOBBIHHGLAD);
			if (LCHDHKPOFMB is NFIPBFEBNPG iGBCPIIHJGB)
			{
				IGBCPIIHJGB = iGBCPIIHJGB;
			}
		}

		private void HOBBIHHGLAD(DNJBEJGCEKM IHIJNGMLPPK)
		{
			IGBCPIIHJGB = (NFIPBFEBNPG)IHIJNGMLPPK.PGLIFEADPLM;
			INEKKKBCCKI.OBOONDNMPED<MNNHGJFBPOK>(IGBCPIIHJGB);
		}

		private void OOEFKLOMPEI(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, object LCHDHKPOFMB)
		{
			if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			throw /*Error near IL_0002: ldloc 2 (out-of-bounds)*/;
		}

		protected override void NADJLGBDPEA()
		{
			DLABKOKAJFO(LFIFFNBAGPJ.RightStick, PLNBMPIHMFL, MBHGBKGONFE, DIDAICHPOHG, default);
			GNPMEPJBKBM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_R3, OJAJCFAFDHK, JMCIPLKBBGP.MFAEDABLJDB.OPBANNEMKIO);
			GNPMEPJBKBM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Cancel, OOEFKLOMPEI, JMCIPLKBBGP.MFAEDABLJDB.ANKODADFFCN);
		}

		private void HOMPKLMBPKP(DNJBEJGCEKM IHIJNGMLPPK)
		{
			IGBCPIIHJGB = (NFIPBFEBNPG)IHIJNGMLPPK.PGLIFEADPLM;
			INEKKKBCCKI.OBOONDNMPED<OKDFLGPPPPG>(IGBCPIIHJGB);
		}
	}

	public class BCLBBILHMKH : IIBIELAOHPC
	{
		private NFIPBFEBNPG JPFPCJLGNKA;

		public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<KCNALCBOMGF> FFFGAJGEOLP, global::LKIEDBJHDOG<KCNALCBOMGF> PPDCFMMNJGJ)
		{
			JPFPCJLGNKA = null;
			base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
		}

		public unsafe BCLBBILHMKH()
		{
			//IL_0004: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
			if ((nint)/*Error near IL_0006: Stack underflow*/ < (nint)((Array)/*Error near IL_0004: Stack underflow*/).LongLength)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}

		protected override void PIIIOBPKCJC(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, object LCHDHKPOFMB)
		{
			if (JPFPCJLGNKA != null)
			{
				if (JPFPCJLGNKA.FNHGFHMBMMB)
				{
					INEKKKBCCKI.OBOONDNMPED<MNNHGJFBPOK>(JPFPCJLGNKA);
				}
				else
				{
					INEKKKBCCKI.OBOONDNMPED<OKDFLGPPPPG>(JPFPCJLGNKA);
				}
			}
			else
			{
				INEKKKBCCKI.OBOONDNMPED<OKDFLGPPPPG>(JPFPCJLGNKA);
			}
		}

		public override void GDFIIIIBNKO(global::HNKLHDJFJJL<KCNALCBOMGF> FFFGAJGEOLP, object LCHDHKPOFMB = null)
		{
			LBLIBFDCMJO = new List<LNLPANGIKFA>();
			foreach (LNLPANGIKFA item in JMCIPLKBBGP.NCLGCMHLNNA)
			{
				if (item.OJHDNPCFBLE)
				{
					LBLIBFDCMJO.Add(item);
				}
			}
			if (LCHDHKPOFMB is NFIPBFEBNPG jPFPCJLGNKA)
			{
				JPFPCJLGNKA = jPFPCJLGNKA;
			}
			CFNFOHEIHAM();
			if (JPFPCJLGNKA != null && JPFPCJLGNKA.IHCHOJFOAAJ > 0)
			{
				for (int i = 0; i < LBLIBFDCMJO.Count; i++)
				{
					LNLPANGIKFA lNLPANGIKFA = LBLIBFDCMJO.get_Item(i);
					if (lNLPANGIKFA.IHCHOJFOAAJ == JPFPCJLGNKA.IHCHOJFOAAJ)
					{
						NOCDKCCEMKL = lNLPANGIKFA;
						break;
					}
				}
			}
			base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
		}

		protected override void CLMDLJCNIFA(Vector3 OPADFCOKLIM)
		{
			if (JPFPCJLGNKA != null)
			{
				FCFOFBFAFKK.IHKGKNLGPFO.HDDAIGOJPOO(JPFPCJLGNKA.IHCHOJFOAAJ, JPFPCJLGNKA.GLMHFKJLMDP, JPFPCJLGNKA.FJLPDJOIEAI);
			}
			FCFOFBFAFKK.IHKGKNLGPFO.IKFEKJOELCN(OPADFCOKLIM, OPADFCOKLIM);
		}

		protected override void PNBKEKBEALL(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, object LCHDHKPOFMB)
		{
			base.PNBKEKBEALL(EKKHGACDHMG, LCHDHKPOFMB);
			PIIIOBPKCJC(EKKHGACDHMG, LCHDHKPOFMB);
		}
	}

	public abstract class GOCADLKGLJN : ADIBEHEMGPC
	{
		protected GCGBHHKAGEM NLKGHOLPGPK;

		public override void GDFIIIIBNKO(global::HNKLHDJFJJL<KCNALCBOMGF> FFFGAJGEOLP, object LCHDHKPOFMB = null)
		{
			base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
			Singleton<MessageSystemEx>.Instance.AddListener(110009u, BDOJMCPCNGD);
			Singleton<MessageSystemEx>.Instance.AddListener(110010u, LJOPNPPFFCB);
			Singleton<MessageSystemEx>.Instance.AddListener(110015u, EDHIIPNBCEM);
			if (LCHDHKPOFMB is GCGBHHKAGEM nLKGHOLPGPK)
			{
				NLKGHOLPGPK = nLKGHOLPGPK;
			}
		}

		private void BDOJMCPCNGD(DNJBEJGCEKM IHIJNGMLPPK)
		{
			NLKGHOLPGPK = (GCGBHHKAGEM)IHIJNGMLPPK.PGLIFEADPLM;
			INEKKKBCCKI.OBOONDNMPED<PONMMFFCAKB>(NLKGHOLPGPK);
		}

		public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<KCNALCBOMGF> FFFGAJGEOLP, global::LKIEDBJHDOG<KCNALCBOMGF> PPDCFMMNJGJ)
		{
			base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
			Singleton<MessageSystemEx>.Instance.RemoveListener(110009u, BDOJMCPCNGD);
			Singleton<MessageSystemEx>.Instance.RemoveListener(110010u, LJOPNPPFFCB);
			Singleton<MessageSystemEx>.Instance.RemoveListener(110015u, EDHIIPNBCEM);
			NLKGHOLPGPK = null;
		}

		private void OOEFKLOMPEI(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, object LCHDHKPOFMB)
		{
			if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			throw /*Error near IL_0002: ldloc 2 (out-of-bounds)*/;
		}

		protected override void NADJLGBDPEA()
		{
			DLABKOKAJFO(LFIFFNBAGPJ.RightStick, PLNBMPIHMFL, MBHGBKGONFE, DIDAICHPOHG, default);
			GNPMEPJBKBM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_R3, OJAJCFAFDHK, JMCIPLKBBGP.MFAEDABLJDB.OPBANNEMKIO);
			GNPMEPJBKBM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Cancel, OOEFKLOMPEI, JMCIPLKBBGP.MFAEDABLJDB.ANKODADFFCN);
			GNPMEPJBKBM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_L3, LKLPABHHLLM, JMCIPLKBBGP.MFAEDABLJDB.FLJBBMABMHJ.CICFIDPHPJN.MMAJLGKFDCO);
		}

		private void EDHIIPNBCEM(DNJBEJGCEKM IHIJNGMLPPK)
		{
			if ((bool)IHIJNGMLPPK.PGLIFEADPLM)
			{
				AAHMMNAAPOM<ENINOMGHBAA>();
			}
		}

		private void LJOPNPPFFCB(DNJBEJGCEKM IHIJNGMLPPK)
		{
			NLKGHOLPGPK = (GCGBHHKAGEM)IHIJNGMLPPK.PGLIFEADPLM;
			INEKKKBCCKI.OBOONDNMPED<DFNGPPHLCDG>(NLKGHOLPGPK);
		}
	}

	public class FGCDINPKIOL : IIBIELAOHPC
	{
		private GCGBHHKAGEM JKFHICMMLAD;

		protected override void PIIIOBPKCJC(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, object LCHDHKPOFMB)
		{
			if (JKFHICMMLAD != null)
			{
				if (JKFHICMMLAD.FNHGFHMBMMB)
				{
					INEKKKBCCKI.OBOONDNMPED<DFNGPPHLCDG>(JKFHICMMLAD);
				}
				else
				{
					INEKKKBCCKI.OBOONDNMPED<PONMMFFCAKB>(JKFHICMMLAD);
				}
			}
			else
			{
				INEKKKBCCKI.OBOONDNMPED<PONMMFFCAKB>(JKFHICMMLAD);
			}
		}

		public override void GDFIIIIBNKO(global::HNKLHDJFJJL<KCNALCBOMGF> FFFGAJGEOLP, object LCHDHKPOFMB = null)
		{
			LBLIBFDCMJO = new List<LNLPANGIKFA>();
			foreach (LNLPANGIKFA item in JMCIPLKBBGP.NCLGCMHLNNA)
			{
				if (!item.OJHDNPCFBLE)
				{
					LBLIBFDCMJO.Add(item);
				}
			}
			if (LCHDHKPOFMB is GCGBHHKAGEM jKFHICMMLAD)
			{
				JKFHICMMLAD = jKFHICMMLAD;
			}
			CFNFOHEIHAM();
			if (JKFHICMMLAD != null && JKFHICMMLAD.GLMHFKJLMDP > 0)
			{
				for (int i = 0; i < LBLIBFDCMJO.Count; i++)
				{
					LNLPANGIKFA lNLPANGIKFA = LBLIBFDCMJO.get_Item(i);
					if (lNLPANGIKFA.GLMHFKJLMDP == JKFHICMMLAD.DJMLEGOINFB)
					{
						NOCDKCCEMKL = lNLPANGIKFA;
						break;
					}
				}
			}
			base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
		}

		protected override void PNBKEKBEALL(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, object LCHDHKPOFMB)
		{
			if (JKFHICMMLAD != null && JKFHICMMLAD.FNHGFHMBMMB)
			{
				LNLPANGIKFA lNLPANGIKFA = JMCIPLKBBGP.MKHLOGLFHHO(JMCIPLKBBGP.MINOJGHKJKJ);
				if (lNLPANGIKFA != null && lNLPANGIKFA.IHCHOJFOAAJ == 0)
				{
					LNLPANGIKFA lNLPANGIKFA2 = LBLIBFDCMJO.PFFIPLADGEL((LNLPANGIKFA PLBJLNMMDCI) => PLBJLNMMDCI.GLMHFKJLMDP == JKFHICMMLAD.DJMLEGOINFB);
					if (lNLPANGIKFA2 != null)
					{
						lNLPANGIKFA.PJBKOJGDLMI(lNLPANGIKFA2);
						lNLPANGIKFA.FPGEFLMBLHH.AMKNLFKIFDO(PEJCAMCAJGM.eEmbattleDragEnd);
						lNLPANGIKFA2.NIJCKENBIHJ();
						lNLPANGIKFA.MKBACBHADCP = true;
						lNLPANGIKFA2.MKBACBHADCP = true;
						NCNLJOAEJGK nCNLJOAEJGK = IMGJCKONECM.IMGJCKONECM.JINMJKMEGOE.KEAOCKHLLPJ().EFNOKNLJFLE((uint)lNLPANGIKFA.HBHJPAJAFIH);
						FCFOFBFAFKK.CMKNCJEDPFM(nCNLJOAEJGK.DNDDFBCEICN);
						FCFOFBFAFKK.CNACEGNMNHM.PPJGFEAOAKE.position = nCNLJOAEJGK.DNDDFBCEICN;
						FCFOFBFAFKK.CNACEGNMNHM.FPNPPHIPMGF(JLDANEKNAAH: true);
						CGBMGEDJEOK.HOJGFFBKCPA(DIBGEDDONGB.HOIPKAMPPIE);
						JMCIPLKBBGP.HOCNMPINABH(lNLPANGIKFA.IHCHOJFOAAJ, lNLPANGIKFA.FJLPDJOIEAI, lNLPANGIKFA.MICMLONKFJF, lNLPANGIKFA.IGCNNBMKLBP);
						if (JMCIPLKBBGP.DGAFFKNNKAC.MKGFFKFFPMO(lNLPANGIKFA.IHCHOJFOAAJ, lNLPANGIKFA.FJLPDJOIEAI, out var DCAPJGFNDFA))
						{
							FCFOFBFAFKK.FKCMEHJEFJA(DCAPJGFNDFA, nCNLJOAEJGK);
						}
						JMCIPLKBBGP.LAPJKEEMGFK();
						JMCIPLKBBGP.LFPLEHFHLGF();
						FCFOFBFAFKK.EKKANOAKCHD();
						JMCIPLKBBGP.OOBMAFNFHCM();
					}
					else
					{
						base.FEGBFJOMGAA(EKKHGACDHMG, LCHDHKPOFMB);
					}
				}
				else
				{
					base.FEGBFJOMGAA(EKKHGACDHMG, LCHDHKPOFMB);
				}
			}
			else
			{
				base.PNBKEKBEALL(EKKHGACDHMG, LCHDHKPOFMB);
			}
			PIIIOBPKCJC(EKKHGACDHMG, LCHDHKPOFMB);
		}

		public unsafe FGCDINPKIOL()
		{
			//IL_0004: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
			if ((nint)/*Error near IL_0006: Stack underflow*/ < (nint)((Array)/*Error near IL_0004: Stack underflow*/).LongLength)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}

		[CompilerGenerated]
		private bool DBBLNOPMIOF(LNLPANGIKFA PLBJLNMMDCI)
		{
			return PLBJLNMMDCI.GLMHFKJLMDP == JKFHICMMLAD.DJMLEGOINFB;
		}

		public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<KCNALCBOMGF> FFFGAJGEOLP, global::LKIEDBJHDOG<KCNALCBOMGF> PPDCFMMNJGJ)
		{
			JKFHICMMLAD = null;
			base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
		}

		protected override void CLMDLJCNIFA(Vector3 OPADFCOKLIM)
		{
			if (JKFHICMMLAD != null)
			{
				FCFOFBFAFKK.IHKGKNLGPFO.ILPPGLBPLAA(JKFHICMMLAD.IHCHOJFOAAJ, JKFHICMMLAD.DDABKALGGJE ? JKFHICMMLAD.EHBNNDDALNE : JKFHICMMLAD.GLMHFKJLMDP, JKFHICMMLAD.GEHDGIPELJC, JKFHICMMLAD.EGPCDADEGAM, JKFHICMMLAD.FJLPDJOIEAI, JKFHICMMLAD.DDABKALGGJE ? JKFHICMMLAD.IHCHOJFOAAJ : 0, 0f, 0u, JKFHICMMLAD.BOFNDDFNGMD, JKFHICMMLAD.JFFCBKFJCGF, JKFHICMMLAD.IGCNNBMKLBP);
			}
			FCFOFBFAFKK.IHKGKNLGPFO.IKFEKJOELCN(OPADFCOKLIM, OPADFCOKLIM);
		}
	}

	public class OKDFLGPPPPG : DFDPODGPJOF
	{
		protected override void NADJLGBDPEA()
		{
			base.NADJLGBDPEA();
			GNPMEPJBKBM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Submit, EMDLPDMFALB, JMCIPLKBBGP.AJFFIPEEMKH.IBHJGICLFHI);
		}

		private void EMDLPDMFALB(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, object LCHDHKPOFMB)
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = (double)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Invalid field token*/;
		}

		public OKDFLGPPPPG()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xB2*/;
		}

		public override void GDFIIIIBNKO(global::HNKLHDJFJJL<KCNALCBOMGF> FFFGAJGEOLP, object LCHDHKPOFMB = null)
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			checked
			{
				if ((int)unchecked((uint)checked((short)/*Error near IL_0005: Stack underflow*/)) != 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0009: Stack underflow*/ >= /*Error near IL_0009: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}
		}

		public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<KCNALCBOMGF> FFFGAJGEOLP, global::LKIEDBJHDOG<KCNALCBOMGF> PPDCFMMNJGJ)
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0004: Unknown opcode: 0xB2*/;
		}
	}

	public class PONMMFFCAKB : GOCADLKGLJN
	{
		public PONMMFFCAKB()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Not a type handle*/;
		}

		protected override void NADJLGBDPEA()
		{
			base.NADJLGBDPEA();
			GNPMEPJBKBM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Submit, AJAKADMBOME, JMCIPLKBBGP.AJFFIPEEMKH.FEENJFIIJBA);
		}

		private void AJAKADMBOME(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, object LCHDHKPOFMB)
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = (double)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Invalid field token*/;
		}

		public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<KCNALCBOMGF> FFFGAJGEOLP, global::LKIEDBJHDOG<KCNALCBOMGF> PPDCFMMNJGJ)
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			((float[])/*Error near IL_0005: Stack underflow*/)[/*Error near IL_0005: Stack underflow*/] = (float)/*Error near IL_0005: Stack underflow*/;
			if (checked((int)/*Error near IL_0006: Stack underflow*/) != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ >= /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		public override void GDFIIIIBNKO(global::HNKLHDJFJJL<KCNALCBOMGF> FFFGAJGEOLP, object LCHDHKPOFMB = null)
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0004: Unknown opcode: 0xBE*/;
		}
	}

	public abstract class NPMOKBJEIPO : global::LKIEDBJHDOG<ADIBEHEMGPC>
	{
		protected ADIBEHEMGPC JMEKFDBFBDE;

		protected KCNALCBOMGF JMCIPLKBBGP;

		[CompilerGenerated]
		private bool FKOEAOLJFNE__BackingField = true;

		private KMPMBPGNKBN LBPMHODEKFN => JMCIPLKBBGP.LBPMHODEKFN;

		public virtual bool HOHEBKGFOBH
		{
			[CompilerGenerated]
			get
			{
				return FKOEAOLJFNE__BackingField;
			}
			[CompilerGenerated]
			protected set
			{
				FKOEAOLJFNE__BackingField = value;
			}
		}

		public override void FAGHHFMMNLH(global::HNKLHDJFJJL<ADIBEHEMGPC> FFFGAJGEOLP)
		{
			JMEKFDBFBDE = FFFGAJGEOLP.GIHKAGKCKEL;
			JMCIPLKBBGP = JMEKFDBFBDE.IFGFPEEOAAO;
		}

		public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<ADIBEHEMGPC> FFFGAJGEOLP, global::LKIEDBJHDOG<ADIBEHEMGPC> PPDCFMMNJGJ)
		{
			base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
			LBPMHODEKFN?.HJKOMFCNEKL();
		}

		protected virtual void NADJLGBDPEA()
		{
		}

		private void HJFCFCPHICI()
		{
			JMCIPLKBBGP.CEIPHGHOONF(!HOHEBKGFOBH);
			JMCIPLKBBGP.LNCHIOOMOIC?.CEIPHGHOONF(!HOHEBKGFOBH);
		}

		public override void GDFIIIIBNKO(global::HNKLHDJFJJL<ADIBEHEMGPC> FFFGAJGEOLP, object LCHDHKPOFMB = null)
		{
			base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
			NADJLGBDPEA();
			HJFCFCPHICI();
		}
	}

	public class PEAGOKLLFMB : NPMOKBJEIPO
	{
		protected void EEKJOGPGJKA(Vector2 MAFGBGEHLBJ, object LCHDHKPOFMB)
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xE2*/;
		}

		private void APOINJEOBOP()
		{
			_ = 6;
			/*Error near IL_0001: Unknown opcode: 0xE1*/;
		}

		private void EECCADPOLEN()
		{
			_ = 6;
			/*Error near IL_0001: Unknown opcode: 0xE1*/;
		}

		protected override void NADJLGBDPEA()
		{
			JMEKFDBFBDE.DLABKOKAJFO(LFIFFNBAGPJ.LeftStick, GMEFFMCOGAK, EEKJOGPGJKA, null, default, null, JMCIPLKBBGP.MFAEDABLJDB.FOOEFFFGNPE);
			JMEKFDBFBDE.GNPMEPJBKBM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Cancel, JOLABLNNLPK, JMCIPLKBBGP.MFAEDABLJDB.GAFPNLJOFPE);
			JMEKFDBFBDE.DLABKOKAJFO(LFIFFNBAGPJ.RightStick, JMEKFDBFBDE.PLNBMPIHMFL, JMEKFDBFBDE.MBHGBKGONFE, JMEKFDBFBDE.DIDAICHPOHG, default, null, JMCIPLKBBGP.MFAEDABLJDB.KNEPBDDFNFC);
			JMEKFDBFBDE.IKEIIIOPHIG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_LT, EECCADPOLEN, BMACJLFHGJJ, 0.1f, JMCIPLKBBGP.MFAEDABLJDB.ILJGCHKAOFJ);
			JMEKFDBFBDE.IKEIIIOPHIG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_RT, APOINJEOBOP, BMACJLFHGJJ, -0.1f, JMCIPLKBBGP.MFAEDABLJDB.LAJLNABPMGD);
		}

		protected void EIMBOHALOFP()
		{
			_ = 4;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		}

		protected void JOLABLNNLPK(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, object LCHDHKPOFMB)
		{
			JMEKFDBFBDE.AAHMMNAAPOM<DCCDEJMMBHC>();
		}

		public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<ADIBEHEMGPC> FFFGAJGEOLP, global::LKIEDBJHDOG<ADIBEHEMGPC> PPDCFMMNJGJ)
		{
			KCNALCBOMGF jMCIPLKBBGP = JMCIPLKBBGP;
			if (jMCIPLKBBGP != null)
			{
				JDHOAPGMDKK jDHOAPGMDKK = jMCIPLKBBGP.MFAEDABLJDB;
				if (jDHOAPGMDKK != null)
				{
					jDHOAPGMDKK.IIHMKDNGOAA.KJKHOEOBEPE(JLDANEKNAAH: true);
				}
			}
			JMCIPLKBBGP?.LNCHIOOMOIC?.FPNPPHIPMGF(JMIBAFKJDJF: true);
			EIMBOHALOFP();
			base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
		}

		protected void GMEFFMCOGAK(Vector2 MAFGBGEHLBJ, object LCHDHKPOFMB)
		{
			_ = 4;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		}

		private void BMACJLFHGJJ(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, object LCHDHKPOFMB)
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid metadata token for ldtoken instruction.*/;
		}

		public override void GDFIIIIBNKO(global::HNKLHDJFJJL<ADIBEHEMGPC> FFFGAJGEOLP, object LCHDHKPOFMB = null)
		{
			base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
			JMCIPLKBBGP.MFAEDABLJDB.IIHMKDNGOAA.KJKHOEOBEPE(JLDANEKNAAH: false);
			JMCIPLKBBGP.LNCHIOOMOIC?.FPNPPHIPMGF(JMIBAFKJDJF: false);
			Singleton<MessageSystemEx>.Instance.SendMessage(661u, 0);
		}
	}

	public class ENINOMGHBAA : NPMOKBJEIPO
	{
		public override void GDFIIIIBNKO(global::HNKLHDJFJJL<ADIBEHEMGPC> FFFGAJGEOLP, object LCHDHKPOFMB = null)
		{
			base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
			Singleton<MessageSystemEx>.Instance.AddListener(110015u, EDHIIPNBCEM);
		}

		public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<ADIBEHEMGPC> FFFGAJGEOLP, global::LKIEDBJHDOG<ADIBEHEMGPC> PPDCFMMNJGJ)
		{
			base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
			Singleton<MessageSystemEx>.Instance.RemoveListener(110015u, EDHIIPNBCEM);
		}

		private void EDHIIPNBCEM(DNJBEJGCEKM IHIJNGMLPPK)
		{
			if (!(bool)IHIJNGMLPPK.PGLIFEADPLM)
			{
				JMEKFDBFBDE.AAHMMNAAPOM<DCCDEJMMBHC>();
			}
		}
	}

	public class DCCDEJMMBHC : NPMOKBJEIPO
	{
	}

	public class JGPOJMHKCDB : NPMOKBJEIPO
	{
		private void JHBFACPOPCC(DNJBEJGCEKM IHIJNGMLPPK)
		{
			if ((bool)IHIJNGMLPPK.PGLIFEADPLM)
			{
				JMEKFDBFBDE.AAHMMNAAPOM<FBJCNEDOFBD>();
			}
		}

		protected override void NADJLGBDPEA()
		{
			JMEKFDBFBDE.GNPMEPJBKBM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Cancel, JOLABLNNLPK, JMCIPLKBBGP.MFAEDABLJDB.FLJBBMABMHJ.CICFIDPHPJN.MMAJLGKFDCO);
		}

		protected void JOLABLNNLPK(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, object LCHDHKPOFMB)
		{
			JMEKFDBFBDE.AAHMMNAAPOM<DCCDEJMMBHC>();
			JMCIPLKBBGP?.MFAEDABLJDB?.FLJBBMABMHJ?.CICFIDPHPJN?.IAGEGINOOBB?.onClick?.Invoke();
		}

		public override void GDFIIIIBNKO(global::HNKLHDJFJJL<ADIBEHEMGPC> FFFGAJGEOLP, object LCHDHKPOFMB = null)
		{
			int num2;
			if (LCHDHKPOFMB != null)
			{
				object obj;
				bool flag = default;
				int num;
				if ((obj = LCHDHKPOFMB) is bool)
				{
					flag = (bool)obj;
					num = 1;
				}
				else
				{
					num = 0;
				}
				num2 = num & (flag ? 1 : 0);
			}
			else
			{
				num2 = 1;
			}
			base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
			if (num2 != 0)
			{
				if (JMCIPLKBBGP.MFAEDABLJDB.FLJBBMABMHJ.CICFIDPHPJN.ECFELMAMLBL.gameObject.activeSelf)
				{
					JMCIPLKBBGP.MFAEDABLJDB.FLJBBMABMHJ.CICFIDPHPJN.CANKABCMHCI.IIAIDHOLOLB(FDCJJFFPCJJ: true);
					JMCIPLKBBGP.MFAEDABLJDB.FLJBBMABMHJ.CICFIDPHPJN.CANKABCMHCI.JHPBPHNNDNB();
				}
				else
				{
					JMCIPLKBBGP.MFAEDABLJDB.FLJBBMABMHJ.CICFIDPHPJN.MAABKLNOJHE.IIAIDHOLOLB(FDCJJFFPCJJ: true);
				}
			}
			Singleton<MessageSystemEx>.Instance.AddListener(110016u, JHBFACPOPCC);
		}

		public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<ADIBEHEMGPC> FFFGAJGEOLP, global::LKIEDBJHDOG<ADIBEHEMGPC> PPDCFMMNJGJ)
		{
			Singleton<MessageSystemEx>.Instance.RemoveListener(110016u, JHBFACPOPCC);
			if (JMCIPLKBBGP?.MFAEDABLJDB?.FLJBBMABMHJ?.CICFIDPHPJN?.CANKABCMHCI != null)
			{
				GFPSNavigableGrid cANKABCMHCI = JMCIPLKBBGP.MFAEDABLJDB.FLJBBMABMHJ.CICFIDPHPJN.CANKABCMHCI;
				cANKABCMHCI.IIAIDHOLOLB(FDCJJFFPCJJ: false);
				cANKABCMHCI.EBIKHOOHOCH();
				cANKABCMHCI.ILLIIPANEOH();
			}
			JMCIPLKBBGP?.MFAEDABLJDB?.FLJBBMABMHJ?.CICFIDPHPJN?.MAABKLNOJHE?.IIAIDHOLOLB(FDCJJFFPCJJ: false);
			base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
		}
	}

	public class FBJCNEDOFBD : NPMOKBJEIPO
	{
		public override void GDFIIIIBNKO(global::HNKLHDJFJJL<ADIBEHEMGPC> FFFGAJGEOLP, object LCHDHKPOFMB = null)
		{
			Singleton<MessageSystemEx>.Instance.AddListener(110016u, JHBFACPOPCC);
			base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
		}

		public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<ADIBEHEMGPC> FFFGAJGEOLP, global::LKIEDBJHDOG<ADIBEHEMGPC> PPDCFMMNJGJ)
		{
			Singleton<MessageSystemEx>.Instance.RemoveListener(110016u, JHBFACPOPCC);
			base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
		}

		private void JHBFACPOPCC(DNJBEJGCEKM IHIJNGMLPPK)
		{
			if (!(bool)IHIJNGMLPPK.PGLIFEADPLM)
			{
				JMEKFDBFBDE.AAHMMNAAPOM<JGPOJMHKCDB>(false);
			}
		}
	}

	public class NCLJCCDMPLC
	{
		private GameObject LKPKIJMEMIM;

		private GameObject HLPFJDJOGPE;

		private Transform FHNGEEFDPMA;

		private Text AGJPLNGDACD;

		private Transform BABIAJHHGMJ;

		private RectTransform FGEEBCJFJGA;

		private RectTransform EDCCLABFKIF;

		private Camera LBIENJNLDJC;

		private Canvas JHEBGGACNIK;

		private Camera ONNNJLAIGJN;

		public void GCOIBHGFMOC()
		{
			if (LKPKIJMEMIM != null)
			{
				UnityEngine.Object.Destroy(LKPKIJMEMIM);
				Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(HLPFJDJOGPE);
			}
		}

		public void FPNPPHIPMGF(bool ECACABAAFDJ)
		{
			LKPKIJMEMIM.KJKHOEOBEPE(ECACABAAFDJ);
		}

		public void CBHNBBGNINH(int INBEPFFJIJG)
		{
			AGJPLNGDACD.text = INBEPFFJIJG.ToString();
		}

		public void HOKCLDHCDIJ(bool LHAKAMMMCHM)
		{
			LKPKIJMEMIM.KJKHOEOBEPE(LHAKAMMMCHM);
			FHNGEEFDPMA.KJKHOEOBEPE(LHAKAMMMCHM);
		}

		public NCLJCCDMPLC(Transform JMLIFLLDCPN)
		{
			HLPFJDJOGPE = Singleton<JIHMNDGPNMF>.Instance.FEFGPJKFHJM("EmbattleFriendHeadItem.prefab", MOAEJIFDJCF: false);
			LKPKIJMEMIM = UnityEngine.Object.Instantiate(HLPFJDJOGPE, JMLIFLLDCPN, worldPositionStays: false);
			LuaBindingNew component = LKPKIJMEMIM.GetComponent<LuaBindingNew>();
			FHNGEEFDPMA = component.GMBACJEEACH<RectTransform>("mGrpNum");
			AGJPLNGDACD = component.GMBACJEEACH<Text>("mTextNum");
			BABIAJHHGMJ = component.GMBACJEEACH<RectTransform>("mGrpFreind");
			LKPKIJMEMIM.KJKHOEOBEPE(JLDANEKNAAH: false);
			FHNGEEFDPMA.KJKHOEOBEPE(JLDANEKNAAH: false);
			BABIAJHHGMJ.KJKHOEOBEPE(JLDANEKNAAH: false);
			FGEEBCJFJGA = LKPKIJMEMIM.GetComponent<RectTransform>();
			EDCCLABFKIF = JMLIFLLDCPN.GetComponent<RectTransform>();
			LBIENJNLDJC = Singleton<KOOODOBOGBA>.Instance.HJHBDOIFGHJ(KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
			JHEBGGACNIK = Singleton<KOOODOBOGBA>.Instance.NKLIIDBBFEL(KOOODOBOGBA.OFPKOLFGBEM.BattleUI)?.NJGOAIEBIIC();
			ONNNJLAIGJN = NKKIJGDCLGA.NKAPEHMHMDB;
		}

		public void PFFHPHLJNJK(bool LHAKAMMMCHM)
		{
			LKPKIJMEMIM.KJKHOEOBEPE(LHAKAMMMCHM);
			BABIAJHHGMJ.KJKHOEOBEPE(LHAKAMMMCHM);
		}

		public void KNAHOFPMELB()
		{
			float num = Nameplate.KOBJHPCPKOI(ONNNJLAIGJN);
			if (LKPKIJMEMIM != null)
			{
				LKPKIJMEMIM.transform.localScale = num * Vector3.one * 0.7f;
			}
		}

		public void IKFEKJOELCN(Vector3 HIBJHKBGELE)
		{
			if (FGEEBCJFJGA != null && LBIENJNLDJC != null && EDCCLABFKIF != null)
			{
				if (JHEBGGACNIK != null)
				{
					HNPDKPBBNJF.FEKOJFEJNMA(LBIENJNLDJC, HIBJHKBGELE, JHEBGGACNIK.transform as RectTransform, FGEEBCJFJGA, ONNNJLAIGJN);
				}
			}
			else if (ONNNJLAIGJN != null)
			{
				LKPKIJMEMIM.transform.position = ONNNJLAIGJN.WorldToScreenPoint(HIBJHKBGELE);
			}
		}
	}

	public class ACABMPJGECD
	{
		public LBDBDECIKBL IEOCPAILEED;

		private static Color[] KFOEEONHADI = new Color[6]
		{
			BJELBPNBMGF.JPDCCPKBBJJ("0DBB57"),
			BJELBPNBMGF.JPDCCPKBBJJ("FF392A"),
			BJELBPNBMGF.JPDCCPKBBJJ("3472EF"),
			BJELBPNBMGF.JPDCCPKBBJJ("8634FF"),
			BJELBPNBMGF.JPDCCPKBBJJ("EBB702"),
			BJELBPNBMGF.JPDCCPKBBJJ("FFFFFF")
		};

		[CompilerGenerated]
		private ulong JGFDPOKHKHB__BackingField;

		[CompilerGenerated]
		private int ENKOHPAHDIL__BackingField;

		[CompilerGenerated]
		private IGCNNBMKLBP GJMBOOIFELN__BackingField;

		[CompilerGenerated]
		private int NOLPFDJFOIJ__BackingField;

		[CompilerGenerated]
		private uint JLFEJIDHEEF__BackingField;

		[CompilerGenerated]
		private int BIIJPFJJCEM__BackingField;

		[CompilerGenerated]
		private int GFCOMNPDKPI__BackingField;

		[CompilerGenerated]
		private bool HOLCDBMOALJ__BackingField = true;

		[CompilerGenerated]
		private PCODPEIDJAH FPPNMLKLMDM__BackingField;

		[CompilerGenerated]
		private KIGIFPPMDJM OPFGOIINBNJ__BackingField;

		[CompilerGenerated]
		private uint BGELOICLFGN__BackingField;

		[CompilerGenerated]
		private int MPBDLKEKNMJ__BackingField;

		public HGMCBKNLAEM LBNKBHAOKOE;

		public DPAAPGDMIKK GDFOAKDJKJA;

		public HBNAENDIDKG PDAAOPNPAHP;

		private ReplaceableModel LANODEMMCNO;

		[CompilerGenerated]
		private bool MPOEGFOCFKG__BackingField;

		private GameObject FNBPEMFDKOM;

		private Transform KDGGJGFCCLF;

		private Transform LFOILCBKLAK;

		private Transform JBIGGKOMKII;

		private Transform FFEJKDNPLMJ;

		private Transform FMHIPPKPNMJ;

		private Transform FGDGBMAEAKG;

		private Transform JPFDPLLIBHD;

		private Transform NLIANBAEHKF;

		private SmoothMask FAIGBCOKIMM;

		private Camera LBIENJNLDJC;

		private RectTransform PGBADNOLDOH;

		private bool HFKFGGGBOPA;

		private Transform NMPOBDNDJKM;

		private Transform MCHMEBMFHIO;

		protected KIOINEHAAON DGHEKPKIGJO;

		private GameObject ALCHHMLONEK;

		private float BNHHLPNKEAP = 1f;

		private GameObject MIGLFLKKCLH;

		private GunEffectSetting MODIIMMIKEJ;

		private DNNDMONFBFM MALPHJCBGKN;

		private NCLJCCDMPLC LKPKIJMEMIM;

		private JPEBBLBBPFD EJOAJLGKIAK;

		private MultiMeshMaterialSwitcher MHGENAPCHBH;

		public ulong FJLPDJOIEAI
		{
			[CompilerGenerated]
			get
			{
				return JGFDPOKHKHB__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				JGFDPOKHKHB__BackingField = value;
			}
		}

		public int IHCHOJFOAAJ
		{
			[CompilerGenerated]
			get
			{
				return ENKOHPAHDIL__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				ENKOHPAHDIL__BackingField = value;
			}
		}

		public IGCNNBMKLBP IGCNNBMKLBP
		{
			[CompilerGenerated]
			get
			{
				return GJMBOOIFELN__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				GJMBOOIFELN__BackingField = value;
			}
		}

		public int GLMHFKJLMDP
		{
			[CompilerGenerated]
			get
			{
				return NOLPFDJFOIJ__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				NOLPFDJFOIJ__BackingField = value;
			}
		}

		public uint BOFNDDFNGMD
		{
			[CompilerGenerated]
			get
			{
				return JLFEJIDHEEF__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				JLFEJIDHEEF__BackingField = value;
			}
		}

		public int LFCGFHACPDA
		{
			[CompilerGenerated]
			get
			{
				return BIIJPFJJCEM__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				BIIJPFJJCEM__BackingField = value;
			}
		}

		public int HBHJPAJAFIH
		{
			[CompilerGenerated]
			get
			{
				return GFCOMNPDKPI__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				GFCOMNPDKPI__BackingField = value;
			}
		}

		public bool KGLHBNLBMMA
		{
			[CompilerGenerated]
			get
			{
				return HOLCDBMOALJ__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				HOLCDBMOALJ__BackingField = value;
			}
		}

		public PCODPEIDJAH KHPNDKKKENF
		{
			[CompilerGenerated]
			get
			{
				return FPPNMLKLMDM__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				FPPNMLKLMDM__BackingField = value;
			}
		}

		public KIGIFPPMDJM DBAHPPGCFBH
		{
			[CompilerGenerated]
			get
			{
				return OPFGOIINBNJ__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				OPFGOIINBNJ__BackingField = value;
			}
		}

		public uint GEHDGIPELJC
		{
			[CompilerGenerated]
			get
			{
				return BGELOICLFGN__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				BGELOICLFGN__BackingField = value;
			}
		}

		public int OKJEDAHJJBF
		{
			[CompilerGenerated]
			get
			{
				return MPBDLKEKNMJ__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				MPBDLKEKNMJ__BackingField = value;
			}
		}

		public bool AEGBDPPNNHC
		{
			[CompilerGenerated]
			get
			{
				return MPOEGFOCFKG__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				MPOEGFOCFKG__BackingField = value;
			}
		}

		public void CCHJJHCOIJC()
		{
			RepeatedField<uint> repeatedField = LKPKEOCIFAI.CJBBBNEDPJE.KIODHLELNDB;
			Color dEMILDDLMBN = new Color((float)repeatedField[0] / 255f, (float)repeatedField[1] / 255f, (float)repeatedField[2] / 255f, (float)repeatedField[3] / 255f);
			DGHEKPKIGJO?.KAOHEJJDPAB(1f, dEMILDDLMBN);
		}

		public void HFOAJBCBECL(int IHCHOJFOAAJ, int LFCGFHACPDA, int HBHJPAJAFIH, Vector3 LLKOLAIIBDB, ulong FJLPDJOIEAI, float KLPCJKLOMPL = 0f)
		{
			FNDMIHJKDCP();
			ACCGEFAFJFM();
			HDDAIGOJPOO(IHCHOJFOAAJ, LFCGFHACPDA, FJLPDJOIEAI, KLPCJKLOMPL);
			BEPDNMEENHG(HBHJPAJAFIH);
			OCJHPGDFPFE(IMBDBDFDNLH: false);
			IHFMMLEKGEB();
			FNBPEMFDKOM.transform.rotation = Quaternion.Euler(LLKOLAIIBDB);
			Vector3 localScale = FNBPEMFDKOM.transform.localScale;
			localScale = PDAAOPNPAHP.IMLIPDGHFHP;
			FNBPEMFDKOM.transform.localScale = localScale;
		}

		public void CNKAFOIPGLC(int INBEPFFJIJG)
		{
			OKJEDAHJJBF = INBEPFFJIJG;
			if (OKJEDAHJJBF != 0)
			{
				if (LKPKIJMEMIM == null)
				{
					LKPKIJMEMIM = new NCLJCCDMPLC(PGBADNOLDOH);
				}
				LKPKIJMEMIM.HOKCLDHCDIJ(LHAKAMMMCHM: true);
				LKPKIJMEMIM.CBHNBBGNINH(INBEPFFJIJG);
			}
		}

		public void FCHGPGONDMM(bool IMBDBDFDNLH)
		{
			KGLHBNLBMMA = IMBDBDFDNLH;
			FNBPEMFDKOM.SetActive(IMBDBDFDNLH);
			JIAPGONCIHI(IMBDBDFDNLH);
		}

		private void BJDCHMJOBIE()
		{
			IEOCPAILEED.LBKEGMOEKKI(this, PDAAOPNPAHP, LBNKBHAOKOE);
		}

		public void AMKNLFKIFDO(PEJCAMCAJGM HJJAMOABLJJ)
		{
			MALPHJCBGKN?.AMKNLFKIFDO(HJJAMOABLJJ);
		}

		public void AGGBMOKGGNI(Vector3 ACCPPFCJFKG)
		{
			FNBPEMFDKOM.transform.rotation = Quaternion.Euler(ACCPPFCJFKG);
		}

		public Vector3 DIGBPALPCIE()
		{
			return FNBPEMFDKOM.transform.position;
		}

		public void NLJCOKAEMOP()
		{
			DGHEKPKIGJO?.KFDHANEDMIN();
		}

		private void IHFMMLEKGEB()
		{
			PDAAOPNPAHP = LKPKEOCIFAI.BFDPMJGGGML.GetDataById(DBAHPPGCFBH.MPFHIJHNEIP).HBEGGIDJPLC;
			IEOCPAILEED.LBKEGMOEKKI(this, PDAAOPNPAHP, null);
		}

		public ACABMPJGECD(LBDBDECIKBL BCLHOEEIHEF, Transform DINGIBIDNNF, bool MNFFBNLMJNO)
		{
			IEOCPAILEED = BCLHOEEIHEF;
			HFKFGGGBOPA = MNFFBNLMJNO;
			Canvas rootCanvas = DINGIBIDNNF.GetComponentInParent<Canvas>().rootCanvas;
			if (rootCanvas != null)
			{
				LBIENJNLDJC = rootCanvas.worldCamera;
			}
			PGBADNOLDOH = DINGIBIDNNF.GetComponent<RectTransform>();
			GameObject original = ONCLIIBIPMO("Character_Token");
			FNBPEMFDKOM = UnityEngine.Object.Instantiate(original);
			KDGGJGFCCLF = FNBPEMFDKOM.transform.Find("Type_Pos");
			LFOILCBKLAK = FNBPEMFDKOM.transform.Find("Base");
			NMPOBDNDJKM = FNBPEMFDKOM.transform.Find("TokenModel");
			MCHMEBMFHIO = FNBPEMFDKOM.transform.Find("TokenRobotModel");
			JBIGGKOMKII = FNBPEMFDKOM.transform.Find("Base/Base_Selected");
			FFEJKDNPLMJ = FNBPEMFDKOM.transform.Find("Base/Base_Unselected");
			FMHIPPKPNMJ = FNBPEMFDKOM.transform.Find("Base_Friend");
			FGDGBMAEAKG = FNBPEMFDKOM.transform.Find("Base_Friend/Base_Selected_Friend");
			JPFDPLLIBHD = FNBPEMFDKOM.transform.Find("Base_Friend/Base_Unselected_Friend");
			if (MIGLFLKKCLH != null)
			{
				UnityEngine.Object.Destroy(MIGLFLKKCLH);
				MIGLFLKKCLH = null;
			}
			BNHHLPNKEAP = 1f;
			Update();
		}

		public void IKFEKJOELCN(Vector3 MJKKFAGFKPA, Vector3 OAIDLDDMEKA)
		{
			FNBPEMFDKOM.transform.position = MJKKFAGFKPA;
			LFOILCBKLAK.transform.position = OAIDLDDMEKA;
		}

		public void BEPDNMEENHG(int HBHJPAJAFIH)
		{
			this.HBHJPAJAFIH = HBHJPAJAFIH;
			NCNLJOAEJGK nCNLJOAEJGK = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE((uint)HBHJPAJAFIH);
			IKFEKJOELCN(nCNLJOAEJGK.DNDDFBCEICN, nCNLJOAEJGK.DNDDFBCEICN);
		}

		public void KKFHLPDAEHF(GameObject LJMIIGNOPLL)
		{
			if (!(FNBPEMFDKOM == null))
			{
				EJOAJLGKIAK = JPEBBLBBPFD.HKLKNDGMIDF(LJMIIGNOPLL, KLFLCLAAAAC.eGun, StageSide.Player1, MultiMeshMaterialSwitcher.AMIAAFKDOOL.Combat);
				DGHEKPKIGJO = KIOINEHAAON.MPENGAFKFIL(EJOAJLGKIAK);
				ALCHHMLONEK = LJMIIGNOPLL;
				NMPOBDNDJKM.gameObject.SetActive(value: false);
				MCHMEBMFHIO.gameObject.SetActive(value: false);
				ALCHHMLONEK.transform.SetParent(NMPOBDNDJKM.parent, worldPositionStays: false);
				ALCHHMLONEK.transform.localPosition = Vector3.zero;
				LANODEMMCNO = ALCHHMLONEK.GetComponent<ReplaceableModel>();
				if (LANODEMMCNO != null)
				{
					OCPKOJOMJJE.AABFLHBICFC(ALCHHMLONEK, 1, GDFOAKDJKJA);
				}
				RoleMeshHideOnStart[] componentsInChildren = ALCHHMLONEK.GetComponentsInChildren<RoleMeshHideOnStart>(includeInactive: true);
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					componentsInChildren[i].gameObject.SetActive(value: false);
				}
				LODCustomGroup component = ALCHHMLONEK.GetComponent<LODCustomGroup>();
				if (component != null)
				{
					component.MLMEEEDKBPA(DEGIKJNDPNE: true);
					component.FMIGCLBEFLP(1, BOGLNCMNGGG: false, EEDDFJCHJJD: false, JMDDNNJMOKK);
					component.FOILKELLMPC(1);
				}
				HDPIPHPJHBL(LHAKAMMMCHM: true);
				if (LFCGFHACPDA == 0)
				{
					MODIIMMIKEJ?.MFAHLAKLAHL(LHAKAMMMCHM: true, GLMHFKJLMDP, LBNKBHAOKOE?.BJBBGOFLBJE ?? 0);
				}
				ALCHHMLONEK.SetActive(value: true);
			}
		}

		private void HDPIPHPJHBL(bool LHAKAMMMCHM = false)
		{
			MODIIMMIKEJ = ALCHHMLONEK.GGIKAPJFCNL<GunEffectSetting>();
			if (MODIIMMIKEJ == null)
			{
				LoggerHelper.Error("BarrackModelGameObject SetLoveVowRingEnable AddComponent<GunEffectSetting> Error");
				return;
			}
			EOICOPLMKAL eOICOPLMKAL = Singleton<PDAFHONNGIH>.Instance.GGMBJMLIHEO(FJLPDJOIEAI, GLMHFKJLMDP, BOFNDDFNGMD);
			if (eOICOPLMKAL == null || eOICOPLMKAL.JMHBABDFIPA() == EOICOPLMKAL.PJKOHEKBGBE.None)
			{
				MODIIMMIKEJ.HDPIPHPJHBL(NMBFAHLNFFF: false, 0u);
			}
			else
			{
				MODIIMMIKEJ.HDPIPHPJHBL(LHAKAMMMCHM, eOICOPLMKAL?.OCKHIGMCDLE ?? 0);
			}
		}

		public void JFDGPGHLCKL()
		{
		}

		public void ILPPGLBPLAA(int IHCHOJFOAAJ, int GLMHFKJLMDP, uint MFEDIPDEJIO, HGMCBKNLAEM EGPCDADEGAM, ulong FJLPDJOIEAI, int BPCOPLDPNMF, float NGCMBLLDHEB = 0f, uint BOHJCMEPBHO = 0u, uint JONOLPJOCKG = 0u, uint JFFCBKFJCGF = 0u, IGCNNBMKLBP ONOEEAHGIKL = default(IGCNNBMKLBP))
		{
			this.IHCHOJFOAAJ = IHCHOJFOAAJ;
			this.FJLPDJOIEAI = FJLPDJOIEAI;
			LFCGFHACPDA = 0;
			IGCNNBMKLBP = ONOEEAHGIKL;
			this.GLMHFKJLMDP = GLMHFKJLMDP;
			GEHDGIPELJC = MFEDIPDEJIO;
			BOFNDDFNGMD = JONOLPJOCKG;
			LFOILCBKLAK.gameObject.SetActive(value: true);
			KHPNDKKKENF = HOMJKCMHFCE.JCJLGIDCOMG(GLMHFKJLMDP);
			LBNKBHAOKOE = EGPCDADEGAM;
			if (BPCOPLDPNMF != 0)
			{
				HAGAKAADOFL dataById = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(BPCOPLDPNMF);
				uint num = 0u;
				num = ((dataById.NFNNCOGKONI == 0) ? KHPNDKKKENF.LOOJIMMPAKK : dataById.NFNNCOGKONI);
				if (BOHJCMEPBHO != 0)
				{
					num = BOHJCMEPBHO;
				}
				OOEDOMCFFAM dataById2 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(num);
				PDAAOPNPAHP = LKPKEOCIFAI.BFDPMJGGGML.GetDataById(dataById2.DHHOFLAJEIH).HBEGGIDJPLC;
				if (JFFCBKFJCGF != 0)
				{
					GDFOAKDJKJA = DPAAPGDMIKK.HOHCDIKOPPK(num, JFFCBKFJCGF);
				}
				else
				{
					GDFOAKDJKJA = DPAAPGDMIKK.HOHCDIKOPPK(num, dataById.KNBBDFBGIMH.HFIOGCOCBPK(num));
				}
			}
			else
			{
				EOICOPLMKAL eOICOPLMKAL = Singleton<PDAFHONNGIH>.Instance.GGMBJMLIHEO(FJLPDJOIEAI, GLMHFKJLMDP, JONOLPJOCKG);
				if (eOICOPLMKAL == null)
				{
					LoggerHelper.Error($"embattle netgun error{FJLPDJOIEAI} {GLMHFKJLMDP}  {JONOLPJOCKG}");
				}
				uint num2 = eOICOPLMKAL.BOHJCMEPBHO;
				if (BOHJCMEPBHO != 0)
				{
					num2 = BOHJCMEPBHO;
				}
				OOEDOMCFFAM dataById2 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(num2);
				long id = eOICOPLMKAL.DHHOFLAJEIH;
				if (dataById2 != null && num2 != 0)
				{
					id = dataById2.DHHOFLAJEIH;
				}
				PDAAOPNPAHP = LKPKEOCIFAI.BFDPMJGGGML.GetDataById(id).HBEGGIDJPLC;
				GDFOAKDJKJA = DPAAPGDMIKK.HOHCDIKOPPK(num2, JFFCBKFJCGF);
			}
			MCHMEBMFHIO.gameObject.SetActive(value: false);
			NMPOBDNDJKM.gameObject.SetActive(value: true);
			if (!HFKFGGGBOPA && (FJLPDJOIEAI != 0L || ONOEEAHGIKL.FBHCKJCJMCL != FBHCKJCJMCL.None))
			{
				if (LKPKIJMEMIM == null)
				{
					LKPKIJMEMIM = new NCLJCCDMPLC(PGBADNOLDOH);
				}
				LKPKIJMEMIM.PFFHPHLJNJK(LHAKAMMMCHM: true);
			}
			else
			{
				LKPKIJMEMIM?.PFFHPHLJNJK(LHAKAMMMCHM: false);
			}
			CNKAFOIPGLC(OKJEDAHJJBF);
		}

		public void OCJHPGDFPFE(bool IMBDBDFDNLH)
		{
			AEGBDPPNNHC = IMBDBDFDNLH;
			JBIGGKOMKII.gameObject.SetActive(value: false);
			FFEJKDNPLMJ.gameObject.SetActive(value: false);
			FGDGBMAEAKG.gameObject.SetActive(value: false);
			JPFDPLLIBHD.gameObject.SetActive(value: false);
		}

		public void ACCGEFAFJFM()
		{
			if (PDAAOPNPAHP != null)
			{
				IEOCPAILEED.CEHAOGIIMJF(this, PDAAOPNPAHP, LBNKBHAOKOE);
				NMPOBDNDJKM.gameObject.SetActive(value: true);
			}
			ALCHHMLONEK = null;
		}

		public void Update()
		{
			if (KDGGJGFCCLF != null && LKPKIJMEMIM != null)
			{
				Vector3 position = KDGGJGFCCLF.position;
				position.y -= 0.8f;
				LKPKIJMEMIM.IKFEKJOELCN(position);
				LKPKIJMEMIM.KNAHOFPMELB();
			}
		}

		public void MHEEICBDOEE()
		{
			if (MODIIMMIKEJ != null)
			{
				MODIIMMIKEJ.GCOIBHGFMOC();
				MODIIMMIKEJ = null;
			}
			if (LKPKIJMEMIM != null)
			{
				LKPKIJMEMIM.GCOIBHGFMOC();
				LKPKIJMEMIM = null;
			}
			if (DGHEKPKIGJO != null)
			{
				DGHEKPKIGJO.NIJCKENBIHJ();
				DGHEKPKIGJO = null;
			}
			if (ALCHHMLONEK != null)
			{
				ALCHHMLONEK.transform.SetParent(null, worldPositionStays: true);
				ALCHHMLONEK = null;
			}
			UnityEngine.Object.Destroy(FNBPEMFDKOM);
			FNBPEMFDKOM = null;
			UnityEngine.Object.Destroy(LFOILCBKLAK.gameObject);
		}

		public void FNDMIHJKDCP()
		{
			if (DBAHPPGCFBH != null)
			{
				PDAAOPNPAHP = LKPKEOCIFAI.BFDPMJGGGML.GetDataById(DBAHPPGCFBH.MPFHIJHNEIP).HBEGGIDJPLC;
				IEOCPAILEED.CEHAOGIIMJF(this, PDAAOPNPAHP, null);
				MCHMEBMFHIO.gameObject.SetActive(value: true);
			}
			ALCHHMLONEK = null;
		}

		[Obsolete]
		public void MCEKAMGGOMD()
		{
			float num = AJOOKCLJMAP.FEPGEJACMBK(0f - MonoSingleton<EmbattleCameraController>.IMEHFOJFKKB.NBHMLKEGHED);
			if (-45f < num && num <= 45f)
			{
				FNBPEMFDKOM.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
			}
			else if (-135f < num && num <= -45f)
			{
				FNBPEMFDKOM.transform.rotation = Quaternion.Euler(0f, -90f, 0f);
			}
			else if (45f < num && num <= 135f)
			{
				FNBPEMFDKOM.transform.rotation = Quaternion.Euler(0f, 90f, 0f);
			}
			else
			{
				FNBPEMFDKOM.transform.rotation = Quaternion.Euler(0f, -180f, 0f);
			}
		}

		public void HDDAIGOJPOO(int IHCHOJFOAAJ, int LFCGFHACPDA, ulong FJLPDJOIEAI, float NGCMBLLDHEB = 0f)
		{
			this.IHCHOJFOAAJ = IHCHOJFOAAJ;
			this.FJLPDJOIEAI = FJLPDJOIEAI;
			IGCNNBMKLBP = default;
			this.LFCGFHACPDA = LFCGFHACPDA;
			LFOILCBKLAK.gameObject.SetActive(value: true);
			DBAHPPGCFBH = LKPKEOCIFAI.BFMCMPGPCLP.GetDataById(LFCGFHACPDA);
			MCHMEBMFHIO.gameObject.SetActive(value: true);
			NMPOBDNDJKM.gameObject.SetActive(value: false);
		}

		public void JIAPGONCIHI(bool ECACABAAFDJ)
		{
			if (LKPKIJMEMIM != null)
			{
				LKPKIJMEMIM.FPNPPHIPMGF(ECACABAAFDJ);
			}
			if (LKPKIJMEMIM == null)
			{
				LKPKIJMEMIM = new NCLJCCDMPLC(PGBADNOLDOH);
			}
		}

		public void MPCNKJNKGOL(int IHCHOJFOAAJ, int GLMHFKJLMDP, uint MFEDIPDEJIO, HGMCBKNLAEM EGPCDADEGAM, int HBHJPAJAFIH, Vector3 LLKOLAIIBDB, ulong FJLPDJOIEAI, float KLPCJKLOMPL = 0f, int CPEAKGBLDIJ = 0, uint BOHJCMEPBHO = 0u, bool KMMHIGNEPFM = true, uint JONOLPJOCKG = 0u, uint JFFCBKFJCGF = 0u, IGCNNBMKLBP ONOEEAHGIKL = default(IGCNNBMKLBP))
		{
			FNDMIHJKDCP();
			ACCGEFAFJFM();
			ILPPGLBPLAA(IHCHOJFOAAJ, GLMHFKJLMDP, MFEDIPDEJIO, EGPCDADEGAM, FJLPDJOIEAI, CPEAKGBLDIJ, KLPCJKLOMPL, BOHJCMEPBHO, JONOLPJOCKG, JFFCBKFJCGF, ONOEEAHGIKL);
			BEPDNMEENHG(HBHJPAJAFIH);
			OCJHPGDFPFE(IMBDBDFDNLH: false);
			BJDCHMJOBIE();
			FNBPEMFDKOM.transform.rotation = Quaternion.Euler(LLKOLAIIBDB);
			MALPHJCBGKN = new DNNDMONFBFM(FNBPEMFDKOM, HDOAIFEKDCM: true);
			MALPHJCBGKN.IMPHIKGPAIN(PDAAOPNPAHP.BJHIGAPDGBP);
		}

		public void JMDDNNJMOKK()
		{
			if (ALCHHMLONEK != null && LANODEMMCNO != null && EJOAJLGKIAK != null)
			{
				DGHEKPKIGJO?.IGOLKHAFFFB(EJOAJLGKIAK);
			}
		}
	}

	public class LBDBDECIKBL
	{
		private class HKCIOCJAHAL
		{
			[CompilerGenerated]
			private Action<GameObject> BCALMMMEJHN__BackingField;

			[CompilerGenerated]
			private ACABMPJGECD KPMJGAPOHHA__BackingField;

			public OHMJJOBIMHE CHGOFPECIIP;

			private LBDBDECIKBL BCEKBGGLABF;

			private RuntimeAnimatorController IKNGOJFMNOC;

			public Action<GameObject> BPNKIHNBAED
			{
				[CompilerGenerated]
				get
				{
					return BCALMMMEJHN__BackingField;
				}
				[CompilerGenerated]
				private set
				{
					BCALMMMEJHN__BackingField = value;
				}
			}

			public ACABMPJGECD HCNPNEMAJHL
			{
				[CompilerGenerated]
				get
				{
					return KPMJGAPOHHA__BackingField;
				}
				[CompilerGenerated]
				private set
				{
					KPMJGAPOHHA__BackingField = value;
				}
			}

			public void BAMAOMDHNOI(UnityEngine.Object BPNAMLNEDMJ, object LCHDHKPOFMB)
			{
				GameObject gameObject = (GameObject)BPNAMLNEDMJ;
				if (CHGOFPECIIP.CIENNEBFEHB.DACFKFIJNDG != CODGBPCDCNP.eNone)
				{
					Animator component = gameObject.GetComponent<Animator>();
					KHFGAOGDAHG(component);
				}
				BCEKBGGLABF.BAMAOMDHNOI(this, gameObject, IKNGOJFMNOC);
				BPNKIHNBAED?.Invoke(gameObject);
			}

			public void BFNAAPMBGED(ACABMPJGECD IOJPEFJHEJM)
			{
				if (IOJPEFJHEJM == null)
				{
					BPNKIHNBAED = null;
					HCNPNEMAJHL = null;
				}
				else
				{
					HCNPNEMAJHL = IOJPEFJHEJM;
					BPNKIHNBAED = HCNPNEMAJHL.KKFHLPDAEHF;
				}
			}

			public HKCIOCJAHAL(LBDBDECIKBL BCLHOEEIHEF, ACABMPJGECD IOJPEFJHEJM, OHMJJOBIMHE EMPCJOMGCOF)
			{
				BCEKBGGLABF = BCLHOEEIHEF;
				HCNPNEMAJHL = IOJPEFJHEJM;
				CHGOFPECIIP = EMPCJOMGCOF;
			}

			private void KHFGAOGDAHG(Animator JODIKCJCEIP)
			{
				bool flag = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.BDAKCEJPGGK.FMHDOCKNKHF;
				HGDAPNHKOBM cIENNEBFEHB = CHGOFPECIIP.CIENNEBFEHB;
				HGMCBKNLAEM kAALBFPOOKC = CHGOFPECIIP.KAALBFPOOKC;
				string text = Singleton<JIHMNDGPNMF>.Instance.OKLEOMICCGO(cIENNEBFEHB, kAALBFPOOKC, flag, GKBBIJKAJJF: false);
				IKNGOJFMNOC = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<RuntimeAnimatorController>(text);
				bool flag2 = false;
				if ((IKNGOJFMNOC == null) & flag)
				{
					LoggerHelper.Error("找不到角色动画控制器: " + text + "，尝试使用Tools/Animator/下的工具进行生成动画！已临时替换为不生成的动画控制器！");
					flag2 = true;
					text = Singleton<JIHMNDGPNMF>.Instance.OKLEOMICCGO(cIENNEBFEHB, kAALBFPOOKC, HMGCGPEGJNL: false, GKBBIJKAJJF: false);
					IKNGOJFMNOC = Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<RuntimeAnimatorController>(text);
				}
				if (IKNGOJFMNOC != null)
				{
					JODIKCJCEIP.runtimeAnimatorController = IKNGOJFMNOC;
					if (!flag2)
					{
						Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.BDAKCEJPGGK.AHDDONHNGMP(JODIKCJCEIP, text);
					}
				}
			}
		}

		private struct MGNOHGCFOJH : IEquatable<MGNOHGCFOJH>
		{
			[CompilerGenerated]
			private GameObject GKMLJDIMHDN__BackingField;

			public readonly OHMJJOBIMHE CHGOFPECIIP;

			[CompilerGenerated]
			private RuntimeAnimatorController GBNGIPDAEGE__BackingField;

			[CompilerGenerated]
			private GameObject FKBHEMFPHJB__BackingField;

			public GameObject AMGEEMKONGM
			{
				[CompilerGenerated]
				get
				{
					return GKMLJDIMHDN__BackingField;
				}
				[CompilerGenerated]
				private set
				{
					GKMLJDIMHDN__BackingField = value;
				}
			}

			public RuntimeAnimatorController PIOKOMNHKOL
			{
				[CompilerGenerated]
				get
				{
					return GBNGIPDAEGE__BackingField;
				}
				[CompilerGenerated]
				private set
				{
					GBNGIPDAEGE__BackingField = value;
				}
			}

			public GameObject POHMDCONNLO
			{
				[CompilerGenerated]
				get
				{
					return FKBHEMFPHJB__BackingField;
				}
				[CompilerGenerated]
				private set
				{
					FKBHEMFPHJB__BackingField = value;
				}
			}

			public override bool Equals(object BPNAMLNEDMJ)
			{
				if (BPNAMLNEDMJ is MGNOHGCFOJH fAGMGGJEEDO)
				{
					return Equals(fAGMGGJEEDO);
				}
				return false;
			}

			public override int GetHashCode()
			{
				return (((AMGEEMKONGM != null) ? AMGEEMKONGM.GetHashCode() : 0) * 397) ^ CHGOFPECIIP.GetHashCode();
			}

			public bool Equals(MGNOHGCFOJH FAGMGGJEEDO)
			{
				if (object.Equals(AMGEEMKONGM, FAGMGGJEEDO.AMGEEMKONGM))
				{
					return CHGOFPECIIP.Equals(FAGMGGJEEDO.CHGOFPECIIP);
				}
				return false;
			}

			public MGNOHGCFOJH(HKCIOCJAHAL EJBEPOHNCPC, GameObject MFIFAMADAPN, RuntimeAnimatorController FKLCEKDNBNI)
			{
				AMGEEMKONGM = MFIFAMADAPN;
				CHGOFPECIIP = EJBEPOHNCPC.CHGOFPECIIP;
				PIOKOMNHKOL = FKLCEKDNBNI;
				POHMDCONNLO = null;
				if (Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.MLOGJMAEHBN)
				{
					POHMDCONNLO = Singleton<JIHMNDGPNMF>.Instance.GBNCFEAHFNK();
					POHMDCONNLO.transform.SetParent(AMGEEMKONGM.transform, worldPositionStays: false);
					POHMDCONNLO.transform.localPosition = Vector3.zero;
				}
			}

			public void GCOIBHGFMOC()
			{
				if (PIOKOMNHKOL != null)
				{
					Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(PIOKOMNHKOL);
					PIOKOMNHKOL = null;
				}
				if (POHMDCONNLO != null)
				{
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(POHMDCONNLO);
					POHMDCONNLO = null;
				}
				JPIBEPHOMCD jPIBEPHOMCD = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI;
				if (jPIBEPHOMCD == null)
				{
					NKPCJIMOOLG.HCACLDKOOCC("Model释放顺序错误");
				}
				if (jPIBEPHOMCD != null && jPIBEPHOMCD.FKNNEIIHFDK(AMGEEMKONGM, CHGOFPECIIP.KAALBFPOOKC, out var JFAPFGPBLIB))
				{
					jPIBEPHOMCD.MHKGEBCFAKA(CHGOFPECIIP.KAALBFPOOKC, JFAPFGPBLIB);
				}
				if (AMGEEMKONGM != null)
				{
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(AMGEEMKONGM);
					AMGEEMKONGM = null;
				}
			}
		}

		[CompilerGenerated]
		private sealed class KFPHJJHECHF
		{
			public OHMJJOBIMHE loadKey;

			public KFPHJJHECHF()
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

			internal bool OCNJDKKLPCD(HKCIOCJAHAL s)
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (double)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Invalid field token*/;
			}

			internal bool AIHCLAEOKKG(MGNOHGCFOJH s)
			{
				return s.CHGOFPECIIP.Equals(loadKey);
			}

			internal bool GEICAMKEACO(HKCIOCJAHAL s)
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (double)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Invalid field token*/;
			}
		}

		[CompilerGenerated]
		private sealed class NEHPFOPHAJO
		{
			public ACABMPJGECD allyRole;

			public NEHPFOPHAJO()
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

			internal bool GBDLHGGLHCN(HKCIOCJAHAL s)
			{
				return s.BPNKIHNBAED == new Action<GameObject>(allyRole.KKFHLPDAEHF);
			}
		}

		private Dictionary<ACABMPJGECD, MGNOHGCFOJH> BOALPIGJKLB = new Dictionary<ACABMPJGECD, MGNOHGCFOJH>();

		private List<HKCIOCJAHAL> KOLMOMPMBAH = new List<HKCIOCJAHAL>();

		private List<HKCIOCJAHAL> DMFOGCHDDKB = new List<HKCIOCJAHAL>();

		private List<MGNOHGCFOJH> GMILHLFEDPF = new List<MGNOHGCFOJH>();

		private int LDBDIAFFNOF = 10;

		private bool IOBHEDHELIB;

		public void CEHAOGIIMJF(ACABMPJGECD AJAJKNNAGOC, HBNAENDIDKG CINJEKNFILK, HGMCBKNLAEM EGPCDADEGAM)
		{
			NEHPFOPHAJO CS_0024_003C_003E8__locals5 = new NEHPFOPHAJO();
			CS_0024_003C_003E8__locals5.allyRole = AJAJKNNAGOC;
			if (BOALPIGJKLB.TryGetValue(CS_0024_003C_003E8__locals5.allyRole, out var value))
			{
				BOALPIGJKLB.Remove(CS_0024_003C_003E8__locals5.allyRole);
				if (value.AMGEEMKONGM != null)
				{
					value.AMGEEMKONGM.SetActive(value: false);
					GMILHLFEDPF.Add(value);
				}
			}
			foreach (HKCIOCJAHAL item in KOLMOMPMBAH)
			{
				if (item.HCNPNEMAJHL == CS_0024_003C_003E8__locals5.allyRole)
				{
					item.BFNAAPMBGED(null);
				}
			}
			DMFOGCHDDKB.RemoveAll((HKCIOCJAHAL s) => s.BPNKIHNBAED == new Action<GameObject>(CS_0024_003C_003E8__locals5.allyRole.KKFHLPDAEHF));
		}

		private void BAMAOMDHNOI(HKCIOCJAHAL EJBEPOHNCPC, GameObject MFIFAMADAPN, RuntimeAnimatorController FKLCEKDNBNI)
		{
			OHMJJOBIMHE cHGOFPECIIP = EJBEPOHNCPC.CHGOFPECIIP;
			MFIFAMADAPN.SetActive(value: false);
			HNPDKPBBNJF.IBHLNCGFODE(MFIFAMADAPN, KBEBLHEANKM.HFBHJCMDEBI, EBFLDEKGNHP: true);
			if (IOBHEDHELIB)
			{
				Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.ILNCDBKKCJG(cHGOFPECIIP, MFIFAMADAPN);
				return;
			}
			MGNOHGCFOJH mGNOHGCFOJH = new MGNOHGCFOJH(EJBEPOHNCPC, MFIFAMADAPN, FKLCEKDNBNI);
			GMILHLFEDPF.Add(mGNOHGCFOJH);
			KOLMOMPMBAH.Remove(EJBEPOHNCPC);
			foreach (HKCIOCJAHAL item2 in DMFOGCHDDKB)
			{
				if (item2.BPNKIHNBAED != null)
				{
					DMFOGCHDDKB.Remove(item2);
					KOLMOMPMBAH.Add(item2);
					OHMJJOBIMHE cHGOFPECIIP2 = item2.CHGOFPECIIP;
					Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.KCDMJEEBMIH(cHGOFPECIIP2.CIENNEBFEHB, cHGOFPECIIP2.GEHDGIPELJC, cHGOFPECIIP2.KAALBFPOOKC, item2.BAMAOMDHNOI, null);
					break;
				}
			}
			DMFOGCHDDKB.RemoveAll((HKCIOCJAHAL s) => s.HCNPNEMAJHL == null);
			if (EJBEPOHNCPC.HCNPNEMAJHL != null && BOALPIGJKLB.ContainsKey(EJBEPOHNCPC.HCNPNEMAJHL))
			{
				JHHBKCLPACI(EJBEPOHNCPC.HCNPNEMAJHL, mGNOHGCFOJH);
			}
			while (GMILHLFEDPF.Count > 3)
			{
				UnityEngine.Debug.LogWarning($"m_TempCacheRoles.Count:{GMILHLFEDPF.Count}");
				MGNOHGCFOJH item = GMILHLFEDPF.get_Item(0);
				GMILHLFEDPF.Remove(item);
				item.GCOIBHGFMOC();
			}
		}

		public void LBKEGMOEKKI(ACABMPJGECD AJAJKNNAGOC, HBNAENDIDKG CINJEKNFILK, HGMCBKNLAEM EGPCDADEGAM)
		{
			KFPHJJHECHF CS_0024_003C_003E8__locals4 = new KFPHJJHECHF();
			CS_0024_003C_003E8__locals4.loadKey = new OHMJJOBIMHE(CINJEKNFILK, AJAJKNNAGOC.GEHDGIPELJC, EGPCDADEGAM);
			if (BOALPIGJKLB.Count < LDBDIAFFNOF)
			{
				if (BOALPIGJKLB.ContainsKey(AJAJKNNAGOC))
				{
					BOALPIGJKLB.TryGetValue(AJAJKNNAGOC, out var value);
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(value.AMGEEMKONGM);
					BOALPIGJKLB.Remove(AJAJKNNAGOC);
				}
				BOALPIGJKLB.Add(AJAJKNNAGOC, default);
				MGNOHGCFOJH lJMIIGNOPLL = GMILHLFEDPF.FirstOrDefault((MGNOHGCFOJH s) => s.CHGOFPECIIP.Equals(CS_0024_003C_003E8__locals4.loadKey));
				if (lJMIIGNOPLL.AMGEEMKONGM != null)
				{
					JHHBKCLPACI(AJAJKNNAGOC, lJMIIGNOPLL);
					AJAJKNNAGOC.KKFHLPDAEHF(lJMIIGNOPLL.AMGEEMKONGM);
					return;
				}
				HKCIOCJAHAL hKCIOCJAHAL = KOLMOMPMBAH.FirstOrDefault((HKCIOCJAHAL s) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (double)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: Invalid field token*/;
				});
				if (hKCIOCJAHAL != null)
				{
					hKCIOCJAHAL.BFNAAPMBGED(AJAJKNNAGOC);
					return;
				}
				hKCIOCJAHAL = DMFOGCHDDKB.FirstOrDefault((HKCIOCJAHAL s) =>
				{
					if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					((double[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (double)/*Error near IL_0003: Stack underflow*/;
					/*Error near IL_0003: Invalid field token*/;
				});
				if (hKCIOCJAHAL != null)
				{
					hKCIOCJAHAL.BFNAAPMBGED(AJAJKNNAGOC);
				}
				else if (KOLMOMPMBAH.Count < LDBDIAFFNOF)
				{
					HKCIOCJAHAL hKCIOCJAHAL2 = new HKCIOCJAHAL(this, AJAJKNNAGOC, CS_0024_003C_003E8__locals4.loadKey);
					hKCIOCJAHAL2.BFNAAPMBGED(AJAJKNNAGOC);
					KOLMOMPMBAH.Add(hKCIOCJAHAL2);
					Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.KCDMJEEBMIH(CINJEKNFILK, AJAJKNNAGOC.GEHDGIPELJC, EGPCDADEGAM, hKCIOCJAHAL2.BAMAOMDHNOI, null);
				}
				else
				{
					DMFOGCHDDKB.Add(new HKCIOCJAHAL(this, AJAJKNNAGOC, CS_0024_003C_003E8__locals4.loadKey));
				}
				return;
			}
			throw new Exception("");
		}

		public void GCOIBHGFMOC()
		{
			IOBHEDHELIB = true;
			DMFOGCHDDKB.Clear();
			foreach (KeyValuePair<ACABMPJGECD, MGNOHGCFOJH> item in BOALPIGJKLB)
			{
				if (item.Value.AMGEEMKONGM != null)
				{
					OHMJJOBIMHE cHGOFPECIIP = item.Value.CHGOFPECIIP;
					Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.ILNCDBKKCJG(cHGOFPECIIP, item.Value.AMGEEMKONGM);
					item.Value.AMGEEMKONGM.SetActive(value: true);
				}
				if (item.Value.POHMDCONNLO != null)
				{
					Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(item.Value.POHMDCONNLO);
				}
			}
			BOALPIGJKLB.Clear();
			foreach (MGNOHGCFOJH item2 in GMILHLFEDPF)
			{
				item2.GCOIBHGFMOC();
			}
			GMILHLFEDPF.Clear();
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object o) =>
			{
				_ = 3;
				/*Error near IL_0001: Unknown opcode: 0xCB*/;
			});
		}

		private void JHHBKCLPACI(ACABMPJGECD EMPCJOMGCOF, MGNOHGCFOJH LJMIIGNOPLL)
		{
			BOALPIGJKLB.set_Item(EMPCJOMGCOF, LJMIIGNOPLL);
			GMILHLFEDPF.Remove(LJMIIGNOPLL);
		}
	}

	public class LMMJAAALBLA
	{
		public class DIPDNKBDKBM : HLCCGHLDKFA
		{
			private LMMJAAALBLA JPBCMMBDKFL;

			private List<HCMHFFBNNNK> FJAJKLJGFFD = new List<HCMHFFBNNNK>();

			[CompilerGenerated]
			private bool ABAMFBMOEKG(GCGBHHKAGEM DMLAAAJAFLL)
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xCD*/;
			}

			public void OCHEEHEMFOP(bool IMBDBDFDNLH)
			{
				foreach (HCMHFFBNNNK item in FJAJKLJGFFD)
				{
					if (item.DMLAAAJAFLL != null)
					{
						item.OCHEEHEMFOP(IMBDBDFDNLH);
					}
				}
			}

			public void FHLEGIMFMEG()
			{
				KCNALCBOMGF jMCIPLKBBGP = JPBCMMBDKFL.JMCIPLKBBGP;
				foreach (HCMHFFBNNNK item in FJAJKLJGFFD)
				{
					if (item.DMLAAAJAFLL != null)
					{
						bool ePBGDCGFGFC = jMCIPLKBBGP.JMAENECPICF(item.KCIPGHLBBGI, item.DMLAAAJAFLL.FJLPDJOIEAI, item.DMLAAAJAFLL.BOFNDDFNGMD);
						item.FPJAMOLLBHO(ePBGDCGFGFC);
						item.FHLEGIMFMEG();
					}
				}
			}

			public override void MHEEICBDOEE()
			{
				foreach (HCMHFFBNNNK item in FJAJKLJGFFD)
				{
					item.MHEEICBDOEE();
				}
				FJAJKLJGFFD.Clear();
				base.MHEEICBDOEE();
			}

			[CompilerGenerated]
			private bool KHDHDAKNGDK(GCGBHHKAGEM DMLAAAJAFLL)
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xCD*/;
			}

			public void FPJAMOLLBHO(bool EPBGDCGFGFC)
			{
				foreach (HCMHFFBNNNK item in FJAJKLJGFFD)
				{
					if (item.DMLAAAJAFLL != null)
					{
						item.FPJAMOLLBHO(EPBGDCGFGFC);
					}
				}
			}

			public void JHEIGOCNFAF()
			{
				foreach (HCMHFFBNNNK item in FJAJKLJGFFD)
				{
					if (item.DMLAAAJAFLL != null)
					{
						item.OCJHPGDFPFE(IMBDBDFDNLH: false);
					}
				}
			}

			private void GEIKCBLOHBK(HCMHFFBNNNK OIAPNLFMIFI)
			{
				int gLMHFKJLMDP = OIAPNLFMIFI.KCIPGHLBBGI;
				ulong fJLPDJOIEAI = OIAPNLFMIFI.DMLAAAJAFLL.FJLPDJOIEAI;
				GCGBHHKAGEM gCGBHHKAGEM = OIAPNLFMIFI.DMLAAAJAFLL;
				int num = JPBCMMBDKFL.JMCIPLKBBGP.PENPPFHAHML.PLIAKPIMEOB.PAPJDGEPNMB;
				bool dNHHPGLJFGP = 28 == num || 34 == num || 51 == num;
				bool jMHJAEOMCGD = 34 == num || 51 == num;
				OIAPNLFMIFI.MPCNKJNKGOL(gCGBHHKAGEM, dNHHPGLJFGP, JJGCJDLBELD: false, gCGBHHKAGEM.JJDBINEHHEK, jMHJAEOMCGD, NLCEOGLCJCH, MODMNHLNGJB: true);
				bool ePBGDCGFGFC = JPBCMMBDKFL.JMCIPLKBBGP.JMAENECPICF(gLMHFKJLMDP, fJLPDJOIEAI, gCGBHHKAGEM.BOFNDDFNGMD);
				OIAPNLFMIFI.FPJAMOLLBHO(ePBGDCGFGFC);
			}

			public DIPDNKBDKBM(LMMJAAALBLA FNHAJCKGKGP, Transform IIHMKDNGOAA)
				: base(IIHMKDNGOAA)
			{
				JPBCMMBDKFL = FNHAJCKGKGP;
			}

			public override void GEIKCBLOHBK()
			{
				foreach (HCMHFFBNNNK item in FJAJKLJGFFD)
				{
					if (item.DMLAAAJAFLL != null)
					{
						GEIKCBLOHBK(item);
					}
				}
			}

			protected override void LJPJGLFFJGH()
			{
				foreach (HCMHFFBNNNK item in FJAJKLJGFFD)
				{
					item.MHEEICBDOEE();
				}
				FJAJKLJGFFD.Clear();
				LHNGKALMHLN.FEGOPPKBHKH(EPLNBDHOFMK.transform);
				int num = JPBCMMBDKFL.JMCIPLKBBGP.PENPPFHAHML.PLIAKPIMEOB.PAPJDGEPNMB;
				bool dNHHPGLJFGP = 28 == num || 34 == num || 51 == num;
				bool jMHJAEOMCGD = 34 == num || 51 == num;
				foreach (JNGHCLDEGDI item2 in NEPGIDBICHN.EAIDKDPDABO)
				{
					HCMHFFBNNNK hCMHFFBNNNK = new HCMHFFBNNNK(EPLNBDHOFMK.GHHMGPGKEBD(), JPBCMMBDKFL.JMCIPLKBBGP.NMIAKKDMMJK);
					int iHCHOJFOAAJ = (int)item2.LKOCAJICBBD.BJHIGAPDGBP;
					IGCNNBMKLBP iGCNNBMKLBP = new IGCNNBMKLBP
					{
						DFIKIPCKPHC = NEPGIDBICHN.NHCBICKFKIJ,
						FBHCKJCJMCL = ((!NEPGIDBICHN.IICAHBOKHMA) ? FBHCKJCJMCL.User : FBHCKJCJMCL.Preset)
					};
					JPBCMMBDKFL.MKGFFKFFPMO(iHCHOJFOAAJ, NEPGIDBICHN.FMMHLGLPKKM, item2.LKOCAJICBBD.BOFNDDFNGMD, iGCNNBMKLBP, out var DCAPJGFNDFA);
					if (DCAPJGFNDFA == null)
					{
						JPBCMMBDKFL.NKBIBKMHPGO.RemoveAll((GCGBHHKAGEM DMLAAAJAFLL) =>
						{
							if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
							{
								/*Error: Invalid branch target*/;
							}
							/*Error near IL_0002: Unknown opcode: 0xCD*/;
						});
						JPBCMMBDKFL.MOBDOOECLBB.RemoveAll((GCGBHHKAGEM DMLAAAJAFLL) =>
						{
							if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
							{
								/*Error: Invalid branch target*/;
							}
							/*Error near IL_0002: Unknown opcode: 0xCD*/;
						});
						uint pAPNJOHELJJ = 0u;
						if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is PDGJKNFBLCF pDGJKNFBLCF)
						{
							pAPNJOHELJJ = pDGJKNFBLCF.KAHENOIHBPM;
						}
						foreach (JNGHCLDEGDI item3 in NEPGIDBICHN.EAIDKDPDABO)
						{
							if (!NEPGIDBICHN.IICAHBOKHMA)
							{
								JKJMBBELLHG jKJMBBELLHG = new JKJMBBELLHG(NEPGIDBICHN.FMMHLGLPKKM, item3.LKOCAJICBBD);
								jKJMBBELLHG.BOFNDDFNGMD = item3.LKOCAJICBBD.BOFNDDFNGMD;
								EOICOPLMKAL lNFLJEKNLOI = jKJMBBELLHG.LNFLJEKNLOI;
								if (lNFLJEKNLOI.GOOJKACKHMK != null)
								{
									lNFLJEKNLOI.GOOJKACKHMK.KOPEKKOAHAD = lNFLJEKNLOI.IHCHOJFOAAJ;
								}
								JPBCMMBDKFL.NKBIBKMHPGO.Add(new GCGBHHKAGEM
								{
									GGPDLNPIDDF = lNFLJEKNLOI,
									IHCHOJFOAAJ = (int)lNFLJEKNLOI.IHCHOJFOAAJ,
									GLMHFKJLMDP = (int)lNFLJEKNLOI.IHCHOJFOAAJ,
									EGPCDADEGAM = lNFLJEKNLOI.GOOJKACKHMK.HGMCBKNLAEM,
									BNNAFAOJJNA = lNFLJEKNLOI.GOOJKACKHMK.BNNAFAOJJNA,
									GAMCGHEEOII = lNFLJEKNLOI.GOOJKACKHMK.LNFLJEKNLOI,
									OHOBGIGFMNL = lNFLJEKNLOI.GOPBIHCCKAD,
									EFKLPICPEEE = lNFLJEKNLOI,
									FJLPDJOIEAI = NEPGIDBICHN.FMMHLGLPKKM,
									IGCNNBMKLBP = iGCNNBMKLBP,
									LOFOELMBDBM = NEPGIDBICHN.MOLMKCBPIAH,
									BDCDGEHFBAO = ((jKJMBBELLHG.EIBILALLMAF != 0) ? ((int)jKJMBBELLHG.EIBILALLMAF) : lNFLJEKNLOI.IHEAEIAIEAK),
									BOHJCMEPBHO = lNFLJEKNLOI.BOHJCMEPBHO,
									JJDBINEHHEK = lNFLJEKNLOI.JJDBINEHHEK,
									GEHDGIPELJC = jKJMBBELLHG.GEHDGIPELJC,
									DFEOLOMNKLF = Singleton<KILGDGPEMBF>.Instance.LDCPEAGNBFE(num, (uint)lNFLJEKNLOI.IHCHOJFOAAJ, lNFLJEKNLOI.FEPEPHPEMFG),
									FEPEPHPEMFG = lNFLJEKNLOI.FEPEPHPEMFG,
									JFFCBKFJCGF = jKJMBBELLHG.HJAMBANEMFE
								});
								JPBCMMBDKFL.MOBDOOECLBB.Add(new GCGBHHKAGEM
								{
									GGPDLNPIDDF = lNFLJEKNLOI,
									IHCHOJFOAAJ = (int)lNFLJEKNLOI.IHCHOJFOAAJ,
									GLMHFKJLMDP = (int)lNFLJEKNLOI.IHCHOJFOAAJ,
									OHOBGIGFMNL = lNFLJEKNLOI.GOPBIHCCKAD,
									EGPCDADEGAM = lNFLJEKNLOI.GOOJKACKHMK.HGMCBKNLAEM,
									BNNAFAOJJNA = lNFLJEKNLOI.GOOJKACKHMK.BNNAFAOJJNA,
									GAMCGHEEOII = lNFLJEKNLOI.GOOJKACKHMK.LNFLJEKNLOI,
									EFKLPICPEEE = lNFLJEKNLOI,
									FJLPDJOIEAI = NEPGIDBICHN.FMMHLGLPKKM,
									IGCNNBMKLBP = iGCNNBMKLBP,
									LOFOELMBDBM = NEPGIDBICHN.MOLMKCBPIAH,
									BDCDGEHFBAO = ((jKJMBBELLHG.EIBILALLMAF != 0) ? ((int)jKJMBBELLHG.EIBILALLMAF) : lNFLJEKNLOI.IHEAEIAIEAK),
									BOHJCMEPBHO = lNFLJEKNLOI.BOHJCMEPBHO,
									JJDBINEHHEK = lNFLJEKNLOI.JJDBINEHHEK,
									GEHDGIPELJC = jKJMBBELLHG.GEHDGIPELJC,
									DFEOLOMNKLF = Singleton<KILGDGPEMBF>.Instance.LDCPEAGNBFE(num, (uint)lNFLJEKNLOI.IHCHOJFOAAJ, lNFLJEKNLOI.FEPEPHPEMFG),
									FEPEPHPEMFG = lNFLJEKNLOI.FEPEPHPEMFG,
									AKNFJHCHJON = (IPJEBGDPLAL)num,
									MNNNIHOLCKC = ((num == 51) ? Singleton<JMFPODHBGBC>.Instance.IHMEHIKMOED(pAPNJOHELJJ, (int)lNFLJEKNLOI.IHCHOJFOAAJ, CNGDKBAHIJF: false) : (-1)),
									JFFCBKFJCGF = jKJMBBELLHG.HJAMBANEMFE
								});
							}
							else
							{
								HAGAKAADOFL dataById = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(item2.LKOCAJICBBD.BJHIGAPDGBP);
								PCODPEIDJAH pCODPEIDJAH = HOMJKCMHFCE.JCJLGIDCOMG(dataById.PLGPDIPMBIF);
								uint num2 = 0u;
								num2 = ((dataById.NFNNCOGKONI == 0) ? pCODPEIDJAH.LOOJIMMPAKK : dataById.NFNNCOGKONI);
								HGMCBKNLAEM eGPCDADEGAM = new HGMCBKNLAEM(dataById.FBCJAAKEGHB, dataById.PHBCGJMFMLO);
								JPBCMMBDKFL.NKBIBKMHPGO.Add(new GCGBHHKAGEM
								{
									IHCHOJFOAAJ = (int)dataById.BJHIGAPDGBP,
									OHOBGIGFMNL = pCODPEIDJAH,
									EHBNNDDALNE = (int)dataById.PLGPDIPMBIF,
									EGPCDADEGAM = eGPCDADEGAM,
									GLMHFKJLMDP = (int)dataById.BJHIGAPDGBP,
									EFKLPICPEEE = new CFMFBPGFFMN(),
									FJLPDJOIEAI = 0uL,
									LOFOELMBDBM = JPKBLHJDOAI.MEKONCAOKFG(dataById.LOFOELMBDBM),
									BDCDGEHFBAO = Singleton<JPNCPBHPNLA>.Instance.GLOAPAPKPAK((int)dataById.BJHIGAPDGBP),
									BOHJCMEPBHO = num2,
									JJDBINEHHEK = (int)dataById.JJDBINEHHEK,
									GEHDGIPELJC = dataById.GEHDGIPELJC,
									DDABKALGGJE = true,
									LKMLPPIFJDI = dataById,
									CHCCJDAGIJP = false,
									IGCNNBMKLBP = iGCNNBMKLBP
								});
								JPBCMMBDKFL.MOBDOOECLBB.Add(new GCGBHHKAGEM
								{
									IHCHOJFOAAJ = (int)dataById.BJHIGAPDGBP,
									OHOBGIGFMNL = pCODPEIDJAH,
									EHBNNDDALNE = (int)dataById.PLGPDIPMBIF,
									EGPCDADEGAM = eGPCDADEGAM,
									GLMHFKJLMDP = (int)dataById.BJHIGAPDGBP,
									EFKLPICPEEE = new CFMFBPGFFMN(),
									FJLPDJOIEAI = 0uL,
									LOFOELMBDBM = JPKBLHJDOAI.MEKONCAOKFG(dataById.LOFOELMBDBM),
									BDCDGEHFBAO = Singleton<JPNCPBHPNLA>.Instance.GLOAPAPKPAK((int)dataById.BJHIGAPDGBP),
									BOHJCMEPBHO = num2,
									JJDBINEHHEK = (int)dataById.JJDBINEHHEK,
									GEHDGIPELJC = dataById.GEHDGIPELJC,
									DDABKALGGJE = true,
									LKMLPPIFJDI = dataById,
									CHCCJDAGIJP = false,
									IGCNNBMKLBP = iGCNNBMKLBP
								});
							}
						}
						JPBCMMBDKFL.MKGFFKFFPMO(iHCHOJFOAAJ, NEPGIDBICHN.FMMHLGLPKKM, item2.LKOCAJICBBD.BOFNDDFNGMD, iGCNNBMKLBP, out DCAPJGFNDFA);
					}
					hCMHFFBNNNK.MPCNKJNKGOL(DCAPJGFNDFA, dNHHPGLJFGP, JJGCJDLBELD: false, DCAPJGFNDFA.JJDBINEHHEK, jMHJAEOMCGD, NLCEOGLCJCH, MODMNHLNGJB: true);
					FJAJKLJGFFD.Add(hCMHFFBNNNK);
				}
				for (int num3 = NEPGIDBICHN.EAIDKDPDABO.Length; num3 < 3; num3++)
				{
					HCMHFFBNNNK hCMHFFBNNNK2 = new HCMHFFBNNNK(EPLNBDHOFMK.GHHMGPGKEBD(), JPBCMMBDKFL.JMCIPLKBBGP.NMIAKKDMMJK);
					hCMHFFBNNNK2.OJLHDICNEFC(NLCEOGLCJCH);
					FJAJKLJGFFD.Add(hCMHFFBNNNK2);
				}
			}
		}

		[CompilerGenerated]
		private sealed class EJIHOIMCHEK
		{
			public GCGBHHKAGEM data;

			public LMMJAAALBLA _003C_003E4__this;

			internal void MBIACMGHHPF(int ret)
			{
				CEAEFDODDFO cEAEFDODDFO = Singleton<PDAFHONNGIH>.Instance.LBPHPCGLMPA(data.FJLPDJOIEAI, (uint)data.IHCHOJFOAAJ, data.BOFNDDFNGMD);
				if (cEAEFDODDFO != null)
				{
					data.GGPDLNPIDDF?.PKBKGFGNFBL(cEAEFDODDFO);
					if (data.GGPDLNPIDDF?.GOOJKACKHMK != null)
					{
						data.GGPDLNPIDDF.GOOJKACKHMK.KOPEKKOAHAD = data.IHCHOJFOAAJ;
					}
					if (data.GGPDLNPIDDF?.GOOJKACKHMK?.HGMCBKNLAEM != null)
					{
						data.EGPCDADEGAM = data.GGPDLNPIDDF.GOOJKACKHMK.HGMCBKNLAEM;
					}
					_003C_003E4__this.JMCIPLKBBGP.NMIAKKDMMJK.ACKHELIEMDB(data, DOPNDNCHIAB: true);
				}
				else
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(211005u, null);
				}
			}

			public EJIHOIMCHEK()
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

		private readonly KCNALCBOMGF JMCIPLKBBGP;

		private List<GCGBHHKAGEM> CIOLIJICOPN = new List<GCGBHHKAGEM>();

		private List<GCGBHHKAGEM> BNHABBBPCLF;

		private List<GCGBHHKAGEM> FFLOHJDKPJO;

		private List<GCGBHHKAGEM> MOBDOOECLBB;

		private List<GCGBHHKAGEM> NKBIBKMHPGO = new List<GCGBHHKAGEM>();

		private List<RolePublicCmdData> APKNDKEHAGJ = new List<RolePublicCmdData>();

		public DGHGNGIONNK OPPFBBOPKHN;

		private List<HCMHFFBNNNK> KAOAOEOAODF = new List<HCMHFFBNNNK>();

		private List<DIPDNKBDKBM> DPOOGFKAEPK = new List<DIPDNKBDKBM>();

		public HashSet<int> NAAMOKFHOBO = new HashSet<int>();

		public HashSet<int> GGNBCBBEBGA = new HashSet<int>();

		public HashSet<int> PAMNCMPEDFH = new HashSet<int>();

		public HashSet<int> CMJGDIEBBEK = new HashSet<int>();

		public HashSet<int> JJEKKNJLJCA = new HashSet<int>();

		public List<GCGBHHKAGEM> HFDPDDEDIIB = new List<GCGBHHKAGEM>();

		[CompilerGenerated]
		private int GIMHJBEONBK__BackingField;

		public int DDEIKODOIEO = 2;

		public bool OFLGPAKGKCC;

		public int PEIAFNOBIKC
		{
			[CompilerGenerated]
			get
			{
				return GIMHJBEONBK__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				GIMHJBEONBK__BackingField = value;
			}
		}

		public int POCDCELAKDE
		{
			get
			{
				if (CIOLIJICOPN == null)
				{
					return 0;
				}
				int num = 0;
				foreach (GCGBHHKAGEM item in CIOLIJICOPN)
				{
					if (item.DFEOLOMNKLF > 0)
					{
						num++;
					}
				}
				return num;
			}
		}

		private int ILMIJHJKJJH(GCGBHHKAGEM ACCGGGPIHAM, GCGBHHKAGEM FMDHHEJLPML)
		{
			int num = OJMNLPLGJFI(ACCGGGPIHAM, FMDHHEJLPML);
			if (num != 0)
			{
				return num;
			}
			if (HBGLOLBPHID(ACCGGGPIHAM, FMDHHEJLPML, out var IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (ACCGGGPIHAM.FNHGFHMBMMB && !FMDHHEJLPML.FNHGFHMBMMB)
			{
				return -1;
			}
			if (!ACCGGGPIHAM.FNHGFHMBMMB && FMDHHEJLPML.FNHGFHMBMMB)
			{
				return 1;
			}
			if (FMDHHEJLPML.JJDBINEHHEK - ACCGGGPIHAM.JJDBINEHHEK != 0)
			{
				if (ACCGGGPIHAM.JJDBINEHHEK - FMDHHEJLPML.JJDBINEHHEK <= 0)
				{
					return -1;
				}
				return 1;
			}
			return ACCGGGPIHAM.IHCHOJFOAAJ - FMDHHEJLPML.IHCHOJFOAAJ;
		}

		private int BJJPJHPPHCJ(GCGBHHKAGEM ACCGGGPIHAM, GCGBHHKAGEM FMDHHEJLPML)
		{
			int num = OJMNLPLGJFI(ACCGGGPIHAM, FMDHHEJLPML);
			if (num != 0)
			{
				return num;
			}
			if (HBGLOLBPHID(ACCGGGPIHAM, FMDHHEJLPML, out var IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (ACCGGGPIHAM.FNHGFHMBMMB && !FMDHHEJLPML.FNHGFHMBMMB)
			{
				return -1;
			}
			if (!ACCGGGPIHAM.FNHGFHMBMMB && FMDHHEJLPML.FNHGFHMBMMB)
			{
				return 1;
			}
			if (ONKNGPDEFDK(ACCGGGPIHAM, FMDHHEJLPML, out IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (KJPELJDHAFL(ACCGGGPIHAM, FMDHHEJLPML, out IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (HIDAHCKGAIO(ACCGGGPIHAM, FMDHHEJLPML, out IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (FMDHHEJLPML.JJDBINEHHEK - ACCGGGPIHAM.JJDBINEHHEK != 0)
			{
				if (ACCGGGPIHAM.JJDBINEHHEK - FMDHHEJLPML.JJDBINEHHEK <= 0)
				{
					return -1;
				}
				return 1;
			}
			return ACCGGGPIHAM.IHCHOJFOAAJ - FMDHHEJLPML.IHCHOJFOAAJ;
		}

		public GCGBHHKAGEM KOFIEOGGGPK()
		{
			foreach (GCGBHHKAGEM item in CIOLIJICOPN)
			{
				if (item.AEGBDPPNNHC)
				{
					return item;
				}
			}
			return null;
		}

		private int EHOGJELGCEO(GCGBHHKAGEM ACCGGGPIHAM, GCGBHHKAGEM FMDHHEJLPML)
		{
			int num = OJMNLPLGJFI(ACCGGGPIHAM, FMDHHEJLPML);
			if (num != 0)
			{
				return num;
			}
			if (HBGLOLBPHID(ACCGGGPIHAM, FMDHHEJLPML, out var IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (ACCGGGPIHAM.FNHGFHMBMMB && !FMDHHEJLPML.FNHGFHMBMMB)
			{
				return -1;
			}
			if (!ACCGGGPIHAM.FNHGFHMBMMB && FMDHHEJLPML.FNHGFHMBMMB)
			{
				return 1;
			}
			if (ONKNGPDEFDK(ACCGGGPIHAM, FMDHHEJLPML, out IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (KJPELJDHAFL(ACCGGGPIHAM, FMDHHEJLPML, out IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (HIDAHCKGAIO(ACCGGGPIHAM, FMDHHEJLPML, out IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (FMDHHEJLPML.BDCDGEHFBAO - ACCGGGPIHAM.BDCDGEHFBAO != 0)
			{
				if (ACCGGGPIHAM.BDCDGEHFBAO - FMDHHEJLPML.BDCDGEHFBAO <= 0)
				{
					return -1;
				}
				return 1;
			}
			return ACCGGGPIHAM.IHCHOJFOAAJ - FMDHHEJLPML.IHCHOJFOAAJ;
		}

		public void EJIFEKBPJOB()
		{
			JMCIPLKBBGP?.HCLGHIJEOGA.NHDMAFCHFIK(0, 0uL);
			using List<GCGBHHKAGEM>.Enumerator enumerator = CIOLIJICOPN.GetEnumerator();
			while (enumerator.MoveNext())
			{
				EJIHOIMCHEK CS_0024_003C_003E8__locals19 = new EJIHOIMCHEK();
				CS_0024_003C_003E8__locals19._003C_003E4__this = this;
				CS_0024_003C_003E8__locals19.data = enumerator.Current;
				if (CS_0024_003C_003E8__locals19.data.FNHGFHMBMMB || CS_0024_003C_003E8__locals19.data.OHCCLHJDJLH || CS_0024_003C_003E8__locals19.data.FJLPDJOIEAI == 0)
				{
					continue;
				}
				int iHGGHEGNJIJ = ((!CS_0024_003C_003E8__locals19.data.LPCBOMAHIII) ? 1 : 2);
				Singleton<PDAFHONNGIH>.Instance.FANABCAICIM(CS_0024_003C_003E8__locals19.data.FJLPDJOIEAI, iHGGHEGNJIJ, (int ret) =>
				{
					CEAEFDODDFO cEAEFDODDFO = Singleton<PDAFHONNGIH>.Instance.LBPHPCGLMPA(CS_0024_003C_003E8__locals19.data.FJLPDJOIEAI, (uint)CS_0024_003C_003E8__locals19.data.IHCHOJFOAAJ, CS_0024_003C_003E8__locals19.data.BOFNDDFNGMD);
					if (cEAEFDODDFO != null)
					{
						CS_0024_003C_003E8__locals19.data.GGPDLNPIDDF?.PKBKGFGNFBL(cEAEFDODDFO);
						if (CS_0024_003C_003E8__locals19.data.GGPDLNPIDDF?.GOOJKACKHMK != null)
						{
							CS_0024_003C_003E8__locals19.data.GGPDLNPIDDF.GOOJKACKHMK.KOPEKKOAHAD = CS_0024_003C_003E8__locals19.data.IHCHOJFOAAJ;
						}
						if (CS_0024_003C_003E8__locals19.data.GGPDLNPIDDF?.GOOJKACKHMK?.HGMCBKNLAEM != null)
						{
							CS_0024_003C_003E8__locals19.data.EGPCDADEGAM = CS_0024_003C_003E8__locals19.data.GGPDLNPIDDF.GOOJKACKHMK.HGMCBKNLAEM;
						}
						CS_0024_003C_003E8__locals19._003C_003E4__this.JMCIPLKBBGP.NMIAKKDMMJK.ACKHELIEMDB(CS_0024_003C_003E8__locals19.data, DOPNDNCHIAB: true);
					}
					else
					{
						Singleton<MessageSystemEx>.Instance.SendMessage(211005u, null);
					}
				});
				break;
			}
		}

		private int OAGGLLPHFBC(GCGBHHKAGEM ACCGGGPIHAM, GCGBHHKAGEM FMDHHEJLPML)
		{
			int num = OJMNLPLGJFI(ACCGGGPIHAM, FMDHHEJLPML);
			if (num != 0)
			{
				return num;
			}
			if (HBGLOLBPHID(ACCGGGPIHAM, FMDHHEJLPML, out var IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (ACCGGGPIHAM.FNHGFHMBMMB && !FMDHHEJLPML.FNHGFHMBMMB)
			{
				return -1;
			}
			if (!ACCGGGPIHAM.FNHGFHMBMMB && FMDHHEJLPML.FNHGFHMBMMB)
			{
				return 1;
			}
			if (ONKNGPDEFDK(ACCGGGPIHAM, FMDHHEJLPML, out IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (KJPELJDHAFL(ACCGGGPIHAM, FMDHHEJLPML, out IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (HIDAHCKGAIO(ACCGGGPIHAM, FMDHHEJLPML, out IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (FMDHHEJLPML.OHOBGIGFMNL.LLHOLOLDGHL - ACCGGGPIHAM.OHOBGIGFMNL.LLHOLOLDGHL != 0)
			{
				if (ACCGGGPIHAM.OHOBGIGFMNL.LLHOLOLDGHL - FMDHHEJLPML.OHOBGIGFMNL.LLHOLOLDGHL <= 0)
				{
					return -1;
				}
				return 1;
			}
			return ACCGGGPIHAM.IHCHOJFOAAJ - FMDHHEJLPML.IHCHOJFOAAJ;
		}

		private bool HBGLOLBPHID(GCGBHHKAGEM ACCGGGPIHAM, GCGBHHKAGEM FMDHHEJLPML, out int IMBDBDFDNLH)
		{
			if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
			{
				/*Error near IL_0007: Invalid branch target*/;
			}
			_ = 3;
			/*Error near IL_001c: Invalid branch target*/;
		}

		private bool HIDAHCKGAIO(GCGBHHKAGEM ACCGGGPIHAM, GCGBHHKAGEM FMDHHEJLPML, out int IMBDBDFDNLH)
		{
			//IL_0008: Invalid comparison between Unknown and I4
			if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
			{
				if ((int)/*Error near IL_000a: Stack underflow*/ <= 7)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000f: Stack underflow*/ <= /*Error near IL_000f: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_000f: Metadata token must be either a methoddef, memberref or methodspec*/;
			}
			if (/*Error near IL_002e: Stack underflow*/ >= /*Error near IL_002e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0033: Stack underflow*/ > /*Error near IL_0033: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		public void NHDMAFCHFIK(int IHCHOJFOAAJ, ulong FJLPDJOIEAI = 0uL, uint JONOLPJOCKG = 0u)
		{
			foreach (GCGBHHKAGEM item in BNHABBBPCLF)
			{
				item.AEGBDPPNNHC = item.FJLPDJOIEAI == FJLPDJOIEAI && item.IHCHOJFOAAJ == IHCHOJFOAAJ && item.BOFNDDFNGMD == JONOLPJOCKG;
			}
			KCNALCBOMGF jMCIPLKBBGP = JMCIPLKBBGP;
			foreach (HCMHFFBNNNK item2 in KAOAOEOAODF)
			{
				bool ePBGDCGFGFC = jMCIPLKBBGP.JMAENECPICF(item2.KCIPGHLBBGI, item2.DMLAAAJAFLL.FJLPDJOIEAI, item2.DMLAAAJAFLL.BOFNDDFNGMD);
				item2.FPJAMOLLBHO(ePBGDCGFGFC);
				item2.FHLEGIMFMEG();
			}
			foreach (DIPDNKBDKBM item3 in DPOOGFKAEPK)
			{
				item3.FHLEGIMFMEG();
			}
		}

		private unsafe bool ONKNGPDEFDK(GCGBHHKAGEM ACCGGGPIHAM, GCGBHHKAGEM FMDHHEJLPML, out int IMBDBDFDNLH)
		{
			//IL_000c: Invalid comparison between I4 and F4
			//IL_000f: Invalid comparison between Unknown and I4
			//IL_0012: Invalid comparison between Unknown and I4
			//IL_001f: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
			{
				if (6f <= 1.4381246E+34f)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0011: Stack underflow*/ > 7)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0017: Stack underflow*/ <= (int)(*(short*)(nint)/*Error near IL_0012: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_001c: Stack underflow*/ > /*Error near IL_001c: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0024: Stack underflow*/ <= (int)(*(short*)(nint)/*Error near IL_001c: ldloca 54 (out-of-bounds)*/))
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0026: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				_ = *(double*)(nint)/*Error near IL_0027: Stack underflow*/;
				/*Error near IL_0027: Invalid branch target*/;
			}
			if (/*Error near IL_003f: Stack underflow*/ == /*Error near IL_003f: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		private void BCAJLHEFIHN()
		{
			LNLPANGIKFA lNLPANGIKFA = JMCIPLKBBGP.MKMIAEBNKFI();
			if (lNLPANGIKFA != null)
			{
				JMCIPLKBBGP.MFAEDABLJDB.FOCMFPDKINA.gameObject.SetActive(value: false);
				JMCIPLKBBGP.MFAEDABLJDB.FIIPFIJCJMG.gameObject.SetActive(value: true);
				JMCIPLKBBGP.MFAEDABLJDB.FIIPFIJCJMG.sprite = APCFNMEIDEM.BFPDFLJOIIE("Avatar", lNLPANGIKFA.FPGEFLMBLHH.KHPNDKKKENF.CLPIBAHMDDP);
				JMCIPLKBBGP.MFAEDABLJDB.ICKGLAGKIGH.gameObject.SetActive(value: true);
				Transform childItem = JMCIPLKBBGP.MFAEDABLJDB.ICKGLAGKIGH.GetComponent<ScrollListChild>().childItem;
				Transform transform = null;
				if (JMCIPLKBBGP.MFAEDABLJDB.ICKGLAGKIGH.childCount == 0)
				{
					transform = UnityEngine.Object.Instantiate(childItem);
					transform.SetParent(JMCIPLKBBGP.MFAEDABLJDB.ICKGLAGKIGH, worldPositionStays: false);
				}
				else
				{
					transform = JMCIPLKBBGP.MFAEDABLJDB.ICKGLAGKIGH.GetChild(0);
				}
				PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(lNLPANGIKFA.IHCHOJFOAAJ);
				if (dataById != null)
				{
					MDMJDHJHNHF dataById2 = LKPKEOCIFAI.GJCANLMIECC.GetDataById(dataById.NNEPIGDNEGL, ignoreEmpty: true);
					if (dataById2 != null)
					{
						BJELBPNBMGF.HFDJAMHIMAA<Image>(transform, "Image_ElementIcon").sprite = APCFNMEIDEM.LOHFDBGMBJO(dataById2.HJANMMINPGN);
					}
				}
			}
			else
			{
				JMCIPLKBBGP.MFAEDABLJDB.FOCMFPDKINA.gameObject.SetActive(value: true);
				JMCIPLKBBGP.MFAEDABLJDB.FIIPFIJCJMG.gameObject.SetActive(value: false);
				JMCIPLKBBGP.MFAEDABLJDB.ICKGLAGKIGH.gameObject.SetActive(value: false);
			}
		}

		private void EJMIHPKCLAF(int JFDBEBMJNEE, LoopGridViewItem EFAKEPODPEA)
		{
			if (JFDBEBMJNEE >= 0 && JFDBEBMJNEE < APKNDKEHAGJ.Count && EFAKEPODPEA.DMLAAAJAFLL is DIPDNKBDKBM dIPDNKBDKBM)
			{
				RolePublicCmdData fOKCCMBPPMC = APKNDKEHAGJ.get_Item(JFDBEBMJNEE);
				HCICDJBBHHP.KIKEHDNOIMJ pAPJDGEPNMB = ((LKPKEOCIFAI.MAACPKEGGMM.GetDataById(JMCIPLKBBGP.PENPPFHAHML.PLIAKPIMEOB.PAPJDGEPNMB).MBEHNBHLCFN == 1) ? HCICDJBBHHP.KIKEHDNOIMJ.Friend : HCICDJBBHHP.KIKEHDNOIMJ.Guild);
				dIPDNKBDKBM.CNOJEBGJKCK(JFDBEBMJNEE, fOKCCMBPPMC, pAPJDGEPNMB);
			}
		}

		private int AKLPEHNIGEI(GCGBHHKAGEM ACCGGGPIHAM, GCGBHHKAGEM FMDHHEJLPML)
		{
			int num = OJMNLPLGJFI(ACCGGGPIHAM, FMDHHEJLPML);
			if (num != 0)
			{
				return num;
			}
			if (HBGLOLBPHID(ACCGGGPIHAM, FMDHHEJLPML, out var IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (ACCGGGPIHAM.FNHGFHMBMMB && !FMDHHEJLPML.FNHGFHMBMMB)
			{
				return -1;
			}
			if (!ACCGGGPIHAM.FNHGFHMBMMB && FMDHHEJLPML.FNHGFHMBMMB)
			{
				return 1;
			}
			if (ONKNGPDEFDK(ACCGGGPIHAM, FMDHHEJLPML, out IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (KJPELJDHAFL(ACCGGGPIHAM, FMDHHEJLPML, out IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (HIDAHCKGAIO(ACCGGGPIHAM, FMDHHEJLPML, out IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (FMDHHEJLPML.BDCDGEHFBAO - ACCGGGPIHAM.BDCDGEHFBAO != 0)
			{
				if (FMDHHEJLPML.BDCDGEHFBAO - ACCGGGPIHAM.BDCDGEHFBAO <= 0)
				{
					return -1;
				}
				return 1;
			}
			return FMDHHEJLPML.IHCHOJFOAAJ - ACCGGGPIHAM.IHCHOJFOAAJ;
		}

		public void OOBMAFNFHCM(bool NGGAGLCLPCC = false)
		{
			if (JMCIPLKBBGP.FCOAIIHFEFJ != DMMKAGLKBOI.Assist)
			{
				JMCIPLKBBGP.MFAEDABLJDB.BHGLLEALBOH.transform.gameObject.SetActive(value: false);
				JMCIPLKBBGP.MFAEDABLJDB.DIPJOOOPJJM.transform.gameObject.SetActive(value: false);
				return;
			}
			if (NGGAGLCLPCC)
			{
				OLMFGHNFMBH();
			}
			PEIAFNOBIKC = 0;
			BNHABBBPCLF?.Clear();
			if (BNHABBBPCLF == null)
			{
				BNHABBBPCLF = new List<GCGBHHKAGEM>();
			}
			FFLOHJDKPJO?.Clear();
			if (FFLOHJDKPJO == null)
			{
				FFLOHJDKPJO = new List<GCGBHHKAGEM>(4);
			}
			int num = JMCIPLKBBGP.PENPPFHAHML.PLIAKPIMEOB.PAPJDGEPNMB;
			CNAKHGBIELG cNAKHGBIELG = Singleton<JPNCPBHPNLA>.Instance.CELAEDBEPDJ(num);
			if (cNAKHGBIELG != null)
			{
				if (OPPFBBOPKHN == DGHGNGIONNK.Normal)
				{
					ONKJIGELEBJ(cNAKHGBIELG, num);
				}
				else if (OPPFBBOPKHN == DGHGNGIONNK.OnlyPreset)
				{
					ILBHONEJPBD(cNAKHGBIELG, num);
				}
				else if (OPPFBBOPKHN == DGHGNGIONNK.Monopoly)
				{
					HNHPDOGNAPO(cNAKHGBIELG, num);
				}
			}
			CIOLIJICOPN?.Clear();
			foreach (GCGBHHKAGEM item in BNHABBBPCLF)
			{
				if (item != null)
				{
					MFENDFDOPDM(CIOLIJICOPN, item);
				}
			}
			foreach (GCGBHHKAGEM item2 in MOBDOOECLBB)
			{
				foreach (LNLPANGIKFA item3 in JMCIPLKBBGP.NCLGCMHLNNA)
				{
					if (item3.IHCHOJFOAAJ == item2.IHCHOJFOAAJ && item3.FJLPDJOIEAI == item2.FJLPDJOIEAI && item3.MICMLONKFJF == item2.BOFNDDFNGMD && IGCNNBMKLBP.DPCKPIFHMEG(item3.IGCNNBMKLBP, item2.IGCNNBMKLBP) && !FFLOHJDKPJO.Contains(item2))
					{
						FFLOHJDKPJO.Add(item2);
					}
				}
				foreach (NAFDJLFBKBI item4 in JMCIPLKBBGP.PENPPFHAHML.GGOAFPJADHM?.HOPMHFPOABC)
				{
					if (item4.KPJGNNOMFAE == 1 && JMCIPLKBBGP.PENPPFHAHML.PLIAKPIMEOB.NGDDOMMHHAA && item4.GLMHFKJLMDP == item2.IHCHOJFOAAJ)
					{
						item2.DDABKALGGJE = true;
					}
					else if (item4.BPCOPLDPNMF == item2.IHCHOJFOAAJ)
					{
						item2.DDABKALGGJE = true;
					}
				}
			}
			foreach (GCGBHHKAGEM item5 in FFLOHJDKPJO)
			{
				item5.FNHGFHMBMMB = true;
			}
			foreach (GCGBHHKAGEM item6 in CIOLIJICOPN)
			{
				PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(item6.DJMLEGOINFB);
				foreach (GCGBHHKAGEM item7 in FFLOHJDKPJO)
				{
					PCODPEIDJAH dataById2 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(item7.DJMLEGOINFB);
					if (dataById2 != null && dataById != null && dataById.CIABAKDFDMN == dataById2.CIABAKDFDMN && item6.GLMHFKJLMDP != item7.GLMHFKJLMDP)
					{
						item6.OHCCLHJDJLH = true;
						break;
					}
					item6.OHCCLHJDJLH = false;
				}
				if (item6.FNHGFHMBMMB)
				{
					FNFBNOHEJAI gGOAFPJADHM = JMCIPLKBBGP.PENPPFHAHML.GGOAFPJADHM;
					if (gGOAFPJADHM != null && gGOAFPJADHM.PGMALFNFHLL?.Values.Contains(item6.DJMLEGOINFB) == true)
					{
						item6.JLKKIELGBJL = true;
						continue;
					}
				}
				item6.JLKKIELGBJL = false;
			}
			List<GCGBHHKAGEM> list = new List<GCGBHHKAGEM>();
			foreach (GCGBHHKAGEM item8 in CIOLIJICOPN)
			{
				if (item8 != null)
				{
					list.Add(item8);
				}
			}
			CIOLIJICOPN = list;
			if (DDEIKODOIEO == -1)
			{
				CIOLIJICOPN.Sort(OLEBHCLNFGB);
			}
			else if (DDEIKODOIEO == 0 && OFLGPAKGKCC)
			{
				CIOLIJICOPN.Sort(BJJPJHPPHCJ);
			}
			else if (DDEIKODOIEO == 0 && !OFLGPAKGKCC)
			{
				CIOLIJICOPN.Sort(MBDIOELAGGH);
			}
			else if (DDEIKODOIEO == 1 && OFLGPAKGKCC)
			{
				CIOLIJICOPN.Sort(OAGGLLPHFBC);
			}
			else if (DDEIKODOIEO == 1 && !OFLGPAKGKCC)
			{
				CIOLIJICOPN.Sort(IIGLAMFGCPF);
			}
			else if (DDEIKODOIEO == 2 && OFLGPAKGKCC)
			{
				CIOLIJICOPN.Sort(EHOGJELGCEO);
			}
			else if (DDEIKODOIEO == 2 && !OFLGPAKGKCC)
			{
				CIOLIJICOPN.Sort(AKLPEHNIGEI);
			}
			if (JMCIPLKBBGP.MFAEDABLJDB.IONJDJPDNKG != null)
			{
				JMCIPLKBBGP.MFAEDABLJDB.IONJDJPDNKG.gameObject.SetActive(CIOLIJICOPN.Count == 0);
			}
			bool flag = AFLHOJLACOI();
			JMCIPLKBBGP.MFAEDABLJDB.BHGLLEALBOH.transform.gameObject.SetActive(flag);
			JMCIPLKBBGP.MFAEDABLJDB.DIPJOOOPJJM.transform.gameObject.SetActive(!flag);
			if (flag)
			{
				JMCIPLKBBGP.MFAEDABLJDB.BHGLLEALBOH.NDHGHLJMJKB = APKNDKEHAGJ.Count;
				JMCIPLKBBGP.MFAEDABLJDB.BHGLLEALBOH.OOBMAFNFHCM();
				if (JMCIPLKBBGP != null)
				{
					JMCIPLKBBGP.LGNDDDBNLPA(APKNDKEHAGJ.Count == 0);
				}
				if (NGGAGLCLPCC)
				{
					JMCIPLKBBGP.MFAEDABLJDB.BHGLLEALBOH.ABIEAFHLELM = 1f;
				}
				return;
			}
			JMCIPLKBBGP.MFAEDABLJDB.DIPJOOOPJJM.NDHGHLJMJKB = CIOLIJICOPN.Count;
			JMCIPLKBBGP.MFAEDABLJDB.DIPJOOOPJJM.OOBMAFNFHCM();
			if (JMCIPLKBBGP != null)
			{
				JMCIPLKBBGP.LGNDDDBNLPA(CIOLIJICOPN.Count == 0);
			}
			if (NGGAGLCLPCC)
			{
				JMCIPLKBBGP.MFAEDABLJDB.DIPJOOOPJJM.ABIEAFHLELM = 1f;
			}
			if (NCLIFGJMABN.HMPIAHGAOHN())
			{
				GFPSNavigableGrid gFPSNavigableGrid = JMCIPLKBBGP.MFAEDABLJDB.DIPJOOOPJJM?.GetComponent<GFPSNavigableGrid>();
				if (gFPSNavigableGrid != null)
				{
					gFPSNavigableGrid.ILLIIPANEOH();
					gFPSNavigableGrid.JHPBPHNNDNB();
				}
			}
		}

		public void EMHKMJEDOBN()
		{
			foreach (HCMHFFBNNNK item in KAOAOEOAODF)
			{
				item.FPJAMOLLBHO(EPBGDCGFGFC: false);
			}
			foreach (DIPDNKBDKBM item2 in DPOOGFKAEPK)
			{
				item2.FPJAMOLLBHO(EPBGDCGFGFC: false);
			}
		}

		public void PPPFDLAENMP(bool IMBDBDFDNLH)
		{
			foreach (HCMHFFBNNNK item in KAOAOEOAODF)
			{
				item.OCHEEHEMFOP(IMBDBDFDNLH);
			}
			foreach (DIPDNKBDKBM item2 in DPOOGFKAEPK)
			{
				item2.OCHEEHEMFOP(IMBDBDFDNLH);
			}
		}

		private void ILBHONEJPBD(CNAKHGBIELG DMLAAAJAFLL, int FHHHHHIMABG)
		{
			Dictionary<uint, InheritProperty> dictionary = Singleton<NDAFDLEBNCO>.Instance.BKILCDOHPFF();
			if (dictionary == null)
			{
				return;
			}
			foreach (KeyValuePair<uint, InheritProperty> item in dictionary)
			{
				HAGAKAADOFL dataById = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(item.Key);
				PCODPEIDJAH pCODPEIDJAH = HOMJKCMHFCE.JCJLGIDCOMG(dataById.PLGPDIPMBIF);
				int num = 0;
				if (dataById.MMFPJEKNFAE != 0)
				{
					num = LKPKEOCIFAI.HKCMNDLFBLG.GetDataById(dataById.MMFPJEKNFAE).max_hp;
				}
				else
				{
					DNBMAADLBOI dataById2 = LKPKEOCIFAI.JIMNOFFHLPD.GetDataById(dataById.CBLHHMLLKCE);
					num = KJPIAEMBNHH.FFIDHACCMIF(pCODPEIDJAH, dataById2, DevelopProperty.MaxHp);
				}
				uint num2 = 0u;
				num2 = ((dataById.NFNNCOGKONI == 0) ? pCODPEIDJAH.LOOJIMMPAKK : dataById.NFNNCOGKONI);
				MFENDFDOPDM(BNHABBBPCLF, new GCGBHHKAGEM
				{
					IHCHOJFOAAJ = (int)item.Key,
					OHOBGIGFMNL = pCODPEIDJAH,
					EGPCDADEGAM = Singleton<KOBBPNOHLFJ>.Instance.MCCIABBBANE(dataById.FBCJAAKEGHB).HGMCBKNLAEM,
					GLMHFKJLMDP = (int)pCODPEIDJAH.IHCHOJFOAAJ,
					EFKLPICPEEE = new CFMFBPGFFMN(),
					FJLPDJOIEAI = 0uL,
					LOFOELMBDBM = JPKBLHJDOAI.MEKONCAOKFG(dataById.LOFOELMBDBM),
					BDCDGEHFBAO = Singleton<JPNCPBHPNLA>.Instance.GLOAPAPKPAK((int)item.Key),
					BOHJCMEPBHO = num2,
					JJDBINEHHEK = (int)dataById.JJDBINEHHEK,
					GEHDGIPELJC = dataById.MFEDIPDEJIO,
					DFEOLOMNKLF = item.Value.Hp,
					FEPEPHPEMFG = num
				});
			}
		}

		private void HNHPDOGNAPO(CNAKHGBIELG DMLAAAJAFLL, int FHHHHHIMABG)
		{
		}

		private int IIGLAMFGCPF(GCGBHHKAGEM ACCGGGPIHAM, GCGBHHKAGEM FMDHHEJLPML)
		{
			int num = OJMNLPLGJFI(ACCGGGPIHAM, FMDHHEJLPML);
			if (num != 0)
			{
				return num;
			}
			if (HBGLOLBPHID(ACCGGGPIHAM, FMDHHEJLPML, out var IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (ACCGGGPIHAM.FNHGFHMBMMB && !FMDHHEJLPML.FNHGFHMBMMB)
			{
				return -1;
			}
			if (!ACCGGGPIHAM.FNHGFHMBMMB && FMDHHEJLPML.FNHGFHMBMMB)
			{
				return 1;
			}
			if (ONKNGPDEFDK(ACCGGGPIHAM, FMDHHEJLPML, out IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (KJPELJDHAFL(ACCGGGPIHAM, FMDHHEJLPML, out IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (HIDAHCKGAIO(ACCGGGPIHAM, FMDHHEJLPML, out IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (FMDHHEJLPML.OHOBGIGFMNL.LLHOLOLDGHL - ACCGGGPIHAM.OHOBGIGFMNL.LLHOLOLDGHL != 0)
			{
				if (FMDHHEJLPML.OHOBGIGFMNL.LLHOLOLDGHL - ACCGGGPIHAM.OHOBGIGFMNL.LLHOLOLDGHL <= 0)
				{
					return -1;
				}
				return 1;
			}
			return FMDHHEJLPML.IHCHOJFOAAJ - ACCGGGPIHAM.IHCHOJFOAAJ;
		}

		public bool AFLHOJLACOI()
		{
			if (JMCIPLKBBGP.JNIFOMPDPED.IFHMDELIDJO())
			{
				return DCMHPJIHOIE == 0;
			}
			return false;
		}

		public void OLMFGHNFMBH()
		{
			NKBIBKMHPGO.Clear();
			MOBDOOECLBB.Clear();
			int num = JMCIPLKBBGP.PENPPFHAHML.PLIAKPIMEOB.PAPJDGEPNMB;
			Singleton<JPNCPBHPNLA>.Instance.CELAEDBEPDJ(num);
			uint pAPNJOHELJJ = 0u;
			if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is PDGJKNFBLCF pDGJKNFBLCF)
			{
				pAPNJOHELJJ = pDGJKNFBLCF.KAHENOIHBPM;
			}
			ABFHMCKGGAH dataById = LKPKEOCIFAI.MAACPKEGGMM.GetDataById(JMCIPLKBBGP.PENPPFHAHML.PLIAKPIMEOB.PAPJDGEPNMB);
			HCICDJBBHHP.KIKEHDNOIMJ kIKEHDNOIMJ = HCICDJBBHHP.KIKEHDNOIMJ.None;
			if (dataById.MBEHNBHLCFN == 1)
			{
				kIKEHDNOIMJ = HCICDJBBHHP.KIKEHDNOIMJ.Friend;
			}
			else if (dataById.MBEHNBHLCFN == 2)
			{
				kIKEHDNOIMJ = HCICDJBBHHP.KIKEHDNOIMJ.Guild;
			}
			switch (kIKEHDNOIMJ)
			{
			case HCICDJBBHHP.KIKEHDNOIMJ.Friend:
			{
				List<RolePublicCmdData> list = Singleton<PDAFHONNGIH>.Instance.IGIGDLOGLDD(KPDHEALJFLN: true);
				if (list.Count > 0)
				{
					LAJIMAHHHCI(list, APKNDKEHAGJ);
				}
				else
				{
					LAJIMAHHHCI(Singleton<PDAFHONNGIH>.Instance.BBADABAHFIK, APKNDKEHAGJ);
				}
				List<uint> list2 = LFALJOKFAAA.JIMGBELMIDJ();
				for (int i = 0; i < list2.Count; i++)
				{
					uint num2 = list2.get_Item(i);
					FCJGIPPGDAH dataById2 = LKPKEOCIFAI.ADCCMFADMAP.GetDataById(num2);
					RolePublicCmdData rolePublicCmdData = new RolePublicCmdData();
					rolePublicCmdData.NHCBICKFKIJ = num2;
					rolePublicCmdData.OJMMBKNFBDC = new FAKAOGGEFPN();
					rolePublicCmdData.OJMMBKNFBDC.MOLMKCBPIAH = dataById2.FGEANDDHBBM.EFBNCCHMFCE;
					JNGHCLDEGDI jNGHCLDEGDI = new JNGHCLDEGDI();
					jNGHCLDEGDI.LKOCAJICBBD = new GBFPBLJIDCP();
					HAGAKAADOFL dataById3 = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(dataById2.MGHHIKEPMBM);
					jNGHCLDEGDI.LKOCAJICBBD.BJHIGAPDGBP = dataById3.BJHIGAPDGBP;
					rolePublicCmdData.EAIDKDPDABO.Add(jNGHCLDEGDI);
					APKNDKEHAGJ.Insert(i, rolePublicCmdData);
				}
				break;
			}
			case HCICDJBBHHP.KIKEHDNOIMJ.Guild:
				LAJIMAHHHCI(Singleton<BGOLELMCJCK>.Instance.BHGLLEALBOH, APKNDKEHAGJ);
				break;
			}
			foreach (RolePublicCmdData item in APKNDKEHAGJ)
			{
				IGCNNBMKLBP iGCNNBMKLBP = new IGCNNBMKLBP
				{
					DFIKIPCKPHC = item.NHCBICKFKIJ,
					FBHCKJCJMCL = ((!item.IICAHBOKHMA) ? FBHCKJCJMCL.User : FBHCKJCJMCL.Preset)
				};
				foreach (JNGHCLDEGDI item2 in item.EAIDKDPDABO)
				{
					if (!item.IICAHBOKHMA)
					{
						JKJMBBELLHG jKJMBBELLHG = new JKJMBBELLHG(item.FMMHLGLPKKM, item2.LKOCAJICBBD);
						jKJMBBELLHG.BOFNDDFNGMD = item2.LKOCAJICBBD.BOFNDDFNGMD;
						EOICOPLMKAL lNFLJEKNLOI = jKJMBBELLHG.LNFLJEKNLOI;
						CEAEFDODDFO cEAEFDODDFO = Singleton<PDAFHONNGIH>.Instance.LBPHPCGLMPA(item.FMMHLGLPKKM, (uint)lNFLJEKNLOI.IHCHOJFOAAJ, jKJMBBELLHG.BOFNDDFNGMD);
						if (cEAEFDODDFO != null)
						{
							lNFLJEKNLOI.PKBKGFGNFBL(cEAEFDODDFO);
							lNFLJEKNLOI.GOOJKACKHMK.KOPEKKOAHAD = lNFLJEKNLOI.OMPKIALFHKL;
						}
						NKBIBKMHPGO.Add(new GCGBHHKAGEM
						{
							GGPDLNPIDDF = lNFLJEKNLOI,
							IHCHOJFOAAJ = (int)lNFLJEKNLOI.IHCHOJFOAAJ,
							GLMHFKJLMDP = (int)lNFLJEKNLOI.IHCHOJFOAAJ,
							EGPCDADEGAM = lNFLJEKNLOI.GOOJKACKHMK.HGMCBKNLAEM,
							BNNAFAOJJNA = lNFLJEKNLOI.GOOJKACKHMK.BNNAFAOJJNA,
							GAMCGHEEOII = lNFLJEKNLOI.GOOJKACKHMK.LNFLJEKNLOI,
							OHOBGIGFMNL = lNFLJEKNLOI.GOPBIHCCKAD,
							EFKLPICPEEE = lNFLJEKNLOI,
							FJLPDJOIEAI = item.FMMHLGLPKKM,
							IGCNNBMKLBP = iGCNNBMKLBP,
							LOFOELMBDBM = item.MOLMKCBPIAH,
							BDCDGEHFBAO = ((jKJMBBELLHG.EIBILALLMAF != 0) ? ((int)jKJMBBELLHG.EIBILALLMAF) : lNFLJEKNLOI.IHEAEIAIEAK),
							BOHJCMEPBHO = lNFLJEKNLOI.BOHJCMEPBHO,
							JJDBINEHHEK = lNFLJEKNLOI.JJDBINEHHEK,
							GEHDGIPELJC = jKJMBBELLHG.GEHDGIPELJC,
							DFEOLOMNKLF = Singleton<KILGDGPEMBF>.Instance.LDCPEAGNBFE(num, (uint)lNFLJEKNLOI.IHCHOJFOAAJ, lNFLJEKNLOI.FEPEPHPEMFG),
							FEPEPHPEMFG = lNFLJEKNLOI.FEPEPHPEMFG,
							JFFCBKFJCGF = jKJMBBELLHG.HJAMBANEMFE
						});
						MOBDOOECLBB.Add(new GCGBHHKAGEM
						{
							GGPDLNPIDDF = lNFLJEKNLOI,
							IHCHOJFOAAJ = (int)lNFLJEKNLOI.IHCHOJFOAAJ,
							GLMHFKJLMDP = (int)lNFLJEKNLOI.IHCHOJFOAAJ,
							OHOBGIGFMNL = lNFLJEKNLOI.GOPBIHCCKAD,
							EGPCDADEGAM = lNFLJEKNLOI.GOOJKACKHMK.HGMCBKNLAEM,
							BNNAFAOJJNA = lNFLJEKNLOI.GOOJKACKHMK.BNNAFAOJJNA,
							GAMCGHEEOII = lNFLJEKNLOI.GOOJKACKHMK.LNFLJEKNLOI,
							EFKLPICPEEE = lNFLJEKNLOI,
							FJLPDJOIEAI = item.FMMHLGLPKKM,
							IGCNNBMKLBP = iGCNNBMKLBP,
							LOFOELMBDBM = item.MOLMKCBPIAH,
							BDCDGEHFBAO = ((jKJMBBELLHG.EIBILALLMAF != 0) ? ((int)jKJMBBELLHG.EIBILALLMAF) : lNFLJEKNLOI.IHEAEIAIEAK),
							BOHJCMEPBHO = lNFLJEKNLOI.BOHJCMEPBHO,
							JJDBINEHHEK = lNFLJEKNLOI.JJDBINEHHEK,
							GEHDGIPELJC = jKJMBBELLHG.GEHDGIPELJC,
							DFEOLOMNKLF = Singleton<KILGDGPEMBF>.Instance.LDCPEAGNBFE(num, (uint)lNFLJEKNLOI.IHCHOJFOAAJ, lNFLJEKNLOI.FEPEPHPEMFG),
							FEPEPHPEMFG = lNFLJEKNLOI.FEPEPHPEMFG,
							AKNFJHCHJON = (IPJEBGDPLAL)num,
							MNNNIHOLCKC = ((num == 51) ? Singleton<JMFPODHBGBC>.Instance.IHMEHIKMOED(pAPNJOHELJJ, (int)lNFLJEKNLOI.IHCHOJFOAAJ, CNGDKBAHIJF: false) : (-1)),
							JFFCBKFJCGF = jKJMBBELLHG.HJAMBANEMFE
						});
					}
					else
					{
						HAGAKAADOFL dataById4 = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(item2.LKOCAJICBBD.BJHIGAPDGBP);
						PCODPEIDJAH pCODPEIDJAH = HOMJKCMHFCE.JCJLGIDCOMG(dataById4.PLGPDIPMBIF);
						uint num3 = 0u;
						num3 = ((dataById4.NFNNCOGKONI == 0) ? pCODPEIDJAH.LOOJIMMPAKK : dataById4.NFNNCOGKONI);
						HGMCBKNLAEM eGPCDADEGAM = new HGMCBKNLAEM(dataById4.FBCJAAKEGHB, dataById4.PHBCGJMFMLO);
						NKBIBKMHPGO.Add(new GCGBHHKAGEM
						{
							IHCHOJFOAAJ = (int)dataById4.BJHIGAPDGBP,
							OHOBGIGFMNL = pCODPEIDJAH,
							EHBNNDDALNE = (int)dataById4.PLGPDIPMBIF,
							EGPCDADEGAM = eGPCDADEGAM,
							GLMHFKJLMDP = (int)dataById4.BJHIGAPDGBP,
							EFKLPICPEEE = new CFMFBPGFFMN(),
							FJLPDJOIEAI = 0uL,
							LOFOELMBDBM = JPKBLHJDOAI.MEKONCAOKFG(dataById4.LOFOELMBDBM),
							BDCDGEHFBAO = Singleton<JPNCPBHPNLA>.Instance.GLOAPAPKPAK((int)dataById4.BJHIGAPDGBP),
							BOHJCMEPBHO = num3,
							JJDBINEHHEK = (int)dataById4.JJDBINEHHEK,
							GEHDGIPELJC = dataById4.GEHDGIPELJC,
							DDABKALGGJE = true,
							LKMLPPIFJDI = dataById4,
							CHCCJDAGIJP = false,
							IGCNNBMKLBP = iGCNNBMKLBP
						});
						MOBDOOECLBB.Add(new GCGBHHKAGEM
						{
							IHCHOJFOAAJ = (int)dataById4.BJHIGAPDGBP,
							OHOBGIGFMNL = pCODPEIDJAH,
							EHBNNDDALNE = (int)dataById4.PLGPDIPMBIF,
							EGPCDADEGAM = eGPCDADEGAM,
							GLMHFKJLMDP = (int)dataById4.BJHIGAPDGBP,
							EFKLPICPEEE = new CFMFBPGFFMN(),
							FJLPDJOIEAI = 0uL,
							LOFOELMBDBM = JPKBLHJDOAI.MEKONCAOKFG(dataById4.LOFOELMBDBM),
							BDCDGEHFBAO = Singleton<JPNCPBHPNLA>.Instance.GLOAPAPKPAK((int)dataById4.BJHIGAPDGBP),
							BOHJCMEPBHO = num3,
							JJDBINEHHEK = (int)dataById4.JJDBINEHHEK,
							GEHDGIPELJC = dataById4.GEHDGIPELJC,
							DDABKALGGJE = true,
							LKMLPPIFJDI = dataById4,
							CHCCJDAGIJP = false,
							IGCNNBMKLBP = iGCNNBMKLBP
						});
					}
				}
			}
		}

		public void MHEEICBDOEE()
		{
			foreach (HCMHFFBNNNK item in KAOAOEOAODF)
			{
				item.MHEEICBDOEE();
			}
			KAOAOEOAODF.Clear();
			foreach (DIPDNKBDKBM item2 in DPOOGFKAEPK)
			{
				item2.MHEEICBDOEE();
			}
			DPOOGFKAEPK.Clear();
		}

		private void MFENDFDOPDM(List<GCGBHHKAGEM> JPFCMHEDDEJ, GCGBHHKAGEM DMLAAAJAFLL, bool CKMLDMLGOAH = false)
		{
			if (NAAMOKFHOBO.Contains(DMLAAAJAFLL.IHCHOJFOAAJ))
			{
				PEIAFNOBIKC++;
			}
			else
			{
				if (!JMCIPLKBBGP.JNIFOMPDPED.BKOOEELFODE(DMLAAAJAFLL) || !JMCIPLKBBGP.EEEDDKBOKLB(DMLAAAJAFLL))
				{
					return;
				}
				foreach (LNLPANGIKFA item in JMCIPLKBBGP.NCLGCMHLNNA)
				{
					if (item.IHCHOJFOAAJ == DMLAAAJAFLL.IHCHOJFOAAJ && item.FJLPDJOIEAI == DMLAAAJAFLL.FJLPDJOIEAI && item.MICMLONKFJF == DMLAAAJAFLL.BOFNDDFNGMD && IGCNNBMKLBP.DPCKPIFHMEG(item.IGCNNBMKLBP, DMLAAAJAFLL.IGCNNBMKLBP) && !FFLOHJDKPJO.Contains(DMLAAAJAFLL))
					{
						FFLOHJDKPJO.Add(DMLAAAJAFLL);
					}
				}
				DMLAAAJAFLL.FNHGFHMBMMB = false;
				DMLAAAJAFLL.MAKMDPMDNGE = PAMNCMPEDFH.Contains(DMLAAAJAFLL.IHCHOJFOAAJ);
				DMLAAAJAFLL.FELDJKGOPLL = GGNBCBBEBGA.Contains(DMLAAAJAFLL.IHCHOJFOAAJ);
				DMLAAAJAFLL.AAAAADHLGJL = CMJGDIEBBEK.Contains(DMLAAAJAFLL.IHCHOJFOAAJ);
				DMLAAAJAFLL.JLKKIELGBJL = JJEKKNJLJCA.Contains(DMLAAAJAFLL.IHCHOJFOAAJ);
				HNOIJIAPLAD pLIAKPIMEOB = JMCIPLKBBGP.PENPPFHAHML.PLIAKPIMEOB;
				if (JJEKKNJLJCA != null)
				{
					foreach (int item2 in JJEKKNJLJCA)
					{
						HAGAKAADOFL dataById = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(item2, ignoreEmpty: true);
						if (dataById != null && dataById.PMFHNCIIDAG == DMLAAAJAFLL.IHCHOJFOAAJ && !pLIAKPIMEOB.NGDDOMMHHAA)
						{
							DMLAAAJAFLL.MBABEMFEBPN = true;
						}
					}
				}
				NAFDJLFBKBI[] pFOPKNPOBIA = pLIAKPIMEOB.OPHCNFHPCBI.PFOPKNPOBIA;
				for (int i = 0; i < pFOPKNPOBIA.Length; i++)
				{
					NAFDJLFBKBI nAFDJLFBKBI = pFOPKNPOBIA[i];
					if (nAFDJLFBKBI.KPJGNNOMFAE == 1 && pLIAKPIMEOB.NGDDOMMHHAA && nAFDJLFBKBI.GLMHFKJLMDP == DMLAAAJAFLL.IHCHOJFOAAJ)
					{
						DMLAAAJAFLL.DDABKALGGJE = true;
					}
					else if (nAFDJLFBKBI.BPCOPLDPNMF == DMLAAAJAFLL.IHCHOJFOAAJ)
					{
						DMLAAAJAFLL.DDABKALGGJE = true;
					}
				}
				JPFCMHEDDEJ.Add(DMLAAAJAFLL);
			}
		}

		private void ONKJIGELEBJ(CNAKHGBIELG DMLAAAJAFLL, int FHHHHHIMABG)
		{
			foreach (GCGBHHKAGEM item in NKBIBKMHPGO)
			{
				item.EPAEMFLAKDN();
				if (FHHHHHIMABG == 51)
				{
					uint num = 0u;
					if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is PDGJKNFBLCF pDGJKNFBLCF)
					{
						num = pDGJKNFBLCF.KAHENOIHBPM;
					}
					LIKMMHPDKPJ lIKMMHPDKPJ = Singleton<JMFPODHBGBC>.Instance.FBPIOLDDNOK(num, (uint)item.IHCHOJFOAAJ);
					if (lIKMMHPDKPJ != null)
					{
						item.OJJLBFCJLLN(lIKMMHPDKPJ.FNLEFMLEHNK, null, lIKMMHPDKPJ.BDILEKECPDO, lIKMMHPDKPJ.KFEFKPKMNBF, 0u);
					}
					MKKFBLBNOOI dataById = LKPKEOCIFAI.MGNLJAPJEDH.GetDataById(num);
					if (dataById != null)
					{
						item.PEEJNOAEMEF = item.MNNNIHOLCKC - (int)dataById.BHAJPJNBPGD;
					}
				}
				MFENDFDOPDM(BNHABBBPCLF, item);
			}
		}

		private int IFJBNLCLNHO(GCGBHHKAGEM ACCGGGPIHAM, GCGBHHKAGEM FMDHHEJLPML)
		{
			int num = OJMNLPLGJFI(ACCGGGPIHAM, FMDHHEJLPML);
			if (num != 0)
			{
				return num;
			}
			if (HBGLOLBPHID(ACCGGGPIHAM, FMDHHEJLPML, out var IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (ACCGGGPIHAM.FNHGFHMBMMB && !FMDHHEJLPML.FNHGFHMBMMB)
			{
				return -1;
			}
			if (!ACCGGGPIHAM.FNHGFHMBMMB && FMDHHEJLPML.FNHGFHMBMMB)
			{
				return 1;
			}
			if (FMDHHEJLPML.JJDBINEHHEK - ACCGGGPIHAM.JJDBINEHHEK != 0)
			{
				if (FMDHHEJLPML.JJDBINEHHEK - ACCGGGPIHAM.JJDBINEHHEK <= 0)
				{
					return -1;
				}
				return 1;
			}
			return FMDHHEJLPML.IHCHOJFOAAJ - ACCGGGPIHAM.IHCHOJFOAAJ;
		}

		private void JLOIKKKBKDG(LoopGridViewItem AOOJHHPFEPH)
		{
			HCMHFFBNNNK item = (HCMHFFBNNNK)(AOOJHHPFEPH.DMLAAAJAFLL = new HCMHFFBNNNK(AOOJHHPFEPH.HEBBAPGFALO, JMCIPLKBBGP.NMIAKKDMMJK));
			KAOAOEOAODF.Add(item);
		}

		public int AHEGANFEODF()
		{
			return CIOLIJICOPN.Count;
		}

		private int OLEBHCLNFGB(GCGBHHKAGEM ACCGGGPIHAM, GCGBHHKAGEM FMDHHEJLPML)
		{
			if (ACCGGGPIHAM.JIHLMKLGILI == LBIFKDHGCAC.IMPOIIHANMF.JNLJFEEKDBM.Friend)
			{
				return -1;
			}
			if (HBGLOLBPHID(ACCGGGPIHAM, FMDHHEJLPML, out var IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (ACCGGGPIHAM.FNHGFHMBMMB && !FMDHHEJLPML.FNHGFHMBMMB)
			{
				return -1;
			}
			if (!ACCGGGPIHAM.FNHGFHMBMMB && FMDHHEJLPML.FNHGFHMBMMB)
			{
				return 1;
			}
			if (ACCGGGPIHAM.DFEOLOMNKLF == 0)
			{
				return 1;
			}
			if (FMDHHEJLPML.DFEOLOMNKLF == 0)
			{
				return -1;
			}
			if (ONKNGPDEFDK(ACCGGGPIHAM, FMDHHEJLPML, out IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (KJPELJDHAFL(ACCGGGPIHAM, FMDHHEJLPML, out IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (HIDAHCKGAIO(ACCGGGPIHAM, FMDHHEJLPML, out IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			int num = (ACCGGGPIHAM.MAKMDPMDNGE ? 10 : 0);
			if (ACCGGGPIHAM.FELDJKGOPLL)
			{
				num++;
			}
			int num2 = (FMDHHEJLPML.MAKMDPMDNGE ? 10 : 0);
			if (FMDHHEJLPML.FELDJKGOPLL)
			{
				num2++;
			}
			if (num != num2)
			{
				return num2 - num;
			}
			if (ACCGGGPIHAM.BDCDGEHFBAO != FMDHHEJLPML.BDCDGEHFBAO)
			{
				return FMDHHEJLPML.BDCDGEHFBAO - ACCGGGPIHAM.BDCDGEHFBAO;
			}
			if (ACCGGGPIHAM.JJDBINEHHEK != FMDHHEJLPML.JJDBINEHHEK)
			{
				return FMDHHEJLPML.JJDBINEHHEK - ACCGGGPIHAM.JJDBINEHHEK;
			}
			return FMDHHEJLPML.IHCHOJFOAAJ - ACCGGGPIHAM.IHCHOJFOAAJ;
		}

		public void AOJKIFAFJKO()
		{
			foreach (HCMHFFBNNNK item in KAOAOEOAODF)
			{
				item.OCJHPGDFPFE(IMBDBDFDNLH: false);
			}
			foreach (DIPDNKBDKBM item2 in DPOOGFKAEPK)
			{
				item2.JHEIGOCNFAF();
			}
		}

		private void KPALKOKPGMA(int JFDBEBMJNEE, LoopGridViewItem EFAKEPODPEA)
		{
			GCGBHHKAGEM gCGBHHKAGEM = CIOLIJICOPN.get_Item(JFDBEBMJNEE);
			HCMHFFBNNNK hCMHFFBNNNK = EFAKEPODPEA.DMLAAAJAFLL as HCMHFFBNNNK;
			int num = JMCIPLKBBGP.PENPPFHAHML.PLIAKPIMEOB.PAPJDGEPNMB;
			bool dNHHPGLJFGP = 28 == num || 34 == num || 51 == num;
			bool jMHJAEOMCGD = 34 == num || 51 == num;
			HCICDJBBHHP.KIKEHDNOIMJ pAPJDGEPNMB = ((LKPKEOCIFAI.MAACPKEGGMM.GetDataById(JMCIPLKBBGP.PENPPFHAHML.PLIAKPIMEOB.PAPJDGEPNMB).MBEHNBHLCFN == 1) ? HCICDJBBHHP.KIKEHDNOIMJ.Friend : HCICDJBBHHP.KIKEHDNOIMJ.Guild);
			hCMHFFBNNNK.MPCNKJNKGOL(gCGBHHKAGEM, dNHHPGLJFGP, JJGCJDLBELD: false, gCGBHHKAGEM.JJDBINEHHEK, jMHJAEOMCGD, pAPJDGEPNMB, MODMNHLNGJB: true);
			bool ePBGDCGFGFC = JMCIPLKBBGP.JMAENECPICF(hCMHFFBNNNK.KCIPGHLBBGI, hCMHFFBNNNK.DMLAAAJAFLL.FJLPDJOIEAI, hCMHFFBNNNK.DMLAAAJAFLL.BOFNDDFNGMD);
			hCMHFFBNNNK.FPJAMOLLBHO(ePBGDCGFGFC);
		}

		private int OJMNLPLGJFI(GCGBHHKAGEM ACCGGGPIHAM, GCGBHHKAGEM FMDHHEJLPML)
		{
			if (ACCGGGPIHAM == null)
			{
				return -1;
			}
			if (FMDHHEJLPML == null)
			{
				return -1;
			}
			return 0;
		}

		private bool KJPELJDHAFL(GCGBHHKAGEM ACCGGGPIHAM, GCGBHHKAGEM FMDHHEJLPML, out int IMBDBDFDNLH)
		{
			if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
			{
				/*Error near IL_0007: Invalid branch target*/;
			}
			_ = 2;
			/*Error near IL_001c: Invalid branch target*/;
		}

		private int MBDIOELAGGH(GCGBHHKAGEM ACCGGGPIHAM, GCGBHHKAGEM FMDHHEJLPML)
		{
			int num = OJMNLPLGJFI(ACCGGGPIHAM, FMDHHEJLPML);
			if (num != 0)
			{
				return num;
			}
			if (HBGLOLBPHID(ACCGGGPIHAM, FMDHHEJLPML, out var IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (ACCGGGPIHAM.FNHGFHMBMMB && !FMDHHEJLPML.FNHGFHMBMMB)
			{
				return -1;
			}
			if (!ACCGGGPIHAM.FNHGFHMBMMB && FMDHHEJLPML.FNHGFHMBMMB)
			{
				return 1;
			}
			if (ONKNGPDEFDK(ACCGGGPIHAM, FMDHHEJLPML, out IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (KJPELJDHAFL(ACCGGGPIHAM, FMDHHEJLPML, out IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (HIDAHCKGAIO(ACCGGGPIHAM, FMDHHEJLPML, out IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (FMDHHEJLPML.JJDBINEHHEK - ACCGGGPIHAM.JJDBINEHHEK != 0)
			{
				if (FMDHHEJLPML.JJDBINEHHEK - ACCGGGPIHAM.JJDBINEHHEK <= 0)
				{
					return -1;
				}
				return 1;
			}
			return FMDHHEJLPML.IHCHOJFOAAJ - ACCGGGPIHAM.IHCHOJFOAAJ;
		}

		private void MHNFJHHKOMM(LoopGridViewItem AOOJHHPFEPH)
		{
			DIPDNKBDKBM item = (DIPDNKBDKBM)(AOOJHHPFEPH.DMLAAAJAFLL = new DIPDNKBDKBM(this, AOOJHHPFEPH.HEBBAPGFALO));
			DPOOGFKAEPK.Add(item);
		}

		public LMMJAAALBLA(KCNALCBOMGF DOOKDDOEPED)
		{
			HCMHFFBNNNK.PGDLMKBBNJK = ECELNMCINFH.FightingCapacity;
			JMCIPLKBBGP = DOOKDDOEPED;
			MOBDOOECLBB = new List<GCGBHHKAGEM>();
			int num = DOOKDDOEPED.PENPPFHAHML.PLIAKPIMEOB.PAPJDGEPNMB;
			if (!DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.QuickLogInButton))
			{
				FNFBNOHEJAI gGOAFPJADHM = JMCIPLKBBGP.PENPPFHAHML.GGOAFPJADHM;
				List<uint> list = gGOAFPJADHM.DAOHLMJNLBF;
				for (int i = 0; i < list.Count; i++)
				{
					if (list.get_Item(i) != 0)
					{
						NAAMOKFHOBO.Add((int)list.get_Item(i));
					}
				}
				List<uint> list2 = gGOAFPJADHM.DCGOGPBJBJE;
				for (int j = 0; j < list2.Count; j++)
				{
					if (list2.get_Item(j) != 0)
					{
						GGNBCBBEBGA.Add((int)list2.get_Item(j));
					}
				}
				if (num == 50 && Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is BOMIGPKFMMI bOMIGPKFMMI)
				{
					Singleton<KILGDGPEMBF>.Instance.IIAIANNHIIN.TryGetValue(bOMIGPKFMMI.JFHENJJPPGE, out var value);
					if (value != null)
					{
						uint num2 = value.FKJBEHMNAPM;
						if (num2 != 0)
						{
							RepeatedField<uint> repeatedField = LKPKEOCIFAI.FPMLKKGBGNE.GetDataById(num2)?.BJHIGAPDGBP;
							if (repeatedField != null)
							{
								foreach (uint item in repeatedField)
								{
									GPAKKFDFFEB dataById = LKPKEOCIFAI.HOPMHMKGPMH.GetDataById(item);
									if (dataById != null && !CMJGDIEBBEK.Contains((int)dataById.OMPKIALFHKL))
									{
										CMJGDIEBBEK.Add((int)dataById.OMPKIALFHKL);
									}
								}
							}
						}
					}
				}
			}
			else
			{
				num = ((28 == num) ? 25 : num);
			}
			JMCIPLKBBGP.MFAEDABLJDB.BHGLLEALBOH.FNDPOPNPFMI = MHNFJHHKOMM;
			JMCIPLKBBGP.MFAEDABLJDB.BHGLLEALBOH.PLPAJEHLGFB = EJMIHPKCLAF;
			JMCIPLKBBGP.MFAEDABLJDB.DIPJOOOPJJM.FNDPOPNPFMI = JLOIKKKBKDG;
			JMCIPLKBBGP.MFAEDABLJDB.DIPJOOOPJJM.PLPAJEHLGFB = KPALKOKPGMA;
			switch (num)
			{
			case 28:
				OPPFBBOPKHN = DGHGNGIONNK.OnlyPreset;
				break;
			case 34:
				OPPFBBOPKHN = DGHGNGIONNK.Monopoly;
				break;
			default:
				OPPFBBOPKHN = DGHGNGIONNK.Normal;
				break;
			}
		}

		public bool MKGFFKFFPMO(int IHCHOJFOAAJ, ulong FJLPDJOIEAI, uint JONOLPJOCKG, IGCNNBMKLBP ONOEEAHGIKL, out GCGBHHKAGEM DCAPJGFNDFA)
		{
			if (BNHABBBPCLF != null)
			{
				foreach (GCGBHHKAGEM item in BNHABBBPCLF)
				{
					if (item.FJLPDJOIEAI == FJLPDJOIEAI && item.IHCHOJFOAAJ == IHCHOJFOAAJ && item.BOFNDDFNGMD == JONOLPJOCKG && IGCNNBMKLBP.DPCKPIFHMEG(item.IGCNNBMKLBP, ONOEEAHGIKL))
					{
						DCAPJGFNDFA = item;
						return true;
					}
				}
			}
			if (MOBDOOECLBB != null)
			{
				foreach (GCGBHHKAGEM item2 in MOBDOOECLBB)
				{
					if (item2.FJLPDJOIEAI == FJLPDJOIEAI && item2.IHCHOJFOAAJ == IHCHOJFOAAJ && item2.BOFNDDFNGMD == JONOLPJOCKG && IGCNNBMKLBP.DPCKPIFHMEG(item2.IGCNNBMKLBP, ONOEEAHGIKL))
					{
						DCAPJGFNDFA = item2;
						return true;
					}
				}
			}
			if (HFDPDDEDIIB != null)
			{
				foreach (GCGBHHKAGEM item3 in HFDPDDEDIIB)
				{
					if (item3.FJLPDJOIEAI == FJLPDJOIEAI && item3.IHCHOJFOAAJ == IHCHOJFOAAJ)
					{
						DCAPJGFNDFA = item3;
						return true;
					}
				}
			}
			DCAPJGFNDFA = null;
			return false;
		}

		private void LAJIMAHHHCI(List<RolePublicCmdData> HOJLLECONNN, List<RolePublicCmdData> NEKLGLPPPNE)
		{
			NEKLGLPPPNE.Clear();
			foreach (RolePublicCmdData item in HOJLLECONNN)
			{
				if (item.FMMHLGLPKKM != Singleton<AccountNetCmdHandler>.Instance.LICNPMADMLO.FMMHLGLPKKM && item.EAIDKDPDABO.Count > 0)
				{
					NEKLGLPPPNE.Add(item);
				}
			}
			NEKLGLPPPNE.Sort((RolePublicCmdData a, RolePublicCmdData b) =>
			{
				if (a.GDNMDEGNDEK != b.GDNMDEGNDEK)
				{
					return b.GDNMDEGNDEK.CompareTo(a.GDNMDEGNDEK);
				}
				if (a.GJKJMMODDDK != b.GJKJMMODDDK)
				{
					return b.GJKJMMODDDK.CompareTo(a.GJKJMMODDDK);
				}
				if (a.AFJIPOIJBMO != b.AFJIPOIJBMO)
				{
					return b.AFJIPOIJBMO - a.AFJIPOIJBMO;
				}
				if (a.JPJNHOLMCOI != b.JPJNHOLMCOI)
				{
					return b.JPJNHOLMCOI - a.JPJNHOLMCOI;
				}
				if (a.IAHLHNKKMKJ != b.IAHLHNKKMKJ)
				{
					return b.IAHLHNKKMKJ - a.IAHLHNKKMKJ;
				}
				return (b.FMMHLGLPKKM > a.FMMHLGLPKKM) ? 1 : (-1);
			});
		}
	}

	public class PCOFMNHPPAN
	{
		private enum FGICBCGALIK
		{
			kNone,
			kLeft,
			kRight
		}

		private FGICBCGALIK AMDENPJBNDF;

		private bool DKCNKMFIBLP = true;

		public static KCNALCBOMGF JMCIPLKBBGP;

		private NIJIEGFJAKH JKMBILFAAED;

		public void MHEEICBDOEE()
		{
			Singleton<MessageSystemEx>.Instance.RemoveListener(101046u, KPOMANCPKKF);
			MonoSingleton<EmbattleCameraController>.IMEHFOJFKKB?.AMJILNONJIP(OCIDBBHAIGP: true, NMBFAHLNFFF: false);
			MonoSingleton<EmbattleCameraController>.IMEHFOJFKKB?.AMJILNONJIP(OCIDBBHAIGP: false, NMBFAHLNFFF: false);
		}

		private void ILICJFJHCAB(GameObject PJIBLJBPEAO)
		{
			bool flag = DOIAAKIFOEE.FPGMLHJBCMP == 0;
			DNCBAJDPHJI(!flag, JNFINIOCLBP: false);
		}

		public PCOFMNHPPAN()
		{
			DKCNKMFIBLP = true;
			Singleton<MessageSystemEx>.Instance.AddListener(101046u, KPOMANCPKKF);
		}

		private void NIBJKKMNCNB(GameObject PJIBLJBPEAO)
		{
			bool oCIDBBHAIGP = DOIAAKIFOEE.FPGMLHJBCMP == 0;
			DNCBAJDPHJI(oCIDBBHAIGP, JNFINIOCLBP: false);
		}

		private void KPOMANCPKKF(DNJBEJGCEKM DKMPBDOFJNA)
		{
			DPLIBCJIADD(DKCNKMFIBLP);
		}

		public void FOFMLOPKMBK(NIJIEGFJAKH DOOKDDOEPED)
		{
			JKMBILFAAED = DOOKDDOEPED;
			EventTriggerListener eventTriggerListener = MHCKECCEIAH.KKIHAGBLDDF(JKMBILFAAED.AJFFIPEEMKH.LNMEDHIKHAB.gameObject);
			eventTriggerListener.onDown = LDFNLFDJIKF;
			eventTriggerListener.onUp = ILICJFJHCAB;
			EventTriggerListener eventTriggerListener2 = MHCKECCEIAH.KKIHAGBLDDF(JKMBILFAAED.AJFFIPEEMKH.MOFBHNALGKM.gameObject);
			eventTriggerListener2.onDown = KAOAFFCOJNA;
			eventTriggerListener2.onUp = NIBJKKMNCNB;
		}

		private void KAOAFFCOJNA(GameObject PJIBLJBPEAO)
		{
			if (JMCIPLKBBGP != null)
			{
				JMCIPLKBBGP.CINABJCHLJG();
			}
			bool oCIDBBHAIGP = DOIAAKIFOEE.FPGMLHJBCMP == 0;
			DNCBAJDPHJI(oCIDBBHAIGP, JNFINIOCLBP: true);
		}

		private void LDFNLFDJIKF(GameObject PJIBLJBPEAO)
		{
			if (JMCIPLKBBGP != null)
			{
				JMCIPLKBBGP.CINABJCHLJG();
			}
			bool flag = DOIAAKIFOEE.FPGMLHJBCMP == 0;
			DNCBAJDPHJI(!flag, JNFINIOCLBP: true);
		}

		public void AKACFDCEELM()
		{
			MonoSingleton<EmbattleCameraController>.IMEHFOJFKKB?.AKACFDCEELM();
		}

		public void BLPIOHHPOLG(KCNALCBOMGF DOOKDDOEPED)
		{
			JMCIPLKBBGP = DOOKDDOEPED;
		}

		public void DPLIBCJIADD(bool IMBDBDFDNLH)
		{
			DKCNKMFIBLP = IMBDBDFDNLH;
			MonoSingleton<EmbattleCameraController>.IMEHFOJFKKB.OCHEEHEMFOP(IMBDBDFDNLH);
		}

		public void IAHHPJOPKEJ()
		{
			MonoSingleton<EmbattleCameraController>.IMEHFOJFKKB?.IAHHPJOPKEJ();
		}

		private void DNCBAJDPHJI(bool OCIDBBHAIGP, bool JNFINIOCLBP)
		{
			if (!DKCNKMFIBLP)
			{
				return;
			}
			if (JNFINIOCLBP)
			{
				if (AMDENPJBNDF == FGICBCGALIK.kLeft)
				{
					MonoSingleton<EmbattleCameraController>.IMEHFOJFKKB.AMJILNONJIP(OCIDBBHAIGP: true, NMBFAHLNFFF: false);
				}
				else if (AMDENPJBNDF == FGICBCGALIK.kRight)
				{
					MonoSingleton<EmbattleCameraController>.IMEHFOJFKKB.AMJILNONJIP(OCIDBBHAIGP: false, NMBFAHLNFFF: false);
				}
				AMDENPJBNDF = (OCIDBBHAIGP ? FGICBCGALIK.kLeft : FGICBCGALIK.kRight);
			}
			else
			{
				if ((AMDENPJBNDF == FGICBCGALIK.kLeft && !OCIDBBHAIGP) || ((AMDENPJBNDF == FGICBCGALIK.kRight) & OCIDBBHAIGP))
				{
					return;
				}
				AMDENPJBNDF = FGICBCGALIK.kNone;
			}
			MonoSingleton<EmbattleCameraController>.IMEHFOJFKKB.AMJILNONJIP(OCIDBBHAIGP, JNFINIOCLBP);
		}
	}

	private interface DFDMLNKFIDE
	{
		bool FKNOOEMKPIM(int PAPJDGEPNMB);

		bool POADEIKEGDB(int ABMMGCOAGLC);

		bool LFOEIMJGELC(int CCFNJIAIHMB);

		bool GLLGPMNHEJK(int FEEFMPNHIOM);

		bool OHANMGCPHDP(int FEEFMPNHIOM);

		bool BOPHMBAGOIF(int ABMMGCOAGLC);

		bool LIAGONOGJKF(int PAPJDGEPNMB);

		bool KKMBACKMPID(int PAPJDGEPNMB);
	}

	public class LOPEEHPJPPK : DFDMLNKFIDE
	{
		private KCNALCBOMGF JMCIPLKBBGP;

		public bool LIAGONOGJKF(int NLICOIEBJDC)
		{
			foreach (LNLPANGIKFA item in JMCIPLKBBGP.NCLGCMHLNNA)
			{
				if (item.IHCHOJFOAAJ > 0 && item.FPGEFLMBLHH.KHPNDKKKENF.NLICOIEBJDC == NLICOIEBJDC)
				{
					return true;
				}
			}
			return false;
		}

		public bool LFOEIMJGELC(int CCFNJIAIHMB)
		{
			int num = JMCIPLKBBGP.NLCBPKHBLHF();
			if (num > 0)
			{
				return num <= CCFNJIAIHMB;
			}
			return false;
		}

		public bool POADEIKEGDB(int ABMMGCOAGLC)
		{
			CLHFHGJABNF dataById = LKPKEOCIFAI.DBHBPOIKAPB.GetDataById(ABMMGCOAGLC);
			if (dataById == null)
			{
				UnityEngine.Debug.LogError($"无法通过id = {ABMMGCOAGLC} 获取到 GunCharacterData");
				return false;
			}
			foreach (uint item in dataById.JBLBFFFHNML)
			{
				foreach (LNLPANGIKFA item2 in JMCIPLKBBGP.NCLGCMHLNNA)
				{
					if (item2.IHCHOJFOAAJ > 0 && item2.IHCHOJFOAAJ == item)
					{
						return true;
					}
				}
			}
			return false;
		}

		public bool OHANMGCPHDP(int FEEFMPNHIOM)
		{
			foreach (LNLPANGIKFA item in JMCIPLKBBGP.NCLGCMHLNNA)
			{
				if (item.IHCHOJFOAAJ > 0 && EOICOPLMKAL.OMGACANCKJM(item.FPGEFLMBLHH.KHPNDKKKENF.FEEFMPNHIOM, (uint)FEEFMPNHIOM))
				{
					return true;
				}
			}
			return false;
		}

		public bool KKMBACKMPID(int NLICOIEBJDC)
		{
			if (!LIAGONOGJKF(NLICOIEBJDC))
			{
				return JMCIPLKBBGP.NLCBPKHBLHF() > 0;
			}
			return false;
		}

		public bool BOPHMBAGOIF(int ABMMGCOAGLC)
		{
			if (!POADEIKEGDB(ABMMGCOAGLC))
			{
				return JMCIPLKBBGP.NLCBPKHBLHF() > 0;
			}
			return false;
		}

		public bool FKNOOEMKPIM(int NLICOIEBJDC)
		{
			bool result = false;
			foreach (LNLPANGIKFA item in JMCIPLKBBGP.NCLGCMHLNNA)
			{
				if (item.IHCHOJFOAAJ > 0)
				{
					if (item.FPGEFLMBLHH.KHPNDKKKENF.NLICOIEBJDC != NLICOIEBJDC)
					{
						return false;
					}
					result = true;
				}
			}
			return result;
		}

		public bool GLLGPMNHEJK(int FEEFMPNHIOM)
		{
			if (!OHANMGCPHDP(FEEFMPNHIOM))
			{
				return JMCIPLKBBGP.NLCBPKHBLHF() > 0;
			}
			return false;
		}

		public LOPEEHPJPPK(KCNALCBOMGF DOOKDDOEPED)
		{
			JMCIPLKBBGP = DOOKDDOEPED;
		}
	}

	public class HCNKHJLGEFJ
	{
		public struct BGKLNCJJJPA
		{
			public uint ADGAEJOCILH;

			public float DHGMFPJDFNG;

			public uint BGNGHDPGLFL;

			public int LLHOLOLDGHL;

			public int PMPAMOCPNCK;

			public object DMLAAAJAFLL;

			public int LCHFINGILBK;

			public bool PEMCNNOPBDF;

			public int LBBLICNGNMG;

			public bool NJCNJDNDIDM;

			public bool HIOKPOJAHFK;

			public bool KBLLNLBLJMG;
		}

		private static readonly Vector3 KEDKDBNFCJF = new Vector3(0f, 0f, 0f);

		private static readonly Vector3 KOEODCJFJFN = new Vector3(0f, 180f, 0f);

		private static readonly Vector3 IDLMGMIAKJP = new Vector3(0f, 90f, 0f);

		private static readonly Vector3 DOOABEABNIE = new Vector3(0f, 270f, 0f);

		public readonly object MDOEPDEILIN;

		public readonly uint BGNGHDPGLFL;

		public int JHIIDPNIKID;

		public int DEGIHLKPONG;

		public GEDOJPFMCMG IOJPEFJHEJM;

		public BGKLNCJJJPA CPJBHLEOBAH;

		private ANOENGDPPIC KNOEIFMMIAN;

		private GameObject FNBPEMFDKOM;

		private GameObject GOACGJKJJKK;

		private GameObject OFEPNOCAKJF;

		private Transform DJHPNEFOADD;

		private Transform IAMDOMKALBO;

		private Transform JLHJBOPJJLE;

		private Camera LBIENJNLDJC;

		private RectTransform PGBADNOLDOH;

		private RectTransform HAGODINFPAN;

		private GameObject OOMHIGCFKCE;

		private Dictionary<Collider, HCNKHJLGEFJ> PCBOCHMCEMI;

		private uint NDPFCHMHCCI;

		private float MIBBDNIJFHK;

		private bool NEOOGEGCEMB;

		private bool IOBHEDHELIB;

		private bool KFIHCHFLGAD;

		private bool DLDOFAFOKGD = true;

		private bool NBMCALDGJJF = true;

		public ANOENGDPPIC OBGILPKLFCB => KNOEIFMMIAN;

		public bool HIOKPOJAHFK => NBMCALDGJJF;

		public void FJMOBFEHKIA()
		{
			if (!DLDOFAFOKGD)
			{
				return;
			}
			Camera camera = NKKIJGDCLGA.NKAPEHMHMDB;
			if (!(GOACGJKJJKK != null))
			{
				return;
			}
			if (camera != null && JLHJBOPJJLE != null)
			{
				GOACGJKJJKK.SetActive(value: true);
				HNPDKPBBNJF.IHNJBBGADJC(LBIENJNLDJC, JLHJBOPJJLE.position, PGBADNOLDOH, HAGODINFPAN, camera);
				float num = camera.transform.position.y;
				if (num < 1f)
				{
					num = 1f;
				}
				float num2 = 12f / num;
				if ((double)num2 > 1.1)
				{
					num2 = 1.1f;
				}
				else if ((double)num2 < 0.9)
				{
					num2 = 0.9f;
				}
				GOACGJKJJKK.transform.localScale = Vector3.one * num2;
			}
			else
			{
				GOACGJKJJKK.SetActive(value: false);
			}
		}

		private void DCAEEHKGINO(DNJBEJGCEKM IHIJNGMLPPK)
		{
			_ = Singleton<OGNDAJIEOHA>.Instance;
			if (!(IHIJNGMLPPK.PGLIFEADPLM is FEAOJHGABFL))
			{
				return;
			}
			FEAOJHGABFL fEAOJHGABFL = (FEAOJHGABFL)IHIJNGMLPPK.PGLIFEADPLM;
			if (fEAOJHGABFL == null || NDPFCHMHCCI != fEAOJHGABFL.HCPKAHOHHNO.GPNEDNDNELJ || !(fEAOJHGABFL is HPHKNEEAIHA))
			{
				return;
			}
			IOJPEFJHEJM = fEAOJHGABFL as GEDOJPFMCMG;
			CGMJGELFFNO();
			NEOOGEGCEMB = false;
			if (fEAOJHGABFL is MJDGGFCLNLM)
			{
				MJDGGFCLNLM mJDGGFCLNLM = fEAOJHGABFL as MJDGGFCLNLM;
				if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is NPJHBDMNFLC && ((NPJHBDMNFLC)Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB).OCCCBMACGKD.CBINCLPDCMI.Contains((uint)mJDGGFCLNLM.NKADKGAMLLJ))
				{
					NEOOGEGCEMB = true;
				}
				DEGIHLKPONG = mJDGGFCLNLM.DEGIHLKPONG;
			}
			else if (fEAOJHGABFL is JLHMKBPLDGB)
			{
				JLHMKBPLDGB jLHMKBPLDGB = fEAOJHGABFL as JLHMKBPLDGB;
				DEGIHLKPONG = jLHMKBPLDGB.DEGIHLKPONG;
			}
		}

		public HCNKHJLGEFJ(Dictionary<Collider, HCNKHJLGEFJ> PLIGMBMMFMJ, Transform DINGIBIDNNF, BGKLNCJJJPA MIOMIMFHMJI)
		{
			IOBHEDHELIB = false;
			MDOEPDEILIN = MIOMIMFHMJI.DMLAAAJAFLL;
			BGNGHDPGLFL = MIOMIMFHMJI.BGNGHDPGLFL;
			JHIIDPNIKID = MIOMIMFHMJI.LBBLICNGNMG;
			PCBOCHMCEMI = PLIGMBMMFMJ;
			NDPFCHMHCCI = MIOMIMFHMJI.ADGAEJOCILH;
			MIBBDNIJFHK = MIOMIMFHMJI.DHGMFPJDFNG;
			KFIHCHFLGAD = MIOMIMFHMJI.NJCNJDNDIDM;
			NBMCALDGJJF = MIOMIMFHMJI.HIOKPOJAHFK;
			CPJBHLEOBAH = MIOMIMFHMJI;
			Canvas rootCanvas = DINGIBIDNNF.GetComponentInParent<Canvas>().rootCanvas;
			if (rootCanvas != null)
			{
				LBIENJNLDJC = rootCanvas.worldCamera;
			}
			PGBADNOLDOH = DINGIBIDNNF.GetComponent<RectTransform>();
			if (PGBADNOLDOH == null)
			{
				PGBADNOLDOH = DINGIBIDNNF.gameObject.AddComponent<RectTransform>();
			}
			NCNLJOAEJGK nCNLJOAEJGK = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE(MIOMIMFHMJI.ADGAEJOCILH);
			GEDOJPFMCMG iOJPEFJHEJM = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.OPBKGIGJJMN(nCNLJOAEJGK);
			CGMJGELFFNO();
			GameObject original = ONCLIIBIPMO("Base_Enemy");
			OFEPNOCAKJF = UnityEngine.Object.Instantiate(original);
			DJHPNEFOADD = OFEPNOCAKJF.transform.Find("Base_Selected");
			IAMDOMKALBO = OFEPNOCAKJF.transform.Find("Base_Unselected");
			OFEPNOCAKJF.transform.localScale = Vector3.one * MIOMIMFHMJI.PMPAMOCPNCK;
			OFEPNOCAKJF.transform.position = nCNLJOAEJGK.DNDDFBCEICN;
			OCJHPGDFPFE(IMBDBDFDNLH: false);
			NEOOGEGCEMB = MIOMIMFHMJI.PEMCNNOPBDF;
			DLDOFAFOKGD = true;
			IOJPEFJHEJM = iOJPEFJHEJM;
			if (IOJPEFJHEJM != null && IOJPEFJHEJM is HPHKNEEAIHA hPHKNEEAIHA)
			{
				DEGIHLKPONG = hPHKNEEAIHA.DEGIHLKPONG;
			}
			Singleton<MessageSystemEx>.Instance.AddListener(1u, DCAEEHKGINO);
		}

		public void OCJHPGDFPFE(bool IMBDBDFDNLH)
		{
			DJHPNEFOADD.gameObject.SetActive(IMBDBDFDNLH);
			IAMDOMKALBO.gameObject.SetActive(!IMBDBDFDNLH);
		}

		public void MHEEICBDOEE()
		{
			_ = FNBPEMFDKOM != null;
			if (GOACGJKJJKK != null)
			{
				UnityEngine.Object.Destroy(GOACGJKJJKK);
				GOACGJKJJKK = null;
			}
			if (OFEPNOCAKJF != null)
			{
				UnityEngine.Object.Destroy(OFEPNOCAKJF);
				OFEPNOCAKJF = null;
			}
			IOBHEDHELIB = true;
			Singleton<MessageSystemEx>.Instance.RemoveListener(1u, DCAEEHKGINO);
		}

		public void CGMJGELFFNO()
		{
			if (IOJPEFJHEJM is HPHKNEEAIHA hPHKNEEAIHA && IOJPEFJHEJM != null && Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.NONAJJMDIBF(hPHKNEEAIHA.MBKFGKEGDKO))
			{
				GameObject original = JFEKMOCMPDN("Combat/IncubationCountDownItem.prefab");
				GOACGJKJJKK = UnityEngine.Object.Instantiate(original, PGBADNOLDOH, worldPositionStays: false);
				GOACGJKJJKK.transform.localScale = Vector3.one;
				GOACGJKJJKK.transform.localEulerAngles = Vector3.zero;
				HAGODINFPAN = GOACGJKJJKK.GetComponent<RectTransform>();
				IncubationNameplate componentInChildren = GOACGJKJJKK.GetComponentInChildren<IncubationNameplate>();
				if (!GOACGJKJJKK.activeInHierarchy)
				{
					componentInChildren.FAGHHFMMNLH();
				}
				int num = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.AACGCENCIHM(hPHKNEEAIHA.MBKFGKEGDKO);
				componentInChildren.JABFPDMNMGJ(num);
				int num2 = Math.Max(Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.KBBHKLEOEHJ(hPHKNEEAIHA.MBKFGKEGDKO) - 1, 1);
				componentInChildren.JIECJAGAGBC(1f - (float)(num - 1) * 1f / (float)num2);
			}
		}

		public void OJJLBFCJLLN(uint KJJPFNEEAKM, List<OIMNMOCEGBN> HFEFEINFMKI)
		{
			KNOEIFMMIAN = new ANOENGDPPIC();
			KNOEIFMMIAN.OMEMJMPPMMG = KJJPFNEEAKM;
			KNOEIFMMIAN.LNACJKKBFCK = HFEFEINFMKI;
		}
	}

	public enum DGHGNGIONNK
	{
		Normal,
		OnlyPreset,
		Monopoly,
		Rogue
	}

	public class OIMNMOCEGBN
	{
		public uint MCECGOJNAPA;

		public uint LLGLOFCNJBC;

		public uint NGPABPFGPOL;

		public OIMNMOCEGBN()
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

	public class ANOENGDPPIC
	{
		public int NDLCNIDOGAJ;

		public int BDILEKECPDO;

		public int KFEFKPKMNBF;

		public uint BOLNHJPCGLC;

		public uint OMEMJMPPMMG;

		public List<OIMNMOCEGBN> LNACJKKBFCK;

		public ANOENGDPPIC()
		{
			NDLCNIDOGAJ = int.MinValue;
			BDILEKECPDO = int.MinValue;
			KFEFKPKMNBF = int.MinValue;
			BOLNHJPCGLC = 0u;
			OMEMJMPPMMG = 0u;
		}
	}

	public class GCGBHHKAGEM : PAEIKICPDMA
	{
		public PCODPEIDJAH OHOBGIGFMNL;

		public HGMCBKNLAEM EGPCDADEGAM;

		public List<PACDLCIAFCK> BNNAFAOJJNA;

		public PBFKEBDAPEC GAMCGHEEOII;

		public EOICOPLMKAL GGPDLNPIDDF;

		public int BDCDGEHFBAO;

		public ulong FJLPDJOIEAI;

		public string LOFOELMBDBM;

		public int IHCHOJFOAAJ;

		public int GLMHFKJLMDP;

		public int EHBNNDDALNE;

		public int JJDBINEHHEK;

		public uint GEHDGIPELJC;

		public bool MAKMDPMDNGE;

		public bool FELDJKGOPLL;

		public bool JLKKIELGBJL;

		public bool FFNADAHOBMJ;

		public bool DDABKALGGJE;

		public bool MBABEMFEBPN;

		public bool LPCBOMAHIII;

		public bool MALJDNOANPB;

		public int DFEOLOMNKLF;

		public int FEPEPHPEMFG;

		public CFMFBPGFFMN EFKLPICPEEE;

		public bool AEGBDPPNNHC;

		public LBIFKDHGCAC.IMPOIIHANMF.JNLJFEEKDBM JIHLMKLGILI;

		public IGCNNBMKLBP IGCNNBMKLBP;

		public bool FNHGFHMBMMB;

		public bool OHCCLHJDJLH;

		public bool AAAAADHLGJL;

		public bool CINGPBLMFGN;

		public HAGAKAADOFL LKMLPPIFJDI;

		public uint BOHJCMEPBHO;

		public uint JFFCBKFJCGF;

		public int MNNNIHOLCKC = -1;

		public int PEEJNOAEMEF = -1;

		public int COMJEEKEAMM = -1;

		public int IHGKKLDEJEC = -1;

		public IPJEBGDPLAL AKNFJHCHJON;

		public ANOENGDPPIC KNOEIFMMIAN;

		public bool PAIJGOBEIGO;

		public bool CHCCJDAGIJP = true;

		public int DJMLEGOINFB
		{
			get
			{
				if (!DDABKALGGJE)
				{
					return GLMHFKJLMDP;
				}
				return EHBNNDDALNE;
			}
		}

		public ANOENGDPPIC OBGILPKLFCB => KNOEIFMMIAN;

		public uint BOFNDDFNGMD
		{
			get
			{
				if (GGPDLNPIDDF is PMLJBCEJODO { JKHJDHNHBIO: >0u } pMLJBCEJODO)
				{
					return pMLJBCEJODO.JKHJDHNHBIO;
				}
				if (GGPDLNPIDDF == null || GGPDLNPIDDF.DHANAGEHHOM == null)
				{
					return 0u;
				}
				return GGPDLNPIDDF.DHANAGEHHOM.BOFNDDFNGMD;
			}
		}

		public bool AJGPHHBGGBK
		{
			get
			{
				if (FJLPDJOIEAI == 0)
				{
					return IGCNNBMKLBP.FBHCKJCJMCL != FBHCKJCJMCL.None;
				}
				return true;
			}
		}

		public long PAKJNBLLJEJ => GLMHFKJLMDP;

		public ushort AJPCMMCADEA => (ushort)JJDBINEHHEK;

		public int IHEAEIAIEAK => BDCDGEHFBAO;

		public PCODPEIDJAH GOPBIHCCKAD => OHOBGIGFMNL;

		public void OJJLBFCJLLN(int DFEOLOMNKLF, List<OIMNMOCEGBN> EJPEBFLLLEB, int PCCDFGIPOCB, int ABKBEEHCCCO, uint KOALGAPPHMK)
		{
			KNOEIFMMIAN = new ANOENGDPPIC();
			KNOEIFMMIAN.NDLCNIDOGAJ = DFEOLOMNKLF;
			KNOEIFMMIAN.LNACJKKBFCK = EJPEBFLLLEB;
			KNOEIFMMIAN.BDILEKECPDO = PCCDFGIPOCB;
			KNOEIFMMIAN.KFEFKPKMNBF = ABKBEEHCCCO;
			KNOEIFMMIAN.BOLNHJPCGLC = KOALGAPPHMK;
		}

		public void EPAEMFLAKDN()
		{
			AEGBDPPNNHC = false;
			FNHGFHMBMMB = false;
			OHCCLHJDJLH = false;
		}
	}

	public class LICHDKEDBBM
	{
		private readonly KCNALCBOMGF JMCIPLKBBGP;

		private GameObject MHIAGNKKHLG;

		private List<GCGBHHKAGEM> CIOLIJICOPN = new List<GCGBHHKAGEM>();

		private List<GCGBHHKAGEM> BNHABBBPCLF;

		private List<GCGBHHKAGEM> FFLOHJDKPJO;

		private List<GCGBHHKAGEM> MOBDOOECLBB;

		private List<GCGBHHKAGEM> NKBIBKMHPGO = new List<GCGBHHKAGEM>();

		private List<GCGBHHKAGEM> KINPHMDNKPF = new List<GCGBHHKAGEM>();

		public DGHGNGIONNK OPPFBBOPKHN;

		private List<HCMHFFBNNNK> KAOAOEOAODF = new List<HCMHFFBNNNK>();

		public HashSet<int> NAAMOKFHOBO = new HashSet<int>();

		public HashSet<int> GGNBCBBEBGA = new HashSet<int>();

		public HashSet<int> PAMNCMPEDFH = new HashSet<int>();

		public HashSet<int> CMJGDIEBBEK = new HashSet<int>();

		public uint IOPPBPDJIFN;

		public uint HNKPCMKLLEO;

		public HashSet<int> JJEKKNJLJCA = new HashSet<int>();

		public List<GCGBHHKAGEM> HFDPDDEDIIB = new List<GCGBHHKAGEM>();

		[CompilerGenerated]
		private int GIMHJBEONBK__BackingField;

		public int DDEIKODOIEO = 2;

		public bool OFLGPAKGKCC;

		public bool NGNFGOOKGDA;

		public List<GCGBHHKAGEM> PDHNMHBANCP => BNHABBBPCLF;

		public int PEIAFNOBIKC
		{
			[CompilerGenerated]
			get
			{
				return GIMHJBEONBK__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				GIMHJBEONBK__BackingField = value;
			}
		}

		public int POCDCELAKDE
		{
			get
			{
				if (CIOLIJICOPN == null)
				{
					return 0;
				}
				int num = 0;
				foreach (GCGBHHKAGEM item in CIOLIJICOPN)
				{
					if (item.DFEOLOMNKLF > 0)
					{
						num++;
					}
				}
				return num;
			}
		}

		public int EDJLGCODKKC
		{
			get
			{
				if (CIOLIJICOPN == null)
				{
					return 0;
				}
				return CIOLIJICOPN.Count;
			}
		}

		public void NHDMAFCHFIK(int IHCHOJFOAAJ, ulong FJLPDJOIEAI = 0uL)
		{
			if (BNHABBBPCLF == null)
			{
				return;
			}
			foreach (GCGBHHKAGEM item in BNHABBBPCLF)
			{
				item.AEGBDPPNNHC = item.FJLPDJOIEAI == FJLPDJOIEAI && item.IHCHOJFOAAJ == IHCHOJFOAAJ;
			}
			foreach (HCMHFFBNNNK item2 in KAOAOEOAODF)
			{
				bool ePBGDCGFGFC = JMCIPLKBBGP.KHJEHOJMGDL(item2.KCIPGHLBBGI, item2.DMLAAAJAFLL.FJLPDJOIEAI);
				item2.FPJAMOLLBHO(ePBGDCGFGFC);
				item2.FHLEGIMFMEG();
			}
		}

		public void AELHEILIHEM()
		{
			foreach (GCGBHHKAGEM item in BNHABBBPCLF)
			{
				if (item.AEGBDPPNNHC)
				{
					NHDMAFCHFIK(item.IHCHOJFOAAJ, item.FJLPDJOIEAI);
				}
			}
		}

		private void ILBHONEJPBD()
		{
			Dictionary<uint, InheritProperty> dictionary = Singleton<NDAFDLEBNCO>.Instance.BKILCDOHPFF();
			if (dictionary == null)
			{
				return;
			}
			foreach (KeyValuePair<uint, InheritProperty> item in dictionary)
			{
				HAGAKAADOFL dataById = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(item.Key);
				PCODPEIDJAH pCODPEIDJAH = HOMJKCMHFCE.JCJLGIDCOMG(dataById.PLGPDIPMBIF);
				int num = 0;
				if (dataById.MMFPJEKNFAE != 0)
				{
					num = LKPKEOCIFAI.HKCMNDLFBLG.GetDataById(dataById.MMFPJEKNFAE).max_hp;
				}
				else
				{
					DNBMAADLBOI dataById2 = LKPKEOCIFAI.JIMNOFFHLPD.GetDataById(dataById.CBLHHMLLKCE);
					num = KJPIAEMBNHH.FFIDHACCMIF(pCODPEIDJAH, dataById2, DevelopProperty.MaxHp);
				}
				uint num2 = 0u;
				num2 = ((dataById.NFNNCOGKONI == 0) ? pCODPEIDJAH.LOOJIMMPAKK : dataById.NFNNCOGKONI);
				MFENDFDOPDM(BNHABBBPCLF, new GCGBHHKAGEM
				{
					IHCHOJFOAAJ = (int)item.Key,
					OHOBGIGFMNL = pCODPEIDJAH,
					EGPCDADEGAM = Singleton<KOBBPNOHLFJ>.Instance.MCCIABBBANE(dataById.FBCJAAKEGHB).HGMCBKNLAEM,
					GLMHFKJLMDP = (int)pCODPEIDJAH.IHCHOJFOAAJ,
					EFKLPICPEEE = new CFMFBPGFFMN(),
					FJLPDJOIEAI = 0uL,
					LOFOELMBDBM = JPKBLHJDOAI.MEKONCAOKFG(dataById.LOFOELMBDBM),
					BDCDGEHFBAO = Singleton<JPNCPBHPNLA>.Instance.GLOAPAPKPAK((int)item.Key, Singleton<GNFEOOODKEA>.Instance.CPDNHLANAJA()),
					BOHJCMEPBHO = num2,
					JJDBINEHHEK = (int)dataById.JJDBINEHHEK,
					GEHDGIPELJC = dataById.GEHDGIPELJC,
					DFEOLOMNKLF = item.Value.Hp,
					FEPEPHPEMFG = num
				});
			}
		}

		public void PPPFDLAENMP(bool IMBDBDFDNLH)
		{
			foreach (HCMHFFBNNNK item in KAOAOEOAODF)
			{
				item.OCHEEHEMFOP(IMBDBDFDNLH);
			}
		}

		public GCGBHHKAGEM KOFIEOGGGPK()
		{
			foreach (GCGBHHKAGEM item in CIOLIJICOPN)
			{
				if (item.AEGBDPPNNHC)
				{
					return item;
				}
			}
			return null;
		}

		private int DCEAJBPEFEK(GCGBHHKAGEM ACCGGGPIHAM, GCGBHHKAGEM FMDHHEJLPML)
		{
			int num = OJMNLPLGJFI(ACCGGGPIHAM, FMDHHEJLPML);
			if (num != 0)
			{
				return num;
			}
			if (HBGLOLBPHID(ACCGGGPIHAM, FMDHHEJLPML, out var IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (ACCGGGPIHAM.FNHGFHMBMMB && !FMDHHEJLPML.FNHGFHMBMMB)
			{
				return -1;
			}
			if (!ACCGGGPIHAM.FNHGFHMBMMB && FMDHHEJLPML.FNHGFHMBMMB)
			{
				return 1;
			}
			if (ONKNGPDEFDK(ACCGGGPIHAM, FMDHHEJLPML, out IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (KJPELJDHAFL(ACCGGGPIHAM, FMDHHEJLPML, out IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (HIDAHCKGAIO(ACCGGGPIHAM, FMDHHEJLPML, out IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (BIFCBMMAPKJ(ACCGGGPIHAM, FMDHHEJLPML, out IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (FMDHHEJLPML.COMJEEKEAMM - ACCGGGPIHAM.COMJEEKEAMM != 0)
			{
				if (FMDHHEJLPML.COMJEEKEAMM - ACCGGGPIHAM.COMJEEKEAMM <= 0)
				{
					return -1;
				}
				return 1;
			}
			if (FMDHHEJLPML.BDCDGEHFBAO - ACCGGGPIHAM.BDCDGEHFBAO != 0)
			{
				if (FMDHHEJLPML.BDCDGEHFBAO - ACCGGGPIHAM.BDCDGEHFBAO <= 0)
				{
					return -1;
				}
				return 1;
			}
			return FMDHHEJLPML.IHCHOJFOAAJ - ACCGGGPIHAM.IHCHOJFOAAJ;
		}

		public void AOJKIFAFJKO()
		{
			foreach (HCMHFFBNNNK item in KAOAOEOAODF)
			{
				item.OCJHPGDFPFE(IMBDBDFDNLH: false);
			}
		}

		private void KDDAIFGOBED(DNJBEJGCEKM IHIJNGMLPPK)
		{
		}

		private void OCJPOOLFJON()
		{
			foreach (FBGCLIOMHED item in IHNMOEOLPGL.NBALAEIFIEO().CBACMAKAJEF())
			{
				uint num = item.OMPKIALFHKL;
				uint num2 = item.FFILLFGDAOE;
				if (!IHNMOEOLPGL.NBALAEIFIEO().GDFMBHJDOPB(num, num2, out var HIHOPLBLHGM))
				{
					UnityEngine.Debug.LogErrorFormat("not find preset, gunId:{0}, grade:{1}", num, num2);
					break;
				}
				HAGAKAADOFL dataById = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(HIHOPLBLHGM);
				PCODPEIDJAH pCODPEIDJAH = HOMJKCMHFCE.JCJLGIDCOMG(dataById.PLGPDIPMBIF);
				int num3 = 0;
				if (dataById.MMFPJEKNFAE != 0)
				{
					num3 = LKPKEOCIFAI.HKCMNDLFBLG.GetDataById(dataById.MMFPJEKNFAE).max_hp;
				}
				else
				{
					DNBMAADLBOI dataById2 = LKPKEOCIFAI.JIMNOFFHLPD.GetDataById(dataById.CBLHHMLLKCE);
					num3 = KJPIAEMBNHH.FFIDHACCMIF(pCODPEIDJAH, dataById2, DevelopProperty.MaxHp);
				}
				uint num4 = item.OKKOOLHAJIJ;
				uint jFFCBKFJCGF = item.HJAMBANEMFE;
				if (num4 == 0)
				{
					num4 = ((dataById.NFNNCOGKONI == 0) ? pCODPEIDJAH.LOOJIMMPAKK : dataById.NFNNCOGKONI);
				}
				HGMCBKNLAEM eGPCDADEGAM = new HGMCBKNLAEM(dataById.FBCJAAKEGHB, dataById.PHBCGJMFMLO, item.BLKIFJEDFLL, item.HEDLCLFGMIH, item.BJBBGOFLBJE);
				GCGBHHKAGEM dMLAAAJAFLL = new GCGBHHKAGEM
				{
					IHCHOJFOAAJ = (int)HIHOPLBLHGM,
					OHOBGIGFMNL = pCODPEIDJAH,
					EHBNNDDALNE = (int)dataById.PLGPDIPMBIF,
					EGPCDADEGAM = eGPCDADEGAM,
					GLMHFKJLMDP = (int)HIHOPLBLHGM,
					EFKLPICPEEE = new CFMFBPGFFMN(),
					FJLPDJOIEAI = 0uL,
					LOFOELMBDBM = JPKBLHJDOAI.MEKONCAOKFG(dataById.LOFOELMBDBM),
					BDCDGEHFBAO = Singleton<JPNCPBHPNLA>.Instance.GLOAPAPKPAK((int)HIHOPLBLHGM, Singleton<GNFEOOODKEA>.Instance.CPDNHLANAJA()),
					BOHJCMEPBHO = num4,
					JJDBINEHHEK = (int)dataById.JJDBINEHHEK,
					GEHDGIPELJC = dataById.GEHDGIPELJC,
					DFEOLOMNKLF = num3,
					FEPEPHPEMFG = num3,
					DDABKALGGJE = true,
					LKMLPPIFJDI = dataById,
					CHCCJDAGIJP = false,
					JFFCBKFJCGF = jFFCBKFJCGF
				};
				MFENDFDOPDM(BNHABBBPCLF, dMLAAAJAFLL);
			}
		}

		private void KPALKOKPGMA(int JFDBEBMJNEE, LoopGridViewItem EFAKEPODPEA)
		{
			GCGBHHKAGEM gCGBHHKAGEM = CIOLIJICOPN.get_Item(JFDBEBMJNEE);
			HCMHFFBNNNK hCMHFFBNNNK = EFAKEPODPEA.DMLAAAJAFLL as HCMHFFBNNNK;
			int num = JMCIPLKBBGP.PENPPFHAHML.PLIAKPIMEOB.PAPJDGEPNMB;
			bool dNHHPGLJFGP = 28 == num || 34 == num || 51 == num;
			bool jMHJAEOMCGD = 34 == num || 51 == num;
			hCMHFFBNNNK.MPCNKJNKGOL(gCGBHHKAGEM, dNHHPGLJFGP, JJGCJDLBELD: false, gCGBHHKAGEM.JJDBINEHHEK, jMHJAEOMCGD);
			bool ePBGDCGFGFC = JMCIPLKBBGP.KHJEHOJMGDL(hCMHFFBNNNK.KCIPGHLBBGI, hCMHFFBNNNK.DMLAAAJAFLL.FJLPDJOIEAI);
			hCMHFFBNNNK.FPJAMOLLBHO(ePBGDCGFGFC);
		}

		private int OLEBHCLNFGB(GCGBHHKAGEM ACCGGGPIHAM, GCGBHHKAGEM FMDHHEJLPML)
		{
			if (ACCGGGPIHAM.JIHLMKLGILI == LBIFKDHGCAC.IMPOIIHANMF.JNLJFEEKDBM.Friend)
			{
				return -1;
			}
			if (HBGLOLBPHID(ACCGGGPIHAM, FMDHHEJLPML, out var IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (ACCGGGPIHAM.FNHGFHMBMMB && !FMDHHEJLPML.FNHGFHMBMMB)
			{
				return -1;
			}
			if (!ACCGGGPIHAM.FNHGFHMBMMB && FMDHHEJLPML.FNHGFHMBMMB)
			{
				return 1;
			}
			if (ACCGGGPIHAM.DFEOLOMNKLF == 0)
			{
				return 1;
			}
			if (FMDHHEJLPML.DFEOLOMNKLF == 0)
			{
				return -1;
			}
			if (ONKNGPDEFDK(ACCGGGPIHAM, FMDHHEJLPML, out IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (KJPELJDHAFL(ACCGGGPIHAM, FMDHHEJLPML, out IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (HIDAHCKGAIO(ACCGGGPIHAM, FMDHHEJLPML, out IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (BIFCBMMAPKJ(ACCGGGPIHAM, FMDHHEJLPML, out IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			int num = (ACCGGGPIHAM.MAKMDPMDNGE ? 10 : 0);
			if (ACCGGGPIHAM.FELDJKGOPLL)
			{
				num++;
			}
			int num2 = (FMDHHEJLPML.MAKMDPMDNGE ? 10 : 0);
			if (FMDHHEJLPML.FELDJKGOPLL)
			{
				num2++;
			}
			if (num != num2)
			{
				return num2 - num;
			}
			if (ACCGGGPIHAM.BDCDGEHFBAO != FMDHHEJLPML.BDCDGEHFBAO)
			{
				return FMDHHEJLPML.BDCDGEHFBAO - ACCGGGPIHAM.BDCDGEHFBAO;
			}
			if (ACCGGGPIHAM.JJDBINEHHEK != FMDHHEJLPML.JJDBINEHHEK)
			{
				return FMDHHEJLPML.JJDBINEHHEK - ACCGGGPIHAM.JJDBINEHHEK;
			}
			return FMDHHEJLPML.IHCHOJFOAAJ - ACCGGGPIHAM.IHCHOJFOAAJ;
		}

		public void OEOKNODLJDM()
		{
			int num = Singleton<GNFEOOODKEA>.Instance.JOFKANPGNHN;
			Singleton<GNFEOOODKEA>.Instance.PPODOGCNKAD();
			JPFDABOIMFF jPFDABOIMFF = Singleton<GNFEOOODKEA>.Instance.KFIMLLJOJML();
			if (jPFDABOIMFF == null)
			{
				UnityEngine.Debug.LogError("获取队伍信息失败 ");
				return;
			}
			NKBIBKMHPGO.Clear();
			MOBDOOECLBB.Clear();
			uint pAPNJOHELJJ = 0u;
			if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is PDGJKNFBLCF pDGJKNFBLCF)
			{
				pAPNJOHELJJ = pDGJKNFBLCF.KAHENOIHBPM;
			}
			if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is OLJANPKCLOM oLJANPKCLOM)
			{
				ulong num2 = oLJANPKCLOM.BPGBGHNBPBI.Guild.HNBGDOLLJFL;
				uint num3 = oLJANPKCLOM.BPGBGHNBPBI.Guild.LPFLAPNIOPI;
				foreach (GGABKPMIJAH item in jPFDABOIMFF.PEMGGLMMMJE)
				{
					if (item.OMPKIALFHKL == num3)
					{
						item.DDEPAEOHMMG = num2;
						item.NNKKAGJBKLN = num2;
						item.JKHJDHNHBIO = oLJANPKCLOM.BPGBGHNBPBI.Guild.HMNNEIPFPFC;
						break;
					}
				}
			}
			foreach (GGABKPMIJAH item2 in jPFDABOIMFF.PEMGGLMMMJE)
			{
				uint num4 = Singleton<JPNCPBHPNLA>.Instance.PLKPHEPIFHK(item2.OMPKIALFHKL);
				if (Singleton<GNFEOOODKEA>.Instance.HDFLMGHODHI && num4 != item2.OMPKIALFHKL && Singleton<GNFEOOODKEA>.Instance.JOIJGKFKFPE == 0 && item2.NNKKAGJBKLN == 0L)
				{
					continue;
				}
				int jJDBINEHHEK = item2.JJDBINEHHEK;
				uint gEHDGIPELJC = item2.LLAAIHEOMDD;
				int eHBNNDDALNE = 0;
				HAGAKAADOFL hAGAKAADOFL = null;
				bool dDABKALGGJE = false;
				if (item2.BLHDLHFHMEJ != null && item2.BLHDLHFHMEJ.LBPJFICJPJO == MEIMFDABNLB.Preset)
				{
					hAGAKAADOFL = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(item2.BLHDLHFHMEJ.BJHIGAPDGBP);
					if (hAGAKAADOFL != null)
					{
						dDABKALGGJE = true;
						jJDBINEHHEK = (int)hAGAKAADOFL.JJDBINEHHEK;
						gEHDGIPELJC = hAGAKAADOFL.MFEDIPDEJIO;
						eHBNNDDALNE = (int)hAGAKAADOFL.PMFHNCIIDAG;
					}
				}
				else
				{
					EOICOPLMKAL eOICOPLMKAL = Singleton<PDAFHONNGIH>.Instance.GGMBJMLIHEO(item2.NNKKAGJBKLN, (int)item2.IHCHOJFOAAJ, item2.JONOLPJOCKG);
					jJDBINEHHEK = eOICOPLMKAL.JJDBINEHHEK;
					gEHDGIPELJC = eOICOPLMKAL.LLAAIHEOMDD;
				}
				int num5 = item2.PPABBJACPFG(DevelopProperty.MaxHp.OCIGKCMKFJN());
				uint jFFCBKFJCGF = ((item2.NNKKAGJBKLN != 0) ? item2.HJAMBANEMFE : Singleton<KDNAIFILDIH>.Instance.PLJBOAFEJDA(item2.BOHJCMEPBHO, 2u));
				NKBIBKMHPGO.Add(new GCGBHHKAGEM
				{
					GGPDLNPIDDF = item2,
					IHCHOJFOAAJ = (int)item2.IHCHOJFOAAJ,
					GLMHFKJLMDP = (int)item2.IHCHOJFOAAJ,
					EHBNNDDALNE = eHBNNDDALNE,
					LKMLPPIFJDI = hAGAKAADOFL,
					EGPCDADEGAM = item2.GOOJKACKHMK.HGMCBKNLAEM,
					BNNAFAOJJNA = item2.GOOJKACKHMK.BNNAFAOJJNA,
					GAMCGHEEOII = item2.GOOJKACKHMK.LNFLJEKNLOI,
					OHOBGIGFMNL = item2.GOPBIHCCKAD,
					BOHJCMEPBHO = item2.BOHJCMEPBHO,
					EFKLPICPEEE = item2,
					FJLPDJOIEAI = item2.NNKKAGJBKLN,
					LOFOELMBDBM = JPKBLHJDOAI.MEKONCAOKFG(item2.GOPBIHCCKAD.LOFOELMBDBM),
					BDCDGEHFBAO = ((num == 25 || item2.DDEPAEOHMMG != 0) ? item2.IHEAEIAIEAK : Singleton<JPNCPBHPNLA>.Instance.ECDCOJJMMFD(item2)),
					JJDBINEHHEK = jJDBINEHHEK,
					GEHDGIPELJC = gEHDGIPELJC,
					DFEOLOMNKLF = Singleton<KILGDGPEMBF>.Instance.LDCPEAGNBFE(num, (uint)item2.IHCHOJFOAAJ, num5),
					FEPEPHPEMFG = num5,
					AKNFJHCHJON = (IPJEBGDPLAL)num,
					MNNNIHOLCKC = ((num == 51) ? Singleton<JMFPODHBGBC>.Instance.IHMEHIKMOED(pAPNJOHELJJ, (int)item2.IHCHOJFOAAJ, CNGDKBAHIJF: false) : (-1)),
					COMJEEKEAMM = ((num == 73 && HNKPCMKLLEO != 0) ? Singleton<EFEPLNMFCBB>.Instance.FGAMJPIOHFI((uint)item2.IHCHOJFOAAJ, HNKPCMKLLEO) : (-1)),
					IHGKKLDEJEC = ((num == 73 && HNKPCMKLLEO != 0) ? EFEPLNMFCBB.BECPLPIDOFF((uint)item2.IHCHOJFOAAJ, HNKPCMKLLEO) : (-1)),
					LPCBOMAHIII = (item2.DDEPAEOHMMG != 0),
					JFFCBKFJCGF = jFFCBKFJCGF,
					DDABKALGGJE = dDABKALGGJE
				});
				MOBDOOECLBB.Add(new GCGBHHKAGEM
				{
					GGPDLNPIDDF = item2,
					IHCHOJFOAAJ = (int)item2.IHCHOJFOAAJ,
					GLMHFKJLMDP = (int)item2.IHCHOJFOAAJ,
					EHBNNDDALNE = eHBNNDDALNE,
					LKMLPPIFJDI = hAGAKAADOFL,
					OHOBGIGFMNL = item2.GOPBIHCCKAD,
					EGPCDADEGAM = item2.GOOJKACKHMK.HGMCBKNLAEM,
					BNNAFAOJJNA = item2.GOOJKACKHMK.BNNAFAOJJNA,
					GAMCGHEEOII = item2.GOOJKACKHMK.LNFLJEKNLOI,
					EFKLPICPEEE = item2,
					FJLPDJOIEAI = item2.NNKKAGJBKLN,
					LOFOELMBDBM = item2.BNFEPOKHABB,
					BDCDGEHFBAO = item2.IHEAEIAIEAK,
					BOHJCMEPBHO = item2.BOHJCMEPBHO,
					JJDBINEHHEK = jJDBINEHHEK,
					GEHDGIPELJC = gEHDGIPELJC,
					DFEOLOMNKLF = Singleton<KILGDGPEMBF>.Instance.LDCPEAGNBFE(num, (uint)item2.IHCHOJFOAAJ, num5),
					FEPEPHPEMFG = num5,
					AKNFJHCHJON = (IPJEBGDPLAL)num,
					MNNNIHOLCKC = ((num == 51) ? Singleton<JMFPODHBGBC>.Instance.IHMEHIKMOED(pAPNJOHELJJ, (int)item2.IHCHOJFOAAJ, CNGDKBAHIJF: false) : (-1)),
					COMJEEKEAMM = ((num == 73 && HNKPCMKLLEO != 0) ? Singleton<EFEPLNMFCBB>.Instance.FGAMJPIOHFI((uint)item2.IHCHOJFOAAJ, HNKPCMKLLEO) : (-1)),
					IHGKKLDEJEC = ((num == 73 && HNKPCMKLLEO != 0) ? EFEPLNMFCBB.BECPLPIDOFF((uint)item2.IHCHOJFOAAJ, HNKPCMKLLEO) : (-1)),
					LPCBOMAHIII = (item2.DDEPAEOHMMG != 0),
					JFFCBKFJCGF = jFFCBKFJCGF,
					DDABKALGGJE = dDABKALGGJE
				});
			}
			HHJMIOFNAOC hHJMIOFNAOC = JMCIPLKBBGP.PENPPFHAHML.PLIAKPIMEOB.OPHCNFHPCBI;
			if (hHJMIOFNAOC != null && hHJMIOFNAOC.PFOPKNPOBIA.Length != 0)
			{
				NAFDJLFBKBI[] pFOPKNPOBIA = hHJMIOFNAOC.PFOPKNPOBIA;
				for (int i = 0; i < pFOPKNPOBIA.Length; i++)
				{
					NAFDJLFBKBI nAFDJLFBKBI = pFOPKNPOBIA[i];
					int hIHOPLBLHGM = ((nAFDJLFBKBI.BPCOPLDPNMF > 0) ? nAFDJLFBKBI.BPCOPLDPNMF : nAFDJLFBKBI.GLMHFKJLMDP);
					if ((nAFDJLFBKBI.KPJGNNOMFAE == 1 && JMCIPLKBBGP.PENPPFHAHML.PLIAKPIMEOB.NGDDOMMHHAA) || nAFDJLFBKBI.BPCOPLDPNMF > 0)
					{
						NKBIBKMHPGO.Add(DGJBBDFMEDI(hIHOPLBLHGM));
						MOBDOOECLBB.Add(DGJBBDFMEDI(hIHOPLBLHGM));
					}
				}
			}
			if (!(Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is FKMDMJMFIOE fKMDMJMFIOE))
			{
				return;
			}
			OLHHEFFNOKP dataById = LKPKEOCIFAI.OGLFOEJHFBN.GetDataById(fKMDMJMFIOE.PHFCPKNENHD);
			if (dataById == null)
			{
				return;
			}
			foreach (uint item3 in dataById.GLCJKBHAMAH)
			{
				GCGBHHKAGEM gCGBHHKAGEM = DGJBBDFMEDI((int)item3);
				gCGBHHKAGEM.MALJDNOANPB = true;
				gCGBHHKAGEM.DDABKALGGJE = true;
				gCGBHHKAGEM.COMJEEKEAMM = ((HNKPCMKLLEO != 0) ? Singleton<EFEPLNMFCBB>.Instance.FGAMJPIOHFI((uint)gCGBHHKAGEM.EHBNNDDALNE, HNKPCMKLLEO) : (-1));
				gCGBHHKAGEM.IHGKKLDEJEC = ((HNKPCMKLLEO != 0) ? EFEPLNMFCBB.BECPLPIDOFF((uint)gCGBHHKAGEM.EHBNNDDALNE, HNKPCMKLLEO) : (-1));
				gCGBHHKAGEM.AKNFJHCHJON = (IPJEBGDPLAL)num;
				NKBIBKMHPGO.Add(gCGBHHKAGEM);
				GCGBHHKAGEM gCGBHHKAGEM2 = DGJBBDFMEDI((int)item3);
				gCGBHHKAGEM2.MALJDNOANPB = true;
				gCGBHHKAGEM2.DDABKALGGJE = true;
				gCGBHHKAGEM2.COMJEEKEAMM = ((HNKPCMKLLEO != 0) ? Singleton<EFEPLNMFCBB>.Instance.FGAMJPIOHFI((uint)gCGBHHKAGEM2.EHBNNDDALNE, HNKPCMKLLEO) : (-1));
				gCGBHHKAGEM2.IHGKKLDEJEC = ((HNKPCMKLLEO != 0) ? EFEPLNMFCBB.BECPLPIDOFF((uint)gCGBHHKAGEM2.EHBNNDDALNE, HNKPCMKLLEO) : (-1));
				gCGBHHKAGEM.AKNFJHCHJON = (IPJEBGDPLAL)num;
				MOBDOOECLBB.Add(gCGBHHKAGEM2);
			}
		}

		private bool DACACPLMFBA(int IFBOLBBKGMG, HNOIJIAPLAD PLIAKPIMEOB)
		{
			NAFDJLFBKBI[] pFOPKNPOBIA = PLIAKPIMEOB.OPHCNFHPCBI.PFOPKNPOBIA;
			for (int i = 0; i < pFOPKNPOBIA.Length; i++)
			{
				NAFDJLFBKBI nAFDJLFBKBI = pFOPKNPOBIA[i];
				if (nAFDJLFBKBI.BPCOPLDPNMF > 0 && nAFDJLFBKBI.BPCOPLDPNMF == IFBOLBBKGMG)
				{
					return true;
				}
			}
			return false;
		}

		private bool BIFCBMMAPKJ(GCGBHHKAGEM ACCGGGPIHAM, GCGBHHKAGEM FMDHHEJLPML, out int IMBDBDFDNLH)
		{
			if (ACCGGGPIHAM.MALJDNOANPB && !FMDHHEJLPML.MALJDNOANPB)
			{
				IMBDBDFDNLH = -1;
				return true;
			}
			if (FMDHHEJLPML.MALJDNOANPB && !ACCGGGPIHAM.MALJDNOANPB)
			{
				IMBDBDFDNLH = 1;
				return true;
			}
			if (ACCGGGPIHAM.CINGPBLMFGN && !FMDHHEJLPML.CINGPBLMFGN)
			{
				IMBDBDFDNLH = -1;
				return true;
			}
			if (FMDHHEJLPML.CINGPBLMFGN && !ACCGGGPIHAM.CINGPBLMFGN)
			{
				IMBDBDFDNLH = 1;
				return true;
			}
			IMBDBDFDNLH = 0;
			return false;
		}

		private GCGBHHKAGEM DGJBBDFMEDI(int HIHOPLBLHGM)
		{
			HAGAKAADOFL dataById = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(HIHOPLBLHGM);
			PCODPEIDJAH dataById2 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(dataById.PLGPDIPMBIF);
			uint num = 0u;
			num = ((dataById.NFNNCOGKONI == 0) ? dataById2.LOOJIMMPAKK : dataById.NFNNCOGKONI);
			HGMCBKNLAEM eGPCDADEGAM = new HGMCBKNLAEM(dataById.FBCJAAKEGHB, dataById.PHBCGJMFMLO);
			long num2 = 0L;
			NLJMIDDLAFP nLJMIDDLAFP = Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB;
			num2 = ((nLJMIDDLAFP == null || !nLJMIDDLAFP.NBBFFJLIFIC) ? dataById.JJDBINEHHEK : Math.Max((int)Singleton<AccountNetCmdHandler>.Instance.GetLevel(), dataById.CBLHHMLLKCE));
			return new GCGBHHKAGEM
			{
				IHCHOJFOAAJ = HIHOPLBLHGM,
				GLMHFKJLMDP = HIHOPLBLHGM,
				EHBNNDDALNE = (int)dataById.PLGPDIPMBIF,
				LKMLPPIFJDI = dataById,
				OHOBGIGFMNL = dataById2,
				EGPCDADEGAM = eGPCDADEGAM,
				EFKLPICPEEE = new CFMFBPGFFMN(),
				FJLPDJOIEAI = 0uL,
				BDCDGEHFBAO = Singleton<JPNCPBHPNLA>.Instance.GLOAPAPKPAK(HIHOPLBLHGM, Singleton<GNFEOOODKEA>.Instance.CPDNHLANAJA()),
				BOHJCMEPBHO = num,
				JJDBINEHHEK = (int)num2,
				GEHDGIPELJC = dataById.GEHDGIPELJC
			};
		}

		public void PKBHFINDGGO(int GLMHFKJLMDP, List<GCGBHHKAGEM> PLDNADKNAIA)
		{
			foreach (GCGBHHKAGEM item in NKBIBKMHPGO)
			{
				if (item.GLMHFKJLMDP == GLMHFKJLMDP)
				{
					PLDNADKNAIA.Add(item);
				}
			}
		}

		private void HNHPDOGNAPO()
		{
		}

		private void ONKJIGELEBJ(int FHHHHHIMABG)
		{
			foreach (GCGBHHKAGEM item in NKBIBKMHPGO)
			{
				item.EPAEMFLAKDN();
				if (FHHHHHIMABG == 51)
				{
					uint num = 0u;
					if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is PDGJKNFBLCF pDGJKNFBLCF)
					{
						num = pDGJKNFBLCF.KAHENOIHBPM;
					}
					LIKMMHPDKPJ lIKMMHPDKPJ = Singleton<JMFPODHBGBC>.Instance.FBPIOLDDNOK(num, (uint)item.IHCHOJFOAAJ);
					if (lIKMMHPDKPJ != null)
					{
						item.OJJLBFCJLLN(lIKMMHPDKPJ.FNLEFMLEHNK, null, lIKMMHPDKPJ.BDILEKECPDO, lIKMMHPDKPJ.KFEFKPKMNBF, 0u);
					}
					MKKFBLBNOOI dataById = LKPKEOCIFAI.MGNLJAPJEDH.GetDataById(num);
					if (dataById != null)
					{
						item.PEEJNOAEMEF = item.MNNNIHOLCKC - (int)dataById.BHAJPJNBPGD;
					}
				}
				if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is FKMDMJMFIOE)
				{
					item.COMJEEKEAMM = ((HNKPCMKLLEO != 0) ? Singleton<EFEPLNMFCBB>.Instance.FGAMJPIOHFI((uint)item.DJMLEGOINFB, HNKPCMKLLEO) : (-1));
					item.IHGKKLDEJEC = ((HNKPCMKLLEO != 0) ? EFEPLNMFCBB.BECPLPIDOFF((uint)item.DJMLEGOINFB, HNKPCMKLLEO) : (-1));
					foreach (GCGBHHKAGEM item2 in MOBDOOECLBB)
					{
						if (item2.IHCHOJFOAAJ == item.IHCHOJFOAAJ && item2.FJLPDJOIEAI == item.FJLPDJOIEAI)
						{
							item2.COMJEEKEAMM = item.COMJEEKEAMM;
							item2.IHGKKLDEJEC = item.IHGKKLDEJEC;
						}
					}
				}
				MFENDFDOPDM(BNHABBBPCLF, item);
			}
		}

		private void FFNPOFMKCIC(DNJBEJGCEKM IHIJNGMLPPK)
		{
			int num = (int)IHIJNGMLPPK.PGLIFEADPLM;
			foreach (GCGBHHKAGEM item2 in KINPHMDNKPF)
			{
				if (item2.IHCHOJFOAAJ == num)
				{
					return;
				}
			}
			HAGAKAADOFL dataById = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(num);
			PCODPEIDJAH pCODPEIDJAH = HOMJKCMHFCE.JCJLGIDCOMG(dataById.PLGPDIPMBIF);
			int num2 = 0;
			if (dataById.MMFPJEKNFAE != 0)
			{
				num2 = LKPKEOCIFAI.HKCMNDLFBLG.GetDataById(dataById.MMFPJEKNFAE).max_hp;
			}
			else
			{
				DNBMAADLBOI dataById2 = LKPKEOCIFAI.JIMNOFFHLPD.GetDataById(dataById.CBLHHMLLKCE);
				num2 = KJPIAEMBNHH.FFIDHACCMIF(pCODPEIDJAH, dataById2, DevelopProperty.MaxHp);
			}
			uint num3 = 0u;
			num3 = ((dataById.NFNNCOGKONI == 0) ? pCODPEIDJAH.LOOJIMMPAKK : dataById.NFNNCOGKONI);
			GCGBHHKAGEM item = new GCGBHHKAGEM
			{
				IHCHOJFOAAJ = num,
				OHOBGIGFMNL = pCODPEIDJAH,
				EHBNNDDALNE = (int)dataById.PLGPDIPMBIF,
				EGPCDADEGAM = Singleton<KOBBPNOHLFJ>.Instance.MCCIABBBANE(dataById.FBCJAAKEGHB)?.HGMCBKNLAEM,
				GLMHFKJLMDP = num,
				EFKLPICPEEE = new CFMFBPGFFMN(),
				FJLPDJOIEAI = 0uL,
				LOFOELMBDBM = JPKBLHJDOAI.MEKONCAOKFG(dataById.LOFOELMBDBM),
				BDCDGEHFBAO = Singleton<JPNCPBHPNLA>.Instance.GLOAPAPKPAK(num, Singleton<GNFEOOODKEA>.Instance.CPDNHLANAJA()),
				BOHJCMEPBHO = num3,
				JJDBINEHHEK = (int)dataById.JJDBINEHHEK,
				GEHDGIPELJC = dataById.GEHDGIPELJC,
				DFEOLOMNKLF = num2,
				FEPEPHPEMFG = num2,
				DDABKALGGJE = true,
				LKMLPPIFJDI = dataById
			};
			KINPHMDNKPF.Add(item);
			OOBMAFNFHCM();
		}

		private bool HBGLOLBPHID(GCGBHHKAGEM ACCGGGPIHAM, GCGBHHKAGEM FMDHHEJLPML, out int IMBDBDFDNLH)
		{
			if (ACCGGGPIHAM.JLKKIELGBJL && !FMDHHEJLPML.JLKKIELGBJL)
			{
				IMBDBDFDNLH = -1;
				return true;
			}
			if (!ACCGGGPIHAM.JLKKIELGBJL && FMDHHEJLPML.JLKKIELGBJL)
			{
				IMBDBDFDNLH = 1;
				return true;
			}
			if (ACCGGGPIHAM.FFNADAHOBMJ && !FMDHHEJLPML.FFNADAHOBMJ)
			{
				IMBDBDFDNLH = -1;
				return true;
			}
			if (!ACCGGGPIHAM.FFNADAHOBMJ && FMDHHEJLPML.FFNADAHOBMJ)
			{
				IMBDBDFDNLH = 1;
				return true;
			}
			IMBDBDFDNLH = 0;
			return false;
		}

		public void EJIFEKBPJOB()
		{
			JMCIPLKBBGP?.DGAFFKNNKAC.NHDMAFCHFIK(0, 0uL);
			foreach (GCGBHHKAGEM item in CIOLIJICOPN)
			{
				if (!item.FNHGFHMBMMB && !item.OHCCLHJDJLH)
				{
					JMCIPLKBBGP.NMIAKKDMMJK.ACKHELIEMDB(item, DOPNDNCHIAB: true);
					break;
				}
			}
		}

		private void JLOIKKKBKDG(LoopGridViewItem AOOJHHPFEPH)
		{
			HCMHFFBNNNK item = (HCMHFFBNNNK)(AOOJHHPFEPH.DMLAAAJAFLL = new HCMHFFBNNNK(AOOJHHPFEPH.HEBBAPGFALO, JMCIPLKBBGP.NMIAKKDMMJK));
			KAOAOEOAODF.Add(item);
		}

		public void FJPPEJEFJEG()
		{
			BNHABBBPCLF?.Clear();
			if (BNHABBBPCLF == null)
			{
				BNHABBBPCLF = new List<GCGBHHKAGEM>();
			}
			FFLOHJDKPJO?.Clear();
			if (FFLOHJDKPJO == null)
			{
				FFLOHJDKPJO = new List<GCGBHHKAGEM>(4);
			}
			int num = JMCIPLKBBGP.PENPPFHAHML.PLIAKPIMEOB.PAPJDGEPNMB;
			if (Singleton<JPNCPBHPNLA>.Instance.CELAEDBEPDJ(num) != null)
			{
				if (OPPFBBOPKHN == DGHGNGIONNK.Normal)
				{
					ONKJIGELEBJ(num);
				}
				else if (OPPFBBOPKHN == DGHGNGIONNK.OnlyPreset)
				{
					ILBHONEJPBD();
				}
				else if (OPPFBBOPKHN == DGHGNGIONNK.Monopoly)
				{
					HNHPDOGNAPO();
				}
				else if (OPPFBBOPKHN == DGHGNGIONNK.Rogue)
				{
					OCJPOOLFJON();
				}
			}
		}

		private bool HIDAHCKGAIO(GCGBHHKAGEM ACCGGGPIHAM, GCGBHHKAGEM FMDHHEJLPML, out int IMBDBDFDNLH)
		{
			//IL_0008: Invalid comparison between Unknown and I4
			if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
			{
				if ((int)/*Error near IL_000a: Stack underflow*/ <= 7)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_000f: Stack underflow*/ <= /*Error near IL_000f: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_000f: Metadata token must be either a methoddef, memberref or methodspec*/;
			}
			if (/*Error near IL_002e: Stack underflow*/ >= /*Error near IL_002e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0033: Stack underflow*/ > /*Error near IL_0033: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		private int EHOGJELGCEO(GCGBHHKAGEM ACCGGGPIHAM, GCGBHHKAGEM FMDHHEJLPML)
		{
			int num = OJMNLPLGJFI(ACCGGGPIHAM, FMDHHEJLPML);
			if (num != 0)
			{
				return num;
			}
			if (HBGLOLBPHID(ACCGGGPIHAM, FMDHHEJLPML, out var IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (ACCGGGPIHAM.FNHGFHMBMMB && !FMDHHEJLPML.FNHGFHMBMMB)
			{
				return -1;
			}
			if (!ACCGGGPIHAM.FNHGFHMBMMB && FMDHHEJLPML.FNHGFHMBMMB)
			{
				return 1;
			}
			if (ONKNGPDEFDK(ACCGGGPIHAM, FMDHHEJLPML, out IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (KJPELJDHAFL(ACCGGGPIHAM, FMDHHEJLPML, out IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (HIDAHCKGAIO(ACCGGGPIHAM, FMDHHEJLPML, out IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (BIFCBMMAPKJ(ACCGGGPIHAM, FMDHHEJLPML, out IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (FMDHHEJLPML.BDCDGEHFBAO - ACCGGGPIHAM.BDCDGEHFBAO != 0)
			{
				if (ACCGGGPIHAM.BDCDGEHFBAO - FMDHHEJLPML.BDCDGEHFBAO <= 0)
				{
					return -1;
				}
				return 1;
			}
			return ACCGGGPIHAM.IHCHOJFOAAJ - FMDHHEJLPML.IHCHOJFOAAJ;
		}

		private int OAGGLLPHFBC(GCGBHHKAGEM ACCGGGPIHAM, GCGBHHKAGEM FMDHHEJLPML)
		{
			int num = OJMNLPLGJFI(ACCGGGPIHAM, FMDHHEJLPML);
			if (num != 0)
			{
				return num;
			}
			if (HBGLOLBPHID(ACCGGGPIHAM, FMDHHEJLPML, out var IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (ACCGGGPIHAM.FNHGFHMBMMB && !FMDHHEJLPML.FNHGFHMBMMB)
			{
				return -1;
			}
			if (!ACCGGGPIHAM.FNHGFHMBMMB && FMDHHEJLPML.FNHGFHMBMMB)
			{
				return 1;
			}
			if (ONKNGPDEFDK(ACCGGGPIHAM, FMDHHEJLPML, out IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (KJPELJDHAFL(ACCGGGPIHAM, FMDHHEJLPML, out IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (HIDAHCKGAIO(ACCGGGPIHAM, FMDHHEJLPML, out IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (BIFCBMMAPKJ(ACCGGGPIHAM, FMDHHEJLPML, out IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (FMDHHEJLPML.OHOBGIGFMNL.LLHOLOLDGHL - ACCGGGPIHAM.OHOBGIGFMNL.LLHOLOLDGHL != 0)
			{
				if (ACCGGGPIHAM.OHOBGIGFMNL.LLHOLOLDGHL - FMDHHEJLPML.OHOBGIGFMNL.LLHOLOLDGHL <= 0)
				{
					return -1;
				}
				return 1;
			}
			return ACCGGGPIHAM.IHCHOJFOAAJ - FMDHHEJLPML.IHCHOJFOAAJ;
		}

		private int OJMNLPLGJFI(GCGBHHKAGEM ACCGGGPIHAM, GCGBHHKAGEM FMDHHEJLPML)
		{
			if (ACCGGGPIHAM == null)
			{
				return -1;
			}
			if (FMDHHEJLPML == null)
			{
				return -1;
			}
			return 0;
		}

		private int IIGLAMFGCPF(GCGBHHKAGEM ACCGGGPIHAM, GCGBHHKAGEM FMDHHEJLPML)
		{
			int num = OJMNLPLGJFI(ACCGGGPIHAM, FMDHHEJLPML);
			if (num != 0)
			{
				return num;
			}
			if (HBGLOLBPHID(ACCGGGPIHAM, FMDHHEJLPML, out var IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (ACCGGGPIHAM.FNHGFHMBMMB && !FMDHHEJLPML.FNHGFHMBMMB)
			{
				return -1;
			}
			if (!ACCGGGPIHAM.FNHGFHMBMMB && FMDHHEJLPML.FNHGFHMBMMB)
			{
				return 1;
			}
			if (ONKNGPDEFDK(ACCGGGPIHAM, FMDHHEJLPML, out IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (KJPELJDHAFL(ACCGGGPIHAM, FMDHHEJLPML, out IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (HIDAHCKGAIO(ACCGGGPIHAM, FMDHHEJLPML, out IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (BIFCBMMAPKJ(ACCGGGPIHAM, FMDHHEJLPML, out IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (FMDHHEJLPML.OHOBGIGFMNL.LLHOLOLDGHL - ACCGGGPIHAM.OHOBGIGFMNL.LLHOLOLDGHL != 0)
			{
				if (FMDHHEJLPML.OHOBGIGFMNL.LLHOLOLDGHL - ACCGGGPIHAM.OHOBGIGFMNL.LLHOLOLDGHL <= 0)
				{
					return -1;
				}
				return 1;
			}
			return FMDHHEJLPML.IHCHOJFOAAJ - ACCGGGPIHAM.IHCHOJFOAAJ;
		}

		private int FCCPFLKLIOO(GCGBHHKAGEM ACCGGGPIHAM, GCGBHHKAGEM FMDHHEJLPML)
		{
			int num = OJMNLPLGJFI(ACCGGGPIHAM, FMDHHEJLPML);
			if (num != 0)
			{
				return num;
			}
			if (HBGLOLBPHID(ACCGGGPIHAM, FMDHHEJLPML, out var IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (ACCGGGPIHAM.FNHGFHMBMMB && !FMDHHEJLPML.FNHGFHMBMMB)
			{
				return -1;
			}
			if (!ACCGGGPIHAM.FNHGFHMBMMB && FMDHHEJLPML.FNHGFHMBMMB)
			{
				return 1;
			}
			if (ONKNGPDEFDK(ACCGGGPIHAM, FMDHHEJLPML, out IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (KJPELJDHAFL(ACCGGGPIHAM, FMDHHEJLPML, out IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (HIDAHCKGAIO(ACCGGGPIHAM, FMDHHEJLPML, out IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (BIFCBMMAPKJ(ACCGGGPIHAM, FMDHHEJLPML, out IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (FMDHHEJLPML.COMJEEKEAMM - ACCGGGPIHAM.COMJEEKEAMM != 0)
			{
				if (ACCGGGPIHAM.COMJEEKEAMM - FMDHHEJLPML.COMJEEKEAMM <= 0)
				{
					return -1;
				}
				return 1;
			}
			if (FMDHHEJLPML.BDCDGEHFBAO - ACCGGGPIHAM.BDCDGEHFBAO != 0)
			{
				if (FMDHHEJLPML.BDCDGEHFBAO - ACCGGGPIHAM.BDCDGEHFBAO <= 0)
				{
					return -1;
				}
				return 1;
			}
			return FMDHHEJLPML.IHCHOJFOAAJ - ACCGGGPIHAM.IHCHOJFOAAJ;
		}

		public LICHDKEDBBM(KCNALCBOMGF DOOKDDOEPED)
		{
			HCMHFFBNNNK.PGDLMKBBNJK = ECELNMCINFH.FightingCapacity;
			JMCIPLKBBGP = DOOKDDOEPED;
			MOBDOOECLBB = new List<GCGBHHKAGEM>();
			MHIAGNKKHLG = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("UICommonFramework/ComChrInfoItemV2.prefab", MOAEJIFDJCF: false);
			int num = DOOKDDOEPED.PENPPFHAHML.PLIAKPIMEOB.PAPJDGEPNMB;
			if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB != null && Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.JJPFELPADHE && EIDNMJOFNFF.PCBDPMJFDGN(DOOKDDOEPED.PENPPFHAHML.PLIAKPIMEOB))
			{
				num = 0;
			}
			if (!DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.QuickLogInButton))
			{
				FNFBNOHEJAI gGOAFPJADHM = JMCIPLKBBGP.PENPPFHAHML.GGOAFPJADHM;
				List<uint> list = gGOAFPJADHM.DAOHLMJNLBF;
				for (int i = 0; i < list.Count; i++)
				{
					if (list.get_Item(i) != 0)
					{
						NAAMOKFHOBO.Add((int)list.get_Item(i));
					}
				}
				List<uint> list2 = gGOAFPJADHM.DCGOGPBJBJE;
				for (int j = 0; j < list2.Count; j++)
				{
					if (list2.get_Item(j) != 0)
					{
						GGNBCBBEBGA.Add((int)list2.get_Item(j));
					}
				}
				List<uint> list3 = gGOAFPJADHM.DBMKPCFDPDC;
				for (int k = 0; k < list3.Count; k++)
				{
					if (list3.get_Item(k) != 0)
					{
						PAMNCMPEDFH.Add((int)list3.get_Item(k));
					}
				}
				foreach (NAFDJLFBKBI item in gGOAFPJADHM.HOPMHFPOABC)
				{
					if (item.BPCOPLDPNMF > 0)
					{
						JJEKKNJLJCA.Add(item.BPCOPLDPNMF);
					}
					else if (item.GLMHFKJLMDP > 0 && (Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(item.GLMHFKJLMDP) != null || item.KPJGNNOMFAE == 1) && (item.KPJGNNOMFAE != 1 || !DOOKDDOEPED.PENPPFHAHML.PLIAKPIMEOB.NGDDOMMHHAA))
					{
						JJEKKNJLJCA.Add(item.GLMHFKJLMDP);
					}
				}
				if (num == 50)
				{
					if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is BOMIGPKFMMI bOMIGPKFMMI)
					{
						Singleton<KILGDGPEMBF>.Instance.IIAIANNHIIN.TryGetValue(bOMIGPKFMMI.JFHENJJPPGE, out var value);
						if (value != null)
						{
							uint num2 = value.FKJBEHMNAPM;
							if (num2 != 0)
							{
								RepeatedField<uint> repeatedField = LKPKEOCIFAI.FPMLKKGBGNE.GetDataById(num2)?.BJHIGAPDGBP;
								if (repeatedField != null)
								{
									foreach (uint item2 in repeatedField)
									{
										GPAKKFDFFEB dataById = LKPKEOCIFAI.HOPMHMKGPMH.GetDataById(item2);
										if (dataById != null && !CMJGDIEBBEK.Contains((int)dataById.OMPKIALFHKL))
										{
											CMJGDIEBBEK.Add((int)dataById.OMPKIALFHKL);
										}
									}
								}
							}
						}
					}
				}
				else if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is FKMDMJMFIOE fKMDMJMFIOE)
				{
					IOPPBPDJIFN = fKMDMJMFIOE.LMCKFHOGJDO;
					HNKPCMKLLEO = fKMDMJMFIOE.KPHCPDGPJBC;
				}
			}
			else
			{
				num = ((28 == num) ? 25 : num);
			}
			JMCIPLKBBGP.MFAEDABLJDB.AIHNOHMJAKL.FNDPOPNPFMI = JLOIKKKBKDG;
			JMCIPLKBBGP.MFAEDABLJDB.AIHNOHMJAKL.PLPAJEHLGFB = KPALKOKPGMA;
			Singleton<MessageSystemEx>.Instance.AddListener(101115u, KDDAIFGOBED);
			Singleton<MessageSystemEx>.Instance.AddListener(230012u, FFNPOFMKCIC);
			Singleton<MessageSystemEx>.Instance.AddListener(230013u, DHAOCKLFCGE);
			KDDAIFGOBED(null);
			switch (num)
			{
			case 28:
				OPPFBBOPKHN = DGHGNGIONNK.OnlyPreset;
				break;
			case 34:
				OPPFBBOPKHN = DGHGNGIONNK.Monopoly;
				break;
			case 58:
			case 66:
				OPPFBBOPKHN = DGHGNGIONNK.Rogue;
				break;
			default:
				OPPFBBOPKHN = DGHGNGIONNK.Normal;
				break;
			}
		}

		private unsafe bool ONKNGPDEFDK(GCGBHHKAGEM ACCGGGPIHAM, GCGBHHKAGEM FMDHHEJLPML, out int IMBDBDFDNLH)
		{
			//IL_000c: Invalid comparison between I4 and F4
			//IL_000f: Invalid comparison between Unknown and I4
			//IL_0012: Invalid comparison between Unknown and I4
			//IL_001f: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
			{
				if (6f <= 1.4381246E+34f)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0011: Stack underflow*/ > 7)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0017: Stack underflow*/ <= (int)(*(short*)(nint)/*Error near IL_0012: Stack underflow*/))
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_001c: Stack underflow*/ > /*Error near IL_001c: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0024: Stack underflow*/ <= (int)(*(short*)(nint)/*Error near IL_001c: ldloca 54 (out-of-bounds)*/))
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0026: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				_ = *(double*)(nint)/*Error near IL_0027: Stack underflow*/;
				/*Error near IL_0027: Invalid branch target*/;
			}
			if (/*Error near IL_003f: Stack underflow*/ == /*Error near IL_003f: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		private void DHAOCKLFCGE(DNJBEJGCEKM IHIJNGMLPPK)
		{
			NGNFGOOKGDA = (bool)IHIJNGMLPPK.PGLIFEADPLM;
			OOBMAFNFHCM();
		}

		public void MGDEFMAFCGO(int CCFNJIAIHMB, List<GCGBHHKAGEM> PLDNADKNAIA, List<int> AJIPAHFDJKO)
		{
			List<GCGBHHKAGEM> list = global::CBJBMMNFNCJ<List<GCGBHHKAGEM>>.BPNNBLKPKGL();
			list.AddRange(NKBIBKMHPGO);
			while (CCFNJIAIHMB > 0 && list.Count > 0)
			{
				int index = UnityEngine.Random.Range(0, list.Count);
				if (!AJIPAHFDJKO.Contains(list.get_Item(index).GLMHFKJLMDP) && Singleton<JPNCPBHPNLA>.Instance.NKMEELGEKIF((uint)list.get_Item(index).GLMHFKJLMDP))
				{
					PLDNADKNAIA.Add(list.get_Item(index));
					CCFNJIAIHMB--;
				}
				list.Remove(list.get_Item(index));
			}
			global::CBJBMMNFNCJ<List<GCGBHHKAGEM>>.ReleaseGlobal(list);
		}

		private bool KJPELJDHAFL(GCGBHHKAGEM ACCGGGPIHAM, GCGBHHKAGEM FMDHHEJLPML, out int IMBDBDFDNLH)
		{
			if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
			{
				/*Error near IL_0007: Invalid branch target*/;
			}
			_ = 2;
			/*Error near IL_001c: Invalid branch target*/;
		}

		private int AKLPEHNIGEI(GCGBHHKAGEM ACCGGGPIHAM, GCGBHHKAGEM FMDHHEJLPML)
		{
			int num = OJMNLPLGJFI(ACCGGGPIHAM, FMDHHEJLPML);
			if (num != 0)
			{
				return num;
			}
			if (HBGLOLBPHID(ACCGGGPIHAM, FMDHHEJLPML, out var IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (ACCGGGPIHAM.FNHGFHMBMMB && !FMDHHEJLPML.FNHGFHMBMMB)
			{
				return -1;
			}
			if (!ACCGGGPIHAM.FNHGFHMBMMB && FMDHHEJLPML.FNHGFHMBMMB)
			{
				return 1;
			}
			if (ONKNGPDEFDK(ACCGGGPIHAM, FMDHHEJLPML, out IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (KJPELJDHAFL(ACCGGGPIHAM, FMDHHEJLPML, out IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (HIDAHCKGAIO(ACCGGGPIHAM, FMDHHEJLPML, out IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (BIFCBMMAPKJ(ACCGGGPIHAM, FMDHHEJLPML, out IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (FMDHHEJLPML.BDCDGEHFBAO - ACCGGGPIHAM.BDCDGEHFBAO != 0)
			{
				if (FMDHHEJLPML.BDCDGEHFBAO - ACCGGGPIHAM.BDCDGEHFBAO <= 0)
				{
					return -1;
				}
				return 1;
			}
			return FMDHHEJLPML.IHCHOJFOAAJ - ACCGGGPIHAM.IHCHOJFOAAJ;
		}

		public ulong PEMAKIDJLGI(int IHCHOJFOAAJ)
		{
			foreach (GCGBHHKAGEM item in BNHABBBPCLF)
			{
				if ((IHCHOJFOAAJ > 0 && item.IHCHOJFOAAJ == IHCHOJFOAAJ) || item.IHCHOJFOAAJ == Singleton<JPNCPBHPNLA>.Instance.AGPMGLLMNCA((uint)IHCHOJFOAAJ))
				{
					return item.FJLPDJOIEAI;
				}
			}
			return 0uL;
		}

		private void OOPDKGCJGJE()
		{
			if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB == null || !Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.JJPFELPADHE)
			{
				return;
			}
			if (NGNFGOOKGDA && KINPHMDNKPF.Count > 0)
			{
				BNHABBBPCLF.Clear();
			}
			foreach (GCGBHHKAGEM item in KINPHMDNKPF)
			{
				MFENDFDOPDM(BNHABBBPCLF, item);
			}
		}

		private void MFENDFDOPDM(List<GCGBHHKAGEM> JPFCMHEDDEJ, GCGBHHKAGEM DMLAAAJAFLL, bool CKMLDMLGOAH = false)
		{
			if (NAAMOKFHOBO.Contains(DMLAAAJAFLL.IHCHOJFOAAJ))
			{
				PEIAFNOBIKC++;
			}
			else
			{
				if (!JMCIPLKBBGP.JNIFOMPDPED.BKOOEELFODE(DMLAAAJAFLL) || !JMCIPLKBBGP.EEEDDKBOKLB(DMLAAAJAFLL))
				{
					return;
				}
				foreach (LNLPANGIKFA item in JMCIPLKBBGP.NCLGCMHLNNA)
				{
					if (item.IHCHOJFOAAJ == DMLAAAJAFLL.IHCHOJFOAAJ && item.FJLPDJOIEAI == DMLAAAJAFLL.FJLPDJOIEAI && IGCNNBMKLBP.DPCKPIFHMEG(item.IGCNNBMKLBP, DMLAAAJAFLL.IGCNNBMKLBP) && !FFLOHJDKPJO.Contains(DMLAAAJAFLL))
					{
						FFLOHJDKPJO.Add(DMLAAAJAFLL);
					}
				}
				DMLAAAJAFLL.FNHGFHMBMMB = false;
				DMLAAAJAFLL.MAKMDPMDNGE = PAMNCMPEDFH.Contains(DMLAAAJAFLL.IHCHOJFOAAJ);
				DMLAAAJAFLL.FELDJKGOPLL = GGNBCBBEBGA.Contains(DMLAAAJAFLL.IHCHOJFOAAJ);
				DMLAAAJAFLL.AAAAADHLGJL = CMJGDIEBBEK.Contains(DMLAAAJAFLL.IHCHOJFOAAJ);
				DMLAAAJAFLL.JLKKIELGBJL = JJEKKNJLJCA.Contains(DMLAAAJAFLL.IHCHOJFOAAJ);
				DMLAAAJAFLL.CINGPBLMFGN = Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is FKMDMJMFIOE fKMDMJMFIOE && fKMDMJMFIOE.GAAIMJEEBDD.Contains((uint)DMLAAAJAFLL.DJMLEGOINFB);
				HNOIJIAPLAD pLIAKPIMEOB = JMCIPLKBBGP.PENPPFHAHML.PLIAKPIMEOB;
				if (JJEKKNJLJCA != null)
				{
					foreach (int item2 in JJEKKNJLJCA)
					{
						HAGAKAADOFL dataById = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(item2, ignoreEmpty: true);
						if (!DACACPLMFBA(item2, pLIAKPIMEOB) && dataById != null && dataById.PMFHNCIIDAG == DMLAAAJAFLL.IHCHOJFOAAJ && !pLIAKPIMEOB.NGDDOMMHHAA)
						{
							DMLAAAJAFLL.MBABEMFEBPN = true;
						}
					}
				}
				NAFDJLFBKBI[] pFOPKNPOBIA = pLIAKPIMEOB.OPHCNFHPCBI.PFOPKNPOBIA;
				for (int i = 0; i < pFOPKNPOBIA.Length; i++)
				{
					NAFDJLFBKBI nAFDJLFBKBI = pFOPKNPOBIA[i];
					if (nAFDJLFBKBI.KPJGNNOMFAE == 1 && pLIAKPIMEOB.NGDDOMMHHAA && nAFDJLFBKBI.GLMHFKJLMDP == DMLAAAJAFLL.IHCHOJFOAAJ)
					{
						DMLAAAJAFLL.DDABKALGGJE = true;
					}
					else if (nAFDJLFBKBI.BPCOPLDPNMF == DMLAAAJAFLL.IHCHOJFOAAJ)
					{
						DMLAAAJAFLL.DDABKALGGJE = true;
					}
				}
				JPFCMHEDDEJ.Add(DMLAAAJAFLL);
			}
		}

		public bool DCLMONGJIFK(int GLMHFKJLMDP, out GCGBHHKAGEM DCAPJGFNDFA)
		{
			foreach (GCGBHHKAGEM item in BNHABBBPCLF)
			{
				if (item.GLMHFKJLMDP == GLMHFKJLMDP || item.DJMLEGOINFB == GLMHFKJLMDP)
				{
					DCAPJGFNDFA = item;
					return true;
				}
			}
			foreach (GCGBHHKAGEM item2 in MOBDOOECLBB)
			{
				if (item2.GLMHFKJLMDP == GLMHFKJLMDP)
				{
					DCAPJGFNDFA = item2;
					return true;
				}
			}
			foreach (GCGBHHKAGEM item3 in HFDPDDEDIIB)
			{
				if (item3.EHBNNDDALNE == GLMHFKJLMDP)
				{
					DCAPJGFNDFA = item3;
					return true;
				}
			}
			DCAPJGFNDFA = null;
			return false;
		}

		private int BJJPJHPPHCJ(GCGBHHKAGEM ACCGGGPIHAM, GCGBHHKAGEM FMDHHEJLPML)
		{
			int num = OJMNLPLGJFI(ACCGGGPIHAM, FMDHHEJLPML);
			if (num != 0)
			{
				return num;
			}
			if (HBGLOLBPHID(ACCGGGPIHAM, FMDHHEJLPML, out var IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (ACCGGGPIHAM.FNHGFHMBMMB && !FMDHHEJLPML.FNHGFHMBMMB)
			{
				return -1;
			}
			if (!ACCGGGPIHAM.FNHGFHMBMMB && FMDHHEJLPML.FNHGFHMBMMB)
			{
				return 1;
			}
			if (ONKNGPDEFDK(ACCGGGPIHAM, FMDHHEJLPML, out IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (KJPELJDHAFL(ACCGGGPIHAM, FMDHHEJLPML, out IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (HIDAHCKGAIO(ACCGGGPIHAM, FMDHHEJLPML, out IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (BIFCBMMAPKJ(ACCGGGPIHAM, FMDHHEJLPML, out IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (FMDHHEJLPML.JJDBINEHHEK - ACCGGGPIHAM.JJDBINEHHEK != 0)
			{
				if (ACCGGGPIHAM.JJDBINEHHEK - FMDHHEJLPML.JJDBINEHHEK <= 0)
				{
					return -1;
				}
				return 1;
			}
			return ACCGGGPIHAM.IHCHOJFOAAJ - FMDHHEJLPML.IHCHOJFOAAJ;
		}

		private void BCAJLHEFIHN()
		{
			LNLPANGIKFA lNLPANGIKFA = JMCIPLKBBGP.MKMIAEBNKFI();
			if (lNLPANGIKFA != null)
			{
				JMCIPLKBBGP.MFAEDABLJDB.FOCMFPDKINA.gameObject.SetActive(value: false);
				JMCIPLKBBGP.MFAEDABLJDB.FIIPFIJCJMG.gameObject.SetActive(value: true);
				JMCIPLKBBGP.MFAEDABLJDB.FIIPFIJCJMG.sprite = APCFNMEIDEM.BFPDFLJOIIE("Avatar", lNLPANGIKFA.FPGEFLMBLHH.KHPNDKKKENF.CLPIBAHMDDP);
				JMCIPLKBBGP.MFAEDABLJDB.ICKGLAGKIGH.gameObject.SetActive(value: true);
				Transform childItem = JMCIPLKBBGP.MFAEDABLJDB.ICKGLAGKIGH.GetComponent<ScrollListChild>().childItem;
				Transform transform = null;
				if (JMCIPLKBBGP.MFAEDABLJDB.ICKGLAGKIGH.childCount == 0)
				{
					transform = UnityEngine.Object.Instantiate(childItem);
					transform.SetParent(JMCIPLKBBGP.MFAEDABLJDB.ICKGLAGKIGH, worldPositionStays: false);
				}
				else
				{
					transform = JMCIPLKBBGP.MFAEDABLJDB.ICKGLAGKIGH.GetChild(0);
				}
				PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(lNLPANGIKFA.IHCHOJFOAAJ);
				if (dataById != null)
				{
					MDMJDHJHNHF dataById2 = LKPKEOCIFAI.GJCANLMIECC.GetDataById(dataById.NNEPIGDNEGL, ignoreEmpty: true);
					if (dataById2 != null)
					{
						BJELBPNBMGF.HFDJAMHIMAA<Image>(transform, "Image_ElementIcon").sprite = APCFNMEIDEM.LOHFDBGMBJO(dataById2.HJANMMINPGN);
					}
				}
			}
			else
			{
				JMCIPLKBBGP.MFAEDABLJDB.FOCMFPDKINA.gameObject.SetActive(value: true);
				JMCIPLKBBGP.MFAEDABLJDB.FIIPFIJCJMG.gameObject.SetActive(value: false);
				JMCIPLKBBGP.MFAEDABLJDB.ICKGLAGKIGH.gameObject.SetActive(value: false);
			}
		}

		public bool MKGFFKFFPMO(int IHCHOJFOAAJ, ulong FJLPDJOIEAI, out GCGBHHKAGEM DCAPJGFNDFA)
		{
			if (BNHABBBPCLF == null)
			{
				DCAPJGFNDFA = null;
				return false;
			}
			foreach (GCGBHHKAGEM item in BNHABBBPCLF)
			{
				if (item.FJLPDJOIEAI == FJLPDJOIEAI && item.IHCHOJFOAAJ == IHCHOJFOAAJ)
				{
					DCAPJGFNDFA = item;
					return true;
				}
			}
			foreach (GCGBHHKAGEM item2 in MOBDOOECLBB)
			{
				if (item2.FJLPDJOIEAI == FJLPDJOIEAI && item2.IHCHOJFOAAJ == IHCHOJFOAAJ)
				{
					DCAPJGFNDFA = item2;
					return true;
				}
			}
			foreach (GCGBHHKAGEM item3 in HFDPDDEDIIB)
			{
				if (item3.FJLPDJOIEAI == FJLPDJOIEAI && item3.IHCHOJFOAAJ == IHCHOJFOAAJ)
				{
					DCAPJGFNDFA = item3;
					return true;
				}
			}
			DCAPJGFNDFA = null;
			return false;
		}

		public void EMHKMJEDOBN()
		{
			foreach (HCMHFFBNNNK item in KAOAOEOAODF)
			{
				item.FPJAMOLLBHO(EPBGDCGFGFC: false);
			}
		}

		public void MHEEICBDOEE()
		{
			if (MHIAGNKKHLG != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(MHIAGNKKHLG);
				MHIAGNKKHLG = null;
			}
			foreach (HCMHFFBNNNK item in KAOAOEOAODF)
			{
				item.MHEEICBDOEE();
			}
			Singleton<MessageSystemEx>.Instance.RemoveListener(101115u, KDDAIFGOBED);
			Singleton<MessageSystemEx>.Instance.RemoveListener(230012u, FFNPOFMKCIC);
			Singleton<MessageSystemEx>.Instance.RemoveListener(230013u, DHAOCKLFCGE);
		}

		private int MBDIOELAGGH(GCGBHHKAGEM ACCGGGPIHAM, GCGBHHKAGEM FMDHHEJLPML)
		{
			int num = OJMNLPLGJFI(ACCGGGPIHAM, FMDHHEJLPML);
			if (num != 0)
			{
				return num;
			}
			if (HBGLOLBPHID(ACCGGGPIHAM, FMDHHEJLPML, out var IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (ACCGGGPIHAM.FNHGFHMBMMB && !FMDHHEJLPML.FNHGFHMBMMB)
			{
				return -1;
			}
			if (!ACCGGGPIHAM.FNHGFHMBMMB && FMDHHEJLPML.FNHGFHMBMMB)
			{
				return 1;
			}
			if (ONKNGPDEFDK(ACCGGGPIHAM, FMDHHEJLPML, out IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (KJPELJDHAFL(ACCGGGPIHAM, FMDHHEJLPML, out IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (HIDAHCKGAIO(ACCGGGPIHAM, FMDHHEJLPML, out IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (BIFCBMMAPKJ(ACCGGGPIHAM, FMDHHEJLPML, out IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (FMDHHEJLPML.JJDBINEHHEK - ACCGGGPIHAM.JJDBINEHHEK != 0)
			{
				if (FMDHHEJLPML.JJDBINEHHEK - ACCGGGPIHAM.JJDBINEHHEK <= 0)
				{
					return -1;
				}
				return 1;
			}
			return FMDHHEJLPML.IHCHOJFOAAJ - ACCGGGPIHAM.IHCHOJFOAAJ;
		}

		private int ILMIJHJKJJH(GCGBHHKAGEM ACCGGGPIHAM, GCGBHHKAGEM FMDHHEJLPML)
		{
			int num = OJMNLPLGJFI(ACCGGGPIHAM, FMDHHEJLPML);
			if (num != 0)
			{
				return num;
			}
			if (HBGLOLBPHID(ACCGGGPIHAM, FMDHHEJLPML, out var IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (ACCGGGPIHAM.FNHGFHMBMMB && !FMDHHEJLPML.FNHGFHMBMMB)
			{
				return -1;
			}
			if (!ACCGGGPIHAM.FNHGFHMBMMB && FMDHHEJLPML.FNHGFHMBMMB)
			{
				return 1;
			}
			if (FMDHHEJLPML.JJDBINEHHEK - ACCGGGPIHAM.JJDBINEHHEK != 0)
			{
				if (ACCGGGPIHAM.JJDBINEHHEK - FMDHHEJLPML.JJDBINEHHEK <= 0)
				{
					return -1;
				}
				return 1;
			}
			return ACCGGGPIHAM.IHCHOJFOAAJ - FMDHHEJLPML.IHCHOJFOAAJ;
		}

		public int AHEGANFEODF()
		{
			return CIOLIJICOPN.Count;
		}

		private int IFJBNLCLNHO(GCGBHHKAGEM ACCGGGPIHAM, GCGBHHKAGEM FMDHHEJLPML)
		{
			int num = OJMNLPLGJFI(ACCGGGPIHAM, FMDHHEJLPML);
			if (num != 0)
			{
				return num;
			}
			if (HBGLOLBPHID(ACCGGGPIHAM, FMDHHEJLPML, out var IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (ACCGGGPIHAM.FNHGFHMBMMB && !FMDHHEJLPML.FNHGFHMBMMB)
			{
				return -1;
			}
			if (!ACCGGGPIHAM.FNHGFHMBMMB && FMDHHEJLPML.FNHGFHMBMMB)
			{
				return 1;
			}
			if (FMDHHEJLPML.JJDBINEHHEK - ACCGGGPIHAM.JJDBINEHHEK != 0)
			{
				if (FMDHHEJLPML.JJDBINEHHEK - ACCGGGPIHAM.JJDBINEHHEK <= 0)
				{
					return -1;
				}
				return 1;
			}
			return FMDHHEJLPML.IHCHOJFOAAJ - ACCGGGPIHAM.IHCHOJFOAAJ;
		}

		public void OOBMAFNFHCM(bool NGGAGLCLPCC = false)
		{
			PEIAFNOBIKC = 0;
			FJPPEJEFJEG();
			OOPDKGCJGJE();
			CIOLIJICOPN.Clear();
			foreach (GCGBHHKAGEM item in BNHABBBPCLF)
			{
				if (item != null)
				{
					MFENDFDOPDM(CIOLIJICOPN, item);
				}
			}
			foreach (GCGBHHKAGEM item2 in MOBDOOECLBB)
			{
				foreach (LNLPANGIKFA item3 in JMCIPLKBBGP.NCLGCMHLNNA)
				{
					if (item3.IHCHOJFOAAJ == item2.IHCHOJFOAAJ && item3.FJLPDJOIEAI == item2.FJLPDJOIEAI && IGCNNBMKLBP.DPCKPIFHMEG(item3.IGCNNBMKLBP, item2.IGCNNBMKLBP) && !FFLOHJDKPJO.Contains(item2))
					{
						FFLOHJDKPJO.Add(item2);
					}
				}
				foreach (NAFDJLFBKBI item4 in JMCIPLKBBGP.PENPPFHAHML.GGOAFPJADHM?.HOPMHFPOABC)
				{
					if (item4.KPJGNNOMFAE == 1 && JMCIPLKBBGP.PENPPFHAHML.PLIAKPIMEOB.NGDDOMMHHAA && item4.GLMHFKJLMDP == item2.IHCHOJFOAAJ)
					{
						item2.DDABKALGGJE = true;
					}
					else if (item4.BPCOPLDPNMF == item2.IHCHOJFOAAJ)
					{
						item2.DDABKALGGJE = true;
					}
				}
			}
			foreach (GCGBHHKAGEM item5 in FFLOHJDKPJO)
			{
				item5.FNHGFHMBMMB = true;
			}
			foreach (GCGBHHKAGEM item6 in CIOLIJICOPN)
			{
				PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(item6.DJMLEGOINFB);
				foreach (GCGBHHKAGEM item7 in FFLOHJDKPJO)
				{
					PCODPEIDJAH dataById2 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(item7.DJMLEGOINFB);
					if (dataById2 != null && dataById != null && dataById.CIABAKDFDMN == dataById2.CIABAKDFDMN && item6.GLMHFKJLMDP != item7.GLMHFKJLMDP)
					{
						item6.OHCCLHJDJLH = true;
						break;
					}
					item6.OHCCLHJDJLH = false;
				}
				item6.FFNADAHOBMJ = false;
				if (item6.JLKKIELGBJL && !item6.FNHGFHMBMMB)
				{
					item6.JLKKIELGBJL = false;
					item6.FFNADAHOBMJ = true;
				}
				else if (item6.FNHGFHMBMMB)
				{
					FNFBNOHEJAI gGOAFPJADHM = JMCIPLKBBGP.PENPPFHAHML.GGOAFPJADHM;
					if (gGOAFPJADHM != null && gGOAFPJADHM.PGMALFNFHLL?.Values.Contains(item6.DJMLEGOINFB) == true)
					{
						item6.JLKKIELGBJL = true;
					}
				}
			}
			List<GCGBHHKAGEM> list = new List<GCGBHHKAGEM>();
			foreach (GCGBHHKAGEM item8 in CIOLIJICOPN)
			{
				if (item8 != null)
				{
					list.Add(item8);
				}
			}
			CIOLIJICOPN = list;
			if (DDEIKODOIEO == -1)
			{
				CIOLIJICOPN.Sort(OLEBHCLNFGB);
			}
			else if (DDEIKODOIEO == 0 && OFLGPAKGKCC)
			{
				CIOLIJICOPN.Sort(BJJPJHPPHCJ);
			}
			else if (DDEIKODOIEO == 0 && !OFLGPAKGKCC)
			{
				CIOLIJICOPN.Sort(MBDIOELAGGH);
			}
			else if (DDEIKODOIEO == 1 && OFLGPAKGKCC)
			{
				CIOLIJICOPN.Sort(OAGGLLPHFBC);
			}
			else if (DDEIKODOIEO == 1 && !OFLGPAKGKCC)
			{
				CIOLIJICOPN.Sort(IIGLAMFGCPF);
			}
			else if (DDEIKODOIEO == 2 && OFLGPAKGKCC)
			{
				CIOLIJICOPN.Sort(EHOGJELGCEO);
			}
			else if (DDEIKODOIEO == 2 && !OFLGPAKGKCC)
			{
				CIOLIJICOPN.Sort(AKLPEHNIGEI);
			}
			else if (DDEIKODOIEO == 3 && OFLGPAKGKCC)
			{
				CIOLIJICOPN.Sort(FCCPFLKLIOO);
			}
			else if (DDEIKODOIEO == 3 && !OFLGPAKGKCC)
			{
				CIOLIJICOPN.Sort(DCEAJBPEFEK);
			}
			if (JMCIPLKBBGP.MFAEDABLJDB.IONJDJPDNKG != null)
			{
				JMCIPLKBBGP.MFAEDABLJDB.IONJDJPDNKG.gameObject.SetActive(CIOLIJICOPN.Count == 0);
			}
			JMCIPLKBBGP.MFAEDABLJDB.AIHNOHMJAKL.NDHGHLJMJKB = CIOLIJICOPN.Count;
			JMCIPLKBBGP.MFAEDABLJDB.AIHNOHMJAKL.OOBMAFNFHCM();
			if (JMCIPLKBBGP != null)
			{
				JMCIPLKBBGP.LGNDDDBNLPA(CIOLIJICOPN.Count == 0);
			}
			if (NGGAGLCLPCC)
			{
				JMCIPLKBBGP.MFAEDABLJDB.AIHNOHMJAKL.ABIEAFHLELM = 1f;
			}
			if (JMCIPLKBBGP.MFAEDABLJDB.IONJDJPDNKG != null)
			{
				BCAJLHEFIHN();
			}
			JMCIPLKBBGP?.CFNBLMKEFEM(OGLKPEKPCIA: false);
		}
	}

	public class GECMKPDIOKH
	{
		private readonly KCNALCBOMGF JMCIPLKBBGP;

		public static GunListFilter JNIFOMPDPED;

		public static RobotListFilter NEDDHHABJAC;

		[CompilerGenerated]
		private bool CNCFKJCPDEH__BackingField;

		private bool AKDIDPPDDEE;

		private GameObject PLKHINJLHLK;

		public bool KMALLDEACOG
		{
			[CompilerGenerated]
			get
			{
				return CNCFKJCPDEH__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				CNCFKJCPDEH__BackingField = value;
			}
		}

		public bool GAMFGHFABON
		{
			get
			{
				return AKDIDPPDDEE;
			}
			set
			{
				if (AKDIDPPDDEE != value)
				{
					AKDIDPPDDEE = value;
					if (JMCIPLKBBGP.FCOAIIHFEFJ == DMMKAGLKBOI.Assist)
					{
						JMCIPLKBBGP.HCLGHIJEOGA.OOBMAFNFHCM(NGGAGLCLPCC: true);
					}
					else
					{
						JMCIPLKBBGP.DGAFFKNNKAC.OOBMAFNFHCM(NGGAGLCLPCC: true);
					}
				}
			}
		}

		public void LLMKGGDKKBJ(List<Text> BBINMNFNICE)
		{
			if (JNIFOMPDPED != null)
			{
				JNIFOMPDPED.DBKBJOIINNL(BBINMNFNICE);
			}
		}

		public void BDGGMGDECDB(bool IMBDBDFDNLH)
		{
			KMALLDEACOG = IMBDBDFDNLH;
			if (KMALLDEACOG)
			{
				Singleton<KMGAMKPNMOB>.Instance.DOPNCIPADBF = KMGAMKPNMOB.PLIILEOILEA.OnAutoOff;
			}
			JMCIPLKBBGP.DGAFFKNNKAC.OOBMAFNFHCM(NGGAGLCLPCC: true);
		}

		public bool BKOOEELFODE(NFIPBFEBNPG DMLAAAJAFLL)
		{
			if (LGKFHGHCFMG(DMLAAAJAFLL.OHOBGIGFMNL.NLICOIEBJDC))
			{
				return BKMFAPEMFOM(DMLAAAJAFLL.OHOBGIGFMNL.LLHOLOLDGHL);
			}
			return false;
		}

		private void ILGKELGPLLO(GameObject BPNAMLNEDMJ)
		{
			Canvas component = BPNAMLNEDMJ.GetComponent<Canvas>();
			if (!(component != null))
			{
				return;
			}
			component.overrideSorting = true;
			if (JMCIPLKBBGP != null && JMCIPLKBBGP.MLLNNPOCEDM != null)
			{
				Canvas component2 = JMCIPLKBBGP.MLLNNPOCEDM.GetComponent<Canvas>();
				if (component2 != null)
				{
					component.sortingOrder = component2.sortingOrder + 10;
				}
			}
			else
			{
				component.sortingOrder = 999;
			}
		}

		[CompilerGenerated]
		private void DNEADBFAKNP()
		{
			/*Error: Metadata token must be either a methoddef, memberref or methodspec*/;
		}

		public bool LJMBKJNIJEG(int LMAJOIJDLBO)
		{
			return GunListFilter.LJMBKJNIJEG(LMAJOIJDLBO);
		}

		public bool MIPAJENHFMA()
		{
			return RobotListFilter.DPLHANJFICF;
		}

		private void NGCHNJHBBMN()
		{
			if (JMCIPLKBBGP.FCOAIIHFEFJ == DMMKAGLKBOI.Gun || JMCIPLKBBGP.FCOAIIHFEFJ == DMMKAGLKBOI.Assist)
			{
				if (JNIFOMPDPED == null)
				{
					GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.EDLCGCOJHEO("UICommonFramework/ComChrScreenDialogV2.prefab");
					GameObject gameObject2 = GameObject.Find("EmbattlePanelV2(Clone)");
					Transform transform = null;
					transform = ((!(gameObject2 == null)) ? gameObject2.transform : GameObject.Find("BattleUI").transform);
					gameObject.transform.SetParent(transform, worldPositionStays: false);
					bool pDNLPMPHINF = DCMHPJIHOIE != 0;
					ILGKELGPLLO(gameObject);
					JNIFOMPDPED = GunListFilter.GMBACJEEACH(gameObject, () =>
					{
						/*Error: Metadata token must be either a methoddef, memberref or methodspec*/;
					}, pDNLPMPHINF);
				}
				else
				{
					JNIFOMPDPED.gameObject.SetActive(!JNIFOMPDPED.gameObject.activeSelf);
				}
			}
			else if (JMCIPLKBBGP.FCOAIIHFEFJ == DMMKAGLKBOI.Robot)
			{
				if (NEDDHHABJAC == null)
				{
					GameObject gameObject3 = Singleton<JIHMNDGPNMF>.Instance.EDLCGCOJHEO("UICommonFramework/ComChrScreenDialogV2.prefab");
					GameObject gameObject4 = GameObject.Find("EmbattlePanelV2(Clone)");
					Transform transform2 = null;
					transform2 = ((!(gameObject4 == null)) ? gameObject4.transform : GameObject.Find("BattleUI").transform);
					gameObject3.transform.SetParent(transform2, worldPositionStays: false);
					ILGKELGPLLO(gameObject3);
					bool pDNLPMPHINF2 = DCMHPJIHOIE != 0;
					NEDDHHABJAC = RobotListFilter.GMBACJEEACH(gameObject3, () =>
					{
						DCMHPJIHOIE = 0;
						JMCIPLKBBGP.GCIIHOAGMHH.OOBMAFNFHCM(NGGAGLCLPCC: true);
						if (JMCIPLKBBGP != null)
						{
							JMCIPLKBBGP.NFDJLJHLBME();
						}
					}, pDNLPMPHINF2);
				}
				else
				{
					NEDDHHABJAC.gameObject.SetActive(!NEDDHHABJAC.gameObject.activeSelf);
				}
			}
			Singleton<BOKKNKBDPAP>.Instance.FPNPPHIPMGF(JLDANEKNAAH: false);
		}

		public void HLODNINHPGF(int IMBDBDFDNLH, bool JNFINIOCLBP)
		{
			if (JNIFOMPDPED == null)
			{
				GameObject gameObject = Singleton<JIHMNDGPNMF>.Instance.EDLCGCOJHEO("UICommonFramework/ComChrScreenDialogV2.prefab");
				Transform transform = GameObject.Find("BattleUI")?.transform;
				if (transform == null)
				{
					transform = GameObject.Find("EmbattlePanel(Clone)").transform;
				}
				gameObject.transform.SetParent(transform, worldPositionStays: false);
				JNIFOMPDPED = GunListFilter.GMBACJEEACH(gameObject, () =>
				{
					JMCIPLKBBGP.DGAFFKNNKAC.OOBMAFNFHCM(NGGAGLCLPCC: true);
				});
				JNIFOMPDPED.gameObject.SetActive(value: false);
				bool pDNLPMPHINF = DCMHPJIHOIE != 0;
				ILGKELGPLLO(gameObject);
				JNIFOMPDPED = GunListFilter.GMBACJEEACH(gameObject, () =>
				{
					/*Error: Metadata token must be either a methoddef, memberref or methodspec*/;
				}, pDNLPMPHINF);
			}
			JNIFOMPDPED.GLMIFBAMJDB(IMBDBDFDNLH, JNFINIOCLBP);
		}

		public bool DBLJBCCAKIG(int FEEFMPNHIOM)
		{
			return GunListFilter.DBLJBCCAKIG(FEEFMPNHIOM);
		}

		public void OCGBNEPLMLC(DMMKAGLKBOI BLPILBDINLM = DMMKAGLKBOI.Gun)
		{
			switch (BLPILBDINLM)
			{
			case DMMKAGLKBOI.Gun:
				GunListFilter.OCGBNEPLMLC();
				if (JNIFOMPDPED != null)
				{
					JNIFOMPDPED.APGNPNOHENC();
				}
				break;
			case DMMKAGLKBOI.Robot:
				RobotListFilter.OCGBNEPLMLC();
				if (NEDDHHABJAC != null)
				{
					NEDDHHABJAC.APGNPNOHENC();
				}
				break;
			case DMMKAGLKBOI.Assist:
				GunListFilter.OCGBNEPLMLC();
				if (JNIFOMPDPED != null)
				{
					JNIFOMPDPED.APGNPNOHENC();
				}
				break;
			}
		}

		[CompilerGenerated]
		private void EECJKIPFAFH()
		{
			DCMHPJIHOIE = 0;
			JMCIPLKBBGP.GCIIHOAGMHH.OOBMAFNFHCM(NGGAGLCLPCC: true);
			if (JMCIPLKBBGP != null)
			{
				JMCIPLKBBGP.NFDJLJHLBME();
			}
		}

		public bool BKMFAPEMFOM(int BCAEBFPBBCN)
		{
			return RobotListFilter.PHHLEFBDJLL(BCAEBFPBBCN);
		}

		[CompilerGenerated]
		private void HNMIEDNCGEO()
		{
			/*Error: Metadata token must be either a methoddef, memberref or methodspec*/;
		}

		public bool IFHMDELIDJO()
		{
			return GunListFilter.DPLHANJFICF;
		}

		private void HOJBKKKFHGG()
		{
			BDGGMGDECDB(!KMALLDEACOG);
		}

		public bool BKOOEELFODE(GCGBHHKAGEM DMLAAAJAFLL)
		{
			if (IKFELELHHEO(DMLAAAJAFLL.OHOBGIGFMNL.NLICOIEBJDC) && PHHLEFBDJLL(DMLAAAJAFLL.OHOBGIGFMNL.LLHOLOLDGHL) && DBLJBCCAKIG((int)(DMLAAAJAFLL.OHOBGIGFMNL.BGNGHDPGLFL + 1)) && LJMBKJNIJEG(DMLAAAJAFLL.EGPCDADEGAM.JKBFIAPPDKF.GCKKBKIHPHM))
			{
				if (KMALLDEACOG)
				{
					return DMLAAAJAFLL.FJLPDJOIEAI != 0;
				}
				return true;
			}
			return false;
		}

		public bool LGKFHGHCFMG(int BBFPFCJEJKG)
		{
			return RobotListFilter.IKFELELHHEO(BBFPFCJEJKG);
		}

		[CompilerGenerated]
		private void EDCKDKMEBJG()
		{
			JMCIPLKBBGP.DGAFFKNNKAC.OOBMAFNFHCM(NGGAGLCLPCC: true);
		}

		public void FNLCOAINOCA(List<Text> BBINMNFNICE)
		{
			NEDDHHABJAC.DBKBJOIINNL(BBINMNFNICE);
		}

		public GECMKPDIOKH(KCNALCBOMGF DOOKDDOEPED)
		{
			JMCIPLKBBGP = DOOKDDOEPED;
			DOOKDDOEPED.MFAEDABLJDB.KFNECCDOIIK.onClick.AddListener(NGCHNJHBBMN);
		}

		public bool IKFELELHHEO(int NLICOIEBJDC)
		{
			return GunListFilter.IKFELELHHEO(NLICOIEBJDC);
		}

		public bool PHHLEFBDJLL(int LLHOLOLDGHL)
		{
			return GunListFilter.PHHLEFBDJLL(LLHOLOLDGHL);
		}

		public void MHEEICBDOEE()
		{
			if (JNIFOMPDPED != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(JNIFOMPDPED.gameObject);
				JNIFOMPDPED = null;
			}
		}
	}

	public class HCMHFFBNNNK
	{
		[CompilerGenerated]
		private sealed class BCMPIPFNFOB
		{
			public HCMHFFBNNNK _003C_003E4__this;

			public Vector3 mousePos;

			public BCMPIPFNFOB()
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

			internal void MPIKPDMFCFN(int ret)
			{
				CEAEFDODDFO cEAEFDODDFO = Singleton<PDAFHONNGIH>.Instance.LBPHPCGLMPA(_003C_003E4__this.PCCOADKMDPB.FJLPDJOIEAI, (uint)_003C_003E4__this.PCCOADKMDPB.IHCHOJFOAAJ, _003C_003E4__this.PCCOADKMDPB.BOFNDDFNGMD);
				if (cEAEFDODDFO != null)
				{
					_003C_003E4__this.PCCOADKMDPB.GGPDLNPIDDF.PKBKGFGNFBL(cEAEFDODDFO);
					if (_003C_003E4__this.PCCOADKMDPB.GGPDLNPIDDF.GOOJKACKHMK?.HGMCBKNLAEM != null)
					{
						_003C_003E4__this.PCCOADKMDPB.EGPCDADEGAM = _003C_003E4__this.PCCOADKMDPB.GGPDLNPIDDF.GOOJKACKHMK.HGMCBKNLAEM;
					}
					if (_003C_003E4__this.PCCOADKMDPB.GGPDLNPIDDF?.GOOJKACKHMK != null)
					{
						_003C_003E4__this.PCCOADKMDPB.GGPDLNPIDDF.GOOJKACKHMK.KOPEKKOAHAD = _003C_003E4__this.PCCOADKMDPB.IHCHOJFOAAJ;
					}
					_003C_003E4__this.ELMDOAJLKMH = _003C_003E4__this.JHLPAPKEKJK.HBAEEHBHGPA(_003C_003E4__this.PCCOADKMDPB, mousePos);
				}
				else
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(211005u, null);
				}
			}
		}

		public static ECELNMCINFH PGDLMKBBNJK = ECELNMCINFH.FightingCapacity;

		private readonly HABCBCNJMKH JHLPAPKEKJK;

		private GCGBHHKAGEM PCCOADKMDPB;

		private HCICDJBBHHP.KIKEHDNOIMJ NLCEOGLCJCH;

		private bool HJEMLJEODFO = true;

		private bool ELMDOAJLKMH;

		public readonly GameObject EANLGNOHIBE;

		private readonly Image APLDGLOIGAM;

		private readonly Transform JAGCEDCOPEA;

		private readonly Button CAAHHOLMCNP;

		private readonly Text MPIDDBOICMA;

		private Image OABJECGEHNF;

		private Image PGPAHPODFBG;

		private RectTransform EOMIAAGBBKH;

		private readonly Image KEBLDNEDFAK;

		private Text NOLCJHJFEJC;

		private Transform GIJFIOGGJPB;

		private Transform MCELNMAFCMM;

		private Transform BIOAEFCDNDH;

		private Transform KOCDJAMIGKF;

		private UIGray OICCFEABFEG;

		private Transform EDODHDOANPL;

		private Text BPEHDKAABJG;

		private Transform FPDKOGNFAPC;

		private Image PPBAIKNINKA;

		private GameObject ANPHBEPEKCJ;

		private Transform JLPACJAMMLK;

		private Transform MKJKFKDJNEC;

		private Transform HAFMJHEIHJK;

		private Text EJCCFKHMCKG;

		private Transform FAOMDOPNJBJ;

		private ScrollListChild HNHNKMGCNLH;

		private Transform GPODBHLHPDP;

		private Transform PFMEEEDHHNB;

		private static readonly Color IOPPGIGLGKF = new Color(26f / 255f, 44f / 255f, 0.2f, 1f);

		private Tweener DDOLOMFLHAP;

		private bool PJGMENFADKL;

		private bool MANOHAJIEKE;

		public int KCIPGHLBBGI
		{
			get
			{
				if (PCCOADKMDPB == null)
				{
					return 0;
				}
				return PCCOADKMDPB.IHCHOJFOAAJ;
			}
		}

		public GCGBHHKAGEM DMLAAAJAFLL => PCCOADKMDPB;

		public bool OHHBNIIGJJE()
		{
			BONEDDNPILJ(null, default);
			return ELMDOAJLKMH;
		}

		public HCMHFFBNNNK(Transform IIHMKDNGOAA, HABCBCNJMKH OCJGCICHDJA)
		{
			EANLGNOHIBE = IIHMKDNGOAA.gameObject;
			JHLPAPKEKJK = OCJGCICHDJA;
			LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
			APLDGLOIGAM = component.GMBACJEEACH<Image>("mImg_Icon");
			MPIDDBOICMA = component.GMBACJEEACH<Text>("mText_Level");
			EOMIAAGBBKH = component.GMBACJEEACH<RectTransform>("mTrans_HpBar");
			KEBLDNEDFAK = component.GMBACJEEACH<Image>("mImg_Hp");
			JAGCEDCOPEA = component.GMBACJEEACH<Transform>("mTrans_DormFeel");
			CAAHHOLMCNP = IIHMKDNGOAA.GetComponent<Button>();
			PGPAHPODFBG = component.GMBACJEEACH<Image>("mImg_Rank");
			ScrollListChild scrollListChild = component.GMBACJEEACH<ScrollListChild>("mTrans_Element");
			scrollListChild.KJKHOEOBEPE(JLDANEKNAAH: true);
			GameObject gameObject = UnityEngine.Object.Instantiate(scrollListChild.childItem.gameObject);
			LuaBindingNew component2 = gameObject.GetComponent<LuaBindingNew>();
			gameObject.transform.SetParent(scrollListChild.transform, worldPositionStays: false);
			OABJECGEHNF = component2.GMBACJEEACH<Image>("mImage_Element");
			NOLCJHJFEJC = component.GMBACJEEACH<Text>("mText_Name");
			NOLCJHJFEJC.gameObject.SetActive(value: false);
			FPDKOGNFAPC = component.GMBACJEEACH<RectTransform>("mTrans_Duty");
			FPDKOGNFAPC.gameObject.SetActive(value: false);
			ANPHBEPEKCJ = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("UICommonFramework/ComDutyItemV2.prefab", MOAEJIFDJCF: false);
			GameObject gameObject2 = UnityEngine.Object.Instantiate(ANPHBEPEKCJ, FPDKOGNFAPC, worldPositionStays: false);
			if (gameObject2 != null)
			{
				LuaBindingNew component3 = gameObject2.GetComponent<LuaBindingNew>();
				PPBAIKNINKA = component3.GMBACJEEACH<Image>("mImg_DutyIcon");
			}
			MCELNMAFCMM = component.GMBACJEEACH<RectTransform>("mTrans_ChrDie");
			KOCDJAMIGKF = component.GMBACJEEACH<RectTransform>("mTrans_Complete");
			OICCFEABFEG = component.GMBACJEEACH<UIGray>("mImgSelectIcon");
			EDODHDOANPL = component.GMBACJEEACH<RectTransform>("mTrans_GrpSameTip");
			BIOAEFCDNDH = component.GMBACJEEACH<Transform>("mTrans_GrpSelNow");
			BPEHDKAABJG = component.GMBACJEEACH<Text>("mText_GrpSameTip");
			JLPACJAMMLK = component.GMBACJEEACH<Transform>("m_TransUnite");
			MKJKFKDJNEC = component.GMBACJEEACH<Transform>("mTrans_ControlFightPower");
			EJCCFKHMCKG = component.GMBACJEEACH<Text>("mText_ControlFightPower");
			HAFMJHEIHJK = component.GMBACJEEACH<Transform>("mTrans_TextLv");
			FAOMDOPNJBJ = component.GMBACJEEACH<Transform>("mTrans_DormIcon");
			HNHNKMGCNLH = component.GMBACJEEACH<ScrollListChild>("mScrollListChild_Stage");
			GPODBHLHPDP = component.GMBACJEEACH<Transform>("mTrans_Recommend");
			PFMEEEDHHNB = component.GMBACJEEACH<Transform>("mTrans_ImgDormFeel");
			if (PFMEEEDHHNB != null)
			{
				PFMEEEDHHNB.GetComponent<Image>().NOKAKOLECDM(APCFNMEIDEM.OBCOFMDHLHD("Icon_Guild_Chr_BuffUp"));
			}
			ScrollRectDragHelper scrollRectDragHelper = ScrollRectDragHelper.GMBACJEEACH(IIHMKDNGOAA.gameObject);
			scrollRectDragHelper.onBeginDrag = BONEDDNPILJ;
			scrollRectDragHelper.onDrag = OnDrag;
			scrollRectDragHelper.onEndDrag = DIHJNMIPNJM;
			scrollRectDragHelper.onCancelDrag = CJFFHFJDNJJ;
			scrollRectDragHelper.onClick = LFOBCGNGCPB;
			Singleton<MessageSystemEx>.Instance.AddListener(101128u, GGACPDFOAPE);
			if (NCLIFGJMABN.HMPIAHGAOHN())
			{
				CAAHHOLMCNP.onClick.RemoveAllListeners();
				CAAHHOLMCNP.onClick.AddListener(() =>
				{
					LFOBCGNGCPB(CAAHHOLMCNP.gameObject);
				});
			}
		}

		[CompilerGenerated]
		private float AMCPKKMABKG()
		{
			return EJCCFKHMCKG.color.a;
		}

		[CompilerGenerated]
		private void OCEHIGOBGAP()
		{
			if (MANOHAJIEKE)
			{
				PJGMENFADKL = !PJGMENFADKL;
				KDLFDHGBABC();
			}
			MCMEDCOEBCK();
		}

		private void DIHJNMIPNJM(PointerEventData DMLAAAJAFLL, Vector3 GPAMMKPMLML)
		{
			if (ELMDOAJLKMH)
			{
				JHLPAPKEKJK.EOGHFFGOFGL(PCCOADKMDPB, GPAMMKPMLML);
				ELMDOAJLKMH = false;
			}
		}

		public void MHEEICBDOEE()
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(ANPHBEPEKCJ);
			if (DDOLOMFLHAP != null)
			{
				DDOLOMFLHAP.Kill();
				DDOLOMFLHAP = null;
			}
			if (OICCFEABFEG != null)
			{
				OICCFEABFEG.HANLDOKMLNO(JEIOONPKLPN: false);
			}
		}

		private void KDLFDHGBABC()
		{
			uint num = 0u;
			if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is PDGJKNFBLCF pDGJKNFBLCF)
			{
				MKKFBLBNOOI dataById = LKPKEOCIFAI.MGNLJAPJEDH.GetDataById(pDGJKNFBLCF.KAHENOIHBPM);
				if (dataById != null)
				{
					num = dataById.BHAJPJNBPGD;
				}
			}
			int num2 = DMLAAAJAFLL.MNNNIHOLCKC;
			if (PJGMENFADKL)
			{
				num2 = (int)Mathf.Max(0f, num2 - num);
			}
			EJCCFKHMCKG.text = num2.ToString();
			if (num2 == 0)
			{
				EJCCFKHMCKG.color = Color.red;
			}
			else
			{
				EJCCFKHMCKG.color = IOPPGIGLGKF;
			}
		}

		public void FPJAMOLLBHO(bool EPBGDCGFGFC)
		{
			BIOAEFCDNDH.gameObject.SetActive(EPBGDCGFGFC);
		}

		private void OnDrag(PointerEventData DMLAAAJAFLL, Vector3 GPAMMKPMLML)
		{
			if (ELMDOAJLKMH)
			{
				JHLPAPKEKJK.HJLOFIINCIN(PCCOADKMDPB, GPAMMKPMLML);
			}
		}

		private void GMIDEHAKBDJ()
		{
			if (DMLAAAJAFLL.COMJEEKEAMM == 0)
			{
				EJCCFKHMCKG.color = Color.red;
			}
			else
			{
				EJCCFKHMCKG.color = (DMLAAAJAFLL.CINGPBLMFGN ? Color.green : Color.white);
			}
			EJCCFKHMCKG.text = DMLAAAJAFLL.COMJEEKEAMM + "/" + DMLAAAJAFLL.IHGKKLDEJEC;
		}

		private void BONEDDNPILJ(PointerEventData DMLAAAJAFLL, Vector3 GPAMMKPMLML)
		{
			BCMPIPFNFOB CS_0024_003C_003E8__locals17 = new BCMPIPFNFOB();
			CS_0024_003C_003E8__locals17._003C_003E4__this = this;
			CS_0024_003C_003E8__locals17.mousePos = GPAMMKPMLML;
			if (DMLAAAJAFLL.pointerId < -1 || ELMDOAJLKMH)
			{
				return;
			}
			ELMDOAJLKMH = false;
			if (!HJEMLJEODFO || PCCOADKMDPB == null)
			{
				return;
			}
			if (PCCOADKMDPB.DFEOLOMNKLF <= 0 && !PCCOADKMDPB.DDABKALGGJE)
			{
				PDOCNHDPILG.DLPJCGHFIBL(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(3300038L).NHIJNFCHPLL));
			}
			else if (PCCOADKMDPB.MNNNIHOLCKC == 0 && PCCOADKMDPB.AKNFJHCHJON == IPJEBGDPLAL.InfiniteStage)
			{
				PDOCNHDPILG.DLPJCGHFIBL(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(82040L).NHIJNFCHPLL));
			}
			else if (PCCOADKMDPB.FJLPDJOIEAI != 0 && !PCCOADKMDPB.DDABKALGGJE)
			{
				int iHGGHEGNJIJ = (int)((NLCEOGLCJCH <= HCICDJBBHHP.KIKEHDNOIMJ.Guild) ? NLCEOGLCJCH : HCICDJBBHHP.KIKEHDNOIMJ.None);
				Singleton<PDAFHONNGIH>.Instance.FANABCAICIM(PCCOADKMDPB.FJLPDJOIEAI, iHGGHEGNJIJ, (int ret) =>
				{
					CEAEFDODDFO cEAEFDODDFO = Singleton<PDAFHONNGIH>.Instance.LBPHPCGLMPA(CS_0024_003C_003E8__locals17._003C_003E4__this.PCCOADKMDPB.FJLPDJOIEAI, (uint)CS_0024_003C_003E8__locals17._003C_003E4__this.PCCOADKMDPB.IHCHOJFOAAJ, CS_0024_003C_003E8__locals17._003C_003E4__this.PCCOADKMDPB.BOFNDDFNGMD);
					if (cEAEFDODDFO != null)
					{
						CS_0024_003C_003E8__locals17._003C_003E4__this.PCCOADKMDPB.GGPDLNPIDDF.PKBKGFGNFBL(cEAEFDODDFO);
						if (CS_0024_003C_003E8__locals17._003C_003E4__this.PCCOADKMDPB.GGPDLNPIDDF.GOOJKACKHMK?.HGMCBKNLAEM != null)
						{
							CS_0024_003C_003E8__locals17._003C_003E4__this.PCCOADKMDPB.EGPCDADEGAM = CS_0024_003C_003E8__locals17._003C_003E4__this.PCCOADKMDPB.GGPDLNPIDDF.GOOJKACKHMK.HGMCBKNLAEM;
						}
						if (CS_0024_003C_003E8__locals17._003C_003E4__this.PCCOADKMDPB.GGPDLNPIDDF?.GOOJKACKHMK != null)
						{
							CS_0024_003C_003E8__locals17._003C_003E4__this.PCCOADKMDPB.GGPDLNPIDDF.GOOJKACKHMK.KOPEKKOAHAD = CS_0024_003C_003E8__locals17._003C_003E4__this.PCCOADKMDPB.IHCHOJFOAAJ;
						}
						CS_0024_003C_003E8__locals17._003C_003E4__this.ELMDOAJLKMH = CS_0024_003C_003E8__locals17._003C_003E4__this.JHLPAPKEKJK.HBAEEHBHGPA(CS_0024_003C_003E8__locals17._003C_003E4__this.PCCOADKMDPB, CS_0024_003C_003E8__locals17.mousePos);
					}
					else
					{
						Singleton<MessageSystemEx>.Instance.SendMessage(211005u, null);
					}
				});
			}
			else
			{
				ELMDOAJLKMH = JHLPAPKEKJK.HBAEEHBHGPA(PCCOADKMDPB, CS_0024_003C_003E8__locals17.mousePos);
			}
		}

		[CompilerGenerated]
		private void FABPBMEKIGN()
		{
			LFOBCGNGCPB(CAAHHOLMCNP.gameObject);
		}

		public void OCJHPGDFPFE(bool IMBDBDFDNLH)
		{
			CAAHHOLMCNP.interactable = !IMBDBDFDNLH;
		}

		public void OCHEEHEMFOP(bool IMBDBDFDNLH)
		{
			if (!IMBDBDFDNLH && ELMDOAJLKMH)
			{
				JHLPAPKEKJK.AIJNCAPLLCJ(PCCOADKMDPB);
				ELMDOAJLKMH = false;
			}
			HJEMLJEODFO = IMBDBDFDNLH;
		}

		private void MCMEDCOEBCK()
		{
			if (DDOLOMFLHAP != null)
			{
				DDOLOMFLHAP.Kill();
				DDOLOMFLHAP = null;
			}
			MANOHAJIEKE = !MANOHAJIEKE;
			DDOLOMFLHAP = DOTween.To(() => EJCCFKHMCKG.color.a, (float MDLJCPCEJCM) =>
			{
				Color color = EJCCFKHMCKG.color;
				color.a = MDLJCPCEJCM;
				EJCCFKHMCKG.color = color;
			}, (!MANOHAJIEKE) ? 1 : 0, 1f).SetEase(Ease.InCubic).OnComplete(() =>
			{
				if (MANOHAJIEKE)
				{
					PJGMENFADKL = !PJGMENFADKL;
					KDLFDHGBABC();
				}
				MCMEDCOEBCK();
			});
		}

		[CompilerGenerated]
		private void PGFLCGIMFCL(float MDLJCPCEJCM)
		{
			Color color = EJCCFKHMCKG.color;
			color.a = MDLJCPCEJCM;
			EJCCFKHMCKG.color = color;
		}

		[CompilerGenerated]
		private void AOGCIGBPBGC(int FBALCCPOKGO)
		{
			CEAEFDODDFO cEAEFDODDFO = Singleton<PDAFHONNGIH>.Instance.LBPHPCGLMPA(PCCOADKMDPB.FJLPDJOIEAI, (uint)PCCOADKMDPB.IHCHOJFOAAJ, PCCOADKMDPB.BOFNDDFNGMD);
			if (cEAEFDODDFO != null)
			{
				PCCOADKMDPB.GGPDLNPIDDF?.PKBKGFGNFBL(cEAEFDODDFO);
				if (PCCOADKMDPB.GGPDLNPIDDF?.GOOJKACKHMK != null)
				{
					PCCOADKMDPB.GGPDLNPIDDF.GOOJKACKHMK.KOPEKKOAHAD = PCCOADKMDPB.IHCHOJFOAAJ;
				}
				JHLPAPKEKJK.ACKHELIEMDB(PCCOADKMDPB, PCCOADKMDPB.DFEOLOMNKLF > 0 || PCCOADKMDPB.DDABKALGGJE);
			}
			else
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(211005u, null);
			}
		}

		private void LFOBCGNGCPB(GameObject BPNAMLNEDMJ)
		{
			if (!HJEMLJEODFO || PCCOADKMDPB == null)
			{
				return;
			}
			if (PCCOADKMDPB.FJLPDJOIEAI != 0 && !PCCOADKMDPB.DDABKALGGJE)
			{
				int iHGGHEGNJIJ = (int)((NLCEOGLCJCH <= HCICDJBBHHP.KIKEHDNOIMJ.Guild) ? NLCEOGLCJCH : HCICDJBBHHP.KIKEHDNOIMJ.None);
				Singleton<PDAFHONNGIH>.Instance.FANABCAICIM(PCCOADKMDPB.FJLPDJOIEAI, iHGGHEGNJIJ, (int FBALCCPOKGO) =>
				{
					CEAEFDODDFO cEAEFDODDFO = Singleton<PDAFHONNGIH>.Instance.LBPHPCGLMPA(PCCOADKMDPB.FJLPDJOIEAI, (uint)PCCOADKMDPB.IHCHOJFOAAJ, PCCOADKMDPB.BOFNDDFNGMD);
					if (cEAEFDODDFO != null)
					{
						PCCOADKMDPB.GGPDLNPIDDF?.PKBKGFGNFBL(cEAEFDODDFO);
						if (PCCOADKMDPB.GGPDLNPIDDF?.GOOJKACKHMK != null)
						{
							PCCOADKMDPB.GGPDLNPIDDF.GOOJKACKHMK.KOPEKKOAHAD = PCCOADKMDPB.IHCHOJFOAAJ;
						}
						JHLPAPKEKJK.ACKHELIEMDB(PCCOADKMDPB, PCCOADKMDPB.DFEOLOMNKLF > 0 || PCCOADKMDPB.DDABKALGGJE);
					}
					else
					{
						Singleton<MessageSystemEx>.Instance.SendMessage(211005u, null);
					}
				});
			}
			else
			{
				JHLPAPKEKJK.ACKHELIEMDB(PCCOADKMDPB, PCCOADKMDPB.DFEOLOMNKLF > 0 || PCCOADKMDPB.DDABKALGGJE);
			}
		}

		public void MPCNKJNKGOL(GCGBHHKAGEM DMLAAAJAFLL, bool DNHHPGLJFGP, bool JJGCJDLBELD, int JJDBINEHHEK, bool JMHJAEOMCGD, HCICDJBBHHP.KIKEHDNOIMJ PAPJDGEPNMB = HCICDJBBHHP.KIKEHDNOIMJ.Friend, bool MODMNHLNGJB = false)
		{
			PCCOADKMDPB = DMLAAAJAFLL;
			NLCEOGLCJCH = PAPJDGEPNMB;
			OCJHPGDFPFE(DMLAAAJAFLL.AEGBDPPNNHC);
			OCHEEHEMFOP(IMBDBDFDNLH: true);
			KOCDJAMIGKF.gameObject.SetActive(DMLAAAJAFLL.FNHGFHMBMMB || DMLAAAJAFLL.JLKKIELGBJL);
			if (OICCFEABFEG != null)
			{
				OICCFEABFEG.HANLDOKMLNO(DMLAAAJAFLL.JLKKIELGBJL);
			}
			Animation componentInChildren = BIOAEFCDNDH.GetComponentInChildren<Animation>();
			componentInChildren.Stop();
			componentInChildren.Play();
			EDODHDOANPL.gameObject.SetActive(DMLAAAJAFLL.JLKKIELGBJL || (DMLAAAJAFLL.DDABKALGGJE && DMLAAAJAFLL.CHCCJDAGIJP) || DMLAAAJAFLL.LPCBOMAHIII || DMLAAAJAFLL.MALJDNOANPB);
			if (DMLAAAJAFLL.JLKKIELGBJL)
			{
				BPEHDKAABJG.text = JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(70015L).NHIJNFCHPLL);
			}
			else if (DMLAAAJAFLL.FJLPDJOIEAI != 0 || DMLAAAJAFLL.LPCBOMAHIII)
			{
				BPEHDKAABJG.text = JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(80101L).NHIJNFCHPLL);
			}
			else if (DMLAAAJAFLL.MALJDNOANPB)
			{
				BPEHDKAABJG.text = JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(597076L).NHIJNFCHPLL);
			}
			else
			{
				BPEHDKAABJG.text = JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(70025L).NHIJNFCHPLL);
			}
			MCELNMAFCMM.gameObject.SetActive(JMHJAEOMCGD && DMLAAAJAFLL.DFEOLOMNKLF <= 0);
			OOEDOMCFFAM dataById = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(DMLAAAJAFLL.BOHJCMEPBHO);
			Sprite sprite = APCFNMEIDEM.BFPDFLJOIIE("Avatar", dataById.CLPIBAHMDDP);
			APLDGLOIGAM.sprite = sprite;
			DJMGCNBEAKM(JJDBINEHHEK);
			PGPAHPODFBG.color = HOMJKCMHFCE.BNKHNBLJLLJ(PCCOADKMDPB.OHOBGIGFMNL.LLHOLOLDGHL);
			OABJECGEHNF.sprite = APCFNMEIDEM.FAOMBHHIHNA(PCCOADKMDPB.OHOBGIGFMNL.BGNGHDPGLFL);
			if (MODMNHLNGJB)
			{
				FAOMDOPNJBJ.gameObject.SetActive(value: true);
				HNHNKMGCNLH.gameObject.SetActive(value: true);
				Transform transform = ((HNHNKMGCNLH.transform.childCount <= 0) ? UnityEngine.Object.Instantiate(HNHNKMGCNLH.childItem, HNHNKMGCNLH.transform) : HNHNKMGCNLH.transform.GetChild(0));
				LuaBindingNew component = transform.GetComponent<LuaBindingNew>();
				Text text = component.GMBACJEEACH<Text>("mText_Num");
				Transform transform2 = component.GMBACJEEACH<Transform>("mTrans_None");
				text.text = PCCOADKMDPB.GEHDGIPELJC.ToString();
				text.gameObject.SetActive(PCCOADKMDPB.GEHDGIPELJC != 0);
				transform2.gameObject.SetActive(PCCOADKMDPB.GEHDGIPELJC == 0);
			}
			EOMIAAGBBKH.gameObject.SetActive(DNHHPGLJFGP);
			GPODBHLHPDP.KJKHOEOBEPE(PCCOADKMDPB.PAIJGOBEIGO);
			if (DNHHPGLJFGP)
			{
				float fillAmount = (float)PCCOADKMDPB.DFEOLOMNKLF / (float)PCCOADKMDPB.FEPEPHPEMFG;
				KEBLDNEDFAK.fillAmount = fillAmount;
				MCELNMAFCMM.gameObject.SetActive(PCCOADKMDPB.DFEOLOMNKLF <= 0);
			}
			JLPACJAMMLK.gameObject.SetActive(DMLAAAJAFLL.AAAAADHLGJL);
			FAOMDOPNJBJ.KJKHOEOBEPE(DMLAAAJAFLL.CINGPBLMFGN | MODMNHLNGJB);
			JAGCEDCOPEA.KJKHOEOBEPE(DMLAAAJAFLL.CINGPBLMFGN);
			MKJKFKDJNEC.gameObject.SetActive(DMLAAAJAFLL.MNNNIHOLCKC >= 0 && DMLAAAJAFLL.AKNFJHCHJON == IPJEBGDPLAL.InfiniteStage);
			MKJKFKDJNEC.gameObject.SetActive(DMLAAAJAFLL.IHGKKLDEJEC >= 0 && DMLAAAJAFLL.AKNFJHCHJON == IPJEBGDPLAL.EndlessTowerStage);
			PJGMENFADKL = false;
			if (DDOLOMFLHAP != null)
			{
				DDOLOMFLHAP.Kill();
				DDOLOMFLHAP = null;
			}
			if (DMLAAAJAFLL.MNNNIHOLCKC >= 0)
			{
				if (DMLAAAJAFLL.FNHGFHMBMMB || DMLAAAJAFLL.JLKKIELGBJL)
				{
					MANOHAJIEKE = false;
					MCMEDCOEBCK();
				}
				KDLFDHGBABC();
			}
			if (DMLAAAJAFLL.IHGKKLDEJEC >= 0)
			{
				GMIDEHAKBDJ();
			}
		}

		public void FHLEGIMFMEG()
		{
			if (PCCOADKMDPB != null)
			{
				OCJHPGDFPFE(PCCOADKMDPB.AEGBDPPNNHC);
			}
		}

		private void DJMGCNBEAKM(int JJDBINEHHEK)
		{
			ECELNMCINFH pGDLMKBBNJK = PGDLMKBBNJK;
			if (pGDLMKBBNJK == ECELNMCINFH.FightingCapacity || pGDLMKBBNJK == ECELNMCINFH.EndLessTowerPower)
			{
				HAFMJHEIHJK.KJKHOEOBEPE(JLDANEKNAAH: false);
				MPIDDBOICMA.text = PCCOADKMDPB.IHEAEIAIEAK.ToString();
			}
			else
			{
				HAFMJHEIHJK.KJKHOEOBEPE(JLDANEKNAAH: true);
				MPIDDBOICMA.text = JJDBINEHHEK.ToString();
			}
		}

		private void GGACPDFOAPE(DNJBEJGCEKM IHIJNGMLPPK)
		{
			EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(PCCOADKMDPB.IHCHOJFOAAJ);
			if (eOICOPLMKAL != null)
			{
				MPIDDBOICMA.text = eOICOPLMKAL.JJDBINEHHEK.ToString();
			}
		}

		private void CJFFHFJDNJJ()
		{
			if (ELMDOAJLKMH)
			{
				JHLPAPKEKJK.AIJNCAPLLCJ(PCCOADKMDPB);
				ELMDOAJLKMH = false;
			}
		}

		public void OJLHDICNEFC(HCICDJBBHHP.KIKEHDNOIMJ PAPJDGEPNMB = HCICDJBBHHP.KIKEHDNOIMJ.Friend)
		{
			PCCOADKMDPB = null;
			NLCEOGLCJCH = PAPJDGEPNMB;
			OCJHPGDFPFE(IMBDBDFDNLH: false);
			OCHEEHEMFOP(IMBDBDFDNLH: false);
			LuaBindingNew component = EANLGNOHIBE.GetComponent<LuaBindingNew>();
			component.GMBACJEEACH<Transform>("mTrans_None_B").gameObject.SetActive(value: true);
			component.GMBACJEEACH<Transform>("mTrans_Content").gameObject.SetActive(value: false);
		}
	}

	public class DIBGEDDONGB : HABCBCNJMKH, APMHAMIOAMN
	{
		public class KNKONOJEOOD
		{
			[CompilerGenerated]
			private readonly Transform NGKABJHKDNB__BackingField;

			private ParticleSystem[] JBPFNMHFFFL;

			public Transform PPJGFEAOAKE
			{
				[CompilerGenerated]
				get
				{
					return NGKABJHKDNB__BackingField;
				}
			}

			public void GCOIBHGFMOC()
			{
				if (PPJGFEAOAKE != null)
				{
					UnityEngine.Object.Destroy(PPJGFEAOAKE.gameObject);
				}
			}

			public KNKONOJEOOD(GameObject BPNAMLNEDMJ)
			{
				NGKABJHKDNB__BackingField = BPNAMLNEDMJ.transform;
				Transform transform = MMJCJHGDHGJ.ELKJBCBJPNG(PPJGFEAOAKE, "Character_Select_Blue");
				if (transform != null)
				{
					JBPFNMHFFFL = transform.GetComponentsInChildren<ParticleSystem>();
				}
			}

			public void FPNPPHIPMGF(bool JLDANEKNAAH)
			{
				PPJGFEAOAKE.KJKHOEOBEPE(JLDANEKNAAH);
				if (JLDANEKNAAH && JBPFNMHFFFL != null)
				{
					ParticleSystem[] jBPFNMHFFFL = JBPFNMHFFFL;
					foreach (ParticleSystem obj in jBPFNMHFFFL)
					{
						obj?.Clear();
						obj?.Play();
					}
				}
			}
		}

		public enum JDJLJGMOIPA
		{
			k_None,
			k_DragCard,
			k_DragModel,
			k_ClickModel,
			k_ClickCard,
			k_SelectGrid
		}

		[CompilerGenerated]
		private sealed class OPBHMGMLPKI
		{
			public int draggingGunGridID;

			public DIBGEDDONGB _003C_003E4__this;

			internal void PPKFMPKHCEA(object o)
			{
				_003C_003E4__this.JMCIPLKBBGP.NKEIJECKHPB(draggingGunGridID, _003C_003E4__this.KABBBGKDDLF != null && _003C_003E4__this.KABBBGKDDLF.OJHDNPCFBLE);
			}

			public OPBHMGMLPKI()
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

		private KCNALCBOMGF JMCIPLKBBGP;

		private NIJIEGFJAKH JKMBILFAAED;

		[CompilerGenerated]
		private JDJLJGMOIPA BPIDOPKGMCK__BackingField;

		private KMMNGMKHFMK MHPEGGDADHP;

		private KMMNGMKHFMK GOALKOILOKP;

		protected PKGHKMBFIKO FIKPHGHNHLD;

		protected PKGHKMBFIKO PCKHGNPFKOL;

		private LNLPANGIKFA PIDJKDPBMFM;

		private LNLPANGIKFA KABBBGKDDLF;

		private LNLPANGIKFA PKKGFKOPJAL;

		private LNLPANGIKFA GLIOENECPFO;

		private ACABMPJGECD INIAADKJLFM;

		private AACBHNEHNEB EICDMFAIOCP;

		private NCNLJOAEJGK IAOPOBJFBLD;

		private GameObject GFNOLBEMIBE;

		private GameObject ELJKLMOJLME;

		private GameObject GIABEHCGCCI;

		private NCNLJOAEJGK DCONDKJNOEE;

		private KNKONOJEOOD KFPOCHHBBGD;

		public static int HOIPKAMPPIE = 1020006;

		private PCPPKIFLAPO OCCNCIAKLBA;

		private PHDNKNBCDJM HIKFOFOOKDP;

		private LNLPANGIKFA BHCDFCHKNDK;

		private NCNLJOAEJGK KCFEKOJEGGP;

		private bool ELMDOAJLKMH;

		private LNLPANGIKFA KPCEMNNNFEL;

		public JDJLJGMOIPA BFPDEPBEOAK
		{
			[CompilerGenerated]
			get
			{
				return BPIDOPKGMCK__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				BPIDOPKGMCK__BackingField = value;
			}
		}

		public ACABMPJGECD IHKGKNLGPFO => INIAADKJLFM;

		public AACBHNEHNEB OFMKJKAFLOP => EICDMFAIOCP;

		public KNKONOJEOOD CNACEGNMNHM => KFPOCHHBBGD;

		public void IAHHPJOPKEJ()
		{
			if (EICDMFAIOCP != null)
			{
				EICDMFAIOCP.LPGHBBNLIFA();
				IGNMPLILABG();
			}
		}

		private NCNLJOAEJGK HEMMPKMKHDF(Vector3 GPAMMKPMLML, NCNLJOAEJGK NHLLDNKMFMG)
		{
			NCNLJOAEJGK nCNLJOAEJGK = EICDMFAIOCP.EBENBDHIDGB(GPAMMKPMLML.x, GPAMMKPMLML.y);
			if (NHLLDNKMFMG == null || !Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.NAGCHEHLIDE.IELDPCDONIK(nCNLJOAEJGK.GPNEDNDNELJ))
			{
				NHLLDNKMFMG = nCNLJOAEJGK;
			}
			Vector3 oAIDLDDMEKA = NHLLDNKMFMG.DNDDFBCEICN;
			oAIDLDDMEKA.y += 0.1f;
			Vector3 mJKKFAGFKPA = EICDMFAIOCP.KDLJBOAALLO(GPAMMKPMLML.x, GPAMMKPMLML.y);
			mJKKFAGFKPA.y = oAIDLDDMEKA.y;
			INIAADKJLFM.IKFEKJOELCN(mJKKFAGFKPA, oAIDLDDMEKA);
			return NHLLDNKMFMG;
		}

		private void GIHGDBIOHCJ(NCNLJOAEJGK JCMPGFFGENB, Vector3 OKEJNPGHLKM, Vector2 IBJMGFFGNOP, int CKBONDGEPOG)
		{
			if (JKMBILFAAED.FCJNLCAOIJD.TryGetValue(JCMPGFFGENB.GPNEDNDNELJ, out var value) || CPODLHCKPID(IBJMGFFGNOP, out value))
			{
				EKKANOAKCHD();
				JKMBILFAAED.HMMLGNGIBMB(value);
				return;
			}
			JKMBILFAAED.HMMLGNGIBMB(null);
			LNLPANGIKFA lNLPANGIKFA = JKMBILFAAED.MKHLOGLFHHO((int)JCMPGFFGENB.GPNEDNDNELJ);
			if (lNLPANGIKFA == null)
			{
				return;
			}
			if (BFPDEPBEOAK == JDJLJGMOIPA.k_ClickModel)
			{
				if (lNLPANGIKFA.JLKKIELGBJL)
				{
					MFDHMLBHGEE();
					return;
				}
				if (JCMPGFFGENB.GPNEDNDNELJ != PIDJKDPBMFM.HBHJPAJAFIH)
				{
					CMKNCJEDPFM(JCMPGFFGENB.DNDDFBCEICN);
					NCNLJOAEJGK nCNLJOAEJGK = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE((uint)PIDJKDPBMFM.HBHJPAJAFIH);
					CMKNCJEDPFM(nCNLJOAEJGK.DNDDFBCEICN);
					PIDJKDPBMFM.EDMBNADCAFE(lNLPANGIKFA);
				}
				else
				{
					JKMBILFAAED.HOCNMPINABH((uint)PIDJKDPBMFM.IHCHOJFOAAJ, PIDJKDPBMFM.FJLPDJOIEAI);
				}
				EKKANOAKCHD();
			}
			else if (BFPDEPBEOAK == JDJLJGMOIPA.k_None)
			{
				if (lNLPANGIKFA.IHCHOJFOAAJ > 0)
				{
					if (!lNLPANGIKFA.JLKKIELGBJL)
					{
						BFPDEPBEOAK = JDJLJGMOIPA.k_ClickModel;
						PIDJKDPBMFM = lNLPANGIKFA;
					}
					JKMBILFAAED.HOCNMPINABH((uint)lNLPANGIKFA.IHCHOJFOAAJ, lNLPANGIKFA.FJLPDJOIEAI);
				}
			}
			else
			{
				EKKANOAKCHD();
			}
		}

		public void EOGHFFGOFGL(GCGBHHKAGEM INNMNALACOC, Vector3 GPAMMKPMLML)
		{
			Singleton<BACPBJAAMDE>.Instance.IPKFIHBCGGK();
			if (BFPDEPBEOAK != JDJLJGMOIPA.k_DragCard || MHPEGGDADHP.IHCHOJFOAAJ != INNMNALACOC.IHCHOJFOAAJ || MHPEGGDADHP.FJLPDJOIEAI != INNMNALACOC.FJLPDJOIEAI)
			{
				return;
			}
			NCNLJOAEJGK nCNLJOAEJGK = EICDMFAIOCP.EBENBDHIDGB(GPAMMKPMLML.x, GPAMMKPMLML.y);
			LNLPANGIKFA lNLPANGIKFA = JMCIPLKBBGP.MHOBDCCLDNA((uint)INNMNALACOC.GLMHFKJLMDP);
			if (lNLPANGIKFA != null && lNLPANGIKFA.FPGEFLMBLHH != null)
			{
				lNLPANGIKFA.FPGEFLMBLHH.NLJCOKAEMOP();
			}
			if (Singleton<JPNCPBHPNLA>.Instance.GPDHJIAPJBG < LKPKEOCIFAI.HJEOEEHIBHG.PJEJKBKLCLC || MHPEGGDADHP.FJLPDJOIEAI == 0)
			{
				JMCIPLKBBGP.MINOJGHKJKJ = 0;
				if (JMCIPLKBBGP.KIKGMKNFHEH(INNMNALACOC.IHCHOJFOAAJ, INNMNALACOC.DJMLEGOINFB, INNMNALACOC.GEHDGIPELJC, INNMNALACOC.EGPCDADEGAM, INNMNALACOC.FJLPDJOIEAI, INNMNALACOC.BDCDGEHFBAO, (int)nCNLJOAEJGK.GPNEDNDNELJ, DFFDBENJFJD: false, INNMNALACOC.BOHJCMEPBHO, INNMNALACOC.BOFNDDFNGMD, INNMNALACOC.JFFCBKFJCGF, INNMNALACOC.IGCNNBMKLBP, INNMNALACOC.COMJEEKEAMM))
				{
					CMKNCJEDPFM(nCNLJOAEJGK.DNDDFBCEICN);
					JMCIPLKBBGP.OOBMAFNFHCM();
					if (JMCIPLKBBGP != null)
					{
						NCNLJOAEJGK nCNLJOAEJGK2 = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE(nCNLJOAEJGK.GPNEDNDNELJ);
						KFPOCHHBBGD.PPJGFEAOAKE.position = nCNLJOAEJGK2.DNDDFBCEICN;
						KFPOCHHBBGD.FPNPPHIPMGF(JLDANEKNAAH: true);
						CGBMGEDJEOK.HOJGFFBKCPA(HOIPKAMPPIE);
						JMCIPLKBBGP.IDNLMGHNAPG((int)nCNLJOAEJGK.GPNEDNDNELJ, GJFKGJPNCLK: false, INNMNALACOC.IHCHOJFOAAJ, OJHDNPCFBLE: false, INNMNALACOC.FJLPDJOIEAI, INNMNALACOC.BOFNDDFNGMD, INNMNALACOC.IGCNNBMKLBP);
						JMCIPLKBBGP.HOCNMPINABH(INNMNALACOC.IHCHOJFOAAJ, INNMNALACOC.FJLPDJOIEAI, INNMNALACOC.BOFNDDFNGMD, INNMNALACOC.IGCNNBMKLBP);
					}
				}
				else if (JMCIPLKBBGP != null)
				{
					JMCIPLKBBGP.HOCNMPINABH(0, 0uL);
				}
			}
			JMCIPLKBBGP.NIDGPLPLCFC();
			EKKANOAKCHD();
		}

		public void AGMFHEIEBCA()
		{
			JMCIPLKBBGP.NIDGPLPLCFC();
			if (KPCEMNNNFEL != null)
			{
				if (KPCEMNNNFEL != null && KPCEMNNNFEL.FPGEFLMBLHH != null)
				{
					KPCEMNNNFEL.FPGEFLMBLHH.NLJCOKAEMOP();
				}
				KPCEMNNNFEL = null;
			}
		}

		public void BEGOHHCILGN()
		{
			if (JMCIPLKBBGP?.NCLGCMHLNNA == null)
			{
				return;
			}
			foreach (LNLPANGIKFA item in JMCIPLKBBGP.NCLGCMHLNNA)
			{
				if (item != null && item.FPGEFLMBLHH != null)
				{
					item.FPGEFLMBLHH.NLJCOKAEMOP();
				}
			}
		}

		public void DKJKCHGCELE(NFIPBFEBNPG HPPLJEDHLNE, bool DOPNDNCHIAB)
		{
			EKKANOAKCHD();
			JMCIPLKBBGP.GCIIHOAGMHH.NHDMAFCHFIK(HPPLJEDHLNE.IHCHOJFOAAJ, HPPLJEDHLNE.FJLPDJOIEAI);
			JMCIPLKBBGP.LFAAKNJGIBL(HPPLJEDHLNE.IHCHOJFOAAJ, HPPLJEDHLNE.FJLPDJOIEAI);
			if (DOPNDNCHIAB)
			{
				BFPDEPBEOAK = JDJLJGMOIPA.k_ClickCard;
				PCKHGNPFKOL = new PKGHKMBFIKO(HPPLJEDHLNE.IHCHOJFOAAJ, HPPLJEDHLNE.GLMHFKJLMDP, HPPLJEDHLNE.FJLPDJOIEAI, HPPLJEDHLNE.BDCDGEHFBAO);
			}
			if (JMCIPLKBBGP != null)
			{
				JMCIPLKBBGP.JHLLFAGKPDO((uint)HPPLJEDHLNE.GLMHFKJLMDP, OJHDNPCFBLE: true);
			}
		}

		private void MAPCDLECFFL()
		{
			_ = 7;
			/*Error near IL_0001: Invalid branch target*/;
		}

		public void CLLKFOLJLCI(NIJIEGFJAKH DOOKDDOEPED)
		{
			JKMBILFAAED = DOOKDDOEPED;
			INIAADKJLFM = JKMBILFAAED.CLJLOGMOKPO();
			INIAADKJLFM.FCHGPGONDMM(IMBDBDFDNLH: false);
			EICDMFAIOCP = new AACBHNEHNEB();
			EICDMFAIOCP.LPGHBBNLIFA();
			EICDMFAIOCP.KCBJEEABHAM = BJIDDINAHEC;
			EICDMFAIOCP.HOIFFIIGKMB = DMIIBGOIOIO;
			EICDMFAIOCP.HNHGEIBBBEJ = EJBPEINPAMB;
			EICDMFAIOCP.LELMKDENPFA = IJEIKOGPFGB;
			EICDMFAIOCP.FAPMMFAGJFE = GIHGDBIOHCJ;
			GFNOLBEMIBE = UnityEngine.Object.Instantiate(NHBIPOGGIAJ("Character_Swap_Ready"));
			GFNOLBEMIBE.SetActive(value: false);
			ELJKLMOJLME = UnityEngine.Object.Instantiate(NHBIPOGGIAJ("Character_Swap_Empty"));
			ELJKLMOJLME.SetActive(value: false);
			GIABEHCGCCI = NHBIPOGGIAJ("commonskill_Transfer_01_Down");
		}

		public void KCIELLAFLKA(KCNALCBOMGF DOOKDDOEPED)
		{
			JMCIPLKBBGP = DOOKDDOEPED;
			INIAADKJLFM = JMCIPLKBBGP.CLJLOGMOKPO();
			INIAADKJLFM.FCHGPGONDMM(IMBDBDFDNLH: false);
			ELMDOAJLKMH = false;
			EICDMFAIOCP = new AACBHNEHNEB();
			EICDMFAIOCP.LPGHBBNLIFA();
			IGNMPLILABG();
			GFNOLBEMIBE = UnityEngine.Object.Instantiate(NHBIPOGGIAJ("Character_Swap_Ready"));
			GFNOLBEMIBE.SetActive(value: false);
			ELJKLMOJLME = UnityEngine.Object.Instantiate(NHBIPOGGIAJ("Character_Swap_Empty"));
			ELJKLMOJLME.SetActive(value: false);
			GIABEHCGCCI = NHBIPOGGIAJ("commonskill_Transfer_01_Down");
			GameObject original = ONCLIIBIPMO("Character_Select");
			KFPOCHHBBGD = new KNKONOJEOOD(UnityEngine.Object.Instantiate(original));
			KFPOCHHBBGD.FPNPPHIPMGF(JLDANEKNAAH: false);
			LGNPCGDBNPD();
			Singleton<MessageSystemEx>.Instance.AddListener(101125u, CIAHFKCJDGE);
		}

		public bool HBAEEHBHGPA(GCGBHHKAGEM INNMNALACOC, Vector3 GPAMMKPMLML)
		{
			if (INNMNALACOC.JLKKIELGBJL)
			{
				MFDHMLBHGEE();
				return false;
			}
			if (INNMNALACOC.MBABEMFEBPN)
			{
				MAPCDLECFFL();
				return false;
			}
			if (INNMNALACOC.FNHGFHMBMMB)
			{
				if (JMCIPLKBBGP.MHOBDCCLDNA((uint)INNMNALACOC.GLMHFKJLMDP) != KPCEMNNNFEL)
				{
					AGMFHEIEBCA();
				}
			}
			else
			{
				AGMFHEIEBCA();
			}
			JMCIPLKBBGP.IGKGOMPGFEA(NFLFKMMHGFE: false);
			JMCIPLKBBGP?.CINABJCHLJG();
			JMCIPLKBBGP?.HGOBBLGBMEN();
			EKKANOAKCHD();
			BFPDEPBEOAK = JDJLJGMOIPA.k_DragCard;
			MHPEGGDADHP = new KMMNGMKHFMK(INNMNALACOC.IHCHOJFOAAJ, INNMNALACOC.GLMHFKJLMDP, INNMNALACOC.GEHDGIPELJC, INNMNALACOC.EGPCDADEGAM, INNMNALACOC.FJLPDJOIEAI, INNMNALACOC.BDCDGEHFBAO, INNMNALACOC.BOHJCMEPBHO, INNMNALACOC.BOFNDDFNGMD, INNMNALACOC.JFFCBKFJCGF, INNMNALACOC.IGCNNBMKLBP, INNMNALACOC.COMJEEKEAMM);
			CGBMGEDJEOK.HOJGFFBKCPA(1010001);
			INIAADKJLFM.FCHGPGONDMM(IMBDBDFDNLH: true);
			INIAADKJLFM.ILPPGLBPLAA(INNMNALACOC.IHCHOJFOAAJ, INNMNALACOC.DDABKALGGJE ? INNMNALACOC.EHBNNDDALNE : INNMNALACOC.GLMHFKJLMDP, INNMNALACOC.GEHDGIPELJC, INNMNALACOC.EGPCDADEGAM, INNMNALACOC.FJLPDJOIEAI, INNMNALACOC.DDABKALGGJE ? INNMNALACOC.IHCHOJFOAAJ : 0, 0f, 0u, INNMNALACOC.BOFNDDFNGMD, INNMNALACOC.JFFCBKFJCGF, INNMNALACOC.IGCNNBMKLBP);
			IAOPOBJFBLD = HEMMPKMKHDF(GPAMMKPMLML, null);
			return true;
		}

		public void HJLOFIINCIN(NFIPBFEBNPG HPPLJEDHLNE, Vector3 GPAMMKPMLML)
		{
			Singleton<BACPBJAAMDE>.Instance.IPKFIHBCGGK();
			if (BFPDEPBEOAK != JDJLJGMOIPA.k_DragCard || FIKPHGHNHLD.IHCHOJFOAAJ != HPPLJEDHLNE.IHCHOJFOAAJ || FIKPHGHNHLD.FJLPDJOIEAI != HPPLJEDHLNE.FJLPDJOIEAI)
			{
				return;
			}
			IAOPOBJFBLD = HEMMPKMKHDF(GPAMMKPMLML, IAOPOBJFBLD);
			LNLPANGIKFA lNLPANGIKFA = JMCIPLKBBGP.MKHLOGLFHHO((int)IAOPOBJFBLD.GPNEDNDNELJ);
			if (GLIOENECPFO != null && (lNLPANGIKFA == null || GLIOENECPFO.HBHJPAJAFIH != lNLPANGIKFA.HBHJPAJAFIH))
			{
				GLIOENECPFO.FPGEFLMBLHH.FCHGPGONDMM(IMBDBDFDNLH: true);
				GLIOENECPFO = null;
			}
			if (GLIOENECPFO == null && lNLPANGIKFA != null && lNLPANGIKFA.IHCHOJFOAAJ > 0)
			{
				GLIOENECPFO = lNLPANGIKFA;
				if (GLIOENECPFO.FPGEFLMBLHH != null && GLIOENECPFO.OJHDNPCFBLE && GLIOENECPFO.FPGEFLMBLHH != null)
				{
					GLIOENECPFO.FPGEFLMBLHH.FCHGPGONDMM(IMBDBDFDNLH: false);
				}
			}
		}

		public void EBPEENFPNNM(uint HBHJPAJAFIH, NFIPBFEBNPG INNMNALACOC)
		{
			NCNLJOAEJGK nCNLJOAEJGK = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE(HBHJPAJAFIH);
			if (JMCIPLKBBGP.BOAFHCJJOLN(INNMNALACOC.IHCHOJFOAAJ, INNMNALACOC.GLMHFKJLMDP, INNMNALACOC.FJLPDJOIEAI, INNMNALACOC.BDCDGEHFBAO, (int)nCNLJOAEJGK.GPNEDNDNELJ, DFFDBENJFJD: true))
			{
				CMKNCJEDPFM(nCNLJOAEJGK.DNDDFBCEICN);
				JMCIPLKBBGP.OOBMAFNFHCM();
			}
			else
			{
				JMCIPLKBBGP.LFAAKNJGIBL(0, 0uL);
			}
			EKKANOAKCHD();
		}

		public void LGNPCGDBNPD()
		{
			KFPOCHHBBGD.PPJGFEAOAKE.rotation = JMCIPLKBBGP.EEHINFFNBBM();
		}

		public void HJLOFIINCIN(GCGBHHKAGEM INNMNALACOC, Vector3 GPAMMKPMLML)
		{
			Singleton<BACPBJAAMDE>.Instance.IPKFIHBCGGK();
			if (BFPDEPBEOAK != JDJLJGMOIPA.k_DragCard || MHPEGGDADHP.IHCHOJFOAAJ != INNMNALACOC.IHCHOJFOAAJ || MHPEGGDADHP.FJLPDJOIEAI != INNMNALACOC.FJLPDJOIEAI)
			{
				return;
			}
			IAOPOBJFBLD = HEMMPKMKHDF(GPAMMKPMLML, IAOPOBJFBLD);
			LNLPANGIKFA lNLPANGIKFA = JMCIPLKBBGP.MKHLOGLFHHO((int)IAOPOBJFBLD.GPNEDNDNELJ);
			if (GLIOENECPFO != null && (lNLPANGIKFA == null || GLIOENECPFO.HBHJPAJAFIH != lNLPANGIKFA.HBHJPAJAFIH))
			{
				GLIOENECPFO.FPGEFLMBLHH.FCHGPGONDMM(IMBDBDFDNLH: true);
				GLIOENECPFO = null;
			}
			if (GLIOENECPFO == null && lNLPANGIKFA != null && lNLPANGIKFA.IHCHOJFOAAJ > 0)
			{
				GLIOENECPFO = lNLPANGIKFA;
				if (!GLIOENECPFO.OJHDNPCFBLE && GLIOENECPFO.FPGEFLMBLHH != null)
				{
					GLIOENECPFO.FPGEFLMBLHH.FCHGPGONDMM(IMBDBDFDNLH: false);
				}
			}
			if (!INNMNALACOC.FNHGFHMBMMB)
			{
				if (JMCIPLKBBGP.NLCBPKHBLHF() < JMCIPLKBBGP.DEBHCMFFEKL)
				{
					JMCIPLKBBGP.MPAMNBNAODP();
				}
				return;
			}
			LNLPANGIKFA lNLPANGIKFA2 = JMCIPLKBBGP.MHOBDCCLDNA((uint)INNMNALACOC.GLMHFKJLMDP);
			if (lNLPANGIKFA2 != null && lNLPANGIKFA2.FPGEFLMBLHH != null)
			{
				lNLPANGIKFA2.FPGEFLMBLHH.CCHJJHCOIJC();
			}
		}

		public void EBPEENFPNNM(uint HBHJPAJAFIH, GCGBHHKAGEM INNMNALACOC)
		{
			NCNLJOAEJGK nCNLJOAEJGK = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE(HBHJPAJAFIH);
			if (Singleton<JPNCPBHPNLA>.Instance.GPDHJIAPJBG < LKPKEOCIFAI.HJEOEEHIBHG.PJEJKBKLCLC || MHPEGGDADHP.FJLPDJOIEAI == 0)
			{
				if (JMCIPLKBBGP.KIKGMKNFHEH(INNMNALACOC.IHCHOJFOAAJ, INNMNALACOC.DJMLEGOINFB, INNMNALACOC.GEHDGIPELJC, INNMNALACOC.EGPCDADEGAM, INNMNALACOC.FJLPDJOIEAI, INNMNALACOC.BDCDGEHFBAO, (int)nCNLJOAEJGK.GPNEDNDNELJ, DFFDBENJFJD: false, INNMNALACOC.BOHJCMEPBHO, INNMNALACOC.BOFNDDFNGMD, INNMNALACOC.JFFCBKFJCGF, default, INNMNALACOC.COMJEEKEAMM))
				{
					CMKNCJEDPFM(nCNLJOAEJGK.DNDDFBCEICN);
					JMCIPLKBBGP.OOBMAFNFHCM();
				}
				else
				{
					JMCIPLKBBGP.HOCNMPINABH(0, 0uL);
				}
			}
			EKKANOAKCHD();
		}

		private void IJEIKOGPFGB()
		{
			ELMDOAJLKMH = false;
			if (BFPDEPBEOAK == JDJLJGMOIPA.k_DragModel)
			{
				EKKANOAKCHD();
			}
		}

		private void HBHNBFCNGJN(float DPMJPOOHALF, HCMEGELGGDA GIHKAGKCKEL)
		{
			HIKFOFOOKDP.HPMLIOLJFFH = GIHKAGKCKEL.HPMLIOLJFFH;
			HIKFOFOOKDP.OGCNGGFPIIO = GIHKAGKCKEL.HCPKAHOHHNO;
			HIKFOFOOKDP.PEOKNHPKIKC = fix64.MEKONCAOKFG(DPMJPOOHALF);
			HIKFOFOOKDP.AENAHKGIEBP = GIHKAGKCKEL.AENAHKGIEBP;
			HIKFOFOOKDP.GGCNAAFDMME = GIHKAGKCKEL.GPNEDNDNELJ;
			HIKFOFOOKDP.JJFJOECBHPM = GIHKAGKCKEL.JJFJOECBHPM;
			HIKFOFOOKDP.MJKKDIJGFNA = GIHKAGKCKEL.MJKKDIJGFNA;
		}

		public void Update()
		{
			if (INIAADKJLFM != null && INIAADKJLFM.KGLHBNLBMMA)
			{
				INIAADKJLFM.Update();
			}
		}

		private void BAKIFLCGDJO(NCNLJOAEJGK JCMPGFFGENB, Vector3 OKEJNPGHLKM)
		{
			ELMDOAJLKMH = false;
			if (BFPDEPBEOAK != JDJLJGMOIPA.k_DragModel)
			{
				return;
			}
			PJMCJFAEDFP pJMCJFAEDFP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.HEKPCLACADD(JCMPGFFGENB);
			LNLPANGIKFA lNLPANGIKFA = JMCIPLKBBGP?.MKHLOGLFHHO((int)JCMPGFFGENB.GPNEDNDNELJ);
			if (lNLPANGIKFA == null || !lNLPANGIKFA.EJGBKPGIIEP(KABBBGKDDLF))
			{
				int? num = JMCIPLKBBGP?.NLCBPKHBLHF();
				Singleton<BACPBJAAMDE>.Instance.IPKFIHBCGGK();
				KCNALCBOMGF jMCIPLKBBGP = JMCIPLKBBGP;
				if (jMCIPLKBBGP != null && jMCIPLKBBGP.OJNOAAGBNML && num == 1)
				{
					PDOCNHDPILG.DLPJCGHFIBL(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(80214L).NHIJNFCHPLL));
					return;
				}
				JMCIPLKBBGP?.OBAPLCGPDEO(KABBBGKDDLF.HBHJPAJAFIH);
				if (JMCIPLKBBGP != null)
				{
					OPBHMGMLPKI CS_0024_003C_003E8__locals6 = new OPBHMGMLPKI();
					CS_0024_003C_003E8__locals6._003C_003E4__this = this;
					CS_0024_003C_003E8__locals6.draggingGunGridID = KABBBGKDDLF.HBHJPAJAFIH;
					Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object o) =>
					{
						CS_0024_003C_003E8__locals6._003C_003E4__this.JMCIPLKBBGP.NKEIJECKHPB(CS_0024_003C_003E8__locals6.draggingGunGridID, CS_0024_003C_003E8__locals6._003C_003E4__this.KABBBGKDDLF != null && CS_0024_003C_003E8__locals6._003C_003E4__this.KABBBGKDDLF.OJHDNPCFBLE);
					});
				}
			}
			else if (lNLPANGIKFA.IHCHOJFOAAJ == 0)
			{
				if (lNLPANGIKFA.OJHDNPCFBLE)
				{
					if (lNLPANGIKFA.CBNJMJAHHIO > JMCIPLKBBGP.PENPPFHAHML.MMFBNLFIBAC)
					{
						PDOCNHDPILG.DLPJCGHFIBL("地格未解锁，地图" + lNLPANGIKFA.CBNJMJAHHIO + "级解锁");
						return;
					}
					lNLPANGIKFA.PNAABFIGEEH(KABBBGKDDLF);
					lNLPANGIKFA.FPGEFLMBLHH.AMKNLFKIFDO(PEJCAMCAJGM.eEmbattleDragEnd);
					KABBBGKDDLF.NIJCKENBIHJ();
					CMKNCJEDPFM(JCMPGFFGENB.DNDDFBCEICN);
					if (JMCIPLKBBGP != null)
					{
						NCNLJOAEJGK nCNLJOAEJGK = pJMCJFAEDFP.EFNOKNLJFLE((uint)lNLPANGIKFA.HBHJPAJAFIH);
						KFPOCHHBBGD.PPJGFEAOAKE.position = nCNLJOAEJGK.DNDDFBCEICN;
						KFPOCHHBBGD.FPNPPHIPMGF(JLDANEKNAAH: true);
						CGBMGEDJEOK.HOJGFFBKCPA(HOIPKAMPPIE);
						JMCIPLKBBGP.HOCNMPINABH(lNLPANGIKFA.IHCHOJFOAAJ, lNLPANGIKFA.FJLPDJOIEAI, lNLPANGIKFA.MICMLONKFJF, lNLPANGIKFA.IGCNNBMKLBP);
						JMCIPLKBBGP.IDNLMGHNAPG(lNLPANGIKFA.HBHJPAJAFIH, GJFKGJPNCLK: false, 0, OJHDNPCFBLE: true, 0uL);
						JMCIPLKBBGP.LAPJKEEMGFK();
					}
				}
				else
				{
					lNLPANGIKFA.PJBKOJGDLMI(KABBBGKDDLF);
					lNLPANGIKFA.FPGEFLMBLHH.AMKNLFKIFDO(PEJCAMCAJGM.eEmbattleDragEnd);
					KABBBGKDDLF.NIJCKENBIHJ();
					CMKNCJEDPFM(JCMPGFFGENB.DNDDFBCEICN);
					if (JMCIPLKBBGP != null)
					{
						NCNLJOAEJGK nCNLJOAEJGK2 = pJMCJFAEDFP.EFNOKNLJFLE((uint)lNLPANGIKFA.HBHJPAJAFIH);
						KFPOCHHBBGD.PPJGFEAOAKE.position = nCNLJOAEJGK2.DNDDFBCEICN;
						KFPOCHHBBGD.FPNPPHIPMGF(JLDANEKNAAH: true);
						CGBMGEDJEOK.HOJGFFBKCPA(HOIPKAMPPIE);
						JMCIPLKBBGP.HOCNMPINABH(lNLPANGIKFA.IHCHOJFOAAJ, lNLPANGIKFA.FJLPDJOIEAI, lNLPANGIKFA.MICMLONKFJF, lNLPANGIKFA.IGCNNBMKLBP);
						JMCIPLKBBGP.IDNLMGHNAPG(lNLPANGIKFA.HBHJPAJAFIH, GJFKGJPNCLK: false, 0, OJHDNPCFBLE: false, 0uL);
						JMCIPLKBBGP.LAPJKEEMGFK();
						if (JMCIPLKBBGP.DGAFFKNNKAC.MKGFFKFFPMO(lNLPANGIKFA.IHCHOJFOAAJ, lNLPANGIKFA.FJLPDJOIEAI, out var DCAPJGFNDFA))
						{
							FKCMEHJEFJA(DCAPJGFNDFA, nCNLJOAEJGK2);
						}
					}
				}
			}
			else if (lNLPANGIKFA.HBHJPAJAFIH != KABBBGKDDLF.HBHJPAJAFIH)
			{
				if (lNLPANGIKFA.JLKKIELGBJL)
				{
					MFDHMLBHGEE();
				}
				else if (lNLPANGIKFA.OJHDNPCFBLE)
				{
					CMKNCJEDPFM(JCMPGFFGENB.DNDDFBCEICN);
					NCNLJOAEJGK nCNLJOAEJGK3 = pJMCJFAEDFP.EFNOKNLJFLE((uint)KABBBGKDDLF.HBHJPAJAFIH);
					CMKNCJEDPFM(nCNLJOAEJGK3.DNDDFBCEICN);
					KABBBGKDDLF.BJKPBCLDLON(lNLPANGIKFA);
					lNLPANGIKFA.FPGEFLMBLHH.AMKNLFKIFDO(PEJCAMCAJGM.eEmbattleDragEnd);
					if (JMCIPLKBBGP != null)
					{
						NCNLJOAEJGK nCNLJOAEJGK4 = pJMCJFAEDFP.EFNOKNLJFLE((uint)lNLPANGIKFA.HBHJPAJAFIH);
						KFPOCHHBBGD.PPJGFEAOAKE.position = nCNLJOAEJGK4.DNDDFBCEICN;
						KFPOCHHBBGD.FPNPPHIPMGF(JLDANEKNAAH: true);
						CGBMGEDJEOK.HOJGFFBKCPA(HOIPKAMPPIE);
						JMCIPLKBBGP.LFAAKNJGIBL(lNLPANGIKFA.IHCHOJFOAAJ, lNLPANGIKFA.FJLPDJOIEAI);
						JMCIPLKBBGP.IDNLMGHNAPG(lNLPANGIKFA.HBHJPAJAFIH, GJFKGJPNCLK: false, 0, OJHDNPCFBLE: true, 0uL);
					}
				}
				else
				{
					CMKNCJEDPFM(JCMPGFFGENB.DNDDFBCEICN);
					NCNLJOAEJGK nCNLJOAEJGK5 = pJMCJFAEDFP.EFNOKNLJFLE((uint)KABBBGKDDLF.HBHJPAJAFIH);
					CMKNCJEDPFM(nCNLJOAEJGK5.DNDDFBCEICN);
					KABBBGKDDLF.EDMBNADCAFE(lNLPANGIKFA);
					lNLPANGIKFA.FPGEFLMBLHH.AMKNLFKIFDO(PEJCAMCAJGM.eEmbattleDragEnd);
					if (JMCIPLKBBGP != null)
					{
						NCNLJOAEJGK nCNLJOAEJGK6 = pJMCJFAEDFP.EFNOKNLJFLE((uint)lNLPANGIKFA.HBHJPAJAFIH);
						KFPOCHHBBGD.PPJGFEAOAKE.position = nCNLJOAEJGK6.DNDDFBCEICN;
						KFPOCHHBBGD.FPNPPHIPMGF(JLDANEKNAAH: true);
						CGBMGEDJEOK.HOJGFFBKCPA(HOIPKAMPPIE);
						JMCIPLKBBGP.HOCNMPINABH(lNLPANGIKFA.IHCHOJFOAAJ, lNLPANGIKFA.FJLPDJOIEAI, lNLPANGIKFA.MICMLONKFJF, lNLPANGIKFA.IGCNNBMKLBP);
						JMCIPLKBBGP.IDNLMGHNAPG(lNLPANGIKFA.HBHJPAJAFIH, GJFKGJPNCLK: false, 0, OJHDNPCFBLE: false, 0uL);
						if (JMCIPLKBBGP.DGAFFKNNKAC.MKGFFKFFPMO(lNLPANGIKFA.IHCHOJFOAAJ, lNLPANGIKFA.FJLPDJOIEAI, out var DCAPJGFNDFA2))
						{
							FKCMEHJEFJA(DCAPJGFNDFA2);
						}
					}
				}
			}
			if (JMCIPLKBBGP != null)
			{
				JMCIPLKBBGP.LAPJKEEMGFK();
				JMCIPLKBBGP.LFPLEHFHLGF();
			}
			EKKANOAKCHD();
			JMCIPLKBBGP?.OOBMAFNFHCM();
		}

		public bool HBAEEHBHGPA(NFIPBFEBNPG HPPLJEDHLNE, Vector3 GPAMMKPMLML)
		{
			JMCIPLKBBGP?.CINABJCHLJG();
			EKKANOAKCHD();
			BFPDEPBEOAK = JDJLJGMOIPA.k_DragCard;
			FIKPHGHNHLD = new PKGHKMBFIKO(HPPLJEDHLNE.IHCHOJFOAAJ, HPPLJEDHLNE.GLMHFKJLMDP, HPPLJEDHLNE.FJLPDJOIEAI, HPPLJEDHLNE.BDCDGEHFBAO);
			CGBMGEDJEOK.HOJGFFBKCPA(1010001);
			JMCIPLKBBGP.GCIIHOAGMHH.NHDMAFCHFIK(0, 0uL);
			JMCIPLKBBGP.LFAAKNJGIBL(HPPLJEDHLNE.GLMHFKJLMDP, HPPLJEDHLNE.FJLPDJOIEAI);
			INIAADKJLFM.FCHGPGONDMM(IMBDBDFDNLH: true);
			INIAADKJLFM.HDDAIGOJPOO(HPPLJEDHLNE.IHCHOJFOAAJ, HPPLJEDHLNE.GLMHFKJLMDP, HPPLJEDHLNE.FJLPDJOIEAI);
			IAOPOBJFBLD = HEMMPKMKHDF(GPAMMKPMLML, null);
			return true;
		}

		public void CMKNCJEDPFM(Vector3 OPADFCOKLIM, float MKLGCENPBKL = 3f)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(GIABEHCGCCI);
			JMCIPLKBBGP?.PENPPFHAHML.JFENADMJAHN.ECDANKFGJBL(OPADFCOKLIM);
			gameObject.transform.localScale = Vector3.one;
			gameObject.transform.position = OPADFCOKLIM;
			UnityEngine.Object.Destroy(gameObject, MKLGCENPBKL);
		}

		private void IGNMPLILABG()
		{
			EICDMFAIOCP.KCBJEEABHAM = BPENMLNCHLM;
			EICDMFAIOCP.HOIFFIIGKMB = EPHMCINDDCA;
			EICDMFAIOCP.HNHGEIBBBEJ = BAKIFLCGDJO;
			EICDMFAIOCP.LELMKDENPFA = IJEIKOGPFGB;
			EICDMFAIOCP.FAPMMFAGJFE = BACFBOCNJDJ;
		}

		public void MHEEICBDOEE()
		{
			if (EICDMFAIOCP != null)
			{
				EICDMFAIOCP.DACBMJGCAPK();
				EICDMFAIOCP = null;
			}
			if (INIAADKJLFM != null)
			{
				INIAADKJLFM.MHEEICBDOEE();
				INIAADKJLFM = null;
			}
			if (GFNOLBEMIBE != null)
			{
				UnityEngine.Object.Destroy(GFNOLBEMIBE);
				GFNOLBEMIBE = null;
			}
			if (ELJKLMOJLME != null)
			{
				UnityEngine.Object.Destroy(ELJKLMOJLME);
				ELJKLMOJLME = null;
			}
			if (KFPOCHHBBGD != null)
			{
				KFPOCHHBBGD.GCOIBHGFMOC();
				KFPOCHHBBGD = null;
			}
			Singleton<MessageSystemEx>.Instance.RemoveListener(101125u, CIAHFKCJDGE);
		}

		public void ACKHELIEMDB(GCGBHHKAGEM INNMNALACOC, bool DOPNDNCHIAB)
		{
			EKKANOAKCHD();
			switch (JMCIPLKBBGP.FCOAIIHFEFJ)
			{
			case DMMKAGLKBOI.Assist:
				JMCIPLKBBGP.HCLGHIJEOGA.NHDMAFCHFIK(INNMNALACOC.IHCHOJFOAAJ, INNMNALACOC.FJLPDJOIEAI, INNMNALACOC.BOFNDDFNGMD);
				break;
			case DMMKAGLKBOI.Robot:
				JMCIPLKBBGP.GCIIHOAGMHH.NHDMAFCHFIK(INNMNALACOC.IHCHOJFOAAJ, INNMNALACOC.FJLPDJOIEAI);
				break;
			default:
				JMCIPLKBBGP.DGAFFKNNKAC.NHDMAFCHFIK(INNMNALACOC.IHCHOJFOAAJ, INNMNALACOC.FJLPDJOIEAI);
				break;
			}
			JMCIPLKBBGP?.HGOBBLGBMEN();
			JMCIPLKBBGP.HOCNMPINABH(INNMNALACOC.IHCHOJFOAAJ, INNMNALACOC.FJLPDJOIEAI, INNMNALACOC.BOFNDDFNGMD, INNMNALACOC.IGCNNBMKLBP);
			if (INNMNALACOC != null)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(110011u, INNMNALACOC);
				if (!INNMNALACOC.FNHGFHMBMMB)
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(110009u, INNMNALACOC);
					AGMFHEIEBCA();
					JMCIPLKBBGP.MPAMNBNAODP();
				}
				else
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(110010u, INNMNALACOC);
					KFPOCHHBBGD.FPNPPHIPMGF(JLDANEKNAAH: false);
					LNLPANGIKFA lNLPANGIKFA = JMCIPLKBBGP.MHOBDCCLDNA((uint)INNMNALACOC.GLMHFKJLMDP);
					ENEAIGANFGL(lNLPANGIKFA);
					if (lNLPANGIKFA != null && lNLPANGIKFA.FPGEFLMBLHH != null)
					{
						lNLPANGIKFA.FPGEFLMBLHH.CCHJJHCOIJC();
					}
				}
			}
			if (DOPNDNCHIAB)
			{
				BFPDEPBEOAK = JDJLJGMOIPA.k_ClickCard;
				GOALKOILOKP = new KMMNGMKHFMK(INNMNALACOC.IHCHOJFOAAJ, INNMNALACOC.DJMLEGOINFB, INNMNALACOC.GEHDGIPELJC, INNMNALACOC.EGPCDADEGAM, INNMNALACOC.FJLPDJOIEAI, INNMNALACOC.BDCDGEHFBAO, INNMNALACOC.BOHJCMEPBHO, INNMNALACOC.BOFNDDFNGMD, INNMNALACOC.JFFCBKFJCGF, INNMNALACOC.IGCNNBMKLBP, INNMNALACOC.COMJEEKEAMM);
			}
			if (JMCIPLKBBGP != null)
			{
				JMCIPLKBBGP.BDOBNGJPOMN((uint)INNMNALACOC.GLMHFKJLMDP);
			}
			JMCIPLKBBGP.MHCLAGIDEDM = 0u;
		}

		private bool BPENMLNCHLM(NCNLJOAEJGK JCMPGFFGENB, Vector3 OKEJNPGHLKM)
		{
			if (ELMDOAJLKMH)
			{
				return false;
			}
			JMCIPLKBBGP?.CINABJCHLJG();
			LNLPANGIKFA lNLPANGIKFA = JMCIPLKBBGP?.MKHLOGLFHHO((int)JCMPGFFGENB.GPNEDNDNELJ);
			if (lNLPANGIKFA != null && lNLPANGIKFA.IHCHOJFOAAJ > 0 && !lNLPANGIKFA.JLKKIELGBJL)
			{
				KABBBGKDDLF = lNLPANGIKFA;
				PKKGFKOPJAL = null;
				ELMDOAJLKMH = true;
				return true;
			}
			KABBBGKDDLF = null;
			if (BFPDEPBEOAK == JDJLJGMOIPA.k_DragModel)
			{
				EKKANOAKCHD();
			}
			return false;
		}

		private void EPHMCINDDCA(NCNLJOAEJGK JCMPGFFGENB, Vector3 OKEJNPGHLKM)
		{
			if (!ELMDOAJLKMH)
			{
				return;
			}
			if (KABBBGKDDLF != null && BFPDEPBEOAK != JDJLJGMOIPA.k_DragModel)
			{
				EKKANOAKCHD();
				BFPDEPBEOAK = JDJLJGMOIPA.k_DragModel;
				KABBBGKDDLF.FPGEFLMBLHH.OCJHPGDFPFE(IMBDBDFDNLH: true);
			}
			if (BFPDEPBEOAK != JDJLJGMOIPA.k_DragModel)
			{
				return;
			}
			LNLPANGIKFA lNLPANGIKFA = JMCIPLKBBGP?.MKHLOGLFHHO((int)JCMPGFFGENB.GPNEDNDNELJ);
			if (PKKGFKOPJAL != null && (lNLPANGIKFA == null || PKKGFKOPJAL.HBHJPAJAFIH != lNLPANGIKFA.HBHJPAJAFIH))
			{
				PKKGFKOPJAL.FPGEFLMBLHH.FCHGPGONDMM(IMBDBDFDNLH: true);
				PKKGFKOPJAL = null;
			}
			if (PKKGFKOPJAL == null && lNLPANGIKFA != null && KABBBGKDDLF.HBHJPAJAFIH != lNLPANGIKFA.HBHJPAJAFIH && lNLPANGIKFA.IHCHOJFOAAJ > 0)
			{
				PKKGFKOPJAL = lNLPANGIKFA;
				if (KABBBGKDDLF.EJGBKPGIIEP(lNLPANGIKFA))
				{
					PKKGFKOPJAL.FPGEFLMBLHH.FCHGPGONDMM(IMBDBDFDNLH: false);
				}
			}
			bool flag = lNLPANGIKFA != null && lNLPANGIKFA.IHCHOJFOAAJ > 0 && lNLPANGIKFA.HBHJPAJAFIH != KABBBGKDDLF.HBHJPAJAFIH;
			if (lNLPANGIKFA != null && KABBBGKDDLF.EJGBKPGIIEP(lNLPANGIKFA))
			{
				GFNOLBEMIBE.SetActive(flag);
			}
			NCNLJOAEJGK nCNLJOAEJGK = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE((uint)KABBBGKDDLF.HBHJPAJAFIH);
			if (flag)
			{
				GFNOLBEMIBE.transform.position = nCNLJOAEJGK.DNDDFBCEICN;
			}
			ELJKLMOJLME.SetActive(value: true);
			ELJKLMOJLME.transform.position = nCNLJOAEJGK.DNDDFBCEICN;
			Vector3 oAIDLDDMEKA = JCMPGFFGENB.DNDDFBCEICN;
			oAIDLDDMEKA.y += 0.1f;
			OKEJNPGHLKM.y = oAIDLDDMEKA.y;
			KABBBGKDDLF.FPGEFLMBLHH.IKFEKJOELCN(OKEJNPGHLKM, oAIDLDDMEKA);
		}

		public void GNIONKMLMDA(int ADGAEJOCILH)
		{
			NCNLJOAEJGK nCNLJOAEJGK = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE((uint)ADGAEJOCILH);
			LNLPANGIKFA lNLPANGIKFA = JMCIPLKBBGP.MKHLOGLFHHO((int)nCNLJOAEJGK.GPNEDNDNELJ);
			if (lNLPANGIKFA == null)
			{
				return;
			}
			if (lNLPANGIKFA.OJHDNPCFBLE)
			{
				if (PCKHGNPFKOL == null)
				{
					PDOCNHDPILG.DLPJCGHFIBL(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(120183L).NHIJNFCHPLL));
				}
				else if (JMCIPLKBBGP.BOAFHCJJOLN(PCKHGNPFKOL.IHCHOJFOAAJ, PCKHGNPFKOL.LFCGFHACPDA, PCKHGNPFKOL.FJLPDJOIEAI, PCKHGNPFKOL.BDCDGEHFBAO, ADGAEJOCILH))
				{
					CMKNCJEDPFM(nCNLJOAEJGK.DNDDFBCEICN);
					EKKANOAKCHD();
					JMCIPLKBBGP.CINABJCHLJG();
					ENEAIGANFGL(lNLPANGIKFA);
					if (lNLPANGIKFA.FPGEFLMBLHH != null)
					{
						lNLPANGIKFA.FPGEFLMBLHH.CCHJJHCOIJC();
					}
				}
				else
				{
					JMCIPLKBBGP.LFAAKNJGIBL(0, 0uL);
					KFPOCHHBBGD.FPNPPHIPMGF(JLDANEKNAAH: false);
					if (PIDJKDPBMFM != null && PIDJKDPBMFM.FPGEFLMBLHH != null)
					{
						PIDJKDPBMFM.FPGEFLMBLHH.OCJHPGDFPFE(IMBDBDFDNLH: false);
					}
					JMCIPLKBBGP.PHDIPEHCEDD(ADGAEJOCILH);
					JMCIPLKBBGP.LCIMJKKIPFI();
				}
			}
			else if (GOALKOILOKP == null)
			{
				PDOCNHDPILG.DLPJCGHFIBL(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(80333L).NHIJNFCHPLL));
			}
			else if (JMCIPLKBBGP.KIKGMKNFHEH(GOALKOILOKP.IHCHOJFOAAJ, GOALKOILOKP.GLMHFKJLMDP, GOALKOILOKP.GEHDGIPELJC, GOALKOILOKP.EGPCDADEGAM, GOALKOILOKP.FJLPDJOIEAI, GOALKOILOKP.BDCDGEHFBAO, ADGAEJOCILH, DFFDBENJFJD: false, GOALKOILOKP.LMDNLBCMGBO, GOALKOILOKP.BOFNDDFNGMD, GOALKOILOKP.HJAMBANEMFE, GOALKOILOKP.IGCNNBMKLBP, GOALKOILOKP.EHOCPACNPBN))
			{
				CMKNCJEDPFM(nCNLJOAEJGK.DNDDFBCEICN);
				EKKANOAKCHD();
				JMCIPLKBBGP.CINABJCHLJG();
				if (lNLPANGIKFA.FPGEFLMBLHH != null)
				{
					lNLPANGIKFA.FPGEFLMBLHH.CCHJJHCOIJC();
				}
				ENEAIGANFGL(lNLPANGIKFA);
			}
			else
			{
				JMCIPLKBBGP.HOCNMPINABH(0, 0uL);
				KFPOCHHBBGD.FPNPPHIPMGF(JLDANEKNAAH: false);
				if (PIDJKDPBMFM != null && PIDJKDPBMFM.FPGEFLMBLHH != null)
				{
					PIDJKDPBMFM.FPGEFLMBLHH.OCJHPGDFPFE(IMBDBDFDNLH: false);
				}
				JMCIPLKBBGP.PHDIPEHCEDD(ADGAEJOCILH);
				JMCIPLKBBGP.LCIMJKKIPFI();
			}
		}

		private void EJBPEINPAMB(NCNLJOAEJGK JCMPGFFGENB, Vector3 OKEJNPGHLKM)
		{
			if (KABBBGKDDLF == null || BFPDEPBEOAK != JDJLJGMOIPA.k_DragModel)
			{
				return;
			}
			LNLPANGIKFA lNLPANGIKFA = JKMBILFAAED?.MKHLOGLFHHO((int)JCMPGFFGENB.GPNEDNDNELJ);
			if (lNLPANGIKFA != null)
			{
				if (lNLPANGIKFA.IHCHOJFOAAJ == 0)
				{
					lNLPANGIKFA.PJBKOJGDLMI(KABBBGKDDLF);
					KABBBGKDDLF.IHCHOJFOAAJ = 0;
					KABBBGKDDLF.FJLPDJOIEAI = 0uL;
					KABBBGKDDLF.FPGEFLMBLHH = null;
					KABBBGKDDLF.GEHDGIPELJC = 0u;
					KABBBGKDDLF.IGCNNBMKLBP = default;
					KABBBGKDDLF.EHOCPACNPBN = -1;
					CMKNCJEDPFM(JCMPGFFGENB.DNDDFBCEICN);
				}
				else if (lNLPANGIKFA.HBHJPAJAFIH != KABBBGKDDLF.HBHJPAJAFIH)
				{
					if (lNLPANGIKFA.JLKKIELGBJL)
					{
						MFDHMLBHGEE();
					}
					else
					{
						CMKNCJEDPFM(JCMPGFFGENB.DNDDFBCEICN);
						NCNLJOAEJGK nCNLJOAEJGK = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE((uint)KABBBGKDDLF.HBHJPAJAFIH);
						CMKNCJEDPFM(nCNLJOAEJGK.DNDDFBCEICN);
						KABBBGKDDLF.EDMBNADCAFE(lNLPANGIKFA);
					}
				}
			}
			EKKANOAKCHD();
		}

		public void FKCMEHJEFJA(GCGBHHKAGEM INNMNALACOC, NCNLJOAEJGK FEJCMEEHKMA = null)
		{
			if (JMCIPLKBBGP.PENPPFHAHML.KBEGIMBKPDA || INNMNALACOC == null)
			{
				return;
			}
			BACPBJAAMDE bACPBJAAMDE = Singleton<BACPBJAAMDE>.Instance;
			bACPBJAAMDE.IPKFIHBCGGK();
			MLGCBFDMNPA mLGCBFDMNPA = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM;
			OCCNCIAKLBA = new PCPPKIFLAPO(mLGCBFDMNPA.DKOAFMOOAJI, mLGCBFDMNPA.JINMJKMEGOE.CPOBJFOOOEL, mLGCBFDMNPA.NAGCHEHLIDE, mLGCBFDMNPA.PHOLBPNDNGM, mLGCBFDMNPA.PHOLBPNDNGM, null);
			BHCDFCHKNDK = JMCIPLKBBGP.MHOBDCCLDNA((uint)INNMNALACOC.GLMHFKJLMDP);
			KCFEKOJEGGP = ((FEJCMEEHKMA != null) ? FEJCMEEHKMA : Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE((uint)BHCDFCHKNDK.HBHJPAJAFIH));
			int num = 0;
			if (INNMNALACOC.LKMLPPIFJDI != null)
			{
				uint num2 = 0u;
				uint num3 = 0u;
				DNBMAADLBOI dataById = LKPKEOCIFAI.JIMNOFFHLPD.GetDataById(INNMNALACOC.LKMLPPIFJDI.CBLHHMLLKCE);
				if (INNMNALACOC.LKMLPPIFJDI.FIIFNNPEIGF != 0)
				{
					num2 = INNMNALACOC.LKMLPPIFJDI.FIIFNNPEIGF;
					num3 = 0u;
				}
				else
				{
					num2 = INNMNALACOC.OHOBGIGFMNL.FOFDDIEMHCJ;
					num3 = dataById.NJAPFKJDJBP;
				}
				num = KJPIAEMBNHH.FDAKBOHHNLM(num2, num3, DevelopProperty.MaxAp, num3 == 0);
			}
			else
			{
				num = INNMNALACOC.EFKLPICPEEE.IFKDLLGCALO;
			}
			float num4 = (float)num * 0.01f;
			HBHNBFCNGJN(StageSide.Player1, num4, 1, INNMNALACOC);
			OCCNCIAKLBA.POAJLPBEHEC.KAADKPBLKAM(HIKFOFOOKDP);
			bACPBJAAMDE.MOCOIFEIJGH(PJLBEMJEBEL.NormalMoveRange, DKEGFJLECIO.JABLAHHNKDH(), new LAIHGABANDJ(OCCNCIAKLBA), num4, StageSide.Player1);
			bACPBJAAMDE.MAMHCJCILEI(KCFEKOJEGGP, num4);
			bACPBJAAMDE.BDPEEKGNCAP();
		}

		public void ENEAIGANFGL(LNLPANGIKFA NPIMJHPMIDK)
		{
			KPCEMNNNFEL = NPIMJHPMIDK;
		}

		public void AIJNCAPLLCJ(NFIPBFEBNPG INNMNALACOC)
		{
			if (BFPDEPBEOAK == JDJLJGMOIPA.k_DragCard && FIKPHGHNHLD.IHCHOJFOAAJ == INNMNALACOC.IHCHOJFOAAJ && FIKPHGHNHLD.FJLPDJOIEAI == INNMNALACOC.FJLPDJOIEAI)
			{
				EKKANOAKCHD();
			}
		}

		public void GNPFLDOJICG(NCNLJOAEJGK PCFDOHDONMA)
		{
			if (KFPOCHHBBGD != null)
			{
				KFPOCHHBBGD.PPJGFEAOAKE.position = PCFDOHDONMA.DNDDFBCEICN;
				KFPOCHHBBGD.FPNPPHIPMGF(JLDANEKNAAH: true);
			}
		}

		public void EOGHFFGOFGL(NFIPBFEBNPG HPPLJEDHLNE, Vector3 GPAMMKPMLML)
		{
			Singleton<BACPBJAAMDE>.Instance.IPKFIHBCGGK();
			if (BFPDEPBEOAK != JDJLJGMOIPA.k_DragCard || FIKPHGHNHLD.IHCHOJFOAAJ != HPPLJEDHLNE.IHCHOJFOAAJ || FIKPHGHNHLD.FJLPDJOIEAI != HPPLJEDHLNE.FJLPDJOIEAI)
			{
				return;
			}
			NCNLJOAEJGK nCNLJOAEJGK = EICDMFAIOCP.EBENBDHIDGB(GPAMMKPMLML.x, GPAMMKPMLML.y);
			if (JMCIPLKBBGP.BOAFHCJJOLN(HPPLJEDHLNE.IHCHOJFOAAJ, HPPLJEDHLNE.GLMHFKJLMDP, HPPLJEDHLNE.FJLPDJOIEAI, HPPLJEDHLNE.BDCDGEHFBAO, (int)nCNLJOAEJGK.GPNEDNDNELJ))
			{
				CMKNCJEDPFM(nCNLJOAEJGK.DNDDFBCEICN);
				JMCIPLKBBGP.OOBMAFNFHCM();
				if (JMCIPLKBBGP != null)
				{
					NCNLJOAEJGK nCNLJOAEJGK2 = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE(nCNLJOAEJGK.GPNEDNDNELJ);
					KFPOCHHBBGD.PPJGFEAOAKE.position = nCNLJOAEJGK2.DNDDFBCEICN;
					KFPOCHHBBGD.FPNPPHIPMGF(JLDANEKNAAH: true);
					CGBMGEDJEOK.HOJGFFBKCPA(HOIPKAMPPIE);
					JMCIPLKBBGP.MINOJGHKJKJ = 0;
					JMCIPLKBBGP.IDNLMGHNAPG((int)nCNLJOAEJGK.GPNEDNDNELJ, GJFKGJPNCLK: false, HPPLJEDHLNE.IHCHOJFOAAJ, OJHDNPCFBLE: true, HPPLJEDHLNE.FJLPDJOIEAI);
					JMCIPLKBBGP.LFAAKNJGIBL(HPPLJEDHLNE.IHCHOJFOAAJ, HPPLJEDHLNE.FJLPDJOIEAI);
				}
			}
			else if (JMCIPLKBBGP != null)
			{
				JMCIPLKBBGP.LFAAKNJGIBL(0, 0uL);
			}
			EKKANOAKCHD();
		}

		public void BEBHDFJHILB()
		{
			if (KFPOCHHBBGD != null)
			{
				KFPOCHHBBGD.FPNPPHIPMGF(JLDANEKNAAH: false);
			}
			if (PIDJKDPBMFM != null)
			{
				PIDJKDPBMFM.FPGEFLMBLHH.OCJHPGDFPFE(IMBDBDFDNLH: false);
			}
		}

		private void MFDHMLBHGEE()
		{
			PDOCNHDPILG.DLPJCGHFIBL(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(70012L).NHIJNFCHPLL));
		}

		public void PFOGHCAEHNK(NCNLJOAEJGK JCMPGFFGENB)
		{
			Vector3 zero = Vector3.zero;
			Vector2 zero2 = Vector2.zero;
			BACFBOCNJDJ(JCMPGFFGENB, zero, zero2, 1);
		}

		private bool BJIDDINAHEC(NCNLJOAEJGK JCMPGFFGENB, Vector3 OKEJNPGHLKM)
		{
			LNLPANGIKFA lNLPANGIKFA = JKMBILFAAED?.MKHLOGLFHHO((int)JCMPGFFGENB.GPNEDNDNELJ);
			if (lNLPANGIKFA != null && lNLPANGIKFA.IHCHOJFOAAJ > 0 && !lNLPANGIKFA.JLKKIELGBJL)
			{
				KABBBGKDDLF = lNLPANGIKFA;
				PKKGFKOPJAL = null;
				return true;
			}
			KABBBGKDDLF = null;
			if (BFPDEPBEOAK == JDJLJGMOIPA.k_DragModel)
			{
				EKKANOAKCHD();
			}
			return false;
		}

		private NCNLJOAEJGK EBENBDHIDGB(float EBOIDJCFPPC, float PGMNEDAHJNO, out Vector3 OPADFCOKLIM)
		{
			_ = 7;
			/*Error near IL_0001: Invalid field token*/;
		}

		public void FKCMEHJEFJA(GEDOJPFMCMG IOJPEFJHEJM, int ADGAEJOCILH)
		{
			if (IOJPEFJHEJM is HCMEGELGGDA hCMEGELGGDA)
			{
				BACPBJAAMDE bACPBJAAMDE = Singleton<BACPBJAAMDE>.Instance;
				bACPBJAAMDE.IPKFIHBCGGK();
				MLGCBFDMNPA mLGCBFDMNPA = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM;
				OCCNCIAKLBA = new PCPPKIFLAPO(MCFCFONAKIL: mLGCBFDMNPA.JINMJKMEGOE.HEKPCLACADD(IOJPEFJHEJM), KKOLLPKGODG: mLGCBFDMNPA.DKOAFMOOAJI, IODBNOAGLBD: mLGCBFDMNPA.NAGCHEHLIDE, OJKFMPJFNOO: mLGCBFDMNPA.PHOLBPNDNGM, MJIFPMNEEHI: mLGCBFDMNPA.PHOLBPNDNGM, AGFOOEIJDHF: hCMEGELGGDA);
				float num = (float)IOJPEFJHEJM.MDOEPDEILIN.JOKJKBCBJAG(DevelopProperty.MaxAp, false) * 0.01f;
				HBHNBFCNGJN(num, hCMEGELGGDA);
				OCCNCIAKLBA.POAJLPBEHEC.KAADKPBLKAM(HIKFOFOOKDP);
				bACPBJAAMDE.MOCOIFEIJGH(PJLBEMJEBEL.NormalMoveRange, DKEGFJLECIO.JABLAHHNKDH(), new LAIHGABANDJ(OCCNCIAKLBA), num, IOJPEFJHEJM.HPMLIOLJFFH);
				bACPBJAAMDE.MAMHCJCILEI(IOJPEFJHEJM.BHHDFGNPJGE, num);
				bACPBJAAMDE.BDPEEKGNCAP();
			}
		}

		public void IFDOLALENLD()
		{
			GOALKOILOKP = null;
		}

		public void AKACFDCEELM()
		{
			if (EICDMFAIOCP != null)
			{
				EICDMFAIOCP.DACBMJGCAPK();
			}
		}

		public void HINDCLPAEJI(ulong FJLPDJOIEAI, int GLMHFKJLMDP)
		{
			if (JMCIPLKBBGP.FNCKFIOCGON(GLMHFKJLMDP, out var DCAPJGFNDFA))
			{
				MonoSingleton<EmbattleCameraController>.IMEHFOJFKKB.EDGPPNINPBK((uint)DCAPJGFNDFA.HBHJPAJAFIH);
				EKKANOAKCHD();
				BFPDEPBEOAK = JDJLJGMOIPA.k_ClickModel;
				PIDJKDPBMFM = DCAPJGFNDFA;
				JMCIPLKBBGP.HOCNMPINABH(GLMHFKJLMDP, FJLPDJOIEAI);
			}
		}

		public void AIJNCAPLLCJ(GCGBHHKAGEM INNMNALACOC)
		{
			if (BFPDEPBEOAK == JDJLJGMOIPA.k_DragCard && MHPEGGDADHP.IHCHOJFOAAJ == INNMNALACOC.IHCHOJFOAAJ && MHPEGGDADHP.FJLPDJOIEAI == INNMNALACOC.FJLPDJOIEAI)
			{
				LNLPANGIKFA lNLPANGIKFA = JMCIPLKBBGP.MHOBDCCLDNA((uint)INNMNALACOC.GLMHFKJLMDP);
				if (lNLPANGIKFA != null && lNLPANGIKFA.FPGEFLMBLHH != null)
				{
					lNLPANGIKFA.FPGEFLMBLHH.NLJCOKAEMOP();
				}
				JMCIPLKBBGP.NIDGPLPLCFC();
				EKKANOAKCHD();
			}
		}

		public void DKJKCHGCELE(GCGBHHKAGEM INNMNALACOC, bool DOPNDNCHIAB)
		{
			EKKANOAKCHD();
			JMCIPLKBBGP.DGAFFKNNKAC.NHDMAFCHFIK(INNMNALACOC.IHCHOJFOAAJ, INNMNALACOC.FJLPDJOIEAI);
			JMCIPLKBBGP.HOCNMPINABH(INNMNALACOC.IHCHOJFOAAJ, INNMNALACOC.FJLPDJOIEAI, INNMNALACOC.BOFNDDFNGMD, INNMNALACOC.IGCNNBMKLBP);
			if (DOPNDNCHIAB)
			{
				BFPDEPBEOAK = JDJLJGMOIPA.k_ClickCard;
				GOALKOILOKP = new KMMNGMKHFMK(INNMNALACOC.IHCHOJFOAAJ, INNMNALACOC.DJMLEGOINFB, INNMNALACOC.GEHDGIPELJC, INNMNALACOC.EGPCDADEGAM, INNMNALACOC.FJLPDJOIEAI, INNMNALACOC.BDCDGEHFBAO, INNMNALACOC.BOHJCMEPBHO, INNMNALACOC.BOFNDDFNGMD, INNMNALACOC.JFFCBKFJCGF, INNMNALACOC.IGCNNBMKLBP, INNMNALACOC.COMJEEKEAMM);
				FKCMEHJEFJA(INNMNALACOC);
			}
			if (JMCIPLKBBGP != null)
			{
				JMCIPLKBBGP.JHLLFAGKPDO((uint)INNMNALACOC.GLMHFKJLMDP);
			}
		}

		public void EKKANOAKCHD()
		{
			AGMFHEIEBCA();
			switch (BFPDEPBEOAK)
			{
			case JDJLJGMOIPA.k_DragCard:
				JMCIPLKBBGP?.DHDOCBCHOHP();
				JKMBILFAAED?.DHDOCBCHOHP();
				MHPEGGDADHP = null;
				GLIOENECPFO = null;
				INIAADKJLFM?.FCHGPGONDMM(IMBDBDFDNLH: false);
				JMCIPLKBBGP?.DGAFFKNNKAC.NHDMAFCHFIK(0, 0uL);
				break;
			case JDJLJGMOIPA.k_ClickCard:
				JMCIPLKBBGP?.DHDOCBCHOHP();
				GOALKOILOKP = null;
				PCKHGNPFKOL = null;
				JMCIPLKBBGP?.DGAFFKNNKAC.NHDMAFCHFIK(0, 0uL);
				if (JMCIPLKBBGP != null && JMCIPLKBBGP.PENPPFHAHML.LHOCMAKAKIC)
				{
					JMCIPLKBBGP?.GCIIHOAGMHH.NHDMAFCHFIK(0, 0uL);
				}
				break;
			case JDJLJGMOIPA.k_DragModel:
				JMCIPLKBBGP?.DHDOCBCHOHP(NINHIAKHIOK: true);
				JKMBILFAAED?.DHDOCBCHOHP();
				KABBBGKDDLF = null;
				PKKGFKOPJAL = null;
				ELJKLMOJLME?.SetActive(value: false);
				GFNOLBEMIBE?.SetActive(value: false);
				JMCIPLKBBGP?.DGAFFKNNKAC.NHDMAFCHFIK(0, 0uL);
				break;
			case JDJLJGMOIPA.k_ClickModel:
				JMCIPLKBBGP?.DHDOCBCHOHP();
				JKMBILFAAED?.DHDOCBCHOHP();
				PIDJKDPBMFM = null;
				break;
			}
			BFPDEPBEOAK = JDJLJGMOIPA.k_None;
		}

		public DIBGEDDONGB()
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

		public void DKJKCHGCELE(GCGBHHKAGEM INNMNALACOC)
		{
			EKKANOAKCHD();
			if (JMCIPLKBBGP != null)
			{
				JMCIPLKBBGP.JHLLFAGKPDO((uint)INNMNALACOC.GLMHFKJLMDP);
			}
		}

		public void IIPHIGKJJCE()
		{
			if (KFPOCHHBBGD != null)
			{
				KFPOCHHBBGD.FPNPPHIPMGF(JLDANEKNAAH: false);
			}
		}

		private bool CPODLHCKPID(Vector2 IBJMGFFGNOP, out HCNKHJLGEFJ LMCLLHKLKJH)
		{
			if (KBEBLHEANKM.ACKGOLJHOED(OFMKJKAFLOP.NKAPEHMHMDB, IBJMGFFGNOP, 10000f, KBEBLHEANKM.KAELPOHMDKC(), out var PFMMHOHNIAA))
			{
				if (JMCIPLKBBGP != null && JMCIPLKBBGP.PCBOCHMCEMI.TryGetValue(PFMMHOHNIAA.collider, out LMCLLHKLKJH))
				{
					return true;
				}
				if (JKMBILFAAED != null && JKMBILFAAED.PCBOCHMCEMI.TryGetValue(PFMMHOHNIAA.collider, out LMCLLHKLKJH))
				{
					return true;
				}
			}
			LMCLLHKLKJH = null;
			return false;
		}

		public void CIAHFKCJDGE(DNJBEJGCEKM IHIJNGMLPPK)
		{
			Vector2 iBJMGFFGNOP = (Vector2)IHIJNGMLPPK.PGLIFEADPLM;
			NCNLJOAEJGK jCMPGFFGENB = EBENBDHIDGB(iBJMGFFGNOP.x, iBJMGFFGNOP.y, out var OPADFCOKLIM);
			BACFBOCNJDJ(jCMPGFFGENB, OPADFCOKLIM, iBJMGFFGNOP, 1);
		}

		private void HBHNBFCNGJN(StageSide JHFANBOIACB, float DPMJPOOHALF, int MICLJJNHJEA, GCGBHHKAGEM INNMNALACOC)
		{
			HIKFOFOOKDP.HPMLIOLJFFH = JHFANBOIACB;
			HIKFOFOOKDP.OGCNGGFPIIO = KCFEKOJEGGP;
			HIKFOFOOKDP.PEOKNHPKIKC = fix64.MEKONCAOKFG(DPMJPOOHALF);
			HIKFOFOOKDP.AENAHKGIEBP = 1u;
			HIKFOFOOKDP.JJFJOECBHPM = ((INNMNALACOC.LKMLPPIFJDI != null && INNMNALACOC.LKMLPPIFJDI.NGEFGCMFDEP != 0) ? ((KKKHLGEPPEJ)INNMNALACOC.LKMLPPIFJDI.NGEFGCMFDEP) : INNMNALACOC.OHOBGIGFMNL.JJFJOECBHPM);
			HIKFOFOOKDP.MJKKDIJGFNA = (PNPHCOMDJDL)((INNMNALACOC.LKMLPPIFJDI != null && INNMNALACOC.LKMLPPIFJDI.NGEHLFJDLCG != 0) ? INNMNALACOC.LKMLPPIFJDI.NGEHLFJDLCG : INNMNALACOC.OHOBGIGFMNL.NGEHLFJDLCG);
		}

		public void ACKHELIEMDB(NFIPBFEBNPG INNMNALACOC, bool DOPNDNCHIAB)
		{
			EKKANOAKCHD();
			JMCIPLKBBGP.GCIIHOAGMHH.NHDMAFCHFIK(INNMNALACOC.IHCHOJFOAAJ, INNMNALACOC.FJLPDJOIEAI);
			JMCIPLKBBGP.LFAAKNJGIBL(INNMNALACOC.IHCHOJFOAAJ, INNMNALACOC.FJLPDJOIEAI);
			if (DOPNDNCHIAB)
			{
				BFPDEPBEOAK = JDJLJGMOIPA.k_ClickCard;
				PCKHGNPFKOL = new PKGHKMBFIKO(INNMNALACOC.IHCHOJFOAAJ, INNMNALACOC.GLMHFKJLMDP, INNMNALACOC.FJLPDJOIEAI, INNMNALACOC.BDCDGEHFBAO);
			}
			LNLPANGIKFA lNLPANGIKFA = JMCIPLKBBGP.MHOBDCCLDNA((uint)INNMNALACOC.IHCHOJFOAAJ);
			ENEAIGANFGL(lNLPANGIKFA);
			if (lNLPANGIKFA != null && lNLPANGIKFA.FPGEFLMBLHH != null)
			{
				KFPOCHHBBGD.FPNPPHIPMGF(JLDANEKNAAH: false);
				lNLPANGIKFA.FPGEFLMBLHH.CCHJJHCOIJC();
			}
			if (JMCIPLKBBGP != null)
			{
				JMCIPLKBBGP.BDOBNGJPOMN((uint)INNMNALACOC.IHCHOJFOAAJ, OJHDNPCFBLE: true);
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(110014u, INNMNALACOC);
			if (INNMNALACOC.FNHGFHMBMMB)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(110013u, INNMNALACOC);
			}
			else
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(110012u, INNMNALACOC);
			}
			JMCIPLKBBGP.MHCLAGIDEDM = 0u;
		}

		private void BACFBOCNJDJ(NCNLJOAEJGK JCMPGFFGENB, Vector3 OKEJNPGHLKM, Vector2 IBJMGFFGNOP, int CKBONDGEPOG)
		{
			AGMFHEIEBCA();
			if (JMCIPLKBBGP.PENPPFHAHML.HNJIBCAJCLP)
			{
				Singleton<BACPBJAAMDE>.Instance.IPKFIHBCGGK();
				return;
			}
			JMCIPLKBBGP?.HGOBBLGBMEN();
			PJMCJFAEDFP pJMCJFAEDFP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.HEKPCLACADD(JCMPGFFGENB);
			KCNALCBOMGF jMCIPLKBBGP;
			if (JCMPGFFGENB != null && pJMCJFAEDFP.NDINPIDCIKK(JCMPGFFGENB) && pJMCJFAEDFP.BJLHJLFKMMM(JCMPGFFGENB) && (jMCIPLKBBGP = JMCIPLKBBGP) != null && jMCIPLKBBGP.MINOJGHKJKJ != JCMPGFFGENB.GPNEDNDNELJ && jMCIPLKBBGP.MHCLAGIDEDM != JCMPGFFGENB.GPNEDNDNELJ)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(101107u, (int)JCMPGFFGENB.GPNEDNDNELJ, JCMPGFFGENB);
				Singleton<MessageSystemEx>.Instance.SendMessage(101152u, JCMPGFFGENB.GPNEDNDNELJ, JCMPGFFGENB);
				Singleton<MessageSystemEx>.Instance.SendMessage(101216u, JCMPGFFGENB.GPNEDNDNELJ);
				Singleton<BACPBJAAMDE>.Instance.INOMJMFDGCF(JCMPGFFGENB);
			}
			if (JCMPGFFGENB != null && JMCIPLKBBGP != null)
			{
				LNLPANGIKFA lNLPANGIKFA = JMCIPLKBBGP.MKHLOGLFHHO((int)JCMPGFFGENB.GPNEDNDNELJ);
				if (lNLPANGIKFA != null && lNLPANGIKFA.GLMHFKJLMDP != 0)
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(101181u, JCMPGFFGENB.GPNEDNDNELJ, (long)lNLPANGIKFA.GLMHFKJLMDP);
				}
				else
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(101180u, JCMPGFFGENB.GPNEDNDNELJ);
				}
			}
			if (Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<OEDHFKOHAFO>(LODPNJFOIBN.RoleInfoCtrl, KOOODOBOGBA.OFPKOLFGBEM.BattleUI) != null)
			{
				Singleton<BACPBJAAMDE>.Instance.GALBCODFEAH();
				Singleton<BACPBJAAMDE>.Instance.IPKFIHBCGGK();
				return;
			}
			HCMEGELGGDA iOJPEFJHEJM = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.OPBKGIGJJMN(JCMPGFFGENB) as HCMEGELGGDA;
			if ((JMCIPLKBBGP.FCJNLCAOIJD.TryGetValue((int)JCMPGFFGENB.GPNEDNDNELJ, out var value) || CPODLHCKPID(IBJMGFFGNOP, out value)) && value != null && value.HIOKPOJAHFK && value.IOJPEFJHEJM != null)
			{
				if (JMCIPLKBBGP.MHCLAGIDEDM == JCMPGFFGENB.GPNEDNDNELJ)
				{
					return;
				}
				Singleton<BACPBJAAMDE>.Instance.IPKFIHBCGGK(IBMDHCFIMDO: false);
				if (JCMPGFFGENB != null)
				{
					JMCIPLKBBGP.JBDKOPJBKOI(JCMPGFFGENB);
				}
				EKKANOAKCHD();
				if (JMCIPLKBBGP.PENPPFHAHML.HEEEHILNFCA != 0)
				{
					CGBMGEDJEOK.HOJGFFBKCPA(HOIPKAMPPIE);
					JMCIPLKBBGP.JJHIHFOBKEL(value, iOJPEFJHEJM);
				}
				else
				{
					CGBMGEDJEOK.HOJGFFBKCPA(HOIPKAMPPIE);
					if (value.CPJBHLEOBAH.KBLLNLBLJMG)
					{
						JMCIPLKBBGP.JJHIHFOBKEL(value, iOJPEFJHEJM);
					}
					else
					{
						JMCIPLKBBGP.HMMLGNGIBMB(value);
					}
					Singleton<MessageSystemEx>.Instance.SendMessage(101198u, null);
					Singleton<MessageSystemEx>.Instance.SendMessage(101199u, value.IOJPEFJHEJM.GPNEDNDNELJ);
				}
				JMCIPLKBBGP.MINOJGHKJKJ = 0;
				JMCIPLKBBGP.MHCLAGIDEDM = JCMPGFFGENB.GPNEDNDNELJ;
				KFPOCHHBBGD.FPNPPHIPMGF(JLDANEKNAAH: false);
				Singleton<BACPBJAAMDE>.Instance.GALBCODFEAH();
				JMCIPLKBBGP.LAPJKEEMGFK();
				if (value.IOJPEFJHEJM != null)
				{
					FKCMEHJEFJA(value.IOJPEFJHEJM, (int)JCMPGFFGENB.GPNEDNDNELJ);
					JMCIPLKBBGP.OADCMLLAAHM(value.IOJPEFJHEJM);
				}
				return;
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(101198u, null);
			bool flag = false;
			JMCIPLKBBGP.MHCLAGIDEDM = 0u;
			LNLPANGIKFA lNLPANGIKFA2 = JMCIPLKBBGP.MKHLOGLFHHO((int)JCMPGFFGENB.GPNEDNDNELJ);
			if (lNLPANGIKFA2 != null)
			{
				if (BFPDEPBEOAK == JDJLJGMOIPA.k_ClickCard)
				{
					if (JMCIPLKBBGP != null)
					{
						Singleton<BACPBJAAMDE>.Instance.GALBCODFEAH();
						if (lNLPANGIKFA2.OJHDNPCFBLE)
						{
							if (lNLPANGIKFA2.IHCHOJFOAAJ > 0)
							{
								JMCIPLKBBGP.LFAAKNJGIBL(lNLPANGIKFA2.IHCHOJFOAAJ, lNLPANGIKFA2.FJLPDJOIEAI);
								NCNLJOAEJGK nCNLJOAEJGK = pJMCJFAEDFP.EFNOKNLJFLE((uint)lNLPANGIKFA2.HBHJPAJAFIH);
								KFPOCHHBBGD.PPJGFEAOAKE.position = nCNLJOAEJGK.DNDDFBCEICN;
								KFPOCHHBBGD.FPNPPHIPMGF(JLDANEKNAAH: true);
								CGBMGEDJEOK.HOJGFFBKCPA(HOIPKAMPPIE);
								JMCIPLKBBGP.IDNLMGHNAPG(lNLPANGIKFA2.HBHJPAJAFIH, GJFKGJPNCLK: false, lNLPANGIKFA2.IHCHOJFOAAJ, OJHDNPCFBLE: true, lNLPANGIKFA2.FJLPDJOIEAI, lNLPANGIKFA2.MICMLONKFJF, lNLPANGIKFA2.IGCNNBMKLBP);
								lNLPANGIKFA2.FPGEFLMBLHH.OCJHPGDFPFE(IMBDBDFDNLH: true);
								lNLPANGIKFA2.FPGEFLMBLHH?.AMKNLFKIFDO(PEJCAMCAJGM.eEmbattleClickRole);
								ENEAIGANFGL(lNLPANGIKFA2);
								if (lNLPANGIKFA2 != null && lNLPANGIKFA2.FPGEFLMBLHH != null)
								{
									lNLPANGIKFA2.FPGEFLMBLHH.CCHJJHCOIJC();
								}
							}
							else if (lNLPANGIKFA2.CBNJMJAHHIO > JMCIPLKBBGP.PENPPFHAHML.MMFBNLFIBAC)
							{
								PDOCNHDPILG.DLPJCGHFIBL("地格未解锁，地图" + lNLPANGIKFA2.CBNJMJAHHIO + "级解锁");
							}
							else
							{
								Singleton<BACPBJAAMDE>.Instance.IPKFIHBCGGK(IBMDHCFIMDO: false);
								if (JCMPGFFGENB != null)
								{
									JMCIPLKBBGP.JBDKOPJBKOI(JCMPGFFGENB);
								}
								BFPDEPBEOAK = JDJLJGMOIPA.k_SelectGrid;
								NCNLJOAEJGK nCNLJOAEJGK2 = pJMCJFAEDFP.EFNOKNLJFLE((uint)lNLPANGIKFA2.HBHJPAJAFIH);
								KFPOCHHBBGD.PPJGFEAOAKE.position = nCNLJOAEJGK2.DNDDFBCEICN;
								KFPOCHHBBGD.FPNPPHIPMGF(JLDANEKNAAH: true);
								CGBMGEDJEOK.HOJGFFBKCPA(HOIPKAMPPIE);
								JMCIPLKBBGP.IDNLMGHNAPG(lNLPANGIKFA2.HBHJPAJAFIH, GJFKGJPNCLK: true, 0, OJHDNPCFBLE: true, 0uL);
							}
							return;
						}
						if (lNLPANGIKFA2.IHCHOJFOAAJ > 0)
						{
							if (!lNLPANGIKFA2.JLKKIELGBJL)
							{
								BFPDEPBEOAK = JDJLJGMOIPA.k_ClickModel;
								PIDJKDPBMFM = lNLPANGIKFA2;
							}
							JMCIPLKBBGP.HOCNMPINABH(lNLPANGIKFA2.IHCHOJFOAAJ, lNLPANGIKFA2.FJLPDJOIEAI, lNLPANGIKFA2.MICMLONKFJF, lNLPANGIKFA2.IGCNNBMKLBP);
							if (JMCIPLKBBGP != null)
							{
								NCNLJOAEJGK nCNLJOAEJGK3 = pJMCJFAEDFP.EFNOKNLJFLE((uint)lNLPANGIKFA2.HBHJPAJAFIH);
								KFPOCHHBBGD.PPJGFEAOAKE.position = nCNLJOAEJGK3.DNDDFBCEICN;
								KFPOCHHBBGD.FPNPPHIPMGF(JLDANEKNAAH: true);
								CGBMGEDJEOK.HOJGFFBKCPA(HOIPKAMPPIE);
								lNLPANGIKFA2.FPGEFLMBLHH?.AMKNLFKIFDO(PEJCAMCAJGM.eEmbattleClickRole);
								JMCIPLKBBGP.IDNLMGHNAPG(lNLPANGIKFA2.HBHJPAJAFIH, GJFKGJPNCLK: false, lNLPANGIKFA2.IHCHOJFOAAJ, OJHDNPCFBLE: false, lNLPANGIKFA2.FJLPDJOIEAI, lNLPANGIKFA2.MICMLONKFJF, lNLPANGIKFA2.IGCNNBMKLBP);
								lNLPANGIKFA2.FPGEFLMBLHH.OCJHPGDFPFE(IMBDBDFDNLH: true);
								ENEAIGANFGL(lNLPANGIKFA2);
								if (lNLPANGIKFA2 != null && lNLPANGIKFA2.FPGEFLMBLHH != null)
								{
									lNLPANGIKFA2.FPGEFLMBLHH.CCHJJHCOIJC();
								}
								return;
							}
						}
						else if (JMCIPLKBBGP != null)
						{
							Singleton<BACPBJAAMDE>.Instance.IPKFIHBCGGK(IBMDHCFIMDO: false);
							if (JCMPGFFGENB != null)
							{
								JMCIPLKBBGP.JBDKOPJBKOI(JCMPGFFGENB);
							}
							BFPDEPBEOAK = JDJLJGMOIPA.k_SelectGrid;
							NCNLJOAEJGK nCNLJOAEJGK4 = pJMCJFAEDFP.EFNOKNLJFLE((uint)lNLPANGIKFA2.HBHJPAJAFIH);
							KFPOCHHBBGD.PPJGFEAOAKE.position = nCNLJOAEJGK4.DNDDFBCEICN;
							KFPOCHHBBGD.FPNPPHIPMGF(JLDANEKNAAH: true);
							CGBMGEDJEOK.HOJGFFBKCPA(HOIPKAMPPIE);
							JMCIPLKBBGP.IDNLMGHNAPG(lNLPANGIKFA2.HBHJPAJAFIH, GJFKGJPNCLK: true, 0, OJHDNPCFBLE: false, 0uL);
							return;
						}
					}
					else
					{
						if (lNLPANGIKFA2.OJHDNPCFBLE)
						{
							JMCIPLKBBGP.BOAFHCJJOLN(PCKHGNPFKOL.IHCHOJFOAAJ, PCKHGNPFKOL.LFCGFHACPDA, PCKHGNPFKOL.FJLPDJOIEAI, PCKHGNPFKOL.BDCDGEHFBAO, lNLPANGIKFA2.HBHJPAJAFIH);
						}
						else
						{
							JMCIPLKBBGP.KIKGMKNFHEH(GOALKOILOKP.IHCHOJFOAAJ, GOALKOILOKP.GLMHFKJLMDP, 0u, GOALKOILOKP.EGPCDADEGAM, GOALKOILOKP.FJLPDJOIEAI, GOALKOILOKP.BDCDGEHFBAO, lNLPANGIKFA2.HBHJPAJAFIH);
						}
						CMKNCJEDPFM(JCMPGFFGENB.DNDDFBCEICN);
						EKKANOAKCHD();
						JMCIPLKBBGP.CINABJCHLJG();
					}
				}
				else if (BFPDEPBEOAK == JDJLJGMOIPA.k_ClickModel)
				{
					lNLPANGIKFA2.FPGEFLMBLHH?.AMKNLFKIFDO(PEJCAMCAJGM.eEmbattleClickRole);
					if (lNLPANGIKFA2.JLKKIELGBJL)
					{
						MFDHMLBHGEE();
						return;
					}
					if (JCMPGFFGENB.GPNEDNDNELJ != PIDJKDPBMFM.HBHJPAJAFIH)
					{
						if (JMCIPLKBBGP != null)
						{
							if (lNLPANGIKFA2.IHCHOJFOAAJ > 0)
							{
								BFPDEPBEOAK = JDJLJGMOIPA.k_ClickModel;
								if (PIDJKDPBMFM.FPGEFLMBLHH != null)
								{
									PIDJKDPBMFM.FPGEFLMBLHH.OCJHPGDFPFE(IMBDBDFDNLH: false);
								}
								PIDJKDPBMFM = lNLPANGIKFA2;
								if (lNLPANGIKFA2.OJHDNPCFBLE)
								{
									JMCIPLKBBGP.LFAAKNJGIBL(PIDJKDPBMFM.IHCHOJFOAAJ, PIDJKDPBMFM.FJLPDJOIEAI);
								}
								else
								{
									JMCIPLKBBGP.HOCNMPINABH(PIDJKDPBMFM.IHCHOJFOAAJ, PIDJKDPBMFM.FJLPDJOIEAI, PIDJKDPBMFM.MICMLONKFJF, PIDJKDPBMFM.IGCNNBMKLBP);
								}
								NCNLJOAEJGK nCNLJOAEJGK5 = pJMCJFAEDFP.EFNOKNLJFLE((uint)lNLPANGIKFA2.HBHJPAJAFIH);
								KFPOCHHBBGD.PPJGFEAOAKE.position = nCNLJOAEJGK5.DNDDFBCEICN;
								KFPOCHHBBGD.FPNPPHIPMGF(JLDANEKNAAH: true);
								CGBMGEDJEOK.HOJGFFBKCPA(HOIPKAMPPIE);
								JMCIPLKBBGP.IDNLMGHNAPG(lNLPANGIKFA2.HBHJPAJAFIH, GJFKGJPNCLK: false, lNLPANGIKFA2.IHCHOJFOAAJ, lNLPANGIKFA2.OJHDNPCFBLE, lNLPANGIKFA2.FJLPDJOIEAI, lNLPANGIKFA2.MICMLONKFJF, lNLPANGIKFA2.IGCNNBMKLBP);
							}
							else
							{
								if (PIDJKDPBMFM.FPGEFLMBLHH != null)
								{
									PIDJKDPBMFM.FPGEFLMBLHH.OCJHPGDFPFE(IMBDBDFDNLH: false);
								}
								BFPDEPBEOAK = JDJLJGMOIPA.k_SelectGrid;
								NCNLJOAEJGK nCNLJOAEJGK6 = pJMCJFAEDFP.EFNOKNLJFLE((uint)lNLPANGIKFA2.HBHJPAJAFIH);
								KFPOCHHBBGD.PPJGFEAOAKE.position = nCNLJOAEJGK6.DNDDFBCEICN;
								KFPOCHHBBGD.FPNPPHIPMGF(JLDANEKNAAH: true);
								CGBMGEDJEOK.HOJGFFBKCPA(HOIPKAMPPIE);
								JMCIPLKBBGP.IDNLMGHNAPG(lNLPANGIKFA2.HBHJPAJAFIH, GJFKGJPNCLK: true, 0, lNLPANGIKFA2.OJHDNPCFBLE, 0uL);
							}
							return;
						}
						CMKNCJEDPFM(JCMPGFFGENB.DNDDFBCEICN);
						NCNLJOAEJGK nCNLJOAEJGK7 = pJMCJFAEDFP.EFNOKNLJFLE((uint)PIDJKDPBMFM.HBHJPAJAFIH);
						CMKNCJEDPFM(nCNLJOAEJGK7.DNDDFBCEICN);
						PIDJKDPBMFM.EDMBNADCAFE(lNLPANGIKFA2);
						JMCIPLKBBGP.CINABJCHLJG();
					}
					else
					{
						flag = true;
						if (lNLPANGIKFA2.OJHDNPCFBLE)
						{
							JMCIPLKBBGP.LFAAKNJGIBL(PIDJKDPBMFM.IHCHOJFOAAJ, PIDJKDPBMFM.FJLPDJOIEAI);
						}
						else
						{
							JMCIPLKBBGP.HOCNMPINABH(PIDJKDPBMFM.IHCHOJFOAAJ, PIDJKDPBMFM.FJLPDJOIEAI, PIDJKDPBMFM.MICMLONKFJF, PIDJKDPBMFM.IGCNNBMKLBP);
						}
						if (JMCIPLKBBGP != null)
						{
							NCNLJOAEJGK nCNLJOAEJGK8 = pJMCJFAEDFP.EFNOKNLJFLE((uint)lNLPANGIKFA2.HBHJPAJAFIH);
							KFPOCHHBBGD.PPJGFEAOAKE.position = nCNLJOAEJGK8.DNDDFBCEICN;
							KFPOCHHBBGD.FPNPPHIPMGF(JLDANEKNAAH: true);
							CGBMGEDJEOK.HOJGFFBKCPA(HOIPKAMPPIE);
							JMCIPLKBBGP.IDNLMGHNAPG(lNLPANGIKFA2.HBHJPAJAFIH, GJFKGJPNCLK: false, lNLPANGIKFA2.IHCHOJFOAAJ, lNLPANGIKFA2.OJHDNPCFBLE, lNLPANGIKFA2.FJLPDJOIEAI, lNLPANGIKFA2.MICMLONKFJF, lNLPANGIKFA2.IGCNNBMKLBP);
							return;
						}
					}
					EKKANOAKCHD();
				}
				else if (BFPDEPBEOAK == JDJLJGMOIPA.k_None || BFPDEPBEOAK == JDJLJGMOIPA.k_SelectGrid)
				{
					Singleton<BACPBJAAMDE>.Instance.GALBCODFEAH();
					if (lNLPANGIKFA2.IHCHOJFOAAJ > 0)
					{
						if (!lNLPANGIKFA2.JLKKIELGBJL)
						{
							BFPDEPBEOAK = JDJLJGMOIPA.k_ClickModel;
							PIDJKDPBMFM = lNLPANGIKFA2;
							lNLPANGIKFA2.FPGEFLMBLHH.OCJHPGDFPFE(IMBDBDFDNLH: true);
						}
						flag = true;
						if (lNLPANGIKFA2.OJHDNPCFBLE)
						{
							JMCIPLKBBGP.LFAAKNJGIBL(lNLPANGIKFA2.IHCHOJFOAAJ, lNLPANGIKFA2.FJLPDJOIEAI);
						}
						else
						{
							JMCIPLKBBGP.HOCNMPINABH(lNLPANGIKFA2.IHCHOJFOAAJ, lNLPANGIKFA2.FJLPDJOIEAI, lNLPANGIKFA2.MICMLONKFJF, lNLPANGIKFA2.IGCNNBMKLBP);
						}
						if (JMCIPLKBBGP != null)
						{
							NCNLJOAEJGK nCNLJOAEJGK9 = pJMCJFAEDFP.EFNOKNLJFLE((uint)lNLPANGIKFA2.HBHJPAJAFIH);
							KFPOCHHBBGD.PPJGFEAOAKE.position = nCNLJOAEJGK9.DNDDFBCEICN;
							KFPOCHHBBGD.FPNPPHIPMGF(JLDANEKNAAH: true);
							CGBMGEDJEOK.HOJGFFBKCPA(HOIPKAMPPIE);
							JMCIPLKBBGP.IDNLMGHNAPG(lNLPANGIKFA2.HBHJPAJAFIH, GJFKGJPNCLK: false, lNLPANGIKFA2.IHCHOJFOAAJ, lNLPANGIKFA2.OJHDNPCFBLE, lNLPANGIKFA2.FJLPDJOIEAI, lNLPANGIKFA2.MICMLONKFJF, lNLPANGIKFA2.IGCNNBMKLBP);
							lNLPANGIKFA2.FPGEFLMBLHH.OCJHPGDFPFE(IMBDBDFDNLH: true);
							lNLPANGIKFA2.FPGEFLMBLHH.AMKNLFKIFDO(PEJCAMCAJGM.eEmbattleClickRole);
							ENEAIGANFGL(lNLPANGIKFA2);
							if (lNLPANGIKFA2 != null && lNLPANGIKFA2.FPGEFLMBLHH != null)
							{
								lNLPANGIKFA2.FPGEFLMBLHH.CCHJJHCOIJC();
							}
							return;
						}
					}
					else if (JMCIPLKBBGP != null)
					{
						if (lNLPANGIKFA2.OJHDNPCFBLE && lNLPANGIKFA2.CBNJMJAHHIO > JMCIPLKBBGP.PENPPFHAHML.MMFBNLFIBAC)
						{
							PDOCNHDPILG.DLPJCGHFIBL("地格未解锁，地图" + lNLPANGIKFA2.CBNJMJAHHIO + "级解锁");
							return;
						}
						BFPDEPBEOAK = JDJLJGMOIPA.k_SelectGrid;
						NCNLJOAEJGK nCNLJOAEJGK10 = pJMCJFAEDFP.EFNOKNLJFLE((uint)lNLPANGIKFA2.HBHJPAJAFIH);
						KFPOCHHBBGD.PPJGFEAOAKE.position = nCNLJOAEJGK10.DNDDFBCEICN;
						KFPOCHHBBGD.FPNPPHIPMGF(JLDANEKNAAH: true);
						CGBMGEDJEOK.HOJGFFBKCPA(HOIPKAMPPIE);
						JMCIPLKBBGP.IDNLMGHNAPG(lNLPANGIKFA2.HBHJPAJAFIH, GJFKGJPNCLK: true, 0, lNLPANGIKFA2.OJHDNPCFBLE, 0uL);
						return;
					}
				}
				else
				{
					EKKANOAKCHD();
				}
				JMCIPLKBBGP.OOBMAFNFHCM();
			}
			else
			{
				if (BFPDEPBEOAK == JDJLJGMOIPA.k_ClickModel)
				{
					if (JMCIPLKBBGP != null)
					{
						flag = true;
						JMCIPLKBBGP.HOCNMPINABH(0, 0uL);
						KFPOCHHBBGD.FPNPPHIPMGF(JLDANEKNAAH: false);
						if (PIDJKDPBMFM != null && PIDJKDPBMFM.FPGEFLMBLHH != null)
						{
							PIDJKDPBMFM.FPGEFLMBLHH.OCJHPGDFPFE(IMBDBDFDNLH: false);
						}
						JMCIPLKBBGP.PHDIPEHCEDD((int)JCMPGFFGENB.GPNEDNDNELJ);
						JMCIPLKBBGP.LCIMJKKIPFI();
					}
				}
				else if (JMCIPLKBBGP != null)
				{
					Singleton<BACPBJAAMDE>.Instance.IPKFIHBCGGK(IBMDHCFIMDO: false);
					flag = true;
					JMCIPLKBBGP.HOCNMPINABH(0, 0uL);
					KFPOCHHBBGD.FPNPPHIPMGF(JLDANEKNAAH: false);
					if (PIDJKDPBMFM != null && PIDJKDPBMFM.FPGEFLMBLHH != null)
					{
						PIDJKDPBMFM.FPGEFLMBLHH.OCJHPGDFPFE(IMBDBDFDNLH: false);
					}
					CGBMGEDJEOK.HOJGFFBKCPA(LKPKEOCIFAI.MIMNIEJBLCO.GBDCDPELMLB);
					JMCIPLKBBGP.PHDIPEHCEDD((int)JCMPGFFGENB.GPNEDNDNELJ);
					JMCIPLKBBGP.LCIMJKKIPFI();
					JMCIPLKBBGP.MINOJGHKJKJ = 0;
					Singleton<MessageSystemEx>.Instance.SendMessage(101198u, null);
				}
				_ = JMCIPLKBBGP.PENPPFHAHML.KBEGIMBKPDA;
				JMCIPLKBBGP.IDPLBNHBINH(NGGAGLCLPCC: true);
				if (JCMPGFFGENB != null)
				{
					JMCIPLKBBGP.JBDKOPJBKOI(JCMPGFFGENB);
				}
			}
			if (!flag)
			{
				JMCIPLKBBGP.HMMLGNGIBMB(null);
			}
		}

		private void DMIIBGOIOIO(NCNLJOAEJGK JCMPGFFGENB, Vector3 OKEJNPGHLKM)
		{
			if (KABBBGKDDLF != null && BFPDEPBEOAK != JDJLJGMOIPA.k_DragModel)
			{
				EKKANOAKCHD();
				BFPDEPBEOAK = JDJLJGMOIPA.k_DragModel;
				KABBBGKDDLF.FPGEFLMBLHH.OCJHPGDFPFE(IMBDBDFDNLH: true);
			}
			if (KABBBGKDDLF != null && BFPDEPBEOAK == JDJLJGMOIPA.k_DragModel)
			{
				LNLPANGIKFA lNLPANGIKFA = JKMBILFAAED?.MKHLOGLFHHO((int)JCMPGFFGENB.GPNEDNDNELJ);
				if (PKKGFKOPJAL != null && (lNLPANGIKFA == null || PKKGFKOPJAL.HBHJPAJAFIH != lNLPANGIKFA.HBHJPAJAFIH))
				{
					PKKGFKOPJAL.FPGEFLMBLHH.FCHGPGONDMM(IMBDBDFDNLH: true);
					PKKGFKOPJAL = null;
				}
				if (PKKGFKOPJAL == null && lNLPANGIKFA != null && KABBBGKDDLF.HBHJPAJAFIH != lNLPANGIKFA.HBHJPAJAFIH && lNLPANGIKFA.IHCHOJFOAAJ > 0)
				{
					PKKGFKOPJAL = lNLPANGIKFA;
					PKKGFKOPJAL.FPGEFLMBLHH.FCHGPGONDMM(IMBDBDFDNLH: false);
				}
				bool flag = lNLPANGIKFA != null && lNLPANGIKFA.IHCHOJFOAAJ > 0 && lNLPANGIKFA.HBHJPAJAFIH != KABBBGKDDLF.HBHJPAJAFIH;
				GFNOLBEMIBE.SetActive(flag);
				NCNLJOAEJGK nCNLJOAEJGK = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE((uint)KABBBGKDDLF.HBHJPAJAFIH);
				if (flag)
				{
					GFNOLBEMIBE.transform.position = nCNLJOAEJGK.DNDDFBCEICN;
				}
				ELJKLMOJLME.SetActive(value: true);
				ELJKLMOJLME.transform.position = nCNLJOAEJGK.DNDDFBCEICN;
				Vector3 oAIDLDDMEKA = JCMPGFFGENB.DNDDFBCEICN;
				oAIDLDDMEKA.y += 0.1f;
				OKEJNPGHLKM.y = oAIDLDDMEKA.y;
				KABBBGKDDLF.FPGEFLMBLHH.IKFEKJOELCN(OKEJNPGHLKM, oAIDLDDMEKA);
			}
		}
	}

	public class DHLNMDHPKLN
	{
		private GameObject EANLGNOHIBE;

		private Transform BMNCCMPLDIK;

		private Text FFOEPFDOJAE;

		private Image BKOIDJAIBMC;

		private Text AGJPLNGDACD;

		private uint HBJLOGLAMDP;

		private uint FLCKFMEHPIO;

		private KCNALCBOMGF JMCIPLKBBGP;

		public void OOBMAFNFHCM()
		{
			List<int> list = JMCIPLKBBGP.FEMAKGCBFIC();
			if (list.Count == 0)
			{
				GameObject eANLGNOHIBE = EANLGNOHIBE;
				if ((object)eANLGNOHIBE != null)
				{
					eANLGNOHIBE.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
				}
				return;
			}
			GameObject eANLGNOHIBE2 = EANLGNOHIBE;
			if ((object)eANLGNOHIBE2 != null)
			{
				eANLGNOHIBE2.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			bool flag = OCCJHNFNEEJ.LOJHFLCBGLA(FLCKFMEHPIO, HBJLOGLAMDP, list.Count);
			FFOEPFDOJAE.KJKHOEOBEPE(!flag);
			BMNCCMPLDIK.KJKHOEOBEPE(flag);
			if (flag)
			{
				uint num = 1u;
				OIJFLKHENML dataById = LKPKEOCIFAI.DPHDHBBCJBE.GetDataById(num);
				if (dataById != null)
				{
					BKOIDJAIBMC.sprite = APCFNMEIDEM.NKNPPPJIJLH(dataById.GPCAEFFCAME);
				}
				uint num2 = OCCJHNFNEEJ.BAJNPCALOHO(FLCKFMEHPIO, HBJLOGLAMDP, list.Count);
				int num3 = Singleton<EEDEOLNDCFF>.Instance.LEMMOOEPCDK(num, 0L);
				if (num2 == 0)
				{
					AGJPLNGDACD.text = HOMJKCMHFCE.OEFJKLGKDEC(597123);
				}
				else
				{
					AGJPLNGDACD.text = num2 + "/" + num3;
				}
				if (num2 > num3)
				{
					AGJPLNGDACD.color = Color.red;
				}
				else
				{
					AGJPLNGDACD.color = Color.white;
				}
			}
		}

		public void GCOIBHGFMOC()
		{
			if (EANLGNOHIBE != null)
			{
				UnityEngine.Object.Destroy(EANLGNOHIBE);
			}
		}

		public DHLNMDHPKLN(GameObject IIHMKDNGOAA, uint JDOAEINPJFL, uint JGCHJNDCACB, KCNALCBOMGF DOOKDDOEPED)
		{
			EANLGNOHIBE = IIHMKDNGOAA;
			LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
			BMNCCMPLDIK = component.GMBACJEEACH<Transform>("mGrpInfo");
			FFOEPFDOJAE = component.GMBACJEEACH<Text>("mTextNone");
			BKOIDJAIBMC = component.GMBACJEEACH<Image>("mImgIcon");
			AGJPLNGDACD = component.GMBACJEEACH<Text>("mTextNum");
			HBJLOGLAMDP = JDOAEINPJFL;
			FLCKFMEHPIO = JGCHJNDCACB;
			JMCIPLKBBGP = DOOKDDOEPED;
		}
	}

	public class PLHPEFFEPIB
	{
		private LuaBindingNew EBPOFLJGDIC;

		private GameObject EHINKEJEODJ;

		private Transform EPNPDEPBOCK;

		private Image EMOOPGHKCBM;

		private Image FKOHBKHHIOA;

		private Transform DAHAINGEJBG;

		private GFButton MMABBMENHLH;

		private Animator EHMJEPKFPOD;

		private LNLPANGIKFA DHCKICPANPH;

		public void MHEEICBDOEE()
		{
			UnityEngine.Object.Destroy(EHINKEJEODJ);
			MMABBMENHLH.onClick.RemoveListener(LFOBCGNGCPB);
			DHCKICPANPH = null;
		}

		public void PKBKGFGNFBL(bool FLKNEPPAPHP, uint GLMHFKJLMDP, uint NLCJHAFHLMG, int BPCOPLDPNMF, bool JMIBAFKJDJF, Vector3 HIBJHKBGELE, float ACCPPFCJFKG, LNLPANGIKFA LEGKNOLIBMP)
		{
			FPNPPHIPMGF(JMIBAFKJDJF);
			if (!JMIBAFKJDJF)
			{
				return;
			}
			EPNPDEPBOCK.KJKHOEOBEPE(FLKNEPPAPHP && !LEGKNOLIBMP.OJHDNPCFBLE);
			FKOHBKHHIOA.KJKHOEOBEPE(FLKNEPPAPHP && LEGKNOLIBMP.OJHDNPCFBLE);
			EMOOPGHKCBM.KJKHOEOBEPE(!FLKNEPPAPHP);
			if (!FLKNEPPAPHP)
			{
				OOEDOMCFFAM oOEDOMCFFAM = null;
				if (BPCOPLDPNMF != 0)
				{
					HAGAKAADOFL dataById = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(BPCOPLDPNMF);
					if (dataById.NFNNCOGKONI != 0)
					{
						oOEDOMCFFAM = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(dataById.NFNNCOGKONI);
					}
					else
					{
						PCODPEIDJAH pCODPEIDJAH = HOMJKCMHFCE.JCJLGIDCOMG(GLMHFKJLMDP);
						oOEDOMCFFAM = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(pCODPEIDJAH.LOOJIMMPAKK);
					}
				}
				else
				{
					oOEDOMCFFAM = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(NLCJHAFHLMG, ignoreEmpty: true);
				}
				if (oOEDOMCFFAM != null)
				{
					Sprite sprite = APCFNMEIDEM.MGDHICNJGFG("Avatar", oOEDOMCFFAM.CLPIBAHMDDP);
					EMOOPGHKCBM.sprite = sprite;
				}
				else if (LEGKNOLIBMP.OJHDNPCFBLE)
				{
					Sprite sprite2 = APCFNMEIDEM.HNDNEMKGFFC(LKPKEOCIFAI.BFMCMPGPCLP.GetDataById(LEGKNOLIBMP.LFCGFHACPDA).GECJANICDID);
					EMOOPGHKCBM.sprite = sprite2;
				}
				else
				{
					FPNPPHIPMGF(JLDANEKNAAH: false);
				}
			}
			DAHAINGEJBG.eulerAngles = new Vector3(0f, 0f, ACCPPFCJFKG);
			EHINKEJEODJ.transform.localPosition = HIBJHKBGELE;
			DHCKICPANPH = LEGKNOLIBMP;
		}

		public PLHPEFFEPIB(Transform NMMILDIJDLE)
		{
			EHINKEJEODJ = Singleton<KACKDCBAFGE>.Instance.LPDINHOOIPE<GameObject>("Combat/Btn_EmbattleChrGridDirectionItem.prefab", NMMILDIJDLE);
			EBPOFLJGDIC = EHINKEJEODJ.transform.GetComponent<LuaBindingNew>();
			EPNPDEPBOCK = EBPOFLJGDIC.GMBACJEEACH<Transform>("mTransGridImg");
			EMOOPGHKCBM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImageHead");
			FKOHBKHHIOA = EBPOFLJGDIC.GMBACJEEACH<Image>("mImageRobot");
			DAHAINGEJBG = EBPOFLJGDIC.GMBACJEEACH<Transform>("mTransArrow");
			MMABBMENHLH = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mButtonGrid");
			EHMJEPKFPOD = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimItem");
			MMABBMENHLH.onClick.AddListener(LFOBCGNGCPB);
		}

		public void AKPGFBCHOBE()
		{
			if (EHMJEPKFPOD != null)
			{
				EHMJEPKFPOD.SetTrigger("FadeOut");
			}
		}

		public void FPNPPHIPMGF(bool JLDANEKNAAH)
		{
			EHINKEJEODJ.KJKHOEOBEPE(JLDANEKNAAH);
		}

		public void LFOBCGNGCPB()
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(706u, Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE((uint)DHCKICPANPH.HBHJPAJAFIH).DNDDFBCEICN);
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.05f, (object o) =>
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(705u, null);
			});
		}
	}

	private class OLKIGPFEBCL
	{
		private KCNALCBOMGF OCJJGAOBAFC;

		private void JHIMBMGCOOG(ONMMEDLGHCG CBJNHMPKKCN)
		{
			NKPCJIMOOLG.HCACLDKOOCC($"创建替换敌方预设人形，参数不匹配，可能是格子ID无法匹配，InitialEnemy.grid：{CBJNHMPKKCN.ADGAEJOCILH} InitialEnemy.enemyId：{CBJNHMPKKCN.MHNEDBJJAJC}");
		}

		public bool DCEPFGDNEPG(JJEJBKMAGPH KIJLENPEEOE)
		{
			return KIJLENPEEOE == JJEJBKMAGPH.Preset;
		}

		private HCNKHJLGEFJ ANJOJDAIAMJ(ONMMEDLGHCG CBJNHMPKKCN, GEDOJPFMCMG MJCGECFOFLP)
		{
			if (!(MJCGECFOFLP is IMIPKEGHHMP) && !(MJCGECFOFLP is MJDGGFCLNLM { MGHHIKEPMBM: >0u }))
			{
				return null;
			}
			uint bGNGHDPGLFL = 0u;
			if (MJCGECFOFLP is HCMEGELGGDA hCMEGELGGDA)
			{
				bGNGHDPGLFL = hCMEGELGGDA.BGNGHDPGLFL;
			}
			HCNKHJLGEFJ.BGKLNCJJJPA mIOMIMFHMJI = new HCNKHJLGEFJ.BGKLNCJJJPA
			{
				ADGAEJOCILH = (uint)CBJNHMPKKCN.ADGAEJOCILH,
				DHGMFPJDFNG = CBJNHMPKKCN.MAFGBGEHLBJ.y,
				BGNGHDPGLFL = bGNGHDPGLFL,
				LLHOLOLDGHL = 1,
				PMPAMOCPNCK = 1,
				DMLAAAJAFLL = MJCGECFOFLP,
				LCHFINGILBK = 0,
				PEMCNNOPBDF = false,
				LBBLICNGNMG = 0,
				NJCNJDNDIDM = false,
				HIOKPOJAHFK = true,
				KBLLNLBLJMG = true
			};
			HCNKHJLGEFJ hCNKHJLGEFJ = new HCNKHJLGEFJ(OCJJGAOBAFC.PCBOCHMCEMI, OCJJGAOBAFC.AJFFIPEEMKH.AONMBFEKIDO, mIOMIMFHMJI);
			OCJJGAOBAFC.JNPFOBLDLGF.Add(hCNKHJLGEFJ);
			return hCNKHJLGEFJ;
		}

		public bool MFBGHHNBNOD(ONMMEDLGHCG CBJNHMPKKCN, HCMEGELGGDA FEDDJPKOJIM)
		{
			if (DGAGHCDCKJC(FEDDJPKOJIM.BMIIGAFHLBN))
			{
				return true;
			}
			HCNKHJLGEFJ hCNKHJLGEFJ = ANJOJDAIAMJ(CBJNHMPKKCN, FEDDJPKOJIM);
			if (hCNKHJLGEFJ == null)
			{
				JHIMBMGCOOG(CBJNHMPKKCN);
				return true;
			}
			LDFLLGEKJHO(FEDDJPKOJIM.BMIIGAFHLBN, hCNKHJLGEFJ);
			return false;
		}

		public bool MFBGHHNBNOD(ONMMEDLGHCG CBJNHMPKKCN, uint ADGAEJOCILH)
		{
			if (DGAGHCDCKJC(ADGAEJOCILH))
			{
				return true;
			}
			HCNKHJLGEFJ hCNKHJLGEFJ = ANJOJDAIAMJ(CBJNHMPKKCN);
			if (hCNKHJLGEFJ == null)
			{
				return true;
			}
			LDFLLGEKJHO(ADGAEJOCILH, hCNKHJLGEFJ);
			return false;
		}

		private bool DGAGHCDCKJC(uint ADGAEJOCILH)
		{
			return OCJJGAOBAFC.FCJNLCAOIJD.ContainsKey((int)ADGAEJOCILH);
		}

		private bool LDFLLGEKJHO(uint ADGAEJOCILH, HCNKHJLGEFJ LMCLLHKLKJH)
		{
			OCJJGAOBAFC.FCJNLCAOIJD.Add((int)ADGAEJOCILH, LMCLLHKLKJH);
			return true;
		}

		private HCNKHJLGEFJ ANJOJDAIAMJ(ONMMEDLGHCG CBJNHMPKKCN)
		{
			if (CBJNHMPKKCN.KIJLENPEEOE != JJEJBKMAGPH.Preset)
			{
				return null;
			}
			NCNLJOAEJGK jCMPGFFGENB = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.KEAOCKHLLPJ().EFNOKNLJFLE((uint)CBJNHMPKKCN.ADGAEJOCILH);
			GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.OPBKGIGJJMN(jCMPGFFGENB);
			if (gEDOJPFMCMG == null)
			{
				return null;
			}
			return ANJOJDAIAMJ(CBJNHMPKKCN, gEDOJPFMCMG);
		}

		public OLKIGPFEBCL(KCNALCBOMGF IIHMKDNGOAA)
		{
			OCJJGAOBAFC = IIHMKDNGOAA;
		}

		public void AILKHFGFDIM(HCMEGELGGDA FEDDJPKOJIM)
		{
			for (int i = 0; i < OCJJGAOBAFC.PENPPFHAHML.GGOAFPJADHM.FNPIKDEIGNE.Count; i++)
			{
				ONMMEDLGHCG cBJNHMPKKCN = OCJJGAOBAFC.PENPPFHAHML.GGOAFPJADHM.FNPIKDEIGNE.get_Item(i);
				if (DCEPFGDNEPG(cBJNHMPKKCN.KIJLENPEEOE) && FEDDJPKOJIM.BMIIGAFHLBN == cBJNHMPKKCN.ADGAEJOCILH && !MFBGHHNBNOD(cBJNHMPKKCN, FEDDJPKOJIM))
				{
					break;
				}
			}
		}

		public void NIJCKENBIHJ()
		{
		}
	}

	private class FKMKHDIHJMA
	{
		private Transform EANLGNOHIBE;

		private KLFLJLFKEHA IBFHIFHJIBE;

		private Transform BPMFJBGHKHM;

		private Image DCAIOOELHNK;

		private Transform EDMDHJHMHJP;

		private Transform OLKKJICEIDM;

		private List<OLADIBMIFJD> OIGJLAHLBCC = new List<OLADIBMIFJD>();

		private GFButton FHAMHJLOFPI;

		private AJKNCHEJGEA DAGKPPGNNBD;

		private static float EMKAHBGLMBE = 2f;

		public const string CLDOFOIGOBJ = "FadeOut";

		public const string OBJJDJNGMNF = "FadeIn";

		private Animator EOBHELMIIEL;

		private KCNALCBOMGF JMCIPLKBBGP;

		private bool GNNGBPPICDD;

		private Transform EDCFHNMDFII;

		private Transform KEEMCOMNNCD;

		private Transform ADLIFBCDBOE;

		private Transform CFHKENJEGIE;

		private Text KPPJMBJHOID;

		private Text AGJPLNGDACD;

		private Transform NOPPNEPJBNK;

		private void DFEDNKANJMM(DNJBEJGCEKM IHIJNGMLPPK)
		{
			bool flag = (bool)IHIJNGMLPPK.PGLIFEADPLM;
			bool flag2 = (bool)IHIJNGMLPPK.NGKDJOAJPGD;
			FPNPPHIPMGF((!flag2 || !flag) && Singleton<OGNDAJIEOHA>.Instance.OEOKGIFEJKG == 0, MOCBIJLAOFP: false);
		}

		private void AAPILAADFFG(int JFDBEBMJNEE)
		{
			foreach (KLFLJLFKEHA item in Singleton<GNFEOOODKEA>.Instance.HOABIFCHGBK)
			{
				if (item.IMPMINEBNEM == JFDBEBMJNEE)
				{
					Singleton<GNFEOOODKEA>.Instance.PLMNOHIAGJH = item;
					break;
				}
			}
			Singleton<GNFEOOODKEA>.Instance.CMGNJCLFAIK((uint)Singleton<GNFEOOODKEA>.Instance.PLMNOHIAGJH.IMPMINEBNEM);
			JMCIPLKBBGP.AGGDBANIFFB();
			HJKKGKCCJOE(Singleton<GNFEOOODKEA>.Instance.PLMNOHIAGJH);
			Singleton<GNFEOOODKEA>.Instance.HIFNGBAFKHI();
			JMCIPLKBBGP.AJJDCDILILA(null);
			JMCIPLKBBGP.PPKLJGLDOHA?.ELMINAIGGCA();
			JMCIPLKBBGP.EDPMGNNJPON();
		}

		private void LFOBCGNGCPB()
		{
			if (IBFHIFHJIBE.LBPJFICJPJO == CAJHINBCBEJ.GuildWar)
			{
				BFFHKLOFMKK.OKAPEKPKDFD oKAPEKPKDFD = new BFFHKLOFMKK.OKAPEKPKDFD();
				oKAPEKPKDFD.NJNHBOEMPFD = new List<BFFHKLOFMKK.MAKKONKEPNN>();
				for (int i = 1; i <= 3; i++)
				{
					EIMCGCHFEJM eIMCGCHFEJM = IBFHIFHJIBE.FNIIHBAGMKJ.GBAGPFHFPKB(i);
					if (eIMCGCHFEJM != null && eIMCGCHFEJM.CFJOMFNGNMJ != 0)
					{
						BFFHKLOFMKK.MAKKONKEPNN mAKKONKEPNN = new BFFHKLOFMKK.MAKKONKEPNN();
						BGEEAGJOFJG dataById = LKPKEOCIFAI.DAEENJKOEEM.GetDataById(eIMCGCHFEJM.CFJOMFNGNMJ);
						mAKKONKEPNN.MAHLCDNNBGM = 0;
						mAKKONKEPNN.OGCCPIJNOAM = dataById.HOIIMFMCHOA;
						mAKKONKEPNN.HEEEOGDNPJA = dataById.CIELNHAOMNP;
						mAKKONKEPNN.APKDMNOIPMM = eIMCGCHFEJM.CFJOMFNGNMJ;
						mAKKONKEPNN.KJPJCLPDAMB = dataById.KJPJCLPDAMB;
						oKAPEKPKDFD.NJNHBOEMPFD.Add(mAKKONKEPNN);
					}
				}
				oKAPEKPKDFD.OJCPHOACFJD = IBFHIFHJIBE.FNIIHBAGMKJ.OPPJLAANDMD;
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICombatSupportSkillDetailDialog, oKAPEKPKDFD, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
			}
			else
			{
				ACBKJEPCNPF.HDBEEBHNFFH hDBEEBHNFFH = default;
				GNFEOOODKEA gNFEOOODKEA = Singleton<GNFEOOODKEA>.Instance;
				hDBEEBHNFFH.JMOKFMGKNBP = gNFEOOODKEA.HOABIFCHGBK;
				hDBEEBHNFFH.NILDNDGPNGG = true;
				if (gNFEOOODKEA.PLMNOHIAGJH != null)
				{
					hDBEEBHNFFH.MIABBHBOEIL = gNFEOOODKEA.PLMNOHIAGJH.IMPMINEBNEM;
				}
				hDBEEBHNFFH.JOFNNFPFIBI = new List<int>();
				hDBEEBHNFFH.JOFNNFPFIBI.AddRange(Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.FEFGJIJLBMB);
				hDBEEBHNFFH.AAPJHJEGNOB = AKPCBDJNBAA;
				hDBEEBHNFFH.FLENMJFHPKK = AAPILAADFFG;
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIFormationSupportPanel, hDBEEBHNFFH, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
			}
		}

		public void HJKKGKCCJOE(KLFLJLFKEHA ELNLDBJFNID)
		{
			EDCFHNMDFII.KJKHOEOBEPE(JLDANEKNAAH: false);
			KEEMCOMNNCD.KJKHOEOBEPE(JLDANEKNAAH: false);
			ADLIFBCDBOE.KJKHOEOBEPE(JLDANEKNAAH: false);
			IBFHIFHJIBE = ELNLDBJFNID;
			uint num = ELNLDBJFNID.FNIIHBAGMKJ.OABOLLJOILE[0].HMLOCELPAKD;
			if (ELNLDBJFNID.OLMIGEJJBNM != 0)
			{
				num = ELNLDBJFNID.OLMIGEJJBNM;
			}
			BPMFJBGHKHM.KJKHOEOBEPE(num != 0);
			EDMDHJHMHJP.KJKHOEOBEPE(num == 0);
			if (num != 0)
			{
				DCAIOOELHNK.sprite = APCFNMEIDEM.JAPCCMLLBPK(num);
			}
			AGJPLNGDACD.text = ELNLDBJFNID.IMPMINEBNEM.ToString();
			AGJPLNGDACD.KJKHOEOBEPE(ELNLDBJFNID.LBPJFICJPJO == CAJHINBCBEJ.None);
			CFHKENJEGIE.KJKHOEOBEPE(ELNLDBJFNID.LBPJFICJPJO != CAJHINBCBEJ.None);
			KPPJMBJHOID.text = ELNLDBJFNID.FNIIHBAGMKJ.NFOHNMBCPAM(ELNLDBJFNID.IMPMINEBNEM);
			bool flag = false;
			for (int i = 0; i < ELNLDBJFNID.FNIIHBAGMKJ.OABOLLJOILE.Length; i++)
			{
				EIMCGCHFEJM gNJGHNDIPMJ = ELNLDBJFNID.FNIIHBAGMKJ.OABOLLJOILE[i];
				Transform transform = null;
				if (i == 0)
				{
					transform = EDCFHNMDFII;
				}
				if (i == 1)
				{
					transform = KEEMCOMNNCD;
				}
				if (i == 2)
				{
					transform = ADLIFBCDBOE;
				}
				if (!(transform == null))
				{
					transform.KJKHOEOBEPE(JLDANEKNAAH: true);
					flag = true;
					if (i >= OIGJLAHLBCC.Count)
					{
						OIGJLAHLBCC.Add(new OLADIBMIFJD(transform, gNJGHNDIPMJ, ELNLDBJFNID.LBPJFICJPJO));
					}
					else
					{
						OIGJLAHLBCC.get_Item(i).OBPNFKJFBJO(gNJGHNDIPMJ);
					}
				}
			}
			EDMDHJHMHJP.KJKHOEOBEPE(!flag);
		}

		public void FPNPPHIPMGF(bool JLDANEKNAAH, bool MOCBIJLAOFP)
		{
			if (MOCBIJLAOFP)
			{
				GNNGBPPICDD = !JLDANEKNAAH;
			}
			if (!(GNNGBPPICDD & JLDANEKNAAH))
			{
				if (DAGKPPGNNBD != null && !DAGKPPGNNBD.LLLONELJNAG)
				{
					DAGKPPGNNBD.OFCHJEBIIKP();
					DAGKPPGNNBD.CMDIPCEEPHO();
					DAGKPPGNNBD = null;
				}
				if (JLDANEKNAAH)
				{
					EOBHELMIIEL.ResetTrigger("FadeOut");
					EOBHELMIIEL.SetTrigger("FadeIn");
					EANLGNOHIBE.KJKHOEOBEPE(JLDANEKNAAH: true);
				}
				else
				{
					EOBHELMIIEL.ResetTrigger("FadeIn");
					EOBHELMIIEL.SetTrigger("FadeOut");
					DAGKPPGNNBD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(EMKAHBGLMBE, IGBJEECECJE);
				}
			}
		}

		private void JDDNHPHBLGJ(DNJBEJGCEKM IHIJNGMLPPK)
		{
			bool flag = (bool)IHIJNGMLPPK.PGLIFEADPLM;
			FHAMHJLOFPI.KJKHOEOBEPE(!flag && Singleton<OGNDAJIEOHA>.Instance.OEOKGIFEJKG == 0);
		}

		private void AKPCBDJNBAA()
		{
			JMCIPLKBBGP.AGGDBANIFFB();
			HJKKGKCCJOE(Singleton<GNFEOOODKEA>.Instance.PLMNOHIAGJH);
			Singleton<GNFEOOODKEA>.Instance.HIFNGBAFKHI();
			JMCIPLKBBGP.AJJDCDILILA(null);
			JMCIPLKBBGP.PPKLJGLDOHA?.ELMINAIGGCA();
			JMCIPLKBBGP.EDPMGNNJPON();
		}

		private void IGBJEECECJE(object BPNAMLNEDMJ)
		{
			EANLGNOHIBE.KJKHOEOBEPE(JLDANEKNAAH: false);
			DAGKPPGNNBD = null;
		}

		public FKMKHDIHJMA(Transform IIHMKDNGOAA, KLFLJLFKEHA ELNLDBJFNID, KCNALCBOMGF DOOKDDOEPED)
		{
			JMCIPLKBBGP = DOOKDDOEPED;
			EANLGNOHIBE = IIHMKDNGOAA;
			LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
			BPMFJBGHKHM = component.GMBACJEEACH<Transform>("mGrpTeam");
			EDCFHNMDFII = component.GMBACJEEACH<Transform>("mGrpTeam1");
			KEEMCOMNNCD = component.GMBACJEEACH<Transform>("mGrpTeam2");
			ADLIFBCDBOE = component.GMBACJEEACH<Transform>("mGrpTeam3");
			DCAIOOELHNK = component.GMBACJEEACH<Image>("mImgTeam");
			AGJPLNGDACD = component.GMBACJEEACH<Text>("mTextNum");
			CFHKENJEGIE = component.GMBACJEEACH<Transform>("mTranPre");
			KPPJMBJHOID = component.GMBACJEEACH<Text>("mTextTitle");
			EDMDHJHMHJP = component.GMBACJEEACH<Transform>("mTransNone");
			BPMFJBGHKHM.KJKHOEOBEPE(JLDANEKNAAH: true);
			EDMDHJHMHJP.KJKHOEOBEPE(JLDANEKNAAH: false);
			FHAMHJLOFPI = IIHMKDNGOAA.GetComponent<GFButton>();
			FHAMHJLOFPI.OFGHPEHAJFA(LFOBCGNGCPB);
			EOBHELMIIEL = IIHMKDNGOAA.GetComponent<Animator>();
			HJKKGKCCJOE(ELNLDBJFNID);
			Singleton<MessageSystemEx>.Instance.AddListener(101221u, DFEDNKANJMM);
			Singleton<MessageSystemEx>.Instance.AddListener(101222u, JDDNHPHBLGJ);
		}

		public void GCOIBHGFMOC()
		{
			Singleton<MessageSystemEx>.Instance.RemoveListener(101221u, DFEDNKANJMM);
			Singleton<MessageSystemEx>.Instance.RemoveListener(101222u, JDDNHPHBLGJ);
			if (DAGKPPGNNBD != null)
			{
				DAGKPPGNNBD.OFCHJEBIIKP();
				DAGKPPGNNBD.CMDIPCEEPHO();
				DAGKPPGNNBD = null;
			}
		}
	}

	private class OLADIBMIFJD
	{
		private Transform EANLGNOHIBE;

		private EIMCGCHFEJM CJPHPCNDFGF;

		private Text NJDIDDLNFPM;

		private Transform LIDNFOCENEO;

		private JGBCBIELGPC GEBKOBIFELG;

		private BGEEAGJOFJG CCICBPGEKNH;

		public void OBPNFKJFBJO(EIMCGCHFEJM GNJGHNDIPMJ)
		{
			EANLGNOHIBE.KJKHOEOBEPE(GNJGHNDIPMJ != null);
			if (GNJGHNDIPMJ != null)
			{
				GEBKOBIFELG = LKPKEOCIFAI.BOABFBBLJKB.GetDataById(GNJGHNDIPMJ.HMLOCELPAKD, ignoreEmpty: true);
				CCICBPGEKNH = LKPKEOCIFAI.DAEENJKOEEM.GetDataById(GNJGHNDIPMJ.CFJOMFNGNMJ, ignoreEmpty: true);
				LIDNFOCENEO.KJKHOEOBEPE(GEBKOBIFELG == null);
				if (CCICBPGEKNH != null && NJDIDDLNFPM != null)
				{
					NJDIDDLNFPM.KJKHOEOBEPE(JLDANEKNAAH: true);
					NJDIDDLNFPM.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80057), CCICBPGEKNH.OBOANGJFEJP.ToString());
				}
				else
				{
					NJDIDDLNFPM.KJKHOEOBEPE(JLDANEKNAAH: false);
				}
			}
		}

		private void DNBBEIKFFEO(Transform IIHMKDNGOAA)
		{
			EANLGNOHIBE = IIHMKDNGOAA;
			NJDIDDLNFPM = IIHMKDNGOAA.Find("Text_Lv")?.GetComponent<Text>();
			LIDNFOCENEO = IIHMKDNGOAA.Find("Trans_ImgNone");
		}

		public OLADIBMIFJD(Transform IIHMKDNGOAA, EIMCGCHFEJM GNJGHNDIPMJ, CAJHINBCBEJ AIHIBIFENJL)
		{
			DNBBEIKFFEO(IIHMKDNGOAA);
			OBPNFKJFBJO(GNJGHNDIPMJ);
		}
	}

	private class KMMNGMKHFMK
	{
		public int IHCHOJFOAAJ;

		public ulong FJLPDJOIEAI;

		public int GLMHFKJLMDP;

		public int BDCDGEHFBAO;

		public HGMCBKNLAEM EGPCDADEGAM;

		public uint LMDNLBCMGBO;

		public uint BOFNDDFNGMD;

		public uint HJAMBANEMFE;

		public uint GEHDGIPELJC;

		public IGCNNBMKLBP IGCNNBMKLBP;

		public int EHOCPACNPBN;

		public KMMNGMKHFMK(int IHCHOJFOAAJ, int GLMHFKJLMDP, uint MFEDIPDEJIO, HGMCBKNLAEM EGPCDADEGAM, ulong FJLPDJOIEAI, int BDCDGEHFBAO, uint BOHJCMEPBHO = 0u, uint JONOLPJOCKG = 0u, uint JFFCBKFJCGF = 0u, IGCNNBMKLBP ONOEEAHGIKL = default(IGCNNBMKLBP), int LMAGMIJNCFK = -1)
		{
			this.IHCHOJFOAAJ = IHCHOJFOAAJ;
			this.GLMHFKJLMDP = GLMHFKJLMDP;
			this.FJLPDJOIEAI = FJLPDJOIEAI;
			this.BDCDGEHFBAO = BDCDGEHFBAO;
			this.EGPCDADEGAM = EGPCDADEGAM;
			LMDNLBCMGBO = BOHJCMEPBHO;
			BOFNDDFNGMD = JONOLPJOCKG;
			HJAMBANEMFE = JFFCBKFJCGF;
			GEHDGIPELJC = MFEDIPDEJIO;
			IGCNNBMKLBP = ONOEEAHGIKL;
			EHOCPACNPBN = LMAGMIJNCFK;
		}

		public override int GetHashCode()
		{
			return IHCHOJFOAAJ.GetHashCode() + FJLPDJOIEAI.GetHashCode();
		}

		public override bool Equals(object BPNAMLNEDMJ)
		{
			if (BPNAMLNEDMJ is KMMNGMKHFMK)
			{
				KMMNGMKHFMK kMMNGMKHFMK = (KMMNGMKHFMK)BPNAMLNEDMJ;
				if (kMMNGMKHFMK.IHCHOJFOAAJ == IHCHOJFOAAJ && kMMNGMKHFMK.FJLPDJOIEAI == FJLPDJOIEAI)
				{
					return IGCNNBMKLBP.DPCKPIFHMEG(kMMNGMKHFMK.IGCNNBMKLBP, IGCNNBMKLBP);
				}
				return false;
			}
			return false;
		}
	}

	public class PKGHKMBFIKO
	{
		public int IHCHOJFOAAJ;

		public ulong FJLPDJOIEAI;

		public int LFCGFHACPDA;

		public int BDCDGEHFBAO;

		public PKGHKMBFIKO(int IHCHOJFOAAJ, int LFCGFHACPDA, ulong FJLPDJOIEAI, int BDCDGEHFBAO)
		{
			this.IHCHOJFOAAJ = IHCHOJFOAAJ;
			this.LFCGFHACPDA = LFCGFHACPDA;
			this.FJLPDJOIEAI = FJLPDJOIEAI;
			this.BDCDGEHFBAO = BDCDGEHFBAO;
		}

		public override int GetHashCode()
		{
			return IHCHOJFOAAJ.GetHashCode() + FJLPDJOIEAI.GetHashCode();
		}

		public override bool Equals(object BPNAMLNEDMJ)
		{
			if (BPNAMLNEDMJ is PKGHKMBFIKO)
			{
				PKGHKMBFIKO pKGHKMBFIKO = (PKGHKMBFIKO)BPNAMLNEDMJ;
				if (pKGHKMBFIKO.IHCHOJFOAAJ == IHCHOJFOAAJ)
				{
					return pKGHKMBFIKO.FJLPDJOIEAI == FJLPDJOIEAI;
				}
				return false;
			}
			return false;
		}
	}

	public class LNLPANGIKFA
	{
		public int HBHJPAJAFIH;

		public Vector3 LLKOLAIIBDB;

		[CompilerGenerated]
		private bool COOAHOLLJMA__BackingField;

		[CompilerGenerated]
		private bool BOEHBCAJKKM__BackingField;

		[CompilerGenerated]
		private bool HKIAMCKEKIO__BackingField;

		[CompilerGenerated]
		private int ENKOHPAHDIL__BackingField;

		public int GLMHFKJLMDP;

		public int LFCGFHACPDA;

		public ulong FJLPDJOIEAI;

		public uint NDNPCHBCIEB;

		public int BDCDGEHFBAO;

		public int EHOCPACNPBN = -1;

		[CompilerGenerated]
		private bool LGGOHIGNHBH__BackingField;

		public int CBNJMJAHHIO;

		public HGMCBKNLAEM EGPCDADEGAM;

		public ACABMPJGECD FPGEFLMBLHH;

		public int CPEAKGBLDIJ;

		public uint DFBDAFHJJGF;

		public uint MICMLONKFJF;

		public uint HJAMBANEMFE;

		public uint GEHDGIPELJC;

		[CompilerGenerated]
		private int NPAADDOMOFL__BackingField;

		[CompilerGenerated]
		private KeyValuePair<int, int> KLFDBEBOAPN__BackingField;

		public IGCNNBMKLBP IGCNNBMKLBP;

		private static LNLPANGIKFA JCMBPEKCOJD = new LNLPANGIKFA();

		public bool JLKKIELGBJL
		{
			[CompilerGenerated]
			get
			{
				return COOAHOLLJMA__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				COOAHOLLJMA__BackingField = value;
			}
		}

		public bool PMHIKONEIMB
		{
			[CompilerGenerated]
			get
			{
				return BOEHBCAJKKM__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				BOEHBCAJKKM__BackingField = value;
			}
		}

		public bool MKBACBHADCP
		{
			[CompilerGenerated]
			get
			{
				return HKIAMCKEKIO__BackingField;
			}
			[CompilerGenerated]
			set
			{
				HKIAMCKEKIO__BackingField = value;
			}
		}

		public int IHCHOJFOAAJ
		{
			[CompilerGenerated]
			get
			{
				return ENKOHPAHDIL__BackingField;
			}
			[CompilerGenerated]
			set
			{
				ENKOHPAHDIL__BackingField = value;
			}
		}

		public bool OJHDNPCFBLE
		{
			[CompilerGenerated]
			get
			{
				return LGGOHIGNHBH__BackingField;
			}
			[CompilerGenerated]
			set
			{
				LGGOHIGNHBH__BackingField = value;
			}
		}

		public int BFCDKOBHEAA
		{
			[CompilerGenerated]
			get
			{
				return NPAADDOMOFL__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				NPAADDOMOFL__BackingField = value;
			}
		}

		public KeyValuePair<int, int> HBNMKCEBIFG
		{
			[CompilerGenerated]
			get
			{
				return KLFDBEBOAPN__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				KLFDBEBOAPN__BackingField = value;
			}
		}

		public bool OMAHEHLMOMD => HBNMKCEBIFG.Value > 0;

		public bool AJGPHHBGGBK
		{
			get
			{
				if (FJLPDJOIEAI == 0)
				{
					return IGCNNBMKLBP.FBHCKJCJMCL != FBHCKJCJMCL.None;
				}
				return true;
			}
		}

		public void MIAONEDPMMA(LNLPANGIKFA FAGMGGJEEDO)
		{
			IHCHOJFOAAJ = FAGMGGJEEDO.IHCHOJFOAAJ;
			GLMHFKJLMDP = FAGMGGJEEDO.GLMHFKJLMDP;
			LFCGFHACPDA = FAGMGGJEEDO.LFCGFHACPDA;
			OJHDNPCFBLE = FAGMGGJEEDO.OJHDNPCFBLE;
			FJLPDJOIEAI = FAGMGGJEEDO.FJLPDJOIEAI;
			EGPCDADEGAM = FAGMGGJEEDO.EGPCDADEGAM;
			DFBDAFHJJGF = FAGMGGJEEDO.DFBDAFHJJGF;
			BDCDGEHFBAO = FAGMGGJEEDO.BDCDGEHFBAO;
			EHOCPACNPBN = FAGMGGJEEDO.EHOCPACNPBN;
			MICMLONKFJF = FAGMGGJEEDO.MICMLONKFJF;
			HJAMBANEMFE = FAGMGGJEEDO.HJAMBANEMFE;
			GEHDGIPELJC = FAGMGGJEEDO.GEHDGIPELJC;
			HBNMKCEBIFG = FAGMGGJEEDO.HBNMKCEBIFG;
			if (IHCHOJFOAAJ != FAGMGGJEEDO.IHCHOJFOAAJ)
			{
				MKBACBHADCP = true;
			}
		}

		public void CKOJACFODHF(int HIHOPLBLHGM)
		{
			HAGAKAADOFL dataById = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(HIHOPLBLHGM, ignoreEmpty: true);
			if (dataById != null)
			{
				HBNMKCEBIFG = new KeyValuePair<int, int>(HIHOPLBLHGM, (int)dataById.PMFHNCIIDAG);
			}
		}

		public void BJKPBCLDLON(LNLPANGIKFA FAGMGGJEEDO)
		{
			JCMBPEKCOJD.PNAABFIGEEH(FAGMGGJEEDO);
			FAGMGGJEEDO.PNAABFIGEEH(this);
			PNAABFIGEEH(JCMBPEKCOJD);
			if (IHCHOJFOAAJ != FAGMGGJEEDO.IHCHOJFOAAJ)
			{
				MKBACBHADCP = true;
				FAGMGGJEEDO.MKBACBHADCP = true;
			}
		}

		public void PNAABFIGEEH(LNLPANGIKFA FAGMGGJEEDO)
		{
			IHCHOJFOAAJ = FAGMGGJEEDO.IHCHOJFOAAJ;
			LFCGFHACPDA = FAGMGGJEEDO.LFCGFHACPDA;
			FJLPDJOIEAI = FAGMGGJEEDO.FJLPDJOIEAI;
			FPGEFLMBLHH = FAGMGGJEEDO.FPGEFLMBLHH;
			NDNPCHBCIEB = FAGMGGJEEDO.NDNPCHBCIEB;
			BDCDGEHFBAO = FAGMGGJEEDO.BDCDGEHFBAO;
			EHOCPACNPBN = FAGMGGJEEDO.EHOCPACNPBN;
			DFBDAFHJJGF = FAGMGGJEEDO.DFBDAFHJJGF;
			MICMLONKFJF = FAGMGGJEEDO.MICMLONKFJF;
			HJAMBANEMFE = FAGMGGJEEDO.HJAMBANEMFE;
			GEHDGIPELJC = FAGMGGJEEDO.GEHDGIPELJC;
			IGCNNBMKLBP = FAGMGGJEEDO.IGCNNBMKLBP;
			EHOCPACNPBN = FAGMGGJEEDO.EHOCPACNPBN;
			if (IHCHOJFOAAJ != FAGMGGJEEDO.IHCHOJFOAAJ)
			{
				MKBACBHADCP = true;
			}
		}

		public void DKABHFFHLPL(GCGBHHKAGEM OEPKOMCCPEO)
		{
			if (OEPKOMCCPEO != null)
			{
				IHCHOJFOAAJ = OEPKOMCCPEO.IHCHOJFOAAJ;
				FJLPDJOIEAI = OEPKOMCCPEO.FJLPDJOIEAI;
				GLMHFKJLMDP = OEPKOMCCPEO.DJMLEGOINFB;
				NDNPCHBCIEB = HOMJKCMHFCE.JCJLGIDCOMG(GLMHFKJLMDP).NNEPIGDNEGL;
				BDCDGEHFBAO = OEPKOMCCPEO.BDCDGEHFBAO;
				EHOCPACNPBN = OEPKOMCCPEO.COMJEEKEAMM;
				EGPCDADEGAM = OEPKOMCCPEO.EGPCDADEGAM;
				DFBDAFHJJGF = OEPKOMCCPEO.BOHJCMEPBHO;
				HJAMBANEMFE = OEPKOMCCPEO.JFFCBKFJCGF;
				MICMLONKFJF = OEPKOMCCPEO.BOFNDDFNGMD;
				GEHDGIPELJC = OEPKOMCCPEO.GEHDGIPELJC;
				IGCNNBMKLBP = OEPKOMCCPEO.IGCNNBMKLBP;
				if (OEPKOMCCPEO.DDABKALGGJE)
				{
					CPEAKGBLDIJ = OEPKOMCCPEO.GLMHFKJLMDP;
				}
			}
		}

		public void ODEDJOCNMKF()
		{
			JLKKIELGBJL = true;
		}

		public bool EJGBKPGIIEP(LNLPANGIKFA FAGMGGJEEDO)
		{
			return OJHDNPCFBLE == FAGMGGJEEDO.OJHDNPCFBLE;
		}

		public void HDABLJICDNI()
		{
			PMHIKONEIMB = true;
		}

		public void PJBKOJGDLMI(LNLPANGIKFA FAGMGGJEEDO)
		{
			IHCHOJFOAAJ = FAGMGGJEEDO.IHCHOJFOAAJ;
			GLMHFKJLMDP = FAGMGGJEEDO.GLMHFKJLMDP;
			FJLPDJOIEAI = FAGMGGJEEDO.FJLPDJOIEAI;
			FPGEFLMBLHH = FAGMGGJEEDO.FPGEFLMBLHH;
			NDNPCHBCIEB = FAGMGGJEEDO.NDNPCHBCIEB;
			BDCDGEHFBAO = FAGMGGJEEDO.BDCDGEHFBAO;
			EHOCPACNPBN = FAGMGGJEEDO.EHOCPACNPBN;
			EGPCDADEGAM = FAGMGGJEEDO.EGPCDADEGAM;
			CPEAKGBLDIJ = FAGMGGJEEDO.CPEAKGBLDIJ;
			DFBDAFHJJGF = FAGMGGJEEDO.DFBDAFHJJGF;
			MICMLONKFJF = FAGMGGJEEDO.MICMLONKFJF;
			HJAMBANEMFE = FAGMGGJEEDO.HJAMBANEMFE;
			GEHDGIPELJC = FAGMGGJEEDO.GEHDGIPELJC;
			HBNMKCEBIFG = FAGMGGJEEDO.HBNMKCEBIFG;
			IGCNNBMKLBP = FAGMGGJEEDO.IGCNNBMKLBP;
			EHOCPACNPBN = FAGMGGJEEDO.EHOCPACNPBN;
			if (IHCHOJFOAAJ != FAGMGGJEEDO.IHCHOJFOAAJ)
			{
				MKBACBHADCP = true;
			}
		}

		public bool BBPNINNIFDD(int GLMHFKJLMDP)
		{
			if (GLMHFKJLMDP <= 0)
			{
				return false;
			}
			if (HBNMKCEBIFG.Key != GLMHFKJLMDP)
			{
				return HBNMKCEBIFG.Value == GLMHFKJLMDP;
			}
			return true;
		}

		public void NIJCKENBIHJ()
		{
			GLMHFKJLMDP = 0;
			IHCHOJFOAAJ = 0;
			FJLPDJOIEAI = 0uL;
			CPEAKGBLDIJ = 0;
			MICMLONKFJF = 0u;
			HJAMBANEMFE = 0u;
			GEHDGIPELJC = 0u;
			FPGEFLMBLHH = null;
			HBNMKCEBIFG = default;
			IGCNNBMKLBP = default;
			EHOCPACNPBN = -1;
		}

		public void EDMBNADCAFE(LNLPANGIKFA FAGMGGJEEDO)
		{
			JCMBPEKCOJD.PJBKOJGDLMI(FAGMGGJEEDO);
			FAGMGGJEEDO.PJBKOJGDLMI(this);
			PJBKOJGDLMI(JCMBPEKCOJD);
			if (IHCHOJFOAAJ != FAGMGGJEEDO.IHCHOJFOAAJ)
			{
				MKBACBHADCP = true;
				FAGMGGJEEDO.MKBACBHADCP = true;
			}
		}
	}

	public class NFIPBFEBNPG
	{
		public KIGIFPPMDJM OHOBGIGFMNL;

		public int BDCDGEHFBAO;

		public ulong FJLPDJOIEAI;

		public string LOFOELMBDBM;

		public int IHCHOJFOAAJ;

		public int GLMHFKJLMDP;

		public int JJDBINEHHEK;

		public bool MAKMDPMDNGE;

		public bool FELDJKGOPLL;

		public bool JLKKIELGBJL;

		public int DFEOLOMNKLF;

		public int FEPEPHPEMFG;

		public bool AEGBDPPNNHC;

		public bool GEKEBBMFKJH;

		public bool FNHGFHMBMMB;

		public bool OHCCLHJDJLH;

		public long IHDFBIAIDIE;

		public StageSide HPMLIOLJFFH;

		public NFIPBFEBNPG()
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

	public struct NJJPGFKADHH
	{
		public int FJLPDJOIEAI;

		public int IHCHOJFOAAJ;

		public StageSide HPMLIOLJFFH;

		public KIGIFPPMDJM OHOBGIGFMNL;
	}

	public class CHDBNPEIKAC
	{
		private readonly KCNALCBOMGF JMCIPLKBBGP;

		private GameObject BLPPCBEOKGP;

		private List<NFIPBFEBNPG> CIOLIJICOPN = new List<NFIPBFEBNPG>();

		private List<NFIPBFEBNPG> BNHABBBPCLF;

		private List<NFIPBFEBNPG> FFLOHJDKPJO;

		private List<NFIPBFEBNPG> MOBDOOECLBB;

		public DGHGNGIONNK OPPFBBOPKHN;

		private List<CHNMGOANFMB> KAOAOEOAODF = new List<CHNMGOANFMB>();

		[CompilerGenerated]
		private int GIMHJBEONBK__BackingField;

		private List<uint> ODPLINMJMHO;

		public int DDEIKODOIEO;

		public bool OFLGPAKGKCC;

		private List<NJJPGFKADHH> IFKLBCNLFKJ = new List<NJJPGFKADHH>();

		public int PEIAFNOBIKC
		{
			[CompilerGenerated]
			get
			{
				return GIMHJBEONBK__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				GIMHJBEONBK__BackingField = value;
			}
		}

		private int OJMNLPLGJFI(NFIPBFEBNPG ACCGGGPIHAM, NFIPBFEBNPG FMDHHEJLPML)
		{
			if (ACCGGGPIHAM == null)
			{
				return -1;
			}
			if (FMDHHEJLPML == null)
			{
				return -1;
			}
			return 0;
		}

		public CHDBNPEIKAC(KCNALCBOMGF DOOKDDOEPED)
		{
			JMCIPLKBBGP = DOOKDDOEPED;
			MOBDOOECLBB = new List<NFIPBFEBNPG>();
			BLPPCBEOKGP = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("UICommonFramework/ComChrInfoItemV2.prefab", MOAEJIFDJCF: false);
			int num = DOOKDDOEPED.PENPPFHAHML.PLIAKPIMEOB.PAPJDGEPNMB;
			JMCIPLKBBGP.MFAEDABLJDB.OLKIHNNIILJ.FNDPOPNPFMI = JLOIKKKBKDG;
			JMCIPLKBBGP.MFAEDABLJDB.OLKIHNNIILJ.PLPAJEHLGFB = KPALKOKPGMA;
			Singleton<MessageSystemEx>.Instance.AddListener(101115u, KDDAIFGOBED);
			KDDAIFGOBED(null);
			OPPFBBOPKHN = ((num == 28) ? DGHGNGIONNK.OnlyPreset : DGHGNGIONNK.Normal);
			HNOIJIAPLAD pLIAKPIMEOB = JMCIPLKBBGP.PENPPFHAHML.PLIAKPIMEOB;
			if (pLIAKPIMEOB.GAFOCGPFANB != 1)
			{
				return;
			}
			IFKLBCNLFKJ.Clear();
			DMJNHIBCJJB dataById = LKPKEOCIFAI.GLOPHNCFOEB.GetDataById(pLIAKPIMEOB.KIJEOHHPNNB);
			if (dataById == null)
			{
				return;
			}
			string[] array = dataById.ABNMNMJIBJI.Split('|');
			foreach (string obj in array)
			{
				NJJPGFKADHH item = default;
				string[] array2 = obj.Split(':');
				item.IHCHOJFOAAJ = array2[1].BGEHJPHGIKO();
				item.FJLPDJOIEAI = array2[0].BGEHJPHGIKO();
				switch (array2[3].BGEHJPHGIKO())
				{
				case 1:
					item.HPMLIOLJFFH = StageSide.Player1;
					break;
				case 2:
					item.HPMLIOLJFFH = StageSide.Player2;
					break;
				case 3:
					item.HPMLIOLJFFH = StageSide.Player3;
					break;
				case 4:
					item.HPMLIOLJFFH = StageSide.Player4;
					break;
				}
				KIGIFPPMDJM dataById2 = LKPKEOCIFAI.BFMCMPGPCLP.GetDataById(item.IHCHOJFOAAJ);
				if (dataById2 != null)
				{
					item.OHOBGIGFMNL = dataById2;
				}
				IFKLBCNLFKJ.Add(item);
			}
		}

		public void PPPFDLAENMP(bool IMBDBDFDNLH)
		{
			foreach (CHNMGOANFMB item in KAOAOEOAODF)
			{
				item.OCHEEHEMFOP(IMBDBDFDNLH);
			}
		}

		public void OOBMAFNFHCM(bool NGGAGLCLPCC = false)
		{
			PEIAFNOBIKC = 0;
			BNHABBBPCLF?.Clear();
			if (BNHABBBPCLF == null)
			{
				BNHABBBPCLF = new List<NFIPBFEBNPG>();
			}
			FFLOHJDKPJO?.Clear();
			if (FFLOHJDKPJO == null)
			{
				FFLOHJDKPJO = new List<NFIPBFEBNPG>(4);
			}
			if (OPPFBBOPKHN == DGHGNGIONNK.Normal)
			{
				ONKJIGELEBJ(IFKLBCNLFKJ, JMCIPLKBBGP.PENPPFHAHML.PLIAKPIMEOB.PAPJDGEPNMB);
			}
			CIOLIJICOPN.Clear();
			foreach (NFIPBFEBNPG item in BNHABBBPCLF)
			{
				if (item != null)
				{
					MFENDFDOPDM(CIOLIJICOPN, item);
				}
			}
			foreach (NFIPBFEBNPG item2 in BNHABBBPCLF)
			{
				foreach (LNLPANGIKFA item3 in JMCIPLKBBGP.NCLGCMHLNNA)
				{
					if (item3.OJHDNPCFBLE && item3.IHCHOJFOAAJ == item2.IHCHOJFOAAJ && item3.FJLPDJOIEAI == item2.FJLPDJOIEAI && !FFLOHJDKPJO.Contains(item2))
					{
						FFLOHJDKPJO.Add(item2);
					}
				}
			}
			foreach (NFIPBFEBNPG item4 in FFLOHJDKPJO)
			{
				item4.FNHGFHMBMMB = true;
			}
			foreach (NFIPBFEBNPG item5 in CIOLIJICOPN)
			{
				KIGIFPPMDJM dataById = LKPKEOCIFAI.BFMCMPGPCLP.GetDataById(item5.GLMHFKJLMDP);
				foreach (NFIPBFEBNPG item6 in FFLOHJDKPJO)
				{
					KIGIFPPMDJM dataById2 = LKPKEOCIFAI.BFMCMPGPCLP.GetDataById(item6.GLMHFKJLMDP);
					if (dataById.BJHIGAPDGBP == dataById2.BJHIGAPDGBP && item5.GLMHFKJLMDP != item6.GLMHFKJLMDP)
					{
						item5.OHCCLHJDJLH = true;
						break;
					}
					item5.OHCCLHJDJLH = false;
				}
			}
			List<NFIPBFEBNPG> list = new List<NFIPBFEBNPG>();
			foreach (NFIPBFEBNPG item7 in CIOLIJICOPN)
			{
				if (item7 != null)
				{
					list.Add(item7);
				}
			}
			CIOLIJICOPN = list;
			if (DDEIKODOIEO == -1)
			{
				CIOLIJICOPN.Sort(OLEBHCLNFGB);
			}
			else if (DDEIKODOIEO == 0 && OFLGPAKGKCC)
			{
				CIOLIJICOPN.Sort(OAGGLLPHFBC);
			}
			else if (DDEIKODOIEO == 0 && !OFLGPAKGKCC)
			{
				CIOLIJICOPN.Sort(IIGLAMFGCPF);
			}
			else if (DDEIKODOIEO == 1 && OFLGPAKGKCC)
			{
				CIOLIJICOPN.Sort(ILMIJHJKJJH);
			}
			else if (DDEIKODOIEO == 1 && !OFLGPAKGKCC)
			{
				CIOLIJICOPN.Sort(IFJBNLCLNHO);
			}
			else if (DDEIKODOIEO == 2 && OFLGPAKGKCC)
			{
				CIOLIJICOPN.Sort(EHOGJELGCEO);
			}
			else if (DDEIKODOIEO == 2 && !OFLGPAKGKCC)
			{
				CIOLIJICOPN.Sort(AKLPEHNIGEI);
			}
			if (JMCIPLKBBGP.MFAEDABLJDB.IONJDJPDNKG != null)
			{
				JMCIPLKBBGP.MFAEDABLJDB.IONJDJPDNKG.gameObject.SetActive(CIOLIJICOPN.Count == 0);
			}
			JMCIPLKBBGP.MFAEDABLJDB.OLKIHNNIILJ.NDHGHLJMJKB = CIOLIJICOPN.Count;
			JMCIPLKBBGP.MFAEDABLJDB.OLKIHNNIILJ.OOBMAFNFHCM();
			if (JMCIPLKBBGP.PENPPFHAHML.LHOCMAKAKIC && JMCIPLKBBGP.FCOAIIHFEFJ == DMMKAGLKBOI.Robot && JMCIPLKBBGP != null)
			{
				JMCIPLKBBGP.LGNDDDBNLPA(CIOLIJICOPN.Count == 0);
			}
			if (NGGAGLCLPCC)
			{
				JMCIPLKBBGP.MFAEDABLJDB.OLKIHNNIILJ.ABIEAFHLELM = 1f;
			}
		}

		public void NHDMAFCHFIK(int IHCHOJFOAAJ, ulong FJLPDJOIEAI = 0uL, bool MKOMFJHMJPE = false)
		{
			if (MKOMFJHMJPE)
			{
				foreach (NFIPBFEBNPG item in BNHABBBPCLF)
				{
					item.AEGBDPPNNHC = item.IHCHOJFOAAJ == IHCHOJFOAAJ;
				}
			}
			else
			{
				foreach (NFIPBFEBNPG item2 in BNHABBBPCLF)
				{
					item2.AEGBDPPNNHC = item2.FJLPDJOIEAI == FJLPDJOIEAI && item2.IHCHOJFOAAJ == IHCHOJFOAAJ;
				}
			}
			foreach (CHNMGOANFMB item3 in KAOAOEOAODF)
			{
				bool ePBGDCGFGFC = JMCIPLKBBGP.KHJEHOJMGDL(item3.KCIPGHLBBGI, item3.DMLAAAJAFLL.FJLPDJOIEAI);
				item3.FPJAMOLLBHO(ePBGDCGFGFC);
				item3.FHLEGIMFMEG();
			}
		}

		private int EHOGJELGCEO(NFIPBFEBNPG ACCGGGPIHAM, NFIPBFEBNPG FMDHHEJLPML)
		{
			int num = OJMNLPLGJFI(ACCGGGPIHAM, FMDHHEJLPML);
			if (num != 0)
			{
				return num;
			}
			if (HBGLOLBPHID(ACCGGGPIHAM, FMDHHEJLPML, out var IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (ACCGGGPIHAM.FNHGFHMBMMB && !FMDHHEJLPML.FNHGFHMBMMB)
			{
				return -1;
			}
			if (!ACCGGGPIHAM.FNHGFHMBMMB && FMDHHEJLPML.FNHGFHMBMMB)
			{
				return 1;
			}
			if (FMDHHEJLPML.BDCDGEHFBAO - ACCGGGPIHAM.BDCDGEHFBAO != 0)
			{
				if (ACCGGGPIHAM.BDCDGEHFBAO - FMDHHEJLPML.BDCDGEHFBAO <= 0)
				{
					return -1;
				}
				return 1;
			}
			return ACCGGGPIHAM.IHCHOJFOAAJ - FMDHHEJLPML.IHCHOJFOAAJ;
		}

		private int OLEBHCLNFGB(NFIPBFEBNPG ACCGGGPIHAM, NFIPBFEBNPG FMDHHEJLPML)
		{
			if (HBGLOLBPHID(ACCGGGPIHAM, FMDHHEJLPML, out var IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (ACCGGGPIHAM.FNHGFHMBMMB && !FMDHHEJLPML.FNHGFHMBMMB)
			{
				return -1;
			}
			if (!ACCGGGPIHAM.FNHGFHMBMMB && FMDHHEJLPML.FNHGFHMBMMB)
			{
				return 1;
			}
			if (ACCGGGPIHAM.DFEOLOMNKLF == 0)
			{
				return 1;
			}
			if (FMDHHEJLPML.DFEOLOMNKLF == 0)
			{
				return -1;
			}
			int num = (ACCGGGPIHAM.MAKMDPMDNGE ? 10 : 0);
			if (ACCGGGPIHAM.FELDJKGOPLL)
			{
				num++;
			}
			int num2 = (FMDHHEJLPML.MAKMDPMDNGE ? 10 : 0);
			if (FMDHHEJLPML.FELDJKGOPLL)
			{
				num2++;
			}
			if (num != num2)
			{
				return num2 - num;
			}
			if (ACCGGGPIHAM.BDCDGEHFBAO != FMDHHEJLPML.BDCDGEHFBAO)
			{
				return FMDHHEJLPML.BDCDGEHFBAO - ACCGGGPIHAM.BDCDGEHFBAO;
			}
			if (ACCGGGPIHAM.JJDBINEHHEK != FMDHHEJLPML.JJDBINEHHEK)
			{
				return FMDHHEJLPML.JJDBINEHHEK - ACCGGGPIHAM.JJDBINEHHEK;
			}
			return FMDHHEJLPML.IHCHOJFOAAJ - ACCGGGPIHAM.IHCHOJFOAAJ;
		}

		public void EMHKMJEDOBN()
		{
			foreach (CHNMGOANFMB item in KAOAOEOAODF)
			{
				item.FPJAMOLLBHO(EPBGDCGFGFC: false);
			}
		}

		public void EJIFEKBPJOB()
		{
			JMCIPLKBBGP?.GCIIHOAGMHH.NHDMAFCHFIK(0, 0uL);
			foreach (NFIPBFEBNPG item in CIOLIJICOPN)
			{
				if (!item.FNHGFHMBMMB && !item.OHCCLHJDJLH)
				{
					JMCIPLKBBGP.NMIAKKDMMJK.ACKHELIEMDB(item, DOPNDNCHIAB: true);
					break;
				}
			}
		}

		private int IFJBNLCLNHO(NFIPBFEBNPG ACCGGGPIHAM, NFIPBFEBNPG FMDHHEJLPML)
		{
			int num = OJMNLPLGJFI(ACCGGGPIHAM, FMDHHEJLPML);
			if (num != 0)
			{
				return num;
			}
			if (HBGLOLBPHID(ACCGGGPIHAM, FMDHHEJLPML, out var IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (ACCGGGPIHAM.FNHGFHMBMMB && !FMDHHEJLPML.FNHGFHMBMMB)
			{
				return -1;
			}
			if (!ACCGGGPIHAM.FNHGFHMBMMB && FMDHHEJLPML.FNHGFHMBMMB)
			{
				return 1;
			}
			if (FMDHHEJLPML.IHDFBIAIDIE - ACCGGGPIHAM.IHDFBIAIDIE != 0L)
			{
				if (FMDHHEJLPML.IHDFBIAIDIE - ACCGGGPIHAM.IHDFBIAIDIE <= 0)
				{
					return -1;
				}
				return 1;
			}
			return FMDHHEJLPML.IHCHOJFOAAJ - ACCGGGPIHAM.IHCHOJFOAAJ;
		}

		private void KPALKOKPGMA(int JFDBEBMJNEE, LoopGridViewItem EFAKEPODPEA)
		{
			NFIPBFEBNPG nFIPBFEBNPG = CIOLIJICOPN.get_Item(JFDBEBMJNEE);
			CHNMGOANFMB cHNMGOANFMB = EFAKEPODPEA.DMLAAAJAFLL as CHNMGOANFMB;
			int num = JMCIPLKBBGP.PENPPFHAHML.PLIAKPIMEOB.PAPJDGEPNMB;
			bool dNHHPGLJFGP = 25 == num || 28 == num;
			cHNMGOANFMB.MPCNKJNKGOL(nFIPBFEBNPG, dNHHPGLJFGP, JJGCJDLBELD: false, nFIPBFEBNPG.JJDBINEHHEK);
			bool ePBGDCGFGFC = JMCIPLKBBGP.KHJEHOJMGDL(cHNMGOANFMB.KCIPGHLBBGI, cHNMGOANFMB.DMLAAAJAFLL.FJLPDJOIEAI);
			cHNMGOANFMB.FPJAMOLLBHO(ePBGDCGFGFC);
		}

		public void MHEEICBDOEE()
		{
			if (BLPPCBEOKGP != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(BLPPCBEOKGP);
				BLPPCBEOKGP = null;
			}
			foreach (CHNMGOANFMB item in KAOAOEOAODF)
			{
				item.MHEEICBDOEE();
			}
			Singleton<MessageSystemEx>.Instance.RemoveListener(101115u, KDDAIFGOBED);
		}

		private bool HBGLOLBPHID(NFIPBFEBNPG ACCGGGPIHAM, NFIPBFEBNPG FMDHHEJLPML, out int IMBDBDFDNLH)
		{
			if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
			{
				/*Error near IL_0007: Invalid branch target*/;
			}
			_ = 3;
			/*Error near IL_001c: Invalid branch target*/;
		}

		private int BJJPJHPPHCJ(NFIPBFEBNPG ACCGGGPIHAM, NFIPBFEBNPG FMDHHEJLPML)
		{
			int num = OJMNLPLGJFI(ACCGGGPIHAM, FMDHHEJLPML);
			if (num != 0)
			{
				return num;
			}
			if (HBGLOLBPHID(ACCGGGPIHAM, FMDHHEJLPML, out var IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (ACCGGGPIHAM.FNHGFHMBMMB && !FMDHHEJLPML.FNHGFHMBMMB)
			{
				return -1;
			}
			if (!ACCGGGPIHAM.FNHGFHMBMMB && FMDHHEJLPML.FNHGFHMBMMB)
			{
				return 1;
			}
			if (FMDHHEJLPML.JJDBINEHHEK - ACCGGGPIHAM.JJDBINEHHEK != 0)
			{
				if (ACCGGGPIHAM.JJDBINEHHEK - FMDHHEJLPML.JJDBINEHHEK <= 0)
				{
					return -1;
				}
				return 1;
			}
			return ACCGGGPIHAM.IHCHOJFOAAJ - FMDHHEJLPML.IHCHOJFOAAJ;
		}

		private void JLOIKKKBKDG(LoopGridViewItem AOOJHHPFEPH)
		{
			CHNMGOANFMB item = (CHNMGOANFMB)(AOOJHHPFEPH.DMLAAAJAFLL = new CHNMGOANFMB(AOOJHHPFEPH.HEBBAPGFALO, JMCIPLKBBGP.NMIAKKDMMJK));
			KAOAOEOAODF.Add(item);
		}

		public int AHEGANFEODF()
		{
			return CIOLIJICOPN.Count;
		}

		private int ILMIJHJKJJH(NFIPBFEBNPG ACCGGGPIHAM, NFIPBFEBNPG FMDHHEJLPML)
		{
			int num = OJMNLPLGJFI(ACCGGGPIHAM, FMDHHEJLPML);
			if (num != 0)
			{
				return num;
			}
			if (HBGLOLBPHID(ACCGGGPIHAM, FMDHHEJLPML, out var IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (ACCGGGPIHAM.FNHGFHMBMMB && !FMDHHEJLPML.FNHGFHMBMMB)
			{
				return -1;
			}
			if (!ACCGGGPIHAM.FNHGFHMBMMB && FMDHHEJLPML.FNHGFHMBMMB)
			{
				return 1;
			}
			if (FMDHHEJLPML.IHDFBIAIDIE - ACCGGGPIHAM.IHDFBIAIDIE != 0L)
			{
				if (ACCGGGPIHAM.IHDFBIAIDIE - FMDHHEJLPML.IHDFBIAIDIE <= 0)
				{
					return -1;
				}
				return 1;
			}
			return ACCGGGPIHAM.IHCHOJFOAAJ - FMDHHEJLPML.IHCHOJFOAAJ;
		}

		public void AOJKIFAFJKO()
		{
			foreach (CHNMGOANFMB item in KAOAOEOAODF)
			{
				item.OCJHPGDFPFE(IMBDBDFDNLH: false);
			}
		}

		private int AKLPEHNIGEI(NFIPBFEBNPG ACCGGGPIHAM, NFIPBFEBNPG FMDHHEJLPML)
		{
			int num = OJMNLPLGJFI(ACCGGGPIHAM, FMDHHEJLPML);
			if (num != 0)
			{
				return num;
			}
			if (HBGLOLBPHID(ACCGGGPIHAM, FMDHHEJLPML, out var IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (ACCGGGPIHAM.FNHGFHMBMMB && !FMDHHEJLPML.FNHGFHMBMMB)
			{
				return -1;
			}
			if (!ACCGGGPIHAM.FNHGFHMBMMB && FMDHHEJLPML.FNHGFHMBMMB)
			{
				return 1;
			}
			if (FMDHHEJLPML.BDCDGEHFBAO - ACCGGGPIHAM.BDCDGEHFBAO != 0)
			{
				if (FMDHHEJLPML.BDCDGEHFBAO - ACCGGGPIHAM.BDCDGEHFBAO <= 0)
				{
					return -1;
				}
				return 1;
			}
			return FMDHHEJLPML.IHCHOJFOAAJ - ACCGGGPIHAM.IHCHOJFOAAJ;
		}

		private void KDDAIFGOBED(DNJBEJGCEKM IHIJNGMLPPK)
		{
		}

		private void ONKJIGELEBJ(List<NJJPGFKADHH> DMLAAAJAFLL, int FHHHHHIMABG)
		{
			bool flag = MOBDOOECLBB.Count == 0;
			uint num = JMCIPLKBBGP.PENPPFHAHML.PLIAKPIMEOB.BDJMJJMOJBK;
			foreach (NJJPGFKADHH item in DMLAAAJAFLL)
			{
				MFENDFDOPDM(BNHABBBPCLF, new NFIPBFEBNPG
				{
					IHCHOJFOAAJ = item.FJLPDJOIEAI,
					FJLPDJOIEAI = (ulong)item.FJLPDJOIEAI,
					GLMHFKJLMDP = item.IHCHOJFOAAJ,
					OHOBGIGFMNL = item.OHOBGIGFMNL,
					LOFOELMBDBM = JPKBLHJDOAI.MEKONCAOKFG(item.OHOBGIGFMNL.MOLMKCBPIAH),
					BDCDGEHFBAO = 0,
					JJDBINEHHEK = item.OHOBGIGFMNL.DNODFMAFGGN + (int)num,
					DFEOLOMNKLF = 1,
					FEPEPHPEMFG = 1,
					HPMLIOLJFFH = item.HPMLIOLJFFH
				});
				if (flag)
				{
					MOBDOOECLBB.Add(new NFIPBFEBNPG
					{
						IHCHOJFOAAJ = item.FJLPDJOIEAI,
						FJLPDJOIEAI = (ulong)item.FJLPDJOIEAI,
						GLMHFKJLMDP = item.IHCHOJFOAAJ,
						OHOBGIGFMNL = item.OHOBGIGFMNL,
						LOFOELMBDBM = JPKBLHJDOAI.MEKONCAOKFG(item.OHOBGIGFMNL.MOLMKCBPIAH),
						BDCDGEHFBAO = 1,
						JJDBINEHHEK = item.OHOBGIGFMNL.DNODFMAFGGN + (int)num,
						DFEOLOMNKLF = 1,
						FEPEPHPEMFG = 1,
						HPMLIOLJFFH = item.HPMLIOLJFFH
					});
				}
			}
		}

		public bool MKGFFKFFPMO(int IHCHOJFOAAJ, ulong FJLPDJOIEAI, out NFIPBFEBNPG DCAPJGFNDFA)
		{
			foreach (NFIPBFEBNPG item in BNHABBBPCLF)
			{
				if (item.FJLPDJOIEAI == FJLPDJOIEAI && item.IHCHOJFOAAJ == IHCHOJFOAAJ)
				{
					DCAPJGFNDFA = item;
					return true;
				}
			}
			foreach (NFIPBFEBNPG item2 in MOBDOOECLBB)
			{
				if (item2.FJLPDJOIEAI == FJLPDJOIEAI && item2.IHCHOJFOAAJ == IHCHOJFOAAJ)
				{
					DCAPJGFNDFA = item2;
					return true;
				}
			}
			DCAPJGFNDFA = null;
			return false;
		}

		public NFIPBFEBNPG KOFIEOGGGPK()
		{
			foreach (NFIPBFEBNPG item in CIOLIJICOPN)
			{
				if (item.AEGBDPPNNHC)
				{
					return item;
				}
			}
			return null;
		}

		private void MFENDFDOPDM(List<NFIPBFEBNPG> JPFCMHEDDEJ, NFIPBFEBNPG DMLAAAJAFLL, bool CKMLDMLGOAH = false)
		{
			if (!JMCIPLKBBGP.JNIFOMPDPED.BKOOEELFODE(DMLAAAJAFLL))
			{
				return;
			}
			foreach (LNLPANGIKFA item in JMCIPLKBBGP.NCLGCMHLNNA)
			{
				if (item.IHCHOJFOAAJ == DMLAAAJAFLL.IHCHOJFOAAJ && item.FJLPDJOIEAI == DMLAAAJAFLL.FJLPDJOIEAI && !FFLOHJDKPJO.Contains(DMLAAAJAFLL))
				{
					FFLOHJDKPJO.Add(DMLAAAJAFLL);
				}
			}
			DMLAAAJAFLL.FNHGFHMBMMB = false;
			JPFCMHEDDEJ.Add(DMLAAAJAFLL);
		}

		private int OAGGLLPHFBC(NFIPBFEBNPG ACCGGGPIHAM, NFIPBFEBNPG FMDHHEJLPML)
		{
			int num = OJMNLPLGJFI(ACCGGGPIHAM, FMDHHEJLPML);
			if (num != 0)
			{
				return num;
			}
			if (HBGLOLBPHID(ACCGGGPIHAM, FMDHHEJLPML, out var IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (ACCGGGPIHAM.FNHGFHMBMMB && !FMDHHEJLPML.FNHGFHMBMMB)
			{
				return -1;
			}
			if (!ACCGGGPIHAM.FNHGFHMBMMB && FMDHHEJLPML.FNHGFHMBMMB)
			{
				return 1;
			}
			if (FMDHHEJLPML.OHOBGIGFMNL.LLHOLOLDGHL - ACCGGGPIHAM.OHOBGIGFMNL.LLHOLOLDGHL != 0)
			{
				if (ACCGGGPIHAM.OHOBGIGFMNL.LLHOLOLDGHL - FMDHHEJLPML.OHOBGIGFMNL.LLHOLOLDGHL <= 0)
				{
					return -1;
				}
				return 1;
			}
			return ACCGGGPIHAM.IHCHOJFOAAJ - FMDHHEJLPML.IHCHOJFOAAJ;
		}

		private int MBDIOELAGGH(NFIPBFEBNPG ACCGGGPIHAM, NFIPBFEBNPG FMDHHEJLPML)
		{
			int num = OJMNLPLGJFI(ACCGGGPIHAM, FMDHHEJLPML);
			if (num != 0)
			{
				return num;
			}
			if (HBGLOLBPHID(ACCGGGPIHAM, FMDHHEJLPML, out var IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (ACCGGGPIHAM.FNHGFHMBMMB && !FMDHHEJLPML.FNHGFHMBMMB)
			{
				return -1;
			}
			if (!ACCGGGPIHAM.FNHGFHMBMMB && FMDHHEJLPML.FNHGFHMBMMB)
			{
				return 1;
			}
			if (FMDHHEJLPML.JJDBINEHHEK - ACCGGGPIHAM.JJDBINEHHEK != 0)
			{
				if (FMDHHEJLPML.JJDBINEHHEK - ACCGGGPIHAM.JJDBINEHHEK <= 0)
				{
					return -1;
				}
				return 1;
			}
			return FMDHHEJLPML.IHCHOJFOAAJ - ACCGGGPIHAM.IHCHOJFOAAJ;
		}

		private int IIGLAMFGCPF(NFIPBFEBNPG ACCGGGPIHAM, NFIPBFEBNPG FMDHHEJLPML)
		{
			int num = OJMNLPLGJFI(ACCGGGPIHAM, FMDHHEJLPML);
			if (num != 0)
			{
				return num;
			}
			if (HBGLOLBPHID(ACCGGGPIHAM, FMDHHEJLPML, out var IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (ACCGGGPIHAM.FNHGFHMBMMB && !FMDHHEJLPML.FNHGFHMBMMB)
			{
				return -1;
			}
			if (!ACCGGGPIHAM.FNHGFHMBMMB && FMDHHEJLPML.FNHGFHMBMMB)
			{
				return 1;
			}
			if (FMDHHEJLPML.OHOBGIGFMNL.LLHOLOLDGHL - ACCGGGPIHAM.OHOBGIGFMNL.LLHOLOLDGHL != 0)
			{
				if (FMDHHEJLPML.OHOBGIGFMNL.LLHOLOLDGHL - ACCGGGPIHAM.OHOBGIGFMNL.LLHOLOLDGHL <= 0)
				{
					return -1;
				}
				return 1;
			}
			return FMDHHEJLPML.IHCHOJFOAAJ - ACCGGGPIHAM.IHCHOJFOAAJ;
		}
	}

	public class CHNMGOANFMB
	{
		private readonly HABCBCNJMKH JHLPAPKEKJK;

		private NFIPBFEBNPG PCCOADKMDPB;

		private bool HJEMLJEODFO = true;

		private bool ELMDOAJLKMH;

		private readonly Image APLDGLOIGAM;

		private readonly Button CAAHHOLMCNP;

		private readonly Text MPIDDBOICMA;

		private Image OABJECGEHNF;

		private Image PGPAHPODFBG;

		private Text CFKANPEJPLI;

		private RectTransform EOMIAAGBBKH;

		private readonly Image KEBLDNEDFAK;

		private Transform CJGFONMPCII;

		private Transform ENFKDADLMHP;

		private Transform BELIMNEPBFH;

		private Text NOLCJHJFEJC;

		private Transform GIJFIOGGJPB;

		private Transform MCELNMAFCMM;

		private Transform BIOAEFCDNDH;

		private Transform KOCDJAMIGKF;

		private Transform EDODHDOANPL;

		private Transform FPDKOGNFAPC;

		private Image PPBAIKNINKA;

		private GameObject ANPHBEPEKCJ;

		public int KCIPGHLBBGI
		{
			get
			{
				if (PCCOADKMDPB == null)
				{
					return 0;
				}
				return PCCOADKMDPB.IHCHOJFOAAJ;
			}
		}

		public NFIPBFEBNPG DMLAAAJAFLL => PCCOADKMDPB;

		public void OCHEEHEMFOP(bool IMBDBDFDNLH)
		{
			if (!IMBDBDFDNLH && ELMDOAJLKMH)
			{
				JHLPAPKEKJK.AIJNCAPLLCJ(PCCOADKMDPB);
				ELMDOAJLKMH = false;
			}
			HJEMLJEODFO = IMBDBDFDNLH;
		}

		public CHNMGOANFMB(Transform IIHMKDNGOAA, HABCBCNJMKH OCJGCICHDJA)
		{
			JHLPAPKEKJK = OCJGCICHDJA;
			APLDGLOIGAM = BJELBPNBMGF.HFDJAMHIMAA<Image>(IIHMKDNGOAA, "GrpContent/GrpChrIcon/Img_Icon");
			MPIDDBOICMA = BJELBPNBMGF.HFDJAMHIMAA<Text>(IIHMKDNGOAA, "GrpContent/GrpLevel/Text_Level");
			CFKANPEJPLI = BJELBPNBMGF.HFDJAMHIMAA<Text>(IIHMKDNGOAA, "GrpContent/GrpWeaponType/Text_WeaponName");
			EOMIAAGBBKH = BJELBPNBMGF.HFDJAMHIMAA<RectTransform>(IIHMKDNGOAA, "Trans_GrpHpBar");
			KEBLDNEDFAK = BJELBPNBMGF.HFDJAMHIMAA<Image>(IIHMKDNGOAA, "Trans_GrpHpBar/Img_Hp");
			CAAHHOLMCNP = IIHMKDNGOAA.GetComponent<Button>();
			LuaBindingNew component = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
			PGPAHPODFBG = BJELBPNBMGF.HFDJAMHIMAA<Image>(IIHMKDNGOAA, "GrpContent/GrpQualityCor/GrpBottomLine/Img_BottomLine");
			Transform transform = IIHMKDNGOAA.Find("GrpContent/GrpElement");
			if (transform != null)
			{
				transform.gameObject.SetActive(value: false);
			}
			OABJECGEHNF = BJELBPNBMGF.HFDJAMHIMAA<Image>(IIHMKDNGOAA, "GrpContent/GrpElement/ComElementItemV2/Image_ElementIcon");
			NOLCJHJFEJC = BJELBPNBMGF.HFDJAMHIMAA<Text>(IIHMKDNGOAA, "GrpContent/Trans_GrpPlayerName/Text_Name");
			NOLCJHJFEJC.gameObject.SetActive(value: false);
			FPDKOGNFAPC = component.GMBACJEEACH<RectTransform>("mTrans_Duty");
			ANPHBEPEKCJ = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("UICommonFramework/ComDutyItemV2.prefab", MOAEJIFDJCF: false);
			GameObject gameObject = UnityEngine.Object.Instantiate(ANPHBEPEKCJ, FPDKOGNFAPC, worldPositionStays: false);
			if ((bool)gameObject)
			{
				PPBAIKNINKA = BJELBPNBMGF.HFDJAMHIMAA<Image>(gameObject.transform, "Img_DutyIcon");
			}
			FPDKOGNFAPC.gameObject.SetActive(value: false);
			MCELNMAFCMM = IIHMKDNGOAA.Find("Trans_GrpChrDie");
			KOCDJAMIGKF = IIHMKDNGOAA.Find("Trans_Selected");
			EDODHDOANPL = IIHMKDNGOAA.Find("Trans_GrpSameTip");
			BIOAEFCDNDH = IIHMKDNGOAA.Find("Trans_GrpSelNow");
			ScrollRectDragHelper scrollRectDragHelper = ScrollRectDragHelper.GMBACJEEACH(IIHMKDNGOAA.gameObject);
			scrollRectDragHelper.onBeginDrag = BONEDDNPILJ;
			scrollRectDragHelper.onDrag = OnDrag;
			scrollRectDragHelper.onEndDrag = DIHJNMIPNJM;
			scrollRectDragHelper.onClick = LFOBCGNGCPB;
			scrollRectDragHelper.onCancelDrag = CJFFHFJDNJJ;
			if (NCLIFGJMABN.HMPIAHGAOHN())
			{
				CAAHHOLMCNP.onClick.RemoveAllListeners();
				CAAHHOLMCNP.onClick.AddListener(() =>
				{
					LFOBCGNGCPB(CAAHHOLMCNP.gameObject);
				});
			}
			Singleton<MessageSystemEx>.Instance.AddListener(101128u, GGACPDFOAPE);
		}

		private void CJFFHFJDNJJ()
		{
			if (ELMDOAJLKMH)
			{
				JHLPAPKEKJK.AIJNCAPLLCJ(PCCOADKMDPB);
				ELMDOAJLKMH = false;
			}
		}

		public void MPCNKJNKGOL(NFIPBFEBNPG DMLAAAJAFLL, bool DNHHPGLJFGP, bool JJGCJDLBELD, int JJDBINEHHEK)
		{
			ELMDOAJLKMH = false;
			PCCOADKMDPB = DMLAAAJAFLL;
			OCJHPGDFPFE(DMLAAAJAFLL.AEGBDPPNNHC);
			OCHEEHEMFOP(IMBDBDFDNLH: true);
			KOCDJAMIGKF.gameObject.SetActive(DMLAAAJAFLL.FNHGFHMBMMB);
			Animation componentInChildren = BIOAEFCDNDH.GetComponentInChildren<Animation>();
			componentInChildren.Stop();
			componentInChildren.Play();
			EDODHDOANPL.KJKHOEOBEPE(DMLAAAJAFLL.JLKKIELGBJL);
			APLDGLOIGAM.sprite = APCFNMEIDEM.EGJBNPIIMNB(DMLAAAJAFLL.OHOBGIGFMNL.GECJANICDID);
			MPIDDBOICMA.text = JJDBINEHHEK.ToString();
			PGPAHPODFBG.gameObject.SetActive(value: false);
			EOMIAAGBBKH.gameObject.SetActive(DNHHPGLJFGP);
			if (DNHHPGLJFGP)
			{
				float fillAmount = (float)PCCOADKMDPB.DFEOLOMNKLF / (float)PCCOADKMDPB.FEPEPHPEMFG;
				KEBLDNEDFAK.fillAmount = fillAmount;
				MCELNMAFCMM.gameObject.SetActive(PCCOADKMDPB.DFEOLOMNKLF <= 0);
			}
		}

		private void OnDrag(PointerEventData DMLAAAJAFLL, Vector3 GPAMMKPMLML)
		{
			if (ELMDOAJLKMH)
			{
				JHLPAPKEKJK.HJLOFIINCIN(PCCOADKMDPB, GPAMMKPMLML);
			}
		}

		public void FPJAMOLLBHO(bool EPBGDCGFGFC)
		{
			BIOAEFCDNDH.gameObject.SetActive(EPBGDCGFGFC);
		}

		private void LFOBCGNGCPB(GameObject BPNAMLNEDMJ)
		{
			if (HJEMLJEODFO && PCCOADKMDPB != null)
			{
				JHLPAPKEKJK.ACKHELIEMDB(PCCOADKMDPB, PCCOADKMDPB.DFEOLOMNKLF > 0);
			}
		}

		private void DIHJNMIPNJM(PointerEventData DMLAAAJAFLL, Vector3 GPAMMKPMLML)
		{
			if (ELMDOAJLKMH)
			{
				JHLPAPKEKJK.EOGHFFGOFGL(PCCOADKMDPB, GPAMMKPMLML);
				ELMDOAJLKMH = false;
			}
		}

		private void BONEDDNPILJ(PointerEventData DMLAAAJAFLL, Vector3 GPAMMKPMLML)
		{
			if (DMLAAAJAFLL.pointerId < -1 || ELMDOAJLKMH)
			{
				return;
			}
			ELMDOAJLKMH = false;
			if (HJEMLJEODFO && PCCOADKMDPB != null)
			{
				if (PCCOADKMDPB.DFEOLOMNKLF <= 0)
				{
					PDOCNHDPILG.DLPJCGHFIBL(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(6013L).NHIJNFCHPLL));
				}
				else
				{
					ELMDOAJLKMH = JHLPAPKEKJK.HBAEEHBHGPA(PCCOADKMDPB, GPAMMKPMLML);
				}
			}
		}

		private void GGACPDFOAPE(DNJBEJGCEKM IHIJNGMLPPK)
		{
			EOICOPLMKAL eOICOPLMKAL = Singleton<PDAFHONNGIH>.Instance.GGMBJMLIHEO(PCCOADKMDPB.FJLPDJOIEAI, PCCOADKMDPB.IHCHOJFOAAJ);
			if (eOICOPLMKAL != null)
			{
				MPIDDBOICMA.text = eOICOPLMKAL.JJDBINEHHEK.ToString();
			}
		}

		[CompilerGenerated]
		private void BBCKLDHKJCE()
		{
			LFOBCGNGCPB(CAAHHOLMCNP.gameObject);
		}

		public void OCJHPGDFPFE(bool IMBDBDFDNLH)
		{
			CAAHHOLMCNP.interactable = !IMBDBDFDNLH;
		}

		public void MHEEICBDOEE()
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(ANPHBEPEKCJ);
		}

		public void FHLEGIMFMEG()
		{
			if (PCCOADKMDPB != null)
			{
				OCJHPGDFPFE(PCCOADKMDPB.AEGBDPPNNHC);
			}
		}
	}

	public enum CLBEEFNIPPF
	{
		Gun,
		Enemy
	}

	public class GMMPOINNMHI
	{
		public GCGBHHKAGEM AFALBEJNOGK;

		public bool GMJLAEJJDDM;

		public HCNKHJLGEFJ.BGKLNCJJJPA IOEJANJPEHP;

		public KIGIFPPMDJM LCJGEJKPIFD => IOEJANJPEHP.DMLAAAJAFLL as KIGIFPPMDJM;

		public int JMMBCAFFMFE => (int)((IOEJANJPEHP.DMLAAAJAFLL as KIGIFPPMDJM)?.IHCHOJFOAAJ ?? 0);

		public GMMPOINNMHI()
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

	public class JAOCMGLFPPA
	{
		private readonly BABLHINEDMD JMCIPLKBBGP;

		protected CLBEEFNIPPF DELECJICAMJ;

		private GameObject MHIAGNKKHLG;

		private List<GMMPOINNMHI> MMKCHGCIGMK = new List<GMMPOINNMHI>();

		private List<GCGBHHKAGEM> BNHABBBPCLF;

		private List<HCNKHJLGEFJ.BGKLNCJJJPA> MIIDHGPGCAP;

		private List<GCGBHHKAGEM> FFLOHJDKPJO;

		private List<GCGBHHKAGEM> MOBDOOECLBB;

		private List<GCGBHHKAGEM> KINPHMDNKPF = new List<GCGBHHKAGEM>();

		public DGHGNGIONNK OPPFBBOPKHN;

		private List<DFJADEPAOCP> KAOAOEOAODF = new List<DFJADEPAOCP>();

		public HashSet<int> NAAMOKFHOBO = new HashSet<int>();

		public HashSet<int> GGNBCBBEBGA = new HashSet<int>();

		public HashSet<int> PAMNCMPEDFH = new HashSet<int>();

		public HashSet<int> JJEKKNJLJCA = new HashSet<int>();

		[CompilerGenerated]
		private int GIMHJBEONBK__BackingField;

		public int DDEIKODOIEO;

		public bool OFLGPAKGKCC;

		public bool NGNFGOOKGDA;

		public int PEIAFNOBIKC
		{
			[CompilerGenerated]
			get
			{
				return GIMHJBEONBK__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				GIMHJBEONBK__BackingField = value;
			}
		}

		private OONLPLPJHMF JLOIKKKBKDG()
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(MHIAGNKKHLG);
			DFJADEPAOCP dFJADEPAOCP = new DFJADEPAOCP(gameObject.transform, JMCIPLKBBGP.JAOLDJBEJIH);
			OONLPLPJHMF result = new OONLPLPJHMF
			{
				DNGMPHCIJAM = gameObject,
				DMLAAAJAFLL = dFJADEPAOCP
			};
			KAOAOEOAODF.Add(dFJADEPAOCP);
			return result;
		}

		private unsafe int ILMIJHJKJJH(GCGBHHKAGEM ACCGGGPIHAM, GCGBHHKAGEM FMDHHEJLPML)
		{
			//IL_0048: Invalid comparison between Unknown and F4
			//IL_0057: Invalid comparison between Unknown and I4
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Invalid comparison between Unknown and I4
			//IL_005c: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ == /*Error near IL_0002: Stack underflow*/)
			{
				checked
				{
					if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
					{
						_ = /*Error near IL_0005: Stack underflow*/* /*Error near IL_0005: Stack underflow*/;
						/*Error near IL_0005: Not a type handle*/;
					}
				}
				if (*(int*)(nint)/*Error near IL_001e: Stack underflow*/ >= 490092414)
				{
					_ = *(double*)(nint)/*Error near IL_0026: Stack underflow*/;
					/*Error near IL_0026: Metadata token must be either a methoddef, memberref or methodspec*/;
				}
				if ((int)/*Error near IL_005e: Stack underflow*/ < (int)(short)/*Error near IL_005c: Stack underflow*/)
				{
					goto IL_005e;
				}
			}
			else
			{
				if (7u != 0)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0047: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				if ((float)/*Error near IL_004a: Stack underflow*/ <= *(float*)(nint)/*Error near IL_0048: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_004f: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0054: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0056: Stack underflow*/ <= /*Error near IL_0056: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_005c: Stack underflow*/ == *(int*)(nint)/*Error near IL_0057: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_005e: Stack underflow*/ < /*Error near IL_005e: Stack underflow*/)
				{
					goto IL_005e;
				}
			}
			if ((int)/*Error near IL_0065: Stack underflow*/ < 2)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0067: Stack underflow*/ < /*Error near IL_0067: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0069: Stack underflow*/ <= /*Error near IL_0069: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_006e: Stack underflow*/ > /*Error near IL_006e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0070: Stack underflow*/ <= /*Error near IL_0070: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 5;
			/*Error: End of method reached without returning.*/;
			IL_005e:
			if (/*Error near IL_0060: Stack underflow*/ != /*Error near IL_0060: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 2;
			_ = 1.1361884E-08f;
			/*Error near IL_0066: Unknown opcode: 0x78*/;
		}

		private void OOPDKGCJGJE()
		{
			if (NGNFGOOKGDA && KINPHMDNKPF.Count > 0)
			{
				BNHABBBPCLF.Clear();
			}
			foreach (GCGBHHKAGEM item in KINPHMDNKPF)
			{
				MFENDFDOPDM(BNHABBBPCLF, item);
			}
		}

		private int OLEBHCLNFGB(GCGBHHKAGEM ACCGGGPIHAM, GCGBHHKAGEM FMDHHEJLPML)
		{
			if (ACCGGGPIHAM.JIHLMKLGILI == LBIFKDHGCAC.IMPOIIHANMF.JNLJFEEKDBM.Friend)
			{
				return -1;
			}
			if (HBGLOLBPHID(ACCGGGPIHAM, FMDHHEJLPML, out var IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (ACCGGGPIHAM.FNHGFHMBMMB && !FMDHHEJLPML.FNHGFHMBMMB)
			{
				return -1;
			}
			if (!ACCGGGPIHAM.FNHGFHMBMMB && FMDHHEJLPML.FNHGFHMBMMB)
			{
				return 1;
			}
			if (ACCGGGPIHAM.DFEOLOMNKLF == 0)
			{
				return 1;
			}
			if (FMDHHEJLPML.DFEOLOMNKLF == 0)
			{
				return -1;
			}
			int num = (ACCGGGPIHAM.MAKMDPMDNGE ? 10 : 0);
			if (ACCGGGPIHAM.FELDJKGOPLL)
			{
				num++;
			}
			int num2 = (FMDHHEJLPML.MAKMDPMDNGE ? 10 : 0);
			if (FMDHHEJLPML.FELDJKGOPLL)
			{
				num2++;
			}
			if (num != num2)
			{
				return num2 - num;
			}
			if (ACCGGGPIHAM.BDCDGEHFBAO != FMDHHEJLPML.BDCDGEHFBAO)
			{
				return FMDHHEJLPML.BDCDGEHFBAO - ACCGGGPIHAM.BDCDGEHFBAO;
			}
			if (ACCGGGPIHAM.JJDBINEHHEK != FMDHHEJLPML.JJDBINEHHEK)
			{
				return FMDHHEJLPML.JJDBINEHHEK - ACCGGGPIHAM.JJDBINEHHEK;
			}
			return FMDHHEJLPML.IHCHOJFOAAJ - ACCGGGPIHAM.IHCHOJFOAAJ;
		}

		private int IIGLAMFGCPF(GCGBHHKAGEM ACCGGGPIHAM, GCGBHHKAGEM FMDHHEJLPML)
		{
			int num = OJMNLPLGJFI(ACCGGGPIHAM, FMDHHEJLPML);
			if (num != 0)
			{
				return num;
			}
			if (HBGLOLBPHID(ACCGGGPIHAM, FMDHHEJLPML, out var IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (ACCGGGPIHAM.FNHGFHMBMMB && !FMDHHEJLPML.FNHGFHMBMMB)
			{
				return -1;
			}
			if (!ACCGGGPIHAM.FNHGFHMBMMB && FMDHHEJLPML.FNHGFHMBMMB)
			{
				return 1;
			}
			if (FMDHHEJLPML.OHOBGIGFMNL.LLHOLOLDGHL - ACCGGGPIHAM.OHOBGIGFMNL.LLHOLOLDGHL != 0)
			{
				if (FMDHHEJLPML.OHOBGIGFMNL.LLHOLOLDGHL - ACCGGGPIHAM.OHOBGIGFMNL.LLHOLOLDGHL <= 0)
				{
					return -1;
				}
				return 1;
			}
			return FMDHHEJLPML.IHCHOJFOAAJ - ACCGGGPIHAM.IHCHOJFOAAJ;
		}

		public void PPPFDLAENMP(bool IMBDBDFDNLH)
		{
			foreach (DFJADEPAOCP item in KAOAOEOAODF)
			{
				item.OCHEEHEMFOP(IMBDBDFDNLH);
			}
		}

		private int OAGGLLPHFBC(GCGBHHKAGEM ACCGGGPIHAM, GCGBHHKAGEM FMDHHEJLPML)
		{
			int num = OJMNLPLGJFI(ACCGGGPIHAM, FMDHHEJLPML);
			if (num != 0)
			{
				return num;
			}
			if (HBGLOLBPHID(ACCGGGPIHAM, FMDHHEJLPML, out var IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (ACCGGGPIHAM.FNHGFHMBMMB && !FMDHHEJLPML.FNHGFHMBMMB)
			{
				return -1;
			}
			if (!ACCGGGPIHAM.FNHGFHMBMMB && FMDHHEJLPML.FNHGFHMBMMB)
			{
				return 1;
			}
			if (FMDHHEJLPML.OHOBGIGFMNL.LLHOLOLDGHL - ACCGGGPIHAM.OHOBGIGFMNL.LLHOLOLDGHL != 0)
			{
				if (ACCGGGPIHAM.OHOBGIGFMNL.LLHOLOLDGHL - FMDHHEJLPML.OHOBGIGFMNL.LLHOLOLDGHL <= 0)
				{
					return -1;
				}
				return 1;
			}
			return ACCGGGPIHAM.IHCHOJFOAAJ - FMDHHEJLPML.IHCHOJFOAAJ;
		}

		public void EJIFEKBPJOB()
		{
			JMCIPLKBBGP?.DGAFFKNNKAC.NHDMAFCHFIK(0, 0uL);
			foreach (GMMPOINNMHI item in MMKCHGCIGMK)
			{
				if (item.AFALBEJNOGK != null && !item.AFALBEJNOGK.FNHGFHMBMMB && !item.AFALBEJNOGK.OHCCLHJDJLH)
				{
					JMCIPLKBBGP.JAOLDJBEJIH.ACKHELIEMDB(item.AFALBEJNOGK, DOPNDNCHIAB: true);
					break;
				}
			}
		}

		private void DJMFBPEMBHI(CNAKHGBIELG DMLAAAJAFLL, int FHHHHHIMABG)
		{
			bool flag = MOBDOOECLBB.Count == 0;
			foreach (PMLJBCEJODO value in DMLAAAJAFLL.BOPFNDEBJNI.Values)
			{
				if (LKPKEOCIFAI.ECJDCCKGFKH.GetDataById(value.IHCHOJFOAAJ, ignoreEmpty: true) != null)
				{
					int num = value.PPABBJACPFG(DevelopProperty.MaxHp.OCIGKCMKFJN());
					EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(value.IHCHOJFOAAJ);
					MFENDFDOPDM(BNHABBBPCLF, new GCGBHHKAGEM
					{
						IHCHOJFOAAJ = (int)value.IHCHOJFOAAJ,
						GLMHFKJLMDP = (int)value.IHCHOJFOAAJ,
						EGPCDADEGAM = value.GOOJKACKHMK.HGMCBKNLAEM,
						OHOBGIGFMNL = value.GOPBIHCCKAD,
						EFKLPICPEEE = value,
						FJLPDJOIEAI = 0uL,
						LOFOELMBDBM = JPKBLHJDOAI.MEKONCAOKFG(value.GOPBIHCCKAD.LOFOELMBDBM),
						BDCDGEHFBAO = ((FHHHHHIMABG == 25) ? value.HFIFIIMEGOP : Singleton<JPNCPBHPNLA>.Instance.ECDCOJJMMFD(value)),
						JJDBINEHHEK = eOICOPLMKAL.JJDBINEHHEK,
						GEHDGIPELJC = eOICOPLMKAL.LLAAIHEOMDD,
						DFEOLOMNKLF = Singleton<KILGDGPEMBF>.Instance.LDCPEAGNBFE(FHHHHHIMABG, (uint)value.IHCHOJFOAAJ, num),
						FEPEPHPEMFG = num
					});
					if (flag)
					{
						MOBDOOECLBB.Add(new GCGBHHKAGEM
						{
							IHCHOJFOAAJ = (int)value.IHCHOJFOAAJ,
							GLMHFKJLMDP = (int)value.IHCHOJFOAAJ,
							OHOBGIGFMNL = value.GOPBIHCCKAD,
							EGPCDADEGAM = value.GOOJKACKHMK.HGMCBKNLAEM,
							EFKLPICPEEE = value,
							FJLPDJOIEAI = value.NNKKAGJBKLN,
							LOFOELMBDBM = value.BNFEPOKHABB,
							BDCDGEHFBAO = value.HFIFIIMEGOP,
							JJDBINEHHEK = eOICOPLMKAL.JJDBINEHHEK,
							GEHDGIPELJC = eOICOPLMKAL.LLAAIHEOMDD,
							DFEOLOMNKLF = Singleton<KILGDGPEMBF>.Instance.LDCPEAGNBFE(FHHHHHIMABG, (uint)value.IHCHOJFOAAJ, value.FEPEPHPEMFG),
							FEPEPHPEMFG = value.FEPEPHPEMFG
						});
					}
				}
			}
		}

		private void BCAJLHEFIHN()
		{
			LNLPANGIKFA lNLPANGIKFA = JMCIPLKBBGP.MKMIAEBNKFI();
			if (lNLPANGIKFA != null)
			{
				JMCIPLKBBGP.MFAEDABLJDB.FOCMFPDKINA.gameObject.SetActive(value: false);
				JMCIPLKBBGP.MFAEDABLJDB.FIIPFIJCJMG.gameObject.SetActive(value: true);
				JMCIPLKBBGP.MFAEDABLJDB.FIIPFIJCJMG.sprite = APCFNMEIDEM.BFPDFLJOIIE("Avatar", lNLPANGIKFA.FPGEFLMBLHH.KHPNDKKKENF.CLPIBAHMDDP);
				JMCIPLKBBGP.MFAEDABLJDB.ICKGLAGKIGH.gameObject.SetActive(value: true);
				Transform childItem = JMCIPLKBBGP.MFAEDABLJDB.ICKGLAGKIGH.GetComponent<ScrollListChild>().childItem;
				Transform transform = null;
				if (JMCIPLKBBGP.MFAEDABLJDB.ICKGLAGKIGH.childCount == 0)
				{
					transform = UnityEngine.Object.Instantiate(childItem);
					transform.SetParent(JMCIPLKBBGP.MFAEDABLJDB.ICKGLAGKIGH, worldPositionStays: false);
				}
				else
				{
					transform = JMCIPLKBBGP.MFAEDABLJDB.ICKGLAGKIGH.GetChild(0);
				}
				PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(lNLPANGIKFA.IHCHOJFOAAJ);
				if (dataById != null)
				{
					MDMJDHJHNHF dataById2 = LKPKEOCIFAI.GJCANLMIECC.GetDataById(dataById.NNEPIGDNEGL, ignoreEmpty: true);
					if (dataById2 != null)
					{
						BJELBPNBMGF.HFDJAMHIMAA<Image>(transform, "Image_ElementIcon").sprite = APCFNMEIDEM.LOHFDBGMBJO(dataById2.HJANMMINPGN);
					}
				}
			}
			else
			{
				JMCIPLKBBGP.MFAEDABLJDB.FOCMFPDKINA.gameObject.SetActive(value: true);
				JMCIPLKBBGP.MFAEDABLJDB.FIIPFIJCJMG.gameObject.SetActive(value: false);
				JMCIPLKBBGP.MFAEDABLJDB.ICKGLAGKIGH.gameObject.SetActive(value: false);
			}
		}

		private void CDOPPLLBMAO(List<GMMPOINNMHI> JPFCMHEDDEJ, GCGBHHKAGEM DMLAAAJAFLL, bool CKMLDMLGOAH = false)
		{
			if (NAAMOKFHOBO.Contains(DMLAAAJAFLL.IHCHOJFOAAJ))
			{
				PEIAFNOBIKC++;
			}
			else
			{
				if (!JMCIPLKBBGP.JNIFOMPDPED.BKOOEELFODE(DMLAAAJAFLL) || !JMCIPLKBBGP.EEEDDKBOKLB(DMLAAAJAFLL))
				{
					return;
				}
				foreach (LNLPANGIKFA item in JMCIPLKBBGP.NCLGCMHLNNA)
				{
					if (item.IHCHOJFOAAJ == DMLAAAJAFLL.IHCHOJFOAAJ && item.FJLPDJOIEAI == DMLAAAJAFLL.FJLPDJOIEAI && !FFLOHJDKPJO.Contains(DMLAAAJAFLL))
					{
						FFLOHJDKPJO.Add(DMLAAAJAFLL);
					}
				}
				DMLAAAJAFLL.FNHGFHMBMMB = false;
				DMLAAAJAFLL.MAKMDPMDNGE = PAMNCMPEDFH.Contains(DMLAAAJAFLL.IHCHOJFOAAJ);
				DMLAAAJAFLL.FELDJKGOPLL = GGNBCBBEBGA.Contains(DMLAAAJAFLL.IHCHOJFOAAJ);
				DMLAAAJAFLL.JLKKIELGBJL = JJEKKNJLJCA.Contains(DMLAAAJAFLL.IHCHOJFOAAJ);
				JPFCMHEDDEJ.Add(new GMMPOINNMHI
				{
					AFALBEJNOGK = DMLAAAJAFLL
				});
			}
		}

		public void NHDMAFCHFIK(int IHCHOJFOAAJ, ulong FJLPDJOIEAI = 0uL)
		{
			if (DELECJICAMJ == CLBEEFNIPPF.Gun)
			{
				foreach (GCGBHHKAGEM item in BNHABBBPCLF)
				{
					item.AEGBDPPNNHC = item.FJLPDJOIEAI == FJLPDJOIEAI && item.IHCHOJFOAAJ == IHCHOJFOAAJ;
				}
				{
					foreach (DFJADEPAOCP item2 in KAOAOEOAODF)
					{
						bool ePBGDCGFGFC = JMCIPLKBBGP.KHJEHOJMGDL(item2.KCIPGHLBBGI, item2.DMLAAAJAFLL.AFALBEJNOGK?.FJLPDJOIEAI ?? 0);
						item2.FPJAMOLLBHO(ePBGDCGFGFC);
						item2.FHLEGIMFMEG();
					}
					return;
				}
			}
			foreach (GMMPOINNMHI item3 in MMKCHGCIGMK)
			{
				item3.GMJLAEJJDDM = item3.JMMBCAFFMFE == IHCHOJFOAAJ;
			}
			foreach (DFJADEPAOCP item4 in KAOAOEOAODF)
			{
				bool ePBGDCGFGFC2 = JMCIPLKBBGP.KHJEHOJMGDL(item4.FDJLMEEHFKF, item4.DMLAAAJAFLL.AFALBEJNOGK?.FJLPDJOIEAI ?? 0);
				item4.FPJAMOLLBHO(ePBGDCGFGFC2);
				item4.FHLEGIMFMEG();
			}
		}

		private void KDDAIFGOBED(DNJBEJGCEKM IHIJNGMLPPK)
		{
		}

		public void EMHKMJEDOBN()
		{
			foreach (DFJADEPAOCP item in KAOAOEOAODF)
			{
				item.FPJAMOLLBHO(EPBGDCGFGFC: false);
			}
		}

		private bool HBGLOLBPHID(GCGBHHKAGEM ACCGGGPIHAM, GCGBHHKAGEM FMDHHEJLPML, out int IMBDBDFDNLH)
		{
			if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ >= /*Error near IL_0007: Stack underflow*/)
			{
				/*Error near IL_0007: Invalid branch target*/;
			}
			_ = 3;
			/*Error near IL_001c: Invalid branch target*/;
		}

		private void ILBHONEJPBD(CNAKHGBIELG DMLAAAJAFLL, int FHHHHHIMABG)
		{
			Dictionary<uint, InheritProperty> dictionary = Singleton<NDAFDLEBNCO>.Instance.BKILCDOHPFF();
			if (dictionary == null)
			{
				return;
			}
			foreach (KeyValuePair<uint, InheritProperty> item in dictionary)
			{
				HAGAKAADOFL dataById = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(item.Key);
				PCODPEIDJAH pCODPEIDJAH = HOMJKCMHFCE.JCJLGIDCOMG(dataById.PLGPDIPMBIF);
				int num = 0;
				if (dataById.MMFPJEKNFAE != 0)
				{
					num = LKPKEOCIFAI.HKCMNDLFBLG.GetDataById(dataById.MMFPJEKNFAE).max_hp;
				}
				else
				{
					DNBMAADLBOI dataById2 = LKPKEOCIFAI.JIMNOFFHLPD.GetDataById(dataById.CBLHHMLLKCE);
					num = KJPIAEMBNHH.FFIDHACCMIF(pCODPEIDJAH, dataById2, DevelopProperty.MaxHp);
				}
				MFENDFDOPDM(BNHABBBPCLF, new GCGBHHKAGEM
				{
					IHCHOJFOAAJ = (int)item.Key,
					OHOBGIGFMNL = pCODPEIDJAH,
					EGPCDADEGAM = Singleton<KOBBPNOHLFJ>.Instance.MCCIABBBANE(dataById.FBCJAAKEGHB).HGMCBKNLAEM,
					GLMHFKJLMDP = (int)pCODPEIDJAH.IHCHOJFOAAJ,
					EFKLPICPEEE = new CFMFBPGFFMN(),
					FJLPDJOIEAI = 0uL,
					LOFOELMBDBM = JPKBLHJDOAI.MEKONCAOKFG(dataById.LOFOELMBDBM),
					BDCDGEHFBAO = Singleton<JPNCPBHPNLA>.Instance.GLOAPAPKPAK((int)item.Key),
					JJDBINEHHEK = (int)dataById.JJDBINEHHEK,
					GEHDGIPELJC = pCODPEIDJAH.MFEDIPDEJIO,
					DFEOLOMNKLF = item.Value.Hp,
					FEPEPHPEMFG = num
				});
			}
		}

		public GMMPOINNMHI KOFIEOGGGPK()
		{
			foreach (DFJADEPAOCP item in KAOAOEOAODF)
			{
				if (JMCIPLKBBGP.KHJEHOJMGDL(item.KCIPGHLBBGI, item.DMLAAAJAFLL.AFALBEJNOGK?.FJLPDJOIEAI ?? 0))
				{
					return item.DMLAAAJAFLL;
				}
			}
			return null;
		}

		private void MFENDFDOPDM(List<GCGBHHKAGEM> JPFCMHEDDEJ, GCGBHHKAGEM DMLAAAJAFLL, bool CKMLDMLGOAH = false)
		{
			if (NAAMOKFHOBO.Contains(DMLAAAJAFLL.IHCHOJFOAAJ))
			{
				PEIAFNOBIKC++;
			}
			else
			{
				if (!JMCIPLKBBGP.JNIFOMPDPED.BKOOEELFODE(DMLAAAJAFLL) || !JMCIPLKBBGP.EEEDDKBOKLB(DMLAAAJAFLL))
				{
					return;
				}
				foreach (LNLPANGIKFA item in JMCIPLKBBGP.NCLGCMHLNNA)
				{
					if (item.IHCHOJFOAAJ == DMLAAAJAFLL.IHCHOJFOAAJ && item.FJLPDJOIEAI == DMLAAAJAFLL.FJLPDJOIEAI && !FFLOHJDKPJO.Contains(DMLAAAJAFLL))
					{
						FFLOHJDKPJO.Add(DMLAAAJAFLL);
					}
				}
				DMLAAAJAFLL.FNHGFHMBMMB = false;
				DMLAAAJAFLL.MAKMDPMDNGE = PAMNCMPEDFH.Contains(DMLAAAJAFLL.IHCHOJFOAAJ);
				DMLAAAJAFLL.FELDJKGOPLL = GGNBCBBEBGA.Contains(DMLAAAJAFLL.IHCHOJFOAAJ);
				DMLAAAJAFLL.JLKKIELGBJL = JJEKKNJLJCA.Contains(DMLAAAJAFLL.IHCHOJFOAAJ);
				JPFCMHEDDEJ.Add(DMLAAAJAFLL);
			}
		}

		private void FFNPOFMKCIC(DNJBEJGCEKM IHIJNGMLPPK)
		{
			int num = (int)IHIJNGMLPPK.PGLIFEADPLM;
			foreach (GCGBHHKAGEM item2 in KINPHMDNKPF)
			{
				if (item2.IHCHOJFOAAJ == num)
				{
					return;
				}
			}
			HAGAKAADOFL dataById = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(num);
			PCODPEIDJAH pCODPEIDJAH = HOMJKCMHFCE.JCJLGIDCOMG(dataById.PLGPDIPMBIF);
			int num2 = 0;
			if (dataById.MMFPJEKNFAE != 0)
			{
				num2 = LKPKEOCIFAI.HKCMNDLFBLG.GetDataById(dataById.MMFPJEKNFAE).max_hp;
			}
			else
			{
				DNBMAADLBOI dataById2 = LKPKEOCIFAI.JIMNOFFHLPD.GetDataById(dataById.CBLHHMLLKCE);
				num2 = KJPIAEMBNHH.FFIDHACCMIF(pCODPEIDJAH, dataById2, DevelopProperty.MaxHp);
			}
			uint num3 = 0u;
			num3 = ((dataById.NFNNCOGKONI == 0) ? pCODPEIDJAH.LOOJIMMPAKK : dataById.NFNNCOGKONI);
			GCGBHHKAGEM item = new GCGBHHKAGEM
			{
				IHCHOJFOAAJ = num,
				OHOBGIGFMNL = pCODPEIDJAH,
				EHBNNDDALNE = (int)dataById.PLGPDIPMBIF,
				EGPCDADEGAM = Singleton<KOBBPNOHLFJ>.Instance.MCCIABBBANE(dataById.FBCJAAKEGHB)?.HGMCBKNLAEM,
				GLMHFKJLMDP = num,
				EFKLPICPEEE = new CFMFBPGFFMN(),
				FJLPDJOIEAI = 0uL,
				LOFOELMBDBM = JPKBLHJDOAI.MEKONCAOKFG(dataById.LOFOELMBDBM),
				BDCDGEHFBAO = Singleton<JPNCPBHPNLA>.Instance.GLOAPAPKPAK(num),
				BOHJCMEPBHO = num3,
				JJDBINEHHEK = (int)dataById.JJDBINEHHEK,
				GEHDGIPELJC = dataById.GEHDGIPELJC,
				DFEOLOMNKLF = num2,
				FEPEPHPEMFG = num2,
				DDABKALGGJE = true,
				LKMLPPIFJDI = dataById
			};
			KINPHMDNKPF.Add(item);
			OOBMAFNFHCM();
		}

		public JAOCMGLFPPA(BABLHINEDMD DOOKDDOEPED)
		{
			JMCIPLKBBGP = DOOKDDOEPED;
			MOBDOOECLBB = new List<GCGBHHKAGEM>();
			MHIAGNKKHLG = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("UICommonFramework/ComChrInfoItemV2.prefab", MOAEJIFDJCF: false);
			int num = DOOKDDOEPED.PENPPFHAHML.PLIAKPIMEOB.PAPJDGEPNMB;
			num = ((28 == num) ? 25 : num);
			JMCIPLKBBGP.MFAEDABLJDB.NLAFLMAJFGJ.ABEOKLHACPO = JLOIKKKBKDG;
			JMCIPLKBBGP.MFAEDABLJDB.NLAFLMAJFGJ.PLPAJEHLGFB = KPALKOKPGMA;
			Singleton<MessageSystemEx>.Instance.AddListener(101115u, KDDAIFGOBED);
			Singleton<MessageSystemEx>.Instance.AddListener(230012u, FFNPOFMKCIC);
			Singleton<MessageSystemEx>.Instance.AddListener(230013u, DHAOCKLFCGE);
			KDDAIFGOBED(null);
			OPPFBBOPKHN = ((num == 28) ? DGHGNGIONNK.OnlyPreset : DGHGNGIONNK.Normal);
		}

		public bool MKGFFKFFPMO(int IHCHOJFOAAJ, ulong FJLPDJOIEAI, out GCGBHHKAGEM DCAPJGFNDFA)
		{
			foreach (GCGBHHKAGEM item in BNHABBBPCLF)
			{
				if (item.FJLPDJOIEAI == FJLPDJOIEAI && item.IHCHOJFOAAJ == IHCHOJFOAAJ)
				{
					DCAPJGFNDFA = item;
					return true;
				}
			}
			foreach (GCGBHHKAGEM item2 in MOBDOOECLBB)
			{
				if (item2.FJLPDJOIEAI == FJLPDJOIEAI && item2.IHCHOJFOAAJ == IHCHOJFOAAJ)
				{
					DCAPJGFNDFA = item2;
					return true;
				}
			}
			DCAPJGFNDFA = null;
			return false;
		}

		private unsafe int BJJPJHPPHCJ(GCGBHHKAGEM ACCGGGPIHAM, GCGBHHKAGEM FMDHHEJLPML)
		{
			//IL_0048: Invalid comparison between Unknown and F4
			//IL_0057: Invalid comparison between Unknown and I4
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Invalid comparison between Unknown and I4
			//IL_005c: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ == /*Error near IL_0002: Stack underflow*/)
			{
				checked
				{
					if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
					{
						_ = /*Error near IL_0005: Stack underflow*/* /*Error near IL_0005: Stack underflow*/;
						/*Error near IL_0005: Not a type handle*/;
					}
				}
				if (*(int*)(nint)/*Error near IL_001e: Stack underflow*/ >= 490092414)
				{
					_ = *(double*)(nint)/*Error near IL_0026: Stack underflow*/;
					/*Error near IL_0026: Metadata token must be either a methoddef, memberref or methodspec*/;
				}
				if ((int)/*Error near IL_005e: Stack underflow*/ < (int)(short)/*Error near IL_005c: Stack underflow*/)
				{
					goto IL_005e;
				}
			}
			else
			{
				if (7u != 0)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0047: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				if ((float)/*Error near IL_004a: Stack underflow*/ <= *(float*)(nint)/*Error near IL_0048: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_004f: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0054: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0056: Stack underflow*/ <= /*Error near IL_0056: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_005c: Stack underflow*/ == *(int*)(nint)/*Error near IL_0057: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_005e: Stack underflow*/ < /*Error near IL_005e: Stack underflow*/)
				{
					goto IL_005e;
				}
			}
			if ((int)/*Error near IL_0065: Stack underflow*/ < 2)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0067: Stack underflow*/ < /*Error near IL_0067: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0069: Stack underflow*/ <= /*Error near IL_0069: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_006e: Stack underflow*/ > /*Error near IL_006e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0070: Stack underflow*/ <= /*Error near IL_0070: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 5;
			/*Error: End of method reached without returning.*/;
			IL_005e:
			if (/*Error near IL_0060: Stack underflow*/ != /*Error near IL_0060: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 2;
			_ = 1.1361884E-08f;
			/*Error near IL_0066: Unknown opcode: 0x78*/;
		}

		private unsafe int MBDIOELAGGH(GCGBHHKAGEM ACCGGGPIHAM, GCGBHHKAGEM FMDHHEJLPML)
		{
			//IL_0048: Invalid comparison between Unknown and F4
			//IL_0057: Invalid comparison between Unknown and I4
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Invalid comparison between Unknown and I4
			//IL_005c: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ == /*Error near IL_0002: Stack underflow*/)
			{
				checked
				{
					if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
					{
						_ = /*Error near IL_0005: Stack underflow*/* /*Error near IL_0005: Stack underflow*/;
						/*Error near IL_0005: Not a type handle*/;
					}
				}
				if (*(int*)(nint)/*Error near IL_001e: Stack underflow*/ >= 490092414)
				{
					_ = *(double*)(nint)/*Error near IL_0026: Stack underflow*/;
					/*Error near IL_0026: Metadata token must be either a methoddef, memberref or methodspec*/;
				}
				if ((int)/*Error near IL_005e: Stack underflow*/ < (int)(short)/*Error near IL_005c: Stack underflow*/)
				{
					goto IL_005e;
				}
			}
			else
			{
				if (7u != 0)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0047: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				if ((float)/*Error near IL_004a: Stack underflow*/ <= *(float*)(nint)/*Error near IL_0048: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_004f: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0054: Stack underflow*/ > /*Error near IL_0054: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0056: Stack underflow*/ <= /*Error near IL_0056: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_005c: Stack underflow*/ == *(int*)(nint)/*Error near IL_0057: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_005e: Stack underflow*/ < /*Error near IL_005e: Stack underflow*/)
				{
					goto IL_005e;
				}
			}
			if ((int)/*Error near IL_0065: Stack underflow*/ > 2)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0067: Stack underflow*/ < /*Error near IL_0067: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0069: Stack underflow*/ <= /*Error near IL_0069: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_006e: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0070: Stack underflow*/ <= /*Error near IL_0070: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 5;
			/*Error: End of method reached without returning.*/;
			IL_005e:
			if (/*Error near IL_0060: Stack underflow*/ != /*Error near IL_0060: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 2;
			_ = 1.1362566E-08f;
			/*Error near IL_0066: Unknown opcode: 0x78*/;
		}

		private int EHOGJELGCEO(GCGBHHKAGEM ACCGGGPIHAM, GCGBHHKAGEM FMDHHEJLPML)
		{
			int num = OJMNLPLGJFI(ACCGGGPIHAM, FMDHHEJLPML);
			if (num != 0)
			{
				return num;
			}
			if (HBGLOLBPHID(ACCGGGPIHAM, FMDHHEJLPML, out var IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (ACCGGGPIHAM.FNHGFHMBMMB && !FMDHHEJLPML.FNHGFHMBMMB)
			{
				return -1;
			}
			if (!ACCGGGPIHAM.FNHGFHMBMMB && FMDHHEJLPML.FNHGFHMBMMB)
			{
				return 1;
			}
			if (FMDHHEJLPML.BDCDGEHFBAO - ACCGGGPIHAM.BDCDGEHFBAO != 0)
			{
				if (ACCGGGPIHAM.BDCDGEHFBAO - FMDHHEJLPML.BDCDGEHFBAO <= 0)
				{
					return -1;
				}
				return 1;
			}
			return ACCGGGPIHAM.IHCHOJFOAAJ - FMDHHEJLPML.IHCHOJFOAAJ;
		}

		public GMMPOINNMHI BCNEHELPHCK()
		{
			foreach (GMMPOINNMHI item in MMKCHGCIGMK)
			{
				if ((item.AFALBEJNOGK != null && item.AFALBEJNOGK.AEGBDPPNNHC) || item.GMJLAEJJDDM)
				{
					return item;
				}
			}
			return null;
		}

		private unsafe int IFJBNLCLNHO(GCGBHHKAGEM ACCGGGPIHAM, GCGBHHKAGEM FMDHHEJLPML)
		{
			//IL_0048: Invalid comparison between Unknown and F4
			//IL_0057: Invalid comparison between Unknown and I4
			//IL_0004: Unknown result type (might be due to invalid IL or missing references)
			//IL_0063: Invalid comparison between Unknown and I4
			//IL_005c: Invalid comparison between Unknown and I4
			if (/*Error near IL_0002: Stack underflow*/ == /*Error near IL_0002: Stack underflow*/)
			{
				checked
				{
					if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
					{
						_ = /*Error near IL_0005: Stack underflow*/* /*Error near IL_0005: Stack underflow*/;
						/*Error near IL_0005: Not a type handle*/;
					}
				}
				if (*(int*)(nint)/*Error near IL_001e: Stack underflow*/ >= 490092414)
				{
					_ = *(double*)(nint)/*Error near IL_0026: Stack underflow*/;
					/*Error near IL_0026: Metadata token must be either a methoddef, memberref or methodspec*/;
				}
				if ((int)/*Error near IL_005e: Stack underflow*/ < (int)(short)/*Error near IL_005c: Stack underflow*/)
				{
					goto IL_005e;
				}
			}
			else
			{
				if (7u != 0)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0047: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				if ((float)/*Error near IL_004a: Stack underflow*/ <= *(float*)(nint)/*Error near IL_0048: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_004f: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0054: Stack underflow*/ > /*Error near IL_0054: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0056: Stack underflow*/ <= /*Error near IL_0056: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_005c: Stack underflow*/ == *(int*)(nint)/*Error near IL_0057: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_005e: Stack underflow*/ < /*Error near IL_005e: Stack underflow*/)
				{
					goto IL_005e;
				}
			}
			if ((int)/*Error near IL_0065: Stack underflow*/ > 2)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0067: Stack underflow*/ < /*Error near IL_0067: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0069: Stack underflow*/ <= /*Error near IL_0069: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_006e: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0070: Stack underflow*/ <= /*Error near IL_0070: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 5;
			/*Error: End of method reached without returning.*/;
			IL_005e:
			if (/*Error near IL_0060: Stack underflow*/ != /*Error near IL_0060: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 2;
			_ = 1.1362566E-08f;
			/*Error near IL_0066: Unknown opcode: 0x78*/;
		}

		public void MHEEICBDOEE()
		{
			if (MHIAGNKKHLG != null)
			{
				Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(MHIAGNKKHLG);
				MHIAGNKKHLG = null;
			}
			Singleton<MessageSystemEx>.Instance.RemoveListener(101115u, KDDAIFGOBED);
			Singleton<MessageSystemEx>.Instance.RemoveListener(230012u, FFNPOFMKCIC);
			Singleton<MessageSystemEx>.Instance.RemoveListener(230013u, DHAOCKLFCGE);
		}

		private int AKLPEHNIGEI(GCGBHHKAGEM ACCGGGPIHAM, GCGBHHKAGEM FMDHHEJLPML)
		{
			int num = OJMNLPLGJFI(ACCGGGPIHAM, FMDHHEJLPML);
			if (num != 0)
			{
				return num;
			}
			if (HBGLOLBPHID(ACCGGGPIHAM, FMDHHEJLPML, out var IMBDBDFDNLH))
			{
				return IMBDBDFDNLH;
			}
			if (ACCGGGPIHAM.FNHGFHMBMMB && !FMDHHEJLPML.FNHGFHMBMMB)
			{
				return -1;
			}
			if (!ACCGGGPIHAM.FNHGFHMBMMB && FMDHHEJLPML.FNHGFHMBMMB)
			{
				return 1;
			}
			if (FMDHHEJLPML.BDCDGEHFBAO - ACCGGGPIHAM.BDCDGEHFBAO != 0)
			{
				if (FMDHHEJLPML.BDCDGEHFBAO - ACCGGGPIHAM.BDCDGEHFBAO <= 0)
				{
					return -1;
				}
				return 1;
			}
			return FMDHHEJLPML.IHCHOJFOAAJ - ACCGGGPIHAM.IHCHOJFOAAJ;
		}

		private void DHAOCKLFCGE(DNJBEJGCEKM IHIJNGMLPPK)
		{
			NGNFGOOKGDA = (bool)IHIJNGMLPPK.PGLIFEADPLM;
			OOBMAFNFHCM();
		}

		public void OOBMAFNFHCM(bool NGGAGLCLPCC = false)
		{
			OOBMAFNFHCM(-1, NGGAGLCLPCC);
		}

		public void AOJKIFAFJKO()
		{
			foreach (DFJADEPAOCP item in KAOAOEOAODF)
			{
				item.OCJHPGDFPFE(IMBDBDFDNLH: false);
			}
		}

		public void OOBMAFNFHCM(int IMBDBDFDNLH, bool NGGAGLCLPCC = false)
		{
			if (DELECJICAMJ == CLBEEFNIPPF.Gun)
			{
				PEIAFNOBIKC = 0;
				BNHABBBPCLF?.Clear();
				if (BNHABBBPCLF == null)
				{
					BNHABBBPCLF = new List<GCGBHHKAGEM>();
				}
				FFLOHJDKPJO?.Clear();
				if (FFLOHJDKPJO == null)
				{
					FFLOHJDKPJO = new List<GCGBHHKAGEM>(4);
				}
				int num = JMCIPLKBBGP.PENPPFHAHML.PLIAKPIMEOB.PAPJDGEPNMB;
				CNAKHGBIELG cNAKHGBIELG = Singleton<JPNCPBHPNLA>.Instance.CELAEDBEPDJ(num);
				if (cNAKHGBIELG != null)
				{
					if (OPPFBBOPKHN == DGHGNGIONNK.Normal)
					{
						DJMFBPEMBHI(cNAKHGBIELG, num);
					}
					else if (OPPFBBOPKHN == DGHGNGIONNK.OnlyPreset)
					{
						ILBHONEJPBD(cNAKHGBIELG, num);
					}
				}
				OOPDKGCJGJE();
				MMKCHGCIGMK.Clear();
				foreach (GCGBHHKAGEM item in BNHABBBPCLF)
				{
					if (item != null)
					{
						CDOPPLLBMAO(MMKCHGCIGMK, item);
					}
				}
				foreach (GCGBHHKAGEM item2 in MOBDOOECLBB)
				{
					foreach (LNLPANGIKFA item3 in JMCIPLKBBGP.NCLGCMHLNNA)
					{
						if (item3.IHCHOJFOAAJ == item2.IHCHOJFOAAJ && item3.FJLPDJOIEAI == item2.FJLPDJOIEAI && !FFLOHJDKPJO.Contains(item2))
						{
							FFLOHJDKPJO.Add(item2);
						}
					}
				}
				foreach (GCGBHHKAGEM item4 in FFLOHJDKPJO)
				{
					item4.FNHGFHMBMMB = true;
				}
				foreach (GMMPOINNMHI item5 in MMKCHGCIGMK)
				{
					if (item5.AFALBEJNOGK == null)
					{
						continue;
					}
					PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(item5.AFALBEJNOGK.DJMLEGOINFB);
					foreach (GCGBHHKAGEM item6 in FFLOHJDKPJO)
					{
						PCODPEIDJAH dataById2 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(item6.DJMLEGOINFB);
						if (dataById.CIABAKDFDMN == dataById2.CIABAKDFDMN && item5.AFALBEJNOGK.DJMLEGOINFB != item6.DJMLEGOINFB)
						{
							item5.AFALBEJNOGK.OHCCLHJDJLH = true;
							break;
						}
						item5.AFALBEJNOGK.OHCCLHJDJLH = false;
					}
				}
				List<GCGBHHKAGEM> list = new List<GCGBHHKAGEM>();
				foreach (GMMPOINNMHI item7 in MMKCHGCIGMK)
				{
					if (item7 != null && item7.AFALBEJNOGK != null)
					{
						list.Add(item7.AFALBEJNOGK);
					}
				}
				if (DDEIKODOIEO == -1)
				{
					list.Sort(OLEBHCLNFGB);
				}
				else if (DDEIKODOIEO == 0 && OFLGPAKGKCC)
				{
					list.Sort(BJJPJHPPHCJ);
				}
				else if (DDEIKODOIEO == 0 && !OFLGPAKGKCC)
				{
					list.Sort(MBDIOELAGGH);
				}
				else if (DDEIKODOIEO == 1 && OFLGPAKGKCC)
				{
					list.Sort(OAGGLLPHFBC);
				}
				else if (DDEIKODOIEO == 1 && !OFLGPAKGKCC)
				{
					list.Sort(IIGLAMFGCPF);
				}
				else if (DDEIKODOIEO == 2 && OFLGPAKGKCC)
				{
					list.Sort(EHOGJELGCEO);
				}
				else if (DDEIKODOIEO == 2 && !OFLGPAKGKCC)
				{
					list.Sort(AKLPEHNIGEI);
				}
				MMKCHGCIGMK.Clear();
				foreach (GCGBHHKAGEM item8 in list)
				{
					if (IMBDBDFDNLH < 0 || item8.IHCHOJFOAAJ == IMBDBDFDNLH)
					{
						MMKCHGCIGMK.Add(new GMMPOINNMHI
						{
							AFALBEJNOGK = item8
						});
					}
				}
			}
			else
			{
				MMKCHGCIGMK.Clear();
				LKPKEOCIFAI.JFCAOAOGKMG.ForcePreLoadAll();
				LKPKEOCIFAI.BFMCMPGPCLP.ForcePreLoadAll();
				foreach (KIGIFPPMDJM item9 in LKPKEOCIFAI.BFMCMPGPCLP.GetList())
				{
					if (IMBDBDFDNLH < 0 || item9.IHCHOJFOAAJ == IMBDBDFDNLH)
					{
						JDKDNHKCDMF dataById3 = LKPKEOCIFAI.OLPCLAGEOIB.GetDataById(item9.EOOJNLOIJMP * 1000 + 1, ignoreEmpty: true);
						if (dataById3 != null && LKPKEOCIFAI.HKCMNDLFBLG.GetDataById(dataById3.FOFDDIEMHCJ, ignoreEmpty: true) != null)
						{
							MMKCHGCIGMK.Add(new GMMPOINNMHI
							{
								IOEJANJPEHP = new HCNKHJLGEFJ.BGKLNCJJJPA
								{
									ADGAEJOCILH = 0u,
									DHGMFPJDFNG = 0f,
									BGNGHDPGLFL = 0u,
									LLHOLOLDGHL = item9.LLHOLOLDGHL,
									PMPAMOCPNCK = (int)item9.PMPAMOCPNCK,
									DMLAAAJAFLL = item9,
									LCHFINGILBK = 0,
									PEMCNNOPBDF = false,
									LBBLICNGNMG = 0,
									NJCNJDNDIDM = false,
									HIOKPOJAHFK = true
								}
							});
						}
					}
				}
			}
			if (JMCIPLKBBGP.MFAEDABLJDB.IONJDJPDNKG != null)
			{
				JMCIPLKBBGP.MFAEDABLJDB.IONJDJPDNKG.gameObject.SetActive(MMKCHGCIGMK.Count == 0);
			}
			JMCIPLKBBGP.MFAEDABLJDB.NLAFLMAJFGJ.NDHGHLJMJKB = MMKCHGCIGMK.Count;
			JMCIPLKBBGP.MFAEDABLJDB.NLAFLMAJFGJ.OOBMAFNFHCM();
			JMCIPLKBBGP.LGNDDDBNLPA(MMKCHGCIGMK.Count == 0);
			if (NGGAGLCLPCC)
			{
				JMCIPLKBBGP.MFAEDABLJDB.NLAFLMAJFGJ.normalizedPosition = new Vector2(0f, 1f);
			}
			if (JMCIPLKBBGP.MFAEDABLJDB.IONJDJPDNKG != null)
			{
				BCAJLHEFIHN();
			}
		}

		public void CHKJBGKHHJM(int MHNLDBNECHC)
		{
			JMCIPLKBBGP?.DGAFFKNNKAC.NHDMAFCHFIK(MHNLDBNECHC, 0uL);
			foreach (GMMPOINNMHI item in MMKCHGCIGMK)
			{
				if (item.AFALBEJNOGK == null)
				{
					JMCIPLKBBGP.JAOLDJBEJIH.AGOIKLHPIGB(item.IOEJANJPEHP, DOPNDNCHIAB: true);
					break;
				}
			}
		}

		public void LGABIKNJJGK(CLBEEFNIPPF PAPJDGEPNMB, int IMBDBDFDNLH, bool NGGAGLCLPCC = false)
		{
			DELECJICAMJ = PAPJDGEPNMB;
			OOBMAFNFHCM(IMBDBDFDNLH);
		}

		private void KPALKOKPGMA(int JFDBEBMJNEE, OONLPLPJHMF EFAKEPODPEA)
		{
			GMMPOINNMHI hLDKNDJJGGO = MMKCHGCIGMK.get_Item(JFDBEBMJNEE);
			DFJADEPAOCP dFJADEPAOCP = EFAKEPODPEA.DMLAAAJAFLL as DFJADEPAOCP;
			int num = JMCIPLKBBGP.PENPPFHAHML.PLIAKPIMEOB.PAPJDGEPNMB;
			bool dNHHPGLJFGP = 25 == num || 28 == num;
			dFJADEPAOCP.MPCNKJNKGOL(hLDKNDJJGGO, dNHHPGLJFGP);
			bool ePBGDCGFGFC = JMCIPLKBBGP.KHJEHOJMGDL(dFJADEPAOCP.KCIPGHLBBGI, dFJADEPAOCP.DMLAAAJAFLL.AFALBEJNOGK?.FJLPDJOIEAI ?? 0);
			dFJADEPAOCP.FPJAMOLLBHO(ePBGDCGFGFC);
		}

		private int OJMNLPLGJFI(GCGBHHKAGEM ACCGGGPIHAM, GCGBHHKAGEM FMDHHEJLPML)
		{
			if (ACCGGGPIHAM == null)
			{
				return -1;
			}
			if (FMDHHEJLPML == null)
			{
				return -1;
			}
			return 0;
		}
	}

	public class DFJADEPAOCP
	{
		private readonly EPKCIDGPJBN JHLPAPKEKJK;

		private GMMPOINNMHI PCCOADKMDPB;

		private HCNKHJLGEFJ.BGKLNCJJJPA LNPMKHJONMF;

		private bool HJEMLJEODFO = true;

		private bool ELMDOAJLKMH;

		private readonly Image APLDGLOIGAM;

		private readonly Button CAAHHOLMCNP;

		private readonly Text MPIDDBOICMA;

		private readonly Text DFMFIOPEMBG;

		private Image OABJECGEHNF;

		private Image PGPAHPODFBG;

		private Text CFKANPEJPLI;

		private RectTransform EOMIAAGBBKH;

		private readonly Image KEBLDNEDFAK;

		private Transform ENFKDADLMHP;

		private Text NOLCJHJFEJC;

		private Transform GIJFIOGGJPB;

		private Transform MCELNMAFCMM;

		private Transform BIOAEFCDNDH;

		private Transform KOCDJAMIGKF;

		private Transform EDODHDOANPL;

		private Image PPBAIKNINKA;

		public int KCIPGHLBBGI
		{
			get
			{
				if (PCCOADKMDPB == null || PCCOADKMDPB.AFALBEJNOGK == null)
				{
					return 0;
				}
				return PCCOADKMDPB.AFALBEJNOGK.IHCHOJFOAAJ;
			}
		}

		public GMMPOINNMHI DMLAAAJAFLL => PCCOADKMDPB;

		public int FDJLMEEHFKF
		{
			get
			{
				if (PCCOADKMDPB == null || PCCOADKMDPB.AFALBEJNOGK != null)
				{
					return 0;
				}
				return PCCOADKMDPB.JMMBCAFFMFE;
			}
		}

		public void OCJHPGDFPFE(bool IMBDBDFDNLH)
		{
			CAAHHOLMCNP.interactable = !IMBDBDFDNLH;
		}

		private void LFOBCGNGCPB(GameObject BPNAMLNEDMJ)
		{
			if (HJEMLJEODFO && PCCOADKMDPB != null)
			{
				if (PCCOADKMDPB.AFALBEJNOGK != null)
				{
					JHLPAPKEKJK.ACKHELIEMDB(PCCOADKMDPB.AFALBEJNOGK, PCCOADKMDPB.AFALBEJNOGK.DFEOLOMNKLF > 0);
				}
				else
				{
					JHLPAPKEKJK.AGOIKLHPIGB(PCCOADKMDPB.IOEJANJPEHP, DOPNDNCHIAB: true);
				}
			}
		}

		private void DIHJNMIPNJM(PointerEventData DMLAAAJAFLL, Vector3 GPAMMKPMLML)
		{
			if (ELMDOAJLKMH)
			{
				if (PCCOADKMDPB.AFALBEJNOGK != null)
				{
					JHLPAPKEKJK.EOGHFFGOFGL(PCCOADKMDPB.AFALBEJNOGK, GPAMMKPMLML);
				}
				else
				{
					JHLPAPKEKJK.KOIIOLOBEPH(PCCOADKMDPB.IOEJANJPEHP, GPAMMKPMLML);
				}
				ELMDOAJLKMH = false;
			}
		}

		public void FHLEGIMFMEG()
		{
			if (PCCOADKMDPB != null)
			{
				if (PCCOADKMDPB.AFALBEJNOGK != null)
				{
					OCJHPGDFPFE(PCCOADKMDPB.AFALBEJNOGK.AEGBDPPNNHC);
				}
				else
				{
					OCJHPGDFPFE(PCCOADKMDPB.GMJLAEJJDDM);
				}
			}
		}

		public void FPJAMOLLBHO(bool EPBGDCGFGFC)
		{
			BIOAEFCDNDH.gameObject.SetActive(EPBGDCGFGFC);
		}

		private void OnDrag(PointerEventData DMLAAAJAFLL, Vector3 GPAMMKPMLML)
		{
			if (ELMDOAJLKMH)
			{
				if (PCCOADKMDPB.AFALBEJNOGK != null)
				{
					JHLPAPKEKJK.HJLOFIINCIN(PCCOADKMDPB.AFALBEJNOGK, GPAMMKPMLML);
				}
				else
				{
					JHLPAPKEKJK.GIOEELCMHCB(PCCOADKMDPB.IOEJANJPEHP, GPAMMKPMLML);
				}
			}
		}

		public DFJADEPAOCP(Transform IIHMKDNGOAA, EPKCIDGPJBN OCJGCICHDJA)
		{
			JHLPAPKEKJK = OCJGCICHDJA;
			APLDGLOIGAM = BJELBPNBMGF.HFDJAMHIMAA<Image>(IIHMKDNGOAA, "GrpContent/GrpChrIcon/Img_Icon");
			MPIDDBOICMA = BJELBPNBMGF.HFDJAMHIMAA<Text>(IIHMKDNGOAA, "GrpContent/GrpLevel/Text_Level");
			DFMFIOPEMBG = BJELBPNBMGF.HFDJAMHIMAA<Text>(IIHMKDNGOAA, "GrpContent/GrpLevel/TextLv");
			CFKANPEJPLI = BJELBPNBMGF.HFDJAMHIMAA<Text>(IIHMKDNGOAA, "GrpContent/GrpWeaponType/Text_WeaponName");
			EOMIAAGBBKH = BJELBPNBMGF.HFDJAMHIMAA<RectTransform>(IIHMKDNGOAA, "Trans_GrpHpBar");
			KEBLDNEDFAK = BJELBPNBMGF.HFDJAMHIMAA<Image>(IIHMKDNGOAA, "Trans_GrpHpBar/Img_Hp");
			CAAHHOLMCNP = IIHMKDNGOAA.GetComponent<Button>();
			PGPAHPODFBG = BJELBPNBMGF.HFDJAMHIMAA<Image>(IIHMKDNGOAA, "GrpContent/GrpQualityCor/GrpBottomLine/Img_BottomLine");
			Transform transform = IIHMKDNGOAA.Find("GrpContent/GrpElement");
			if (transform != null)
			{
				transform.gameObject.SetActive(value: false);
			}
			OABJECGEHNF = BJELBPNBMGF.HFDJAMHIMAA<Image>(IIHMKDNGOAA, "GrpContent/GrpElement/ComElementItemV2/Image_ElementIcon");
			ENFKDADLMHP = IIHMKDNGOAA.Find("GrpContent/Trans_GrpRelation/GrpIcon/Trans_Img_FriendIcon");
			NOLCJHJFEJC = BJELBPNBMGF.HFDJAMHIMAA<Text>(IIHMKDNGOAA, "GrpContent/Trans_GrpPlayerName/Text_Name");
			MCELNMAFCMM = IIHMKDNGOAA.Find("Trans_GrpChrDie");
			KOCDJAMIGKF = IIHMKDNGOAA.Find("Trans_Selected");
			EDODHDOANPL = IIHMKDNGOAA.Find("Trans_GrpSameTip");
			BIOAEFCDNDH = IIHMKDNGOAA.Find("Trans_GrpSelNow");
			ScrollRectDragHelper scrollRectDragHelper = ScrollRectDragHelper.GMBACJEEACH(IIHMKDNGOAA.gameObject);
			scrollRectDragHelper.onBeginDrag = BONEDDNPILJ;
			scrollRectDragHelper.onDrag = OnDrag;
			scrollRectDragHelper.onEndDrag = DIHJNMIPNJM;
			scrollRectDragHelper.onClick = LFOBCGNGCPB;
			Singleton<MessageSystemEx>.Instance.AddListener(101128u, GGACPDFOAPE);
		}

		private void BONEDDNPILJ(PointerEventData DMLAAAJAFLL, Vector3 GPAMMKPMLML)
		{
			ELMDOAJLKMH = false;
			if (!HJEMLJEODFO || PCCOADKMDPB == null)
			{
				return;
			}
			if (PCCOADKMDPB.AFALBEJNOGK != null)
			{
				if (PCCOADKMDPB.AFALBEJNOGK.DFEOLOMNKLF <= 0)
				{
					PDOCNHDPILG.DLPJCGHFIBL(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(6013L).NHIJNFCHPLL));
				}
				else
				{
					ELMDOAJLKMH = JHLPAPKEKJK.HBAEEHBHGPA(PCCOADKMDPB.AFALBEJNOGK, GPAMMKPMLML);
				}
			}
			else
			{
				ELMDOAJLKMH = JHLPAPKEKJK.EECIIJOGNOB(PCCOADKMDPB.IOEJANJPEHP, GPAMMKPMLML);
			}
		}

		public void OCHEEHEMFOP(bool IMBDBDFDNLH)
		{
			if (!IMBDBDFDNLH && ELMDOAJLKMH)
			{
				if (PCCOADKMDPB.AFALBEJNOGK != null)
				{
					JHLPAPKEKJK.AIJNCAPLLCJ(PCCOADKMDPB.AFALBEJNOGK);
				}
				else
				{
					JHLPAPKEKJK.LOHOGNHGFHP(PCCOADKMDPB.IOEJANJPEHP);
				}
				ELMDOAJLKMH = false;
			}
			HJEMLJEODFO = IMBDBDFDNLH;
		}

		public void MPCNKJNKGOL(GMMPOINNMHI HLDKNDJJGGO, bool DNHHPGLJFGP)
		{
			PCCOADKMDPB = HLDKNDJJGGO;
			if (HLDKNDJJGGO.AFALBEJNOGK != null)
			{
				GCGBHHKAGEM aFALBEJNOGK = HLDKNDJJGGO.AFALBEJNOGK;
				OCJHPGDFPFE(aFALBEJNOGK.AEGBDPPNNHC);
				OCHEEHEMFOP(IMBDBDFDNLH: true);
				KOCDJAMIGKF.gameObject.SetActive(aFALBEJNOGK.FNHGFHMBMMB);
				Animation componentInChildren = BIOAEFCDNDH.GetComponentInChildren<Animation>();
				componentInChildren.Stop();
				componentInChildren.Play();
				EDODHDOANPL.KJKHOEOBEPE(aFALBEJNOGK.JLKKIELGBJL);
				Sprite sprite = APCFNMEIDEM.BFPDFLJOIIE("Avatar", aFALBEJNOGK.OHOBGIGFMNL.CLPIBAHMDDP);
				APLDGLOIGAM.sprite = sprite;
				MPIDDBOICMA.text = aFALBEJNOGK.IHCHOJFOAAJ.ToString();
				PGPAHPODFBG.color = HOMJKCMHFCE.BNKHNBLJLLJ(aFALBEJNOGK.OHOBGIGFMNL.LLHOLOLDGHL);
				if ((bool)PPBAIKNINKA && aFALBEJNOGK.OHOBGIGFMNL.LPONIGMCBGN != 0)
				{
					PPBAIKNINKA.sprite = APCFNMEIDEM.CKOFPPACCAC(aFALBEJNOGK.OHOBGIGFMNL.LPONIGMCBGN);
				}
				EOMIAAGBBKH.gameObject.SetActive(DNHHPGLJFGP);
				if (DNHHPGLJFGP)
				{
					float fillAmount = (float)aFALBEJNOGK.DFEOLOMNKLF / (float)aFALBEJNOGK.FEPEPHPEMFG;
					KEBLDNEDFAK.fillAmount = fillAmount;
					MCELNMAFCMM.gameObject.SetActive(aFALBEJNOGK.DFEOLOMNKLF <= 0);
				}
				NOLCJHJFEJC.transform.parent.gameObject.SetActive(aFALBEJNOGK.FJLPDJOIEAI != 0);
				if (aFALBEJNOGK.FJLPDJOIEAI != 0)
				{
					if (aFALBEJNOGK.JIHLMKLGILI == LBIFKDHGCAC.IMPOIIHANMF.JNLJFEEKDBM.Friend)
					{
						ENFKDADLMHP.gameObject.SetActive(value: true);
					}
					NOLCJHJFEJC.text = aFALBEJNOGK.LOFOELMBDBM;
				}
				DFMFIOPEMBG.text = "ID:";
			}
			else
			{
				KIGIFPPMDJM kIGIFPPMDJM = HLDKNDJJGGO.LCJGEJKPIFD;
				Sprite sprite2 = APCFNMEIDEM.HNDNEMKGFFC(kIGIFPPMDJM.GECJANICDID, kIGIFPPMDJM.OMBMBNHHFID());
				APLDGLOIGAM.sprite = sprite2;
				MPIDDBOICMA.text = HLDKNDJJGGO.LCJGEJKPIFD.IHCHOJFOAAJ.ToString();
				DFMFIOPEMBG.text = "ID:";
				NOLCJHJFEJC.text = JPKBLHJDOAI.MEKONCAOKFG(kIGIFPPMDJM.LOFOELMBDBM);
			}
		}

		private void GGACPDFOAPE(DNJBEJGCEKM IHIJNGMLPPK)
		{
			if (PCCOADKMDPB.AFALBEJNOGK != null)
			{
				EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(PCCOADKMDPB.AFALBEJNOGK.IHCHOJFOAAJ);
				if (eOICOPLMKAL != null)
				{
					MPIDDBOICMA.text = eOICOPLMKAL.JJDBINEHHEK.ToString();
				}
			}
		}
	}

	public class HLNLEPPBBGJ : DIBGEDDONGB, EPKCIDGPJBN, HABCBCNJMKH, APMHAMIOAMN
	{
		[CompilerGenerated]
		private sealed class KPIICDPJKLJ
		{
			public int draggingGunGridID;

			public HLNLEPPBBGJ _003C_003E4__this;

			internal void PPKFMPKHCEA(object o)
			{
				_003C_003E4__this.JMCIPLKBBGP.NKEIJECKHPB(draggingGunGridID);
			}

			public KPIICDPJKLJ()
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

		private BABLHINEDMD JMCIPLKBBGP;

		private NIJIEGFJAKH JKMBILFAAED;

		[CompilerGenerated]
		private JDJLJGMOIPA BPIDOPKGMCK__BackingField;

		private KMMNGMKHFMK MHPEGGDADHP;

		private KMMNGMKHFMK GOALKOILOKP;

		protected new PKGHKMBFIKO FIKPHGHNHLD;

		protected new PKGHKMBFIKO PCKHGNPFKOL;

		private HCNKHJLGEFJ.BGKLNCJJJPA HIGMJNMHFHM;

		private HCNKHJLGEFJ.BGKLNCJJJPA OMLKNLPIGHO;

		private LNLPANGIKFA PIDJKDPBMFM;

		private LNLPANGIKFA KABBBGKDDLF;

		private LNLPANGIKFA PKKGFKOPJAL;

		private LNLPANGIKFA GLIOENECPFO;

		private ACABMPJGECD INIAADKJLFM;

		private AACBHNEHNEB EICDMFAIOCP;

		private NCNLJOAEJGK IAOPOBJFBLD;

		private GameObject GFNOLBEMIBE;

		private GameObject ELJKLMOJLME;

		private GameObject GIABEHCGCCI;

		private NCNLJOAEJGK DCONDKJNOEE;

		private GameObject KFPOCHHBBGD;

		private new const int HOIPKAMPPIE = 1020006;

		private LNLPANGIKFA KPCEMNNNFEL;

		public new JDJLJGMOIPA BFPDEPBEOAK
		{
			[CompilerGenerated]
			get
			{
				return BPIDOPKGMCK__BackingField;
			}
			[CompilerGenerated]
			private set
			{
				BPIDOPKGMCK__BackingField = value;
			}
		}

		public new AACBHNEHNEB OFMKJKAFLOP => EICDMFAIOCP;

		public new GameObject CNACEGNMNHM => KFPOCHHBBGD;

		public new void MHEEICBDOEE()
		{
			if (EICDMFAIOCP != null)
			{
				EICDMFAIOCP.DACBMJGCAPK();
				EICDMFAIOCP = null;
			}
			if (INIAADKJLFM != null)
			{
				INIAADKJLFM.MHEEICBDOEE();
				INIAADKJLFM = null;
			}
			Singleton<MessageSystemEx>.Instance.RemoveListener(101125u, CIAHFKCJDGE);
		}

		public new void CIAHFKCJDGE(DNJBEJGCEKM IHIJNGMLPPK)
		{
			Vector2 iBJMGFFGNOP = (Vector2)IHIJNGMLPPK.PGLIFEADPLM;
			NCNLJOAEJGK jCMPGFFGENB = EBENBDHIDGB(iBJMGFFGNOP.x, iBJMGFFGNOP.y, out var OPADFCOKLIM);
			BACFBOCNJDJ(jCMPGFFGENB, OPADFCOKLIM, iBJMGFFGNOP, 1);
		}

		public new void AIJNCAPLLCJ(GCGBHHKAGEM INNMNALACOC)
		{
			if (BFPDEPBEOAK == JDJLJGMOIPA.k_DragCard && MHPEGGDADHP.IHCHOJFOAAJ == INNMNALACOC.IHCHOJFOAAJ && MHPEGGDADHP.FJLPDJOIEAI == INNMNALACOC.FJLPDJOIEAI)
			{
				EKKANOAKCHD();
			}
		}

		private void IJEIKOGPFGB()
		{
			if (BFPDEPBEOAK == JDJLJGMOIPA.k_DragModel)
			{
				EKKANOAKCHD();
			}
		}

		public new void ENEAIGANFGL(LNLPANGIKFA NPIMJHPMIDK)
		{
			KPCEMNNNFEL = NPIMJHPMIDK;
		}

		public void AGOIKLHPIGB(HCNKHJLGEFJ.BGKLNCJJJPA INNMNALACOC, bool DOPNDNCHIAB)
		{
			EKKANOAKCHD();
			JMCIPLKBBGP.DGAFFKNNKAC.NHDMAFCHFIK((int)((KIGIFPPMDJM)INNMNALACOC.DMLAAAJAFLL).IHCHOJFOAAJ, 0uL);
			JMCIPLKBBGP.HMMLGNGIBMB(INNMNALACOC);
			if (DOPNDNCHIAB)
			{
				BFPDEPBEOAK = JDJLJGMOIPA.k_ClickCard;
				OMLKNLPIGHO = INNMNALACOC;
			}
			if (JMCIPLKBBGP != null)
			{
				JMCIPLKBBGP.BDOBNGJPOMN(0u);
			}
		}

		private NCNLJOAEJGK EBENBDHIDGB(float EBOIDJCFPPC, float PGMNEDAHJNO, out Vector3 OPADFCOKLIM)
		{
			_ = 7;
			/*Error near IL_0001: Invalid field token*/;
		}

		public new bool HBAEEHBHGPA(GCGBHHKAGEM INNMNALACOC, Vector3 GPAMMKPMLML)
		{
			if (INNMNALACOC.JLKKIELGBJL)
			{
				MFDHMLBHGEE();
				return false;
			}
			JMCIPLKBBGP?.CINABJCHLJG();
			EKKANOAKCHD();
			BFPDEPBEOAK = JDJLJGMOIPA.k_DragCard;
			MHPEGGDADHP = new KMMNGMKHFMK(INNMNALACOC.IHCHOJFOAAJ, INNMNALACOC.GLMHFKJLMDP, INNMNALACOC.GEHDGIPELJC, INNMNALACOC.EGPCDADEGAM, INNMNALACOC.FJLPDJOIEAI, INNMNALACOC.BDCDGEHFBAO);
			CGBMGEDJEOK.HOJGFFBKCPA(1010001);
			INIAADKJLFM.FCHGPGONDMM(IMBDBDFDNLH: true);
			INIAADKJLFM.ILPPGLBPLAA(INNMNALACOC.IHCHOJFOAAJ, INNMNALACOC.DDABKALGGJE ? INNMNALACOC.EHBNNDDALNE : INNMNALACOC.GLMHFKJLMDP, INNMNALACOC.GEHDGIPELJC, INNMNALACOC.EGPCDADEGAM, INNMNALACOC.FJLPDJOIEAI, INNMNALACOC.DDABKALGGJE ? INNMNALACOC.IHCHOJFOAAJ : 0);
			IAOPOBJFBLD = HEMMPKMKHDF(GPAMMKPMLML, null);
			return true;
		}

		public new void EOGHFFGOFGL(NFIPBFEBNPG HPPLJEDHLNE, Vector3 GPAMMKPMLML)
		{
			Singleton<BACPBJAAMDE>.Instance.IPKFIHBCGGK();
			if (BFPDEPBEOAK != JDJLJGMOIPA.k_DragCard || FIKPHGHNHLD.IHCHOJFOAAJ != HPPLJEDHLNE.IHCHOJFOAAJ || FIKPHGHNHLD.FJLPDJOIEAI != HPPLJEDHLNE.FJLPDJOIEAI)
			{
				return;
			}
			NCNLJOAEJGK nCNLJOAEJGK = EICDMFAIOCP.EBENBDHIDGB(GPAMMKPMLML.x, GPAMMKPMLML.y);
			if (JMCIPLKBBGP.BOAFHCJJOLN(HPPLJEDHLNE.IHCHOJFOAAJ, HPPLJEDHLNE.GLMHFKJLMDP, HPPLJEDHLNE.FJLPDJOIEAI, HPPLJEDHLNE.BDCDGEHFBAO, (int)nCNLJOAEJGK.GPNEDNDNELJ))
			{
				CMKNCJEDPFM(nCNLJOAEJGK.DNDDFBCEICN);
				JMCIPLKBBGP.OOBMAFNFHCM();
				BABLHINEDMD jMCIPLKBBGP;
				if ((jMCIPLKBBGP = JMCIPLKBBGP) != null)
				{
					NCNLJOAEJGK nCNLJOAEJGK2 = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE(nCNLJOAEJGK.GPNEDNDNELJ);
					KFPOCHHBBGD.transform.position = nCNLJOAEJGK2.DNDDFBCEICN;
					KFPOCHHBBGD.SetActive(value: true);
					CGBMGEDJEOK.HOJGFFBKCPA(1020006);
					jMCIPLKBBGP.MINOJGHKJKJ = 0;
					jMCIPLKBBGP.IDNLMGHNAPG((int)nCNLJOAEJGK.GPNEDNDNELJ, GJFKGJPNCLK: false, HPPLJEDHLNE.IHCHOJFOAAJ, OJHDNPCFBLE: true, HPPLJEDHLNE.FJLPDJOIEAI);
					jMCIPLKBBGP.LFAAKNJGIBL(HPPLJEDHLNE.IHCHOJFOAAJ, HPPLJEDHLNE.FJLPDJOIEAI);
				}
			}
			else if (JMCIPLKBBGP != null)
			{
				JMCIPLKBBGP.LFAAKNJGIBL(0, 0uL);
			}
			EKKANOAKCHD();
		}

		public new void EBPEENFPNNM(uint HBHJPAJAFIH, GCGBHHKAGEM INNMNALACOC)
		{
			NCNLJOAEJGK nCNLJOAEJGK = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE(HBHJPAJAFIH);
			if (Singleton<JPNCPBHPNLA>.Instance.GPDHJIAPJBG < LKPKEOCIFAI.HJEOEEHIBHG.PJEJKBKLCLC || MHPEGGDADHP.FJLPDJOIEAI == 0)
			{
				if (JMCIPLKBBGP.KIKGMKNFHEH(INNMNALACOC.IHCHOJFOAAJ, INNMNALACOC.GLMHFKJLMDP, INNMNALACOC.GEHDGIPELJC, INNMNALACOC.EGPCDADEGAM, INNMNALACOC.FJLPDJOIEAI, INNMNALACOC.BDCDGEHFBAO, (int)nCNLJOAEJGK.GPNEDNDNELJ, DFFDBENJFJD: true))
				{
					CMKNCJEDPFM(nCNLJOAEJGK.DNDDFBCEICN);
					JMCIPLKBBGP.OOBMAFNFHCM();
				}
				else
				{
					JMCIPLKBBGP.HOCNMPINABH(0, 0uL);
				}
			}
			EKKANOAKCHD();
		}

		private void MFDHMLBHGEE()
		{
			PDOCNHDPILG.DLPJCGHFIBL(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(70012L).NHIJNFCHPLL));
		}

		private void EPHMCINDDCA(NCNLJOAEJGK JCMPGFFGENB, Vector3 OKEJNPGHLKM)
		{
			if (KABBBGKDDLF != null && BFPDEPBEOAK != JDJLJGMOIPA.k_DragModel)
			{
				EKKANOAKCHD();
				BFPDEPBEOAK = JDJLJGMOIPA.k_DragModel;
				KABBBGKDDLF.FPGEFLMBLHH.OCJHPGDFPFE(IMBDBDFDNLH: true);
			}
			if (BFPDEPBEOAK == JDJLJGMOIPA.k_DragModel)
			{
				LNLPANGIKFA lNLPANGIKFA = JMCIPLKBBGP?.MKHLOGLFHHO((int)JCMPGFFGENB.GPNEDNDNELJ);
				if (PKKGFKOPJAL != null && (lNLPANGIKFA == null || PKKGFKOPJAL.HBHJPAJAFIH != lNLPANGIKFA.HBHJPAJAFIH))
				{
					PKKGFKOPJAL.FPGEFLMBLHH.FCHGPGONDMM(IMBDBDFDNLH: true);
					PKKGFKOPJAL = null;
				}
				if (PKKGFKOPJAL == null && lNLPANGIKFA != null && KABBBGKDDLF.HBHJPAJAFIH != lNLPANGIKFA.HBHJPAJAFIH && lNLPANGIKFA.IHCHOJFOAAJ > 0)
				{
					PKKGFKOPJAL = lNLPANGIKFA;
					PKKGFKOPJAL.FPGEFLMBLHH.FCHGPGONDMM(IMBDBDFDNLH: false);
				}
				bool flag = lNLPANGIKFA != null && lNLPANGIKFA.IHCHOJFOAAJ > 0 && lNLPANGIKFA.HBHJPAJAFIH != KABBBGKDDLF.HBHJPAJAFIH;
				GFNOLBEMIBE.SetActive(flag);
				NCNLJOAEJGK nCNLJOAEJGK = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE((uint)KABBBGKDDLF.HBHJPAJAFIH);
				if (flag)
				{
					GFNOLBEMIBE.transform.position = nCNLJOAEJGK.DNDDFBCEICN;
				}
				ELJKLMOJLME.SetActive(value: true);
				ELJKLMOJLME.transform.position = nCNLJOAEJGK.DNDDFBCEICN;
				Vector3 oAIDLDDMEKA = JCMPGFFGENB.DNDDFBCEICN;
				oAIDLDDMEKA.y += 0.1f;
				OKEJNPGHLKM.y = oAIDLDDMEKA.y;
				KABBBGKDDLF.FPGEFLMBLHH.IKFEKJOELCN(OKEJNPGHLKM, oAIDLDDMEKA);
			}
		}

		private void GIHGDBIOHCJ(NCNLJOAEJGK JCMPGFFGENB, Vector3 OKEJNPGHLKM, Vector2 IBJMGFFGNOP, int CKBONDGEPOG)
		{
			if (JKMBILFAAED.FCJNLCAOIJD.TryGetValue(JCMPGFFGENB.GPNEDNDNELJ, out var value) || CPODLHCKPID(IBJMGFFGNOP, out value))
			{
				EKKANOAKCHD();
				JKMBILFAAED.HMMLGNGIBMB(value);
				return;
			}
			JKMBILFAAED.HMMLGNGIBMB(null);
			LNLPANGIKFA lNLPANGIKFA = JKMBILFAAED.MKHLOGLFHHO((int)JCMPGFFGENB.GPNEDNDNELJ);
			if (lNLPANGIKFA == null)
			{
				return;
			}
			if (BFPDEPBEOAK == JDJLJGMOIPA.k_ClickModel)
			{
				if (lNLPANGIKFA.JLKKIELGBJL)
				{
					MFDHMLBHGEE();
					return;
				}
				if (JCMPGFFGENB.GPNEDNDNELJ != PIDJKDPBMFM.HBHJPAJAFIH)
				{
					CMKNCJEDPFM(JCMPGFFGENB.DNDDFBCEICN);
					NCNLJOAEJGK nCNLJOAEJGK = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE((uint)PIDJKDPBMFM.HBHJPAJAFIH);
					CMKNCJEDPFM(nCNLJOAEJGK.DNDDFBCEICN);
					PIDJKDPBMFM.EDMBNADCAFE(lNLPANGIKFA);
				}
				else
				{
					JKMBILFAAED.HOCNMPINABH((uint)PIDJKDPBMFM.IHCHOJFOAAJ, PIDJKDPBMFM.FJLPDJOIEAI);
				}
				EKKANOAKCHD();
			}
			else if (BFPDEPBEOAK == JDJLJGMOIPA.k_None)
			{
				if (lNLPANGIKFA.IHCHOJFOAAJ > 0)
				{
					if (!lNLPANGIKFA.JLKKIELGBJL)
					{
						BFPDEPBEOAK = JDJLJGMOIPA.k_ClickModel;
						PIDJKDPBMFM = lNLPANGIKFA;
					}
					JKMBILFAAED.HOCNMPINABH((uint)lNLPANGIKFA.IHCHOJFOAAJ, lNLPANGIKFA.FJLPDJOIEAI);
				}
			}
			else
			{
				EKKANOAKCHD();
			}
		}

		public void GIOEELCMHCB(HCNKHJLGEFJ.BGKLNCJJJPA OJBCDPGKBHA, Vector3 GPAMMKPMLML)
		{
			if (BFPDEPBEOAK != JDJLJGMOIPA.k_DragCard || HIGMJNMHFHM.DMLAAAJAFLL != OJBCDPGKBHA.DMLAAAJAFLL)
			{
				return;
			}
			IAOPOBJFBLD = HEMMPKMKHDF(GPAMMKPMLML, IAOPOBJFBLD);
			LNLPANGIKFA lNLPANGIKFA = JMCIPLKBBGP.MKHLOGLFHHO((int)IAOPOBJFBLD.GPNEDNDNELJ);
			if (GLIOENECPFO != null && (lNLPANGIKFA == null || GLIOENECPFO.HBHJPAJAFIH != lNLPANGIKFA.HBHJPAJAFIH))
			{
				GLIOENECPFO.FPGEFLMBLHH.FCHGPGONDMM(IMBDBDFDNLH: true);
				GLIOENECPFO = null;
			}
			if (GLIOENECPFO == null && lNLPANGIKFA != null && lNLPANGIKFA.IHCHOJFOAAJ > 0)
			{
				GLIOENECPFO = lNLPANGIKFA;
				if (GLIOENECPFO.FPGEFLMBLHH != null)
				{
					GLIOENECPFO.FPGEFLMBLHH.FCHGPGONDMM(IMBDBDFDNLH: false);
				}
			}
		}

		public new void LGNPCGDBNPD()
		{
			KFPOCHHBBGD.transform.rotation = JMCIPLKBBGP.EEHINFFNBBM();
		}

		private new void CMKNCJEDPFM(Vector3 OPADFCOKLIM, float MKLGCENPBKL = 3f)
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = (short)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Invalid field token*/;
		}

		private NCNLJOAEJGK HEMMPKMKHDF(Vector3 GPAMMKPMLML, NCNLJOAEJGK NHLLDNKMFMG)
		{
			NCNLJOAEJGK nCNLJOAEJGK = EICDMFAIOCP.EBENBDHIDGB(GPAMMKPMLML.x, GPAMMKPMLML.y);
			if (NHLLDNKMFMG == null || !Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.NAGCHEHLIDE.IELDPCDONIK(nCNLJOAEJGK.GPNEDNDNELJ))
			{
				NHLLDNKMFMG = nCNLJOAEJGK;
			}
			Vector3 oAIDLDDMEKA = NHLLDNKMFMG.DNDDFBCEICN;
			oAIDLDDMEKA.y += 0.1f;
			Vector3 mJKKFAGFKPA = EICDMFAIOCP.KDLJBOAALLO(GPAMMKPMLML.x, GPAMMKPMLML.y);
			mJKKFAGFKPA.y = oAIDLDDMEKA.y;
			INIAADKJLFM.IKFEKJOELCN(mJKKFAGFKPA, oAIDLDDMEKA);
			return NHLLDNKMFMG;
		}

		public new void ACKHELIEMDB(NFIPBFEBNPG INNMNALACOC, bool DOPNDNCHIAB)
		{
			EKKANOAKCHD();
			JMCIPLKBBGP.GCIIHOAGMHH.NHDMAFCHFIK(INNMNALACOC.IHCHOJFOAAJ, INNMNALACOC.FJLPDJOIEAI);
			if (DOPNDNCHIAB)
			{
				BFPDEPBEOAK = JDJLJGMOIPA.k_ClickCard;
				PCKHGNPFKOL = new PKGHKMBFIKO(INNMNALACOC.IHCHOJFOAAJ, INNMNALACOC.GLMHFKJLMDP, INNMNALACOC.FJLPDJOIEAI, INNMNALACOC.BDCDGEHFBAO);
			}
			LNLPANGIKFA lNLPANGIKFA = JMCIPLKBBGP.MHOBDCCLDNA((uint)INNMNALACOC.IHCHOJFOAAJ);
			ENEAIGANFGL(lNLPANGIKFA);
			if (lNLPANGIKFA != null && lNLPANGIKFA.FPGEFLMBLHH != null)
			{
				KFPOCHHBBGD.SetActive(value: false);
				lNLPANGIKFA.FPGEFLMBLHH.CCHJJHCOIJC();
			}
			_ = JMCIPLKBBGP;
			JMCIPLKBBGP.MHCLAGIDEDM = 0u;
		}

		public new void ACKHELIEMDB(GCGBHHKAGEM INNMNALACOC, bool DOPNDNCHIAB)
		{
			EKKANOAKCHD();
			JMCIPLKBBGP.DGAFFKNNKAC.NHDMAFCHFIK(INNMNALACOC.IHCHOJFOAAJ, INNMNALACOC.FJLPDJOIEAI);
			JMCIPLKBBGP.HOCNMPINABH(INNMNALACOC.IHCHOJFOAAJ, INNMNALACOC.FJLPDJOIEAI);
			if (DOPNDNCHIAB)
			{
				BFPDEPBEOAK = JDJLJGMOIPA.k_ClickCard;
				GOALKOILOKP = new KMMNGMKHFMK(INNMNALACOC.IHCHOJFOAAJ, INNMNALACOC.GLMHFKJLMDP, INNMNALACOC.GEHDGIPELJC, INNMNALACOC.EGPCDADEGAM, INNMNALACOC.FJLPDJOIEAI, INNMNALACOC.BDCDGEHFBAO);
			}
			if (JMCIPLKBBGP != null)
			{
				JMCIPLKBBGP.BDOBNGJPOMN((uint)INNMNALACOC.GLMHFKJLMDP);
			}
		}

		private bool BPENMLNCHLM(NCNLJOAEJGK JCMPGFFGENB, Vector3 OKEJNPGHLKM)
		{
			JMCIPLKBBGP?.CINABJCHLJG();
			LNLPANGIKFA lNLPANGIKFA = JMCIPLKBBGP?.MKHLOGLFHHO((int)JCMPGFFGENB.GPNEDNDNELJ);
			if (lNLPANGIKFA != null && lNLPANGIKFA.IHCHOJFOAAJ > 0 && !lNLPANGIKFA.JLKKIELGBJL)
			{
				KABBBGKDDLF = lNLPANGIKFA;
				PKKGFKOPJAL = null;
				return true;
			}
			KABBBGKDDLF = null;
			if (BFPDEPBEOAK == JDJLJGMOIPA.k_DragModel)
			{
				EKKANOAKCHD();
			}
			return false;
		}

		public void LOHOGNHGFHP(HCNKHJLGEFJ.BGKLNCJJJPA INNMNALACOC)
		{
			if (BFPDEPBEOAK == JDJLJGMOIPA.k_DragCard && HIGMJNMHFHM.DMLAAAJAFLL == INNMNALACOC.DMLAAAJAFLL)
			{
				EKKANOAKCHD();
			}
		}

		public new void BEBHDFJHILB()
		{
			if (KFPOCHHBBGD != null)
			{
				KFPOCHHBBGD.SetActive(value: false);
			}
			if (PIDJKDPBMFM != null)
			{
				PIDJKDPBMFM.FPGEFLMBLHH.OCJHPGDFPFE(IMBDBDFDNLH: false);
			}
		}

		public void DKJKCHGCELE(GMMPOINNMHI OAPDBLCKKOO, bool DOPNDNCHIAB)
		{
			EKKANOAKCHD();
			if (OAPDBLCKKOO.AFALBEJNOGK != null)
			{
				GCGBHHKAGEM aFALBEJNOGK = OAPDBLCKKOO.AFALBEJNOGK;
				JMCIPLKBBGP.DGAFFKNNKAC.NHDMAFCHFIK(aFALBEJNOGK.IHCHOJFOAAJ, aFALBEJNOGK.FJLPDJOIEAI);
				JMCIPLKBBGP.HOCNMPINABH(aFALBEJNOGK.IHCHOJFOAAJ, aFALBEJNOGK.FJLPDJOIEAI);
				if (DOPNDNCHIAB)
				{
					BFPDEPBEOAK = JDJLJGMOIPA.k_ClickCard;
					GOALKOILOKP = new KMMNGMKHFMK(aFALBEJNOGK.IHCHOJFOAAJ, aFALBEJNOGK.GLMHFKJLMDP, aFALBEJNOGK.GEHDGIPELJC, aFALBEJNOGK.EGPCDADEGAM, aFALBEJNOGK.FJLPDJOIEAI, aFALBEJNOGK.BDCDGEHFBAO);
				}
				JMCIPLKBBGP.JHLLFAGKPDO((uint)aFALBEJNOGK.GLMHFKJLMDP);
			}
			else
			{
				JMCIPLKBBGP.DGAFFKNNKAC.NHDMAFCHFIK(OAPDBLCKKOO.JMMBCAFFMFE, 0uL);
				JMCIPLKBBGP.HMMLGNGIBMB(OAPDBLCKKOO.IOEJANJPEHP);
				if (DOPNDNCHIAB)
				{
					BFPDEPBEOAK = JDJLJGMOIPA.k_ClickCard;
					OMLKNLPIGHO = OAPDBLCKKOO.IOEJANJPEHP;
				}
				JMCIPLKBBGP.JHLLFAGKPDO(OAPDBLCKKOO.LCJGEJKPIFD);
			}
		}

		private void BAKIFLCGDJO(NCNLJOAEJGK JCMPGFFGENB, Vector3 OKEJNPGHLKM)
		{
			if (BFPDEPBEOAK != JDJLJGMOIPA.k_DragModel)
			{
				return;
			}
			LNLPANGIKFA lNLPANGIKFA = JMCIPLKBBGP?.MKHLOGLFHHO((int)JCMPGFFGENB.GPNEDNDNELJ);
			if (lNLPANGIKFA == null)
			{
				int? num = JMCIPLKBBGP?.NLCBPKHBLHF();
				BABLHINEDMD jMCIPLKBBGP = JMCIPLKBBGP;
				if (jMCIPLKBBGP != null && jMCIPLKBBGP.OJNOAAGBNML && num == 1)
				{
					PDOCNHDPILG.DLPJCGHFIBL(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(80214L).NHIJNFCHPLL));
					return;
				}
				JMCIPLKBBGP?.OBAPLCGPDEO(KABBBGKDDLF.HBHJPAJAFIH);
				if (JMCIPLKBBGP != null)
				{
					KPIICDPJKLJ CS_0024_003C_003E8__locals4 = new KPIICDPJKLJ();
					CS_0024_003C_003E8__locals4._003C_003E4__this = this;
					CS_0024_003C_003E8__locals4.draggingGunGridID = KABBBGKDDLF.HBHJPAJAFIH;
					Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object o) =>
					{
						CS_0024_003C_003E8__locals4._003C_003E4__this.JMCIPLKBBGP.NKEIJECKHPB(CS_0024_003C_003E8__locals4.draggingGunGridID);
					});
				}
			}
			else if (lNLPANGIKFA.IHCHOJFOAAJ == 0)
			{
				lNLPANGIKFA.PJBKOJGDLMI(KABBBGKDDLF);
				KABBBGKDDLF.IHCHOJFOAAJ = 0;
				KABBBGKDDLF.FJLPDJOIEAI = 0uL;
				KABBBGKDDLF.GEHDGIPELJC = 0u;
				KABBBGKDDLF.FPGEFLMBLHH = null;
				CMKNCJEDPFM(JCMPGFFGENB.DNDDFBCEICN);
				if (JMCIPLKBBGP != null)
				{
					NCNLJOAEJGK nCNLJOAEJGK = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE((uint)lNLPANGIKFA.HBHJPAJAFIH);
					KFPOCHHBBGD.transform.position = nCNLJOAEJGK.DNDDFBCEICN;
					KFPOCHHBBGD.SetActive(value: true);
					CGBMGEDJEOK.HOJGFFBKCPA(1020006);
					JMCIPLKBBGP.HOCNMPINABH(lNLPANGIKFA.IHCHOJFOAAJ, lNLPANGIKFA.FJLPDJOIEAI);
					JMCIPLKBBGP.IDNLMGHNAPG(lNLPANGIKFA.HBHJPAJAFIH, GJFKGJPNCLK: false);
					JMCIPLKBBGP.LAPJKEEMGFK();
				}
			}
			else if (lNLPANGIKFA.HBHJPAJAFIH != KABBBGKDDLF.HBHJPAJAFIH)
			{
				if (lNLPANGIKFA.JLKKIELGBJL)
				{
					MFDHMLBHGEE();
				}
				else
				{
					CMKNCJEDPFM(JCMPGFFGENB.DNDDFBCEICN);
					NCNLJOAEJGK nCNLJOAEJGK2 = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE((uint)KABBBGKDDLF.HBHJPAJAFIH);
					CMKNCJEDPFM(nCNLJOAEJGK2.DNDDFBCEICN);
					KABBBGKDDLF.EDMBNADCAFE(lNLPANGIKFA);
					if (JMCIPLKBBGP != null)
					{
						NCNLJOAEJGK nCNLJOAEJGK3 = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE((uint)lNLPANGIKFA.HBHJPAJAFIH);
						KFPOCHHBBGD.transform.position = nCNLJOAEJGK3.DNDDFBCEICN;
						KFPOCHHBBGD.SetActive(value: true);
						CGBMGEDJEOK.HOJGFFBKCPA(1020006);
						JMCIPLKBBGP.HOCNMPINABH(lNLPANGIKFA.IHCHOJFOAAJ, lNLPANGIKFA.FJLPDJOIEAI);
						JMCIPLKBBGP.IDNLMGHNAPG(lNLPANGIKFA.HBHJPAJAFIH, GJFKGJPNCLK: false);
					}
				}
			}
			if (JMCIPLKBBGP != null)
			{
				JMCIPLKBBGP.LAPJKEEMGFK();
			}
			EKKANOAKCHD();
			JMCIPLKBBGP?.OOBMAFNFHCM();
		}

		public bool EECIIJOGNOB(HCNKHJLGEFJ.BGKLNCJJJPA INNMNALACOC, Vector3 GPAMMKPMLML)
		{
			JMCIPLKBBGP?.CINABJCHLJG();
			EKKANOAKCHD();
			BFPDEPBEOAK = JDJLJGMOIPA.k_DragCard;
			HIGMJNMHFHM = INNMNALACOC;
			CGBMGEDJEOK.HOJGFFBKCPA(1010001);
			INIAADKJLFM.FCHGPGONDMM(IMBDBDFDNLH: true);
			IAOPOBJFBLD = HEMMPKMKHDF(GPAMMKPMLML, null);
			return true;
		}

		public new void AGMFHEIEBCA()
		{
			JMCIPLKBBGP.NIDGPLPLCFC();
			if (KPCEMNNNFEL != null)
			{
				if (KPCEMNNNFEL != null && KPCEMNNNFEL.FPGEFLMBLHH != null)
				{
					KPCEMNNNFEL.FPGEFLMBLHH.NLJCOKAEMOP();
				}
				KPCEMNNNFEL = null;
			}
		}

		private void EJBPEINPAMB(NCNLJOAEJGK JCMPGFFGENB, Vector3 OKEJNPGHLKM)
		{
			if (KABBBGKDDLF == null || BFPDEPBEOAK != JDJLJGMOIPA.k_DragModel)
			{
				return;
			}
			LNLPANGIKFA lNLPANGIKFA = JKMBILFAAED?.MKHLOGLFHHO((int)JCMPGFFGENB.GPNEDNDNELJ);
			if (lNLPANGIKFA != null)
			{
				if (lNLPANGIKFA.IHCHOJFOAAJ == 0)
				{
					lNLPANGIKFA.PJBKOJGDLMI(KABBBGKDDLF);
					KABBBGKDDLF.IHCHOJFOAAJ = 0;
					KABBBGKDDLF.FJLPDJOIEAI = 0uL;
					KABBBGKDDLF.GEHDGIPELJC = 0u;
					KABBBGKDDLF.FPGEFLMBLHH = null;
					CMKNCJEDPFM(JCMPGFFGENB.DNDDFBCEICN);
				}
				else if (lNLPANGIKFA.HBHJPAJAFIH != KABBBGKDDLF.HBHJPAJAFIH)
				{
					if (lNLPANGIKFA.JLKKIELGBJL)
					{
						MFDHMLBHGEE();
					}
					else
					{
						CMKNCJEDPFM(JCMPGFFGENB.DNDDFBCEICN);
						NCNLJOAEJGK nCNLJOAEJGK = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE((uint)KABBBGKDDLF.HBHJPAJAFIH);
						CMKNCJEDPFM(nCNLJOAEJGK.DNDDFBCEICN);
						KABBBGKDDLF.EDMBNADCAFE(lNLPANGIKFA);
					}
				}
			}
			EKKANOAKCHD();
		}

		public new void EBPEENFPNNM(uint HBHJPAJAFIH, NFIPBFEBNPG INNMNALACOC)
		{
			NCNLJOAEJGK nCNLJOAEJGK = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE(HBHJPAJAFIH);
			if (JMCIPLKBBGP.BOAFHCJJOLN(INNMNALACOC.IHCHOJFOAAJ, INNMNALACOC.GLMHFKJLMDP, INNMNALACOC.FJLPDJOIEAI, INNMNALACOC.BDCDGEHFBAO, (int)nCNLJOAEJGK.GPNEDNDNELJ, DFFDBENJFJD: true))
			{
				CMKNCJEDPFM(nCNLJOAEJGK.DNDDFBCEICN);
				JMCIPLKBBGP.OOBMAFNFHCM();
			}
			else
			{
				JMCIPLKBBGP.LFAAKNJGIBL(0, 0uL);
			}
			EKKANOAKCHD();
		}

		public new void EKKANOAKCHD()
		{
			switch (BFPDEPBEOAK)
			{
			case JDJLJGMOIPA.k_DragCard:
				JMCIPLKBBGP?.DHDOCBCHOHP();
				JKMBILFAAED?.DHDOCBCHOHP();
				MHPEGGDADHP = null;
				GLIOENECPFO = null;
				INIAADKJLFM.FCHGPGONDMM(IMBDBDFDNLH: false);
				JMCIPLKBBGP?.DGAFFKNNKAC.NHDMAFCHFIK(0, 0uL);
				break;
			case JDJLJGMOIPA.k_ClickCard:
				GOALKOILOKP = null;
				JMCIPLKBBGP?.DGAFFKNNKAC.NHDMAFCHFIK(0, 0uL);
				break;
			case JDJLJGMOIPA.k_DragModel:
				JMCIPLKBBGP?.DHDOCBCHOHP();
				JKMBILFAAED?.DHDOCBCHOHP();
				KABBBGKDDLF = null;
				PKKGFKOPJAL = null;
				ELJKLMOJLME.SetActive(value: false);
				GFNOLBEMIBE.SetActive(value: false);
				JMCIPLKBBGP?.DGAFFKNNKAC.NHDMAFCHFIK(0, 0uL);
				break;
			case JDJLJGMOIPA.k_ClickModel:
				JMCIPLKBBGP?.DHDOCBCHOHP();
				JKMBILFAAED?.DHDOCBCHOHP();
				PIDJKDPBMFM = null;
				break;
			}
			BFPDEPBEOAK = JDJLJGMOIPA.k_None;
		}

		public new bool HBAEEHBHGPA(NFIPBFEBNPG HPPLJEDHLNE, Vector3 GPAMMKPMLML)
		{
			JMCIPLKBBGP?.CINABJCHLJG();
			EKKANOAKCHD();
			BFPDEPBEOAK = JDJLJGMOIPA.k_DragCard;
			FIKPHGHNHLD = new PKGHKMBFIKO(HPPLJEDHLNE.IHCHOJFOAAJ, HPPLJEDHLNE.GLMHFKJLMDP, HPPLJEDHLNE.FJLPDJOIEAI, HPPLJEDHLNE.BDCDGEHFBAO);
			CGBMGEDJEOK.HOJGFFBKCPA(1010001);
			JMCIPLKBBGP.GCIIHOAGMHH.NHDMAFCHFIK(0, 0uL);
			INIAADKJLFM.FCHGPGONDMM(IMBDBDFDNLH: true);
			INIAADKJLFM.HDDAIGOJPOO(HPPLJEDHLNE.IHCHOJFOAAJ, HPPLJEDHLNE.GLMHFKJLMDP, HPPLJEDHLNE.FJLPDJOIEAI);
			IAOPOBJFBLD = HEMMPKMKHDF(GPAMMKPMLML, null);
			return true;
		}

		private bool CPODLHCKPID(Vector2 IBJMGFFGNOP, out HCNKHJLGEFJ LMCLLHKLKJH)
		{
			if (KBEBLHEANKM.ACKGOLJHOED(OFMKJKAFLOP.NKAPEHMHMDB, IBJMGFFGNOP, 10000f, KBEBLHEANKM.KAELPOHMDKC(), out var PFMMHOHNIAA))
			{
				if (JMCIPLKBBGP != null && JMCIPLKBBGP.PCBOCHMCEMI.TryGetValue(PFMMHOHNIAA.collider, out LMCLLHKLKJH))
				{
					return true;
				}
				if (JKMBILFAAED != null && JKMBILFAAED.PCBOCHMCEMI.TryGetValue(PFMMHOHNIAA.collider, out LMCLLHKLKJH))
				{
					return true;
				}
			}
			LMCLLHKLKJH = null;
			return false;
		}

		public void BMJJMBKOFLI(Vector3 OPADFCOKLIM, float MKLGCENPBKL = 3f)
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = (short)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Invalid field token*/;
		}

		public new void EOGHFFGOFGL(GCGBHHKAGEM INNMNALACOC, Vector3 GPAMMKPMLML)
		{
			if (BFPDEPBEOAK != JDJLJGMOIPA.k_DragCard || MHPEGGDADHP.IHCHOJFOAAJ != INNMNALACOC.IHCHOJFOAAJ || MHPEGGDADHP.FJLPDJOIEAI != INNMNALACOC.FJLPDJOIEAI)
			{
				return;
			}
			NCNLJOAEJGK nCNLJOAEJGK = EICDMFAIOCP.EBENBDHIDGB(GPAMMKPMLML.x, GPAMMKPMLML.y);
			if (Singleton<JPNCPBHPNLA>.Instance.GPDHJIAPJBG < LKPKEOCIFAI.HJEOEEHIBHG.PJEJKBKLCLC || MHPEGGDADHP.FJLPDJOIEAI == 0)
			{
				if (JMCIPLKBBGP.KIKGMKNFHEH(INNMNALACOC.IHCHOJFOAAJ, INNMNALACOC.DJMLEGOINFB, INNMNALACOC.GEHDGIPELJC, INNMNALACOC.EGPCDADEGAM, INNMNALACOC.FJLPDJOIEAI, INNMNALACOC.BDCDGEHFBAO, (int)nCNLJOAEJGK.GPNEDNDNELJ))
				{
					CMKNCJEDPFM(nCNLJOAEJGK.DNDDFBCEICN);
					JMCIPLKBBGP.OOBMAFNFHCM();
					if (JMCIPLKBBGP != null)
					{
						NCNLJOAEJGK nCNLJOAEJGK2 = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE(nCNLJOAEJGK.GPNEDNDNELJ);
						KFPOCHHBBGD.transform.position = nCNLJOAEJGK2.DNDDFBCEICN;
						KFPOCHHBBGD.SetActive(value: true);
						CGBMGEDJEOK.HOJGFFBKCPA(1020006);
						JMCIPLKBBGP.MINOJGHKJKJ = 0;
						JMCIPLKBBGP.IDNLMGHNAPG((int)nCNLJOAEJGK.GPNEDNDNELJ, GJFKGJPNCLK: false, INNMNALACOC.DJMLEGOINFB);
						JMCIPLKBBGP.HOCNMPINABH(INNMNALACOC.IHCHOJFOAAJ, INNMNALACOC.FJLPDJOIEAI);
					}
				}
				else if (JMCIPLKBBGP != null)
				{
					JMCIPLKBBGP.HOCNMPINABH(0, 0uL);
				}
			}
			EKKANOAKCHD();
		}

		public new void HJLOFIINCIN(NFIPBFEBNPG HPPLJEDHLNE, Vector3 GPAMMKPMLML)
		{
			Singleton<BACPBJAAMDE>.Instance.IPKFIHBCGGK();
			if (BFPDEPBEOAK != JDJLJGMOIPA.k_DragCard || FIKPHGHNHLD.IHCHOJFOAAJ != HPPLJEDHLNE.IHCHOJFOAAJ || FIKPHGHNHLD.FJLPDJOIEAI != HPPLJEDHLNE.FJLPDJOIEAI)
			{
				return;
			}
			IAOPOBJFBLD = HEMMPKMKHDF(GPAMMKPMLML, IAOPOBJFBLD);
			LNLPANGIKFA lNLPANGIKFA = JMCIPLKBBGP.MKHLOGLFHHO((int)IAOPOBJFBLD.GPNEDNDNELJ);
			if (GLIOENECPFO != null && (lNLPANGIKFA == null || GLIOENECPFO.HBHJPAJAFIH != lNLPANGIKFA.HBHJPAJAFIH))
			{
				GLIOENECPFO.FPGEFLMBLHH.FCHGPGONDMM(IMBDBDFDNLH: true);
				GLIOENECPFO = null;
			}
			if (GLIOENECPFO == null && lNLPANGIKFA != null && lNLPANGIKFA.IHCHOJFOAAJ > 0)
			{
				GLIOENECPFO = lNLPANGIKFA;
				if (GLIOENECPFO.FPGEFLMBLHH != null && GLIOENECPFO.OJHDNPCFBLE && GLIOENECPFO.FPGEFLMBLHH != null)
				{
					GLIOENECPFO.FPGEFLMBLHH.FCHGPGONDMM(IMBDBDFDNLH: false);
				}
			}
		}

		private void DMIIBGOIOIO(NCNLJOAEJGK JCMPGFFGENB, Vector3 OKEJNPGHLKM)
		{
			if (KABBBGKDDLF != null && BFPDEPBEOAK != JDJLJGMOIPA.k_DragModel)
			{
				EKKANOAKCHD();
				BFPDEPBEOAK = JDJLJGMOIPA.k_DragModel;
				KABBBGKDDLF.FPGEFLMBLHH.OCJHPGDFPFE(IMBDBDFDNLH: true);
			}
			if (KABBBGKDDLF != null && BFPDEPBEOAK == JDJLJGMOIPA.k_DragModel)
			{
				LNLPANGIKFA lNLPANGIKFA = JKMBILFAAED?.MKHLOGLFHHO((int)JCMPGFFGENB.GPNEDNDNELJ);
				if (PKKGFKOPJAL != null && (lNLPANGIKFA == null || PKKGFKOPJAL.HBHJPAJAFIH != lNLPANGIKFA.HBHJPAJAFIH))
				{
					PKKGFKOPJAL.FPGEFLMBLHH.FCHGPGONDMM(IMBDBDFDNLH: true);
					PKKGFKOPJAL = null;
				}
				if (PKKGFKOPJAL == null && lNLPANGIKFA != null && KABBBGKDDLF.HBHJPAJAFIH != lNLPANGIKFA.HBHJPAJAFIH && lNLPANGIKFA.IHCHOJFOAAJ > 0)
				{
					PKKGFKOPJAL = lNLPANGIKFA;
					PKKGFKOPJAL.FPGEFLMBLHH.FCHGPGONDMM(IMBDBDFDNLH: false);
				}
				bool flag = lNLPANGIKFA != null && lNLPANGIKFA.IHCHOJFOAAJ > 0 && lNLPANGIKFA.HBHJPAJAFIH != KABBBGKDDLF.HBHJPAJAFIH;
				GFNOLBEMIBE.SetActive(flag);
				NCNLJOAEJGK nCNLJOAEJGK = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE((uint)KABBBGKDDLF.HBHJPAJAFIH);
				if (flag)
				{
					GFNOLBEMIBE.transform.position = nCNLJOAEJGK.DNDDFBCEICN;
				}
				ELJKLMOJLME.SetActive(value: true);
				ELJKLMOJLME.transform.position = nCNLJOAEJGK.DNDDFBCEICN;
				Vector3 oAIDLDDMEKA = JCMPGFFGENB.DNDDFBCEICN;
				oAIDLDDMEKA.y += 0.1f;
				OKEJNPGHLKM.y = oAIDLDDMEKA.y;
				KABBBGKDDLF.FPGEFLMBLHH.IKFEKJOELCN(OKEJNPGHLKM, oAIDLDDMEKA);
			}
		}

		public new void Update()
		{
			if (INIAADKJLFM != null && INIAADKJLFM.KGLHBNLBMMA)
			{
				INIAADKJLFM.Update();
			}
		}

		public void KCIELLAFLKA(BABLHINEDMD DOOKDDOEPED)
		{
			JMCIPLKBBGP = DOOKDDOEPED;
			INIAADKJLFM = JMCIPLKBBGP.CLJLOGMOKPO();
			INIAADKJLFM.FCHGPGONDMM(IMBDBDFDNLH: false);
			EICDMFAIOCP = new AACBHNEHNEB();
			EICDMFAIOCP.LPGHBBNLIFA();
			EICDMFAIOCP.KCBJEEABHAM = BPENMLNCHLM;
			EICDMFAIOCP.HOIFFIIGKMB = EPHMCINDDCA;
			EICDMFAIOCP.HNHGEIBBBEJ = BAKIFLCGDJO;
			EICDMFAIOCP.LELMKDENPFA = IJEIKOGPFGB;
			EICDMFAIOCP.FAPMMFAGJFE = BACFBOCNJDJ;
			GFNOLBEMIBE = UnityEngine.Object.Instantiate(NHBIPOGGIAJ("Character_Swap_Ready"));
			GFNOLBEMIBE.SetActive(value: false);
			ELJKLMOJLME = UnityEngine.Object.Instantiate(NHBIPOGGIAJ("Character_Swap_Empty"));
			ELJKLMOJLME.SetActive(value: false);
			GIABEHCGCCI = NHBIPOGGIAJ("commonskill_Transfer_01_Down");
			GameObject original = ONCLIIBIPMO("Character_Select");
			KFPOCHHBBGD = UnityEngine.Object.Instantiate(original);
			KFPOCHHBBGD.SetActive(value: false);
			LGNPCGDBNPD();
			Singleton<MessageSystemEx>.Instance.AddListener(101125u, CIAHFKCJDGE);
		}

		public new void DKJKCHGCELE(NFIPBFEBNPG HPPLJEDHLNE, bool DOPNDNCHIAB)
		{
			EKKANOAKCHD();
			JMCIPLKBBGP.GCIIHOAGMHH.NHDMAFCHFIK(HPPLJEDHLNE.IHCHOJFOAAJ, HPPLJEDHLNE.FJLPDJOIEAI);
			if (DOPNDNCHIAB)
			{
				BFPDEPBEOAK = JDJLJGMOIPA.k_ClickCard;
				PCKHGNPFKOL = new PKGHKMBFIKO(HPPLJEDHLNE.IHCHOJFOAAJ, HPPLJEDHLNE.GLMHFKJLMDP, HPPLJEDHLNE.FJLPDJOIEAI, HPPLJEDHLNE.BDCDGEHFBAO);
			}
			_ = JMCIPLKBBGP;
		}

		public new void GNIONKMLMDA(int ADGAEJOCILH)
		{
			NCNLJOAEJGK nCNLJOAEJGK = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE((uint)ADGAEJOCILH);
			if (GOALKOILOKP == null)
			{
				PDOCNHDPILG.DLPJCGHFIBL(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(80333L).NHIJNFCHPLL));
				return;
			}
			if (JMCIPLKBBGP.KIKGMKNFHEH(GOALKOILOKP.IHCHOJFOAAJ, GOALKOILOKP.GLMHFKJLMDP, 0u, GOALKOILOKP.EGPCDADEGAM, GOALKOILOKP.FJLPDJOIEAI, GOALKOILOKP.BDCDGEHFBAO, ADGAEJOCILH))
			{
				CMKNCJEDPFM(nCNLJOAEJGK.DNDDFBCEICN);
				EKKANOAKCHD();
				JMCIPLKBBGP.CINABJCHLJG();
				return;
			}
			JMCIPLKBBGP.HOCNMPINABH(0, 0uL);
			KFPOCHHBBGD.SetActive(value: false);
			if (PIDJKDPBMFM != null && PIDJKDPBMFM.FPGEFLMBLHH != null)
			{
				PIDJKDPBMFM.FPGEFLMBLHH.OCJHPGDFPFE(IMBDBDFDNLH: false);
			}
			JMCIPLKBBGP.PHDIPEHCEDD();
			JMCIPLKBBGP.LCIMJKKIPFI();
		}

		private bool BJIDDINAHEC(NCNLJOAEJGK JCMPGFFGENB, Vector3 OKEJNPGHLKM)
		{
			LNLPANGIKFA lNLPANGIKFA = JKMBILFAAED?.MKHLOGLFHHO((int)JCMPGFFGENB.GPNEDNDNELJ);
			if (lNLPANGIKFA != null && lNLPANGIKFA.IHCHOJFOAAJ > 0 && !lNLPANGIKFA.JLKKIELGBJL)
			{
				KABBBGKDDLF = lNLPANGIKFA;
				PKKGFKOPJAL = null;
				return true;
			}
			KABBBGKDDLF = null;
			if (BFPDEPBEOAK == JDJLJGMOIPA.k_DragModel)
			{
				EKKANOAKCHD();
			}
			return false;
		}

		public new void HJLOFIINCIN(GCGBHHKAGEM INNMNALACOC, Vector3 GPAMMKPMLML)
		{
			if (BFPDEPBEOAK != JDJLJGMOIPA.k_DragCard || MHPEGGDADHP.IHCHOJFOAAJ != INNMNALACOC.IHCHOJFOAAJ || MHPEGGDADHP.FJLPDJOIEAI != INNMNALACOC.FJLPDJOIEAI)
			{
				return;
			}
			IAOPOBJFBLD = HEMMPKMKHDF(GPAMMKPMLML, IAOPOBJFBLD);
			LNLPANGIKFA lNLPANGIKFA = JMCIPLKBBGP.MKHLOGLFHHO((int)IAOPOBJFBLD.GPNEDNDNELJ);
			if (GLIOENECPFO != null && (lNLPANGIKFA == null || GLIOENECPFO.HBHJPAJAFIH != lNLPANGIKFA.HBHJPAJAFIH))
			{
				GLIOENECPFO.FPGEFLMBLHH.FCHGPGONDMM(IMBDBDFDNLH: true);
				GLIOENECPFO = null;
			}
			if (GLIOENECPFO == null && lNLPANGIKFA != null && lNLPANGIKFA.IHCHOJFOAAJ > 0)
			{
				GLIOENECPFO = lNLPANGIKFA;
				if (GLIOENECPFO.FPGEFLMBLHH != null)
				{
					GLIOENECPFO.FPGEFLMBLHH.FCHGPGONDMM(IMBDBDFDNLH: false);
				}
			}
		}

		public new void AIJNCAPLLCJ(NFIPBFEBNPG INNMNALACOC)
		{
			if (BFPDEPBEOAK == JDJLJGMOIPA.k_DragCard && FIKPHGHNHLD.IHCHOJFOAAJ == INNMNALACOC.IHCHOJFOAAJ && FIKPHGHNHLD.FJLPDJOIEAI == INNMNALACOC.FJLPDJOIEAI)
			{
				EKKANOAKCHD();
			}
		}

		public void KOIIOLOBEPH(HCNKHJLGEFJ.BGKLNCJJJPA INNMNALACOC, Vector3 GPAMMKPMLML)
		{
			if (BFPDEPBEOAK != JDJLJGMOIPA.k_DragCard || HIGMJNMHFHM.DMLAAAJAFLL != INNMNALACOC.DMLAAAJAFLL)
			{
				return;
			}
			NCNLJOAEJGK nCNLJOAEJGK = EICDMFAIOCP.EBENBDHIDGB(GPAMMKPMLML.x, GPAMMKPMLML.y);
			if (JMCIPLKBBGP.ABAAMKMKPLE(INNMNALACOC, 1, nCNLJOAEJGK.GPNEDNDNELJ))
			{
				CMKNCJEDPFM(nCNLJOAEJGK.DNDDFBCEICN);
				JMCIPLKBBGP.OOBMAFNFHCM();
				if (JMCIPLKBBGP != null)
				{
					NCNLJOAEJGK nCNLJOAEJGK2 = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE(nCNLJOAEJGK.GPNEDNDNELJ);
					KFPOCHHBBGD.transform.position = nCNLJOAEJGK2.DNDDFBCEICN;
					KFPOCHHBBGD.SetActive(value: true);
					CGBMGEDJEOK.HOJGFFBKCPA(1020006);
					JMCIPLKBBGP.MINOJGHKJKJ = 0;
					JMCIPLKBBGP.IDNLMGHNAPG((int)nCNLJOAEJGK.GPNEDNDNELJ, GJFKGJPNCLK: false, 0, (KIGIFPPMDJM)HIGMJNMHFHM.DMLAAAJAFLL);
				}
			}
			if (JMCIPLKBBGP != null)
			{
				JMCIPLKBBGP.HOCNMPINABH(0, 0uL);
			}
			EKKANOAKCHD();
		}

		private void BACFBOCNJDJ(NCNLJOAEJGK JCMPGFFGENB, Vector3 OKEJNPGHLKM, Vector2 IBJMGFFGNOP, int CKBONDGEPOG)
		{
			if (JMCIPLKBBGP.PENPPFHAHML.HNJIBCAJCLP)
			{
				return;
			}
			PJMCJFAEDFP pJMCJFAEDFP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.HEKPCLACADD(JCMPGFFGENB);
			if (JCMPGFFGENB != null && pJMCJFAEDFP.NDINPIDCIKK(JCMPGFFGENB) && pJMCJFAEDFP.BJLHJLFKMMM(JCMPGFFGENB))
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(101107u, (int)JCMPGFFGENB.GPNEDNDNELJ, JCMPGFFGENB);
				Singleton<MessageSystemEx>.Instance.SendMessage(101152u, JCMPGFFGENB.GPNEDNDNELJ, JCMPGFFGENB);
				Singleton<BACPBJAAMDE>.Instance.INOMJMFDGCF(JCMPGFFGENB);
			}
			if (Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<OEDHFKOHAFO>(LODPNJFOIBN.RoleInfoCtrl, KOOODOBOGBA.OFPKOLFGBEM.BattleUI) != null)
			{
				Singleton<BACPBJAAMDE>.Instance.GALBCODFEAH();
				return;
			}
			GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.OPBKGIGJJMN(JCMPGFFGENB);
			if (JMCIPLKBBGP.FCJNLCAOIJD.TryGetValue((int)JCMPGFFGENB.GPNEDNDNELJ, out var value) || CPODLHCKPID(IBJMGFFGNOP, out value))
			{
				EKKANOAKCHD();
				if (JMCIPLKBBGP.PENPPFHAHML.HEEEHILNFCA != 0)
				{
					CGBMGEDJEOK.HOJGFFBKCPA(1020006);
					JMCIPLKBBGP.JJHIHFOBKEL(value, gEDOJPFMCMG as IMIPKEGHHMP);
				}
				else
				{
					CGBMGEDJEOK.HOJGFFBKCPA(1020006);
					JMCIPLKBBGP.HMMLGNGIBMB(value);
					LNLPANGIKFA lNLPANGIKFA = JMCIPLKBBGP.MKHLOGLFHHO((int)JCMPGFFGENB.GPNEDNDNELJ);
					if (lNLPANGIKFA != null)
					{
						NCNLJOAEJGK nCNLJOAEJGK = pJMCJFAEDFP.EFNOKNLJFLE((uint)lNLPANGIKFA.HBHJPAJAFIH);
						KFPOCHHBBGD.transform.position = nCNLJOAEJGK.DNDDFBCEICN;
						KFPOCHHBBGD.SetActive(value: true);
						CGBMGEDJEOK.HOJGFFBKCPA(1020006);
					}
					JMCIPLKBBGP.IDNLMGHNAPG((int)JCMPGFFGENB.GPNEDNDNELJ, GJFKGJPNCLK: false, 0, (KIGIFPPMDJM)value.MDOEPDEILIN);
				}
				JMCIPLKBBGP.MINOJGHKJKJ = (int)JCMPGFFGENB.GPNEDNDNELJ;
				KFPOCHHBBGD.SetActive(value: false);
				return;
			}
			bool flag = false;
			LNLPANGIKFA lNLPANGIKFA2 = JMCIPLKBBGP.MKHLOGLFHHO((int)JCMPGFFGENB.GPNEDNDNELJ);
			if (lNLPANGIKFA2 != null)
			{
				if (BFPDEPBEOAK == JDJLJGMOIPA.k_ClickCard)
				{
					if (JMCIPLKBBGP != null)
					{
						if (lNLPANGIKFA2.IHCHOJFOAAJ > 0)
						{
							if (!lNLPANGIKFA2.JLKKIELGBJL)
							{
								BFPDEPBEOAK = JDJLJGMOIPA.k_ClickModel;
								PIDJKDPBMFM = lNLPANGIKFA2;
							}
							JMCIPLKBBGP.HOCNMPINABH(lNLPANGIKFA2.IHCHOJFOAAJ, lNLPANGIKFA2.FJLPDJOIEAI);
							if (JMCIPLKBBGP != null)
							{
								NCNLJOAEJGK nCNLJOAEJGK2 = pJMCJFAEDFP.EFNOKNLJFLE((uint)lNLPANGIKFA2.HBHJPAJAFIH);
								KFPOCHHBBGD.transform.position = nCNLJOAEJGK2.DNDDFBCEICN;
								KFPOCHHBBGD.SetActive(value: true);
								CGBMGEDJEOK.HOJGFFBKCPA(1020006);
								JMCIPLKBBGP.IDNLMGHNAPG(lNLPANGIKFA2.HBHJPAJAFIH, GJFKGJPNCLK: false, lNLPANGIKFA2.IHCHOJFOAAJ);
								lNLPANGIKFA2.FPGEFLMBLHH.OCJHPGDFPFE(IMBDBDFDNLH: true);
								return;
							}
						}
						else if (JMCIPLKBBGP != null)
						{
							BFPDEPBEOAK = JDJLJGMOIPA.k_SelectGrid;
							NCNLJOAEJGK nCNLJOAEJGK3 = pJMCJFAEDFP.EFNOKNLJFLE((uint)lNLPANGIKFA2.HBHJPAJAFIH);
							KFPOCHHBBGD.transform.position = nCNLJOAEJGK3.DNDDFBCEICN;
							KFPOCHHBBGD.SetActive(value: true);
							CGBMGEDJEOK.HOJGFFBKCPA(1020006);
							JMCIPLKBBGP.IDNLMGHNAPG(lNLPANGIKFA2.HBHJPAJAFIH, GJFKGJPNCLK: true);
							return;
						}
					}
					else
					{
						JMCIPLKBBGP.KIKGMKNFHEH(GOALKOILOKP.IHCHOJFOAAJ, GOALKOILOKP.GLMHFKJLMDP, 0u, GOALKOILOKP.EGPCDADEGAM, GOALKOILOKP.FJLPDJOIEAI, GOALKOILOKP.BDCDGEHFBAO, lNLPANGIKFA2.HBHJPAJAFIH);
						CMKNCJEDPFM(JCMPGFFGENB.DNDDFBCEICN);
						EKKANOAKCHD();
						JMCIPLKBBGP.CINABJCHLJG();
					}
				}
				else if (BFPDEPBEOAK == JDJLJGMOIPA.k_ClickModel)
				{
					if (lNLPANGIKFA2.JLKKIELGBJL)
					{
						MFDHMLBHGEE();
						return;
					}
					if (JCMPGFFGENB.GPNEDNDNELJ != PIDJKDPBMFM.HBHJPAJAFIH)
					{
						if (JMCIPLKBBGP != null)
						{
							if (lNLPANGIKFA2.IHCHOJFOAAJ > 0)
							{
								BFPDEPBEOAK = JDJLJGMOIPA.k_ClickModel;
								if (PIDJKDPBMFM.FPGEFLMBLHH != null)
								{
									PIDJKDPBMFM.FPGEFLMBLHH.OCJHPGDFPFE(IMBDBDFDNLH: false);
								}
								PIDJKDPBMFM = lNLPANGIKFA2;
								JMCIPLKBBGP.HOCNMPINABH(PIDJKDPBMFM.IHCHOJFOAAJ, PIDJKDPBMFM.FJLPDJOIEAI);
								if (JMCIPLKBBGP != null)
								{
									NCNLJOAEJGK nCNLJOAEJGK4 = pJMCJFAEDFP.EFNOKNLJFLE((uint)lNLPANGIKFA2.HBHJPAJAFIH);
									KFPOCHHBBGD.transform.position = nCNLJOAEJGK4.DNDDFBCEICN;
									KFPOCHHBBGD.SetActive(value: true);
									CGBMGEDJEOK.HOJGFFBKCPA(1020006);
									JMCIPLKBBGP.IDNLMGHNAPG(lNLPANGIKFA2.HBHJPAJAFIH, GJFKGJPNCLK: false, lNLPANGIKFA2.IHCHOJFOAAJ);
									return;
								}
							}
							else if (JMCIPLKBBGP != null)
							{
								if (PIDJKDPBMFM.FPGEFLMBLHH != null)
								{
									PIDJKDPBMFM.FPGEFLMBLHH.OCJHPGDFPFE(IMBDBDFDNLH: false);
								}
								BFPDEPBEOAK = JDJLJGMOIPA.k_SelectGrid;
								NCNLJOAEJGK nCNLJOAEJGK5 = pJMCJFAEDFP.EFNOKNLJFLE((uint)lNLPANGIKFA2.HBHJPAJAFIH);
								KFPOCHHBBGD.transform.position = nCNLJOAEJGK5.DNDDFBCEICN;
								KFPOCHHBBGD.SetActive(value: true);
								CGBMGEDJEOK.HOJGFFBKCPA(1020006);
								JMCIPLKBBGP.IDNLMGHNAPG(lNLPANGIKFA2.HBHJPAJAFIH, GJFKGJPNCLK: true);
								return;
							}
						}
						else
						{
							CMKNCJEDPFM(JCMPGFFGENB.DNDDFBCEICN);
							NCNLJOAEJGK nCNLJOAEJGK6 = pJMCJFAEDFP.EFNOKNLJFLE((uint)PIDJKDPBMFM.HBHJPAJAFIH);
							CMKNCJEDPFM(nCNLJOAEJGK6.DNDDFBCEICN);
							PIDJKDPBMFM.EDMBNADCAFE(lNLPANGIKFA2);
							JMCIPLKBBGP.CINABJCHLJG();
						}
					}
					else
					{
						flag = true;
						JMCIPLKBBGP.HOCNMPINABH(PIDJKDPBMFM.IHCHOJFOAAJ, PIDJKDPBMFM.FJLPDJOIEAI);
						if (JMCIPLKBBGP != null)
						{
							NCNLJOAEJGK nCNLJOAEJGK7 = pJMCJFAEDFP.EFNOKNLJFLE((uint)lNLPANGIKFA2.HBHJPAJAFIH);
							KFPOCHHBBGD.transform.position = nCNLJOAEJGK7.DNDDFBCEICN;
							KFPOCHHBBGD.SetActive(value: true);
							CGBMGEDJEOK.HOJGFFBKCPA(1020006);
							JMCIPLKBBGP.IDNLMGHNAPG(lNLPANGIKFA2.HBHJPAJAFIH, GJFKGJPNCLK: false, lNLPANGIKFA2.IHCHOJFOAAJ);
							return;
						}
					}
					EKKANOAKCHD();
				}
				else if (BFPDEPBEOAK == JDJLJGMOIPA.k_None || BFPDEPBEOAK == JDJLJGMOIPA.k_SelectGrid)
				{
					if (lNLPANGIKFA2.IHCHOJFOAAJ > 0)
					{
						if (!lNLPANGIKFA2.JLKKIELGBJL)
						{
							BFPDEPBEOAK = JDJLJGMOIPA.k_ClickModel;
							PIDJKDPBMFM = lNLPANGIKFA2;
							lNLPANGIKFA2.FPGEFLMBLHH.OCJHPGDFPFE(IMBDBDFDNLH: true);
						}
						flag = true;
						JMCIPLKBBGP.HOCNMPINABH(lNLPANGIKFA2.IHCHOJFOAAJ, lNLPANGIKFA2.FJLPDJOIEAI);
						if (JMCIPLKBBGP != null)
						{
							NCNLJOAEJGK nCNLJOAEJGK8 = pJMCJFAEDFP.EFNOKNLJFLE((uint)lNLPANGIKFA2.HBHJPAJAFIH);
							KFPOCHHBBGD.transform.position = nCNLJOAEJGK8.DNDDFBCEICN;
							KFPOCHHBBGD.SetActive(value: true);
							CGBMGEDJEOK.HOJGFFBKCPA(1020006);
							JMCIPLKBBGP.IDNLMGHNAPG(lNLPANGIKFA2.HBHJPAJAFIH, GJFKGJPNCLK: false, lNLPANGIKFA2.IHCHOJFOAAJ);
							lNLPANGIKFA2.FPGEFLMBLHH.OCJHPGDFPFE(IMBDBDFDNLH: true);
							return;
						}
					}
					else if (JMCIPLKBBGP != null)
					{
						BFPDEPBEOAK = JDJLJGMOIPA.k_SelectGrid;
						NCNLJOAEJGK nCNLJOAEJGK9 = pJMCJFAEDFP.EFNOKNLJFLE((uint)lNLPANGIKFA2.HBHJPAJAFIH);
						KFPOCHHBBGD.transform.position = nCNLJOAEJGK9.DNDDFBCEICN;
						KFPOCHHBBGD.SetActive(value: true);
						CGBMGEDJEOK.HOJGFFBKCPA(1020006);
						JMCIPLKBBGP.IDNLMGHNAPG(lNLPANGIKFA2.HBHJPAJAFIH, GJFKGJPNCLK: true);
						return;
					}
				}
				else
				{
					EKKANOAKCHD();
				}
				JMCIPLKBBGP.OOBMAFNFHCM();
			}
			else
			{
				if (BFPDEPBEOAK == JDJLJGMOIPA.k_ClickModel)
				{
					if (JMCIPLKBBGP != null)
					{
						flag = true;
						JMCIPLKBBGP.HOCNMPINABH(0, 0uL);
						KFPOCHHBBGD.SetActive(value: false);
						if (PIDJKDPBMFM != null && PIDJKDPBMFM.FPGEFLMBLHH != null)
						{
							PIDJKDPBMFM.FPGEFLMBLHH.OCJHPGDFPFE(IMBDBDFDNLH: false);
						}
						JMCIPLKBBGP.PHDIPEHCEDD();
						JMCIPLKBBGP.LCIMJKKIPFI();
					}
				}
				else if (JMCIPLKBBGP != null)
				{
					flag = true;
					JMCIPLKBBGP.HOCNMPINABH(0, 0uL);
					KFPOCHHBBGD.SetActive(value: false);
					if (PIDJKDPBMFM != null && PIDJKDPBMFM.FPGEFLMBLHH != null)
					{
						PIDJKDPBMFM.FPGEFLMBLHH.OCJHPGDFPFE(IMBDBDFDNLH: false);
					}
					CGBMGEDJEOK.HOJGFFBKCPA(LKPKEOCIFAI.MIMNIEJBLCO.GBDCDPELMLB);
					JMCIPLKBBGP.PHDIPEHCEDD();
					JMCIPLKBBGP.LCIMJKKIPFI();
				}
				_ = JMCIPLKBBGP.PENPPFHAHML.KBEGIMBKPDA;
				JMCIPLKBBGP.DGAFFKNNKAC.OOBMAFNFHCM(NGGAGLCLPCC: true);
			}
			if (!flag)
			{
				JMCIPLKBBGP.HMMLGNGIBMB(null);
			}
		}

		public new void HINDCLPAEJI(ulong FJLPDJOIEAI, int GLMHFKJLMDP)
		{
			if (JMCIPLKBBGP.FNCKFIOCGON(GLMHFKJLMDP, out var DCAPJGFNDFA))
			{
				MonoSingleton<EmbattleCameraController>.IMEHFOJFKKB.EDGPPNINPBK((uint)DCAPJGFNDFA.HBHJPAJAFIH);
				EKKANOAKCHD();
				BFPDEPBEOAK = JDJLJGMOIPA.k_ClickModel;
				PIDJKDPBMFM = DCAPJGFNDFA;
				JMCIPLKBBGP.HOCNMPINABH(GLMHFKJLMDP, FJLPDJOIEAI);
			}
		}
	}

	[CompilerGenerated]
	private sealed class ONEDPIJAJIF
	{
		public int gridId;

		internal bool IBECLFFODFK(LNLPANGIKFA point)
		{
			return point.HBHJPAJAFIH == gridId;
		}

		public ONEDPIJAJIF()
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
	private sealed class DGNGDHJNNEA
	{
		public uint gunId;

		public DGNGDHJNNEA()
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

		internal bool CFBELIMFAKH(LNLPANGIKFA point)
		{
			return point.IHCHOJFOAAJ == gunId;
		}
	}

	[CompilerGenerated]
	private sealed class JHDIIOJIFKP
	{
		public int gridId;

		internal bool MEJJBMCCOGN(LNLPANGIKFA point)
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xFD*/;
		}

		internal bool OILBINHDNIM(LNLPANGIKFA point)
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xFD*/;
		}

		public JHDIIOJIFKP()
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
	private sealed class CEEEKLOKKKD
	{
		public int gridId;

		internal bool OOBKPKNNNCE(LNLPANGIKFA point)
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xFD*/;
		}

		internal bool MFEHBFFJAMP(LNLPANGIKFA point)
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xFD*/;
		}

		public CEEEKLOKKKD()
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
	private sealed class OKDMOEPNGNG
	{
		public bool includeDefaultGird;

		internal bool ODOIBELBANE(LNLPANGIKFA point)
		{
			if (point.IHCHOJFOAAJ > 0 && !point.OJHDNPCFBLE)
			{
				if (!includeDefaultGird)
				{
					return !point.PMHIKONEIMB;
				}
				return true;
			}
			return false;
		}

		public OKDMOEPNGNG()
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
	private sealed class AMDLNAFIKLD
	{
		public BAIDMOMKNHK data;

		public KCNALCBOMGF _003C_003E4__this;

		public AMDLNAFIKLD()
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

		internal void GIALHEODBEP(object o)
		{
			if (data.ANGKMHICAMF().get_Item(0) == _003C_003E4__this.JPAPDACHEFJ.IHCHOJFOAAJ)
			{
				PDOCNHDPILG.LKIEPGNONHF(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(120076L).NHIJNFCHPLL));
			}
			else
			{
				PDOCNHDPILG.LKIEPGNONHF(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(120077L).NHIJNFCHPLL));
			}
		}
	}

	[CompilerGenerated]
	private sealed class LMKECELPLEP : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public KCNALCBOMGF _003C_003E4__this;

		private int _003Ci_003E5__2;

		unsafe object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = *(IntPtr*)(nint)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Read out of bounds.*/;
			}
		}

		unsafe object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = *(IntPtr*)(nint)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Read out of bounds.*/;
			}
		}

		[DebuggerHidden]
		public LMKECELPLEP(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			KCNALCBOMGF kCNALCBOMGF = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				kCNALCBOMGF.AJFFIPEEMKH.IIHMKDNGOAA.gameObject.SetActive(value: false);
				_003Ci_003E5__2 = 0;
				break;
			case 1:
				_003C_003E1__state = -1;
				_003Ci_003E5__2++;
				break;
			}
			if (_003Ci_003E5__2 < 20)
			{
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			if (!Singleton<POIKMNKBCAF>.Instance.BHHFPHLABHD(PAOIJNAMCPC.SlgPrefight, kCNALCBOMGF.PENPPFHAHML.PLIAKPIMEOB.BJHIGAPDGBP))
			{
				kCNALCBOMGF.AJFFIPEEMKH.IIHMKDNGOAA.gameObject.SetActive(value: true);
			}
			kCNALCBOMGF.OLJNAFAGEDC();
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[CompilerGenerated]
	private sealed class OFPEAACGMPK
	{
		public KeyValuePair<int, LuaBindingNew> kv;

		public KCNALCBOMGF _003C_003E4__this;

		public OFPEAACGMPK()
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
	private sealed class PEPKPFECFDH
	{
		public GFButton tab;

		public OFPEAACGMPK CS_0024_003C_003E8__locals1;

		public PEPKPFECFDH()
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

		internal void DENDFPMKPCC()
		{
			CS_0024_003C_003E8__locals1._003C_003E4__this.AGOBNHMKEHJ(CS_0024_003C_003E8__locals1.kv.Key, tab);
		}
	}

	[CompilerGenerated]
	private sealed class JHBFKKBJOLJ
	{
		public KeyValuePair<uint, LuaBindingNew> kv;

		public KCNALCBOMGF _003C_003E4__this;

		public JHBFKKBJOLJ()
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
	private sealed class CECHMOLJAJG
	{
		public GFButton tab;

		public JHBFKKBJOLJ CS_0024_003C_003E8__locals2;

		internal void IAJNPLPBJMP()
		{
			CS_0024_003C_003E8__locals2._003C_003E4__this.FKHMBBBNLLG((int)CS_0024_003C_003E8__locals2.kv.Key, tab);
		}

		public CECHMOLJAJG()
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
	private sealed class ODEJBJFDIPG
	{
		public KeyValuePair<uint, LuaBindingNew> kv;

		public KCNALCBOMGF _003C_003E4__this;

		public ODEJBJFDIPG()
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
	private sealed class JEOLHLKIOPP
	{
		public GFButton tab;

		public ODEJBJFDIPG CS_0024_003C_003E8__locals1;

		internal void ANECCEGPPEA()
		{
			CS_0024_003C_003E8__locals1._003C_003E4__this.AKHDFCKBHCE((int)CS_0024_003C_003E8__locals1.kv.Key, tab);
		}

		public JEOLHLKIOPP()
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
	private sealed class FHJODBDOLPD
	{
		public int index;

		public GameObject chrEquipSuitDropdownItem;

		public KCNALCBOMGF _003C_003E4__this;

		public FHJODBDOLPD()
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

		internal void KLBNHBHLNLP()
		{
			_003C_003E4__this.BBEGHJDADEJ(index, chrEquipSuitDropdownItem.transform);
		}
	}

	[CompilerGenerated]
	private sealed class PPPDNFFGEKK
	{
		public int index;

		public GameObject chrEquipSuitDropdownItem;

		public KCNALCBOMGF _003C_003E4__this;

		public PPPDNFFGEKK()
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

		internal void FDKJGAOIONJ()
		{
			_003C_003E4__this.KADJGPELNFE(index, chrEquipSuitDropdownItem.transform);
		}
	}

	[CompilerGenerated]
	private sealed class FFCAFAFJPAF
	{
		public int index;

		public KCNALCBOMGF _003C_003E4__this;

		public FFCAFAFJPAF()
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

		internal void BGIPGEAPGCO()
		{
			_003C_003E4__this.PNEKPJCKMJH(index);
		}
	}

	[CompilerGenerated]
	private sealed class GEMLEDHFNEA
	{
		public KCNALCBOMGF _003C_003E4__this;

		public int ret;

		internal void JCGNDJIBALK(int assitRet)
		{
			_003C_003E4__this.GBOJBCHOGJN();
			_003C_003E4__this.HBBFKBBJBMK(ret);
		}

		public GEMLEDHFNEA()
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
	private sealed class GJHGDBHPFGN
	{
		public List<ANCLIGKIAOM> lastLineupData;

		public GJHGDBHPFGN()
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
	private sealed class EGHLBKLCKJP
	{
		public int assitIndex;

		public GJHGDBHPFGN CS_0024_003C_003E8__locals1;

		internal bool JKHGFKEGLMA(ANCLIGKIAOM n)
		{
			return CS_0024_003C_003E8__locals1.lastLineupData.IndexOf(n) < assitIndex;
		}

		public EGHLBKLCKJP()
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
	private sealed class HFHGFHIDLFB
	{
		public NAFDJLFBKBI defaultGunInfo;

		internal bool HENACCADKEG(LNLPANGIKFA point)
		{
			return point.HBHJPAJAFIH == defaultGunInfo.ADGAEJOCILH;
		}

		public HFHGFHIDLFB()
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
	private sealed class NJPFILPPAIE
	{
		public KCNALCBOMGF _003C_003E4__this;

		public HNOIJIAPLAD stageData;

		public NJPFILPPAIE()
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

		internal void PJCGCNEOMCM(object o)
		{
			if (_003C_003E4__this.AJFFIPEEMKH.LFGBCHKLDHE != null && _003C_003E4__this.AJFFIPEEMKH.LFGBCHKLDHE.gameObject != null)
			{
				_003C_003E4__this.LNCHIOOMOIC.FPNPPHIPMGF(JMIBAFKJDJF: false);
			}
			_003C_003E4__this.PENPPFHAHML.JFENADMJAHN.FMINIDIOMMM(stageData, stageData.OPHCNFHPCBI.OMCIMOPLPBL, stageData.OPHCNFHPCBI.FHAKNGFCEGG, _003C_003E4__this.LAGDAEOMCEN);
		}
	}

	[CompilerGenerated]
	private sealed class IBPJAEMDMLG
	{
		public GCGBHHKAGEM gun;

		internal bool BHMCMJHALAD(LNLPANGIKFA point)
		{
			return point.GLMHFKJLMDP == gun.DJMLEGOINFB;
		}

		public IBPJAEMDMLG()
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
	private sealed class NKJFLEHLJIB
	{
		public LNLPANGIKFA birthGridPoint;

		public NKJFLEHLJIB()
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

		internal bool PIONMKOGCBM(LNLPANGIKFA point)
		{
			return point.HBHJPAJAFIH == birthGridPoint.HBHJPAJAFIH;
		}
	}

	[CompilerGenerated]
	private sealed class HFAOIIAGEOJ
	{
		public KCNALCBOMGF _003C_003E4__this;

		public DKNLBJLDEBP remouldCore;

		public HFAOIIAGEOJ()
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

		internal void JIOJLAIKFNC()
		{
			if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is OFFJEHPJNCP oFFJEHPJNCP && _003C_003E4__this.GAMLIJFMAOO != null)
			{
				oFFJEHPJNCP.IDPALMDJFBC(NMBFAHLNFFF: true);
			}
			_003C_003E4__this.GAMLIJFMAOO?.HKAHLGJKLJF();
			_003C_003E4__this.GAMLIJFMAOO?.ONGDFAJJECC(remouldCore.NLCEOGLCJCH, remouldCore.FMKFMEAFALO);
		}
	}

	[CompilerGenerated]
	private sealed class GGPHJACDIBI
	{
		public uint sequenceId;

		public GGPHJACDIBI()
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

		internal bool DKDABECFGPK(LNLPANGIKFA point)
		{
			return point.GLMHFKJLMDP == sequenceId;
		}
	}

	[CompilerGenerated]
	private sealed class GPCICNKGOPK
	{
		public KCNALCBOMGF _003C_003E4__this;

		public int index;

		internal void GLMHENIIMJG()
		{
			_003C_003E4__this.LPNDGMOMJJE(index + 1);
		}

		public GPCICNKGOPK()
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

	protected List<LNLPANGIKFA> EMKKLELDHFK = new List<LNLPANGIKFA>(4);

	protected List<LNLPANGIKFA> HEKJBCKJJDH = new List<LNLPANGIKFA>(4);

	protected List<LNLPANGIKFA> PADIJJLGCGB = new List<LNLPANGIKFA>(4);

	protected List<LNLPANGIKFA> FDDIOPOIOBJ = new List<LNLPANGIKFA>(4);

	private List<PHKICOOEBGF> JEABFLKNFOD = new List<PHKICOOEBGF>();

	private List<BJKCBLHBPGJ> JEBHANKFMIM = new List<BJKCBLHBPGJ>();

	private DHLNMDHPKLN DEMMANMPFEL;

	public GameObject NHNEGIJAJOE;

	private OLKIGPFEBCL DHPBMHLIOLA;

	private List<GameObject> AJDEAOJGHBK = new List<GameObject>();

	private HNOIJIAPLAD LKMLFKCBOPF;

	private OJKLJBHFLLF IMBAOKAEAEB;

	private Dictionary<uint, GameObject> LPIDKIAPINB = new Dictionary<uint, GameObject>();

	private LOPEEHPJPPK COOPKPFJKEE;

	private HIPCNHAJGAI LNCHIOOMOIC;

	public Transform GAPAIJBGOLH;

	public Transform JFLFGHLKDAO;

	public Transform LDJCPEKIJFB;

	private int IFIPAOAOFFD = -1;

	private KMPMBPGNKBN LBPMHODEKFN;

	[CompilerGenerated]
	private global::KNKMJFCBJNF<KCNALCBOMGF> ECBIBMOGLFD__BackingField;

	private Text BDINMGKOCFC;

	private List<GameObject> LMIEHIJAOEM = new List<GameObject>();

	private List<GameObject> MJHPECKHFAB = new List<GameObject>();

	private List<GameObject> KOCBACDOBDD = new List<GameObject>();

	private UIBlockHepler FCFMIALNAJC;

	private GameObject OJOCEPEKBLO;

	private GameObject FEIGDFLELOL;

	public uint FJAAPGPEEHJ;

	public int MINOJGHKJKJ;

	public uint MHCLAGIDEDM;

	private AJKNCHEJGEA FCAACPEEILD;

	public static List<PMLJBCEJODO> LFEAFDNBNLA = new List<PMLJBCEJODO>();

	private ELFHGMIKNKC GJIAFKHJFOK;

	private List<Transform> MBBPFKBDPLP = new List<Transform>();

	private bool PEHBNNDJCCI;

	private Vector3 BFMMHFEACBG;

	private float EAEOCKOMKAO;

	private Camera IDIFDAKBCOE;

	private Dictionary<uint, PLHPEFFEPIB> EGAEMBIOCOK;

	private List<PLHPEFFEPIB> NKJPMHMAPAL;

	private Vector2 CELEACFAEIH;

	public int ADFJIOPPCGK = 20;

	protected UIEmBattlePositionHelper AFIFFIHBMCI;

	public bool ILFBBAJCBCH;

	public bool BKFLHILHEKP;

	private uint OFJNJLGNAPD = 1000u;

	private List<PLHPEFFEPIB> IJFGAOLEKEH = new List<PLHPEFFEPIB>(40);

	private uint AOHIFOGPPID = 10000u;

	private DPIGNLIHNPN MDPLDGEEJGJ;

	public HIDInputBindPage AEAKHGIFPJJ;

	private IEHOIOBKIHB PPKLJGLDOHA;

	private StringBuilder HFIHHHABJNI = new StringBuilder();

	private GKHFEFCCHHP GAMLIJFMAOO;

	private List<LNLPANGIKFA> BBMMHHGAKML = new List<LNLPANGIKFA>();

	private AJKNCHEJGEA JFEAHELKNEP;

	private bool IJFLDNECOFK;

	private const string CIBHOLFALEL = "SecondaryFront_UI_FadeIn";

	private const string FAKLEGMLMKI = "SecondaryFront_UI_FadeOut";

	private uint PDMGHJDLOIH;

	protected List<uint> JKAFAFAGDFJ = new List<uint>(4);

	protected List<uint> JFAMPNGNJIL = new List<uint>(4);

	protected List<uint> LKHIDKIFKMH = new List<uint>(4);

	protected List<uint> EGHPIEGOMKM = new List<uint>(4);

	protected List<uint> IIFDHNMOEKH = new List<uint>(4);

	protected List<uint> LMPLANFFKPK = new List<uint>(4);

	private FKMKHDIHJMA EPPKOONGBKM;

	public MLIFOHBGKOG MLIFOHBGKOG;

	private MLIFOHBGKOG.IICBMNDCJOB PMJFLCCCJDP;

	public KOCJPKBPBKN KOCJPKBPBKN;

	public BJPOMMIICHJ PENPPFHAHML;

	protected JDHOAPGMDKK AJFFIPEEMKH;

	protected LICHDKEDBBM DGAFFKNNKAC;

	protected DIBGEDDONGB FCFOFBFAFKK;

	public PCOFMNHPPAN MPCFEAHNHGK;

	protected GECMKPDIOKH JNIFOMPDPED;

	protected CHDBNPEIKAC GCIIHOAGMHH;

	protected LMMJAAALBLA HCLGHIJEOGA;

	protected bool DHMEMNBCLEC = true;

	protected int DEBHCMFFEKL;

	public DMMKAGLKBOI FCOAIIHFEFJ;

	protected int MPJDPPEGLBK;

	public bool GJBONLIIEKK = true;

	protected Dictionary<int, HCNKHJLGEFJ> FCJNLCAOIJD = new Dictionary<int, HCNKHJLGEFJ>();

	protected Dictionary<Collider, HCNKHJLGEFJ> PCBOCHMCEMI = new Dictionary<Collider, HCNKHJLGEFJ>();

	protected List<HCNKHJLGEFJ> JNPFOBLDLGF = new List<HCNKHJLGEFJ>();

	protected Queue<ACABMPJGECD> EFAOOAJHONF = new Queue<ACABMPJGECD>();

	protected HCNKHJLGEFJ HNJOMOOJMFK;

	protected GCGBHHKAGEM KGADIKBCIMD;

	protected NFIPBFEBNPG DLEKDEEIJFM;

	protected SceneScanLine CMAHMPFNBIM;

	protected int AAEPMOIKLNJ;

	protected int GNIDGHEOKKJ;

	protected GameObject FDCGNCKCKBD;

	protected BAOMMGKLFOI CMHFEODMGJP;

	protected HNOIJIAPLAD JPAPDACHEFJ;

	protected bool OJNOAAGBNML;

	protected bool MAOLPLGPNOO;

	protected bool BNLAPEAJKGB;

	protected LBDBDECIKBL JMHEEDOFAEM;

	protected bool NBLMIOMOIHF;

	protected static int KOHGIJDNPJI = 0;

	protected static int DCMHPJIHOIE = 0;

	private LIKFGFEKDMF ACNCIFKAEED;

	private List<long> BFIGFLGGDOP = new List<long>();

	private AJKNCHEJGEA JLEOODMLHHM;

	public bool GGEPPGBMKLC;

	private uint EOKJKIBGLGN;

	private float FBOCLCADGAE;

	private uint GHNIFNOJJHB;

	private float NHILNNOFDMP;

	private bool CNHLNGMLPDB;

	private int KIGLDEJKAEC;

	public static bool NNGNGAOJGCB = false;

	protected static Dictionary<string, Sprite> JMOLACICGMH = new Dictionary<string, Sprite>();

	protected static Dictionary<string, Sprite> POBGKAAFLPH = new Dictionary<string, Sprite>();

	protected static Dictionary<string, GameObject> LNAIAFCHFIA = new Dictionary<string, GameObject>();

	protected List<PHKICOOEBGF> NIBHHJICDIO;

	protected List<PHKICOOEBGF> ENCNOEENGEE;

	protected List<BJKCBLHBPGJ> IIMCINGNHJA;

	protected List<BJKCBLHBPGJ> JAOEFIAAOBE;

	private LinePathCtrl DKPEKINMMKB;

	public NCNLJOAEJGK GDLGDLNPJIL;

	public NCNLJOAEJGK EEBCMLHBDEE;

	public unsafe List<LNLPANGIKFA> NCLGCMHLNNA
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(float*)(nint)/*Error near IL_0007: Stack underflow*/;
			/*Error near IL_0007: Unknown opcode: 0xBE*/;
		}
	}

	public global::KNKMJFCBJNF<KCNALCBOMGF> LBFFHOGOJFC
	{
		[CompilerGenerated]
		get
		{
			return ECBIBMOGLFD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ECBIBMOGLFD__BackingField = value;
		}
	}

	public HIDInputBindMainPage OMEGLGGIHJC => AJFFIPEEMKH.OMEGLGGIHJC;

	public HIDInputBindPage CBBCAPMBEEG => AJFFIPEEMKH.CBBCAPMBEEG;

	private BAOMMGKLFOI ELJAAJIPCKH
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			return (BAOMMGKLFOI)/*Error near IL_0003: Stack underflow*/;
		}
	}

	private unsafe bool GMNFJHNMEEA
	{
		get
		{
			//IL_0002: Invalid comparison between I4 and Unknown
			//IL_000c: Invalid comparison between Unknown and I4
			if (6 > (int)/*Error near IL_0001: ldarg 3 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0009: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000b: Stack underflow*/ >= /*Error near IL_000b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000e: Stack underflow*/ > *(int*)(nint)/*Error near IL_000c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0010: Stack underflow*/ <= /*Error near IL_0010: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(float*)(nint)/*Error near IL_0011: Stack underflow*/;
			/*Error near IL_0011: Unknown opcode: 0xA6*/;
		}
	}

	private bool CJNOPPHIDLM
	{
		get
		{
			if (PENPPFHAHML.KBEGIMBKPDA)
			{
				HNOIJIAPLAD pLIAKPIMEOB = PENPPFHAHML.PLIAKPIMEOB;
				if (pLIAKPIMEOB == null)
				{
					return false;
				}
				return pLIAKPIMEOB.NLCEOGLCJCH == 35;
			}
			return false;
		}
	}

	protected uint NLMFHHGAOLJ
	{
		get
		{
			if (Singleton<GNFEOOODKEA>.Instance.PLMNOHIAGJH == null || !Singleton<GNFEOOODKEA>.Instance.PLMNOHIAGJH.HLAOFJDPCIE())
			{
				return 0u;
			}
			return PDMGHJDLOIH;
		}
		set
		{
			PDMGHJDLOIH = value;
		}
	}

	public List<uint> BFPLGMNJOLL
	{
		get
		{
			if (!PENPPFHAHML.KBEGIMBKPDA)
			{
				return JKAFAFAGDFJ;
			}
			if (MPJDPPEGLBK == 0)
			{
				return JKAFAFAGDFJ;
			}
			return JFAMPNGNJIL;
		}
	}

	public virtual JDHOAPGMDKK MFAEDABLJDB => AJFFIPEEMKH;

	public virtual HABCBCNJMKH NMIAKKDMMJK => FCFOFBFAFKK;

	public CNHLOBBMOPE EEMGEDBGIIK => KOLLBCBJPCF;

	public void IOPDGFFJGAK()
	{
		ALLKJPIMAAK();
	}

	protected void IFKBMAPDEBG()
	{
		MFAEDABLJDB.GDCCHEKGLEF.gameObject.SetActive(value: false);
		if (JPAPDACHEFJ.HOODCNOPKON != 0 && JPAPDACHEFJ.OFPNIJOJJPE != 0)
		{
			MFAEDABLJDB.GDCCHEKGLEF.gameObject.SetActive(value: true);
			MFAEDABLJDB.PPCGMKDHGHP.text = JPAPDACHEFJ.OFPNIJOJJPE.ToString();
		}
		MFAEDABLJDB.NLJOMJDKHFJ.gameObject.SetActive(value: false);
		uint num = PENPPFHAHML.PLIAKPIMEOB.FABGJIGAPIE;
		if (num != 0 && JPAPDACHEFJ.HOODCNOPKON != 0)
		{
			MFAEDABLJDB.NLJOMJDKHFJ.gameObject.SetActive(value: true);
			MFAEDABLJDB.GLKDFFKGHJH.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(3019), Mathf.FloorToInt(num / 60), Mathf.FloorToInt(num % 60));
		}
	}

	[CompilerGenerated]
	private void FOIJOOLHMGN(int FBALCCPOKGO)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	private void NCANIHPFKDN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		HFAOIIAGEOJ CS_0024_003C_003E8__locals9 = new HFAOIIAGEOJ();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		bool flag = (bool)DKMPBDOFJNA.PGLIFEADPLM;
		CS_0024_003C_003E8__locals9.remouldCore = (DKNLBJLDEBP)DKMPBDOFJNA.NGKDJOAJPGD;
		AHCOBICMMHO(!flag);
		if (flag)
		{
			foreach (LNLPANGIKFA item in NCLGCMHLNNA)
			{
				if (item.FPGEFLMBLHH != null)
				{
					item.FPGEFLMBLHH.JIAPGONCIHI(ECACABAAFDJ: false);
				}
			}
			if (CS_0024_003C_003E8__locals9.remouldCore == null)
			{
				return;
			}
			ONFKIOKKDMI(() =>
			{
				if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is OFFJEHPJNCP oFFJEHPJNCP2 && CS_0024_003C_003E8__locals9._003C_003E4__this.GAMLIJFMAOO != null)
				{
					oFFJEHPJNCP2.IDPALMDJFBC(NMBFAHLNFFF: true);
				}
				CS_0024_003C_003E8__locals9._003C_003E4__this.GAMLIJFMAOO?.HKAHLGJKLJF();
				CS_0024_003C_003E8__locals9._003C_003E4__this.GAMLIJFMAOO?.ONGDFAJJECC(CS_0024_003C_003E8__locals9.remouldCore.NLCEOGLCJCH, CS_0024_003C_003E8__locals9.remouldCore.FMKFMEAFALO);
			});
			return;
		}
		foreach (LNLPANGIKFA item2 in NCLGCMHLNNA)
		{
			if (item2.FPGEFLMBLHH != null)
			{
				item2.FPGEFLMBLHH.JIAPGONCIHI(ECACABAAFDJ: true);
			}
		}
		if (CS_0024_003C_003E8__locals9.remouldCore != null && GAMLIJFMAOO != null && GAMLIJFMAOO.EJDNGDNKGOK())
		{
			GAMLIJFMAOO.MHHAIEKFFEC(NMBFAHLNFFF: false);
			if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is OFFJEHPJNCP oFFJEHPJNCP)
			{
				oFFJEHPJNCP.IDPALMDJFBC(NMBFAHLNFFF: false);
			}
			GAMLIJFMAOO.JPJHAGAMBLF();
			GAMLIJFMAOO?.AKPGFBCHOBE();
		}
	}

	public void GNDPABJFCDK()
	{
		if ((!PENPPFHAHML.PLIAKPIMEOB.MCDPOOHIEMG() || (!PENPPFHAHML.JFENADMJAHN.KCNMODIOBNO && !PENPPFHAHML.KBEGIMBKPDA)) && !Singleton<MEGKMIJCAOP>.Instance.FFEOLGCCCBI(PIMBOIHDNAI.BattleListAuto, PENPPFHAHML.PLIAKPIMEOB, GIFLJFLLLJF: true))
		{
			return;
		}
		List<NCFCOIONJIO> list = new List<NCFCOIONJIO>();
		for (int i = 0; i < BFPLGMNJOLL.Count; i++)
		{
			uint num = BFPLGMNJOLL.get_Item(i);
			if (num == 0)
			{
				continue;
			}
			foreach (LNLPANGIKFA item2 in NCLGCMHLNNA)
			{
				if (item2.GLMHFKJLMDP != num)
				{
					continue;
				}
				GCGBHHKAGEM DCAPJGFNDFA3;
				if (item2.AJGPHHBGGBK)
				{
					GCGBHHKAGEM DCAPJGFNDFA2;
					if (HCLGHIJEOGA.MKGFFKFFPMO(item2.IHCHOJFOAAJ, item2.FJLPDJOIEAI, item2.MICMLONKFJF, item2.IGCNNBMKLBP, out var DCAPJGFNDFA))
					{
						list.Add(NCFCOIONJIO.GHMPEKMPECH(DCAPJGFNDFA));
					}
					else if (DGAFFKNNKAC.MKGFFKFFPMO(item2.IHCHOJFOAAJ, item2.FJLPDJOIEAI, out DCAPJGFNDFA2))
					{
						list.Add(NCFCOIONJIO.GHMPEKMPECH(DCAPJGFNDFA2));
					}
				}
				else if (DGAFFKNNKAC.MKGFFKFFPMO(item2.IHCHOJFOAAJ, item2.FJLPDJOIEAI, out DCAPJGFNDFA3))
				{
					list.Add(NCFCOIONJIO.GHMPEKMPECH(DCAPJGFNDFA3));
				}
			}
		}
		if (Singleton<GNFEOOODKEA>.Instance.PLMNOHIAGJH != null && NLMFHHGAOLJ != 0)
		{
			if (NLMFHHGAOLJ > list.Count + 1)
			{
				UnityEngine.Debug.LogError("支援顺序错误" + NLMFHHGAOLJ);
			}
			else
			{
				NCFCOIONJIO item = NCFCOIONJIO.GHMPEKMPECH(Singleton<GNFEOOODKEA>.Instance.PLMNOHIAGJH.FNIIHBAGMKJ.OABOLLJOILE[0].HMLOCELPAKD);
				list.Insert((int)(NLMFHHGAOLJ - 1), item);
			}
		}
		int num2 = DEBHCMFFEKL;
		if (Singleton<GNFEOOODKEA>.Instance.PLMNOHIAGJH != null)
		{
			num2++;
		}
		KHGMBJADFOE.KDMLDNILJPO lCHDHKPOFMB = KHGMBJADFOE.KDMLDNILJPO.GEDKHLAGLBO(num2, list);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(46, lCHDHKPOFMB, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
	}

	public void ELPMAHFIAJD()
	{
		DLHAOHNLNBL dLHAOHNLNBL = new DLHAOHNLNBL();
		dLHAOHNLNBL.GICFPAGICGE = (int)Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.BJHIGAPDGBP;
		HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(dLHAOHNLNBL.GICFPAGICGE);
		int num = 0;
		if (dataById != null && dataById.AELHPPBOCHM != 0)
		{
			num = (int)dataById.AELHPPBOCHM;
		}
		OIEOAAKHNDM oIEOAAKHNDM = new OIEOAAKHNDM();
		if (num > 0 && Singleton<EAEEOLAIHFF>.Instance.DMKJADKIIBF(OLPOAGEFGMA.All).IndexOf((uint)num) != -1)
		{
			oIEOAAKHNDM.NIGNAOPNOIE = (uint)num;
		}
		else
		{
			oIEOAAKHNDM.AIMDLNCHBHC = OLPOAGEFGMA.Fight;
		}
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIGuidePPTDialog, oIEOAAKHNDM, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
	}

	private void GDDHNPCILLL()
	{
		AJFFIPEEMKH.OKFLJFIDGIM.SetTrigger(UIFadeOutHelper.FadeOut);
		LNCHIOOMOIC?.BNMIMODLHDJ();
		AJFFIPEEMKH.OKFLJFIDGIM.Play(UIFadeOutHelper.FadeOut, 1, 0f);
		PEHBNNDJCCI = true;
	}

	[CompilerGenerated]
	internal static bool GBEKMMPGACI(long KLJHMGFHEJD, long BPOJGNFLAEK)
	{
		CPHNCFHNNKN dataById = LKPKEOCIFAI.NAJFNCOPGAA.GetDataById(KLJHMGFHEJD, ignoreEmpty: true);
		if (dataById != null && dataById.BGLHGHHPAHL.Length != 0)
		{
			for (int i = 0; i < dataById.BGLHGHHPAHL.Length; i++)
			{
				if (dataById.BGLHGHHPAHL[i] == BPOJGNFLAEK)
				{
					return true;
				}
			}
		}
		return false;
	}

	private void LLNGOHPKOHI(DGHGNGIONNK AAJCDGODJCO, LNLPANGIKFA LEGKNOLIBMP, int GLMHFKJLMDP, ulong FJLPDJOIEAI = 0uL, uint ELGENKOHANO = 0u, IGCNNBMKLBP ONOEEAHGIKL = default(IGCNNBMKLBP))
	{
		int num = GLMHFKJLMDP;
		uint num2 = 0u;
		switch (AAJCDGODJCO)
		{
		case DGHGNGIONNK.OnlyPreset:
		{
			HAGAKAADOFL dataById2 = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(num);
			if (dataById2 == null)
			{
				UnityEngine.Debug.LogError($"   预设GunList 找不到   {num}  ");
				return;
			}
			num2 = dataById2.GEHDGIPELJC;
			HGMCBKNLAEM eGPCDADEGAM2 = new HGMCBKNLAEM(dataById2.FBCJAAKEGHB, dataById2.PHBCGJMFMLO);
			LEGKNOLIBMP.EGPCDADEGAM = eGPCDADEGAM2;
			break;
		}
		case DGHGNGIONNK.Rogue:
		{
			uint HIHOPLBLHGM = 0u;
			foreach (FBGCLIOMHED item in IHNMOEOLPGL.NBALAEIFIEO().CBACMAKAJEF())
			{
				uint num3 = item.OMPKIALFHKL;
				if (num3 == num)
				{
					num2 = item.FFILLFGDAOE;
					if (!IHNMOEOLPGL.NBALAEIFIEO().GDFMBHJDOPB(num3, num2, out HIHOPLBLHGM))
					{
						UnityEngine.Debug.LogErrorFormat("not find preset, gunId:{0}, grade:{1}", num, num2);
						return;
					}
					num = (int)HIHOPLBLHGM;
				}
			}
			HAGAKAADOFL dataById = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(num);
			if (dataById == null)
			{
				UnityEngine.Debug.LogError($"   预设GunList 找不到   {num}  ");
				return;
			}
			HGMCBKNLAEM eGPCDADEGAM = new HGMCBKNLAEM(dataById.FBCJAAKEGHB, dataById.PHBCGJMFMLO);
			LEGKNOLIBMP.EGPCDADEGAM = eGPCDADEGAM;
			LEGKNOLIBMP.EHOCPACNPBN = -1;
			break;
		}
		default:
		{
			if (!DGAFFKNNKAC.MKGFFKFFPMO(num, FJLPDJOIEAI, out var DCAPJGFNDFA) && ((FJLPDJOIEAI == 0L && ONOEEAHGIKL.FBHCKJCJMCL != FBHCKJCJMCL.Preset) || !HCLGHIJEOGA.MKGFFKFFPMO(num, FJLPDJOIEAI, ELGENKOHANO, ONOEEAHGIKL, out DCAPJGFNDFA)))
			{
				UnityEngine.Debug.LogError($"  GunList 找不到   {num}  ");
				return;
			}
			num2 = DCAPJGFNDFA.GEHDGIPELJC;
			LEGKNOLIBMP.EGPCDADEGAM = DCAPJGFNDFA.EGPCDADEGAM;
			LEGKNOLIBMP.EHOCPACNPBN = DCAPJGFNDFA.COMJEEKEAMM;
			break;
		}
		}
		LEGKNOLIBMP.IHCHOJFOAAJ = num;
		LEGKNOLIBMP.FJLPDJOIEAI = FJLPDJOIEAI;
		LEGKNOLIBMP.GEHDGIPELJC = num2;
		LEGKNOLIBMP.IGCNNBMKLBP = ONOEEAHGIKL;
		if (AAJCDGODJCO == DGHGNGIONNK.OnlyPreset || AAJCDGODJCO == DGHGNGIONNK.Rogue)
		{
			HAGAKAADOFL dataById3 = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(num);
			LEGKNOLIBMP.NDNPCHBCIEB = dataById3.NNEPIGDNEGL;
			LEGKNOLIBMP.GLMHFKJLMDP = (int)dataById3.PLGPDIPMBIF;
			LEGKNOLIBMP.CPEAKGBLDIJ = num;
			LEGKNOLIBMP.DFBDAFHJJGF = 0u;
			if (AAJCDGODJCO == DGHGNGIONNK.Rogue && DGAFFKNNKAC.MKGFFKFFPMO(num, FJLPDJOIEAI, out var DCAPJGFNDFA2))
			{
				LEGKNOLIBMP.DFBDAFHJJGF = DCAPJGFNDFA2.BOHJCMEPBHO;
				LEGKNOLIBMP.HJAMBANEMFE = DCAPJGFNDFA2.JFFCBKFJCGF;
				LEGKNOLIBMP.EGPCDADEGAM = DCAPJGFNDFA2.EGPCDADEGAM;
			}
			LEGKNOLIBMP.BDCDGEHFBAO = Singleton<JPNCPBHPNLA>.Instance.BDFLCJKHCDF(num, FJLPDJOIEAI);
			return;
		}
		int num4 = num;
		if (ONOEEAHGIKL.FBHCKJCJMCL == FBHCKJCJMCL.Preset)
		{
			HAGAKAADOFL dataById4 = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(num);
			if (dataById4 == null)
			{
				UnityEngine.Debug.LogError($"   预设GunList 找不到   {num}  ");
				return;
			}
			num4 = (int)dataById4.PLGPDIPMBIF;
			LEGKNOLIBMP.CPEAKGBLDIJ = num;
		}
		else if (LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(num4, ignoreEmpty: true) == null)
		{
			HAGAKAADOFL dataById5 = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(num4);
			if (dataById5 != null)
			{
				num4 = (int)dataById5.PMFHNCIIDAG;
				LEGKNOLIBMP.CPEAKGBLDIJ = num;
			}
		}
		LEGKNOLIBMP.GLMHFKJLMDP = num4;
		LEGKNOLIBMP.NDNPCHBCIEB = HOMJKCMHFCE.JCJLGIDCOMG(num4).NNEPIGDNEGL;
		if (!DGAFFKNNKAC.MKGFFKFFPMO(num, FJLPDJOIEAI, out var DCAPJGFNDFA3))
		{
			HCLGHIJEOGA.MKGFFKFFPMO(num, FJLPDJOIEAI, ELGENKOHANO, ONOEEAHGIKL, out DCAPJGFNDFA3);
		}
		if (DCAPJGFNDFA3 != null)
		{
			LEGKNOLIBMP.DFBDAFHJJGF = DCAPJGFNDFA3.BOHJCMEPBHO;
			LEGKNOLIBMP.BDCDGEHFBAO = DCAPJGFNDFA3.BDCDGEHFBAO;
			LEGKNOLIBMP.MICMLONKFJF = DCAPJGFNDFA3.BOFNDDFNGMD;
			LEGKNOLIBMP.HJAMBANEMFE = DCAPJGFNDFA3.JFFCBKFJCGF;
			LEGKNOLIBMP.EHOCPACNPBN = DCAPJGFNDFA3.COMJEEKEAMM;
		}
		else
		{
			LEGKNOLIBMP.BDCDGEHFBAO = Singleton<JPNCPBHPNLA>.Instance.BDFLCJKHCDF(num, FJLPDJOIEAI);
		}
	}

	private LNLPANGIKFA MKHLOGLFHHO(int ADGAEJOCILH)
	{
		ONEDPIJAJIF CS_0024_003C_003E8__locals2 = new ONEDPIJAJIF();
		CS_0024_003C_003E8__locals2.gridId = ADGAEJOCILH;
		return NCLGCMHLNNA.PFFIPLADGEL((LNLPANGIKFA point) => point.HBHJPAJAFIH == CS_0024_003C_003E8__locals2.gridId);
	}

	protected void KNNPKKPIINN()
	{
		PDMGHJDLOIH = (uint)(BFPLGMNJOLL.Count + 1);
	}

	private void EEKCEEOPPJP()
	{
		if (!PENPPFHAHML.PLIAKPIMEOB.MCDPOOHIEMG() || PENPPFHAHML.KBEGIMBKPDA)
		{
			return;
		}
		OJNOAAGBNML = true;
		AJFFIPEEMKH.LMOBNCNGOGK.text = Singleton<AccountNetCmdHandler>.Instance.GetName();
		AJFFIPEEMKH.NOBEJOKMEEI.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80057), Singleton<AccountNetCmdHandler>.Instance.GetLevel().ToString());
		NLJMIDDLAFP nLJMIDDLAFP = Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB;
		if (!(nLJMIDDLAFP is MGANEMELNOE))
		{
			return;
		}
		long nPALPNBOGKG = (nLJMIDDLAFP as MGANEMELNOE).NPALPNBOGKG;
		EJPGKPFOGBN eJPGKPFOGBN = Singleton<IPEDFCLPJCD>.Instance.DNKJDAMFNKI(nPALPNBOGKG);
		if (eJPGKPFOGBN == null)
		{
			eJPGKPFOGBN = Singleton<IPEDFCLPJCD>.Instance.JKMPLGPILOG(nPALPNBOGKG);
		}
		if (eJPGKPFOGBN != null)
		{
			IJPAGDNBOOA dataById = LKPKEOCIFAI.DEHLHNGNLDD.GetDataById(eJPGKPFOGBN.NICODGJNKBK);
			if (dataById != null)
			{
				AJFFIPEEMKH.JNLNIOHOAEG.sprite = APCFNMEIDEM.LACOLGMKKAJ(dataById.KMBJOJKBPFM);
			}
			AJFFIPEEMKH.FMMLCBBBHEL.text = eJPGKPFOGBN.LOFOELMBDBM;
			AJFFIPEEMKH.HLMHHBOMBNC.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80057), eJPGKPFOGBN.OOOGHJHIOOK.CBLHHMLLKCE);
		}
	}

	private void AAKBCBAPGKI(DNJBEJGCEKM IHIJNGMLPPK)
	{
		MFAEDABLJDB.IIHMKDNGOAA.gameObject.SetActive(value: true);
		MFAEDABLJDB.LFGBCHKLDHE.JOKJKBCBJAG("mAnimator_Root").gameObject.SetActive(value: true);
	}

	protected void GFHCMBFFLPE()
	{
		MLGCBFDMNPA mLGCBFDMNPA = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM;
		if (mLGCBFDMNPA == null)
		{
			return;
		}
		HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(mLGCBFDMNPA.LEADNIFHFPD.JBKAGNAHCPG, ignoreEmpty: true);
		FNFBNOHEJAI fNFBNOHEJAI = null;
		if (dataById != null)
		{
			List<HHJMIOFNAOC> dOEOFKMOPMA = FOPLKIKKCGG.FECHKNEADCD((uint)mLGCBFDMNPA.LEADNIFHFPD.JBKAGNAHCPG);
			fNFBNOHEJAI = FNFBNOHEJAI.GCNMOLHGIEC(HOMJKCMHFCE.JPIBJONFMDH(dataById.DABMILPHGHA), dOEOFKMOPMA);
		}
		PENPPFHAHML.GGOAFPJADHM = (PENPPFHAHML.KBEGIMBKPDA ? PENPPFHAHML.GGOAFPJADHM : fNFBNOHEJAI);
		EMKKLELDHFK.Clear();
		HEKJBCKJJDH.Clear();
		string[] array = (PENPPFHAHML.KBEGIMBKPDA ? PENPPFHAHML.GGOAFPJADHM.PGFLNFJDDEB : PENPPFHAHML.GGOAFPJADHM.BFGIAEPAPKJ).Split(FOLNGIKNDAM.BBGAPLBKDPF);
		foreach (string dCAPJGFNDFA in array)
		{
			LMCGCNEBIEH lMCGCNEBIEH = new LMCGCNEBIEH(dCAPJGFNDFA);
			if (PENPPFHAHML.KBEGIMBKPDA)
			{
				lMCGCNEBIEH = new LMCGCNEBIEH(dCAPJGFNDFA, ODKFHPHOPCH: true);
			}
			EMKKLELDHFK.Add(new LNLPANGIKFA
			{
				HBHJPAJAFIH = lMCGCNEBIEH.OGCDMPENHOI,
				IHCHOJFOAAJ = 0,
				LLKOLAIIBDB = lMCGCNEBIEH.MAFGBGEHLBJ,
				OJHDNPCFBLE = lMCGCNEBIEH.NMNMANOJHAG,
				CBNJMJAHHIO = lMCGCNEBIEH.ALEJALNOCKF
			});
			PADIJJLGCGB.Add(new LNLPANGIKFA
			{
				HBHJPAJAFIH = lMCGCNEBIEH.OGCDMPENHOI,
				IHCHOJFOAAJ = 0,
				LLKOLAIIBDB = lMCGCNEBIEH.MAFGBGEHLBJ,
				OJHDNPCFBLE = lMCGCNEBIEH.NMNMANOJHAG,
				CBNJMJAHHIO = lMCGCNEBIEH.ALEJALNOCKF
			});
		}
		if (PENPPFHAHML.KBEGIMBKPDA)
		{
			BAIDMOMKNHK bAIDMOMKNHK = PENPPFHAHML.OELLAEHCEJC();
			if (bAIDMOMKNHK.ANGKMHICAMF().Count > 1)
			{
				array = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(bAIDMOMKNHK.ANGKMHICAMF().get_Item(1)).OPHCNFHPCBI.OMCIMOPLPBL.Split(FOLNGIKNDAM.BBGAPLBKDPF);
				foreach (string dCAPJGFNDFA2 in array)
				{
					LMCGCNEBIEH lMCGCNEBIEH2 = new LMCGCNEBIEH(dCAPJGFNDFA2, ODKFHPHOPCH: true);
					HEKJBCKJJDH.Add(new LNLPANGIKFA
					{
						HBHJPAJAFIH = lMCGCNEBIEH2.OGCDMPENHOI,
						IHCHOJFOAAJ = 0,
						LLKOLAIIBDB = lMCGCNEBIEH2.MAFGBGEHLBJ,
						OJHDNPCFBLE = lMCGCNEBIEH2.NMNMANOJHAG,
						CBNJMJAHHIO = lMCGCNEBIEH2.ALEJALNOCKF
					});
					FDDIOPOIOBJ.Add(new LNLPANGIKFA
					{
						HBHJPAJAFIH = lMCGCNEBIEH2.OGCDMPENHOI,
						IHCHOJFOAAJ = 0,
						LLKOLAIIBDB = lMCGCNEBIEH2.MAFGBGEHLBJ,
						OJHDNPCFBLE = lMCGCNEBIEH2.NMNMANOJHAG,
						CBNJMJAHHIO = lMCGCNEBIEH2.ALEJALNOCKF
					});
				}
			}
		}
		if (!PENPPFHAHML.LHOCMAKAKIC)
		{
			return;
		}
		array = PENPPFHAHML.GGOAFPJADHM.PGFLNFJDDEB.Split(FOLNGIKNDAM.BBGAPLBKDPF);
		foreach (string text in array)
		{
			if (!MFOJJCADFLK.FNGCCMMKDEK(text))
			{
				LMCGCNEBIEH lMCGCNEBIEH3 = new LMCGCNEBIEH(text, ODKFHPHOPCH: false, OJHDNPCFBLE: true);
				EMKKLELDHFK.Add(new LNLPANGIKFA
				{
					HBHJPAJAFIH = lMCGCNEBIEH3.OGCDMPENHOI,
					IHCHOJFOAAJ = 0,
					LLKOLAIIBDB = lMCGCNEBIEH3.MAFGBGEHLBJ,
					OJHDNPCFBLE = lMCGCNEBIEH3.NMNMANOJHAG,
					CBNJMJAHHIO = lMCGCNEBIEH3.ALEJALNOCKF
				});
				PADIJJLGCGB.Add(new LNLPANGIKFA
				{
					HBHJPAJAFIH = lMCGCNEBIEH3.OGCDMPENHOI,
					IHCHOJFOAAJ = 0,
					LLKOLAIIBDB = lMCGCNEBIEH3.MAFGBGEHLBJ,
					OJHDNPCFBLE = lMCGCNEBIEH3.NMNMANOJHAG,
					CBNJMJAHHIO = lMCGCNEBIEH3.ALEJALNOCKF
				});
			}
		}
	}

	private void KIBMOHCJPDD()
	{
		List<HCMEGELGGDA> list = new List<HCMEGELGGDA>();
		Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FIODGKHBNAF(StageSide.Player2, list);
		foreach (HCMEGELGGDA item in list)
		{
			if (item.ABNKINHJJGO && !FCJNLCAOIJD.ContainsKey((int)item.BMIIGAFHLBN))
			{
				HCNKHJLGEFJ hCNKHJLGEFJ = new HCNKHJLGEFJ(PCBOCHMCEMI, AJFFIPEEMKH.AONMBFEKIDO, new HCNKHJLGEFJ.BGKLNCJJJPA
				{
					ADGAEJOCILH = item.BMIIGAFHLBN,
					DHGMFPJDFNG = item.NLNIOFKGBOH.y,
					BGNGHDPGLFL = item.BGNGHDPGLFL,
					PMPAMOCPNCK = (int)item.AENAHKGIEBP,
					DMLAAAJAFLL = item.MDOEPDEILIN,
					HIOKPOJAHFK = true
				});
				hCNKHJLGEFJ.IOJPEFJHEJM = item;
				JNPFOBLDLGF.Add(hCNKHJLGEFJ);
				FCJNLCAOIJD.Add((int)item.BMIIGAFHLBN, hCNKHJLGEFJ);
			}
		}
	}

	public void AEOBMFIEHON(GameObject ILBHDFODPJI)
	{
		string fCMKJABEDAA = ((Singleton<GNFEOOODKEA>.Instance.JOIJGKFKFPE == 0) ? HOMJKCMHFCE.OEFJKLGKDEC(620035) : HOMJKCMHFCE.OEFJKLGKDEC(6092));
		MessageBox.FJCKNDEFDKB(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(208L).NHIJNFCHPLL), fCMKJABEDAA, MessageBox.MNHIMMPCGOE.eNone, (object BPNAMLNEDMJ) =>
		{
			Singleton<GNFEOOODKEA>.Instance.FLGPMIAJKBD();
			AGGDBANIFFB();
			if (Singleton<GNFEOOODKEA>.Instance.PLMNOHIAGJH != null)
			{
				EPPKOONGBKM?.HJKKGKCCJOE(Singleton<GNFEOOODKEA>.Instance.PLMNOHIAGJH);
			}
			PDOCNHDPILG.DLPJCGHFIBL(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(620039L).NHIJNFCHPLL));
			Singleton<MessageSystemEx>.Instance.SendMessage(718u, null);
			PPKLJGLDOHA?.ELMINAIGGCA();
		}, null, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
	}

	public void PHDIPEHCEDD(int KLFKKEOGDEK)
	{
		MINOJGHKJKJ = KLFKKEOGDEK;
		FJAAPGPEEHJ = 0u;
		FCFOFBFAFKK.IIPHIGKJJCE();
		LAPJKEEMGFK();
	}

	public void HOLNOHDINGP(uint IHCHOJFOAAJ)
	{
		if (EGAEMBIOCOK.ContainsKey(IHCHOJFOAAJ))
		{
			EGAEMBIOCOK.get_Item(IHCHOJFOAAJ).FPNPPHIPMGF(JLDANEKNAAH: false);
		}
	}

	private void FKHMBBBNLLG(int JJHIEGJDPCP, GFButton IEILGMKCPBD)
	{
		foreach (KeyValuePair<uint, LuaBindingNew> item in AJFFIPEEMKH.HOCMIENODGB)
		{
			item.Value.gameObject.GetComponent<GFButton>().interactable = true;
		}
		IEILGMKCPBD.interactable = false;
		if (JJHIEGJDPCP == 0)
		{
			EFILIPALENI(DMMKAGLKBOI.Gun);
			DGAFFKNNKAC.OOBMAFNFHCM(NGGAGLCLPCC: true);
			LNLPANGIKFA lNLPANGIKFA = MKHLOGLFHHO(MINOJGHKJKJ);
			if (MINOJGHKJKJ > 0 && (lNLPANGIKFA == null || lNLPANGIKFA.IHCHOJFOAAJ == 0))
			{
				DGAFFKNNKAC.EJIFEKBPJOB();
			}
			if (LBFFHOGOJFC != null)
			{
				LBFFHOGOJFC.OBOONDNMPED<PONMMFFCAKB>();
			}
			return;
		}
		HNPDKPBBNJF.CDCMOABGELG(() =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0004: Stack underflow*/ != /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}, () =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0004: Stack underflow*/ != /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		}, PAGEGJIGKOP: true);
	}

	private unsafe void BANAOAKBHNH(ACABMPJGECD IOJPEFJHEJM)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0007: Stack underflow*/ >= (nint)checked((nuint)unchecked(/*Error near IL_0003: Stack underflow*/ - /*Error near IL_0003: Stack underflow*/)))
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000c: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000e: Stack underflow*/ < /*Error near IL_000e: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(*(double**)(nint)/*Error near IL_000f: Stack underflow*/) = 0.0006759834941476583;
		/*Error near IL_0015: Read out of bounds.*/;
	}

	private void FFCOPMLBOHB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		StageBattle stageBattle = (StageBattle)DKMPBDOFJNA.PGLIFEADPLM;
		if (!stageBattle.NeedSyncFormation)
		{
			return;
		}
		HFIHHHABJNI.Clear();
		if (stageBattle.FormationId == 0)
		{
			HFIHHHABJNI.Append(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(620040L).NHIJNFCHPLL.EFBNCCHMFCE);
			HFIHHHABJNI.Append(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(620062L).NHIJNFCHPLL.EFBNCCHMFCE);
		}
		else
		{
			NDHMMAOAIGH nDHMMAOAIGH = DMAIBPDOCDD.PLFEPCEOJHB.PJEMOHLCDFJ.BFDCKDFPLCC((int)(stageBattle.FormationId - 1));
			if (nDHMMAOAIGH == null)
			{
				UnityEngine.Debug.LogError("编队获取失败:" + (stageBattle.FormationId - 1));
				return;
			}
			HFIHHHABJNI.Append(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(620040L).NHIJNFCHPLL.EFBNCCHMFCE);
			HFIHHHABJNI.Append(nDHMMAOAIGH.NHPNKOLHADO());
		}
		PDOCNHDPILG.DLPJCGHFIBL(HFIHHHABJNI.ToString());
	}

	protected void MECFCDPKOPO()
	{
		JKAFAFAGDFJ?.Clear();
		JFAMPNGNJIL?.Clear();
		LKHIDKIFKMH?.Clear();
		EGHPIEGOMKM?.Clear();
		IIFDHNMOEKH?.Clear();
		LMPLANFFKPK?.Clear();
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		if (LBFFHOGOJFC != null)
		{
			LBFFHOGOJFC.KDJGOAOGOLM();
			LBFFHOGOJFC = null;
		}
		int iHCHOJFOAAJ = JPAPDACHEFJ?.LNJDKNAAIAJ ?? 0;
		PDMGHJDLOIH = 0u;
		CGBMGEDJEOK.PEFGABHKBJH(iHCHOJFOAAJ);
		Singleton<BOKKNKBDPAP>.Instance.LEAGMODEHJF(this);
		GJIAFKHJFOK?.OFCHJEBIIKP();
		AJFFIPEEMKH.GCOIBHGFMOC();
		MODICEEOPPK();
		JPNOPOCODEK();
		FCFOFBFAFKK?.MHEEICBDOEE();
		DGAFFKNNKAC?.MHEEICBDOEE();
		JNIFOMPDPED?.MHEEICBDOEE();
		GCIIHOAGMHH?.MHEEICBDOEE();
		HCLGHIJEOGA?.MHEEICBDOEE();
		MPCFEAHNHGK?.MHEEICBDOEE();
		LFEAFDNBNLA?.Clear();
		JNIFOMPDPED?.OCGBNEPLMLC();
		JNIFOMPDPED?.OCGBNEPLMLC(DMMKAGLKBOI.Robot);
		JNIFOMPDPED?.OCGBNEPLMLC(DMMKAGLKBOI.Assist);
		ACNCIFKAEED?.MHEEICBDOEE();
		EPPKOONGBKM?.GCOIBHGFMOC();
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(OJOCEPEKBLO);
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(FEIGDFLELOL);
		foreach (Sprite value in JMOLACICGMH.Values)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(value);
		}
		JMOLACICGMH.Clear();
		foreach (Sprite value2 in POBGKAAFLPH.Values)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(value2);
		}
		POBGKAAFLPH.Clear();
		foreach (GameObject value3 in LNAIAFCHFIA.Values)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(value3);
		}
		foreach (Transform item in MBBPFKBDPLP)
		{
			UnityEngine.Object.Destroy(item.gameObject);
		}
		LNAIAFCHFIA.Clear();
		DBLOMONACMA();
		PPNDLCBHDAP();
		if (FDCGNCKCKBD != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(FDCGNCKCKBD);
			FDCGNCKCKBD = null;
		}
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(NHNEGIJAJOE);
		MINOJGHKJKJ = 0;
		FJAAPGPEEHJ = 0u;
		MHCLAGIDEDM = 0u;
		DCMHPJIHOIE = 0;
		IFIPAOAOFFD = -1;
		Singleton<BACPBJAAMDE>.Instance.JCBAMFAFPNB();
		Singleton<GNFEOOODKEA>.Instance.GCOIBHGFMOC();
		if (GAMLIJFMAOO != null)
		{
			GAMLIJFMAOO.GCOIBHGFMOC();
		}
		if (LNCHIOOMOIC != null)
		{
			LNCHIOOMOIC.FALCDMCOLAO();
		}
		if (LBPMHODEKFN != null)
		{
			LBPMHODEKFN.ILLIIPANEOH();
			LBPMHODEKFN.FKBEHNIDJED();
		}
		GDLGDLNPJIL = null;
		EEBCMLHBDEE = null;
		MLIFOHBGKOG?.GCOIBHGFMOC();
		PMJFLCCCJDP?.GCOIBHGFMOC();
		KOCJPKBPBKN?.GCOIBHGFMOC();
		AJFFIPEEMKH = null;
		MDPLDGEEJGJ = null;
		AEAKHGIFPJJ = null;
		PPKLJGLDOHA = null;
		HFIHHHABJNI = null;
		GAMLIJFMAOO = null;
		BBMMHHGAKML = null;
		JFEAHELKNEP = null;
	}

	public void HKHCDFLKKFH()
	{
		CNHLNGMLPDB = false;
		if (PENPPFHAHML.KBEGIMBKPDA)
		{
			EOKJKIBGLGN = 0u;
		}
		else
		{
			JONJFFHMEJH dataById = LKPKEOCIFAI.IDMDCNJBCFG.GetDataById(PENPPFHAHML.PLIAKPIMEOB.PAPJDGEPNMB);
			if (dataById != null)
			{
				EOKJKIBGLGN = dataById.CJEMMNAEPCF;
			}
		}
		FBOCLCADGAE = Time.realtimeSinceStartup;
		if (EOKJKIBGLGN != 0 && !PENPPFHAHML.PLIAKPIMEOB.MCDPOOHIEMG())
		{
			FDCGNCKCKBD = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("Combat/CombatLeftTimeItemV2.prefab");
			MFAEDABLJDB.ECOKBANAFCO.gameObject.SetActive(value: true);
			FDCGNCKCKBD.transform.SetParent(MFAEDABLJDB.ECOKBANAFCO, worldPositionStays: false);
			MFAEDABLJDB.JKGLKIKJDMC = BJELBPNBMGF.HFDJAMHIMAA<Text>(FDCGNCKCKBD.transform, "GrpText/Text_Num");
			MFAEDABLJDB.JKGLKIKJDMC.text = NJLJGIPKOMP.APGLGPIHFEF(EOKJKIBGLGN);
		}
		if (EOKJKIBGLGN != 0 && PENPPFHAHML.PLIAKPIMEOB.MCDPOOHIEMG())
		{
			MFAEDABLJDB.CJAPAGKDFBG.gameObject.SetActive(value: true);
		}
	}

	private void CEMECLBBGLK()
	{
		using (Dictionary<uint, LuaBindingNew>.Enumerator enumerator = AJFFIPEEMKH.HKDCKIPMJBM.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				ODEJBJFDIPG oDEJBJFDIPG = new ODEJBJFDIPG();
				oDEJBJFDIPG._003C_003E4__this = this;
				oDEJBJFDIPG.kv = enumerator.Current;
				JEOLHLKIOPP CS_0024_003C_003E8__locals7 = new JEOLHLKIOPP();
				CS_0024_003C_003E8__locals7.CS_0024_003C_003E8__locals1 = oDEJBJFDIPG;
				CS_0024_003C_003E8__locals7.tab = CS_0024_003C_003E8__locals7.CS_0024_003C_003E8__locals1.kv.Value.gameObject.GetComponent<GFButton>();
				CS_0024_003C_003E8__locals7.tab.onClick.AddListener(() =>
				{
					CS_0024_003C_003E8__locals7.CS_0024_003C_003E8__locals1._003C_003E4__this.AKHDFCKBHCE((int)CS_0024_003C_003E8__locals7.CS_0024_003C_003E8__locals1.kv.Key, CS_0024_003C_003E8__locals7.tab);
				});
			}
		}
		AJFFIPEEMKH.HKDCKIPMJBM.get_Item(0u).gameObject.GetComponent<GFButton>().interactable = false;
	}

	protected void EFLBNCAACIO()
	{
		PDOCNHDPILG.DLPJCGHFIBL(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(82204L).NHIJNFCHPLL));
	}

	[CompilerGenerated]
	private void ANOFPAPNEAG()
	{
		LNLPANGIKFA lNLPANGIKFA = MKHLOGLFHHO(MINOJGHKJKJ);
		if (lNLPANGIKFA != null)
		{
			if (lNLPANGIKFA.OJHDNPCFBLE)
			{
				FCFOFBFAFKK.EBPEENFPNNM((uint)MINOJGHKJKJ, DLEKDEEIJFM);
			}
			else
			{
				FCFOFBFAFKK.EBPEENFPNNM((uint)MINOJGHKJKJ, KGADIKBCIMD);
			}
		}
		LAPJKEEMGFK();
		OOBMAFNFHCM();
	}

	public void CFNBLMKEFEM(bool OGLKPEKPCIA)
	{
		Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
		foreach (LNLPANGIKFA item in NCLGCMHLNNA)
		{
			dictionary.set_Item((uint)item.IHCHOJFOAAJ, (uint)item.HBHJPAJAFIH);
		}
	}

	public void PPNDLCBHDAP()
	{
		foreach (KeyValuePair<uint, PLHPEFFEPIB> item in EGAEMBIOCOK)
		{
			item.Value.MHEEICBDOEE();
		}
		foreach (PLHPEFFEPIB item2 in NKJPMHMAPAL)
		{
			item2.MHEEICBDOEE();
		}
	}

	private List<BJKCBLHBPGJ> HLIPGFECEOP()
	{
		JEBHANKFMIM.Clear();
		foreach (LNLPANGIKFA item in NCLGCMHLNNA)
		{
			if (item.IHCHOJFOAAJ > 0 && item.OJHDNPCFBLE)
			{
				BJKCBLHBPGJ bJKCBLHBPGJ = new BJKCBLHBPGJ();
				bJKCBLHBPGJ.OLBLDAPHLBF = item.IHCHOJFOAAJ;
				bJKCBLHBPGJ.ALHBKKJKIEO = (uint)item.HBHJPAJAFIH;
				bJKCBLHBPGJ.FJLPDJOIEAI = item.FJLPDJOIEAI;
				JEBHANKFMIM.Add(bJKCBLHBPGJ);
			}
		}
		return JEBHANKFMIM;
	}

	private void FEBIEGJCHMO(DNJBEJGCEKM IHIJNGMLPPK)
	{
		_ = 4;
		/*Error near IL_0001: Unknown opcode: 0xC0*/;
	}

	public int EPDMBBHCJCJ()
	{
		if (AFIFFIHBMCI != null && AFIFFIHBMCI.UseHelperData)
		{
			return AFIFFIHBMCI.Offset;
		}
		return ADFJIOPPCGK;
	}

	private void POGPKKLGDEN()
	{
		foreach (GGABKPMIJAH item in Singleton<GNFEOOODKEA>.Instance.KFIMLLJOJML().PEMGGLMMMJE)
		{
			if (!item.JAPEOKKOPLK)
			{
				continue;
			}
			foreach (LNLPANGIKFA item2 in NCLGCMHLNNA)
			{
				if (item2.IHCHOJFOAAJ == item.OMPKIALFHKL && item2.FPGEFLMBLHH != null && item.GOOJKACKHMK?.HGMCBKNLAEM != null)
				{
					item2.EGPCDADEGAM = item.GOOJKACKHMK?.HGMCBKNLAEM;
					BANAOAKBHNH(item2.FPGEFLMBLHH);
					(item2.FPGEFLMBLHH = CLJLOGMOKPO()).MPCNKJNKGOL(item2.IHCHOJFOAAJ, item2.GLMHFKJLMDP, item2.GEHDGIPELJC, item2.EGPCDADEGAM, item2.HBHJPAJAFIH, item2.LLKOLAIIBDB, item2.FJLPDJOIEAI, 0f, 0, item2.DFBDAFHJJGF, KMMHIGNEPFM: true, item2.MICMLONKFJF, 0u, item2.IGCNNBMKLBP);
					NCNLJOAEJGK nCNLJOAEJGK = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE((uint)item2.HBHJPAJAFIH);
					if (nCNLJOAEJGK != null)
					{
						FCFOFBFAFKK?.CMKNCJEDPFM(nCNLJOAEJGK.DNDDFBCEICN);
					}
				}
			}
			item.JAPEOKKOPLK = false;
		}
	}

	[CompilerGenerated]
	private void CBKDIPCCJFL()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (122u != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}

	private void EJIHANMFPEM()
	{
		if (JPAPDACHEFJ.PAPJDGEPNMB == 51)
		{
			AJFFIPEEMKH.OJCJCHMGDPO = UnityEngine.Object.Instantiate(AJFFIPEEMKH.CFFLHIIGEHC.childItem.gameObject, AJFFIPEEMKH.GPCBFMMOHOG);
			Text text = AJFFIPEEMKH.OJCJCHMGDPO.GetComponent<LuaBindingNew>().JOKJKBCBJAG("mText_Num") as Text;
			uint num = 0u;
			if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is PDGJKNFBLCF pDGJKNFBLCF)
			{
				num = pDGJKNFBLCF.KAHENOIHBPM;
			}
			MKKFBLBNOOI dataById = LKPKEOCIFAI.MGNLJAPJEDH.GetDataById(num);
			if (dataById != null)
			{
				text.text = dataById.BHAJPJNBPGD.ToString();
			}
			GameObject gameObject = UnityEngine.Object.Instantiate(AJFFIPEEMKH.DKMJGNGKKAP.childItem.gameObject, AJFFIPEEMKH.AGCEDCGHPNG);
			ACNCIFKAEED = new LIKFGFEKDMF(gameObject.transform);
			ACNCIFKAEED.KEBECBCMBBP();
			AJFFIPEEMKH.AGCEDCGHPNG.gameObject.SetActive(value: true);
		}
	}

	private Quaternion FFGOAINLEIO(float DHGMFPJDFNG)
	{
		//IL_0077: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ >= /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ == /*Error near IL_0006: Stack underflow*/)
			{
				_ = 960041778;
				/*Error near IL_000b: ldarg 3 (out-of-bounds)*/;
				/*Error near IL_000c: Unknown opcode: 0xF0*/;
			}
			/*Error near IL_003d: stloc 2 (out-of-bounds)*/;
			if (/*Error near IL_0040: Stack underflow*/ != /*Error near IL_0040: Stack underflow*/)
			{
				if (/*Error near IL_0042: Stack underflow*/ >= /*Error near IL_0042: Stack underflow*/)
				{
					if (/*Error near IL_0044: Stack underflow*/ >= /*Error near IL_0044: Stack underflow*/)
					{
						/*Error near IL_0044: stloc 51 (out-of-bounds)*/;
						if (/*Error near IL_0048: Stack underflow*/ <= /*Error near IL_0048: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						/*Error near IL_0048: Unknown opcode: 0xF1*/;
					}
					_ = 5;
					/*Error near IL_007d: stloc 57 (out-of-bounds)*/;
					if ((int)/*Error near IL_0084: Stack underflow*/ == 0)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0086: Stack underflow*/ >= /*Error near IL_0086: Stack underflow*/)
					{
						/*Error near IL_0086: Unknown opcode: 0xF0*/;
					}
					if ((int)/*Error near IL_0090: Stack underflow*/ == 0)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0090: Invalid branch target*/;
				}
				if (/*Error near IL_0075: Stack underflow*/ <= /*Error near IL_0075: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (!float.IsFinite(3))
				{
					throw new ArithmeticException();
				}
				if ((int)/*Error near IL_0079: Stack underflow*/ != 3)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_007e: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0083: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0085: Stack underflow*/ < /*Error near IL_0085: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0085: ldarg 3 (out-of-bounds)*/;
				/*Error near IL_0086: Unknown opcode: 0xF0*/;
			}
		}
		else
		{
			if (/*Error near IL_001e: Stack underflow*/ < /*Error near IL_001e: Stack underflow*/)
			{
				if ((int)/*Error near IL_0036: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0036: Metadata token must be either a methoddef, memberref or methodspec*/;
			}
			if (/*Error near IL_0020: Stack underflow*/ == /*Error near IL_0020: Stack underflow*/)
			{
				if (/*Error near IL_0022: Stack underflow*/ <= /*Error near IL_0022: Stack underflow*/)
				{
					/*Error near IL_0022: stloc 57 (out-of-bounds)*/;
					if ((int)/*Error near IL_0029: Stack underflow*/ == 0)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_002b: Stack underflow*/ == /*Error near IL_002b: Stack underflow*/)
					{
						if ((int)/*Error near IL_0030: Stack underflow*/ == 0)
						{
							/*Error: Invalid branch target*/;
						}
						if ((int)/*Error near IL_0035: Stack underflow*/ == 0)
						{
							/*Error: Invalid branch target*/;
						}
						/*Error near IL_0036: Metadata token must be either a methoddef, memberref or methodspec*/;
					}
				}
				else if ((int)/*Error near IL_0055: ldarga 19 (out-of-bounds)*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_005d: Metadata token must be either a methoddef, memberref or methodspec*/;
			}
			if (/*Error near IL_0053: Stack underflow*/ <= /*Error near IL_0053: Stack underflow*/)
			{
				if (/*Error near IL_0090: Stack underflow*/ <= /*Error near IL_008c: ldloc 192 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0090: Invalid branch target*/;
			}
		}
		if (/*Error near IL_0058: Stack underflow*/ == /*Error near IL_0058: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_005d: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_005d: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	private int JEOPCBAFDCF(int NJLELAOLJLP, bool HJFDHILGBKO)
	{
		if (NJLELAOLJLP >= 3)
		{
			return NJLELAOLJLP;
		}
		if (HJFDHILGBKO)
		{
			if (NJLELAOLJLP != 0)
			{
				return NJLELAOLJLP - 1;
			}
			return 2;
		}
		if (NJLELAOLJLP != 2)
		{
			return NJLELAOLJLP + 1;
		}
		return 0;
	}

	protected void MFDHMLBHGEE()
	{
		PDOCNHDPILG.DLPJCGHFIBL(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(70012L).NHIJNFCHPLL));
	}

	public void HFPGCANJMJE(GameObject BPNAMLNEDMJ)
	{
		if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is FKMDMJMFIOE fKMDMJMFIOE)
		{
			List<int> list = FEMAKGCBFIC();
			if (list.Count > 0)
			{
				if (!OCCJHNFNEEJ.LOJHFLCBGLA(fKMDMJMFIOE.LMCKFHOGJDO, fKMDMJMFIOE.KPHCPDGPJBC, list.Count))
				{
					PDOCNHDPILG.LMNJKPJOPIG(597081);
					return;
				}
				if (!OCCJHNFNEEJ.JCODKCJJMJC(fKMDMJMFIOE.LMCKFHOGJDO, fKMDMJMFIOE.KPHCPDGPJBC, list.Count))
				{
					PDOCNHDPILG.LMNJKPJOPIG(597080);
					return;
				}
				DEFACLCAPJA.OJDHJGLMAOB oJDHJGLMAOB = new DEFACLCAPJA.OJDHJGLMAOB
				{
					BBADBPKMNDA = fKMDMJMFIOE.KPHCPDGPJBC,
					HJIEKEMOAPE = OCCJHNFNEEJ.BAJNPCALOHO(fKMDMJMFIOE.LMCKFHOGJDO, fKMDMJMFIOE.KPHCPDGPJBC, list.Count),
					FFEFOLFDGBN = PCIMLAOCCFC
				};
				oJDHJGLMAOB.KHCIOABMCFN = new List<EOICOPLMKAL>();
				foreach (int item2 in list)
				{
					if (DGAFFKNNKAC.MKGFFKFFPMO(item2, 0uL, out var DCAPJGFNDFA))
					{
						if (DCAPJGFNDFA.DDABKALGGJE)
						{
							EOICOPLMKAL item = EOICOPLMKAL.PGNLCLGAJCO((uint)DCAPJGFNDFA.GLMHFKJLMDP);
							oJDHJGLMAOB.KHCIOABMCFN.Add(item);
						}
						else
						{
							oJDHJGLMAOB.KHCIOABMCFN.Add(DCAPJGFNDFA.GGPDLNPIDDF);
						}
					}
					else
					{
						UnityEngine.Debug.LogError("列表找不到人形" + item2);
					}
				}
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIEndlessTowerAppearanceCheckDialog, oJDHJGLMAOB, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
			}
			else
			{
				LAIFGHGOKJE();
			}
		}
		else
		{
			LAIFGHGOKJE();
		}
	}

	private void NNHCCCOHMBP(int FBALCCPOKGO, List<PHKICOOEBGF> MJBCLIGOCKL)
	{
		if (FBALCCPOKGO == -1000001)
		{
			PDOCNHDPILG.DBMKKEFBMDF(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(3021L).NHIJNFCHPLL));
		}
		else
		{
			UnityEngine.Debug.LogError("保存阵容失败!");
		}
	}

	private void GMJHNCMOJAC(List<LNLPANGIKFA> LDEBGDCCBMD, List<LNLPANGIKFA> FOIHANDALII)
	{
		JLEOODMLHHM?.CMDIPCEEPHO();
		for (int i = 0; i < LDEBGDCCBMD.Count; i++)
		{
			if (FOIHANDALII.get_Item(i) != null)
			{
				FOIHANDALII.get_Item(i).MIAONEDPMMA(LDEBGDCCBMD.get_Item(i));
			}
		}
		JLEOODMLHHM = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.6f, (object BPHHALPPCME) =>
		{
			IIBELFKMMBK();
			OOBMAFNFHCM();
			GHFBIPNAGJM(LIGNLLAANKI: true);
			EDPMGNNJPON();
		});
	}

	private void AACKCOAECML(bool ALBOBPKHLJH)
	{
		AJFFIPEEMKH.ONIAJGIEILP.gameObject.JMHGAPHAOEO(ALBOBPKHLJH);
		Singleton<MessageSystemEx>.Instance.SendMessage(110015u, ALBOBPKHLJH);
	}

	[CompilerGenerated]
	private void DIICGGLFMMA()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (122u != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}

	private static GameObject NHBIPOGGIAJ(string OICLNGFHCKK)
	{
		if (!LNAIAFCHFIA.TryGetValue(OICLNGFHCKK, out var value))
		{
			value = Singleton<JIHMNDGPNMF>.Instance.HLPDICOGDCG(OICLNGFHCKK) as GameObject;
			LNAIAFCHFIA.Add(OICLNGFHCKK, value);
		}
		return value;
	}

	private bool JBDKOPJBKOI(NCNLJOAEJGK AHPBDLGGLLM)
	{
		if (PENPPFHAHML.KBEGIMBKPDA)
		{
			return false;
		}
		MCKPPIFHLGM mCKPPIFHLGM = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.PHOLBPNDNGM;
		if (mCKPPIFHLGM != null && AHPBDLGGLLM != null)
		{
			mCKPPIFHLGM.NJJPKLDFENA(AHPBDLGGLLM.GPNEDNDNELJ, BFIGFLGGDOP);
			if (BFIGFLGGDOP.Count > 0)
			{
				foreach (long item in BFIGFLGGDOP)
				{
					BIGJNAILOBD bIGJNAILOBD = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.JPOPHDOMOIH(item);
					if (bIGJNAILOBD != null)
					{
						if (bIGJNAILOBD.AEMIODFJKKJ != null && bIGJNAILOBD.AEMIODFJKKJ.CLMHKIKNFKA)
						{
							IReadOnlyList<uint> pEIEIOMAKFM = bIGJNAILOBD.BNPALDOJPCO;
							Singleton<BACPBJAAMDE>.Instance.NEEGPJCCEAL(pEIEIOMAKFM, !bIGJNAILOBD.KHPELMKPIFE);
							return true;
						}
						break;
					}
				}
			}
			long iHCHOJFOAAJ = mCKPPIFHLGM.LAHGFEMEGBL(AHPBDLGGLLM.GPNEDNDNELJ);
			BIGJNAILOBD bIGJNAILOBD2 = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.JPOPHDOMOIH(iHCHOJFOAAJ);
			if (bIGJNAILOBD2 != null && bIGJNAILOBD2.NGGIJCCFDCP(EJDDOHHJIBJ: false) && bIGJNAILOBD2.AEMIODFJKKJ != null && bIGJNAILOBD2.AEMIODFJKKJ.CLMHKIKNFKA)
			{
				IReadOnlyList<uint> pEIEIOMAKFM2 = bIGJNAILOBD2.BNPALDOJPCO;
				Singleton<BACPBJAAMDE>.Instance.NEEGPJCCEAL(pEIEIOMAKFM2, !bIGJNAILOBD2.KHPELMKPIFE);
				return true;
			}
		}
		Singleton<BACPBJAAMDE>.Instance.MCEBACNDNOO();
		return false;
	}

	private bool KIKGMKNFHEH(int IHCHOJFOAAJ, int GLMHFKJLMDP, uint MFEDIPDEJIO, HGMCBKNLAEM EGPCDADEGAM, ulong FJLPDJOIEAI, int BDCDGEHFBAO, int ADGAEJOCILH, bool DFFDBENJFJD = false, uint BOHJCMEPBHO = 0u, uint JONOLPJOCKG = 0u, uint JFFCBKFJCGF = 0u, IGCNNBMKLBP ONOEEAHGIKL = default(IGCNNBMKLBP), int JAMMMKEOEMG = -1)
	{
		LNLPANGIKFA lNLPANGIKFA = MKHLOGLFHHO(ADGAEJOCILH);
		if (lNLPANGIKFA == null || lNLPANGIKFA.OJHDNPCFBLE)
		{
			return false;
		}
		if (lNLPANGIKFA.JLKKIELGBJL && !lNLPANGIKFA.BBPNINNIFDD(GLMHFKJLMDP))
		{
			EFLBNCAACIO();
			return false;
		}
		if (FJLPDJOIEAI != 0 || ONOEEAHGIKL.FBHCKJCJMCL != FBHCKJCJMCL.None)
		{
			LNLPANGIKFA lNLPANGIKFA2 = MKMIAEBNKFI();
			if (lNLPANGIKFA2 != null && lNLPANGIKFA2.HBHJPAJAFIH != ADGAEJOCILH && (lNLPANGIKFA2.GLMHFKJLMDP != GLMHFKJLMDP || lNLPANGIKFA2.FJLPDJOIEAI != FJLPDJOIEAI))
			{
				PDOCNHDPILG.DLPJCGHFIBL(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(3006L).NHIJNFCHPLL));
				return false;
			}
		}
		if (lNLPANGIKFA.IHCHOJFOAAJ <= 0 && NLCBPKHBLHF() >= DEBHCMFFEKL)
		{
			PDOCNHDPILG.DLPJCGHFIBL(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(3007L).NHIJNFCHPLL));
			return false;
		}
		bool flag = FNCKFIOCGON(IHCHOJFOAAJ, out var DCAPJGFNDFA);
		if (flag && DCAPJGFNDFA.HBHJPAJAFIH != lNLPANGIKFA.HBHJPAJAFIH && !DFFDBENJFJD)
		{
			LNLPANGIKFA lNLPANGIKFA3 = DCAPJGFNDFA;
			if (lNLPANGIKFA3.JLKKIELGBJL && !lNLPANGIKFA.BBPNINNIFDD(GLMHFKJLMDP))
			{
				EFLBNCAACIO();
				return false;
			}
			if (MEBMBFDPAMO(IHCHOJFOAAJ, DCAPJGFNDFA))
			{
				PDOCNHDPILG.DLPJCGHFIBL(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(82016L).NHIJNFCHPLL));
				return false;
			}
			if (DCAPJGFNDFA.FJLPDJOIEAI != FJLPDJOIEAI)
			{
				MAPCDLECFFL();
				return false;
			}
			if (HJFMENFKGKH(IHCHOJFOAAJ, out var DCAPJGFNDFA2) || PFCCBEJNKFI(IHCHOJFOAAJ, out DCAPJGFNDFA2))
			{
				MAPCDLECFFL();
				return false;
			}
			lNLPANGIKFA.EDMBNADCAFE(lNLPANGIKFA3);
			lNLPANGIKFA.FPGEFLMBLHH?.MPCNKJNKGOL(lNLPANGIKFA.IHCHOJFOAAJ, lNLPANGIKFA.GLMHFKJLMDP, lNLPANGIKFA.GEHDGIPELJC, lNLPANGIKFA.EGPCDADEGAM, lNLPANGIKFA.HBHJPAJAFIH, lNLPANGIKFA.LLKOLAIIBDB, lNLPANGIKFA.FJLPDJOIEAI, 0f, lNLPANGIKFA.CPEAKGBLDIJ, lNLPANGIKFA.DFBDAFHJJGF, KMMHIGNEPFM: true, lNLPANGIKFA.MICMLONKFJF, lNLPANGIKFA.HJAMBANEMFE, lNLPANGIKFA.IGCNNBMKLBP);
			MFAEDABLJDB.HBPIKJMNGKL.interactable = true;
			lNLPANGIKFA.FPGEFLMBLHH.AMKNLFKIFDO(PEJCAMCAJGM.eEmbattleDragEnd);
			return true;
		}
		if (flag && DCAPJGFNDFA.HBHJPAJAFIH != lNLPANGIKFA.HBHJPAJAFIH)
		{
			if (DCAPJGFNDFA.FJLPDJOIEAI != FJLPDJOIEAI)
			{
				MAPCDLECFFL();
				return false;
			}
			if (HJFMENFKGKH(IHCHOJFOAAJ, out var DCAPJGFNDFA3) || PFCCBEJNKFI(IHCHOJFOAAJ, out DCAPJGFNDFA3))
			{
				MAPCDLECFFL();
				return false;
			}
		}
		if (GPLOKMPJGPF(GLMHFKJLMDP, lNLPANGIKFA.IHCHOJFOAAJ) && !flag)
		{
			PDOCNHDPILG.CBBIHBMBHCF(HOMJKCMHFCE.OEFJKLGKDEC(903136));
			return false;
		}
		if (flag & DFFDBENJFJD)
		{
			LNLPANGIKFA lNLPANGIKFA4 = DCAPJGFNDFA;
			if (lNLPANGIKFA4.JLKKIELGBJL && !lNLPANGIKFA.BBPNINNIFDD(GLMHFKJLMDP))
			{
				EFLBNCAACIO();
				return false;
			}
			lNLPANGIKFA.EDMBNADCAFE(lNLPANGIKFA4);
			DCCPMELKBOB((uint)lNLPANGIKFA.GLMHFKJLMDP);
			lNLPANGIKFA4.FPGEFLMBLHH.MPCNKJNKGOL(lNLPANGIKFA4.IHCHOJFOAAJ, lNLPANGIKFA4.GLMHFKJLMDP, lNLPANGIKFA4.GEHDGIPELJC, lNLPANGIKFA4.EGPCDADEGAM, lNLPANGIKFA4.HBHJPAJAFIH, lNLPANGIKFA4.LLKOLAIIBDB, lNLPANGIKFA4.FJLPDJOIEAI, 0f, lNLPANGIKFA.CPEAKGBLDIJ, lNLPANGIKFA4.DFBDAFHJJGF, KMMHIGNEPFM: true, lNLPANGIKFA4.MICMLONKFJF, lNLPANGIKFA4.HJAMBANEMFE, lNLPANGIKFA4.IGCNNBMKLBP);
			lNLPANGIKFA.FPGEFLMBLHH.MPCNKJNKGOL(lNLPANGIKFA.IHCHOJFOAAJ, lNLPANGIKFA.GLMHFKJLMDP, lNLPANGIKFA.GEHDGIPELJC, lNLPANGIKFA.EGPCDADEGAM, lNLPANGIKFA.HBHJPAJAFIH, lNLPANGIKFA.LLKOLAIIBDB, lNLPANGIKFA.FJLPDJOIEAI, 0f, lNLPANGIKFA.CPEAKGBLDIJ, lNLPANGIKFA4.DFBDAFHJJGF, KMMHIGNEPFM: true, lNLPANGIKFA4.MICMLONKFJF, lNLPANGIKFA4.HJAMBANEMFE, lNLPANGIKFA.IGCNNBMKLBP);
		}
		else
		{
			if (lNLPANGIKFA.IHCHOJFOAAJ != 0)
			{
				lNLPANGIKFA.CPEAKGBLDIJ = 0;
				if (lNLPANGIKFA.GLMHFKJLMDP != GLMHFKJLMDP)
				{
					FJHDOAJHAKI((uint)lNLPANGIKFA.GLMHFKJLMDP);
				}
			}
			lNLPANGIKFA.IHCHOJFOAAJ = IHCHOJFOAAJ;
			lNLPANGIKFA.FJLPDJOIEAI = FJLPDJOIEAI;
			lNLPANGIKFA.IGCNNBMKLBP = ONOEEAHGIKL;
			lNLPANGIKFA.GLMHFKJLMDP = GLMHFKJLMDP;
			lNLPANGIKFA.NDNPCHBCIEB = HOMJKCMHFCE.JCJLGIDCOMG(GLMHFKJLMDP).NNEPIGDNEGL;
			lNLPANGIKFA.BDCDGEHFBAO = BDCDGEHFBAO;
			lNLPANGIKFA.EGPCDADEGAM = EGPCDADEGAM;
			lNLPANGIKFA.DFBDAFHJJGF = BOHJCMEPBHO;
			lNLPANGIKFA.HJAMBANEMFE = JFFCBKFJCGF;
			lNLPANGIKFA.MICMLONKFJF = JONOLPJOCKG;
			lNLPANGIKFA.GEHDGIPELJC = MFEDIPDEJIO;
			lNLPANGIKFA.EHOCPACNPBN = JAMMMKEOEMG;
			if (LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(IHCHOJFOAAJ, ignoreEmpty: true) != null)
			{
				lNLPANGIKFA.CPEAKGBLDIJ = IHCHOJFOAAJ;
			}
			if (lNLPANGIKFA.FPGEFLMBLHH == null)
			{
				lNLPANGIKFA.FPGEFLMBLHH = CLJLOGMOKPO();
			}
			lNLPANGIKFA.FPGEFLMBLHH.MPCNKJNKGOL(IHCHOJFOAAJ, GLMHFKJLMDP, MFEDIPDEJIO, EGPCDADEGAM, lNLPANGIKFA.HBHJPAJAFIH, lNLPANGIKFA.LLKOLAIIBDB, FJLPDJOIEAI, 0f, lNLPANGIKFA.CPEAKGBLDIJ, BOHJCMEPBHO, KMMHIGNEPFM: true, lNLPANGIKFA.MICMLONKFJF, JFFCBKFJCGF, ONOEEAHGIKL);
			DCCPMELKBOB((uint)lNLPANGIKFA.GLMHFKJLMDP);
		}
		if (lNLPANGIKFA.JLKKIELGBJL)
		{
			string empty = string.Empty;
			if (FJLPDJOIEAI != 0)
			{
				empty = JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(82202L).NHIJNFCHPLL);
			}
			else
			{
				empty = ((lNLPANGIKFA.CPEAKGBLDIJ <= 0) ? JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(82201L).NHIJNFCHPLL) : JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(82203L).NHIJNFCHPLL));
			}
			PDOCNHDPILG.DLPJCGHFIBL(empty);
		}
		lNLPANGIKFA.FPGEFLMBLHH.AMKNLFKIFDO(PEJCAMCAJGM.eEmbattleDragEnd);
		MFAEDABLJDB.HBPIKJMNGKL.interactable = true;
		return true;
	}

	private void CEFNGHFOPPD()
	{
		if (AFIFFIHBMCI == null)
		{
			AFIFFIHBMCI = AJFFIPEEMKH.IIHMKDNGOAA.parent.GetComponent<UIEmBattlePositionHelper>();
		}
		if (AFIFFIHBMCI != null)
		{
			if (AFIFFIHBMCI.DrawCircle)
			{
				if (!ILFBBAJCBCH)
				{
					IFGLOALKJAM();
				}
				ILFBBAJCBCH = true;
			}
			else
			{
				if (ILFBBAJCBCH)
				{
					KPPHOGAFFFP();
				}
				ILFBBAJCBCH = false;
			}
			if (AFIFFIHBMCI.DrawCenter)
			{
				if (!BKFLHILHEKP)
				{
					OAGGMPGENIB();
				}
				BKFLHILHEKP = true;
			}
			else
			{
				NMBGFPNLNLA();
				BKFLHILHEKP = false;
			}
		}
		if (!JGLNDIIIIOJ())
		{
			FCEKBOCPBGE();
			IOPDGFFJGAK();
		}
	}

	private void JAHCGIECJPA()
	{
		IFIPAOAOFFD = -1;
		HNOIJIAPLAD pLIAKPIMEOB = PENPPFHAHML.PLIAKPIMEOB;
		if (pLIAKPIMEOB != null && pLIAKPIMEOB.NLCEOGLCJCH == 60)
		{
			foreach (ANJGPPHLCLF item in LKPKEOCIFAI.EFFMIGCDADM.GetList())
			{
				foreach (uint item2 in item.FGFDEEDIBAO)
				{
					if (item2 == PENPPFHAHML.PLIAKPIMEOB.BJHIGAPDGBP)
					{
						if (!item.OKOFBOKLICL)
						{
							IFIPAOAOFFD = (int)item.FEEFMPNHIOM;
						}
						break;
					}
				}
			}
		}
		if (IFIPAOAOFFD < 0)
		{
			AJFFIPEEMKH.EALGDHGBHFP.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}

	public void IDPLBNHBINH(bool NGGAGLCLPCC = false)
	{
		DGAFFKNNKAC.OOBMAFNFHCM(NGGAGLCLPCC);
		if (PENPPFHAHML.LHOCMAKAKIC)
		{
			GCIIHOAGMHH.OOBMAFNFHCM(NGGAGLCLPCC);
		}
		HCLGHIJEOGA.OOBMAFNFHCM(NGGAGLCLPCC);
	}

	[CompilerGenerated]
	private void DEFGAFHPFID(object BPHHALPPCME)
	{
		Singleton<JIHMNDGPNMF>.Instance.FAFMDKNLKKH("UICommonFramework/ComChrChangeDialog.prefab", (string LOFOELMBDBM, UnityEngine.Object BPNAMLNEDMJ, object DMLAAAJAFLL) =>
		{
			GameObject gameObject = (GameObject)BPNAMLNEDMJ;
			gameObject.transform.SetParent(KMJIHGABOMM, worldPositionStays: false);
			gameObject.transform.SetSiblingIndex(Mathf.Max(0, KMJIHGABOMM.childCount - 1));
			LNCHIOOMOIC = new HIPCNHAJGAI(gameObject, this);
			LNCHIOOMOIC.FAGHHFMMNLH();
			LNCHIOOMOIC.HEIOIBOCHLK();
		});
		GAIOIGJDCKD();
	}

	private List<PHKICOOEBGF> OCEMPOPCBMH()
	{
		JEABFLKNFOD.Clear();
		foreach (LNLPANGIKFA item in NCLGCMHLNNA)
		{
			if (item.IHCHOJFOAAJ > 0 && !item.OJHDNPCFBLE && !item.PMHIKONEIMB)
			{
				PHKICOOEBGF pHKICOOEBGF = new PHKICOOEBGF();
				pHKICOOEBGF.KOPEKKOAHAD = item.IHCHOJFOAAJ;
				pHKICOOEBGF.ALHBKKJKIEO = (uint)item.HBHJPAJAFIH;
				pHKICOOEBGF.FJLPDJOIEAI = item.FJLPDJOIEAI;
				pHKICOOEBGF.DIPNODLMGND = item.DFBDAFHJJGF;
				pHKICOOEBGF.JKBPCECFFCO = item.MICMLONKFJF;
				pHKICOOEBGF.IGCNNBMKLBP = item.IGCNNBMKLBP;
				JEABFLKNFOD.Add(pHKICOOEBGF);
			}
		}
		return JEABFLKNFOD;
	}

	public virtual bool JMAENECPICF(int GLMHFKJLMDP, ulong FJLPDJOIEAI, uint AOLAEOOEIGF)
	{
		LNLPANGIKFA lNLPANGIKFA = MKHLOGLFHHO(MINOJGHKJKJ);
		if (lNLPANGIKFA == null)
		{
			return false;
		}
		if (lNLPANGIKFA.IHCHOJFOAAJ == GLMHFKJLMDP && lNLPANGIKFA.FJLPDJOIEAI == FJLPDJOIEAI)
		{
			return lNLPANGIKFA.MICMLONKFJF == AOLAEOOEIGF;
		}
		return false;
	}

	[CompilerGenerated]
	private void ECBNEHFPFMP()
	{
		FCFOFBFAFKK.GNIONKMLMDA(MINOJGHKJKJ);
		LAPJKEEMGFK();
		OOBMAFNFHCM();
	}

	protected virtual void HOCNMPINABH(int GLMHFKJLMDP, ulong FJLPDJOIEAI, uint ELGENKOHANO = 0u, IGCNNBMKLBP ONOEEAHGIKL = default(IGCNNBMKLBP))
	{
		if (PENPPFHAHML.HNJIBCAJCLP || DGAFFKNNKAC == null)
		{
			return;
		}
		foreach (HCNKHJLGEFJ value in FCJNLCAOIJD.Values)
		{
			value.OCJHPGDFPFE(IMBDBDFDNLH: false);
		}
		GCGBHHKAGEM DCAPJGFNDFA2;
		if (DGAFFKNNKAC.MKGFFKFFPMO(GLMHFKJLMDP, FJLPDJOIEAI, out var DCAPJGFNDFA))
		{
			KGADIKBCIMD = DCAPJGFNDFA;
		}
		else if (HCLGHIJEOGA.MKGFFKFFPMO(GLMHFKJLMDP, FJLPDJOIEAI, ELGENKOHANO, ONOEEAHGIKL, out DCAPJGFNDFA2))
		{
			KGADIKBCIMD = DCAPJGFNDFA2;
		}
		else
		{
			KGADIKBCIMD = null;
		}
		IKEIIOLONAE(KGADIKBCIMD != null, KGADIKBCIMD);
	}

	public void LGNDDDBNLPA(bool FMDHHEJLPML)
	{
		if (FCOAIIHFEFJ == DMMKAGLKBOI.Assist)
		{
			AJFFIPEEMKH.GEDNALDJBBI.text = HOMJKCMHFCE.OEFJKLGKDEC(80086);
		}
		else if (FCOAIIHFEFJ == DMMKAGLKBOI.Gun)
		{
			if (Singleton<GNFEOOODKEA>.Instance.JOIJGKFKFPE == 0)
			{
				AJFFIPEEMKH.GEDNALDJBBI.text = HOMJKCMHFCE.OEFJKLGKDEC(80086);
			}
			else
			{
				AJFFIPEEMKH.GEDNALDJBBI.text = HOMJKCMHFCE.OEFJKLGKDEC(620033);
			}
		}
		else
		{
			AJFFIPEEMKH.GEDNALDJBBI.text = HOMJKCMHFCE.OEFJKLGKDEC(80086);
		}
		AJFFIPEEMKH.INKOJINOKNI.gameObject.SetActive(FMDHHEJLPML);
	}

	private static GameObject APONONBDIPO(string OICLNGFHCKK, bool PKMOINEKCNC = true)
	{
		if (!LNAIAFCHFIA.TryGetValue(OICLNGFHCKK, out var value))
		{
			value = Singleton<JIHMNDGPNMF>.Instance.FEFGPJKFHJM(OICLNGFHCKK, PKMOINEKCNC);
			LNAIAFCHFIA.Add(OICLNGFHCKK, value);
		}
		return value;
	}

	private void FMEKGNIDOGK()
	{
		IDIFDAKBCOE = Camera.main;
		FCEKBOCPBGE();
		EGAEMBIOCOK = new Dictionary<uint, PLHPEFFEPIB>();
		NKJPMHMAPAL = new List<PLHPEFFEPIB>();
	}

	private void PGCDAOHKLNO()
	{
		using (Dictionary<int, LuaBindingNew>.Enumerator enumerator = AJFFIPEEMKH.IEAOHAFPBIF.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				OFPEAACGMPK oFPEAACGMPK = new OFPEAACGMPK();
				oFPEAACGMPK._003C_003E4__this = this;
				oFPEAACGMPK.kv = enumerator.Current;
				PEPKPFECFDH CS_0024_003C_003E8__locals12 = new PEPKPFECFDH();
				CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals1 = oFPEAACGMPK;
				CS_0024_003C_003E8__locals12.tab = CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals1.kv.Value.gameObject.GetComponent<GFButton>();
				CS_0024_003C_003E8__locals12.tab.onClick.AddListener(() =>
				{
					CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals1._003C_003E4__this.AGOBNHMKEHJ(CS_0024_003C_003E8__locals12.CS_0024_003C_003E8__locals1.kv.Key, CS_0024_003C_003E8__locals12.tab);
				});
			}
		}
		AJFFIPEEMKH.IEAOHAFPBIF.get_Item(0).gameObject.GetComponent<GFButton>().interactable = false;
		if (AJFFIPEEMKH.HOCMIENODGB.Count > 0)
		{
			using (Dictionary<uint, LuaBindingNew>.Enumerator enumerator2 = AJFFIPEEMKH.HOCMIENODGB.GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					JHBFKKBJOLJ jHBFKKBJOLJ = new JHBFKKBJOLJ();
					jHBFKKBJOLJ._003C_003E4__this = this;
					jHBFKKBJOLJ.kv = enumerator2.Current;
					CECHMOLJAJG CS_0024_003C_003E8__locals15 = new CECHMOLJAJG();
					CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals2 = jHBFKKBJOLJ;
					CS_0024_003C_003E8__locals15.tab = CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals2.kv.Value.GetComponent<GFButton>();
					CS_0024_003C_003E8__locals15.tab.onClick.AddListener(() =>
					{
						CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals2._003C_003E4__this.FKHMBBBNLLG((int)CS_0024_003C_003E8__locals15.CS_0024_003C_003E8__locals2.kv.Key, CS_0024_003C_003E8__locals15.tab);
					});
				}
			}
			AJFFIPEEMKH.HOCMIENODGB.get_Item(0u).GetComponent<GFButton>().interactable = false;
		}
		if (PENPPFHAHML.LHOCMAKAKIC)
		{
			if (AJFFIPEEMKH.HOCMIENODGB.Count > 0)
			{
				AJFFIPEEMKH.PADFGKGDEJN.text = HOMJKCMHFCE.OEFJKLGKDEC(392005);
				AJFFIPEEMKH.PADFGKGDEJN.gameObject.SetActive(FCOAIIHFEFJ == DMMKAGLKBOI.Robot);
				{
					foreach (KeyValuePair<uint, LuaBindingNew> item in AJFFIPEEMKH.HOCMIENODGB)
					{
						item.Value.gameObject.SetActive(FCOAIIHFEFJ != DMMKAGLKBOI.Robot);
					}
					return;
				}
			}
			AJFFIPEEMKH.PADFGKGDEJN.gameObject.SetActive(value: true);
			AJFFIPEEMKH.PADFGKGDEJN.text = HOMJKCMHFCE.OEFJKLGKDEC((FCOAIIHFEFJ == DMMKAGLKBOI.Robot) ? 392005 : 80324);
		}
		else if (AJFFIPEEMKH.HOCMIENODGB.Count == 0)
		{
			AJFFIPEEMKH.PADFGKGDEJN.gameObject.SetActive(value: true);
			AJFFIPEEMKH.PADFGKGDEJN.text = HOMJKCMHFCE.OEFJKLGKDEC(80324);
		}
		else
		{
			AJFFIPEEMKH.PADFGKGDEJN.gameObject.SetActive(value: false);
		}
	}

	public void GHIAJBACIMI(List<int> GNCIPBELLEF, bool LFFFBGJMBKC)
	{
		List<GCGBHHKAGEM> list = global::CBJBMMNFNCJ<List<GCGBHHKAGEM>>.BPNNBLKPKGL();
		list.Clear();
		if (GNCIPBELLEF.Count == 0)
		{
			DGAFFKNNKAC.MGDEFMAFCGO(Math.Min(NCLGCMHLNNA.Count, DEBHCMFFEKL), list, new List<int>());
		}
		else
		{
			list.Clear();
			int num = 0;
			foreach (int item in GNCIPBELLEF)
			{
				if (num >= DEBHCMFFEKL)
				{
					break;
				}
				DGAFFKNNKAC.PKBHFINDGGO(item, list);
				num++;
			}
			List<int> list2 = global::CBJBMMNFNCJ<List<int>>.BPNNBLKPKGL();
			list2.Clear();
			foreach (GCGBHHKAGEM item2 in list)
			{
				list2.Add(item2.GLMHFKJLMDP);
			}
			int num2 = Math.Min(NCLGCMHLNNA.Count, DEBHCMFFEKL);
			DGAFFKNNKAC.MGDEFMAFCGO(Math.Max(0, num2 - list2.Count), list, list2);
			global::CBJBMMNFNCJ<List<int>>.ReleaseGlobal(list2);
		}
		int num3 = list.Count;
		for (int i = 0; i < NCLGCMHLNNA.Count; i++)
		{
			LNLPANGIKFA lNLPANGIKFA = NCLGCMHLNNA.get_Item(i);
			if (num3 > 0 && KOHCPMHJMFD(lNLPANGIKFA, LFFFBGJMBKC))
			{
				num3--;
				OBAPLCGPDEO(lNLPANGIKFA.HBHJPAJAFIH, KOIOGLNOFPH: true);
			}
		}
		for (int j = 0; j < NCLGCMHLNNA.Count; j++)
		{
			if (NLCBPKHBLHF() >= DEBHCMFFEKL)
			{
				continue;
			}
			if (j >= list.Count)
			{
				break;
			}
			LNLPANGIKFA lNLPANGIKFA2 = NCLGCMHLNNA.get_Item(j);
			if (lNLPANGIKFA2.IHCHOJFOAAJ <= 0)
			{
				LLNGOHPKOHI(DGAFFKNNKAC.OPPFBBOPKHN, lNLPANGIKFA2, list.get_Item(j).IHCHOJFOAAJ, list.get_Item(j).FJLPDJOIEAI, 0u, list.get_Item(j).IGCNNBMKLBP);
				if (lNLPANGIKFA2.FPGEFLMBLHH != null)
				{
					BANAOAKBHNH(lNLPANGIKFA2.FPGEFLMBLHH);
					lNLPANGIKFA2.FPGEFLMBLHH = null;
				}
				ACABMPJGECD aCABMPJGECD = CLJLOGMOKPO();
				aCABMPJGECD.MPCNKJNKGOL(lNLPANGIKFA2.IHCHOJFOAAJ, lNLPANGIKFA2.GLMHFKJLMDP, lNLPANGIKFA2.GEHDGIPELJC, lNLPANGIKFA2.EGPCDADEGAM, lNLPANGIKFA2.HBHJPAJAFIH, lNLPANGIKFA2.LLKOLAIIBDB, lNLPANGIKFA2.FJLPDJOIEAI, 0f, 0, lNLPANGIKFA2.DFBDAFHJJGF, KMMHIGNEPFM: true, lNLPANGIKFA2.MICMLONKFJF, lNLPANGIKFA2.HJAMBANEMFE, lNLPANGIKFA2.IGCNNBMKLBP);
				lNLPANGIKFA2.FPGEFLMBLHH = aCABMPJGECD;
			}
		}
		CPODLIKLGIK(IMBDBDFDNLH: true);
		HMLKCGLLNCM();
		OOBMAFNFHCM();
		global::CBJBMMNFNCJ<List<GCGBHHKAGEM>>.ReleaseGlobal(list);
	}

	[CompilerGenerated]
	private void CNHAPJBBMEM(string LOFOELMBDBM, UnityEngine.Object BPNAMLNEDMJ, object DMLAAAJAFLL)
	{
		GameObject gameObject = (GameObject)BPNAMLNEDMJ;
		gameObject.transform.SetParent(KMJIHGABOMM, worldPositionStays: false);
		gameObject.transform.SetSiblingIndex(Mathf.Max(0, KMJIHGABOMM.childCount - 1));
		LNCHIOOMOIC = new HIPCNHAJGAI(gameObject, this);
		LNCHIOOMOIC.FAGHHFMMNLH();
		LNCHIOOMOIC.HEIOIBOCHLK();
	}

	public unsafe void JJALNACINIF()
	{
		if (Singleton<KMGAMKPNMOB>.Instance.JCFIAPDFKLH)
		{
			return;
		}
		CINABJCHLJG();
		if (PENPPFHAHML.KBEGIMBKPDA)
		{
			if (PENPPFHAHML.HNJIBCAJCLP)
			{
				MessageBox.FJCKNDEFDKB(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(208L).NHIJNFCHPLL), JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(120065L).NHIJNFCHPLL), MessageBox.MNHIMMPCGOE.eNone, (object obj) =>
				{
					//IL_0002: Invalid comparison between Unknown and I8
					if ((long)/*Error near IL_0004: Stack underflow*/ <= *(long*)4)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*OpCode not supported: DebugBreak*/;
					if (/*Error near IL_000c: Stack underflow*/ < /*Error near IL_000c: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = null;
					_ = 8;
					/*Error: End of method reached without returning.*/;
				}, null, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
				return;
			}
			if (MPJDPPEGLBK == 0)
			{
				IEIAOPLFMOH();
			}
			else
			{
				CAMHGPJMLAK();
			}
			uint num = PENPPFHAHML.GGOAFPJADHM.MKLLINAKHEB;
			int pNMBNOEAHLI = PENPPFHAHML.PNMBNOEAHLI;
			int num2 = LCFLJAHPIIJ();
			int num3 = KCIKPNFPLGJ();
			int num4 = GPBPHLNFCDL();
			int num5 = NKJOHJIMEID();
			if (PENPPFHAHML.OELLAEHCEJC().ANGKMHICAMF().Count == 1)
			{
				num3 = 4;
			}
			if (BNLAPEAJKGB)
			{
				MessageBox.FJCKNDEFDKB(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(208L).NHIJNFCHPLL), JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(120045L).EIMFKKINHMG), MessageBox.MNHIMMPCGOE.eNone, (object obj) =>
				{
					//IL_0002: Invalid comparison between Unknown and I8
					if ((long)/*Error near IL_0004: Stack underflow*/ <= *(long*)4)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*OpCode not supported: DebugBreak*/;
					if (/*Error near IL_000c: Stack underflow*/ < /*Error near IL_000c: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = null;
					_ = 8;
					/*Error: End of method reached without returning.*/;
				}, null, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
			}
			else if (!GMNFJHNMEEA && ((num2 < num && num2 < DGAFFKNNKAC.AHEGANFEODF()) || (num3 < num && num3 < DGAFFKNNKAC.AHEGANFEODF()) || (num4 < pNMBNOEAHLI && num4 < GCIIHOAGMHH.AHEGANFEODF()) || (num5 < pNMBNOEAHLI && num5 < GCIIHOAGMHH.AHEGANFEODF())))
			{
				MessageBox.FJCKNDEFDKB(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(208L).NHIJNFCHPLL), JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(120046L).NHIJNFCHPLL), MessageBox.MNHIMMPCGOE.eNone, (object obj) =>
				{
					//IL_0002: Invalid comparison between Unknown and I8
					if ((long)/*Error near IL_0004: Stack underflow*/ <= *(long*)4)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*OpCode not supported: DebugBreak*/;
					if (/*Error near IL_000c: Stack underflow*/ < /*Error near IL_000c: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					_ = null;
					_ = 8;
					/*Error: End of method reached without returning.*/;
				}, null, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
			}
			else
			{
				Singleton<FBMILMFLJFI>.Instance.JAAAAOADMHP(KLPOLAPCBLG: false);
			}
		}
		else
		{
			Singleton<KMGAMKPNMOB>.Instance.DOPNCIPADBF = KMGAMKPNMOB.PLIILEOILEA.OnAutoOff;
			FBNCONGEAON.KMBGOFAPDND kMBGOFAPDND = FBNCONGEAON.KMBGOFAPDND.NormalBattle;
			if (JPAPDACHEFJ != null && JPAPDACHEFJ.MCDPOOHIEMG())
			{
				kMBGOFAPDND = FBNCONGEAON.KMBGOFAPDND.Pvp;
			}
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.BattleSettingPanel, new object[2] { kMBGOFAPDND, false }, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		}
	}

	private void DFCKMKBPJIJ()
	{
		if (PENPPFHAHML.PLIAKPIMEOB.PAPJDGEPNMB == 20)
		{
			ScrollListChild component = AJFFIPEEMKH.BOKLLDACKGA.GetComponent<ScrollListChild>();
			GameObject gameObject = UnityEngine.Object.Instantiate(component.childItem.gameObject, component.transform);
			AJFFIPEEMKH.PHKCJJAABLA = new ILJEJFFHHDF(FNALHCEELGE: true, gameObject.transform, Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.PAPJDGEPNMB);
			AJFFIPEEMKH.JHENICPLJKJ.gameObject.SetActive(value: false);
		}
	}

	private void DHDOCBCHOHP(bool NINHIAKHIOK = false)
	{
		for (int i = 0; i < NCLGCMHLNNA.Count; i++)
		{
			LNLPANGIKFA lNLPANGIKFA = NCLGCMHLNNA.get_Item(i);
			if (lNLPANGIKFA.IHCHOJFOAAJ <= 0)
			{
				continue;
			}
			if (lNLPANGIKFA.FPGEFLMBLHH == null)
			{
				lNLPANGIKFA.IHCHOJFOAAJ = 0;
				Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object BPHHALPPCME) =>
				{
					DGAFFKNNKAC.OOBMAFNFHCM();
					if (PENPPFHAHML.LHOCMAKAKIC)
					{
						GCIIHOAGMHH.OOBMAFNFHCM();
					}
				});
				continue;
			}
			if (lNLPANGIKFA.OJHDNPCFBLE)
			{
				if (lNLPANGIKFA.MKBACBHADCP | NINHIAKHIOK)
				{
					lNLPANGIKFA.FPGEFLMBLHH.HFOAJBCBECL(lNLPANGIKFA.IHCHOJFOAAJ, lNLPANGIKFA.LFCGFHACPDA, lNLPANGIKFA.HBHJPAJAFIH, lNLPANGIKFA.LLKOLAIIBDB, lNLPANGIKFA.FJLPDJOIEAI);
					lNLPANGIKFA.MKBACBHADCP = false;
				}
			}
			else if (lNLPANGIKFA.MKBACBHADCP | NINHIAKHIOK)
			{
				lNLPANGIKFA.FPGEFLMBLHH.MPCNKJNKGOL(lNLPANGIKFA.IHCHOJFOAAJ, lNLPANGIKFA.GLMHFKJLMDP, lNLPANGIKFA.GEHDGIPELJC, lNLPANGIKFA.EGPCDADEGAM, lNLPANGIKFA.HBHJPAJAFIH, lNLPANGIKFA.LLKOLAIIBDB, lNLPANGIKFA.FJLPDJOIEAI, 0f, lNLPANGIKFA.CPEAKGBLDIJ, lNLPANGIKFA.DFBDAFHJJGF, KMMHIGNEPFM: true, lNLPANGIKFA.MICMLONKFJF, lNLPANGIKFA.HJAMBANEMFE, lNLPANGIKFA.IGCNNBMKLBP);
				lNLPANGIKFA.MKBACBHADCP = false;
			}
			lNLPANGIKFA.FPGEFLMBLHH.FCHGPGONDMM(IMBDBDFDNLH: true);
			lNLPANGIKFA.FPGEFLMBLHH.OCJHPGDFPFE(IMBDBDFDNLH: false);
		}
	}

	public void BDOBNGJPOMN(uint ENNCNOEPDDH, bool OJHDNPCFBLE = false)
	{
		LAPJKEEMGFK(ENNCNOEPDDH, OJHDNPCFBLE);
	}

	private bool PFCCBEJNKFI(int GLMHFKJLMDP, out LNLPANGIKFA DCAPJGFNDFA)
	{
		HAGAKAADOFL dataById = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(GLMHFKJLMDP, ignoreEmpty: true);
		if (dataById != null)
		{
			foreach (LNLPANGIKFA item in NCLGCMHLNNA)
			{
				if (item.IHCHOJFOAAJ != 0 && item.IHCHOJFOAAJ == dataById.PMFHNCIIDAG)
				{
					DCAPJGFNDFA = item;
					return true;
				}
			}
		}
		DCAPJGFNDFA = null;
		return false;
	}

	protected virtual void LJPJKGKKLBB(GameObject BPNAMLNEDMJ)
	{
		CINABJCHLJG();
		if (MPJDPPEGLBK == 0)
		{
			IEIAOPLFMOH();
		}
		else
		{
			CAMHGPJMLAK();
		}
		uint num = PENPPFHAHML.GGOAFPJADHM.GOKDDDMLBPM;
		int num2 = LCFLJAHPIIJ();
		int num3 = KCIKPNFPLGJ();
		BAIDMOMKNHK bAIDMOMKNHK = PENPPFHAHML.OELLAEHCEJC();
		if (bAIDMOMKNHK.ANGKMHICAMF().Count == 1)
		{
			num3 = 4;
		}
		if ((GMNFJHNMEEA || CJNOPPHIDLM) && (num2 == 0 || num3 == 0))
		{
			if (bAIDMOMKNHK.ANGKMHICAMF().Count == 1)
			{
				PDOCNHDPILG.DLPJCGHFIBL(string.Format(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(120082L).NHIJNFCHPLL), num));
			}
			else
			{
				PDOCNHDPILG.DLPJCGHFIBL(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(120083L).NHIJNFCHPLL));
			}
			return;
		}
		uint num4 = PENPPFHAHML.GGOAFPJADHM.MKLLINAKHEB;
		int pNMBNOEAHLI = PENPPFHAHML.PNMBNOEAHLI;
		int num5 = GPBPHLNFCDL();
		int num6 = NKJOHJIMEID();
		if (GMNFJHNMEEA && ((num2 < num4 && num2 < DGAFFKNNKAC.AHEGANFEODF()) || (num3 < num4 && num3 < DGAFFKNNKAC.AHEGANFEODF()) || (num5 < pNMBNOEAHLI && num5 < GCIIHOAGMHH.AHEGANFEODF()) || (num6 < pNMBNOEAHLI && num6 < GCIIHOAGMHH.AHEGANFEODF())))
		{
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(208), JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(120084L).NHIJNFCHPLL), MessageBox.MNHIMMPCGOE.eNone, (object BPHHALPPCME) =>
			{
				JINPDLCPGDD();
				if (PENPPFHAHML.PLIAKPIMEOB.NLCEOGLCJCH != 35)
				{
					if (PENPPFHAHML.HDMBMMMJEOP)
					{
						HBINEAKOOGO hBINEAKOOGO2 = Singleton<CPODIFCBKBB>.Instance.KEOHCGODJBM(OCIEHHIFJED.PVP);
						if (hBINEAKOOGO2 != null)
						{
							if (hBINEAKOOGO2.CHKKFHNDLNA == null)
							{
								hBINEAKOOGO2.CHKKFHNDLNA = new OFAAPLHFEKM();
							}
							hBINEAKOOGO2.CHKKFHNDLNA.NAPAONNHNJG.Clear();
							foreach (PHKICOOEBGF item in NIBHHJICDIO)
							{
								hBINEAKOOGO2.CHKKFHNDLNA.NAPAONNHNJG.Add((uint)item.KOPEKKOAHAD);
							}
							hBINEAKOOGO2.CHKKFHNDLNA.PDBNBPEHBMK.Clear();
							foreach (uint item2 in JKAFAFAGDFJ)
							{
								hBINEAKOOGO2.CHKKFHNDLNA.PDBNBPEHBMK.Add(item2);
							}
						}
						Singleton<CPODIFCBKBB>.Instance.PEHPOAFBEEE(6u, (int FBALCCPOKGO) =>
						{
							if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
							{
								/*Error: Invalid branch target*/;
							}
							if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
							{
								/*Error: Invalid branch target*/;
							}
							/*Error near IL_0005: Metadata token must be either a methoddef, memberref or methodspec*/;
						});
					}
					else
					{
						Singleton<IPEDFCLPJCD>.Instance.GJFKMIBECAC(NIBHHJICDIO.ToArray(), ENCNOEENGEE.ToArray(), JKAFAFAGDFJ, JFAMPNGNJIL, IIMCINGNHJA.ToArray(), JAOEFIAAOBE.ToArray(), PENPPFHAHML.HEEEHILNFCA, (int FBALCCPOKGO) =>
						{
							if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
							{
								/*Error: Invalid branch target*/;
							}
							if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
							{
								/*Error: Invalid branch target*/;
							}
							/*Error near IL_0005: Metadata token must be either a methoddef, memberref or methodspec*/;
						});
					}
				}
			}, null, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
			return;
		}
		JINPDLCPGDD();
		if (PENPPFHAHML.PLIAKPIMEOB.NLCEOGLCJCH == 35)
		{
			return;
		}
		if (PENPPFHAHML.HDMBMMMJEOP)
		{
			HBINEAKOOGO hBINEAKOOGO = Singleton<CPODIFCBKBB>.Instance.KEOHCGODJBM(OCIEHHIFJED.PVP);
			if (hBINEAKOOGO != null)
			{
				if (hBINEAKOOGO.CHKKFHNDLNA == null)
				{
					hBINEAKOOGO.CHKKFHNDLNA = new OFAAPLHFEKM();
				}
				hBINEAKOOGO.CHKKFHNDLNA.NAPAONNHNJG.Clear();
				foreach (PHKICOOEBGF item3 in NIBHHJICDIO)
				{
					hBINEAKOOGO.CHKKFHNDLNA.NAPAONNHNJG.Add((uint)item3.KOPEKKOAHAD);
				}
				hBINEAKOOGO.CHKKFHNDLNA.PDBNBPEHBMK.Clear();
				foreach (uint item4 in JKAFAFAGDFJ)
				{
					hBINEAKOOGO.CHKKFHNDLNA.PDBNBPEHBMK.Add(item4);
				}
			}
			Singleton<CPODIFCBKBB>.Instance.PEHPOAFBEEE(6u, (int FBALCCPOKGO) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0005: Metadata token must be either a methoddef, memberref or methodspec*/;
			});
			return;
		}
		Singleton<IPEDFCLPJCD>.Instance.GJFKMIBECAC(NIBHHJICDIO.ToArray(), ENCNOEENGEE.ToArray(), JKAFAFAGDFJ, JFAMPNGNJIL, IIMCINGNHJA.ToArray(), JAOEFIAAOBE.ToArray(), PENPPFHAHML.HEEEHILNFCA, (int FBALCCPOKGO) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0005: Metadata token must be either a methoddef, memberref or methodspec*/;
		});
	}

	[CompilerGenerated]
	private void ONCHFNFELGN(object MDLJCPCEJCM)
	{
		if (AJFFIPEEMKH != null)
		{
			AJFFIPEEMKH.FLJBBMABMHJ.FPNPPHIPMGF(ECACABAAFDJ: false);
		}
	}

	private void DAEICLCBOLF(DNJBEJGCEKM IHIJNGMLPPK)
	{
		NCNLJOAEJGK jCMPGFFGENB = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE((uint)IHIJNGMLPPK.PGLIFEADPLM);
		FCFOFBFAFKK.PFOGHCAEHNK(jCMPGFFGENB);
	}

	protected virtual void ILHILLEGCJP()
	{
		int iMBDBDFDNLH = NLCBPKHBLHF();
		AJFFIPEEMKH.LLCDKMJCHKM(iMBDBDFDNLH, DEBHCMFFEKL);
		if (PENPPFHAHML.LHOCMAKAKIC)
		{
			int iMBDBDFDNLH2 = NCICHBABBMM();
			AJFFIPEEMKH.IIPLAFMJNOD(iMBDBDFDNLH2, PENPPFHAHML.PNMBNOEAHLI);
		}
		int num = MCHHAEGHBGA();
		IJFLDNECOFK = num >= 1;
		AJFFIPEEMKH.FNNENDMMMBB(num, FABJPOBKGDI.NNMKCDLDDPD());
		BIMGIGOCCDB();
		KCLEFFMJONK();
	}

	private void FOMOALEOMNH()
	{
		if (!PENPPFHAHML.KBEGIMBKPDA)
		{
			return;
		}
		if (PENPPFHAHML.HDMBMMMJEOP)
		{
			HBINEAKOOGO hBINEAKOOGO = Singleton<CPODIFCBKBB>.Instance.KEOHCGODJBM(OCIEHHIFJED.PVP);
			if (hBINEAKOOGO == null || hBINEAKOOGO.CHKKFHNDLNA == null || hBINEAKOOGO.CHKKFHNDLNA.NAPAONNHNJG.Count == 0)
			{
				return;
			}
			int num = 0;
			{
				foreach (LNLPANGIKFA item in EMKKLELDHFK)
				{
					_ = item;
					if (hBINEAKOOGO.CHKKFHNDLNA.NAPAONNHNJG.Length > num)
					{
						uint num2 = hBINEAKOOGO.CHKKFHNDLNA.NAPAONNHNJG[num];
						uint num3 = Singleton<GNFEOOODKEA>.Instance.HGNANBPOLMB(num2);
						PADIJJLGCGB.get_Item(num).IHCHOJFOAAJ = (int)num3;
						PADIJJLGCGB.get_Item(num).GLMHFKJLMDP = (int)num3;
						if (DGAFFKNNKAC.MKGFFKFFPMO((int)num2, 0uL, out var DCAPJGFNDFA))
						{
							PADIJJLGCGB.get_Item(num).EGPCDADEGAM = DCAPJGFNDFA.EGPCDADEGAM;
							PADIJJLGCGB.get_Item(num).BDCDGEHFBAO = DCAPJGFNDFA.BDCDGEHFBAO;
						}
					}
					num++;
				}
				return;
			}
		}
		RepeatedField<PJHLFNAAOBA> repeatedField = Singleton<IPEDFCLPJCD>.Instance.DEIIEBAEOGC(PENPPFHAHML.HEEEHILNFCA);
		if (repeatedField == null || repeatedField.Count == 0)
		{
			return;
		}
		int num4 = 0;
		int num5 = 0;
		PJHLFNAAOBA pJHLFNAAOBA = repeatedField[0];
		foreach (LNLPANGIKFA item2 in EMKKLELDHFK)
		{
			if (item2.OJHDNPCFBLE)
			{
				PADIJJLGCGB.get_Item(num4).IHCHOJFOAAJ = (int)pJHLFNAAOBA.BGHMOLPLDNJ[num5];
				PADIJJLGCGB.get_Item(num4).LFCGFHACPDA = (int)pJHLFNAAOBA.BGHMOLPLDNJ[num5];
				if ((int)pJHLFNAAOBA.BGHMOLPLDNJ[num5] > 0)
				{
					GFBJIPDOHNA gFBJIPDOHNA = ICAIFKFPPEI((int)pJHLFNAAOBA.BGHMOLPLDNJ[num5], num4, 0);
					if (gFBJIPDOHNA != null)
					{
						PADIJJLGCGB.get_Item(num4).FJLPDJOIEAI = gFBJIPDOHNA.EEKPIJAHOFK;
					}
				}
				num5++;
			}
			else if (pJHLFNAAOBA.ICKCIKBMBGB.Length > num4)
			{
				uint gLMHFKJLMDP = pJHLFNAAOBA.ICKCIKBMBGB[num4];
				uint num6 = Singleton<GNFEOOODKEA>.Instance.HGNANBPOLMB(gLMHFKJLMDP);
				PADIJJLGCGB.get_Item(num4).IHCHOJFOAAJ = (int)num6;
				PADIJJLGCGB.get_Item(num4).GLMHFKJLMDP = (int)num6;
				if (DGAFFKNNKAC.MKGFFKFFPMO((int)pJHLFNAAOBA.ICKCIKBMBGB[num4], 0uL, out var DCAPJGFNDFA2))
				{
					PADIJJLGCGB.get_Item(num4).EGPCDADEGAM = DCAPJGFNDFA2.EGPCDADEGAM;
					PADIJJLGCGB.get_Item(num4).BDCDGEHFBAO = DCAPJGFNDFA2.BDCDGEHFBAO;
				}
			}
			num4++;
		}
		if (repeatedField.Count <= 1)
		{
			return;
		}
		num4 = 0;
		num5 = 0;
		PJHLFNAAOBA pJHLFNAAOBA2 = repeatedField[1];
		foreach (LNLPANGIKFA item3 in HEKJBCKJJDH)
		{
			if (item3.OJHDNPCFBLE)
			{
				FDDIOPOIOBJ.get_Item(num4).IHCHOJFOAAJ = (int)pJHLFNAAOBA2.BGHMOLPLDNJ[num5];
				FDDIOPOIOBJ.get_Item(num4).LFCGFHACPDA = (int)pJHLFNAAOBA2.BGHMOLPLDNJ[num5];
				if ((int)pJHLFNAAOBA2.BGHMOLPLDNJ[num5] > 0)
				{
					GFBJIPDOHNA gFBJIPDOHNA2 = ICAIFKFPPEI((int)pJHLFNAAOBA2.BGHMOLPLDNJ[num5], num4, 1);
					if (gFBJIPDOHNA2 != null)
					{
						FDDIOPOIOBJ.get_Item(num4).FJLPDJOIEAI = gFBJIPDOHNA2.EEKPIJAHOFK;
					}
				}
				num5++;
			}
			else if (pJHLFNAAOBA2.ICKCIKBMBGB.Length > num4)
			{
				FDDIOPOIOBJ.get_Item(num4).IHCHOJFOAAJ = (int)pJHLFNAAOBA2.ICKCIKBMBGB[num4];
				FDDIOPOIOBJ.get_Item(num4).GLMHFKJLMDP = (int)pJHLFNAAOBA2.ICKCIKBMBGB[num4];
				if (DGAFFKNNKAC.MKGFFKFFPMO((int)pJHLFNAAOBA2.ICKCIKBMBGB[num4], 0uL, out var DCAPJGFNDFA3))
				{
					FDDIOPOIOBJ.get_Item(num4).EGPCDADEGAM = DCAPJGFNDFA3.EGPCDADEGAM;
				}
			}
			num4++;
		}
	}

	public void CPODLIKLGIK(bool IMBDBDFDNLH)
	{
		DHMEMNBCLEC = IMBDBDFDNLH;
		DGAFFKNNKAC.PPPFDLAENMP(IMBDBDFDNLH);
		HCLGHIJEOGA.PPPFDLAENMP(IMBDBDFDNLH);
		LFPLEHFHLGF();
		GGEPPGBMKLC = IMBDBDFDNLH;
	}

	protected void HMLKCGLLNCM()
	{
		MECFCDPKOPO();
		GGOMABLBJKI();
		KPKKPEFPDAH();
		KNNPKKPIINN();
		EDPMGNNJPON();
	}

	private void PCIMLAOCCFC()
	{
		IDPLBNHBINH();
		LFPLEHFHLGF();
		CPJKGFDEOJI();
	}

	private LHKFBABNPMG OCLAPKFCICL(uint JNIMIONKABO, uint JFDBEBMJNEE, uint GMFDGLLPILG)
	{
		//Discarded unreachable code: IL_002f
		/*Error: Unknown opcode: 0x24*/;
	}

	public static bool FOHIOFKJKEH(long MOOMIHGPCHC, long FMDBNFEIMJH)
	{
		if (MOOMIHGPCHC == FMDBNFEIMJH)
		{
			return true;
		}
		if (GBEKMMPGACI(MOOMIHGPCHC, FMDBNFEIMJH))
		{
			return true;
		}
		if (GBEKMMPGACI(FMDBNFEIMJH, MOOMIHGPCHC))
		{
			return true;
		}
		return false;
	}

	private void LBAPPJGECKH(bool JMIBAFKJDJF)
	{
		List<GameObject> list = null;
		int nJLELAOLJLP = 0;
		switch (HCMHFFBNNNK.PGDLMKBBNJK)
		{
		case ECELNMCINFH.Level:
			nJLELAOLJLP = 0;
			break;
		case ECELNMCINFH.Rank:
			nJLELAOLJLP = 1;
			break;
		case ECELNMCINFH.FightingCapacity:
			nJLELAOLJLP = 2;
			break;
		case ECELNMCINFH.EndLessTowerPower:
			nJLELAOLJLP = 3;
			break;
		}
		if (FCOAIIHFEFJ == DMMKAGLKBOI.Gun)
		{
			list = LMIEHIJAOEM;
		}
		else if (FCOAIIHFEFJ == DMMKAGLKBOI.Robot)
		{
			list = MJHPECKHFAB;
		}
		else if (FCOAIIHFEFJ == DMMKAGLKBOI.Assist)
		{
			list = KOCBACDOBDD;
		}
		int num = JEOPCBAFDCF(nJLELAOLJLP, HJFDHILGBKO: false);
		for (int i = 0; i < list.Count; i++)
		{
			GameObject gameObject = list.get_Item(i);
			if (i != num)
			{
				LuaBindingNew component = gameObject.GetComponent<LuaBindingNew>();
				component.GMBACJEEACH<Transform>("mTrans_GrpSel").gameObject.SetActive(value: false);
				component.GMBACJEEACH<Text>("mText_SuitName").color = gameObject.GetComponent<TextImgColor>().BeforeSelected;
			}
			else
			{
				LuaBindingNew component2 = gameObject.GetComponent<LuaBindingNew>();
				component2.GMBACJEEACH<Transform>("mTrans_GrpSel").gameObject.SetActive(value: true);
				component2.GMBACJEEACH<Text>("mText_SuitName").color = gameObject.GetComponent<TextImgColor>().AfterSelected;
			}
		}
		AJFFIPEEMKH.NGHFEJFPHEP.gameObject.SetActive(JMIBAFKJDJF);
		if (LNCHIOOMOIC != null && LNCHIOOMOIC.IKDOEGKNLNA != null)
		{
			if (JMIBAFKJDJF)
			{
				LNCHIOOMOIC.IKDOEGKNLNA.HCFEICIIMAA(AJFFIPEEMKH.NGHFEJFPHEP.gameObject, () =>
				{
					if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					if (122u != 0)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
					{
						/*Error: Invalid branch target*/;
					}
					/*Error near IL_0007: Read out of bounds.*/;
				});
				LNCHIOOMOIC.IKDOEGKNLNA.LJOLGHOCGPA();
			}
			else
			{
				LNCHIOOMOIC.IKDOEGKNLNA.CBJEPAHEAGE();
			}
		}
		if (JMIBAFKJDJF)
		{
			CEIPHGHOONF(NMBFAHLNFFF: false);
			LNCHIOOMOIC?.CEIPHGHOONF(NMBFAHLNFFF: false);
			LBPMHODEKFN?.ILLIIPANEOH();
		}
		else
		{
			CEIPHGHOONF(NMBFAHLNFFF: true);
			LNCHIOOMOIC?.CEIPHGHOONF(NMBFAHLNFFF: true);
			LBPMHODEKFN?.JHPBPHNNDNB();
		}
	}

	protected void EEKLGBFMPKC()
	{
		for (int num = BFPLGMNJOLL.Count - 1; num >= 0; num--)
		{
			if (num > 0)
			{
				for (int num2 = num - 1; num2 >= 0; num2--)
				{
					if (BFPLGMNJOLL.get_Item(num) == BFPLGMNJOLL.get_Item(num2))
					{
						BFPLGMNJOLL.Remove(BFPLGMNJOLL.get_Item(num));
					}
				}
			}
		}
		if (BFPLGMNJOLL.Count > 4)
		{
			for (int i = 4; i < BFPLGMNJOLL.Count; i++)
			{
				BFPLGMNJOLL.RemoveAt(i);
			}
		}
	}

	private void FDJPKAOEJCF(bool JMIBAFKJDJF, HCNKHJLGEFJ DMLAAAJAFLL, HCMEGELGGDA IOMJJOIODFH = null)
	{
		if (PENPPFHAHML.LPOOBBNMKNE != null && PENPPFHAHML.LPOOBBNMKNE.Count > 0)
		{
			return;
		}
		if (!JMIBAFKJDJF)
		{
			foreach (HCNKHJLGEFJ value in FCJNLCAOIJD.Values)
			{
				value.OCJHPGDFPFE(IMBDBDFDNLH: false);
			}
			AJFFIPEEMKH.FLJBBMABMHJ.FPNPPHIPMGF(ECACABAAFDJ: true);
			return;
		}
		HPHKNEEAIHA hPHKNEEAIHA = DMLAAAJAFLL.IOJPEFJHEJM as HPHKNEEAIHA;
		_ = DMLAAAJAFLL.MDOEPDEILIN;
		if (hPHKNEEAIHA != null)
		{
			AJFFIPEEMKH.FLJBBMABMHJ.HBFOAGDOMGN(hPHKNEEAIHA, DMLAAAJAFLL.IOJPEFJHEJM.HPMLIOLJFFH, DMLAAAJAFLL.IOJPEFJHEJM.CBLHHMLLKCE, DMLAAAJAFLL.DEGIHLKPONG, DMLAAAJAFLL);
		}
		else if (IOMJJOIODFH != null)
		{
			AJFFIPEEMKH.FLJBBMABMHJ.HBFOAGDOMGN(IOMJJOIODFH);
		}
		AJFFIPEEMKH.FLJBBMABMHJ.FPNPPHIPMGF(ECACABAAFDJ: true);
		AJFFIPEEMKH.GDPAECIKFNC.gameObject.SetActive(value: true);
		AJFFIPEEMKH.GDPAECIKFNC.transform.GetChild(0);
		GJIAFKHJFOK?.OFCHJEBIIKP();
	}

	[CompilerGenerated]
	private void IEHIFFLKHOO(int NKDBMLMIMMC)
	{
		FHFMKDLFNPH(NKDBMLMIMMC, 2);
	}

	protected void OLHPEPKOHCE(DNJBEJGCEKM IHIJNGMLPPK)
	{
		List<NCNLJOAEJGK> list = IHIJNGMLPPK.PGLIFEADPLM as List<NCNLJOAEJGK>;
		GEDOJPFMCMG gEDOJPFMCMG = IHIJNGMLPPK.NGKDJOAJPGD as GEDOJPFMCMG;
		if (list != null && list.Count > 1)
		{
			BOBFNLLPMAB().FJCKNDEFDKB(gEDOJPFMCMG, list, (gEDOJPFMCMG.MJKKDIJGFNA & PNPHCOMDJDL.eFly) != 0, gEDOJPFMCMG.HPMLIOLJFFH);
		}
	}

	public GFBJIPDOHNA ICAIFKFPPEI(int IHCHOJFOAAJ, int JFDBEBMJNEE, int PAPJDGEPNMB)
	{
		int num = 0;
		for (int i = 0; i < JFDBEBMJNEE; i++)
		{
			if (PAPJDGEPNMB == 0)
			{
				if (PADIJJLGCGB.get_Item(i) != null && PADIJJLGCGB.get_Item(i).OJHDNPCFBLE && PADIJJLGCGB.get_Item(i).LFCGFHACPDA == IHCHOJFOAAJ)
				{
					num++;
				}
			}
			else if (FDDIOPOIOBJ.get_Item(i) != null && FDDIOPOIOBJ.get_Item(i).OJHDNPCFBLE && FDDIOPOIOBJ.get_Item(i).LFCGFHACPDA == IHCHOJFOAAJ)
			{
				num++;
			}
		}
		return Singleton<IPEDFCLPJCD>.Instance.ICAIFKFPPEI(IHCHOJFOAAJ, num);
	}

	private int NLCBPKHBLHF(bool JPPLFDCMHDC = false)
	{
		OKDMOEPNGNG CS_0024_003C_003E8__locals2 = new OKDMOEPNGNG();
		CS_0024_003C_003E8__locals2.includeDefaultGird = JPPLFDCMHDC;
		return NCLGCMHLNNA.GCPLFBNLMMB((LNLPANGIKFA point) => point.IHCHOJFOAAJ > 0 && !point.OJHDNPCFBLE && (CS_0024_003C_003E8__locals2.includeDefaultGird || !point.PMHIKONEIMB));
	}

	private void AKHDFCKBHCE(int JJHIEGJDPCP, GFButton IEILGMKCPBD)
	{
		foreach (KeyValuePair<uint, LuaBindingNew> item in AJFFIPEEMKH.HKDCKIPMJBM)
		{
			item.Value.gameObject.GetComponent<GFButton>().interactable = true;
		}
		IEILGMKCPBD.interactable = false;
		if (JJHIEGJDPCP == 0)
		{
			EFILIPALENI(DMMKAGLKBOI.Gun);
			DGAFFKNNKAC.OOBMAFNFHCM(NGGAGLCLPCC: true);
			LNLPANGIKFA lNLPANGIKFA = MKHLOGLFHHO(MINOJGHKJKJ);
			if (MINOJGHKJKJ > 0 && (lNLPANGIKFA == null || lNLPANGIKFA.IHCHOJFOAAJ == 0))
			{
				DGAFFKNNKAC.EJIFEKBPJOB();
			}
			PHDIPEHCEDD(MINOJGHKJKJ);
			MINOJGHKJKJ = 0;
			if (LBFFHOGOJFC != null)
			{
				LBFFHOGOJFC.OBOONDNMPED<PONMMFFCAKB>();
			}
		}
		else
		{
			EFILIPALENI(DMMKAGLKBOI.Robot);
			GCIIHOAGMHH.OOBMAFNFHCM(NGGAGLCLPCC: true);
			LNLPANGIKFA lNLPANGIKFA2 = MKHLOGLFHHO(MINOJGHKJKJ);
			if (MINOJGHKJKJ > 0 && (lNLPANGIKFA2 == null || lNLPANGIKFA2.IHCHOJFOAAJ == 0))
			{
				GCIIHOAGMHH.EJIFEKBPJOB();
			}
			PHDIPEHCEDD(MINOJGHKJKJ);
			MINOJGHKJKJ = 0;
			if (LBFFHOGOJFC != null)
			{
				LBFFHOGOJFC.OBOONDNMPED<OKDFLGPPPPG>();
			}
		}
		IDMGCOICGCB();
	}

	private void PAMMLGKOFFF(DNJBEJGCEKM IHIJNGMLPPK)
	{
	}

	private void OAGGMPGENIB()
	{
		float x = OPBHIDAAMGG().x;
		float y = OPBHIDAAMGG().y;
		Vector3 hIBJHKBGELE = new Vector3(x - (float)(Screen.width / 2), y - (float)(Screen.height / 2) + (float)EPDMBBHCJCJ(), 0f);
		OBKCCLCPAFN(AOHIFOGPPID).PKBKGFGNFBL(FLKNEPPAPHP: true, 0u, 0u, 0, JMIBAFKJDJF: true, hIBJHKBGELE, 0f, null);
	}

	public bool JGLNDIIIIOJ()
	{
		if (Math.Abs((float)Screen.width - CELEACFAEIH.x) < 0.1f)
		{
			return Math.Abs((float)Screen.height - CELEACFAEIH.y) < 0.1f;
		}
		return false;
	}

	[CompilerGenerated]
	private void GKECPNDIANE()
	{
		FCFOFBFAFKK.AGMFHEIEBCA();
		OBAPLCGPDEO(MINOJGHKJKJ);
		LAPJKEEMGFK();
		OOBMAFNFHCM();
		if (FCOAIIHFEFJ == DMMKAGLKBOI.Gun)
		{
			DGAFFKNNKAC.EJIFEKBPJOB();
		}
		else if (FCOAIIHFEFJ == DMMKAGLKBOI.Robot)
		{
			GCIIHOAGMHH.EJIFEKBPJOB();
		}
		else if (FCOAIIHFEFJ == DMMKAGLKBOI.Assist)
		{
			HCLGHIJEOGA.EJIFEKBPJOB();
		}
		LFPLEHFHLGF();
	}

	private void IKEIIOLONAE(bool JMIBAFKJDJF, GCGBHHKAGEM DMLAAAJAFLL, bool OPKBIDNGAIF = true)
	{
		if (!JMIBAFKJDJF)
		{
			foreach (HCNKHJLGEFJ value in FCJNLCAOIJD.Values)
			{
				value.OCJHPGDFPFE(IMBDBDFDNLH: false);
			}
			GJIAFKHJFOK = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(5, (object BPHHALPPCME) =>
			{
				AJFFIPEEMKH.FLJBBMABMHJ.FPNPPHIPMGF(ECACABAAFDJ: false);
			});
		}
		else
		{
			AJFFIPEEMKH.GDPAECIKFNC.gameObject.SetActive(value: true);
			AJFFIPEEMKH.FLJBBMABMHJ.FPNPPHIPMGF(ECACABAAFDJ: true);
			AJFFIPEEMKH.FLJBBMABMHJ.HBFOAGDOMGN(DMLAAAJAFLL, OPKBIDNGAIF);
			GJIAFKHJFOK?.OFCHJEBIIKP();
		}
	}

	public Quaternion EEHINFFNBBM()
	{
		if (PENPPFHAHML.KBEGIMBKPDA)
		{
			BAIDMOMKNHK bAIDMOMKNHK = PENPPFHAHML.OELLAEHCEJC();
			HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(bAIDMOMKNHK.ANGKMHICAMF().get_Item(MPJDPPEGLBK));
			int num = ((dataById.IMBIMBAHBLL.Count > 1) ? dataById.IMBIMBAHBLL[1] : 180);
			return FFGOAINLEIO(num);
		}
		return Quaternion.Euler(Vector3.forward);
	}

	private bool FNCKFIOCGON(int GLMHFKJLMDP, out LNLPANGIKFA DCAPJGFNDFA)
	{
		HAGAKAADOFL dataById = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(GLMHFKJLMDP, ignoreEmpty: true);
		if (dataById != null)
		{
			GLMHFKJLMDP = (int)dataById.PMFHNCIIDAG;
		}
		foreach (LNLPANGIKFA item in NCLGCMHLNNA)
		{
			if (FOHIOFKJKEH(item.IHCHOJFOAAJ, GLMHFKJLMDP))
			{
				DCAPJGFNDFA = item;
				return true;
			}
			if (item.CPEAKGBLDIJ != 0)
			{
				HAGAKAADOFL dataById2 = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(item.CPEAKGBLDIJ);
				if (dataById2 != null && FOHIOFKJKEH(dataById2.PMFHNCIIDAG, GLMHFKJLMDP))
				{
					DCAPJGFNDFA = item;
					return true;
				}
			}
		}
		DCAPJGFNDFA = null;
		return false;
	}

	private void IFGLOALKJAM()
	{
		uint num = OFJNJLGNAPD;
		for (int i = 0; i < 40; i++)
		{
			Vector3 vector = new Vector3(UnityEngine.Random.Range(-10, 10), UnityEngine.Random.Range(-10, 10), 0f);
			float num2 = Mathf.Atan2(vector.y, vector.x);
			float num3 = OPBHIDAAMGG().x + CJOLOKJHDJG() * Mathf.Cos(num2);
			float num4 = OPBHIDAAMGG().y + CJOLOKJHDJG() * Mathf.Sin(num2);
			Vector3 hIBJHKBGELE = new Vector3(num3 - (float)(Screen.width / 2), num4 - (float)(Screen.height / 2) + (float)EPDMBBHCJCJ(), 0f);
			PLHPEFFEPIB pLHPEFFEPIB = OBKCCLCPAFN(++num);
			pLHPEFFEPIB.PKBKGFGNFBL(FLKNEPPAPHP: true, 0u, 0u, 0, JMIBAFKJDJF: true, hIBJHKBGELE, num2 * 57.29578f, null);
			IJFGAOLEKEH.Add(pLHPEFFEPIB);
		}
	}

	protected unsafe override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		DHPBMHLIOLA = new OLKIGPFEBCL(this);
		PENPPFHAHML = (BJPOMMIICHJ)MMCIMBBDCPD.CEGOMBCLFEM;
		PDMGHJDLOIH = 0u;
		if (!PENPPFHAHML.HNJIBCAJCLP)
		{
			Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(20, (object BPHHALPPCME) =>
			{
				Singleton<JIHMNDGPNMF>.Instance.FAFMDKNLKKH("UICommonFramework/ComChrChangeDialog.prefab", (string LOFOELMBDBM, UnityEngine.Object BPNAMLNEDMJ, object DMLAAAJAFLL) =>
				{
					GameObject gameObject2 = (GameObject)BPNAMLNEDMJ;
					gameObject2.transform.SetParent(KMJIHGABOMM, worldPositionStays: false);
					gameObject2.transform.SetSiblingIndex(Mathf.Max(0, KMJIHGABOMM.childCount - 1));
					LNCHIOOMOIC = new HIPCNHAJGAI(gameObject2, this);
					LNCHIOOMOIC.FAGHHFMMNLH();
					LNCHIOOMOIC.HEIOIBOCHLK();
				});
				GAIOIGJDCKD();
			});
		}
		Singleton<GNFEOOODKEA>.Instance.LPGHBBNLIFA(PENPPFHAHML.PLIAKPIMEOB.PAPJDGEPNMB);
		NHNEGIJAJOE = Singleton<JIHMNDGPNMF>.Instance.FEFGPJKFHJM("CombatTargetItem.prefab");
		JMHEEDOFAEM = new LBDBDECIKBL();
		AJFFIPEEMKH = new JDHOAPGMDKK(KMJIHGABOMM);
		LKMLFKCBOPF = Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB.JPAPDACHEFJ;
		if (!PENPPFHAHML.KBEGIMBKPDA)
		{
			IMBAOKAEAEB = Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.MEFJMGAHFDG;
		}
		uint iHCHOJFOAAJ = LKMLFKCBOPF.DABMILPHGHA;
		AJFFIPEEMKH.JHENICPLJKJ.gameObject.SetActive(value: false);
		GFHCMBFFLPE();
		DHMEMNBCLEC = true;
		FMEKGNIDOGK();
		JPAPDACHEFJ = PENPPFHAHML.PLIAKPIMEOB;
		MPCFEAHNHGK = new PCOFMNHPPAN();
		MPCFEAHNHGK.BLPIOHHPOLG(this);
		COOPKPFJKEE = new LOPEEHPJPPK(this);
		KOHGIJDNPJI = -1;
		_ = Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB?.JJPFELPADHE;
		MHCKECCEIAH.DCCGIKDBLPO(AJFFIPEEMKH.HBPIKJMNGKL.gameObject).onClick = HFPGCANJMJE;
		MHCKECCEIAH.DCCGIKDBLPO(AJFFIPEEMKH.ECPEEEJNBGJ).onClick = CHOEGMDBAJE;
		MHCKECCEIAH.DCCGIKDBLPO(AJFFIPEEMKH.OKHGEKLHDCF.gameObject).onClick = LJPJKGKKLBB;
		MHCKECCEIAH.DCCGIKDBLPO(AJFFIPEEMKH.AOKFNINBDCG.gameObject).onClick = LJPJKGKKLBB;
		MHCKECCEIAH.DCCGIKDBLPO(AJFFIPEEMKH.FMKDOMIFHGO).onClick = AEOBMFIEHON;
		MHCKECCEIAH.DCCGIKDBLPO(AJFFIPEEMKH.EEKCGGCPPDM.gameObject).onClick = (GameObject go) =>
		{
			MessageBox.FJCKNDEFDKB(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(208L).NHIJNFCHPLL), JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(120065L).NHIJNFCHPLL), MessageBox.MNHIMMPCGOE.eNone, (object obj) =>
			{
				//IL_0002: Invalid comparison between Unknown and I8
				if ((long)/*Error near IL_0004: Stack underflow*/ <= *(long*)4)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*OpCode not supported: DebugBreak*/;
				if (/*Error near IL_000c: Stack underflow*/ < /*Error near IL_000c: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = null;
				_ = 8;
				/*Error: End of method reached without returning.*/;
			}, null, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		};
		KOLLBCBJPCF.FIEKLPCOAKP(KeyCode.KeypadEnter, AJFFIPEEMKH.HBPIKJMNGKL);
		NIBHHJICDIO = new List<PHKICOOEBGF>();
		ENCNOEENGEE = new List<PHKICOOEBGF>();
		IIMCINGNHJA = new List<BJKCBLHBPGJ>();
		JAOEFIAAOBE = new List<BJKCBLHBPGJ>();
		if (PENPPFHAHML.KBEGIMBKPDA)
		{
			if (PENPPFHAHML.HDMBMMMJEOP)
			{
				AJFFIPEEMKH.GFGJLJPOHEC.text = JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(360060L).NHIJNFCHPLL);
			}
			else
			{
				AJFFIPEEMKH.GFGJLJPOHEC.text = JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(120073L).NHIJNFCHPLL);
			}
			if (!PENPPFHAHML.HNJIBCAJCLP)
			{
				EJLPDMFLLHF();
			}
		}
		else
		{
			AJFFIPEEMKH.GFGJLJPOHEC.text = JPKBLHJDOAI.MEKONCAOKFG(PENPPFHAHML.PLIAKPIMEOB.JAHKKHCNIIK);
		}
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.HJEOEEHIBHG.OFLKCECAJJM;
		bool flag = false;
		bool flag2 = false;
		foreach (uint item in repeatedField)
		{
			if (item == PENPPFHAHML.PLIAKPIMEOB.PAPJDGEPNMB)
			{
				flag = true;
				break;
			}
		}
		PENPPFHAHML.HBPIDIGCCAA = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(iHCHOJFOAAJ, NOFFPLPFIDD: false);
		OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(iHCHOJFOAAJ, NOFFPLPFIDD: false);
		if (oJKLJBHFLLF != null && oJKLJBHFLLF.IGAHIEELFOG != 0L)
		{
			flag2 = true;
		}
		bool flag3 = Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Friend);
		MAOLPLGPNOO = flag & flag2 & flag3;
		AJFFIPEEMKH.AMPKPBKJKHM(MAOLPLGPNOO);
		if (PENPPFHAHML.KBEGIMBKPDA)
		{
			AJFFIPEEMKH.OKHGEKLHDCF.interactable = BNLAPEAJKGB;
			AJFFIPEEMKH.AOKFNINBDCG.interactable = BNLAPEAJKGB;
			Transform parent = AJFFIPEEMKH.FKBOJPFHIBN.transform.parent;
			if ((object)parent != null)
			{
				parent.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: false);
			}
			AJFFIPEEMKH.DNMAPLFBENO.transform.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: false);
			AJFFIPEEMKH.KIOOCDBCEHF.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: true);
			AJFFIPEEMKH.EGMHJAHGOLK.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: true);
			AJFFIPEEMKH.HBPIKJMNGKL.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: false);
			AJFFIPEEMKH.GKLIFJJNNHF.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: true);
			if (GMNFJHNMEEA)
			{
				AJFFIPEEMKH.OKHGEKLHDCF.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: false);
				GameObject gameObject = AJFFIPEEMKH.OKHGEKLHDCF.transform.parent.gameObject;
				if ((object)gameObject != null)
				{
					gameObject.EJIOKCJNFOL(JMIBAFKJDJF: false);
				}
				AJFFIPEEMKH.AOKFNINBDCG.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: true);
				AJFFIPEEMKH.AOKFNINBDCG.transform.parent.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: true);
			}
			else
			{
				AJFFIPEEMKH.OKHGEKLHDCF.gameObject.SetActive(value: true);
				AJFFIPEEMKH.OKHGEKLHDCF.transform.parent.gameObject?.SetActive(value: true);
				AJFFIPEEMKH.AOKFNINBDCG.gameObject.SetActive(value: false);
				AJFFIPEEMKH.AOKFNINBDCG.transform.parent.gameObject.SetActive(value: false);
			}
		}
		else if (PENPPFHAHML.PLIAKPIMEOB.MCDPOOHIEMG())
		{
			AMDLNAFIKLD CS_0024_003C_003E8__locals5 = new AMDLNAFIKLD();
			CS_0024_003C_003E8__locals5._003C_003E4__this = this;
			Transform parent2 = AJFFIPEEMKH.FKBOJPFHIBN.transform.parent;
			if ((object)parent2 != null)
			{
				parent2.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: true);
			}
			AJFFIPEEMKH.DNMAPLFBENO.transform.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: false);
			AJFFIPEEMKH.EGMHJAHGOLK.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: false);
			AJFFIPEEMKH.HBPIKJMNGKL.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: true);
			AJFFIPEEMKH.GKLIFJJNNHF.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: true);
			CS_0024_003C_003E8__locals5.data = PENPPFHAHML.OELLAEHCEJC();
			if (CS_0024_003C_003E8__locals5.data.ANGKMHICAMF().Count > 1)
			{
				Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1.5f, (object o) =>
				{
					if (CS_0024_003C_003E8__locals5.data.ANGKMHICAMF().get_Item(0) == CS_0024_003C_003E8__locals5._003C_003E4__this.JPAPDACHEFJ.IHCHOJFOAAJ)
					{
						PDOCNHDPILG.LKIEPGNONHF(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(120076L).NHIJNFCHPLL));
					}
					else
					{
						PDOCNHDPILG.LKIEPGNONHF(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(120077L).NHIJNFCHPLL));
					}
				});
			}
		}
		else
		{
			AJFFIPEEMKH.DBNMCCKOJKE.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: false);
			AJFFIPEEMKH.GKLIFJJNNHF.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: true);
			Transform parent3 = AJFFIPEEMKH.FKBOJPFHIBN.transform.parent;
			if ((object)parent3 != null)
			{
				parent3.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: true);
			}
			AJFFIPEEMKH.EGMHJAHGOLK.gameObject.EJIOKCJNFOL(Singleton<GNFEOOODKEA>.Instance.AAKMPIEMAKB || PENPPFHAHML.LHOCMAKAKIC);
			AJFFIPEEMKH.OGIFNLJJOBC.gameObject.EJIOKCJNFOL(PENPPFHAHML.LHOCMAKAKIC);
			AJFFIPEEMKH.HBPIKJMNGKL.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: true);
			if (LFALJOKFAAA.MNAHPINELIA(PENPPFHAHML.PLIAKPIMEOB.PAPJDGEPNMB))
			{
				AJFFIPEEMKH.DNMAPLFBENO.transform.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: true);
			}
			else
			{
				AJFFIPEEMKH.DNMAPLFBENO.transform.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: false);
			}
		}
		if (Singleton<KMGAMKPNMOB>.Instance.JCFIAPDFKLH)
		{
			Singleton<KMGAMKPNMOB>.Instance.DLFDCFMJJLA();
		}
		GICOILDBHMJ(PENPPFHAHML.PLIAKPIMEOB);
		HKHCDFLKKFH();
		IFKBMAPDEBG();
		EJIHANMFPEM();
		ELCELMFIAHD();
		EEKCEEOPPJP();
		DCMBONAGMFA();
		DFCKMKBPJIJ();
		NCHGJAMEAKH();
		DHDGLIGBHFI();
		LCCJCGLEAPE();
		JNNOAFAKNMC();
		if (PENPPFHAHML.HNJIBCAJCLP)
		{
			AJFFIPEEMKH.EEKCGGCPPDM.transform.parent.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: true);
			AJFFIPEEMKH.OKHGEKLHDCF.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: false);
			AJFFIPEEMKH.GFGJLJPOHEC.text = JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(120075L).NHIJNFCHPLL);
			AJFFIPEEMKH.AAKDDEJPNPE.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: false);
			EJLPDMFLLHF();
			IGBHJGLCJCL();
		}
		if (PENPPFHAHML.PLIAKPIMEOB.MCDPOOHIEMG() && (PENPPFHAHML.JFENADMJAHN.KCNMODIOBNO || PENPPFHAHML.KBEGIMBKPDA))
		{
			AJFFIPEEMKH.LLCNMDPJJDM.transform.parent.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: true);
			AJFFIPEEMKH.LLCNMDPJJDM.gameObject.EJIOKCJNFOL(JMIBAFKJDJF: true);
			AJFFIPEEMKH.ENJILCPIOCH.SetBool("UnLock", value: true);
		}
		else
		{
			bool flag4 = !Singleton<MEGKMIJCAOP>.Instance.JBJLBJLFGEM(PIMBOIHDNAI.BattleListAuto, PENPPFHAHML.PLIAKPIMEOB) && PENPPFHAHML.PEFMJPKCAOO;
			AJFFIPEEMKH.LLCNMDPJJDM.transform.parent.gameObject.EJIOKCJNFOL(flag4);
			AJFFIPEEMKH.LLCNMDPJJDM.gameObject.EJIOKCJNFOL(flag4);
			if (flag4)
			{
				bool value = Singleton<MEGKMIJCAOP>.Instance.FFEOLGCCCBI(PIMBOIHDNAI.BattleListAuto, PENPPFHAHML.PLIAKPIMEOB);
				AJFFIPEEMKH.ENJILCPIOCH.SetBool("UnLock", value);
			}
		}
		JAHCGIECJPA();
		GameRoot.Instance.StartCoroutineSys(IMNJICCKGHC());
		FGJBANIBOHB();
		BKLNOBHICGJ();
		KOLLBCBJPCF.HBOFFMCBFLO(KeyCode.Escape);
		KOLLBCBJPCF.CPABNECANMF(KeyCode.Escape, () =>
		{
			//IL_0004: Invalid comparison between Unknown and I8
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: stloc 3 (out-of-bounds)*/;
			if ((long)/*Error near IL_0006: Stack underflow*/ < (long)checked((ulong)/*Error near IL_0004: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		});
		FCFOFBFAFKK = new DIBGEDDONGB();
		FCFOFBFAFKK.KCIELLAFLKA(this);
		KMJIHGABOMM.gameObject.AddComponent<NamePlateUpdateHelper>().lateUpdate = Update;
		if (!PENPPFHAHML.KBEGIMBKPDA)
		{
			GHFBIPNAGJM(LIGNLLAANKI: false);
		}
		Singleton<OGNDAJIEOHA>.Instance.ENGPICKCHCL.KCGMLGIPGJJ(OBNOPBOOFPD.Camera, IMBDBDFDNLH: true);
		Singleton<OGNDAJIEOHA>.Instance.ENGPICKCHCL.KCGMLGIPGJJ(OBNOPBOOFPD.Button, IMBDBDFDNLH: true);
		Singleton<OGNDAJIEOHA>.Instance.ENGPICKCHCL.KCGMLGIPGJJ(OBNOPBOOFPD.DetailPanel, IMBDBDFDNLH: true);
		NDNFJBANOGF();
	}

	private LNLPANGIKFA IMLDGAHGKDJ(int ADGAEJOCILH)
	{
		CEEEKLOKKKD CS_0024_003C_003E8__locals1 = new CEEEKLOKKKD();
		CS_0024_003C_003E8__locals1.gridId = ADGAEJOCILH;
		if (MPJDPPEGLBK == 1)
		{
			HEKJBCKJJDH.PFFIPLADGEL((LNLPANGIKFA point) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xFD*/;
			});
		}
		else
		{
			FDDIOPOIOBJ.PFFIPLADGEL((LNLPANGIKFA point) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xFD*/;
			});
		}
		return null;
	}

	public void NKEIJECKHPB(int ADGAEJOCILH, bool OJHDNPCFBLE = false)
	{
		if (!PENPPFHAHML.HNJIBCAJCLP && MINOJGHKJKJ != 0)
		{
			MINOJGHKJKJ = ADGAEJOCILH;
			KGADIKBCIMD = null;
			DLEKDEEIJFM = null;
			if (OJHDNPCFBLE)
			{
				GCIIHOAGMHH.EJIFEKBPJOB();
			}
			else
			{
				DGAFFKNNKAC.EJIFEKBPJOB();
			}
			LAPJKEEMGFK();
			FCAACPEEILD?.CMDIPCEEPHO();
			if (!AJFFIPEEMKH.LFGBCHKLDHE.gameObject.activeSelf)
			{
				LNCHIOOMOIC.FJCKNDEFDKB(JLDANEKNAAH: true);
				LNCHIOOMOIC.FPNPPHIPMGF(JMIBAFKJDJF: true);
			}
		}
	}

	public KCNALCBOMGF(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		EIJFLKEIEOB = false;
	}

	protected void JALNDDNIODF()
	{
		NLMFHHGAOLJ = 0u;
		MECFCDPKOPO();
		if (PENPPFHAHML.PLIAKPIMEOB.NLCEOGLCJCH == 30)
		{
			if (PENPPFHAHML.HDMBMMMJEOP)
			{
				List<uint> list = new List<uint>();
				HBINEAKOOGO hBINEAKOOGO = Singleton<CPODIFCBKBB>.Instance.KEOHCGODJBM(OCIEHHIFJED.PVP);
				if (hBINEAKOOGO != null && hBINEAKOOGO.CHKKFHNDLNA != null)
				{
					foreach (uint item2 in hBINEAKOOGO.CHKKFHNDLNA.PDBNBPEHBMK)
					{
						uint item = Singleton<JPNCPBHPNLA>.Instance.PLKPHEPIFHK(item2);
						list.Add(item);
					}
				}
				PFKCMHNIOOK(list);
			}
			else
			{
				PFKCMHNIOOK(Singleton<IPEDFCLPJCD>.Instance.AENMJPFKFAI());
			}
		}
		else if (Singleton<GNFEOOODKEA>.Instance.FPJKCIBFKMI && PENPPFHAHML.PEFMJPKCAOO)
		{
			NLMFHHGAOLJ = Singleton<GNFEOOODKEA>.Instance.JPFDABOIMFF.LDDAKEMGNJN;
			List<uint> cKGCAOMHEGM = Singleton<GNFEOOODKEA>.Instance.JPFDABOIMFF.FCKMCFMJIDI.ToList();
			PFKCMHNIOOK(cKGCAOMHEGM);
		}
	}

	public void EOFJPNHBELN(object AAIHONDHEGA)
	{
		MFAEDABLJDB.KHEMJPGCNGK.text = (LKPKEOCIFAI.HJEOEEHIBHG.PJEJKBKLCLC - Singleton<JPNCPBHPNLA>.Instance.GPDHJIAPJBG).ToString() + "/" + LKPKEOCIFAI.HJEOEEHIBHG.PJEJKBKLCLC;
		Singleton<OMLINPOIFFF>.Instance.DOLDCKEDDGI(PENPPFHAHML.PLIAKPIMEOB.IHCHOJFOAAJ);
		KOPHAGHKFAF();
	}

	protected void GGOMABLBJKI()
	{
		foreach (LNLPANGIKFA item in EMKKLELDHFK)
		{
			if (item.GLMHFKJLMDP != 0)
			{
				JKAFAFAGDFJ.Add((uint)item.GLMHFKJLMDP);
				LKHIDKIFKMH.Add((uint)item.GLMHFKJLMDP);
			}
		}
		foreach (LNLPANGIKFA item2 in HEKJBCKJJDH)
		{
			if (item2.GLMHFKJLMDP != 0)
			{
				JFAMPNGNJIL.Add((uint)item2.GLMHFKJLMDP);
			}
		}
	}

	public void IEHMBOJDDEJ(HIPCNHAJGAI JCEIECIHNLE)
	{
		bool nNGNJHHMKAJ = Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB?.JJPFELPADHE ?? false;
		Singleton<IPEDFCLPJCD>.Instance.GDMCBFANDNG();
		Singleton<MFLIDGNAOFD>.Instance.MELBNLLEKPG(PENPPFHAHML.PLIAKPIMEOB.IHCHOJFOAAJ, nNGNJHHMKAJ, PENPPFHAHML.KBEGIMBKPDA, DJFMNJKBGCB);
		AJFFIPEEMKH.ALJAOILDJPO(JCEIECIHNLE);
		AJFFIPEEMKH.AIHNOHMJAKL = AJFFIPEEMKH.LFGBCHKLDHE.JOKJKBCBJAG("GunList") as SuperGridScrollerController;
		AJFFIPEEMKH.OLKIHNNIILJ = AJFFIPEEMKH.LFGBCHKLDHE.JOKJKBCBJAG("mRobotList") as SuperGridScrollerController;
		AJFFIPEEMKH.BHGLLEALBOH = AJFFIPEEMKH.LFGBCHKLDHE.JOKJKBCBJAG("mAssistList") as SuperGridScrollerController;
		AJFFIPEEMKH.DIPJOOOPJJM = AJFFIPEEMKH.LFGBCHKLDHE.JOKJKBCBJAG("mAssistGunList") as SuperGridScrollerController;
		DGAFFKNNKAC = new LICHDKEDBBM(this);
		JNIFOMPDPED = new GECMKPDIOKH(this);
		GCIIHOAGMHH = new CHDBNPEIKAC(this);
		HCLGHIJEOGA = new LMMJAAALBLA(this);
		CPODLIKLGIK(IMBDBDFDNLH: false);
		PGCDAOHKLNO();
		CEMECLBBGLK();
		JLKJBIMCOMK();
		BBHDMNPLFMA();
		DBGJMNPGJIL();
		AJFFIPEEMKH.CMKECKKJPOM.BIKFKNAMNIA(this);
		LNCHIOOMOIC = JCEIECIHNLE;
	}

	private void MODICEEOPPK()
	{
		AJFFIPEEMKH.FKBOJPFHIBN?.onClick.RemoveListener(JJALNACINIF);
		AJFFIPEEMKH.KIOOCDBCEHF?.onClick.RemoveListener(JJALNACINIF);
		AJFFIPEEMKH.GKLIFJJNNHF.onClick.RemoveListener(ELPMAHFIAJD);
		AJFFIPEEMKH.DNMAPLFBENO.onClick.RemoveListener(EGIPBIGCDEA);
		AJFFIPEEMKH.CELCJNLKPAD?.onClick.RemoveAllListeners();
		AJFFIPEEMKH.NMCOAEOMIOA?.onClick.RemoveAllListeners();
		AJFFIPEEMKH.LHOBHINFLFO?.onClick.RemoveAllListeners();
		AJFFIPEEMKH.OMBLGEKENFA?.onClick.RemoveAllListeners();
		AJFFIPEEMKH.CKOIGEIIOGA?.onClick.RemoveAllListeners();
		AJFFIPEEMKH.LLCNMDPJJDM?.onClick.RemoveAllListeners();
		AJFFIPEEMKH.DMHBCKFNEGE?.onClick.RemoveAllListeners();
	}

	[CompilerGenerated]
	private void ENFMKCPHONC(object BPHHALPPCME)
	{
		JINPDLCPGDD();
		if (PENPPFHAHML.PLIAKPIMEOB.NLCEOGLCJCH == 35)
		{
			return;
		}
		if (PENPPFHAHML.HDMBMMMJEOP)
		{
			HBINEAKOOGO hBINEAKOOGO = Singleton<CPODIFCBKBB>.Instance.KEOHCGODJBM(OCIEHHIFJED.PVP);
			if (hBINEAKOOGO != null)
			{
				if (hBINEAKOOGO.CHKKFHNDLNA == null)
				{
					hBINEAKOOGO.CHKKFHNDLNA = new OFAAPLHFEKM();
				}
				hBINEAKOOGO.CHKKFHNDLNA.NAPAONNHNJG.Clear();
				foreach (PHKICOOEBGF item in NIBHHJICDIO)
				{
					hBINEAKOOGO.CHKKFHNDLNA.NAPAONNHNJG.Add((uint)item.KOPEKKOAHAD);
				}
				hBINEAKOOGO.CHKKFHNDLNA.PDBNBPEHBMK.Clear();
				foreach (uint item2 in JKAFAFAGDFJ)
				{
					hBINEAKOOGO.CHKKFHNDLNA.PDBNBPEHBMK.Add(item2);
				}
			}
			Singleton<CPODIFCBKBB>.Instance.PEHPOAFBEEE(6u, (int FBALCCPOKGO) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0005: Metadata token must be either a methoddef, memberref or methodspec*/;
			});
			return;
		}
		Singleton<IPEDFCLPJCD>.Instance.GJFKMIBECAC(NIBHHJICDIO.ToArray(), ENCNOEENGEE.ToArray(), JKAFAFAGDFJ, JFAMPNGNJIL, IIMCINGNHJA.ToArray(), JAOEFIAAOBE.ToArray(), PENPPFHAHML.HEEEHILNFCA, (int FBALCCPOKGO) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0005: Metadata token must be either a methoddef, memberref or methodspec*/;
		});
	}

	private void BIMGIGOCCDB()
	{
		int num = 0;
		foreach (LNLPANGIKFA item in NCLGCMHLNNA)
		{
			if (item.CPEAKGBLDIJ > 0 && !item.OJHDNPCFBLE)
			{
				int num2 = Singleton<JPNCPBHPNLA>.Instance.GLOAPAPKPAK(item.CPEAKGBLDIJ);
				num += num2;
			}
			else if (item.IHCHOJFOAAJ > 0 && !item.OJHDNPCFBLE)
			{
				int bDCDGEHFBAO = item.BDCDGEHFBAO;
				num += bDCDGEHFBAO;
			}
		}
		if (Singleton<GNFEOOODKEA>.Instance.PLMNOHIAGJH != null)
		{
			num += Singleton<GNFEOOODKEA>.Instance.PLMNOHIAGJH.IIHAMKCMNFB();
		}
		AJFFIPEEMKH.BGNMKELDDNN.NumberFrom = AAEPMOIKLNJ;
		AJFFIPEEMKH.BGNMKELDDNN.NumberTo = num;
		AJFFIPEEMKH.BGNMKELDDNN.PADJHECFOCO();
		AAEPMOIKLNJ = num;
	}

	private void JPOFCNOBAPE()
	{
		if (IFIPAOAOFFD < 0)
		{
			return;
		}
		if (NLCBPKHBLHF(JPPLFDCMHDC: true) <= 0)
		{
			AJFFIPEEMKH.EALGDHGBHFP.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		AJFFIPEEMKH.EALGDHGBHFP.KJKHOEOBEPE(JLDANEKNAAH: true);
		bool flag = true;
		foreach (LNLPANGIKFA item in NCLGCMHLNNA)
		{
			PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(item.GLMHFKJLMDP, ignoreEmpty: true);
			if (dataById != null && !EOICOPLMKAL.OMGACANCKJM(dataById.FEEFMPNHIOM, (uint)IFIPAOAOFFD))
			{
				flag = false;
			}
		}
		if (flag)
		{
			AJFFIPEEMKH.LPBININAEOO.text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(397023L).NHIJNFCHPLL.EFBNCCHMFCE;
		}
		else
		{
			AJFFIPEEMKH.LPBININAEOO.text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(397024L).NHIJNFCHPLL.EFBNCCHMFCE;
		}
	}

	private unsafe void CGECMKLPJAO(DNJBEJGCEKM IHIJNGMLPPK)
	{
		//IL_001b: Invalid comparison between Unknown and I8
		//IL_0021: Expected Obj, but got I
		//IL_0021: Invalid comparison between Unknown and I
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			if ((long)/*Error near IL_0006: Stack underflow*/ <= (long)checked((ulong)(/*Error near IL_0003: Stack underflow*/ * /*Error near IL_0003: Stack underflow*/)))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000b: Stack underflow*/ >= /*Error near IL_000b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0014: Not a type handle*/;
		}
		if ((long)/*Error near IL_001d: Stack underflow*/ > checked((long)/*Error near IL_001b: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_001f: Stack underflow*/ > /*Error near IL_001f: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0023: Stack underflow*/ <= (nint)((Array)(*(nint*)(nint)/*Error near IL_0020: Stack underflow*/)).LongLength)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	private void HMKICOONLBC(bool JMIBAFKJDJF, NFIPBFEBNPG DMLAAAJAFLL = null)
	{
		if (PENPPFHAHML.LPOOBBNMKNE != null && PENPPFHAHML.LPOOBBNMKNE.Count > 0)
		{
			return;
		}
		if (!JMIBAFKJDJF)
		{
			foreach (HCNKHJLGEFJ value in FCJNLCAOIJD.Values)
			{
				value.OCJHPGDFPFE(IMBDBDFDNLH: false);
			}
			AJFFIPEEMKH.FLJBBMABMHJ.FPNPPHIPMGF(ECACABAAFDJ: true);
		}
		else
		{
			AJFFIPEEMKH.FLJBBMABMHJ.HBFOAGDOMGN(DMLAAAJAFLL);
			AJFFIPEEMKH.FLJBBMABMHJ.FPNPPHIPMGF(ECACABAAFDJ: true);
			AJFFIPEEMKH.GDPAECIKFNC.gameObject.SetActive(value: true);
			GJIAFKHJFOK?.OFCHJEBIIKP();
		}
	}

	public void LAPJKEEMGFK(uint ENNCNOEPDDH = 0u, bool OJHDNPCFBLE = false)
	{
		if (PENPPFHAHML.HNJIBCAJCLP)
		{
			return;
		}
		if ((PENPPFHAHML.PLIAKPIMEOB.PAPJDGEPNMB == 34 || PENPPFHAHML.PLIAKPIMEOB.PAPJDGEPNMB == 51) && KGADIKBCIMD != null && KGADIKBCIMD.DFEOLOMNKLF <= 0)
		{
			AJFFIPEEMKH.AEJKHIPKDNJ.gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
			AJFFIPEEMKH.OBOEPKHJEBJ.gameObject.KJKHOEOBEPE(JLDANEKNAAH: true);
			AJFFIPEEMKH.FPCKHFEHENJ.text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(270133L).NHIJNFCHPLL.EFBNCCHMFCE;
			return;
		}
		if (PENPPFHAHML.PLIAKPIMEOB.PAPJDGEPNMB == 51 && KGADIKBCIMD != null && KGADIKBCIMD.MNNNIHOLCKC == 0)
		{
			AJFFIPEEMKH.AEJKHIPKDNJ.gameObject.SetActive(value: false);
			AJFFIPEEMKH.OBOEPKHJEBJ.gameObject.SetActive(value: true);
			AJFFIPEEMKH.FPCKHFEHENJ.text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(82041L).NHIJNFCHPLL.EFBNCCHMFCE;
			return;
		}
		if (MINOJGHKJKJ > 0 && MKHLOGLFHHO(MINOJGHKJKJ) != null)
		{
			AJFFIPEEMKH.EOFGADDMKGN.text = ((FCOAIIHFEFJ != DMMKAGLKBOI.Robot) ? HOMJKCMHFCE.OEFJKLGKDEC(80321) : HOMJKCMHFCE.OEFJKLGKDEC(120180));
			AJFFIPEEMKH.FAHGMLELFJN.text = ((FCOAIIHFEFJ != DMMKAGLKBOI.Robot) ? HOMJKCMHFCE.OEFJKLGKDEC(80325) : HOMJKCMHFCE.OEFJKLGKDEC(120181));
			AJFFIPEEMKH.DGIFPODKJDI.text = ((FCOAIIHFEFJ != DMMKAGLKBOI.Robot) ? HOMJKCMHFCE.OEFJKLGKDEC(80320) : HOMJKCMHFCE.OEFJKLGKDEC(120179));
			LNLPANGIKFA lNLPANGIKFA = MKHLOGLFHHO(MINOJGHKJKJ);
			LNLPANGIKFA lNLPANGIKFA2 = MHOBDCCLDNA(FJAAPGPEEHJ);
			if (lNLPANGIKFA.OJHDNPCFBLE)
			{
				if (FCOAIIHFEFJ != DMMKAGLKBOI.Robot)
				{
					Singleton<BACPBJAAMDE>.Instance.IPKFIHBCGGK(IBMDHCFIMDO: false);
					AJFFIPEEMKH.AEJKHIPKDNJ.gameObject.SetActive(value: false);
					AJFFIPEEMKH.OBOEPKHJEBJ.gameObject.SetActive(value: true);
					AJFFIPEEMKH.FPCKHFEHENJ.text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(80322L).NHIJNFCHPLL.EFBNCCHMFCE;
					AJFFIPEEMKH.CELCJNLKPAD.transform.parent.gameObject.SetActive(value: false);
					AJFFIPEEMKH.LHOBHINFLFO.transform.parent.gameObject.SetActive(value: false);
					AJFFIPEEMKH.NMCOAEOMIOA.transform.parent.gameObject.SetActive(value: false);
				}
				else if (lNLPANGIKFA2 != null && lNLPANGIKFA2.IHCHOJFOAAJ > 0 && lNLPANGIKFA2.JLKKIELGBJL)
				{
					AJFFIPEEMKH.AEJKHIPKDNJ.gameObject.SetActive(value: false);
					AJFFIPEEMKH.OBOEPKHJEBJ.gameObject.SetActive(value: true);
					AJFFIPEEMKH.FPCKHFEHENJ.text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(70016L).NHIJNFCHPLL.EFBNCCHMFCE;
				}
				else if (ENNCNOEPDDH != 0 && lNLPANGIKFA != null && lNLPANGIKFA.IHCHOJFOAAJ > 0 && ENNCNOEPDDH != lNLPANGIKFA.IHCHOJFOAAJ)
				{
					AJFFIPEEMKH.AEJKHIPKDNJ.gameObject.SetActive(value: true);
					AJFFIPEEMKH.OBOEPKHJEBJ.gameObject.SetActive(value: false);
					AJFFIPEEMKH.CELCJNLKPAD.transform.parent.gameObject.SetActive(value: false);
					AJFFIPEEMKH.LHOBHINFLFO.transform.parent.gameObject.SetActive(value: true);
					AJFFIPEEMKH.NMCOAEOMIOA.transform.parent.gameObject.SetActive(value: false);
				}
				else if (lNLPANGIKFA != null && lNLPANGIKFA.IHCHOJFOAAJ <= 0)
				{
					Singleton<BACPBJAAMDE>.Instance.IPKFIHBCGGK(IBMDHCFIMDO: false);
					AJFFIPEEMKH.AEJKHIPKDNJ.gameObject.SetActive(value: true);
					AJFFIPEEMKH.OBOEPKHJEBJ.gameObject.SetActive(value: false);
					AJFFIPEEMKH.CELCJNLKPAD.transform.parent.gameObject.SetActive(value: true);
					AJFFIPEEMKH.LHOBHINFLFO.transform.parent.gameObject.SetActive(value: false);
					AJFFIPEEMKH.NMCOAEOMIOA.transform.parent.gameObject.SetActive(value: false);
				}
				else
				{
					AJFFIPEEMKH.AEJKHIPKDNJ.gameObject.SetActive(value: true);
					AJFFIPEEMKH.OBOEPKHJEBJ.gameObject.SetActive(value: false);
					AJFFIPEEMKH.CELCJNLKPAD.transform.parent.gameObject.SetActive(value: false);
					AJFFIPEEMKH.LHOBHINFLFO.transform.parent.gameObject.SetActive(value: false);
					AJFFIPEEMKH.NMCOAEOMIOA.transform.parent.gameObject.SetActive(value: true);
				}
			}
			else if (FCOAIIHFEFJ == DMMKAGLKBOI.Robot)
			{
				Singleton<BACPBJAAMDE>.Instance.IPKFIHBCGGK(IBMDHCFIMDO: false);
				AJFFIPEEMKH.AEJKHIPKDNJ.gameObject.SetActive(value: false);
				AJFFIPEEMKH.OBOEPKHJEBJ.gameObject.SetActive(value: true);
				AJFFIPEEMKH.FPCKHFEHENJ.text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(80322L).NHIJNFCHPLL.EFBNCCHMFCE;
				AJFFIPEEMKH.CELCJNLKPAD.transform.parent.gameObject.SetActive(value: false);
				AJFFIPEEMKH.LHOBHINFLFO.transform.parent.gameObject.SetActive(value: false);
				AJFFIPEEMKH.NMCOAEOMIOA.transform.parent.gameObject.SetActive(value: false);
			}
			else if (lNLPANGIKFA2 != null && lNLPANGIKFA2.IHCHOJFOAAJ != 0 && lNLPANGIKFA2.JLKKIELGBJL && (!lNLPANGIKFA.BBPNINNIFDD((int)ENNCNOEPDDH) || ENNCNOEPDDH == 0 || ENNCNOEPDDH == lNLPANGIKFA2.IHCHOJFOAAJ))
			{
				AJFFIPEEMKH.AEJKHIPKDNJ.gameObject.SetActive(value: false);
				AJFFIPEEMKH.OBOEPKHJEBJ.gameObject.SetActive(value: true);
				GCGBHHKAGEM DCAPJGFNDFA = null;
				if (!DGAFFKNNKAC.MKGFFKFFPMO(lNLPANGIKFA.IHCHOJFOAAJ, lNLPANGIKFA.FJLPDJOIEAI, out DCAPJGFNDFA))
				{
					HCLGHIJEOGA.MKGFFKFFPMO(lNLPANGIKFA.IHCHOJFOAAJ, lNLPANGIKFA.FJLPDJOIEAI, lNLPANGIKFA.MICMLONKFJF, lNLPANGIKFA.IGCNNBMKLBP, out DCAPJGFNDFA);
				}
				if (DCAPJGFNDFA == null)
				{
					return;
				}
				FCFOFBFAFKK.FKCMEHJEFJA(DCAPJGFNDFA);
				if (ENNCNOEPDDH == lNLPANGIKFA2.IHCHOJFOAAJ || ENNCNOEPDDH == 0)
				{
					AJFFIPEEMKH.FPCKHFEHENJ.text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(82200L).NHIJNFCHPLL.EFBNCCHMFCE;
				}
				else
				{
					AJFFIPEEMKH.FPCKHFEHENJ.text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(82204L).NHIJNFCHPLL.EFBNCCHMFCE;
				}
			}
			else if (ENNCNOEPDDH != 0 && lNLPANGIKFA != null && lNLPANGIKFA.IHCHOJFOAAJ > 0 && ENNCNOEPDDH != lNLPANGIKFA.IHCHOJFOAAJ)
			{
				AJFFIPEEMKH.AEJKHIPKDNJ.gameObject.SetActive(value: true);
				AJFFIPEEMKH.OBOEPKHJEBJ.gameObject.SetActive(value: false);
				AJFFIPEEMKH.CELCJNLKPAD.transform.parent.gameObject.SetActive(value: false);
				AJFFIPEEMKH.LHOBHINFLFO.transform.parent.gameObject.SetActive(value: true);
				AJFFIPEEMKH.NMCOAEOMIOA.transform.parent.gameObject.SetActive(value: false);
			}
			else if (lNLPANGIKFA != null && lNLPANGIKFA.IHCHOJFOAAJ <= 0)
			{
				Singleton<BACPBJAAMDE>.Instance.IPKFIHBCGGK(IBMDHCFIMDO: false);
				AJFFIPEEMKH.AEJKHIPKDNJ.gameObject.SetActive(value: true);
				AJFFIPEEMKH.OBOEPKHJEBJ.gameObject.SetActive(value: false);
				AJFFIPEEMKH.CELCJNLKPAD.transform.parent.gameObject.SetActive(value: true);
				AJFFIPEEMKH.LHOBHINFLFO.transform.parent.gameObject.SetActive(value: false);
				AJFFIPEEMKH.NMCOAEOMIOA.transform.parent.gameObject.SetActive(value: false);
			}
			else if (lNLPANGIKFA.IHCHOJFOAAJ != 0 && lNLPANGIKFA.JLKKIELGBJL && (!lNLPANGIKFA.BBPNINNIFDD((int)ENNCNOEPDDH) || ENNCNOEPDDH == 0 || ENNCNOEPDDH == lNLPANGIKFA.IHCHOJFOAAJ))
			{
				AJFFIPEEMKH.AEJKHIPKDNJ.gameObject.SetActive(value: false);
				AJFFIPEEMKH.OBOEPKHJEBJ.gameObject.SetActive(value: true);
				if (DGAFFKNNKAC.MKGFFKFFPMO(lNLPANGIKFA.IHCHOJFOAAJ, lNLPANGIKFA.FJLPDJOIEAI, out var DCAPJGFNDFA2))
				{
					FCFOFBFAFKK.FKCMEHJEFJA(DCAPJGFNDFA2);
				}
				if (DCAPJGFNDFA2 == null)
				{
					return;
				}
				if (ENNCNOEPDDH == lNLPANGIKFA.IHCHOJFOAAJ || ENNCNOEPDDH == 0)
				{
					AJFFIPEEMKH.FPCKHFEHENJ.text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(82200L).NHIJNFCHPLL.EFBNCCHMFCE;
				}
				else
				{
					AJFFIPEEMKH.FPCKHFEHENJ.text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(82204L).NHIJNFCHPLL.EFBNCCHMFCE;
				}
			}
			else
			{
				if (DGAFFKNNKAC.MKGFFKFFPMO(lNLPANGIKFA.IHCHOJFOAAJ, lNLPANGIKFA.FJLPDJOIEAI, out var DCAPJGFNDFA3))
				{
					FCFOFBFAFKK.FKCMEHJEFJA(DCAPJGFNDFA3);
				}
				AJFFIPEEMKH.AEJKHIPKDNJ.gameObject.SetActive(value: true);
				AJFFIPEEMKH.OBOEPKHJEBJ.gameObject.SetActive(value: false);
				AJFFIPEEMKH.CELCJNLKPAD.transform.parent.gameObject.SetActive(value: false);
				AJFFIPEEMKH.LHOBHINFLFO.transform.parent.gameObject.SetActive(value: false);
				AJFFIPEEMKH.NMCOAEOMIOA.transform.parent.gameObject.SetActive(value: true);
			}
		}
		else
		{
			Singleton<BACPBJAAMDE>.Instance.IPKFIHBCGGK(IBMDHCFIMDO: false);
			AJFFIPEEMKH.AEJKHIPKDNJ.gameObject.SetActive(value: false);
			AJFFIPEEMKH.OBOEPKHJEBJ.gameObject.SetActive(value: true);
			AJFFIPEEMKH.FPCKHFEHENJ.text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(80322L).NHIJNFCHPLL.EFBNCCHMFCE;
			AJFFIPEEMKH.CELCJNLKPAD.transform.parent.gameObject.SetActive(value: false);
			AJFFIPEEMKH.LHOBHINFLFO.transform.parent.gameObject.SetActive(value: false);
			AJFFIPEEMKH.NMCOAEOMIOA.transform.parent.gameObject.SetActive(value: false);
		}
		if (NCLIFGJMABN.KMAGMOFBKMM() && NCLIFGJMABN.HMPIAHGAOHN())
		{
			HNPDKPBBNJF.EJIOKCJNFOL(AJFFIPEEMKH.AEJKHIPKDNJ, JLDANEKNAAH: false);
			HNPDKPBBNJF.EJIOKCJNFOL(AJFFIPEEMKH.OBOEPKHJEBJ, JLDANEKNAAH: false);
			HNPDKPBBNJF.EJIOKCJNFOL(AJFFIPEEMKH.CELCJNLKPAD, JLDANEKNAAH: false);
			HNPDKPBBNJF.EJIOKCJNFOL(AJFFIPEEMKH.LHOBHINFLFO, JLDANEKNAAH: false);
			HNPDKPBBNJF.EJIOKCJNFOL(AJFFIPEEMKH.NMCOAEOMIOA, JLDANEKNAAH: false);
		}
		CPJKGFDEOJI();
	}

	protected void CKDEPIEEACF()
	{
		GMJHNCMOJAC(PADIJJLGCGB, EMKKLELDHFK);
	}

	private void HGHMODKHMHO()
	{
		if (GHNIFNOJJHB != 0)
		{
			float num = 0f;
			num = (float)GHNIFNOJJHB - (Time.realtimeSinceStartup - NHILNNOFDMP);
			if (num <= 0f)
			{
				MFAEDABLJDB.GLKJNOJDFKP.text = NJLJGIPKOMP.APGLGPIHFEF(0f);
				GHNIFNOJJHB = 0u;
				MFAEDABLJDB.GLKJNOJDFKP.gameObject.SetActive(value: false);
				MFAEDABLJDB.GCOPNIOBIID.gameObject.SetActive(value: false);
				MFAEDABLJDB.CHKAIOMAMNE.gameObject.SetActive(value: true);
				MFAEDABLJDB.JPHOCBGJHFG.gameObject.SetActive(value: true);
				MFAEDABLJDB.ADOMAEMCLNP.interactable = true;
				IJEEDCDJCDL();
				Singleton<JPNCPBHPNLA>.Instance.MEMFKAMJDBM(PENPPFHAHML.PLIAKPIMEOB.BJHIGAPDGBP, num);
			}
			else
			{
				Singleton<JPNCPBHPNLA>.Instance.MEMFKAMJDBM(PENPPFHAHML.PLIAKPIMEOB.BJHIGAPDGBP, num);
				MFAEDABLJDB.GLKJNOJDFKP.text = NJLJGIPKOMP.APGLGPIHFEF(num);
			}
		}
	}

	private void DNJPGCDPMHB()
	{
		LFALJOKFAAA.FIMMNIMFFHG(Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.PAPJDGEPNMB);
	}

	private void JBANPDDADGN()
	{
		if (!PENPPFHAHML.KBEGIMBKPDA && !PENPPFHAHML.PLIAKPIMEOB.MCDPOOHIEMG())
		{
			return;
		}
		BNLAPEAJKGB = false;
		foreach (PHKICOOEBGF item in NIBHHJICDIO)
		{
			LNLPANGIKFA lNLPANGIKFA = EECMJPCAPPF((int)item.ALHBKKJKIEO);
			if (lNLPANGIKFA != null && lNLPANGIKFA.IHCHOJFOAAJ != item.KOPEKKOAHAD)
			{
				BNLAPEAJKGB = true;
				break;
			}
		}
		foreach (BJKCBLHBPGJ item2 in IIMCINGNHJA)
		{
			LNLPANGIKFA lNLPANGIKFA2 = EECMJPCAPPF((int)item2.ALHBKKJKIEO);
			if (lNLPANGIKFA2 != null && lNLPANGIKFA2.IHCHOJFOAAJ != item2.OLBLDAPHLBF)
			{
				BNLAPEAJKGB = true;
				break;
			}
		}
		foreach (PHKICOOEBGF item3 in ENCNOEENGEE)
		{
			LNLPANGIKFA lNLPANGIKFA3 = IMLDGAHGKDJ((int)item3.ALHBKKJKIEO);
			if (lNLPANGIKFA3 != null && lNLPANGIKFA3.IHCHOJFOAAJ != item3.KOPEKKOAHAD)
			{
				BNLAPEAJKGB = true;
				break;
			}
		}
		foreach (BJKCBLHBPGJ item4 in JAOEFIAAOBE)
		{
			LNLPANGIKFA lNLPANGIKFA4 = IMLDGAHGKDJ((int)item4.ALHBKKJKIEO);
			if (lNLPANGIKFA4 != null && lNLPANGIKFA4.IHCHOJFOAAJ != item4.OLBLDAPHLBF)
			{
				BNLAPEAJKGB = true;
				break;
			}
		}
		AJFFIPEEMKH.OKHGEKLHDCF.interactable = BNLAPEAJKGB;
		AJFFIPEEMKH.AOKFNINBDCG.interactable = BNLAPEAJKGB;
	}

	private void LIECGKEJEKD()
	{
		bool flag = false;
		ABFHMCKGGAH dataById = LKPKEOCIFAI.MAACPKEGGMM.GetDataById(PENPPFHAHML.PLIAKPIMEOB.PAPJDGEPNMB);
		if (dataById.MBEHNBHLCFN == 1)
		{
			if (Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.Friend))
			{
				if (Singleton<PDAFHONNGIH>.Instance.IGIGDLOGLDD(KPDHEALJFLN: true).Count == 0)
				{
					flag = true;
					Singleton<PDAFHONNGIH>.Instance.GLKNGEKIANE((int NKDBMLMIMMC) =>
					{
						if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						/*Error near IL_0002: Read out of bounds.*/;
					}, CCMPLDOODKP: true);
				}
				else
				{
					flag = true;
					Singleton<PDAFHONNGIH>.Instance.HCGNIFBJPLO((int NKDBMLMIMMC) =>
					{
						if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
						{
							/*Error: Invalid branch target*/;
						}
						/*Error near IL_0002: Read out of bounds.*/;
					});
				}
			}
		}
		else if (dataById.MBEHNBHLCFN != 0 && Singleton<AccountNetCmdHandler>.Instance.BPBIPLODGKL() != 0)
		{
			flag = true;
			Singleton<BGOLELMCJCK>.Instance.BJHBBDCNAGG((int NKDBMLMIMMC) =>
			{
				FHFMKDLFNPH(NKDBMLMIMMC, 2);
			});
		}
		if (!flag)
		{
			FHFMKDLFNPH();
		}
	}

	private void LCCJCGLEAPE()
	{
		if (PENPPFHAHML.PLIAKPIMEOB.FEFGJIJLBMB.Count > 0)
		{
			Transform transform = AJFFIPEEMKH.IEKNIOJDPHC.GHHMGPGKEBD(AJFFIPEEMKH.IEKNIOJDPHC.transform);
			PMJFLCCCJDP = new MLIFOHBGKOG.IICBMNDCJOB(transform.gameObject);
			MLIFOHBGKOG = new MLIFOHBGKOG(AJFFIPEEMKH.IOALOEBGKEL.transform, PMJFLCCCJDP);
			if (PENPPFHAHML.PLIAKPIMEOB.FEFGJIJLBMB.Count > 0)
			{
				GameObject gameObject = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD("Assets/_UI/Combat/CombatSecondaryFrontItem_BgFx.prefab", AJFFIPEEMKH.IEKNIOJDPHC.transform.parent);
				gameObject.transform.SetSiblingIndex(0);
				KOCJPKBPBKN = new KOCJPKBPBKN(gameObject);
				KOCJPKBPBKN.FPNPPHIPMGF(JLDANEKNAAH: false);
			}
		}
	}

	public void OADCMLLAAHM(GEDOJPFMCMG DJKCIMOBOCM)
	{
		IHNKINEJEML iHNKINEJEML = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.NKGFNBPBCGI<IHNKINEJEML>();
		if (!(DJKCIMOBOCM is MJDGGFCLNLM { BNFMIPDHKBK: 0 } mJDGGFCLNLM))
		{
			return;
		}
		List<NBMLPMNPIMG> PLDNADKNAIA = global::CBJBMMNFNCJ<List<NBMLPMNPIMG>>.BPNNBLKPKGL();
		iHNKINEJEML.DDEJBEKOHCL((uint)mJDGGFCLNLM.MBKFGKEGDKO, ref PLDNADKNAIA);
		foreach (NBMLPMNPIMG item in PLDNADKNAIA)
		{
			BACPBJAAMDE bACPBJAAMDE = Singleton<BACPBJAAMDE>.Instance;
			if ((item.AOONHPOCBBJ & 2) > 0 && item.HPMLIOLJFFH == (int)mJDGGFCLNLM.HPMLIOLJFFH)
			{
				bACPBJAAMDE.KGLBMNBHBCE();
				bACPBJAAMDE.MMEPKKIGJPF(PJLBEMJEBEL.AttackFirst, DKEGFJLECIO.MGCFJBDKGPO(mJDGGFCLNLM));
				switch ((StageSide)item.HPMLIOLJFFH)
				{
				case StageSide.Player1:
					bACPBJAAMDE.FEGJJICOOGI(KKBEGBNPCPP.AttackFirstPlayer1, DKEGFJLECIO.MGCFJBDKGPO(mJDGGFCLNLM));
					break;
				case StageSide.Player2:
					bACPBJAAMDE.FEGJJICOOGI(KKBEGBNPCPP.AttackFirstPlayer2, DKEGFJLECIO.MGCFJBDKGPO(mJDGGFCLNLM));
					break;
				case StageSide.Player3:
					bACPBJAAMDE.FEGJJICOOGI(KKBEGBNPCPP.AttackFirstPlayer3, DKEGFJLECIO.MGCFJBDKGPO(mJDGGFCLNLM));
					break;
				case StageSide.Player4:
					bACPBJAAMDE.FEGJJICOOGI(KKBEGBNPCPP.AttackFirstPlayer4, DKEGFJLECIO.MGCFJBDKGPO(mJDGGFCLNLM));
					break;
				}
				bACPBJAAMDE.FOCODIFONDK();
				bACPBJAAMDE.BDPEEKGNCAP();
			}
			else
			{
				if ((item.AOONHPOCBBJ & 8) > 0 && item.HPMLIOLJFFH == (int)mJDGGFCLNLM.HPMLIOLJFFH)
				{
					bACPBJAAMDE.LCIAJPFBGMI(PJLBEMJEBEL.MoveFirst, DKEGFJLECIO.GIMKKDMMINP(mJDGGFCLNLM));
					break;
				}
				if ((item.AOONHPOCBBJ & 4) > 0 && item.HPMLIOLJFFH == (int)mJDGGFCLNLM.HPMLIOLJFFH)
				{
					bACPBJAAMDE.LCIAJPFBGMI(PJLBEMJEBEL.DefendFirst, DKEGFJLECIO.MJCMOAIDMBL(mJDGGFCLNLM));
					break;
				}
			}
		}
		global::CBJBMMNFNCJ<List<NBMLPMNPIMG>>.ReleaseGlobal(PLDNADKNAIA);
	}

	private int NCICHBABBMM()
	{
		return NCLGCMHLNNA.GCPLFBNLMMB((LNLPANGIKFA point) => point.IHCHOJFOAAJ > 0 && point.OJHDNPCFBLE);
	}

	private void KMDLPKKMIKO()
	{
		uint jNIMIONKABO = 0u;
		if (IMBAOKAEAEB != null)
		{
			jNIMIONKABO = ((Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB == null || !Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.NBBFFJLIFIC) ? IMBAOKAEAEB.ILCLKEOEEBF : IMBAOKAEAEB.PGDHDKJAHLN);
		}
		foreach (KeyValuePair<uint, GameObject> item in LPIDKIAPINB)
		{
			DDHFNMNJJGP dDHFNMNJJGP = HOMJKCMHFCE.DMGLMKFNMCJ(item.Key);
			GameObject gameObject = LPIDKIAPINB.get_Item(item.Key);
			BJELBPNBMGF.HFDJAMHIMAA<Text>(gameObject.transform, "Text_Description").text = JPKBLHJDOAI.MEKONCAOKFG(dDHFNMNJJGP.JNKJGPLPKNN);
			Transform transform = gameObject.transform.Find("GrpIcon/ImgOn");
			Transform transform2 = gameObject.transform.Find("GrpIcon/ImgOff");
			Transform transform3 = gameObject.transform.Find("GrpIcon/ImgOnHero");
			Transform transform4 = gameObject.transform.Find("GrpIcon/ImgOffHero");
			bool flag = Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB?.NBBFFJLIFIC ?? false;
			uint jFDBEBMJNEE = (uint)LKMLFKCBOPF.EODFAJBFABI.IndexOf(item.Key);
			LHKFBABNPMG lHKFBABNPMG = OCLAPKFCICL(jNIMIONKABO, jFDBEBMJNEE, item.Key);
			transform.gameObject.SetActive(lHKFBABNPMG == LHKFBABNPMG.State_Success && !flag);
			transform2.gameObject.SetActive(lHKFBABNPMG != LHKFBABNPMG.State_Success && !flag);
			transform3.gameObject.SetActive((lHKFBABNPMG == LHKFBABNPMG.State_Success) & flag);
			transform4.gameObject.SetActive((lHKFBABNPMG != LHKFBABNPMG.State_Success) & flag);
		}
	}

	protected void KPKKPEFPDAH()
	{
		JKAFAFAGDFJ.Clear();
		JKAFAFAGDFJ.AddRange(LKHIDKIFKMH);
		JKAFAFAGDFJ.AddRange(IIFDHNMOEKH);
	}

	private void DBLOMONACMA()
	{
		foreach (HCNKHJLGEFJ item in JNPFOBLDLGF)
		{
			item.MHEEICBDOEE();
		}
		JNPFOBLDLGF.Clear();
		FCJNLCAOIJD.Clear();
		foreach (ACABMPJGECD item2 in EFAOOAJHONF)
		{
			item2.MHEEICBDOEE();
		}
		EFAOOAJHONF.Clear();
		foreach (LNLPANGIKFA item3 in NCLGCMHLNNA)
		{
			if (item3.FPGEFLMBLHH != null)
			{
				item3.FPGEFLMBLHH.MHEEICBDOEE();
			}
		}
		NCLGCMHLNNA.Clear();
		JMHEEDOFAEM.GCOIBHGFMOC();
		DHPBMHLIOLA.NIJCKENBIHJ();
	}

	public new virtual void OOBMAFNFHCM()
	{
		if (!PENPPFHAHML.HNJIBCAJCLP)
		{
			IDPLBNHBINH();
			ILHILLEGCJP();
			KMDLPKKMIKO();
			JBANPDDADGN();
			JPOFCNOBAPE();
		}
	}

	private void FLGDKFABKJE(DNJBEJGCEKM IHIJNGMLPPK)
	{
		ADMOHHHBPKL aDMOHHHBPKL = (ADMOHHHBPKL)IHIJNGMLPPK.PGLIFEADPLM;
		if (aDMOHHHBPKL == ADMOHHHBPKL.Battle)
		{
			AJFFIPEEMKH.OMLEMBFFKGF.alpha = 1f;
		}
	}

	protected void NIDGPLPLCFC()
	{
		foreach (LNLPANGIKFA item in NCLGCMHLNNA)
		{
			PENPPFHAHML.JFENADMJAHN.NGPPLKNONPN((uint)item.HBHJPAJAFIH);
		}
	}

	private void AIDHFPKEHBG(int FBALCCPOKGO, List<PHKICOOEBGF> MJBCLIGOCKL)
	{
		if (/*Error near IL_0005: Stack underflow*/ == /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: Unknown opcode: 0xCC*/;
	}

	[CompilerGenerated]
	private void GBHFHMOEIGK()
	{
		if (FCOAIIHFEFJ == DMMKAGLKBOI.Gun)
		{
			DGAFFKNNKAC.OFLGPAKGKCC = !DGAFFKNNKAC.OFLGPAKGKCC;
			DGAFFKNNKAC.OOBMAFNFHCM();
		}
		else if (FCOAIIHFEFJ == DMMKAGLKBOI.Robot)
		{
			GCIIHOAGMHH.OFLGPAKGKCC = !GCIIHOAGMHH.OFLGPAKGKCC;
			GCIIHOAGMHH.OOBMAFNFHCM();
		}
		else if (FCOAIIHFEFJ == DMMKAGLKBOI.Assist)
		{
			HCLGHIJEOGA.OFLGPAKGKCC = !HCLGHIJEOGA.OFLGPAKGKCC;
			HCLGHIJEOGA.OOBMAFNFHCM();
		}
	}

	protected void FJMOBFEHKIA(float PHLIBECGKMO)
	{
		_ = NKKIJGDCLGA.NKAPEHMHMDB;
		Singleton<KOOODOBOGBA>.Instance.HJHBDOIFGHJ(KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		foreach (HCNKHJLGEFJ value in FCJNLCAOIJD.Values)
		{
			value?.FJMOBFEHKIA();
		}
		foreach (LNLPANGIKFA item in NCLGCMHLNNA)
		{
			item.FPGEFLMBLHH?.Update();
		}
	}

	private void AFBMNIFAKHH(DNJBEJGCEKM IHIJNGMLPPK)
	{
		NCNLJOAEJGK aHPBDLGGLLM = IHIJNGMLPPK.NGKDJOAJPGD as NCNLJOAEJGK;
		MFAEDABLJDB.CMKECKKJPOM.MEDBHGKGLGD(aHPBDLGGLLM);
		JBDKOPJBKOI(aHPBDLGGLLM);
	}

	private void PFKCMHNIOOK(List<uint> CKGCAOMHEGM)
	{
		if (CKGCAOMHEGM == null || CKGCAOMHEGM.Count == 0)
		{
			GGOMABLBJKI();
			if (PDMGHJDLOIH == 0)
			{
				KNNPKKPIINN();
			}
		}
		else
		{
			for (int i = 0; i < CKGCAOMHEGM.Count; i++)
			{
				GGPHJACDIBI CS_0024_003C_003E8__locals3 = new GGPHJACDIBI();
				CS_0024_003C_003E8__locals3.sequenceId = CKGCAOMHEGM.get_Item(i);
				if (NCLGCMHLNNA.Exists((LNLPANGIKFA point) => point.GLMHFKJLMDP == CS_0024_003C_003E8__locals3.sequenceId) && CS_0024_003C_003E8__locals3.sequenceId != 0)
				{
					JKAFAFAGDFJ.Add(CKGCAOMHEGM.get_Item(i));
					LKHIDKIFKMH.Add(CKGCAOMHEGM.get_Item(i));
				}
			}
			foreach (LNLPANGIKFA item in NCLGCMHLNNA)
			{
				if (item.GLMHFKJLMDP > 0 && !JKAFAFAGDFJ.Contains((uint)item.GLMHFKJLMDP))
				{
					JKAFAFAGDFJ.Add((uint)item.GLMHFKJLMDP);
					LKHIDKIFKMH.Add((uint)item.GLMHFKJLMDP);
				}
			}
			if (PDMGHJDLOIH == 0)
			{
				KNNPKKPIINN();
			}
			else if (PDMGHJDLOIH > BFPLGMNJOLL.Count + 1)
			{
				PDMGHJDLOIH = (uint)(BFPLGMNJOLL.Count + 1);
			}
		}
		EDPMGNNJPON();
	}

	private void EFILIPALENI(DMMKAGLKBOI BLPILBDINLM)
	{
		if (BLPILBDINLM == FCOAIIHFEFJ)
		{
			return;
		}
		FCOAIIHFEFJ = BLPILBDINLM;
		AJFFIPEEMKH.AIHNOHMJAKL.transform.gameObject.SetActive(FCOAIIHFEFJ == DMMKAGLKBOI.Gun);
		AJFFIPEEMKH.OELKHJOHFHK.gameObject.SetActive(FCOAIIHFEFJ == DMMKAGLKBOI.Gun || FCOAIIHFEFJ == DMMKAGLKBOI.Assist);
		AJFFIPEEMKH.FGPPPHHFMNE.gameObject.SetActive(FCOAIIHFEFJ == DMMKAGLKBOI.Gun || FCOAIIHFEFJ == DMMKAGLKBOI.Assist);
		AJFFIPEEMKH.OLKIHNNIILJ.transform.gameObject.SetActive(FCOAIIHFEFJ == DMMKAGLKBOI.Robot);
		AJFFIPEEMKH.GIJFAHGFFGD.KJKHOEOBEPE(FCOAIIHFEFJ == DMMKAGLKBOI.Gun && Singleton<GNFEOOODKEA>.Instance.PNGIKCMDCGL && Singleton<GNFEOOODKEA>.Instance.AAKMPIEMAKB);
		CDNPGIGKBOA();
		if (PENPPFHAHML.LHOCMAKAKIC)
		{
			if (AJFFIPEEMKH.HOCMIENODGB.Count > 0)
			{
				AJFFIPEEMKH.PADFGKGDEJN.gameObject.SetActive(FCOAIIHFEFJ == DMMKAGLKBOI.Robot);
				foreach (KeyValuePair<uint, LuaBindingNew> item in AJFFIPEEMKH.HOCMIENODGB)
				{
					item.Value.gameObject.SetActive(FCOAIIHFEFJ != DMMKAGLKBOI.Robot);
				}
			}
			else
			{
				AJFFIPEEMKH.PADFGKGDEJN.text = HOMJKCMHFCE.OEFJKLGKDEC((FCOAIIHFEFJ == DMMKAGLKBOI.Robot) ? 392005 : 80324);
			}
		}
		bool flag = HCLGHIJEOGA.AFLHOJLACOI();
		AJFFIPEEMKH.BHGLLEALBOH.transform.gameObject.SetActive((FCOAIIHFEFJ == DMMKAGLKBOI.Assist) & flag);
		AJFFIPEEMKH.DIPJOOOPJJM.transform.gameObject.SetActive(FCOAIIHFEFJ == DMMKAGLKBOI.Assist && !flag);
		NFDJLJHLBME();
		if (PENPPFHAHML.LHOCMAKAKIC)
		{
			AJFFIPEEMKH.HKDCKIPMJBM.get_Item(0u).gameObject.GetComponent<GFButton>().interactable = BLPILBDINLM == DMMKAGLKBOI.Robot;
			AJFFIPEEMKH.HKDCKIPMJBM.get_Item(1u).gameObject.GetComponent<GFButton>().interactable = BLPILBDINLM != DMMKAGLKBOI.Robot;
		}
		if (AJFFIPEEMKH.HOCMIENODGB.Count > 1)
		{
			AJFFIPEEMKH.HOCMIENODGB.get_Item(0u).GetComponent<GFButton>().interactable = BLPILBDINLM == DMMKAGLKBOI.Assist;
			AJFFIPEEMKH.HOCMIENODGB.get_Item(1u).GetComponent<GFButton>().interactable = BLPILBDINLM != DMMKAGLKBOI.Assist;
		}
	}

	[CompilerGenerated]
	private void AEOKPLMOOBJ(object BPHHALPPCME)
	{
		IIBELFKMMBK();
		OOBMAFNFHCM();
		GHFBIPNAGJM(LIGNLLAANKI: true);
		EDPMGNNJPON();
	}

	private void AHCOBICMMHO(bool DCNCKLOKFJM)
	{
		if (DCNCKLOKFJM)
		{
			MPCFEAHNHGK?.IAHHPJOPKEJ();
			FCFOFBFAFKK?.IAHHPJOPKEJ();
		}
		else
		{
			MPCFEAHNHGK?.AKACFDCEELM();
			FCFOFBFAFKK?.AKACFDCEELM();
		}
	}

	[CompilerGenerated]
	internal static int HJDDDNIFOFM(List<LNLPANGIKFA> JPFCMHEDDEJ, int JFDBEBMJNEE)
	{
		int num = 0;
		if (JFDBEBMJNEE < JPFCMHEDDEJ.Count)
		{
			for (int i = 0; i < JFDBEBMJNEE; i++)
			{
				if (JPFCMHEDDEJ.get_Item(i).IHCHOJFOAAJ != 0)
				{
					num++;
				}
			}
		}
		return num;
	}

	private static GameObject ONCLIIBIPMO(string OICLNGFHCKK)
	{
		if (!LNAIAFCHFIA.TryGetValue(OICLNGFHCKK, out var value))
		{
			value = Singleton<JIHMNDGPNMF>.Instance.ONCLIIBIPMO(OICLNGFHCKK);
			LNAIAFCHFIA.Add(OICLNGFHCKK, value);
		}
		return value;
	}

	[CompilerGenerated]
	private void AJBPKPBLMFO()
	{
		LBAPPJGECKH(JMIBAFKJDJF: true);
	}

	private void GBOJBCHOGJN()
	{
		EBACBLOJHKD();
		JALNDDNIODF();
		PBFJMOPLMEM();
		CPODLIKLGIK(IMBDBDFDNLH: true);
		EDPMGNNJPON();
		HNKICBOBBII();
		CPJKGFDEOJI();
	}

	private void JINPDLCPGDD()
	{
		BNLAPEAJKGB = false;
		AJFFIPEEMKH.OKHGEKLHDCF.interactable = BNLAPEAJKGB;
		AJFFIPEEMKH.AOKFNINBDCG.interactable = BNLAPEAJKGB;
		NIBHHJICDIO.Clear();
		ENCNOEENGEE.Clear();
		IIMCINGNHJA.Clear();
		JAOEFIAAOBE.Clear();
		foreach (LNLPANGIKFA item in PADIJJLGCGB)
		{
			if (!item.OJHDNPCFBLE)
			{
				PHKICOOEBGF pHKICOOEBGF = new PHKICOOEBGF();
				pHKICOOEBGF.KOPEKKOAHAD = ((item.IHCHOJFOAAJ >= 0) ? item.IHCHOJFOAAJ : 0);
				pHKICOOEBGF.ALHBKKJKIEO = (uint)item.HBHJPAJAFIH;
				pHKICOOEBGF.FJLPDJOIEAI = item.FJLPDJOIEAI;
				pHKICOOEBGF.DIPNODLMGND = item.DFBDAFHJJGF;
				NIBHHJICDIO.Add(pHKICOOEBGF);
			}
			else
			{
				BJKCBLHBPGJ bJKCBLHBPGJ = new BJKCBLHBPGJ();
				bJKCBLHBPGJ.OLBLDAPHLBF = ((item.LFCGFHACPDA >= 0) ? item.LFCGFHACPDA : 0);
				bJKCBLHBPGJ.ALHBKKJKIEO = (uint)item.HBHJPAJAFIH;
				bJKCBLHBPGJ.FJLPDJOIEAI = item.FJLPDJOIEAI;
				IIMCINGNHJA.Add(bJKCBLHBPGJ);
			}
		}
		EEKLGBFMPKC();
		if (PENPPFHAHML.OELLAEHCEJC().ANGKMHICAMF().Count <= 1)
		{
			return;
		}
		foreach (LNLPANGIKFA item2 in FDDIOPOIOBJ)
		{
			if (!item2.OJHDNPCFBLE)
			{
				PHKICOOEBGF pHKICOOEBGF2 = new PHKICOOEBGF();
				pHKICOOEBGF2.KOPEKKOAHAD = ((item2.IHCHOJFOAAJ >= 0) ? item2.IHCHOJFOAAJ : 0);
				pHKICOOEBGF2.ALHBKKJKIEO = (uint)item2.HBHJPAJAFIH;
				pHKICOOEBGF2.FJLPDJOIEAI = item2.FJLPDJOIEAI;
				pHKICOOEBGF2.IGCNNBMKLBP = item2.IGCNNBMKLBP;
				pHKICOOEBGF2.DIPNODLMGND = item2.DFBDAFHJJGF;
				ENCNOEENGEE.Add(pHKICOOEBGF2);
			}
			else
			{
				BJKCBLHBPGJ bJKCBLHBPGJ2 = new BJKCBLHBPGJ();
				bJKCBLHBPGJ2.OLBLDAPHLBF = ((item2.LFCGFHACPDA >= 0) ? item2.LFCGFHACPDA : 0);
				bJKCBLHBPGJ2.ALHBKKJKIEO = (uint)item2.HBHJPAJAFIH;
				bJKCBLHBPGJ2.FJLPDJOIEAI = item2.FJLPDJOIEAI;
				JAOEFIAAOBE.Add(bJKCBLHBPGJ2);
			}
		}
	}

	protected void IIBELFKMMBK()
	{
		for (int i = 0; i < NCLGCMHLNNA.Count; i++)
		{
			LNLPANGIKFA lNLPANGIKFA = NCLGCMHLNNA.get_Item(i);
			if (lNLPANGIKFA.IHCHOJFOAAJ <= 0)
			{
				continue;
			}
			ACABMPJGECD aCABMPJGECD = CLJLOGMOKPO();
			if (lNLPANGIKFA.OJHDNPCFBLE)
			{
				aCABMPJGECD.HFOAJBCBECL(lNLPANGIKFA.IHCHOJFOAAJ, lNLPANGIKFA.LFCGFHACPDA, lNLPANGIKFA.HBHJPAJAFIH, lNLPANGIKFA.LLKOLAIIBDB, lNLPANGIKFA.FJLPDJOIEAI);
			}
			else
			{
				aCABMPJGECD.MPCNKJNKGOL(lNLPANGIKFA.IHCHOJFOAAJ, lNLPANGIKFA.GLMHFKJLMDP, lNLPANGIKFA.GEHDGIPELJC, lNLPANGIKFA.EGPCDADEGAM, lNLPANGIKFA.HBHJPAJAFIH, lNLPANGIKFA.LLKOLAIIBDB, lNLPANGIKFA.FJLPDJOIEAI, 0f, 0, lNLPANGIKFA.DFBDAFHJJGF, KMMHIGNEPFM: true, lNLPANGIKFA.MICMLONKFJF, lNLPANGIKFA.HJAMBANEMFE, lNLPANGIKFA.IGCNNBMKLBP);
			}
			lNLPANGIKFA.FPGEFLMBLHH = aCABMPJGECD;
			Vector3 vector = new Vector3(0f, 180f, 0f);
			uint num = PENPPFHAHML.OELLAEHCEJC().ANGKMHICAMF().get_Item(MPJDPPEGLBK);
			HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(num);
			if (!PENPPFHAHML.HDMBMMMJEOP)
			{
				if (dataById.IMBIMBAHBLL.Count > 1)
				{
					vector = new Vector3(0f, dataById.IMBIMBAHBLL[1], 0f);
				}
				aCABMPJGECD.AGGBMOKGGNI(Quaternion.Euler(0f, 0f - vector.get_Item(1), 0f).eulerAngles);
			}
		}
	}

	private void NBALDLLLBFD(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (JFEAHELKNEP != null && !JFEAHELKNEP.LLLONELJNAG)
		{
			JFEAHELKNEP.OFCHJEBIIKP();
			JFEAHELKNEP.CMDIPCEEPHO();
			JFEAHELKNEP = null;
		}
		bool flag = (bool)IHIJNGMLPPK.PGLIFEADPLM;
		AJFFIPEEMKH.FLJBBMABMHJ.FPNPPHIPMGF(ECACABAAFDJ: false);
		IGKGOMPGFEA();
		if (flag)
		{
			LNCHIOOMOIC.BNMIMODLHDJ();
			if (IJFLDNECOFK && AJFFIPEEMKH.AKGABKMOCFK != null)
			{
				AJFFIPEEMKH.AKGABKMOCFK.ResetTrigger(UIFadeOutHelper.FadeIn);
				AJFFIPEEMKH.AKGABKMOCFK.SetTrigger(UIFadeOutHelper.FadeOut);
			}
			AJFFIPEEMKH.OKFLJFIDGIM.ResetTrigger("SecondaryFront_UI_FadeIn");
			AJFFIPEEMKH.OKFLJFIDGIM.SetTrigger("SecondaryFront_UI_FadeOut");
			JFEAHELKNEP = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, IAEBJPOPANG);
		}
		else
		{
			AJFFIPEEMKH.CKDHNCICONL.localScale = Vector3.one;
			if (LNCHIOOMOIC.MBGAGEAOCBB)
			{
				LNCHIOOMOIC.FJCKNDEFDKB(JLDANEKNAAH: true);
				LNCHIOOMOIC.FPNPPHIPMGF(JMIBAFKJDJF: true);
			}
			AJFFIPEEMKH.AAKDDEJPNPE.KJKHOEOBEPE(JLDANEKNAAH: true);
			bool flag2 = false;
			AJFFIPEEMKH.MHNKNGMIAHD.KJKHOEOBEPE(flag2 || PENPPFHAHML.LHOCMAKAKIC);
			AJFFIPEEMKH.HBPIKJMNGKL.KJKHOEOBEPE(JLDANEKNAAH: true);
			AJFFIPEEMKH.LLCNMDPJJDM.KJKHOEOBEPE(JLDANEKNAAH: true);
			AJFFIPEEMKH.GDPAECIKFNC.KJKHOEOBEPE(JLDANEKNAAH: true);
			AJFFIPEEMKH.IPHIJLCMACH.KJKHOEOBEPE(JLDANEKNAAH: true);
			AJFFIPEEMKH.DAHAFFKHEPB.KJKHOEOBEPE(IJFLDNECOFK);
			if (IJFLDNECOFK && AJFFIPEEMKH.AKGABKMOCFK != null)
			{
				AJFFIPEEMKH.AKGABKMOCFK.ResetTrigger(UIFadeOutHelper.FadeOut);
				AJFFIPEEMKH.AKGABKMOCFK.SetTrigger(UIFadeOutHelper.FadeIn);
			}
			AJFFIPEEMKH.OKFLJFIDGIM.ResetTrigger("SecondaryFront_UI_FadeOut");
			AJFFIPEEMKH.OKFLJFIDGIM.SetTrigger("SecondaryFront_UI_FadeIn");
		}
		KOCJPKBPBKN?.FPNPPHIPMGF(flag);
		EPPKOONGBKM?.FPNPPHIPMGF(!flag, MOCBIJLAOFP: true);
		AJFFIPEEMKH.GPOPMPBPJMF.KJKHOEOBEPE(flag);
	}

	protected unsafe virtual void EFPAFAJKLJK(bool MBNPKCHBODC = false)
	{
		CINABJCHLJG();
		Singleton<BACPBJAAMDE>.Instance.MCEBACNDNOO();
		if (Singleton<KMGAMKPNMOB>.Instance.JCFIAPDFKLH)
		{
			return;
		}
		if (PENPPFHAHML.PLIAKPIMEOB.PAPJDGEPNMB == 34 && Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is LABFHGFDPHC lABFHGFDPHC && !Singleton<LCHCJLPEHJI>.Instance.PDLINEKPMDL(lABFHGFDPHC.FHIJJKLFAHG))
		{
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(270280), MessageBox.MNHIMMPCGOE.eMidBtn, (object o) =>
			{
				//IL_0002: Invalid comparison between Unknown and I8
				if ((long)/*Error near IL_0004: Stack underflow*/ <= *(long*)4)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0009: Stack underflow*/ == /*Error near IL_0009: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*OpCode not supported: DebugBreak*/;
				if (/*Error near IL_000c: Stack underflow*/ < /*Error near IL_000c: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = null;
				_ = 8;
				/*Error: End of method reached without returning.*/;
			}, KOOODOBOGBA.OFPKOLFGBEM.SystemInfo);
			return;
		}
		if (PENPPFHAHML.PLIAKPIMEOB.MCDPOOHIEMG() && !PENPPFHAHML.KBEGIMBKPDA && !Singleton<IPEDFCLPJCD>.Instance.PFMNDNAEFAH && PENPPFHAHML.PLIAKPIMEOB.NLCEOGLCJCH == 30)
		{
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(208), Singleton<HAICIEFCEOB>.Instance.JKCABJKJHFH(227u), MessageBox.MNHIMMPCGOE.eMidBtn, (object o) =>
			{
				CGBMGEDJEOK.BGDBJAEOCMN(1020197);
				Singleton<FBMILMFLJFI>.Instance.JAAAAOADMHP(KLPOLAPCBLG: false);
			}, null, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
			return;
		}
		uint num = PENPPFHAHML.GGOAFPJADHM.GOKDDDMLBPM;
		int num2 = NLCBPKHBLHF();
		if (num2 < num)
		{
			PDOCNHDPILG.DLPJCGHFIBL(string.Format(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(70004L).NHIJNFCHPLL), num));
			return;
		}
		MKMIAEBNKFI();
		OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(LKMLFKCBOPF.IHCHOJFOAAJ);
		if (oJKLJBHFLLF != null && oJKLJBHFLLF.IGAHIEELFOG <= 1)
		{
			if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB != null && !Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.JJPFELPADHE && PENPPFHAHML.PLIAKPIMEOB.FKAKKHFICMI != 0 && !PENPPFHAHML.PLIAKPIMEOB.MCDPOOHIEMG() && Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(PENPPFHAHML.PLIAKPIMEOB.FKAKKHFICMI, MDNIILLFDAD: false, 0L) < PENPPFHAHML.PLIAKPIMEOB.COIGNOJOHPC)
			{
				string format = JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(602L).NHIJNFCHPLL);
				string arg = HOMJKCMHFCE.OMFPOKKFHHO(PENPPFHAHML.PLIAKPIMEOB.FKAKKHFICMI).LOFOELMBDBM.EFBNCCHMFCE;
				PDOCNHDPILG.DLPJCGHFIBL(string.Format(format, arg));
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComStaminaGetDialogV2);
				return;
			}
		}
		else if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB != null && !Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.JJPFELPADHE && PENPPFHAHML.PLIAKPIMEOB.IMEAODHGMCO != 0 && !PENPPFHAHML.PLIAKPIMEOB.MCDPOOHIEMG() && Singleton<EEDEOLNDCFF>.Instance.LGGMKEAIIDB(PENPPFHAHML.PLIAKPIMEOB.IMEAODHGMCO, MDNIILLFDAD: false, 0L) < PENPPFHAHML.PLIAKPIMEOB.KLAEPHABIBA)
		{
			string format2 = JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(602L).NHIJNFCHPLL);
			string arg2 = HOMJKCMHFCE.OMFPOKKFHHO(PENPPFHAHML.PLIAKPIMEOB.IMEAODHGMCO).LOFOELMBDBM.EFBNCCHMFCE;
			PDOCNHDPILG.DLPJCGHFIBL(string.Format(format2, arg2));
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComStaminaGetDialogV2);
			return;
		}
		foreach (int item in DGAFFKNNKAC.PAMNCMPEDFH)
		{
			if (!FNCKFIOCGON(item, out var _))
			{
				PDOCNHDPILG.DLPJCGHFIBL(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(50005L).NHIJNFCHPLL));
				return;
			}
		}
		if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is FKMDMJMFIOE && num2 < DEBHCMFFEKL)
		{
			PDOCNHDPILG.DLPJCGHFIBL(string.Format(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(597079L).NHIJNFCHPLL), DEBHCMFFEKL.ToString()));
			return;
		}
		StringBuilder stringBuilder = new StringBuilder();
		bool flag = false;
		if (!MBNPKCHBODC && num2 < DEBHCMFFEKL && num2 < Singleton<JPNCPBHPNLA>.Instance.BPOOIOBJPLL - DGAFFKNNKAC.PEIAFNOBIKC && num2 < DGAFFKNNKAC.POCDCELAKDE)
		{
			flag = true;
			stringBuilder.Append(HOMJKCMHFCE.OEFJKLGKDEC(1004) + "、");
		}
		if (!MBNPKCHBODC)
		{
			HNOIJIAPLAD jPAPDACHEFJ = JPAPDACHEFJ;
			if (jPAPDACHEFJ != null && jPAPDACHEFJ.KHBPIGJBKIP == 1 && NCICHBABBMM() < PENPPFHAHML.PNMBNOEAHLI)
			{
				flag = true;
				stringBuilder.Append(HOMJKCMHFCE.OEFJKLGKDEC(80339) + "、");
			}
		}
		if (!MBNPKCHBODC && Singleton<GNFEOOODKEA>.Instance.PLMNOHIAGJH != null && !Singleton<GNFEOOODKEA>.Instance.PLMNOHIAGJH.GPFOENMLLJN())
		{
			flag = true;
			stringBuilder.Append(HOMJKCMHFCE.OEFJKLGKDEC(399103) + "、");
		}
		if (flag)
		{
			string fCMKJABEDAA = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(6089), stringBuilder.ToString().TrimEnd('、'));
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(208), fCMKJABEDAA, null, BJGJILIGLIG, null, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		}
		else
		{
			BJGJILIGLIG(null);
		}
	}

	private void FCEKBOCPBGE()
	{
		if (IDIFDAKBCOE != null)
		{
			Vector3 vector = IDIFDAKBCOE.WorldToScreenPoint(IDIFDAKBCOE.transform.position);
			BFMMHFEACBG = new Vector3(Screen.width / 2, Screen.height / 2, vector.z);
			CELEACFAEIH = new Vector2(Screen.width, Screen.height);
			if (GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.PC)
			{
				EAEOCKOMKAO = (int)((float)Screen.height * 0.28f);
				ADFJIOPPCGK = (int)((float)Screen.height * 0.025f);
			}
			else
			{
				EAEOCKOMKAO = (int)((float)Screen.height * 0.2f);
				ADFJIOPPCGK = (int)((float)Screen.height * 0.025f);
			}
		}
	}

	public void LAIFGHGOKJE()
	{
		IGKGOMPGFEA();
		HGOBBLGBMEN();
		List<uint> list = new List<uint>();
		foreach (LNLPANGIKFA item in NCLGCMHLNNA)
		{
			list.Add((uint)item.IHCHOJFOAAJ);
		}
		CFNBLMKEFEM(OGLKPEKPCIA: true);
		EFPAFAJKLJK();
	}

	public void LFPLEHFHLGF()
	{
		bool dHMEMNBCLEC = DHMEMNBCLEC;
		MFAEDABLJDB.HBPIKJMNGKL.interactable = dHMEMNBCLEC;
		int num = 0;
		foreach (LNLPANGIKFA item in NCLGCMHLNNA)
		{
			num += item.IHCHOJFOAAJ;
		}
		uint num2 = PENPPFHAHML.GGOAFPJADHM.GOKDDDMLBPM;
		if (num == 0 && num2 != 0)
		{
			MFAEDABLJDB.HBPIKJMNGKL.interactable = false;
		}
	}

	private void BKLNOBHICGJ()
	{
		AJFFIPEEMKH.FKBOJPFHIBN.onClick.AddListener(JJALNACINIF);
		AJFFIPEEMKH.KIOOCDBCEHF.onClick.AddListener(JJALNACINIF);
		AJFFIPEEMKH.GKLIFJJNNHF.onClick.AddListener(ELPMAHFIAJD);
		AJFFIPEEMKH.DNMAPLFBENO.onClick.AddListener(EGIPBIGCDEA);
		AJFFIPEEMKH.CKOIGEIIOGA.onClick.AddListener(IDMGCOICGCB);
		AJFFIPEEMKH.LLCNMDPJJDM?.onClick.AddListener(GNDPABJFCDK);
	}

	private void IGBHJGLCJCL()
	{
	}

	private void KADJGPELNFE(int JFDBEBMJNEE, Transform DDOPNAPOLMD = null)
	{
		GCIIHOAGMHH.DDEIKODOIEO = JFDBEBMJNEE;
		switch (JFDBEBMJNEE)
		{
		case 0:
			HCMHFFBNNNK.PGDLMKBBNJK = ECELNMCINFH.Level;
			break;
		case 1:
			HCMHFFBNNNK.PGDLMKBBNJK = ECELNMCINFH.Rank;
			break;
		case 2:
			HCMHFFBNNNK.PGDLMKBBNJK = ECELNMCINFH.FightingCapacity;
			break;
		}
		int iPHIGCPAMGO = 82002 + JFDBEBMJNEE;
		BDINMGKOCFC.text = HOMJKCMHFCE.OEFJKLGKDEC(iPHIGCPAMGO);
		DGAFFKNNKAC.OOBMAFNFHCM();
		GCIIHOAGMHH.OOBMAFNFHCM();
		LBAPPJGECKH(JMIBAFKJDJF: false);
	}

	protected void KCLEFFMJONK()
	{
		_ = Singleton<GNFEOOODKEA>.Instance.PLMNOHIAGJH != null;
	}

	private void FHFMKDLFNPH(int FBALCCPOKGO = 0, int DAMODLGJOBJ = 0)
	{
		GEMLEDHFNEA CS_0024_003C_003E8__locals6 = new GEMLEDHFNEA();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.ret = FBALCCPOKGO;
		HBBFKBBJBMK(CS_0024_003C_003E8__locals6.ret);
		if (Singleton<GNFEOOODKEA>.Instance.JPFDABOIMFF.LEENPPGJLDJ != null && DAMODLGJOBJ != 0)
		{
			KDLFDPBJKBH kDLFDPBJKBH = Singleton<GNFEOOODKEA>.Instance.JPFDABOIMFF.LEENPPGJLDJ;
			Singleton<PDAFHONNGIH>.Instance.FANABCAICIM(kDLFDPBJKBH.EEKPIJAHOFK, DAMODLGJOBJ, (int assitRet) =>
			{
				CS_0024_003C_003E8__locals6._003C_003E4__this.GBOJBCHOGJN();
				CS_0024_003C_003E8__locals6._003C_003E4__this.HBBFKBBJBMK(CS_0024_003C_003E8__locals6.ret);
			});
		}
		else
		{
			GBOJBCHOGJN();
		}
	}

	public bool GPLOKMPJGPF(int GLMHFKJLMDP, int BFOJAOGLNAA)
	{
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(GLMHFKJLMDP);
		if (dataById == null)
		{
			return false;
		}
		uint num = dataById.HFEHAIICHFN;
		PCODPEIDJAH dataById2 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(BFOJAOGLNAA, ignoreEmpty: true);
		if (dataById2 != null && dataById2.HFEHAIICHFN == num)
		{
			return false;
		}
		foreach (LNLPANGIKFA item in NCLGCMHLNNA)
		{
			if (item.IHCHOJFOAAJ != 0)
			{
				EOICOPLMKAL eOICOPLMKAL = Singleton<PDAFHONNGIH>.Instance.GGMBJMLIHEO(item.FJLPDJOIEAI, item.IHCHOJFOAAJ, item.MICMLONKFJF);
				if (eOICOPLMKAL != null && eOICOPLMKAL.GOPBIHCCKAD.HFEHAIICHFN == num)
				{
					return true;
				}
			}
		}
		return false;
	}

	public float CJOLOKJHDJG()
	{
		if (AFIFFIHBMCI != null && AFIFFIHBMCI.UseHelperData)
		{
			return AFIFFIHBMCI.Radius;
		}
		return EAEOCKOMKAO;
	}

	protected void IEIAOPLFMOH()
	{
		for (int i = 0; i < EMKKLELDHFK.Count; i++)
		{
			if (PADIJJLGCGB.get_Item(i) != null)
			{
				PADIJJLGCGB.get_Item(i).MIAONEDPMMA(EMKKLELDHFK.get_Item(i));
			}
		}
	}

	private void NCHGJAMEAKH()
	{
		if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is BOMIGPKFMMI bOMIGPKFMMI)
		{
			if (bOMIGPKFMMI.JLHKKAIANMG())
			{
				AJFFIPEEMKH.JHENICPLJKJ.gameObject.SetActive(value: false);
			}
		}
		else if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is FHGGJCMAKPP)
		{
			AJFFIPEEMKH.JHENICPLJKJ.gameObject.SetActive(value: false);
		}
	}

	public void CEIPHGHOONF(bool NMBFAHLNFFF)
	{
		if (NMBFAHLNFFF)
		{
			CBBCAPMBEEG?.LOBPLAJMABN();
		}
		else
		{
			CBBCAPMBEEG?.IJHDOHIDJAF();
		}
	}

	public void JJHIHFOBKEL(HCNKHJLGEFJ DMLAAAJAFLL, HCMEGELGGDA IOJPEFJHEJM)
	{
		foreach (HCNKHJLGEFJ value in FCJNLCAOIJD.Values)
		{
			value.OCJHPGDFPFE(IMBDBDFDNLH: false);
		}
		if (DMLAAAJAFLL != null)
		{
			HNJOMOOJMFK = DMLAAAJAFLL;
			HNJOMOOJMFK.OCJHPGDFPFE(IMBDBDFDNLH: true);
			FDJPKAOEJCF(JMIBAFKJDJF: true, DMLAAAJAFLL, IOJPEFJHEJM);
		}
		else
		{
			HNJOMOOJMFK = null;
			FDJPKAOEJCF(JMIBAFKJDJF: false, null);
		}
	}

	private void CINABJCHLJG()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ == /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ >= /*Error near IL_0006: ldloca 26 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000a: stloc 30 (out-of-bounds)*/;
		/*Error near IL_000c: Unknown opcode: 0xBC*/;
	}

	[CompilerGenerated]
	private void AOBPOMGCMMI()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ != /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public bool EEEDDKBOKLB(GCGBHHKAGEM DMLAAAJAFLL)
	{
		if (DCMHPJIHOIE != 0)
		{
			return EOICOPLMKAL.OMGACANCKJM(DMLAAAJAFLL.OHOBGIGFMNL.BGNGHDPGLFL, (uint)(DCMHPJIHOIE - 1));
		}
		return true;
	}

	public List<int> FEMAKGCBFIC()
	{
		List<int> list = new List<int>();
		foreach (LNLPANGIKFA item in NCLGCMHLNNA)
		{
			if (item.IHCHOJFOAAJ != 0 && item.EHOCPACNPBN == 0)
			{
				list.Add(item.IHCHOJFOAAJ);
			}
		}
		return list;
	}

	private void HANOLEKNMAJ()
	{
		if (EOKJKIBGLGN == 0)
		{
			return;
		}
		float num = (float)EOKJKIBGLGN - (Time.realtimeSinceStartup - FBOCLCADGAE);
		if (num <= 0f)
		{
			EOKJKIBGLGN = 0u;
			if (PENPPFHAHML.PLIAKPIMEOB.MCDPOOHIEMG())
			{
				MFAEDABLJDB.FICDCNNAHGC.text = NJLJGIPKOMP.APGLGPIHFEF(0f);
				EFPAFAJKLJK(MBNPKCHBODC: true);
			}
			else
			{
				MFAEDABLJDB.JKGLKIKJDMC.text = NJLJGIPKOMP.APGLGPIHFEF(0f);
			}
			return;
		}
		if (num <= 11f && !CNHLNGMLPDB)
		{
			CNHLNGMLPDB = true;
			CGBMGEDJEOK.GIHGGCIHBLK(1020197);
		}
		MFAEDABLJDB.FICDCNNAHGC.text = NJLJGIPKOMP.APGLGPIHFEF(num);
		MFAEDABLJDB.OECMNCOEHMD.FillAmount = 1f * num / (float)EOKJKIBGLGN;
		if (!PENPPFHAHML.PLIAKPIMEOB.MCDPOOHIEMG())
		{
			MFAEDABLJDB.JKGLKIKJDMC.text = NJLJGIPKOMP.APGLGPIHFEF(num);
		}
	}

	private static GameObject JFEKMOCMPDN(string OICLNGFHCKK)
	{
		if (!LNAIAFCHFIA.TryGetValue(OICLNGFHCKK, out var value))
		{
			value = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN(OICLNGFHCKK, MOAEJIFDJCF: false);
			LNAIAFCHFIA.Add(OICLNGFHCKK, value);
		}
		return value;
	}

	protected void Update(float PHLIBECGKMO)
	{
		FJMOBFEHKIA(PHLIBECGKMO);
		if (NBLMIOMOIHF)
		{
			FCFOFBFAFKK.Update();
			CEFNGHFOPPD();
		}
	}

	public void NFDJLJHLBME()
	{
		if (FCOAIIHFEFJ == DMMKAGLKBOI.Gun)
		{
			if (JNIFOMPDPED == null || JNIFOMPDPED.IFHMDELIDJO())
			{
				AJFFIPEEMKH.HDPPNBLHHMN.gameObject.SetActive(value: false);
				AEAKHGIFPJJ?.EKGIFIOJFDL();
				AJFFIPEEMKH.OELKHJOHFHK.gameObject.SetActive(value: true);
			}
			else
			{
				AEAKHGIFPJJ?.IJHDOHIDJAF();
				AJFFIPEEMKH.HDPPNBLHHMN.gameObject.SetActive(value: true);
				JNIFOMPDPED.LLMKGGDKKBJ(AJFFIPEEMKH.EFCIHDPKAJP);
				AJFFIPEEMKH.OELKHJOHFHK.gameObject.SetActive(value: false);
			}
		}
		else if (FCOAIIHFEFJ == DMMKAGLKBOI.Robot)
		{
			if (JNIFOMPDPED == null || JNIFOMPDPED.MIPAJENHFMA())
			{
				AJFFIPEEMKH.HDPPNBLHHMN.gameObject.SetActive(value: false);
				AEAKHGIFPJJ?.EKGIFIOJFDL();
				if (!PENPPFHAHML.LHOCMAKAKIC)
				{
					AJFFIPEEMKH.OELKHJOHFHK.gameObject.SetActive(value: true);
				}
				return;
			}
			AEAKHGIFPJJ?.IJHDOHIDJAF();
			AJFFIPEEMKH.HDPPNBLHHMN.gameObject.SetActive(value: true);
			JNIFOMPDPED.FNLCOAINOCA(AJFFIPEEMKH.EFCIHDPKAJP);
			if (!PENPPFHAHML.LHOCMAKAKIC)
			{
				AJFFIPEEMKH.HJIOGPKFKNA.gameObject.SetActive(value: false);
			}
		}
		else if (FCOAIIHFEFJ == DMMKAGLKBOI.Assist)
		{
			if (JNIFOMPDPED == null || JNIFOMPDPED.IFHMDELIDJO())
			{
				AJFFIPEEMKH.HDPPNBLHHMN.gameObject.SetActive(value: false);
				AEAKHGIFPJJ?.EKGIFIOJFDL();
				AJFFIPEEMKH.OELKHJOHFHK.gameObject.SetActive(value: true);
			}
			else
			{
				AEAKHGIFPJJ?.IJHDOHIDJAF();
				AJFFIPEEMKH.HDPPNBLHHMN.gameObject.SetActive(value: true);
				JNIFOMPDPED.LLMKGGDKKBJ(AJFFIPEEMKH.EFCIHDPKAJP);
				AJFFIPEEMKH.OELKHJOHFHK.gameObject.SetActive(value: false);
			}
		}
	}

	[CompilerGenerated]
	private void NPEAIBMAMCE(int FBALCCPOKGO)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	public LNLPANGIKFA MHOBDCCLDNA(uint GLMHFKJLMDP)
	{
		DGNGDHJNNEA CS_0024_003C_003E8__locals2 = new DGNGDHJNNEA();
		CS_0024_003C_003E8__locals2.gunId = GLMHFKJLMDP;
		return NCLGCMHLNNA.PFFIPLADGEL((LNLPANGIKFA point) => point.IHCHOJFOAAJ == CS_0024_003C_003E8__locals2.gunId);
	}

	protected void DCCPMELKBOB(uint GLMHFKJLMDP)
	{
		if (!LKHIDKIFKMH.Contains(GLMHFKJLMDP) && !IIFDHNMOEKH.Contains(GLMHFKJLMDP))
		{
			IIFDHNMOEKH.Add(GLMHFKJLMDP);
		}
		int count = BFPLGMNJOLL.Count;
		KPKKPEFPDAH();
		DJDNHFGGNPE(count);
		EDPMGNNJPON();
	}

	private bool BOAFHCJJOLN(int IHCHOJFOAAJ, int GLMHFKJLMDP, ulong FJLPDJOIEAI, int BDCDGEHFBAO, int ADGAEJOCILH, bool DFFDBENJFJD = false)
	{
		LNLPANGIKFA lNLPANGIKFA = MKHLOGLFHHO(ADGAEJOCILH);
		if (lNLPANGIKFA == null)
		{
			return false;
		}
		if (!lNLPANGIKFA.OJHDNPCFBLE)
		{
			return false;
		}
		if (lNLPANGIKFA.CBNJMJAHHIO > PENPPFHAHML.MMFBNLFIBAC)
		{
			PDOCNHDPILG.DLPJCGHFIBL("地格未解锁，地图" + lNLPANGIKFA.CBNJMJAHHIO + "级解锁");
			return false;
		}
		if (lNLPANGIKFA.IHCHOJFOAAJ == 0 && NCICHBABBMM() >= PENPPFHAHML.PNMBNOEAHLI)
		{
			PDOCNHDPILG.DLPJCGHFIBL(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(3007L).NHIJNFCHPLL));
			return false;
		}
		if (FNCKFIOCGON(IHCHOJFOAAJ, out var DCAPJGFNDFA) && DCAPJGFNDFA.HBHJPAJAFIH != lNLPANGIKFA.HBHJPAJAFIH && !DFFDBENJFJD)
		{
			LNLPANGIKFA fAGMGGJEEDO = DCAPJGFNDFA;
			lNLPANGIKFA.BJKPBCLDLON(fAGMGGJEEDO);
			lNLPANGIKFA.FPGEFLMBLHH?.HFOAJBCBECL(IHCHOJFOAAJ, GLMHFKJLMDP, lNLPANGIKFA.HBHJPAJAFIH, lNLPANGIKFA.LLKOLAIIBDB, FJLPDJOIEAI);
			MFAEDABLJDB.HBPIKJMNGKL.interactable = true;
			return true;
		}
		lNLPANGIKFA.IHCHOJFOAAJ = IHCHOJFOAAJ;
		lNLPANGIKFA.FJLPDJOIEAI = FJLPDJOIEAI;
		lNLPANGIKFA.LFCGFHACPDA = GLMHFKJLMDP;
		lNLPANGIKFA.GEHDGIPELJC = 0u;
		lNLPANGIKFA.MICMLONKFJF = 0u;
		lNLPANGIKFA.BDCDGEHFBAO = BDCDGEHFBAO;
		if (lNLPANGIKFA.FPGEFLMBLHH == null)
		{
			lNLPANGIKFA.FPGEFLMBLHH = CLJLOGMOKPO();
		}
		lNLPANGIKFA.FPGEFLMBLHH.HFOAJBCBECL(IHCHOJFOAAJ, GLMHFKJLMDP, lNLPANGIKFA.HBHJPAJAFIH, lNLPANGIKFA.LLKOLAIIBDB, FJLPDJOIEAI);
		MFAEDABLJDB.HBPIKJMNGKL.interactable = true;
		return true;
	}

	private void MCEJOFLCNLB()
	{
		foreach (LNLPANGIKFA item in NCLGCMHLNNA)
		{
			if (DGAFFKNNKAC.MKGFFKFFPMO(item.IHCHOJFOAAJ, item.FJLPDJOIEAI, out var DCAPJGFNDFA))
			{
				item.BDCDGEHFBAO = DCAPJGFNDFA.IHEAEIAIEAK;
			}
		}
		BIMGIGOCCDB();
	}

	[CompilerGenerated]
	private void CNKBCNAKKOO()
	{
		LNCHIOOMOIC.BNMIMODLHDJ();
		FCFOFBFAFKK.BEBHDFJHILB();
		FCAACPEEILD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.35f, (object BPHHALPPCME) =>
		{
			LNCHIOOMOIC?.FPNPPHIPMGF(JMIBAFKJDJF: false);
			AJFFIPEEMKH?.CKDHNCICONL?.gameObject?.SetActive(value: true);
		});
		HOCNMPINABH(0, 0uL);
	}

	public void GAIOIGJDCKD()
	{
		if (PENPPFHAHML.PLIAKPIMEOB.FEFGJIJLBMB.Count > 0 && DOIAAKIFOEE.GAIOIGJDCKD)
		{
			DOIAAKIFOEE.GAIOIGJDCKD = false;
			LPNDGMOMJJE(0);
		}
	}

	private LNLPANGIKFA EECMJPCAPPF(int ADGAEJOCILH)
	{
		JHDIIOJIFKP CS_0024_003C_003E8__locals1 = new JHDIIOJIFKP();
		CS_0024_003C_003E8__locals1.gridId = ADGAEJOCILH;
		if (MPJDPPEGLBK == 0)
		{
			return EMKKLELDHFK.PFFIPLADGEL((LNLPANGIKFA point) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xFD*/;
			});
		}
		return PADIJJLGCGB.PFFIPLADGEL((LNLPANGIKFA point) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xFD*/;
		});
	}

	[CompilerGenerated]
	private void PJHDKCCPLBM(int NKDBMLMIMMC)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Read out of bounds.*/;
	}

	protected void CAMHGPJMLAK()
	{
		for (int i = 0; i < HEKJBCKJJDH.Count; i++)
		{
			if (FDDIOPOIOBJ.get_Item(i) != null)
			{
				FDDIOPOIOBJ.get_Item(i).MIAONEDPMMA(HEKJBCKJJDH.get_Item(i));
			}
		}
	}

	private void JAHMFIBICHF(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (JPAPDACHEFJ.PAPJDGEPNMB == 51 && ACNCIFKAEED != null)
		{
			ACNCIFKAEED.JEENEEHNPJN(JMKDHFOIHCF: true);
		}
		foreach (LNLPANGIKFA item in NCLGCMHLNNA)
		{
			if (item.GLMHFKJLMDP != 0 && item.FPGEFLMBLHH != null)
			{
				item.FPGEFLMBLHH.JIAPGONCIHI(ECACABAAFDJ: true);
			}
		}
	}

	private unsafe void IHGOKHNEDFN(bool IMBDBDFDNLH)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0007: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		*(_003F*)(nint)/*Error near IL_0008: Stack underflow*/ = /*Error near IL_0008: Stack underflow*/;
		/*Error near IL_0008: Unknown opcode: 0xE8*/;
	}

	[IteratorStateMachine(typeof(LMKECELPLEP))]
	private IEnumerator IMNJICCKGHC()
	{
		//yield-return decompiler failed: Could not find currentField
		return new LMKECELPLEP(0)
		{
			_003C_003E4__this = this
		};
	}

	public void GNGMMJFNFOC(NCNLJOAEJGK JCMPGFFGENB, out bool OAONIANMCGN)
	{
		OAONIANMCGN = false;
		if (JCMPGFFGENB == null)
		{
			return;
		}
		FCFOFBFAFKK.AGMFHEIEBCA();
		if (PENPPFHAHML.HNJIBCAJCLP)
		{
			Singleton<BACPBJAAMDE>.Instance.IPKFIHBCGGK();
			return;
		}
		HGOBBLGBMEN();
		PJMCJFAEDFP pJMCJFAEDFP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.KEAOCKHLLPJ();
		if (JCMPGFFGENB != null && pJMCJFAEDFP.NDINPIDCIKK(JCMPGFFGENB) && pJMCJFAEDFP.BJLHJLFKMMM(JCMPGFFGENB))
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(101107u, (int)JCMPGFFGENB.GPNEDNDNELJ, JCMPGFFGENB);
			Singleton<MessageSystemEx>.Instance.SendMessage(101152u, JCMPGFFGENB.GPNEDNDNELJ, JCMPGFFGENB);
			Singleton<MessageSystemEx>.Instance.SendMessage(101216u, JCMPGFFGENB.GPNEDNDNELJ);
			Singleton<BACPBJAAMDE>.Instance.INOMJMFDGCF(JCMPGFFGENB);
		}
		if (Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<OEDHFKOHAFO>(LODPNJFOIBN.RoleInfoCtrl, KOOODOBOGBA.OFPKOLFGBEM.BattleUI) != null)
		{
			Singleton<BACPBJAAMDE>.Instance.GALBCODFEAH();
			Singleton<BACPBJAAMDE>.Instance.IPKFIHBCGGK();
			return;
		}
		HCMEGELGGDA iOJPEFJHEJM = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.OPBKGIGJJMN(JCMPGFFGENB) as HCMEGELGGDA;
		if (FCJNLCAOIJD.TryGetValue((int)JCMPGFFGENB.GPNEDNDNELJ, out var value) && value != null && value.HIOKPOJAHFK && value.IOJPEFJHEJM != null)
		{
			if (MHCLAGIDEDM == JCMPGFFGENB.GPNEDNDNELJ)
			{
				return;
			}
			Singleton<BACPBJAAMDE>.Instance.IPKFIHBCGGK(IBMDHCFIMDO: false);
			if (JCMPGFFGENB != null)
			{
				JBDKOPJBKOI(JCMPGFFGENB);
			}
			FCFOFBFAFKK.EKKANOAKCHD();
			if (PENPPFHAHML.HEEEHILNFCA != 0)
			{
				CGBMGEDJEOK.HOJGFFBKCPA(DIBGEDDONGB.HOIPKAMPPIE);
				JJHIHFOBKEL(value, iOJPEFJHEJM);
				OAONIANMCGN = true;
			}
			else
			{
				CGBMGEDJEOK.HOJGFFBKCPA(DIBGEDDONGB.HOIPKAMPPIE);
				if (value.CPJBHLEOBAH.KBLLNLBLJMG)
				{
					JJHIHFOBKEL(value, iOJPEFJHEJM);
					OAONIANMCGN = true;
				}
				else
				{
					HMMLGNGIBMB(value);
					OAONIANMCGN = true;
				}
				Singleton<MessageSystemEx>.Instance.SendMessage(101198u, null);
				Singleton<MessageSystemEx>.Instance.SendMessage(101199u, value.IOJPEFJHEJM.GPNEDNDNELJ);
			}
			MINOJGHKJKJ = 0;
			MHCLAGIDEDM = JCMPGFFGENB.GPNEDNDNELJ;
			FCFOFBFAFKK.CNACEGNMNHM.FPNPPHIPMGF(JLDANEKNAAH: false);
			Singleton<BACPBJAAMDE>.Instance.GALBCODFEAH();
			LAPJKEEMGFK();
			if (value.IOJPEFJHEJM != null)
			{
				FCFOFBFAFKK.FKCMEHJEFJA(value.IOJPEFJHEJM, (int)JCMPGFFGENB.GPNEDNDNELJ);
				OADCMLLAAHM(value.IOJPEFJHEJM);
			}
			return;
		}
		LNLPANGIKFA lNLPANGIKFA = MKHLOGLFHHO((int)JCMPGFFGENB.GPNEDNDNELJ);
		if (lNLPANGIKFA != null)
		{
			NCNLJOAEJGK nCNLJOAEJGK = pJMCJFAEDFP.EFNOKNLJFLE((uint)lNLPANGIKFA.HBHJPAJAFIH);
			Singleton<BACPBJAAMDE>.Instance.GALBCODFEAH();
			FCFOFBFAFKK.CNACEGNMNHM.PPJGFEAOAKE.position = nCNLJOAEJGK.DNDDFBCEICN;
			FCFOFBFAFKK.CNACEGNMNHM.FPNPPHIPMGF(JLDANEKNAAH: true);
			if (!lNLPANGIKFA.OJHDNPCFBLE)
			{
				if (lNLPANGIKFA.IHCHOJFOAAJ > 0)
				{
					HOCNMPINABH(lNLPANGIKFA.IHCHOJFOAAJ, lNLPANGIKFA.FJLPDJOIEAI, lNLPANGIKFA.MICMLONKFJF, lNLPANGIKFA.IGCNNBMKLBP);
					lNLPANGIKFA.FPGEFLMBLHH.OCJHPGDFPFE(IMBDBDFDNLH: true);
					if (lNLPANGIKFA != null && lNLPANGIKFA.FPGEFLMBLHH != null)
					{
						lNLPANGIKFA.FPGEFLMBLHH.CCHJJHCOIJC();
					}
					OAONIANMCGN = true;
				}
				else
				{
					Singleton<BACPBJAAMDE>.Instance.IPKFIHBCGGK(IBMDHCFIMDO: false);
					JBDKOPJBKOI(JCMPGFFGENB);
					CGBMGEDJEOK.HOJGFFBKCPA(DIBGEDDONGB.HOIPKAMPPIE);
				}
			}
			else if (lNLPANGIKFA.IHCHOJFOAAJ > 0)
			{
				LFAAKNJGIBL(lNLPANGIKFA.IHCHOJFOAAJ, lNLPANGIKFA.FJLPDJOIEAI);
				lNLPANGIKFA.FPGEFLMBLHH.OCJHPGDFPFE(IMBDBDFDNLH: true);
				lNLPANGIKFA.FPGEFLMBLHH?.AMKNLFKIFDO(PEJCAMCAJGM.eEmbattleClickRole);
				if (lNLPANGIKFA != null && lNLPANGIKFA.FPGEFLMBLHH != null)
				{
					lNLPANGIKFA.FPGEFLMBLHH.CCHJJHCOIJC();
				}
				OAONIANMCGN = true;
			}
			else
			{
				Singleton<BACPBJAAMDE>.Instance.IPKFIHBCGGK(IBMDHCFIMDO: false);
				JBDKOPJBKOI(JCMPGFFGENB);
				CGBMGEDJEOK.HOJGFFBKCPA(DIBGEDDONGB.HOIPKAMPPIE);
			}
		}
		else
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(101198u, null);
			MHCLAGIDEDM = 0u;
			Singleton<BACPBJAAMDE>.Instance.IPKFIHBCGGK(IBMDHCFIMDO: false);
			HOCNMPINABH(0, 0uL);
			FCFOFBFAFKK.CNACEGNMNHM.FPNPPHIPMGF(JLDANEKNAAH: true);
			FCFOFBFAFKK.CNACEGNMNHM.PPJGFEAOAKE.position = JCMPGFFGENB.DNDDFBCEICN;
			CGBMGEDJEOK.HOJGFFBKCPA(LKPKEOCIFAI.MIMNIEJBLCO.GBDCDPELMLB);
			PHDIPEHCEDD((int)JCMPGFFGENB.GPNEDNDNELJ);
			LCIMJKKIPFI();
			MINOJGHKJKJ = 0;
		}
	}

	protected void JPNOPOCODEK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(101068u, PAMMLGKOFFF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101096u, HLDHBODCHFK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101108u, CGECMKLPJAO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101127u, HBKDEMBJCKA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101128u, CDOJIPPPGED);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101130u, NEKMOILMFAF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101133u, AAKBCBAPGKI);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101107u, AFBMNIFAKHH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101147u, ILJFFLGIKJH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101132u, EDENMMAHAEC);
		Singleton<MessageSystemEx>.Instance.RemoveListener(603u, FEBIEGJCHMO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101139u, FFFANKEMEAA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101155u, DAEICLCBOLF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101169u, NFHGPPHNOJD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301060u, NJCJMHBCBNM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(300004u, FLGDKFABKJE);
		Singleton<MessageSystemEx>.Instance.RemoveListener(691u, OLHPEPKOHCE);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1u, DCAEEHKGINO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(662u, JAHMFIBICHF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(661u, KFCLKGHOLGN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(704u, PFCHHDNPAGG);
		Singleton<MessageSystemEx>.Instance.RemoveListener(705u, OJFGOFPCIBJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(211005u, GGHPEDIJCHD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(28007u, ONLMLIEMKMG);
		Singleton<MessageSystemEx>.Instance.RemoveListener(718u, AJJDCDILILA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101213u, FFCOPMLBOHB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101214u, NCANIHPFKDN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101217u, NBALDLLLBFD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(41u, NIFOIDENHAG);
	}

	[CompilerGenerated]
	private void GEEPOEPLAPF(object BPHHALPPCME)
	{
		LNCHIOOMOIC?.FPNPPHIPMGF(JMIBAFKJDJF: false);
		AJFFIPEEMKH?.CKDHNCICONL?.gameObject?.SetActive(value: true);
	}

	private void JFDGPGHLCKL()
	{
		PIBOINBLCHF();
		DBLOMONACMA();
		FCFOFBFAFKK.BEBHDFJHILB();
		AJFFIPEEMKH.OKFLJFIDGIM.SetTrigger(UIFadeOutHelper.FadeOut);
		LNCHIOOMOIC.BNMIMODLHDJ();
		AJFFIPEEMKH.PHKCJJAABLA?.CIAEDPEJOJI(UIFadeOutHelper.FadeOut);
		if (AJFFIPEEMKH.AGCEDCGHPNG != null)
		{
			AJFFIPEEMKH.AGCEDCGHPNG.gameObject.SetActive(value: false);
		}
		GJIAFKHJFOK = Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(5, (object MDLJCPCEJCM) =>
		{
			if (AJFFIPEEMKH != null)
			{
				AJFFIPEEMKH.FLJBBMABMHJ.FPNPPHIPMGF(ECACABAAFDJ: false);
			}
		});
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		Singleton<MessageSystemEx>.Instance.SendMessage(101215u, null);
	}

	public void AGGDBANIFFB()
	{
		bool flag = Singleton<GNFEOOODKEA>.Instance.AAKMPIEMAKB && Singleton<GNFEOOODKEA>.Instance.HJJBOHCIDIO();
		AJFFIPEEMKH.DBNMCCKOJKE.KJKHOEOBEPE(flag);
		AJFFIPEEMKH.FFCKBCGFLKJ.KJKHOEOBEPE(flag);
		if (flag)
		{
			HFIHHHABJNI.Clear();
			if (Singleton<GNFEOOODKEA>.Instance.JOIJGKFKFPE == 0)
			{
				HFIHHHABJNI.Append(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(620037L).NHIJNFCHPLL.EFBNCCHMFCE);
				HFIHHHABJNI.Append(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(620062L).NHIJNFCHPLL.EFBNCCHMFCE);
				AJFFIPEEMKH.KJLPKDHNOJM.text = HFIHHHABJNI.ToString();
			}
			else
			{
				JPFDABOIMFF jPFDABOIMFF = Singleton<GNFEOOODKEA>.Instance.KFIMLLJOJML();
				HFIHHHABJNI.Append(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(620037L).NHIJNFCHPLL.EFBNCCHMFCE);
				HFIHHHABJNI.Append(jPFDABOIMFF.NDHMMAOAIGH.NHPNKOLHADO());
				AJFFIPEEMKH.KJLPKDHNOJM.text = HFIHHHABJNI.ToString();
			}
			AJFFIPEEMKH.KGLJKBNANKC.KJKHOEOBEPE(Singleton<GNFEOOODKEA>.Instance.PHNMAENJAJD);
		}
	}

	protected virtual void LFAAKNJGIBL(int GLMHFKJLMDP, ulong FJLPDJOIEAI)
	{
		foreach (HCNKHJLGEFJ value in FCJNLCAOIJD.Values)
		{
			value.OCJHPGDFPFE(IMBDBDFDNLH: false);
		}
		if (GCIIHOAGMHH.MKGFFKFFPMO(GLMHFKJLMDP, FJLPDJOIEAI, out var DCAPJGFNDFA))
		{
			DLEKDEEIJFM = DCAPJGFNDFA;
		}
		else
		{
			DLEKDEEIJFM = null;
		}
		if (DLEKDEEIJFM != null)
		{
			HMKICOONLBC(JMIBAFKJDJF: true, DLEKDEEIJFM);
		}
		else
		{
			HMKICOONLBC(JMIBAFKJDJF: false);
		}
	}

	private void DBGJMNPGJIL()
	{
		AJFFIPEEMKH.AEJKHIPKDNJ.gameObject.SetActive(value: false);
		AJFFIPEEMKH.OBOEPKHJEBJ.gameObject.SetActive(value: true);
	}

	public void EGIPBIGCDEA()
	{
		LFALJOKFAAA.FIMMNIMFFHG(Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.PAPJDGEPNMB);
	}

	public void GKCBDKNFKPI()
	{
		foreach (KeyValuePair<uint, PLHPEFFEPIB> item in EGAEMBIOCOK)
		{
			item.Value.AKPGFBCHOBE();
		}
	}

	private void ELCELMFIAHD()
	{
		RepeatedField<uint> repeatedField = LKMLFKCBOPF.EODFAJBFABI;
		uint jNIMIONKABO = 0u;
		if (IMBAOKAEAEB != null)
		{
			jNIMIONKABO = ((Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB == null || !Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.NBBFFJLIFIC) ? IMBAOKAEAEB.ILCLKEOEEBF : IMBAOKAEAEB.PGDHDKJAHLN);
		}
		if (repeatedField.Count <= 0)
		{
			return;
		}
		uint num = 0u;
		foreach (uint item2 in repeatedField)
		{
			num++;
			GameObject item = LALMJNKKOON(item2, jNIMIONKABO, num);
			AJDEAOJGHBK.Add(item);
		}
		AJFFIPEEMKH.JHENICPLJKJ.gameObject.SetActive(value: true);
	}

	public void CIAHFKCJDGE(PointerEventData DMLAAAJAFLL)
	{
		FCFOFBFAFKK.OFMKJKAFLOP.ILICHNBPGEC(DMLAAAJAFLL.position, 1);
	}

	public void JHLLFAGKPDO(uint ENNCNOEPDDH, bool OJHDNPCFBLE = false)
	{
		FJAAPGPEEHJ = ENNCNOEPDDH;
		LAPJKEEMGFK(ENNCNOEPDDH, OJHDNPCFBLE);
	}

	private void NMBGFPNLNLA()
	{
		HOLNOHDINGP(AOHIFOGPPID);
	}

	public string JEOPICCAGOE(int DFEOLOMNKLF, int KOALGAPPHMK)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error near IL_0002: Not a type handle*/;
		}
		_ = 4;
		/*Error near IL_0018: Unknown opcode: 0xF3*/;
	}

	private void ONFKIOKKDMI(Action LBMGENDDBAI)
	{
		if (GAMLIJFMAOO == null)
		{
			GAMLIJFMAOO = new GKHFEFCCHHP("Assets/ArtsResource/Scene/Aimo/08Aimo_Remoulding_Pattern/08Aimo_Remoulding_Pattern.unity");
			GAMLIJFMAOO.IBCFINMOFJL(LBMGENDDBAI);
		}
		else
		{
			LBMGENDDBAI?.Invoke();
		}
		if (GAMLIJFMAOO.EJDNGDNKGOK())
		{
			GAMLIJFMAOO.MHHAIEKFFEC(NMBFAHLNFFF: true);
		}
	}

	private void GGHPEDIJCHD(DNJBEJGCEKM DKMPBDOFJNA)
	{
		HBBFKBBJBMK(0);
		PDOCNHDPILG.DLPJCGHFIBL(HOMJKCMHFCE.OEFJKLGKDEC(391092));
		LNLPANGIKFA lNLPANGIKFA = MKMIAEBNKFI();
		if (lNLPANGIKFA != null)
		{
			int hBHJPAJAFIH = lNLPANGIKFA.HBHJPAJAFIH;
			FCFOFBFAFKK.AGMFHEIEBCA();
			OBAPLCGPDEO(hBHJPAJAFIH);
			LAPJKEEMGFK();
			OOBMAFNFHCM();
			HCLGHIJEOGA.EJIFEKBPJOB();
			LFPLEHFHLGF();
		}
	}

	private void LHADPGPPECF()
	{
		BNLAPEAJKGB = true;
		AJFFIPEEMKH.OKHGEKLHDCF.interactable = BNLAPEAJKGB;
		AJFFIPEEMKH.AOKFNINBDCG.interactable = BNLAPEAJKGB;
	}

	[CompilerGenerated]
	private void BGMFOMCADNP()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ != /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private int MCHHAEGHBGA()
	{
		int num = 0;
		foreach (LNLPANGIKFA item in NCLGCMHLNNA)
		{
			if (item.IHCHOJFOAAJ <= 0 || item.OJHDNPCFBLE || item.GLMHFKJLMDP <= 0)
			{
				continue;
			}
			if (item.CPEAKGBLDIJ > 0)
			{
				HAGAKAADOFL dataById = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(item.CPEAKGBLDIJ);
				if (dataById != null && dataById.ONLJLGGCBPB && dataById.HIJHJIIMHKA.Count == 0)
				{
					continue;
				}
			}
			PCODPEIDJAH dataById2 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(item.GLMHFKJLMDP, ignoreEmpty: true);
			if (dataById2 != null && dataById2.EIDNHMGBMJI == 1)
			{
				num++;
			}
		}
		return num;
	}

	private void PFCHHDNPAGG(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xCF*/;
	}

	protected void NFHGPPHNOJD(DNJBEJGCEKM IHIJNGMLPPK)
	{
		List<int> list = IHIJNGMLPPK.PGLIFEADPLM as List<int>;
		BFPLGMNJOLL.Clear();
		LKHIDKIFKMH.Clear();
		for (int i = 0; i < list.Count; i++)
		{
			BFPLGMNJOLL.Add((uint)list.get_Item(i));
			LKHIDKIFKMH.Add((uint)list.get_Item(i));
		}
		IIFDHNMOEKH.Clear();
		int num = (int)IHIJNGMLPPK.NGKDJOAJPGD;
		NLMFHHGAOLJ = (uint)(num + 1);
		LHADPGPPECF();
		EDPMGNNJPON();
		Singleton<GNFEOOODKEA>.Instance.HDMHBCMFFHN = true;
	}

	public Vector3 OPBHIDAAMGG()
	{
		return BFMMHFEACBG;
	}

	private void GOBEKHEPMPC()
	{
		AJFFIPEEMKH.OKFLJFIDGIM.SetTrigger("FriendRefresh");
	}

	public void OBAOKNOBBHO()
	{
		KGADIKBCIMD = null;
		DLEKDEEIJFM = null;
		PHDIPEHCEDD(MINOJGHKJKJ);
	}

	protected override void HEIOIBOCHLK()
	{
		JIMBEGHOAAG = true;
		if (BCKEDHDEJEE)
		{
			ILHILLEGCJP();
		}
		base.HEIOIBOCHLK();
	}

	private void EHPJICPBDIK()
	{
		ELJAAJIPCKH.JLGMBFIGKKA(KGADIKBCIMD.IHCHOJFOAAJ, KGADIKBCIMD.DFEOLOMNKLF, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
	}

	private void PIFLIAOCBAH()
	{
		if (PENPPFHAHML.HNJIBCAJCLP)
		{
			return;
		}
		foreach (LNLPANGIKFA item in NCLGCMHLNNA)
		{
			if (item.IHCHOJFOAAJ != 0)
			{
				item.IHCHOJFOAAJ = 0;
				item.FJLPDJOIEAI = 0uL;
				item.GEHDGIPELJC = 0u;
				if (item != null && item.FPGEFLMBLHH != null)
				{
					BANAOAKBHNH(item.FPGEFLMBLHH);
				}
				item.FPGEFLMBLHH = null;
			}
		}
		MINOJGHKJKJ = 0;
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.4f, (object BPHHALPPCME) =>
		{
			DGAFFKNNKAC.NHDMAFCHFIK(0, 0uL);
			IKEIIOLONAE(JMIBAFKJDJF: false, null);
			FCFOFBFAFKK.BEBHDFJHILB();
			OOBMAFNFHCM();
		});
	}

	public static void GICOILDBHMJ(HNOIJIAPLAD PLIAKPIMEOB)
	{
		if (!NNGNGAOJGCB)
		{
			NNGNGAOJGCB = true;
			if (PLIAKPIMEOB.AINGHICAGKC == 0)
			{
				CGBMGEDJEOK.PEFGABHKBJH(PLIAKPIMEOB.LOCIMMIMIMO);
			}
			CGBMGEDJEOK.MMNDAHJOHCB(PLIAKPIMEOB.KHFCPGFGDCA);
		}
	}

	private void BCDFHKEECEJ(uint PAPNJOHELJJ)
	{
		NJPFILPPAIE CS_0024_003C_003E8__locals10 = new NJPFILPPAIE();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		CS_0024_003C_003E8__locals10.stageData = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(PAPNJOHELJJ);
		GDDHNPCILLL();
		FCFOFBFAFKK.LGNPCGDBNPD();
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.15f, (object o) =>
		{
			if (CS_0024_003C_003E8__locals10._003C_003E4__this.AJFFIPEEMKH.LFGBCHKLDHE != null && CS_0024_003C_003E8__locals10._003C_003E4__this.AJFFIPEEMKH.LFGBCHKLDHE.gameObject != null)
			{
				CS_0024_003C_003E8__locals10._003C_003E4__this.LNCHIOOMOIC.FPNPPHIPMGF(JMIBAFKJDJF: false);
			}
			CS_0024_003C_003E8__locals10._003C_003E4__this.PENPPFHAHML.JFENADMJAHN.FMINIDIOMMM(CS_0024_003C_003E8__locals10.stageData, CS_0024_003C_003E8__locals10.stageData.OPHCNFHPCBI.OMCIMOPLPBL, CS_0024_003C_003E8__locals10.stageData.OPHCNFHPCBI.FHAKNGFCEGG, CS_0024_003C_003E8__locals10._003C_003E4__this.LAGDAEOMCEN);
		});
	}

	private void DCAEEHKGINO(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (!(IHIJNGMLPPK.PGLIFEADPLM is FEAOJHGABFL))
		{
			return;
		}
		object obj = IHIJNGMLPPK.PGLIFEADPLM;
		if (obj == null)
		{
			return;
		}
		if (!(obj is JLHMKBPLDGB jLHMKBPLDGB))
		{
			if (!(obj is IMIPKEGHHMP iMIPKEGHHMP))
			{
				if (obj is MJDGGFCLNLM mJDGGFCLNLM)
				{
					MJDGGFCLNLM mJDGGFCLNLM2 = mJDGGFCLNLM;
					DHPBMHLIOLA?.AILKHFGFDIM(mJDGGFCLNLM2);
					JFNDCHGDBDM(mJDGGFCLNLM2);
				}
			}
			else
			{
				IMIPKEGHHMP fEDDJPKOJIM = iMIPKEGHHMP;
				DHPBMHLIOLA?.AILKHFGFDIM(fEDDJPKOJIM);
			}
		}
		else
		{
			JLHMKBPLDGB kOGLKMKNMPB = jLHMKBPLDGB;
			PJGKCCCGJAH(kOGLKMKNMPB);
		}
	}

	private void NEKMOILMFAF(DNJBEJGCEKM IHIJNGMLPPK)
	{
		EFPAFAJKLJK(MBNPKCHBODC: true);
	}

	private bool KGMLDILJDOP()
	{
		bool flag = Singleton<MEGKMIJCAOP>.Instance.FFEOLGCCCBI(PIMBOIHDNAI.BattleListAuto, PENPPFHAHML.PLIAKPIMEOB);
		return PENPPFHAHML.PEFMJPKCAOO & flag;
	}

	private void MAPCDLECFFL()
	{
		_ = 7;
		/*Error near IL_0001: Invalid branch target*/;
	}

	private void JFNDCHGDBDM(MJDGGFCLNLM KGOAIELLKCJ)
	{
		if (FCJNLCAOIJD.Count > 0 && !FCJNLCAOIJD.ContainsKey((int)KGOAIELLKCJ.BMIIGAFHLBN))
		{
			HCNKHJLGEFJ hCNKHJLGEFJ = new HCNKHJLGEFJ(PCBOCHMCEMI, AJFFIPEEMKH.AONMBFEKIDO, new HCNKHJLGEFJ.BGKLNCJJJPA
			{
				ADGAEJOCILH = KGOAIELLKCJ.BMIIGAFHLBN,
				DHGMFPJDFNG = KGOAIELLKCJ.NLNIOFKGBOH.y,
				BGNGHDPGLFL = KGOAIELLKCJ.BGNGHDPGLFL,
				PMPAMOCPNCK = (int)KGOAIELLKCJ.AENAHKGIEBP,
				DMLAAAJAFLL = KGOAIELLKCJ.MDOEPDEILIN,
				HIOKPOJAHFK = KGOAIELLKCJ.ABNKINHJJGO
			});
			hCNKHJLGEFJ.IOJPEFJHEJM = KGOAIELLKCJ;
			JNPFOBLDLGF.Add(hCNKHJLGEFJ);
			FCJNLCAOIJD.Add((int)KGOAIELLKCJ.BMIIGAFHLBN, hCNKHJLGEFJ);
		}
	}

	protected void GIJECGJBAPJ()
	{
		GMJHNCMOJAC(FDDIOPOIOBJ, HEKJBCKJJDH);
	}

	private void EJLPDMFLLHF()
	{
		BAIDMOMKNHK bAIDMOMKNHK = PENPPFHAHML.OELLAEHCEJC();
		if (bAIDMOMKNHK != null && bAIDMOMKNHK.ANGKMHICAMF().Count > 1)
		{
			AJFFIPEEMKH.JHENICPLJKJ.gameObject.SetActive(value: true);
			MGBDKBNJDNI(HOMJKCMHFCE.OEFJKLGKDEC(120089));
			MGBDKBNJDNI(HOMJKCMHFCE.OEFJKLGKDEC(120090));
		}
	}

	private void ONLMLIEMKMG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		DNNCGBAAKHH iDHNLKIIHLM = (DNNCGBAAKHH)DKMPBDOFJNA.PGLIFEADPLM;
		IHNMOEOLPGL.NBALAEIFIEO().IFIDKJIOOKF(iDHNLKIIHLM);
	}

	private void NIFOIDENHAG(DNJBEJGCEKM IHIJNGMLPPK)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(732u);
	}

	protected void MPAMNBNAODP()
	{
		foreach (LNLPANGIKFA item in NCLGCMHLNNA)
		{
			if (item.IHCHOJFOAAJ <= 0)
			{
				PENPPFHAHML.JFENADMJAHN.EMONLOFACGH((uint)item.HBHJPAJAFIH);
			}
		}
	}

	private void OBAPLCGPDEO(int ADGAEJOCILH, bool KOIOGLNOFPH = false)
	{
		LNLPANGIKFA lNLPANGIKFA = MKHLOGLFHHO(ADGAEJOCILH);
		if (lNLPANGIKFA != null)
		{
			if (lNLPANGIKFA.JLKKIELGBJL && !KOIOGLNOFPH)
			{
				MFDHMLBHGEE();
				return;
			}
			lNLPANGIKFA.IHCHOJFOAAJ = 0;
			lNLPANGIKFA.FJLPDJOIEAI = 0uL;
			lNLPANGIKFA.IGCNNBMKLBP = default;
			lNLPANGIKFA.CPEAKGBLDIJ = 0;
			lNLPANGIKFA.MICMLONKFJF = 0u;
			lNLPANGIKFA.EHOCPACNPBN = -1;
			BANAOAKBHNH(lNLPANGIKFA.FPGEFLMBLHH);
			lNLPANGIKFA.FPGEFLMBLHH = null;
			FJHDOAJHAKI((uint)lNLPANGIKFA.GLMHFKJLMDP);
			lNLPANGIKFA.HJAMBANEMFE = 0u;
			lNLPANGIKFA.GLMHFKJLMDP = 0;
		}
	}

	public virtual bool KHJEHOJMGDL(int GLMHFKJLMDP, ulong FJLPDJOIEAI)
	{
		LNLPANGIKFA lNLPANGIKFA = MKHLOGLFHHO(MINOJGHKJKJ);
		if (lNLPANGIKFA == null)
		{
			return false;
		}
		if (lNLPANGIKFA.IHCHOJFOAAJ == GLMHFKJLMDP)
		{
			return lNLPANGIKFA.FJLPDJOIEAI == FJLPDJOIEAI;
		}
		return false;
	}

	private void HGCGEMPDGGP(uint IHCHOJFOAAJ)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(110015u, false);
		if (Singleton<GNFEOOODKEA>.Instance.JOIJGKFKFPE == IHCHOJFOAAJ)
		{
			return;
		}
		AJFFIPEEMKH.LDIBBJKFJBP.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
		MDPLDGEEJGJ.ODGIHIMLGOH(IHCHOJFOAAJ);
		Singleton<GNFEOOODKEA>.Instance.DCKAONOJICC((int)IHCHOJFOAAJ);
		foreach (LNLPANGIKFA item in NCLGCMHLNNA)
		{
			if ((!item.JLKKIELGBJL && item.IHCHOJFOAAJ > 0) || (item.JLKKIELGBJL && item.OMAHEHLMOMD && item.CPEAKGBLDIJ <= 0))
			{
				HOLNOHDINGP((uint)item.IHCHOJFOAAJ);
				OBAPLCGPDEO(item.HBHJPAJAFIH, KOIOGLNOFPH: true);
			}
		}
		DGAFFKNNKAC.OEOKNODLJDM();
		DGAFFKNNKAC.FJPPEJEFJEG();
		foreach (LNLPANGIKFA item2 in NCLGCMHLNNA)
		{
			if (item2.JLKKIELGBJL && item2.IHCHOJFOAAJ == 0 && item2.OMAHEHLMOMD)
			{
				LLNGOHPKOHI(DGHGNGIONNK.OnlyPreset, item2, item2.HBNMKCEBIFG.Key, 0uL);
				(item2.FPGEFLMBLHH = CLJLOGMOKPO()).MPCNKJNKGOL(item2.IHCHOJFOAAJ, item2.GLMHFKJLMDP, item2.GEHDGIPELJC, item2.EGPCDADEGAM, item2.HBHJPAJAFIH, item2.LLKOLAIIBDB, item2.FJLPDJOIEAI, 0f, 0, item2.DFBDAFHJJGF, KMMHIGNEPFM: true, item2.MICMLONKFJF, 0u, item2.IGCNNBMKLBP);
				NCNLJOAEJGK nCNLJOAEJGK = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE((uint)item2.HBHJPAJAFIH);
				if (nCNLJOAEJGK != null)
				{
					FCFOFBFAFKK?.CMKNCJEDPFM(nCNLJOAEJGK.DNDDFBCEICN);
				}
			}
		}
		List<GCGBHHKAGEM> list = new List<GCGBHHKAGEM>();
		if (DGAFFKNNKAC.PDHNMHBANCP != null)
		{
			using List<GCGBHHKAGEM>.Enumerator enumerator2 = DGAFFKNNKAC.PDHNMHBANCP.GetEnumerator();
			while (enumerator2.MoveNext())
			{
				IBPJAEMDMLG CS_0024_003C_003E8__locals26 = new IBPJAEMDMLG();
				CS_0024_003C_003E8__locals26.gun = enumerator2.Current;
				if (NCLGCMHLNNA.PFFIPLADGEL((LNLPANGIKFA point) => point.GLMHFKJLMDP == CS_0024_003C_003E8__locals26.gun.DJMLEGOINFB) == null && (!(Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is FKMDMJMFIOE) || CS_0024_003C_003E8__locals26.gun.COMJEEKEAMM != 0))
				{
					list.Add(CS_0024_003C_003E8__locals26.gun);
				}
			}
		}
		int num = 0;
		using (List<LNLPANGIKFA>.Enumerator enumerator = NCLGCMHLNNA.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				NKJFLEHLJIB CS_0024_003C_003E8__locals27 = new NKJFLEHLJIB();
				CS_0024_003C_003E8__locals27.birthGridPoint = enumerator.Current;
				if (num >= list.Count || CS_0024_003C_003E8__locals27.birthGridPoint.JLKKIELGBJL || CS_0024_003C_003E8__locals27.birthGridPoint.OJHDNPCFBLE || NLCBPKHBLHF() >= DEBHCMFFEKL)
				{
					continue;
				}
				if (Singleton<GNFEOOODKEA>.Instance.MJDDAKONNKO == IHCHOJFOAAJ)
				{
					LNLPANGIKFA lNLPANGIKFA = BBMMHHGAKML.PFFIPLADGEL((LNLPANGIKFA point) => point.HBHJPAJAFIH == CS_0024_003C_003E8__locals27.birthGridPoint.HBHJPAJAFIH);
					if (lNLPANGIKFA == null)
					{
						continue;
					}
					CS_0024_003C_003E8__locals27.birthGridPoint.MIAONEDPMMA(lNLPANGIKFA);
				}
				else
				{
					GCGBHHKAGEM oEPKOMCCPEO = list.get_Item(num);
					CS_0024_003C_003E8__locals27.birthGridPoint.DKABHFFHLPL(oEPKOMCCPEO);
					num++;
				}
				if (CS_0024_003C_003E8__locals27.birthGridPoint.FPGEFLMBLHH == null)
				{
					CS_0024_003C_003E8__locals27.birthGridPoint.FPGEFLMBLHH = CLJLOGMOKPO();
				}
				CS_0024_003C_003E8__locals27.birthGridPoint.FPGEFLMBLHH.MPCNKJNKGOL(CS_0024_003C_003E8__locals27.birthGridPoint.IHCHOJFOAAJ, CS_0024_003C_003E8__locals27.birthGridPoint.GLMHFKJLMDP, CS_0024_003C_003E8__locals27.birthGridPoint.GEHDGIPELJC, CS_0024_003C_003E8__locals27.birthGridPoint.EGPCDADEGAM, CS_0024_003C_003E8__locals27.birthGridPoint.HBHJPAJAFIH, CS_0024_003C_003E8__locals27.birthGridPoint.LLKOLAIIBDB, CS_0024_003C_003E8__locals27.birthGridPoint.FJLPDJOIEAI, 0f, CS_0024_003C_003E8__locals27.birthGridPoint.CPEAKGBLDIJ, CS_0024_003C_003E8__locals27.birthGridPoint.DFBDAFHJJGF, KMMHIGNEPFM: true, CS_0024_003C_003E8__locals27.birthGridPoint.MICMLONKFJF, CS_0024_003C_003E8__locals27.birthGridPoint.HJAMBANEMFE, CS_0024_003C_003E8__locals27.birthGridPoint.IGCNNBMKLBP);
				NCNLJOAEJGK nCNLJOAEJGK2 = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE((uint)CS_0024_003C_003E8__locals27.birthGridPoint.HBHJPAJAFIH);
				if (nCNLJOAEJGK2 != null)
				{
					FCFOFBFAFKK?.CMKNCJEDPFM(nCNLJOAEJGK2.DNDDFBCEICN);
				}
			}
		}
		foreach (KeyValuePair<uint, PLHPEFFEPIB> item3 in EGAEMBIOCOK)
		{
			item3.Value.FPNPPHIPMGF(JLDANEKNAAH: false);
		}
		IOPDGFFJGAK();
		IDPLBNHBINH();
		HMLKCGLLNCM();
		IKEIIOLONAE(JMIBAFKJDJF: false, null);
		LFPLEHFHLGF();
		AGGDBANIFFB();
		FCFOFBFAFKK?.IIPHIGKJJCE();
		FCFOFBFAFKK?.IFDOLALENLD();
		MINOJGHKJKJ = 0;
		FJAAPGPEEHJ = 0u;
		Singleton<GNFEOOODKEA>.Instance.FANFFLFCFKB();
		EPPKOONGBKM?.HJKKGKCCJOE(Singleton<GNFEOOODKEA>.Instance.PLMNOHIAGJH);
		PPKLJGLDOHA.ELMINAIGGCA();
		LAPJKEEMGFK();
		JPOFCNOBAPE();
		ILHILLEGCJP();
	}

	private void KFCLKGHOLGN(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (JPAPDACHEFJ.PAPJDGEPNMB == 51 && ACNCIFKAEED != null)
		{
			ACNCIFKAEED.JEENEEHNPJN(JMKDHFOIHCF: false);
		}
		foreach (LNLPANGIKFA item in NCLGCMHLNNA)
		{
			if (item.GLMHFKJLMDP != 0 && item.FPGEFLMBLHH != null)
			{
				item.FPGEFLMBLHH.JIAPGONCIHI(ECACABAAFDJ: false);
			}
		}
	}

	private void BBHDMNPLFMA()
	{
		Button button = AJFFIPEEMKH.EFDJHBOMALO.GMBACJEEACH<Button>("mBtn_Sort");
		BDINMGKOCFC = AJFFIPEEMKH.EFDJHBOMALO.GMBACJEEACH<Text>("mText_SortName");
		BDINMGKOCFC.text = HOMJKCMHFCE.OEFJKLGKDEC(82004);
		button.onClick.RemoveAllListeners();
		button.onClick.AddListener(() =>
		{
			LBAPPJGECKH(JMIBAFKJDJF: true);
		});
		AJFFIPEEMKH.EFDJHBOMALO.GMBACJEEACH<Button>("mBtn_Ascend").gameObject.SetActive(value: true);
		OJOCEPEKBLO = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("UICommonFramework/ComScreenDropdownListItemV2.prefab", MOAEJIFDJCF: false);
		OJOCEPEKBLO.GetComponent<CommonAudioComponent>().IsPreload = true;
		RectTransform component = UnityEngine.Object.Instantiate(OJOCEPEKBLO).GetComponent<RectTransform>();
		GAPAIJBGOLH = component.transform;
		component.SetParent(AJFFIPEEMKH.NGHFEJFPHEP, worldPositionStays: false);
		FCFMIALNAJC = MHCKECCEIAH.KHEEFADOJEE(AJFFIPEEMKH.DDKJEHBNIIB.GetComponent<RectTransform>(), component, () =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (122u != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0007: Read out of bounds.*/;
		});
		Transform parent = component.GetComponent<LuaBindingNew>().GMBACJEEACH<Transform>("mTrans_Content");
		LMIEHIJAOEM.Clear();
		FEIGDFLELOL = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("UICommonFramework/ChrEquipSuitDropdownItemV2.prefab", MOAEJIFDJCF: false);
		int num = 3;
		if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is FKMDMJMFIOE)
		{
			num = 4;
		}
		for (int num2 = 0; num2 < num; num2++)
		{
			FHJODBDOLPD CS_0024_003C_003E8__locals19 = new FHJODBDOLPD();
			CS_0024_003C_003E8__locals19._003C_003E4__this = this;
			CS_0024_003C_003E8__locals19.chrEquipSuitDropdownItem = UnityEngine.Object.Instantiate(FEIGDFLELOL, parent, worldPositionStays: false);
			int num3 = 0;
			int num4 = JEOPCBAFDCF(num2, HJFDHILGBKO: true);
			num3 = 82001 + num4;
			if (num4 == 2)
			{
				num3 = 82004;
			}
			if (num4 == 3)
			{
				num3 = 597063;
			}
			CS_0024_003C_003E8__locals19.chrEquipSuitDropdownItem.GetComponent<LuaBindingNew>().GMBACJEEACH<Text>("mText_SuitName").text = HOMJKCMHFCE.OEFJKLGKDEC(num3);
			CS_0024_003C_003E8__locals19.index = num4;
			BJELBPNBMGF.HFDJAMHIMAA<Button>(CS_0024_003C_003E8__locals19.chrEquipSuitDropdownItem.transform).onClick.AddListener(() =>
			{
				CS_0024_003C_003E8__locals19._003C_003E4__this.BBEGHJDADEJ(CS_0024_003C_003E8__locals19.index, CS_0024_003C_003E8__locals19.chrEquipSuitDropdownItem.transform);
			});
			LMIEHIJAOEM.Add(CS_0024_003C_003E8__locals19.chrEquipSuitDropdownItem);
		}
		if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is FKMDMJMFIOE)
		{
			int num5 = PlayerPrefs.GetInt(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "_EmbattleGunSortType", -1);
			int jFDBEBMJNEE = ((num5 >= 0) ? num5 : 3);
			BBEGHJDADEJ(jFDBEBMJNEE);
		}
		RectTransform component2 = UnityEngine.Object.Instantiate(OJOCEPEKBLO).GetComponent<RectTransform>();
		JFLFGHLKDAO = component2.transform;
		component2.SetParent(AJFFIPEEMKH.NGHFEJFPHEP, worldPositionStays: false);
		MHCKECCEIAH.KHEEFADOJEE(AJFFIPEEMKH.DDKJEHBNIIB.GetComponent<RectTransform>(), component2, () =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (122u != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0007: Read out of bounds.*/;
		});
		Transform parent2 = component2.GetComponent<LuaBindingNew>().GMBACJEEACH<Transform>("mTrans_Content");
		MJHPECKHFAB.Clear();
		for (int num6 = 0; num6 < 3; num6++)
		{
			PPPDNFFGEKK CS_0024_003C_003E8__locals22 = new PPPDNFFGEKK();
			CS_0024_003C_003E8__locals22._003C_003E4__this = this;
			CS_0024_003C_003E8__locals22.chrEquipSuitDropdownItem = UnityEngine.Object.Instantiate(FEIGDFLELOL, parent2, worldPositionStays: false);
			int num7 = JEOPCBAFDCF(num6, HJFDHILGBKO: true);
			int num8 = 0;
			num8 = 82002 + num7;
			CS_0024_003C_003E8__locals22.chrEquipSuitDropdownItem.GetComponent<LuaBindingNew>().GMBACJEEACH<Text>("mText_SuitName").text = HOMJKCMHFCE.OEFJKLGKDEC(num8);
			CS_0024_003C_003E8__locals22.index = num7;
			BJELBPNBMGF.HFDJAMHIMAA<Button>(CS_0024_003C_003E8__locals22.chrEquipSuitDropdownItem.transform).onClick.AddListener(() =>
			{
				CS_0024_003C_003E8__locals22._003C_003E4__this.KADJGPELNFE(CS_0024_003C_003E8__locals22.index, CS_0024_003C_003E8__locals22.chrEquipSuitDropdownItem.transform);
			});
			MJHPECKHFAB.Add(CS_0024_003C_003E8__locals22.chrEquipSuitDropdownItem);
		}
		JFLFGHLKDAO.gameObject.SetActive(value: false);
		RectTransform component3 = UnityEngine.Object.Instantiate(OJOCEPEKBLO).GetComponent<RectTransform>();
		LDJCPEKIJFB = component3.transform;
		LDJCPEKIJFB.SetParent(AJFFIPEEMKH.NGHFEJFPHEP, worldPositionStays: false);
		MHCKECCEIAH.KHEEFADOJEE(AJFFIPEEMKH.DDKJEHBNIIB.GetComponent<RectTransform>(), component3, () =>
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (122u != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0007: Read out of bounds.*/;
		});
		Transform parent3 = component3.GetComponent<LuaBindingNew>().GMBACJEEACH<Transform>("mTrans_Content");
		KOCBACDOBDD.Clear();
		for (int num9 = 0; num9 < 3; num9++)
		{
			FFCAFAFJPAF CS_0024_003C_003E8__locals24 = new FFCAFAFJPAF();
			CS_0024_003C_003E8__locals24._003C_003E4__this = this;
			GameObject gameObject = UnityEngine.Object.Instantiate(FEIGDFLELOL, parent3, worldPositionStays: false);
			int num10 = JEOPCBAFDCF(num9, HJFDHILGBKO: true);
			int num11 = 0;
			num11 = ((num10 < 2) ? (82001 + num10) : (82001 + num10 + 1));
			gameObject.GetComponent<LuaBindingNew>().GMBACJEEACH<Text>("mText_SuitName").text = HOMJKCMHFCE.OEFJKLGKDEC(num11);
			CS_0024_003C_003E8__locals24.index = num10;
			BJELBPNBMGF.HFDJAMHIMAA<Button>(gameObject.transform).onClick.AddListener(() =>
			{
				CS_0024_003C_003E8__locals24._003C_003E4__this.PNEKPJCKMJH(CS_0024_003C_003E8__locals24.index);
			});
			KOCBACDOBDD.Add(gameObject);
		}
		LDJCPEKIJFB.gameObject.SetActive(value: false);
		Button obj = AJFFIPEEMKH.EFDJHBOMALO.JOKJKBCBJAG("mBtn_Ascend") as Button;
		obj.onClick.RemoveAllListeners();
		obj.onClick.AddListener(() =>
		{
			if (FCOAIIHFEFJ == DMMKAGLKBOI.Gun)
			{
				DGAFFKNNKAC.OFLGPAKGKCC = !DGAFFKNNKAC.OFLGPAKGKCC;
				DGAFFKNNKAC.OOBMAFNFHCM();
			}
			else if (FCOAIIHFEFJ == DMMKAGLKBOI.Robot)
			{
				GCIIHOAGMHH.OFLGPAKGKCC = !GCIIHOAGMHH.OFLGPAKGKCC;
				GCIIHOAGMHH.OOBMAFNFHCM();
			}
			else if (FCOAIIHFEFJ == DMMKAGLKBOI.Assist)
			{
				HCLGHIJEOGA.OFLGPAKGKCC = !HCLGHIJEOGA.OFLGPAKGKCC;
				HCLGHIJEOGA.OOBMAFNFHCM();
			}
		});
		LBAPPJGECKH(JMIBAFKJDJF: false);
		AJFFIPEEMKH.OEHJLLOGEEN.onClick.RemoveAllListeners();
		AJFFIPEEMKH.OEHJLLOGEEN.onClick.AddListener(() =>
		{
			AJFFIPEEMKH.HDPPNBLHHMN.gameObject.SetActive(value: false);
			AEAKHGIFPJJ?.EKGIFIOJFDL();
			if (!PENPPFHAHML.LHOCMAKAKIC)
			{
				AJFFIPEEMKH.OELKHJOHFHK.gameObject.SetActive(value: true);
			}
			JNIFOMPDPED.OCGBNEPLMLC(FCOAIIHFEFJ);
			DCMHPJIHOIE = 0;
			if (PENPPFHAHML.LHOCMAKAKIC && FCOAIIHFEFJ == DMMKAGLKBOI.Robot)
			{
				GCIIHOAGMHH.OOBMAFNFHCM();
			}
			else if (FCOAIIHFEFJ == DMMKAGLKBOI.Assist)
			{
				HCLGHIJEOGA.OOBMAFNFHCM();
			}
			else
			{
				DGAFFKNNKAC.OOBMAFNFHCM();
			}
			MBJFPHMDDMG();
		});
	}

	protected ACABMPJGECD CLJLOGMOKPO()
	{
		ACABMPJGECD aCABMPJGECD;
		if (EFAOOAJHONF.Count > 0)
		{
			aCABMPJGECD = EFAOOAJHONF.Dequeue();
			aCABMPJGECD.FCHGPGONDMM(IMBDBDFDNLH: true);
		}
		else
		{
			aCABMPJGECD = new ACABMPJGECD(JMHEEDOFAEM, MFAEDABLJDB.AONMBFEKIDO, MNFFBNLMJNO: false);
		}
		return aCABMPJGECD;
	}

	protected int KCIKPNFPLGJ()
	{
		return FDDIOPOIOBJ.GCPLFBNLMMB((LNLPANGIKFA point) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Not a type handle*/;
		});
	}

	public LNLPANGIKFA MKMIAEBNKFI()
	{
		return NCLGCMHLNNA.PFFIPLADGEL((LNLPANGIKFA point) => point.IHCHOJFOAAJ > 0 && point.AJGPHHBGGBK && !point.OJHDNPCFBLE);
	}

	public void CPJKGFDEOJI()
	{
		foreach (LNLPANGIKFA item in NCLGCMHLNNA)
		{
			if (item.IHCHOJFOAAJ > 0)
			{
				if (!DGAFFKNNKAC.MKGFFKFFPMO(item.IHCHOJFOAAJ, item.FJLPDJOIEAI, out var DCAPJGFNDFA))
				{
					HCLGHIJEOGA.MKGFFKFFPMO(item.IHCHOJFOAAJ, item.FJLPDJOIEAI, item.MICMLONKFJF, item.IGCNNBMKLBP, out DCAPJGFNDFA);
				}
				if (DCAPJGFNDFA != null)
				{
					item.EHOCPACNPBN = DCAPJGFNDFA.COMJEEKEAMM;
				}
				else
				{
					UnityEngine.Debug.LogError("刷新能量找不到人形" + item.IHCHOJFOAAJ);
				}
			}
		}
		if (DEMMANMPFEL != null)
		{
			DEMMANMPFEL.OOBMAFNFHCM();
		}
	}

	protected virtual void HMMLGNGIBMB(HCNKHJLGEFJ DMLAAAJAFLL)
	{
		foreach (HCNKHJLGEFJ value in FCJNLCAOIJD.Values)
		{
			value.OCJHPGDFPFE(IMBDBDFDNLH: false);
		}
		if (DMLAAAJAFLL != null)
		{
			HNJOMOOJMFK = DMLAAAJAFLL;
			HNJOMOOJMFK.OCJHPGDFPFE(IMBDBDFDNLH: true);
			FDJPKAOEJCF(JMIBAFKJDJF: true, DMLAAAJAFLL);
		}
		else
		{
			HNJOMOOJMFK = null;
			FDJPKAOEJCF(JMIBAFKJDJF: false, null);
		}
	}

	private int HGDKNBLIDBL(int JLGDOELDNDP)
	{
		if (NLMFHHGAOLJ != 0 && JLGDOELDNDP >= NLMFHHGAOLJ - 1)
		{
			return JLGDOELDNDP + 1;
		}
		return JLGDOELDNDP;
	}

	[CompilerGenerated]
	private void JJMPBGDDKEG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (122u != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}

	[CompilerGenerated]
	private void FCCFLPNCMIE()
	{
		AJFFIPEEMKH.DGKEKEHNHIO.KJKHOEOBEPE(!AJFFIPEEMKH.DGKEKEHNHIO.gameObject.activeSelf);
	}

	private void NDNFJBANOGF()
	{
		if (NCLIFGJMABN.HMPIAHGAOHN())
		{
			LBPMHODEKFN = new KMPMBPGNKBN();
			LBPMHODEKFN.JHPBPHNNDNB();
			LBFFHOGOJFC = global::KNKMJFCBJNF<KCNALCBOMGF>.CPHAJOBJLKL("EmbattlePS5", this, null, new DGPODAHBEMC(), new PONMMFFCAKB(), new DFNGPPHLCDG(), new FGCDINPKIOL(), new BCLBBILHMKH(), new HILNLPHBDPF(), new MNNHGJFBPOK(), new OKDFLGPPPPG());
			LBFFHOGOJFC.Start<DGPODAHBEMC>();
		}
	}

	private void KJICJKKPGFA()
	{
		EOICOPLMKAL eOICOPLMKAL = Singleton<PDAFHONNGIH>.Instance.GGMBJMLIHEO(KGADIKBCIMD.FJLPDJOIEAI, KGADIKBCIMD.IHCHOJFOAAJ, KGADIKBCIMD.BOFNDDFNGMD);
		if (eOICOPLMKAL != null)
		{
			int dFEOLOMNKLF = eOICOPLMKAL.PPABBJACPFG("max_hp");
			bool flag = false;
			if (JPAPDACHEFJ.NLCEOGLCJCH == 24)
			{
				Singleton<KILGDGPEMBF>.Instance.OAHFAAMNMIG();
			}
			if ((JPAPDACHEFJ.NLCEOGLCJCH == 25) | flag)
			{
				dFEOLOMNKLF = KGADIKBCIMD.DFEOLOMNKLF;
			}
			ELJAAJIPCKH.MPCNKJNKGOL(eOICOPLMKAL, eOICOPLMKAL.JJDBINEHHEK, dFEOLOMNKLF, KGADIKBCIMD.FJLPDJOIEAI, KGADIKBCIMD.FJLPDJOIEAI != 0);
		}
	}

	private void AGOBNHMKEHJ(int JJHIEGJDPCP, GFButton IEILGMKCPBD)
	{
		foreach (KeyValuePair<int, LuaBindingNew> item in AJFFIPEEMKH.IEAOHAFPBIF)
		{
			item.Value.gameObject.GetComponent<GFButton>().interactable = true;
		}
		IEILGMKCPBD.interactable = false;
		DCMHPJIHOIE = JJHIEGJDPCP;
		LNLPANGIKFA lNLPANGIKFA = MKHLOGLFHHO(MINOJGHKJKJ);
		if (FCOAIIHFEFJ == DMMKAGLKBOI.Gun)
		{
			DGAFFKNNKAC.OOBMAFNFHCM(NGGAGLCLPCC: true);
			if (MINOJGHKJKJ > 0 && (lNLPANGIKFA == null || lNLPANGIKFA.IHCHOJFOAAJ == 0))
			{
				DGAFFKNNKAC.EJIFEKBPJOB();
			}
		}
		else if (FCOAIIHFEFJ == DMMKAGLKBOI.Assist)
		{
			HCLGHIJEOGA.OOBMAFNFHCM(NGGAGLCLPCC: true);
			if (MINOJGHKJKJ > 0 && (lNLPANGIKFA == null || lNLPANGIKFA.IHCHOJFOAAJ == 0))
			{
				HCLGHIJEOGA.EJIFEKBPJOB();
			}
		}
		else if (FCOAIIHFEFJ == DMMKAGLKBOI.Robot)
		{
			GCIIHOAGMHH.OOBMAFNFHCM(NGGAGLCLPCC: true);
			if (MINOJGHKJKJ > 0 && (lNLPANGIKFA == null || lNLPANGIKFA.IHCHOJFOAAJ == 0))
			{
				GCIIHOAGMHH.EJIFEKBPJOB();
			}
		}
	}

	private void DHDGLIGBHFI()
	{
		KLFLJLFKEHA kLFLJLFKEHA = Singleton<GNFEOOODKEA>.Instance.PLMNOHIAGJH;
		if (kLFLJLFKEHA != null)
		{
			Transform iIHMKDNGOAA = AJFFIPEEMKH.BKBMJLKOBJF.GHHMGPGKEBD(AJFFIPEEMKH.BKBMJLKOBJF.transform);
			AJFFIPEEMKH.BKBMJLKOBJF.KJKHOEOBEPE(JLDANEKNAAH: true);
			AJFFIPEEMKH.GPOPMPBPJMF.KJKHOEOBEPE(JLDANEKNAAH: false);
			EPPKOONGBKM = new FKMKHDIHJMA(iIHMKDNGOAA, kLFLJLFKEHA, this);
		}
	}

	public LinePathCtrl BOBFNLLPMAB()
	{
		if (DKPEKINMMKB == null)
		{
			DKPEKINMMKB = GameRoot.Instance.GetComponent<LinePathCtrl>();
			if (DKPEKINMMKB == null)
			{
				DKPEKINMMKB = GameRoot.Instance.gameObject.AddComponent<LinePathCtrl>();
			}
		}
		return DKPEKINMMKB;
	}

	private void DJFMNJKBGCB(int FBALCCPOKGO)
	{
		if (FBALCCPOKGO == -1000001)
		{
			Singleton<GNFEOOODKEA>.Instance.MMJCBGPENLF();
			DGAFFKNNKAC.OEOKNODLJDM();
			DMJMDDHOFGD();
			AGGDBANIFFB();
			if (Singleton<GNFEOOODKEA>.Instance.PLMNOHIAGJH != null)
			{
				EPPKOONGBKM?.HJKKGKCCJOE(Singleton<GNFEOOODKEA>.Instance.PLMNOHIAGJH);
			}
			IDPLBNHBINH();
			LIECGKEJEKD();
		}
		if (PENPPFHAHML.KBEGIMBKPDA)
		{
			FOMOALEOMNH();
			JINPDLCPGDD();
			IGBHJGLCJCL();
			CKDEPIEEACF();
			JALNDDNIODF();
		}
	}

	private void AJJDCDILILA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		DGAFFKNNKAC.OEOKNODLJDM();
		IDPLBNHBINH();
		if (KGADIKBCIMD != null && DGAFFKNNKAC.MKGFFKFFPMO(KGADIKBCIMD.GLMHFKJLMDP, KGADIKBCIMD.FJLPDJOIEAI, out var DCAPJGFNDFA))
		{
			DGAFFKNNKAC.NHDMAFCHFIK(KGADIKBCIMD.IHCHOJFOAAJ, KGADIKBCIMD.FJLPDJOIEAI);
			KGADIKBCIMD = DCAPJGFNDFA;
			IKEIIOLONAE(JMIBAFKJDJF: true, KGADIKBCIMD, OPKBIDNGAIF: false);
			Singleton<MessageSystemEx>.Instance.SendMessage(719u, null);
		}
		AGGDBANIFFB();
		POGPKKLGDEN();
		MCEJOFLCNLB();
	}

	public bool MAAEMPGICBL(IReadOnlyDictionary<int, int> LDELEFBFNAO, out int EDJGEAJFBMO, out string MOCNOCHBIGD)
	{
		EDJGEAJFBMO = 0;
		MOCNOCHBIGD = string.Empty;
		if (LDELEFBFNAO == null || LDELEFBFNAO.Count == 0)
		{
			MOCNOCHBIGD = "上阵配置为空";
			return false;
		}
		List<GCGBHHKAGEM> list = global::CBJBMMNFNCJ<List<GCGBHHKAGEM>>.BPNNBLKPKGL();
		try
		{
			foreach (KeyValuePair<int, int> item in LDELEFBFNAO)
			{
				int key = item.Key;
				int value = item.Value;
				LNLPANGIKFA lNLPANGIKFA = MKHLOGLFHHO(value);
				if (lNLPANGIKFA == null || lNLPANGIKFA.OJHDNPCFBLE)
				{
					MOCNOCHBIGD = $"找不到可部署出生格：gridId={value}";
					return false;
				}
				list.Clear();
				DGAFFKNNKAC.PKBHFINDGGO(key, list);
				if (list.Count == 0)
				{
					MOCNOCHBIGD = $"预部署列表中找不到人形：gunId={key}";
					return false;
				}
			}
			foreach (LNLPANGIKFA item2 in NCLGCMHLNNA)
			{
				if (item2.IHCHOJFOAAJ > 0 && !item2.OJHDNPCFBLE)
				{
					OBAPLCGPDEO(item2.HBHJPAJAFIH, KOIOGLNOFPH: true);
				}
			}
			foreach (KeyValuePair<int, int> item3 in LDELEFBFNAO)
			{
				int key2 = item3.Key;
				int value2 = item3.Value;
				list.Clear();
				DGAFFKNNKAC.PKBHFINDGGO(key2, list);
				GCGBHHKAGEM gCGBHHKAGEM = list.get_Item(0);
				if (!KIKGMKNFHEH(gCGBHHKAGEM.IHCHOJFOAAJ, gCGBHHKAGEM.DJMLEGOINFB, gCGBHHKAGEM.GEHDGIPELJC, gCGBHHKAGEM.EGPCDADEGAM, gCGBHHKAGEM.FJLPDJOIEAI, gCGBHHKAGEM.BDCDGEHFBAO, value2, DFFDBENJFJD: false, gCGBHHKAGEM.BOHJCMEPBHO, gCGBHHKAGEM.BOFNDDFNGMD, gCGBHHKAGEM.JFFCBKFJCGF, gCGBHHKAGEM.IGCNNBMKLBP, gCGBHHKAGEM.COMJEEKEAMM))
				{
					MOCNOCHBIGD = $"人形上阵失败：gunId={key2}, gridId={value2}";
					return false;
				}
				EDJGEAJFBMO++;
			}
			HMLKCGLLNCM();
			OOBMAFNFHCM();
			return true;
		}
		finally
		{
			global::CBJBMMNFNCJ<List<GCGBHHKAGEM>>.ReleaseGlobal(list);
		}
	}

	private void PBFJMOPLMEM()
	{
		if (MINOJGHKJKJ != 0 && !PENPPFHAHML.HNJIBCAJCLP && !PENPPFHAHML.KBEGIMBKPDA)
		{
			DGAFFKNNKAC.EJIFEKBPJOB();
		}
	}

	public void PIBOINBLCHF()
	{
		foreach (LNLPANGIKFA item in NCLGCMHLNNA)
		{
			item.FPGEFLMBLHH?.JFDGPGHLCKL();
		}
	}

	[CompilerGenerated]
	private void JFLEHOMNIOE()
	{
		//IL_0004: Invalid comparison between Unknown and I8
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: stloc 3 (out-of-bounds)*/;
		if ((long)/*Error near IL_0006: Stack underflow*/ < (long)checked((ulong)/*Error near IL_0004: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected void IJEEDCDJCDL()
	{
		MFAEDABLJDB.ODGJPMCICGK.interactable = LKPKEOCIFAI.HJEOEEHIBHG.PJEJKBKLCLC != Singleton<JPNCPBHPNLA>.Instance.GPDHJIAPJBG;
	}

	private bool KOHCPMHJMFD(LNLPANGIKFA PLBJLNMMDCI, bool LFFFBGJMBKC)
	{
		if (!LFFFBGJMBKC)
		{
			if (PLBJLNMMDCI.JLKKIELGBJL || PLBJLNMMDCI.IHCHOJFOAAJ <= 0)
			{
				if (PLBJLNMMDCI.JLKKIELGBJL && PLBJLNMMDCI.OMAHEHLMOMD)
				{
					return PLBJLNMMDCI.CPEAKGBLDIJ <= 0;
				}
				return false;
			}
			return true;
		}
		return PLBJLNMMDCI.IHCHOJFOAAJ > 0;
	}

	public PLHPEFFEPIB OBKCCLCPAFN(uint IHCHOJFOAAJ)
	{
		if (EGAEMBIOCOK.ContainsKey(IHCHOJFOAAJ))
		{
			return EGAEMBIOCOK.get_Item(IHCHOJFOAAJ);
		}
		if (NKJPMHMAPAL.Count > 0)
		{
			PLHPEFFEPIB result = NKJPMHMAPAL.get_Item(NKJPMHMAPAL.Count - 1);
			NKJPMHMAPAL.RemoveAt(NKJPMHMAPAL.Count - 1);
			return result;
		}
		PLHPEFFEPIB pLHPEFFEPIB = new PLHPEFFEPIB((AJFFIPEEMKH.IPHIJLCMACH != null) ? AJFFIPEEMKH.IPHIJLCMACH : AJFFIPEEMKH.IIHMKDNGOAA);
		EGAEMBIOCOK.Add(IHCHOJFOAAJ, pLHPEFFEPIB);
		return pLHPEFFEPIB;
	}

	public void IDMGCOICGCB()
	{
		if (FCAACPEEILD != null)
		{
			FCAACPEEILD.KEPBFJCPGCA?.Invoke(FCAACPEEILD.MDOEPDEILIN);
			FCAACPEEILD.OFCHJEBIIKP();
			FCAACPEEILD.CMDIPCEEPHO();
			FCAACPEEILD = null;
		}
		if (!LNCHIOOMOIC.JMPMDLNJKKJ())
		{
			LNCHIOOMOIC.FPNPPHIPMGF(JMIBAFKJDJF: true);
			LNCHIOOMOIC.FJCKNDEFDKB(JLDANEKNAAH: true);
		}
		AJFFIPEEMKH.CKDHNCICONL.gameObject.SetActive(value: false);
	}

	public void HGOBBLGBMEN()
	{
		BOBFNLLPMAB()?.BNMIMODLHDJ();
	}

	private void PJGKCCCGJAH(JLHMKBPLDGB KOGLKMKNMPB)
	{
		PJMCJFAEDFP pJMCJFAEDFP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.HEKPCLACADD(KOGLKMKNMPB);
		foreach (GIINKEMJOJA item in KOGLKMKNMPB.BONNJGHCNBD)
		{
			if (!(item is OAPGPFCGHPA oAPGPFCGHPA) || !oAPGPFCGHPA.BOJNNPENBGF.DNNMGNFMNJB)
			{
				continue;
			}
			int num = (int)oAPGPFCGHPA.HHKDFLPHHAJ.AENAHKGIEBP;
			HCNKHJLGEFJ.BGKLNCJJJPA mIOMIMFHMJI = new HCNKHJLGEFJ.BGKLNCJJJPA
			{
				ADGAEJOCILH = item.BHHDFGNPJGE.GPNEDNDNELJ,
				LLHOLOLDGHL = oAPGPFCGHPA.HHKDFLPHHAJ.IILPPJKCLIO,
				DMLAAAJAFLL = oAPGPFCGHPA.HHKDFLPHHAJ,
				HIOKPOJAHFK = true,
				PMPAMOCPNCK = num
			};
			HCNKHJLGEFJ hCNKHJLGEFJ = new HCNKHJLGEFJ(PCBOCHMCEMI, AJFFIPEEMKH.AONMBFEKIDO, mIOMIMFHMJI);
			JNPFOBLDLGF.Add(hCNKHJLGEFJ);
			hCNKHJLGEFJ.IOJPEFJHEJM = oAPGPFCGHPA;
			hCNKHJLGEFJ.DEGIHLKPONG = oAPGPFCGHPA.DEGIHLKPONG;
			if (num > 1)
			{
				NCNLJOAEJGK ePDAFDOFMNA = pJMCJFAEDFP.EFNOKNLJFLE(item.BHHDFGNPJGE.GPNEDNDNELJ);
				List<uint> list = new List<uint>(num * num);
				OEOECJDKKGM.OBCDBHEOIGG(pJMCJFAEDFP, ePDAFDOFMNA, (uint)num, list);
				foreach (uint item2 in list)
				{
					if (!FCJNLCAOIJD.ContainsKey((int)item2))
					{
						FCJNLCAOIJD.Add((int)item2, hCNKHJLGEFJ);
					}
				}
			}
			else if (!FCJNLCAOIJD.ContainsKey((int)item.BHHDFGNPJGE.GPNEDNDNELJ))
			{
				FCJNLCAOIJD.Add((int)item.BHHDFGNPJGE.GPNEDNDNELJ, hCNKHJLGEFJ);
			}
		}
	}

	private void DMJMDDHOFGD()
	{
		if (Singleton<GNFEOOODKEA>.Instance.AAKMPIEMAKB && Singleton<GNFEOOODKEA>.Instance.PNGIKCMDCGL)
		{
			AJFFIPEEMKH.GIJFAHGFFGD.gameObject.SetActive(value: true);
			MDPLDGEEJGJ = new DPIGNLIHNPN(AJFFIPEEMKH.HEPDGOCGBBO.GHHMGPGKEBD(), AACKCOAECML);
			AEAKHGIFPJJ = MDPLDGEEJGJ.IIOABMACGMK.GetComponent<HIDInputBindPage>();
			AJFFIPEEMKH.LDIBBJKFJBP.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
			PPKLJGLDOHA = new IEHOIOBKIHB(AJFFIPEEMKH.LDIBBJKFJBP.GHHMGPGKEBD(), Singleton<GNFEOOODKEA>.Instance.JPFDABOIMFF);
			PPKLJGLDOHA.LJMIBEAMKKG((uint)Singleton<GNFEOOODKEA>.Instance.JOIJGKFKFPE);
			PPKLJGLDOHA.PPCLPDHBEPJ(HGCGEMPDGGP);
			AJFFIPEEMKH.LDIBBJKFJBP.gameObject.JMHGAPHAOEO(ECACABAAFDJ: false);
			MDPLDGEEJGJ.ODGIHIMLGOH((uint)Singleton<GNFEOOODKEA>.Instance.JOIJGKFKFPE);
			AJFFIPEEMKH.LDIBBJKFJBP.GGIKAPJFCNL<UIBlockHepler>().MGPCJJANMAI(AJFFIPEEMKH.LDIBBJKFJBP.GetComponent<RectTransform>(), MLLNNPOCEDM.GetComponent<RectTransform>(), CEDMBJEDOJC);
			HIDInputBindPage hIDInputBindPage = PPKLJGLDOHA.IIOABMACGMK.GGIKAPJFCNL<HIDInputBindPage>();
			LuaBindingNew component = PPKLJGLDOHA.IIOABMACGMK.GetComponent<LuaBindingNew>();
			hIDInputBindPage.ActiveMode = CHPMMABNCFI.Auto;
			component.BOMPAAMLPKN();
			component.PCADGMCDCHB(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Cancel, MDPLDGEEJGJ.IIOABMACGMK, PPKLJGLDOHA.BLABEIGKNDH);
		}
	}

	[CompilerGenerated]
	private void IOEELOOCOAE()
	{
		AJFFIPEEMKH.DGKEKEHNHIO.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public void ALLKJPIMAAK()
	{
		if (IDIFDAKBCOE == null)
		{
			return;
		}
		foreach (LNLPANGIKFA item in NCLGCMHLNNA)
		{
			GameObject gameObject = PENPPFHAHML.JFENADMJAHN.MFLGGGPIADC((uint)item.HBHJPAJAFIH);
			if (gameObject == null)
			{
				continue;
			}
			Vector3 vector = IDIFDAKBCOE.WorldToScreenPoint(gameObject.transform.position);
			if (vector.z < 0f)
			{
				vector = new Vector3(0f - vector.x, 0f - vector.y, vector.z);
			}
			if (vector.x > 0f && vector.x < (float)Screen.width && vector.y > 0f && vector.y < (float)Screen.height && vector.z > 0f)
			{
				if (item.IHCHOJFOAAJ == 0)
				{
					HOLNOHDINGP((uint)item.HBHJPAJAFIH);
				}
				else
				{
					HOLNOHDINGP((uint)item.GLMHFKJLMDP);
				}
				continue;
			}
			PLHPEFFEPIB pLHPEFFEPIB = ((item.IHCHOJFOAAJ != 0) ? OBKCCLCPAFN((uint)item.GLMHFKJLMDP) : OBKCCLCPAFN((uint)item.HBHJPAJAFIH));
			Vector3 vector2 = vector - OPBHIDAAMGG();
			float num = Mathf.Atan2(vector2.y, vector2.x);
			float num2 = OPBHIDAAMGG().x + CJOLOKJHDJG() * Mathf.Cos(num);
			float num3 = OPBHIDAAMGG().y + CJOLOKJHDJG() * Mathf.Sin(num);
			Vector3 hIBJHKBGELE = new Vector3(num2 - (float)(Screen.width / 2), num3 - (float)(Screen.height / 2) + (float)EPDMBBHCJCJ(), 0f);
			if (item.IHCHOJFOAAJ == 0)
			{
				pLHPEFFEPIB.PKBKGFGNFBL(FLKNEPPAPHP: true, 0u, 0u, 0, JMIBAFKJDJF: true, hIBJHKBGELE, num * 57.29578f, item);
			}
			else
			{
				pLHPEFFEPIB.PKBKGFGNFBL(FLKNEPPAPHP: false, (uint)item.GLMHFKJLMDP, item.DFBDAFHJJGF, item.CPEAKGBLDIJ, JMIBAFKJDJF: true, hIBJHKBGELE, num * 57.29578f, item);
			}
		}
	}

	private void HBKDEMBJCKA(DNJBEJGCEKM IHIJNGMLPPK)
	{
		long num = (long)IHIJNGMLPPK.PGLIFEADPLM;
		ulong fJLPDJOIEAI = (ulong)IHIJNGMLPPK.NGKDJOAJPGD;
		if (DGAFFKNNKAC.MKGFFKFFPMO((int)num, fJLPDJOIEAI, out var DCAPJGFNDFA))
		{
			EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(KGADIKBCIMD.IHCHOJFOAAJ);
			int dFEOLOMNKLF = eOICOPLMKAL.PPABBJACPFG("max_hp");
			ELJAAJIPCKH.MPCNKJNKGOL(eOICOPLMKAL, eOICOPLMKAL.JJDBINEHHEK, dFEOLOMNKLF, DCAPJGFNDFA.FJLPDJOIEAI, KGADIKBCIMD.FJLPDJOIEAI != 0, LDDIMLHHKIC: true);
		}
	}

	private void MBJFPHMDDMG()
	{
		foreach (KeyValuePair<int, LuaBindingNew> item in AJFFIPEEMKH.IEAOHAFPBIF)
		{
			item.Value.gameObject.GetComponent<GFButton>().interactable = true;
		}
		GFButton component = AJFFIPEEMKH.IEAOHAFPBIF.First().Value.gameObject.GetComponent<GFButton>();
		JNIFOMPDPED.HLODNINHPGF(0, JNFINIOCLBP: true);
		component.interactable = false;
	}

	public void IDNLMGHNAPG(int ADGAEJOCILH, bool GJFKGJPNCLK, int GLMHFKJLMDP = 0, bool OJHDNPCFBLE = false, ulong FJLPDJOIEAI = 0uL, uint ELGENKOHANO = 0u, IGCNNBMKLBP ONOEEAHGIKL = default(IGCNNBMKLBP))
	{
		if (PENPPFHAHML.HNJIBCAJCLP || MINOJGHKJKJ == ADGAEJOCILH)
		{
			return;
		}
		if (OJHDNPCFBLE)
		{
			EFILIPALENI(DMMKAGLKBOI.Robot);
		}
		else if (!GJFKGJPNCLK)
		{
			if (AJFFIPEEMKH.HOCMIENODGB.Count > 1 && (FJLPDJOIEAI != 0 || ONOEEAHGIKL.FBHCKJCJMCL == FBHCKJCJMCL.Preset))
			{
				EFILIPALENI(DMMKAGLKBOI.Assist);
			}
			else
			{
				EFILIPALENI(DMMKAGLKBOI.Gun);
			}
		}
		else
		{
			EFILIPALENI(DMMKAGLKBOI.Gun);
		}
		if (GJFKGJPNCLK)
		{
			MINOJGHKJKJ = ADGAEJOCILH;
			DLEKDEEIJFM = null;
			if (MKHLOGLFHHO(MINOJGHKJKJ) != null)
			{
				if (!OJHDNPCFBLE)
				{
					if (DGAFFKNNKAC.KOFIEOGGGPK() == null && HCLGHIJEOGA.KOFIEOGGGPK() == null)
					{
						DGAFFKNNKAC.EJIFEKBPJOB();
					}
				}
				else
				{
					GCIIHOAGMHH.EJIFEKBPJOB();
				}
			}
			if (GLMHFKJLMDP == 0)
			{
				FJAAPGPEEHJ = 0u;
			}
		}
		else if (OJHDNPCFBLE)
		{
			MINOJGHKJKJ = ADGAEJOCILH;
			GCIIHOAGMHH.NHDMAFCHFIK(GLMHFKJLMDP, FJLPDJOIEAI, MKOMFJHMJPE: true);
			NFIPBFEBNPG nFIPBFEBNPG = GCIIHOAGMHH.KOFIEOGGGPK();
			if (nFIPBFEBNPG != null)
			{
				FCFOFBFAFKK.DKJKCHGCELE(nFIPBFEBNPG, DOPNDNCHIAB: true);
			}
			if (GLMHFKJLMDP == 0)
			{
				FJAAPGPEEHJ = 0u;
			}
		}
		else
		{
			MINOJGHKJKJ = ADGAEJOCILH;
			if (FCOAIIHFEFJ == DMMKAGLKBOI.Assist)
			{
				HCLGHIJEOGA.NHDMAFCHFIK(GLMHFKJLMDP, FJLPDJOIEAI, ELGENKOHANO);
				GCGBHHKAGEM gCGBHHKAGEM = HCLGHIJEOGA.KOFIEOGGGPK();
				GCGBHHKAGEM DCAPJGFNDFA;
				if (gCGBHHKAGEM != null)
				{
					FCFOFBFAFKK.DKJKCHGCELE(gCGBHHKAGEM, DOPNDNCHIAB: true);
				}
				else if (HCLGHIJEOGA.MKGFFKFFPMO(GLMHFKJLMDP, FJLPDJOIEAI, ELGENKOHANO, ONOEEAHGIKL, out DCAPJGFNDFA) && DCAPJGFNDFA.LKMLPPIFJDI != null)
				{
					FCFOFBFAFKK.DKJKCHGCELE(DCAPJGFNDFA);
				}
			}
			else
			{
				DGAFFKNNKAC.NHDMAFCHFIK(GLMHFKJLMDP, FJLPDJOIEAI);
				GCGBHHKAGEM gCGBHHKAGEM2 = DGAFFKNNKAC.KOFIEOGGGPK();
				GCGBHHKAGEM DCAPJGFNDFA2;
				if (gCGBHHKAGEM2 != null)
				{
					FCFOFBFAFKK.DKJKCHGCELE(gCGBHHKAGEM2, DOPNDNCHIAB: true);
				}
				else if (DGAFFKNNKAC.MKGFFKFFPMO(GLMHFKJLMDP, FJLPDJOIEAI, out DCAPJGFNDFA2) && DCAPJGFNDFA2.LKMLPPIFJDI != null)
				{
					FCFOFBFAFKK.DKJKCHGCELE(DCAPJGFNDFA2);
				}
			}
		}
		LAPJKEEMGFK();
		FCAACPEEILD?.CMDIPCEEPHO();
		if (!LNCHIOOMOIC.JMPMDLNJKKJ())
		{
			LNCHIOOMOIC.FPNPPHIPMGF(JMIBAFKJDJF: true);
			LNCHIOOMOIC.FJCKNDEFDKB(JLDANEKNAAH: true);
		}
		AJFFIPEEMKH.CKDHNCICONL.gameObject.SetActive(value: false);
	}

	[CompilerGenerated]
	private void LIPIPBDMFCH()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (122u != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}

	public void JOFHAADKPEI(int ADGAEJOCILH)
	{
		if (!PENPPFHAHML.HNJIBCAJCLP && MINOJGHKJKJ != ADGAEJOCILH)
		{
			MINOJGHKJKJ = ADGAEJOCILH;
			LAPJKEEMGFK();
			if (!LNCHIOOMOIC.JMPMDLNJKKJ())
			{
				LNCHIOOMOIC.FPNPPHIPMGF(JMIBAFKJDJF: true);
				LNCHIOOMOIC.FJCKNDEFDKB(JLDANEKNAAH: true);
			}
			AJFFIPEEMKH.CKDHNCICONL.gameObject.SetActive(value: false);
		}
	}

	private void GKIIGCMCKAF()
	{
		EFILIPALENI(DMMKAGLKBOI.Assist);
		HCLGHIJEOGA.OOBMAFNFHCM(NGGAGLCLPCC: true);
		LNLPANGIKFA lNLPANGIKFA = MKHLOGLFHHO(MINOJGHKJKJ);
		if (MINOJGHKJKJ > 0 && (lNLPANGIKFA == null || lNLPANGIKFA.IHCHOJFOAAJ == 0))
		{
			HCLGHIJEOGA.EJIFEKBPJOB();
		}
		if (LBFFHOGOJFC != null)
		{
			LBFFHOGOJFC.OBOONDNMPED<PONMMFFCAKB>();
		}
	}

	public void HBBFKBBJBMK(int FBALCCPOKGO)
	{
		HCLGHIJEOGA.OLMFGHNFMBH();
		HCLGHIJEOGA.OOBMAFNFHCM();
	}

	[CompilerGenerated]
	private void LKADHFKPJCF(int FBALCCPOKGO)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	protected int NKJOHJIMEID()
	{
		return FDDIOPOIOBJ.GCPLFBNLMMB((LNLPANGIKFA point) => point.IHCHOJFOAAJ > 0 && point.OJHDNPCFBLE);
	}

	[CompilerGenerated]
	private void CPAIAAMMGPI(object BPHHALPPCME)
	{
		AJFFIPEEMKH.FLJBBMABMHJ.FPNPPHIPMGF(ECACABAAFDJ: false);
	}

	public void IGKGOMPGFEA(bool NFLFKMMHGFE = true)
	{
		Singleton<BACPBJAAMDE>.Instance.IPKFIHBCGGK();
		MFAEDABLJDB.CMKECKKJPOM.HGJNFAOEMEM();
		Singleton<BACPBJAAMDE>.Instance.MCEBACNDNOO();
		MFAEDABLJDB.CMKECKKJPOM.GALBCODFEAH();
		if (NFLFKMMHGFE)
		{
			MFAEDABLJDB.CMKECKKJPOM.FPNPPHIPMGF(ECACABAAFDJ: false);
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(101153u, 0);
	}

	public void MJMNILCHCFC()
	{
		foreach (KeyValuePair<int, LuaBindingNew> item in AJFFIPEEMKH.IEAOHAFPBIF)
		{
			item.Value.gameObject.GetComponent<GFButton>().interactable = true;
		}
		AJFFIPEEMKH.IEAOHAFPBIF.First().Value.gameObject.GetComponent<GFButton>().interactable = false;
	}

	private void ILJFFLGIKJH(DNJBEJGCEKM IHIJNGMLPPK)
	{
	}

	private void EBACBLOJHKD()
	{
		GJHGDBHPFGN gJHGDBHPFGN = new GJHGDBHPFGN();
		gJHGDBHPFGN.lastLineupData = new List<ANCLIGKIAOM>();
		AJFFIPEEMKH.OELKHJOHFHK.gameObject.SetActive(value: true);
		AJFFIPEEMKH.FGPPPHHFMNE.gameObject.SetActive(value: true);
		if (PENPPFHAHML.LHOCMAKAKIC)
		{
			AJFFIPEEMKH.JJDCOJJIMMG.text = HOMJKCMHFCE.OEFJKLGKDEC(392009);
			AJFFIPEEMKH.HFDCPPFMEHD.text = HOMJKCMHFCE.OEFJKLGKDEC(392003);
		}
		if (PENPPFHAHML.KBEGIMBKPDA)
		{
			DEBHCMFFEKL = (int)PENPPFHAHML.GGOAFPJADHM.MKLLINAKHEB;
			if (PENPPFHAHML.LHOCMAKAKIC)
			{
				AJFFIPEEMKH.LEEPIHPNAMK.gameObject.SetActive(value: true);
				AJFFIPEEMKH.OELKHJOHFHK.gameObject.SetActive(value: false);
				AJFFIPEEMKH.FGPPPHHFMNE.gameObject.SetActive(value: false);
			}
			else
			{
				AJFFIPEEMKH.LEEPIHPNAMK.gameObject.SetActive(value: false);
			}
			return;
		}
		NECOJIHKCEA nECOJIHKCEA = Singleton<GNFEOOODKEA>.Instance.JPFDABOIMFF;
		bool flag = false;
		if (PENPPFHAHML.PLIAKPIMEOB.PAPJDGEPNMB == 25)
		{
			NLJMIDDLAFP nLJMIDDLAFP = Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB;
			if (nLJMIDDLAFP != null && nLJMIDDLAFP.AFIOIEHKIGF == JJJNGNCGDNO.Challenge)
			{
				flag = true;
			}
		}
		if (nECOJIHKCEA != null && !flag)
		{
			if (nECOJIHKCEA.JDAJFKMCOCL != null)
			{
				foreach (uint item3 in nECOJIHKCEA.JDAJFKMCOCL)
				{
					ANCLIGKIAOM item = new ANCLIGKIAOM
					{
						OPEILMDEOON = ANCLIGKIAOM.EDALJPODBCA.Normal,
						OMPKIALFHKL = item3
					};
					gJHGDBHPFGN.lastLineupData.Add(item);
				}
			}
			if (nECOJIHKCEA.LEENPPGJLDJ != null)
			{
				EGHLBKLCKJP CS_0024_003C_003E8__locals20 = new EGHLBKLCKJP();
				CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1 = gJHGDBHPFGN;
				CS_0024_003C_003E8__locals20.assitIndex = Math.Max(0, nECOJIHKCEA.LEENPPGJLDJ.BGHAIGMEGGN);
				int value = CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1.lastLineupData.FindLastIndex((ANCLIGKIAOM n) => CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1.lastLineupData.IndexOf(n) < CS_0024_003C_003E8__locals20.assitIndex) + 1;
				value = Mathf.Clamp(value, 0, CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1.lastLineupData.Count);
				IGCNNBMKLBP iGCNNBMKLBP = new IGCNNBMKLBP
				{
					FBHCKJCJMCL = ((nECOJIHKCEA.LEENPPGJLDJ.MKGNBELDDIP != PBHBFGFKBIA.Preset) ? FBHCKJCJMCL.User : FBHCKJCJMCL.Preset),
					DFIKIPCKPHC = nECOJIHKCEA.LEENPPGJLDJ.NMNPJBJBFOC
				};
				ANCLIGKIAOM item2 = new ANCLIGKIAOM
				{
					OPEILMDEOON = ANCLIGKIAOM.EDALJPODBCA.Assit,
					OMPKIALFHKL = nECOJIHKCEA.LEENPPGJLDJ.OMPKIALFHKL,
					MGHHIKEPMBM = nECOJIHKCEA.LEENPPGJLDJ.NAKBNMOIBMH,
					MICMLONKFJF = nECOJIHKCEA.LEENPPGJLDJ.ONPMINJAMNK,
					JKBGFFBLGEK = nECOJIHKCEA.LEENPPGJLDJ.EEKPIJAHOFK,
					IGCNNBMKLBP = iGCNNBMKLBP
				};
				CS_0024_003C_003E8__locals20.CS_0024_003C_003E8__locals1.lastLineupData.Insert(value, item2);
			}
			if (gJHGDBHPFGN.lastLineupData.Count == 0 && Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is FKMDMJMFIOE)
			{
				List<GCGBHHKAGEM> list = DGAFFKNNKAC.PDHNMHBANCP;
				if (list != null && list.Count > 0)
				{
					int count = Math.Min((int)PENPPFHAHML.GGOAFPJADHM.IHALPGJFIBF, list.Count);
					foreach (GCGBHHKAGEM item4 in list.OrderByDescending((GCGBHHKAGEM g) => g.BDCDGEHFBAO).Take(count))
					{
						gJHGDBHPFGN.lastLineupData.Add(new ANCLIGKIAOM
						{
							OPEILMDEOON = ANCLIGKIAOM.EDALJPODBCA.Normal,
							OMPKIALFHKL = (uint)item4.GLMHFKJLMDP
						});
					}
				}
			}
		}
		_ = PENPPFHAHML.PLIAKPIMEOB.PAPJDGEPNMB;
		_ = 34;
		DEBHCMFFEKL = (int)PENPPFHAHML.GGOAFPJADHM.IHALPGJFIBF;
		if (PENPPFHAHML.PLIAKPIMEOB.PAPJDGEPNMB == 58 || PENPPFHAHML.PLIAKPIMEOB.PAPJDGEPNMB == 58)
		{
			DEBHCMFFEKL += IHNMOEOLPGL.NBALAEIFIEO().IAAIMEBMILM();
		}
		bool flag2 = false;
		AJFFIPEEMKH.NPMNHGIBIGL.KJKHOEOBEPE(flag2);
		AJFFIPEEMKH.MHNKNGMIAHD.KJKHOEOBEPE(flag2 || PENPPFHAHML.LHOCMAKAKIC);
		if (PENPPFHAHML.LHOCMAKAKIC)
		{
			AJFFIPEEMKH.LEEPIHPNAMK.gameObject.SetActive(value: true);
		}
		else
		{
			AJFFIPEEMKH.LEEPIHPNAMK.gameObject.SetActive(value: false);
		}
		if (gJHGDBHPFGN.lastLineupData != null && (PENPPFHAHML.GGOAFPJADHM.GICFPAGICGE != LKPKEOCIFAI.CJBBBNEDPJE.OGOGCFEFEFP || PENPPFHAHML.HBPIDIGCCAA == null || PENPPFHAHML.HBPIDIGCCAA.IGAHIEELFOG >= 1) && (PENPPFHAHML.GGOAFPJADHM.GICFPAGICGE != LKPKEOCIFAI.CJBBBNEDPJE.OGOGCFEFEFP || PENPPFHAHML.HBPIDIGCCAA != null))
		{
			int num = Math.Min(NCLGCMHLNNA.Count, DEBHCMFFEKL);
			List<int> list2 = new List<int>();
			HHJMIOFNAOC hHJMIOFNAOC = JPAPDACHEFJ.OPHCNFHPCBI;
			if (hHJMIOFNAOC != null && hHJMIOFNAOC.PFOPKNPOBIA?.Length > 0)
			{
				for (int num2 = gJHGDBHPFGN.lastLineupData.Count - 1; num2 >= 0; num2--)
				{
					NAFDJLFBKBI[] pFOPKNPOBIA = JPAPDACHEFJ.OPHCNFHPCBI.PFOPKNPOBIA;
					for (int num3 = 0; num3 < pFOPKNPOBIA.Length; num3++)
					{
						NAFDJLFBKBI nAFDJLFBKBI = pFOPKNPOBIA[num3];
						if (nAFDJLFBKBI.KPJGNNOMFAE != 2)
						{
							continue;
						}
						HAGAKAADOFL dataById = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(nAFDJLFBKBI.BPCOPLDPNMF);
						if (dataById != null)
						{
							if (!list2.Contains(nAFDJLFBKBI.ADGAEJOCILH))
							{
								list2.Add(nAFDJLFBKBI.ADGAEJOCILH);
							}
							if (Singleton<JPNCPBHPNLA>.Instance.IGDDKNFGGNP(gJHGDBHPFGN.lastLineupData.get_Item(num2).OMPKIALFHKL).Contains(dataById.PMFHNCIIDAG))
							{
								gJHGDBHPFGN.lastLineupData.RemoveAt(num2);
								break;
							}
						}
					}
				}
			}
			for (int num4 = 0; num4 < gJHGDBHPFGN.lastLineupData.Count; num4++)
			{
				if (gJHGDBHPFGN.lastLineupData.get_Item(num4).OMPKIALFHKL != 0 && DGAFFKNNKAC.MKGFFKFFPMO((int)gJHGDBHPFGN.lastLineupData.get_Item(num4).OMPKIALFHKL, 0uL, out var DCAPJGFNDFA) && ((DCAPJGFNDFA.DFEOLOMNKLF == 0 && DCAPJGFNDFA.AKNFJHCHJON != IPJEBGDPLAL.EndlessTowerStage) || (DCAPJGFNDFA.AKNFJHCHJON == IPJEBGDPLAL.InfiniteStage && DCAPJGFNDFA.MNNNIHOLCKC == 0) || (DCAPJGFNDFA.AKNFJHCHJON == IPJEBGDPLAL.EndlessTowerStage && DCAPJGFNDFA.COMJEEKEAMM == 0)))
				{
					gJHGDBHPFGN.lastLineupData.get_Item(num4).OMPKIALFHKL = 0u;
				}
				if (NCLGCMHLNNA.Count != gJHGDBHPFGN.lastLineupData.Count)
				{
					if (num4 < num)
					{
						if (gJHGDBHPFGN.lastLineupData.get_Item(num4).OMPKIALFHKL != 0 && !list2.Contains(NCLGCMHLNNA.get_Item(num4).HBHJPAJAFIH))
						{
							NCLGCMHLNNA.get_Item(num4).IHCHOJFOAAJ = -1;
							NCLGCMHLNNA.get_Item(num4).GEHDGIPELJC = 0u;
						}
						continue;
					}
					for (int num5 = 0; num5 < num; num5++)
					{
						if (NCLGCMHLNNA.get_Item(num5).IHCHOJFOAAJ != -1 && !list2.Contains(NCLGCMHLNNA.get_Item(num5).HBHJPAJAFIH))
						{
							NCLGCMHLNNA.get_Item(num5).IHCHOJFOAAJ = -1;
							NCLGCMHLNNA.get_Item(num5).GEHDGIPELJC = 0u;
							break;
						}
					}
				}
				else if (gJHGDBHPFGN.lastLineupData.get_Item(num4).OMPKIALFHKL != 0 && !list2.Contains(NCLGCMHLNNA.get_Item(num4).HBHJPAJAFIH) && HJDDDNIFOFM(NCLGCMHLNNA, num4) < DEBHCMFFEKL)
				{
					NCLGCMHLNNA.get_Item(num4).IHCHOJFOAAJ = -1;
					NCLGCMHLNNA.get_Item(num4).GEHDGIPELJC = 0u;
				}
			}
			for (int num6 = 0; num6 < gJHGDBHPFGN.lastLineupData.Count; num6++)
			{
				if (gJHGDBHPFGN.lastLineupData.get_Item(num6).OMPKIALFHKL == 0)
				{
					continue;
				}
				if (DGAFFKNNKAC.OPPFBBOPKHN == DGHGNGIONNK.OnlyPreset)
				{
					if (!Singleton<NDAFDLEBNCO>.Instance.BKILCDOHPFF().ContainsKey(gJHGDBHPFGN.lastLineupData.get_Item(num6).OMPKIALFHKL))
					{
						continue;
					}
				}
				else if (DGAFFKNNKAC.OPPFBBOPKHN == DGHGNGIONNK.Rogue)
				{
					bool flag3 = false;
					foreach (FBGCLIOMHED item5 in IHNMOEOLPGL.NBALAEIFIEO().CBACMAKAJEF())
					{
						if (item5.OMPKIALFHKL == gJHGDBHPFGN.lastLineupData.get_Item(num6).OMPKIALFHKL)
						{
							flag3 = true;
							break;
						}
					}
					if (!flag3)
					{
						continue;
					}
				}
				for (int num7 = 0; num7 < NCLGCMHLNNA.Count; num7++)
				{
					bool flag4 = HJDDDNIFOFM(NCLGCMHLNNA, num7) + list2.Count < DEBHCMFFEKL;
					if (!((!NCLGCMHLNNA.get_Item(num7).OJHDNPCFBLE && NCLGCMHLNNA.get_Item(num7).IHCHOJFOAAJ == -1) & flag4) || list2.Contains(NCLGCMHLNNA.get_Item(num7).HBHJPAJAFIH))
					{
						continue;
					}
					ANCLIGKIAOM aNCLIGKIAOM = gJHGDBHPFGN.lastLineupData.get_Item(num6);
					if (aNCLIGKIAOM.OPEILMDEOON == ANCLIGKIAOM.EDALJPODBCA.Normal)
					{
						ulong num8 = DGAFFKNNKAC.PEMAKIDJLGI((int)aNCLIGKIAOM.OMPKIALFHKL);
						int num9 = (int)aNCLIGKIAOM.OMPKIALFHKL;
						if (num8 != 0 && !DGAFFKNNKAC.MKGFFKFFPMO(num9, num8, out var _) && Singleton<JPNCPBHPNLA>.Instance.AGPMGLLMNCA(aNCLIGKIAOM.OMPKIALFHKL) != 0)
						{
							num9 = (int)Singleton<JPNCPBHPNLA>.Instance.AGPMGLLMNCA(aNCLIGKIAOM.OMPKIALFHKL);
						}
						LLNGOHPKOHI(DGAFFKNNKAC.OPPFBBOPKHN, NCLGCMHLNNA.get_Item(num7), num9, num8);
					}
					else if (aNCLIGKIAOM.OPEILMDEOON == ANCLIGKIAOM.EDALJPODBCA.Assit)
					{
						uint num10 = ((aNCLIGKIAOM.IGCNNBMKLBP.FBHCKJCJMCL == FBHCKJCJMCL.Preset) ? aNCLIGKIAOM.MGHHIKEPMBM : aNCLIGKIAOM.OMPKIALFHKL);
						HCLGHIJEOGA.MKGFFKFFPMO((int)num10, aNCLIGKIAOM.JKBGFFBLGEK, aNCLIGKIAOM.MICMLONKFJF, aNCLIGKIAOM.IGCNNBMKLBP, out var DCAPJGFNDFA3);
						if (DCAPJGFNDFA3 != null)
						{
							LLNGOHPKOHI(DGAFFKNNKAC.OPPFBBOPKHN, NCLGCMHLNNA.get_Item(num7), (int)num10, aNCLIGKIAOM.JKBGFFBLGEK, aNCLIGKIAOM.MICMLONKFJF, aNCLIGKIAOM.IGCNNBMKLBP);
						}
						else
						{
							UnityEngine.Debug.LogError("AssitGun NUll");
						}
					}
					break;
				}
			}
		}
		HHJMIOFNAOC hHJMIOFNAOC2 = JPAPDACHEFJ.OPHCNFHPCBI;
		if (hHJMIOFNAOC2 != null && hHJMIOFNAOC2.PFOPKNPOBIA?.Length > 0)
		{
			NAFDJLFBKBI[] pFOPKNPOBIA;
			foreach (LNLPANGIKFA item6 in NCLGCMHLNNA)
			{
				if (DGAFFKNNKAC.JJEKKNJLJCA.Contains(item6.IHCHOJFOAAJ))
				{
					item6.IHCHOJFOAAJ = 0;
					item6.GLMHFKJLMDP = 0;
					item6.MICMLONKFJF = 0u;
				}
				pFOPKNPOBIA = JPAPDACHEFJ.OPHCNFHPCBI.PFOPKNPOBIA;
				for (int num3 = 0; num3 < pFOPKNPOBIA.Length; num3++)
				{
					NAFDJLFBKBI nAFDJLFBKBI2 = pFOPKNPOBIA[num3];
					if (nAFDJLFBKBI2.KPJGNNOMFAE == 1)
					{
						HAGAKAADOFL dataById2 = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(nAFDJLFBKBI2.GLMHFKJLMDP);
						if (dataById2 != null && item6.IHCHOJFOAAJ == dataById2.PMFHNCIIDAG)
						{
							item6.IHCHOJFOAAJ = 0;
							item6.GLMHFKJLMDP = 0;
							item6.MICMLONKFJF = 0u;
						}
					}
				}
			}
			pFOPKNPOBIA = JPAPDACHEFJ.OPHCNFHPCBI.PFOPKNPOBIA;
			for (int num3 = 0; num3 < pFOPKNPOBIA.Length; num3++)
			{
				HFHGFHIDLFB CS_0024_003C_003E8__locals21 = new HFHGFHIDLFB();
				CS_0024_003C_003E8__locals21.defaultGunInfo = pFOPKNPOBIA[num3];
				EOICOPLMKAL eOICOPLMKAL = Singleton<JPNCPBHPNLA>.Instance.CIOKFKJDEMB(CS_0024_003C_003E8__locals21.defaultGunInfo.GLMHFKJLMDP);
				if (CS_0024_003C_003E8__locals21.defaultGunInfo.BPCOPLDPNMF <= 0 && eOICOPLMKAL == null && CS_0024_003C_003E8__locals21.defaultGunInfo.KPJGNNOMFAE != 1)
				{
					continue;
				}
				int num11 = NCLGCMHLNNA.FindIndex((LNLPANGIKFA point) => point.HBHJPAJAFIH == CS_0024_003C_003E8__locals21.defaultGunInfo.ADGAEJOCILH);
				if (num11 >= 0)
				{
					switch (CS_0024_003C_003E8__locals21.defaultGunInfo.KPJGNNOMFAE)
					{
					case 1:
					{
						LLNGOHPKOHI(DGHGNGIONNK.OnlyPreset, NCLGCMHLNNA.get_Item(num11), CS_0024_003C_003E8__locals21.defaultGunInfo.GLMHFKJLMDP, 0uL);
						if (!JPAPDACHEFJ.NGDDOMMHHAA)
						{
							NCLGCMHLNNA.get_Item(num11).ODEDJOCNMKF();
							NCLGCMHLNNA.get_Item(num11).HDABLJICDNI();
						}
						HAGAKAADOFL dataById3 = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(CS_0024_003C_003E8__locals21.defaultGunInfo.GLMHFKJLMDP);
						PCODPEIDJAH dataById4 = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(dataById3.PLGPDIPMBIF);
						uint num12 = 0u;
						num12 = ((dataById3.NFNNCOGKONI == 0) ? dataById4.LOOJIMMPAKK : dataById3.NFNNCOGKONI);
						DGAFFKNNKAC.HFDPDDEDIIB.Add(new GCGBHHKAGEM
						{
							IHCHOJFOAAJ = CS_0024_003C_003E8__locals21.defaultGunInfo.GLMHFKJLMDP,
							GLMHFKJLMDP = CS_0024_003C_003E8__locals21.defaultGunInfo.GLMHFKJLMDP,
							EHBNNDDALNE = (int)dataById4.IHCHOJFOAAJ,
							LKMLPPIFJDI = dataById3,
							OHOBGIGFMNL = dataById4,
							EGPCDADEGAM = NCLGCMHLNNA.get_Item(num11).EGPCDADEGAM,
							EFKLPICPEEE = new CFMFBPGFFMN(),
							FJLPDJOIEAI = 0uL,
							DDABKALGGJE = true,
							BDCDGEHFBAO = NCLGCMHLNNA.get_Item(num11).BDCDGEHFBAO,
							BOHJCMEPBHO = num12,
							JJDBINEHHEK = (int)dataById3.JJDBINEHHEK,
							GEHDGIPELJC = dataById3.GEHDGIPELJC
						});
						break;
					}
					case 2:
						if (CS_0024_003C_003E8__locals21.defaultGunInfo.BPCOPLDPNMF <= 0)
						{
							UnityEngine.Debug.LogError("\"关卡默认人形数据异常！没有配置预设人形ID stageID={m_StageData.id}");
							break;
						}
						LLNGOHPKOHI(DGHGNGIONNK.OnlyPreset, NCLGCMHLNNA.get_Item(num11), CS_0024_003C_003E8__locals21.defaultGunInfo.BPCOPLDPNMF, 0uL);
						NCLGCMHLNNA.get_Item(num11).ODEDJOCNMKF();
						NCLGCMHLNNA.get_Item(num11).CKOJACFODHF(CS_0024_003C_003E8__locals21.defaultGunInfo.BPCOPLDPNMF);
						break;
					}
				}
				else
				{
					UnityEngine.Debug.LogError($"关卡默认人形数据异常！默认人形出生点数据无法与既有出生点匹配上！stageID = {JPAPDACHEFJ.IHCHOJFOAAJ}");
				}
			}
		}
		int num13 = 0;
		for (int num14 = 0; num14 < NCLGCMHLNNA.Count; num14++)
		{
			LNLPANGIKFA lNLPANGIKFA = NCLGCMHLNNA.get_Item(num14);
			if (lNLPANGIKFA.IHCHOJFOAAJ > 0)
			{
				ACABMPJGECD aCABMPJGECD = CLJLOGMOKPO();
				aCABMPJGECD.MPCNKJNKGOL(lNLPANGIKFA.IHCHOJFOAAJ, lNLPANGIKFA.GLMHFKJLMDP, lNLPANGIKFA.GEHDGIPELJC, lNLPANGIKFA.EGPCDADEGAM, lNLPANGIKFA.HBHJPAJAFIH, lNLPANGIKFA.LLKOLAIIBDB, lNLPANGIKFA.FJLPDJOIEAI, 0f, lNLPANGIKFA.CPEAKGBLDIJ, lNLPANGIKFA.DFBDAFHJJGF, KMMHIGNEPFM: true, lNLPANGIKFA.MICMLONKFJF, lNLPANGIKFA.HJAMBANEMFE, lNLPANGIKFA.IGCNNBMKLBP);
				lNLPANGIKFA.FPGEFLMBLHH = aCABMPJGECD;
				num13++;
			}
		}
		NLJMIDDLAFP nLJMIDDLAFP2 = Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB;
		if (nLJMIDDLAFP2 != null && !nLJMIDDLAFP2.JJPFELPADHE && PENPPFHAHML.PLIAKPIMEOB.NLCEOGLCJCH == 24)
		{
			DEBHCMFFEKL = num13;
		}
		OOBMAFNFHCM();
	}

	private void OLJNAFAGEDC()
	{
		if (PENPPFHAHML.KBEGIMBKPDA || FCJNLCAOIJD == null || PCBOCHMCEMI == null)
		{
			return;
		}
		FCJNLCAOIJD.Clear();
		PCBOCHMCEMI.Clear();
		PJMCJFAEDFP pJMCJFAEDFP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.KEAOCKHLLPJ();
		if (pJMCJFAEDFP == null)
		{
			return;
		}
		if (PENPPFHAHML.PLIAKPIMEOB.MCDPOOHIEMG() && !PENPPFHAHML.KBEGIMBKPDA)
		{
			List<GEDOJPFMCMG> list = new List<GEDOJPFMCMG>();
			Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.BNAPEFONOMC(Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB, list);
			if (list.Count == 0)
			{
				UnityEngine.Debug.LogError("无效的PVP防御布阵");
				return;
			}
			string[] array = PENPPFHAHML.GGOAFPJADHM.PGFLNFJDDEB.Split(FOLNGIKNDAM.BBGAPLBKDPF);
			if (array.Length < list.Count)
			{
				UnityEngine.Debug.LogError("PVP防御布阵长度大于防御部署点位总数");
			}
			for (int i = 0; i < list.Count; i++)
			{
				string[] array2 = array[i].Split(FOLNGIKNDAM.JCPGMGCIBNJ);
				if (!uint.TryParse(array2[0], out var _))
				{
					UnityEngine.Debug.LogError("无法解析的defend_birth_points = " + PENPPFHAHML.GGOAFPJADHM.PGFLNFJDDEB);
					break;
				}
				if (!float.TryParse(array2[1].Split(FOLNGIKNDAM.DLOCGCPIOLD)[1], out var result2))
				{
					UnityEngine.Debug.LogError("无法解析的defend_birth_points = " + PENPPFHAHML.GGOAFPJADHM.PGFLNFJDDEB);
					break;
				}
				GEDOJPFMCMG gEDOJPFMCMG = list.get_Item(i);
				if (gEDOJPFMCMG is IMIPKEGHHMP)
				{
					PCODPEIDJAH pCODPEIDJAH = HOMJKCMHFCE.JCJLGIDCOMG(gEDOJPFMCMG.MCGAGLHLLPG);
					HCNKHJLGEFJ.BGKLNCJJJPA mIOMIMFHMJI = new HCNKHJLGEFJ.BGKLNCJJJPA
					{
						ADGAEJOCILH = gEDOJPFMCMG.BHHDFGNPJGE.GPNEDNDNELJ,
						DHGMFPJDFNG = result2,
						BGNGHDPGLFL = pCODPEIDJAH.BGNGHDPGLFL,
						LLHOLOLDGHL = pCODPEIDJAH.LLHOLOLDGHL,
						PMPAMOCPNCK = 1,
						DMLAAAJAFLL = gEDOJPFMCMG,
						LCHFINGILBK = 0,
						PEMCNNOPBDF = false,
						LBBLICNGNMG = 0,
						NJCNJDNDIDM = false,
						HIOKPOJAHFK = true
					};
					HCNKHJLGEFJ hCNKHJLGEFJ = new HCNKHJLGEFJ(PCBOCHMCEMI, AJFFIPEEMKH.AONMBFEKIDO, mIOMIMFHMJI);
					JNPFOBLDLGF.Add(hCNKHJLGEFJ);
					if (!FCJNLCAOIJD.ContainsKey((int)gEDOJPFMCMG.BHHDFGNPJGE.GPNEDNDNELJ))
					{
						FCJNLCAOIJD.Add((int)gEDOJPFMCMG.BHHDFGNPJGE.GPNEDNDNELJ, hCNKHJLGEFJ);
					}
				}
				else if (gEDOJPFMCMG is PKGHKMBFIKO)
				{
					LPFKNBIDLKJ dataById = LKPKEOCIFAI.ILMNCICGOFK.GetDataById(gEDOJPFMCMG.MCGAGLHLLPG);
					HCNKHJLGEFJ.BGKLNCJJJPA mIOMIMFHMJI2 = new HCNKHJLGEFJ.BGKLNCJJJPA
					{
						ADGAEJOCILH = gEDOJPFMCMG.BHHDFGNPJGE.GPNEDNDNELJ,
						DHGMFPJDFNG = result2,
						BGNGHDPGLFL = dataById.BGNGHDPGLFL,
						LLHOLOLDGHL = 1,
						PMPAMOCPNCK = 1,
						DMLAAAJAFLL = dataById,
						LCHFINGILBK = 0,
						PEMCNNOPBDF = false,
						LBBLICNGNMG = 0,
						NJCNJDNDIDM = false,
						HIOKPOJAHFK = true
					};
					if (!FCJNLCAOIJD.ContainsKey((int)gEDOJPFMCMG.BHHDFGNPJGE.GPNEDNDNELJ))
					{
						HCNKHJLGEFJ hCNKHJLGEFJ2 = new HCNKHJLGEFJ(PCBOCHMCEMI, AJFFIPEEMKH.AONMBFEKIDO, mIOMIMFHMJI2);
						JNPFOBLDLGF.Add(hCNKHJLGEFJ2);
						FCJNLCAOIJD.Add((int)gEDOJPFMCMG.BHHDFGNPJGE.GPNEDNDNELJ, hCNKHJLGEFJ2);
					}
				}
			}
			return;
		}
		for (int j = 0; j < PENPPFHAHML.GGOAFPJADHM.FNPIKDEIGNE.Count; j++)
		{
			ONMMEDLGHCG cBJNHMPKKCN = PENPPFHAHML.GGOAFPJADHM.FNPIKDEIGNE.get_Item(j);
			if (DHPBMHLIOLA.DCEPFGDNEPG(cBJNHMPKKCN.KIJLENPEEOE))
			{
				DHPBMHLIOLA.MFBGHHNBNOD(cBJNHMPKKCN, (uint)cBJNHMPKKCN.ADGAEJOCILH);
				continue;
			}
			HHKDFLPHHAJ hHKDFLPHHAJ = null;
			KIGIFPPMDJM dataById2 = LKPKEOCIFAI.BFMCMPGPCLP.GetDataById(cBJNHMPKKCN.MHNEDBJJAJC, ignoreEmpty: true);
			uint num = PENPPFHAHML.PLIAKPIMEOB.BDJMJJMOJBK;
			if (PENPPFHAHML.PLIAKPIMEOB.PAPJDGEPNMB == 42 || PENPPFHAHML.PLIAKPIMEOB.PAPJDGEPNMB == 43)
			{
				num = Singleton<BGOLELMCJCK>.Instance.ACGHGENHBGP;
			}
			bool hIOKPOJAHFK = true;
			if (dataById2 != null)
			{
				hHKDFLPHHAJ = new FEFOOLPNOHD();
				int cGHLOLKOIKH = (int)(num + dataById2.OCDBEMKEIPD);
				hHKDFLPHHAJ.PKBKGFGNFBL(dataById2, cGHLOLKOIKH);
			}
			MODJOHAABAE dataById3 = LKPKEOCIFAI.LMLIPPNFPAE.GetDataById(cBJNHMPKKCN.MHNEDBJJAJC, ignoreEmpty: true);
			if (dataById3 != null)
			{
				hHKDFLPHHAJ = new NEIFOMEECMH();
				int cGHLOLKOIKH2 = (int)(num + dataById3.OCDBEMKEIPD);
				hHKDFLPHHAJ.PKBKGFGNFBL(dataById3, cGHLOLKOIKH2);
				hIOKPOJAHFK = !dataById3.NBMKMDOFFMI;
			}
			HLNADPBABED dataById4 = LKPKEOCIFAI.HGJKMAIPONL.GetDataById(cBJNHMPKKCN.MHNEDBJJAJC, ignoreEmpty: true);
			if (dataById4 != null)
			{
				hHKDFLPHHAJ = new JFACLGBDIKB();
				int cGHLOLKOIKH3 = (int)(num + dataById4.OCDBEMKEIPD);
				hHKDFLPHHAJ.PKBKGFGNFBL(dataById4, cGHLOLKOIKH3);
			}
			int num2 = (int)hHKDFLPHHAJ.AENAHKGIEBP;
			NCNLJOAEJGK jCMPGFFGENB = pJMCJFAEDFP.EFNOKNLJFLE((uint)cBJNHMPKKCN.ADGAEJOCILH);
			GEDOJPFMCMG gEDOJPFMCMG2 = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.OPBKGIGJJMN(jCMPGFFGENB);
			int lCHFINGILBK = 0;
			if (gEDOJPFMCMG2 != null)
			{
				lCHFINGILBK = gEDOJPFMCMG2.GDINNFLFIBD;
			}
			if (gEDOJPFMCMG2 is JLHMKBPLDGB kOGLKMKNMPB)
			{
				PJGKCCCGJAH(kOGLKMKNMPB);
			}
			HCNKHJLGEFJ.BGKLNCJJJPA mIOMIMFHMJI3 = new HCNKHJLGEFJ.BGKLNCJJJPA
			{
				ADGAEJOCILH = (uint)cBJNHMPKKCN.ADGAEJOCILH,
				DHGMFPJDFNG = cBJNHMPKKCN.MAFGBGEHLBJ.y,
				BGNGHDPGLFL = (uint)cBJNHMPKKCN.NAMCNIHPEPF,
				LLHOLOLDGHL = hHKDFLPHHAJ.IILPPJKCLIO,
				PMPAMOCPNCK = num2,
				DMLAAAJAFLL = hHKDFLPHHAJ,
				LCHFINGILBK = lCHFINGILBK,
				PEMCNNOPBDF = cBJNHMPKKCN.PEMCNNOPBDF,
				LBBLICNGNMG = cBJNHMPKKCN.LBBLICNGNMG,
				NJCNJDNDIDM = cBJNHMPKKCN.NJCNJDNDIDM,
				HIOKPOJAHFK = hIOKPOJAHFK
			};
			HCNKHJLGEFJ hCNKHJLGEFJ3 = new HCNKHJLGEFJ(PCBOCHMCEMI, AJFFIPEEMKH.AONMBFEKIDO, mIOMIMFHMJI3);
			JNPFOBLDLGF.Add(hCNKHJLGEFJ3);
			_ = PENPPFHAHML.PLIAKPIMEOB.PAPJDGEPNMB;
			_ = 34;
			if (num2 > 1)
			{
				NCNLJOAEJGK ePDAFDOFMNA = pJMCJFAEDFP.EFNOKNLJFLE((uint)cBJNHMPKKCN.ADGAEJOCILH);
				List<uint> list2 = new List<uint>(num2 * num2);
				OEOECJDKKGM.NLIHLIECCCH(ePDAFDOFMNA, hHKDFLPHHAJ.AENAHKGIEBP, list2);
				foreach (uint item in list2)
				{
					_ = item;
					if (!FCJNLCAOIJD.ContainsKey(cBJNHMPKKCN.ADGAEJOCILH))
					{
						FCJNLCAOIJD.Add(cBJNHMPKKCN.ADGAEJOCILH, hCNKHJLGEFJ3);
					}
				}
			}
			else if (!FCJNLCAOIJD.ContainsKey(cBJNHMPKKCN.ADGAEJOCILH))
			{
				FCJNLCAOIJD.Add(cBJNHMPKKCN.ADGAEJOCILH, hCNKHJLGEFJ3);
			}
		}
		KIBMOHCJPDD();
	}

	protected int GPBPHLNFCDL()
	{
		return PADIJJLGCGB.GCPLFBNLMMB((LNLPANGIKFA point) => point.IHCHOJFOAAJ > 0 && point.OJHDNPCFBLE);
	}

	protected void EDPMGNNJPON()
	{
		if (!KGMLDILJDOP())
		{
			return;
		}
		for (int i = 0; i < BFPLGMNJOLL.Count; i++)
		{
			foreach (LNLPANGIKFA item in NCLGCMHLNNA)
			{
				if (item.GLMHFKJLMDP != 0 && item.GLMHFKJLMDP == BFPLGMNJOLL.get_Item(i))
				{
					int num = HGDKNBLIDBL(i);
					item.FPGEFLMBLHH?.CNKAFOIPGLC(num + 1);
				}
			}
		}
	}

	private void CDOJIPPPGED(DNJBEJGCEKM IHIJNGMLPPK)
	{
		long num = (long)IHIJNGMLPPK.PGLIFEADPLM;
		foreach (LNLPANGIKFA item in NCLGCMHLNNA)
		{
			if (item.IHCHOJFOAAJ == num)
			{
				ILHILLEGCJP();
				break;
			}
		}
	}

	[CompilerGenerated]
	private void DHALLCBPEOP()
	{
		AJFFIPEEMKH.HDPPNBLHHMN.gameObject.SetActive(value: false);
		AEAKHGIFPJJ?.EKGIFIOJFDL();
		if (!PENPPFHAHML.LHOCMAKAKIC)
		{
			AJFFIPEEMKH.OELKHJOHFHK.gameObject.SetActive(value: true);
		}
		JNIFOMPDPED.OCGBNEPLMLC(FCOAIIHFEFJ);
		DCMHPJIHOIE = 0;
		if (PENPPFHAHML.LHOCMAKAKIC && FCOAIIHFEFJ == DMMKAGLKBOI.Robot)
		{
			GCIIHOAGMHH.OOBMAFNFHCM();
		}
		else if (FCOAIIHFEFJ == DMMKAGLKBOI.Assist)
		{
			HCLGHIJEOGA.OOBMAFNFHCM();
		}
		else
		{
			DGAFFKNNKAC.OOBMAFNFHCM();
		}
		MBJFPHMDDMG();
	}

	private void OJFGOFPCIBJ(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xCF*/;
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		HANOLEKNMAJ();
		HGHMODKHMHO();
	}

	protected void FJHDOAJHAKI(uint GLMHFKJLMDP)
	{
		if (LKHIDKIFKMH.Contains(GLMHFKJLMDP))
		{
			LKHIDKIFKMH.Remove(GLMHFKJLMDP);
		}
		else if (IIFDHNMOEKH.Contains(GLMHFKJLMDP))
		{
			IIFDHNMOEKH.Remove(GLMHFKJLMDP);
		}
		int count = BFPLGMNJOLL.Count;
		KPKKPEFPDAH();
		DJDNHFGGNPE(count);
		EDPMGNNJPON();
	}

	private void BJGJILIGLIG(object BPHHALPPCME)
	{
		HPOHLHLMFFA();
		GKCBDKNFKPI();
		CGBMGEDJEOK.BGDBJAEOCMN(1020197);
		Singleton<MessageSystemEx>.Instance.SendMessage(301087u, null, PENPPFHAHML.PLIAKPIMEOB.BJHIGAPDGBP);
		List<PHKICOOEBGF> list = OCEMPOPCBMH();
		NAFDJLFBKBI[] pFOPKNPOBIA = JPAPDACHEFJ.OPHCNFHPCBI.PFOPKNPOBIA;
		for (int i = 0; i < pFOPKNPOBIA.Length; i++)
		{
			_ = ref pFOPKNPOBIA[i];
		}
		PHKICOOEBGF[] mJBCLIGOCKL = list.ToArray();
		BJKCBLHBPGJ[] aPLHFKABIOE = HLIPGFECEOP().ToArray();
		if (Singleton<KMGAMKPNMOB>.Instance.KIPDHHFIKDG)
		{
			Singleton<KMGAMKPNMOB>.Instance.GHFAJMCKPAK(PENPPFHAHML.PLIAKPIMEOB, mJBCLIGOCKL, PENPPFHAHML.CFOJDPFLEFO);
			return;
		}
		if (PENPPFHAHML.CFOJDPFLEFO is NPJHBDMNFLC nPJHBDMNFLC)
		{
			nPJHBDMNFLC.MFENAKJBOEH(BFPLGMNJOLL, NLMFHHGAOLJ);
		}
		PENPPFHAHML.CFOJDPFLEFO.DJIOFOCGBIM(mJBCLIGOCKL, aPLHFKABIOE);
		JFDGPGHLCKL();
	}

	[CompilerGenerated]
	private void IFPKCOEHMCC(object BPHHALPPCME)
	{
		DGAFFKNNKAC.NHDMAFCHFIK(0, 0uL);
		IKEIIOLONAE(JMIBAFKJDJF: false, null);
		FCFOFBFAFKK.BEBHDFJHILB();
		OOBMAFNFHCM();
	}

	private void CEDMBJEDOJC()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(110015u, false);
		MDPLDGEEJGJ.DAIPNOIIEED();
		CGBMGEDJEOK.GIHGGCIHBLK(1020006);
	}

	private void MGBDKBNJDNI(string DDOGIJLNLHG)
	{
		Transform transform = UnityEngine.Object.Instantiate(AJFFIPEEMKH.AEPPAKJDOGI, AJFFIPEEMKH.JHENICPLJKJ);
		MBBPFKBDPLP.Add(transform);
		transform.gameObject.SetActive(value: true);
		(transform.GetComponent<LuaBindingNew>().JOKJKBCBJAG("mTxt_Des") as Text).text = DDOGIJLNLHG;
	}

	private void HLDHBODCHFK(DNJBEJGCEKM IHIJNGMLPPK)
	{
		bool flag = (bool)IHIJNGMLPPK.PGLIFEADPLM;
		MFAEDABLJDB.GLJLOJEAIJH.gameObject.SetActive(!flag);
		MFAEDABLJDB.AIHNOHMJAKL.gameObject.SetActive(!flag);
	}

	protected void KOPHAGHKFAF()
	{
		GHNIFNOJJHB = (uint)Singleton<JPNCPBHPNLA>.Instance.OAPOBINEPOO(PENPPFHAHML.PLIAKPIMEOB.BJHIGAPDGBP);
		if (GHNIFNOJJHB == 0)
		{
			GHNIFNOJJHB = LKPKEOCIFAI.HJEOEEHIBHG.LLMBNAOGNCL;
		}
		NHILNNOFDMP = Time.realtimeSinceStartup;
		MFAEDABLJDB.GLKJNOJDFKP.text = NJLJGIPKOMP.APGLGPIHFEF(GHNIFNOJJHB);
		MFAEDABLJDB.GLKJNOJDFKP.gameObject.SetActive(value: true);
		MFAEDABLJDB.GCOPNIOBIID.gameObject.SetActive(value: true);
		MFAEDABLJDB.CHKAIOMAMNE.gameObject.SetActive(value: false);
		MFAEDABLJDB.JPHOCBGJHFG.gameObject.SetActive(value: false);
		MFAEDABLJDB.ADOMAEMCLNP.interactable = false;
	}

	[CompilerGenerated]
	private void LBGCKENKEGL(int FBALCCPOKGO)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ < /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	private GameObject LALMJNKKOON(uint FMDKHDDMPLB, uint JNIMIONKABO, uint JFDBEBMJNEE)
	{
		DDHFNMNJJGP dDHFNMNJJGP = HOMJKCMHFCE.DMGLMKFNMCJ(FMDKHDDMPLB);
		GameObject gameObject = UnityEngine.Object.Instantiate(NHNEGIJAJOE, AJFFIPEEMKH.JHENICPLJKJ);
		BJELBPNBMGF.HFDJAMHIMAA<Text>(gameObject.transform, "Text_Description").text = JPKBLHJDOAI.MEKONCAOKFG(dDHFNMNJJGP.JNKJGPLPKNN);
		Transform transform = gameObject.transform.Find("GrpIcon/ImgOn");
		Transform transform2 = gameObject.transform.Find("GrpIcon/ImgOff");
		Transform transform3 = gameObject.transform.Find("GrpIcon/ImgOnHero");
		Transform transform4 = gameObject.transform.Find("GrpIcon/ImgOffHero");
		bool flag = Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB?.NBBFFJLIFIC ?? false;
		LHKFBABNPMG lHKFBABNPMG = OCLAPKFCICL(JNIMIONKABO, JFDBEBMJNEE, FMDKHDDMPLB);
		transform.gameObject.SetActive(lHKFBABNPMG == LHKFBABNPMG.State_Success && !flag);
		transform2.gameObject.SetActive((lHKFBABNPMG == LHKFBABNPMG.State_None) & flag);
		transform3.gameObject.SetActive((lHKFBABNPMG == LHKFBABNPMG.State_Success) & flag);
		transform4.gameObject.SetActive((lHKFBABNPMG == LHKFBABNPMG.State_None) & flag);
		LPIDKIAPINB.set_Item(FMDKHDDMPLB, gameObject);
		return gameObject;
	}

	private void KPPHOGAFFFP()
	{
		uint num = OFJNJLGNAPD;
		foreach (PLHPEFFEPIB item in IJFGAOLEKEH)
		{
			_ = item;
			HOLNOHDINGP(++num);
		}
		IJFGAOLEKEH.Clear();
	}

	private void LPNDGMOMJJE(int JFDBEBMJNEE)
	{
		GPCICNKGOPK CS_0024_003C_003E8__locals6 = new GPCICNKGOPK();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.index = JFDBEBMJNEE;
		RepeatedField<uint> repeatedField = LKPKEOCIFAI.CJBBBNEDPJE.JHMOBOJAIHA;
		if (CS_0024_003C_003E8__locals6.index < repeatedField.Count)
		{
			DLHAOHNLNBL dLHAOHNLNBL = new DLHAOHNLNBL();
			dLHAOHNLNBL.NIGNAOPNOIE = (int)repeatedField[CS_0024_003C_003E8__locals6.index];
			dLHAOHNLNBL.KOABBKGLIKA = () =>
			{
				CS_0024_003C_003E8__locals6._003C_003E4__this.LPNDGMOMJJE(CS_0024_003C_003E8__locals6.index + 1);
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIComGuideDialogV2PPT, dLHAOHNLNBL, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		}
	}

	public void HPOHLHLMFFA()
	{
		FCFOFBFAFKK.AGMFHEIEBCA();
		FCFOFBFAFKK.BEGOHHCILGN();
	}

	[CompilerGenerated]
	private void MJHAFFAEJEE(int NKDBMLMIMMC)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Read out of bounds.*/;
	}

	protected void GHFBIPNAGJM(bool LIGNLLAANKI)
	{
		GameRoot.Instance.ICHKGJAMJHP(LIGNLLAANKI);
		Singleton<BOKKNKBDPAP>.Instance.FPNPPHIPMGF(LIGNLLAANKI);
	}

	protected void DJDNHFGGNPE(int KPECFDKOPHE)
	{
		if (PDMGHJDLOIH == KPECFDKOPHE + 1)
		{
			PDMGHJDLOIH = (uint)(BFPLGMNJOLL.Count + 1);
		}
	}

	private unsafe void FFFANKEMEAA(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
		_ = null;
		/*Error near IL_0004: Read out of bounds.*/;
	}

	protected int LCFLJAHPIIJ()
	{
		return PADIJJLGCGB.GCPLFBNLMMB((LNLPANGIKFA point) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Not a type handle*/;
		});
	}

	public void JNNOAFAKNMC()
	{
		if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is FKMDMJMFIOE fKMDMJMFIOE)
		{
			Transform transform = AJFFIPEEMKH.KPKODJKAFCF.GHHMGPGKEBD(AJFFIPEEMKH.KPKODJKAFCF.transform);
			DEMMANMPFEL = new DHLNMDHPKLN(transform.gameObject, fKMDMJMFIOE.KPHCPDGPJBC, fKMDMJMFIOE.LMCKFHOGJDO, this);
		}
	}

	[CompilerGenerated]
	private void AMMFGFMHKCN(object BPNAMLNEDMJ)
	{
		Singleton<GNFEOOODKEA>.Instance.FLGPMIAJKBD();
		AGGDBANIFFB();
		if (Singleton<GNFEOOODKEA>.Instance.PLMNOHIAGJH != null)
		{
			EPPKOONGBKM?.HJKKGKCCJOE(Singleton<GNFEOOODKEA>.Instance.PLMNOHIAGJH);
		}
		PDOCNHDPILG.DLPJCGHFIBL(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(620039L).NHIJNFCHPLL));
		Singleton<MessageSystemEx>.Instance.SendMessage(718u, null);
		PPKLJGLDOHA?.ELMINAIGGCA();
	}

	[CompilerGenerated]
	private void CMEMBLMDEOC(object BPHHALPPCME)
	{
		DGAFFKNNKAC.OOBMAFNFHCM();
		if (PENPPFHAHML.LHOCMAKAKIC)
		{
			GCIIHOAGMHH.OOBMAFNFHCM();
		}
	}

	public void GNBKLDAPCFD<TState>(object LCHDHKPOFMB = null) where TState : global::LKIEDBJHDOG<KCNALCBOMGF>
	{
		if (LBFFHOGOJFC != null)
		{
			LBFFHOGOJFC.OBOONDNMPED<TState>(LCHDHKPOFMB);
		}
	}

	private void NJCJMHBCBNM(DNJBEJGCEKM IHIJNGMLPPK)
	{
		switch ((CBFJLDCOAAM)IHIJNGMLPPK.PGLIFEADPLM)
		{
		case CBFJLDCOAAM.AllClose:
			AJFFIPEEMKH.OMLEMBFFKGF.alpha = 0f;
			break;
		case CBFJLDCOAAM.AllOpen:
			AJFFIPEEMKH.OMLEMBFFKGF.alpha = 1f;
			break;
		}
	}

	private void EDENMMAHAEC(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (KGADIKBCIMD != null)
		{
			HOCNMPINABH(KGADIKBCIMD.IHCHOJFOAAJ, KGADIKBCIMD.FJLPDJOIEAI);
		}
	}

	private void DCMBONAGMFA()
	{
		if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is OFFJEHPJNCP)
		{
			int num = PENPPFHAHML.PLIAKPIMEOB.NLCEOGLCJCH;
			if (num == 25 || num == 28)
			{
				AJFFIPEEMKH.DEIFKDGAODP.gameObject.SetActive(value: false);
			}
			if (num == 25 && Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is JGMDPBACENB jGMDPBACENB)
			{
				AJFFIPEEMKH.JHENICPLJKJ.gameObject.SetActive(value: true);
				AJFFIPEEMKH.AEPPAKJDOGI.gameObject.SetActive(value: true);
				CHJMLOONCMJ dataById = LKPKEOCIFAI.OAFJBGCDHOD.GetDataById(jGMDPBACENB.PLIAKPIMEOB.IHCHOJFOAAJ);
				BJELBPNBMGF.HFDJAMHIMAA<Text>(AJFFIPEEMKH.AEPPAKJDOGI, "Text_Description").text = JPKBLHJDOAI.MEKONCAOKFG(dataById.MOBGCLOEIOB);
			}
		}
	}

	private bool HJFMENFKGKH(int GLMHFKJLMDP, out LNLPANGIKFA DCAPJGFNDFA)
	{
		foreach (LNLPANGIKFA item in NCLGCMHLNNA)
		{
			if (item.CPEAKGBLDIJ != 0)
			{
				HAGAKAADOFL dataById = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(item.CPEAKGBLDIJ);
				if (dataById != null && dataById.PMFHNCIIDAG == GLMHFKJLMDP)
				{
					DCAPJGFNDFA = item;
					return true;
				}
			}
		}
		DCAPJGFNDFA = null;
		return false;
	}

	public void CHOEGMDBAJE(GameObject BPNAMLNEDMJ)
	{
		Singleton<GNFEOOODKEA>.Instance.PHNMAENJAJD = !Singleton<GNFEOOODKEA>.Instance.PHNMAENJAJD;
		AJFFIPEEMKH.KGLJKBNANKC.KJKHOEOBEPE(Singleton<GNFEOOODKEA>.Instance.PHNMAENJAJD);
	}

	private void LAGDAEOMCEN()
	{
		AJFFIPEEMKH.OKFLJFIDGIM.SetTrigger(UIFadeOutHelper.FadeIn);
		if (AJFFIPEEMKH.LFGBCHKLDHE != null && AJFFIPEEMKH.LFGBCHKLDHE.gameObject != null)
		{
			LNCHIOOMOIC.FPNPPHIPMGF(JMIBAFKJDJF: true);
			AJFFIPEEMKH.LFGBCHKLDHE.gameObject.SetActive(value: false);
			AJFFIPEEMKH.LFGBCHKLDHE.gameObject.SetActive(value: true);
		}
		AJFFIPEEMKH.CKDHNCICONL.gameObject.SetActive(value: false);
		AJFFIPEEMKH.OKFLJFIDGIM.Play("Ani_EmbattlePanel_GrpPVPFleet_FadeIn", 1, 0f);
		PEHBNNDJCCI = false;
	}

	private void IAEBJPOPANG(object BPNAMLNEDMJ)
	{
		AJFFIPEEMKH.CKDHNCICONL.localScale = Vector3.zero;
		LNCHIOOMOIC?.FPNPPHIPMGF(JMIBAFKJDJF: false, CIDAKGLDAIF: false);
		AJFFIPEEMKH.AAKDDEJPNPE.KJKHOEOBEPE(JLDANEKNAAH: false);
		AJFFIPEEMKH.MHNKNGMIAHD.KJKHOEOBEPE(JLDANEKNAAH: false);
		AJFFIPEEMKH.HBPIKJMNGKL.KJKHOEOBEPE(JLDANEKNAAH: false);
		AJFFIPEEMKH.LLCNMDPJJDM.KJKHOEOBEPE(JLDANEKNAAH: false);
		AJFFIPEEMKH.GDPAECIKFNC.KJKHOEOBEPE(JLDANEKNAAH: false);
		AJFFIPEEMKH.IPHIJLCMACH.KJKHOEOBEPE(JLDANEKNAAH: false);
		AJFFIPEEMKH.DAHAFFKHEPB.KJKHOEOBEPE(JLDANEKNAAH: false);
		MLIFOHBGKOG?.KMLIDKFDKMI(LHAKAMMMCHM: true);
		Singleton<MessageSystemEx>.Instance.SendMessage(101224u, true);
		JFEAHELKNEP = null;
	}

	public bool MEBMBFDPAMO(int IHCHOJFOAAJ, LNLPANGIKFA DCAPJGFNDFA)
	{
		if (DCAPJGFNDFA.IHCHOJFOAAJ != IHCHOJFOAAJ)
		{
			int num = IHCHOJFOAAJ;
			HAGAKAADOFL dataById = LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(IHCHOJFOAAJ, ignoreEmpty: true);
			if (dataById != null)
			{
				num = (int)dataById.PMFHNCIIDAG;
			}
			return FOHIOFKJKEH(DCAPJGFNDFA.GLMHFKJLMDP, num);
		}
		return false;
	}

	private void BBEGHJDADEJ(int JFDBEBMJNEE, Transform DDOPNAPOLMD = null)
	{
		DGAFFKNNKAC.DDEIKODOIEO = JFDBEBMJNEE;
		switch (JFDBEBMJNEE)
		{
		case 0:
			HCMHFFBNNNK.PGDLMKBBNJK = ECELNMCINFH.Level;
			break;
		case 1:
			HCMHFFBNNNK.PGDLMKBBNJK = ECELNMCINFH.Rank;
			break;
		case 2:
			HCMHFFBNNNK.PGDLMKBBNJK = ECELNMCINFH.FightingCapacity;
			break;
		case 3:
			HCMHFFBNNNK.PGDLMKBBNJK = ECELNMCINFH.EndLessTowerPower;
			break;
		}
		if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is FKMDMJMFIOE)
		{
			PlayerPrefs.SetInt(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + "_EmbattleGunSortType", JFDBEBMJNEE);
		}
		int iPHIGCPAMGO = 82001;
		if (JFDBEBMJNEE < 2)
		{
			iPHIGCPAMGO = 82001 + JFDBEBMJNEE;
		}
		else
		{
			switch (JFDBEBMJNEE)
			{
			case 2:
				iPHIGCPAMGO = 82004;
				break;
			case 3:
				iPHIGCPAMGO = 597063;
				break;
			}
		}
		BDINMGKOCFC.text = HOMJKCMHFCE.OEFJKLGKDEC(iPHIGCPAMGO);
		DGAFFKNNKAC.OOBMAFNFHCM();
		GCIIHOAGMHH.OOBMAFNFHCM();
		LBAPPJGECKH(JMIBAFKJDJF: false);
	}

	protected void FGJBANIBOHB()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(101068u, PAMMLGKOFFF);
		Singleton<MessageSystemEx>.Instance.AddListener(101096u, HLDHBODCHFK);
		Singleton<MessageSystemEx>.Instance.AddListener(101108u, CGECMKLPJAO);
		Singleton<MessageSystemEx>.Instance.AddListener(101127u, HBKDEMBJCKA);
		Singleton<MessageSystemEx>.Instance.AddListener(101128u, CDOJIPPPGED);
		Singleton<MessageSystemEx>.Instance.AddListener(101130u, NEKMOILMFAF);
		Singleton<MessageSystemEx>.Instance.AddListener(101133u, AAKBCBAPGKI);
		Singleton<MessageSystemEx>.Instance.AddListener(101107u, AFBMNIFAKHH);
		Singleton<MessageSystemEx>.Instance.AddListener(101147u, ILJFFLGIKJH);
		Singleton<MessageSystemEx>.Instance.AddListener(101132u, EDENMMAHAEC);
		Singleton<MessageSystemEx>.Instance.AddListener(603u, FEBIEGJCHMO);
		Singleton<MessageSystemEx>.Instance.AddListener(101139u, FFFANKEMEAA);
		Singleton<MessageSystemEx>.Instance.AddListener(101155u, DAEICLCBOLF);
		Singleton<MessageSystemEx>.Instance.AddListener(101169u, NFHGPPHNOJD);
		Singleton<MessageSystemEx>.Instance.AddListener(301060u, NJCJMHBCBNM);
		Singleton<MessageSystemEx>.Instance.AddListener(300004u, FLGDKFABKJE);
		Singleton<MessageSystemEx>.Instance.AddListener(691u, OLHPEPKOHCE);
		Singleton<MessageSystemEx>.Instance.AddListener(1u, DCAEEHKGINO);
		Singleton<MessageSystemEx>.Instance.AddListener(662u, JAHMFIBICHF);
		Singleton<MessageSystemEx>.Instance.AddListener(661u, KFCLKGHOLGN);
		Singleton<MessageSystemEx>.Instance.AddListener(704u, PFCHHDNPAGG);
		Singleton<MessageSystemEx>.Instance.AddListener(705u, OJFGOFPCIBJ);
		Singleton<MessageSystemEx>.Instance.AddListener(211005u, GGHPEDIJCHD);
		Singleton<MessageSystemEx>.Instance.AddListener(28007u, ONLMLIEMKMG);
		Singleton<MessageSystemEx>.Instance.AddListener(718u, AJJDCDILILA);
		Singleton<MessageSystemEx>.Instance.AddListener(101213u, FFCOPMLBOHB);
		Singleton<MessageSystemEx>.Instance.AddListener(101214u, NCANIHPFKDN);
		Singleton<MessageSystemEx>.Instance.AddListener(101217u, NBALDLLLBFD);
		Singleton<MessageSystemEx>.Instance.AddListener(41u, NIFOIDENHAG);
	}

	private void JLKJBIMCOMK()
	{
		AJFFIPEEMKH.CELCJNLKPAD.onClick.AddListener(() =>
		{
			FCFOFBFAFKK.GNIONKMLMDA(MINOJGHKJKJ);
			LAPJKEEMGFK();
			OOBMAFNFHCM();
		});
		AJFFIPEEMKH.NMCOAEOMIOA.onClick.AddListener(() =>
		{
			FCFOFBFAFKK.AGMFHEIEBCA();
			OBAPLCGPDEO(MINOJGHKJKJ);
			LAPJKEEMGFK();
			OOBMAFNFHCM();
			if (FCOAIIHFEFJ == DMMKAGLKBOI.Gun)
			{
				DGAFFKNNKAC.EJIFEKBPJOB();
			}
			else if (FCOAIIHFEFJ == DMMKAGLKBOI.Robot)
			{
				GCIIHOAGMHH.EJIFEKBPJOB();
			}
			else if (FCOAIIHFEFJ == DMMKAGLKBOI.Assist)
			{
				HCLGHIJEOGA.EJIFEKBPJOB();
			}
			LFPLEHFHLGF();
		});
		AJFFIPEEMKH.LHOBHINFLFO.onClick.AddListener(() =>
		{
			LNLPANGIKFA lNLPANGIKFA = MKHLOGLFHHO(MINOJGHKJKJ);
			if (lNLPANGIKFA != null)
			{
				if (lNLPANGIKFA.OJHDNPCFBLE)
				{
					FCFOFBFAFKK.EBPEENFPNNM((uint)MINOJGHKJKJ, DLEKDEEIJFM);
				}
				else
				{
					FCFOFBFAFKK.EBPEENFPNNM((uint)MINOJGHKJKJ, KGADIKBCIMD);
				}
			}
			LAPJKEEMGFK();
			OOBMAFNFHCM();
		});
		AJFFIPEEMKH.OMBLGEKENFA.onClick.AddListener(() =>
		{
			LNCHIOOMOIC.BNMIMODLHDJ();
			FCFOFBFAFKK.BEBHDFJHILB();
			FCAACPEEILD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.35f, (object BPHHALPPCME) =>
			{
				LNCHIOOMOIC?.FPNPPHIPMGF(JMIBAFKJDJF: false);
				AJFFIPEEMKH?.CKDHNCICONL?.gameObject?.SetActive(value: true);
			});
			HOCNMPINABH(0, 0uL);
		});
		MHCKECCEIAH.KHEEFADOJEE(AJFFIPEEMKH.IIHMKDNGOAA.GetComponent<RectTransform>(), AJFFIPEEMKH.DGKEKEHNHIO as RectTransform, () =>
		{
			AJFFIPEEMKH.DGKEKEHNHIO.KJKHOEOBEPE(JLDANEKNAAH: false);
		});
		AJFFIPEEMKH.DMHBCKFNEGE?.onClick.AddListener(() =>
		{
			AJFFIPEEMKH.DGKEKEHNHIO.KJKHOEOBEPE(!AJFFIPEEMKH.DGKEKEHNHIO.gameObject.activeSelf);
		});
	}

	public void LCIMJKKIPFI()
	{
		foreach (LNLPANGIKFA item in NCLGCMHLNNA)
		{
			if (item.FPGEFLMBLHH != null)
			{
				item.FPGEFLMBLHH.OCJHPGDFPFE(IMBDBDFDNLH: false);
			}
		}
	}

	private void HNKICBOBBII()
	{
		BBMMHHGAKML.Clear();
		foreach (LNLPANGIKFA item in NCLGCMHLNNA)
		{
			if (!item.JLKKIELGBJL && !item.OJHDNPCFBLE && item.GLMHFKJLMDP > 0)
			{
				LNLPANGIKFA lNLPANGIKFA = new LNLPANGIKFA();
				lNLPANGIKFA.MIAONEDPMMA(item);
				lNLPANGIKFA.HBHJPAJAFIH = item.HBHJPAJAFIH;
				BBMMHHGAKML.Add(lNLPANGIKFA);
			}
		}
	}

	private void PNEKPJCKMJH(int JFDBEBMJNEE)
	{
		HCLGHIJEOGA.DDEIKODOIEO = JFDBEBMJNEE;
		switch (JFDBEBMJNEE)
		{
		case 0:
			HCMHFFBNNNK.PGDLMKBBNJK = ECELNMCINFH.Level;
			break;
		case 1:
			HCMHFFBNNNK.PGDLMKBBNJK = ECELNMCINFH.Rank;
			break;
		case 2:
			HCMHFFBNNNK.PGDLMKBBNJK = ECELNMCINFH.FightingCapacity;
			break;
		}
		int index = JEOPCBAFDCF(JFDBEBMJNEE, HJFDHILGBKO: false);
		Text text = KOCBACDOBDD.get_Item(index).transform.GetComponent<LuaBindingNew>().GMBACJEEACH<Text>("mText_SuitName");
		BDINMGKOCFC.text = text.text;
		HCLGHIJEOGA.OOBMAFNFHCM();
		LBAPPJGECKH(JMIBAFKJDJF: false);
	}

	public void CDNPGIGKBOA()
	{
		GAPAIJBGOLH.gameObject.SetActive(FCOAIIHFEFJ == DMMKAGLKBOI.Gun);
		JFLFGHLKDAO.gameObject.SetActive(FCOAIIHFEFJ == DMMKAGLKBOI.Robot);
		LDJCPEKIJFB.gameObject.SetActive(FCOAIIHFEFJ == DMMKAGLKBOI.Assist);
		int jFDBEBMJNEE = JEOPCBAFDCF(0, HJFDHILGBKO: true);
		if (FCOAIIHFEFJ == DMMKAGLKBOI.Gun)
		{
			BBEGHJDADEJ(jFDBEBMJNEE);
		}
		else if (FCOAIIHFEFJ == DMMKAGLKBOI.Robot)
		{
			KADJGPELNFE(jFDBEBMJNEE);
		}
		else if (FCOAIIHFEFJ == DMMKAGLKBOI.Assist)
		{
			PNEKPJCKMJH(jFDBEBMJNEE);
		}
	}
}
