using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using CommonFrameWork;
using GF2.Battle.Meta;
using GF2.Data;
using GF2.Message;
using LogEngine;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IMACBEIAMOK : KOOODOBOGBA.CEPFGOGEGON.AMMMICDLGBJ
{
	[Flags]
	public enum DPMHLJEOLEJ
	{
		None = 0,
		Panel = 1,
		Setting = Panel,
		ALL = Panel
	}

	public abstract class FHDDIPONMAM : global::LKIEDBJHDOG<GGBGFEBMBIA>
	{
		protected GGBGFEBMBIA JMEKFDBFBDE;

		protected IMACBEIAMOK JMCIPLKBBGP;

		[CompilerGenerated]
		private DPMHLJEOLEJ DOFHCHHOFCB__BackingField = DPMHLJEOLEJ.Panel;

		protected OGNDAJIEOHA IMGJCKONECM => Singleton<OGNDAJIEOHA>.Instance;

		public virtual DPMHLJEOLEJ JPGAJPAOPHC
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

		protected virtual void NADJLGBDPEA()
		{
		}

		public override void FAGHHFMMNLH(global::HNKLHDJFJJL<GGBGFEBMBIA> FFFGAJGEOLP)
		{
			JMEKFDBFBDE = FFFGAJGEOLP.GIHKAGKCKEL;
			JMCIPLKBBGP = JMEKFDBFBDE.GIHKAGKCKEL;
		}

		public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<GGBGFEBMBIA> FFFGAJGEOLP, global::LKIEDBJHDOG<GGBGFEBMBIA> PPDCFMMNJGJ)
		{
			base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
			if (IMGJCKONECM?.MFFEIOGHBEC != null)
			{
				IMGJCKONECM.MFFEIOGHBEC.HJKOMFCNEKL();
			}
		}

		public override void GDFIIIIBNKO(global::HNKLHDJFJJL<GGBGFEBMBIA> FFFGAJGEOLP, object LCHDHKPOFMB = null)
		{
			base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
			NADJLGBDPEA();
			JMCIPLKBBGP.JLJDOIEFPON((JPGAJPAOPHC & DPMHLJEOLEJ.Panel) == 0);
			JMCIPLKBBGP.HMJJDPGFBED((JPGAJPAOPHC & DPMHLJEOLEJ.Panel) == 0);
		}
	}

	public class ANKOGECLGJD : FHDDIPONMAM
	{
		protected override void NADJLGBDPEA()
		{
			JMEKFDBFBDE.LLEMICGKENB(0.5f, JMCIPLKBBGP.HFFOFCMHGFD.JGDGLFDAKPG, HHEHFGBJEKN: true);
			JMEKFDBFBDE.DLABKOKAJFO(LFIFFNBAGPJ.LeftStick, GMEFFMCOGAK, EEKJOGPGJKA, null, default, null, JMCIPLKBBGP.HFFOFCMHGFD.IKOFMILLEPL);
			JMEKFDBFBDE.GNPMEPJBKBM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Cancel, JOLABLNNLPK, JMCIPLKBBGP.HFFOFCMHGFD.IJLOMLMGDLK);
		}

		public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<GGBGFEBMBIA> FFFGAJGEOLP, global::LKIEDBJHDOG<GGBGFEBMBIA> PPDCFMMNJGJ)
		{
			IMACBEIAMOK jMCIPLKBBGP = JMCIPLKBBGP;
			if (jMCIPLKBBGP != null)
			{
				jMCIPLKBBGP.CIJODFPPDIP.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			IMACBEIAMOK jMCIPLKBBGP2 = JMCIPLKBBGP;
			if (jMCIPLKBBGP2 != null)
			{
				jMCIPLKBBGP2.KMBMIOGIADG.KJKHOEOBEPE(JLDANEKNAAH: true);
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(662u, 0);
			EIMBOHALOFP();
			base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
		}

		protected void EIMBOHALOFP()
		{
			_ = 4;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		}

		public override void GDFIIIIBNKO(global::HNKLHDJFJJL<GGBGFEBMBIA> FFFGAJGEOLP, object LCHDHKPOFMB = null)
		{
			base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
			JMCIPLKBBGP.CIJODFPPDIP.KJKHOEOBEPE(JLDANEKNAAH: false);
			JMCIPLKBBGP.KMBMIOGIADG.KJKHOEOBEPE(JLDANEKNAAH: false);
			Singleton<MessageSystemEx>.Instance.SendMessage(661u, 0);
		}

		protected unsafe void JOLABLNNLPK(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, object LCHDHKPOFMB)
		{
			//IL_0004: Invalid comparison between Unknown and I8
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((long)/*Error near IL_0006: Stack underflow*/ != ((long[])/*Error near IL_0004: Stack underflow*/)[(nint)(*(IntPtr*)(nint)/*Error near IL_0003: Stack underflow*/)])
			{
				/*Error: Invalid branch target*/;
			}
			*(_003F*)(nint)/*Error near IL_0008: Stack underflow*/ = /*Error near IL_0008: Stack underflow*/;
			if (*(long*)(nint)/*Error near IL_0009: Stack underflow*/ == 0L)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000c: Stack underflow*/ >= /*Error near IL_000c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 2;
			/*Error: End of method reached without returning.*/;
		}

		protected void GMEFFMCOGAK(Vector2 MAFGBGEHLBJ, object LCHDHKPOFMB)
		{
			_ = 4;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		}

		protected void EEKJOGPGJKA(Vector2 MAFGBGEHLBJ, object LCHDHKPOFMB)
		{
			_ = 5;
			/*Error near IL_0001: Unknown opcode: 0xE2*/;
		}
	}

	public class CKFBCDFNLNE : FHDDIPONMAM
	{
		public override void GDFIIIIBNKO(global::HNKLHDJFJJL<GGBGFEBMBIA> FFFGAJGEOLP, object LCHDHKPOFMB = null)
		{
			JMCIPLKBBGP.HDDIAKLCDEP.JBJPIHECIAB();
			base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
		}

		protected void MPBMHPAFNEA(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, object LCHDHKPOFMB)
		{
			JMCIPLKBBGP.HDDIAKLCDEP.ONKHFLMAMGE(OIFIACEEPBO: false);
		}

		protected override void NADJLGBDPEA()
		{
			JMEKFDBFBDE.GNPMEPJBKBM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Cancel, JOLABLNNLPK, JMCIPLKBBGP.HFFOFCMHGFD.EEHJIJJPPFG);
			JMEKFDBFBDE.GNPMEPJBKBM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_DPad_Left, FLBLAGLKJKF, JMCIPLKBBGP.HFFOFCMHGFD.OACLDFKGPNJ);
			JMEKFDBFBDE.GNPMEPJBKBM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_DPad_Right, MPBMHPAFNEA);
			JMEKFDBFBDE.GNPMEPJBKBM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_DPad_Horizontal, APBNLFBNEDI, JMCIPLKBBGP.HFFOFCMHGFD.FMGMHBBEBEN);
			JMCIPLKBBGP.HFFOFCMHGFD.OACLDFKGPNJ.HACMGHNIMIE(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_DPad_Horizontal, JBDIMCDFCIE: true);
		}

		protected unsafe void JOLABLNNLPK(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, object LCHDHKPOFMB)
		{
			//IL_0004: Invalid comparison between Unknown and I8
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((long)/*Error near IL_0006: Stack underflow*/ != ((long[])/*Error near IL_0004: Stack underflow*/)[(nint)(*(IntPtr*)(nint)/*Error near IL_0003: Stack underflow*/)])
			{
				/*Error: Invalid branch target*/;
			}
			*(_003F*)(nint)/*Error near IL_0008: Stack underflow*/ = /*Error near IL_0008: Stack underflow*/;
			if (*(long*)(nint)/*Error near IL_0009: Stack underflow*/ == 0L)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000c: Stack underflow*/ >= /*Error near IL_000c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 2;
			/*Error: End of method reached without returning.*/;
		}

		public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<GGBGFEBMBIA> FFFGAJGEOLP, global::LKIEDBJHDOG<GGBGFEBMBIA> PPDCFMMNJGJ)
		{
			JMCIPLKBBGP?.HDDIAKLCDEP?.NIMMFFKABHD();
			base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
		}

		protected void FLBLAGLKJKF(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, object LCHDHKPOFMB)
		{
			JMCIPLKBBGP.HDDIAKLCDEP.ONKHFLMAMGE(OIFIACEEPBO: true);
		}

		protected void APBNLFBNEDI(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, object LCHDHKPOFMB)
		{
		}
	}

	public class NIDIJPMEALL : FHDDIPONMAM
	{
	}

	public class BGDINOOKMHM : FHDDIPONMAM
	{
		public override void GDFIIIIBNKO(global::HNKLHDJFJJL<GGBGFEBMBIA> FFFGAJGEOLP, object LCHDHKPOFMB = null)
		{
			base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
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
				if (((uint)num & (flag ? 1u : 0u)) == 0)
				{
					goto IL_009a;
				}
			}
			if (JMCIPLKBBGP.GNOIKLMHKHD.CICFIDPHPJN.ECFELMAMLBL.gameObject.activeSelf)
			{
				JMCIPLKBBGP.GNOIKLMHKHD.CICFIDPHPJN.CANKABCMHCI.IIAIDHOLOLB(FDCJJFFPCJJ: true);
				JMCIPLKBBGP.GNOIKLMHKHD.CICFIDPHPJN.CANKABCMHCI.JHPBPHNNDNB();
			}
			else
			{
				JMCIPLKBBGP.GNOIKLMHKHD.CICFIDPHPJN.MAABKLNOJHE.IIAIDHOLOLB(FDCJJFFPCJJ: true);
			}
			goto IL_009a;
			IL_009a:
			Singleton<MessageSystemEx>.Instance.AddListener(110016u, JHBFACPOPCC);
		}

		public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<GGBGFEBMBIA> FFFGAJGEOLP, global::LKIEDBJHDOG<GGBGFEBMBIA> PPDCFMMNJGJ)
		{
			Singleton<MessageSystemEx>.Instance.RemoveListener(110016u, JHBFACPOPCC);
			if (JMCIPLKBBGP?.GNOIKLMHKHD?.CICFIDPHPJN?.CANKABCMHCI != null)
			{
				GFPSNavigableGrid cANKABCMHCI = JMCIPLKBBGP.GNOIKLMHKHD.CICFIDPHPJN.CANKABCMHCI;
				cANKABCMHCI.IIAIDHOLOLB(FDCJJFFPCJJ: false);
				cANKABCMHCI.EBIKHOOHOCH();
				cANKABCMHCI.ILLIIPANEOH();
			}
			JMCIPLKBBGP?.GNOIKLMHKHD?.CICFIDPHPJN?.MAABKLNOJHE?.IIAIDHOLOLB(FDCJJFFPCJJ: false);
			base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
		}

		protected void JOLABLNNLPK(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, object LCHDHKPOFMB)
		{
			JMEKFDBFBDE.AAHMMNAAPOM<NIDIJPMEALL>();
			JMCIPLKBBGP?.GNOIKLMHKHD?.CICFIDPHPJN?.IAGEGINOOBB?.onClick.Invoke();
		}

		private void JHBFACPOPCC(DNJBEJGCEKM IHIJNGMLPPK)
		{
			if ((bool)IHIJNGMLPPK.PGLIFEADPLM)
			{
				JMEKFDBFBDE.AAHMMNAAPOM<DAGFMEGMIGO>();
			}
		}

		protected override void NADJLGBDPEA()
		{
			JMEKFDBFBDE.GNPMEPJBKBM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Cancel, JOLABLNNLPK, JMCIPLKBBGP.GNOIKLMHKHD.CICFIDPHPJN.MMAJLGKFDCO);
		}
	}

	public class DAGFMEGMIGO : FHDDIPONMAM
	{
		public override void GDFIIIIBNKO(global::HNKLHDJFJJL<GGBGFEBMBIA> FFFGAJGEOLP, object LCHDHKPOFMB = null)
		{
			Singleton<MessageSystemEx>.Instance.AddListener(110016u, JHBFACPOPCC);
			base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
		}

		private void JHBFACPOPCC(DNJBEJGCEKM IHIJNGMLPPK)
		{
			if (!(bool)IHIJNGMLPPK.PGLIFEADPLM)
			{
				JMEKFDBFBDE.AAHMMNAAPOM<BGDINOOKMHM>(false);
			}
		}

		public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<GGBGFEBMBIA> FFFGAJGEOLP, global::LKIEDBJHDOG<GGBGFEBMBIA> PPDCFMMNJGJ)
		{
			Singleton<MessageSystemEx>.Instance.RemoveListener(110016u, JHBFACPOPCC);
			base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
		}
	}

	public class KPJNBPIFBJK : FHDDIPONMAM
	{
		protected override void NADJLGBDPEA()
		{
			JMEKFDBFBDE.GNPMEPJBKBM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Cancel, JOLABLNNLPK, JMCIPLKBBGP.HFFOFCMHGFD.EEHJIJJPPFG);
			JMEKFDBFBDE.GNPMEPJBKBM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_DPad_Left, FLBLAGLKJKF);
			JMEKFDBFBDE.GNPMEPJBKBM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_DPad_Right, MPBMHPAFNEA);
			JMEKFDBFBDE.LLEMICGKENB();
		}

		protected void FLBLAGLKJKF(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, object LCHDHKPOFMB)
		{
			JMCIPLKBBGP.GHJINGEHKHC.DGHGPCIELHH(OIFIACEEPBO: true);
			JMEKFDBFBDE.AAHMMNAAPOM<KPJNBPIFBJK>();
		}

		protected unsafe void JOLABLNNLPK(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, object LCHDHKPOFMB)
		{
			//IL_0004: Invalid comparison between Unknown and I8
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((long)/*Error near IL_0006: Stack underflow*/ != ((long[])/*Error near IL_0004: Stack underflow*/)[(nint)(*(IntPtr*)(nint)/*Error near IL_0003: Stack underflow*/)])
			{
				/*Error: Invalid branch target*/;
			}
			*(_003F*)(nint)/*Error near IL_0008: Stack underflow*/ = /*Error near IL_0008: Stack underflow*/;
			if (*(long*)(nint)/*Error near IL_0009: Stack underflow*/ == 0L)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000c: Stack underflow*/ >= /*Error near IL_000c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 2;
			/*Error: End of method reached without returning.*/;
		}

		protected void MPBMHPAFNEA(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, object LCHDHKPOFMB)
		{
			JMCIPLKBBGP.GHJINGEHKHC.DGHGPCIELHH(OIFIACEEPBO: false);
			JMEKFDBFBDE.AAHMMNAAPOM<KPJNBPIFBJK>();
		}

		public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<GGBGFEBMBIA> FFFGAJGEOLP, global::LKIEDBJHDOG<GGBGFEBMBIA> PPDCFMMNJGJ)
		{
			JMCIPLKBBGP?.GHJINGEHKHC?.PCOPAGIGOFD(LHAKAMMMCHM: false);
			base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
		}

		public override void GDFIIIIBNKO(global::HNKLHDJFJJL<GGBGFEBMBIA> FFFGAJGEOLP, object LCHDHKPOFMB = null)
		{
			JMCIPLKBBGP.GHJINGEHKHC.PCOPAGIGOFD(LHAKAMMMCHM: true);
			base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
		}
	}

	public class LGOHPFNGJNI : FHDDIPONMAM
	{
		public override void GDFIIIIBNKO(global::HNKLHDJFJJL<GGBGFEBMBIA> FFFGAJGEOLP, object LCHDHKPOFMB = null)
		{
			JMCIPLKBBGP.GHJINGEHKHC.JBJPIHECIAB();
			base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
		}

		protected void MPBMHPAFNEA(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, object LCHDHKPOFMB)
		{
			JMCIPLKBBGP.GHJINGEHKHC.ONKHFLMAMGE(OIFIACEEPBO: false);
		}

		protected unsafe void JOLABLNNLPK(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, object LCHDHKPOFMB)
		{
			//IL_0004: Invalid comparison between Unknown and I8
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((long)/*Error near IL_0006: Stack underflow*/ != ((long[])/*Error near IL_0004: Stack underflow*/)[(nint)(*(IntPtr*)(nint)/*Error near IL_0003: Stack underflow*/)])
			{
				/*Error: Invalid branch target*/;
			}
			*(_003F*)(nint)/*Error near IL_0008: Stack underflow*/ = /*Error near IL_0008: Stack underflow*/;
			if (*(long*)(nint)/*Error near IL_0009: Stack underflow*/ == 0L)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000c: Stack underflow*/ >= /*Error near IL_000c: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 2;
			/*Error: End of method reached without returning.*/;
		}

		protected override void NADJLGBDPEA()
		{
			JMEKFDBFBDE.GNPMEPJBKBM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_Cancel, JOLABLNNLPK, JMCIPLKBBGP.HFFOFCMHGFD.EEHJIJJPPFG);
			JMEKFDBFBDE.GNPMEPJBKBM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_DPad_Left, FLBLAGLKJKF, JMCIPLKBBGP.HFFOFCMHGFD.OACLDFKGPNJ);
			JMEKFDBFBDE.GNPMEPJBKBM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_DPad_Right, MPBMHPAFNEA);
			JMEKFDBFBDE.GNPMEPJBKBM(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_DPad_Horizontal, APBNLFBNEDI, JMCIPLKBBGP.HFFOFCMHGFD.FMGMHBBEBEN);
			JMCIPLKBBGP.HFFOFCMHGFD.FMGMHBBEBEN.HACMGHNIMIE(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_DPad_Horizontal, JBDIMCDFCIE: true);
		}

		public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<GGBGFEBMBIA> FFFGAJGEOLP, global::LKIEDBJHDOG<GGBGFEBMBIA> PPDCFMMNJGJ)
		{
			JMCIPLKBBGP?.GHJINGEHKHC?.NIMMFFKABHD();
			base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
		}

		protected void FLBLAGLKJKF(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, object LCHDHKPOFMB)
		{
			JMCIPLKBBGP.GHJINGEHKHC.ONKHFLMAMGE(OIFIACEEPBO: true);
		}

		protected void APBNLFBNEDI(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, object LCHDHKPOFMB)
		{
		}
	}

	public abstract class GGBGFEBMBIA : global::LKIEDBJHDOG<IMACBEIAMOK>
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct LAMAEJABKEE
		{
			public bool ignoreSameSkill;

			public KKLFNLOPMHB tempCastInfo;

			public GGBGFEBMBIA _003C_003E4__this;

			public bool isSpeChargeSkill;

			public bool isSpeChargeCurSelectChanged;
		}

		[CompilerGenerated]
		private DPMHLJEOLEJ DOFHCHHOFCB__BackingField;

		[CompilerGenerated]
		private bool PCOONIJAHLJ__BackingField;

		protected IMACBEIAMOK OGAHJJLDFAI;

		protected global::KNKMJFCBJNF<IMACBEIAMOK> INEKKKBCCKI;

		protected HBJELOBGBJN AJFFIPEEMKH;

		public KKLFNLOPMHB PIHGHGCMMEA;

		[CompilerGenerated]
		private bool GBAIFFPJCBL__BackingField = true;

		protected CombatCameraController OOECIJINFKN;

		[CompilerGenerated]
		private bool MBPILIPOELK__BackingField;

		public uint CBNFIGPGPBK;

		private bool KGMJHOJOHMM = true;

		[CompilerGenerated]
		private bool JEPEGGDEANF__BackingField;

		private global::HNKLHDJFJJL<GGBGFEBMBIA> DACIMCBEFAL;

		private List<long> BFIGFLGGDOP = new List<long>();

		private static bool[] HLBOPCMDKFN = new bool[29];

		private static bool[] KFACBLPAGMJ = new bool[8];

		public virtual DPMHLJEOLEJ JPGAJPAOPHC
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

		public virtual bool JCKFPIOEBJI
		{
			[CompilerGenerated]
			get
			{
				return PCOONIJAHLJ__BackingField;
			}
			[CompilerGenerated]
			protected set
			{
				PCOONIJAHLJ__BackingField = value;
			}
		}

		public IMACBEIAMOK GIHKAGKCKEL => OGAHJJLDFAI;

		private KMPMBPGNKBN LBPMHODEKFN => IMGJCKONECM.MFFEIOGHBEC;

		protected OGNDAJIEOHA IMGJCKONECM => Singleton<OGNDAJIEOHA>.Instance;

		public bool IIFAFKAHEGO
		{
			[CompilerGenerated]
			get
			{
				return GBAIFFPJCBL__BackingField;
			}
			[CompilerGenerated]
			protected set
			{
				GBAIFFPJCBL__BackingField = value;
			}
		}

		public bool BEMLBKEDNLD
		{
			[CompilerGenerated]
			get
			{
				return MBPILIPOELK__BackingField;
			}
			[CompilerGenerated]
			protected set
			{
				MBPILIPOELK__BackingField = value;
			}
		}

		public virtual bool PBGMBLADPAK
		{
			[CompilerGenerated]
			get
			{
				return JEPEGGDEANF__BackingField;
			}
			[CompilerGenerated]
			protected set
			{
				JEPEGGDEANF__BackingField = value;
			}
		}

		protected virtual bool JKIHHLMIJLD(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
		{
			OGAHJJLDFAI.KENCNNBIKJC();
			return true;
		}

		protected void DIDAICHPOHG()
		{
			_ = 4;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		}

		protected bool LINJLOPICAP(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
		{
			if (!(FFFGAJGEOLP.LNIBOOHEIAD is IINJNLJECNL) && !(FFFGAJGEOLP.LNIBOOHEIAD is DICHJMGCDNK) && !(FFFGAJGEOLP.LNIBOOHEIAD is BFECGACOIKI) && !(FFFGAJGEOLP.LNIBOOHEIAD is PKMJLECFNPM))
			{
				OBOONDNMPED<IINJNLJECNL>();
			}
			return true;
		}

		public void HDFOBHCJJOI(NCNLJOAEJGK AHPBDLGGLLM, bool ALLDNCIAOMD = false, bool BPEPMPBCMNJ = false)
		{
			if (IIFAFKAHEGO && (AHPBDLGGLLM == null || IMGJCKONECM.JEGKFCOOABH == null || AHPBDLGGLLM.GPNEDNDNELJ != IMGJCKONECM.JEGKFCOOABH.GPNEDNDNELJ || BPEPMPBCMNJ))
			{
				PJMCJFAEDFP pJMCJFAEDFP = IMGJCKONECM.IMGJCKONECM.JINMJKMEGOE.HEKPCLACADD(AHPBDLGGLLM);
				if (AHPBDLGGLLM == null || pJMCJFAEDFP == null || !pJMCJFAEDFP.NDINPIDCIKK(AHPBDLGGLLM) || !pJMCJFAEDFP.BJLHJLFKMMM(AHPBDLGGLLM))
				{
					GALBCODFEAH();
					return;
				}
				PJDEEKNPBMF();
				IMGJCKONECM.JEGKFCOOABH = AHPBDLGGLLM;
				Singleton<BACPBJAAMDE>.Instance.INOMJMFDGCF(AHPBDLGGLLM);
				bool mANFJCJADFL = FBMOFCNJCPN(AHPBDLGGLLM);
				MICMCMKDNJO(AHPBDLGGLLM, mANFJCJADFL);
				JEPEGFPENLP(AHPBDLGGLLM, ALLDNCIAOMD);
				Singleton<MessageSystemEx>.Instance.SendMessage(101216u, AHPBDLGGLLM.GPNEDNDNELJ);
				LoggerHelper.Info($"[Tutorial] SelectGrid  Id:{AHPBDLGGLLM.GPNEDNDNELJ}  GridPoint:{AHPBDLGGLLM}  CurFocusModelCode:{Singleton<OGNDAJIEOHA>.Instance.MPENGFBMNJI?.MPFHIJHNEIP}  CurFocusPrefabName:{Singleton<OGNDAJIEOHA>.Instance.MPENGFBMNJI?.AEMIODFJKKJ?.JLJJLHALGAD?.name}  FrameCount:{Time.frameCount}");
			}
		}

		protected virtual bool LKBLNBOGICP(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
		{
			EMKPGLBFOED.CFFHPHLMJFF("UIStateBase OnTurnStart Enter");
			if (INEKKKBCCKI.LNIBOOHEIAD is BFECGACOIKI)
			{
				return true;
			}
			OGNDAJIEOHA oGNDAJIEOHA = IMGJCKONECM;
			StageSide stageSide = (CABDKIHGEDP.NKFPKIKGMLE ? oGNDAJIEOHA.GBMIEDHBDOM : oGNDAJIEOHA.PLPMIMIMGCB);
			bool flag = IMGJCKONECM.DPCHHDNPKLJ(stageSide);
			if (oGNDAJIEOHA.GBMIEDHBDOM == oGNDAJIEOHA.PLPMIMIMGCB)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(20u, stageSide, flag);
			}
			if (INEKKKBCCKI.LNIBOOHEIAD is PKMJLECFNPM)
			{
				return true;
			}
			if (INEKKKBCCKI.LNIBOOHEIAD is BFECGACOIKI)
			{
				return true;
			}
			if (IMGJCKONECM.NPKHNPLPEAI)
			{
				OBOONDNMPED<DICHJMGCDNK>();
				return true;
			}
			if (INEKKKBCCKI.LNIBOOHEIAD is FKPKKHOPJAB)
			{
				return true;
			}
			if (IMGJCKONECM.FLELAEACHCH == 1 && IMGJCKONECM.PLIAKPIMEOB.EGFFKCGHKKG != "")
			{
				if (DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.InDzBattle))
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(221053u, null);
				}
				OBOONDNMPED<FAEAPMFPLHK>();
				return true;
			}
			if (Singleton<OGNDAJIEOHA>.Instance.OEOKGIFEJKG > 0)
			{
				OBOONDNMPED<FAEAPMFPLHK>();
				return true;
			}
			GEDOJPFMCMG gEDOJPFMCMG = oGNDAJIEOHA.BIMCLOHHBJJ();
			if (gEDOJPFMCMG != null)
			{
				oGNDAJIEOHA.JONCJHGAKLE = gEDOJPFMCMG;
				oGNDAJIEOHA.MPENGFBMNJI = gEDOJPFMCMG;
				if (IMGJCKONECM.LJPIBCIJCKJ() != OGNDAJIEOHA.NNBHOMELDPG.Nothing)
				{
					return true;
				}
				NLJMIDDLAFP nLJMIDDLAFP = Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB;
				if (Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.MCDPOOHIEMG() && nLJMIDDLAFP is MGANEMELNOE { BAKKJGKEHDM: not null } mGANEMELNOE && mGANEMELNOE.BAKKJGKEHDM.HMDCJDJBCCK)
				{
					GLJBMJHEEPD();
				}
				else if (AMBOOHAJMAI(gEDOJPFMCMG))
				{
					GALBCODFEAH();
					GLJBMJHEEPD();
				}
				if (Singleton<OGNDAJIEOHA>.Instance.OEOKGIFEJKG == 0)
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(221003u, oGNDAJIEOHA.JONCJHGAKLE, gEDOJPFMCMG);
				}
			}
			else
			{
				OBOONDNMPED<IINJNLJECNL>();
			}
			EMKPGLBFOED.CFFHPHLMJFF($"UIStateBase OnTurnStart Exit, 是否有选中的角色:{Singleton<OGNDAJIEOHA>.Instance.MPENGFBMNJI != null}");
			return true;
		}

		public void AAHMMNAAPOM(Type EPNADLJEHFK, object LCHDHKPOFMB = null)
		{
			if (!typeof(NIDIJPMEALL).IsAssignableFrom(EPNADLJEHFK))
			{
				LBPMHODEKFN.HJKOMFCNEKL();
			}
			DACIMCBEFAL.OBOONDNMPED(EPNADLJEHFK, LCHDHKPOFMB);
			if (typeof(NIDIJPMEALL).IsAssignableFrom(EPNADLJEHFK))
			{
				NADJLGBDPEA();
				OGAHJJLDFAI.JLJDOIEFPON((JPGAJPAOPHC & DPMHLJEOLEJ.Panel) == 0);
				OGAHJJLDFAI.HMJJDPGFBED((JPGAJPAOPHC & DPMHLJEOLEJ.Panel) == 0);
			}
		}

		protected bool HNNMGBEJPFD(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
		{
			if (FFFGAJGEOLP.LNIBOOHEIAD is IINJNLJECNL && !Singleton<OGNDAJIEOHA>.Instance.PHPILMBAHHK)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(5001214u, null, false);
			}
			return true;
		}

		protected void OBLFJLMNIND(params ABMFGNDBCDL[] LECHDEFBAAJ)
		{
			int num = 29;
			for (int i = 0; i < num; i++)
			{
				HLBOPCMDKFN[i] = false;
			}
			for (int j = 0; j < LECHDEFBAAJ.Length; j++)
			{
				int num2 = (int)LECHDEFBAAJ[j];
				HLBOPCMDKFN[num2] = true;
			}
			for (int k = 0; k < num; k++)
			{
				OGAHJJLDFAI.PJPAMCPPEJA((ABMFGNDBCDL)k, HLBOPCMDKFN[k]);
			}
		}

		public void CFCIGCDHLDO(List<AIAGOOCEMLG> LJPILMOAKLI)
		{
			if (LJPILMOAKLI == null)
			{
				return;
			}
			foreach (AIAGOOCEMLG item in LJPILMOAKLI)
			{
				ELNBFNLJBJE dataById = LKPKEOCIFAI.IHHKGJNKFLP.GetDataById(item.LFFPHGGMAKG);
				List<uint> list = new List<uint>(item.FPLDOGAHHJO.Count);
				foreach (uint item2 in item.FPLDOGAHHJO)
				{
					list.Add(item2);
				}
				Singleton<BACPBJAAMDE>.Instance.IKKIMDEOMJF(list, dataById.PIFCIBHINIF);
			}
		}

		protected GEDOJPFMCMG IDGHBMPFMMN(NCNLJOAEJGK AHPBDLGGLLM, Vector2 CDNBFBNDOAL)
		{
			GEDOJPFMCMG gEDOJPFMCMG = KFGOKKLHHBE(AHPBDLGGLLM);
			if (gEDOJPFMCMG == null)
			{
				gEDOJPFMCMG = KOFIJFHFGCO(CDNBFBNDOAL);
			}
			return GEMPHNGNKNJ(gEDOJPFMCMG);
		}

		protected bool CAIIBMFCNHO()
		{
			if (OOECIJINFKN != null)
			{
				OOECIJINFKN.ABDJHMBFMBN(NMBFAHLNFFF: false);
			}
			return true;
		}

		protected bool GKFFAPOOCAE(NCNLJOAEJGK AHPBDLGGLLM, Vector2 CDNBFBNDOAL)
		{
			HCMEGELGGDA hCMEGELGGDA = KAGCIGNCNAO(AHPBDLGGLLM);
			if (hCMEGELGGDA != null && !hCMEGELGGDA.BOJNNPENBGF.DNNMGNFMNJB)
			{
				BGNNJEKBEJL bGNNJEKBEJL = IMGJCKONECM.IMGJCKONECM.NKGFNBPBCGI<BGNNJEKBEJL>();
				if (bGNNJEKBEJL != null && bGNNJEKBEJL.HIHGMJKGBID(AHPBDLGGLLM.GPNEDNDNELJ) == hCMEGELGGDA.GPNEDNDNELJ)
				{
					return true;
				}
			}
			return false;
		}

		protected bool GPDPBNEBMDH(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
		{
			POPCJDFNNHP();
			return true;
		}

		private bool BDJFFALLIJP(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
		{
			if (Singleton<OGNDAJIEOHA>.Instance.AJNIFEDJPCL)
			{
				Singleton<OGNDAJIEOHA>.Instance.AJNIFEDJPCL = false;
				HCMEGELGGDA item = KLEKEKBHFIK as HCMEGELGGDA;
				(int, GEDOJPFMCMG) tuple = (Singleton<OGNDAJIEOHA>.Instance.NHHOLJNHJHG, item);
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIBattleEvacuateDialog, tuple);
			}
			return true;
		}

		protected void CBHAHHDDDAJ(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, object LCHDHKPOFMB)
		{
			OGAHJJLDFAI.GHJINGEHKHC.LOHCPNIDDDA.onClick?.Invoke();
			OGAHJJLDFAI.GHJINGEHKHC.EANKDCDFJAI.onClick?.Invoke();
			NCNLJOAEJGK nCNLJOAEJGK = Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE?.BHHDFGNPJGE;
			float eOKNOOMLGOK = (float)LKPKEOCIFAI.CAHFMCNKGKL.GHJPKINJJJB[0];
			float fMPEEBGGHIL = (float)LKPKEOCIFAI.CAHFMCNKGKL.GHJPKINJJJB[1];
			if (nCNLJOAEJGK != null && !LAPHFPGPNCG.POBNCHMKFBM(nCNLJOAEJGK, NKKIJGDCLGA.NKAPEHMHMDB, eOKNOOMLGOK, fMPEEBGGHIL))
			{
				Vector3 vector = nCNLJOAEJGK.DNDDFBCEICN;
				Singleton<MessageSystemEx>.Instance.SendMessage(110018u, vector, (float)LKPKEOCIFAI.CAHFMCNKGKL.NACHECBLMME);
			}
		}

		private void APOINJEOBOP()
		{
			_ = 6;
			/*Error near IL_0001: Unknown opcode: 0xE1*/;
		}

		public bool POFGHDDADCI(ABMFGNDBCDL EKIPFPJIFGD)
		{
			if ((int)EKIPFPJIFGD < HLBOPCMDKFN.Length)
			{
				return HLBOPCMDKFN[(int)EKIPFPJIFGD];
			}
			return false;
		}

		private void BMACJLFHGJJ(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, object LCHDHKPOFMB)
		{
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Invalid metadata token for ldtoken instruction.*/;
		}

		protected void GCCEGALNOJC(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, object LCHDHKPOFMB)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(5001229u, (bool)LCHDHKPOFMB);
			if (IMGJCKONECM.MPENGFBMNJI != null)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(221003u, IMGJCKONECM.MPENGFBMNJI, IMGJCKONECM.MPENGFBMNJI);
			}
		}

		protected void ALJEALLLOAJ()
		{
			GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(IMGJCKONECM.IMHKCEKGNAG);
			if (gEDOJPFMCMG is HDNNIADDKFP)
			{
				PDOCNHDPILG.CBBIHBMBHCF(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(6081)));
				return;
			}
			string arg = string.Empty;
			if (gEDOJPFMCMG != null && !gEDOJPFMCMG.LADOMFNPHAO)
			{
				arg = gEDOJPFMCMG.BOJNNPENBGF.HEAKDELLBPK;
			}
			else
			{
				UnityEngine.Debug.LogError($"无法找到额外行动角色{IMGJCKONECM.IMHKCEKGNAG}");
			}
			PDOCNHDPILG.CBBIHBMBHCF(string.Format(HOMJKCMHFCE.OEFJKLGKDEC(80329), arg));
			if (gEDOJPFMCMG != null && gEDOJPFMCMG.BNFMIPDHKBK == Singleton<OGNDAJIEOHA>.Instance.OEOKGIFEJKG)
			{
				EPOCNOHJOPB();
			}
		}

		protected virtual bool ICFKFGAKEAD(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
		{
			if (IMGJCKONECM.JONCJHGAKLE is MJDGGFCLNLM)
			{
				OBOONDNMPED<JONHHFIIGDD>();
			}
			else if (Singleton<OGNDAJIEOHA>.Instance.MPENGFBMNJI != null)
			{
				OGAHJJLDFAI.GLCFOBMHEFO(JMIBAFKJDJF: true, IMGJCKONECM.MPENGFBMNJI);
			}
			return true;
		}

		protected bool LIAKDJJODKA(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
		{
			bool gNNMPHMIFFF = (bool)KLEKEKBHFIK;
			FBJAHJNGOCJ(gNNMPHMIFFF);
			return true;
		}

		protected bool OHKFDNCFFHG(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
		{
			GameObject gameObject = (GameObject)KLEKEKBHFIK;
			if (gameObject == null)
			{
				return false;
			}
			Singleton<BACPBJAAMDE>.Instance.LDGNKIPCFLF(gameObject.transform, NMBFAHLNFFF: false);
			return true;
		}

		protected void GLJBMJHEEPD()
		{
			if (Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE is HDNNIADDKFP)
			{
				OBOONDNMPED<FAEAPMFPLHK>();
				IMGJCKONECM.GIPAOGEONLP = true;
			}
			else
			{
				OBOONDNMPED<IALCCEACIJG>();
			}
		}

		protected void PLNBMPIHMFL(Vector2 MAFGBGEHLBJ, object LCHDHKPOFMB)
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

		public void OBLFHACAKHE()
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(101151u, 0);
			Singleton<MessageSystemEx>.Instance.SendMessage(101153u, 0);
		}

		private void EECCADPOLEN()
		{
			_ = 6;
			/*Error near IL_0001: Unknown opcode: 0xE1*/;
		}

		public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP, global::LKIEDBJHDOG<IMACBEIAMOK> PPDCFMMNJGJ)
		{
			if (DACIMCBEFAL != null && PPDCFMMNJGJ != null && !(DACIMCBEFAL.LNIBOOHEIAD is NIDIJPMEALL))
			{
				UnityEngine.Debug.LogWarning("切换状态时 子状态未清除 " + GetType().FullName + "  subState:" + DACIMCBEFAL.LNIBOOHEIAD.GetType().FullName);
				AAHMMNAAPOM<NIDIJPMEALL>();
			}
			if (this != PPDCFMMNJGJ && NCLIFGJMABN.HMPIAHGAOHN())
			{
				LBPMHODEKFN?.HJKOMFCNEKL();
				OGAHJJLDFAI.JLJDOIEFPON((JPGAJPAOPHC & DPMHLJEOLEJ.Panel) == 0);
				OGAHJJLDFAI.HMJJDPGFBED((JPGAJPAOPHC & DPMHLJEOLEJ.Panel) == 0);
			}
			base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
			Singleton<OGNDAJIEOHA>.Instance.HEIDPBLHENE = null;
			BEMLBKEDNLD = false;
		}

		protected bool DNNFJBICGJG(bool OBOIHOKPFMH = false)
		{
			bool flag = false;
			OGNDAJIEOHA oGNDAJIEOHA = Singleton<OGNDAJIEOHA>.Instance;
			if (oGNDAJIEOHA.ABFJIIMHKGB(out var JALDDFCLHIK, out var MGCHOMNCHKJ))
			{
				GEDOJPFMCMG gEDOJPFMCMG = oGNDAJIEOHA.DKOAFMOOAJI.FCEHIPINJJN(MGCHOMNCHKJ);
				if (MGCHOMNCHKJ != oGNDAJIEOHA.JONCJHGAKLE.GPNEDNDNELJ)
				{
					if (!OBOIHOKPFMH)
					{
						GLJBMJHEEPD();
					}
					flag = true;
				}
				else if (JALDDFCLHIK.Count == 1)
				{
					HKGPJAKNMDP hKGPJAKNMDP = gEDOJPFMCMG.KOOOJJNOIMJ((uint)JALDDFCLHIK.get_Item(0));
					GBJOKLPDHPE MEOJNCKILPL = GBJOKLPDHPE.AllGood;
					if (hKGPJAKNMDP != null)
					{
						if (hKGPJAKNMDP.ECEIJDOKKNF(out MEOJNCKILPL))
						{
							if (!OBOIHOKPFMH)
							{
								Singleton<MessageSystemEx>.Instance.SendMessage(5001204u, hKGPJAKNMDP);
							}
							flag = true;
						}
						else
						{
							if (!OBOIHOKPFMH)
							{
								Singleton<MessageSystemEx>.Instance.SendMessage(5001205u, this);
							}
							flag = false;
						}
					}
				}
			}
			if (flag)
			{
				Singleton<OGNDAJIEOHA>.Instance.KGHLEPGFPFG = false;
			}
			return flag;
		}

		private bool CNCPAKJCEBM(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			switch ((int)/*Error near IL_0010: Stack underflow*/)
			{
			default:
				/*Error: End of method reached without returning.*/;
			case 0:
				/*Error: Invalid branch target*/;
			case 1:
				/*Error: Invalid branch target*/;
			}
		}

		public void KCHKEKGBDGO(NCNLJOAEJGK AHPBDLGGLLM)
		{
			if (AHPBDLGGLLM != null)
			{
				Singleton<BACPBJAAMDE>.Instance.MCEBACNDNOO();
				Singleton<BACPBJAAMDE>.Instance.DPOGLBDMGHL();
				Singleton<BACPBJAAMDE>.Instance.KJDEHCKPLOH();
				Singleton<BACPBJAAMDE>.Instance.MILMHEPDKCJ();
			}
		}

		protected void LHJJAIIBOKM(HCMEGELGGDA FEDDJPKOJIM, bool EJOMBMBEGEK)
		{
			if (!(FEDDJPKOJIM is HDNNIADDKFP) && FEDDJPKOJIM.BHHDFGNPJGE != FEDDJPKOJIM.HCPKAHOHHNO)
			{
				if (OGAHJJLDFAI.DKPEKINMMKB != null)
				{
					OGAHJJLDFAI.DKPEKINMMKB.BNMIMODLHDJ();
				}
				Singleton<INKLJKHHPFJ>.Instance.NEBPJGNACPL();
				FEDDJPKOJIM.BFEGAIDAMPO(EJOMBMBEGEK);
				FEDDJPKOJIM.JEMOHMDKCNI.KGKLBBJNEKO?.DGGKOILCEBJ(1f);
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(101205u, null);
		}

		protected float JEFFLKMIOBI(GEDOJPFMCMG IOJPEFJHEJM)
		{
			if (IOJPEFJHEJM == null)
			{
				return 0f;
			}
			if (IOJPEFJHEJM.HPMLIOLJFFH != Singleton<OGNDAJIEOHA>.Instance.GBMIEDHBDOM)
			{
				return (float)IOJPEFJHEJM.MDOEPDEILIN.JOKJKBCBJAG(DevelopProperty.MaxAp, false) * 0.01f;
			}
			return (float)IOJPEFJHEJM.LBGONFHHELL * 0.01f;
		}

		protected void BCODCHKEJMG(object LCHDHKPOFMB = null)
		{
			DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.BattleUILog);
			INEKKKBCCKI.BCODCHKEJMG(LCHDHKPOFMB);
		}

		public void LLEMICGKENB(float GMLNMKJCLGK = 1f, GFPSHintContainer PMHBDLOALGO = null, bool HHEHFGBJEKN = false)
		{
			DLABKOKAJFO(LFIFFNBAGPJ.RightStick, PLNBMPIHMFL, MBHGBKGONFE, DIDAICHPOHG, default, null, PMHBDLOALGO);
			IKEIIIOPHIG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_LT, EECCADPOLEN, BMACJLFHGJJ, 0.1f * GMLNMKJCLGK, HHEHFGBJEKN ? OGAHJJLDFAI.HFFOFCMHGFD.LAEBOCHHDLB : null);
			IKEIIIOPHIG(NDLPBGGFIIO.HACJFDKDGEB.Gamepad_RT, APOINJEOBOP, BMACJLFHGJJ, -0.1f * GMLNMKJCLGK, HHEHFGBJEKN ? OGAHJJLDFAI.HFFOFCMHGFD.GNMNDDCEGDP : null);
		}

		public void JEPEGFPENLP(NCNLJOAEJGK AHPBDLGGLLM, bool ALLDNCIAOMD = false)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(101150u, AHPBDLGGLLM.GPNEDNDNELJ, AHPBDLGGLLM);
			Singleton<MessageSystemEx>.Instance.SendMessage(101152u, AHPBDLGGLLM.GPNEDNDNELJ, AHPBDLGGLLM);
			IMGJCKONECM.IMGJCKONECM.HCLHDBKIEJN.NIBEIKBFEJA();
			if (!ALLDNCIAOMD || DHKGFJLBDAL(AHPBDLGGLLM) != null)
			{
				return;
			}
			if (Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.NAGCHEHLIDE.GGAOIALFAJE(AHPBDLGGLLM.GPNEDNDNELJ, out var ODGIBDIELGO))
			{
				ODGIBDIELGO.ACKAEOJBBJA?.NGGJBICCDMH(CJEEBPIAIHK: true);
				return;
			}
			int num = 4;
			for (int i = 0; i < num; i++)
			{
				if (Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.NAGCHEHLIDE.DPJAOOCAANP(AHPBDLGGLLM.GPNEDNDNELJ, (PHIKKEPADGA)i, out var ODGIBDIELGO2))
				{
					ODGIBDIELGO2.ACKAEOJBBJA?.NGGJBICCDMH(CJEEBPIAIHK: true);
				}
			}
		}

		protected virtual bool JHDKOFELFFN(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
		{
			return true;
		}

		[CompilerGenerated]
		private bool JCBDNAHGGEN(ref LAMAEJABKEE P_0)
		{
			if (P_0.ignoreSameSkill)
			{
				return false;
			}
			if (P_0.tempCastInfo.FCEENHGHECC.IMMLAELBCLA != PIHGHGCMMEA.FCEENHGHECC.IMMLAELBCLA)
			{
				return false;
			}
			if (P_0.isSpeChargeSkill & P_0.isSpeChargeCurSelectChanged)
			{
				return false;
			}
			return true;
		}

		protected GEDOJPFMCMG KFGOKKLHHBE(NCNLJOAEJGK AHPBDLGGLLM)
		{
			GEDOJPFMCMG gEDOJPFMCMG = DHKGFJLBDAL(AHPBDLGGLLM);
			if (gEDOJPFMCMG == null)
			{
				return null;
			}
			if (gEDOJPFMCMG is JLHMKBPLDGB jLHMKBPLDGB)
			{
				foreach (GIINKEMJOJA item in jLHMKBPLDGB.BONNJGHCNBD)
				{
					if (item is GEDOJPFMCMG { BHHDFGNPJGE: not null } gEDOJPFMCMG2 && gEDOJPFMCMG2.BHHDFGNPJGE.GPNEDNDNELJ == AHPBDLGGLLM.GPNEDNDNELJ && gEDOJPFMCMG2.GFBBPOKJGNF == GFBBPOKJGNF.kAlive)
					{
						return gEDOJPFMCMG2;
					}
				}
			}
			return gEDOJPFMCMG;
		}

		protected GEDOJPFMCMG DHKGFJLBDAL(NCNLJOAEJGK AHPBDLGGLLM)
		{
			if (AHPBDLGGLLM == null)
			{
				return null;
			}
			if (Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI != null)
			{
				GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.OPBKGIGJJMN(AHPBDLGGLLM);
				if (gEDOJPFMCMG != null && EIDNMJOFNFF.IJPKLOCIJMI(gEDOJPFMCMG))
				{
					GEDOJPFMCMG gEDOJPFMCMG2 = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.OPBKGIGJJMN(AHPBDLGGLLM);
					if (gEDOJPFMCMG2 != null && !gEDOJPFMCMG2.LADOMFNPHAO && gEDOJPFMCMG2.ABNKINHJJGO && gEDOJPFMCMG2.BOJNNPENBGF.DNNMGNFMNJB && !gEDOJPFMCMG2.KHJNDMJFLDB && !gEDOJPFMCMG2.IIKLIGKJFEH)
					{
						return gEDOJPFMCMG2;
					}
				}
			}
			return null;
		}

		protected void OBOONDNMPED<TState>(object LCHDHKPOFMB = null) where TState : global::LKIEDBJHDOG<IMACBEIAMOK>
		{
			DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.BattleUILog);
			if (!(INEKKKBCCKI.JJJALFFELEN(typeof(TState)) is GGBGFEBMBIA gGBGFEBMBIA) || !gGBGFEBMBIA.DIBDPOJGHNN(LCHDHKPOFMB))
			{
				INEKKKBCCKI.OBOONDNMPED<TState>(LCHDHKPOFMB);
			}
		}

		protected void OJFEEKOMMKM(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, object LCHDHKPOFMB)
		{
			if (!PIHGHGCMMEA.FCEENHGHECC.OHJJNCNJCCN.MIPELPHMBBM)
			{
				OGAHJJLDFAI.GHJINGEHKHC.OCPCNKCCLEC.onClick?.Invoke();
				OGAHJJLDFAI.GHJINGEHKHC.KLAIJALFFHB.onClick?.Invoke();
			}
		}

		public void AAHMMNAAPOM<TSubState>(object LCHDHKPOFMB = null) where TSubState : global::LKIEDBJHDOG<GGBGFEBMBIA>
		{
			AAHMMNAAPOM(typeof(TSubState), LCHDHKPOFMB);
		}

		protected bool LHINIFDBDIC(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
		{
			if (!(FFFGAJGEOLP.LNIBOOHEIAD is IINJNLJECNL) && !(FFFGAJGEOLP.LNIBOOHEIAD is DICHJMGCDNK))
			{
				Singleton<OGNDAJIEOHA>.Instance.PHPILMBAHHK = false;
				OBOONDNMPED<IINJNLJECNL>();
			}
			else
			{
				Singleton<OGNDAJIEOHA>.Instance.PHPILMBAHHK = true;
			}
			return true;
		}

		protected void FLBLAGLKJKF(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, object LCHDHKPOFMB)
		{
			OGAHJJLDFAI.GHJINGEHKHC.DGHGPCIELHH(OIFIACEEPBO: true);
		}

		protected virtual bool PEDKHNHMPBC(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
		{
			return GDAHEGIBKCB(FFFGAJGEOLP, KLEKEKBHFIK, LCHDHKPOFMB, MENGENHJLJJ: false);
		}

		public void MICMCMKDNJO(NCNLJOAEJGK AHPBDLGGLLM, bool MANFJCJADFL = false)
		{
			MCKPPIFHLGM mCKPPIFHLGM = IMGJCKONECM.IMGJCKONECM.PHOLBPNDNGM;
			if (mCKPPIFHLGM != null && AHPBDLGGLLM != null)
			{
				long nCBFACLCOGC = mCKPPIFHLGM.LFKIFOKMGKK(AHPBDLGGLLM.GPNEDNDNELJ);
				IPCDJEOIKLI iPCDJEOIKLI = (IMGJCKONECM?.IMGJCKONECM.NKGFNBPBCGI<JGLBEOGJFKB>()).BNDHOGCGPEB(nCBFACLCOGC);
				if (iPCDJEOIKLI != null && iPCDJEOIKLI.AEMIODFJKKJ != null && iPCDJEOIKLI.AEMIODFJKKJ.CLMHKIKNFKA && !(iPCDJEOIKLI is GNAAAIAHIPG))
				{
					IReadOnlyList<uint> pEIEIOMAKFM = iPCDJEOIKLI.FCOPDLPJDHK();
					Singleton<BACPBJAAMDE>.Instance.NEEGPJCCEAL(pEIEIOMAKFM);
					Singleton<BACPBJAAMDE>.Instance.PKLLCDNIOEI(iPCDJEOIKLI);
					if (iPCDJEOIKLI.MJBJMCNKJGE())
					{
						List<uint> list = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
						iPCDJEOIKLI.FKPJDBCLCJD(list);
						Singleton<BACPBJAAMDE>.Instance.BEFPMFLHCAJ(iPCDJEOIKLI, list, "Assets/ArtsResource/Effect/Effect_sum/Scene/fragile_effect.prefab");
						global::CBJBMMNFNCJ<List<uint>>.ReleaseGlobal(list);
					}
					Singleton<BACPBJAAMDE>.Instance.KGMOIKLCPKB(AHPBDLGGLLM.GPNEDNDNELJ);
					return;
				}
			}
			if (!MANFJCJADFL)
			{
				Singleton<BACPBJAAMDE>.Instance.MCEBACNDNOO();
			}
		}

		protected GEDOJPFMCMG KOFIJFHFGCO(Vector2 CDNBFBNDOAL)
		{
			if (KBEBLHEANKM.ACKGOLJHOED(NKKIJGDCLGA.NKAPEHMHMDB, CDNBFBNDOAL, 10000f, KBEBLHEANKM.KAELPOHMDKC(), out var PFMMHOHNIAA))
			{
				GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.HEMPIMFMKFE(PFMMHOHNIAA.transform.gameObject);
				if (gEDOJPFMCMG != null)
				{
					return gEDOJPFMCMG;
				}
			}
			return null;
		}

		protected bool POPCJDFNNHP()
		{
			if (OOECIJINFKN == null)
			{
				GameObject gameObject = GameObject.FindWithTag("MainCamera");
				if ((bool)gameObject.GetComponent<CombatCameraController>())
				{
					OOECIJINFKN = gameObject.GetComponent<CombatCameraController>();
				}
				else
				{
					OOECIJINFKN = gameObject.AddComponent<CombatCameraController>();
				}
				OOECIJINFKN.ABDJHMBFMBN(NMBFAHLNFFF: true);
			}
			else
			{
				OOECIJINFKN.ABDJHMBFMBN(NMBFAHLNFFF: true);
			}
			return true;
		}

		protected void MCIHMOIBEDH()
		{
			bool aKBCDLMJIIH = PIHGHGCMMEA.PKIBKAJGGEB();
			OGAHJJLDFAI.GHJINGEHKHC.KMFHCCIIOGN(aKBCDLMJIIH);
		}

		public void GALBCODFEAH()
		{
			PJDEEKNPBMF();
			IMGJCKONECM.JEGKFCOOABH = null;
			Singleton<BACPBJAAMDE>.Instance.GALBCODFEAH();
			Singleton<MessageSystemEx>.Instance.SendMessage(101151u, 0);
			Singleton<MessageSystemEx>.Instance.SendMessage(101153u, 0);
			IMGJCKONECM.IMGJCKONECM?.HCLHDBKIEJN?.NIBEIKBFEJA();
		}

		protected void DMINPCDDJCF()
		{
			if (Singleton<INKLJKHHPFJ>.Instance.GLAKPLBCGHD != null)
			{
				Singleton<INKLJKHHPFJ>.Instance.GLAKPLBCGHD.IILFOCDAFBK();
			}
		}

		protected bool GDAHEGIBKCB(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB, bool MENGENHJLJJ)
		{
			LAMAEJABKEE lAMAEJABKEE = default;
			lAMAEJABKEE.ignoreSameSkill = MENGENHJLJJ;
			lAMAEJABKEE._003C_003E4__this = this;
			HKGPJAKNMDP hKGPJAKNMDP = KLEKEKBHFIK as HKGPJAKNMDP;
			HOOKCBGHHLC hOOKCBGHHLC = hKGPJAKNMDP.OHJJNCNJCCN;
			lAMAEJABKEE.tempCastInfo = new KKLFNLOPMHB(hKGPJAKNMDP);
			lAMAEJABKEE.isSpeChargeSkill = hOOKCBGHHLC.IJIKJPIEEGG == BNHJPKNHGOC.OTS14NormalCharge;
			lAMAEJABKEE.isSpeChargeCurSelectChanged = false;
			if (lAMAEJABKEE.isSpeChargeSkill)
			{
				int num = (int)((DNJBEJGCEKM)LCHDHKPOFMB).NGKDJOAJPGD;
				lAMAEJABKEE.isSpeChargeCurSelectChanged = OGAHJJLDFAI.GHJINGEHKHC.JGAHEDOMLJL != num;
				OGAHJJLDFAI.GHJINGEHKHC.JGAHEDOMLJL = num;
			}
			if (hOOKCBGHHLC.MIPELPHMBBM)
			{
				PIHGHGCMMEA = lAMAEJABKEE.tempCastInfo;
				PIHGHGCMMEA.GJICFGOCPED(Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE);
				MCIHMOIBEDH();
				OBOONDNMPED<KCMEKENAAGK>(PIHGHGCMMEA);
			}
			else if (hOOKCBGHHLC.PHOIOIIFILL)
			{
				if (hOOKCBGHHLC.HALKACEDFEP.HOGLEHGEDLB == 1)
				{
					PIHGHGCMMEA = lAMAEJABKEE.tempCastInfo;
					PIHGHGCMMEA.GJICFGOCPED(Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE);
					MCIHMOIBEDH();
					OBOONDNMPED<FCCGFELHNPM>(PIHGHGCMMEA);
				}
				if (FFFGAJGEOLP.LNIBOOHEIAD is FFIBOOHJFBC && JCBDNAHGGEN(ref lAMAEJABKEE))
				{
					PDOCNHDPILG.CBBIHBMBHCF(OGAHJJLDFAI.GHJINGEHKHC.GLIBMOFFOLI());
				}
				else
				{
					PIHGHGCMMEA = lAMAEJABKEE.tempCastInfo;
					MCIHMOIBEDH();
					OBOONDNMPED<FFIBOOHJFBC>(PIHGHGCMMEA);
				}
			}
			else if (hOOKCBGHHLC.GEGBBEHOGAB || hOOKCBGHHLC.FCFKNNINBFJ || hOOKCBGHHLC.HIIGFLOAKBP || hOOKCBGHHLC.JHPFJALHPFC)
			{
				if (FFFGAJGEOLP.LNIBOOHEIAD is ANNFAKKJOJF && JCBDNAHGGEN(ref lAMAEJABKEE))
				{
					PDOCNHDPILG.CBBIHBMBHCF(OGAHJJLDFAI.GHJINGEHKHC.GLIBMOFFOLI());
				}
				else
				{
					PIHGHGCMMEA = lAMAEJABKEE.tempCastInfo;
					MCIHMOIBEDH();
					OBOONDNMPED<ANNFAKKJOJF>(PIHGHGCMMEA);
				}
			}
			else if (hOOKCBGHHLC.LIIKCLJGIPC || hOOKCBGHHLC.EPICLGCBHEC || hOOKCBGHHLC.JNJFMMKFJDK)
			{
				if (FFFGAJGEOLP.LNIBOOHEIAD is KMELNOMNFAO && JCBDNAHGGEN(ref lAMAEJABKEE))
				{
					PDOCNHDPILG.CBBIHBMBHCF(OGAHJJLDFAI.GHJINGEHKHC.GLIBMOFFOLI());
				}
				else
				{
					PIHGHGCMMEA = lAMAEJABKEE.tempCastInfo;
					MCIHMOIBEDH();
					OBOONDNMPED<KMELNOMNFAO>(PIHGHGCMMEA);
				}
			}
			else if (hOOKCBGHHLC.MCFMKKCDEAN)
			{
				if (FFFGAJGEOLP.LNIBOOHEIAD is CNPEPAKFNLF && JCBDNAHGGEN(ref lAMAEJABKEE))
				{
					PDOCNHDPILG.CBBIHBMBHCF(OGAHJJLDFAI.GHJINGEHKHC.GLIBMOFFOLI());
				}
				else
				{
					PIHGHGCMMEA = lAMAEJABKEE.tempCastInfo;
					MCIHMOIBEDH();
					OBOONDNMPED<CNPEPAKFNLF>(PIHGHGCMMEA);
				}
			}
			else if (hOOKCBGHHLC.IIJDDKLAGPB)
			{
				PIHGHGCMMEA = lAMAEJABKEE.tempCastInfo;
				PIHGHGCMMEA.GJICFGOCPED(Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE);
				MCIHMOIBEDH();
				OBOONDNMPED<FCCGFELHNPM>(PIHGHGCMMEA);
			}
			else if (hOOKCBGHHLC.AHMOMJHBDLN)
			{
				if (FFFGAJGEOLP.LNIBOOHEIAD is EJFFOEHNPKM && JCBDNAHGGEN(ref lAMAEJABKEE))
				{
					PDOCNHDPILG.CBBIHBMBHCF(OGAHJJLDFAI.GHJINGEHKHC.GLIBMOFFOLI());
				}
				else
				{
					PIHGHGCMMEA = lAMAEJABKEE.tempCastInfo;
					MCIHMOIBEDH();
					OBOONDNMPED<EJFFOEHNPKM>(PIHGHGCMMEA);
				}
			}
			return true;
		}

		protected GEDOJPFMCMG IDGHBMPFMMN(Vector2 CDNBFBNDOAL)
		{
			PJMCJFAEDFP pJMCJFAEDFP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.KEAOCKHLLPJ();
			if (pJMCJFAEDFP == null)
			{
				return null;
			}
			NCNLJOAEJGK aHPBDLGGLLM = LAPHFPGPNCG.EBENBDHIDGB(NKKIJGDCLGA.NKAPEHMHMDB, pJMCJFAEDFP, CDNBFBNDOAL.x, CDNBFBNDOAL.y, out var _);
			return IDGHBMPFMMN(aHPBDLGGLLM, CDNBFBNDOAL);
		}

		protected HCMEGELGGDA KAGCIGNCNAO(NCNLJOAEJGK AHPBDLGGLLM)
		{
			if (AHPBDLGGLLM == null)
			{
				return null;
			}
			if (Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM != null)
			{
				JPIBEPHOMCD jPIBEPHOMCD = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.NKGFNBPBCGI<JPIBEPHOMCD>();
				if (jPIBEPHOMCD != null)
				{
					GEDOJPFMCMG gEDOJPFMCMG = jPIBEPHOMCD.OPBKGIGJJMN(AHPBDLGGLLM);
					if (gEDOJPFMCMG != null && !gEDOJPFMCMG.LADOMFNPHAO && !gEDOJPFMCMG.KHJNDMJFLDB && !gEDOJPFMCMG.IIKLIGKJFEH)
					{
						return gEDOJPFMCMG as HCMEGELGGDA;
					}
				}
			}
			return null;
		}

		protected void IFHCMLINJFP(params OBNOPBOOFPD[] CMAIBIILMJO)
		{
			int num = 8;
			for (int i = 0; i < num; i++)
			{
				KFACBLPAGMJ[i] = false;
			}
			for (int j = 0; j < CMAIBIILMJO.Length; j++)
			{
				int num2 = (int)CMAIBIILMJO[j];
				KFACBLPAGMJ[num2] = true;
			}
			for (int k = 0; k < num; k++)
			{
				if (!KFACBLPAGMJ[k])
				{
					Singleton<OGNDAJIEOHA>.Instance.ENGPICKCHCL?.KCGMLGIPGJJ((OBNOPBOOFPD)k, KFACBLPAGMJ[k]);
				}
			}
			for (int l = 0; l < num; l++)
			{
				if (KFACBLPAGMJ[l])
				{
					Singleton<OGNDAJIEOHA>.Instance.ENGPICKCHCL?.KCGMLGIPGJJ((OBNOPBOOFPD)l, KFACBLPAGMJ[l]);
				}
			}
		}

		protected void KMEEPJDCIBM(GEDOJPFMCMG IOJPEFJHEJM)
		{
			OGNDAJIEOHA oGNDAJIEOHA = IMGJCKONECM;
			OGAHJJLDFAI.GLCFOBMHEFO(JMIBAFKJDJF: false);
			oGNDAJIEOHA.JONCJHGAKLE = IOJPEFJHEJM;
			oGNDAJIEOHA.MPENGFBMNJI = IOJPEFJHEJM;
			if (IOJPEFJHEJM.OHAAPMNAEPF)
			{
				if (IOJPEFJHEJM.NFOLIDFJLEO)
				{
					GALBCODFEAH();
					OBOONDNMPED<GAHKIGOOMCK>();
				}
				else if (AMBOOHAJMAI(IOJPEFJHEJM))
				{
					GALBCODFEAH();
					GLJBMJHEEPD();
				}
			}
			else
			{
				OBOONDNMPED<IKGGPEGDHJF>();
			}
		}

		protected void FJGINOAJPNF(ABMFGNDBCDL EKIPFPJIFGD, bool JLDANEKNAAH)
		{
			OGAHJJLDFAI.PJPAMCPPEJA(EKIPFPJIFGD, JLDANEKNAAH);
		}

		protected virtual void NADJLGBDPEA()
		{
		}

		public override void OONPKLNIDAK(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP)
		{
			base.OONPKLNIDAK(FFFGAJGEOLP);
			if (DACIMCBEFAL != null)
			{
				DACIMCBEFAL.KDJGOAOGOLM();
				DACIMCBEFAL = null;
			}
		}

		public void DLABKOKAJFO(LFIFFNBAGPJ FNLGMCFAJHB, FLPKJEKIMAL AMHPDHGLKIM, FLPKJEKIMAL CPPLMJNHOAK, Action AOEBMFHPIOO, OHAMIDKEPBF ADDMDBCAGBB, object LCHDHKPOFMB = null, GFPSHintContainer MLIFPOFBLAD = null)
		{
			LBPMHODEKFN.PNBLFNKLLPM(FNLGMCFAJHB, AMHPDHGLKIM, CPPLMJNHOAK, AOEBMFHPIOO, ADDMDBCAGBB, LCHDHKPOFMB, MLIFPOFBLAD, !JCKFPIOEBJI);
		}

		protected unsafe bool EOAOECNMBGA(NCNLJOAEJGK AHPBDLGGLLM, GEDOJPFMCMG IOJPEFJHEJM)
		{
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0040: Unknown result type (might be due to invalid IL or missing references)
			//IL_0009: Invalid comparison between Unknown and I
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f->IL003f: Incompatible stack heights: 1 vs 0
			//IL_009b->IL009b: Incompatible stack heights: 0 vs 1
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				goto IL_000b;
			}
			((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
			if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
			{
				if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
				{
					if ((int)/*Error near IL_003b: Stack underflow*/ != 0)
					{
						/*Error: Invalid branch target*/;
					}
					if ((int)/*Error near IL_0040: Stack underflow*/ == 0)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0041: Stack underflow*/ - /*Error near IL_0041: Stack underflow*/!= 0)
					{
						/*Error: Invalid branch target*/;
					}
					if (/*Error near IL_0045: Stack underflow*/ <= /*Error near IL_0045: Stack underflow*/)
					{
						goto IL_0045;
					}
					goto IL_007b;
				}
				/*OpCode not supported: DebugBreak*/;
				if ((nint)/*Error near IL_000b: Stack underflow*/ > (nint)((IntPtr[])/*Error near IL_0009: Stack underflow*/)[/*Error near IL_0009: Stack underflow*/])
				{
					goto IL_000b;
				}
			}
			_ = /*Error near IL_003f: Stack underflow*// 4;
			goto IL_003f;
			IL_000b:
			if (/*Error near IL_000d: Stack underflow*/ >= /*Error near IL_000d: Stack underflow*/)
			{
				_ = 5;
				/*Error near IL_000e: Unknown opcode: 0xBF*/;
			}
			goto IL_003f;
			IL_009b:
			/*Error near IL_009b: Metadata token must be either a methoddef, memberref or methodspec*/;
			IL_007b:
			if (/*Error near IL_007d: Stack underflow*/ >= /*Error near IL_007d: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0082: Stack underflow*/ <= /*Error near IL_0082: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0084: Stack underflow*/ > /*Error near IL_0084: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0084: Invalid metadata token for ldtoken instruction.*/;
			IL_0045:
			*(_003F*)(nint)/*Error near IL_0046: Stack underflow*/ = /*Error near IL_0046: Stack underflow*/;
			if (/*Error near IL_0048: Stack underflow*/ >= /*Error near IL_0048: Stack underflow*/)
			{
				/*Error near IL_0048: Invalid branch target*/;
			}
			if (/*Error near IL_008e: Stack underflow*/ < /*Error near IL_008e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0090: Stack underflow*/ > /*Error near IL_0090: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0092: Stack underflow*/ == /*Error near IL_0092: Stack underflow*/)
			{
				if (/*Error near IL_002a: Stack underflow*/ < /*Error near IL_002a: Stack underflow*/)
				{
					_ = 184746600f;
					/*Error near IL_002f: Invalid field token*/;
				}
				switch ((int)/*Error near IL_00b1: Stack underflow*/)
				{
				default:
					/*Error: End of method reached without returning.*/;
				case 0:
					/*Error: Invalid branch target*/;
				case 1:
					/*Error: Invalid branch target*/;
				case 2:
					/*Error: Invalid branch target*/;
				case 3:
					/*Error: Invalid branch target*/;
				case 4:
					/*Error: Invalid branch target*/;
				case 5:
					/*Error: Invalid branch target*/;
				case 6:
					/*Error: Invalid branch target*/;
				case 7:
					/*Error: Invalid branch target*/;
				case 8:
					/*Error: Invalid branch target*/;
				}
			}
			if (/*Error near IL_0094: Stack underflow*/ <= /*Error near IL_0094: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_003F val = /*Error near IL_0095: Stack underflow*// /*Error near IL_0095: Stack underflow*/;
			if (/*Error near IL_0097: Stack underflow*/ < val)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0099: Stack underflow*/ >= /*Error near IL_0099: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_009b: Stack underflow*/ >= /*Error near IL_009b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			goto IL_009b;
			IL_003f:
			if (/*Error near IL_0041: Stack underflow*/ > /*Error near IL_0041: Stack underflow*/)
			{
				if ((int)/*Error near IL_0043: Stack underflow*/ != 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0045: Stack underflow*/ <= /*Error near IL_0045: Stack underflow*/)
				{
					goto IL_0045;
				}
				goto IL_007b;
			}
			_ = /*Error near IL_009b: Stack underflow*/+ /*Error near IL_009b: Stack underflow*/;
			goto IL_009b;
		}

		public override void GDFIIIIBNKO(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP, object LCHDHKPOFMB = null)
		{
			if (FFFGAJGEOLP.LHGGJCBBHBA != this && NCLIFGJMABN.HMPIAHGAOHN())
			{
				NADJLGBDPEA();
				OGAHJJLDFAI.JLJDOIEFPON((JPGAJPAOPHC & DPMHLJEOLEJ.Panel) == 0);
				OGAHJJLDFAI.HMJJDPGFBED((JPGAJPAOPHC & DPMHLJEOLEJ.Panel) == 0);
			}
			base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
			Singleton<OGNDAJIEOHA>.Instance.HEIDPBLHENE = this;
			CBNFIGPGPBK = Singleton<OGNDAJIEOHA>.Instance.HPCEELMELLF();
		}

		protected bool IFDIGIOFLHJ(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
		{
			CAIIBMFCNHO();
			return true;
		}

		private bool LONHPEHLMAI(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
		{
			OBOONDNMPED<MFCAAIEOGAJ>();
			return true;
		}

		private bool NEPCMDADOEH(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
		{
			if (IMGJCKONECM.GBMIEDHBDOM == IMGJCKONECM.PLPMIMIMGCB && (FFFGAJGEOLP.LNIBOOHEIAD is DICHJMGCDNK || FFFGAJGEOLP.LNIBOOHEIAD is PKMJLECFNPM))
			{
				BEMLBKEDNLD = true;
				if (Singleton<OGNDAJIEOHA>.Instance.CEBLJALDKEF)
				{
					IELIJAKALCB();
				}
			}
			else if (Singleton<OGNDAJIEOHA>.Instance.NBKMBLKFDFK > 0 && (!Singleton<OGNDAJIEOHA>.Instance.GNIMGCPOOOO || Singleton<OGNDAJIEOHA>.Instance.CEBLJALDKEF))
			{
				OBOONDNMPED<BFECGACOIKI>();
				BEMLBKEDNLD = false;
			}
			return true;
		}

		public void PJDEEKNPBMF()
		{
			if (IMGJCKONECM.JEGKFCOOABH != null)
			{
				if (Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.NAGCHEHLIDE.GGAOIALFAJE(IMGJCKONECM.JEGKFCOOABH.GPNEDNDNELJ, out var ODGIBDIELGO))
				{
					ODGIBDIELGO.ACKAEOJBBJA?.NGGJBICCDMH(CJEEBPIAIHK: false);
				}
				else
				{
					int num = 4;
					for (int i = 0; i < num; i++)
					{
						if (Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.NAGCHEHLIDE.DPJAOOCAANP(IMGJCKONECM.JEGKFCOOABH.GPNEDNDNELJ, (PHIKKEPADGA)i, out var ODGIBDIELGO2))
						{
							ODGIBDIELGO2.ACKAEOJBBJA?.NGGJBICCDMH(CJEEBPIAIHK: false);
						}
					}
				}
			}
			GKFMDNEALBE(IMGJCKONECM.JEGKFCOOABH);
			KCHKEKGBDGO(IMGJCKONECM.JEGKFCOOABH);
		}

		public void IKEIIIOPHIG(NDLPBGGFIIO.HACJFDKDGEB CJDMLLCOCGH, Action MKGKKJDCGHO, GBFLNANHCNI MGECHKNIMJO = null, object LCHDHKPOFMB = null, GFPSHintContainer MEDBFFEIMGC = null, float CPNBFNGJGGM = 0f, float APBMMBCMFLF = 0f)
		{
			LBPMHODEKFN.IKEIIIOPHIG(CJDMLLCOCGH, CPNBFNGJGGM, APBMMBCMFLF, MKGKKJDCGHO, MGECHKNIMJO, LCHDHKPOFMB, MEDBFFEIMGC);
		}

		protected virtual bool MKAJCPOOKGJ(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
		{
			Singleton<OGNDAJIEOHA>.Instance.ENGPICKCHCL.MAAJHBOBOGI(IMBDBDFDNLH: false);
			if (!(KLEKEKBHFIK is HCMEGELGGDA hCMEGELGGDA))
			{
				return false;
			}
			if (this is BFECGACOIKI)
			{
				return false;
			}
			if (hCMEGELGGDA.HPMLIOLJFFH == IMGJCKONECM.GBMIEDHBDOM && !(FFFGAJGEOLP.LNIBOOHEIAD is BFECGACOIKI))
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(54u, hCMEGELGGDA.HPMLIOLJFFH);
			}
			return true;
		}

		public void GNPMEPJBKBM(NDLPBGGFIIO.HACJFDKDGEB CJDMLLCOCGH, GBFLNANHCNI MGECHKNIMJO = null, GFPSHintContainer MLIFPOFBLAD = null, object LCHDHKPOFMB = null)
		{
			LBPMHODEKFN.GNPMEPJBKBM(CJDMLLCOCGH, MLIFPOFBLAD, MGECHKNIMJO, LCHDHKPOFMB);
		}

		protected bool GEFCPLPAPMG(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
		{
			GameObject gameObject = (GameObject)KLEKEKBHFIK;
			if (gameObject == null || !KGMJHOJOHMM)
			{
				return false;
			}
			Singleton<BACPBJAAMDE>.Instance.LDGNKIPCFLF(gameObject.transform, NMBFAHLNFFF: true);
			return true;
		}

		protected bool MPOHNEOKJIM()
		{
			_ = Singleton<OGNDAJIEOHA>.Instance.LMJKKCCJNNG;
			return !Singleton<OGNDAJIEOHA>.Instance.LMJKKCCJNNG;
		}

		public void GKFMDNEALBE(NCNLJOAEJGK AHPBDLGGLLM)
		{
			if (AHPBDLGGLLM == null || IMGJCKONECM == null || IMGJCKONECM.IMGJCKONECM == null)
			{
				return;
			}
			if (IMGJCKONECM.DKOAFMOOAJI.JKJBKMHKIKK != null)
			{
				foreach (KeyValuePair<long, BIGJNAILOBD> item in IMGJCKONECM.DKOAFMOOAJI.JKJBKMHKIKK)
				{
					if (item.Value != null && item.Value.AEMIODFJKKJ != null && item.Value.AEMIODFJKKJ.CLMHKIKNFKA)
					{
						item.Value.OAEHHCAJOED(NMBFAHLNFFF: false);
					}
				}
			}
			Singleton<BACPBJAAMDE>.Instance.MCEBACNDNOO();
		}

		protected virtual bool BODJACPHOAD(NCNLJOAEJGK AHPBDLGGLLM)
		{
			if (!IMGJCKONECM.IMGJCKONECM.PHOLBPNDNGM.MFLECJCIEJM(AHPBDLGGLLM.GPNEDNDNELJ))
			{
				return EOAOECNMBGA(AHPBDLGGLLM, IMGJCKONECM.JONCJHGAKLE);
			}
			return false;
		}

		protected void MPBMHPAFNEA(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, object LCHDHKPOFMB)
		{
			OGAHJJLDFAI.GHJINGEHKHC.DGHGPCIELHH(OIFIACEEPBO: false);
		}

		protected bool EGDFNIOALCL()
		{
			if (OGAHJJLDFAI.GHJINGEHKHC == null || OGAHJJLDFAI.GHJINGEHKHC.BPPJLEBFIEG == null)
			{
				return false;
			}
			return OGAHJJLDFAI.GHJINGEHKHC.BPPJLEBFIEG.Count > 1;
		}

		protected bool JCCOAOHINKC(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
		{
			DNJBEJGCEKM obj = LCHDHKPOFMB as DNJBEJGCEKM;
			Vector2 cDNBFBNDOAL = (Vector2)obj.PGLIFEADPLM;
			int cBGFDCIAHJH = (int)obj.NGKDJOAJPGD;
			return ENKPPBOPDPI(cDNBFBNDOAL, cBGFDCIAHJH);
		}

		protected void KMGPOEMELIE(GEDOJPFMCMG IOJPEFJHEJM, NCNLJOAEJGK AHPBDLGGLLM)
		{
			if (IOJPEFJHEJM?.AEMIODFJKKJ == null || IOJPEFJHEJM.OGBAHCALEMB)
			{
				return;
			}
			if (IOJPEFJHEJM.HPMLIOLJFFH == IMGJCKONECM.GBMIEDHBDOM)
			{
				CGBMGEDJEOK.HOJGFFBKCPA((IOJPEFJHEJM != IMGJCKONECM.MPENGFBMNJI) ? LKPKEOCIFAI.MIMNIEJBLCO.FBHLKPDOAEG : LKPKEOCIFAI.MIMNIEJBLCO.GBDCDPELMLB);
				if (IOJPEFJHEJM == IMGJCKONECM.JONCJHGAKLE && (INEKKKBCCKI.LNIBOOHEIAD is BKGPBKFHIBE || INEKKKBCCKI.LNIBOOHEIAD is IALCCEACIJG) && object.Equals(AHPBDLGGLLM, IOJPEFJHEJM.BHHDFGNPJGE))
				{
					return;
				}
				IMGJCKONECM.JONCJHGAKLE = IOJPEFJHEJM;
				IMGJCKONECM.MPENGFBMNJI = IMGJCKONECM.JONCJHGAKLE;
				if (IOJPEFJHEJM.OHAAPMNAEPF)
				{
					if (IOJPEFJHEJM.NFOLIDFJLEO)
					{
						GALBCODFEAH();
						OBOONDNMPED<GAHKIGOOMCK>();
					}
					else if (AMBOOHAJMAI(IOJPEFJHEJM))
					{
						GALBCODFEAH();
						GLJBMJHEEPD();
					}
				}
				else
				{
					OBOONDNMPED<IKGGPEGDHJF>();
				}
			}
			else if (IOJPEFJHEJM != IMGJCKONECM.MPENGFBMNJI)
			{
				CGBMGEDJEOK.HOJGFFBKCPA(LKPKEOCIFAI.MIMNIEJBLCO.FBHLKPDOAEG);
				IMGJCKONECM.MPENGFBMNJI = IOJPEFJHEJM;
				HDFOBHCJJOI(AHPBDLGGLLM);
				OBOONDNMPED<JONHHFIIGDD>();
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(618u, this, IOJPEFJHEJM.BHHDFGNPJGE);
		}

		protected virtual bool BCGKCMLFAEC(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
		{
			if (INEKKKBCCKI.LNIBOOHEIAD is BFECGACOIKI)
			{
				return true;
			}
			OBOONDNMPED<PKMJLECFNPM>();
			return true;
		}

		protected void OFGNKHJOEGG(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, object LCHDHKPOFMB)
		{
			if (!OGAHJJLDFAI.GHJINGEHKHC.MMPKBDFLHJO())
			{
				OGAHJJLDFAI.GHJINGEHKHC.LFHCPLPFOIO();
			}
		}

		public override void FAGHHFMMNLH(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP)
		{
			OGAHJJLDFAI = FFFGAJGEOLP.GIHKAGKCKEL;
			INEKKKBCCKI = FFFGAJGEOLP as global::KNKMJFCBJNF<IMACBEIAMOK>;
			AJFFIPEEMKH = OGAHJJLDFAI.HFFOFCMHGFD;
			KGMJHOJOHMM = true;
			base.FAGHHFMMNLH(FFFGAJGEOLP);
			POKNMPLHGLK(5001212u, JCCOAOHINKC);
			POKNMPLHGLK(5001200u, LKBLNBOGICP);
			POKNMPLHGLK(5001215u, ICFKFGAKEAD);
			POKNMPLHGLK(5001201u, BCGKCMLFAEC);
			POKNMPLHGLK(5001216u, JHDKOFELFFN);
			POKNMPLHGLK(5001219u, LONHPEHLMAI);
			POKNMPLHGLK(5001213u, ELHPIGONBDF);
			POKNMPLHGLK(5001220u, CFCOLGEKDBA);
			POKNMPLHGLK(5001214u, MKAJCPOOKGJ);
			POKNMPLHGLK(5001221u, LLNJIMPDBBH);
			POKNMPLHGLK(5001204u, PEDKHNHMPBC);
			POKNMPLHGLK(5001206u, KBDNDJLDCLE);
			POKNMPLHGLK(5001224u, JKIHHLMIJLD);
			POKNMPLHGLK(5001226u, NEPCMDADOEH);
			POKNMPLHGLK(47u, NMIJDALPKFI);
			POKNMPLHGLK(101164u, GEFCPLPAPMG);
			POKNMPLHGLK(101165u, OHKFDNCFFHG);
			POKNMPLHGLK(5001227u, IFDIGIOFLHJ);
			POKNMPLHGLK(5001228u, GPDPBNEBMDH);
			POKNMPLHGLK(5001229u, LIAKDJJODKA);
			POKNMPLHGLK(81u, ABCOFFLDECE);
			POKNMPLHGLK(101186u, BDJFFALLIJP);
			POKNMPLHGLK(82u, CNCPAKJCEBM);
			POKNMPLHGLK(5001232u, JAGCAJDPFAE);
			POKNMPLHGLK(101202u, BIGNCFHIICA);
			POKNMPLHGLK(700u, LINJLOPICAP);
			POKNMPLHGLK(701u, LHINIFDBDIC);
			POKNMPLHGLK(702u, HNNMGBEJPFD);
			POKNMPLHGLK(101218u, HLMPIKBBPFL);
			OOHMKIGBIOM();
		}

		protected bool NMIJDALPKFI(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
		{
			return IELIJAKALCB();
		}

		protected bool APPBGPNBFPO(Vector2 CDNBFBNDOAL, GEDOJPFMCMG IOJPEFJHEJM)
		{
			GameObject gameObject = AOAGKHMKIDK(CDNBFBNDOAL);
			if (gameObject == null)
			{
				return false;
			}
			if (IOJPEFJHEJM != null && IOJPEFJHEJM.AEMIODFJKKJ != null)
			{
				GameObject gameObject2 = IOJPEFJHEJM.AEMIODFJKKJ.JLJJLHALGAD as GameObject;
				if (gameObject2 != null)
				{
					Collider[] componentsInChildren = gameObject2.GetComponentsInChildren<Collider>();
					foreach (Collider collider in componentsInChildren)
					{
						if (collider != null && collider.gameObject == gameObject)
						{
							return true;
						}
					}
				}
			}
			return false;
		}

		protected void FBJAHJNGOCJ(bool GNNMPHMIFFF = true)
		{
			if (Singleton<OGNDAJIEOHA>.Instance.OEOKGIFEJKG <= 0)
			{
				GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.MELGOEAMLCP(GNNMPHMIFFF);
				if (gEDOJPFMCMG != null)
				{
					IMGJCKONECM.JONCJHGAKLE = gEDOJPFMCMG;
					IMGJCKONECM.MPENGFBMNJI = IMGJCKONECM.JONCJHGAKLE;
					HELCBHNOENN(gEDOJPFMCMG, gEDOJPFMCMG.BHHDFGNPJGE);
				}
			}
		}

		protected virtual void EEKJOGPGJKA(Vector2 MAFGBGEHLBJ, object LCHDHKPOFMB)
		{
			if (Singleton<OGNDAJIEOHA>.Instance.GHLLKHOMPEM)
			{
				return;
			}
			BCMOLLNFFII bCMOLLNFFII = GMBKLJBHHCF.CGOFIEGEMJP(NKKIJGDCLGA.NKAPEHMHMDB, MAFGBGEHLBJ);
			if (bCMOLLNFFII == BCMOLLNFFII.Dir_Invalid)
			{
				return;
			}
			NCNLJOAEJGK nCNLJOAEJGK = IMGJCKONECM.JEGKFCOOABH;
			if (IMGJCKONECM.MPENGFBMNJI != null && nCNLJOAEJGK == null)
			{
				nCNLJOAEJGK = IMGJCKONECM.MPENGFBMNJI.BHHDFGNPJGE;
			}
			NCNLJOAEJGK nCNLJOAEJGK2 = PFJANLCDNIM(nCNLJOAEJGK, bCMOLLNFFII);
			if (nCNLJOAEJGK2 != null)
			{
				float eOKNOOMLGOK = (float)LKPKEOCIFAI.CAHFMCNKGKL.GHJPKINJJJB[0];
				float fMPEEBGGHIL = (float)LKPKEOCIFAI.CAHFMCNKGKL.GHJPKINJJJB[1];
				if (!LAPHFPGPNCG.POBNCHMKFBM(nCNLJOAEJGK, NKKIJGDCLGA.NKAPEHMHMDB, eOKNOOMLGOK, fMPEEBGGHIL) && !LAPHFPGPNCG.POBNCHMKFBM(nCNLJOAEJGK2, NKKIJGDCLGA.NKAPEHMHMDB, eOKNOOMLGOK, fMPEEBGGHIL))
				{
					Vector3 vector = nCNLJOAEJGK2.DNDDFBCEICN;
					Singleton<MessageSystemEx>.Instance.SendMessage(110018u, vector, (float)LKPKEOCIFAI.CAHFMCNKGKL.NACHECBLMME);
				}
				else if (!LAPHFPGPNCG.POBNCHMKFBM(nCNLJOAEJGK2, NKKIJGDCLGA.NKAPEHMHMDB, eOKNOOMLGOK, fMPEEBGGHIL))
				{
					Vector3 vector2 = nCNLJOAEJGK2.DNDDFBCEICN - nCNLJOAEJGK.DNDDFBCEICN;
					vector2.y = 0f;
					Singleton<MessageSystemEx>.Instance.SendMessage(110005u, vector2);
				}
				HDFOBHCJJOI(nCNLJOAEJGK2);
				CGBMGEDJEOK.MMHPCCHOEDP(LKPKEOCIFAI.MIMNIEJBLCO.IIFMBBNKOKF, GCKPICGHAPN: true);
				HFDGBLJPNLO(nCNLJOAEJGK2);
			}
		}

		private bool ABCOFFLDECE(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
		{
			if ((LCHDHKPOFMB as DNJBEJGCEKM)?.NGKDJOAJPGD is GEDOJPFMCMG gEDOJPFMCMG)
			{
				HELCBHNOENN(gEDOJPFMCMG, gEDOJPFMCMG.BHHDFGNPJGE);
			}
			return true;
		}

		protected virtual void HFDGBLJPNLO(NCNLJOAEJGK AHPBDLGGLLM)
		{
		}

		protected virtual void HELCBHNOENN(GEDOJPFMCMG FOFGKFIKELL, NCNLJOAEJGK JFALBMDDMJM)
		{
			OGNDAJIEOHA oGNDAJIEOHA = IMGJCKONECM;
			if (oGNDAJIEOHA == null)
			{
				return;
			}
			if (FOFGKFIKELL != null && CNCNIMPHOAM.ECKOHMHLJMB(oGNDAJIEOHA.JONCJHGAKLE, FOFGKFIKELL) && oGNDAJIEOHA.JONCJHGAKLE != null)
			{
				if (Singleton<INKLJKHHPFJ>.Instance.GLAKPLBCGHD != null)
				{
					Vector3 vector = JFALBMDDMJM.DNDDFBCEICN - Singleton<INKLJKHHPFJ>.Instance.GLAKPLBCGHD.AMPNKEIAONA;
					vector.y = 0f;
					if (LAPHFPGPNCG.EHBPEOELGEM(Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.HEKPCLACADD(FOFGKFIKELL), oGNDAJIEOHA.IMGJCKONECM.NAGCHEHLIDE, Singleton<INKLJKHHPFJ>.Instance.GLAKPLBCGHD.BHHDFGNPJGE, vector, null, null, Singleton<INKLJKHHPFJ>.Instance.GLAKPLBCGHD) == null)
					{
						Singleton<INKLJKHHPFJ>.Instance.GLAKPLBCGHD.AEMIODFJKKJ.KEDKDBNFCJF = vector;
					}
				}
				if (FOFGKFIKELL.HPMLIOLJFFH == oGNDAJIEOHA.JONCJHGAKLE.HPMLIOLJFFH)
				{
					if (FOFGKFIKELL == oGNDAJIEOHA.MPENGFBMNJI && Singleton<INKLJKHHPFJ>.Instance.GLAKPLBCGHD == null)
					{
						CGBMGEDJEOK.HOJGFFBKCPA(LKPKEOCIFAI.MIMNIEJBLCO.GBDCDPELMLB);
					}
					else
					{
						CGBMGEDJEOK.HOJGFFBKCPA(LKPKEOCIFAI.MIMNIEJBLCO.FBHLKPDOAEG);
					}
					if (FOFGKFIKELL is HCMEGELGGDA { JOJLFHCLIDE: false })
					{
						FOFGKFIKELL.AMKNLFKIFDO(PEJCAMCAJGM.eClickRole);
					}
					KMEEPJDCIBM(FOFGKFIKELL);
					Singleton<MessageSystemEx>.Instance.SendMessage(618u, this, FOFGKFIKELL.BHHDFGNPJGE);
					return;
				}
				HKGPJAKNMDP hKGPJAKNMDP = oGNDAJIEOHA.JONCJHGAKLE.PMLGOPCMMLM(JBIKOJNGKIP.NormalSkill, EPFPBNPACOM: true);
				if (hKGPJAKNMDP == null || !Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE.CPNDCDPCBOF(hKGPJAKNMDP.IMMLAELBCLA))
				{
					if (FOFGKFIKELL != oGNDAJIEOHA.MPENGFBMNJI)
					{
						CGBMGEDJEOK.HOJGFFBKCPA(LKPKEOCIFAI.MIMNIEJBLCO.FBHLKPDOAEG);
					}
					oGNDAJIEOHA.MPENGFBMNJI = FOFGKFIKELL;
					OBOONDNMPED<JONHHFIIGDD>();
					Singleton<MessageSystemEx>.Instance.SendMessage(618u, this, FOFGKFIKELL.BHHDFGNPJGE);
					return;
				}
				HOOKCBGHHLC hOOKCBGHHLC = hKGPJAKNMDP.OHJJNCNJCCN;
				if (hOOKCBGHHLC != null && hOOKCBGHHLC.IJIKJPIEEGG == BNHJPKNHGOC.OTS14NormalCharge)
				{
					OGAHJJLDFAI.GHJINGEHKHC.BPBPDAIOLFH(oGNDAJIEOHA.JONCJHGAKLE as HCMEGELGGDA, hKGPJAKNMDP);
				}
				if (hKGPJAKNMDP.NPIDAGJAJMK(Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM, FOFGKFIKELL, FOFGKFIKELL.BHHDFGNPJGE, oGNDAJIEOHA.JONCJHGAKLE.BHHDFGNPJGE, oGNDAJIEOHA.JONCJHGAKLE.HCPKAHOHHNO) && oGNDAJIEOHA.JONCJHGAKLE.OHAAPMNAEPF && FOFGKFIKELL.HPMLIOLJFFH != oGNDAJIEOHA.GBMIEDHBDOM && !oGNDAJIEOHA.JONCJHGAKLE.NFOLIDFJLEO)
				{
					bool flag = true;
					if (oGNDAJIEOHA.CMJMHIBLKGH)
					{
						flag = oGNDAJIEOHA.JONCJHGAKLE.GPNEDNDNELJ == oGNDAJIEOHA.IMHKCEKGNAG;
					}
					if (!flag)
					{
						ALJEALLLOAJ();
						return;
					}
					oGNDAJIEOHA.MPENGFBMNJI = FOFGKFIKELL;
					KKLFNLOPMHB kKLFNLOPMHB = new KKLFNLOPMHB(hKGPJAKNMDP, FOFGKFIKELL);
					bool flag2 = LKPKEOCIFAI.CAHFMCNKGKL.MFOGHPKDPPN;
					if ((DOIAAKIFOEE.HGIFCJABNKJ == JEDDCELOEPH.JEEDBIGHHOM.Performance) & flag2)
					{
						OGAHJJLDFAI.GHJINGEHKHC.APKGNOEACAI();
						OBOONDNMPED<NFFHCJLDBBI>(kKLFNLOPMHB);
					}
					else
					{
						OBOONDNMPED<AIJNGPKJGMO>(kKLFNLOPMHB);
					}
					CGBMGEDJEOK.MMHPCCHOEDP(LKPKEOCIFAI.MIMNIEJBLCO.IJFGGKFPIMF, GCKPICGHAPN: true);
				}
				else
				{
					if (FOFGKFIKELL != oGNDAJIEOHA.MPENGFBMNJI)
					{
						CGBMGEDJEOK.HOJGFFBKCPA(LKPKEOCIFAI.MIMNIEJBLCO.FBHLKPDOAEG);
					}
					if (FOFGKFIKELL is HCMEGELGGDA iMBDBDFDNLH)
					{
						oGNDAJIEOHA.MPENGFBMNJI = iMBDBDFDNLH;
					}
					OBOONDNMPED<JONHHFIIGDD>();
					Singleton<MessageSystemEx>.Instance.SendMessage(618u, this, FOFGKFIKELL.BHHDFGNPJGE);
				}
			}
			else if (FOFGKFIKELL != null)
			{
				KMGPOEMELIE(FOFGKFIKELL, FOFGKFIKELL.HCPKAHOHHNO);
			}
		}

		protected void OJAJCFAFDHK(NDLPBGGFIIO.HACJFDKDGEB EKKHGACDHMG, object LCHDHKPOFMB)
		{
			AAHMMNAAPOM<ANKOGECLGJD>();
		}

		private bool KBDNDJLDCLE(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
		{
			DNJBEJGCEKM dNJBEJGCEKM = LCHDHKPOFMB as DNJBEJGCEKM;
			if (IMGJCKONECM != null && IMGJCKONECM.JONCJHGAKLE != null && !IMGJCKONECM.JONCJHGAKLE.OHAAPMNAEPF)
			{
				return false;
			}
			if (dNJBEJGCEKM.PGLIFEADPLM is BIGJNAILOBD)
			{
				BIGJNAILOBD bIGJNAILOBD = (BIGJNAILOBD)dNJBEJGCEKM.PGLIFEADPLM;
				if (bIGJNAILOBD == null)
				{
					return true;
				}
				int num = bIGJNAILOBD.FOHGDAFDCAA.LCEHIHEJHMA;
				if (num == 2 || num == 3)
				{
					Singleton<OGNDAJIEOHA>.Instance.AJNIFEDJPCL = true;
					Singleton<OGNDAJIEOHA>.Instance.NHHOLJNHJHG = num;
				}
				DNJBEJGCEKM dNJBEJGCEKM2 = new DNJBEJGCEKM(50u, IMGJCKONECM.JONCJHGAKLE.GPNEDNDNELJ);
				dNJBEJGCEKM2.HPBNKJPDKIC("MovePoint", (object)IMGJCKONECM.JONCJHGAKLE.BHHDFGNPJGE.GPNEDNDNELJ);
				long num2 = bIGJNAILOBD.GPNEDNDNELJ;
				dNJBEJGCEKM2.HPBNKJPDKIC("InteractionObjectID", (object)num2);
				dNJBEJGCEKM2.HPBNKJPDKIC("interactionSelectGridDirID", (object)(uint)dNJBEJGCEKM.NGKDJOAJPGD);
				dNJBEJGCEKM2.HPBNKJPDKIC("MoveRoleId", (object)IMGJCKONECM.JONCJHGAKLE.GPNEDNDNELJ);
				Singleton<MessageSystemEx>.Instance.SendMessage(dNJBEJGCEKM2);
				OGAHJJLDFAI.OHNJPDONDNK();
				OBOONDNMPED<IINJNLJECNL>();
			}
			else if (dNJBEJGCEKM.PGLIFEADPLM is IPCDJEOIKLI)
			{
				IPCDJEOIKLI iPCDJEOIKLI = (IPCDJEOIKLI)dNJBEJGCEKM.PGLIFEADPLM;
				if (iPCDJEOIKLI == null)
				{
					return true;
				}
				uint num3 = (uint)dNJBEJGCEKM.NGKDJOAJPGD;
				if (dNJBEJGCEKM.PGLIFEADPLM is ONMBEBEAMOO && num3 == 0)
				{
					OBOONDNMPED<IDCPCFKHGDE>(iPCDJEOIKLI);
					return false;
				}
				DNJBEJGCEKM dNJBEJGCEKM3 = new DNJBEJGCEKM(50u, IMGJCKONECM.JONCJHGAKLE.GPNEDNDNELJ);
				dNJBEJGCEKM3.HPBNKJPDKIC("MovePoint", (object)IMGJCKONECM.JONCJHGAKLE.BHHDFGNPJGE.GPNEDNDNELJ);
				long num4 = iPCDJEOIKLI.GPNEDNDNELJ;
				dNJBEJGCEKM3.HPBNKJPDKIC("InteractionObjectID", (object)num4);
				dNJBEJGCEKM3.HPBNKJPDKIC("interactionSelectGridDirID", (object)(uint)dNJBEJGCEKM.NGKDJOAJPGD);
				dNJBEJGCEKM3.HPBNKJPDKIC("MoveRoleId", (object)IMGJCKONECM.JONCJHGAKLE.GPNEDNDNELJ);
				Singleton<MessageSystemEx>.Instance.SendMessage(dNJBEJGCEKM3);
				OGAHJJLDFAI.OHNJPDONDNK();
				OBOONDNMPED<IINJNLJECNL>();
			}
			return true;
		}

		private bool LLNJIMPDBBH(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
		{
			OBOONDNMPED<FKPKKHOPJAB>(LCHDHKPOFMB);
			return true;
		}

		protected virtual bool DIBDPOJGHNN(object LCHDHKPOFMB = null)
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}

		protected bool FDDGNNBPOIM(Vector2 CDNBFBNDOAL)
		{
			GEDOJPFMCMG gEDOJPFMCMG = IDGHBMPFMMN(CDNBFBNDOAL);
			if (gEDOJPFMCMG != null)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(101216u, gEDOJPFMCMG.HCPKAHOHHNO.GPNEDNDNELJ);
				KMGPOEMELIE(gEDOJPFMCMG, gEDOJPFMCMG.HCPKAHOHHNO);
				return true;
			}
			CGBMGEDJEOK.HOJGFFBKCPA(LKPKEOCIFAI.MIMNIEJBLCO.GBDCDPELMLB);
			Singleton<MessageSystemEx>.Instance.SendMessage(619u, this);
			return false;
		}

		public bool FBMOFCNJCPN(NCNLJOAEJGK AHPBDLGGLLM)
		{
			MCKPPIFHLGM mCKPPIFHLGM = IMGJCKONECM.IMGJCKONECM.PHOLBPNDNGM;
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
								bIGJNAILOBD.OAEHHCAJOED(NMBFAHLNFFF: true);
								IReadOnlyList<uint> pEIEIOMAKFM = bIGJNAILOBD.BNPALDOJPCO;
								Singleton<BACPBJAAMDE>.Instance.NEEGPJCCEAL(pEIEIOMAKFM, !bIGJNAILOBD.KHPELMKPIFE);
								Singleton<BACPBJAAMDE>.Instance.IOJGCOLDACD(AHPBDLGGLLM.GPNEDNDNELJ);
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
					bIGJNAILOBD2.OAEHHCAJOED(NMBFAHLNFFF: true);
					IReadOnlyList<uint> pEIEIOMAKFM2 = bIGJNAILOBD2.BNPALDOJPCO;
					Singleton<BACPBJAAMDE>.Instance.NEEGPJCCEAL(pEIEIOMAKFM2, !bIGJNAILOBD2.KHPELMKPIFE);
					Singleton<BACPBJAAMDE>.Instance.IOJGCOLDACD(AHPBDLGGLLM.GPNEDNDNELJ);
					return true;
				}
			}
			Singleton<BACPBJAAMDE>.Instance.MCEBACNDNOO();
			return false;
		}

		protected virtual NCNLJOAEJGK PFJANLCDNIM(NCNLJOAEJGK GFLKPJLMHPH, BCMOLLNFFII MAFGBGEHLBJ)
		{
			return LAPHFPGPNCG.PFJANLCDNIM(IMGJCKONECM.IMGJCKONECM.JINMJKMEGOE.KEAOCKHLLPJ(), GFLKPJLMHPH, MAFGBGEHLBJ, BODJACPHOAD);
		}

		protected bool IBMCOMEDLOB(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			switch ((int)/*Error near IL_0010: Stack underflow*/)
			{
			default:
				/*Error: End of method reached without returning.*/;
			case 0:
				/*Error: Invalid branch target*/;
			case 1:
				/*Error: Invalid branch target*/;
			}
		}

		protected bool AMBOOHAJMAI(GEDOJPFMCMG IOJPEFJHEJM)
		{
			if (INEKKKBCCKI.LNIBOOHEIAD is IALCCEACIJG iALCCEACIJG && iALCCEACIJG.LAEMJBHAIEM == IOJPEFJHEJM)
			{
				return false;
			}
			return true;
		}

		protected GameObject AOAGKHMKIDK(Vector2 CDNBFBNDOAL)
		{
			if (KBEBLHEANKM.ACKGOLJHOED(NKKIJGDCLGA.NKAPEHMHMDB, CDNBFBNDOAL, 10000f, KBEBLHEANKM.KAELPOHMDKC(), out var PFMMHOHNIAA))
			{
				return PFMMHOHNIAA.transform.gameObject;
			}
			return null;
		}

		protected virtual bool HLMPIKBBPFL(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
		{
			if (INEKKKBCCKI.LNIBOOHEIAD is BFECGACOIKI || INEKKKBCCKI.LNIBOOHEIAD is DICHJMGCDNK || INEKKKBCCKI.LNIBOOHEIAD is IINJNLJECNL || INEKKKBCCKI.LNIBOOHEIAD is NHGMNAJDMOM)
			{
				return false;
			}
			GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE;
			global::LKIEDBJHDOG<IMACBEIAMOK> lKIEDBJHDOG = INEKKKBCCKI.LNIBOOHEIAD;
			if (lKIEDBJHDOG is KBJFLCJLIIA kBJFLCJLIIA)
			{
				kBJFLCJLIIA.PIHGHGCMMEA = default;
			}
			if (gEDOJPFMCMG is HDNNIADDKFP hDNNIADDKFP && hDNNIADDKFP.HLJFKMKMIKJ() && lKIEDBJHDOG is KBJFLCJLIIA)
			{
				OBOONDNMPED<JOPEPDGGDNE>();
				Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE = gEDOJPFMCMG;
				Singleton<OGNDAJIEOHA>.Instance.MPENGFBMNJI = gEDOJPFMCMG;
				Singleton<MessageSystemEx>.Instance.SendMessage(5001235u);
			}
			else if (Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.EDFGGBOLIEP.OEOKGIFEJKG != 0)
			{
				OBOONDNMPED<FAEAPMFPLHK>();
			}
			else if (Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.EDFGGBOLIEP.OEOKGIFEJKG == 0)
			{
				GEDOJPFMCMG gEDOJPFMCMG2 = Singleton<OGNDAJIEOHA>.Instance.BIMCLOHHBJJ();
				if (gEDOJPFMCMG2 != null)
				{
					Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE = gEDOJPFMCMG2;
					Singleton<OGNDAJIEOHA>.Instance.MPENGFBMNJI = gEDOJPFMCMG2;
					OBOONDNMPED<IALCCEACIJG>();
				}
			}
			return true;
		}

		protected BIGJNAILOBD PHPAOEICILE(Vector2 CDNBFBNDOAL)
		{
			Camera camera = NKKIJGDCLGA.NKAPEHMHMDB;
			if (null == camera)
			{
				return null;
			}
			BGNNJEKBEJL bGNNJEKBEJL = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.PHOLBPNDNGM;
			if (Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.PHOLBPNDNGM == null)
			{
				return null;
			}
			PJMCJFAEDFP mCFCFONAKIL = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.KEAOCKHLLPJ();
			NCNLJOAEJGK nCNLJOAEJGK = LAPHFPGPNCG.EBENBDHIDGB(camera, mCFCFONAKIL, CDNBFBNDOAL.x, CDNBFBNDOAL.y, out var _);
			if (nCNLJOAEJGK == null)
			{
				return null;
			}
			long iHCHOJFOAAJ = bGNNJEKBEJL.LAHGFEMEGBL(nCNLJOAEJGK.GPNEDNDNELJ);
			BIGJNAILOBD bIGJNAILOBD = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.JPOPHDOMOIH(iHCHOJFOAAJ);
			if (bIGJNAILOBD == null)
			{
				return null;
			}
			if (bIGJNAILOBD.AEMIODFJKKJ == null || !bIGJNAILOBD.AEMIODFJKKJ.CLMHKIKNFKA)
			{
				return null;
			}
			return bIGJNAILOBD;
		}

		protected virtual bool ENKPPBOPDPI(Vector2 CDNBFBNDOAL, int CBGFDCIAHJH)
		{
			Camera camera = NKKIJGDCLGA.NKAPEHMHMDB;
			if (camera == null)
			{
				return true;
			}
			if (IMGJCKONECM != null && IMGJCKONECM.IMGJCKONECM != null)
			{
				MCKPPIFHLGM mCKPPIFHLGM = IMGJCKONECM.IMGJCKONECM.PHOLBPNDNGM;
				if (mCKPPIFHLGM != null)
				{
					PJMCJFAEDFP mCFCFONAKIL = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.KEAOCKHLLPJ();
					NCNLJOAEJGK nCNLJOAEJGK = LAPHFPGPNCG.EBENBDHIDGB(camera, mCFCFONAKIL, CDNBFBNDOAL.x, CDNBFBNDOAL.y, out var _);
					if (nCNLJOAEJGK != null)
					{
						long iHCHOJFOAAJ = mCKPPIFHLGM.LAHGFEMEGBL(nCNLJOAEJGK.GPNEDNDNELJ);
						BIGJNAILOBD bIGJNAILOBD = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.JPOPHDOMOIH(iHCHOJFOAAJ);
						if (bIGJNAILOBD != null && bIGJNAILOBD.AEMIODFJKKJ != null && bIGJNAILOBD.AEMIODFJKKJ.CLMHKIKNFKA)
						{
							Singleton<BACPBJAAMDE>.Instance.IOJGCOLDACD(nCNLJOAEJGK.GPNEDNDNELJ);
						}
						HDFOBHCJJOI(nCNLJOAEJGK, ALLDNCIAOMD: true);
					}
				}
			}
			return true;
		}

		protected void EMCLPIGLAJB(bool IMBDBDFDNLH)
		{
			IIFAFKAHEGO = IMBDBDFDNLH;
		}

		protected unsafe void MBHGBKGONFE(Vector2 MAFGBGEHLBJ, object LCHDHKPOFMB)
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

		protected virtual void OOHMKIGBIOM()
		{
			if (NCLIFGJMABN.HMPIAHGAOHN())
			{
				DACIMCBEFAL = global::KNKMJFCBJNF<GGBGFEBMBIA>.CPHAJOBJLKL("UISubFsm", this, null, new ANKOGECLGJD(), new NIDIJPMEALL(), new BGDINOOKMHM(), new DAGFMEGMIGO(), new CKFBCDFNLNE(), new KPJNBPIFBJK(), new LGOHPFNGJNI());
				DACIMCBEFAL.Start<NIDIJPMEALL>();
			}
		}

		protected bool BIGNCFHIICA(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
		{
			KGMJHOJOHMM = (bool)KLEKEKBHFIK;
			return true;
		}

		public void CHODNIJENFO(NDLPBGGFIIO.HACJFDKDGEB CJDMLLCOCGH)
		{
			LBPMHODEKFN.CHODNIJENFO(CJDMLLCOCGH);
		}

		protected GEDOJPFMCMG GEMPHNGNKNJ(GEDOJPFMCMG LHNLBNABPBD)
		{
			if (LHNLBNABPBD is OAPGPFCGHPA oAPGPFCGHPA && !oAPGPFCGHPA.MJKGBIBNEHC.LADOMFNPHAO && oAPGPFCGHPA.GFBBPOKJGNF != GFBBPOKJGNF.kAlive)
			{
				List<uint> list = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
				list.Clear();
				oAPGPFCGHPA.MJKGBIBNEHC.OBCDBHEOIGG(list);
				foreach (uint item in list)
				{
					if (item == oAPGPFCGHPA.BHHDFGNPJGE?.GPNEDNDNELJ)
					{
						return oAPGPFCGHPA.MJKGBIBNEHC;
					}
				}
				global::CBJBMMNFNCJ<List<uint>>.ReleaseGlobal(list);
			}
			if (LHNLBNABPBD != null && (LHNLBNABPBD is CIEPPHHPGIP || LHNLBNABPBD.LADOMFNPHAO || LHNLBNABPBD.KHJNDMJFLDB || !LHNLBNABPBD.ABNKINHJJGO || !LHNLBNABPBD.BOJNNPENBGF.DNNMGNFMNJB || LHNLBNABPBD.IIKLIGKJFEH))
			{
				return null;
			}
			return LHNLBNABPBD;
		}

		protected virtual bool ELHPIGONBDF(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
		{
			if (IMGJCKONECM.GBMIEDHBDOM == StageSide.NAN)
			{
				return true;
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(20u, IMGJCKONECM.GBMIEDHBDOM, IMGJCKONECM.NPKHNPLPEAI);
			if (IMGJCKONECM.NPKHNPLPEAI)
			{
				OBOONDNMPED<DICHJMGCDNK>();
			}
			return true;
		}

		protected bool JAGCAJDPFAE(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
		{
			ALJEALLLOAJ();
			return true;
		}

		protected bool IELIJAKALCB()
		{
			if (BEMLBKEDNLD)
			{
				if (Singleton<OGNDAJIEOHA>.Instance.NBKMBLKFDFK > 0)
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(20u, IMGJCKONECM.GBMIEDHBDOM, false);
					OBOONDNMPED<BFECGACOIKI>();
					BEMLBKEDNLD = false;
				}
				return true;
			}
			return false;
		}

		protected void POKNMPLHGLK(uint EBIKBKEKOHI, global::MKDDICDOMJM<IMACBEIAMOK> HDHFMFLADDJ)
		{
			OGAHJJLDFAI.POKNMPLHGLK(EBIKBKEKOHI);
			POKNMPLHGLK((int)EBIKBKEKOHI, HDHFMFLADDJ);
		}

		protected void EPOCNOHJOPB()
		{
			OGNDAJIEOHA oGNDAJIEOHA = IMGJCKONECM;
			GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(IMGJCKONECM.IMHKCEKGNAG);
			if (gEDOJPFMCMG != null)
			{
				KMGPOEMELIE(gEDOJPFMCMG, gEDOJPFMCMG.HCPKAHOHHNO);
				Singleton<MessageSystemEx>.Instance.SendMessage(221003u, oGNDAJIEOHA.JONCJHGAKLE, gEDOJPFMCMG);
			}
		}

		private bool CFCOLGEKDBA(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
		{
			IMGJCKONECM.JEPIDOGOOKG(IMGJCKONECM.GBMIEDHBDOM, (bool)KLEKEKBHFIK);
			DOIAAKIFOEE.IFGABDAGPOK = (bool)KLEKEKBHFIK;
			if (IMGJCKONECM.NPKHNPLPEAI)
			{
				OBOONDNMPED<DICHJMGCDNK>();
			}
			return true;
		}
	}

	public class NHGMNAJDMOM : GGBGFEBMBIA
	{
		public NHGMNAJDMOM()
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 440350196;
			/*Error: End of method reached without returning.*/;
		}

		public override void GDFIIIIBNKO(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP, object LCHDHKPOFMB = null)
		{
			base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
			FJGINOAJPNF(ABMFGNDBCDL.BossNameplate, JLDANEKNAAH: false);
			AJFFIPEEMKH.IIHMKDNGOAA.gameObject.SetActive(value: false);
		}

		public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP, global::LKIEDBJHDOG<IMACBEIAMOK> PPDCFMMNJGJ)
		{
			base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
			AJFFIPEEMKH.IIHMKDNGOAA.gameObject.SetActive(value: true);
			OGAHJJLDFAI?.BPIJLOBLHMO?.EKGIFIOJFDL();
			if (Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM?.LEADNIFHFPD != null)
			{
				AJFFIPEEMKH.IMGHHAHBBPN();
				OGAHJJLDFAI.PCHINCCPEPM();
			}
		}

		protected override bool JHDKOFELFFN(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
		{
			if (!(bool)KLEKEKBHFIK)
			{
				if (Singleton<OGNDAJIEOHA>.Instance.NPKHNPLPEAI)
				{
					OBOONDNMPED<DICHJMGCDNK>();
				}
				else if (Singleton<OGNDAJIEOHA>.Instance.GBMIEDHBDOM == StageSide.Player1 && Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE != null)
				{
					GLJBMJHEEPD();
				}
				else if (Singleton<OGNDAJIEOHA>.Instance.GBMIEDHBDOM == StageSide.Player2)
				{
					OBOONDNMPED<JONHHFIIGDD>();
				}
			}
			return true;
		}
	}

	public interface GAOJNLAAMNI
	{
		bool ILBCHGPHLAP(KeyCode ENOPGNALLNL);
	}

	public interface CMIKBIPJAIL
	{
		bool GFJOFAGGKLH(KeyCode ENOPGNALLNL);
	}

	public interface DPPBCOJFAMG
	{
		bool EJJFGPICANN(KeyCode ENOPGNALLNL);
	}

	public class IIDGLGCMEHH
	{
		[CompilerGenerated]
		private sealed class BMMIMHHGPNG
		{
			public IIDGLGCMEHH _003C_003E4__this;

			public KeyCode keyCode;

			internal void HIFFEMHMKKN()
			{
				_003C_003E4__this.GFJOFAGGKLH(keyCode);
			}

			internal void MEOAFNHENLD()
			{
				_003C_003E4__this.ILBCHGPHLAP(keyCode);
			}

			internal void CLLGNICGKOJ()
			{
				_003C_003E4__this.EJJFGPICANN(keyCode);
			}

			public BMMIMHHGPNG()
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

		private IMACBEIAMOK OGAHJJLDFAI;

		private HashSet<KeyCode> APNGDMGKPOD = new HashSet<KeyCode>();

		private void ILBCHGPHLAP(KeyCode ENOPGNALLNL)
		{
			if (!Singleton<POIKMNKBCAF>.Instance.LMJOHLCNKHD && !Singleton<POIKMNKBCAF>.Instance.BJDBHIDHPNO && Singleton<OGNDAJIEOHA>.Instance.ENGPICKCHCL.KLLDNJCCDNL(ENOPGNALLNL) && (OGAHJJLDFAI.FFFGAJGEOLP == null || !(OGAHJJLDFAI.FFFGAJGEOLP.LNIBOOHEIAD is GAOJNLAAMNI gAOJNLAAMNI) || !gAOJNLAAMNI.ILBCHGPHLAP(ENOPGNALLNL)))
			{
				switch (ENOPGNALLNL)
				{
				case KeyCode.Q:
					OGAHJJLDFAI.AFHAHNGKODH(null);
					break;
				case KeyCode.E:
					OGAHJJLDFAI.FNJEOCMIELC(null);
					break;
				case KeyCode.Z:
					OGAHJJLDFAI.GHJINGEHKHC.HKEANKPBAED();
					break;
				}
			}
		}

		public static void KIMMALGDLBN(Button ILBHDFODPJI)
		{
			if (ILBHDFODPJI.gameObject.activeInHierarchy && ILBHDFODPJI.enabled && ILBHDFODPJI.interactable)
			{
				ILBHDFODPJI.onClick.Invoke();
			}
		}

		public void Update()
		{
		}

		private void EJJFGPICANN(KeyCode ENOPGNALLNL)
		{
			if (!Singleton<POIKMNKBCAF>.Instance.LMJOHLCNKHD && !Singleton<POIKMNKBCAF>.Instance.BJDBHIDHPNO && OGAHJJLDFAI.FFFGAJGEOLP != null && OGAHJJLDFAI.FFFGAJGEOLP.LNIBOOHEIAD is DPPBCOJFAMG dPPBCOJFAMG)
			{
				dPPBCOJFAMG.EJJFGPICANN(ENOPGNALLNL);
			}
		}

		private void GFJOFAGGKLH(KeyCode ENOPGNALLNL)
		{
			if (Singleton<POIKMNKBCAF>.Instance.LMJOHLCNKHD || Singleton<POIKMNKBCAF>.Instance.BJDBHIDHPNO || !Singleton<OGNDAJIEOHA>.Instance.ENGPICKCHCL.KLLDNJCCDNL(ENOPGNALLNL) || (OGAHJJLDFAI.FFFGAJGEOLP != null && OGAHJJLDFAI.FFFGAJGEOLP.LNIBOOHEIAD is CMIKBIPJAIL cMIKBIPJAIL && ((ENOPGNALLNL == KeyCode.Mouse1 && OGAHJJLDFAI.KFCOAJPGLMO) || cMIKBIPJAIL.GFJOFAGGKLH(ENOPGNALLNL))))
			{
				return;
			}
			switch (ENOPGNALLNL)
			{
			case KeyCode.Escape:
				if (OGAHJJLDFAI.FFFGAJGEOLP != null && (OGAHJJLDFAI.FFFGAJGEOLP.LNIBOOHEIAD is KBEABDFFONN || OGAHJJLDFAI.FFFGAJGEOLP.LNIBOOHEIAD is IDKCPCIGGPF))
				{
					if (!OGAHJJLDFAI.GHJINGEHKHC.MMPKBDFLHJO() && !OGAHJJLDFAI.KFCOAJPGLMO)
					{
						KIMMALGDLBN(OGAHJJLDFAI.GHJINGEHKHC.LOHCPNIDDDA);
						KIMMALGDLBN(OGAHJJLDFAI.GHJINGEHKHC.EANKDCDFJAI);
					}
				}
				else
				{
					KIMMALGDLBN(OGAHJJLDFAI.HFFOFCMHGFD.PHINPJBEJAI);
				}
				break;
			case KeyCode.Space:
				KIMMALGDLBN(OGAHJJLDFAI.GHJINGEHKHC.OCPCNKCCLEC);
				KIMMALGDLBN(OGAHJJLDFAI.GHJINGEHKHC.KLAIJALFFHB);
				break;
			case KeyCode.End:
				KIMMALGDLBN(OGAHJJLDFAI.HFFOFCMHGFD.IKKGOEIHJKL);
				break;
			case KeyCode.Equals:
				KIMMALGDLBN(OGAHJJLDFAI.HFFOFCMHGFD.ODHPJNMEBPG);
				break;
			case KeyCode.C:
				KIMMALGDLBN(OGAHJJLDFAI.GNOIKLMHKHD.CICFIDPHPJN.GPDFKPNOIOF);
				break;
			case KeyCode.F:
				KIMMALGDLBN(OGAHJJLDFAI.HFFOFCMHGFD.GOJOODFMCHB);
				break;
			case KeyCode.Q:
				OGAHJJLDFAI.CHDJNHLLJAL(null);
				break;
			case KeyCode.E:
				OGAHJJLDFAI.BGIBDMAFNPM(null);
				break;
			case KeyCode.Y:
			{
				GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.BIMCLOHHBJJ();
				if (gEDOJPFMCMG != null)
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(5001203u, gEDOJPFMCMG);
					Singleton<MessageSystemEx>.Instance.SendMessage(221037u, gEDOJPFMCMG.AEMIODFJKKJ.BMPKMJAHGJB, 0f);
				}
				break;
			}
			case KeyCode.R:
				if (OGAHJJLDFAI.AJICJAFEELN[23] && !Singleton<OGNDAJIEOHA>.Instance.NJFDMCHBFHK)
				{
					KIMMALGDLBN(OGAHJJLDFAI.HFFOFCMHGFD.EFHCNINGFHE);
				}
				break;
			case KeyCode.T:
				if (OGAHJJLDFAI.AJICJAFEELN[5])
				{
					KIMMALGDLBN(OGAHJJLDFAI.HFFOFCMHGFD.IKKGOEIHJKL);
				}
				break;
			case KeyCode.O:
				if (OGAHJJLDFAI.AJICJAFEELN[1])
				{
					KIMMALGDLBN(OGAHJJLDFAI.HFFOFCMHGFD.HMDKHFPBMFC);
				}
				break;
			case KeyCode.Tab:
				if (OGAHJJLDFAI.FFFGAJGEOLP != null && OGAHJJLDFAI.FFFGAJGEOLP.LNIBOOHEIAD is BFECGACOIKI)
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(5001230u, true);
				}
				else
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(5001229u, true);
				}
				break;
			case KeyCode.LeftShift:
				if (OGAHJJLDFAI.FFFGAJGEOLP != null && OGAHJJLDFAI.FFFGAJGEOLP.LNIBOOHEIAD is BFECGACOIKI)
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(5001230u, false);
				}
				else
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(5001229u, false);
				}
				break;
			case KeyCode.Alpha1:
				if (!OGAHJJLDFAI.GHJINGEHKHC.MMPKBDFLHJO())
				{
					OGAHJJLDFAI.GHJINGEHKHC.KOLMICAJKDD(0);
				}
				break;
			case KeyCode.Alpha2:
				if (!OGAHJJLDFAI.GHJINGEHKHC.MMPKBDFLHJO())
				{
					OGAHJJLDFAI.GHJINGEHKHC.KOLMICAJKDD(1);
				}
				break;
			case KeyCode.Alpha3:
				if (!OGAHJJLDFAI.GHJINGEHKHC.MMPKBDFLHJO())
				{
					OGAHJJLDFAI.GHJINGEHKHC.KOLMICAJKDD(2);
				}
				break;
			case KeyCode.Alpha4:
				if (!OGAHJJLDFAI.GHJINGEHKHC.MMPKBDFLHJO())
				{
					OGAHJJLDFAI.GHJINGEHKHC.KOLMICAJKDD(3);
				}
				break;
			case KeyCode.Alpha5:
				if (!OGAHJJLDFAI.GHJINGEHKHC.MMPKBDFLHJO())
				{
					OGAHJJLDFAI.GHJINGEHKHC.KOLMICAJKDD(4);
				}
				break;
			case KeyCode.Alpha6:
				if (!OGAHJJLDFAI.GHJINGEHKHC.MMPKBDFLHJO())
				{
					OGAHJJLDFAI.GHJINGEHKHC.DOCCIIEPPIP(0);
				}
				break;
			case KeyCode.Mouse1:
				if (!OGAHJJLDFAI.GHJINGEHKHC.MMPKBDFLHJO() && !OGAHJJLDFAI.KFCOAJPGLMO)
				{
					KIMMALGDLBN(OGAHJJLDFAI.GHJINGEHKHC.LOHCPNIDDDA);
					KIMMALGDLBN(OGAHJJLDFAI.GHJINGEHKHC.EANKDCDFJAI);
				}
				break;
			}
		}

		public void MHEEICBDOEE()
		{
			OGAHJJLDFAI.KOLLBCBJPCF.BMEMGGNDHLN();
			APNGDMGKPOD.Clear();
		}

		public IIDGLGCMEHH(IMACBEIAMOK DOOKDDOEPED)
		{
			OGAHJJLDFAI = DOOKDDOEPED;
			CPABNECANMF(KeyCode.End);
			CPABNECANMF(KeyCode.V);
			foreach (KeyValuePair<OBNOPBOOFPD, List<KeyCode>> item in Singleton<OGNDAJIEOHA>.Instance.ENGPICKCHCL.CGBLNOEKJNG)
			{
				foreach (KeyCode item2 in item.Value)
				{
					CPABNECANMF(item2);
				}
			}
		}

		public static void LJLJOAFMEAB(Toggle HAGHHHCGFKO)
		{
			if (HAGHHHCGFKO.gameObject.activeInHierarchy && HAGHHHCGFKO.enabled && HAGHHHCGFKO.interactable)
			{
				HAGHHHCGFKO.isOn = !HAGHHHCGFKO.isOn;
			}
		}

		protected void CPABNECANMF(KeyCode ENOPGNALLNL)
		{
			BMMIMHHGPNG CS_0024_003C_003E8__locals11 = new BMMIMHHGPNG();
			CS_0024_003C_003E8__locals11._003C_003E4__this = this;
			CS_0024_003C_003E8__locals11.keyCode = ENOPGNALLNL;
			if (!APNGDMGKPOD.Contains(CS_0024_003C_003E8__locals11.keyCode))
			{
				APNGDMGKPOD.Add(CS_0024_003C_003E8__locals11.keyCode);
				OGAHJJLDFAI.KOLLBCBJPCF.CPABNECANMF(CS_0024_003C_003E8__locals11.keyCode, () =>
				{
					CS_0024_003C_003E8__locals11._003C_003E4__this.GFJOFAGGKLH(CS_0024_003C_003E8__locals11.keyCode);
				}, () =>
				{
					CS_0024_003C_003E8__locals11._003C_003E4__this.EJJFGPICANN(CS_0024_003C_003E8__locals11.keyCode);
				}, () =>
				{
					CS_0024_003C_003E8__locals11._003C_003E4__this.ILBCHGPHLAP(CS_0024_003C_003E8__locals11.keyCode);
				}, 0.5f);
			}
		}
	}

	public class DBNMGIIDJAE
	{
		private LuaBindingNew EBPOFLJGDIC;

		private GameObject EHINKEJEODJ;

		private Transform EPNPDEPBOCK;

		private Image EMOOPGHKCBM;

		private Image FKOHBKHHIOA;

		private Transform DAHAINGEJBG;

		private Text ACAINDFKLGC;

		private Text GHPJGBCOIBO;

		private GEDOJPFMCMG OGAHJJLDFAI;

		private IMACBEIAMOK FIHIPAOPNKL;

		private Animator EOBHELMIIEL;

		private Transform OHJCOEAIOAO;

		private Transform FOJBJEIPBDD;

		private AJKNCHEJGEA EACLBHHMCKJ;

		private Transform JPCODGFKEGC;

		private Image JLLKIHLGIEH;

		public DBNMGIIDJAE(Transform NMMILDIJDLE, IMACBEIAMOK DOOKDDOEPED)
		{
			EHINKEJEODJ = Singleton<KACKDCBAFGE>.Instance.LPDINHOOIPE<GameObject>("Combat/CombatChrStateTipInfoItem.prefab", NMMILDIJDLE);
			EHINKEJEODJ.KJKHOEOBEPE(JLDANEKNAAH: true);
			EBPOFLJGDIC = EHINKEJEODJ.transform.GetComponent<LuaBindingNew>();
			EMOOPGHKCBM = EBPOFLJGDIC.GMBACJEEACH<Image>("mImageHead");
			ACAINDFKLGC = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextBottomNum");
			GHPJGBCOIBO = EBPOFLJGDIC.GMBACJEEACH<Text>("mTextTopNum");
			EOBHELMIIEL = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator");
			DAHAINGEJBG = EBPOFLJGDIC.GMBACJEEACH<Transform>("mTransArrow");
			OHJCOEAIOAO = EBPOFLJGDIC.GMBACJEEACH<Transform>("mTransBottomNum");
			FOJBJEIPBDD = EBPOFLJGDIC.GMBACJEEACH<Transform>("mTransTopNum");
			JPCODGFKEGC = EBPOFLJGDIC.GMBACJEEACH<Transform>("mTransKill");
			JLLKIHLGIEH = DAHAINGEJBG.GetComponent<Image>();
			FIHIPAOPNKL = DOOKDDOEPED;
			EOBHELMIIEL.keepAnimatorControllerStateOnDisable = true;
		}

		public void LPGHBBNLIFA(GEDOJPFMCMG DJKCIMOBOCM)
		{
			EACLBHHMCKJ?.OFCHJEBIIKP();
			EACLBHHMCKJ?.CMDIPCEEPHO();
			EMOOPGHKCBM.sprite = APCFNMEIDEM.MGDHICNJGFG(DJKCIMOBOCM.BOJNNPENBGF.NMNNDHHFFIC, DJKCIMOBOCM.BOJNNPENBGF.BFBADFOJAOI);
			OGAHJJLDFAI = DJKCIMOBOCM;
			string text = (FEIGEFKHBMM.KNHLHBEEDKK(Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB, DJKCIMOBOCM.HPMLIOLJFFH) ? JCDJGMKHCPD.CDPLICLJCCI[0] : JCDJGMKHCPD.CDPLICLJCCI[1]);
			ColorUtility.TryParseHtmlString("#" + text, out var color);
			JLLKIHLGIEH.color = color;
			Update();
			JJKNHEHBEAA(JLDANEKNAAH: false);
		}

		public void Update()
		{
			if (OGAHJJLDFAI.AEMIODFJKKJ is BOJFGPGNBNC bOJFGPGNBNC)
			{
				bool flag = bOJFGPGNBNC.GENHMNKEKID && bOJFGPGNBNC.JMPMDLNJKKJ();
				FPNPPHIPMGF(!flag);
				if (!flag)
				{
					FIHIPAOPNKL.KDNCGDBILIN(OGAHJJLDFAI.AEMIODFJKKJ.BMPKMJAHGJB, out var CFCFMOMKBNG, out var LGICCMEPDIA);
					EHINKEJEODJ.transform.localPosition = CFCFMOMKBNG;
					DAHAINGEJBG.eulerAngles = LGICCMEPDIA;
					OHJCOEAIOAO.gameObject.KJKHOEOBEPE(LGICCMEPDIA.z > 0f);
					FOJBJEIPBDD.gameObject.KJKHOEOBEPE(LGICCMEPDIA.z <= 0f);
				}
			}
		}

		public void AKPGFBCHOBE(bool GJNONNLBMBE)
		{
			if (GJNONNLBMBE)
			{
				IGBJEECECJE(null);
				return;
			}
			EOBHELMIIEL?.ResetTrigger("FadeIn");
			EOBHELMIIEL?.ResetTrigger("FadeOut");
			EOBHELMIIEL?.SetTrigger("FadeOut");
			EACLBHHMCKJ = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, IGBJEECECJE);
		}

		private void CIACOIMEBJL()
		{
			EOBHELMIIEL.Rebind();
		}

		public void JJKNHEHBEAA(bool JLDANEKNAAH)
		{
			JPCODGFKEGC.KJKHOEOBEPE(JLDANEKNAAH);
		}

		public void FMDAABACNOI(int IMBDBDFDNLH, string ABKFNBEJDKK, int PAPJDGEPNMB)
		{
			ACAINDFKLGC.text = IMBDBDFDNLH.ToString();
			GHPJGBCOIBO.text = IMBDBDFDNLH.ToString();
			CIACOIMEBJL();
			EOBHELMIIEL.SetTrigger("FadeIn");
			switch (ABKFNBEJDKK)
			{
			case "hit":
				EOBHELMIIEL.SetTrigger("1_Base");
				EOBHELMIIEL.SetInteger("SwitchColor", PAPJDGEPNMB);
				break;
			case "crit":
				EOBHELMIIEL.SetTrigger("2_Crit");
				EOBHELMIIEL.SetInteger("SwitchColor", PAPJDGEPNMB);
				break;
			case "#00ff00":
				EOBHELMIIEL.SetTrigger("1_Base");
				EOBHELMIIEL.SetInteger("SwitchColor", 8);
				break;
			default:
				UnityEngine.Debug.LogError("Error msg type  " + ABKFNBEJDKK);
				break;
			}
			EOBHELMIIEL.Update(0f);
		}

		public void FPNPPHIPMGF(bool JLDANEKNAAH)
		{
			EHINKEJEODJ.KJKHOEOBEPE(JLDANEKNAAH);
		}

		private void IGBJEECECJE(object BPNAMLNEDMJ)
		{
			FPNPPHIPMGF(JLDANEKNAAH: false);
			FIHIPAOPNKL.BBNCBMJNFGN(this);
		}

		public void MHEEICBDOEE()
		{
			if (EHINKEJEODJ != null)
			{
				UnityEngine.Object.Destroy(EHINKEJEODJ);
			}
			EACLBHHMCKJ?.OFCHJEBIIKP();
			EACLBHHMCKJ?.CMDIPCEEPHO();
		}
	}

	public enum GNMHOFPMAOK
	{
		Normal,
		Move,
		MoveCom,
		InSkill
	}

	[Flags]
	public enum CNHHFKNKAJP
	{
		None = 0,
		Common = 1,
		AutoTpsCamera = 2
	}

	[CompilerGenerated]
	private sealed class MBABAHFCOOL : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public IMACBEIAMOK _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and I
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((nint)/*Error near IL_0006: Stack underflow*/ > (nint)((IntPtr[])/*Error near IL_0004: Stack underflow*/)[checked((int)/*Error near IL_0003: Stack underflow*/)])
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and I
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((nint)/*Error near IL_0006: Stack underflow*/ > (nint)((IntPtr[])/*Error near IL_0004: Stack underflow*/)[checked((int)/*Error near IL_0003: Stack underflow*/)])
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public MBABAHFCOOL(int _003C_003E1__state)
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
			IMACBEIAMOK iMACBEIAMOK = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = new WaitForSeconds(4f);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				iMACBEIAMOK.HFFOFCMHGFD?.LEHCDCFOCGM?.gameObject?.SetActive(value: false);
				return false;
			}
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
	private sealed class LHMGGEPGGCI
	{
		public IMACBEIAMOK _003C_003E4__this;

		public DNJBEJGCEKM msg;

		internal void EPNBEBGBEKO(object o)
		{
			_003C_003E4__this.EKDOMDOGMCC(msg);
		}

		public LHMGGEPGGCI()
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
	private sealed class PFFHHLDOFGE
	{
		public IMACBEIAMOK _003C_003E4__this;

		public bool active;

		public PFFHHLDOFGE()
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

		internal void NNEEJHNMHJK(object o)
		{
			if (_003C_003E4__this.GHJINGEHKHC != null)
			{
				_003C_003E4__this.GHJINGEHKHC.CANADHBCBKI(active);
			}
			_003C_003E4__this.IHLLMBMGNKD = null;
		}

		internal void MBHJAHCAKGJ(object o)
		{
			_003C_003E4__this.CLEFKKDNNPJ(OLICAOEPFLD: true, JLKFDPOHOPG: true);
			_003C_003E4__this.HFFOFCMHGFD.HMDKHFPBMFC.NPHPGCCJMMO(JLDANEKNAAH: false);
			_003C_003E4__this.HFFOFCMHGFD.HMDKHFPBMFC.gameObject.PJBGPBFBANL(NMBFAHLNFFF: true, PIMBOIHDNAI.BattleListAuto, _003C_003E4__this.ADHIPGMPEAO.PLIAKPIMEOB);
		}
	}

	private Vector3 GHGPICADOBN;

	private float CGDKDPOCBIE;

	private Camera IDIFDAKBCOE;

	private Dictionary<long, DBNMGIIDJAE> DAFJIIFIOGP;

	private List<DBNMGIIDJAE> LCKNIAELLCM;

	private Vector2 ICLJDIPHCCA;

	private int DMGPHGFGBAN = 20;

	private bool KBPPFCMFOGE;

	private Dictionary<uint, DLDIBPAPIAL> NFBKLAOCNLK = new Dictionary<uint, DLDIBPAPIAL>();

	private Dictionary<long, GPHJDJMCNGL> OOBNEGDJNDC = new Dictionary<long, GPHJDJMCNGL>();

	private readonly List<GameObject> MLKJBKIDPPM = new List<GameObject>();

	private NNPGFBIDBDK KHFOCAKGCHF;

	private EECABIEPBKJ BJMOJDKGAEI;

	private bool FIGIOMGOIMI;

	private LFAFLFANGFO CAHLNFJLNKL;

	private MCKPPIFHLGM HLHGGHHHNIH;

	public long NBCCODHEJLA;

	public long NAHMKKPKFBN;

	private bool LHOHIGMGPOG;

	private bool NNCCMOCPMMH;

	private bool BMAEKCBKMOC;

	private SceneScanLine LNNHKLKEEBP;

	private GameObject OJGBNCGHDKG;

	private bool IOKOBJJELJB;

	private float FBOCLCADGAE;

	private uint EOKJKIBGLGN;

	private float NDHGGFBLACF;

	private uint LBGFCKOCDCK;

	private uint PPGDNLCMLCH;

	private bool HBNMJFMKBHB;

	private StageSide LMBKHAFDNGP = StageSide.Player1;

	public GameObject NPEPNEJPKHL;

	public ILJEJFFHHDF ILJEJFFHHDF;

	public IMDBABMLGGA IMDBABMLGGA;

	public OOHONGGMDCH LAGOEFMKJAK;

	public GNOIKLMHKHD GNOIKLMHKHD;

	public GHJINGEHKHC GHJINGEHKHC;

	public EDOBNLMGDBC EDOBNLMGDBC;

	public BNOBGDLBPPM BNOBGDLBPPM;

	public BNOBGDLBPPM FHIOEMANHCC;

	public IIHDGNAOLPM IIHDGNAOLPM;

	public AOAPPCAKBEK AOAPPCAKBEK;

	public HBJELOBGBJN HFFOFCMHGFD;

	public Transform JIPEHOMAJNO;

	public HDDIAKLCDEP HDDIAKLCDEP;

	public NDLNOPMJBID NDLNOPMJBID;

	public POBPPKLICBJ POBPPKLICBJ;

	public MLIFOHBGKOG MLIFOHBGKOG;

	public MLIFOHBGKOG LNEPBFKFNLJ;

	private MLIFOHBGKOG.IICBMNDCJOB PMJFLCCCJDP;

	public KOCJPKBPBKN KOCJPKBPBKN;

	public DIKFBIGDBGC DIKFBIGDBGC;

	private KKNPKBIJDCK OCJBFOGOFEG;

	private Button JPAKDANPKGI;

	public Transform KMBMIOGIADG;

	public AJKNCHEJGEA IHLLMBMGNKD;

	private KFDHGMEAEDF CPGDIDBFPHH;

	public COFKOADEIAK PBFFLGPJOCI;

	public DOIAAKIFOEE.JEIFNAKHAIM LJLEGLFNIEE;

	private BAOMMGKLFOI IFHBNLBMBCL;

	private OGNDAJIEOHA ADHIPGMPEAO = Singleton<OGNDAJIEOHA>.Instance;

	[CompilerGenerated]
	private global::KNKMJFCBJNF<IMACBEIAMOK> IKAICLENNPP__BackingField;

	private IIDGLGCMEHH CADOEAMIIOJ;

	private LIKFGFEKDMF ACNCIFKAEED;

	private ANOFBKEOGPO DJOAJFIEEKO;

	private int IPEIGOHHCHK;

	[CompilerGenerated]
	private PIHCAOCMHFB EANFCOFDJNF__BackingField;

	private Dictionary<KGCNKMIJKON, object> GOKIADHJDNL = new Dictionary<KGCNKMIJKON, object>();

	private HashSet<uint> CEAIHOFKPCB = new HashSet<uint>();

	private JEFNCBOFMMD DLBPFOFAKEA = new JEFNCBOFMMD();

	[CompilerGenerated]
	private HIDInputBindMainPage JMEPNDENEJM__BackingField;

	[CompilerGenerated]
	private HIDInputBindPage KHAHKBLLFNJ__BackingField;

	[CompilerGenerated]
	private HIDInputBindPage AHIDFNANHCO__BackingField;

	[CompilerGenerated]
	private HIDInputBindPage IACGIGIFAAP__BackingField;

	private ScrollListChild NICNFLEMAKF;

	private List<long> BFIGFLGGDOP = new List<long>();

	private CMNMBFLLOEL CBNHKFAGOPD;

	private AJKNCHEJGEA HCJJCDLMEBL;

	private AJKNCHEJGEA FCNGKMBFKJA;

	private bool[] AJICJAFEELN = new bool[29];

	private LinePathCtrl DKPEKINMMKB;

	protected GameObject MEEDMDMIPFM;

	protected GameObject CIJODFPPDIP;

	protected List<OIIAKCLLEDI> KPMMEGKPEHG = new List<OIIAKCLLEDI>();

	protected List<AAKDJMHNGKL> HAIIAODJIOH = new List<AAKDJMHNGKL>();

	protected List<LLHJJHENFNM> FCDKJGMHMHI = new List<LLHJJHENFNM>();

	protected List<FKHKNGLGJCA> OGLDOFHBDIP = new List<FKHKNGLGJCA>();

	protected List<IELHDHPMPMJ> FLJNIGPHIOF = new List<IELHDHPMPMJ>();

	public BEGKIMCPPPN KPEKBFMKLKN;

	protected Dictionary<long, GameObject> KGBDEKKAHGL = new Dictionary<long, GameObject>(8);

	protected Dictionary<long, GameObject> CJFEHIPPHPB = new Dictionary<long, GameObject>(8);

	protected Dictionary<long, GameObject> EAAGINGIGGN = new Dictionary<long, GameObject>(8);

	protected Dictionary<long, GameObject> LLOMLOMJKMO = new Dictionary<long, GameObject>(8);

	protected Dictionary<long, GameObject> ALIKOHDBNDA = new Dictionary<long, GameObject>(8);

	protected Dictionary<long, GameObject> POAOOHBJOMG = new Dictionary<long, GameObject>(8);

	public static string PDMBAFGAANK;

	public static string MLCFEMPGIOC;

	private NamePlateUpdateHelper JFENADMJAHN;

	private Camera LBIENJNLDJC;

	private Canvas JHEBGGACNIK;

	private Vector3 NIAJMJELPBG;

	private Quaternion NNPDPBHBHHH = Quaternion.identity;

	private bool OJEMPNBFPND;

	private bool EAFGHOLMCEP;

	private Dictionary<long, GNMHOFPMAOK> LLKFFALDOOO = new Dictionary<long, GNMHOFPMAOK>();

	private CNHHFKNKAJP DMACAHCCJLF;

	public EECABIEPBKJ EECABIEPBKJ => BJMOJDKGAEI;

	public bool KFCOAJPGLMO => FIGIOMGOIMI;

	public global::KNKMJFCBJNF<IMACBEIAMOK> FFFGAJGEOLP
	{
		[CompilerGenerated]
		get
		{
			return IKAICLENNPP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IKAICLENNPP__BackingField = value;
		}
	}

	public PIHCAOCMHFB PIHCAOCMHFB
	{
		[CompilerGenerated]
		get
		{
			return EANFCOFDJNF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EANFCOFDJNF__BackingField = value;
		}
	}

	public HIDInputBindMainPage MHABAKONHBO
	{
		[CompilerGenerated]
		get
		{
			return JMEPNDENEJM__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JMEPNDENEJM__BackingField = value;
		}
	}

	public HIDInputBindPage BPIJLOBLHMO
	{
		[CompilerGenerated]
		get
		{
			return KHAHKBLLFNJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KHAHKBLLFNJ__BackingField = value;
		}
	}

	public HIDInputBindPage JALIIEPGPNL
	{
		[CompilerGenerated]
		get
		{
			return AHIDFNANHCO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AHIDFNANHCO__BackingField = value;
		}
	}

	public HIDInputBindPage JMKGNOPJIOH
	{
		[CompilerGenerated]
		get
		{
			return IACGIGIFAAP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IACGIGIFAAP__BackingField = value;
		}
	}

	private BAOMMGKLFOI ELJAAJIPCKH
	{
		get
		{
			if (IFHBNLBMBCL == null)
			{
				IFHBNLBMBCL = Singleton<BAOMMGKLFOI>.Instance;
			}
			return IFHBNLBMBCL;
		}
	}

	private void AACCKCIFADA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		ILJEJFFHHDF?.EDCPAHMMPKP(null, FEFFIGKPGFD: true);
		LAGOEFMKJAK?.EDCPAHMMPKP(null, FEFFIGKPGFD: true);
		if (IMDBABMLGGA != null)
		{
			IMDBABMLGGA.EDCPAHMMPKP();
		}
	}

	private void LIBFDOEIPNE()
	{
		FODLCKOECJD();
	}

	private void ICMBJDENHKC()
	{
		if (CAHLNFJLNKL == null && Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is OFFJEHPJNCP)
		{
			CAHLNFJLNKL = ADHIPGMPEAO.NBIBKCPKFHF<LFAFLFANGFO>();
		}
		if (HLHGGHHHNIH == null && Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB is OFFJEHPJNCP)
		{
			HLHGGHHHNIH = ADHIPGMPEAO.IMGJCKONECM.PHOLBPNDNGM;
		}
	}

	private void GGLOEBIEAMI(DNJBEJGCEKM IHIJNGMLPPK)
	{
		MBFILNLKJPD(JMIBAFKJDJF: true);
	}

	public void GFMFHKJNNOI(bool MLKJFMLFJFO, long DOHLDFIHFGL)
	{
		OIIAKCLLEDI oIIAKCLLEDI = BIBNBAELADF(DOHLDFIHFGL);
		if (MLKJFMLFJFO)
		{
			oIIAKCLLEDI?.APGKNBGBLAP();
		}
		else
		{
			oIIAKCLLEDI?.NBNMMOFBCDB();
		}
	}

	private void HDDPBEJFANP(GameObject LLJMDMEOLKJ, GEDOJPFMCMG IOJPEFJHEJM)
	{
		LLJMDMEOLKJ.transform.localScale = Vector3.one;
		LLJMDMEOLKJ.transform.SetParent(CIJODFPPDIP.transform);
		LLJMDMEOLKJ.transform.localPosition = Vector3.zero;
		Nameplate component = LLJMDMEOLKJ.GetComponent<Nameplate>();
		OIIAKCLLEDI oIIAKCLLEDI = new OIIAKCLLEDI();
		string nKMHIOIBMJN = ((IOJPEFJHEJM != null && Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB == IOJPEFJHEJM.HPMLIOLJFFH) ? MLCFEMPGIOC : PDMBAFGAANK);
		oIIAKCLLEDI.LPGHBBNLIFA(nKMHIOIBMJN, IOJPEFJHEJM, component);
		bool flag = true;
		if (IOJPEFJHEJM != null && IOJPEFJHEJM.AEMIODFJKKJ != null && !IOJPEFJHEJM.AEMIODFJKKJ.Equals(null))
		{
			flag = IOJPEFJHEJM.AEMIODFJKKJ.CLMHKIKNFKA;
		}
		bool flag2 = LNAJAOBGBAF();
		bool flag3 = IOJPEFJHEJM != null && (IOJPEFJHEJM.KHJNDMJFLDB | IOJPEFJHEJM.IIKLIGKJFEH);
		oIIAKCLLEDI.FPNPPHIPMGF((flag2 & flag) && !flag3);
		KPMMEGKPEHG.Add(oIIAKCLLEDI);
		if (IOJPEFJHEJM != null && !LLKFFALDOOO.ContainsKey(IOJPEFJHEJM.GPNEDNDNELJ))
		{
			LLKFFALDOOO.Add(IOJPEFJHEJM.GPNEDNDNELJ, GNMHOFPMAOK.Normal);
		}
		if (flag2)
		{
			KEJHFLLILNP(GJNONNLBMBE: true);
		}
		DMDONOCEFDN();
	}

	protected override void FALCDMCOLAO()
	{
		MEEDMDMIPFM.SetActive(value: false);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101126u, FMLAKMOAOBG);
		foreach (uint item in CEAIHOFKPCB)
		{
			Singleton<MessageSystemEx>.Instance.RemoveListener(item, EEKHCFIHBEP);
		}
		CEAIHOFKPCB.Clear();
		HCCKNKIPLLL(ECACABAAFDJ: false);
		ANAHJAPMGGI();
		KEJKKMEEHBF();
		CADOEAMIIOJ?.MHEEICBDOEE();
		CADOEAMIIOJ = null;
		LHOHIGMGPOG = false;
		JPNOPOCODEK();
		CGMAKBIJLIA();
		if (FFFGAJGEOLP != null)
		{
			FFFGAJGEOLP.KDJGOAOGOLM();
			FFFGAJGEOLP = null;
		}
		if (NPEPNEJPKHL != null)
		{
			UnityEngine.Object.Destroy(NPEPNEJPKHL);
		}
		EDOBNLMGDBC?.OONPKLNIDAK();
		EDOBNLMGDBC = null;
		if (FCNGKMBFKJA != null && !FCNGKMBFKJA.LLLONELJNAG)
		{
			FCNGKMBFKJA.OFCHJEBIIKP();
		}
		CPGDIDBFPHH.MHEEICBDOEE();
		ILJEJFFHHDF?.MHEEICBDOEE();
		ILJEJFFHHDF = null;
		IMDBABMLGGA?.GCOIBHGFMOC();
		IMDBABMLGGA = null;
		LAGOEFMKJAK?.MHEEICBDOEE();
		LAGOEFMKJAK = null;
		if (DJOAJFIEEKO != null)
		{
			DJOAJFIEEKO.MHEEICBDOEE();
			DJOAJFIEEKO = null;
		}
		if (OCJBFOGOFEG != null)
		{
			OCJBFOGOFEG.GCOIBHGFMOC();
			OCJBFOGOFEG = null;
		}
		HCJJCDLMEBL?.CMDIPCEEPHO();
		DebugCenter.Instance.MLOELOEPCIB(DOIAAKIFOEE.DJOCEAILIGL(DOIAAKIFOEE.JEIFNAKHAIM.Normal));
		LJLEGLFNIEE = DOIAAKIFOEE.JEIFNAKHAIM.BattleTwiceSpeed;
		if (KHFOCAKGCHF != null)
		{
			KHFOCAKGCHF.BCFPBHNMAOC();
		}
		KHFOCAKGCHF = null;
		if (BJMOJDKGAEI != null)
		{
			BJMOJDKGAEI.BCFPBHNMAOC();
			BJMOJDKGAEI?.MHEEICBDOEE();
		}
		BJMOJDKGAEI = null;
		AOAPPCAKBEK.MHEEICBDOEE();
		if (DKPEKINMMKB != null)
		{
			DKPEKINMMKB.BNMIMODLHDJ();
			DKPEKINMMKB = null;
		}
		if (IHLLMBMGNKD != null)
		{
			IHLLMBMGNKD.OFCHJEBIIKP();
		}
		GHJINGEHKHC?.MHEEICBDOEE();
		BNOBGDLBPPM?.MHEEICBDOEE();
		FHIOEMANHCC?.MHEEICBDOEE();
		GNOIKLMHKHD?.MHEEICBDOEE();
		HDDIAKLCDEP?.MHEEICBDOEE();
		POBPPKLICBJ?.GCOIBHGFMOC();
		MLIFOHBGKOG?.GCOIBHGFMOC();
		MLIFOHBGKOG = null;
		PMJFLCCCJDP?.GCOIBHGFMOC();
		PMJFLCCCJDP = null;
		LNEPBFKFNLJ?.GCOIBHGFMOC();
		LNEPBFKFNLJ = null;
		KOCJPKBPBKN?.GCOIBHGFMOC();
		KOCJPKBPBKN = null;
		DIKFBIGDBGC?.GCOIBHGFMOC();
		DIKFBIGDBGC = null;
		NDLNOPMJBID?.MHEEICBDOEE();
		HFFOFCMHGFD.MHEEICBDOEE();
		KHFOCAKGCHF?.MHEEICBDOEE();
		ACNCIFKAEED?.MHEEICBDOEE();
		ANGOAKFKKBL();
		Singleton<GCCMBJHLAPG>.Instance.GCOIBHGFMOC();
		OGGPILIKFED();
		KNPCCHMHNNB();
		JOCPAKLBNPP();
		base.FALCDMCOLAO();
	}

	private void FMLAKMOAOBG(DNJBEJGCEKM IHIJNGMLPPK)
	{
		Queue<OGNDAJIEOHA.ENDMMDMBANB> eGDMGJKHIKH = ADHIPGMPEAO.EGDMGJKHIKH;
		if (eGDMGJKHIKH != null)
		{
			while (eGDMGJKHIKH.Count > 0)
			{
				OGNDAJIEOHA.ENDMMDMBANB iHIJNGMLPPK = eGDMGJKHIKH.Dequeue();
				IIHDGNAOLPM?.EICDANMMHBO(iHIJNGMLPPK);
			}
		}
	}

	private void DLBLJPEACHM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		HFFOFCMHGFD.EPFELMIKKAE();
	}

	public void NDLPNJIEBNA()
	{
		foreach (KeyValuePair<long, GNMHOFPMAOK> item in LLKFFALDOOO)
		{
			if (item.Value == GNMHOFPMAOK.MoveCom)
			{
				OIIAKCLLEDI oIIAKCLLEDI = BIBNBAELADF(item.Key);
				if (oIIAKCLLEDI != null)
				{
					oIIAKCLLEDI.FPNPPHIPMGF(DIFGLDKONEM: false);
					GFMFHKJNNOI(MLKJFMLFJFO: false, item.Key);
				}
			}
		}
	}

	public void PMCOHLEGPPP()
	{
		DMDONOCEFDN();
		foreach (KeyValuePair<uint, DLDIBPAPIAL> item in NFBKLAOCNLK)
		{
			if (Singleton<OGNDAJIEOHA>.Instance.OEOKGIFEJKG == 0)
			{
				item.Value.EFMDKKEONNK(LHAKAMMMCHM: true);
			}
		}
	}

	private void ANCNJDGLCGD(string LOFOELMBDBM, UnityEngine.Object BPNAMLNEDMJ, object DMLAAAJAFLL)
	{
		HCMEGELGGDA iOJPEFJHEJM = DMLAAAJAFLL as HCMEGELGGDA;
		GameObject lLJMDMEOLKJ = (GameObject)BPNAMLNEDMJ;
		FBOKMLCNMBJ(lLJMDMEOLKJ, iOJPEFJHEJM);
	}

	public void ALAAHPBEKIJ(bool IMBDBDFDNLH)
	{
		HBNMJFMKBHB = IMBDBDFDNLH;
	}

	private void PEGFEJPECNF(uint ADGAEJOCILH)
	{
		if (OOBNEGDJNDC.TryGetValue(ADGAEJOCILH, out var value))
		{
			value.MEEDMDMIPFM.SetActive(value: false);
			if (!POAOOHBJOMG.ContainsKey(ADGAEJOCILH))
			{
				POAOOHBJOMG.Add(ADGAEJOCILH, value.MEEDMDMIPFM);
			}
			OOBNEGDJNDC.Remove(ADGAEJOCILH);
		}
	}

	public void FAEHGNMACFM(bool DIFGLDKONEM)
	{
		if (!DIFGLDKONEM)
		{
			PNJHNJGGOMC(HFFOFCMHGFD.NIPBAHOMLDJ.gameObject, ECACABAAFDJ: false);
		}
		int aNBGMENAJGI = 0;
		if (ADHIPGMPEAO.GBMIEDHBDOM == StageSide.NAN)
		{
			aNBGMENAJGI = 0;
		}
		StageSide stageSide = ADHIPGMPEAO.GBMIEDHBDOM;
		aNBGMENAJGI = OBKLLALLPLH(stageSide, aNBGMENAJGI);
		if (HFFOFCMHGFD.AMLGKCHLICP.gameObject.activeInHierarchy)
		{
			if (HHAHILANIMM(stageSide))
			{
				HFFOFCMHGFD.AMLGKCHLICP.SetInteger("Color", aNBGMENAJGI);
				return;
			}
			aNBGMENAJGI = OBKLLALLPLH(LMBKHAFDNGP, aNBGMENAJGI);
			HFFOFCMHGFD.AMLGKCHLICP.SetInteger("Color", aNBGMENAJGI);
		}
	}

	private void DOOJLPDDJFK()
	{
		KBKIMEJDJCO(DIFGLDKONEM: true);
	}

	private void EEKHCFIHBEP(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (FFFGAJGEOLP != null && FFFGAJGEOLP.LNIBOOHEIAD != null)
		{
			FFFGAJGEOLP.LNIBOOHEIAD.GetType();
			bool flag = FFFGAJGEOLP.CLOIGAPKOJL(IHIJNGMLPPK.PGLIFEADPLM, (int)IHIJNGMLPPK.GPNEDNDNELJ, IHIJNGMLPPK);
			if (!DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.BattleUILog))
			{
			}
		}
	}

	public void ABINEEIKGJG()
	{
		ADHIPGMPEAO.AJMJMLOJEIL = LJLEGLFNIEE;
		DebugCenter.Instance.MLOELOEPCIB(DOIAAKIFOEE.DJOCEAILIGL(LJLEGLFNIEE));
	}

	private void JPNOPOCODEK()
	{
		Singleton<KCKFAOPPOGK>.Instance.NPIJFDHBCOF -= KCNLKLHEGNI;
		Singleton<MessageSystemEx>.Instance.RemoveListener(26u, LNHNCBMFOPA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(25u, LKBLNBOGICP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(34u, KIEBIIMOJIC);
		Singleton<MessageSystemEx>.Instance.RemoveListener(19u, EGNBPFOOMCF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(45u, PFEJCNFHBMA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(55u, OMHCIHNBLIK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(15u, JMGCOILMCCG);
		Singleton<MessageSystemEx>.Instance.RemoveListener(9u, AGNLENPHCFK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(567u, BCBCNMILCKM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101046u, KODCJNBNFNI);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1u, DCAEEHKGINO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(617u, EFAIMHCOEJO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101096u, HLDHBODCHFK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1101u, LDDFCDMFICG);
		Singleton<MessageSystemEx>.Instance.RemoveListener(10u, OCPFEPFDODC);
		Singleton<MessageSystemEx>.Instance.RemoveListener(71u, DMMCGNKDODL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101031u, MHALALHBJOI);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101125u, CIAHFKCJDGE);
		Singleton<MessageSystemEx>.Instance.RemoveListener(604u, EAHOCDHNLBO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(69u, HPEMAEJEJAJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(639u, CMMOGGLDDOJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101137u, JFNKDMNMDLH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101098u, MPCLEPGHKMN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101140u, CBOPOLEANEJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101148u, GHNLPPGHNEG);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101149u, BPDDGKKGKLJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(642u, HFKCJAJCHGO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(610u, PIMEFFGDGOC);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101150u, JELHABCHMAO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101151u, LPKMGGMFDCO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(661u, OJFPKBCMNAL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(662u, JGMPIKDJJGE);
		Singleton<MessageSystemEx>.Instance.RemoveListener(47u, BDJLFLLBDIK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101167u, GLCPMLNBNFB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(4294967193u, BKDJKDFBCPO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(17u, HFMAKNGNCKO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101209u, AACCKCIFADA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1300u, PLCAJHPNEIH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(670u, INFEMKDJDKC);
		Singleton<MessageSystemEx>.Instance.RemoveListener(670u, DLBLJPEACHM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101171u, JFDLFGCICBN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(301060u, NJCJMHBCBNM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(300004u, FLGDKFABKJE);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101184u, CABKEMMFGHH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(663u, LLIDGPLIOFE);
		Singleton<MessageSystemEx>.Instance.RemoveListener(60u, ELOGIKMHKJE);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101187u, NECIANMAFFM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101193u, CNMPLOGNACA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101195u, GABBICINHBJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(84u, GOIMGBLHBPK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101198u, JLJOBDPCFCE);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101199u, OLBBPAHBJOL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101206u, ACCKDOLNHJK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101207u, MMAIFBOMAFJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(657u, IKOAPCAKPCL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(7u, NBEFJDCLNJB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(685u, BEMBFCOHLME);
		Singleton<MessageSystemEx>.Instance.RemoveListener(645u, GGLFDPAAILK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(646u, CHGNGLMAKGJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(689u, GKJKGIHAADJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(4009u, GCJMMKHLHPN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(221055u, MJLBFPDIIJM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101197u, CGLODLGDEPG);
		Singleton<MessageSystemEx>.Instance.RemoveListener(41u, HOFPMLHMPFD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(78u, IDJAOFMLINF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(707u, HEMMFAPMOBH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(85u, LOBICPJOEIJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101035u, OHGJDCDGDHF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(230014u, ECGAHNMEJKP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101214u, EKKHACDLLCP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(88u, HOKBKJCEMDF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(94u, PJMJMENKGKO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(95u, KLHDJJJMOJP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(732u, AGNHNILAEEB);
		EJMJMJKPEDE();
	}

	private void EKIPEBGPIBC(DLDIBPAPIAL IGEDPDBMKEG, uint KKGHFGOJGPJ, bool GEPPCBAKJNN, int KDIMDMFJLOD)
	{
		if (Singleton<OGNDAJIEOHA>.Instance.PACOKBOOLNI.TryGetValue(KKGHFGOJGPJ, out var value) && value.PHKAKDMIJGB())
		{
			bool kEKMKMCDPED = value.KEKMKMCDPED;
			bool lHAKAMMMCHM = false;
			if (IGEDPDBMKEG.BNFMIPDHKBK == KDIMDMFJLOD)
			{
				lHAKAMMMCHM = true;
			}
			else if (DOIAAKIFOEE.ABFFILNACLK == 0)
			{
				lHAKAMMMCHM = !kEKMKMCDPED;
			}
			else if (DOIAAKIFOEE.ABFFILNACLK == 1)
			{
				lHAKAMMMCHM = !GEPPCBAKJNN;
			}
			float mKNABCFNJPM = ((GEPPCBAKJNN || DOIAAKIFOEE.ABFFILNACLK == 0) ? 0f : DLDIBPAPIAL.ABJOGHMAAGF);
			IGEDPDBMKEG.FJCKNDEFDKB(lHAKAMMMCHM, mKNABCFNJPM);
		}
	}

	private void HDDPBEJFANP(GEDOJPFMCMG IOJPEFJHEJM)
	{
		if (IOJPEFJHEJM.GFBBPOKJGNF != GFBBPOKJGNF.kAlive || IOJPEFJHEJM.CPBHCKIFHKK)
		{
			return;
		}
		bool flag = false;
		if (KGBDEKKAHGL.Count > 0)
		{
			flag = !KGBDEKKAHGL.TryGetValue(IOJPEFJHEJM.GPNEDNDNELJ, out var value);
			if (!flag)
			{
				value.KJKHOEOBEPE(JLDANEKNAAH: true);
				HDDPBEJFANP(value, IOJPEFJHEJM);
				value.KJKHOEOBEPE(!IOJPEFJHEJM.LADOMFNPHAO && !IOJPEFJHEJM.KHJNDMJFLDB && !IOJPEFJHEJM.IIKLIGKJFEH);
				KGBDEKKAHGL.Remove(IOJPEFJHEJM.GPNEDNDNELJ);
			}
		}
		else
		{
			flag = true;
		}
		if (flag)
		{
			if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB.JNPLIJFMHMB == JNPLIJFMHMB.Reconnecting || IOJPEFJHEJM.BNFMIPDHKBK > 0)
			{
				Singleton<JIHMNDGPNMF>.Instance.FAFMDKNLKKH("Combat/HUDNameplate.prefab", EOHKHFEJGHJ, IOJPEFJHEJM);
			}
			else
			{
				Singleton<JIHMNDGPNMF>.Instance.ICIKGCOPEJC("Combat/HUDNameplate.prefab", EOHKHFEJGHJ, IOJPEFJHEJM);
			}
		}
	}

	private void PAOOPABFFHH(Animator JODIKCJCEIP, bool ECACABAAFDJ)
	{
		JODIKCJCEIP.ResetTrigger("FadeIn");
		JODIKCJCEIP.ResetTrigger("FadeOut");
		JODIKCJCEIP.SetTrigger(ECACABAAFDJ ? "FadeIn" : "FadeOut");
	}

	public void GNABCAEBEDL()
	{
		LLKFFALDOOO?.Clear();
		List<GEDOJPFMCMG> list = global::CBJBMMNFNCJ<List<GEDOJPFMCMG>>.BPNNBLKPKGL();
		Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI?.GNHCPMOBOMB(Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB, list);
		Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI?.BNAPEFONOMC(Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB, list);
		Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI?.HBFHFLNPJLO(Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB, list);
		Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI?.KFODEJOPCIC(Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB, list);
		foreach (GEDOJPFMCMG item in list)
		{
			if (item is JLHMKBPLDGB jLHMKBPLDGB)
			{
				if (jLHMKBPLDGB.BOJNNPENBGF.DNNMGNFMNJB)
				{
					ACNEFMLGFPM(item);
				}
				else if (!MFOJJCADFLK.FNGCCMMKDEK(jLHMKBPLDGB.HLHFOFNDINC.IAELMNIGCLG.EFBNCCHMFCE))
				{
					ALIBHNFLIPG(item);
				}
				foreach (GIINKEMJOJA item2 in jLHMKBPLDGB.BONNJGHCNBD)
				{
					OAPGPFCGHPA oAPGPFCGHPA = (OAPGPFCGHPA)item2;
					if (!item2.DEGJLAGLPCD.DMBNPEOACDM)
					{
						if (oAPGPFCGHPA.GFBBPOKJGNF != GFBBPOKJGNF.kDead && oAPGPFCGHPA.GFBBPOKJGNF != GFBBPOKJGNF.kWithdraw)
						{
							ACNEFMLGFPM(oAPGPFCGHPA);
						}
					}
					else if (!MFOJJCADFLK.FNGCCMMKDEK(item2.DEGJLAGLPCD.IAELMNIGCLG.EFBNCCHMFCE) && oAPGPFCGHPA.GFBBPOKJGNF != GFBBPOKJGNF.kDead && oAPGPFCGHPA.GFBBPOKJGNF != GFBBPOKJGNF.kWithdraw)
					{
						ALIBHNFLIPG(oAPGPFCGHPA);
					}
				}
			}
			else
			{
				if (!(item is HCMEGELGGDA hCMEGELGGDA))
				{
					continue;
				}
				if (!item.ABNKINHJJGO)
				{
					if (hCMEGELGGDA is BALGKLDJEIK bALGKLDJEIK && bALGKLDJEIK.GJOEDMDBMHL())
					{
						FBOKMLCNMBJ(bALGKLDJEIK);
					}
				}
				else
				{
					ACNEFMLGFPM(hCMEGELGGDA);
					LFBACCGNJIA(hCMEGELGGDA);
				}
			}
		}
	}

	private void IKCDKOFHGOD(StageSide DLCEBANEPAK)
	{
		LBGFCKOCDCK = 0u;
		StageSide stageSide = ADHIPGMPEAO.PLPMIMIMGCB;
		if (DLCEBANEPAK == stageSide)
		{
			NDHGGFBLACF = Time.realtimeSinceStartup;
			uint num = ADHIPGMPEAO.IGBLLONHDDJ();
			if (num != 0)
			{
				LBGFCKOCDCK = num;
				PPGDNLCMLCH = num;
				HFFOFCMHGFD.NOCIMAAELOG.gameObject.SetActive(value: true);
				HFFOFCMHGFD.KPNNHKLINGJ.FillAmount = 1f;
			}
		}
		HFFOFCMHGFD.NOCIMAAELOG.gameObject.SetActive(LBGFCKOCDCK != 0);
	}

	public void FODLCKOECJD(uint ADGAEJOCILH = 0u)
	{
		if (FFFGAJGEOLP.LNIBOOHEIAD is GGBGFEBMBIA { BEMLBKEDNLD: not false } || !(ADHIPGMPEAO.JONCJHGAKLE is HCMEGELGGDA) || FFFGAJGEOLP.LNIBOOHEIAD is BFECGACOIKI)
		{
			return;
		}
		HCMEGELGGDA hCMEGELGGDA = ADHIPGMPEAO.JONCJHGAKLE as HCMEGELGGDA;
		if (hCMEGELGGDA != null && !ADHIPGMPEAO.IMGJCKONECM.JBGLABAJHFF.KGMBFFGHNDI(hCMEGELGGDA.GPNEDNDNELJ))
		{
			return;
		}
		uint num = ADHIPGMPEAO.MPENGFBMNJI.BHHDFGNPJGE.GPNEDNDNELJ;
		HLHGGHHHNIH.NJJPKLDFENA(num, BFIGFLGGDOP);
		if (BFIGFLGGDOP.Count > 0)
		{
			foreach (long item in BFIGFLGGDOP)
			{
				BIGJNAILOBD bIGJNAILOBD = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.JPOPHDOMOIH(item);
				if (bIGJNAILOBD != null && bIGJNAILOBD.CLMPJEPLJNH(hCMEGELGGDA))
				{
					NBCCODHEJLA = hCMEGELGGDA.GPNEDNDNELJ;
					NAHMKKPKFBN = bIGJNAILOBD.GPNEDNDNELJ;
					BMAEKCBKMOC = true;
					if (bIGJNAILOBD.AKDAELLJHIL == PLBOEFMNBMH.MagicForbidden)
					{
						PDOCNHDPILG.CBBIHBMBHCF(bIGJNAILOBD.FOHGDAFDCAA.FEGAMAGICLH.EFBNCCHMFCE);
					}
					else
					{
						Singleton<MessageSystemEx>.Instance.SendMessage(5001206u, bIGJNAILOBD, ADGAEJOCILH);
						GHJINGEHKHC.EJGOMLMNFOH(bIGJNAILOBD);
						BMAEKCBKMOC = false;
						IOKOBJJELJB = true;
					}
					break;
				}
			}
			return;
		}
		HLHGGHHHNIH.OPGANCALMDJ(num, BFIGFLGGDOP);
		if (BFIGFLGGDOP.Count <= 0)
		{
			return;
		}
		JGLBEOGJFKB jGLBEOGJFKB = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.NKGFNBPBCGI<JGLBEOGJFKB>();
		foreach (long item2 in BFIGFLGGDOP)
		{
			IPCDJEOIKLI iPCDJEOIKLI = jGLBEOGJFKB.BNDHOGCGPEB(item2);
			if (iPCDJEOIKLI != null && iPCDJEOIKLI.JPCFCKBPKGH(hCMEGELGGDA.GPNEDNDNELJ, hCMEGELGGDA.HPMLIOLJFFH) && !(iPCDJEOIKLI is GKNFKODCNAH))
			{
				NBCCODHEJLA = hCMEGELGGDA.GPNEDNDNELJ;
				NAHMKKPKFBN = iPCDJEOIKLI.GPNEDNDNELJ;
				Singleton<MessageSystemEx>.Instance.SendMessage(5001206u, iPCDJEOIKLI, ADGAEJOCILH);
				GHJINGEHKHC.EJGOMLMNFOH(iPCDJEOIKLI);
				BMAEKCBKMOC = false;
				IOKOBJJELJB = true;
				break;
			}
		}
	}

	private void BOFOJONHPFP()
	{
		if (!(Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is PDGJKNFBLCF pDGJKNFBLCF))
		{
			return;
		}
		HNOIJIAPLAD hNOIJIAPLAD = Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB;
		uint item = Singleton<KILGDGPEMBF>.Instance.FGLFJDELHBA((int)hNOIJIAPLAD.BJHIGAPDGBP, pDGJKNFBLCF.KAHENOIHBPM).Item2;
		MKKFBLBNOOI dataById = LKPKEOCIFAI.MGNLJAPJEDH.GetDataById(pDGJKNFBLCF.KAHENOIHBPM);
		long num = Math.Max(0L, item - IPEIGOHHCHK);
		if (num > 0)
		{
			string format = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(82036L).NHIJNFCHPLL.EFBNCCHMFCE;
			if (item >= dataById.BMHEJHPANMB)
			{
				format = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(82037L).NHIJNFCHPLL.EFBNCCHMFCE;
			}
			string dGHIOOJCBNJ = string.Format(format, num);
			COJHFLBPJKN(dGHIOOJCBNJ);
		}
		ACNCIFKAEED?.LAEAFPAPJJB();
		GOJDHMEPNGE();
	}

	private void CBOPOLEANEJ(DNJBEJGCEKM IHIJNGMLPPK)
	{
		bool flag = (bool)IHIJNGMLPPK.PGLIFEADPLM;
		MBFILNLKJPD(flag);
		JHKBBAOEMDB(flag);
	}

	private void GABBICINHBJ(DNJBEJGCEKM IHIJNGMLPPK)
	{
		HFFOFCMHGFD.IJIFFCCKLJN();
	}

	private void FJJILBMMCDP(DNJBEJGCEKM IHIJNGMLPPK)
	{
		MBFILNLKJPD(JMIBAFKJDJF: true);
	}

	public void BLNKBJBNAPD(GEDOJPFMCMG APIIKFJDKKJ)
	{
		foreach (OIIAKCLLEDI item in KPMMEGKPEHG)
		{
			if (item != null && item.CBIJMMCFJHF == APIIKFJDKKJ)
			{
				item.MJMAGNIHBLI();
			}
		}
	}

	public void DMDONOCEFDN()
	{
		int key = Singleton<OGNDAJIEOHA>.Instance.OEOKGIFEJKG;
		if (Singleton<OGNDAJIEOHA>.Instance.PACOKBOOLNI.TryGetValue((uint)key, out var value))
		{
			BCIELHJFCJN(value);
			KLAIJHLPMAA(value);
		}
	}

	protected void NECIANMAFFM(DNJBEJGCEKM IHIJNGMLPPK)
	{
		GLAEKNKDGGH();
	}

	[CompilerGenerated]
	private void COAPDBINGKC(object BLBAOLKJKLI)
	{
		CLEFKKDNNPJ();
	}

	private void JMGCOILMCCG(DNJBEJGCEKM IHIJNGMLPPK)
	{
		BJJFDJJIIBC();
	}

	private void EGNBPFOOMCF(DNJBEJGCEKM IHIJNGMLPPK)
	{
		HCMEGELGGDA sender = IHIJNGMLPPK.PGLIFEADPLM as HCMEGELGGDA;
		Singleton<MessageSystemEx>.Instance.SendMessage(5001214u, sender, IHIJNGMLPPK.NGKDJOAJPGD);
	}

	public void HEMMFAPMOBH(DNJBEJGCEKM IHIJNGMLPPK)
	{
		long bJHIGAPDGBP = (long)IHIJNGMLPPK.PGLIFEADPLM;
		GEDOJPFMCMG iOJPEFJHEJM = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(bJHIGAPDGBP);
		if (IHIJNGMLPPK.NGKDJOAJPGD is HOOKCBGHHLC hOOKCBGHHLC)
		{
			Singleton<MAJJPHNKMKL>.Instance.PBIPEBEFKFP(iOJPEFJHEJM, hOOKCBGHHLC.IHCHOJFOAAJ);
		}
	}

	private void GHNLPPGHNEG(DNJBEJGCEKM IHIJNGMLPPK)
	{
		bool jMIBAFKJDJF = (bool)IHIJNGMLPPK.NGKDJOAJPGD;
		NCNLJOAEJGK aHPBDLGGLLM = IHIJNGMLPPK.PGLIFEADPLM as NCNLJOAEJGK;
		NDLNOPMJBID.DLKOCFHDMBJ(jMIBAFKJDJF, aHPBDLGGLLM);
	}

	public void IGHCBNJGGLN(long FDJILAAJAHE)
	{
		if (DOIAAKIFOEE.AAMBFOCKJKN)
		{
			foreach (AAKDJMHNGKL item in HAIIAODJIOH)
			{
				if (FDJILAAJAHE == item.CBIJMMCFJHF.GPNEDNDNELJ)
				{
					item.DGGKOILCEBJ(1f);
				}
			}
			return;
		}
		foreach (OIIAKCLLEDI item2 in KPMMEGKPEHG)
		{
			if (FDJILAAJAHE == item2.CBIJMMCFJHF.GPNEDNDNELJ)
			{
				item2.OMKDBIGDLGN.DGGKOILCEBJ(1f);
			}
		}
	}

	private void LCKHELCBJNC()
	{
		IDIFDAKBCOE = Camera.main;
		FCEKBOCPBGE();
		DAFJIIFIOGP = new Dictionary<long, DBNMGIIDJAE>();
		LCKNIAELLCM = new List<DBNMGIIDJAE>();
		GHGPICADOBN = new Vector3(Screen.width / 2, Screen.height / 2, 0f);
		CGDKDPOCBIE = (float)Screen.height / 3.5f;
		KBPPFCMFOGE = false;
	}

	public void OMHCIHNBLIK(DNJBEJGCEKM IHIJNGMLPPK)
	{
		GNOIKLMHKHD?.KJNBDHHAMJH(IHIJNGMLPPK);
	}

	private void CGLLHCLOKML()
	{
		_ = ADHIPGMPEAO.CKLEBMNFDDA;
	}

	public void BIFPJNKDOKP(HKGPJAKNMDP PAICNDDONKG, HBLOAPNMMHD IEELGIJIDAL, BHJKFCLIGPC DMLAAAJAFLL)
	{
		GEDOJPFMCMG gEDOJPFMCMG = ADHIPGMPEAO.JONCJHGAKLE;
		if (PAICNDDONKG == null || gEDOJPFMCMG == null)
		{
			return;
		}
		uint item = gEDOJPFMCMG.BMIIGAFHLBN;
		List<KNLFOJIAFEI> list = global::CBJBMMNFNCJ<List<KNLFOJIAFEI>>.BPNNBLKPKGL();
		list.Clear();
		List<uint> list2 = global::CBJBMMNFNCJ<List<uint>>.BPNNBLKPKGL();
		list2.Clear();
		if (DMLAAAJAFLL.BPICINGCFAP(gEDOJPFMCMG.GPNEDNDNELJ, out var GJDBMFBMHBB) && GJDBMFBMHBB.JEPIDDBKLIN != 0)
		{
			item = GJDBMFBMHBB.JEPIDDBKLIN;
		}
		list2.Add(item);
		DMLAAAJAFLL.DJKBKFPEAIC(list);
		foreach (KNLFOJIAFEI item2 in list)
		{
			if (item2.GPNEDNDNELJ != 0L && item2.JEPIDDBKLIN != 0 && item2.GPNEDNDNELJ != gEDOJPFMCMG.GPNEDNDNELJ)
			{
				HCMEGELGGDA hCMEGELGGDA = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.EPNMLFLMPJF(item2.GPNEDNDNELJ);
				if (hCMEGELGGDA != null && hCMEGELGGDA.BMIIGAFHLBN != item2.JEPIDDBKLIN && !hCMEGELGGDA.HHFGJJLBDGD && hCMEGELGGDA.ABNKINHJJGO && FEIGEFKHBMM.KNHLHBEEDKK(hCMEGELGGDA.HPMLIOLJFFH, gEDOJPFMCMG.HPMLIOLJFFH))
				{
					list2.Add(item2.JEPIDDBKLIN);
				}
			}
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(101212u, list2, gEDOJPFMCMG);
		global::CBJBMMNFNCJ<List<uint>>.ReleaseGlobal(list2);
		global::CBJBMMNFNCJ<List<KNLFOJIAFEI>>.ReleaseGlobal(list);
		CEDOLNINIKM(DMLAAAJAFLL, PAICNDDONKG);
		BIBNBAELADF(gEDOJPFMCMG.GPNEDNDNELJ)?.FIBPJBIMKKD(DMLAAAJAFLL);
	}

	private void FGJBANIBOHB()
	{
		Singleton<KCKFAOPPOGK>.Instance.NPIJFDHBCOF += KCNLKLHEGNI;
		Singleton<MessageSystemEx>.Instance.AddListener(26u, LNHNCBMFOPA);
		Singleton<MessageSystemEx>.Instance.AddListener(25u, LKBLNBOGICP);
		Singleton<MessageSystemEx>.Instance.AddListener(34u, KIEBIIMOJIC);
		Singleton<MessageSystemEx>.Instance.AddListener(19u, EGNBPFOOMCF);
		Singleton<MessageSystemEx>.Instance.AddListener(45u, PFEJCNFHBMA);
		Singleton<MessageSystemEx>.Instance.AddListener(55u, OMHCIHNBLIK);
		Singleton<MessageSystemEx>.Instance.AddListener(15u, JMGCOILMCCG);
		Singleton<MessageSystemEx>.Instance.AddListener(9u, AGNLENPHCFK);
		Singleton<MessageSystemEx>.Instance.AddListener(567u, BCBCNMILCKM);
		Singleton<MessageSystemEx>.Instance.AddListener(101046u, KODCJNBNFNI);
		Singleton<MessageSystemEx>.Instance.AddListener(1u, DCAEEHKGINO);
		Singleton<MessageSystemEx>.Instance.AddListener(617u, EFAIMHCOEJO);
		Singleton<MessageSystemEx>.Instance.AddListener(101096u, HLDHBODCHFK);
		Singleton<MessageSystemEx>.Instance.AddListener(1101u, LDDFCDMFICG);
		Singleton<MessageSystemEx>.Instance.AddListener(10u, OCPFEPFDODC);
		Singleton<MessageSystemEx>.Instance.AddListener(71u, DMMCGNKDODL);
		Singleton<MessageSystemEx>.Instance.AddListener(101031u, MHALALHBJOI);
		Singleton<MessageSystemEx>.Instance.AddListener(101125u, CIAHFKCJDGE);
		Singleton<MessageSystemEx>.Instance.AddListener(604u, EAHOCDHNLBO);
		Singleton<MessageSystemEx>.Instance.AddListener(69u, HPEMAEJEJAJ);
		Singleton<MessageSystemEx>.Instance.AddListener(639u, CMMOGGLDDOJ);
		Singleton<MessageSystemEx>.Instance.AddListener(101137u, JFNKDMNMDLH);
		Singleton<MessageSystemEx>.Instance.AddListener(101098u, MPCLEPGHKMN);
		Singleton<MessageSystemEx>.Instance.AddListener(101140u, CBOPOLEANEJ);
		Singleton<MessageSystemEx>.Instance.AddListener(101148u, GHNLPPGHNEG);
		Singleton<MessageSystemEx>.Instance.AddListener(101149u, BPDDGKKGKLJ);
		Singleton<MessageSystemEx>.Instance.AddListener(642u, HFKCJAJCHGO);
		Singleton<MessageSystemEx>.Instance.AddListener(610u, PIMEFFGDGOC);
		Singleton<MessageSystemEx>.Instance.AddListener(101150u, JELHABCHMAO);
		Singleton<MessageSystemEx>.Instance.AddListener(101151u, LPKMGGMFDCO);
		Singleton<MessageSystemEx>.Instance.AddListener(661u, OJFPKBCMNAL);
		Singleton<MessageSystemEx>.Instance.AddListener(662u, JGMPIKDJJGE);
		Singleton<MessageSystemEx>.Instance.AddListener(47u, BDJLFLLBDIK);
		Singleton<MessageSystemEx>.Instance.AddListener(17u, HFMAKNGNCKO);
		Singleton<MessageSystemEx>.Instance.AddListener(101209u, AACCKCIFADA);
		Singleton<MessageSystemEx>.Instance.AddListener(101167u, GLCPMLNBNFB);
		Singleton<MessageSystemEx>.Instance.AddListener(4294967193u, BKDJKDFBCPO);
		Singleton<MessageSystemEx>.Instance.AddListener(1300u, PLCAJHPNEIH);
		Singleton<MessageSystemEx>.Instance.AddListener(670u, INFEMKDJDKC);
		Singleton<MessageSystemEx>.Instance.AddListener(670u, DLBLJPEACHM);
		Singleton<MessageSystemEx>.Instance.AddListener(101171u, JFDLFGCICBN);
		Singleton<MessageSystemEx>.Instance.AddListener(301060u, NJCJMHBCBNM);
		Singleton<MessageSystemEx>.Instance.AddListener(300004u, FLGDKFABKJE);
		Singleton<MessageSystemEx>.Instance.AddListener(101184u, CABKEMMFGHH);
		Singleton<MessageSystemEx>.Instance.AddListener(663u, LLIDGPLIOFE);
		Singleton<MessageSystemEx>.Instance.AddListener(60u, ELOGIKMHKJE);
		Singleton<MessageSystemEx>.Instance.AddListener(101187u, NECIANMAFFM);
		Singleton<MessageSystemEx>.Instance.AddListener(101193u, CNMPLOGNACA);
		Singleton<MessageSystemEx>.Instance.AddListener(101195u, GABBICINHBJ);
		Singleton<MessageSystemEx>.Instance.AddListener(84u, GOIMGBLHBPK);
		Singleton<MessageSystemEx>.Instance.AddListener(101199u, OLBBPAHBJOL);
		Singleton<MessageSystemEx>.Instance.AddListener(101198u, JLJOBDPCFCE);
		Singleton<MessageSystemEx>.Instance.AddListener(101206u, ACCKDOLNHJK);
		Singleton<MessageSystemEx>.Instance.AddListener(101207u, MMAIFBOMAFJ);
		Singleton<MessageSystemEx>.Instance.AddListener(657u, IKOAPCAKPCL);
		Singleton<MessageSystemEx>.Instance.AddListener(7u, NBEFJDCLNJB);
		Singleton<MessageSystemEx>.Instance.AddListener(685u, BEMBFCOHLME);
		Singleton<MessageSystemEx>.Instance.AddListener(645u, GGLFDPAAILK);
		Singleton<MessageSystemEx>.Instance.AddListener(646u, CHGNGLMAKGJ);
		Singleton<MessageSystemEx>.Instance.AddListener(689u, GKJKGIHAADJ);
		Singleton<MessageSystemEx>.Instance.AddListener(4009u, GCJMMKHLHPN);
		Singleton<MessageSystemEx>.Instance.AddListener(221055u, MJLBFPDIIJM);
		Singleton<MessageSystemEx>.Instance.AddListener(101197u, CGLODLGDEPG);
		Singleton<MessageSystemEx>.Instance.AddListener(41u, HOFPMLHMPFD);
		Singleton<MessageSystemEx>.Instance.AddListener(78u, IDJAOFMLINF);
		Singleton<MessageSystemEx>.Instance.AddListener(85u, LOBICPJOEIJ);
		Singleton<MessageSystemEx>.Instance.AddListener(101035u, OHGJDCDGDHF);
		Singleton<MessageSystemEx>.Instance.AddListener(230014u, ECGAHNMEJKP);
		Singleton<MessageSystemEx>.Instance.AddListener(101214u, EKKHACDLLCP);
		Singleton<MessageSystemEx>.Instance.AddListener(88u, HOKBKJCEMDF);
		Singleton<MessageSystemEx>.Instance.AddListener(94u, PJMJMENKGKO);
		Singleton<MessageSystemEx>.Instance.AddListener(95u, KLHDJJJMOJP);
		Singleton<MessageSystemEx>.Instance.AddListener(732u, AGNHNILAEEB);
		EDDJJBAAHEL();
	}

	private void FBOKMLCNMBJ(GameObject LLJMDMEOLKJ, GEDOJPFMCMG IOJPEFJHEJM)
	{
		if (KGBDEKKAHGL.TryGetValue(IOJPEFJHEJM.GPNEDNDNELJ, out var value))
		{
			value.transform.localPosition = Vector3.up * 50f;
		}
		LLJMDMEOLKJ.transform.localScale = Vector3.one;
		LLJMDMEOLKJ.transform.SetParent(CIJODFPPDIP.transform);
		LLJMDMEOLKJ.transform.localPosition = Vector3.zero;
		CombatTimeCountDownItem componentInChildren = LLJMDMEOLKJ.GetComponentInChildren<CombatTimeCountDownItem>(includeInactive: true);
		IELHDHPMPMJ iELHDHPMPMJ = new IELHDHPMPMJ();
		iELHDHPMPMJ.LPGHBBNLIFA(IOJPEFJHEJM, LLJMDMEOLKJ, componentInChildren);
		iELHDHPMPMJ.FPNPPHIPMGF(LNAJAOBGBAF());
		FLJNIGPHIOF.Add(iELHDHPMPMJ);
	}

	private void EJMJMJKPEDE()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(101218u, HLMPIKBBPFL);
		Singleton<MessageSystemEx>.Instance.RemoveListener(729u, PKMLLLGGOKO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(98u, EEGKFOGLKDN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101225u, KONGFPIMAMD);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101226u, GCDAALJHBDC);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101227u, EKIHJPGDCNI);
		Singleton<MessageSystemEx>.Instance.RemoveListener(504u, PNHOCIMDECI);
	}

	public bool KIHKGNIMLCD()
	{
		OGNDAJIEOHA oGNDAJIEOHA = Singleton<OGNDAJIEOHA>.Instance;
		if (oGNDAJIEOHA == null)
		{
			return false;
		}
		return oGNDAJIEOHA.MKFKIGOPDGB?.PIIILPPHICJ?.MOAJPNJBOCC == BBBBFBEABIE.TPS;
	}

	private void DCAEEHKGINO(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (!(IHIJNGMLPPK.PGLIFEADPLM is HCMEGELGGDA hCMEGELGGDA) || hCMEGELGGDA.HPMLIOLJFFH == ADHIPGMPEAO.PLPMIMIMGCB || (!(hCMEGELGGDA is MJDGGFCLNLM) && !(hCMEGELGGDA is JLHMKBPLDGB)))
		{
			return;
		}
		OFFJEHPJNCP obj = Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB as OFFJEHPJNCP;
		if (hCMEGELGGDA is MJDGGFCLNLM lMCLLHKLKJH)
		{
			Singleton<JOLKMJMIHOP>.Instance.EGGMEGCFCLH(lMCLLHKLKJH);
		}
		if (obj != null && ADHIPGMPEAO.MKFKIGOPDGB is NPJHBDMNFLC nPJHBDMNFLC)
		{
			if (nPJHBDMNFLC.OCCCBMACGKD.DEDJKCHOPBB && hCMEGELGGDA.JMOLKKOFLPL && hCMEGELGGDA.BOJNNPENBGF.HGNGACCPDEC)
			{
				KHFOCAKGCHF?.OIHDJAOJNAI(hCMEGELGGDA);
				BJMOJDKGAEI?.MLCBIPNBJLE(hCMEGELGGDA);
			}
		}
		else if (BJMOJDKGAEI == null)
		{
			ELLLLNOGCPP();
		}
		else if (hCMEGELGGDA.JMOLKKOFLPL && hCMEGELGGDA.BOJNNPENBGF.HGNGACCPDEC)
		{
			BJMOJDKGAEI.MLCBIPNBJLE(hCMEGELGGDA);
		}
		BDJLFLLBDIK(IHIJNGMLPPK);
	}

	public void PJPAMCPPEJA(ABMFGNDBCDL BBMNEBPFMPL, bool ECACABAAFDJ, bool KOIOGLNOFPH = false)
	{
		PFFHHLDOFGE CS_0024_003C_003E8__locals49 = new PFFHHLDOFGE();
		CS_0024_003C_003E8__locals49._003C_003E4__this = this;
		CS_0024_003C_003E8__locals49.active = ECACABAAFDJ;
		if (!((KOIOGLNOFPH || CS_0024_003C_003E8__locals49.active != IOGJPHHKCCB(BBMNEBPFMPL)) | CS_0024_003C_003E8__locals49.active))
		{
			return;
		}
		switch (BBMNEBPFMPL)
		{
		case ABMFGNDBCDL.SettingBtn:
		{
			CDBPEEPNOJJ(HFFOFCMHGFD.PHINPJBEJAI.gameObject, CS_0024_003C_003E8__locals49.active);
			PAOOPABFFHH(HFFOFCMHGFD.MNGGLMCIOAK, CS_0024_003C_003E8__locals49.active);
			CHAELJHMKKI(CS_0024_003C_003E8__locals49.active);
			bool flag2 = LFALJOKFAAA.MNAHPINELIA(Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.PAPJDGEPNMB);
			CDBPEEPNOJJ(HFFOFCMHGFD.DNMAPLFBENO.gameObject, CS_0024_003C_003E8__locals49.active & flag2);
			bool flag3 = Singleton<OGNDAJIEOHA>.Instance.EPECFMKCCGA != null;
			CDBPEEPNOJJ(HFFOFCMHGFD.FGFGGACNMCL.gameObject, CS_0024_003C_003E8__locals49.active & flag3);
			break;
		}
		case ABMFGNDBCDL.RoundTrans:
		{
			bool eCACABAAFDJ2 = CS_0024_003C_003E8__locals49.active;
			CDBPEEPNOJJ(HFFOFCMHGFD.JNPDPDAAMDM.gameObject, eCACABAAFDJ2);
			PNJHNJGGOMC(HFFOFCMHGFD.FGJPFEODDPG.gameObject, CS_0024_003C_003E8__locals49.active);
			break;
		}
		case ABMFGNDBCDL.AutoCombatBtn:
		{
			bool flag4 = !DOIAAKIFOEE.IFGABDAGPOK & CS_0024_003C_003E8__locals49.active;
			HFFOFCMHGFD.BFCLLCABBAL.EKMFDKMFNCO(flag4);
			NLJMIDDLAFP nLJMIDDLAFP = Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB;
			if (ADHIPGMPEAO.PLIAKPIMEOB.MCDPOOHIEMG() && nLJMIDDLAFP is MGANEMELNOE { BAKKJGKEHDM: not null } mGANEMELNOE && mGANEMELNOE.BAKKJGKEHDM.HMDCJDJBCCK)
			{
				Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object o) =>
				{
					CS_0024_003C_003E8__locals49._003C_003E4__this.CLEFKKDNNPJ(OLICAOEPFLD: true, JLKFDPOHOPG: true);
					CS_0024_003C_003E8__locals49._003C_003E4__this.HFFOFCMHGFD.HMDKHFPBMFC.NPHPGCCJMMO(JLDANEKNAAH: false);
					CS_0024_003C_003E8__locals49._003C_003E4__this.HFFOFCMHGFD.HMDKHFPBMFC.gameObject.PJBGPBFBANL(NMBFAHLNFFF: true, PIMBOIHDNAI.BattleListAuto, CS_0024_003C_003E8__locals49._003C_003E4__this.ADHIPGMPEAO.PLIAKPIMEOB);
				});
			}
			else
			{
				StageSide eCPLMNIMDGH = (CABDKIHGEDP.NKFPKIKGMLE ? ADHIPGMPEAO.GBMIEDHBDOM : ADHIPGMPEAO.PLPMIMIMGCB);
				bool jNFINIOCLBP = ADHIPGMPEAO.DPCHHDNPKLJ(eCPLMNIMDGH);
				HFFOFCMHGFD.HMDKHFPBMFC.gameObject.PJBGPBFBANL(flag4, PIMBOIHDNAI.BattleListAuto, ADHIPGMPEAO.PLIAKPIMEOB, jNFINIOCLBP);
			}
			HFFOFCMHGFD.ODHPJNMEBPG.gameObject.PJBGPBFBANL(flag4, PIMBOIHDNAI.BattleListAccelerate, ADHIPGMPEAO.PLIAKPIMEOB);
			if (flag4)
			{
				IEDNBDLLDDO(HFFOFCMHGFD.ODHPJNMEBPG, LJLEGLFNIEE);
			}
			else
			{
				EHJHDMJIGDD();
			}
			break;
		}
		case ABMFGNDBCDL.UnitInfo:
			GNOIKLMHKHD.FPNPPHIPMGF(CS_0024_003C_003E8__locals49.active);
			break;
		case ABMFGNDBCDL.RoundOverBtn:
			PNJHNJGGOMC(HFFOFCMHGFD.KPBAFBJJLHK, CS_0024_003C_003E8__locals49.active);
			break;
		case ABMFGNDBCDL.NamePlate:
			GDDIBPKILCI(CS_0024_003C_003E8__locals49.active, KOIOGLNOFPH);
			break;
		case ABMFGNDBCDL.NamePlateLight:
			if (CS_0024_003C_003E8__locals49.active)
			{
				GDDIBPKILCI(!CS_0024_003C_003E8__locals49.active, GJNONNLBMBE: true);
			}
			break;
		case ABMFGNDBCDL.BossNameplate:
			KHFOCAKGCHF?.FPNPPHIPMGF(CS_0024_003C_003E8__locals49.active);
			BJMOJDKGAEI?.FPNPPHIPMGF(CS_0024_003C_003E8__locals49.active);
			break;
		case ABMFGNDBCDL.SkillRelease:
			if (IHLLMBMGNKD != null)
			{
				IHLLMBMGNKD.OFCHJEBIIKP();
			}
			IHLLMBMGNKD = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, (object o) =>
			{
				if (CS_0024_003C_003E8__locals49._003C_003E4__this.GHJINGEHKHC != null)
				{
					CS_0024_003C_003E8__locals49._003C_003E4__this.GHJINGEHKHC.CANADHBCBKI(CS_0024_003C_003E8__locals49.active);
				}
				CS_0024_003C_003E8__locals49._003C_003E4__this.IHLLMBMGNKD = null;
			});
			break;
		case ABMFGNDBCDL.StandByBtn:
		{
			GEDOJPFMCMG gEDOJPFMCMG = ADHIPGMPEAO.MPENGFBMNJI;
			bool eCACABAAFDJ = CS_0024_003C_003E8__locals49.active && gEDOJPFMCMG != null && (gEDOJPFMCMG.HPMLIOLJFFH == ADHIPGMPEAO.PLPMIMIMGCB || CABDKIHGEDP.NKFPKIKGMLE) && gEDOJPFMCMG.OHAAPMNAEPF;
			GHJINGEHKHC.MFFIHDBMBLK(eCACABAAFDJ);
			break;
		}
		case ABMFGNDBCDL.StageStepList:
			AOAPPCAKBEK.FPNPPHIPMGF(CS_0024_003C_003E8__locals49.active && Singleton<OGNDAJIEOHA>.Instance.OEOKGIFEJKG == 0);
			break;
		case ABMFGNDBCDL.Score:
			PNJHNJGGOMC(HFFOFCMHGFD.NOLPNIOPPJM.gameObject, CS_0024_003C_003E8__locals49.active && Singleton<OGNDAJIEOHA>.Instance.OEOKGIFEJKG == 0);
			PNJHNJGGOMC(HFFOFCMHGFD.BOKLLDACKGA.gameObject, CS_0024_003C_003E8__locals49.active && Singleton<OGNDAJIEOHA>.Instance.OEOKGIFEJKG == 0);
			PNJHNJGGOMC(HFFOFCMHGFD.CAIOMOOOEJJ.gameObject, CS_0024_003C_003E8__locals49.active && Singleton<OGNDAJIEOHA>.Instance.OEOKGIFEJKG == 0);
			break;
		case ABMFGNDBCDL.GuideInfoBtn:
			KBKIMEJDJCO(CS_0024_003C_003E8__locals49.active);
			break;
		case ABMFGNDBCDL.SpecialCmdBtn:
			KADOPFPNCDJ(CS_0024_003C_003E8__locals49.active);
			break;
		case ABMFGNDBCDL.SkillList:
			HDDIAKLCDEP.IPEDCMCEPAF(ADHIPGMPEAO.MPENGFBMNJI, CS_0024_003C_003E8__locals49.active);
			break;
		case ABMFGNDBCDL.PlayerSkillList:
			GHJINGEHKHC.IPEDCMCEPAF(ADHIPGMPEAO.JONCJHGAKLE, CS_0024_003C_003E8__locals49.active);
			break;
		case ABMFGNDBCDL.RoundCount:
			FAEHGNMACFM(CS_0024_003C_003E8__locals49.active);
			break;
		case ABMFGNDBCDL.CountDown:
			Singleton<MessageSystemEx>.Instance.SendMessage(101172u, CS_0024_003C_003E8__locals49.active);
			if (DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.DzOxygenActive))
			{
				PNJHNJGGOMC(HFFOFCMHGFD.ABECGAONJNE.gameObject, CS_0024_003C_003E8__locals49.active);
			}
			break;
		case ABMFGNDBCDL.AffixBuff:
			PNJHNJGGOMC(HFFOFCMHGFD.IIKGLNHNOAD.gameObject, CS_0024_003C_003E8__locals49.active);
			break;
		case ABMFGNDBCDL.TurnBack:
			EDOBNLMGDBC.FPNPPHIPMGF(CS_0024_003C_003E8__locals49.active);
			break;
		case ABMFGNDBCDL.TurnBackBtn:
			PNJHNJGGOMC(HFFOFCMHGFD.EFHCNINGFHE.gameObject, CS_0024_003C_003E8__locals49.active);
			if (NCLIFGJMABN.HMPIAHGAOHN())
			{
				HFFOFCMHGFD.EFHCNINGFHE.interactable = CS_0024_003C_003E8__locals49.active;
			}
			break;
		case ABMFGNDBCDL.Energy:
			POBPPKLICBJ?.FCHGPGONDMM(CS_0024_003C_003E8__locals49.active);
			break;
		case ABMFGNDBCDL.SubStage:
			MLIFOHBGKOG?.KMLIDKFDKMI(CS_0024_003C_003E8__locals49.active);
			break;
		case ABMFGNDBCDL.InSkillSubStageItem:
		{
			bool flag = CS_0024_003C_003E8__locals49.active && Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE is HDNNIADDKFP;
			CDBPEEPNOJJ(HFFOFCMHGFD.GPFMPCDOBAF.gameObject, flag);
			PMJFLCCCJDP?.KOAFGCLEKBA(flag ? MLIFOHBGKOG.IICBMNDCJOB.LAPDOKPKKMJ.InSkill : MLIFOHBGKOG.IICBMNDCJOB.LAPDOKPKKMJ.Normal);
			break;
		}
		case ABMFGNDBCDL.SubStageTabDisableBtn:
			MLIFOHBGKOG?.PFOBNMKOENH(!CS_0024_003C_003E8__locals49.active);
			LNEPBFKFNLJ?.PFOBNMKOENH(!CS_0024_003C_003E8__locals49.active);
			break;
		}
		AJICJAFEELN[(int)BBMNEBPFMPL] = CS_0024_003C_003E8__locals49.active;
	}

	private void KENAMDHBBHP(DNJBEJGCEKM IHIJNGMLPPK)
	{
		GDDIBPKILCI(DIFGLDKONEM: false);
		OGHGHHFNHPI();
	}

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		HCBMGOFIGLH();
		JIMBEGHOAAG = true;
		KOLLBCBJPCF.NIGLKEKJMIO();
	}

	public void NHJLDAFEJBJ()
	{
		HCCKNKIPLLL(ECACABAAFDJ: false);
		if (DOIAAKIFOEE.AAMBFOCKJKN)
		{
			foreach (AAKDJMHNGKL item in HAIIAODJIOH)
			{
				item.FPNPPHIPMGF(DIFGLDKONEM: false);
			}
			return;
		}
		foreach (OIIAKCLLEDI item2 in KPMMEGKPEHG)
		{
			item2.FPNPPHIPMGF(DIFGLDKONEM: false);
		}
	}

	private void IGEFKOCEDAJ(DNJBEJGCEKM IHIJNGMLPPK)
	{
		long iHCHOJFOAAJ = (long)IHIJNGMLPPK.NGKDJOAJPGD;
		bool dIFGLDKONEM = (bool)IHIJNGMLPPK.PGLIFEADPLM;
		OIIAKCLLEDI oIIAKCLLEDI = BIBNBAELADF(iHCHOJFOAAJ);
		if (oIIAKCLLEDI != null)
		{
			oIIAKCLLEDI.FPNPPHIPMGF(DIFGLDKONEM: true);
			JDOOBFHJFNF(iHCHOJFOAAJ)?.FPNPPHIPMGF(dIFGLDKONEM);
		}
	}

	public void BBNCBMJNFGN(DBNMGIIDJAE OIAPNLFMIFI)
	{
		OIAPNLFMIFI.FPNPPHIPMGF(JLDANEKNAAH: false);
		LCKNIAELLCM.Add(OIAPNLFMIFI);
	}

	private void JMGNCLKCHJB(string LOFOELMBDBM, UnityEngine.Object BPNAMLNEDMJ, object DMLAAAJAFLL)
	{
		HCMEGELGGDA iOJPEFJHEJM = DMLAAAJAFLL as HCMEGELGGDA;
		GameObject lLJMDMEOLKJ = (GameObject)BPNAMLNEDMJ;
		OIPNEHHOEON(lLJMDMEOLKJ, iOJPEFJHEJM);
	}

	public void JHKBBAOEMDB(bool DOPNDNCHIAB)
	{
		KMBMIOGIADG.gameObject.SetActive(DOPNDNCHIAB);
		if (DOPNDNCHIAB)
		{
			if (KHFOCAKGCHF != null)
			{
				KHFOCAKGCHF.IKEJHHGJEMI(JLDANEKNAAH: true);
			}
		}
		else if (KHFOCAKGCHF != null)
		{
			KHFOCAKGCHF.IKEJHHGJEMI(JLDANEKNAAH: false);
		}
	}

	protected override void NBHMHMBKFDF()
	{
		if (!LHOHIGMGPOG)
		{
			LHOHIGMGPOG = true;
			base.NBHMHMBKFDF();
		}
	}

	public bool MOHAFGLICGH()
	{
		OGNDAJIEOHA oGNDAJIEOHA = Singleton<OGNDAJIEOHA>.Instance;
		if (oGNDAJIEOHA == null || oGNDAJIEOHA.MKFKIGOPDGB?.PIIILPPHICJ?.MOAJPNJBOCC != BBBBFBEABIE.TPS)
		{
			if (ENNCJILBNPG())
			{
				return Singleton<OGNDAJIEOHA>.Instance.GBMIEDHBDOM == StageSide.Player1;
			}
			return false;
		}
		return true;
	}

	private void DDNMBLGLAEK()
	{
		if (BJMOJDKGAEI == null && Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB.JPAPDACHEFJ.NBFKLDNBNEB > 0)
		{
			BJMOJDKGAEI = new EECABIEPBKJ(this, KMJIHGABOMM);
			BJMOJDKGAEI.LPGHBBNLIFA(Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB.JPAPDACHEFJ.NBFKLDNBNEB);
		}
	}

	private void LKHKBGCAPAA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		for (int i = 0; i < KPMMEGKPEHG.Count; i++)
		{
			KPMMEGKPEHG.get_Item(i).BLHKABPFFEM(Singleton<OGNDAJIEOHA>.Instance.OPMAEOECDFP != null);
		}
		PCPIFGAGDPM(null);
	}

	private void PNHOCIMDECI(DNJBEJGCEKM DKMPBDOFJNA)
	{
		int num = (int)DKMPBDOFJNA.PGLIFEADPLM;
		if (num != 0)
		{
			GIPIDENEGNN(JMIBAFKJDJF: false);
		}
		OPMPIDPBNCB(num);
		EJBPJGBPKNC();
		LDDOIIMINKN();
	}

	private void OLBBPAHBJOL(DNJBEJGCEKM IHIJNGMLPPK)
	{
		long dOHLDFIHFGL = (long)IHIJNGMLPPK.PGLIFEADPLM;
		FILMOOKAFFC(dOHLDFIHFGL, 0L);
	}

	private void MAOMJAFBDHA(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (!(IHIJNGMLPPK.PGLIFEADPLM is GEDOJPFMCMG gEDOJPFMCMG))
		{
			return;
		}
		PLFEIFKIHHM(gEDOJPFMCMG);
		if (!(gEDOJPFMCMG is JLHMKBPLDGB jLHMKBPLDGB))
		{
			return;
		}
		foreach (GIINKEMJOJA item in jLHMKBPLDGB.BONNJGHCNBD)
		{
			if (item is GEDOJPFMCMG iOJPEFJHEJM)
			{
				PLFEIFKIHHM(iOJPEFJHEJM);
			}
		}
	}

	public void KCNLKLHEGNI(Vector2 CDNBFBNDOAL, int CBGFDCIAHJH)
	{
		GLCFOBMHEFO(JMIBAFKJDJF: false);
		EEKHCFIHBEP(new DNJBEJGCEKM(5001212u, CDNBFBNDOAL, CBGFDCIAHJH));
	}

	public void EJKBJPPPHFA()
	{
		GEDOJPFMCMG gEDOJPFMCMG = ADHIPGMPEAO.JONCJHGAKLE;
		if (gEDOJPFMCMG != null)
		{
			BIBNBAELADF(gEDOJPFMCMG.GPNEDNDNELJ)?.GHIBPLNINDD();
		}
	}

	public void NEIJLDONHOH(bool NMBFAHLNFFF)
	{
		HFFOFCMHGFD.GOJOODFMCHB.interactable = NMBFAHLNFFF;
	}

	private void ECDEFBAJAMN(IFCEHBFCGPK DCNCKLOKFJM, long FJLPDJOIEAI, long FDNLLFPJDHD, uint CMIJCFHPPEM)
	{
		short area = Unique.MEKONCAOKFG(FDNLLFPJDHD).Area;
		if (area > 0 && DCNCKLOKFJM == IFCEHBFCGPK.Success)
		{
			Singleton<MAJJPHNKMKL>.Instance.CIBFCNOAAFI((uint)area, CMIJCFHPPEM);
		}
	}

	private void NHCCJOHAFAB()
	{
		LLMIKDEILHD(KCICHNHNIBB: true);
		OKHEMDNKANJ();
	}

	public void EGIPBIGCDEA()
	{
		LFALJOKFAAA.FIMMNIMFFHG(Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.PAPJDGEPNMB);
	}

	private void GGLFDPAAILK(DNJBEJGCEKM IHIJNGMLPPK)
	{
		Singleton<INILNBIPACN>.Instance.IEPBLNBOHAC(KGLHBNLBMMA: false);
	}

	private void GCECFAICJMB(DNJBEJGCEKM IHIJNGMLPPK)
	{
		GDDIBPKILCI(DIFGLDKONEM: false, GJNONNLBMBE: true);
		OGHGHHFNHPI();
	}

	private void ANGOAKFKKBL()
	{
		HFFOFCMHGFD = null;
		CPGDIDBFPHH = null;
		GHJINGEHKHC = null;
		EDOBNLMGDBC = null;
		GNOIKLMHKHD = null;
		BNOBGDLBPPM = null;
		FHIOEMANHCC = null;
		IIHDGNAOLPM = null;
		AOAPPCAKBEK = null;
		HDDIAKLCDEP = null;
		POBPPKLICBJ = null;
		NDLNOPMJBID = null;
		MLIFOHBGKOG = null;
		PMJFLCCCJDP = null;
		LNEPBFKFNLJ = null;
		DIKFBIGDBGC = null;
	}

	private void CABKEMMFGHH(DNJBEJGCEKM IHIJNGMLPPK)
	{
		int num = (int)IHIJNGMLPPK.PGLIFEADPLM;
		LJKAONNAMOB dataById = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(num);
		string empty = string.Empty;
		empty = ((dataById != null) ? JPKBLHJDOAI.MEKONCAOKFG(dataById.NHIJNFCHPLL) : "不存在相关Hint配置");
		COJHFLBPJKN(empty);
	}

	private void OJFPKBCMNAL(DNJBEJGCEKM IHIJNGMLPPK)
	{
		FIGIOMGOIMI = true;
		GDDIBPKILCI(DIFGLDKONEM: false, GJNONNLBMBE: true);
		KADOPFPNCDJ(DIFGLDKONEM: false);
		Singleton<MessageSystemEx>.Instance.SendMessage(5001227u, null);
	}

	public void OHNJPDONDNK()
	{
		if (IOKOBJJELJB && ADHIPGMPEAO.MKFKIGOPDGB is NPJHBDMNFLC)
		{
			BMAEKCBKMOC = false;
			IOKOBJJELJB = false;
			HGHOJLDDEGJ();
		}
	}

	private void OKHEMDNKANJ()
	{
		MLIFOHBGKOG?.BPHNMIDMFKM();
		LNEPBFKFNLJ?.BPHNMIDMFKM();
	}

	private void LDDFCDMFICG(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if ((bool)IHIJNGMLPPK.NGKDJOAJPGD)
		{
			StageSide eCPLMNIMDGH = (CABDKIHGEDP.NKFPKIKGMLE ? Singleton<OGNDAJIEOHA>.Instance.GBMIEDHBDOM : Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB);
			if (Singleton<OGNDAJIEOHA>.Instance.MBOPBIPCMEP(eCPLMNIMDGH) && Singleton<OGNDAJIEOHA>.Instance.GBMIEDHBDOM == Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB)
			{
				HFFOFCMHGFD.GCHKNHHMFIA.gameObject.SetActive(value: true);
			}
		}
		else
		{
			HFFOFCMHGFD.GCHKNHHMFIA.gameObject.SetActive(value: false);
		}
		if (Singleton<OGNDAJIEOHA>.Instance.PDAELJDCAJG == 1)
		{
			HFFOFCMHGFD.GCHKNHHMFIA.gameObject.SetActive(value: false);
		}
	}

	[IteratorStateMachine(typeof(MBABAHFCOOL))]
	private IEnumerator ICLAPCLHJMA()
	{
		//yield-return decompiler failed: Could not find currentField
		return new MBABAHFCOOL(0)
		{
			_003C_003E4__this = this
		};
	}

	private void ELLLLNOGCPP()
	{
		if (BJMOJDKGAEI != null)
		{
			return;
		}
		BJMOJDKGAEI = new EECABIEPBKJ(this, KMJIHGABOMM);
		List<HCMEGELGGDA> list = new List<HCMEGELGGDA>();
		Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.DBGMCFJCLMG(list);
		foreach (HCMEGELGGDA item in list)
		{
			if (ADHIPGMPEAO.CKLEBMNFDDA)
			{
				if (item.JMOLKKOFLPL)
				{
					BJMOJDKGAEI.MLCBIPNBJLE(item);
				}
			}
			else if ((item is MJDGGFCLNLM || item is JLHMKBPLDGB) && item.BOJNNPENBGF.HGNGACCPDEC)
			{
				BJMOJDKGAEI.MLCBIPNBJLE(item);
			}
		}
	}

	private void HCCKNKIPLLL(bool ECACABAAFDJ)
	{
		OJEMPNBFPND = ECACABAAFDJ;
	}

	public void AFHAHNGKODH(GameObject BPNAMLNEDMJ)
	{
		bool flag = DOIAAKIFOEE.FPGMLHJBCMP == 0;
		Singleton<MessageSystemEx>.Instance.SendMessage(221006u, !flag, true);
	}

	public void OPMPIDPBNCB(int CHKDDDDBJOB)
	{
		foreach (KeyValuePair<uint, DLDIBPAPIAL> item in NFBKLAOCNLK)
		{
			EKIPEBGPIBC(item.Value, item.Key, GEPPCBAKJNN: true, CHKDDDDBJOB);
			if (CHKDDDDBJOB == 1)
			{
				item.Value.EFMDKKEONNK(LHAKAMMMCHM: false);
			}
		}
	}

	private void COJHFLBPJKN(string DGHIOOJCBNJ)
	{
		if (!HFFOFCMHGFD.LEHCDCFOCGM.gameObject.activeInHierarchy)
		{
			HFFOFCMHGFD.JGMDNGNDNEB.Play();
			HFFOFCMHGFD.ANOFECNMNIP.text = DGHIOOJCBNJ;
			HFFOFCMHGFD.LEHCDCFOCGM.gameObject.SetActive(value: true);
			Singleton<EAFCGEBEOOI>.Instance.IKHAPCFFJFC(ICLAPCLHJMA());
		}
	}

	protected virtual void AEFBCHHPGPC(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (!(IHIJNGMLPPK.NGKDJOAJPGD is List<HCMEGELGGDA> list))
		{
			return;
		}
		if (DOIAAKIFOEE.AAMBFOCKJKN)
		{
			foreach (AAKDJMHNGKL item in HAIIAODJIOH)
			{
				bool flag = false;
				foreach (HCMEGELGGDA item2 in list)
				{
					if (item2 == item.CBIJMMCFJHF)
					{
						flag = true;
					}
				}
				MBFILNLKJPD(JMIBAFKJDJF: true);
				item.FPNPPHIPMGF(DIFGLDKONEM: true);
				if (flag)
				{
					item.DGGKOILCEBJ(1f);
				}
			}
			return;
		}
		foreach (OIIAKCLLEDI item3 in KPMMEGKPEHG)
		{
			bool flag2 = false;
			foreach (HCMEGELGGDA item4 in list)
			{
				if (item4 == item3.CBIJMMCFJHF)
				{
					flag2 = true;
				}
			}
			MBFILNLKJPD(JMIBAFKJDJF: true);
			item3.FPNPPHIPMGF(DIFGLDKONEM: true);
			if (flag2)
			{
				item3.DGGKOILCEBJ(1f);
			}
		}
	}

	private void NPJJEMBNHDO(DNJBEJGCEKM IHIJNGMLPPK)
	{
		JHHLCLNAOPL(0.25f);
	}

	private void BPDDGKKGKLJ(DNJBEJGCEKM IHIJNGMLPPK)
	{
	}

	private void FMMFMIBCJDP(GameObject LLJMDMEOLKJ, GEDOJPFMCMG IOJPEFJHEJM)
	{
		LLJMDMEOLKJ.transform.localScale = Vector3.one;
		LLJMDMEOLKJ.transform.SetParent(CIJODFPPDIP.transform);
		LLJMDMEOLKJ.transform.localPosition = Vector3.zero;
		HMAAGFEGPAC kPNJGDEJHMJ = new HMAAGFEGPAC(LLJMDMEOLKJ.transform);
		FKHKNGLGJCA fKHKNGLGJCA = new FKHKNGLGJCA();
		fKHKNGLGJCA.LPGHBBNLIFA(IOJPEFJHEJM, kPNJGDEJHMJ);
		bool flag = true;
		if (IOJPEFJHEJM != null && IOJPEFJHEJM.AEMIODFJKKJ != null && !IOJPEFJHEJM.AEMIODFJKKJ.Equals(null))
		{
			flag = IOJPEFJHEJM.AEMIODFJKKJ.CLMHKIKNFKA;
		}
		bool flag2 = LNAJAOBGBAF();
		fKHKNGLGJCA.FPNPPHIPMGF(flag2 & flag);
		OGLDOFHBDIP.Add(fKHKNGLGJCA);
		if (flag2)
		{
			KEJHFLLILNP(GJNONNLBMBE: true);
		}
	}

	public void KBKIMEJDJCO(bool DIFGLDKONEM)
	{
		int num = (int)ADHIPGMPEAO.PLIAKPIMEOB.IHCHOJFOAAJ;
		HNOIJIAPLAD dataById = LKPKEOCIFAI.KDDGNMEDEIO.GetDataById(num);
		bool flag = false;
		bool flag2 = dataById == null || dataById.DMMNFLJHMCE == 0;
		HFFOFCMHGFD.HBGHEAMCOEB.gameObject.EJIOKCJNFOL((!flag & DIFGLDKONEM) && !ADHIPGMPEAO.CKLEBMNFDDA);
		HFFOFCMHGFD.AMDCMBNAOGF.gameObject.EJIOKCJNFOL((!flag2 & DIFGLDKONEM) && !ADHIPGMPEAO.CKLEBMNFDDA);
	}

	private void PGCKDEMIBFF(GameObject LLJMDMEOLKJ, GEDOJPFMCMG IOJPEFJHEJM)
	{
		if (KGBDEKKAHGL.TryGetValue(IOJPEFJHEJM.GPNEDNDNELJ, out var value))
		{
			value.transform.localPosition = Vector3.up * 50f;
		}
		LLJMDMEOLKJ.transform.localScale = Vector3.one;
		LLJMDMEOLKJ.transform.SetParent(CIJODFPPDIP.transform);
		LLJMDMEOLKJ.transform.localPosition = Vector3.zero;
		IncubationNameplate componentInChildren = LLJMDMEOLKJ.GetComponentInChildren<IncubationNameplate>(includeInactive: true);
		LLHJJHENFNM lLHJJHENFNM = new LLHJJHENFNM();
		lLHJJHENFNM.LPGHBBNLIFA(IOJPEFJHEJM, LLJMDMEOLKJ, componentInChildren);
		lLHJJHENFNM.FPNPPHIPMGF(LNAJAOBGBAF());
		FCDKJGMHMHI.Add(lLHJJHENFNM);
	}

	private void OGGPILIKFED()
	{
	}

	private void KNPCCHMHNNB()
	{
		foreach (KeyValuePair<long, DBNMGIIDJAE> item in DAFJIIFIOGP)
		{
			item.Value.MHEEICBDOEE();
		}
		DAFJIIFIOGP.Clear();
		KBPPFCMFOGE = false;
		foreach (DBNMGIIDJAE item2 in LCKNIAELLCM)
		{
			item2?.MHEEICBDOEE();
		}
	}

	protected override void ALOHINJCNFG()
	{
		base.ALOHINJCNFG();
		if (Singleton<OGNDAJIEOHA>.Instance.DOKMAFJFFFB)
		{
			Singleton<OGNDAJIEOHA>.Instance.DOKMAFJFFFB = false;
			return;
		}
		if ((Singleton<OGNDAJIEOHA>.Instance.GBMIEDHBDOM == StageSide.Player1 && Singleton<OGNDAJIEOHA>.Instance.FLELAEACHCH == 1) || Singleton<OGNDAJIEOHA>.Instance.CEBLJALDKEF)
		{
			KEJHFLLILNP(GJNONNLBMBE: true);
		}
		if (Singleton<OGNDAJIEOHA>.Instance.OHODCPJOEHE)
		{
			HCBMGOFIGLH();
			GDDIBPKILCI(DIFGLDKONEM: true, GJNONNLBMBE: true);
			KEJHFLLILNP(GJNONNLBMBE: true);
			Singleton<OGNDAJIEOHA>.Instance.OHODCPJOEHE = false;
		}
	}

	public void LBHGLHODKDM(HKGPJAKNMDP PAICNDDONKG, HBLOAPNMMHD IEELGIJIDAL, bool IDAKKLENHKI = true, bool CKLHJKFFPED = false)
	{
		if (PAICNDDONKG == null)
		{
			return;
		}
		GEDOJPFMCMG gEDOJPFMCMG = ADHIPGMPEAO.JONCJHGAKLE;
		if (gEDOJPFMCMG == null)
		{
			return;
		}
		BHJKFCLIGPC bHJKFCLIGPC = new BHJKFCLIGPC(gEDOJPFMCMG.GPNEDNDNELJ, gEDOJPFMCMG.BHHDFGNPJGE.GPNEDNDNELJ, PAICNDDONKG);
		bHJKFCLIGPC.MLCBIPNBJLE(IEELGIJIDAL);
		HKGPJAKNMDP hKGPJAKNMDP = gEDOJPFMCMG.PMLGOPCMMLM(JBIKOJNGKIP.NormalSkill);
		if (IDAKKLENHKI && PAICNDDONKG.IMMLAELBCLA != hKGPJAKNMDP.IMMLAELBCLA)
		{
			return;
		}
		HCMEGELGGDA hCMEGELGGDA = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.EPNMLFLMPJF(IEELGIJIDAL.GPNEDNDNELJ);
		bool flag = hCMEGELGGDA?.JPNMMGALPHB() ?? true;
		HCMEGELGGDA hCMEGELGGDA2 = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.EPNMLFLMPJF(IEELGIJIDAL.GPNEDNDNELJ);
		if (hCMEGELGGDA2 != null)
		{
			int num = 0;
			if (flag)
			{
				PJMCJFAEDFP pJMCJFAEDFP = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.HEKPCLACADD(hCMEGELGGDA2);
				pJMCJFAEDFP.EFNOKNLJFLE(gEDOJPFMCMG.BHHDFGNPJGE.GPNEDNDNELJ);
				PFCALOHBMDJ eGMIODABKIP = new PFCALOHBMDJ(bHJKFCLIGPC.IDHJGLMMBBL(), gEDOJPFMCMG.JJFJOECBHPM);
				PFCALOHBMDJ nBFCCOJHGKC = new PFCALOHBMDJ(hCMEGELGGDA2.BHHDFGNPJGE, hCMEGELGGDA2.JJFJOECBHPM, hCMEGELGGDA2.HPMLIOLJFFH);
				HCEJBJJELAC iODBNOAGLBD = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.NAGCHEHLIDE;
				num = PELMGKBEOLG.NMHGGGALKCO(pJMCJFAEDFP, iODBNOAGLBD, eGMIODABKIP, nBFCCOJHGKC, PAICNDDONKG.OHJJNCNJCCN);
			}
			num = (hCMEGELGGDA.CFLKMMAIIJG() ? PELMGKBEOLG.PNCKCIAPPHD() : num);
			BIBNBAELADF(hCMEGELGGDA2.GPNEDNDNELJ)?.LCIDHJJDJGJ(num, PAICNDDONKG.GIHKAGKCKEL, PAICNDDONKG.OHJJNCNJCCN, CKLHJKFFPED);
		}
	}

	private void IDEKBBKNGMD()
	{
		if (!Singleton<MEGKMIJCAOP>.Instance.FFEOLGCCCBI(PIMBOIHDNAI.BattleListAccelerate, ADHIPGMPEAO.PLIAKPIMEOB))
		{
			LJLEGLFNIEE = DOIAAKIFOEE.JEIFNAKHAIM.BattleTwiceSpeed;
		}
		else
		{
			LJLEGLFNIEE = (DOIAAKIFOEE.JEIFNAKHAIM)DOIAAKIFOEE.FCLBEGOAOPM;
		}
		IEDNBDLLDDO(HFFOFCMHGFD.ODHPJNMEBPG, LJLEGLFNIEE);
		ABINEEIKGJG();
	}

	public void CHDJNHLLJAL(GameObject BPNAMLNEDMJ)
	{
		bool flag = DOIAAKIFOEE.FPGMLHJBCMP == 0;
		Singleton<MessageSystemEx>.Instance.SendMessage(221006u, !flag, false);
	}

	public void AMIAGJJHPBP(bool IMBDBDFDNLH)
	{
		bool flag = Singleton<OGNDAJIEOHA>.Instance.DPCHHDNPKLJ(Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB);
		BJMOJDKGAEI?.ABDJHMBFMBN(IMBDBDFDNLH && !flag && Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB == Singleton<OGNDAJIEOHA>.Instance.GBMIEDHBDOM);
	}

	public void AGBEEOOHBFE(HKGPJAKNMDP PAICNDDONKG, HBLOAPNMMHD IEELGIJIDAL)
	{
		GEDOJPFMCMG gEDOJPFMCMG = ADHIPGMPEAO.JONCJHGAKLE;
		if (PAICNDDONKG != null && gEDOJPFMCMG != null)
		{
			BIBNBAELADF(gEDOJPFMCMG.GPNEDNDNELJ)?.AKGCHNNJNDD(PAICNDDONKG);
		}
	}

	private void DLIAKAIGIGC()
	{
		if (!KBPPFCMFOGE)
		{
			return;
		}
		if (!JGLNDIIIIOJ())
		{
			FCEKBOCPBGE();
		}
		foreach (KeyValuePair<long, DBNMGIIDJAE> item in DAFJIIFIOGP)
		{
			item.Value.Update();
		}
	}

	private void NJKLFDMMNAA(DNJBEJGCEKM DKMPBDOFJNA)
	{
	}

	private void HLMPIKBBPFL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (Singleton<OGNDAJIEOHA>.Instance.OEOKGIFEJKG == 0)
		{
			GIPIDENEGNN(JMIBAFKJDJF: true);
		}
		KOCJPKBPBKN.FPNPPHIPMGF(Singleton<OGNDAJIEOHA>.Instance.OEOKGIFEJKG > 0);
		PMCOHLEGPPP();
	}

	private void KGGMDHINNFE()
	{
		if (Singleton<OGNDAJIEOHA>.Instance.JOFKANPGNHN == 70)
		{
			HFFOFCMHGFD.GHOKIFAIHAL.gameObject.SetActive(value: true);
			ScrollListChild component = HFFOFCMHGFD.GHOKIFAIHAL.GetComponent<ScrollListChild>();
			GameObject gameObject = UnityEngine.Object.Instantiate(component.childItem.gameObject, component.transform);
			LAGOEFMKJAK = new OOHONGGMDCH(gameObject.transform);
		}
	}

	public void BGIBDMAFNPM(GameObject BPNAMLNEDMJ)
	{
		bool flag = DOIAAKIFOEE.FPGMLHJBCMP == 0;
		Singleton<MessageSystemEx>.Instance.SendMessage(221006u, flag, false);
	}

	public void LKBLNBOGICP(DNJBEJGCEKM IHIJNGMLPPK)
	{
		StageSide stageSide = (StageSide)IHIJNGMLPPK.PGLIFEADPLM;
		if (stageSide != ADHIPGMPEAO.PLPMIMIMGCB)
		{
			_ = ADHIPGMPEAO.NPKHNPLPEAI;
		}
		else
			_ = 0;
		HHJGLBKFNDG((!ADHIPGMPEAO.NPKHNPLPEAI && stageSide == ADHIPGMPEAO.PLPMIMIMGCB) || CABDKIHGEDP.NKFPKIKGMLE);
		if (stageSide != ADHIPGMPEAO.PLPMIMIMGCB)
		{
			KOEPMEFJMBI(stageSide, !CABDKIHGEDP.NKFPKIKGMLE);
		}
		HPAHDCLFJCO();
		GLAEKNKDGGH();
		BOFOJONHPFP();
	}

	private void BDHHAFEEOGM(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 85;
		/*Error near IL_0004: Unknown opcode: 0xF6*/;
	}

	private void PLFEIFKIHHM(GEDOJPFMCMG IOJPEFJHEJM)
	{
		for (int num = KPMMEGKPEHG.Count - 1; num >= 0; num--)
		{
			if (KPMMEGKPEHG.get_Item(num).CBIJMMCFJHF.GPNEDNDNELJ == IOJPEFJHEJM.GPNEDNDNELJ)
			{
				KPMMEGKPEHG.get_Item(num).Clear();
				KPMMEGKPEHG.get_Item(num).FPNPPHIPMGF(DIFGLDKONEM: false);
				if (!KGBDEKKAHGL.ContainsKey(IOJPEFJHEJM.GPNEDNDNELJ))
				{
					KGBDEKKAHGL.Add(IOJPEFJHEJM.GPNEDNDNELJ, KPMMEGKPEHG.get_Item(num).OMKDBIGDLGN.gameObject);
				}
				KPMMEGKPEHG.RemoveAt(num);
				break;
			}
		}
		for (int num2 = OGLDOFHBDIP.Count - 1; num2 >= 0; num2--)
		{
			if (OGLDOFHBDIP.get_Item(num2).CBIJMMCFJHF.GPNEDNDNELJ == IOJPEFJHEJM.GPNEDNDNELJ)
			{
				OGLDOFHBDIP.get_Item(num2).Clear();
				OGLDOFHBDIP.get_Item(num2).FPNPPHIPMGF(DIFGLDKONEM: false);
				if (!CJFEHIPPHPB.ContainsKey(IOJPEFJHEJM.GPNEDNDNELJ))
				{
					CJFEHIPPHPB.Add(IOJPEFJHEJM.GPNEDNDNELJ, OGLDOFHBDIP.get_Item(num2).IKADPDJLBIN.EEICGDNBCHC.gameObject);
				}
				OGLDOFHBDIP.RemoveAt(num2);
				break;
			}
		}
		for (int num3 = HAIIAODJIOH.Count - 1; num3 >= 0; num3--)
		{
			if (HAIIAODJIOH.get_Item(num3).CBIJMMCFJHF == IOJPEFJHEJM)
			{
				HAIIAODJIOH.get_Item(num3).NIJCKENBIHJ();
				HAIIAODJIOH.get_Item(num3).FPNPPHIPMGF(DIFGLDKONEM: false);
				if (!EAAGINGIGGN.ContainsKey(IOJPEFJHEJM.GPNEDNDNELJ))
				{
					EAAGINGIGGN.Add(IOJPEFJHEJM.GPNEDNDNELJ, HAIIAODJIOH.get_Item(num3).OMKDBIGDLGN.gameObject);
				}
				HAIIAODJIOH.RemoveAt(num3);
				break;
			}
		}
		for (int num4 = FCDKJGMHMHI.Count - 1; num4 >= 0; num4--)
		{
			if (FCDKJGMHMHI.get_Item(num4).CBIJMMCFJHF == IOJPEFJHEJM)
			{
				FCDKJGMHMHI.get_Item(num4).Clear();
				FCDKJGMHMHI.get_Item(num4).FPNPPHIPMGF(DIFGLDKONEM: false);
				if (!LLOMLOMJKMO.ContainsKey(IOJPEFJHEJM.GPNEDNDNELJ))
				{
					LLOMLOMJKMO.Add(IOJPEFJHEJM.GPNEDNDNELJ, FCDKJGMHMHI.get_Item(num4).OMKDBIGDLGN.gameObject);
				}
				FCDKJGMHMHI.RemoveAt(num4);
				break;
			}
		}
		for (int num5 = FLJNIGPHIOF.Count - 1; num5 >= 0; num5--)
		{
			if (FLJNIGPHIOF.get_Item(num5).CBIJMMCFJHF == IOJPEFJHEJM)
			{
				FLJNIGPHIOF.get_Item(num5).Clear();
				FLJNIGPHIOF.get_Item(num5).FPNPPHIPMGF(DIFGLDKONEM: false);
				if (!ALIKOHDBNDA.ContainsKey(IOJPEFJHEJM.GPNEDNDNELJ))
				{
					ALIKOHDBNDA.Add(IOJPEFJHEJM.GPNEDNDNELJ, FLJNIGPHIOF.get_Item(num5).AHAGAHFJIEI.gameObject);
				}
				FLJNIGPHIOF.RemoveAt(num5);
				break;
			}
		}
	}

	private void JDCAIEIOACC()
	{
		if (Singleton<OGNDAJIEOHA>.Instance.EOCIJMOMOBJ?.FKEGFKEEFIJ == null)
		{
			return;
		}
		foreach (JIOPDPDJLNI.BMOOEHNENHL item in Singleton<OGNDAJIEOHA>.Instance.EOCIJMOMOBJ.FKEGFKEEFIJ)
		{
			foreach (KeyValuePair<uint, JIOPDPDJLNI.BMOOEHNENHL.JGFEMAKFLDD> item2 in item.HNBNCNKNJGN)
			{
				if (item2.Key != 0 && item2.Value.FENKHJDMABL > 0)
				{
					EOOIKNCODAC eOOIKNCODAC = new EOOIKNCODAC();
					eOOIKNCODAC.FGHIOHCPJCF = item2.Value.JJHLGMKGBHG;
					eOOIKNCODAC.FENKHJDMABL = item2.Value.FENKHJDMABL;
					eOOIKNCODAC.MOMEFAKPFBL = item2.Value.MOMEFAKPFBL;
					AAEDGFBCDMK(item2.Key, eOOIKNCODAC);
				}
			}
		}
	}

	private void NNCAKDEEADL()
	{
		if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB != null && !Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.JMGIPECJDGI && Singleton<MEGKMIJCAOP>.Instance.FFEOLGCCCBI(PIMBOIHDNAI.BattleListAuto, Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB) && !DOIAAKIFOEE.IFGABDAGPOK && (DOIAAKIFOEE.OAALJNIPHJH((IPJEBGDPLAL)Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.NLCEOGLCJCH) || Singleton<OGNDAJIEOHA>.Instance.MKDBFMFNLME))
		{
			CLEFKKDNNPJ(OLICAOEPFLD: true, JLKFDPOHOPG: true);
		}
	}

	public void GANMJLBGPAE(bool IMBDBDFDNLH)
	{
		CLEFKKDNNPJ(OLICAOEPFLD: true, IMBDBDFDNLH);
	}

	public void PJMJMENKGKO(DNJBEJGCEKM IHIJNGMLPPK)
	{
		PBIGCMMGHBE((IBNMKMMAJFP.MMCLHPNCOOG)IHIJNGMLPPK.PGLIFEADPLM);
		HCILCPHNKHC();
	}

	public void CHEPHPNAHGL(long MGCHOMNCHKJ)
	{
		KHFOCAKGCHF?.CENBINGNOFK(MGCHOMNCHKJ);
		BJMOJDKGAEI?.CENBINGNOFK(MGCHOMNCHKJ);
	}

	private void LPKMGGMFDCO(DNJBEJGCEKM IHIJNGMLPPK)
	{
		NDLNOPMJBID.JGJELADEDDI();
		NDLNOPMJBID.FPNPPHIPMGF(ECACABAAFDJ: false);
	}

	private void CDJMDODEFLN(string LOFOELMBDBM, UnityEngine.Object BPNAMLNEDMJ, object DMLAAAJAFLL)
	{
		HCMEGELGGDA iOJPEFJHEJM = DMLAAAJAFLL as HCMEGELGGDA;
		GameObject lLJMDMEOLKJ = (GameObject)BPNAMLNEDMJ;
		PGCKDEMIBFF(lLJMDMEOLKJ, iOJPEFJHEJM);
	}

	public void IEDNBDLLDDO(Button IGFOELMFLOP, DOIAAKIFOEE.JEIFNAKHAIM BMPAIHKIDLK)
	{
		HFFOFCMHGFD.HFEKAIJHEFE.color = OGHFECDKBND.JBIFBGOAAKA;
		HFFOFCMHGFD.JLIIOBANHBA.SetActive(BMPAIHKIDLK == DOIAAKIFOEE.JEIFNAKHAIM.Normal);
		HFFOFCMHGFD.IMICBHLABCM.SetActive(BMPAIHKIDLK == DOIAAKIFOEE.JEIFNAKHAIM.BattleTwiceSpeed);
		HFFOFCMHGFD.GLIMJPMAPCA.SetActive(BMPAIHKIDLK == DOIAAKIFOEE.JEIFNAKHAIM.BattleThriceSpeed);
	}

	private void KOEPMEFJMBI(StageSide OBFCKDPJKIG, bool LLNGFKDEGDH = false)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected I4, but got Unknown
		//IL_0013: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: stloc 2 (out-of-bounds)*/;
		if ((int)/*Error near IL_0006: Stack underflow*/ != ((int[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ > /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((sbyte[])/*Error near IL_000d: Stack underflow*/)[/*Error near IL_000d: Stack underflow*/] = (sbyte)(/*Error near IL_000c: Stack underflow*/ / /*Error near IL_000c: Stack underflow*/);
		if ((int)/*Error near IL_0012: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0014: Stack underflow*/ == ((short[])/*Error near IL_0013: Stack underflow*/)[/*Error near IL_0013: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0016: Stack underflow*/ <= /*Error near IL_0016: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	private void HCBMGOFIGLH()
	{
		GHJINGEHKHC?.HCBMGOFIGLH();
		GNOIKLMHKHD?.OHFINPJHGHO();
		BJMOJDKGAEI?.OHFINPJHGHO();
		AOAPPCAKBEK?.HCBMGOFIGLH();
		HFFOFCMHGFD.AMLGKCHLICP.enabled = true;
		HFFOFCMHGFD.AMLGKCHLICP.Rebind();
		NDLNOPMJBID?.CCCEDIBMMAM();
		ILJEJFFHHDF?.HCBMGOFIGLH();
		if (HFFOFCMHGFD.KICJNGNIACN != null)
		{
			HFFOFCMHGFD.KICJNGNIACN.HCBMGOFIGLH();
		}
	}

	private void JFNKDMNMDLH(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if ((bool)IHIJNGMLPPK.NGKDJOAJPGD)
		{
			BIGJNAILOBD bJIKAOBMKOP = (BIGJNAILOBD)IHIJNGMLPPK.PGLIFEADPLM;
			NDLNOPMJBID.FBMOFCNJCPN(JMIBAFKJDJF: true, bJIKAOBMKOP);
		}
		else
		{
			NDLNOPMJBID.FBMOFCNJCPN(JMIBAFKJDJF: false, null);
		}
	}

	private void HJOMJBKODMC()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(567u, ABDFILOFBPC);
		Singleton<MessageSystemEx>.Instance.AddListener(1u, HNHMMHIJHNH);
		Singleton<MessageSystemEx>.Instance.AddListener(609u, MAOMJAFBDHA);
		Singleton<MessageSystemEx>.Instance.AddListener(93u, HNHMMHIJHNH);
		Singleton<MessageSystemEx>.Instance.AddListener(92u, MAOMJAFBDHA);
		Singleton<MessageSystemEx>.Instance.AddListener(502u, HNHMMHIJHNH);
		Singleton<MessageSystemEx>.Instance.AddListener(503u, MAOMJAFBDHA);
		Singleton<MessageSystemEx>.Instance.AddListener(101103u, CNKOGLGMJCM);
		Singleton<MessageSystemEx>.Instance.AddListener(101104u, CAAOADHHNCO);
		Singleton<MessageSystemEx>.Instance.AddListener(101058u, FJBLEHHAFPJ);
		Singleton<MessageSystemEx>.Instance.AddListener(101136u, AEFBCHHPGPC);
		Singleton<MessageSystemEx>.Instance.AddListener(10u, KENAMDHBBHP);
		Singleton<MessageSystemEx>.Instance.AddListener(71u, KPBMFKHHPHN);
		Singleton<MessageSystemEx>.Instance.AddListener(642u, KJKAPLFHIHN);
		Singleton<MessageSystemEx>.Instance.AddListener(610u, FJJILBMMCDP);
		Singleton<MessageSystemEx>.Instance.AddListener(101135u, NPJJEMBNHDO);
		Singleton<MessageSystemEx>.Instance.AddListener(4294967194u, NJKLFDMMNAA);
		Singleton<MessageSystemEx>.Instance.AddListener(47u, NMIJDALPKFI);
		Singleton<MessageSystemEx>.Instance.AddListener(671u, BHGJDEPOHHB);
		Singleton<MessageSystemEx>.Instance.AddListener(1141u, MFLCHINJGFK);
		Singleton<MessageSystemEx>.Instance.AddListener(1142u, DGEGNLGHBDA);
		Singleton<MessageSystemEx>.Instance.AddListener(101188u, GCECFAICJMB);
		Singleton<MessageSystemEx>.Instance.AddListener(101189u, IGEFKOCEDAJ);
		Singleton<MessageSystemEx>.Instance.AddListener(101190u, PKLJDPEFCHG);
		Singleton<MessageSystemEx>.Instance.AddListener(221011u, PCPIFGAGDPM);
		Singleton<MessageSystemEx>.Instance.AddListener(549u, LKHKBGCAPAA);
		Singleton<MessageSystemEx>.Instance.AddListener(548u, LKHKBGCAPAA);
		Singleton<MessageSystemEx>.Instance.AddListener(723u, GGLOEBIEAMI);
		Singleton<MessageSystemEx>.Instance.AddListener(724u, BDHHAFEEOGM);
	}

	public void HPAHDCLFJCO()
	{
		foreach (OIIAKCLLEDI item in KPMMEGKPEHG)
		{
			if (item.MEPGNAHLAMK == null || item.MEPGNAHLAMK.HPMLIOLJFFH != StageSide.Player1)
			{
				continue;
			}
			if (Singleton<OGNDAJIEOHA>.Instance.GBMIEDHBDOM == StageSide.Player1)
			{
				if (item.MEPGNAHLAMK.GFBBPOKJGNF == GFBBPOKJGNF.kAlive)
				{
					if (item.MEPGNAHLAMK.GNCIPDFPEJH)
					{
						item.DHBIHKIPFEM();
					}
					else if (item.MEPGNAHLAMK is BALGKLDJEIK { EPCMGCCJFEP: not false })
					{
						item.DHBIHKIPFEM();
					}
					else
					{
						item.NMIJDALPKFI();
					}
				}
				else
				{
					item.NMIJDALPKFI();
				}
			}
			else
			{
				item.DHBIHKIPFEM();
			}
		}
	}

	private void PBIGCMMGHBE(IBNMKMMAJFP.MMCLHPNCOOG ALCIGEEILIN)
	{
		if (DJOAJFIEEKO == null)
		{
			HFFOFCMHGFD.FMLMNOHLFJC.gameObject.KJKHOEOBEPE(JLDANEKNAAH: true);
			DJOAJFIEEKO = new ANOFBKEOGPO(HFFOFCMHGFD.FMLMNOHLFJC);
		}
		DJOAJFIEEKO.OKIKBDFFKDL(ALCIGEEILIN);
	}

	private void AGNLENPHCFK(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK.PGLIFEADPLM is HCMEGELGGDA { HPMLIOLJFFH: StageSide.Player1 } hCMEGELGGDA)
		{
			hCMEGELGGDA.AMKNLFKIFDO(PEJCAMCAJGM.eStartMove);
		}
	}

	public void GLCFOBMHEFO(bool JMIBAFKJDJF, GEDOJPFMCMG MJCGECFOFLP = null)
	{
		if (JMIBAFKJDJF)
		{
			if (MJCGECFOFLP is IMIPKEGHHMP)
			{
				IMIPKEGHHMP iMIPKEGHHMP = MJCGECFOFLP as IMIPKEGHHMP;
				if (iMIPKEGHHMP.EIJECAKIIIM == JJEJBKMAGPH.Preset && LKPKEOCIFAI.CAAJLOFAKAH.GetDataById(iMIPKEGHHMP.OEJKOIFFFEK).MPFHIJHNEIP == 2)
				{
					ELJAAJIPCKH.BHAFBMFCAPK((int)MJCGECFOFLP.MCGAGLHLLPG, iMIPKEGHHMP, iMIPKEGHHMP.CBLHHMLLKCE);
					return;
				}
				EOICOPLMKAL eOICOPLMKAL = new EOICOPLMKAL();
				CEAEFDODDFO aHIMLLJCLLP = JJIHCAPFEHO.MNKPJLOHFJL(iMIPKEGHHMP);
				eOICOPLMKAL.PKBKGFGNFBL(aHIMLLJCLLP);
				ELJAAJIPCKH.MPCNKJNKGOL(MJCGECFOFLP as IMIPKEGHHMP, eOICOPLMKAL, iMIPKEGHHMP.CBLHHMLLKCE, iMIPKEGHHMP.FNLEFMLEHNK);
			}
			else if (MJCGECFOFLP is MJDGGFCLNLM)
			{
				ELJAAJIPCKH.MPCNKJNKGOL(MJCGECFOFLP as MJDGGFCLNLM);
			}
			else if (MJCGECFOFLP is BALGKLDJEIK)
			{
				ELJAAJIPCKH.MPCNKJNKGOL(MJCGECFOFLP as BALGKLDJEIK);
			}
		}
		else
		{
			if (CBNHKFAGOPD != null)
			{
				CBNHKFAGOPD.AKPGFBCHOBE();
			}
			ELJAAJIPCKH.ENGADFKMDHK();
		}
	}

	private void PKMLLLGGOKO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		uint aDGAEJOCILH = (uint)DKMPBDOFJNA.PGLIFEADPLM;
		MNLCOEFAPKJ fGHIOHCPJCF = DKMPBDOFJNA.JOKJKBCBJAG("EnemyActor") as MNLCOEFAPKJ;
		if ((bool)DKMPBDOFJNA.JOKJKBCBJAG("IsShow"))
		{
			int fENKHJDMABL = (int)DKMPBDOFJNA.JOKJKBCBJAG("SubStageIndex");
			uint mOMEFAKPFBL = (uint)DKMPBDOFJNA.JOKJKBCBJAG("HintId");
			EOOIKNCODAC eOOIKNCODAC = new EOOIKNCODAC();
			eOOIKNCODAC.FGHIOHCPJCF = fGHIOHCPJCF;
			eOOIKNCODAC.FENKHJDMABL = fENKHJDMABL;
			eOOIKNCODAC.MOMEFAKPFBL = mOMEFAKPFBL;
			AAEDGFBCDMK(aDGAEJOCILH, eOOIKNCODAC);
		}
		else
		{
			PEGFEJPECNF(aDGAEJOCILH);
		}
	}

	public void EHJHDMJIGDD()
	{
		HFFOFCMHGFD.JLIIOBANHBA.SetActive(value: true);
		HFFOFCMHGFD.IMICBHLABCM.SetActive(value: false);
		HFFOFCMHGFD.GLIMJPMAPCA.SetActive(value: false);
		HFFOFCMHGFD.HFEKAIJHEFE.color = OGHFECDKBND.NDDGENBGOLP;
	}

	private void MJLBFPDIIJM(DNJBEJGCEKM IHIJNGMLPPK)
	{
		FIGIOMGOIMI = false;
		GDDIBPKILCI(DIFGLDKONEM: true, GJNONNLBMBE: true);
		if (FFFGAJGEOLP.LNIBOOHEIAD is GGBGFEBMBIA gGBGFEBMBIA)
		{
			KADOPFPNCDJ(gGBGFEBMBIA.POFGHDDADCI(ABMFGNDBCDL.SpecialCmdBtn));
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(5001228u, null);
	}

	private void CNMPLOGNACA(DNJBEJGCEKM IHIJNGMLPPK)
	{
		DOIAAKIFOEE.JEIFNAKHAIM lJLEGLFNIEE = (DOIAAKIFOEE.JEIFNAKHAIM)IHIJNGMLPPK.PGLIFEADPLM;
		LJLEGLFNIEE = lJLEGLFNIEE;
		ABINEEIKGJG();
	}

	private bool IFJABGMAMOB(IReadOnlyList<long> JPFCMHEDDEJ, long IHCHOJFOAAJ)
	{
		foreach (long item in JPFCMHEDDEJ)
		{
			if (item == IHCHOJFOAAJ)
			{
				return true;
			}
		}
		return false;
	}

	public void DDHFAJDAEPK(Button IGFOELMFLOP, bool JNFINIOCLBP, bool LLNGFKDEGDH = false)
	{
		if (IGFOELMFLOP != null)
		{
			Color color;
			if (JNFINIOCLBP)
			{
				ColorUtility.TryParseHtmlString("#f0af14", out color);
			}
			else
			{
				ColorUtility.TryParseHtmlString("#DCDCDC", out color);
			}
			Image image = BJELBPNBMGF.HFDJAMHIMAA<Image>(IGFOELMFLOP.gameObject.transform, "IconNor");
			if (image != null)
			{
				image.color = color;
			}
			IGFOELMFLOP.NPHPGCCJMMO(JNFINIOCLBP || !LLNGFKDEGDH);
		}
	}

	private void KLAIJHLPMAA(HJOAHIHDJEL MMDEGIHJCPL)
	{
		foreach (JNAHGINFAAC item in MMDEGIHJCPL.EAHBDDKAPNC)
		{
			JPIBEPHOMCD jPIBEPHOMCD = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI;
			foreach (long item2 in jPIBEPHOMCD.NHDJJBNMKBM((int)item.BNAOLELPDNP))
			{
				GEDOJPFMCMG iOJPEFJHEJM = jPIBEPHOMCD.FCEHIPINJJN(item2);
				BCKJMBJKJLE(iOJPEFJHEJM, item.MOMEFAKPFBL, item.JGHOMMNALCB);
			}
		}
	}

	public bool JFFGFHKLHCC()
	{
		return HBNMJFMKBHB;
	}

	public void KDNCGDBILIN(Vector3 EKAGEPKFIAF, out Vector3 CFCFMOMKBNG, out Vector3 LGICCMEPDIA)
	{
		Vector3 vector = IDIFDAKBCOE.WorldToScreenPoint(EKAGEPKFIAF);
		if (vector.z < 0f)
		{
			vector.x = 0f - vector.x;
			vector.y = 0f - vector.y;
		}
		Vector3 vector2 = vector - GHGPICADOBN;
		float num = Mathf.Atan2(vector2.y, vector2.x);
		float num2 = GHGPICADOBN.x + CGDKDPOCBIE * Mathf.Cos(num);
		float num3 = GHGPICADOBN.y + CGDKDPOCBIE * Mathf.Sin(num);
		CFCFMOMKBNG = Vector3.zero;
		CFCFMOMKBNG.x = num2 - (float)(Screen.width / 2);
		CFCFMOMKBNG.y = num3 - (float)(Screen.height / 2) + (float)DMGPHGFGBAN;
		LGICCMEPDIA = Vector3.zero;
		LGICCMEPDIA.z = num * 57.29578f - 90f;
	}

	public void KEJHFLLILNP(bool GJNONNLBMBE = false)
	{
		if (Singleton<OGNDAJIEOHA>.Instance == null || Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM == null)
		{
			return;
		}
		Camera camera = NKKIJGDCLGA.NKAPEHMHMDB;
		if (LBIENJNLDJC == null)
		{
			LBIENJNLDJC = Singleton<KOOODOBOGBA>.Instance.HJHBDOIFGHJ(KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		}
		if (JHEBGGACNIK == null)
		{
			JHEBGGACNIK = Singleton<KOOODOBOGBA>.Instance.NKLIIDBBFEL(KOOODOBOGBA.OFPKOLFGBEM.BattleUI)?.NJGOAIEBIIC();
		}
		if (!(camera != null) || !(LBIENJNLDJC != null) || Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM == null)
		{
			return;
		}
		Transform transform = camera.transform;
		bool pEFHFIHFKCH = false;
		if (NIAJMJELPBG != transform.position || NNPDPBHBHHH != transform.rotation)
		{
			NIAJMJELPBG = transform.position;
			NNPDPBHBHHH = transform.rotation;
			pEFHFIHFKCH = true;
		}
		if (DOIAAKIFOEE.AAMBFOCKJKN)
		{
			if (MEEDMDMIPFM.activeSelf && MEEDMDMIPFM.transform.localScale != Vector3.zero)
			{
				for (int i = 0; i < HAIIAODJIOH.Count; i++)
				{
					HAIIAODJIOH.get_Item(i).PKCIKMMAODB(camera, LBIENJNLDJC);
				}
			}
		}
		else if (MEEDMDMIPFM.activeSelf && MEEDMDMIPFM.transform.localScale != Vector3.zero)
		{
			Vector3 zero = Vector3.zero;
			if (Singleton<OGNDAJIEOHA>.Instance.JJBEPKGGLCI == JEDDCELOEPH.JEEDBIGHHOM.Auto && Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.OPGJCNLGGEB.OOMBBOOCGKH == BBBBFBEABIE.TPS && Singleton<OGNDAJIEOHA>.Instance.OPMAEOECDFP != null && Singleton<OGNDAJIEOHA>.Instance.OPMAEOECDFP.AEMIODFJKKJ is BOJFGPGNBNC bOJFGPGNBNC)
			{
				PNKNHPBGGFG pNKNHPBGGFG = bOJFGPGNBNC.MPJKALMKEDE(PIMILFHPNJI.HeadNode);
				Vector3 position = pNKNHPBGGFG.OPADFCOKLIM + transform.right * 0.5f;
				Vector2 vector = camera.WorldToScreenPoint(pNKNHPBGGFG.OPADFCOKLIM);
				Vector2 vector2 = camera.WorldToScreenPoint(position);
				zero.x = 2f * vector.x - vector2.x;
				zero.y = vector2.x;
				zero.z = vector.y;
			}
			for (int j = 0; j < KPMMEGKPEHG.Count; j++)
			{
				KPMMEGKPEHG.get_Item(j).PKCIKMMAODB(camera, pEFHFIHFKCH, zero, LBIENJNLDJC, JHEBGGACNIK, GJNONNLBMBE);
			}
		}
		if (!MEEDMDMIPFM.activeSelf || !(MEEDMDMIPFM.transform.localScale != Vector3.zero))
		{
			return;
		}
		for (int k = 0; k < FCDKJGMHMHI.Count; k++)
		{
			FCDKJGMHMHI.get_Item(k).PKCIKMMAODB(camera, pEFHFIHFKCH, LBIENJNLDJC, JHEBGGACNIK);
		}
		for (int l = 0; l < OGLDOFHBDIP.Count; l++)
		{
			OGLDOFHBDIP.get_Item(l).PKCIKMMAODB(camera, pEFHFIHFKCH, LBIENJNLDJC, JHEBGGACNIK);
		}
		for (int m = 0; m < FLJNIGPHIOF.Count; m++)
		{
			FLJNIGPHIOF.get_Item(m).PKCIKMMAODB(camera, pEFHFIHFKCH, LBIENJNLDJC, JHEBGGACNIK);
		}
		foreach (KeyValuePair<long, GPHJDJMCNGL> item in OOBNEGDJNDC)
		{
			item.Value?.PKCIKMMAODB(camera, pEFHFIHFKCH, LBIENJNLDJC, JHEBGGACNIK);
		}
	}

	private bool HHAHILANIMM(StageSide JHFANBOIACB)
	{
		List<HCMEGELGGDA> list = global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.BPNNBLKPKGL();
		Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FIODGKHBNAF(JHFANBOIACB, list);
		if (list != null && list.Count > 0)
		{
			return true;
		}
		return false;
	}

	private void ALFCODKNEDA()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(567u, ABDFILOFBPC);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1u, HNHMMHIJHNH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(609u, MAOMJAFBDHA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(93u, HNHMMHIJHNH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(92u, MAOMJAFBDHA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(502u, HNHMMHIJHNH);
		Singleton<MessageSystemEx>.Instance.RemoveListener(503u, MAOMJAFBDHA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101103u, CNKOGLGMJCM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101104u, CAAOADHHNCO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101058u, FJBLEHHAFPJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101136u, AEFBCHHPGPC);
		Singleton<MessageSystemEx>.Instance.RemoveListener(10u, KENAMDHBBHP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(71u, KPBMFKHHPHN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(642u, KJKAPLFHIHN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(610u, FJJILBMMCDP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101135u, NPJJEMBNHDO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(4294967194u, NJKLFDMMNAA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(47u, NMIJDALPKFI);
		Singleton<MessageSystemEx>.Instance.RemoveListener(671u, BHGJDEPOHHB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1141u, MFLCHINJGFK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1142u, DGEGNLGHBDA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101188u, GCECFAICJMB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101189u, IGEFKOCEDAJ);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101190u, PKLJDPEFCHG);
		Singleton<MessageSystemEx>.Instance.RemoveListener(221011u, PCPIFGAGDPM);
		Singleton<MessageSystemEx>.Instance.RemoveListener(549u, LKHKBGCAPAA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(548u, LKHKBGCAPAA);
		Singleton<MessageSystemEx>.Instance.RemoveListener(723u, GGLOEBIEAMI);
		Singleton<MessageSystemEx>.Instance.RemoveListener(724u, BDHHAFEEOGM);
	}

	private void NBOHOINNIFI(string LOFOELMBDBM, UnityEngine.Object BPNAMLNEDMJ, object DMLAAAJAFLL)
	{
		GameObject gameObject = (GameObject)BPNAMLNEDMJ;
		Tuple<uint, EOOIKNCODAC> tuple = (Tuple<uint, EOOIKNCODAC>)DMLAAAJAFLL;
		gameObject.transform.localScale = Vector3.one;
		gameObject.transform.SetParent(CIJODFPPDIP.transform);
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.SetActive(value: true);
		GPHJDJMCNGL value = new GPHJDJMCNGL(gameObject?.transform, tuple.Item2);
		OOBNEGDJNDC.Add(tuple.Item1, value);
	}

	private void MPCLEPGHKMN(DNJBEJGCEKM IHIJNGMLPPK)
	{
		_ = (long)IHIJNGMLPPK.PGLIFEADPLM;
	}

	public void NMIJDALPKFI(DNJBEJGCEKM IHIJNGMLPPK)
	{
		long iHCHOJFOAAJ = (long)IHIJNGMLPPK.PGLIFEADPLM;
		if (!DOIAAKIFOEE.AAMBFOCKJKN)
		{
			OIIAKCLLEDI oIIAKCLLEDI = BIBNBAELADF(iHCHOJFOAAJ);
			if (oIIAKCLLEDI != null && oIIAKCLLEDI.MEPGNAHLAMK != null && oIIAKCLLEDI.MEPGNAHLAMK.HPMLIOLJFFH == StageSide.Player1)
			{
				oIIAKCLLEDI.NMIJDALPKFI();
			}
		}
	}

	private void JOCPAKLBNPP()
	{
		foreach (KeyValuePair<uint, DLDIBPAPIAL> item in NFBKLAOCNLK)
		{
			item.Value.GCOIBHGFMOC();
		}
		NFBKLAOCNLK.Clear();
		foreach (KeyValuePair<long, GPHJDJMCNGL> item2 in OOBNEGDJNDC)
		{
			item2.Value?.GCOIBHGFMOC();
		}
		OOBNEGDJNDC.Clear();
	}

	private void HNHMMHIJHNH(DNJBEJGCEKM IHIJNGMLPPK)
	{
		HCMEGELGGDA hCMEGELGGDA = IHIJNGMLPPK.PGLIFEADPLM as HCMEGELGGDA;
		if (hCMEGELGGDA != null && hCMEGELGGDA.ABNKINHJJGO)
		{
			if (hCMEGELGGDA is JLHMKBPLDGB jLHMKBPLDGB)
			{
				if (jLHMKBPLDGB.BOJNNPENBGF.DNNMGNFMNJB)
				{
					ACNEFMLGFPM(hCMEGELGGDA);
					LFBACCGNJIA(hCMEGELGGDA);
					FBOKMLCNMBJ(hCMEGELGGDA);
				}
				else if (!MFOJJCADFLK.FNGCCMMKDEK(jLHMKBPLDGB.HLHFOFNDINC.IAELMNIGCLG.EFBNCCHMFCE))
				{
					ALIBHNFLIPG(hCMEGELGGDA);
				}
				{
					foreach (GIINKEMJOJA item in jLHMKBPLDGB.BONNJGHCNBD)
					{
						if (!item.DEGJLAGLPCD.DMBNPEOACDM)
						{
							ACNEFMLGFPM((OAPGPFCGHPA)item);
						}
						else if (!MFOJJCADFLK.FNGCCMMKDEK(item.DEGJLAGLPCD.IAELMNIGCLG.EFBNCCHMFCE))
						{
							ALIBHNFLIPG((OAPGPFCGHPA)item);
						}
					}
					return;
				}
			}
			ACNEFMLGFPM(hCMEGELGGDA);
			LFBACCGNJIA(hCMEGELGGDA);
			FBOKMLCNMBJ(hCMEGELGGDA);
		}
		else if (hCMEGELGGDA != null && hCMEGELGGDA is BALGKLDJEIK bALGKLDJEIK && bALGKLDJEIK.GJOEDMDBMHL())
		{
			FBOKMLCNMBJ(hCMEGELGGDA);
		}
	}

	private void CAAOADHHNCO(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (IHIJNGMLPPK.NGKDJOAJPGD is BFDIGEGDEPK bFDIGEGDEPK)
		{
			if (ENNCJILBNPG() && bFDIGEGDEPK.JHHHAJMHFGC() && bFDIGEGDEPK.CHOJAILHNIJ.HPMLIOLJFFH == StageSide.Player1)
			{
				KPEKBFMKLKN.EGKLJKGMMKH();
				KPEKBFMKLKN.IOHHGFCCBFN();
				KPEKBFMKLKN.FILLMFAJCPJ(IMBDBDFDNLH: false);
			}
			else
			{
				KPEKBFMKLKN.EGKLJKGMMKH();
				KPEKBFMKLKN.IOHHGFCCBFN();
				KPEKBFMKLKN.FILLMFAJCPJ(IMBDBDFDNLH: false);
			}
		}
	}

	private void EAHOCDHNLBO(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (ADHIPGMPEAO.MPENGFBMNJI != null && IHIJNGMLPPK.PGLIFEADPLM is FEAOJHGABFL fEAOJHGABFL && fEAOJHGABFL.GPNEDNDNELJ == ADHIPGMPEAO.MPENGFBMNJI.GPNEDNDNELJ)
		{
			GHJINGEHKHC.CGFHJECHAFC();
		}
	}

	public void HMJJDPGFBED(bool LHAKAMMMCHM)
	{
		if (LHAKAMMMCHM)
		{
			JALIIEPGPNL?.EKGIFIOJFDL();
		}
		else
		{
			JALIIEPGPNL?.IJHDOHIDJAF();
		}
	}

	public void KODCJNBNFNI(DNJBEJGCEKM IHIJNGMLPPK)
	{
		PJPAMCPPEJA(ABMFGNDBCDL.CameraBtn, IOGJPHHKCCB(ABMFGNDBCDL.CameraBtn));
	}

	private void OKDBMDEHJFN(DNJBEJGCEKM DKMPBDOFJNA)
	{
	}

	private void HBIOKDADDNG(GEDOJPFMCMG DJKCIMOBOCM)
	{
		if (!(DJKCIMOBOCM is HPHKNEEAIHA) || DJKCIMOBOCM.LADOMFNPHAO || DJKCIMOBOCM.CMDCHMKIDID || DJKCIMOBOCM.CPBHCKIFHKK)
		{
			return;
		}
		bool flag = false;
		if (CJFEHIPPHPB.Count > 0)
		{
			flag = !CJFEHIPPHPB.TryGetValue(DJKCIMOBOCM.GPNEDNDNELJ, out var value);
			if (!flag)
			{
				FMMFMIBCJDP(value, DJKCIMOBOCM);
				value.SetActive(!DJKCIMOBOCM.LADOMFNPHAO);
				CJFEHIPPHPB.Remove(DJKCIMOBOCM.GPNEDNDNELJ);
			}
		}
		else
		{
			flag = true;
		}
		if (flag)
		{
			if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB.JNPLIJFMHMB == JNPLIJFMHMB.Reconnecting)
			{
				Singleton<JIHMNDGPNMF>.Instance.FAFMDKNLKKH("Combat/CombatEnemyName.prefab", MAAENAHMEBE, DJKCIMOBOCM);
			}
			else
			{
				Singleton<JIHMNDGPNMF>.Instance.ICIKGCOPEJC("Combat/CombatEnemyName.prefab", MAAENAHMEBE, DJKCIMOBOCM);
			}
		}
	}

	private void PIMEFFGDGOC(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (Singleton<OGNDAJIEOHA>.Instance.JKBOKGMPBGF || Singleton<OGNDAJIEOHA>.Instance.PDAELJDCAJG > 1)
		{
			JHKBBAOEMDB(DOPNDNCHIAB: true);
		}
	}

	private void KBIEPEIGKDF(float PHLIBECGKMO)
	{
		if (Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM != null)
		{
			Camera camera = NKKIJGDCLGA.NKAPEHMHMDB;
			if (LBIENJNLDJC == null)
			{
				LBIENJNLDJC = Singleton<KOOODOBOGBA>.Instance.HJHBDOIFGHJ(KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
			}
			if (JHEBGGACNIK == null)
			{
				JHEBGGACNIK = Singleton<KOOODOBOGBA>.Instance.NKLIIDBBFEL(KOOODOBOGBA.OFPKOLFGBEM.BattleUI)?.NJGOAIEBIIC();
			}
			if (camera != null && LBIENJNLDJC != null)
			{
				KEJHFLLILNP();
				KPEKBFMKLKN.KBIEPEIGKDF(camera, LBIENJNLDJC);
				Singleton<KCBOGPGGCPA>.Instance?.KBIEPEIGKDF(camera, LBIENJNLDJC);
				HFFOFCMHGFD?.HOCONMIJFDI(NBCCODHEJLA, NAHMKKPKFBN);
			}
		}
	}

	private void BCKJMBJKJLE(GEDOJPFMCMG IOJPEFJHEJM, uint KFHKDLHKMLC, uint JFDBEBMJNEE)
	{
		if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB.BFNMHCFDELN > JNPLIJFMHMB.eEmbattle)
		{
			BIBNBAELADF(IOJPEFJHEJM.GPNEDNDNELJ)?.HLLMIOFIBHF(JLDANEKNAAH: true, KFHKDLHKMLC, JFDBEBMJNEE + 1);
		}
	}

	private void KEJKKMEEHBF()
	{
		Singleton<MAJJPHNKMKL>.Instance.GCOIBHGFMOC();
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(JIPEHOMAJNO.gameObject);
		JIPEHOMAJNO = null;
	}

	private void EEGKFOGLKDN(DNJBEJGCEKM IHIJNGMLPPK)
	{
		foreach (KeyValuePair<uint, DLDIBPAPIAL> item in NFBKLAOCNLK)
		{
			EKIPEBGPIBC(item.Value, item.Key, GEPPCBAKJNN: false, Singleton<OGNDAJIEOHA>.Instance.OEOKGIFEJKG);
		}
	}

	private void JELHABCHMAO(DNJBEJGCEKM IHIJNGMLPPK)
	{
		NCNLJOAEJGK aHPBDLGGLLM = IHIJNGMLPPK.NGKDJOAJPGD as NCNLJOAEJGK;
		NDLNOPMJBID.MEDBHGKGLGD(aHPBDLGGLLM);
	}

	public void HOKBKJCEMDF(DNJBEJGCEKM IHIJNGMLPPK)
	{
		IDEKBBKNGMD();
	}

	protected override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		HANOLEKNMAJ();
		HFFOFCMHGFD?.PGMKNPMEBOH();
		CPGDIDBFPHH?.LKOLLIOIEBI(PHLIBECGKMO);
		CADOEAMIIOJ?.Update();
		DLIAKAIGIGC();
		if (FFFGAJGEOLP != null && FFFGAJGEOLP.PKDGPAJBEAC)
		{
			FFFGAJGEOLP.Update(PHLIBECGKMO, PHLIBECGKMO);
		}
	}

	private void CHAELJHMKKI(bool ECACABAAFDJ)
	{
		if (Singleton<OGNDAJIEOHA>.Instance.CKLEBMNFDDA && HFFOFCMHGFD.OLCLOGAPDIC != null)
		{
			HFFOFCMHGFD.OLCLOGAPDIC.gameObject.SetActive(ECACABAAFDJ);
		}
	}

	[CompilerGenerated]
	private void PMGGABPMMPB(object BLBAOLKJKLI)
	{
		DOIAAKIFOEE.PNDJPOMEHFP((IPJEBGDPLAL)Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.NLCEOGLCJCH, NMBFAHLNFFF: false);
		CLEFKKDNNPJ();
	}

	private void BBCJIPIKEMI()
	{
		if (FFFGAJGEOLP.LNIBOOHEIAD is BFECGACOIKI || FFFGAJGEOLP.LNIBOOHEIAD is GGBGFEBMBIA { BEMLBKEDNLD: not false })
		{
			return;
		}
		bool flag = true;
		List<HCMEGELGGDA> list = global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.BPNNBLKPKGL();
		Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FIODGKHBNAF(ADHIPGMPEAO.PLPMIMIMGCB, list);
		for (int i = 0; i < list.Count; i++)
		{
			if (list.get_Item(i).OHAAPMNAEPF)
			{
				flag = false;
			}
		}
		global::CBJBMMNFNCJ<List<HCMEGELGGDA>>.ReleaseGlobal(list);
		ADHIPGMPEAO.EBEAAFMGODF = true;
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.5f, (object BPHHALPPCME) =>
		{
			ADHIPGMPEAO.EBEAAFMGODF = false;
		});
		if (!flag)
		{
			MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(208), HOMJKCMHFCE.OEFJKLGKDEC(15), null, IFGBAHJKCAK, null, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		}
		else
		{
			IFGBAHJKCAK(null);
		}
	}

	private void ABDFILOFBPC(DNJBEJGCEKM IHIJNGMLPPK)
	{
		bool active = (bool)IHIJNGMLPPK.PGLIFEADPLM;
		MEEDMDMIPFM.SetActive(active);
	}

	public void LNHNCBMFOPA(DNJBEJGCEKM IHIJNGMLPPK)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected I4, but got Unknown
		//IL_0013: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: stloc 2 (out-of-bounds)*/;
		if ((int)/*Error near IL_0006: Stack underflow*/ != ((int[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0004: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ > /*Error near IL_000b: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((sbyte[])/*Error near IL_000d: Stack underflow*/)[/*Error near IL_000d: Stack underflow*/] = (sbyte)(/*Error near IL_000c: Stack underflow*/ / /*Error near IL_000c: Stack underflow*/);
		if ((int)/*Error near IL_0012: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0014: Stack underflow*/ == ((short[])/*Error near IL_0013: Stack underflow*/)[/*Error near IL_0013: Stack underflow*/])
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0016: Stack underflow*/ <= /*Error near IL_0016: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	public void JLJDOIEFPON(bool LHAKAMMMCHM)
	{
		if (LHAKAMMMCHM)
		{
			BPIJLOBLHMO?.EKGIFIOJFDL();
		}
		else
		{
			BPIJLOBLHMO?.IJHDOHIDJAF();
		}
	}

	private void DGEGNLGHBDA(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (ADHIPGMPEAO != null)
		{
			ADHIPGMPEAO.NHFPDMLHCEM = false;
		}
	}

	public void LDDOIIMINKN()
	{
		if (DOIAAKIFOEE.AAMBFOCKJKN)
		{
			foreach (AAKDJMHNGKL item in HAIIAODJIOH)
			{
				item.NBNMMOFBCDB();
			}
			return;
		}
		foreach (OIIAKCLLEDI item2 in KPMMEGKPEHG)
		{
			item2.NBNMMOFBCDB();
		}
	}

	public void HHBFKNCCKEG()
	{
		if (Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.NKGFNBPBCGI<HAGJPJOODBL>().PFLIGICDMCP != StageSide.Player1)
		{
			return;
		}
		foreach (OIIAKCLLEDI item in KPMMEGKPEHG)
		{
			if (item.MEPGNAHLAMK != null && !item.MEPGNAHLAMK.LADOMFNPHAO && item.MEPGNAHLAMK.HPMLIOLJFFH == StageSide.Player1)
			{
				item.DHBIHKIPFEM();
			}
		}
	}

	private void FLGDKFABKJE(DNJBEJGCEKM IHIJNGMLPPK)
	{
		ADMOHHHBPKL aDMOHHHBPKL = (ADMOHHHBPKL)IHIJNGMLPPK.PGLIFEADPLM;
		if (aDMOHHHBPKL == ADMOHHHBPKL.Battle)
		{
			HFFOFCMHGFD.OMLEMBFFKGF.alpha = 1f;
		}
	}

	private void KIEBIIMOJIC(DNJBEJGCEKM IHIJNGMLPPK)
	{
		StageSide dLCEBANEPAK = (StageSide)IHIJNGMLPPK.PGLIFEADPLM;
		StageSide stageSide = ADHIPGMPEAO.GBMIEDHBDOM;
		Singleton<MessageSystemEx>.Instance.SendMessage(5001200u, stageSide);
		if (stageSide != ADHIPGMPEAO.PLPMIMIMGCB)
		{
			ADHIPGMPEAO.MPENGFBMNJI = null;
		}
		IKCDKOFHGOD(dLCEBANEPAK);
	}

	private void MAAENAHMEBE(string LOFOELMBDBM, UnityEngine.Object BPNAMLNEDMJ, object DMLAAAJAFLL)
	{
		GEDOJPFMCMG iOJPEFJHEJM = DMLAAAJAFLL as GEDOJPFMCMG;
		GameObject lLJMDMEOLKJ = (GameObject)BPNAMLNEDMJ;
		FMMFMIBCJDP(lLJMDMEOLKJ, iOJPEFJHEJM);
	}

	[MethodImpl((MethodImplOptions)256)]
	private void PNJHNJGGOMC(GameObject BPNAMLNEDMJ, bool ECACABAAFDJ)
	{
		BPNAMLNEDMJ.transform.localScale = (ECACABAAFDJ ? Vector3.one : Vector3.zero);
	}

	private void IFEIACFMPBF()
	{
		foreach (KeyValuePair<uint, DLDIBPAPIAL> item in NFBKLAOCNLK)
		{
			item.Value.GCOIBHGFMOC();
		}
		NFBKLAOCNLK.Clear();
	}

	private void HGHOJLDDEGJ()
	{
		if (HLHGGHHHNIH == null)
		{
			return;
		}
		GEDOJPFMCMG gEDOJPFMCMG = ADHIPGMPEAO.JONCJHGAKLE;
		if (ADHIPGMPEAO.MPENGFBMNJI == null || ADHIPGMPEAO.MPENGFBMNJI.BHHDFGNPJGE == null || Singleton<OGNDAJIEOHA>.Instance.MPENGFBMNJI.NFOLIDFJLEO || (ADHIPGMPEAO.MPENGFBMNJI.GGHOMCKIIKB && ADHIPGMPEAO.MPENGFBMNJI.DKFKHJJOBFC == 0L))
		{
			BMAEKCBKMOC = false;
			PIDAAMHBHNP(NNCCMOCPMMH && BMAEKCBKMOC);
		}
		else
		{
			if (gEDOJPFMCMG == null)
			{
				return;
			}
			bool flag = gEDOJPFMCMG.OHAAPMNAEPF;
			uint num = ADHIPGMPEAO.MPENGFBMNJI.BHHDFGNPJGE.GPNEDNDNELJ;
			BMAEKCBKMOC = false;
			HLHGGHHHNIH.NJJPKLDFENA(num, BFIGFLGGDOP);
			NEIJLDONHOH(NMBFAHLNFFF: true);
			if (BFIGFLGGDOP.Count > 0)
			{
				if (flag)
				{
					foreach (long item in BFIGFLGGDOP)
					{
						BIGJNAILOBD bIGJNAILOBD = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.JPOPHDOMOIH(item);
						if (bIGJNAILOBD != null && bIGJNAILOBD.CLMPJEPLJNH(gEDOJPFMCMG))
						{
							NBCCODHEJLA = gEDOJPFMCMG.GPNEDNDNELJ;
							NAHMKKPKFBN = bIGJNAILOBD.GPNEDNDNELJ;
							BMAEKCBKMOC = !bIGJNAILOBD.CNLDHFJMBID;
							if (bIGJNAILOBD.AKDAELLJHIL != PLBOEFMNBMH.Normal)
							{
								BMAEKCBKMOC = false;
							}
							else if (bIGJNAILOBD.KOMHLFLKHCG(gEDOJPFMCMG.GPNEDNDNELJ))
							{
								HFFOFCMHGFD.AJMOLHDHKHK.sprite = APCFNMEIDEM.GAAKIGODILO(bIGJNAILOBD.FOHGDAFDCAA.BOBFHGFNCKJ);
								MMJCJHGDHGJ.DGGKOILCEBJ(HFFOFCMHGFD.AJMOLHDHKHK, 1f);
								HFFOFCMHGFD.EBAPAFIDMMO.text = JPKBLHJDOAI.MEKONCAOKFG(bIGJNAILOBD.FOHGDAFDCAA.MOLMKCBPIAH);
							}
							else
							{
								HFFOFCMHGFD.EBAPAFIDMMO.text = JPKBLHJDOAI.MEKONCAOKFG(bIGJNAILOBD.FOHGDAFDCAA.FEJDIFPNLOP);
								NEIJLDONHOH(NMBFAHLNFFF: false);
							}
							break;
						}
					}
				}
			}
			else
			{
				HLHGGHHHNIH.OPGANCALMDJ(num, BFIGFLGGDOP);
				if ((BFIGFLGGDOP.Count > 0) & flag)
				{
					JGLBEOGJFKB jGLBEOGJFKB = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.NKGFNBPBCGI<JGLBEOGJFKB>();
					foreach (long item2 in BFIGFLGGDOP)
					{
						IPCDJEOIKLI iPCDJEOIKLI = jGLBEOGJFKB.BNDHOGCGPEB(item2);
						if (iPCDJEOIKLI != null && iPCDJEOIKLI.DPGLIJKECEC && iPCDJEOIKLI.KHDOHAOPMGH)
						{
							NBCCODHEJLA = gEDOJPFMCMG.GPNEDNDNELJ;
							NAHMKKPKFBN = iPCDJEOIKLI.GPNEDNDNELJ;
							BMAEKCBKMOC = true;
							if (gEDOJPFMCMG.DKFKHJJOBFC != 0L)
							{
								BMAEKCBKMOC = false;
							}
							else if (iPCDJEOIKLI.JPCFCKBPKGH(gEDOJPFMCMG.GPNEDNDNELJ, gEDOJPFMCMG.HPMLIOLJFFH))
							{
								HFFOFCMHGFD.EBAPAFIDMMO.text = iPCDJEOIKLI.BNEBDJHJPKJ();
								NEIJLDONHOH(!iPCDJEOIKLI.EEBEKJOMPBJ());
							}
							else
							{
								HFFOFCMHGFD.EBAPAFIDMMO.text = JPKBLHJDOAI.MEKONCAOKFG(iPCDJEOIKLI.GEHJGFLHBMA.FEJDIFPNLOP);
								NEIJLDONHOH(NMBFAHLNFFF: false);
							}
							break;
						}
					}
				}
			}
			PIDAAMHBHNP(NNCCMOCPMMH && BMAEKCBKMOC);
		}
	}

	public void PFEJCNFHBMA(DNJBEJGCEKM IHIJNGMLPPK)
	{
		GNOIKLMHKHD?.GDNFJFIMHDE(IHIJNGMLPPK);
	}

	private void DFCKMKBPJIJ()
	{
		int num = Singleton<OGNDAJIEOHA>.Instance.JOFKANPGNHN;
		if (num == 20 || num == 53 || num == 43 || num == 44 || num == 60)
		{
			HFFOFCMHGFD.BOKLLDACKGA.gameObject.SetActive(value: true);
			ScrollListChild component = HFFOFCMHGFD.BOKLLDACKGA.GetComponent<ScrollListChild>();
			GameObject gameObject = UnityEngine.Object.Instantiate(component.childItem.gameObject, component.transform);
			ILJEJFFHHDF = new ILJEJFFHHDF(FNALHCEELGE: false, gameObject.transform, Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.PAPJDGEPNMB);
		}
		if (num == 72)
		{
			HFFOFCMHGFD.CAIOMOOOEJJ.KJKHOEOBEPE(JLDANEKNAAH: true);
			Transform kMJIHGABOMM = HFFOFCMHGFD.CAIOMOOOEJJ.GHHMGPGKEBD(HFFOFCMHGFD.CAIOMOOOEJJ.transform);
			IMDBABMLGGA = new IMDBABMLGGA(kMJIHGABOMM);
		}
	}

	private void LAAABINKNOI(CNHHFKNKAJP ILNNHDBMNMF, bool NMBFAHLNFFF)
	{
		if (NMBFAHLNFFF)
		{
			DMACAHCCJLF &= ~ILNNHDBMNMF;
		}
		else
		{
			DMACAHCCJLF |= ILNNHDBMNMF;
		}
		bool flag = DMACAHCCJLF == CNHHFKNKAJP.None;
		if (MEEDMDMIPFM.activeSelf && MEEDMDMIPFM.transform.localScale != Vector3.zero && !flag)
		{
			for (int i = 0; i < KPMMEGKPEHG.Count; i++)
			{
				KPMMEGKPEHG.get_Item(i).ILPFDNLOLKC();
			}
		}
		MEEDMDMIPFM.EKMFDKMFNCO(flag);
	}

	public void FNJEOCMIELC(GameObject BPNAMLNEDMJ)
	{
		bool flag = DOIAAKIFOEE.FPGMLHJBCMP == 0;
		Singleton<MessageSystemEx>.Instance.SendMessage(221006u, flag, true);
	}

	public void GCDAALJHBDC(DNJBEJGCEKM IHIJNGMLPPK)
	{
		uint key = (uint)IHIJNGMLPPK.PGLIFEADPLM;
		EKDDLKBHOIF eKDDLKBHOIF = (EKDDLKBHOIF)IHIJNGMLPPK.NGKDJOAJPGD;
		if (NFBKLAOCNLK.TryGetValue(key, out var value))
		{
			value.EMEAHLFEANG(eKDDLKBHOIF);
			value.HPFKDJKLMPH();
		}
		if (eKDDLKBHOIF is JNAHGINFAAC { BNAOLELPDNP: var bNAOLELPDNP })
		{
			JPIBEPHOMCD jPIBEPHOMCD = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI;
			foreach (long item in jPIBEPHOMCD.NHDJJBNMKBM((int)bNAOLELPDNP))
			{
				GEDOJPFMCMG gEDOJPFMCMG = jPIBEPHOMCD.FCEHIPINJJN(item);
				if (gEDOJPFMCMG != null)
				{
					KLAGCPCCHIJ(gEDOJPFMCMG);
				}
			}
		}
		if (eKDDLKBHOIF is BACCHCMECOO bACCHCMECOO)
		{
			foreach (int item2 in bACCHCMECOO.PIGFGAIDFML)
			{
				JPIBEPHOMCD jPIBEPHOMCD2 = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI;
				foreach (long item3 in Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI.NHDJJBNMKBM(item2))
				{
					GEDOJPFMCMG gEDOJPFMCMG2 = jPIBEPHOMCD2.FCEHIPINJJN(item3);
					if (gEDOJPFMCMG2 != null)
					{
						KLAGCPCCHIJ(gEDOJPFMCMG2);
					}
				}
			}
		}
		OKHEMDNKANJ();
	}

	private void AIPIINLENLF()
	{
		if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is FKMDMJMFIOE fKMDMJMFIOE)
		{
			OLHHEFFNOKP dataById = LKPKEOCIFAI.OGLFOEJHFBN.GetDataById(fKMDMJMFIOE.PHFCPKNENHD);
			if (dataById != null)
			{
				OCJBFOGOFEG = new KKNPKBIJDCK();
				OCJBFOGOFEG.LPGHBBNLIFA((int)dataById.AADIAHKHJPJ, dataById.CGBBEAHHHMG, dataById.HOFLNMBFJHE);
			}
		}
	}

	private void AAEDGFBCDMK(uint ADGAEJOCILH, EOOIKNCODAC DMLAAAJAFLL)
	{
		if (!OOBNEGDJNDC.ContainsKey(ADGAEJOCILH))
		{
			Tuple<uint, EOOIKNCODAC> tuple = Tuple.Create(ADGAEJOCILH, DMLAAAJAFLL);
			if (POAOOHBJOMG.TryGetValue(ADGAEJOCILH, out var value))
			{
				NBOHOINNIFI(string.Empty, value, tuple);
				POAOOHBJOMG.Remove(ADGAEJOCILH);
			}
			else
			{
				Singleton<JIHMNDGPNMF>.Instance.FAFMDKNLKKH("Combat/EnemySupportWarningItem.prefab", NBOHOINNIFI, tuple);
			}
		}
	}

	private void HCILCPHNKHC()
	{
		if (DJOAJFIEEKO != null)
		{
			DJOAJFIEEKO.CPJBEGADIPP();
		}
	}

	public void OLEHODDOHEA()
	{
		LJLEGLFNIEE++;
		if (LJLEGLFNIEE == DOIAAKIFOEE.JEIFNAKHAIM.MAX)
		{
			LJLEGLFNIEE = DOIAAKIFOEE.JEIFNAKHAIM.Normal;
		}
		DOIAAKIFOEE.FCLBEGOAOPM = (int)LJLEGLFNIEE;
		DOIAAKIFOEE.AJMJMLOJEIL = LJLEGLFNIEE;
		ABINEEIKGJG();
	}

	private void NHMGBHGIBGP()
	{
		if (DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.DzOxygenActive))
		{
			HFFOFCMHGFD.ABECGAONJNE.gameObject.SetActive(value: true);
			HFFOFCMHGFD.CALJEMDDDMC.gameObject.SetActive(value: true);
			HFFOFCMHGFD.INFEMKDJDKC();
		}
	}

	public void EKIHJPGDCNI(DNJBEJGCEKM IHIJNGMLPPK)
	{
		uint kKGHFGOJGPJ = (uint)IHIJNGMLPPK.PGLIFEADPLM;
		JNAHGINFAAC jNAHGINFAAC = (JNAHGINFAAC)IHIJNGMLPPK.NGKDJOAJPGD;
		BFBGKJPNMAH(kKGHFGOJGPJ, jNAHGINFAAC);
		JPIBEPHOMCD jPIBEPHOMCD = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI;
		foreach (long item in jPIBEPHOMCD.NHDJJBNMKBM((int)jNAHGINFAAC.BNAOLELPDNP))
		{
			GEDOJPFMCMG iOJPEFJHEJM = jPIBEPHOMCD.FCEHIPINJJN(item);
			BCKJMBJKJLE(iOJPEFJHEJM, jNAHGINFAAC.MOMEFAKPFBL, jNAHGINFAAC.JGHOMMNALCB);
		}
	}

	private int OBKLLALLPLH(StageSide FHPKDNAEBCJ, int ANBGMENAJGI = 0)
	{
		switch (FHPKDNAEBCJ)
		{
		case StageSide.Player1:
			ANBGMENAJGI = ((FHPKDNAEBCJ != ADHIPGMPEAO.PLPMIMIMGCB) ? 1 : 0);
			break;
		case StageSide.Player2:
			ANBGMENAJGI = ((FHPKDNAEBCJ != ADHIPGMPEAO.PLPMIMIMGCB) ? 1 : 0);
			break;
		case StageSide.Player3:
			ANBGMENAJGI = 2;
			break;
		case StageSide.Player4:
			ANBGMENAJGI = 3;
			break;
		}
		return ANBGMENAJGI;
	}

	public OIIAKCLLEDI BIBNBAELADF(long IHCHOJFOAAJ)
	{
		foreach (OIIAKCLLEDI item in KPMMEGKPEHG)
		{
			if (item.CBIJMMCFJHF.GPNEDNDNELJ == IHCHOJFOAAJ)
			{
				return item;
			}
		}
		return null;
	}

	public void CIAHFKCJDGE(DNJBEJGCEKM IHIJNGMLPPK)
	{
		Vector2 cDNBFBNDOAL = (Vector2)IHIJNGMLPPK.PGLIFEADPLM;
		KCNLKLHEGNI(cDNBFBNDOAL, 1);
	}

	public void LLIDGPLIOFE(DNJBEJGCEKM IHIJNGMLPPK)
	{
		GDDIBPKILCI(DIFGLDKONEM: true, GJNONNLBMBE: true);
	}

	private void MFHHKMKOMGN(object BLBAOLKJKLI)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(new DNJBEJGCEKM(240000u, null));
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		KPEKBFMKLKN.Update();
	}

	private void NBEFJDCLNJB(DNJBEJGCEKM IHIJNGMLPPK)
	{
		Singleton<JOLKMJMIHOP>.Instance.BHPCDDLKAEB(IHIJNGMLPPK);
		if (IHIJNGMLPPK.PGLIFEADPLM is GEDOJPFMCMG gEDOJPFMCMG)
		{
			Singleton<INILNBIPACN>.Instance.PKFEKEPGCED(gEDOJPFMCMG.GPNEDNDNELJ);
			if (KBPPFCMFOGE && gEDOJPFMCMG.AEMIODFJKKJ is BOJFGPGNBNC bOJFGPGNBNC && bOJFGPGNBNC.JMPMDLNJKKJ() && !bOJFGPGNBNC.GENHMNKEKID)
			{
				DBNMGIIDJAE dBNMGIIDJAE = FHNENMLABLD(gEDOJPFMCMG);
				dBNMGIIDJAE.Update();
				dBNMGIIDJAE.JJKNHEHBEAA(JLDANEKNAAH: true);
			}
		}
	}

	protected void POKNMPLHGLK(uint EBIKBKEKOHI)
	{
		if (!CEAIHOFKPCB.Contains(EBIKBKEKOHI))
		{
			Singleton<MessageSystemEx>.Instance.AddListener(EBIKBKEKOHI, EEKHCFIHBEP);
			CEAIHOFKPCB.Add(EBIKBKEKOHI);
		}
	}

	private void FIHHNGMMKNE()
	{
		if (DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.IsHaveDzCar))
		{
			HFFOFCMHGFD.ABECGAONJNE.gameObject.SetActive(value: true);
			HFFOFCMHGFD.NECEKILMGDA.gameObject.SetActive(value: true);
			HFFOFCMHGFD.JFPAEFJLMOA();
			HFFOFCMHGFD.EPFELMIKKAE();
		}
	}

	private void BDJLFLLBDIK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		HFFOFCMHGFD.BDJLFLLBDIK(ADHIPGMPEAO.PLIAKPIMEOB.IHCHOJFOAAJ);
		AOAPPCAKBEK.EDCPAHMMPKP();
		DIKFBIGDBGC?.AKLGILMAPPG();
	}

	public void AGNHNILAEEB(DNJBEJGCEKM IHIJNGMLPPK)
	{
		GDDIBPKILCI(DIFGLDKONEM: true);
	}

	private void PCLPIMFMBHA(bool JMIBAFKJDJF, bool GJNONNLBMBE)
	{
		KBPPFCMFOGE = JMIBAFKJDJF;
		if (JMIBAFKJDJF)
		{
			return;
		}
		foreach (KeyValuePair<long, DBNMGIIDJAE> item in DAFJIIFIOGP)
		{
			item.Value.AKPGFBCHOBE(GJNONNLBMBE);
		}
		DAFJIIFIOGP.Clear();
	}

	private void CNKOGLGMJCM(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (!(IHIJNGMLPPK.NGKDJOAJPGD is BFDIGEGDEPK bFDIGEGDEPK))
		{
			return;
		}
		if (ENNCJILBNPG() && bFDIGEGDEPK.JHHHAJMHFGC() && bFDIGEGDEPK.CHOJAILHNIJ.HPMLIOLJFFH == StageSide.Player1)
		{
			GDDIBPKILCI(DIFGLDKONEM: false, GJNONNLBMBE: true);
			List<GEDOJPFMCMG> kAJEKLBMAFB = bFDIGEGDEPK.KAJEKLBMAFB;
			if (kAJEKLBMAFB != null && kAJEKLBMAFB.Count >= 1)
			{
				GEDOJPFMCMG iOJPEFJHEJM = kAJEKLBMAFB.get_Item(0);
				KPEKBFMKLKN.HLLACDOKKMB();
				KPEKBFMKLKN.NNMGKKMOFIC();
				KPEKBFMKLKN.FILLMFAJCPJ(IMBDBDFDNLH: true);
				KPEKBFMKLKN.JFFDGABJKFP();
				KPEKBFMKLKN.MLCBIPNBJLE(iOJPEFJHEJM);
			}
		}
		else
		{
			KKGMCGLDLMC(IHIJNGMLPPK, ECACABAAFDJ: true);
		}
	}

	private void EDDJJBAAHEL()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(101218u, HLMPIKBBPFL);
		Singleton<MessageSystemEx>.Instance.AddListener(729u, PKMLLLGGOKO);
		Singleton<MessageSystemEx>.Instance.AddListener(98u, EEGKFOGLKDN);
		Singleton<MessageSystemEx>.Instance.AddListener(101225u, KONGFPIMAMD);
		Singleton<MessageSystemEx>.Instance.AddListener(101226u, GCDAALJHBDC);
		Singleton<MessageSystemEx>.Instance.AddListener(101227u, EKIHJPGDCNI);
		Singleton<MessageSystemEx>.Instance.AddListener(504u, PNHOCIMDECI);
	}

	private void FCLBEGOAOPM()
	{
		if (Singleton<MEGKMIJCAOP>.Instance.FFEOLGCCCBI(PIMBOIHDNAI.BattleListAccelerate, ADHIPGMPEAO.PLIAKPIMEOB, GIFLJFLLLJF: true))
		{
			OLEHODDOHEA();
			IEDNBDLLDDO(HFFOFCMHGFD.ODHPJNMEBPG, LJLEGLFNIEE);
		}
	}

	public void EAHIPEEPLAN(bool ECACABAAFDJ)
	{
		EAFGHOLMCEP = ECACABAAFDJ;
	}

	private void GIPIDENEGNN(bool JMIBAFKJDJF)
	{
		AOAPPCAKBEK?.FPNPPHIPMGF(JMIBAFKJDJF);
		CDBPEEPNOJJ(HFFOFCMHGFD.GHBMGFIKOHM.gameObject, JMIBAFKJDJF);
		if (HFFOFCMHGFD.KICJNGNIACN != null)
		{
			CDBPEEPNOJJ(HFFOFCMHGFD.NOLPNIOPPJM.gameObject, JMIBAFKJDJF);
			PNJHNJGGOMC(HFFOFCMHGFD.NOLPNIOPPJM.gameObject, JMIBAFKJDJF);
		}
		if (ILJEJFFHHDF != null)
		{
			CDBPEEPNOJJ(HFFOFCMHGFD.BOKLLDACKGA.gameObject, JMIBAFKJDJF);
			PNJHNJGGOMC(HFFOFCMHGFD.BOKLLDACKGA.gameObject, JMIBAFKJDJF);
		}
		if (IMDBABMLGGA != null)
		{
			CDBPEEPNOJJ(HFFOFCMHGFD.CAIOMOOOEJJ.gameObject, JMIBAFKJDJF);
			PNJHNJGGOMC(HFFOFCMHGFD.CAIOMOOOEJJ.gameObject, JMIBAFKJDJF);
		}
	}

	private void EKKHACDLLCP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if ((bool)DKMPBDOFJNA.PGLIFEADPLM)
		{
			GDDIBPKILCI(DIFGLDKONEM: false, GJNONNLBMBE: true);
		}
		else
		{
			GDDIBPKILCI(DIFGLDKONEM: true, GJNONNLBMBE: true);
		}
	}

	private void PGCKDEMIBFF(GEDOJPFMCMG IOJPEFJHEJM)
	{
		if (!Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.NONAJJMDIBF(IOJPEFJHEJM.MBKFGKEGDKO))
		{
			return;
		}
		bool flag = false;
		if (LLOMLOMJKMO.Count > 0)
		{
			flag = !LLOMLOMJKMO.TryGetValue(IOJPEFJHEJM.GPNEDNDNELJ, out var value);
			if (!flag)
			{
				PGCKDEMIBFF(value, IOJPEFJHEJM);
				value.SetActive(!IOJPEFJHEJM.LADOMFNPHAO);
				LLOMLOMJKMO.Remove(IOJPEFJHEJM.GPNEDNDNELJ);
			}
		}
		else
		{
			flag = true;
		}
		if (flag)
		{
			if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB.JNPLIJFMHMB == JNPLIJFMHMB.Reconnecting)
			{
				Singleton<JIHMNDGPNMF>.Instance.FAFMDKNLKKH("Combat/IncubationCountDownItem.prefab", CDJMDODEFLN, IOJPEFJHEJM);
			}
			else
			{
				Singleton<JIHMNDGPNMF>.Instance.ICIKGCOPEJC("Combat/IncubationCountDownItem.prefab", CDJMDODEFLN, IOJPEFJHEJM);
			}
		}
	}

	private void HFMAKNGNCKO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (ILJEJFFHHDF != null && (HCMEGELGGDA)DKMPBDOFJNA.PGLIFEADPLM is MJDGGFCLNLM iOJPEFJHEJM)
		{
			ILJEJFFHHDF.EDCPAHMMPKP(iOJPEFJHEJM);
		}
		if (IMDBABMLGGA != null)
		{
			IMDBABMLGGA.EDCPAHMMPKP();
		}
	}

	public void JHHLCLNAOPL(float NCAKKBGLALN)
	{
		if (DOIAAKIFOEE.AAMBFOCKJKN)
		{
			foreach (AAKDJMHNGKL item in HAIIAODJIOH)
			{
				item.DGGKOILCEBJ(1f);
			}
			return;
		}
		foreach (OIIAKCLLEDI item2 in KPMMEGKPEHG)
		{
			item2.DGGKOILCEBJ(NCAKKBGLALN);
		}
	}

	private void HFKCJAJCHGO(DNJBEJGCEKM IHIJNGMLPPK)
	{
		JHKBBAOEMDB(DOPNDNCHIAB: false);
	}

	public void GBLCMNAOPGC()
	{
		BFFHKLOFMKK.OKAPEKPKDFD oKAPEKPKDFD = new BFFHKLOFMKK.OKAPEKPKDFD();
		oKAPEKPKDFD.NJNHBOEMPFD = new List<BFFHKLOFMKK.MAKKONKEPNN>();
		HDNNIADDKFP ePECFMKCCGA = Singleton<OGNDAJIEOHA>.Instance.EPECFMKCCGA;
		for (uint num = 1u; num <= 3; num++)
		{
			HDNNIADDKFP.BJNMEKJOMEP bJNMEKJOMEP = ePECFMKCCGA.GALGIEIMJPO(num);
			if (bJNMEKJOMEP != null && bJNMEKJOMEP.NPPAMLKFKNA != null)
			{
				BFFHKLOFMKK.MAKKONKEPNN mAKKONKEPNN = new BFFHKLOFMKK.MAKKONKEPNN();
				mAKKONKEPNN.MAHLCDNNBGM = bJNMEKJOMEP.MAHLCDNNBGM;
				mAKKONKEPNN.OGCCPIJNOAM = bJNMEKJOMEP.OGCCPIJNOAM;
				mAKKONKEPNN.HEEEOGDNPJA = bJNMEKJOMEP.NPPAMLKFKNA.IMMLAELBCLA;
				mAKKONKEPNN.APKDMNOIPMM = bJNMEKJOMEP.LGKKLODMJAM.BJHIGAPDGBP;
				mAKKONKEPNN.KJPJCLPDAMB = bJNMEKJOMEP.KJPJCLPDAMB;
				oKAPEKPKDFD.NJNHBOEMPFD.Add(mAKKONKEPNN);
			}
			else if (bJNMEKJOMEP == null && num == 1)
			{
				oKAPEKPKDFD.NJNHBOEMPFD.Add(null);
			}
		}
		oKAPEKPKDFD.OJCPHOACFJD = ePECFMKCCGA.OJCPHOACFJD;
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UICombatSupportSkillDetailDialog, oKAPEKPKDFD, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
	}

	private void PKLJDPEFCHG(DNJBEJGCEKM IHIJNGMLPPK)
	{
		JDOOBFHJFNF((long)IHIJNGMLPPK.NGKDJOAJPGD)?.OOBMAFNFHCM();
	}

	public DBNMGIIDJAE FHNENMLABLD(GEDOJPFMCMG LHNLBNABPBD)
	{
		if (DAFJIIFIOGP.ContainsKey(LHNLBNABPBD.GPNEDNDNELJ))
		{
			return DAFJIIFIOGP.get_Item(LHNLBNABPBD.GPNEDNDNELJ);
		}
		if (LCKNIAELLCM.Count > 0)
		{
			DBNMGIIDJAE dBNMGIIDJAE = LCKNIAELLCM.get_Item(LCKNIAELLCM.Count - 1);
			LCKNIAELLCM.RemoveAt(LCKNIAELLCM.Count - 1);
			dBNMGIIDJAE.LPGHBBNLIFA(LHNLBNABPBD);
			DAFJIIFIOGP.Add(LHNLBNABPBD.GPNEDNDNELJ, dBNMGIIDJAE);
			return dBNMGIIDJAE;
		}
		DBNMGIIDJAE dBNMGIIDJAE2 = new DBNMGIIDJAE(MEEDMDMIPFM.transform, this);
		dBNMGIIDJAE2.LPGHBBNLIFA(LHNLBNABPBD);
		DAFJIIFIOGP.Add(LHNLBNABPBD.GPNEDNDNELJ, dBNMGIIDJAE2);
		return dBNMGIIDJAE2;
	}

	public bool ENNCJILBNPG()
	{
		return DOIAAKIFOEE.HGIFCJABNKJ == JEDDCELOEPH.JEEDBIGHHOM.Performance;
	}

	public void MBFILNLKJPD(bool JMIBAFKJDJF)
	{
		if (MEEDMDMIPFM != null)
		{
			LAAABINKNOI(CNHHFKNKAJP.Common, JMIBAFKJDJF);
		}
	}

	private void JNEBCBGJJMD()
	{
		JIPEHOMAJNO = Singleton<JIHMNDGPNMF>.Instance.JFEKMOCMPDN("Combat/CombatWeaponSkillTips.prefab").transform;
		JIPEHOMAJNO.SetParent(EANLGNOHIBE, worldPositionStays: false);
		LuaBindingNew component = JIPEHOMAJNO.GetComponent<LuaBindingNew>();
		NICNFLEMAKF = component.GMBACJEEACH<ScrollListChild>("mPopupItem");
		Singleton<MAJJPHNKMKL>.Instance.LPGHBBNLIFA(NICNFLEMAKF);
		Singleton<MessageSystemEx>.Instance.AddListener(707u, HEMMFAPMOBH);
	}

	private void CGMAKBIJLIA()
	{
		HFFOFCMHGFD.HMDKHFPBMFC.onClick.RemoveListener(LPJPKJJPPFG);
		HFFOFCMHGFD.HBGHEAMCOEB.onClick.RemoveListener(OCMCCKMLFBE);
		HFFOFCMHGFD.AMDCMBNAOGF.onClick.RemoveListener(KFDKFLJHDPN);
		HFFOFCMHGFD.PHINPJBEJAI.onClick.RemoveListener(PBOECNAODCJ);
		HFFOFCMHGFD.IKKGOEIHJKL.onClick.RemoveListener(BBCJIPIKEMI);
		HFFOFCMHGFD.GOJOODFMCHB.onClick.RemoveListener(LIBFDOEIPNE);
		HFFOFCMHGFD.ODHPJNMEBPG.onClick.RemoveListener(FCLBEGOAOPM);
	}

	private void HOFPMLHMPFD(DNJBEJGCEKM IHIJNGMLPPK)
	{
		BOFOJONHPFP();
		PCLPIMFMBHA(JMIBAFKJDJF: false, GJNONNLBMBE: false);
	}

	private void JGMPIKDJJGE(DNJBEJGCEKM IHIJNGMLPPK)
	{
	}

	public TurnBackVolumeController HOFEAKGBHND()
	{
		if (NPEPNEJPKHL == null)
		{
			NPEPNEJPKHL = new GameObject("TbVolumeController");
		}
		return NPEPNEJPKHL.GGIKAPJFCNL<TurnBackVolumeController>();
	}

	private void BFBGKJPNMAH(uint KKGHFGOJGPJ, EKDDLKBHOIF CBJNHMPKKCN, bool KCICHNHNIBB = false)
	{
		if (Singleton<OGNDAJIEOHA>.Instance.PACOKBOOLNI.TryGetValue(KKGHFGOJGPJ, out var value))
		{
			value.KEKMKMCDPED = false;
		}
		HFFOFCMHGFD.GHNMBCHPHKF.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (!NFBKLAOCNLK.TryGetValue(KKGHFGOJGPJ, out var value2))
		{
			value2 = new DLDIBPAPIAL(HFFOFCMHGFD.NIJPKFNMNBE.GHHMGPGKEBD(HFFOFCMHGFD.NIJPKFNMNBE.transform), KKGHFGOJGPJ);
			NFBKLAOCNLK.set_Item(KKGHFGOJGPJ, value2);
		}
		value2.IILEGGMNIKK(CBJNHMPKKCN);
		EKIPEBGPIBC(value2, KKGHFGOJGPJ, KCICHNHNIBB, Singleton<OGNDAJIEOHA>.Instance.OEOKGIFEJKG);
		OKHEMDNKANJ();
	}

	public void GLAEKNKDGGH()
	{
		BJMOJDKGAEI?.ABDJHMBFMBN(!(FFFGAJGEOLP.LNIBOOHEIAD is IINJNLJECNL) && !(FFFGAJGEOLP.LNIBOOHEIAD is DICHJMGCDNK) && !(FFFGAJGEOLP.LNIBOOHEIAD is PKMJLECFNPM));
	}

	private void OHGJDCDGDHF(DNJBEJGCEKM IHIJNGMLPPK)
	{
		IBNLMOFHBJO(IHIJNGMLPPK);
		if (!KBPPFCMFOGE)
		{
			return;
		}
		long bJHIGAPDGBP = (long)IHIJNGMLPPK.PGLIFEADPLM;
		GEDOJPFMCMG gEDOJPFMCMG = ADHIPGMPEAO.DKOAFMOOAJI.FCEHIPINJJN(bJHIGAPDGBP);
		if (gEDOJPFMCMG != null && gEDOJPFMCMG.AEMIODFJKKJ is BOJFGPGNBNC bOJFGPGNBNC && !(gEDOJPFMCMG is HDNNIADDKFP) && !(gEDOJPFMCMG is AKFJNFHECHA) && !bOJFGPGNBNC.GENHMNKEKID)
		{
			if (IHIJNGMLPPK.NGKDJOAJPGD is OJPEHCOGHBB oJPEHCOGHBB)
			{
				DBNMGIIDJAE dBNMGIIDJAE = FHNENMLABLD(gEDOJPFMCMG);
				dBNMGIIDJAE.Update();
				dBNMGIIDJAE.FMDAABACNOI(oJPEHCOGHBB.KEDCGPLFMIG, oJPEHCOGHBB.CFGLDPOIBNG ? "crit" : "hit", oJPEHCOGHBB.JKJFFNKCNIF);
			}
			else if (IHIJNGMLPPK.NGKDJOAJPGD is NELHEHHKMCH nELHEHHKMCH)
			{
				DBNMGIIDJAE dBNMGIIDJAE2 = FHNENMLABLD(gEDOJPFMCMG);
				dBNMGIIDJAE2.Update();
				dBNMGIIDJAE2.FMDAABACNOI(nELHEHHKMCH.KEDCGPLFMIG, nELHEHHKMCH.DFOHHLDOJHC ? "crit" : "hit", nELHEHHKMCH.JKJFFNKCNIF);
			}
			else if (IHIJNGMLPPK.NGKDJOAJPGD is NAOADOAELOM nAOADOAELOM)
			{
				DBNMGIIDJAE dBNMGIIDJAE3 = FHNENMLABLD(gEDOJPFMCMG);
				dBNMGIIDJAE3.Update();
				dBNMGIIDJAE3.FMDAABACNOI(nAOADOAELOM.DHAMIEEEICI, "#00ff00", 0);
			}
		}
	}

	public void KONGFPIMAMD(DNJBEJGCEKM IHIJNGMLPPK)
	{
		uint kKGHFGOJGPJ = (uint)IHIJNGMLPPK.PGLIFEADPLM;
		BACCHCMECOO bACCHCMECOO = (BACCHCMECOO)IHIJNGMLPPK.NGKDJOAJPGD;
		BFBGKJPNMAH(kKGHFGOJGPJ, bACCHCMECOO);
		foreach (int item in bACCHCMECOO.PIGFGAIDFML)
		{
			JPIBEPHOMCD jPIBEPHOMCD = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI;
			foreach (long item2 in Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI.NHDJJBNMKBM(item))
			{
				GEDOJPFMCMG iOJPEFJHEJM = jPIBEPHOMCD.FCEHIPINJJN(item2);
				BCKJMBJKJLE(iOJPEFJHEJM, bACCHCMECOO.MOMEFAKPFBL, bACCHCMECOO.JGHOMMNALCB);
			}
		}
	}

	private void PCPIFGAGDPM(DNJBEJGCEKM DKMPBDOFJNA)
	{
		bool flag = Singleton<OGNDAJIEOHA>.Instance.JJBEPKGGLCI == JEDDCELOEPH.JEEDBIGHHOM.Auto && Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.OPGJCNLGGEB.OOMBBOOCGKH == BBBBFBEABIE.TPS;
		LAAABINKNOI(CNHHFKNKAJP.AutoTpsCamera, !flag || Singleton<OGNDAJIEOHA>.Instance.OPMAEOECDFP != null);
	}

	public IMACBEIAMOK(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
	}

	private void MFNKBLNDOGG()
	{
		HFFOFCMHGFD.JNPDPDAAMDM.gameObject.SetActive(value: true);
	}

	protected void NMANKLBLECP()
	{
		MEEDMDMIPFM = KMJIHGABOMM.Find("NameplateRoot").gameObject;
		CIJODFPPDIP = new GameObject("NameplateRoot");
		CIJODFPPDIP.transform.SetParent(MEEDMDMIPFM.transform, worldPositionStays: false);
		CIJODFPPDIP.AddComponent<RectTransform>();
		JFENADMJAHN = KMJIHGABOMM.gameObject.AddComponent<NamePlateUpdateHelper>();
		JFENADMJAHN.lateUpdate = KBIEPEIGKDF;
		EMFFPAFKCJI.transform.SetSiblingIndex(0);
		KPEKBFMKLKN = new BEGKIMCPPPN(MEEDMDMIPFM.transform);
		PDMBAFGAANK = LKPKEOCIFAI.NFHGNKKDPII.HGAHFLMPLNO;
		MLCFEMPGIOC = LKPKEOCIFAI.NFHGNKKDPII.ABKAKKAONOF;
		HJOMJBKODMC();
		MBFILNLKJPD(JMIBAFKJDJF: true);
		OJEMPNBFPND = true;
		MEEDMDMIPFM.SetActive(value: true);
	}

	private void GANOFDDAMMG()
	{
		if (Singleton<OGNDAJIEOHA>.Instance.CKLEBMNFDDA)
		{
			if (HFFOFCMHGFD.OLCLOGAPDIC != null)
			{
				HFFOFCMHGFD.OLCLOGAPDIC.gameObject.SetActive(value: true);
			}
			HFFOFCMHGFD.PGMKNPMEBOH();
		}
	}

	private void IBNLMOFHBJO(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (OCJBFOGOFEG != null)
		{
			if (IHIJNGMLPPK.NGKDJOAJPGD is OJPEHCOGHBB oJPEHCOGHBB)
			{
				OCJBFOGOFEG.MKCJGHPLIDN(oJPEHCOGHBB.KEDCGPLFMIG);
			}
			else if (IHIJNGMLPPK.NGKDJOAJPGD is NELHEHHKMCH nELHEHHKMCH)
			{
				OCJBFOGOFEG.MKCJGHPLIDN(nELHEHHKMCH.KEDCGPLFMIG);
			}
		}
	}

	private void EOHKHFEJGHJ(string LOFOELMBDBM, UnityEngine.Object BPNAMLNEDMJ, object DMLAAAJAFLL)
	{
		GEDOJPFMCMG iOJPEFJHEJM = DMLAAAJAFLL as GEDOJPFMCMG;
		GameObject lLJMDMEOLKJ = (GameObject)BPNAMLNEDMJ;
		HDDPBEJFANP(lLJMDMEOLKJ, iOJPEFJHEJM);
	}

	public bool EMHPMHLGFMJ(Vector3 AIKBEILBMJH)
	{
		if (IDIFDAKBCOE == null)
		{
			return false;
		}
		Vector3 vector = IDIFDAKBCOE.WorldToScreenPoint(AIKBEILBMJH);
		if (vector.z < 0f)
		{
			return false;
		}
		if (vector.x > 0f && vector.x < (float)Screen.width && vector.y > 0f)
		{
			return vector.y < (float)Screen.height;
		}
		return false;
	}

	public void HKHCDFLKKFH()
	{
		EOKJKIBGLGN = ADHIPGMPEAO.PLIAKPIMEOB.FABGJIGAPIE;
	}

	private void KLAGCPCCHIJ(GEDOJPFMCMG IOJPEFJHEJM)
	{
		BIBNBAELADF(IOJPEFJHEJM.GPNEDNDNELJ)?.HLLMIOFIBHF(JLDANEKNAAH: false, 0u, 0u);
	}

	public void HHJGLBKFNDG(bool DOPNDNCHIAB)
	{
		if (HFFOFCMHGFD != null)
		{
			HFFOFCMHGFD.IKKGOEIHJKL.interactable = DOPNDNCHIAB;
		}
	}

	public LLHJJHENFNM JDOOBFHJFNF(long IHCHOJFOAAJ)
	{
		foreach (LLHJJHENFNM item in FCDKJGMHMHI)
		{
			if (item.CBIJMMCFJHF.GPNEDNDNELJ == IHCHOJFOAAJ)
			{
				return item;
			}
		}
		return null;
	}

	public void GOIMGBLHBPK(DNJBEJGCEKM IHIJNGMLPPK)
	{
		MBFILNLKJPD(JMIBAFKJDJF: true);
	}

	private void HANOLEKNMAJ()
	{
		if (HFFOFCMHGFD == null)
		{
			return;
		}
		if (EOKJKIBGLGN != 0 && (float)EOKJKIBGLGN - (Time.realtimeSinceStartup - FBOCLCADGAE) <= 0f)
		{
			EOKJKIBGLGN = 0u;
			EDJAKPLCBOF eDJAKPLCBOF = EDJAKPLCBOF.StageFailed;
			if (ADHIPGMPEAO.PLIAKPIMEOB.NLCEOGLCJCH == 24)
			{
				CEGMFEDDFFH cEGMFEDDFFH = Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB as CEGMFEDDFFH;
				eDJAKPLCBOF = ((Singleton<KILGDGPEMBF>.Instance.OAHFAAMNMIG()?.IJOCGGBAGBA(cEGMFEDDFFH.OFCHBADIANN, cEGMFEDDFFH.AKNBEFCHJDP, ADHIPGMPEAO.PLIAKPIMEOB.IHCHOJFOAAJ) == true) ? EDJAKPLCBOF.StageWin : EDJAKPLCBOF.StageFailed);
			}
			Singleton<MessageSystemEx>.Instance.SendMessage(51u, JPKGADFIJAC.TimeOver, eDJAKPLCBOF);
		}
		GHJINGEHKHC.HANOLEKNMAJ();
		if (LBGFCKOCDCK != 0)
		{
			float num = (float)LBGFCKOCDCK - (Time.realtimeSinceStartup - NDHGGFBLACF);
			if (num <= 0f)
			{
				LBGFCKOCDCK = 0u;
				HFFOFCMHGFD.NOCIMAAELOG.gameObject.SetActive(value: false);
				if (ADHIPGMPEAO.CKLEBMNFDDA && DMAIBPDOCDD.CNEGNMJOJDI.INJGIONHOLP)
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(5001205u, this);
				}
				else
				{
					IFGBAHJKCAK(null);
				}
			}
			else
			{
				HFFOFCMHGFD.OKBMEJFDEEE.text = NJLJGIPKOMP.APGLGPIHFEF(num);
				HFFOFCMHGFD.KPNNHKLINGJ.FillAmount = 1f * num / (float)PPGDNLCMLCH;
			}
		}
		if (ADHIPGMPEAO.CKLEBMNFDDA)
		{
			HFFOFCMHGFD.HGJBKHDMCMN.text = DMAIBPDOCDD.CNEGNMJOJDI.MCFBHKJLPJF();
		}
	}

	private void KKGMCGLDLMC(DNJBEJGCEKM IHIJNGMLPPK, bool ECACABAAFDJ)
	{
		if (!(IHIJNGMLPPK.NGKDJOAJPGD is BFDIGEGDEPK { KAJEKLBMAFB: var kAJEKLBMAFB, EANDJGBMCFJ: var eANDJGBMCFJ } bFDIGEGDEPK))
		{
			return;
		}
		kAJEKLBMAFB.Add(bFDIGEGDEPK.CHOJAILHNIJ);
		if (ECACABAAFDJ && LNAJAOBGBAF())
		{
			GDDIBPKILCI(DIFGLDKONEM: false);
		}
		if (ECACABAAFDJ)
		{
			LFLHCADBNNH(kAJEKLBMAFB);
		}
		if (DOIAAKIFOEE.AAMBFOCKJKN)
		{
			foreach (HCMEGELGGDA item in kAJEKLBMAFB)
			{
				OAJPPGLHNIG(item.GPNEDNDNELJ)?.FPNPPHIPMGF(ECACABAAFDJ, GJNONNLBMBE: true);
			}
			return;
		}
		for (int i = 0; i < kAJEKLBMAFB.Count; i++)
		{
			long num = kAJEKLBMAFB.get_Item(i).GPNEDNDNELJ;
			OIIAKCLLEDI oIIAKCLLEDI = BIBNBAELADF(kAJEKLBMAFB.get_Item(i).GPNEDNDNELJ);
			if (oIIAKCLLEDI == null)
			{
				continue;
			}
			oIIAKCLLEDI.FPNPPHIPMGF(ECACABAAFDJ, GJNONNLBMBE: true);
			GFMFHKJNNOI(ECACABAAFDJ, num);
			LLHJJHENFNM lLHJJHENFNM = JDOOBFHJFNF(kAJEKLBMAFB.get_Item(i).GPNEDNDNELJ);
			if (lLHJJHENFNM != null)
			{
				lLHJJHENFNM.FPNPPHIPMGF(ECACABAAFDJ);
				if ((eANDJGBMCFJ.ContainsKey(num) && CNCNIMPHOAM.KJOFBCGFNFD(kAJEKLBMAFB.get_Item(i), eANDJGBMCFJ.get_Item(num)) && !IFJABGMAMOB(bFDIGEGDEPK.GOBHIJHHLDD, num)) & ECACABAAFDJ)
				{
					oIIAKCLLEDI.OMKDBIGDLGN.NGKJEMABOHC(OAEDLIIFILP: true, 0uL);
				}
				else
				{
					oIIAKCLLEDI.OMKDBIGDLGN.ONCLBMBDIPP();
				}
			}
		}
	}

	private void LLMIKDEILHD(bool KCICHNHNIBB)
	{
		IFEIACFMPBF();
		foreach (KeyValuePair<uint, HJOAHIHDJEL> item in Singleton<OGNDAJIEOHA>.Instance.PACOKBOOLNI)
		{
			uint key = item.Key;
			foreach (BACCHCMECOO item2 in item.Value.CADJFFJNGBG)
			{
				BFBGKJPNMAH(key, item2, KCICHNHNIBB);
			}
			foreach (JNAHGINFAAC item3 in item.Value.EAHBDDKAPNC)
			{
				BFBGKJPNMAH(key, item3, KCICHNHNIBB);
			}
		}
		DMDONOCEFDN();
	}

	private void OMOHLHHKHIM()
	{
		foreach (JJMENIANCBO item in CABDKIHGEDP.GNJFNOOHDEH)
		{
			if (item.JNFINIOCLBP && DebugCenter.Instance.FMHDOCKNKHF(EBCNKEFEGNE.HoldBattleGMSetting))
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(230007u, item.CMIJCFHPPEM, item.JHFANBOIACB);
				PDOCNHDPILG.DLPJCGHFIBL("[GMSKILL] :" + (item.JNFINIOCLBP ? "开启：" : " 关闭：") + item.BFMLOLHOLPC);
			}
		}
	}

	private void JFDLFGCICBN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		AACCKCIFADA(DKMPBDOFJNA);
		HHJGLBKFNDG(ADHIPGMPEAO.GBMIEDHBDOM == ADHIPGMPEAO.PLPMIMIMGCB);
	}

	private void ACNEFMLGFPM(GEDOJPFMCMG IOJPEFJHEJM)
	{
		HDDPBEJFANP(IOJPEFJHEJM);
	}

	private void PBOECNAODCJ()
	{
		if (!Singleton<OGNDAJIEOHA>.Instance.EBEAAFMGODF && !Singleton<KMGAMKPNMOB>.Instance.JCFIAPDFKLH)
		{
			FBNCONGEAON.KMBGOFAPDND kMBGOFAPDND = ((!ADHIPGMPEAO.CKLEBMNFDDA) ? FBNCONGEAON.KMBGOFAPDND.NormalBattle : FBNCONGEAON.KMBGOFAPDND.DarkBattle);
			if (ADHIPGMPEAO.PLIAKPIMEOB.MCDPOOHIEMG())
			{
				kMBGOFAPDND = FBNCONGEAON.KMBGOFAPDND.Pvp;
			}
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.BattleSettingPanel, new object[2] { kMBGOFAPDND, true }, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
			ADHIPGMPEAO.IMGJCKONECM.NKGFNBPBCGI<HGNAHHMJPDP>().CGCCHFPOPNE?.EEMGOMMFNIA();
		}
	}

	private void KJKAPLFHIHN(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 85;
		/*Error near IL_0004: Unknown opcode: 0xF6*/;
	}

	private void ALIBHNFLIPG(GEDOJPFMCMG IOJPEFJHEJM)
	{
		HBIOKDADDNG(IOJPEFJHEJM);
	}

	private void OCPFEPFDODC(DNJBEJGCEKM IHIJNGMLPPK)
	{
		LHMGGEPGGCI CS_0024_003C_003E8__locals6 = new LHMGGEPGGCI();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.msg = IHIJNGMLPPK;
		if ((LMBKHAFDNGP = (StageSide)CS_0024_003C_003E8__locals6.msg.PGLIFEADPLM) == StageSide.Player1 && ADHIPGMPEAO.FLELAEACHCH == 1)
		{
			EKDOMDOGMCC(CS_0024_003C_003E8__locals6.msg);
			return;
		}
		FCNGKMBFKJA = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object o) =>
		{
			CS_0024_003C_003E8__locals6._003C_003E4__this.EKDOMDOGMCC(CS_0024_003C_003E8__locals6.msg);
		});
	}

	protected void ANAHJAPMGGI()
	{
		JFENADMJAHN.lateUpdate = null;
		ALFCODKNEDA();
		for (int i = 0; i < KPMMEGKPEHG.Count; i++)
		{
			KPMMEGKPEHG.get_Item(i).DACBMJGCAPK();
		}
		KPMMEGKPEHG.Clear();
		for (int j = 0; j < OGLDOFHBDIP.Count; j++)
		{
			OGLDOFHBDIP.get_Item(j).DACBMJGCAPK();
		}
		OGLDOFHBDIP.Clear();
		for (int k = 0; k < HAIIAODJIOH.Count; k++)
		{
			HAIIAODJIOH.get_Item(k).DACBMJGCAPK();
		}
		HAIIAODJIOH.Clear();
		for (int l = 0; l < FCDKJGMHMHI.Count; l++)
		{
			FCDKJGMHMHI.get_Item(l).DACBMJGCAPK();
		}
		FCDKJGMHMHI.Clear();
		for (int m = 0; m < FLJNIGPHIOF.Count; m++)
		{
			FLJNIGPHIOF.get_Item(m).DACBMJGCAPK();
		}
		FLJNIGPHIOF.Clear();
		KPEKBFMKLKN.GCOIBHGFMOC();
		KGBDEKKAHGL.Clear();
		CJFEHIPPHPB.Clear();
		EAAGINGIGGN.Clear();
		LLOMLOMJKMO.Clear();
		POAOOHBJOMG.Clear();
		LLKFFALDOOO.Clear();
		ALIKOHDBNDA.Clear();
		Singleton<KCBOGPGGCPA>.Instance?.GCOIBHGFMOC();
	}

	private void MHALALHBJOI(DNJBEJGCEKM IHIJNGMLPPK)
	{
		bool eCACABAAFDJ = (bool)IHIJNGMLPPK.NGKDJOAJPGD;
		bool kOIOGLNOFPH = (bool)IHIJNGMLPPK.PGLIFEADPLM;
		PJPAMCPPEJA(ABMFGNDBCDL.NamePlate, eCACABAAFDJ, kOIOGLNOFPH);
	}

	private void BHIPNBBBFFB()
	{
		if (DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.DzOxygenActive))
		{
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(45, null, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		}
	}

	private void BEMBFCOHLME(DNJBEJGCEKM IHIJNGMLPPK)
	{
		Singleton<INILNBIPACN>.Instance.BEMBFCOHLME();
	}

	private void CDBPEEPNOJJ(GameObject BPNAMLNEDMJ, bool ECACABAAFDJ)
	{
		HNPDKPBBNJF.EJIOKCJNFOL(BPNAMLNEDMJ, ECACABAAFDJ);
	}

	private void DMMCGNKDODL(DNJBEJGCEKM IHIJNGMLPPK)
	{
		MBFILNLKJPD(JMIBAFKJDJF: true);
		HKHCDFLKKFH();
		JHKBBAOEMDB(DOPNDNCHIAB: true);
		BDJLFLLBDIK(IHIJNGMLPPK);
	}

	private void FBOKMLCNMBJ(GEDOJPFMCMG IOJPEFJHEJM)
	{
		if (!(IOJPEFJHEJM is BALGKLDJEIK { LADOMFNPHAO: false } bALGKLDJEIK) || !bALGKLDJEIK.GJOEDMDBMHL())
		{
			return;
		}
		bool flag = false;
		if (ALIKOHDBNDA.Count > 0)
		{
			flag = !ALIKOHDBNDA.TryGetValue(IOJPEFJHEJM.GPNEDNDNELJ, out var value);
			if (!flag)
			{
				FBOKMLCNMBJ(value, IOJPEFJHEJM);
				value.SetActive(!IOJPEFJHEJM.LADOMFNPHAO);
				ALIKOHDBNDA.Remove(IOJPEFJHEJM.GPNEDNDNELJ);
			}
		}
		else
		{
			flag = true;
		}
		if (flag)
		{
			if (Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB.JNPLIJFMHMB == JNPLIJFMHMB.Reconnecting)
			{
				Singleton<JIHMNDGPNMF>.Instance.FAFMDKNLKKH("Combat/CombatTimeCountDownItem.prefab", ANCNJDGLCGD, IOJPEFJHEJM);
			}
			else
			{
				Singleton<JIHMNDGPNMF>.Instance.ICIKGCOPEJC("Combat/CombatTimeCountDownItem.prefab", ANCNJDGLCGD, IOJPEFJHEJM);
			}
		}
	}

	private void CGLODLGDEPG(DNJBEJGCEKM IHIJNGMLPPK)
	{
		int num = (int)IHIJNGMLPPK.PGLIFEADPLM;
		GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(num);
		if (gEDOJPFMCMG != null)
		{
			GOKIADHJDNL.Clear();
			GOKIADHJDNL.set_Item(KGCNKMIJKON.eRoleHp, (object)gEDOJPFMCMG.FNLEFMLEHNK);
			GOKIADHJDNL.set_Item(KGCNKMIJKON.eRoleMaxHp, (object)gEDOJPFMCMG.BOLNHJPCGLC);
			int num2 = (int)IHIJNGMLPPK.NGKDJOAJPGD;
			GOKIADHJDNL.set_Item(KGCNKMIJKON.eIsElementRestr, (object)num2);
			gEDOJPFMCMG.AMKNLFKIFDO(PEJCAMCAJGM.BreakWillValue, GOKIADHJDNL);
		}
	}

	private void HLDHBODCHFK(DNJBEJGCEKM IHIJNGMLPPK)
	{
		bool eCACABAAFDJ = (bool)IHIJNGMLPPK.PGLIFEADPLM;
		PJPAMCPPEJA(ABMFGNDBCDL.UnitInfo, eCACABAAFDJ);
	}

	private void JLJOBDPCFCE(DNJBEJGCEKM IHIJNGMLPPK)
	{
		LDDOIIMINKN();
	}

	private void GCJMMKHLHPN(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (!(bool)IHIJNGMLPPK.PGLIFEADPLM)
		{
			KOLLBCBJPCF?.NIGLKEKJMIO();
		}
	}

	private void CLEFKKDNNPJ(bool OLICAOEPFLD = false, bool JLKFDPOHOPG = false)
	{
		StageSide eCPLMNIMDGH = (CABDKIHGEDP.NKFPKIKGMLE ? ADHIPGMPEAO.GBMIEDHBDOM : ADHIPGMPEAO.PLPMIMIMGCB);
		if ((OLICAOEPFLD && JLKFDPOHOPG == ADHIPGMPEAO.DPCHHDNPKLJ(eCPLMNIMDGH)) || (!OLICAOEPFLD && !Singleton<MEGKMIJCAOP>.Instance.FFEOLGCCCBI(PIMBOIHDNAI.BattleListAuto, ADHIPGMPEAO.PLIAKPIMEOB, GIFLJFLLLJF: true)))
		{
			return;
		}
		if (!ADHIPGMPEAO.GIPAOGEONLP && !OLICAOEPFLD && ADHIPGMPEAO.GBMIEDHBDOM == ADHIPGMPEAO.PLPMIMIMGCB)
		{
			DDHFAJDAEPK(HFFOFCMHGFD.HMDKHFPBMFC, JNFINIOCLBP: false);
			return;
		}
		bool flag = !ADHIPGMPEAO.DPCHHDNPKLJ(eCPLMNIMDGH);
		if (OLICAOEPFLD)
		{
			flag = JLKFDPOHOPG;
		}
		ADHIPGMPEAO.JEPIDOGOOKG(eCPLMNIMDGH, flag);
		if (!ADHIPGMPEAO.DPCHHDNPKLJ(eCPLMNIMDGH) && ADHIPGMPEAO.GBMIEDHBDOM == ADHIPGMPEAO.PLPMIMIMGCB)
		{
			ADHIPGMPEAO.GIPAOGEONLP = false;
		}
		if (ADHIPGMPEAO.GBMIEDHBDOM == ADHIPGMPEAO.PLPMIMIMGCB)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(5001213u, this);
		}
		HFFOFCMHGFD.MLOPPDCKPAG(ADHIPGMPEAO.GBMIEDHBDOM);
		DDHFAJDAEPK(HFFOFCMHGFD.HMDKHFPBMFC, flag);
		HHJGLBKFNDG(!flag && ADHIPGMPEAO.GBMIEDHBDOM == ADHIPGMPEAO.PLPMIMIMGCB);
		BJMOJDKGAEI?.ABDJHMBFMBN(!flag);
		HFFOFCMHGFD.IJIFFCCKLJN();
	}

	private void MFLCHINJGFK(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (ADHIPGMPEAO != null)
		{
			ADHIPGMPEAO.NHFPDMLHCEM = true;
		}
	}

	private void CHGNGLMAKGJ(DNJBEJGCEKM IHIJNGMLPPK)
	{
		Singleton<INILNBIPACN>.Instance.IEPBLNBOHAC(KGLHBNLBMMA: true);
	}

	private void BDJLFLLBDIK()
	{
		HFFOFCMHGFD.LMJOHDDOEKH();
		HFFOFCMHGFD.BDJLFLLBDIK(ADHIPGMPEAO.PLIAKPIMEOB.IHCHOJFOAAJ);
	}

	private bool LNAJAOBGBAF()
	{
		return OJEMPNBFPND;
	}

	public void FILMOOKAFFC(long DOHLDFIHFGL, long NOCGCHIAALO = 0L)
	{
		if (DOIAAKIFOEE.AAMBFOCKJKN)
		{
			foreach (AAKDJMHNGKL item in HAIIAODJIOH)
			{
				long num = item.CBIJMMCFJHF.GPNEDNDNELJ;
				if (num != DOHLDFIHFGL || (NOCGCHIAALO != 0L && num != NOCGCHIAALO))
				{
					item.JADHGNPGCKM();
				}
			}
			OAJPPGLHNIG(DOHLDFIHFGL)?.APGKNBGBLAP();
			if (NOCGCHIAALO != 0L)
			{
				OAJPPGLHNIG(NOCGCHIAALO)?.APGKNBGBLAP();
			}
			return;
		}
		foreach (OIIAKCLLEDI item2 in KPMMEGKPEHG)
		{
			long num2 = item2.CBIJMMCFJHF.GPNEDNDNELJ;
			if (num2 != DOHLDFIHFGL || (NOCGCHIAALO != 0L && num2 != NOCGCHIAALO))
			{
				item2.JADHGNPGCKM();
			}
		}
		BIBNBAELADF(DOHLDFIHFGL)?.APGKNBGBLAP();
		if (NOCGCHIAALO != 0L)
		{
			BIBNBAELADF(NOCGCHIAALO)?.APGKNBGBLAP();
		}
	}

	private void OGLBPLJCNMF()
	{
		foreach (OIIAKCLLEDI item in KPMMEGKPEHG)
		{
			item.OMKDBIGDLGN.BABHCHOKBGI();
			if (!KGBDEKKAHGL.ContainsKey(item.MEPGNAHLAMK.GPNEDNDNELJ))
			{
				if (!item.OMKDBIGDLGN.gameObject.activeSelf)
				{
					item.OMKDBIGDLGN.gameObject.SetActive(value: false);
				}
				KGBDEKKAHGL.Add(item.MEPGNAHLAMK.GPNEDNDNELJ, item.OMKDBIGDLGN.gameObject);
			}
			item.Clear();
		}
		KPMMEGKPEHG.Clear();
		foreach (FKHKNGLGJCA item2 in OGLDOFHBDIP)
		{
			if (!CJFEHIPPHPB.ContainsKey(item2.MEPGNAHLAMK.GPNEDNDNELJ))
			{
				if (!item2.IKADPDJLBIN.EEICGDNBCHC.gameObject.activeSelf)
				{
					item2.IKADPDJLBIN.EEICGDNBCHC.gameObject.SetActive(value: false);
				}
				CJFEHIPPHPB.Add(item2.MEPGNAHLAMK.GPNEDNDNELJ, item2.IKADPDJLBIN.EEICGDNBCHC.gameObject);
			}
			item2.Clear();
		}
		OGLDOFHBDIP.Clear();
		foreach (AAKDJMHNGKL item3 in HAIIAODJIOH)
		{
			if (!EAAGINGIGGN.ContainsKey(item3.MEPGNAHLAMK.GPNEDNDNELJ))
			{
				if (!item3.OMKDBIGDLGN.gameObject.activeSelf)
				{
					item3.OMKDBIGDLGN.gameObject.SetActive(value: false);
				}
				EAAGINGIGGN.Add(item3.MEPGNAHLAMK.GPNEDNDNELJ, item3.OMKDBIGDLGN.gameObject);
			}
			item3.NIJCKENBIHJ();
		}
		HAIIAODJIOH.Clear();
		foreach (LLHJJHENFNM item4 in FCDKJGMHMHI)
		{
			if (!LLOMLOMJKMO.ContainsKey(item4.MEPGNAHLAMK.GPNEDNDNELJ))
			{
				if (!item4.OMKDBIGDLGN.gameObject.activeSelf)
				{
					item4.OMKDBIGDLGN.gameObject.SetActive(value: false);
				}
				LLOMLOMJKMO.Add(item4.MEPGNAHLAMK.GPNEDNDNELJ, item4.OMKDBIGDLGN.gameObject);
			}
			item4.Clear();
		}
		FCDKJGMHMHI.Clear();
		foreach (IELHDHPMPMJ item5 in FLJNIGPHIOF)
		{
			if (!ALIKOHDBNDA.ContainsKey(item5.MEPGNAHLAMK.GPNEDNDNELJ))
			{
				if (!item5.AHAGAHFJIEI.gameObject.activeSelf)
				{
					item5.AHAGAHFJIEI.gameObject.SetActive(value: false);
				}
				ALIKOHDBNDA.Add(item5.MEPGNAHLAMK.GPNEDNDNELJ, item5.AHAGAHFJIEI.gameObject);
			}
			item5.Clear();
		}
		FLJNIGPHIOF.Clear();
		foreach (KeyValuePair<long, GPHJDJMCNGL> item6 in OOBNEGDJNDC)
		{
			if (!POAOOHBJOMG.ContainsKey(item6.Key))
			{
				if (!item6.Value.MEEDMDMIPFM.activeSelf)
				{
					item6.Value.MEEDMDMIPFM.SetActive(value: false);
				}
				POAOOHBJOMG.Add(item6.Key, item6.Value.MEEDMDMIPFM);
			}
		}
		OOBNEGDJNDC.Clear();
	}

	public void CDJFDAJKAJG()
	{
		GNOIKLMHKHD?.PJGGLHKACIN();
	}

	private void NJCJMHBCBNM(DNJBEJGCEKM IHIJNGMLPPK)
	{
		switch ((CBFJLDCOAAM)IHIJNGMLPPK.PGLIFEADPLM)
		{
		case CBFJLDCOAAM.AllClose:
			HFFOFCMHGFD.OMLEMBFFKGF.alpha = 0f;
			break;
		case CBFJLDCOAAM.AllOpen:
			HFFOFCMHGFD.OMLEMBFFKGF.alpha = 1f;
			break;
		}
	}

	private void INFEMKDJDKC(DNJBEJGCEKM DKMPBDOFJNA)
	{
		HFFOFCMHGFD.INFEMKDJDKC();
	}

	private void NGGLNMHAFMG()
	{
		if (!Singleton<OGNDAJIEOHA>.Instance.KCHPONNKJLN && !Singleton<OGNDAJIEOHA>.Instance.JLJGFBOEFOD && Singleton<MEGKMIJCAOP>.Instance.FFEOLGCCCBI(PIMBOIHDNAI.BattleListWithdraw, ADHIPGMPEAO.PLIAKPIMEOB, GIFLJFLLLJF: true))
		{
			if (Singleton<OGNDAJIEOHA>.Instance.NBKMBLKFDFK == 0)
			{
				PDOCNHDPILG.CBBIHBMBHCF(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(72009L).EIMFKKINHMG));
			}
			else
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(5001226u, null);
			}
		}
	}

	public void KENCNNBIKJC()
	{
		BMAEKCBKMOC = false;
		if (CAHLNFJLNKL != null && HLHGGHHHNIH != null)
		{
			HGHOJLDDEGJ();
		}
	}

	public void BNDCHBCLCDI(BHJKFCLIGPC DMLAAAJAFLL, HBLOAPNMMHD IEELGIJIDAL, HOOKCBGHHLC LKALAAJENMF)
	{
		_ = ADHIPGMPEAO.JONCJHGAKLE;
		if (DMLAAAJAFLL == null || DOIAAKIFOEE.AAMBFOCKJKN)
		{
			return;
		}
		foreach (OIIAKCLLEDI item in KPMMEGKPEHG)
		{
			if (item.MEPGNAHLAMK.GPNEDNDNELJ == IEELGIJIDAL.GPNEDNDNELJ)
			{
				item.MBPPDHOMFMC(DMLAAAJAFLL);
			}
		}
	}

	private void IFGBAHJKCAK(object BLBAOLKJKLI)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(31u, ADHIPGMPEAO.GBMIEDHBDOM);
		Singleton<MessageSystemEx>.Instance.SendMessage(5001219u, this);
	}

	public void OGHGHHFNHPI()
	{
		LLKFFALDOOO.Clear();
		foreach (OIIAKCLLEDI item in KPMMEGKPEHG)
		{
			LLKFFALDOOO.Add(item.MEPGNAHLAMK.GPNEDNDNELJ, GNMHOFPMAOK.Normal);
		}
	}

	private bool JGLNDIIIIOJ()
	{
		if (Math.Abs((float)Screen.width - ICLJDIPHCCA.x) < 0.1f)
		{
			return Math.Abs((float)Screen.height - ICLJDIPHCCA.y) < 0.1f;
		}
		return false;
	}

	private void CEDOLNINIKM(BHJKFCLIGPC DMLAAAJAFLL, HKGPJAKNMDP PAICNDDONKG)
	{
		if (DOIAAKIFOEE.AAMBFOCKJKN)
		{
			foreach (AAKDJMHNGKL item in HAIIAODJIOH)
			{
				_ = item;
			}
		}
		else
		{
			foreach (OIIAKCLLEDI item2 in KPMMEGKPEHG)
			{
				item2.MBPPDHOMFMC(DMLAAAJAFLL);
			}
		}
		KPEKBFMKLKN.LKNOAPNJEGE(DMLAAAJAFLL);
		Dictionary<long, LGKCHFJHBCM> dictionary = global::CBJBMMNFNCJ<Dictionary<long, LGKCHFJHBCM>>.BPNNBLKPKGL();
		DMLAAAJAFLL.FMBIAADNHFC(dictionary);
		foreach (long key in dictionary.Keys)
		{
			GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(key);
			if (DMLAAAJAFLL.GDPFAFHJFJA(key, out var CBJNHMPKKCN) && CBJNHMPKKCN.HMKMDKJLIMG && gEDOJPFMCMG is MJDGGFCLNLM { OPBFJDLPIAP: not false } mJDGGFCLNLM)
			{
				mJDGGFCLNLM.LKICKMJOJCG(BCPDEKKLGDE.FAMJHILFHOJ.Alarm);
			}
		}
		global::CBJBMMNFNCJ<Dictionary<long, LGKCHFJHBCM>>.ReleaseGlobal(dictionary);
	}

	private void LPDBAHFIMDN()
	{
		LLMIKDEILHD(KCICHNHNIBB: true);
		OKHEMDNKANJ();
		JDCAIEIOACC();
	}

	public void MKJLPLIHIKD(float IMBDBDFDNLH)
	{
		if (DOIAAKIFOEE.AAMBFOCKJKN)
		{
			foreach (AAKDJMHNGKL item in HAIIAODJIOH)
			{
				item.DGGKOILCEBJ(IMBDBDFDNLH);
			}
			return;
		}
		foreach (OIIAKCLLEDI item2 in KPMMEGKPEHG)
		{
			item2.DGGKOILCEBJ(IMBDBDFDNLH);
		}
	}

	public bool AGNCPFPBNCP()
	{
		if (Singleton<OGNDAJIEOHA>.Instance.DPCHHDNPKLJ(StageSide.Player1))
		{
			return Singleton<OGNDAJIEOHA>.Instance.GBMIEDHBDOM == StageSide.Player1;
		}
		return false;
	}

	private void LPJPKJJPPFG()
	{
		if (FFFGAJGEOLP.LNIBOOHEIAD is BFECGACOIKI || FFFGAJGEOLP.LNIBOOHEIAD is GGBGFEBMBIA { BEMLBKEDNLD: not false } || ADHIPGMPEAO.EBEAAFMGODF)
		{
			return;
		}
		StageSide eCPLMNIMDGH = (CABDKIHGEDP.NKFPKIKGMLE ? ADHIPGMPEAO.GBMIEDHBDOM : ADHIPGMPEAO.PLPMIMIMGCB);
		if (ADHIPGMPEAO.IKLDBOIPDDN && Singleton<MEGKMIJCAOP>.Instance.FFEOLGCCCBI(PIMBOIHDNAI.BattleListAuto, ADHIPGMPEAO.PLIAKPIMEOB) && ADHIPGMPEAO.GBMIEDHBDOM == ADHIPGMPEAO.PLPMIMIMGCB && ADHIPGMPEAO.DPCHHDNPKLJ(eCPLMNIMDGH) && DOIAAKIFOEE.OAALJNIPHJH((IPJEBGDPLAL)ADHIPGMPEAO.PLIAKPIMEOB.NLCEOGLCJCH))
		{
			ADHIPGMPEAO.IKLDBOIPDDN = false;
			MessageBox.DIONNNOHNPO(HOMJKCMHFCE.OEFJKLGKDEC(222050), HOMJKCMHFCE.OEFJKLGKDEC(222053), (object BLBAOLKJKLI) =>
			{
				DOIAAKIFOEE.PNDJPOMEHFP((IPJEBGDPLAL)Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.NLCEOGLCJCH, NMBFAHLNFFF: false);
				CLEFKKDNNPJ();
			}, (object BLBAOLKJKLI) =>
			{
				CLEFKKDNNPJ();
			}, null, HOMJKCMHFCE.OEFJKLGKDEC(222051), HOMJKCMHFCE.OEFJKLGKDEC(222052), null, null, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
		}
		else
		{
			CLEFKKDNNPJ();
		}
	}

	private void BCBCNMILCKM(DNJBEJGCEKM DEBMNNHHPOB)
	{
		bool active = (bool)DEBMNNHHPOB.PGLIFEADPLM;
		EMFFPAFKCJI.SetActive(active);
	}

	private void OIPNEHHOEON(GameObject LLJMDMEOLKJ, HCMEGELGGDA IOJPEFJHEJM)
	{
		HUDNameplate componentInChildren = LLJMDMEOLKJ.GetComponentInChildren<HUDNameplate>(includeInactive: true);
		AAKDJMHNGKL aAKDJMHNGKL = new AAKDJMHNGKL();
		string nKMHIOIBMJN = ((IOJPEFJHEJM != null && Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB == IOJPEFJHEJM.HPMLIOLJFFH) ? MLCFEMPGIOC : PDMBAFGAANK);
		aAKDJMHNGKL.LPGHBBNLIFA(nKMHIOIBMJN, IOJPEFJHEJM, LLJMDMEOLKJ, componentInChildren);
		aAKDJMHNGKL.FPNPPHIPMGF(LNAJAOBGBAF());
		HAIIAODJIOH.Add(aAKDJMHNGKL);
	}

	private void GOJDHMEPNGE()
	{
		if (Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is PDGJKNFBLCF pDGJKNFBLCF)
		{
			HNOIJIAPLAD hNOIJIAPLAD = Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB;
			(uint, uint) tuple = Singleton<KILGDGPEMBF>.Instance.FGLFJDELHBA((int)hNOIJIAPLAD.BJHIGAPDGBP, pDGJKNFBLCF.KAHENOIHBPM);
			uint item = tuple.Item1;
			uint eGPFHEPOAOP = (uint)(IPEIGOHHCHK = (int)tuple.Item2);
			ACNCIFKAEED?.EPPDCKEBEEF(eGPFHEPOAOP, item);
			ACNCIFKAEED?.FPJIIJCFJFN();
		}
	}

	protected void PCHINCCPEPM()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(101126u, FMLAKMOAOBG);
		FMLAKMOAOBG(null);
		DIKFBIGDBGC?.AKLGILMAPPG();
	}

	public void EJBPJGBPKNC()
	{
		Singleton<INKLJKHHPFJ>.Instance.DNPHAIBEIIB();
		Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM?.HCLHDBKIEJN?.MPNABFCDPAE();
		Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM?.HCLHDBKIEJN?.NIBEIKBFEJA();
		GHJINGEHKHC?.COOMBOOCBBN();
		KHFOCAKGCHF?.HFNCDIGHPIA();
		if (DOIAAKIFOEE.AAMBFOCKJKN)
		{
			foreach (AAKDJMHNGKL item in HAIIAODJIOH)
			{
				item.KHHLPNEOJFI();
			}
		}
		else
		{
			foreach (OIIAKCLLEDI item2 in KPMMEGKPEHG)
			{
				item2.KHHLPNEOJFI();
			}
		}
		Singleton<BACPBJAAMDE>.Instance.GALAMJKINGB();
		KPEKBFMKLKN.ABJMOLEAPHG();
		GEDOJPFMCMG gEDOJPFMCMG = ADHIPGMPEAO.JONCJHGAKLE;
		if (gEDOJPFMCMG != null)
		{
			BIBNBAELADF(gEDOJPFMCMG.GPNEDNDNELJ)?.GHIBPLNINDD();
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

	private void MMAIFBOMAFJ(DNJBEJGCEKM IHIJNGMLPPK)
	{
		NCNLJOAEJGK nCNLJOAEJGK = (NCNLJOAEJGK)IHIJNGMLPPK.PGLIFEADPLM;
		FODLCKOECJD(nCNLJOAEJGK.GPNEDNDNELJ);
	}

	private void HPEMAEJEJAJ(DNJBEJGCEKM IHIJNGMLPPK)
	{
		BDJLFLLBDIK();
		DDNMBLGLAEK();
		ELLLLNOGCPP();
		ABINEEIKGJG();
		OMOHLHHKHIM();
		ICMBJDENHKC();
		MFNKBLNDOGG();
		CGLLHCLOKML();
		BJJFDJJIIBC();
		NHMGBHGIBGP();
		FIHHNGMMKNE();
		GANOFDDAMMG();
		DFCKMKBPJIJ();
		KGGMDHINNFE();
		GMGIIGPHGNF();
		DOOJLPDDJFK();
		AIPIINLENLF();
		HFFOFCMHGFD.HFJHMFAIAAE();
		HFFOFCMHGFD.HGFPCGKONLP(Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB, ADHIPGMPEAO.FLELAEACHCH);
		CADOEAMIIOJ = new IIDGLGCMEHH(this);
		FFFGAJGEOLP.Start<NHGMNAJDMOM>();
		IDEKBBKNGMD();
		NNCAKDEEADL();
		NHCCJOHAFAB();
		ADHIPGMPEAO.BAEDCOHHKIJ.ANKLAAHEOHG();
		Singleton<MessageSystemEx>.Instance.SendMessage(715u, null);
		Singleton<OGNDAJIEOHA>.Instance.MFFEIOGHBEC?.JHPBPHNNDNB();
	}

	private void BKDJKDFBCPO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(221044u, this, false);
		HFFOFCMHGFD.HGFPCGKONLP(Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB, ADHIPGMPEAO.FLELAEACHCH);
		AOAPPCAKBEK.BKDJKDFBCPO(Singleton<OGNDAJIEOHA>.Instance.FLOCAMLOCGB);
		KHFOCAKGCHF?.BKDJKDFBCPO();
		BJMOJDKGAEI?.BKDJKDFBCPO();
		HFFOFCMHGFD.INFEMKDJDKC();
		HFFOFCMHGFD.BDJLFLLBDIK(Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.IHCHOJFOAAJ);
		FIHHNGMMKNE();
		GANOFDDAMMG();
		HHJGLBKFNDG(ADHIPGMPEAO.GBMIEDHBDOM == ADHIPGMPEAO.PLPMIMIMGCB);
		GOJDHMEPNGE();
		ACNCIFKAEED?.LAEAFPAPJJB(GIBBOOPGKKK: false);
		Singleton<JOLKMJMIHOP>.Instance.KBLIHMPNJPH(DKMPBDOFJNA);
		Singleton<OGNDAJIEOHA>.Instance.OLFJIELPBMD();
		HCILCPHNKHC();
		OGLBPLJCNMF();
		FPKAKFNHEGC();
		FILMOOKAFFC(Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE?.GPNEDNDNELJ ?? 0, 0L);
		PCLPIMFMBHA(JMIBAFKJDJF: false, GJNONNLBMBE: true);
		LPDBAHFIMDN();
	}

	private void LFBACCGNJIA(GEDOJPFMCMG IOJPEFJHEJM)
	{
		PGCKDEMIBFF(IOJPEFJHEJM);
	}

	private void BJJFDJJIIBC()
	{
		while (ADHIPGMPEAO.FLOCAMLOCGB.Count > 0)
		{
			DHJEDKBKDOD dHJEDKBKDOD = ADHIPGMPEAO.FLOCAMLOCGB.Dequeue();
			if (dHJEDKBKDOD != null)
			{
				if (dHJEDKBKDOD is JAGNALFBOEH lPFHIDOKDBM)
				{
					AOAPPCAKBEK.KHCCDLLLGNI(lPFHIDOKDBM);
				}
				else if (dHJEDKBKDOD is MAGEJHIEKHI mAGEJHIEKHI)
				{
					AOAPPCAKBEK.BGLBDDJEEEP(mAGEJHIEKHI.IJNFOGCCCBH, PHPBDKPAJNO: false);
				}
				else if (dHJEDKBKDOD is EGKBNGKGBDA nBMJLJKCNKL)
				{
					AOAPPCAKBEK.LJAMNBINMGL(nBMJLJKCNKL);
				}
				else if (dHJEDKBKDOD is CPKNBNPMLNJ nBMJLJKCNKL2)
				{
					AOAPPCAKBEK.PDCKHFEAIMD(nBMJLJKCNKL2);
				}
			}
		}
	}

	private void GMGIIGPHGNF()
	{
		if (Singleton<OGNDAJIEOHA>.Instance.JOFKANPGNHN == 51)
		{
			HFFOFCMHGFD.KMDHMMAKHKJ.gameObject.SetActive(value: true);
			GameObject gameObject = UnityEngine.Object.Instantiate(HFFOFCMHGFD.KMDHMMAKHKJ.childItem.gameObject, HFFOFCMHGFD.KMDHMMAKHKJ.transform);
			ACNCIFKAEED = new LIKFGFEKDMF(gameObject.transform);
			ACNCIFKAEED.IOPJMLFAFON();
			GOJDHMEPNGE();
			ACNCIFKAEED?.LAEAFPAPJJB(GIBBOOPGKKK: false);
		}
	}

	private void KPBMFKHHPHN(DNJBEJGCEKM IHIJNGMLPPK)
	{
		List<GEDOJPFMCMG> list = global::CBJBMMNFNCJ<List<GEDOJPFMCMG>>.BPNNBLKPKGL();
		Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.PDNNEGPDELJ(ADHIPGMPEAO.GBMIEDHBDOM, list, GIPEKEEIOOH: false);
		if (list.Count > 0)
		{
			GDDIBPKILCI(DIFGLDKONEM: true);
		}
		global::CBJBMMNFNCJ<List<GEDOJPFMCMG>>.ReleaseGlobal(list);
		HHBFKNCCKEG();
	}

	private void GLCPMLNBNFB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (DJOAJFIEEKO != null)
		{
			DJOAJFIEEKO.MHEEICBDOEE();
			DJOAJFIEEKO = null;
		}
		if (OCJBFOGOFEG != null)
		{
			OCJBFOGOFEG.GCOIBHGFMOC();
		}
		IFEIACFMPBF();
	}

	public void KLHDJJJMOJP(DNJBEJGCEKM IHIJNGMLPPK)
	{
		if (DJOAJFIEEKO != null)
		{
			long mGCHOMNCHKJ = (long)IHIJNGMLPPK.PGLIFEADPLM;
			DJOAJFIEEKO.OOBMAFNFHCM(mGCHOMNCHKJ);
		}
	}

	protected virtual void FJBLEHHAFPJ(DNJBEJGCEKM IHIJNGMLPPK)
	{
		bool flag = (bool)IHIJNGMLPPK.PGLIFEADPLM;
		if (!(IHIJNGMLPPK.NGKDJOAJPGD is List<HCMEGELGGDA> list))
		{
			return;
		}
		if (flag && LNAJAOBGBAF())
		{
			GDDIBPKILCI(DIFGLDKONEM: false, MOHAFGLICGH());
		}
		if ((ENNCJILBNPG() && (KIHKGNIMLCD() || AGNCPFPBNCP())) & flag)
		{
			OGHGHHFNHPI();
			GDDIBPKILCI(DIFGLDKONEM: false, MOHAFGLICGH());
			return;
		}
		if (flag)
		{
			NDLPNJIEBNA();
		}
		if (DOIAAKIFOEE.AAMBFOCKJKN)
		{
			foreach (HCMEGELGGDA item in list)
			{
				AAKDJMHNGKL aAKDJMHNGKL = OAJPPGLHNIG(item.GPNEDNDNELJ);
				if (aAKDJMHNGKL != null)
				{
					aAKDJMHNGKL.FPNPPHIPMGF(flag);
					if (LLKFFALDOOO.TryGetValue(item.GPNEDNDNELJ, out var _))
					{
						if (flag)
						{
							LLKFFALDOOO.set_Item(item.GPNEDNDNELJ, GNMHOFPMAOK.InSkill);
						}
						else
						{
							LLKFFALDOOO.set_Item(item.GPNEDNDNELJ, GNMHOFPMAOK.Normal);
						}
					}
				}
			}
			return;
		}
		bool flag2 = Singleton<OGNDAJIEOHA>.Instance.PJCMFIJOAJA > 0;
		foreach (HCMEGELGGDA item2 in list)
		{
			OIIAKCLLEDI oIIAKCLLEDI = BIBNBAELADF(item2.GPNEDNDNELJ);
			if (oIIAKCLLEDI == null)
			{
				continue;
			}
			if (flag)
			{
				oIIAKCLLEDI.FPNPPHIPMGF(flag);
				GFMFHKJNNOI(flag, item2.GPNEDNDNELJ);
			}
			else if (flag2)
			{
				oIIAKCLLEDI.FPNPPHIPMGF(flag);
				GFMFHKJNNOI(flag, item2.GPNEDNDNELJ);
			}
			if (LLKFFALDOOO.TryGetValue(item2.GPNEDNDNELJ, out var _))
			{
				if (flag)
				{
					LLKFFALDOOO.set_Item(item2.GPNEDNDNELJ, GNMHOFPMAOK.Move);
				}
				else if (flag2)
				{
					LLKFFALDOOO.set_Item(item2.GPNEDNDNELJ, GNMHOFPMAOK.Normal);
				}
				else
				{
					LLKFFALDOOO.set_Item(item2.GPNEDNDNELJ, GNMHOFPMAOK.MoveCom);
				}
			}
		}
	}

	private void GBCNHJBFKIM()
	{
		JDCAIEIOACC();
	}

	public void PIDAAMHBHNP(bool NMBFAHLNFFF)
	{
		HFFOFCMHGFD.GOJOODFMCHB.gameObject.SetActive(NMBFAHLNFFF);
	}

	[CompilerGenerated]
	private void MCNBILJDCFC(object BPHHALPPCME)
	{
		ADHIPGMPEAO.EBEAAFMGODF = false;
	}

	protected override void FAGHHFMMNLH()
	{
		EIJFLKEIEOB = false;
		NMANKLBLECP();
		GNABCAEBEDL();
		KOLLBCBJPCF.HBOFFMCBFLO(KeyCode.Escape);
		DOIAAKIFOEE.KBPGKHCOKII();
		LJLEGLFNIEE = DOIAAKIFOEE.AJMJMLOJEIL;
		LMBKHAFDNGP = StageSide.Player1;
		PBFFLGPJOCI = (COFKOADEIAK)ADHIPGMPEAO.IMGJCKONECM.LEADNIFHFPD;
		HFFOFCMHGFD = new HBJELOBGBJN(KMJIHGABOMM, this);
		PIHCAOCMHFB = new PIHCAOCMHFB(EANLGNOHIBE);
		JNEBCBGJJMD();
		CPGDIDBFPHH = new KFDHGMEAEDF(KMJIHGABOMM);
		GHJINGEHKHC = new GHJINGEHKHC(this, KMJIHGABOMM);
		EDOBNLMGDBC = new EDOBNLMGDBC(this, KMJIHGABOMM);
		GNOIKLMHKHD = new GNOIKLMHKHD(HFFOFCMHGFD.EICNFKMMIIA);
		GNOIKLMHKHD.FPNPPHIPMGF(ECACABAAFDJ: false);
		BNOBGDLBPPM = new BNOBGDLBPPM(this, KMJIHGABOMM);
		FHIOEMANHCC = new BNOBGDLBPPM(this, KMJIHGABOMM, FHHABALNDJD: true);
		IIHDGNAOLPM = new IIHDGNAOLPM(this, KMJIHGABOMM);
		AOAPPCAKBEK = new AOAPPCAKBEK(this, KMJIHGABOMM);
		HDDIAKLCDEP = new HDDIAKLCDEP(this, KMJIHGABOMM);
		POBPPKLICBJ = new POBPPKLICBJ(HFFOFCMHGFD.GFIKODNPFFB.GetComponent<RectTransform>());
		POBPPKLICBJ.FCHGPGONDMM(KGLHBNLBMMA: true);
		if (ADHIPGMPEAO.PLIAKPIMEOB.FEFGJIJLBMB.Count > 0)
		{
			Transform transform = HFFOFCMHGFD.IEKNIOJDPHC.GHHMGPGKEBD(HFFOFCMHGFD.IEKNIOJDPHC.transform);
			PMJFLCCCJDP = new MLIFOHBGKOG.IICBMNDCJOB(transform.gameObject);
			MLIFOHBGKOG = new MLIFOHBGKOG(HFFOFCMHGFD.CBGIFBDAFOO.transform, PMJFLCCCJDP);
			LNEPBFKFNLJ = new MLIFOHBGKOG(HFFOFCMHGFD.GPFMPCDOBAF.transform, PMJFLCCCJDP);
			GameObject gameObject = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD("Assets/_UI/Combat/CombatSecondaryFrontItem_BgFx.prefab", HFFOFCMHGFD.IEKNIOJDPHC.transform.parent);
			gameObject.transform.SetSiblingIndex(0);
			KOCJPKBPBKN = new KOCJPKBPBKN(gameObject);
			KOCJPKBPBKN.FPNPPHIPMGF(JLDANEKNAAH: false);
		}
		DIKFBIGDBGC = new DIKFBIGDBGC(this, HFFOFCMHGFD.PHPHFANJMAM.transform);
		NDLNOPMJBID = new NDLNOPMJBID(this, KMJIHGABOMM);
		KMBMIOGIADG = KMJIHGABOMM.Find("Root");
		MHABAKONHBO = KMJIHGABOMM.GetComponent<HIDInputBindMainPage>();
		BPIJLOBLHMO = KMJIHGABOMM.GetComponent<HIDInputBindPage>();
		JALIIEPGPNL = KMBMIOGIADG.GetComponent<HIDInputBindPage>();
		LuaBindingNew component = KMJIHGABOMM.GetComponent<LuaBindingNew>();
		JMKGNOPJIOH = component.GMBACJEEACH<HIDInputBindPage>("mPMI_BindPage");
		JHKBBAOEMDB(DOPNDNCHIAB: false);
		if (ADHIPGMPEAO.PLIAKPIMEOB.IHCHOJFOAAJ == 10103)
		{
			FFFGAJGEOLP = global::KNKMJFCBJNF<IMACBEIAMOK>.CPHAJOBJLKL("UIFsm", this, null, new NHGMNAJDMOM(), new IALCCEACIJG(), new FAEAPMFPLHK(), new BKGPBKFHIBE(), new JONHHFIIGDD(), new IKGGPEGDHJF(), new GAHKIGOOMCK(), new ANNFAKKJOJF(), new KMELNOMNFAO(), new CNPEPAKFNLF(), new FFIBOOHJFBC(), new NPPCKGHEIMI(), new FCCGFELHNPM(), new KCMEKENAAGK(), new LDAJBMHIDJF(), new IINJNLJECNL(), new MFCAAIEOGAJ(), new ODJNKBAKGJM(), new DICHJMGCDNK(), new AIJNGPKJGMO(), new PKMJLECFNPM(), new FBAJAECDEHN(), new ONCJJGHGGDK(), new FKPKKHOPJAB(), new JCCIOPGBIJH(), new NFKKILGHDHE(), new GMFDMDJPPEG(), new NFFHCJLDBBI(), new EJFFOEHNPKM(), new EOEEEKNLOAL(), new IDCPCFKHGDE(), new BFECGACOIKI(), new JOPEPDGGDNE());
		}
		else
		{
			FFFGAJGEOLP = global::KNKMJFCBJNF<IMACBEIAMOK>.CPHAJOBJLKL("UIFsm", this, null, new NHGMNAJDMOM(), new IALCCEACIJG(), new FAEAPMFPLHK(), new BKGPBKFHIBE(), new JONHHFIIGDD(), new IKGGPEGDHJF(), new GAHKIGOOMCK(), new ANNFAKKJOJF(), new KMELNOMNFAO(), new CNPEPAKFNLF(), new FFIBOOHJFBC(), new NPPCKGHEIMI(), new FCCGFELHNPM(), new KCMEKENAAGK(), new LDAJBMHIDJF(), new IINJNLJECNL(), new MFCAAIEOGAJ(), new ODJNKBAKGJM(), new DICHJMGCDNK(), new AIJNGPKJGMO(), new PKMJLECFNPM(), new FBAJAECDEHN(), new ONCJJGHGGDK(), new JCCIOPGBIJH(), new NFKKILGHDHE(), new GMFDMDJPPEG(), new NFFHCJLDBBI(), new EJFFOEHNPKM(), new EOEEEKNLOAL(), new IDCPCFKHGDE(), new BFECGACOIKI(), new JOPEPDGGDNE());
		}
		for (int i = 0; i < AJICJAFEELN.Length; i++)
		{
			AJICJAFEELN[i] = true;
		}
		DDHFAJDAEPK(HFFOFCMHGFD.HMDKHFPBMFC, JNFINIOCLBP: false);
		DDHFAJDAEPK(HFFOFCMHGFD.ODHPJNMEBPG, LJLEGLFNIEE != DOIAAKIFOEE.JEIFNAKHAIM.Normal);
		HFFOFCMHGFD.HMDKHFPBMFC.onClick.AddListener(LPJPKJJPPFG);
		HFFOFCMHGFD.HBGHEAMCOEB.onClick.AddListener(OCMCCKMLFBE);
		HFFOFCMHGFD.AMDCMBNAOGF.onClick.AddListener(KFDKFLJHDPN);
		HFFOFCMHGFD.PHINPJBEJAI.onClick.AddListener(PBOECNAODCJ);
		HFFOFCMHGFD.DNMAPLFBENO.onClick.AddListener(EGIPBIGCDEA);
		HFFOFCMHGFD.FGFGGACNMCL.onClick.AddListener(GBLCMNAOPGC);
		HFFOFCMHGFD.IKKGOEIHJKL.onClick.AddListener(BBCJIPIKEMI);
		HFFOFCMHGFD.EFHCNINGFHE.onClick.AddListener(NGGLNMHAFMG);
		HFFOFCMHGFD.GOJOODFMCHB.onClick.AddListener(LIBFDOEIPNE);
		Transform cEGOFEOCMKE = HFFOFCMHGFD.CEGOFEOCMKE;
		Text text = MHCKECCEIAH.HHLHDJKKDAG(cEGOFEOCMKE);
		if (text != null)
		{
			text.text = JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(81008L).NHIJNFCHPLL);
		}
		bool? flag = Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB?.IBNFNEBOHML;
		GameObject gameObject2 = MHCKECCEIAH.KKMIBJHIEFN(cEGOFEOCMKE);
		if (gameObject2 != null)
		{
			gameObject2.SetActive(value: false);
		}
		bool flag2 = false;
		HNOIJIAPLAD hNOIJIAPLAD = Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB;
		if (hNOIJIAPLAD != null)
		{
			OJKLJBHFLLF oJKLJBHFLLF = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(hNOIJIAPLAD.BJHIGAPDGBP, NOFFPLPFIDD: false);
			flag2 = oJKLJBHFLLF == null || oJKLJBHFLLF.IGAHIEELFOG <= 0;
			bool jLDANEKNAAH = LFALJOKFAAA.MNAHPINELIA(hNOIJIAPLAD.PAPJDGEPNMB);
			HNPDKPBBNJF.EJIOKCJNFOL(HFFOFCMHGFD.DNMAPLFBENO, jLDANEKNAAH);
		}
		bool flag3 = !flag.HasValue || !flag.Value;
		bool jMIBAFKJDJF = (flag3 || (!flag3 && !flag2)) && GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.PC;
		gameObject2.EJIOKCJNFOL(jMIBAFKJDJF);
		HFFOFCMHGFD.ODHPJNMEBPG.onClick.AddListener(FCLBEGOAOPM);
		HFFOFCMHGFD.CDEMNJJIGAE.onClick.AddListener(BHIPNBBBFFB);
		FGJBANIBOHB();
		if (Singleton<KMGAMKPNMOB>.Instance.JCFIAPDFKLH)
		{
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(0.1f, MFHHKMKOMGN);
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, EOMONHGDFFA);
		}
		LCKHELCBJNC();
		ADHIPGMPEAO.BEIBGEIJAFF = true;
		FIGIOMGOIMI = false;
		GBCNHJBFKIM();
	}

	public void ELOGIKMHKJE(DNJBEJGCEKM IHIJNGMLPPK)
	{
		BLJMGAJFFDM bLJMGAJFFDM = IHIJNGMLPPK.PGLIFEADPLM as BLJMGAJFFDM;
		if (!(bLJMGAJFFDM.CHOJAILHNIJ is HCMEGELGGDA hCMEGELGGDA) || bLJMGAJFFDM.CHOJAILHNIJ == bLJMGAJFFDM.EJLEOJLLAEN)
		{
			return;
		}
		if (hCMEGELGGDA.BOLNHJPCGLC > 0 && !hCMEGELGGDA.LADOMFNPHAO && bLJMGAJFFDM.BLNOJHEEKCN)
		{
			float num = (float)LKPKEOCIFAI.MIMNIEJBLCO.DENODEIPFPH / 1000f;
			if ((float)hCMEGELGGDA.FNLEFMLEHNK / (float)hCMEGELGGDA.BOLNHJPCGLC < num)
			{
				hCMEGELGGDA.AMKNLFKIFDO(PEJCAMCAJGM.eBeHurtedLow);
			}
			else
			{
				hCMEGELGGDA.AMKNLFKIFDO(PEJCAMCAJGM.eBeHurted);
			}
		}
		else
		{
			hCMEGELGGDA.AMKNLFKIFDO(PEJCAMCAJGM.eBeHurted);
		}
	}

	public AAKDJMHNGKL OAJPPGLHNIG(long IHCHOJFOAAJ)
	{
		foreach (AAKDJMHNGKL item in HAIIAODJIOH)
		{
			if (item.CBIJMMCFJHF.GPNEDNDNELJ == IHCHOJFOAAJ)
			{
				return item;
			}
		}
		return null;
	}

	private void LOBICPJOEIJ(DNJBEJGCEKM IHIJNGMLPPK)
	{
		BOFOJONHPFP();
	}

	protected override void IAADGMJOODK()
	{
		base.IAADGMJOODK();
		KEJHFLLILNP(GJNONNLBMBE: true);
		GNOIKLMHKHD?.CBNHIAGIGNK();
		BJMOJDKGAEI?.CBNHIAGIGNK();
		HFFOFCMHGFD.AMLGKCHLICP.enabled = false;
		if (Singleton<OGNDAJIEOHA>.Instance.CEBLJALDKEF && Singleton<OGNDAJIEOHA>.Instance.KCHPONNKJLN)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(684u, null);
		}
	}

	private void BCIELHJFCJN(HJOAHIHDJEL MMDEGIHJCPL)
	{
		foreach (BACCHCMECOO item in MMDEGIHJCPL.CADJFFJNGBG)
		{
			foreach (int item2 in item.PIGFGAIDFML)
			{
				JPIBEPHOMCD jPIBEPHOMCD = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI;
				foreach (long item3 in jPIBEPHOMCD.NHDJJBNMKBM(item2))
				{
					GEDOJPFMCMG iOJPEFJHEJM = jPIBEPHOMCD.FCEHIPINJJN(item3);
					BCKJMBJKJLE(iOJPEFJHEJM, item.MOMEFAKPFBL, item.JGHOMMNALCB);
				}
			}
		}
	}

	private void FCEKBOCPBGE()
	{
		if (IDIFDAKBCOE != null)
		{
			Vector3 vector = IDIFDAKBCOE.WorldToScreenPoint(IDIFDAKBCOE.transform.position);
			GHGPICADOBN = new Vector3(Screen.width / 2, Screen.height / 2, vector.z);
			ICLJDIPHCCA = new Vector2(Screen.width, Screen.height);
			if (GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.PC)
			{
				CGDKDPOCBIE = (int)((float)Screen.height * 0.28f);
				DMGPHGFGBAN = (int)((float)Screen.height * 0.025f);
			}
			else
			{
				CGDKDPOCBIE = (int)((float)Screen.height * 0.2f);
				DMGPHGFGBAN = (int)((float)Screen.height * 0.025f);
			}
		}
	}

	public void BHGJDEPOHHB(DNJBEJGCEKM IHIJNGMLPPK)
	{
		KPEKBFMKLKN.IOHHGFCCBFN();
	}

	public IELHDHPMPMJ GDEFPEOOHAM(long IHCHOJFOAAJ)
	{
		foreach (IELHDHPMPMJ item in FLJNIGPHIOF)
		{
			if (item.CBIJMMCFJHF.GPNEDNDNELJ == IHCHOJFOAAJ)
			{
				return item;
			}
		}
		return null;
	}

	private void EOMONHGDFFA(object BLBAOLKJKLI)
	{
		CLEFKKDNNPJ(OLICAOEPFLD: true, JLKFDPOHOPG: true);
	}

	public void KADOPFPNCDJ(bool DIFGLDKONEM)
	{
		NNCCMOCPMMH = DIFGLDKONEM;
		PIDAAMHBHNP(DIFGLDKONEM && BMAEKCBKMOC);
		HGHOJLDDEGJ();
	}

	private void OCMCCKMLFBE()
	{
		DLHAOHNLNBL dLHAOHNLNBL = new DLHAOHNLNBL();
		dLHAOHNLNBL.GICFPAGICGE = (int)Singleton<FBMILMFLJFI>.Instance.LOADBBADNNB.JPAPDACHEFJ.BJHIGAPDGBP;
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

	private void GKJKGIHAADJ(DNJBEJGCEKM IHIJNGMLPPK)
	{
		uint aDGAEJOCILH = (uint)IHIJNGMLPPK.PGLIFEADPLM;
		Singleton<INILNBIPACN>.Instance.ELPJMKCDLIH(aDGAEJOCILH);
	}

	private void ECGAHNMEJKP(DNJBEJGCEKM IHIJNGMLPPK)
	{
	}

	private void EFAIMHCOEJO(DNJBEJGCEKM IHIJNGMLPPK)
	{
		IOKOBJJELJB = false;
	}

	private void CMMOGGLDDOJ(DNJBEJGCEKM IHIJNGMLPPK)
	{
		HCMEGELGGDA iOJPEFJHEJM = (HCMEGELGGDA)IHIJNGMLPPK.PGLIFEADPLM;
		NDLNOPMJBID.LLFPDDOCGMF(iOJPEFJHEJM);
	}

	private void PLCAJHPNEIH(DNJBEJGCEKM IHIJNGMLPPK)
	{
		bool flag = (bool)IHIJNGMLPPK.PGLIFEADPLM;
		if (DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.DzOxygenActive))
		{
			HFFOFCMHGFD.CALJEMDDDMC.gameObject.SetActive(!flag);
		}
	}

	public void LFLHCADBNNH(List<GEDOJPFMCMG> KJAAKCILBEH = null)
	{
		foreach (KeyValuePair<long, GNMHOFPMAOK> item in LLKFFALDOOO)
		{
			if (item.Value != GNMHOFPMAOK.Normal && item.Value != GNMHOFPMAOK.MoveCom)
			{
				continue;
			}
			bool flag = false;
			foreach (GEDOJPFMCMG item2 in KJAAKCILBEH)
			{
				if (item2.GPNEDNDNELJ == item.Key)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				OIIAKCLLEDI oIIAKCLLEDI = BIBNBAELADF(item.Key);
				if (oIIAKCLLEDI != null)
				{
					oIIAKCLLEDI.FPNPPHIPMGF(DIFGLDKONEM: false);
					GFMFHKJNNOI(MLKJFMLFJFO: false, item.Key);
					JDOOBFHJFNF(item.Key)?.FPNPPHIPMGF(DIFGLDKONEM: false);
					GDEFPEOOHAM(item.Key)?.FPNPPHIPMGF(DIFGLDKONEM: false);
				}
			}
		}
	}

	private void FPKAKFNHEGC()
	{
		GNABCAEBEDL();
		foreach (OIIAKCLLEDI item in KPMMEGKPEHG)
		{
			item.OLFJCDOCPEA();
		}
		foreach (KeyValuePair<long, GameObject> item2 in KGBDEKKAHGL)
		{
			item2.Value.SetActive(value: false);
		}
		foreach (KeyValuePair<long, GameObject> item3 in EAAGINGIGGN)
		{
			item3.Value.SetActive(value: false);
		}
		foreach (KeyValuePair<long, GameObject> item4 in LLOMLOMJKMO)
		{
			item4.Value.SetActive(value: false);
		}
		foreach (KeyValuePair<long, GameObject> item5 in CJFEHIPPHPB)
		{
			item5.Value.SetActive(value: false);
		}
		foreach (KeyValuePair<long, GameObject> aLIKOHDBNDum in ALIKOHDBNDA)
		{
			aLIKOHDBNDum.Value.SetActive(value: false);
		}
		foreach (KeyValuePair<long, GameObject> item6 in POAOOHBJOMG)
		{
			item6.Value.SetActive(value: false);
		}
		HPAHDCLFJCO();
	}

	public bool IOGJPHHKCCB(ABMFGNDBCDL BBMNEBPFMPL)
	{
		return AJICJAFEELN[(int)BBMNEBPFMPL];
	}

	private void IKOAPCAKPCL(DNJBEJGCEKM IHIJNGMLPPK)
	{
		Singleton<INILNBIPACN>.Instance.IKOAPCAKPCL(IHIJNGMLPPK);
		IFCEHBFCGPK dCNCKLOKFJM = (IFCEHBFCGPK)IHIJNGMLPPK.JOKJKBCBJAG("DelaySkillState");
		int num = (int)IHIJNGMLPPK.JOKJKBCBJAG("UniqueId");
		long fDNLLFPJDHD = (long)IHIJNGMLPPK.JOKJKBCBJAG("MakerId");
		uint cMIJCFHPPEM = (uint)IHIJNGMLPPK.JOKJKBCBJAG("SkillInstance");
		ECDEFBAJAMN(dCNCKLOKFJM, num, fDNLLFPJDHD, cMIJCFHPPEM);
	}

	public void GDDIBPKILCI(bool DIFGLDKONEM, bool GJNONNLBMBE = false)
	{
		foreach (OIIAKCLLEDI item in KPMMEGKPEHG)
		{
			item.FPNPPHIPMGF(DIFGLDKONEM, GJNONNLBMBE);
		}
		foreach (FKHKNGLGJCA item2 in OGLDOFHBDIP)
		{
			item2.FPNPPHIPMGF(DIFGLDKONEM, GJNONNLBMBE);
		}
		foreach (AAKDJMHNGKL item3 in HAIIAODJIOH)
		{
			item3.FPNPPHIPMGF(DIFGLDKONEM, GJNONNLBMBE);
		}
		foreach (LLHJJHENFNM item4 in FCDKJGMHMHI)
		{
			item4.FPNPPHIPMGF(DIFGLDKONEM, GJNONNLBMBE);
		}
		foreach (IELHDHPMPMJ item5 in FLJNIGPHIOF)
		{
			item5.FPNPPHIPMGF(DIFGLDKONEM);
		}
		HCCKNKIPLLL(DIFGLDKONEM);
	}

	private void EKDOMDOGMCC(DNJBEJGCEKM IHIJNGMLPPK)
	{
		StageSide stageSide = (StageSide)IHIJNGMLPPK.PGLIFEADPLM;
		int nKKFEHLDJOH = ADHIPGMPEAO.FLELAEACHCH;
		HFFOFCMHGFD.HGFPCGKONLP(stageSide, nKKFEHLDJOH);
		JHKBBAOEMDB(DOPNDNCHIAB: false);
		if (Singleton<OGNDAJIEOHA>.Instance.PLPMIMIMGCB != stageSide && Singleton<OGNDAJIEOHA>.Instance.MKFKIGOPDGB is PDGJKNFBLCF)
		{
			ACNCIFKAEED?.PFMPPEHDFCP();
		}
	}

	public void ACCKDOLNHJK(DNJBEJGCEKM IHIJNGMLPPK)
	{
		KENCNNBIKJC();
	}

	private void KFDKFLJHDPN()
	{
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UINewRoleShowPanel, new BMELAKPONIL.HNFLCJBKELE
		{
			IPNJAMEHKNE = ADHIPGMPEAO.PLIAKPIMEOB.JDNOFBGFBPL,
			FJDNMFMGNAD = null
		}, 0u, KOOODOBOGBA.OFPKOLFGBEM.BattleUI);
	}

	private void IDJAOFMLINF(DNJBEJGCEKM IHIJNGMLPPK)
	{
		BOFOJONHPFP();
		PCLPIMFMBHA(JMIBAFKJDJF: true, GJNONNLBMBE: false);
	}
}
