using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using CriWare;
using GF.DarKov.AVG;
using UnityEngine;

internal sealed class OJMNPJOEMOE : LIDFFAJJMIN, HAEODNNIKHD, IDisposable
{
	private sealed class OGCELMOJKFN
	{
		public string NGFGGPDAOIH;

		public float EHMDIDANIGG;

		public CriAtomSource FOGGPDJOKBP;

		public OGCELMOJKFN()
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

	private readonly List<OGCELMOJKFN> DEBNPMEJJEO = new List<OGCELMOJKFN>();

	private bool DFLHPFILIPB;

	private float CGFFFIFEJLM = 1f;

	private float DCKFOCELHBL = 1f;

	public CriAtomSource AOBHKAPHPBJ => DEBNPMEJJEO.FindLast((OGCELMOJKFN sound) => sound.NGFGGPDAOIH == "Voice")?.FOGGPDJOKBP;

	public bool JGFCMPIDEGA
	{
		get
		{
			if (AOBHKAPHPBJ != null)
			{
				if (AOBHKAPHPBJ.status != CriAtomSourceBase.Status.Playing)
				{
					return AOBHKAPHPBJ.status == CriAtomSourceBase.Status.Prep;
				}
				return true;
			}
			return false;
		}
	}

	internal bool KBHKNBCHMJK(int JLJHBKBMGJD, string LJOKKHADJFE, ref string PGJKIKKCAPJ)
	{
		string[] array = LJOKKHADJFE.Split(';');
		foreach (string text in array)
		{
			string[] array2 = text.Split('/');
			if (array2.Length != 2)
			{
				PGJKIKKCAPJ = "局外 AVG 语音路径无效：" + text;
				NIFKNICFMKK();
				return false;
			}
			CriWareAudioController.BOALJHKIHJH(array2[0], "Voice");
			string bDIEBJOKKBI = array2[0] + "_" + CriWareAudioController.POCDNCEIBAI();
			if (!PADJHECFOCO("Voice", bDIEBJOKKBI, array2[1], "Voice", LHFIKKOOGOC: true, 1f, out PGJKIKKCAPJ, JLJHBKBMGJD))
			{
				NIFKNICFMKK();
				return false;
			}
		}
		return true;
	}

	private bool DJKBMEDAMBL(int JFDBEBMJNEE)
	{
		OGCELMOJKFN oGCELMOJKFN = DEBNPMEJJEO.get_Item(JFDBEBMJNEE);
		CriAtomSource fOGGPDJOKBP = oGCELMOJKFN.FOGGPDJOKBP;
		DEBNPMEJJEO.RemoveAt(JFDBEBMJNEE);
		if (fOGGPDJOKBP == null)
		{
			return false;
		}
		HKGGAKPKCEK.PFCBKLLFGKP(this, "DarKovOutGameAVG.Stop", fOGGPDJOKBP, oGCELMOJKFN.NGFGGPDAOIH);
		CriWareAudioController.HNLHDJHLMDP(fOGGPDJOKBP);
		UnityEngine.Object.Destroy(fOGGPDJOKBP.gameObject);
		return true;
	}

	public bool DGFCIHCNDKP(DarKovAVGCommandData IPGDKGJKDNO, out string PGJKIKKCAPJ)
	{
		PGJKIKKCAPJ = string.Empty;
		if (DFLHPFILIPB)
		{
			PGJKIKKCAPJ = "局外 AVG 音频会话已关闭";
			return false;
		}
		switch (IPGDKGJKDNO.commandId)
		{
		case "StopBgm":
			PDCBMKPMFGM("Bgm");
			return true;
		case "StopSe":
			PDCBMKPMFGM("Se");
			return true;
		case "StopAmbient":
			PDCBMKPMFGM("Ambient");
			return true;
		case "ChangeSoundVolume":
			if (string.Equals(IPGDKGJKDNO.Get("Arg1"), "Bgm", StringComparison.OrdinalIgnoreCase))
			{
				CGFFFIFEJLM = MAGMGALDGAJ(IPGDKGJKDNO.Get("Arg2"), 1f);
			}
			else
			{
				DCKFOCELHBL = MAGMGALDGAJ(IPGDKGJKDNO.Get("Arg2"), 1f);
			}
			foreach (OGCELMOJKFN item in DEBNPMEJJEO)
			{
				BOCKJPOFOBE(item);
			}
			return true;
		default:
		{
			if (CriWareAudioController.IMEHFOJFKKB == null || !CriWareAudioController.JLFPOIIBFIG)
			{
				PGJKIKKCAPJ = "局外 AVG 音频系统未就绪或正在切换 ACF";
				return false;
			}
			HDBMOMOFIGM();
			string commandId = IPGDKGJKDNO.commandId;
			if (commandId == "Bgm")
			{
				PDCBMKPMFGM(commandId);
			}
			string text = IPGDKGJKDNO.GetResolved("audioSheet");
			string text2 = IPGDKGJKDNO.GetResolved("audioCue");
			string text3 = IPGDKGJKDNO.GetResolved("audioDir", "AVG");
			bool lHFIKKOOGOC = bool.TryParse(IPGDKGJKDNO.GetResolved("audioStreaming"), out var result) & result;
			if (string.IsNullOrWhiteSpace(text) || string.IsNullOrWhiteSpace(text2))
			{
				string text4 = IPGDKGJKDNO.Get("Arg1");
				if (!CJACPHEBFFH.EJFKOLNJNDA(text4, out var DMLAAAJAFLL))
				{
					string HEBLKCKHGKI = IPGDKGJKDNO.GetResolved("audioPath");
					if (int.TryParse(text4, out var result2) && result2 > 0)
					{
						if (!CGBMGEDJEOK.BIGFBIMBBLH(result2, out HEBLKCKHGKI, out var BEBFPFAFNNB))
						{
							PGJKIKKCAPJ = $"局外 AVG 无法解析 Audio ID：{result2}";
							return false;
						}
						lHFIKKOOGOC = BEBFPFAFNNB == PIHHLFFNOCK.StreamingSound;
						string text5;
						switch (BEBFPFAFNNB)
						{
						default:
							text5 = "Sound";
							break;
						case PIHHLFFNOCK.BattleSound:
						case PIHHLFFNOCK.BattleNoSpeedUp:
							text5 = "Battle";
							break;
						case PIHHLFFNOCK.Voice:
							text5 = "Voice";
							break;
						}
						text3 = text5;
						lHFIKKOOGOC |= BEBFPFAFNNB == PIHHLFFNOCK.BGMSound;
					}
					string[] array = (HEBLKCKHGKI ?? string.Empty).Split(';');
					foreach (string text6 in array)
					{
						string[] array2 = text6.Replace('\\', '/').Split(new char[1] { '/' }, StringSplitOptions.RemoveEmptyEntries);
						if (array2.Length < 2)
						{
							PGJKIKKCAPJ = "局外 AVG 音频路径无效：" + text6;
							return false;
						}
						if (!PADJHECFOCO(commandId, array2[array2.Length - 2], Path.GetFileNameWithoutExtension(array2[array2.Length - 1]), text3, lHFIKKOOGOC, MAGMGALDGAJ(IPGDKGJKDNO.Get("Arg3"), 1f), out PGJKIKKCAPJ, result2))
						{
							return false;
						}
					}
					return true;
				}
				text = DMLAAAJAFLL.CueSheet;
				text2 = DMLAAAJAFLL.FileName;
				text3 = DMLAAAJAFLL.Dir;
				lHFIKKOOGOC = !string.Equals(text3, "AVG", StringComparison.OrdinalIgnoreCase);
			}
			return PADJHECFOCO(commandId, text, text2, text3, lHFIKKOOGOC, MAGMGALDGAJ(IPGDKGJKDNO.Get("Arg3"), 1f), out PGJKIKKCAPJ);
		}
		}
	}

	private static float MAGMGALDGAJ(string IMBDBDFDNLH, float HHENFOPAKGD)
	{
		if (!float.TryParse(IMBDBDFDNLH, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			return HHENFOPAKGD;
		}
		return Mathf.Clamp01(result);
	}

	public bool BDMJNEDNEBM(int JLJHBKBMGJD, out string PGJKIKKCAPJ)
	{
		PGJKIKKCAPJ = string.Empty;
		NIFKNICFMKK();
		if (DFLHPFILIPB || CriWareAudioController.IMEHFOJFKKB == null || !CriWareAudioController.JLFPOIIBFIG)
		{
			PGJKIKKCAPJ = "局外 AVG 语音系统未就绪";
			return false;
		}
		if (!CGBMGEDJEOK.BIGFBIMBBLH(JLJHBKBMGJD, out var HEBLKCKHGKI, out var BEBFPFAFNNB) || BEBFPFAFNNB != PIHHLFFNOCK.Voice)
		{
			PGJKIKKCAPJ = $"局外 AVG 无效 Voice ID：{JLJHBKBMGJD}";
			return false;
		}
		return HKGGAKPKCEK.CPOLLNDOLDC(this, JLJHBKBMGJD, HEBLKCKHGKI, ref PGJKIKKCAPJ);
	}

	private void BOCKJPOFOBE(OGCELMOJKFN DDBCGNCNOKG)
	{
		if (DDBCGNCNOKG.FOGGPDJOKBP != null)
		{
			float volume = DDBCGNCNOKG.EHMDIDANIGG * ((DDBCGNCNOKG.NGFGGPDAOIH == "Voice") ? 1f : ((DDBCGNCNOKG.NGFGGPDAOIH == "Bgm") ? CGFFFIFEJLM : DCKFOCELHBL));
			DDBCGNCNOKG.FOGGPDJOKBP.volume = volume;
		}
	}

	private void PDCBMKPMFGM(string AJNPHCGIAKE)
	{
		bool flag = false;
		for (int num = DEBNPMEJJEO.Count - 1; num >= 0; num--)
		{
			if (DEBNPMEJJEO.get_Item(num).NGFGGPDAOIH == AJNPHCGIAKE)
			{
				flag |= DJKBMEDAMBL(num);
			}
		}
	}

	public void NIFKNICFMKK()
	{
		PDCBMKPMFGM("Voice");
	}

	private bool PADJHECFOCO(string AJNPHCGIAKE, string BDIEBJOKKBI, string IPOOHDCBDBG, string ACCPPFCJFKG, bool LHFIKKOOGOC, float NGIIIJKBPKB, out string PGJKIKKCAPJ, int CFOJAGIBLJB = 0)
	{
		return HKGGAKPKCEK.DLBJFKKOHLL(this, AJNPHCGIAKE, BDIEBJOKKBI, IPOOHDCBDBG, ACCPPFCJFKG, LHFIKKOOGOC, NGIIIJKBPKB, out PGJKIKKCAPJ, CFOJAGIBLJB);
	}

	public void HHBIKEHCDKD()
	{
		bool flag = false;
		for (int num = DEBNPMEJJEO.Count - 1; num >= 0; num--)
		{
			flag |= DJKBMEDAMBL(num);
		}
		CGFFFIFEJLM = (DCKFOCELHBL = 1f);
	}

	public void Dispose()
	{
		if (!DFLHPFILIPB)
		{
			DFLHPFILIPB = true;
			HHBIKEHCDKD();
		}
	}

	internal bool AMKNLFKIFDO(string AJNPHCGIAKE, string BDIEBJOKKBI, string IPOOHDCBDBG, string ACCPPFCJFKG, bool LHFIKKOOGOC, float NGIIIJKBPKB, out string PGJKIKKCAPJ)
	{
		PGJKIKKCAPJ = string.Empty;
		GameObject gameObject = null;
		CriAtomSource criAtomSource = null;
		try
		{
			CriWareAudioController.DDLOPNNMMJE(BDIEBJOKKBI, string.IsNullOrWhiteSpace(ACCPPFCJFKG) ? "AVG" : ACCPPFCJFKG, LHFIKKOOGOC);
			if (CriAtom.GetCueSheet(BDIEBJOKKBI) == null)
			{
				PGJKIKKCAPJ = "局外 AVG CueSheet 加载失败：" + BDIEBJOKKBI;
				return false;
			}
			gameObject = new GameObject("DarKovOutGameAVG_" + AJNPHCGIAKE);
			criAtomSource = gameObject.AddComponent<CriAtomSource>();
			criAtomSource.use3dPositioning = false;
			CriWareAudioController.ACJLFCMNEOL(criAtomSource, "DarKovOutGameAVG");
			criAtomSource.cueSheet = BDIEBJOKKBI;
			criAtomSource.cueName = IPOOHDCBDBG;
			OGCELMOJKFN oGCELMOJKFN = new OGCELMOJKFN
			{
				NGFGGPDAOIH = AJNPHCGIAKE,
				EHMDIDANIGG = NGIIIJKBPKB,
				FOGGPDJOKBP = criAtomSource
			};
			BOCKJPOFOBE(oGCELMOJKFN);
			criAtomSource.Play();
			DEBNPMEJJEO.Add(oGCELMOJKFN);
			return true;
		}
		catch (Exception ex)
		{
			if (criAtomSource != null)
			{
				CriWareAudioController.HNLHDJHLMDP(criAtomSource);
			}
			if (gameObject != null)
			{
				UnityEngine.Object.Destroy(gameObject);
			}
			PGJKIKKCAPJ = "局外 AVG 音频播放失败：" + BDIEBJOKKBI + "/" + IPOOHDCBDBG + "，" + ex.Message;
			return false;
		}
	}

	private void HDBMOMOFIGM()
	{
		for (int num = DEBNPMEJJEO.Count - 1; num >= 0; num--)
		{
			CriAtomSource fOGGPDJOKBP = DEBNPMEJJEO.get_Item(num).FOGGPDJOKBP;
			if (fOGGPDJOKBP == null || fOGGPDJOKBP.status == CriAtomSourceBase.Status.PlayEnd || fOGGPDJOKBP.status == CriAtomSourceBase.Status.Error)
			{
				DJKBMEDAMBL(num);
			}
		}
	}
}
