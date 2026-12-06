using DynamicWorld;
using UnityEngine;

internal sealed class GNNICKPNGNH
{
	public readonly IKNOCIGCPDI JHCHFBNDCNJ;

	public readonly bool NBIJBKOMFGL;

	public readonly float GFFJKPAPJAK;

	public readonly float KBFDCFCHKLN;

	public readonly Vector3 HOKHDHMFFCO;

	public readonly bool KEPLAMEMACC;

	public readonly bool ILNHCKCICPP;

	public readonly float GICNOJOIDDF;

	public NEGGPDNKCKO APDEAGJFCDI;

	public JFNMGCDPOKC DLNKEJMMKKI;

	public bool IKOGNMIFGAG;

	public int GMMDDKGEFAI;

	public float OOPCDMFNNIE;

	public int BLNDDMAJEJN;

	public int GPJBHCADNLE;

	public GNNICKPNGNH(IKNOCIGCPDI OEOKDLCHBEC, PCHOFADHCDA OHOBGIGFMNL)
	{
		JHCHFBNDCNJ = OEOKDLCHBEC;
		Bounds bounds = OEOKDLCHBEC.AJCECMHHPDG.bounds;
		GFFJKPAPJAK = Mathf.Max(bounds.size.x, bounds.size.y, bounds.size.z);
		KBFDCFCHKLN = bounds.size.sqrMagnitude;
		HOKHDHMFFCO = bounds.center + OEOKDLCHBEC.NGGJIPMKALB;
		ILNHCKCICPP = KCLIFHPKBBN.HBHCCIPHPHH(OEOKDLCHBEC.AJCECMHHPDG.name, out GICNOJOIDDF);
		NBIJBKOMFGL = !ILNHCKCICPP && PGLPGPMDKKI(OEOKDLCHBEC.AJCECMHHPDG, GFFJKPAPJAK, OHOBGIGFMNL);
		KEPLAMEMACC = !ILNHCKCICPP && GFFJKPAPJAK >= OHOBGIGFMNL.NMMDHEDLJOM;
		APDEAGJFCDI = NEGGPDNKCKO.Dormant;
		DLNKEJMMKKI = JFNMGCDPOKC.None;
		GMMDDKGEFAI = (ILNHCKCICPP ? 2 : 0);
	}

	private static bool PGLPGPMDKKI(DynamicWorldSceneObject AJCECMHHPDG, float IADGGKHOIFD, PCHOFADHCDA OHOBGIGFMNL)
	{
		if (AJCECMHHPDG.loadingLayer == DKIJFADNHCH.Structure)
		{
			return IADGGKHOIFD >= OHOBGIGFMNL.BJBJHIPFHJO;
		}
		EIAOKMNMOJK resourceType = AJCECMHHPDG.resourceType;
		if ((uint)(resourceType - 1) <= 1u || resourceType == EIAOKMNMOJK.Floor)
		{
			return true;
		}
		return IADGGKHOIFD >= OHOBGIGFMNL.OOFDJCCMBPG;
	}
}
