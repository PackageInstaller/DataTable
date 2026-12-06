using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using CommonFrameWork;
using LogEngine;
using StaticTable;
using UnityEngine;
using UnityEngine.Networking;

public class DINABAHKHEF
{
	private const int LCHGOLLBMLG = 5;

	private const float IIMALFKPJCN = 30f;

	public const int IBFMNAKJJAK = 6000;

	private List<PPLCDHEFCKC> EMHAKBDNLJP = new List<PPLCDHEFCKC>();

	private List<PPLCDHEFCKC> EMGPANPAHGG = new List<PPLCDHEFCKC>();

	private long LHOLIDJOHJG = -1L;

	private long BICGDMGOIDF;

	private long DHMIIFCABCE;

	public long CDEHOGPHEEP => LHOLIDJOHJG;

	public long JPEOOJDIPAK => DHMIIFCABCE;

	public float EELICHIAGME
	{
		get
		{
			if (LHOLIDJOHJG < 0)
			{
				return 0f;
			}
			if (LHOLIDJOHJG == 0L)
			{
				return 1f;
			}
			return Mathf.Min((float)DHMIIFCABCE / (float)LHOLIDJOHJG, 1f);
		}
	}

	public void GLDGMLKEJMI()
	{
		EMHAKBDNLJP.Clear();
		LHOLIDJOHJG = -1L;
		BICGDMGOIDF = 0L;
		DHMIIFCABCE = 0L;
	}

	private bool NLODLHPLPGG()
	{
		if (EMGPANPAHGG.Count >= 5)
		{
			return true;
		}
		return false;
	}

	private void KJOFFANGBJK()
	{
		if (EMGPANPAHGG.Count == 0)
		{
			return;
		}
		List<PPLCDHEFCKC> list = new List<PPLCDHEFCKC>();
		long num = 0L;
		for (int i = 0; i < EMGPANPAHGG.Count; i++)
		{
			PPLCDHEFCKC pPLCDHEFCKC = EMGPANPAHGG.get_Item(i);
			if (pPLCDHEFCKC.DHFOMFHMEBM == INBFLIKIIPB.WebDownLoadError)
			{
				return;
			}
			UnityWebRequest unityWebRequest = pPLCDHEFCKC.NILHMBJNEEN;
			if (unityWebRequest == null)
			{
				DHMIIFCABCE -= (long)pPLCDHEFCKC.DOGLNNKIMIB;
				pPLCDHEFCKC.NCCMBCGLMJE = BPEDFOCEFOI.None;
				pPLCDHEFCKC.DHFOMFHMEBM = INBFLIKIIPB.WebDownLoadError;
				pPLCDHEFCKC.IMKCCGCHCCH(AJMCDJOOPKJ: true);
				continue;
			}
			if (pPLCDHEFCKC.DHFOMFHMEBM == INBFLIKIIPB.UserCancel)
			{
				pPLCDHEFCKC.NCCMBCGLMJE = BPEDFOCEFOI.UserCancel;
				pPLCDHEFCKC.EBBACCHKEJA();
				MessageBox.DIMKFNBFIAD(LanguageDataManager.Instance.GetLanguageStringContent(103L), LanguageDataManager.Instance.GetLanguageStringContent(104L));
			}
			else if (!string.IsNullOrEmpty(unityWebRequest.error))
			{
				if (unityWebRequest.error.StartsWith("404"))
				{
					pPLCDHEFCKC.NCCMBCGLMJE = BPEDFOCEFOI.NotFound;
				}
				else
				{
					pPLCDHEFCKC.NCCMBCGLMJE = BPEDFOCEFOI.DownloadError;
				}
				pPLCDHEFCKC.DHFOMFHMEBM = INBFLIKIIPB.WebDownLoadError;
				pPLCDHEFCKC.FHDMNHLPEMC = unityWebRequest.downloadedBytes;
				LoggerHelper.Error(string.Concat(new object[4] { "[", pPLCDHEFCKC.NCCMBCGLMJE, "]", unityWebRequest.url }));
				BICGDMGOIDF += (long)unityWebRequest.downloadedBytes;
				pPLCDHEFCKC.IMKCCGCHCCH();
			}
			else if (!unityWebRequest.isDone)
			{
				if (Time.time - pPLCDHEFCKC.CINGKCFMPDI > 30f && pPLCDHEFCKC.DOGLNNKIMIB == unityWebRequest.downloadedBytes)
				{
					pPLCDHEFCKC.NCCMBCGLMJE = BPEDFOCEFOI.OutOfTime;
					pPLCDHEFCKC.DHFOMFHMEBM = INBFLIKIIPB.WebDownLoadError;
					pPLCDHEFCKC.FHDMNHLPEMC = unityWebRequest.downloadedBytes;
					LoggerHelper.Error(string.Concat(new object[4] { "[", pPLCDHEFCKC.NCCMBCGLMJE, "]", unityWebRequest.url }));
					BICGDMGOIDF += (long)unityWebRequest.downloadedBytes;
					pPLCDHEFCKC.IMKCCGCHCCH();
					continue;
				}
				pPLCDHEFCKC.CINGKCFMPDI = Time.time;
				num += (long)unityWebRequest.downloadedBytes;
				pPLCDHEFCKC.DOGLNNKIMIB = unityWebRequest.downloadedBytes;
			}
			else
			{
				if (unityWebRequest.downloadedBytes != pPLCDHEFCKC.JPNFFLIBLCK - pPLCDHEFCKC.FHDMNHLPEMC && unityWebRequest.downloadedBytes != pPLCDHEFCKC.JPNFFLIBLCK && !Singleton<ResUpdateSys>.Instance.FGNFKLDIGFC)
				{
					DHMIIFCABCE -= (long)pPLCDHEFCKC.DOGLNNKIMIB;
					pPLCDHEFCKC.NCCMBCGLMJE = BPEDFOCEFOI.None;
					pPLCDHEFCKC.DHFOMFHMEBM = INBFLIKIIPB.WebDownLoadError;
					LoggerHelper.Error($"[Error]资源大小不一致:{unityWebRequest.url},{unityWebRequest.downloadedBytes}:({pPLCDHEFCKC.JPNFFLIBLCK} - {pPLCDHEFCKC.FHDMNHLPEMC})");
					pPLCDHEFCKC.IMKCCGCHCCH(AJMCDJOOPKJ: true);
					continue;
				}
				BICGDMGOIDF += (long)unityWebRequest.downloadedBytes;
				DHMIIFCABCE = BICGDMGOIDF;
				pPLCDHEFCKC.DHFOMFHMEBM = INBFLIKIIPB.DownloadOK;
				pPLCDHEFCKC.EBBACCHKEJA();
			}
			if (pPLCDHEFCKC.DHFOMFHMEBM != INBFLIKIIPB.WebDownloading && pPLCDHEFCKC.DHFOMFHMEBM != INBFLIKIIPB.WebDownLoadError)
			{
				list.Add(pPLCDHEFCKC);
			}
		}
		DHMIIFCABCE = BICGDMGOIDF + num;
		for (int j = 0; j < list.Count; j++)
		{
			EMGPANPAHGG.Remove(list.get_Item(j));
		}
	}

	public static string KOBDHLCCOCB(string LJOKKHADJFE, out long MICLJJNHJEA)
	{
		using FileStream fileStream = new FileStream(LJOKKHADJFE, FileMode.Open, FileAccess.Read, FileShare.Read);
		MICLJJNHJEA = fileStream.Length;
		byte[] array = new MD5CryptoServiceProvider().ComputeHash(fileStream);
		fileStream.Close();
		return BitConverter.ToString(array).Replace("-", "");
	}

	public void PCJPAHHAADK()
	{
		for (int i = 0; i < EMGPANPAHGG.Count; i++)
		{
			UnityWebRequest unityWebRequest = EMGPANPAHGG.get_Item(i).NILHMBJNEEN;
			((HMNHECMGFEG)unityWebRequest.downloadHandler).PPDFDNHBAIB();
			unityWebRequest.Dispose();
		}
		EMGPANPAHGG.Clear();
	}

	public void KBMGOHFNBCI()
	{
		KJOFFANGBJK();
		DMKMBANPOMD();
	}

	public void IAIBHLHDNJG(FJNGGLNOJLE AHDOKLONLOH, long MICLJJNHJEA)
	{
		if (AHDOKLONLOH.BADELNLOFIM != 0)
		{
			List<PPLCDHEFCKC> list = AHDOKLONLOH.GCLBNFJLGMA();
			for (int i = 0; i < list.Count; i++)
			{
				NEIEHFJPHFD(list.get_Item(i));
			}
		}
		LHOLIDJOHJG = MICLJJNHJEA;
	}

	public void NEIEHFJPHFD(PPLCDHEFCKC OCHCFNECHMJ)
	{
		if (OCHCFNECHMJ != null)
		{
			EMHAKBDNLJP.Add(OCHCFNECHMJ);
			OCHCFNECHMJ.DHFOMFHMEBM = INBFLIKIIPB.WebInQueue;
		}
	}

	private void DMKMBANPOMD()
	{
		if (EMHAKBDNLJP.Count == 0 || NLODLHPLPGG())
		{
			return;
		}
		while (!NLODLHPLPGG())
		{
			PPLCDHEFCKC pPLCDHEFCKC = EMHAKBDNLJP.get_Item(0);
			pPLCDHEFCKC.DHFOMFHMEBM = INBFLIKIIPB.WebDownloading;
			pPLCDHEFCKC.FDPDAKJBCLF();
			EMGPANPAHGG.Add(pPLCDHEFCKC);
			EMHAKBDNLJP.RemoveAt(0);
			if (EMHAKBDNLJP.Count == 0)
			{
				break;
			}
		}
	}
}
