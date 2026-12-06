using System;
using System.Collections.Generic;
using SkillTimeline;
using UnityEngine.Playables;

public class JIEABCKHKCH : BJNEEGGJKNG, FHEAPIMMDMC
{
	private OODIILLDDNF[] FDAILNGPDEG = new OODIILLDDNF[1];

	private DAEAPCAOIMC JEDMEHGEMGP;

	private JCGPHBLLCNC OKABHALPENO;

	public override IReadOnlyList<BFMOFAPDGPC> IIEHALINBPN => FDAILNGPDEG;

	public bool OHGADCLNHAD => JEDMEHGEMGP.AKFBPHIKGDJ.IsDamageDivide;

	public double FJGEBJEBPJG
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0x78*/;
		}
	}

	public bool NOGLJMFNOCE
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public override bool MFKHJAFHJLE => JEDMEHGEMGP.AKFBPHIKGDJ.IgnorePause;

	protected override void JAEBAIJIJNN(double KHKEMDLALPD, float PHLIBECGKMO)
	{
		base.JAEBAIJIJNN(KHKEMDLALPD, PHLIBECGKMO);
		OKABHALPENO?.Update();
		OKABHALPENO?.CAHHANAPPPC((float)KHKEMDLALPD);
	}

	private bool JPGGJIDOMLD(IKCHAJCEOOO NAEMNHBEEAM)
	{
		GDEKFHEBPLB dMLAAAJAFLL = IMEHFOJFKKB.HMCIPCHCCCH;
		BuffTierCondition buffTierCondition = JEDMEHGEMGP.NHNGDLOBMPM;
		if (!IMEHFOJFKKB.ABEJGPBLGOF.GPKHBCJMCAF(dMLAAAJAFLL, buffTierCondition, NAEMNHBEEAM))
		{
			return false;
		}
		return true;
	}

	private void KGBCPENHEFJ(IKCHAJCEOOO NAEMNHBEEAM)
	{
		int num = ((JEDMEHGEMGP.AKFBPHIKGDJ.BirthTiming == JECEHEFJDCF.RandomTime) ? JEDMEHGEMGP.AKFBPHIKGDJ.RandomBirthTimeCount : 0);
		if (num > 0)
		{
			num = new Random().Next(1, num);
		}
		OODIILLDDNF jMKHLOFFJFJ = FDAILNGPDEG[0];
		if (JEDMEHGEMGP.AKFBPHIKGDJ.IsManaged)
		{
			OKABHALPENO = new DMDMDNIJBOI(IMEHFOJFKKB, this, JEDMEHGEMGP.AKFBPHIKGDJ, (float)GKAJGGPDEPI, NAEMNHBEEAM, jMKHLOFFJFJ, PDIGEBOOBDJ, num);
		}
		else
		{
			OKABHALPENO = new FENFJNLAJKL(IMEHFOJFKKB, this, JEDMEHGEMGP.AKFBPHIKGDJ, (float)GKAJGGPDEPI, NAEMNHBEEAM, jMKHLOFFJFJ, PDIGEBOOBDJ, num);
		}
	}

	protected override void FDBKEEIEEFO(double KHKEMDLALPD, float PHLIBECGKMO)
	{
		base.FDBKEEIEEFO(KHKEMDLALPD, PHLIBECGKMO);
		OKABHALPENO?.PADJHECFOCO();
	}

	public override void OnBehaviourPause(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
		OKABHALPENO?.ABIHDILIDPE();
	}

	protected override void MHEEICBDOEE()
	{
		JIFJCJHEIFG();
		base.MHEEICBDOEE();
	}

	protected override void KFNPOBNBJGA(double KHKEMDLALPD, float PHLIBECGKMO)
	{
		base.KFNPOBNBJGA(KHKEMDLALPD, PHLIBECGKMO);
		OKABHALPENO?.BNMIMODLHDJ();
		OKABHALPENO?.CAHHANAPPPC((float)KHKEMDLALPD);
	}

	public override void GMEIEHPGMKC()
	{
		base.GMEIEHPGMKC();
		AFICOLPKIBC();
		OKABHALPENO?.GMEIEHPGMKC();
	}

	protected override void CAMJNPBGFDO(double KHKEMDLALPD, float PHLIBECGKMO)
	{
		base.CAMJNPBGFDO(KHKEMDLALPD, PHLIBECGKMO);
		OKABHALPENO?.OFCHJEBIIKP();
	}

	private void HPEBNBPBFKN()
	{
		bool isDamageDivide = JEDMEHGEMGP.AKFBPHIKGDJ.IsDamageDivide;
		OODIILLDDNF oODIILLDDNF = new OODIILLDDNF
		{
			DGOPIJBKFHA = isDamageDivide
		};
		if (!IMEHFOJFKKB.HMCIPCHCCCH.BOJLBCHGMBD)
		{
			oODIILLDDNF.AEBGIGLHENM = IMEHFOJFKKB.HMCIPCHCCCH.MEPGNAHLAMK.GPNEDNDNELJ;
			oODIILLDDNF.EKOGLCCPAPK = IMEHFOJFKKB.HMCIPCHCCCH.MFEOIDBFDDN.EKOGLCCPAPK;
		}
		FDAILNGPDEG[0] = oODIILLDDNF;
	}

	private IKCHAJCEOOO JOIDHDMLHHC()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ == /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0002: ldarg 192 (out-of-bounds)*/)
			{
				_ = /*Error near IL_0007: Stack underflow*/- /*Error near IL_0007: Stack underflow*/;
				_ = 2;
				/*Error near IL_0008: Unknown opcode: 0xC8*/;
			}
			/*Error near IL_003c: stloc 55 (out-of-bounds)*/;
			_ = 7;
			/*Error near IL_003f: ldarg 1 (out-of-bounds)*/;
			/*Error near IL_0040: Unknown opcode: 0xC4*/;
		}
		if (/*Error near IL_0023: Stack underflow*/ == /*Error near IL_0023: Stack underflow*/)
		{
			_ = /*Error near IL_0024: Stack underflow*/* /*Error near IL_0024: Stack underflow*/;
			_ = 8;
			/*Error near IL_0025: Unknown opcode: 0xC4*/;
		}
		if (/*Error near IL_0067: Stack underflow*/ != /*Error near IL_0067: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	public override void ENMHGBMHIGA()
	{
		base.ENMHGBMHIGA();
		JEDMEHGEMGP = PDIGEBOOBDJ as DAEAPCAOIMC;
		if (JEDMEHGEMGP != null)
		{
			CCOLOLDGBOJ();
		}
	}

	public override void CBBMKKMGCCE()
	{
		JIFJCJHEIFG();
		base.CBBMKKMGCCE();
	}

	private void JIFJCJHEIFG()
	{
		if (OKABHALPENO != null)
		{
			OKABHALPENO.GCOIBHGFMOC();
			OKABHALPENO = null;
		}
	}

	private void CCOLOLDGBOJ()
	{
		if (JEDMEHGEMGP.JIBEEHHLKDE)
		{
			FDAILNGPDEG[0] = new OODIILLDDNF
			{
				DGOPIJBKFHA = false
			};
			return;
		}
		IKCHAJCEOOO nAEMNHBEEAM = JOIDHDMLHHC();
		if (!JPGGJIDOMLD(nAEMNHBEEAM))
		{
			FDAILNGPDEG[0] = new OODIILLDDNF
			{
				DGOPIJBKFHA = false
			};
			OKABHALPENO = null;
		}
		else
		{
			HPEBNBPBFKN();
			KGBCPENHEFJ(nAEMNHBEEAM);
		}
	}

	private void AFICOLPKIBC()
	{
		if (JEDMEHGEMGP.JIBEEHHLKDE)
		{
			IKCHAJCEOOO nAEMNHBEEAM = JOIDHDMLHHC();
			if (!JPGGJIDOMLD(nAEMNHBEEAM))
			{
				OKABHALPENO = null;
			}
			else
			{
				KGBCPENHEFJ(nAEMNHBEEAM);
			}
		}
	}

	public override void OnBehaviourPlay(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
		OKABHALPENO?.HKLAKNGBJHP();
	}
}
