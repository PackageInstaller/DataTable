using System.Runtime.InteropServices;
using System.Text;

[StructLayout(LayoutKind.Auto, CharSet = CharSet.Auto)]
public class FJAECDMEMFA
{
	public static string ONBHCIAPFKK(byte[] BEHMKEPMCJI, byte[] GLMFLEDLPEK)
	{
		for (int i = 0; i < GLMFLEDLPEK.Length; i++)
		{
			GLMFLEDLPEK[i] ^= BEHMKEPMCJI[i % 64];
		}
		string text = Encoding.UTF8.GetString(GLMFLEDLPEK);
		return text.Substring(0, text.IndexOf('\ue44f'));
	}

	public FJAECDMEMFA()
	{
		//IL_0003: Invalid comparison between Unknown and I
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
