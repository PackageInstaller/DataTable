using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public abstract class AHKCNLENCIO : DODCCLPOMJO
{
	private MLGCBFDMNPA PEIMNEINELE;

	[CompilerGenerated]
	private readonly long IMGDBPFDCLO__BackingField;

	[CompilerGenerated]
	private readonly Dictionary<uint, int> PJLCDCBMEPM__BackingField;

	[CompilerGenerated]
	private readonly PBJEEHCPPDJ INGIJGMDJJI__BackingField;

	private readonly Dictionary<uint, EFHAFGNGNDK> MEPHMIAMCCG = new Dictionary<uint, EFHAFGNGNDK>(9);

	private List<EFHAFGNGNDK> JJMLFLFGCHN = new List<EFHAFGNGNDK>(9);

	public long GPNEDNDNELJ
	{
		[CompilerGenerated]
		get
		{
			return IMGDBPFDCLO__BackingField;
		}
	}

	public Dictionary<uint, int> EBDKAGFKOIL
	{
		[CompilerGenerated]
		get
		{
			return PJLCDCBMEPM__BackingField;
		}
	}

	public PBJEEHCPPDJ PBJEEHCPPDJ
	{
		[CompilerGenerated]
		get
		{
			return INGIJGMDJJI__BackingField;
		}
	}

	public virtual void NPDMGKJOMDO()
	{
		OLKCLBBIMOA();
		KIJFBCKINJC();
	}

	public virtual void GCOIBHGFMOC()
	{
		HOPPMMCFFJM();
	}

	public void OLKCLBBIMOA()
	{
		//Discarded unreachable code: IL_000c, IL_0034, IL_0052, IL_006c, IL_006f
		//IL_0036: Invalid comparison between Unknown and I8
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			return;
		}
		if (/*Error near IL_0056: Stack underflow*/ == /*Error near IL_0056: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_005b: Stack underflow*/ > /*Error near IL_0059: Stack underflow*/- 2.0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((ulong)(/*Error near IL_005c: Stack underflow*/ / /*Error near IL_005c: Stack underflow*/) != 0L)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0067: Stack underflow*/ > /*Error near IL_0065: Stack underflow*/* /*Error near IL_0062: ldloc 118 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = /*Error near IL_0069: Stack underflow*/* 5;
			/*Error near IL_0069: Unknown opcode: 0xEA*/;
		}
	}

	public void BGEOHDGJPOC()
	{
		GCOIBHGFMOC();
	}

	public bool OHILHEBKFLI(uint EBIKBKEKOHI)
	{
		return true;
	}

	public void HOPPMMCFFJM()
	{
		//Discarded unreachable code: IL_000c, IL_0034, IL_0052, IL_006c, IL_006f
		//IL_0036: Invalid comparison between Unknown and I8
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			return;
		}
		if (/*Error near IL_0056: Stack underflow*/ == /*Error near IL_0056: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_005b: Stack underflow*/ > /*Error near IL_0059: Stack underflow*/- 2.0)
		{
			/*Error: Invalid branch target*/;
		}
		if ((ulong)(/*Error near IL_005c: Stack underflow*/ / /*Error near IL_005c: Stack underflow*/) != 0L)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0067: Stack underflow*/ > /*Error near IL_0065: Stack underflow*/* /*Error near IL_0062: ldloc 118 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = /*Error near IL_0069: Stack underflow*/* 5;
			/*Error near IL_0069: Unknown opcode: 0xEA*/;
		}
	}

	public void KIJFBCKINJC()
	{
		string text = "Scene/smog_area";
		if (string.IsNullOrEmpty(text) || EBDKAGFKOIL == null)
		{
			return;
		}
		PJMCJFAEDFP pJMCJFAEDFP = null;
		foreach (KeyValuePair<uint, int> item in EBDKAGFKOIL)
		{
			uint key = item.Key;
			if (pJMCJFAEDFP == null)
			{
				pJMCJFAEDFP = PEIMNEINELE.JINMJKMEGOE.ICELANLPIMM(key);
			}
			EFHAFGNGNDK eFHAFGNGNDK = KHDPGFEPIBA(key, text);
			Vector3 vector = pJMCJFAEDFP.EFNOKNLJFLE(key).DNDDFBCEICN;
			eFHAFGNGNDK.BMPKMJAHGJB = new Vector3(vector.x, vector.y + 0.7f, vector.z);
			eFHAFGNGNDK.OJCMHBFMPAM = Vector3.one;
			MEPHMIAMCCG.Add(key, eFHAFGNGNDK);
		}
	}

	private EFHAFGNGNDK KHDPGFEPIBA(uint MJNKGLHPHBA, string LJOKKHADJFE)
	{
		EFHAFGNGNDK eFHAFGNGNDK = null;
		if (JJMLFLFGCHN.Count > 0)
		{
			eFHAFGNGNDK = JJMLFLFGCHN.get_Item(JJMLFLFGCHN.Count - 1);
			JJMLFLFGCHN.RemoveAt(JJMLFLFGCHN.Count - 1);
		}
		else
		{
			eFHAFGNGNDK = Singleton<INILNBIPACN>.Instance.KHDPGFEPIBA(LJOKKHADJFE);
			eFHAFGNGNDK.PADJHECFOCO();
			eFHAFGNGNDK.BMPKMJAHGJB = PEIMNEINELE.JINMJKMEGOE.EFNOKNLJFLE(MJNKGLHPHBA).DNDDFBCEICN;
		}
		return eFHAFGNGNDK;
	}

	public AHKCNLENCIO(MLGCBFDMNPA LBAGFFMFJLC, long IHCHOJFOAAJ, FEEBKCEFLHH EIGDNKPHKAF)
	{
		PEIMNEINELE = LBAGFFMFJLC;
		IMGDBPFDCLO__BackingField = IHCHOJFOAAJ;
	}
}
