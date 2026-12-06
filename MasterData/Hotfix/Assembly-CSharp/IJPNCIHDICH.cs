using System;
using System.Collections.Generic;
using UnityEngine;

internal sealed class IJPNCIHDICH
{
	private sealed class NGBNGAHMEIJ : IDisposable
	{
		private IJPNCIHDICH JHHEOGBAOCE;

		private readonly int LMPNNOAMICJ;

		public NGBNGAHMEIJ(IJPNCIHDICH DCKCNIDNCDF, int CIKJEHLNBCI)
		{
			JHHEOGBAOCE = DCKCNIDNCDF;
			LMPNNOAMICJ = CIKJEHLNBCI;
		}

		public void Dispose()
		{
			IJPNCIHDICH jHHEOGBAOCE = JHHEOGBAOCE;
			JHHEOGBAOCE = null;
			jHHEOGBAOCE?.BHJPNACMIOC(LMPNNOAMICJ);
		}
	}

	private readonly HLFJFFGAHIC AJEIKDPGGEK;

	private readonly KLEJAKJNEKA DNCPDCJEAIG;

	private readonly Dictionary<Renderer, bool> KFGMCGBEPKK = new Dictionary<Renderer, bool>();

	private int EMNEFPNEOCM;

	private int NDLBEKKJDKM;

	private void NALNDLJMJKN()
	{
		foreach (KeyValuePair<Renderer, bool> item in KFGMCGBEPKK)
		{
			if (item.Key != null)
			{
				item.Key.gameObject.SetActive(item.Value);
			}
		}
		KFGMCGBEPKK.Clear();
	}

	public void CGMFELPHILE(CMHOPOPCEID GIJKGHICFIC)
	{
		if (EMNEFPNEOCM == 0 || !AJEIKDPGGEK.MPLBMOBPADA(out var BPNAMLNEDMJ))
		{
			return;
		}
		KCNCEDAMJII((BPNAMLNEDMJ != null) ? BPNAMLNEDMJ.transform : null);
		IReadOnlyList<Renderer> readOnlyList = GIJKGHICFIC?.BBMEMCMILHO;
		if (readOnlyList != null)
		{
			foreach (Renderer item in readOnlyList)
			{
				LAFJPBFDFIF(item);
			}
		}
		if (DNCPDCJEAIG.MPLBMOBPADA(out var BPNAMLNEDMJ2) && BPNAMLNEDMJ2 != null)
		{
			WeaponAssembler component = BPNAMLNEDMJ2.GetComponent<WeaponAssembler>();
			if (component != null)
			{
				KCNCEDAMJII(component.LightRoot);
				KCNCEDAMJII(component.SightRoot);
				KCNCEDAMJII(component.SilencerRoot);
				KCNCEDAMJII(component.StoolRoot);
				KCNCEDAMJII(component.GripRoot);
				KCNCEDAMJII(component.EffectRoot);
			}
		}
	}

	public IDisposable BNMIMODLHDJ(CMHOPOPCEID GIJKGHICFIC)
	{
		EMNEFPNEOCM++;
		CGMFELPHILE(GIJKGHICFIC);
		return new NGBNGAHMEIJ(this, NDLBEKKJDKM);
	}

	public void GGMBBFPLMHH()
	{
		NDLBEKKJDKM++;
		EMNEFPNEOCM = 0;
		NALNDLJMJKN();
	}

	private void LAFJPBFDFIF(Renderer PIKMELFJMGI)
	{
		if (!(PIKMELFJMGI == null) && !KFGMCGBEPKK.ContainsKey(PIKMELFJMGI))
		{
			KFGMCGBEPKK.Add(PIKMELFJMGI, PIKMELFJMGI.gameObject.activeSelf);
			PIKMELFJMGI.gameObject.SetActive(value: false);
		}
	}

	private void KCNCEDAMJII(Transform IIHMKDNGOAA)
	{
		if (!(IIHMKDNGOAA == null))
		{
			Renderer[] componentsInChildren = IIHMKDNGOAA.GetComponentsInChildren<Renderer>(includeInactive: true);
			foreach (Renderer pIKMELFJMGI in componentsInChildren)
			{
				LAFJPBFDFIF(pIKMELFJMGI);
			}
		}
	}

	private void BHJPNACMIOC(int CIKJEHLNBCI)
	{
		if (CIKJEHLNBCI == NDLBEKKJDKM && EMNEFPNEOCM != 0 && --EMNEFPNEOCM == 0)
		{
			NALNDLJMJKN();
		}
	}

	public IJPNCIHDICH(HLFJFFGAHIC MPAEEPBKAFK, KLEJAKJNEKA AGFOOEIJDHF)
	{
		AJEIKDPGGEK = MPAEEPBKAFK;
		DNCPDCJEAIG = AGFOOEIJDHF;
	}
}
