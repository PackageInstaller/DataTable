using System.Collections.Generic;
using GPUGrass;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public abstract class JHAGPJPBLPJ
{
	protected HashSet<uint> GBIDDOBNHME = new HashSet<uint>();

	protected bool LJOLBKMABPO = true;

	public bool FDPNCJNJNAN;

	protected GrassDistribution PANICNLFIIM => JIGFEFMMCMJ.IMEHFOJFKKB.PANICNLFIIM;

	protected float[] GLFPGEIDAMP => JIGFEFMMCMJ.IMEHFOJFKKB.GLFPGEIDAMP;

	protected bool APJJLPGFMAG => JIGFEFMMCMJ.IMEHFOJFKKB.APJJLPGFMAG;

	protected bool BPGFADAPGJD => JIGFEFMMCMJ.IMEHFOJFKKB.BPGFADAPGJD;

	protected IGMAPNPPCDK CHAHDINNPII => JIGFEFMMCMJ.IMEHFOJFKKB.CHAHDINNPII;

	public virtual bool NPJJCGENOKO(Vector3 NMKNAJPAIIM, float OOHKOLFPJDB, float OLIMBPEFBFO, out bool AHFKBCLPINB)
	{
		AHFKBCLPINB = false;
		return false;
	}

	public virtual void NNDKGGNAOCK()
	{
	}

	protected virtual bool EPBLAJOOPKJ(GrassSphere ANFJOHIBABB)
	{
		if (LJOLBKMABPO)
		{
			if (FDPNCJNJNAN)
			{
				return GBIDDOBNHME.Contains(ANFJOHIBABB.guid);
			}
			return true;
		}
		return false;
	}

	public virtual void NKNEIOMHCII(Camera NKAPEHMHMDB)
	{
	}

	public virtual void NDIIMENPJHD(bool IMBDBDFDNLH)
	{
		LJOLBKMABPO = IMBDBDFDNLH;
	}

	public virtual void DGFCIHCNDKP(CommandBuffer FJIJPJEHALB, ref LightData BDKODIABLEF, CommandBuffer IELOLPFABPD = null)
	{
	}

	public virtual void GCOIBHGFMOC()
	{
	}

	public virtual void CAMDKJIOEAH(uint FODFCDFMHCG, bool IMBDBDFDNLH)
	{
		if (IMBDBDFDNLH)
		{
			GBIDDOBNHME.Add(FODFCDFMHCG);
		}
		else
		{
			GBIDDOBNHME.Remove(FODFCDFMHCG);
		}
	}

	public virtual void Update()
	{
	}
}
