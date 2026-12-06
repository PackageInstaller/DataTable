using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class KAIGIBNPJAK : IGKPLGMPOJP, NNACNGMGFBP
{
	private List<long> GLMBDFKPCNB;

	private bool PBANEPGKCKB;

	private float FENDEMLPKGH = -1f;

	private bool HGCPPIHEAAK;

	private int PLOJGEPEHHL;

	private GEDOJPFMCMG HAJKJNDDNEG;

	public void KBIEPEIGKDF()
	{
	}

	private void NBEFJDCLNJB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (!(DKMPBDOFJNA.PGLIFEADPLM is HCMEGELGGDA hCMEGELGGDA) || !GLMBDFKPCNB.Contains(hCMEGELGGDA.GPNEDNDNELJ) || ++PLOJGEPEHHL != GLMBDFKPCNB.Count)
		{
			return;
		}
		HGCPPIHEAAK = true;
		if (PLOJGEPEHHL == 1)
		{
			FENDEMLPKGH = (float)LKPKEOCIFAI.CAHFMCNKGKL.EHENADLOPNF / 60f;
			Singleton<MessageSystemEx>.Instance.SendMessage(221013u, HAJKJNDDNEG, hCMEGELGGDA);
			return;
		}
		List<HCMEGELGGDA> list = new List<HCMEGELGGDA>(PLOJGEPEHHL);
		foreach (long item in GLMBDFKPCNB)
		{
			list.Add(Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.EPNMLFLMPJF(item));
		}
		FENDEMLPKGH = (float)LKPKEOCIFAI.CAHFMCNKGKL.MFLEJDDONJC / 60f;
		Singleton<MessageSystemEx>.Instance.SendMessage(221012u, HAJKJNDDNEG, list);
	}

	public bool CHBHOPHEGHL()
	{
		return PBANEPGKCKB;
	}

	public void CBBMKKMGCCE()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(7u, NBEFJDCLNJB);
	}

	public KAIGIBNPJAK(GEDOJPFMCMG AGFOOEIJDHF, List<long> FCCLKAPJDNH)
	{
		HAJKJNDDNEG = AGFOOEIJDHF;
		GLMBDFKPCNB = FCCLKAPJDNH;
		Singleton<MessageSystemEx>.Instance.AddListener(7u, NBEFJDCLNJB);
	}

	public void Update()
	{
		if (HGCPPIHEAAK)
		{
			FENDEMLPKGH -= Time.deltaTime;
			if (FENDEMLPKGH <= 0f)
			{
				PBANEPGKCKB = true;
			}
		}
	}
}
