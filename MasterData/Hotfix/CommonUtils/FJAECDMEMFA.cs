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
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0x78*/;
	}
}
