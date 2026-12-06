using System.Collections.Generic;
using IWanna;

public class JALNGJCIDDI : IDEGBFGGJLH
{
	public static JALNGJCIDDI IMEHFOJFKKB;

	private bool BFHPNFMMFLN;

	private HashSet<PlatformMover> ILFDJFOMAAH = new HashSet<PlatformMover>();

	private HashSet<LocomotionBehaviour> LNMHCEKMCMD = new HashSet<LocomotionBehaviour>();

	public bool BJOCDONIKOC
	{
		get
		{
			if (!BFHPNFMMFLN && !IWannaPauseMask.GHPELHCOMMC)
			{
				return HHOCJFLHOLM.CMKHHKKCLCF();
			}
			return true;
		}
	}

	public void KJPBHKCIJIE(LocomotionBehaviour FKEJAJANJBN)
	{
		LNMHCEKMCMD.Add(FKEJAJANJBN);
	}

	public override void FANBMNGPLKC(bool MPPODPFAKAE)
	{
		BFHPNFMMFLN = MPPODPFAKAE;
	}

	public override void CCBJPKCINHA()
	{
		if (BJOCDONIKOC)
		{
			return;
		}
		foreach (LocomotionBehaviour item in LNMHCEKMCMD)
		{
			item.LIDGOACODOI();
		}
		foreach (LocomotionBehaviour item2 in LNMHCEKMCMD)
		{
			item2.HGCADPBMBFB();
		}
		foreach (PlatformMover item3 in ILFDJFOMAAH)
		{
			item3.MIJIAMFGIAD();
		}
		foreach (LocomotionBehaviour item4 in LNMHCEKMCMD)
		{
			item4.JHDJKMEAENM();
		}
		foreach (LocomotionBehaviour item5 in LNMHCEKMCMD)
		{
			item5.CANCIJEFKFB();
		}
		foreach (PlatformMover item6 in ILFDJFOMAAH)
		{
			item6.CECKBGDJDJB();
		}
	}

	public void DCLALOAHJFC(LocomotionBehaviour LBNFCBEIAMH)
	{
		LNMHCEKMCMD.Remove(LBNFCBEIAMH);
	}

	public override bool GABIINNFGKN()
	{
		return BJOCDONIKOC;
	}

	public override void FKBEHNIDJED()
	{
		IMEHFOJFKKB = null;
	}

	public void FLLCAJOPEPM(PlatformMover CENCNBIBEKN)
	{
		ILFDJFOMAAH.Add(CENCNBIBEKN);
	}

	public override void BECDHHLDAPL()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xC0*/;
	}

	public override void OKLKJLAPMGP()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xC0*/;
	}

	public override void LPGHBBNLIFA()
	{
		IMEHFOJFKKB = this;
	}

	public void FALILLHCGEP(PlatformMover CENCNBIBEKN)
	{
		ILFDJFOMAAH.Remove(CENCNBIBEKN);
	}
}
