using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ProtoCsmsg;
using UnityEngine;

public class FKMDMJMFIOE : NPJHBDMNFLC
{
	[CompilerGenerated]
	private readonly uint JCHJJBHKMOC__BackingField;

	[CompilerGenerated]
	private readonly uint HGFMAMGHJKN__BackingField;

	[CompilerGenerated]
	private readonly uint GACEAMKIABF__BackingField;

	public HashSet<uint> GAAIMJEEBDD = new HashSet<uint>();

	public uint PHFCPKNENHD
	{
		[CompilerGenerated]
		get
		{
			return JCHJJBHKMOC__BackingField;
		}
	}

	public uint KPHCPDGPJBC
	{
		[CompilerGenerated]
		get
		{
			return HGFMAMGHJKN__BackingField;
		}
	}

	public uint LMCKFHOGJDO
	{
		[CompilerGenerated]
		get
		{
			return GACEAMKIABF__BackingField;
		}
	}

	public FKMDMJMFIOE(Camera NKAPEHMHMDB, HNOIJIAPLAD DMLAAAJAFLL, OEOEHHODOMN IAFDJEGAPCB)
		: base(NKAPEHMHMDB, DMLAAAJAFLL, IAFDJEGAPCB)
	{
		StageOther stageOther = (StageOther)IAFDJEGAPCB.JOKJKBCBJAG("StageOther");
		if (stageOther.EndlessTower == null)
		{
			return;
		}
		JCHJJBHKMOC__BackingField = stageOther.EndlessTower.PHFCPKNENHD;
		HGFMAMGHJKN__BackingField = stageOther.EndlessTower.KPHCPDGPJBC;
		IONLBPFBHCB dataById = LKPKEOCIFAI.BKAONBFOOPJ.GetDataById(KPHCPDGPJBC);
		if (dataById == null)
		{
			return;
		}
		GACEAMKIABF__BackingField = dataById.BIHHIMKLKGC.KBPCOLMMOPB();
		PPJAGEJCPIF dataById2 = LKPKEOCIFAI.NKBOAIBGBND.GetDataById(LMCKFHOGJDO);
		if (dataById2 == null)
		{
			return;
		}
		foreach (uint item in dataById2.IDHGHNBOIFI)
		{
			if (HOMJKCMHFCE.LCKCNCHCODK(item, HOMJKCMHFCE.AMIMOHLAOML.EventEndlessTower) && LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(item, ignoreEmpty: true) != null)
			{
				GAAIMJEEBDD.Add(item);
			}
		}
	}
}
