using GPUGrass;
using LogEngine;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class JIGFEFMMCMJ
{
	public OIBNHEMDJIN ABHEFDADAMO;

	public GrassDistribution PANICNLFIIM;

	public float[] GLFPGEIDAMP = new float[3] { 20f, 40f, 60f };

	public bool APJJLPGFMAG;

	public bool BPGFADAPGJD;

	public IGMAPNPPCDK CHAHDINNPII;

	public bool BNOPKDNNFDN;

	public const float EODLLPLAJEN = 40f;

	public bool PIGEEBOOFGM;

	private JHAGPJPBLPJ MFKFOFGANOO;

	private static JIGFEFMMCMJ HIBKCGELMJI;

	public static JIGFEFMMCMJ IMEHFOJFKKB => HIBKCGELMJI ?? (HIBKCGELMJI = new JIGFEFMMCMJ());

	public void PEBMLFCJLJI(bool IMBDBDFDNLH)
	{
		if (MFKFOFGANOO is MPAJDPDLEAA)
		{
			MFKFOFGANOO.FDPNCJNJNAN = IMBDBDFDNLH;
		}
	}

	public void NDIIMENPJHD(bool IMBDBDFDNLH)
	{
		MFKFOFGANOO?.NDIIMENPJHD(IMBDBDFDNLH);
	}

	public void CAMDKJIOEAH(uint FODFCDFMHCG, bool IMBDBDFDNLH)
	{
		MFKFOFGANOO?.CAMDKJIOEAH(FODFCDFMHCG, IMBDBDFDNLH);
	}

	public void GKJFLLLGLLG()
	{
		if (PANICNLFIIM != null)
		{
			for (int i = 0; i < PANICNLFIIM.grassSpheres.Length; i++)
			{
				CAMDKJIOEAH(PANICNLFIIM.grassSpheres[i].guid, IMBDBDFDNLH: true);
			}
		}
	}

	public void OGKLMDDFHCK()
	{
		if (PANICNLFIIM != null)
		{
			for (int i = 0; i < PANICNLFIIM.grassSpheres.Length; i++)
			{
				CAMDKJIOEAH(PANICNLFIIM.grassSpheres[i].guid, IMBDBDFDNLH: false);
			}
		}
	}

	public bool NPJJCGENOKO(Vector3 NMKNAJPAIIM, float OOHKOLFPJDB, float OLIMBPEFBFO, out bool AHFKBCLPINB)
	{
		AHFKBCLPINB = false;
		if (MFKFOFGANOO == null || PANICNLFIIM == null)
		{
			return false;
		}
		return MFKFOFGANOO.NPJJCGENOKO(NMKNAJPAIIM, OOHKOLFPJDB, OLIMBPEFBFO, out AHFKBCLPINB);
	}

	public void DGFCIHCNDKP(CommandBuffer FJIJPJEHALB, ref LightData BDKODIABLEF, CommandBuffer KOHBJNGOPDD = null)
	{
		MFKFOFGANOO?.DGFCIHCNDKP(FJIJPJEHALB, ref BDKODIABLEF, KOHBJNGOPDD);
	}

	public void NKNEIOMHCII(Camera NKAPEHMHMDB)
	{
		MFKFOFGANOO?.GCOIBHGFMOC();
		MFKFOFGANOO = null;
		switch (ABHEFDADAMO)
		{
		case OIBNHEMDJIN.DrawInstanced:
			MFKFOFGANOO = new MPAJDPDLEAA();
			MFKFOFGANOO.NKNEIOMHCII(NKAPEHMHMDB);
			break;
		case OIBNHEMDJIN.DrawInstancedIndirect:
			LoggerHelper.Error("Draw indirect 未实现！");
			break;
		}
	}

	public void OONPKLNIDAK()
	{
		MFKFOFGANOO?.GCOIBHGFMOC();
		MFKFOFGANOO = null;
		HIBKCGELMJI = null;
		if (PANICNLFIIM != null)
		{
			CKABOMNFOLJ.DEAGFOOGAHP(PANICNLFIIM);
		}
		PANICNLFIIM = null;
	}

	public void NNDKGGNAOCK()
	{
		MFKFOFGANOO?.NNDKGGNAOCK();
	}

	public void Update()
	{
		MFKFOFGANOO?.Update();
	}
}
