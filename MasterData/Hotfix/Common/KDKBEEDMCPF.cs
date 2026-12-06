using System;
using System.Collections.Generic;
using GF2.Data;

[PPFKAAGNHLF(FMBDMBGACFC.Attribute)]
internal class KDKBEEDMCPF : IHNKINEJEML, GBGKODMIKAO, BFIPDIOALKK, AGJJAJMOEEO, ADBLGNPIBCJ
{
	protected INNEPKDCCGK PEIMNEINELE;

	[PPFKAAGNHLF(FMBDMBGACFC.Attribute)]
	protected Dictionary<long, NBMLPMNPIMG> FIAAPAIGPJA = new Dictionary<long, NBMLPMNPIMG>();

	private long AFIEFKMPLDO;

	public NBMLPMNPIMG OIFICPADIAE(long IHCHOJFOAAJ)
	{
		//IL_0002: Unsupported input type for neg.
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ > 0 - /*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ >= /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ >= /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	public BGJKHBFOHOI MBHLDAEIBGF(EEOOCJKKFLF MLJAAIOBKGA)
	{
		return new BGJKHBFOHOI
		{
			PEIMNEINELE = MLJAAIOBKGA.DCNPFJFDNCK(PEIMNEINELE),
			FIAAPAIGPJA = MLJAAIOBKGA.LCFLIKEAFNJ(FIAAPAIGPJA),
			AFIEFKMPLDO = AFIEFKMPLDO
		};
	}

	public void DDEJBEKOHCL(uint DONIJOKCEHD, ref List<NBMLPMNPIMG> PLDNADKNAIA)
	{
		PLDNADKNAIA.Clear();
		foreach (KeyValuePair<long, NBMLPMNPIMG> item in FIAAPAIGPJA)
		{
			NBMLPMNPIMG value = item.Value;
			if (value.ELOBPFBJANG.Contains(0) || value.ELOBPFBJANG.Contains((int)DONIJOKCEHD))
			{
				PLDNADKNAIA.Add(item.Value);
			}
		}
	}

	public void PALECPPLLDJ(IReadOnlyList<NBMLPMNPIMG> FCCLKAPJDNH)
	{
		foreach (NBMLPMNPIMG item in FCCLKAPJDNH)
		{
			OKKKJAOCHAI(item);
		}
	}

	public void CFLDFEOLDLE(EBCIIDAKHLK CNHMNFDOLHH)
	{
		CNHMNFDOLHH.FCANMFCAIHG(FIAAPAIGPJA.Values);
	}

	public void HBHEFKAGHHB(long IHCHOJFOAAJ)
	{
		FIAAPAIGPJA.Remove(IHCHOJFOAAJ);
	}

	public virtual void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
	{
		PEIMNEINELE = null;
		HNHBCCDGDDP.POKFADCPIHE<Dictionary<long, NBMLPMNPIMG>, long, NBMLPMNPIMG>(FIAAPAIGPJA);
		FIAAPAIGPJA = null;
		AFIEFKMPLDO = 0L;
	}

	public virtual void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
	{
		OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
		if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
		{
			MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
			MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, MBHLDAEIBGF(MLJAAIOBKGA));
			MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
		}
	}

	private long KOJPLKBMOMJ()
	{
		AFIEFKMPLDO++;
		return AFIEFKMPLDO;
	}

	public NBMLPMNPIMG KOHMEOMPNGE(long IHCHOJFOAAJ)
	{
		//IL_0002: Unsupported input type for neg.
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ > 0 - /*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000a: Stack underflow*/ >= /*Error near IL_000a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000c: Stack underflow*/ >= /*Error near IL_000c: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 2;
		/*Error: End of method reached without returning.*/;
	}

	public void Init(INNEPKDCCGK LBAGFFMFJLC)
	{
		PEIMNEINELE = LBAGFFMFJLC;
	}

	public void Release()
	{
		FIAAPAIGPJA.Clear();
	}

	protected void KDDHKNKGMEJ(in BGJKHBFOHOI BBBABPHELPJ, EEOOCJKKFLF MLJAAIOBKGA)
	{
		PEIMNEINELE = MLJAAIOBKGA.DIIELFEDCEA<INNEPKDCCGK>(BBBABPHELPJ.PEIMNEINELE);
		Dictionary<long, NBMLPMNPIMG> fIAAPAIGPJA = MLJAAIOBKGA.KPDIFGAPCPB<Dictionary<long, NBMLPMNPIMG>, long, NBMLPMNPIMG>(BBBABPHELPJ.FIAAPAIGPJA);
		FIAAPAIGPJA = fIAAPAIGPJA;
		AFIEFKMPLDO = BBBABPHELPJ.AFIEFKMPLDO;
	}

	public void KOHMEOMPNGE(ref List<NBMLPMNPIMG> PLDNADKNAIA)
	{
		PLDNADKNAIA.Clear();
		foreach (KeyValuePair<long, NBMLPMNPIMG> item in FIAAPAIGPJA)
		{
			NBMLPMNPIMG value;
			if ((value = item.Value) != null)
			{
				PLDNADKNAIA.Add(value);
			}
		}
	}

	public void DDEJBEKOHCL(uint DONIJOKCEHD, StageSide ECPLMNIMDGH, SpecialTargetTag LCHEENAAGGA, ref List<NBMLPMNPIMG> PLDNADKNAIA)
	{
		PLDNADKNAIA.Clear();
		foreach (KeyValuePair<long, NBMLPMNPIMG> item in FIAAPAIGPJA)
		{
			NBMLPMNPIMG value = item.Value;
			if (((uint)value.AOONHPOCBBJ & (uint)LCHEENAAGGA) == (uint)LCHEENAAGGA && ((uint)value.HPMLIOLJFFH & (uint)ECPLMNIMDGH) == (uint)ECPLMNIMDGH && (value.ELOBPFBJANG.Contains(0) || value.ELOBPFBJANG.Contains((int)DONIJOKCEHD)))
			{
				PLDNADKNAIA.Add(item.Value);
			}
		}
	}

	public virtual void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<BGJKHBFOHOI>(ICHKEFEMKFB), MLJAAIOBKGA);
	}

	public virtual void OKKKJAOCHAI(NBMLPMNPIMG IEELGIJIDAL)
	{
		if (IEELGIJIDAL.GPNEDNDNELJ != -1)
		{
			throw new ArgumentException("此Target已经被加入过  " + IEELGIJIDAL.GPNEDNDNELJ);
		}
		IEELGIJIDAL.GPNEDNDNELJ = KOJPLKBMOMJ();
		FIAAPAIGPJA.Add(IEELGIJIDAL.GPNEDNDNELJ, IEELGIJIDAL);
	}
}
