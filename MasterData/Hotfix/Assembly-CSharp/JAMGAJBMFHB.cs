using System.Runtime.CompilerServices;
using ProtoCsmsg;
using UnityEngine;

public class JAMGAJBMFHB : NIEPFPNHMBO
{
	[CompilerGenerated]
	private readonly uint KBJKMABMGCE__BackingField;

	[CompilerGenerated]
	private readonly uint LLBGJIOFMHJ__BackingField;

	public uint OMPKIALFHKL
	{
		[CompilerGenerated]
		get
		{
			return KBJKMABMGCE__BackingField;
		}
	}

	public uint IKFEJIEOGIP
	{
		[CompilerGenerated]
		get
		{
			return LLBGJIOFMHJ__BackingField;
		}
	}

	public JAMGAJBMFHB(Camera NKAPEHMHMDB, HNOIJIAPLAD DMLAAAJAFLL, OEOEHHODOMN IAFDJEGAPCB)
		: base(NKAPEHMHMDB, DMLAAAJAFLL, IAFDJEGAPCB)
	{
		AKBBDBGCBGD = IAFDJEGAPCB.CBPPBBIJIFP<StageOther>("StageOther");
		if (AKBBDBGCBGD != null && AKBBDBGCBGD.Together != null)
		{
			KBJKMABMGCE__BackingField = AKBBDBGCBGD.Together.OMPKIALFHKL;
			LLBGJIOFMHJ__BackingField = AKBBDBGCBGD.Together.IKFEJIEOGIP;
		}
		else
		{
			Debug.LogError("TogetherBattleStage StageData Error");
		}
	}
}
