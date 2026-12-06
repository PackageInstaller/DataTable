using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class JGMDPBACENB : NPJHBDMNFLC
{
	[CompilerGenerated]
	private uint NMFPCAEEIAF__BackingField;

	[CompilerGenerated]
	private uint DKOBJKHPGDK__BackingField;

	[CompilerGenerated]
	private uint EKFBBFLJNKA__BackingField;

	public uint DONIJOKCEHD
	{
		[CompilerGenerated]
		get
		{
			return NMFPCAEEIAF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NMFPCAEEIAF__BackingField = value;
		}
	}

	public uint JJDBINEHHEK
	{
		[CompilerGenerated]
		get
		{
			return DKOBJKHPGDK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DKOBJKHPGDK__BackingField = value;
		}
	}

	public uint MLEEBIJAMKI
	{
		[CompilerGenerated]
		get
		{
			return EKFBBFLJNKA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			EKFBBFLJNKA__BackingField = value;
		}
	}

	protected override void JEECCCJOABN(Action LBMGENDDBAI)
	{
		base.JEECCCJOABN(LBMGENDDBAI);
		Singleton<APJIDFBGOHG>.Instance.EPFKEMMFLII(IPJEBGDPLAL.MythicStage);
	}

	public JGMDPBACENB(Camera NKAPEHMHMDB, HNOIJIAPLAD DMLAAAJAFLL, OEOEHHODOMN IAFDJEGAPCB)
		: base(NKAPEHMHMDB, DMLAAAJAFLL, IAFDJEGAPCB)
	{
		uint[] array = IAFDJEGAPCB.CBPPBBIJIFP<uint[]>("SceneParams");
		DONIJOKCEHD = array[0];
		JJDBINEHHEK = array[1];
		MLEEBIJAMKI = array[2];
	}

	protected override void IHNICLNKPGL()
	{
		Singleton<MFLIDGNAOFD>.Instance.BAHDLOMHKOF(DONIJOKCEHD, JJDBINEHHEK, MLEEBIJAMKI, PLIAKPIMEOB.IHCHOJFOAAJ);
	}
}
