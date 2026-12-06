using System;
using System.Runtime.CompilerServices;
using LogEngine;

public abstract class CJPBKHCEOHB : ICNKKIBOOAG, DGOEIPLEGMG
{
	protected JMHJIGNADOP.FGKDCDDGFPB.JIOIFEKFMOM FJOHFBDLKDH;

	[CompilerGenerated]
	private uint PLHOAEDIKOJ__BackingField;

	[CompilerGenerated]
	private long OJDOMHDPAKH__BackingField;

	private bool OOKOFEIJDCB;

	private ulong HCLEFANICMD;

	private EHEGLACDBEJ DAJKJCGPHMJ;

	private GLMMPCMMOAN DHBIAGJBCBJ;

	private JMHJIGNADOP.FGKDCDDGFPB.PFDEDHDHDGC MGGKBOCFDKM;

	private FPMEMJGMAJF KCKLHPFLNHK;

	private bool BDHCBAHDMFN;

	public uint IFACBHJPAGH
	{
		[CompilerGenerated]
		get
		{
			return PLHOAEDIKOJ__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			PLHOAEDIKOJ__BackingField = value;
		}
	}

	public long PJIPLDBEADD
	{
		[CompilerGenerated]
		get
		{
			return OJDOMHDPAKH__BackingField;
		}
		[CompilerGenerated]
		set
		{
			OJDOMHDPAKH__BackingField = value;
		}
	}

	public GLMMPCMMOAN HJPMEOGPMFL => DHBIAGJBCBJ;

	public JMHJIGNADOP.FGKDCDDGFPB.PFDEDHDHDGC HKLODFBNAMB => MGGKBOCFDKM;

	protected virtual ulong BAHHJJOIEJL => 0uL;

	protected internal virtual bool KCLLOMLOGLL
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	protected internal virtual bool EPEONHAPBCG
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	protected internal virtual bool AMIGIGCCHFK
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public virtual bool LCNBMABLKPC
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public virtual bool BHMNKNMOPNK => LCNBMABLKPC;

	internal virtual bool BAMHOJONLLO
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	internal void IDLOEOIIEEP(JMHJIGNADOP.FGKDCDDGFPB.PFDEDHDHDGC BJKGGEDKHJI)
	{
		JLMICOGNMBA(GLMMPCMMOAN.Rejected, null, BJKGGEDKHJI);
	}

	protected virtual void OIEGONAHPML()
	{
	}

	private void BDJODAOBMLI()
	{
		try
		{
			OLBDJFHGJFG();
		}
		catch (Exception iLCDDLDDHCM)
		{
			KDKPPJBNPGP("OnExpire", iLCDDLDDHCM);
		}
	}

	private void PLNPPGJPKHD()
	{
		if (OOKOFEIJDCB)
		{
			JEHJMALFIAP?.DOEOEJNCDHJ?.JOBCIFKDCAJ(GetType(), HCLEFANICMD);
			OOKOFEIJDCB = false;
			HCLEFANICMD = 0uL;
		}
	}

	private void AHKLEHBMPBD(JMHJIGNADOP.FGKDCDDGFPB.PFDEDHDHDGC BJKGGEDKHJI)
	{
		try
		{
			OIOLHCBPMND(BJKGGEDKHJI);
		}
		catch (Exception iLCDDLDDHCM)
		{
			KDKPPJBNPGP("OnReject", iLCDDLDDHCM);
		}
	}

	protected virtual void OIOLHCBPMND(JMHJIGNADOP.FGKDCDDGFPB.PFDEDHDHDGC BJKGGEDKHJI)
	{
	}

	private bool KLONHGEMEGF(bool BKCDIAGMAEI)
	{
		if (!JEHJMALFIAP.NFNGGFIAHMF)
		{
			if (BKCDIAGMAEI && this is PGMKEDJOELM pGMKEDJOELM)
			{
				pGMKEDJOELM.DGIBEADBNLC("AdmissionBlocked reason=TimeSyncNotReady");
			}
			return true;
		}
		if (ANONFFFAHIH.IJPHMELIOHJ && !AMIGIGCCHFK)
		{
			if (BKCDIAGMAEI && this is PGMKEDJOELM pGMKEDJOELM2)
			{
				pGMKEDJOELM2.DGIBEADBNLC("AdmissionBlocked reason=GameplayFreezeGate");
			}
			return true;
		}
		if (LCNBMABLKPC && ANONFFFAHIH.EJCBMNDMHIE)
		{
			if (BKCDIAGMAEI)
			{
				ANONFFFAHIH.GIMOAIABDEF(this);
			}
			return true;
		}
		if (FEIBPPLPJJF())
		{
			return false;
		}
		ulong num = BAHHJJOIEJL;
		if (!JEHJMALFIAP.DOEOEJNCDHJ.PIGBKLHFGHF(GetType(), num))
		{
			return false;
		}
		if (BKCDIAGMAEI)
		{
			LEPKEAGPBKO.CMHFCBLMKEL($"TryExecute.Forbid 同类不可重复op已在途 type={GetType().Name} scope={num}");
		}
		return true;
	}

	internal void JLMICOGNMBA(GLMMPCMMOAN MOBLHFOFOGI, BAHDMNOPHGH FFGMMGJLELC, JMHJIGNADOP.FGKDCDDGFPB.PFDEDHDHDGC CLPIBAHMDDP)
	{
		if (MOBLHFOFOGI != GLMMPCMMOAN.None && DHBIAGJBCBJ == GLMMPCMMOAN.None)
		{
			DHBIAGJBCBJ = MOBLHFOFOGI;
			MGGKBOCFDKM = CLPIBAHMDDP;
			switch (MOBLHFOFOGI)
			{
			case GLMMPCMMOAN.Acked:
				OALDAADCFKG(FFGMMGJLELC);
				OFENBGEACPK();
				break;
			case GLMMPCMMOAN.Rejected:
				AHKLEHBMPBD(CLPIBAHMDDP);
				NMKONFHPKNP();
				break;
			case GLMMPCMMOAN.Absent:
				NMKONFHPKNP();
				break;
			case GLMMPCMMOAN.Expired:
				BDJODAOBMLI();
				OFENBGEACPK();
				break;
			case GLMMPCMMOAN.Settled:
				OFENBGEACPK();
				break;
			case GLMMPCMMOAN.LocalOnly:
				AIPHGJMMECH();
				break;
			default:
				KMMDEPPPFOL();
				break;
			}
		}
	}

	protected virtual void GOKOCNLLLKJ(BAHDMNOPHGH FFGMMGJLELC)
	{
	}

	private void NMKONFHPKNP()
	{
		try
		{
			BLDAIEKGHJG();
		}
		catch (Exception iLCDDLDDHCM)
		{
			KDKPPJBNPGP("OnCancelForeCast", iLCDDLDDHCM);
		}
	}

	public bool FKPPIKMIPEP()
	{
		if (JEHJMALFIAP != null)
		{
			return !KLONHGEMEGF(BKCDIAGMAEI: false);
		}
		return false;
	}

	public CMPOAHIFIBA IBFNLPOKECA()
	{
		if (KLONHGEMEGF(BKCDIAGMAEI: true))
		{
			return CMPOAHIFIBA.Forbid;
		}
		bool flag = !FEIBPPLPJJF();
		ulong num = (flag ? BAHHJJOIEJL : 0);
		DIAIBJMIOGG();
		AIIBAAAOEDI();
		DAJKJCGPHMJ = EHEGLACDBEJ.Predicted;
		if (BAMHOJONLLO)
		{
			return CMPOAHIFIBA.LocalOnly;
		}
		switch (OLGBGEFPJMO())
		{
		case KABMFHJOBHO.LocalOnly:
			return CMPOAHIFIBA.LocalOnly;
		case KABMFHJOBHO.Drop:
			return CMPOAHIFIBA.Forbid;
		default:
			EJKACELDLFE();
			DAJKJCGPHMJ = EHEGLACDBEJ.Pooled;
			if (flag)
			{
				JEHJMALFIAP.DOEOEJNCDHJ.OOGLEBGMADC(GetType(), num);
				HCLEFANICMD = num;
				OOKOFEIJDCB = true;
			}
			return CMPOAHIFIBA.Pooled;
		}
	}

	public abstract void EJKACELDLFE();

	public CJPBKHCEOHB JHLPLPFCOGG(uint DGACDGAGGHE, uint JAEAJPOPOIN)
	{
		FJOHFBDLKDH.BJHIGAPDGBP.Add(DGACDGAGGHE);
		FJOHFBDLKDH.BJHIGAPDGBP.Add(JAEAJPOPOIN);
		return this;
	}

	protected virtual void DIAIBJMIOGG()
	{
	}

	public CJPBKHCEOHB()
	{
		FJOHFBDLKDH = new JMHJIGNADOP.FGKDCDDGFPB.JIOIFEKFMOM();
	}

	private void CMECOAECOEO()
	{
		try
		{
			MHEEICBDOEE();
		}
		catch (Exception iLCDDLDDHCM)
		{
			KDKPPJBNPGP("OnRelease", iLCDDLDDHCM);
		}
	}

	protected void KFADDIPKINH(JMHJIGNADOP MEOJCIHJJNN, FPMEMJGMAJF JJKNCOLEFOO)
	{
		KCKLHPFLNHK = JJKNCOLEFOO;
		JEHJMALFIAP.AIJDIPCBEKJ(MEOJCIHJJNN, this);
	}

	public void GHBMOGLGNPK()
	{
		JLMICOGNMBA(GLMMPCMMOAN.Settled, null, JMHJIGNADOP.FGKDCDDGFPB.PFDEDHDHDGC.Normal);
	}

	private int OJBNMOJHHIN()
	{
		switch (DHBIAGJBCBJ)
		{
		case GLMMPCMMOAN.Acked:
		case GLMMPCMMOAN.LocalOnly:
			return -1000001;
		case GLMMPCMMOAN.Rejected:
			if (MGGKBOCFDKM != JMHJIGNADOP.FGKDCDDGFPB.PFDEDHDHDGC.BagFull)
			{
				return -1;
			}
			return -12502;
		default:
			return -1;
		}
	}

	public bool KACFPBGMEPG()
	{
		return JEHJMALFIAP.KACFPBGMEPG(this);
	}

	public abstract void AIIBAAAOEDI();

	internal void OJFDDFODFIJ()
	{
		DAJKJCGPHMJ = EHEGLACDBEJ.Created;
		DHBIAGJBCBJ = GLMMPCMMOAN.None;
		MGGKBOCFDKM = JMHJIGNADOP.FGKDCDDGFPB.PFDEDHDHDGC.Normal;
		KCKLHPFLNHK = null;
		BDHCBAHDMFN = false;
		OOKOFEIJDCB = false;
		HCLEFANICMD = 0uL;
		PJIPLDBEADD = 0L;
		IAFJDOGNNLM = default;
	}

	private void KDKPPJBNPGP(string KDCDDHOLFNO, Exception ILCDDLDDHCM)
	{
		LoggerHelper.Error($"[DarKovOp] 业务钩子异常 hook={KDCDDHOLFNO} type={GetType().Name} outcome={DHBIAGJBCBJ} ver={IAFJDOGNNLM}\n{ILCDDLDDHCM}");
	}

	private void AIPHGJMMECH()
	{
		try
		{
			OIEGONAHPML();
		}
		catch (Exception iLCDDLDDHCM)
		{
			KDKPPJBNPGP("OnLocalOnly", iLCDDLDDHCM);
		}
	}

	public void HBLIAAAFPEH()
	{
		FJOHFBDLKDH.BJHIGAPDGBP.Clear();
	}

	public virtual void KDOAIAJNBPB(uint OHIEAEDCIGB)
	{
	}

	protected virtual void BLDAIEKGHJG()
	{
	}

	private void OFENBGEACPK()
	{
		try
		{
			OBHDEJPIIHL();
		}
		catch (Exception iLCDDLDDHCM)
		{
			KDKPPJBNPGP("OnSettle", iLCDDLDDHCM);
		}
	}

	protected virtual void OLBDJFHGJFG()
	{
	}

	protected virtual void OBHDEJPIIHL()
	{
	}

	private void OALDAADCFKG(BAHDMNOPHGH FFGMMGJLELC)
	{
		try
		{
			GOKOCNLLLKJ(FFGMMGJLELC);
		}
		catch (Exception iLCDDLDDHCM)
		{
			KDKPPJBNPGP("OnMergeReceiveSuccess", iLCDDLDDHCM);
		}
	}

	public CJPBKHCEOHB JHLPLPFCOGG(uint DGACDGAGGHE, uint JAEAJPOPOIN, uint MIPEEHACPHH, uint OPNPOKNIPPN)
	{
		FJOHFBDLKDH.BJHIGAPDGBP.Add(DGACDGAGGHE);
		FJOHFBDLKDH.BJHIGAPDGBP.Add(JAEAJPOPOIN);
		FJOHFBDLKDH.BJHIGAPDGBP.Add(MIPEEHACPHH);
		FJOHFBDLKDH.BJHIGAPDGBP.Add(OPNPOKNIPPN);
		return this;
	}

	public void OGMFMEBFCBN(BAHDMNOPHGH FFGMMGJLELC)
	{
		JLMICOGNMBA(GLMMPCMMOAN.Acked, FFGMMGJLELC, JMHJIGNADOP.FGKDCDDGFPB.PFDEDHDHDGC.Normal);
	}

	internal static void LCDOPKDHIPE(FPMEMJGMAJF JJKNCOLEFOO, int JENJHNLHGFO, string GEBCLELHECC)
	{
		try
		{
			JJKNCOLEFOO(JENJHNLHGFO);
		}
		catch (Exception arg)
		{
			LoggerHelper.Error($"[DarKovOp] 结果回调异常 type={GEBCLELHECC} code={JENJHNLHGFO}\n{arg}");
		}
	}

	private GLMMPCMMOAN LPEJBEAGACG(EHEGLACDBEJ GEGHENLENEF)
	{
		if (BDHCBAHDMFN)
		{
			return GLMMPCMMOAN.Settled;
		}
		if (GEGHENLENEF != EHEGLACDBEJ.Created)
		{
			return GLMMPCMMOAN.Discarded;
		}
		return GLMMPCMMOAN.Forbidden;
	}

	protected virtual void MHEEICBDOEE()
	{
	}

	public CJPBKHCEOHB JHLPLPFCOGG(uint DGACDGAGGHE)
	{
		FJOHFBDLKDH.BJHIGAPDGBP.Add(DGACDGAGGHE);
		return this;
	}

	internal void FBCAPAELLKH()
	{
		PLNPPGJPKHD();
	}

	public CJPBKHCEOHB JHLPLPFCOGG(uint DGACDGAGGHE, uint JAEAJPOPOIN, uint MIPEEHACPHH)
	{
		FJOHFBDLKDH.BJHIGAPDGBP.Add(DGACDGAGGHE);
		FJOHFBDLKDH.BJHIGAPDGBP.Add(JAEAJPOPOIN);
		FJOHFBDLKDH.BJHIGAPDGBP.Add(MIPEEHACPHH);
		return this;
	}

	internal virtual KABMFHJOBHO OLGBGEFPJMO()
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	public void GCOIBHGFMOC()
	{
		if (DAJKJCGPHMJ == EHEGLACDBEJ.Released)
		{
			LoggerHelper.Error($"[DarKovOp] 二次 Release type={GetType().Name} outcome={DHBIAGJBCBJ} ver={IAFJDOGNNLM}");
			return;
		}
		EHEGLACDBEJ dAJKJCGPHMJ = DAJKJCGPHMJ;
		DAJKJCGPHMJ = EHEGLACDBEJ.Released;
		PLNPPGJPKHD();
		NMIEEMMOGEP jEHJMALFIAP = JEHJMALFIAP;
		FPMEMJGMAJF kCKLHPFLNHK = KCKLHPFLNHK;
		KCKLHPFLNHK = null;
		int num = -1;
		try
		{
			if (DHBIAGJBCBJ == GLMMPCMMOAN.None)
			{
				JLMICOGNMBA(LPEJBEAGACG(dAJKJCGPHMJ), null, JMHJIGNADOP.FGKDCDDGFPB.PFDEDHDHDGC.Normal);
			}
		}
		finally
		{
			num = OJBNMOJHHIN();
			CMECOAECOEO();
			OJFDDFODFIJ();
			DAJKJCGPHMJ = EHEGLACDBEJ.Released;
			JEHJMALFIAP?.PJPBPFOKGPP(this);
		}
		if (kCKLHPFLNHK != null)
		{
			if (jEHJMALFIAP != null)
			{
				jEHJMALFIAP.AJMHIJEHCKN(kCKLHPFLNHK, num, GetType().Name);
			}
			else
			{
				LCDOPKDHIPE(kCKLHPFLNHK, num, GetType().Name);
			}
		}
	}

	protected virtual void DMHFBALIHPG()
	{
		BLDAIEKGHJG();
	}

	internal void IFEKDGBKCCE()
	{
		BDHCBAHDMFN = true;
		DAJKJCGPHMJ = EHEGLACDBEJ.Dispatched;
	}

	private void KMMDEPPPFOL()
	{
		try
		{
			DMHFBALIHPG();
		}
		catch (Exception iLCDDLDDHCM)
		{
			KDKPPJBNPGP("OnAbandon", iLCDDLDDHCM);
		}
	}

	protected void KFADDIPKINH(JMHJIGNADOP MEOJCIHJJNN)
	{
		JEHJMALFIAP.AIJDIPCBEKJ(MEOJCIHJJNN, this);
	}

	protected abstract bool FEIBPPLPJJF();

	internal void HJPMEMJFBLG()
	{
		if (DAJKJCGPHMJ == EHEGLACDBEJ.Created)
		{
			DAJKJCGPHMJ = EHEGLACDBEJ.Pooled;
		}
	}

	public void CGOEIOGJKDK()
	{
		JLMICOGNMBA(GLMMPCMMOAN.Absent, null, JMHJIGNADOP.FGKDCDDGFPB.PFDEDHDHDGC.Normal);
	}
}
