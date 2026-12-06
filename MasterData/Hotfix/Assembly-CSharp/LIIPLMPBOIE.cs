using System;
using System.IO;
using System.Runtime.CompilerServices;
using CriWare;
using LogEngine;
using UnityEngine;

public class LIIPLMPBOIE
{
	private CriAtom MCKMKCAJJCC;

	private CriWareInitializer PMBKBGHJMJG;

	private CriWareErrorHandler KJODGOHCBGD;

	public const string MAJKBBIBPAI = "7152097263845921";

	public const ulong JGIFAJADKGG = 7152097263845921uL;

	[CompilerGenerated]
	private static bool DLOKMILOHDK__BackingField;

	[CompilerGenerated]
	private static string OILEIJMJJMF__BackingField = string.Empty;

	public static bool BHOLMHHAPBG
	{
		[CompilerGenerated]
		get
		{
			return DLOKMILOHDK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DLOKMILOHDK__BackingField = value;
		}
	}

	public static string ANEPFEDPDPO
	{
		[CompilerGenerated]
		get
		{
			return OILEIJMJJMF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OILEIJMJJMF__BackingField = value;
		}
	}

	private void KNAMLMMMCGO(CriWareInitializer BLGMPDOGMHO)
	{
		if (BLGMPDOGMHO != null)
		{
			BLGMPDOGMHO.fileSystemConfig.numberOfLoaders = 128;
			BLGMPDOGMHO.fileSystemConfig.numberOfBinders = 64;
			BLGMPDOGMHO.fileSystemConfig.maxPath = 1024;
			BLGMPDOGMHO.atomConfig.maxVirtualVoices = 128;
			BLGMPDOGMHO.atomConfig.maxCategories = 128;
			BLGMPDOGMHO.atomConfig.categoriesPerPlayback = 6;
			BLGMPDOGMHO.atomConfig.maxBuses = 20;
			BLGMPDOGMHO.atomConfig.maxParameterBlocks = 4096;
			BLGMPDOGMHO.atomConfig.androidLowLatencyStandardVoicePoolConfig.memoryVoices = 9;
			BLGMPDOGMHO.atomConfig.androidLowLatencyStandardVoicePoolConfig.streamingVoices = 2;
			BLGMPDOGMHO.atomConfig.standardVoicePoolConfig.streamingVoices = 16;
			BLGMPDOGMHO.atomConfig.useMicrosoftSpatialSound = false;
			BLGMPDOGMHO.atomConfig.keepPlayingSoundOnPause = DOIAAKIFOEE.PCAKKGEOIDP;
		}
	}

	public static void NJKFKHMDKEF(string BBAIGBEENAG)
	{
		string logPrefix = CriWareErrorHandler.logPrefix;
		if (BBAIGBEENAG.StartsWith("E"))
		{
			LoggerHelper.Error(logPrefix + " Error:" + BBAIGBEENAG);
		}
		else if (!BBAIGBEENAG.StartsWith("W"))
		{
			LoggerHelper.Info(logPrefix + BBAIGBEENAG);
		}
	}

	public void LPGHBBNLIFA(GameObject IIHMKDNGOAA)
	{
		GameObject gameObject = new GameObject("CriWareErrorHandler");
		KJODGOHCBGD = gameObject.AddComponent<CriWareErrorHandler>();
		gameObject.transform.parent = IIHMKDNGOAA.transform;
		GameObject gameObject2 = new GameObject("CriWareLibraryInitializer");
		PMBKBGHJMJG = gameObject2.AddComponent<CriWareInitializer>();
		KNAMLMMMCGO(PMBKBGHJMJG);
		PMBKBGHJMJG.Initialize();
		gameObject2.transform.parent = IIHMKDNGOAA.transform;
		MCKMKCAJJCC = IIHMKDNGOAA.AddComponent<CriAtom>();
		MCKMKCAJJCC.acfFile = "GF2.acf";
		CriWareErrorHandler.OnCallback += NJKFKHMDKEF;
		IIHMKDNGOAA.AddComponent<GFCriServerWrapper>();
		EMCDNKNHIPA(ABJOBFFEDIH.BGCJIJBJKHA);
	}

	private static bool DCCPBPJNCEE(string NIENJFFKABG, string JPFAADFDLGL)
	{
		bool flag;
		try
		{
			flag = CriAtomEx.RegisterAcf(null, NIENJFFKABG);
		}
		catch (Exception ex)
		{
			LoggerHelper.Error("[CriWare Audio] 注册ACF异常: path=" + JPFAADFDLGL + ", exception=" + ex);
			return false;
		}
		if (flag)
		{
			BHOLMHHAPBG = true;
			ANEPFEDPDPO = JPFAADFDLGL;
		}
		else
		{
			BHOLMHHAPBG = false;
			ANEPFEDPDPO = string.Empty;
		}
		LoggerHelper.Info("[CriWare Audio] 注册ACF结果: path=" + JPFAADFDLGL + ", nativeResult=" + flag);
		return flag;
	}

	public LIIPLMPBOIE()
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

	public static bool PBKDPOGIFEN()
	{
		if (!BHOLMHHAPBG)
		{
			ANEPFEDPDPO = string.Empty;
			return true;
		}
		try
		{
			CriAtomEx.UnregisterAcf();
			BHOLMHHAPBG = false;
			ANEPFEDPDPO = string.Empty;
			return true;
		}
		catch (Exception ex)
		{
			LoggerHelper.Error("[CriWare Audio] 取消注册ACF失败: " + ex);
			return false;
		}
	}

	public static bool EMCDNKNHIPA(string NKFGEADLAJJ)
	{
		string text = DIELJCFGOMJ.BDOIKGFFFLP(NKFGEADLAJJ);
		if (string.IsNullOrEmpty(text))
		{
			LoggerHelper.Error("[CriWare Audio] ACF文件不存在！ :" + NKFGEADLAJJ);
			return false;
		}
		string text2 = text;
		if (CriWare.Common.IsStreamingAssetsPath(text2))
		{
			text2 = Path.Combine(CriWare.Common.streamingAssetsPath, text2);
		}
		if (!BHOLMHHAPBG)
		{
			return DCCPBPJNCEE(text2, text);
		}
		LoggerHelper.Error("[CriWare Audio] Acf已注册！重新注册acf需要先取消注册！");
		return false;
	}
}
