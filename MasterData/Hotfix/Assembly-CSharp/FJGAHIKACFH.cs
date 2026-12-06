using System.Runtime.CompilerServices;
using CommonFrameWork;
using FireLineOut.Logic;
using UnityEngine;

public class FJGAHIKACFH : JMKLFMHKNJN, JGJBDCBPIIK
{
	[CompilerGenerated]
	private readonly string PFEEELPHPCF__BackingField;

	[CompilerGenerated]
	private Rigidbody BDDOFCIBIDB__BackingField;

	[CompilerGenerated]
	private SphereCollider KOCGNAFHNLK__BackingField;

	[CompilerGenerated]
	private int EEHILFMHHOH__BackingField;

	private float KMFNIOKKHED;

	private float DNFPLPJENID;

	private bool OCKAHIHADPI;

	private bool EMPDMOOGNPH;

	private bool AEOHFJKCBAE;

	public override JNJPLOALDLK AFBJKPILLPH
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ == /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	public override string MLKAKGIKFBM
	{
		[CompilerGenerated]
		get
		{
			return PFEEELPHPCF__BackingField;
		}
	}

	public Rigidbody FAPNIPODGDB
	{
		[CompilerGenerated]
		get
		{
			return BDDOFCIBIDB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BDDOFCIBIDB__BackingField = value;
		}
	}

	public SphereCollider NIBNOIDMJOB
	{
		[CompilerGenerated]
		get
		{
			return KOCGNAFHNLK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KOCGNAFHNLK__BackingField = value;
		}
	}

	public int BJHIGAPDGBP
	{
		[CompilerGenerated]
		get
		{
			return EEHILFMHHOH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EEHILFMHHOH__BackingField = value;
		}
	}

	public void OKLKJLAPMGP(float PBJNMIALFIJ, float AOBPMBEANDC)
	{
		KMFNIOKKHED += PBJNMIALFIJ;
		if (KMFNIOKKHED >= DNFPLPJENID)
		{
			Singleton<LLDABKLNGOM>.Instance.PPBOFMPEBEC().AEEMPLIHBHA(this);
		}
	}

	public override void AHPPCKAIMPI(Transform PPJGFEAOAKE)
	{
		base.AHPPCKAIMPI(PPJGFEAOAKE);
		FAPNIPODGDB = PPJGFEAOAKE.GetComponentInChildren<Rigidbody>();
		FAPNIPODGDB.isKinematic = !EMPDMOOGNPH && !AEOHFJKCBAE;
		NIBNOIDMJOB = PPJGFEAOAKE.GetComponentInChildren<SphereCollider>();
		FAPNIPODGDB.mass = float.MaxValue;
		FAPNIPODGDB.drag = 100f;
		FAPNIPODGDB.angularDrag = 100f;
		if (NIBNOIDMJOB.material == null)
		{
			PhysicMaterial physicMaterial = new PhysicMaterial();
			physicMaterial.dynamicFriction = 0f;
			physicMaterial.staticFriction = 0f;
			physicMaterial.bounciness = 0f;
			NIBNOIDMJOB.material = physicMaterial;
		}
	}

	public override void GGMBBFPLMHH()
	{
		TickManager.IMEHFOJFKKB.BJNEOJNPEPI(this);
		base.GGMBBFPLMHH();
		KMFNIOKKHED = 0f;
	}

	public FJGAHIKACFH()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0002: ldarga 139 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public void CIAEDPEJOJI(JMKLFMHKNJN PIPMAGDMKPF, int IHCHOJFOAAJ, float NEBCDGGKCNO, bool IMCKAAAMJDL, bool INOPOOOCBGL, bool IDJJOIBALHF)
	{
		BAJPKLKHOBA = PIPMAGDMKPF;
		BJHIGAPDGBP = IHCHOJFOAAJ;
		DNFPLPJENID = NEBCDGGKCNO;
		OCKAHIHADPI = IMCKAAAMJDL;
		EMPDMOOGNPH = INOPOOOCBGL;
		AEOHFJKCBAE = IDJJOIBALHF;
		TickManager.IMEHFOJFKKB.DKPIJOFJJNI(this);
	}
}
