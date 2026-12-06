using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class GBILFLGEBFI : KANCDGPDJMG
{
	[CompilerGenerated]
	private sealed class EPMHNLKLOMF
	{
		public GBILFLGEBFI _003C_003E4__this;

		public Action onComplete;

		public EPMHNLKLOMF()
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
			_003C_003E4__this.NMFLFPKFLJN.FPKDDIDGONE.KJKHOEOBEPE(JLDANEKNAAH: false);
			onComplete?.Invoke();
		}
	}

	private readonly KOGPHOEHNDF NMFLFPKFLJN;

	public override Vector3 PAIHHHELGBN()
	{
		return LNCCMOBJHJA() + NMFLFPKFLJN.CGNEDGFKJNO.localPosition;
	}

	public override Vector3 PGCGKKDPFNN()
	{
		return LNCCMOBJHJA() + NMFLFPKFLJN.ALOKKGFDLDO.localPosition;
	}

	protected override void GBCCJCKIGJA()
	{
		if (HHMNIMGPLBO != CKPOPOIIEDM)
		{
			NMFLFPKFLJN.BOIAAEJBGCM.KJKHOEOBEPE(JLDANEKNAAH: false);
			switch (CKPOPOIIEDM)
			{
			case POCDCOEICMC.PlayerSide:
				NMFLFPKFLJN.NMFLAGJONHO.KJKHOEOBEPE(JLDANEKNAAH: true);
				NMFLFPKFLJN.DGMJICFEFHB.KJKHOEOBEPE(JLDANEKNAAH: false);
				break;
			case POCDCOEICMC.EnemySide:
				NMFLFPKFLJN.NMFLAGJONHO.KJKHOEOBEPE(JLDANEKNAAH: false);
				NMFLFPKFLJN.DGMJICFEFHB.KJKHOEOBEPE(JLDANEKNAAH: true);
				break;
			default:
				NMFLFPKFLJN.NMFLAGJONHO.KJKHOEOBEPE(JLDANEKNAAH: false);
				NMFLFPKFLJN.DGMJICFEFHB.KJKHOEOBEPE(JLDANEKNAAH: false);
				break;
			}
			return;
		}
		NMFLFPKFLJN.NMFLAGJONHO.KJKHOEOBEPE(JLDANEKNAAH: false);
		NMFLFPKFLJN.DGMJICFEFHB.KJKHOEOBEPE(JLDANEKNAAH: false);
		NMFLFPKFLJN.BOIAAEJBGCM.KJKHOEOBEPE(JLDANEKNAAH: true);
		switch (CKPOPOIIEDM)
		{
		case POCDCOEICMC.PlayerSide:
			NMFLFPKFLJN.AEFMPOGLEHP.KJKHOEOBEPE(JLDANEKNAAH: true);
			NMFLFPKFLJN.IIFIDHJNMKC.KJKHOEOBEPE(JLDANEKNAAH: false);
			break;
		case POCDCOEICMC.EnemySide:
			NMFLFPKFLJN.AEFMPOGLEHP.KJKHOEOBEPE(JLDANEKNAAH: false);
			NMFLFPKFLJN.IIFIDHJNMKC.KJKHOEOBEPE(JLDANEKNAAH: true);
			break;
		default:
			NMFLFPKFLJN.AEFMPOGLEHP.KJKHOEOBEPE(JLDANEKNAAH: false);
			NMFLFPKFLJN.IIFIDHJNMKC.KJKHOEOBEPE(JLDANEKNAAH: false);
			break;
		}
	}

	public void OHDALNNABIF()
	{
		NMFLFPKFLJN.HNKECINPBGN.KJKHOEOBEPE(JLDANEKNAAH: true);
		NMFLFPKFLJN.FJFMAMIKLJG.Rebind();
		AnimatorWatcher.KDDFGHGBFJK(NMFLFPKFLJN.FJFMAMIKLJG, () =>
		{
			NMFLFPKFLJN.HNKECINPBGN.KJKHOEOBEPE(JLDANEKNAAH: false);
		});
	}

	protected override void JNGBDPHLNGL(uint OCNKHHCDION)
	{
		NMFLFPKFLJN.LNJGLHMDIID.KJKHOEOBEPE(OCNKHHCDION != 0);
		if (OCNKHHCDION != 0)
		{
			NMFLFPKFLJN.ELLOAEBAJPP.text = OCNKHHCDION.ToString();
		}
	}

	public override Transform HEEBHBNODEO()
	{
		return NMFLFPKFLJN.KHJGBHPEIOK;
	}

	public override Transform EPEOHBJJJNA()
	{
		return NMFLFPKFLJN.LEPBMPAOEPM;
	}

	public override Transform BPKCEIPEFNJ()
	{
		return NMFLFPKFLJN.MGDLAJIONHG;
	}

	public override Vector3 EEKCMCJPGJK()
	{
		return LNCCMOBJHJA() + NMFLFPKFLJN.BCOCAHINJAG.localPosition;
	}

	public GBILFLGEBFI(Transform IIHMKDNGOAA)
	{
		NMFLFPKFLJN = new KOGPHOEHNDF(IIHMKDNGOAA);
		PNBKBKFMIFC(NMFLFPKFLJN.GFBJOHLMCFN);
	}

	public override void GIMDGOFHIDO(Action NBMEINEPCOJ = null)
	{
		EPMHNLKLOMF CS_0024_003C_003E8__locals4 = new EPMHNLKLOMF();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		CS_0024_003C_003E8__locals4.onComplete = NBMEINEPCOJ;
		NMFLFPKFLJN.FPKDDIDGONE.KJKHOEOBEPE(JLDANEKNAAH: true);
		AnimationWatcher.KDDFGHGBFJK(NMFLFPKFLJN.MGHCIGEPDCP.GetComponent<Animation>(), () =>
		{
			CS_0024_003C_003E8__locals4._003C_003E4__this.NMFLFPKFLJN.FPKDDIDGONE.KJKHOEOBEPE(JLDANEKNAAH: false);
			CS_0024_003C_003E8__locals4.onComplete?.Invoke();
		});
	}

	public override Transform ACKIPDKCAHD()
	{
		return NMFLFPKFLJN.DIBKJFPOFMK;
	}

	[CompilerGenerated]
	private void ADPGHAKNOOF()
	{
		NMFLFPKFLJN.HNKECINPBGN.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	public override Transform IGPGPFPFPKL()
	{
		return NMFLFPKFLJN.IIOABMACGMK;
	}

	public override Animator HLAGFBCMFPI()
	{
		return NMFLFPKFLJN.LBCCGLOHPAA;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		NMFLFPKFLJN.IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}
}
