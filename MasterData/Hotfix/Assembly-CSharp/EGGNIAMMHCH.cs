using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using Framework.Runtime;
using LogEngine;

public class EGGNIAMMHCH : CGLIBBFBEJG
{
	private string KEKGJDDKEMM;

	public EGGNIAMMHCH()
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

	public override void LPGHBBNLIFA(FileSystemComponent DJHPIELCLFK)
	{
		base.LPGHBBNLIFA(DJHPIELCLFK);
		MD5CryptoServiceProvider mD5CryptoServiceProvider = new MD5CryptoServiceProvider();
		mD5CryptoServiceProvider.ComputeHash(Encoding.UTF8.GetBytes("AssetBundleVersion"));
		KEKGJDDKEMM = Path.GetFileName(Convert.ToBase64String(mD5CryptoServiceProvider.Hash) + ".d");
	}

	protected override void AHFNHIHONID(CancellationToken FLJLLILPOHI)
	{
		base.AHFNHIHONID(FLJLLILPOHI);
		JBMGDGGGIDD KLNHMEDOAFO = null;
		JBMGDGGGIDD jBMGDGGGIDD = null;
		try
		{
			if (FLJLLILPOHI.IsCancellationRequested)
			{
				return;
			}
			HPHOENHMBIK(ref KLNHMEDOAFO, KEKGJDDKEMM);
			if (KLNHMEDOAFO == null)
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
					string text = string.Format(lOLGDHBNENP.MOLMKCBPIAH, DEKFCBGKGHH.TrimEnd('/'));
					if (!BetterStreamingAssets.FileExists(text))
					{
						continue;
					}
					byte[] bytes = KLNHMEDOAFO.HMDHHDCNIGE(lOLGDHBNENP.MOLMKCBPIAH);
					string text2 = Encoding.ASCII.GetString(bytes);
					if ((ResUtils.LPFGDLLICLH == ResUtils.EKOAHJMFEOO.Custom_Compatible || (FCDJLGPAEBN.TryGetValue(lOLGDHBNENP.MOLMKCBPIAH, out var value) && !(value.DHJJFJMHEAJ != text2))) && !OAMPENJMAJN(lOLGDHBNENP.MOLMKCBPIAH, text2))
					{
						string bFMLOLHOLPC = string.Format(lOLGDHBNENP.MOLMKCBPIAH, MDKGHIFNNOA);
						EPBEKLJAAEO(text, bFMLOLHOLPC);
						if (!OAMPENJMAJN(lOLGDHBNENP.MOLMKCBPIAH, text2))
						{
							LoggerHelper.Info("Copy File Error" + text);
						}
						else
						{
							list.Add(lOLGDHBNENP.MOLMKCBPIAH);
						}
					}
				}
			}
			if (FLJLLILPOHI.IsCancellationRequested || list.Count <= 0)
			{
				return;
			}
			string fBIHLBMACFJ = Path.Combine(MDKGHIFNNOA, KEKGJDDKEMM);
			jBMGDGGGIDD = FJMDAEFGOMJ(fBIHLBMACFJ);
			if (jBMGDGGGIDD == null)
			{
				return;
			}
			foreach (string item in list)
			{
				byte[] eJAPKFKLGAL = KLNHMEDOAFO.HMDHHDCNIGE(item);
				jBMGDGGGIDD.BCIONBEEPJC(item, eJAPKFKLGAL);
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
			NJGKICPJIHN = true;
			MOHFGGHJNCP = true;
		}
	}
}
