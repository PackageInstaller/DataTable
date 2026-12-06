using System.Collections.Generic;
using System.Text;

[AKKEFECJKHH]
internal class IDHCBPKLNOG
{
	private readonly StringBuilder OLGPPDJJPGN = new StringBuilder();

	private bool DEGEBPODKBB;

	public void CIHOBLAFLGL()
	{
		OLGPPDJJPGN.AppendLine("}");
	}

	public void Start()
	{
		OLGPPDJJPGN.AppendLine("{");
	}

	public override string ToString()
	{
		return OLGPPDJJPGN.ToString();
	}

	private void LHMHLIJPLJM()
	{
		if (DEGEBPODKBB)
		{
			OLGPPDJJPGN.Append(",");
		}
		DEGEBPODKBB = true;
	}

	public void NIJCKENBIHJ()
	{
		OLGPPDJJPGN.Clear();
	}

	public IDHCBPKLNOG KJMNDLGGJFB(string JJHIEGJDPCP, IReadOnlyList<GBEAMCMPDGF> FJCKKPPFOEF)
	{
		OLGPPDJJPGN.AppendLine("\"" + JJHIEGJDPCP + "\":[");
		for (int i = 0; i < FJCKKPPFOEF.Count; i++)
		{
			OLGPPDJJPGN.AppendLine("{\"Brief\":\"" + FJCKKPPFOEF.get_Item(i).PKKMIJGHMLA + "\",\"Key\":\"" + FJCKKPPFOEF.get_Item(i).OMLJOLDNBOE + "\"," + string.Format("\"{0}\":\"{1}\",", "Expand", FJCKKPPFOEF.get_Item(i).HHBPMJNJIGA) + "\"Content\":\"" + FJCKKPPFOEF.get_Item(i).NGKDJOAJPGD + "\"}" + ((FJCKKPPFOEF.Count > 1 && i < FJCKKPPFOEF.Count - 1) ? "," : ""));
		}
		OLGPPDJJPGN.AppendLine("]");
		return this;
	}

	public IDHCBPKLNOG LDLOOKIHCMO(string JJHIEGJDPCP, string IMBDBDFDNLH)
	{
		OLGPPDJJPGN.AppendLine("\"" + JJHIEGJDPCP + "\":\"" + IMBDBDFDNLH + "\",");
		return this;
	}
}
