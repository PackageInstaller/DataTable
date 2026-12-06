using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class IDFBBBCDDCD : KANCDGPDJMG
{
	[CompilerGenerated]
	private sealed class AHIDFGNDDPO
	{
		public IDFBBBCDDCD _003C_003E4__this;

		public Action onComplete;

		public AHIDFGNDDPO()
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

		internal void BOFLMAAKMMP()
		{
			_003C_003E4__this.LBKBHECDGKL.KJKHOEOBEPE(JLDANEKNAAH: false);
			onComplete?.Invoke();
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

	private RectTransform GHFCEALBABA;

	private RectTransform MPECIIMDJDE;

	private RectTransform DFDIEKOCOFD;

	private RectTransform LBKBHECDGKL;

	private RectTransform PDPDKPDFBNC;

	public override Animator HLAGFBCMFPI()
	{
		return BDOHHLOOFPP;
	}

	protected override void JNGBDPHLNGL(uint OCNKHHCDION)
	{
		LNPBCLBBDPO.KJKHOEOBEPE(OCNKHHCDION != 0);
		if (OCNKHHCDION != 0)
		{
			CNOBLLBDLEP.text = OCNKHHCDION.ToString();
		}
	}

	public override Transform EPEOHBJJJNA()
	{
		return PJDOMMIMBKK;
	}

	public override Transform BPKCEIPEFNJ()
	{
		return KCLJHJBGHGG;
	}

	public override Vector3 EEKCMCJPGJK()
	{
		return LNCCMOBJHJA() + GGIIKCIDJFC.localPosition;
	}

	public override Vector3 PAIHHHELGBN()
	{
		return LNCCMOBJHJA() + KACOAPDKKJL.localPosition;
	}

	public override Transform HEEBHBNODEO()
	{
		return JMILAFPNHCC;
	}

	public override Transform ACKIPDKCAHD()
	{
		return DGKMMJJDFNC;
	}

	public override Transform IGPGPFPFPKL()
	{
		return IIOABMACGMK;
	}

	public override Vector3 PGCGKKDPFNN()
	{
		return LNCCMOBJHJA() + NILBPGKDMPD.localPosition;
	}

	public IDFBBBCDDCD(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		PNBKBKFMIFC(BHMBNPHKLKN);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	protected override void GBCCJCKIGJA()
	{
		if (HHMNIMGPLBO != CKPOPOIIEDM)
		{
			GHFCEALBABA.KJKHOEOBEPE(JLDANEKNAAH: false);
			switch (CKPOPOIIEDM)
			{
			case POCDCOEICMC.PlayerSide:
				ABCMGEFOCGP.KJKHOEOBEPE(JLDANEKNAAH: true);
				HPHIIPLDNNL.KJKHOEOBEPE(JLDANEKNAAH: false);
				break;
			case POCDCOEICMC.EnemySide:
				ABCMGEFOCGP.KJKHOEOBEPE(JLDANEKNAAH: false);
				HPHIIPLDNNL.KJKHOEOBEPE(JLDANEKNAAH: true);
				break;
			default:
				ABCMGEFOCGP.KJKHOEOBEPE(JLDANEKNAAH: false);
				HPHIIPLDNNL.KJKHOEOBEPE(JLDANEKNAAH: false);
				break;
			}
			return;
		}
		ABCMGEFOCGP.KJKHOEOBEPE(JLDANEKNAAH: false);
		HPHIIPLDNNL.KJKHOEOBEPE(JLDANEKNAAH: false);
		GHFCEALBABA.KJKHOEOBEPE(JLDANEKNAAH: true);
		switch (CKPOPOIIEDM)
		{
		case POCDCOEICMC.PlayerSide:
			MPECIIMDJDE.KJKHOEOBEPE(JLDANEKNAAH: true);
			DFDIEKOCOFD.KJKHOEOBEPE(JLDANEKNAAH: false);
			break;
		case POCDCOEICMC.EnemySide:
			MPECIIMDJDE.KJKHOEOBEPE(JLDANEKNAAH: false);
			DFDIEKOCOFD.KJKHOEOBEPE(JLDANEKNAAH: true);
			break;
		default:
			MPECIIMDJDE.KJKHOEOBEPE(JLDANEKNAAH: false);
			DFDIEKOCOFD.KJKHOEOBEPE(JLDANEKNAAH: false);
			break;
		}
	}

	public override void GIMDGOFHIDO(Action NBMEINEPCOJ = null)
	{
		AHIDFGNDDPO CS_0024_003C_003E8__locals4 = new AHIDFGNDDPO();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		CS_0024_003C_003E8__locals4.onComplete = NBMEINEPCOJ;
		LBKBHECDGKL.KJKHOEOBEPE(JLDANEKNAAH: true);
		AnimationWatcher.KDDFGHGBFJK(PDPDKPDFBNC.GetComponent<Animation>(), () =>
		{
			CS_0024_003C_003E8__locals4._003C_003E4__this.LBKBHECDGKL.KJKHOEOBEPE(JLDANEKNAAH: false);
			CS_0024_003C_003E8__locals4.onComplete?.Invoke();
		});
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
		GHFCEALBABA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SecureOccupation");
		MPECIIMDJDE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SecurePlayer");
		DFDIEKOCOFD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_SecureEnemy");
		LBKBHECDGKL = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_TeleportEffect");
		PDPDKPDFBNC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mAni_TeleportEffectRoot");
	}

	public new void MHEEICBDOEE()
	{
	}
}
