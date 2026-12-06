using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

internal sealed class NOICFGJDEAB : IDisposable
{
	private sealed class HLMEEGCJFMJ
	{
		public long BJHIGAPDGBP;

		public KMFPCHDNGGL BHHGAOODPKH;

		public Action<PJDONNPMDHF> DBHJHPLIEOB;

		public IDisposable EGGNJHAPOBA;

		public bool EBCPDOBOOHO;

		public bool EEMCNDPHLCJ;

		public bool DMIDCOOLEGC;

		public long NDFEPDLIEBA;

		public HLMEEGCJFMJ()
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
	private sealed class MKJJFDEDOFO
	{
		public NOICFGJDEAB _003C_003E4__this;

		public HLMEEGCJFMJ session;

		internal void NDLCNFBKNNO()
		{
			_003C_003E4__this.IBNGOMEDHEE(session, session.EEMCNDPHLCJ ? NDMOAIAPAIC.ContextInvalidated : NDMOAIAPAIC.TimedOut, -1, 0L);
		}

		public MKJJFDEDOFO()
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
	private sealed class IMBDPIAABAC
	{
		public NOICFGJDEAB _003C_003E4__this;

		public HLMEEGCJFMJ session;

		public PJMNKCIKCMK result;

		public IMBDPIAABAC()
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

		internal void JELHCKGPMLG()
		{
			_003C_003E4__this.IBNGOMEDHEE(session, NDMOAIAPAIC.SyncApplied, result.KFBBKDNAHNC, _003C_003E4__this.ODKIMJBIMPB.BBGPDEPEEIN);
		}
	}

	private const float LNHJFBPGKNH = 8f;

	private const float NGAJKFOPDLL = 0.5f;

	private readonly CAGFEEEHBJD ODKIMJBIMPB;

	private readonly JBHKPCPGEEO OKHPMICHGHP;

	private readonly ACAMFPFHCKC IHMNHMDGLLI;

	private readonly Dictionary<long, HLMEEGCJFMJ> FHMKLLCPJHE = new Dictionary<long, HLMEEGCJFMJ>();

	private long LPKDDLAODLJ;

	private bool DFLHPFILIPB;

	private static bool ENFLGAFEDIP(ELAACOMKCBN MDANKFBCFDK, ELAACOMKCBN KOKKONFAHHP)
	{
		if (!IGGEBPGCEDO(MDANKFBCFDK.FOGGPDJOKBP, KOKKONFAHHP.FOGGPDJOKBP) && !IGGEBPGCEDO(MDANKFBCFDK.FOGGPDJOKBP, KOKKONFAHHP.KKGEHCPMFDC) && !IGGEBPGCEDO(MDANKFBCFDK.KKGEHCPMFDC, KOKKONFAHHP.FOGGPDJOKBP) && !IGGEBPGCEDO(MDANKFBCFDK.KKGEHCPMFDC, KOKKONFAHHP.KKGEHCPMFDC))
		{
			return IGGEBPGCEDO(MDANKFBCFDK.DDHNBCIEOFM, KOKKONFAHHP.DDHNBCIEOFM);
		}
		return true;
	}

	public NOICFGJDEAB(CAGFEEEHBJD AMJLLNFJIGC, JBHKPCPGEEO NFACMNFFJBC, ACAMFPFHCKC HKNLNMNDKMN)
	{
		ODKIMJBIMPB = AMJLLNFJIGC ?? throw new ArgumentNullException("stateChanges");
		OKHPMICHGHP = NFACMNFFJBC ?? throw new ArgumentNullException("timeoutScheduler");
		IHMNHMDGLLI = HKNLNMNDKMN ?? throw new ArgumentNullException("snapshotReader");
		ODKIMJBIMPB.DMHBIJDDLPH += DNDBKIGAABC;
	}

	public void PPFGILDGMPL(long LPOHIHMLBPO)
	{
		if (FHMKLLCPJHE.TryGetValue(LPOHIHMLBPO, out var value))
		{
			IBNGOMEDHEE(value, NDMOAIAPAIC.DispatchRejected, -1, 0L);
		}
	}

	public void Dispose()
	{
		if (DFLHPFILIPB)
		{
			return;
		}
		DFLHPFILIPB = true;
		ODKIMJBIMPB.DMHBIJDDLPH -= DNDBKIGAABC;
		foreach (KeyValuePair<long, HLMEEGCJFMJ> item in FHMKLLCPJHE)
		{
			item.Value.EGGNJHAPOBA?.Dispose();
		}
		FHMKLLCPJHE.Clear();
	}

	private static bool IGGEBPGCEDO(ALMNMNOGBOG MDANKFBCFDK, ALMNMNOGBOG KOKKONFAHHP)
	{
		if (MDANKFBCFDK.KHIFOHEADAK || KOKKONFAHHP.KHIFOHEADAK || MDANKFBCFDK.MJIMGKGBCKN != KOKKONFAHHP.MJIMGKGBCKN)
		{
			return false;
		}
		if (!MDANKFBCFDK.IAHBOAKDDCK && !KOKKONFAHHP.IAHBOAKDDCK)
		{
			return ALMNMNOGBOG.DPCKPIFHMEG(MDANKFBCFDK, KOKKONFAHHP);
		}
		return true;
	}

	private void DNDBKIGAABC(GLMABCPIIJK FBEPNMGECPC)
	{
		if (DFLHPFILIPB || FBEPNMGECPC == null || FBEPNMGECPC.ACICCCDGLIF)
		{
			return;
		}
		List<HLMEEGCJFMJ> list = new List<HLMEEGCJFMJ>(FHMKLLCPJHE.Values);
		for (int i = 0; i < list.Count; i++)
		{
			HLMEEGCJFMJ hLMEEGCJFMJ = list.get_Item(i);
			ELAACOMKCBN lOPKEJPFBGK = hLMEEGCJFMJ.BHHGAOODPKH.LOPKEJPFBGK;
			if (FBEPNMGECPC.GACGPBCKFGJ && lOPKEJPFBGK.ENIDOJAPAJI && (lOPKEJPFBGK.FOGGPDJOKBP.MJIMGKGBCKN == OEMMKKMNBFF.TempBag || lOPKEJPFBGK.KKGEHCPMFDC.MJIMGKGBCKN == OEMMKKMNBFF.TempBag) && IHMNHMDGLLI.AKOKGHPMGBB(AKNCLIAODDB: true, GCKHPLFNGBA: true).FDINEFJJAFO != lOPKEJPFBGK.LFOBBMOAEMJ.FDINEFJJAFO)
			{
				hLMEEGCJFMJ.EEMCNDPHLCJ = true;
				if (hLMEEGCJFMJ.EBCPDOBOOHO)
				{
					IBNGOMEDHEE(hLMEEGCJFMJ, NDMOAIAPAIC.ContextInvalidated, -1, 0L);
				}
			}
			else if (!hLMEEGCJFMJ.EEMCNDPHLCJ && FBEPNMGECPC.LOJJJJDGOKB > hLMEEGCJFMJ.BHHGAOODPKH.ILKIDKHGBLI && DGOFJBBGMOF.EFCMENNDHPI(FBEPNMGECPC, hLMEEGCJFMJ.BHHGAOODPKH.LOPKEJPFBGK) && (!hLMEEGCJFMJ.BHHGAOODPKH.LOPKEJPFBGK.ENIDOJAPAJI || (FBEPNMGECPC.IGCLOCCBIIE == HKEOPOAOJCC.Server && DGOFJBBGMOF.NDAHNMOHOLO(IHMNHMDGLLI.AKOKGHPMGBB(AKNCLIAODDB: true, GCKHPLFNGBA: true), hLMEEGCJFMJ.BHHGAOODPKH.LOPKEJPFBGK))))
			{
				hLMEEGCJFMJ.DMIDCOOLEGC = true;
				hLMEEGCJFMJ.NDFEPDLIEBA = FBEPNMGECPC.LOJJJJDGOKB;
				if (hLMEEGCJFMJ.EBCPDOBOOHO)
				{
					IBNGOMEDHEE(hLMEEGCJFMJ, NDMOAIAPAIC.SyncApplied, 0, FBEPNMGECPC.LOJJJJDGOKB);
				}
			}
		}
	}

	private void IBNGOMEDHEE(HLMEEGCJFMJ GJJGFHGGOGN, NDMOAIAPAIC FGFDEEDIBAO, int JENJHNLHGFO, long GNKHJDPMKDF, HFBEGANMDIB KJKNNLJPJHC = HFBEGANMDIB.None)
	{
		if (GJJGFHGGOGN != null && FHMKLLCPJHE.Remove(GJJGFHGGOGN.BJHIGAPDGBP))
		{
			GJJGFHGGOGN.EGGNJHAPOBA?.Dispose();
			GJJGFHGGOGN.EGGNJHAPOBA = null;
			GJJGFHGGOGN.DBHJHPLIEOB?.Invoke(new PJDONNPMDHF(GJJGFHGGOGN.BJHIGAPDGBP, FGFDEEDIBAO, GJJGFHGGOGN.BHHGAOODPKH, JENJHNLHGFO, GNKHJDPMKDF, KJKNNLJPJHC));
		}
	}

	public void CJHECOEEACD(long LPOHIHMLBPO, PJMNKCIKCMK PLDNADKNAIA)
	{
		IMBDPIAABAC CS_0024_003C_003E8__locals32 = new IMBDPIAABAC();
		CS_0024_003C_003E8__locals32._003C_003E4__this = this;
		CS_0024_003C_003E8__locals32.result = PLDNADKNAIA;
		if (!FHMKLLCPJHE.TryGetValue(LPOHIHMLBPO, out CS_0024_003C_003E8__locals32.session))
		{
			return;
		}
		if (CS_0024_003C_003E8__locals32.session.EEMCNDPHLCJ)
		{
			IBNGOMEDHEE(CS_0024_003C_003E8__locals32.session, NDMOAIAPAIC.ContextInvalidated, -1, 0L);
			return;
		}
		if (!CS_0024_003C_003E8__locals32.result.FFLPOHGNOJL)
		{
			IBNGOMEDHEE(CS_0024_003C_003E8__locals32.session, NDMOAIAPAIC.ServerRejected, CS_0024_003C_003E8__locals32.result.KFBBKDNAHNC, 0L, CS_0024_003C_003E8__locals32.result.MBMIALKNAIK);
			return;
		}
		CS_0024_003C_003E8__locals32.session.EBCPDOBOOHO = true;
		CS_0024_003C_003E8__locals32.session.DBHJHPLIEOB?.Invoke(new PJDONNPMDHF(CS_0024_003C_003E8__locals32.session.BJHIGAPDGBP, NDMOAIAPAIC.ServerAccepted, CS_0024_003C_003E8__locals32.session.BHHGAOODPKH, CS_0024_003C_003E8__locals32.result.KFBBKDNAHNC, 0L));
		if (CS_0024_003C_003E8__locals32.session.BHHGAOODPKH.BDNAKAFJKGE == PLCPOBLIECB.CommandAccepted)
		{
			IBNGOMEDHEE(CS_0024_003C_003E8__locals32.session, NDMOAIAPAIC.SyncApplied, CS_0024_003C_003E8__locals32.result.KFBBKDNAHNC, ODKIMJBIMPB.BBGPDEPEEIN);
		}
		else if (CS_0024_003C_003E8__locals32.session.BHHGAOODPKH.BDNAKAFJKGE == PLCPOBLIECB.AuthoritativeSyncOrCommandAcceptedGrace)
		{
			if (CS_0024_003C_003E8__locals32.session.DMIDCOOLEGC)
			{
				IBNGOMEDHEE(CS_0024_003C_003E8__locals32.session, NDMOAIAPAIC.SyncApplied, CS_0024_003C_003E8__locals32.result.KFBBKDNAHNC, CS_0024_003C_003E8__locals32.session.NDFEPDLIEBA);
				return;
			}
			CS_0024_003C_003E8__locals32.session.EGGNJHAPOBA?.Dispose();
			CS_0024_003C_003E8__locals32.session.EGGNJHAPOBA = OKHPMICHGHP.POPPCEFMANC(0.5f, () =>
			{
				CS_0024_003C_003E8__locals32._003C_003E4__this.IBNGOMEDHEE(CS_0024_003C_003E8__locals32.session, NDMOAIAPAIC.SyncApplied, CS_0024_003C_003E8__locals32.result.KFBBKDNAHNC, CS_0024_003C_003E8__locals32._003C_003E4__this.ODKIMJBIMPB.BBGPDEPEEIN);
			});
		}
		else if (CS_0024_003C_003E8__locals32.session.DMIDCOOLEGC)
		{
			IBNGOMEDHEE(CS_0024_003C_003E8__locals32.session, NDMOAIAPAIC.SyncApplied, CS_0024_003C_003E8__locals32.result.KFBBKDNAHNC, CS_0024_003C_003E8__locals32.session.NDFEPDLIEBA);
		}
	}

	public bool DDIJJIGFKNO(KMFPCHDNGGL EKKHGACDHMG, Action<PJDONNPMDHF> BLFLOMDMKJH, out long LPOHIHMLBPO, out string ACDPFEEBAEG)
	{
		MKJJFDEDOFO CS_0024_003C_003E8__locals7 = new MKJJFDEDOFO();
		CS_0024_003C_003E8__locals7._003C_003E4__this = this;
		LPOHIHMLBPO = 0L;
		ACDPFEEBAEG = string.Empty;
		if (DFLHPFILIPB || EKKHGACDHMG.LOPKEJPFBGK == null)
		{
			return false;
		}
		foreach (KeyValuePair<long, HLMEEGCJFMJ> item in FHMKLLCPJHE)
		{
			if (ENFLGAFEDIP(item.Value.BHHGAOODPKH.LOPKEJPFBGK, EKKHGACDHMG.LOPKEJPFBGK))
			{
				return false;
			}
		}
		LPOHIHMLBPO = ++LPKDDLAODLJ;
		CS_0024_003C_003E8__locals7.session = new HLMEEGCJFMJ
		{
			BJHIGAPDGBP = LPOHIHMLBPO,
			BHHGAOODPKH = EKKHGACDHMG,
			DBHJHPLIEOB = BLFLOMDMKJH
		};
		CS_0024_003C_003E8__locals7.session.EGGNJHAPOBA = OKHPMICHGHP.POPPCEFMANC(8f, () =>
		{
			CS_0024_003C_003E8__locals7._003C_003E4__this.IBNGOMEDHEE(CS_0024_003C_003E8__locals7.session, CS_0024_003C_003E8__locals7.session.EEMCNDPHLCJ ? NDMOAIAPAIC.ContextInvalidated : NDMOAIAPAIC.TimedOut, -1, 0L);
		});
		FHMKLLCPJHE.Add(LPOHIHMLBPO, CS_0024_003C_003E8__locals7.session);
		BLFLOMDMKJH?.Invoke(new PJDONNPMDHF(LPOHIHMLBPO, NDMOAIAPAIC.Dispatched, EKKHGACDHMG, 0, 0L));
		return true;
	}
}
