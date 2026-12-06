using System;
using System.Runtime.CompilerServices;
using GF.DarKov.AVG;

public abstract class IAALFCDMKDI : HHPKDEMOEGM
{
	[CompilerGenerated]
	private sealed class KKLPNIEPOIN
	{
		public bool completed;

		public PHAMBNPEHFF request;

		public Action<bool> onComplete;

		public Action<bool> completeOnce;

		public IAALFCDMKDI _003C_003E4__this;

		public BFBBAKLDKEM context;

		public Action _003C_003E9__3;

		public KKLPNIEPOIN()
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

		internal void EOMCHGMCIEO(bool requestSuccess)
		{
			if (completed || !requestSuccess || !_003C_003E4__this.JLLNDKCPGDC(context) || (request != null && !request.DOGHIDEMFJP))
			{
				completeOnce(obj: false);
				return;
			}
			request?.KOBFAMOINMD();
			PLNONEOOCND(context, () =>
			{
				if (completed || !_003C_003E4__this.JLLNDKCPGDC(context) || (request != null && !request.DOGHIDEMFJP))
				{
					completeOnce(obj: false);
					return;
				}
				try
				{
					_003C_003E4__this.JLDHPONMAKF(context, completeOnce);
				}
				catch (Exception arg)
				{
					ICGIBJMKKJL.HCACLDKOOCC($"[NpcDialog] Presentation failed tree:{context.FCILFNOMKLC}\n{arg}");
					completeOnce(obj: false);
				}
			});
		}

		internal void KNALEOIMAPI()
		{
			completeOnce(obj: false);
		}

		internal void MOFDLIPEOOL()
		{
			if (completed || !_003C_003E4__this.JLLNDKCPGDC(context) || (request != null && !request.DOGHIDEMFJP))
			{
				completeOnce(obj: false);
				return;
			}
			try
			{
				_003C_003E4__this.JLDHPONMAKF(context, completeOnce);
			}
			catch (Exception arg)
			{
				ICGIBJMKKJL.HCACLDKOOCC($"[NpcDialog] Presentation failed tree:{context.FCILFNOMKLC}\n{arg}");
				completeOnce(obj: false);
			}
		}

		internal void HPMDKGCNBAM(bool success)
		{
			if (!completed)
			{
				completed = true;
				request?.Dispose();
				onComplete?.Invoke(success);
			}
		}
	}

	[CompilerGenerated]
	private sealed class BPJOPJGNOEH
	{
		public FPMDKMGFNJP avgSystem;

		public Action<DarKovAVGFinishResult> onAvgFinished;

		public BFBBAKLDKEM context;

		public Action onComplete;

		internal void GDADAMKJIJF(DarKovAVGFinishResult result)
		{
			avgSystem.HGOLLIJAOMA -= onAvgFinished;
			DMAIBPDOCDD.OGEJIHNMBNJ?.KNOKJMKGCIC(CCNEBECGFIL: false);
			if (result.Reason == JOLFJKEJHFD.Error)
			{
				ICGIBJMKKJL.HCACLDKOOCC($"[NpcDialog] 新暗区AVG playback failed dialogTree:{context.FCILFNOMKLC} avgId:{context.PMOCHBFCGAP} error:{result.Error}");
			}
			onComplete?.Invoke();
		}

		public BPJOPJGNOEH()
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
	private sealed class PEOOHOBINDH
	{
		public Action<bool> onComplete;

		internal void JNEJCHNAILI(int errorCode)
		{
			onComplete?.Invoke(errorCode == -1000001);
		}

		public PEOOHOBINDH()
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

	protected IAALFCDMKDI()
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

	public void MKKPEKFIKKB(BFBBAKLDKEM LBAGFFMFJLC, Action<bool> NBMEINEPCOJ)
	{
		KKLPNIEPOIN CS_0024_003C_003E8__locals40 = new KKLPNIEPOIN();
		CS_0024_003C_003E8__locals40.onComplete = NBMEINEPCOJ;
		CS_0024_003C_003E8__locals40._003C_003E4__this = this;
		CS_0024_003C_003E8__locals40.context = LBAGFFMFJLC;
		CS_0024_003C_003E8__locals40.request = null;
		CS_0024_003C_003E8__locals40.completed = false;
		CS_0024_003C_003E8__locals40.completeOnce = (bool success) =>
		{
			if (!CS_0024_003C_003E8__locals40.completed)
			{
				CS_0024_003C_003E8__locals40.completed = true;
				CS_0024_003C_003E8__locals40.request?.Dispose();
				CS_0024_003C_003E8__locals40.onComplete?.Invoke(success);
			}
		};
		if (!JLLNDKCPGDC(CS_0024_003C_003E8__locals40.context))
		{
			ICGIBJMKKJL.JDBICMFCDPD($"[NpcDialog] Executor CanExecute failed effect:{CS_0024_003C_003E8__locals40.context?.OJCCLPHJJGB ?? 0} tree:{CS_0024_003C_003E8__locals40.context?.FCILFNOMKLC ?? 0}");
			CS_0024_003C_003E8__locals40.completeOnce(obj: false);
			return;
		}
		NOIBENINIII nOIBENINIII = CS_0024_003C_003E8__locals40.context.DLDBBPBFGFI;
		if (nOIBENINIII != null && nOIBENINIII.BINOPALHLCI && !PHAMBNPEHFF.DDIJJIGFKNO(CS_0024_003C_003E8__locals40.context.DLDBBPBFGFI, CS_0024_003C_003E8__locals40.context.KNKKPAIPJGC, out CS_0024_003C_003E8__locals40.request, () =>
		{
			CS_0024_003C_003E8__locals40.completeOnce(obj: false);
		}))
		{
			CS_0024_003C_003E8__locals40.completeOnce(obj: false);
			return;
		}
		DGBODJICFGI(CS_0024_003C_003E8__locals40.context, (bool requestSuccess) =>
		{
			if (CS_0024_003C_003E8__locals40.completed || !requestSuccess || !CS_0024_003C_003E8__locals40._003C_003E4__this.JLLNDKCPGDC(CS_0024_003C_003E8__locals40.context) || (CS_0024_003C_003E8__locals40.request != null && !CS_0024_003C_003E8__locals40.request.DOGHIDEMFJP))
			{
				CS_0024_003C_003E8__locals40.completeOnce(obj: false);
			}
			else
			{
				CS_0024_003C_003E8__locals40.request?.KOBFAMOINMD();
				PLNONEOOCND(CS_0024_003C_003E8__locals40.context, () =>
				{
					if (CS_0024_003C_003E8__locals40.completed || !CS_0024_003C_003E8__locals40._003C_003E4__this.JLLNDKCPGDC(CS_0024_003C_003E8__locals40.context) || (CS_0024_003C_003E8__locals40.request != null && !CS_0024_003C_003E8__locals40.request.DOGHIDEMFJP))
					{
						CS_0024_003C_003E8__locals40.completeOnce(obj: false);
						return;
					}
					try
					{
						CS_0024_003C_003E8__locals40._003C_003E4__this.JLDHPONMAKF(CS_0024_003C_003E8__locals40.context, CS_0024_003C_003E8__locals40.completeOnce);
					}
					catch (Exception arg)
					{
						ICGIBJMKKJL.HCACLDKOOCC($"[NpcDialog] Presentation failed tree:{CS_0024_003C_003E8__locals40.context.FCILFNOMKLC}\n{arg}");
						CS_0024_003C_003E8__locals40.completeOnce(obj: false);
					}
				});
			}
		});
	}

	public virtual bool JLLNDKCPGDC(BFBBAKLDKEM LBAGFFMFJLC)
	{
		if (LBAGFFMFJLC?.KNKKPAIPJGC != null && LBAGFFMFJLC.KNKKPAIPJGC.IGIGMFBACPM && !LBAGFFMFJLC.KNKKPAIPJGC.ILBCCJGNAGL && LBAGFFMFJLC.ABFIBOMEJBN != null && !LBAGFFMFJLC.ABFIBOMEJBN.LPIMLEKMGJH && LBAGFFMFJLC.BIJBHFFLLCI != null && (LBAGFFMFJLC.KNKKPAIPJGC.EJNJEKKMDMC != 0 || GOAIDBIOMNI.IBJEAHIJELJ(LBAGFFMFJLC.KNKKPAIPJGC)))
		{
			return LBAGFFMFJLC.FCILFNOMKLC != 0;
		}
		return false;
	}

	private static void DGBODJICFGI(BFBBAKLDKEM LBAGFFMFJLC, Action<bool> NBMEINEPCOJ)
	{
		PEOOHOBINDH CS_0024_003C_003E8__locals4 = new PEOOHOBINDH();
		CS_0024_003C_003E8__locals4.onComplete = NBMEINEPCOJ;
		FNEKHALEMCP fNEKHALEMCP = IFDFPIGHBAG.LBNEBCGOFEG<FNEKHALEMCP>();
		if (fNEKHALEMCP == null)
		{
			ICGIBJMKKJL.JDBICMFCDPD($"[NpcDialog] NpcDialog op system missing npc:{LBAGFFMFJLC.KNKKPAIPJGC.EJNJEKKMDMC} tree:{LBAGFFMFJLC.FCILFNOMKLC}");
			CS_0024_003C_003E8__locals4.onComplete?.Invoke(obj: false);
		}
		else if (!fNEKHALEMCP.FEFCMDCNIAL(LBAGFFMFJLC.KNKKPAIPJGC.EJNJEKKMDMC, LBAGFFMFJLC.FCILFNOMKLC, (int errorCode) =>
		{
			CS_0024_003C_003E8__locals4.onComplete?.Invoke(errorCode == -1000001);
		}).KACFPBGMEPG())
		{
			CS_0024_003C_003E8__locals4.onComplete?.Invoke(obj: false);
		}
	}

	protected virtual void JLDHPONMAKF(BFBBAKLDKEM LBAGFFMFJLC, Action<bool> NBMEINEPCOJ)
	{
		NBMEINEPCOJ?.Invoke(obj: true);
	}

	private static void PLNONEOOCND(BFBBAKLDKEM LBAGFFMFJLC, Action NBMEINEPCOJ)
	{
		BPJOPJGNOEH CS_0024_003C_003E8__locals38 = new BPJOPJGNOEH();
		CS_0024_003C_003E8__locals38.context = LBAGFFMFJLC;
		CS_0024_003C_003E8__locals38.onComplete = NBMEINEPCOJ;
		if (CS_0024_003C_003E8__locals38.context.PMOCHBFCGAP == 0)
		{
			CS_0024_003C_003E8__locals38.onComplete?.Invoke();
			return;
		}
		try
		{
			if (LKPKEOCIFAI.FHCMALIINBI.GetDataById(CS_0024_003C_003E8__locals38.context.PMOCHBFCGAP, ignoreEmpty: true) == null)
			{
				ICGIBJMKKJL.HCACLDKOOCC($"[NpcDialog] Invalid avg_plot_id. EsAvgPlotData missing dialogTree:{CS_0024_003C_003E8__locals38.context.FCILFNOMKLC} avgId:{CS_0024_003C_003E8__locals38.context.PMOCHBFCGAP}");
				CS_0024_003C_003E8__locals38.onComplete?.Invoke();
				return;
			}
		}
		catch (Exception arg)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[NpcDialog] Failed to load EsAvgPlotData dialogTree:{CS_0024_003C_003E8__locals38.context.FCILFNOMKLC} avgId:{CS_0024_003C_003E8__locals38.context.PMOCHBFCGAP}\n{arg}");
			CS_0024_003C_003E8__locals38.onComplete?.Invoke();
			return;
		}
		CS_0024_003C_003E8__locals38.avgSystem = PMOPOAMOAHO.KKEFBKJAOGA<FPMDKMGFNJP>();
		if (CS_0024_003C_003E8__locals38.avgSystem == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[NpcDialog] DarKovAVGSystem unavailable dialogTree:{CS_0024_003C_003E8__locals38.context.FCILFNOMKLC} avgId:{CS_0024_003C_003E8__locals38.context.PMOCHBFCGAP}");
			CS_0024_003C_003E8__locals38.onComplete?.Invoke();
			return;
		}
		if (CS_0024_003C_003E8__locals38.avgSystem.FOKJCICPHJH)
		{
			ICGIBJMKKJL.JDBICMFCDPD($"[NpcDialog] 新暗区AVG is busy, skip dialogTree:{CS_0024_003C_003E8__locals38.context.FCILFNOMKLC} avgId:{CS_0024_003C_003E8__locals38.context.PMOCHBFCGAP}");
			CS_0024_003C_003E8__locals38.onComplete?.Invoke();
			return;
		}
		CS_0024_003C_003E8__locals38.onAvgFinished = null;
		CS_0024_003C_003E8__locals38.onAvgFinished = (DarKovAVGFinishResult result) =>
		{
			CS_0024_003C_003E8__locals38.avgSystem.HGOLLIJAOMA -= CS_0024_003C_003E8__locals38.onAvgFinished;
			DMAIBPDOCDD.OGEJIHNMBNJ?.KNOKJMKGCIC(CCNEBECGFIL: false);
			if (result.Reason == JOLFJKEJHFD.Error)
			{
				ICGIBJMKKJL.HCACLDKOOCC($"[NpcDialog] 新暗区AVG playback failed dialogTree:{CS_0024_003C_003E8__locals38.context.FCILFNOMKLC} avgId:{CS_0024_003C_003E8__locals38.context.PMOCHBFCGAP} error:{result.Error}");
			}
			CS_0024_003C_003E8__locals38.onComplete?.Invoke();
		};
		CS_0024_003C_003E8__locals38.avgSystem.HGOLLIJAOMA += CS_0024_003C_003E8__locals38.onAvgFinished;
		try
		{
			DMAIBPDOCDD.OGEJIHNMBNJ?.KNOKJMKGCIC(CCNEBECGFIL: true);
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Npc);
			string hIJCLIPIHLO = null;
			LKPOBDHKNKA lKPOBDHKNKA = JCFBEKBMEJI.DALEECININJ;
			if (CS_0024_003C_003E8__locals38.context.BJJDGJBHGNC != 0 && lKPOBDHKNKA != null && lKPOBDHKNKA.KMPCABJPFMF(CS_0024_003C_003E8__locals38.context.BJJDGJBHGNC, out var NLNIODAMACF) && NLNIODAMACF != null)
			{
				hIJCLIPIHLO = NLNIODAMACF.MOLMKCBPIAH;
			}
			CS_0024_003C_003E8__locals38.avgSystem.PADJHECFOCO(CS_0024_003C_003E8__locals38.context.PMOCHBFCGAP, hIJCLIPIHLO);
		}
		catch (Exception arg2)
		{
			CS_0024_003C_003E8__locals38.avgSystem.HGOLLIJAOMA -= CS_0024_003C_003E8__locals38.onAvgFinished;
			DMAIBPDOCDD.OGEJIHNMBNJ?.KNOKJMKGCIC(CCNEBECGFIL: false);
			ICGIBJMKKJL.HCACLDKOOCC($"[NpcDialog] 新暗区AVG playback threw exception dialogTree:{CS_0024_003C_003E8__locals38.context.FCILFNOMKLC} avgId:{CS_0024_003C_003E8__locals38.context.PMOCHBFCGAP}\n{arg2}");
			CS_0024_003C_003E8__locals38.onComplete?.Invoke();
		}
	}
}
