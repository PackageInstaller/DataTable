using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using LogEngine;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DAKEBNIBNDP : global::MMAJNENNFBA<DAKEBNIBNDP>
{
	[CompilerGenerated]
	private sealed class BAOFHOIIFIO
	{
		public IMHOCDOPHBO baseScene;

		internal void JEMFPLOEJAK(OPAIOHOAACK loadingNextSceneType)
		{
			baseScene.AFJJDKBNKKI();
		}

		public BAOFHOIIFIO()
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

	public DGDECMHEFHM GIAOFNMGONF = new DGDECMHEFHM();

	private const float POFIDJPCKEC = 5f;

	private HashSet<IMHOCDOPHBO> DDFODIGBPDP = new HashSet<IMHOCDOPHBO>();

	private HashSet<IMHOCDOPHBO> ACJKOHCLDCH = new HashSet<IMHOCDOPHBO>();

	private Dictionary<int, ABOKOPPIAFI> BCHLDNPMGJI = new Dictionary<int, ABOKOPPIAFI>();

	private HashSet<OPAIOHOAACK> DMLIDEMNDFF = new HashSet<OPAIOHOAACK>();

	private List<KNEEMIAELOH> OOCFCEBPMKK = new List<KNEEMIAELOH>();

	public HashSet<IMHOCDOPHBO> EEDOHLAAKJD => ACJKOHCLDCH;

	public HashSet<IMHOCDOPHBO> GHOHIDDLGIB => DDFODIGBPDP;

	public bool PIEJBGJKCNG => FMHJDJFDLAA != OPAIOHOAACK.None;

	public OPAIOHOAACK FMHJDJFDLAA
	{
		get
		{
			foreach (KeyValuePair<int, ABOKOPPIAFI> item in BCHLDNPMGJI)
			{
				if (item.Value != null && item.Value.MBJEEIDNDLP != null && item.Value.MBJEEIDNDLP.KGFGNHMJGBP == LoadSceneMode.Single)
				{
					return item.Value.MBJEEIDNDLP.ILCBHCICCNI;
				}
			}
			return OPAIOHOAACK.None;
		}
	}

	private ABOKOPPIAFI HOJGBMLLGMN(FBMILMFLJFI.ICBDFCLCDCG IAFDJEGAPCB, Action<IMHOCDOPHBO> NBMEINEPCOJ)
	{
		switch (JGPPBJDNMEE(IAFDJEGAPCB.ILCBHCICCNI))
		{
		case FBMILMFLJFI.MMEKPANJAHC.Loaded:
			if (IAFDJEGAPCB.FMPEMFIFJCK)
			{
				Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(IAFDJEGAPCB.ILCBHCICCNI);
			}
			NBMEINEPCOJ?.OIGDDKFNLFK(IFFHGPEIJDB(IAFDJEGAPCB.ILCBHCICCNI));
			return null;
		case FBMILMFLJFI.MMEKPANJAHC.Loading:
			if (DMLIDEMNDFF.Remove(IAFDJEGAPCB.ILCBHCICCNI))
			{
				if (BCHLDNPMGJI.TryGetValue((int)IAFDJEGAPCB.ILCBHCICCNI, out var value) && value != null && value.MBJEEIDNDLP != null)
				{
					value.MBJEEIDNDLP.CJCCDIDCMCC = NBMEINEPCOJ;
				}
				LoggerHelper.InfoFormat("场景：{0}，取消等到加载完成销毁，重置加载完成回调", IAFDJEGAPCB.ILCBHCICCNI);
			}
			else
			{
				LoggerHelper.ErrorFormat("场景：{0}，正在加载中，禁止重复加载", IAFDJEGAPCB.ILCBHCICCNI);
			}
			return null;
		default:
			return LHCDKPJKGFH(IAFDJEGAPCB, NBMEINEPCOJ);
		}
	}

	public NJAHFIIIBEB.BFPBGKGEHGH KKOJCGCFJPP(FBMILMFLJFI.ICBDFCLCDCG IAFDJEGAPCB, Action<IMHOCDOPHBO> NBMEINEPCOJ = null)
	{
		if (IAFDJEGAPCB == null)
		{
			LoggerHelper.Error("加载场景异常，SceneData为NULL");
			return null;
		}
		EDDBPNPIMMH(IAFDJEGAPCB.ILCBHCICCNI);
		if (IAFDJEGAPCB.KGFGNHMJGBP == LoadSceneMode.Single)
		{
			return DKKPFHFOAGG(IAFDJEGAPCB, NBMEINEPCOJ);
		}
		return HOJGBMLLGMN(IAFDJEGAPCB, NBMEINEPCOJ);
	}

	public void HKJAHPDECFG(OPAIOHOAACK IHDOLLGDFEG)
	{
		if (IHDOLLGDFEG == OPAIOHOAACK.None)
		{
			return;
		}
		foreach (KNEEMIAELOH item2 in OOCFCEBPMKK)
		{
			if (item2.IHDOLLGDFEG == IHDOLLGDFEG)
			{
				return;
			}
		}
		LoggerHelper.Info("SceneLoadSys AddDelayReleaseScene " + IHDOLLGDFEG);
		KNEEMIAELOH item = new KNEEMIAELOH
		{
			IHDOLLGDFEG = IHDOLLGDFEG,
			AMGIJJJKFDH = Time.unscaledTime
		};
		OOCFCEBPMKK.Add(item);
	}

	public void AFJJDKBNKKI(OPAIOHOAACK IHDOLLGDFEG, Action<AsyncOperation> MGHDIDGGBOH = null)
	{
		if (IHDOLLGDFEG != OPAIOHOAACK.None)
		{
			switch (JGPPBJDNMEE(IHDOLLGDFEG))
			{
			case FBMILMFLJFI.MMEKPANJAHC.NoLoad:
				break;
			case FBMILMFLJFI.MMEKPANJAHC.Loading:
				LoggerHelper.Info("SceneLoadSys AddToWaitRelease " + IHDOLLGDFEG);
				DMLIDEMNDFF.Add(IHDOLLGDFEG);
				break;
			default:
				GCFNGOHIMIM(IHDOLLGDFEG, MGHDIDGGBOH);
				break;
			}
		}
	}

	private ABOKOPPIAFI DKKPFHFOAGG(FBMILMFLJFI.ICBDFCLCDCG IAFDJEGAPCB, Action<IMHOCDOPHBO> NBMEINEPCOJ)
	{
		if (JGPPBJDNMEE(IAFDJEGAPCB.ILCBHCICCNI) == FBMILMFLJFI.MMEKPANJAHC.Loading)
		{
			LoggerHelper.ErrorFormat("场景：{0}，正在加载中", IAFDJEGAPCB.ILCBHCICCNI);
			return null;
		}
		return LHCDKPJKGFH(IAFDJEGAPCB, NBMEINEPCOJ);
	}

	public IMHOCDOPHBO IFFHGPEIJDB(OPAIOHOAACK IHDOLLGDFEG)
	{
		return IFFHGPEIJDB<IMHOCDOPHBO>(IHDOLLGDFEG);
	}

	public void NEOILLPPEOP()
	{
		foreach (KeyValuePair<int, ABOKOPPIAFI> item in BCHLDNPMGJI)
		{
			if (item.Value != null && item.Value.MBJEEIDNDLP != null && item.Value.MBJEEIDNDLP.KGFGNHMJGBP == LoadSceneMode.Additive)
			{
				OPAIOHOAACK iLCBHCICCNI = item.Value.MBJEEIDNDLP.ILCBHCICCNI;
				if (DMLIDEMNDFF.Add(iLCBHCICCNI))
				{
					LoggerHelper.Info("SceneLoadSys AddToWaitRelease " + iLCBHCICCNI);
				}
			}
		}
	}

	private ABOKOPPIAFI LHCDKPJKGFH(FBMILMFLJFI.ICBDFCLCDCG IAFDJEGAPCB, Action<IMHOCDOPHBO> NBMEINEPCOJ)
	{
		if (!string.IsNullOrEmpty(IAFDJEGAPCB.OEOEHHODOMN.NKLOIHCAJOG) && !Singleton<AHLDGDCHIPA>.Instance.GOLMNENDKEE(IAFDJEGAPCB.OEOEHHODOMN.NKLOIHCAJOG))
		{
			LoggerHelper.Error("场景资源：" + IAFDJEGAPCB.OEOEHHODOMN.NKLOIHCAJOG + " 不存在，请检查资源或路径是否正确");
			return null;
		}
		DMLIDEMNDFF.Remove(IAFDJEGAPCB.ILCBHCICCNI);
		IMHOCDOPHBO iMHOCDOPHBO = Activator.CreateInstance(IAFDJEGAPCB.BMPEMEFFIAJ.ILCBHCICCNI) as IMHOCDOPHBO;
		iMHOCDOPHBO?.ONBBJIBPJKK(IAFDJEGAPCB.ILCBHCICCNI);
		IAFDJEGAPCB.KKOJCGCFJPP = iMHOCDOPHBO;
		DDFODIGBPDP.Add(iMHOCDOPHBO);
		IAFDJEGAPCB.CJCCDIDCMCC = NBMEINEPCOJ;
		ABOKOPPIAFI aBOKOPPIAFI = ABOKOPPIAFI.IKMNEAFHKNE(Singleton<NJAHFIIIBEB>.Instance, IAFDJEGAPCB, EDIDBPCEMAG);
		BCHLDNPMGJI.set_Item((int)IAFDJEGAPCB.ILCBHCICCNI, aBOKOPPIAFI);
		Singleton<NJAHFIIIBEB>.Instance.POHGBLCGMIH(aBOKOPPIAFI.IKGLCCPIDLH());
		return aBOKOPPIAFI;
	}

	private void EDIDBPCEMAG(FBMILMFLJFI.ICBDFCLCDCG MKNJOJLENFF)
	{
		if (MKNJOJLENFF == null || MKNJOJLENFF.KKOJCGCFJPP == null)
		{
			return;
		}
		BCHLDNPMGJI.Remove((int)MKNJOJLENFF.ILCBHCICCNI);
		DDFODIGBPDP.Remove(MKNJOJLENFF.KKOJCGCFJPP);
		ACJKOHCLDCH.Add(MKNJOJLENFF.KKOJCGCFJPP);
		foreach (KNEEMIAELOH item in OOCFCEBPMKK)
		{
			if (item.IHDOLLGDFEG == MKNJOJLENFF.ILCBHCICCNI)
			{
				return;
			}
		}
		if (DMLIDEMNDFF.Contains(MKNJOJLENFF.ILCBHCICCNI))
		{
			GCFNGOHIMIM(MKNJOJLENFF.ILCBHCICCNI);
			return;
		}
		if (MKNJOJLENFF.FMPEMFIFJCK)
		{
			Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(MKNJOJLENFF.ILCBHCICCNI);
		}
		else
		{
			OPAIOHOAACK oIFHJLCBDCL = Singleton<FBMILMFLJFI>.Instance.OIFHJLCBDCL;
			if (MKNJOJLENFF.KGFGNHMJGBP == LoadSceneMode.Single && oIFHJLCBDCL != OPAIOHOAACK.None)
			{
				if (IFFHGPEIJDB(oIFHJLCBDCL) != null)
				{
					Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(oIFHJLCBDCL);
				}
				else
				{
					Singleton<FBMILMFLJFI>.Instance.PCBBDGAIFOF(MKNJOJLENFF.ILCBHCICCNI);
				}
			}
		}
		MKNJOJLENFF.CJCCDIDCMCC.OIGDDKFNLFK(MKNJOJLENFF.KKOJCGCFJPP);
	}

	public T IFFHGPEIJDB<T>(OPAIOHOAACK IHDOLLGDFEG) where T : IMHOCDOPHBO
	{
		foreach (IMHOCDOPHBO item in ACJKOHCLDCH)
		{
			if (item.OPAIOHOAACK == IHDOLLGDFEG)
			{
				return item as T;
			}
		}
		return null;
	}

	public override void HDEEKGGDAHK()
	{
		base.HDEEKGGDAHK();
		foreach (IMHOCDOPHBO item in ACJKOHCLDCH)
		{
			item.MODGJGPHKHF();
		}
		NGJIPGLLGGA();
	}

	private int JNJBPGFBGLD(string KBHLJDGLNMJ)
	{
		int num = 0;
		for (int i = 0; i < SceneManager.sceneCount; i++)
		{
			Scene sceneAt = SceneManager.GetSceneAt(i);
			if (string.Equals(sceneAt.path, KBHLJDGLNMJ, StringComparison.OrdinalIgnoreCase) && sceneAt.IsValid() && sceneAt.isLoaded)
			{
				num++;
			}
		}
		return num;
	}

	public void GDHIPADGMGF(OPAIOHOAACK FHDLBDNJBBA)
	{
		if (FHDLBDNJBBA == OPAIOHOAACK.None)
		{
			return;
		}
		foreach (KeyValuePair<int, ABOKOPPIAFI> item in BCHLDNPMGJI)
		{
			if (item.Value != null && item.Value.MBJEEIDNDLP != null && item.Value.MBJEEIDNDLP.KGFGNHMJGBP == LoadSceneMode.Single && item.Value.MBJEEIDNDLP.ILCBHCICCNI != FHDLBDNJBBA)
			{
				item.Value.MBJEEIDNDLP.FMPEMFIFJCK = false;
			}
		}
	}

	private void LHOIHJLKNLE(string KBHLJDGLNMJ, Scene DFEGCAIJOBG, Action<AsyncOperation> MGHDIDGGBOH = null)
	{
		try
		{
			int num = JNJBPGFBGLD(KBHLJDGLNMJ);
			AsyncOperation asyncOperation = SceneManager.UnloadSceneAsync(DFEGCAIJOBG);
			if (asyncOperation != null && MGHDIDGGBOH != null)
			{
				asyncOperation.completed += MGHDIDGGBOH;
			}
			if (num <= 1)
			{
				if (Singleton<AHLDGDCHIPA>.Instance.GOLMNENDKEE(KBHLJDGLNMJ))
				{
					Singleton<AHLDGDCHIPA>.Instance.CEFACMAMGJM(KBHLJDGLNMJ);
				}
				LoggerHelper.Info("卸载场景资源: " + KBHLJDGLNMJ + " (最后一个实例)");
			}
		}
		catch (Exception ex)
		{
			LoggerHelper.Error("卸载场景：" + KBHLJDGLNMJ + "发生异常：" + ex);
		}
	}

	private void NGJIPGLLGGA()
	{
		if (OOCFCEBPMKK.Count != 0)
		{
			KNEEMIAELOH kNEEMIAELOH = OOCFCEBPMKK.get_Item(0);
			if (!(Time.unscaledTime - kNEEMIAELOH.AMGIJJJKFDH < 5f))
			{
				OOCFCEBPMKK.RemoveAt(0);
				AFJJDKBNKKI(kNEEMIAELOH.IHDOLLGDFEG);
			}
		}
	}

	private void EDDBPNPIMMH(OPAIOHOAACK IHDOLLGDFEG)
	{
		if (IHDOLLGDFEG == OPAIOHOAACK.None)
		{
			return;
		}
		for (int i = 0; i < OOCFCEBPMKK.Count; i++)
		{
			if (OOCFCEBPMKK.get_Item(i).IHDOLLGDFEG == IHDOLLGDFEG)
			{
				OOCFCEBPMKK.RemoveAt(i);
				break;
			}
		}
	}

	public override void HIMGLOBHPPI()
	{
		base.HIMGLOBHPPI();
		foreach (IMHOCDOPHBO item in ACJKOHCLDCH)
		{
			item.GEAJDHIDIHL();
		}
	}

	private void GCFNGOHIMIM(OPAIOHOAACK IHDOLLGDFEG, Action<AsyncOperation> MGHDIDGGBOH = null)
	{
		BAOFHOIIFIO CS_0024_003C_003E8__locals8 = new BAOFHOIIFIO();
		LoggerHelper.Info("SceneLoadSys InternalReleaseScene " + IHDOLLGDFEG);
		DMLIDEMNDFF.Remove(IHDOLLGDFEG);
		CS_0024_003C_003E8__locals8.baseScene = IFFHGPEIJDB(IHDOLLGDFEG);
		if (CS_0024_003C_003E8__locals8.baseScene == null)
		{
			LoggerHelper.Error("UnLoad Scene Error, Not Find Scene:" + IHDOLLGDFEG);
			return;
		}
		MFOJJCADFLK.OIGDDKFNLFK((OPAIOHOAACK loadingNextSceneType) =>
		{
			CS_0024_003C_003E8__locals8.baseScene.AFJJDKBNKKI();
		}, OPAIOHOAACK.None);
		if (!string.IsNullOrEmpty(CS_0024_003C_003E8__locals8.baseScene.DMLAAAJAFLL.IGCJFEMAFAG))
		{
			try
			{
				LHOIHJLKNLE(CS_0024_003C_003E8__locals8.baseScene.DMLAAAJAFLL.NKLOIHCAJOG, CS_0024_003C_003E8__locals8.baseScene.DMLAAAJAFLL.DFEGCAIJOBG, MGHDIDGGBOH);
			}
			catch (Exception ex)
			{
				LoggerHelper.Error("卸载场景：" + CS_0024_003C_003E8__locals8.baseScene.DMLAAAJAFLL.IGCJFEMAFAG + "发生异常：" + ex);
			}
		}
		ACJKOHCLDCH.Remove(CS_0024_003C_003E8__locals8.baseScene);
	}

	public override void OPHOBEECLBC()
	{
		base.OPHOBEECLBC();
		foreach (IMHOCDOPHBO item in ACJKOHCLDCH)
		{
			item.KLNJDLJHDPK();
		}
	}

	public FBMILMFLJFI.MMEKPANJAHC JGPPBJDNMEE(OPAIOHOAACK IHDOLLGDFEG)
	{
		foreach (IMHOCDOPHBO item in DDFODIGBPDP)
		{
			if (item.OPAIOHOAACK == IHDOLLGDFEG)
			{
				return FBMILMFLJFI.MMEKPANJAHC.Loading;
			}
		}
		if (IFFHGPEIJDB(IHDOLLGDFEG) != null)
		{
			return FBMILMFLJFI.MMEKPANJAHC.Loaded;
		}
		return FBMILMFLJFI.MMEKPANJAHC.NoLoad;
	}

	public T IFFHGPEIJDB<T>() where T : IMHOCDOPHBO
	{
		foreach (IMHOCDOPHBO item in ACJKOHCLDCH)
		{
			if (item is T)
			{
				return item as T;
			}
		}
		return null;
	}
}
