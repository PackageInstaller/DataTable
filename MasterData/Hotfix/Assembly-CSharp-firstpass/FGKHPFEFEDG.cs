using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;

public class FGKHPFEFEDG
{
	private static string GKHJBGGNHJL = "Assets/Plugins/E3DMeshPaint/";

	public static string OCNKKJMIIIC = GKHJBGGNHJL + "Editor/";

	public static string MKMPBDFFDKN = GKHJBGGNHJL + "Controler/";

	public static string EBMGGFEJLBM = GKHJBGGNHJL + "ScriptsData/MeshPaintShaderDatas";

	public static string KCCLPEPOCBP = GKHJBGGNHJL + "ScriptsData/DefaultShaderDatas";

	public static string DAACNHEKCMA = ".asset";

	public static string FACMGPCHDIM = "_Splat1";

	public static string FONGJOBIOBL = "_Splat2";

	public static string BIAAIIGHCKE = "_Splat3";

	public static string FFKMMLICPDH = "_Splat4";

	public static string MJBCFFCDANG = "Ground";

	public static string PHJIGPLEIGK = "_Control";

	public static string OAICJEBIFEA(string LJOKKHADJFE)
	{
		string dataPath = Application.dataPath;
		return LJOKKHADJFE.Substring(dataPath.LastIndexOf('/') + 1);
	}

	public FGKHPFEFEDG()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid field token*/;
	}

	public static string AMBMGOFJCBB(string IIHMKDNGOAA, string FJPEDDJOIPP)
	{
		string text = "";
		string[] array = FPPFMFIDJDL(IIHMKDNGOAA, FJPEDDJOIPP, LGGHIALPIJJ: true)[0].Split('/', '\\');
		for (int i = 0; i < array.Length; i++)
		{
			text = ((i != 0) ? (text + "/" + array[i]) : array[i]);
		}
		return text;
	}

	private static string[] FPPFMFIDJDL(string ACCPPFCJFKG, string NDCKOHMPIMG = null, bool LGGHIALPIJJ = false, bool DGGCHHMPHFL = false)
	{
		List<string> list = new List<string>();
		try
		{
			string[] directories = Directory.GetDirectories(ACCPPFCJFKG);
			foreach (string text in directories)
			{
				try
				{
					if (NDCKOHMPIMG == null || Regex.IsMatch(Path.GetFileName(text), NDCKOHMPIMG, RegexOptions.IgnoreCase | RegexOptions.Multiline))
					{
						list.Add(text);
					}
					if (LGGHIALPIJJ)
					{
						list.AddRange(FPPFMFIDJDL(text, NDCKOHMPIMG, LGGHIALPIJJ: true));
					}
				}
				catch
				{
					if (DGGCHHMPHFL)
					{
						throw;
					}
				}
			}
		}
		catch
		{
			if (DGGCHHMPHFL)
			{
				throw;
			}
		}
		return list.ToArray();
	}

	public static bool LHAPGCHAHPP(string EFBNCCHMFCE)
	{
		string text = EFBNCCHMFCE.Substring(EFBNCCHMFCE.IndexOf("/"));
		string text2 = Application.dataPath + text;
		text2 = text2.Substring(0, text2.Length - 1);
		if (!Directory.Exists(text2))
		{
			return false;
		}
		return true;
	}
}
