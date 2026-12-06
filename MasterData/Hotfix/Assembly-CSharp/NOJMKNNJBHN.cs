using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GF.DarKov.AVG;
using UnityEngine;

internal sealed class NOJMKNNJBHN
{
	private sealed class FEDKMMIHILG
	{
		public uint BJHIGAPDGBP;

		public string GAOCGIAIMNH;

		public Action<DarKovAVGFinishResult> EKNGGLBKLLF;

		public FEDKMMIHILG()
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

	[CompilerGenerated]
	private sealed class JDBAEOMIEGM
	{
		public FEDKMMIHILG request;

		public NOJMKNNJBHN _003C_003E4__this;

		public JDBAEOMIEGM()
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

		internal void BHBLHLFKGDO(DarKovAVGFinishResult result)
		{
			_003C_003E4__this.IBNGOMEDHEE(request, result);
		}
	}

	private readonly Queue<FEDKMMIHILG> NKEGHGCDDLM = new Queue<FEDKMMIHILG>();

	private readonly Func<IKFNHNKFFBA> KBCICFIIJLF;

	private IKFNHNKFFBA ADJLDNENEON;

	private FEDKMMIHILG APIGPEMABDD;

	private bool DGAKCMHNPFG;

	private bool FMEMIOAECJB;

	private LNBFEPOACDO BKKKCAOGFGF;

	public bool EHMAGDIPOEF
	{
		get
		{
			if (APIGPEMABDD == null && NKEGHGCDDLM.Count <= 0)
			{
				return ADJLDNENEON != null;
			}
			return true;
		}
	}

	public LNBFEPOACDO AOKHNOKFMIC
	{
		get
		{
			LNBFEPOACDO result = ADJLDNENEON?.AOKHNOKFMIC ?? BKKKCAOGFGF;
			result.GCKEKIHDCJN = APIGPEMABDD != null;
			result.OKLHLPMFEBE = NKEGHGCDDLM.Count;
			return result;
		}
	}

	private void FIMILLODBMF()
	{
		IKFNHNKFFBA aDJLDNENEON = ADJLDNENEON;
		ADJLDNENEON = null;
		if (aDJLDNENEON == null)
		{
			return;
		}
		BKKKCAOGFGF = aDJLDNENEON.AOKHNOKFMIC;
		try
		{
			aDJLDNENEON.Dispose();
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	internal static void AIBANLGPMHI(Action<DarKovAVGFinishResult> JJKNCOLEFOO, DarKovAVGFinishResult PLDNADKNAIA)
	{
		try
		{
			JJKNCOLEFOO?.Invoke(PLDNADKNAIA);
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	public void KGCAKNEOCGF(uint IHCHOJFOAAJ, Action<DarKovAVGFinishResult> JJKNCOLEFOO, string HIJCLIPIHLO = null)
	{
		if (FMEMIOAECJB)
		{
			AIBANLGPMHI(JJKNCOLEFOO, new DarKovAVGFinishResult(JOLFJKEJHFD.Aborted, string.Empty));
			return;
		}
		NKEGHGCDDLM.Enqueue(new FEDKMMIHILG
		{
			BJHIGAPDGBP = IHCHOJFOAAJ,
			EKNGGLBKLLF = JJKNCOLEFOO,
			GAOCGIAIMNH = HIJCLIPIHLO
		});
	}

	public void OFCHJEBIIKP()
	{
		if (FMEMIOAECJB)
		{
			return;
		}
		FMEMIOAECJB = true;
		FEDKMMIHILG aPIGPEMABDD = APIGPEMABDD;
		FEDKMMIHILG[] array = NKEGHGCDDLM.ToArray();
		string bHOGADKFOCF = ADJLDNENEON?.AOKHNOKFMIC.PGOIBKFGLIA ?? string.Empty;
		APIGPEMABDD = null;
		NKEGHGCDDLM.Clear();
		try
		{
			FIMILLODBMF();
			if (aPIGPEMABDD != null || array.Length != 0)
			{
				BKKKCAOGFGF.PBEJHPEPEMJ = JOLFJKEJHFD.Aborted;
				BKKKCAOGFGF.JELGLMDOMKP = string.Empty;
			}
			if (aPIGPEMABDD != null)
			{
				AIBANLGPMHI(aPIGPEMABDD.EKNGGLBKLLF, new DarKovAVGFinishResult(JOLFJKEJHFD.Aborted, bHOGADKFOCF));
			}
			FEDKMMIHILG[] array2 = array;
			for (int i = 0; i < array2.Length; i++)
			{
				AIBANLGPMHI(array2[i].EKNGGLBKLLF, new DarKovAVGFinishResult(JOLFJKEJHFD.Aborted, string.Empty));
			}
		}
		finally
		{
			FMEMIOAECJB = false;
		}
	}

	public NOJMKNNJBHN(Func<IKFNHNKFFBA> JHNCCCNFCBB)
	{
		KBCICFIIJLF = JHNCCCNFCBB;
	}

	private void IBNGOMEDHEE(FEDKMMIHILG FAMFIJKJMEL, DarKovAVGFinishResult PLDNADKNAIA)
	{
		if (APIGPEMABDD == FAMFIJKJMEL)
		{
			APIGPEMABDD = null;
			if (ADJLDNENEON != null)
			{
				BKKKCAOGFGF = ADJLDNENEON.AOKHNOKFMIC;
			}
			if (PLDNADKNAIA.Reason == JOLFJKEJHFD.Error || NKEGHGCDDLM.Count == 0)
			{
				FIMILLODBMF();
			}
			BKKKCAOGFGF.PBEJHPEPEMJ = PLDNADKNAIA.Reason;
			BKKKCAOGFGF.JELGLMDOMKP = PLDNADKNAIA.Error;
			AIBANLGPMHI(FAMFIJKJMEL.EKNGGLBKLLF, PLDNADKNAIA);
		}
	}

	public void OKLKJLAPMGP(float PHLIBECGKMO)
	{
		if (DGAKCMHNPFG || FMEMIOAECJB)
		{
			return;
		}
		DGAKCMHNPFG = true;
		try
		{
			JDBAEOMIEGM CS_0024_003C_003E8__locals8 = new JDBAEOMIEGM();
			CS_0024_003C_003E8__locals8._003C_003E4__this = this;
			if (APIGPEMABDD != null)
			{
				ADJLDNENEON.OKLKJLAPMGP(PHLIBECGKMO);
				return;
			}
			if (NKEGHGCDDLM.Count == 0)
			{
				FIMILLODBMF();
				return;
			}
			CS_0024_003C_003E8__locals8.request = NKEGHGCDDLM.Dequeue();
			APIGPEMABDD = CS_0024_003C_003E8__locals8.request;
			try
			{
				if (ADJLDNENEON == null)
				{
					ADJLDNENEON = KBCICFIIJLF();
				}
				ADJLDNENEON.PADJHECFOCO(CS_0024_003C_003E8__locals8.request.BJHIGAPDGBP, (DarKovAVGFinishResult result) =>
				{
					CS_0024_003C_003E8__locals8._003C_003E4__this.IBNGOMEDHEE(CS_0024_003C_003E8__locals8.request, result);
				}, CS_0024_003C_003E8__locals8.request.GAOCGIAIMNH);
			}
			catch (Exception ex)
			{
				IBNGOMEDHEE(CS_0024_003C_003E8__locals8.request, new DarKovAVGFinishResult(JOLFJKEJHFD.Error, string.Empty, ex.Message));
			}
		}
		catch (Exception ex2)
		{
			FEDKMMIHILG aPIGPEMABDD = APIGPEMABDD;
			if (aPIGPEMABDD != null)
			{
				IBNGOMEDHEE(aPIGPEMABDD, new DarKovAVGFinishResult(JOLFJKEJHFD.Error, string.Empty, ex2.Message));
			}
			else
			{
				Debug.LogException(ex2);
			}
		}
		finally
		{
			DGAKCMHNPFG = false;
		}
	}
}
