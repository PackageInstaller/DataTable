using System.IO;
using UnityEngine;

public class GMKNFFKCFKN
{
	public static readonly string AKNDKFHDPIL = "Resources/Generated Textures";

	public static readonly string BNEEMGHIDLA = Application.dataPath + "/" + AKNDKFHDPIL;

	public static void MOCAHMNLHBG(Texture2D AOADCNPBNJH, string LJOKKHADJFE, string OICLNGFHCKK)
	{
		byte[] buffer = AOADCNPBNJH.EncodeToPNG();
		string text = BNEEMGHIDLA + "/" + LJOKKHADJFE;
		string path = text + "/" + OICLNGFHCKK;
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		FileStream fileStream = File.Open(path, FileMode.Create);
		new BinaryWriter(fileStream).Write(buffer);
		fileStream.Close();
	}

	public GMKNFFKCFKN()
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
