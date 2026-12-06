using System.Collections.Generic;

public class JGKJFEKEHGO : OKHOKLCELFG
{
	private HashSet<uint> CGAFCIJPGMA = new HashSet<uint>();

	public HashSet<uint> GKCINOMCMGC = new HashSet<uint>();

	public JGKJFEKEHGO(BDMBBEEBBJP IDEINIHBFEE)
	{
		foreach (uint item in LKPKEOCIFAI.FNDKCHDODEH.NDHEPKGCAPB)
		{
			CGAFCIJPGMA.Add(item);
		}
		BDAIFJHHKDL.KPOBJBNKLJP();
	}

	public override void DGMAMOADDMF(POJIACKEABB ONADPPEKBPM, bool BODBEFLKLJN)
	{
		if (IGEIBFPJAFK(ONADPPEKBPM))
		{
			GKCINOMCMGC.Add(ONADPPEKBPM.BJHIGAPDGBP);
		}
		BDAIFJHHKDL.KPOBJBNKLJP();
	}

	public override void PAGEJLGANJH(POJIACKEABB ONADPPEKBPM)
	{
		if (IGEIBFPJAFK(ONADPPEKBPM))
		{
			GKCINOMCMGC.Remove(ONADPPEKBPM.BJHIGAPDGBP);
		}
		BDAIFJHHKDL.KPOBJBNKLJP();
	}

	private bool IGEIBFPJAFK(POJIACKEABB ONADPPEKBPM)
	{
		if (CGAFCIJPGMA.Contains(ONADPPEKBPM.BJHIGAPDGBP))
		{
			return true;
		}
		return false;
	}

	public override void DBLAOCIOKJC(POJIACKEABB MGBBGFCFODI)
	{
	}

	public override void PIFBJAJLBLM(POJIACKEABB MGBBGFCFODI)
	{
	}

	public override void GKOJPPCEKFM()
	{
	}

	public override void OONPKLNIDAK()
	{
		GKCINOMCMGC.Clear();
		CGAFCIJPGMA.Clear();
	}
}
