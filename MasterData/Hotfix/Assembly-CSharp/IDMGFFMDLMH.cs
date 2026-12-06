using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using Framework.Runtime;
using LogEngine;

public class IDMGFFMDLMH : CGLIBBFBEJG
{
	private string DPEOOPJAMGO;

	private string BHBDFPANPJN;

	public override void LPGHBBNLIFA(FileSystemComponent DJHPIELCLFK)
	{
		base.LPGHBBNLIFA(DJHPIELCLFK);
		MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider();
		mD5CryptoServiceProvider.ComputeHash(Encoding.UTF8.GetBytes("CriWareResourceVersion"));
		DPEOOPJAMGO = Path.GetFileName(Convert.ToBase64String(mD5CryptoServiceProvider.Hash) + ".d");
		mD5CryptoServiceProvider.ComputeHash(Encoding.UTF8.GetBytes("CriWareResourceUnzipVersion"));
		BHBDFPANPJN = Path.GetFileName(Convert.ToBase64String(mD5CryptoServiceProvider.Hash) + ".d");
	}

	public IDMGFFMDLMH()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((ulong)checked((long)/*Error near IL_0003: Stack underflow*/) >= (ulong)(long)null)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void AHFNHIHONID(CancellationToken FLJLLILPOHI)
	{
		base.AHFNHIHONID(FLJLLILPOHI);
		JBMGDGGGIDD KLNHMEDOAFO = null;
		JBMGDGGGIDD jBMGDGGGIDD = null;
		JBMGDGGGIDD KLNHMEDOAFO2 = null;
		JBMGDGGGIDD jBMGDGGGIDD2 = null;
		try
		{
			if (FLJLLILPOHI.IsCancellationRequested)
			{
				return;
			}
			HPHOENHMBIK(ref KLNHMEDOAFO, DPEOOPJAMGO);
			if (KLNHMEDOAFO == null)
			{
				return;
			}
			HPHOENHMBIK(ref KLNHMEDOAFO2, BHBDFPANPJN);
			if (KLNHMEDOAFO2 == null)
			{
				return;
			}
			List<string> list = new List<string>();
			lock (MDACPPMJBIG)
			{
				LOLGDHBNENP[] array = KLNHMEDOAFO.DOEAJJMPADO();
				MCENLPFECDN = array.Length;
				MOHFGGHJNCP = true;
				LOLGDHBNENP[] array2 = array;
				for (int i = 0; i < array2.Length; i++)
				{
					LOLGDHBNENP lOLGDHBNENP = array2[i];
					if (FLJLLILPOHI.IsCancellationRequested)
					{
						break;
					}
					KNLAPGAHBEA++;
					byte[] bytes = KLNHMEDOAFO.HMDHHDCNIGE(lOLGDHBNENP.MOLMKCBPIAH);
					string text = Encoding.ASCII.GetString(bytes);
					if (ResUtils.LPFGDLLICLH != ResUtils.EKOAHJMFEOO.Custom_Compatible && (!FCDJLGPAEBN.TryGetValue(lOLGDHBNENP.MOLMKCBPIAH, out var value) || value.DHJJFJMHEAJ != text))
					{
						continue;
					}
					byte[] array3 = KLNHMEDOAFO2.HMDHHDCNIGE(lOLGDHBNENP.MOLMKCBPIAH);
					string text2 = Encoding.UTF8.GetString(array3, 0, array3.Length);
					if (string.IsNullOrEmpty(text2))
					{
						continue;
					}
					string[] array4 = text2.Split('\n');
					bool flag = true;
					string[] array5 = array4;
					foreach (string text3 in array5)
					{
						if (!string.IsNullOrEmpty(text3))
						{
							string path = text3.Replace("\\", "/");
							if (!BetterStreamingAssets.FileExists(Path.Combine(DEKFCBGKGHH, path)))
							{
								flag = false;
								break;
							}
						}
					}
					if (flag)
					{
						array5 = array4;
						foreach (string path2 in array5)
						{
							string bFMLOLHOLPC = Path.Combine(MDKGHIFNNOA, path2);
							string iMJEPJKHLDA = Path.Combine(DEKFCBGKGHH, path2);
							EPBEKLJAAEO(iMJEPJKHLDA, bFMLOLHOLPC);
						}
						list.Add(lOLGDHBNENP.MOLMKCBPIAH);
					}
				}
			}
			if (FLJLLILPOHI.IsCancellationRequested || list.Count <= 0)
			{
				return;
			}
			string fBIHLBMACFJ = Path.Combine(MDKGHIFNNOA, DPEOOPJAMGO);
			jBMGDGGGIDD = FJMDAEFGOMJ(fBIHLBMACFJ);
			if (jBMGDGGGIDD == null)
			{
				return;
			}
			string fBIHLBMACFJ2 = Path.Combine(MDKGHIFNNOA, BHBDFPANPJN);
			jBMGDGGGIDD2 = FJMDAEFGOMJ(fBIHLBMACFJ2);
			if (jBMGDGGGIDD2 == null)
			{
				return;
			}
			foreach (string item in list)
			{
				byte[] eJAPKFKLGAL = KLNHMEDOAFO.HMDHHDCNIGE(item);
				jBMGDGGGIDD.BCIONBEEPJC(item, eJAPKFKLGAL);
				byte[] eJAPKFKLGAL2 = KLNHMEDOAFO2.HMDHHDCNIGE(item);
				jBMGDGGGIDD2.BCIONBEEPJC(item, eJAPKFKLGAL2);
			}
		}
		catch (Exception ex)
		{
			LoggerHelper.Info("ProcessCopyAssets Error：" + ex.Message);
		}
		finally
		{
			PGLAIPHJMIG(KLNHMEDOAFO, MFANCHECHHN: true);
			PGLAIPHJMIG(jBMGDGGGIDD);
			PGLAIPHJMIG(KLNHMEDOAFO2, MFANCHECHHN: true);
			PGLAIPHJMIG(jBMGDGGGIDD2);
			MOHFGGHJNCP = true;
			NJGKICPJIHN = true;
		}
	}
}
