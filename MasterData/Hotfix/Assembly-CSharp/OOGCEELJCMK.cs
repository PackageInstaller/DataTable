using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OOGCEELJCMK : KANCDGPDJMG
{
	[CompilerGenerated]
	private sealed class PEBELJPCKGK
	{
		public Transform teleportEffectRoot;

		public Action onComplete;

		internal void BOFLMAAKMMP()
		{
			teleportEffectRoot.KJKHOEOBEPE(JLDANEKNAAH: false);
			onComplete?.Invoke();
		}

		public PEBELJPCKGK()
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

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton BHMBNPHKLKN;

	private Animator BDOHHLOOFPP;

	private RectTransform JMILAFPNHCC;

	private RectTransform PJDOMMIMBKK;

	private RectTransform LNPBCLBBDPO;

	private RectTransform DGKMMJJDFNC;

	private RectTransform KCLJHJBGHGG;

	private RectTransform KACOAPDKKJL;

	private RectTransform NILBPGKDMPD;

	private RectTransform GGIIKCIDJFC;

	private RectTransform ABCMGEFOCGP;

	private RectTransform HPHIIPLDNNL;

	private Text CNOBLLBDLEP;

	private RectTransform CLGBCOMHFNN;

	private RectTransform KGIBCCCEEDA;

	private RectTransform ICONLKKBJAJ;

	private RectTransform IOPGFPDEBNI;

	private RectTransform CALMIGLPJML;

	private RectTransform JMDMBCDMJLP;

	private RectTransform BOEAHJLDJMJ;

	private RectTransform BPKEGKGMDBF;

	private RectTransform JLFJILLNNEE;

	private RectTransform IFGAGFDGGMO;

	private RectTransform HFBKOKDGMCJ;

	private RectTransform EKHGMJANKHE;

	private RectTransform PEDCJJDMLAE;

	private Animation KOPGEKJPAOA;

	public override Transform IGPGPFPFPKL()
	{
		return IIOABMACGMK;
	}

	protected override void GBCCJCKIGJA()
	{
		if (HHMNIMGPLBO != CKPOPOIIEDM)
		{
			ICONLKKBJAJ.KJKHOEOBEPE(JLDANEKNAAH: false);
			JMDMBCDMJLP.KJKHOEOBEPE(JLDANEKNAAH: false);
			bool flag = HPJOBPOEPMB.IHAAMANEKNM == 40;
			switch (CKPOPOIIEDM)
			{
			case POCDCOEICMC.PlayerSide:
				ABCMGEFOCGP.KJKHOEOBEPE(flag);
				HPHIIPLDNNL.KJKHOEOBEPE(JLDANEKNAAH: false);
				JLFJILLNNEE.KJKHOEOBEPE(!flag);
				IFGAGFDGGMO.KJKHOEOBEPE(JLDANEKNAAH: false);
				break;
			case POCDCOEICMC.EnemySide:
				ABCMGEFOCGP.KJKHOEOBEPE(JLDANEKNAAH: false);
				HPHIIPLDNNL.KJKHOEOBEPE(flag);
				JLFJILLNNEE.KJKHOEOBEPE(JLDANEKNAAH: false);
				IFGAGFDGGMO.KJKHOEOBEPE(!flag);
				break;
			default:
				ABCMGEFOCGP.KJKHOEOBEPE(JLDANEKNAAH: false);
				HPHIIPLDNNL.KJKHOEOBEPE(JLDANEKNAAH: false);
				JLFJILLNNEE.KJKHOEOBEPE(JLDANEKNAAH: false);
				IFGAGFDGGMO.KJKHOEOBEPE(JLDANEKNAAH: false);
				break;
			}
		}
		else
		{
			ABCMGEFOCGP.KJKHOEOBEPE(JLDANEKNAAH: false);
			HPHIIPLDNNL.KJKHOEOBEPE(JLDANEKNAAH: false);
			JLFJILLNNEE.KJKHOEOBEPE(JLDANEKNAAH: false);
			IFGAGFDGGMO.KJKHOEOBEPE(JLDANEKNAAH: false);
			bool flag2 = HPJOBPOEPMB.IHAAMANEKNM == 40;
			RectTransform aAKDAINNPBB = (flag2 ? ICONLKKBJAJ : JMDMBCDMJLP);
			RectTransform aAKDAINNPBB2 = (flag2 ? IOPGFPDEBNI : BOEAHJLDJMJ);
			RectTransform aAKDAINNPBB3 = (flag2 ? CALMIGLPJML : BPKEGKGMDBF);
			aAKDAINNPBB.KJKHOEOBEPE(JLDANEKNAAH: true);
			switch (CKPOPOIIEDM)
			{
			case POCDCOEICMC.PlayerSide:
				aAKDAINNPBB2.KJKHOEOBEPE(JLDANEKNAAH: true);
				aAKDAINNPBB3.KJKHOEOBEPE(JLDANEKNAAH: false);
				break;
			case POCDCOEICMC.EnemySide:
				aAKDAINNPBB2.KJKHOEOBEPE(JLDANEKNAAH: false);
				aAKDAINNPBB3.KJKHOEOBEPE(JLDANEKNAAH: true);
				break;
			default:
				aAKDAINNPBB2.KJKHOEOBEPE(JLDANEKNAAH: false);
				aAKDAINNPBB3.KJKHOEOBEPE(JLDANEKNAAH: false);
				break;
			}
		}
	}

	public override void GIMDGOFHIDO(Action NBMEINEPCOJ = null)
	{
		PEBELJPCKGK CS_0024_003C_003E8__locals5 = new PEBELJPCKGK();
		CS_0024_003C_003E8__locals5.onComplete = NBMEINEPCOJ;
		bool flag = HPJOBPOEPMB.IHAAMANEKNM == 40;
		CS_0024_003C_003E8__locals5.teleportEffectRoot = (flag ? HFBKOKDGMCJ : PEDCJJDMLAE);
		Animation nGGAGLCLPCC = (flag ? EKHGMJANKHE.GetComponent<Animation>() : KOPGEKJPAOA);
		CS_0024_003C_003E8__locals5.teleportEffectRoot.KJKHOEOBEPE(JLDANEKNAAH: true);
		AnimationWatcher.KDDFGHGBFJK(nGGAGLCLPCC, () =>
		{
			CS_0024_003C_003E8__locals5.teleportEffectRoot.KJKHOEOBEPE(JLDANEKNAAH: false);
			CS_0024_003C_003E8__locals5.onComplete?.Invoke();
		});
	}

	public override Transform HEEBHBNODEO()
	{
		return JMILAFPNHCC;
	}

	public override Transform EPEOHBJJJNA()
	{
		return PJDOMMIMBKK;
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
		BDOHHLOOFPP = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_Self");
		JMILAFPNHCC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpPatrol");
		PJDOMMIMBKK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpAlert");
		LNPBCLBBDPO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Support");
		DGKMMJJDFNC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpPreSel");
		KCLJHJBGHGG = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpSel");
		KACOAPDKKJL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PlayerCombatRoot");
		NILBPGKDMPD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_EnemyCombatRoot");
		GGIIKCIDJFC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_VsCombatRoot");
		ABCMGEFOCGP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SurroundPlayer");
		HPHIIPLDNNL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SurroundEnemy");
		CNOBLLBDLEP = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_EnemySupportRemainRound");
		CLGBCOMHFNN = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_ForeverSupply");
		KGIBCCCEEDA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_InterimSupply");
		ICONLKKBJAJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SecureOccupationNormal");
		IOPGFPDEBNI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SecurePlayerNormal");
		CALMIGLPJML = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SecureEnemyNormal");
		JMDMBCDMJLP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SecureOccupationInheri");
		BOEAHJLDJMJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SecurePlayerInheri");
		BPKEGKGMDBF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SecureEnemyInheri");
		JLFJILLNNEE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SurroundPlayerInheri");
		IFGAGFDGGMO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SurroundEnemyInheri");
		HFBKOKDGMCJ = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TeleportEffectNormal");
		EKHGMJANKHE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mAni_TeleportEffectRootNormal");
		PEDCJJDMLAE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TeleportEffectInheri");
		KOPGEKJPAOA = EBPOFLJGDIC.GMBACJEEACH<Animation>("mAni_TeleportEffectRootInheri");
	}

	protected override void JNGBDPHLNGL(uint OCNKHHCDION)
	{
		LNPBCLBBDPO.KJKHOEOBEPE(OCNKHHCDION != 0);
		if (OCNKHHCDION != 0)
		{
			CNOBLLBDLEP.text = OCNKHHCDION.ToString();
		}
	}

	public override Vector3 PGCGKKDPFNN()
	{
		return LNCCMOBJHJA() + NILBPGKDMPD.localPosition;
	}

	public override Vector3 PAIHHHELGBN()
	{
		return LNCCMOBJHJA() + KACOAPDKKJL.localPosition;
	}

	public override Animator HLAGFBCMFPI()
	{
		return BDOHHLOOFPP;
	}

	public override Vector3 EEKCMCJPGJK()
	{
		return LNCCMOBJHJA() + GGIIKCIDJFC.localPosition;
	}

	protected override void LFKEJNDEGJI()
	{
		bool flag = HPJOBPOEPMB.IHAAMANEKNM == 40;
		CLGBCOMHFNN.KJKHOEOBEPE(flag);
		KGIBCCCEEDA.KJKHOEOBEPE(!flag);
	}

	public new void MHEEICBDOEE()
	{
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public override Transform ACKIPDKCAHD()
	{
		return DGKMMJJDFNC;
	}

	public OOGCEELJCMK(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		PNBKBKFMIFC(BHMBNPHKLKN);
	}

	public override Transform BPKCEIPEFNJ()
	{
		return KCLJHJBGHGG;
	}
}
