using System.Runtime.CompilerServices;
using UnityEngine;

public struct PFCALOHBMDJ
{
	private static readonly PFCALOHBMDJ CKIHOAABLIH;

	[CompilerGenerated]
	private readonly NCNLJOAEJGK NJAFEDCHOOH__BackingField;

	[CompilerGenerated]
	private readonly float GGINJEKFBIC__BackingField;

	[CompilerGenerated]
	private readonly bool GBNCILHLKHK__BackingField;

	[CompilerGenerated]
	private readonly StageSide IIONIPNCIKA__BackingField;

	public static PFCALOHBMDJ KFEPNBEHGIC => CKIHOAABLIH;

	public NCNLJOAEJGK JCMPGFFGENB
	{
		[CompilerGenerated]
		get
		{
			return NJAFEDCHOOH__BackingField;
		}
	}

	public float JPEGBKGMGLP
	{
		[CompilerGenerated]
		get
		{
			return GGINJEKFBIC__BackingField;
		}
	}

	public Vector3 GDOFHAEIDGM => new Vector3(JCMPGFFGENB.DNDDFBCEICN.x, JCMPGFFGENB.DNDDFBCEICN.y + JPEGBKGMGLP, JCMPGFFGENB.DNDDFBCEICN.z);

	public bool LKOOFIFCEFF
	{
		[CompilerGenerated]
		get
		{
			return GBNCILHLKHK__BackingField;
		}
	}

	public StageSide ABJMHMEFHOE
	{
		[CompilerGenerated]
		get
		{
			return IIONIPNCIKA__BackingField;
		}
	}

	public PFCALOHBMDJ(NCNLJOAEJGK AHPBDLGGLLM, KKKHLGEPPEJ PGOMGCJDPLJ, StageSide JHFANBOIACB)
		: this(AHPBDLGGLLM, PGOMGCJDPLJ == KKKHLGEPPEJ.Fly)
	{
		IIONIPNCIKA__BackingField = JHFANBOIACB;
	}

	public PFCALOHBMDJ(NCNLJOAEJGK AHPBDLGGLLM, bool LKOOFIFCEFF)
	{
		NJAFEDCHOOH__BackingField = AHPBDLGGLLM;
		GBNCILHLKHK__BackingField = LKOOFIFCEFF;
		GGINJEKFBIC__BackingField = (LKOOFIFCEFF ? ((float)LKPKEOCIFAI.CAHFMCNKGKL.BOKKFJFHNEK) : 0f);
		IIONIPNCIKA__BackingField = StageSide.NAN;
	}

	static PFCALOHBMDJ()
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public PFCALOHBMDJ(NCNLJOAEJGK AHPBDLGGLLM, KKKHLGEPPEJ PGOMGCJDPLJ)
		: this(AHPBDLGGLLM, PGOMGCJDPLJ == KKKHLGEPPEJ.Fly)
	{
	}
}
