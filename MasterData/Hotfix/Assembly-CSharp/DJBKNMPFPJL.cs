using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class DJBKNMPFPJL : BPDMJCEPANF
{
	private uint KCLMEGHNBAH;

	private int ECLENHMCHJM;

	private Vector3 HIBJHKBGELE;

	private bool JOODDONGGFN;

	public DJBKNMPFPJL(uint KCLMEGHNBAH, int ECLENHMCHJM, Vector3 HIBJHKBGELE)
	{
		this.KCLMEGHNBAH = KCLMEGHNBAH;
		this.ECLENHMCHJM = ECLENHMCHJM;
		this.HIBJHKBGELE = HIBJHKBGELE;
		JOODDONGGFN = true;
	}

	public DJBKNMPFPJL(uint KCLMEGHNBAH)
	{
		this.KCLMEGHNBAH = KCLMEGHNBAH;
	}

	protected override void HPEMFOAJBLD()
	{
		if (JOODDONGGFN)
		{
			ECFMPNHKMBF.GIDEHOJLNNB(KCLMEGHNBAH, this, ECLENHMCHJM, HIBJHKBGELE);
		}
		else
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(KCLMEGHNBAH, this);
		}
	}
}
