using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class EENOAIEMHNM : global::OPNHILNJIEI<PODKILCAJKN>
{
	private float PMJJAFGJOOO;

	private string NFOHNMBCPAM(AnimatorStateInfo IHCFCPEBGJG)
	{
		if (IHCFCPEBGJG.IsName("Idle"))
		{
			return "Idle";
		}
		if (IHCFCPEBGJG.IsName("dzMove"))
		{
			return "dzMove";
		}
		if (IHCFCPEBGJG.IsName("IdleToLC"))
		{
			return "IdleToLC";
		}
		if (IHCFCPEBGJG.IsName("LCToIdle"))
		{
			return "LCToIdle";
		}
		if (IHCFCPEBGJG.IsName("LowCoverIdle"))
		{
			return "LowCoverIdle";
		}
		if (IHCFCPEBGJG.IsName("Move"))
		{
			return "Move";
		}
		if (IHCFCPEBGJG.IsName("dzRunLoop"))
		{
			return "dzRunLoop";
		}
		return "Undefine";
	}

	protected override void HEDCNIKFCDC()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(1000088u, null);
		ICIFKLCECDC.HEFNMPNECFI(KLFNJCBHNHO.AllowSyncPos, IMBDBDFDNLH: true);
		PMJJAFGJOOO = Time.unscaledTime;
		if (GFKBKBMMPCO.GIHKAGKCKEL is COFHOEACJMF cOFHOEACJMF)
		{
			cOFHOEACJMF.FACHHHAPFNK();
		}
		if (IKPAEHMLGGH())
		{
			MHIOJJOMPLN();
		}
	}

	private bool BLKDIALGGMD()
	{
		if (LFPPIPOANDF.OIGOFJGGCIM())
		{
			return false;
		}
		if (LFPPIPOANDF.MJHNAKGINED("DzRunLoop"))
		{
			return false;
		}
		return true;
	}

	public override void KBIEPEIGKDF()
	{
		base.KBIEPEIGKDF();
		if (IKPAEHMLGGH())
		{
			MHIOJJOMPLN();
		}
	}

	protected override void CPBMNOHGBKN()
	{
		ICIFKLCECDC.HEFNMPNECFI(KLFNJCBHNHO.AllowSyncPos, IMBDBDFDNLH: false);
		if (GFKBKBMMPCO.GIHKAGKCKEL is COFHOEACJMF cOFHOEACJMF)
		{
			cOFHOEACJMF.FFEJJPLPAIM(LNNJAJPDCIK: true);
			cOFHOEACJMF.FKOAAHPLPID(GFKBKBMMPCO.JEMHGINEMEE);
		}
	}

	private bool IKPAEHMLGGH()
	{
		if (GFKBKBMMPCO == null)
		{
			return true;
		}
		if (!(GFKBKBMMPCO.GIHKAGKCKEL is COFHOEACJMF cOFHOEACJMF))
		{
			return true;
		}
		if (Time.unscaledTime - PMJJAFGJOOO > 2f)
		{
			return true;
		}
		if (!BLKDIALGGMD())
		{
			return false;
		}
		return cOFHOEACJMF.CCLKKKJMOHP;
	}
}
