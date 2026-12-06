using System;
using UnityEngine;

namespace GF.DarKov.AVG;

internal sealed class DarKovAVGCustomLive2dSession : MonoBehaviour
{
	private sealed class AHFDIAOIAGD : IDisposable
	{
		private DarKovAVGCustomLive2dSession CLFOFPABCMD;

		internal AHFDIAOIAGD(DarKovAVGCustomLive2dSession GJJGFHGGOGN)
		{
			CLFOFPABCMD = GJJGFHGGOGN;
		}

		public void Dispose()
		{
			DarKovAVGCustomLive2dSession cLFOFPABCMD = CLFOFPABCMD;
			CLFOFPABCMD = null;
			if (cLFOFPABCMD != null)
			{
				cLFOFPABCMD.OJAKCAPLHAF();
			}
		}
	}

	private static DarKovAVGCustomLive2dSession HIBKCGELMJI;

	private int JBAJGAAGBNA;

	private int NNFNCHHAGII = -1;

	private bool HBEMINHNHFF;

	private void CHLINNNHAOE()
	{
		NNFNCHHAGII = -1;
		try
		{
			if (HBEMINHNHFF)
			{
				HBEMINHNHFF = false;
				global::MHBIAGNFBKD<KCEMGIFGEAP>.EEHDNOKMDPB().GCOIBHGFMOC();
			}
		}
		finally
		{
			NCFGGHHJPFB();
		}
	}

	private void Update()
	{
		if (JBAJGAAGBNA == 0 && NNFNCHHAGII >= 0 && Time.frameCount > NNFNCHHAGII)
		{
			CHLINNNHAOE();
		}
	}

	private void OJAKCAPLHAF()
	{
		if (JBAJGAAGBNA > 0 && --JBAJGAAGBNA == 0)
		{
			if (Application.isPlaying)
			{
				NNFNCHHAGII = Time.frameCount;
			}
			else
			{
				CHLINNNHAOE();
			}
		}
	}

	internal static IDisposable CGMPJKBBACA()
	{
		if (HIBKCGELMJI == null)
		{
			GameObject gameObject = new GameObject("DarKovAVG_CustomLive2dSession");
			HIBKCGELMJI = gameObject.AddComponent<DarKovAVGCustomLive2dSession>();
			if (Application.isPlaying)
			{
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
			}
		}
		DarKovAVGCustomLive2dSession hIBKCGELMJI = HIBKCGELMJI;
		if (!hIBKCGELMJI.HBEMINHNHFF)
		{
			try
			{
				global::MHBIAGNFBKD<KCEMGIFGEAP>.EEHDNOKMDPB().LPGHBBNLIFA();
				KCEMGIFGEAP kCEMGIFGEAP = global::MHBIAGNFBKD<KCEMGIFGEAP>.EEHDNOKMDPB();
				if (kCEMGIFGEAP.HAGDABKHDIN == null || kCEMGIFGEAP.EDPHPKPNMKK == null || kCEMGIFGEAP.FMLIMIIDNLP == null)
				{
					throw new InvalidOperationException("自定义 Live2D 共享遮罩资源不完整");
				}
				hIBKCGELMJI.HBEMINHNHFF = true;
			}
			catch
			{
				try
				{
					global::MHBIAGNFBKD<KCEMGIFGEAP>.EEHDNOKMDPB().GCOIBHGFMOC();
				}
				finally
				{
					hIBKCGELMJI.NCFGGHHJPFB();
				}
				throw;
			}
		}
		hIBKCGELMJI.NNFNCHHAGII = -1;
		hIBKCGELMJI.JBAJGAAGBNA++;
		return new AHFDIAOIAGD(hIBKCGELMJI);
	}

	private void NCFGGHHJPFB()
	{
		if (HIBKCGELMJI == this)
		{
			HIBKCGELMJI = null;
		}
		if (Application.isPlaying)
		{
			UnityEngine.Object.Destroy(gameObject);
		}
		else
		{
			UnityEngine.Object.DestroyImmediate(gameObject);
		}
	}
}
