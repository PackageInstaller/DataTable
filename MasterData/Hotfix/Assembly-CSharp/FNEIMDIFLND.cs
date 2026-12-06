using System.Runtime.CompilerServices;
using UnityEngine;

public sealed class FNEIMDIFLND
{
	private readonly float PAFCMEHDILE;

	private readonly float HKMHHHNLCMF;

	private bool EFBCMJIFIBD;

	private bool DDEJHIAABPM;

	private float NEBLJBDKGEC = float.NegativeInfinity;

	private Vector3 MOAOKAFACHJ;

	private Vector3 JDNLDLNHCDE;

	[CompilerGenerated]
	private bool LEAMLPGKFPD__BackingField;

	public Vector3 CKODOHIKMIF => MOAOKAFACHJ;

	public bool HDLGFNKFKNA
	{
		[CompilerGenerated]
		get
		{
			return LEAMLPGKFPD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LEAMLPGKFPD__BackingField = value;
		}
	}

	public FNEIMDIFLND(float EJAKMENMEPH, float GGNAPMNFEFG)
	{
		PAFCMEHDILE = Mathf.Max(0f, EJAKMENMEPH);
		HKMHHHNLCMF = Mathf.Max(0.0001f, GGNAPMNFEFG * GGNAPMNFEFG);
	}

	public void KFMKBMMCJDO(float NPCCFMGCDCI)
	{
		JDNLDLNHCDE = MOAOKAFACHJ;
		NEBLJBDKGEC = NPCCFMGCDCI;
		EFBCMJIFIBD = true;
		DDEJHIAABPM = false;
	}

	public void EOGOLICEBPL()
	{
		if (HDLGFNKFKNA)
		{
			DDEJHIAABPM = true;
		}
	}

	public bool LNLDDKBDKKL()
	{
		if (EFBCMJIFIBD)
		{
			return (MOAOKAFACHJ - JDNLDLNHCDE).sqrMagnitude < HKMHHHNLCMF;
		}
		return false;
	}

	public void NIJCKENBIHJ()
	{
		HDLGFNKFKNA = false;
		DDEJHIAABPM = false;
		EFBCMJIFIBD = false;
		NEBLJBDKGEC = float.NegativeInfinity;
		MOAOKAFACHJ = Vector3.zero;
		JDNLDLNHCDE = Vector3.zero;
	}

	public bool PPCCOGDNFCF(float NPCCFMGCDCI, bool KOIOGLNOFPH = false)
	{
		if (!HDLGFNKFKNA || !DDEJHIAABPM)
		{
			return false;
		}
		if (KOIOGLNOFPH || !EFBCMJIFIBD)
		{
			return true;
		}
		return NPCCFMGCDCI - NEBLJBDKGEC >= PAFCMEHDILE;
	}

	public void EFDNPOMJHAL()
	{
		EFBCMJIFIBD = false;
		JDNLDLNHCDE = Vector3.zero;
		NEBLJBDKGEC = float.NegativeInfinity;
		DDEJHIAABPM = HDLGFNKFKNA;
	}

	public bool PHFCONOIJNA(Vector3 JAHKKHCNIIK)
	{
		if (HDLGFNKFKNA && (MOAOKAFACHJ - JAHKKHCNIIK).sqrMagnitude < HKMHHHNLCMF)
		{
			return false;
		}
		MOAOKAFACHJ = JAHKKHCNIIK;
		HDLGFNKFKNA = true;
		DDEJHIAABPM = true;
		return true;
	}
}
