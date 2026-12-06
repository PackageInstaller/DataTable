using System;
using DarkSpace;
using UnityEngine;

public class HEBCIGFNFDA : ACLOOMKNCEL
{
	private readonly Action<GameObject> EBIAILAOOHD;

	private readonly bool DKFEPCGHIBJ;

	private GameObject PJIBLJBPEAO;

	public HEBCIGFNFDA(string IPHKEPIABKB, Action<GameObject> CAMEGHEIHKI = null, bool BNGFCOCOOMJ = true)
	{
		BEDLNMOFOIA = IPHKEPIABKB;
		EBIAILAOOHD = CAMEGHEIHKI;
		DKFEPCGHIBJ = BNGFCOCOOMJ;
	}

	protected override void MHEEICBDOEE()
	{
		DMAIBPDOCDD.IDGNLGOPFCO?.HDELDOOIKHG(PJIBLJBPEAO, BEDLNMOFOIA);
	}

	protected override void CPEILANIBLM(GameObject LLJMDMEOLKJ)
	{
		LLJMDMEOLKJ.transform.SetParent(DarkGameRoot.Ins.OtherRoot.transform);
		LLJMDMEOLKJ.SetActive(DKFEPCGHIBJ);
		EBIAILAOOHD?.Invoke(LLJMDMEOLKJ);
	}
}
