using System;
using System.Runtime.InteropServices;

public static class GMBLBNHCILN
{
	[DllImport("shell32.dll", CharSet = CharSet.Auto, EntryPoint = "SHGetPathFromIDList", SetLastError = true, ThrowOnUnmappableChar = true)]
	public static extern bool ODGOMEAPDIH([In] IntPtr AOAMBOOMJBN, [In][Out] char[] OICLNGFHCKK);

	public static string KJDBGJAEOLP(string OICLNGFHCKK = "New File", string NOEFMOIEJAD = "Asset文件(*.asset)", string NGKJKFEJOLI = ".asset")
	{
		CDJJMCKGOKB cDJJMCKGOKB = new CDJJMCKGOKB(OICLNGFHCKK);
		cDJJMCKGOKB.MODJLNFBHEH = NOEFMOIEJAD + "\0*" + NGKJKFEJOLI;
		if (!NLKICIGPJNJ(cDJJMCKGOKB))
		{
			return null;
		}
		int length = FADCCFBBOBD.BELCOBHJFPH.Length;
		string text = "Assets" + cDJJMCKGOKB.KODBKDJMNEH.Substring(length);
		if (!text.EndsWith(NGKJKFEJOLI))
		{
			text += NGKJKFEJOLI;
		}
		return text;
	}

	[DllImport("Comdlg32.dll", CharSet = CharSet.Auto, EntryPoint = "GetOpenFileName", SetLastError = true, ThrowOnUnmappableChar = true)]
	public static extern bool NAPPPNHODHN([In][Out] CDJJMCKGOKB PDJEEHHLIPJ);

	[DllImport("shell32.dll", CharSet = CharSet.Auto, EntryPoint = "SHBrowseForFolder", SetLastError = true, ThrowOnUnmappableChar = true)]
	public static extern IntPtr GEFFKOOCIPF([In][Out] GLFCGHAPHJA PDJEEHHLIPJ);

	public static string NIHEMHMEOME()
	{
		IntPtr aOAMBOOMJBN = GEFFKOOCIPF(new GLFCGHAPHJA
		{
			EHMLCFEGAFD = new string(new char[2000]),
			HODEKGAKPAB = "Open Project"
		});
		char[] array = new char[2000];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = '\0';
		}
		ODGOMEAPDIH(aOAMBOOMJBN, array);
		string text = new string(array);
		return text.Substring(0, text.IndexOf('\0'));
	}

	[DllImport("Comdlg32.dll", CharSet = CharSet.Auto, EntryPoint = "GetSaveFileName", SetLastError = true, ThrowOnUnmappableChar = true)]
	public static extern bool NLKICIGPJNJ([In][Out] CDJJMCKGOKB PDJEEHHLIPJ);
}
