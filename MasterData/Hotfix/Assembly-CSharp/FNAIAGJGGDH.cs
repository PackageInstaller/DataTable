using System.Collections.Generic;

public sealed class FNAIAGJGGDH : CCFMAICOEKF
{
	private readonly Dictionary<string, DIBNAMHNDIH> KABAAJFPNHH = new Dictionary<string, DIBNAMHNDIH>();

	private readonly ADHEICPFDLI AAAGHIBJAMO = new ADHEICPFDLI();

	private CFJNEFGKILH EGCCICKHHND;

	private string AEGNJNJPIKM = string.Empty;

	private int OLPLDKJICKE;

	public string EEONDHPKNNN => "代码装配器";

	public int IGJKCKAGLOK => KABAAJFPNHH.Count;

	public string OPCFKHBBHNP => AEGNJNJPIKM;

	public int AFCAPBDBDMK => OLPLDKJICKE;

	public bool OIMGKOACCLO(uint DONIJOKCEHD, out string MOFINOEMDNB)
	{
		if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	public void BINMAMMDPFN(CFJNEFGKILH OCNLNDDDMFI)
	{
		EGCCICKHHND = OCNLNDDDMFI;
	}

	public void NIJCKENBIHJ()
	{
		if (KABAAJFPNHH.Count != 0)
		{
			KABAAJFPNHH.Clear();
			OLPLDKJICKE++;
		}
	}

	public bool LDLOOKIHCMO(DIBNAMHNDIH CMNDEBBHFHG, ADHEICPFDLI HHFNBNJIJJB)
	{
		AEGNJNJPIKM = string.Empty;
		ADHEICPFDLI aDHEICPFDLI = HHFNBNJIJJB ?? AAAGHIBJAMO;
		if (HHFNBNJIJJB == null)
		{
			AAAGHIBJAMO.NIJCKENBIHJ();
		}
		if (CMNDEBBHFHG == null || string.IsNullOrEmpty(CMNDEBBHFHG.BJHIGAPDGBP))
		{
			aDHEICPFDLI.KEOEILEBBKO(EEONDHPKNNN, "(空)", -1, "FlowId", "流程标识为空,无法登记。请给这条引导填一个唯一的标识。");
			AEGNJNJPIKM = aDHEICPFDLI.KMNGABNNAEK();
			return false;
		}
		if (!NCEKBDFFCLG.DPDOMOFBFAB(CMNDEBBHFHG, EEONDHPKNNN, EGCCICKHHND, aDHEICPFDLI))
		{
			AEGNJNJPIKM = aDHEICPFDLI.KMNGABNNAEK();
			return false;
		}
		KABAAJFPNHH.set_Item(CMNDEBBHFHG.BJHIGAPDGBP, CMNDEBBHFHG);
		OLPLDKJICKE++;
		return true;
	}

	public bool HNFJOJKJNNM(DIBNAMHNDIH CMNDEBBHFHG)
	{
		if (CMNDEBBHFHG == null || string.IsNullOrEmpty(CMNDEBBHFHG.BJHIGAPDGBP))
		{
			return false;
		}
		KABAAJFPNHH.set_Item(CMNDEBBHFHG.BJHIGAPDGBP, CMNDEBBHFHG);
		OLPLDKJICKE++;
		return true;
	}

	public void KLIDMIBDLPB(List<string> PLDNADKNAIA)
	{
		if (PLDNADKNAIA == null)
		{
			return;
		}
		foreach (KeyValuePair<string, DIBNAMHNDIH> item in KABAAJFPNHH)
		{
			PLDNADKNAIA.Add(item.Key);
		}
	}

	public bool IFJABGMAMOB(string MOFINOEMDNB)
	{
		if (string.IsNullOrEmpty(MOFINOEMDNB))
		{
			return false;
		}
		return KABAAJFPNHH.ContainsKey(MOFINOEMDNB);
	}

	public void BPHECINOEEH(string MOFINOEMDNB)
	{
		if (!string.IsNullOrEmpty(MOFINOEMDNB) && KABAAJFPNHH.Remove(MOFINOEMDNB))
		{
			OLPLDKJICKE++;
		}
	}

	public bool ACNBGDGCHPN(string MOFINOEMDNB, ADHEICPFDLI HHFNBNJIJJB, out DIBNAMHNDIH CKDEHPPKOEB)
	{
		CKDEHPPKOEB = null;
		if (string.IsNullOrEmpty(MOFINOEMDNB))
		{
			HHFNBNJIJJB?.KEOEILEBBKO(EEONDHPKNNN, "(空)", -1, "flowId", "查询的流程标识为空。请传入一个有效的流程标识。");
			return false;
		}
		if (!KABAAJFPNHH.TryGetValue(MOFINOEMDNB, out var value))
		{
			HHFNBNJIJJB?.KEOEILEBBKO(EEONDHPKNNN, MOFINOEMDNB, -1, "flowId", "代码装配器里没有登记标识为 " + MOFINOEMDNB + " 的引导。请确认标识拼写正确,或先调用 Add 登记这条引导。");
			return false;
		}
		if (HHFNBNJIJJB != null && !NCEKBDFFCLG.DPDOMOFBFAB(value, EEONDHPKNNN, EGCCICKHHND, HHFNBNJIJJB))
		{
			return false;
		}
		CKDEHPPKOEB = value;
		return true;
	}

	public bool LDLOOKIHCMO(DIBNAMHNDIH CMNDEBBHFHG)
	{
		return LDLOOKIHCMO(CMNDEBBHFHG, null);
	}
}
