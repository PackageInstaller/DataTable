using System.Collections.Generic;
using System.Text;

[AKKEFECJKHH]
internal class BPFCLFFBLKM : ICKMNCJKPAF
{
	private const int BNEMGJOFHGB = 256;

	private readonly List<AJDGAEPOBDN> PAFJACKHOPH = new List<AJDGAEPOBDN>();

	private readonly Dictionary<int, int> KNOJLJHDHJG = new Dictionary<int, int>();

	private readonly Queue<(int EventId, int BuffId)> LECNCMPPEDO = new Queue<(int, int)>();

	private bool GNNELDNJPEO;

	private int IAECGBOAHLC;

	private bool PBKLALCNAAC;

	private StringBuilder BOKCDGDCPBJ = new StringBuilder();

	private static string PJCMJKGHGAL(int EBIKBKEKOHI)
	{
		return ((FIEGMODNALK)EBIKBKEKOHI).AOGICOKKCMM();
	}

	protected override void GAPOBKFFBGF()
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	private void EAMHKAONCKF(EGEACALNNBJ ABKJENFFECL)
	{
		if (PAFJACKHOPH.Count == 0)
		{
			KKKCLNIKJPO();
		}
		PAFJACKHOPH.Add(new AJDGAEPOBDN(ABKJENFFECL, ++IAECGBOAHLC));
	}

	public void DLAOCBGFDBD(EGIAOLOPOLM OCHPJOOGPJG)
	{
		if (CABDKIHGEDP.LHPIAAKJEFO && OCHPJOOGPJG != null && PAFJACKHOPH.Count != 0)
		{
			AJDGAEPOBDN aJDGAEPOBDN = PAFJACKHOPH.get_Item(PAFJACKHOPH.Count - 1);
			int nGLEMGIDJMF = aJDGAEPOBDN.NGLEMGIDJMF;
			int num = OCHPJOOGPJG.MCECGOJNAPA;
			if (LECNCMPPEDO.Count >= 256)
			{
				LECNCMPPEDO.Dequeue();
				GNNELDNJPEO = true;
			}
			LECNCMPPEDO.Enqueue((nGLEMGIDJMF, num));
			KNOJLJHDHJG.TryGetValue(num, out var value);
			value++;
			KNOJLJHDHJG.set_Item(num, value);
			int num2 = LKPKEOCIFAI.CJBBBNEDPJE.MHOCJDIIAPI;
			if (num2 > 0 && value > num2)
			{
				throw new IGDGBFIFMOB(nGLEMGIDJMF, BDHIKIKICFA(EGBEBLCFAKB(nGLEMGIDJMF, num, value, aJDGAEPOBDN.BCIGGPBLPKL)));
			}
			int num3 = LKPKEOCIFAI.CJBBBNEDPJE.MMAIKNPGOHB;
			if (num3 > 0 && value > num3 && !PBKLALCNAAC)
			{
				PBKLALCNAAC = true;
				NKPCJIMOOLG.HCACLDKOOCC(new OANCDKHMCNK(nGLEMGIDJMF, BDHIKIKICFA(EGBEBLCFAKB(nGLEMGIDJMF, num, value, aJDGAEPOBDN.BCIGGPBLPKL))).Message);
			}
		}
	}

	private void KKKCLNIKJPO()
	{
		PAFJACKHOPH.Clear();
		KNOJLJHDHJG.Clear();
		LECNCMPPEDO.Clear();
		GNNELDNJPEO = false;
		PBKLALCNAAC = false;
	}

	public void EKBAGJIIBFD()
	{
		if (PAFJACKHOPH.Count != 0)
		{
			PAFJACKHOPH.RemoveAt(PAFJACKHOPH.Count - 1);
			if (PAFJACKHOPH.Count == 0)
			{
				KKKCLNIKJPO();
			}
		}
	}

	protected override void IMPKHLNDLBK()
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	private static string EGBEBLCFAKB(int EBIKBKEKOHI, int JDIOPLGDMBD, int HCCFOHLOPNL, int NBOCFPOEODM)
	{
		return $"EventId={PJCMJKGHGAL(EBIKBKEKOHI)} BuffId={JDIOPLGDMBD} RepeatCount={HCCFOHLOPNL} HookId={NBOCFPOEODM} ";
	}

	public void GPDEGIFAJBL(EGEACALNNBJ NGIHMBMBFKB)
	{
		EAMHKAONCKF(NGIHMBMBFKB);
	}

	private string BDHIKIKICFA(string DOBECFGDNCH)
	{
		BOKCDGDCPBJ.Clear();
		BOKCDGDCPBJ.Append(DOBECFGDNCH);
		BOKCDGDCPBJ.Append("Buff 触发历史记录(EventId:BuffId)：");
		if (GNNELDNJPEO)
		{
			BOKCDGDCPBJ.Append("...(更早记录已丢弃)");
		}
		foreach (var item in LECNCMPPEDO)
		{
			BOKCDGDCPBJ.Append(PJCMJKGHGAL(item.EventId)).Append(':').Append(item.BuffId)
				.Append('→');
		}
		return BOKCDGDCPBJ.ToString();
	}
}
