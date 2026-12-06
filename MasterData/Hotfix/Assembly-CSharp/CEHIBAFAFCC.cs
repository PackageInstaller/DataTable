using System.Collections.Generic;
using System.Runtime.CompilerServices;
using LogEngine;
using UnityEngine;

public class CEHIBAFAFCC
{
	private LODGroup HJNGBAFOIOH;

	private LOD[] KAODLOOPOGN;

	private Renderer[][] KJCJHIONKGC;

	private MeshFilter[][] CMDJLHECNOO;

	private uint[] AHNBMEKMCGA;

	private int NOFPCLPJDIC;

	[CompilerGenerated]
	private int DNOCAHGEFDB__BackingField;

	[CompilerGenerated]
	private int OGHKDHKFCLH__BackingField;

	private HashSet<int> GBKKAJBFKEC;

	public int NCAAEIKKOAM
	{
		[CompilerGenerated]
		get
		{
			return DNOCAHGEFDB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DNOCAHGEFDB__BackingField = value;
		}
	}

	public int IKAFHDIOIML
	{
		[CompilerGenerated]
		get
		{
			return OGHKDHKFCLH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OGHKDHKFCLH__BackingField = value;
		}
	}

	private bool NJBKEPIKEHL(int JJDBINEHHEK, out Renderer[] AJIMMKEHFMD)
	{
		if (JJDBINEHHEK >= KJCJHIONKGC.Length || JJDBINEHHEK < 0)
		{
			AJIMMKEHFMD = null;
			return false;
		}
		if (KJCJHIONKGC[JJDBINEHHEK] == null)
		{
			AJIMMKEHFMD = null;
			return false;
		}
		AJIMMKEHFMD = KJCJHIONKGC[JJDBINEHHEK];
		return true;
	}

	public bool PAKBDCKFALH(out int JJDBINEHHEK)
	{
		if (KJCJHIONKGC == null)
		{
			JJDBINEHHEK = -1;
			return false;
		}
		for (int i = 0; i < KJCJHIONKGC.Length; i++)
		{
			if (KJCJHIONKGC[i].Length != 0 && KJCJHIONKGC[i][0].isVisible)
			{
				JJDBINEHHEK = i;
				return true;
			}
		}
		JJDBINEHHEK = -1;
		return false;
	}

	public void NKNEIOMHCII(LODGroup NKCDNCONPIG, uint[] AHNBMEKMCGA)
	{
		HJNGBAFOIOH = NKCDNCONPIG;
		if (null == HJNGBAFOIOH)
		{
			Debug.LogError("GF2LODRecord lODGroup is null");
			return;
		}
		KAODLOOPOGN = HJNGBAFOIOH.GetLODs();
		NOFPCLPJDIC = KAODLOOPOGN?.Length ?? 0;
		KJCJHIONKGC = new Renderer[NOFPCLPJDIC][];
		GBKKAJBFKEC = new HashSet<int>();
		CMDJLHECNOO = new MeshFilter[NOFPCLPJDIC][];
		IKAFHDIOIML = 99;
		NCAAEIKKOAM = NOFPCLPJDIC - 1;
		this.AHNBMEKMCGA = AHNBMEKMCGA;
		if (NOFPCLPJDIC <= 0)
		{
			IKAFHDIOIML = 0;
			return;
		}
		for (int i = 0; i < NOFPCLPJDIC; i++)
		{
			KJCJHIONKGC[i] = KAODLOOPOGN[i].renderers;
			Renderer[] array = KJCJHIONKGC[i];
			_ = array?.Length;
			CMDJLHECNOO[i] = new MeshFilter[KJCJHIONKGC[i].Length];
			if (i < IKAFHDIOIML && AJOGPJBNLNB(i, out var _))
			{
				IKAFHDIOIML = i;
			}
			IKAFHDIOIML = Mathf.Min(NCAAEIKKOAM, IKAFHDIOIML);
			if (array == null)
			{
				continue;
			}
			for (int j = 0; j < array.Length; j++)
			{
				MeshFilter component = array[j].GetComponent<MeshFilter>();
				if (!(null == component))
				{
					CMDJLHECNOO[i][j] = component;
					if (null != component.sharedMesh)
					{
						GBKKAJBFKEC.Add(i);
					}
				}
			}
		}
	}

	public bool AJOGPJBNLNB(int JJDBINEHHEK, out string LJOKKHADJFE)
	{
		if (AHNBMEKMCGA == null || JJDBINEHHEK < 0)
		{
			LJOKKHADJFE = string.Empty;
			return false;
		}
		if (JJDBINEHHEK >= AHNBMEKMCGA.Length)
		{
			LJOKKHADJFE = string.Empty;
			return false;
		}
		uint jJLFFNNKIIO = AHNBMEKMCGA[JJDBINEHHEK];
		if (!LodAssetsConfig.EDDMFMPOKID().GMEGHCMIGMJ(jJLFFNNKIIO, out LJOKKHADJFE))
		{
			LJOKKHADJFE = string.Empty;
			return false;
		}
		if (string.IsNullOrWhiteSpace(LJOKKHADJFE))
		{
			LJOKKHADJFE = string.Empty;
			return false;
		}
		return true;
	}

	public void EOPIAGMEIOG(int JJDBINEHHEK, Mesh[] JIHFNBLNBNC)
	{
		if (JJDBINEHHEK > NCAAEIKKOAM || JJDBINEHHEK < 0)
		{
			LoggerHelper.Error($"GF2LODRecord SetLodMesh level input = {JJDBINEHHEK} error range = 0 - {NCAAEIKKOAM} ");
			return;
		}
		if (KJCJHIONKGC == null || CMDJLHECNOO == null)
		{
			LoggerHelper.Error($"GF2LODRecord SetLodMesh lodMeshFilters = {CMDJLHECNOO} rendererLods =  {KJCJHIONKGC} please do Steup? ");
			return;
		}
		Renderer[] array = KJCJHIONKGC[JJDBINEHHEK];
		MeshFilter[] array2 = CMDJLHECNOO[JJDBINEHHEK];
		if (array == null || array2 == null)
		{
			return;
		}
		if (JIHFNBLNBNC == null || JIHFNBLNBNC.Length == 0)
		{
			for (int i = 0; i < array2.Length; i++)
			{
				if (!(null == array2[i]))
				{
					array2[i].sharedMesh = null;
				}
			}
			return;
		}
		if (array.Length != JIHFNBLNBNC.Length)
		{
			LoggerHelper.Error("GF2LODRecord SetLodMesh renderers.Length != mesh.Length");
			return;
		}
		for (int j = 0; j < JIHFNBLNBNC.Length; j++)
		{
			if (!(null == array2[j]))
			{
				array2[j].sharedMesh = JIHFNBLNBNC[j];
			}
		}
	}

	public CEHIBAFAFCC()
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

	public bool DGMNJKKCKJK(int JJDBINEHHEK)
	{
		return !GBKKAJBFKEC.Contains(JJDBINEHHEK);
	}

	public bool NKCMFMOLAIG(int JJDBINEHHEK, out int CLNHKOKMOEG)
	{
		int i = Mathf.Clamp(JJDBINEHHEK, 0, NOFPCLPJDIC - 1);
		for (int num = NOFPCLPJDIC - 1; i <= num; i++)
		{
			if (NJBKEPIKEHL(i, out var _))
			{
				CLNHKOKMOEG = i;
				return true;
			}
			if (AJOGPJBNLNB(i, out var _))
			{
				CLNHKOKMOEG = i;
				return true;
			}
		}
		CLNHKOKMOEG = -1;
		return false;
	}

	public bool EGKNFFDBONB(out int CLNHKOKMOEG)
	{
		int i = 0;
		for (int num = NOFPCLPJDIC - 1; i <= num; i++)
		{
			if (NJBKEPIKEHL(i, out var _))
			{
				CLNHKOKMOEG = i;
				return true;
			}
		}
		CLNHKOKMOEG = -1;
		return false;
	}

	public void EBEDELEHHII(int EMLOIBEIPCN, int JCHEAACMAGN)
	{
		int num = Mathf.Clamp(EMLOIBEIPCN, IKAFHDIOIML, NCAAEIKKOAM);
		if (!NJBKEPIKEHL(JCHEAACMAGN, out var AJIMMKEHFMD))
		{
			LoggerHelper.Error($"SetLodRenders 无法找到对于的 renderLevel{JCHEAACMAGN}");
			return;
		}
		KAODLOOPOGN[num].renderers = AJIMMKEHFMD;
		HJNGBAFOIOH.SetLODs(KAODLOOPOGN);
	}
}
