using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class KKNPKBIJDCK
{
	[CompilerGenerated]
	private int HGNPLMGIPCL__BackingField;

	private int GOLMKNIBBIM;

	private int PIKEAGJBMDD;

	private float NJLKOALNFAJ = float.MinValue;

	[CompilerGenerated]
	private string DJCJCJPBLLM__BackingField;

	private EFHAFGNGNDK IGBBOPNLKKE;

	private AJKNCHEJGEA DEPDHNIBCJB;

	public int OLICPENAECM
	{
		[CompilerGenerated]
		get
		{
			return HGNPLMGIPCL__BackingField;
		}
		[CompilerGenerated]
		set
		{
			HGNPLMGIPCL__BackingField = value;
		}
	}

	public string BPKHEIKCJHD
	{
		[CompilerGenerated]
		get
		{
			return DJCJCJPBLLM__BackingField;
		}
		[CompilerGenerated]
		set
		{
			DJCJCJPBLLM__BackingField = value;
		}
	}

	public void LPGHBBNLIFA(int KEDCGPLFMIG, string ODOPLECPKBO, string PMJNOBKECCA)
	{
		OLICPENAECM = KEDCGPLFMIG;
		string[] array = ODOPLECPKBO.Split(':');
		if (array.Length == 2 && int.TryParse(array[0], out var result) && int.TryParse(array[1], out var result2))
		{
			GOLMKNIBBIM = Mathf.Max(0, result);
			PIKEAGJBMDD = Mathf.Max(0, result2);
		}
		BPKHEIKCJHD = PMJNOBKECCA;
	}

	public void MKCJGHPLIDN(int KEDCGPLFMIG)
	{
		if (OLICPENAECM <= 0 || string.IsNullOrEmpty(BPKHEIKCJHD) || KEDCGPLFMIG < OLICPENAECM)
		{
			return;
		}
		float time = Time.time;
		if ((time - NJLKOALNFAJ) * 1000f < (float)PIKEAGJBMDD)
		{
			return;
		}
		NJLKOALNFAJ = time;
		if (GOLMKNIBBIM > 0)
		{
			if (DEPDHNIBCJB != null)
			{
				DEPDHNIBCJB.OFCHJEBIIKP();
				DEPDHNIBCJB.CMDIPCEEPHO();
				DEPDHNIBCJB = null;
			}
			DEPDHNIBCJB = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL((float)GOLMKNIBBIM / 1000f, (object NAPOICNDPCB) =>
			{
				CEDNKJCDDMM();
			});
		}
		else
		{
			CEDNKJCDDMM();
		}
	}

	public void GCOIBHGFMOC()
	{
		NJLKOALNFAJ = float.MinValue;
		if (DEPDHNIBCJB != null)
		{
			DEPDHNIBCJB.OFCHJEBIIKP();
			DEPDHNIBCJB.CMDIPCEEPHO();
			DEPDHNIBCJB = null;
		}
		IGBBOPNLKKE?.BGEOHDGJPOC();
		IGBBOPNLKKE = null;
	}

	[CompilerGenerated]
	private void ABIMOOAINBO(object NAPOICNDPCB)
	{
		CEDNKJCDDMM();
	}

	private void CEDNKJCDDMM()
	{
		IGBBOPNLKKE = Singleton<INILNBIPACN>.Instance.KHDPGFEPIBA(BPKHEIKCJHD);
		IGBBOPNLKKE.FHPIIEHCGHG(ABIFNFEAIOP: false);
		IGBBOPNLKKE.PADJHECFOCO();
		IGBBOPNLKKE.FENHMIJEFPN(Singleton<INILNBIPACN>.Instance.DKECNKEOGHK, EMHHKPEMBGH: false);
	}
}
