using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class IMGJCKONECM : INNEPKDCCGK, AGJJAJMOEEO, ADBLGNPIBCJ
{
	[AKKEFECJKHH]
	protected List<GBGKODMIKAO> PFFBPGJPOGD = new List<GBGKODMIKAO>();

	[CompilerGenerated]
	private HKFGGMJDPKD OBHKGGALJKF__BackingField = new HKFGGMJDPKD();

	[CompilerGenerated]
	private long LMGKCMAKDMI__BackingField;

	[CompilerGenerated]
	private FPKJNKJODNN BAFLMHDOPOO__BackingField;

	[CompilerGenerated]
	private IIDBBMMBFMH CGIPEJMLBLA__BackingField;

	[CompilerGenerated]
	private LIHIALKCLJK NOAKPJOMJHP__BackingField;

	public IReadOnlyList<GBGKODMIKAO> BAAJHONGNFP => PFFBPGJPOGD;

	public HKFGGMJDPKD EEJDOMEICDN
	{
		[CompilerGenerated]
		get
		{
			return OBHKGGALJKF__BackingField;
		}
		[CompilerGenerated]
		set
		{
			OBHKGGALJKF__BackingField = value;
		}
	}

	public long MMBJIOLIOMN
	{
		[CompilerGenerated]
		get
		{
			return LMGKCMAKDMI__BackingField;
		}
		[CompilerGenerated]
		set
		{
			LMGKCMAKDMI__BackingField = value;
		}
	}

	public FPKJNKJODNN LEADNIFHFPD
	{
		[CompilerGenerated]
		get
		{
			return BAFLMHDOPOO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BAFLMHDOPOO__BackingField = value;
		}
	}

	public IIDBBMMBFMH EDAKGPGPHHA
	{
		[CompilerGenerated]
		get
		{
			return CGIPEJMLBLA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CGIPEJMLBLA__BackingField = value;
		}
	}

	public LIHIALKCLJK KDODEJHJDHG
	{
		[CompilerGenerated]
		get
		{
			return NOAKPJOMJHP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NOAKPJOMJHP__BackingField = value;
		}
	}

	public virtual void AOKHNOKFMIC(EEOOCJKKFLF MLJAAIOBKGA)
	{
		OGLGGHCHOLG oGLGGHCHOLG = MLJAAIOBKGA.FEJLDANENEL(this);
		if (!MLJAAIOBKGA.MCIPEJLHPDO(oGLGGHCHOLG))
		{
			MLJAAIOBKGA.ANPFMEEMPGP(oGLGGHCHOLG);
			MLJAAIOBKGA.EJMFOJMDFAI(oGLGGHCHOLG, FMOKEKNAHCI(MLJAAIOBKGA));
			MLJAAIOBKGA.HDLHCJPMEMA(oGLGGHCHOLG);
		}
	}

	public void DBENDMDHDHI()
	{
		PFFBPGJPOGD.Clear();
	}

	public virtual void DPJJKIIPOOP<IT>() where IT : GBGKODMIKAO
	{
		if (!typeof(IT).IsInterface)
		{
			throw new ArgumentException("IT must be interface!");
		}
		int i = 0;
		for (int count = PFFBPGJPOGD.Count; i < count; i++)
		{
			if (PFFBPGJPOGD.get_Item(i) is IT)
			{
				PFFBPGJPOGD.RemoveAt(i);
				break;
			}
		}
	}

	public virtual void DCJHOMEMMIE(OGLGGHCHOLG ICHKEFEMKFB, EEOOCJKKFLF MLJAAIOBKGA)
	{
		KDDHKNKGMEJ(MLJAAIOBKGA.DIIELFEDCEA<BEIMLBDEIBB>(ICHKEFEMKFB), MLJAAIOBKGA);
	}

	public virtual void FAOLLPJOFLH(IIDBBMMBFMH JGKAHBPHPFO)
	{
		EDAKGPGPHHA = JGKAHBPHPFO as JHIPCCLDIPC;
	}

	public void FFKPPONAFKJ(ref List<object> PLDNADKNAIA)
	{
		PLDNADKNAIA.Clear();
		PLDNADKNAIA.AddRange(PFFBPGJPOGD);
	}

	public void HBNOCGDKPNL<ISERVICE, EPROXY>(EPROXY KHAMOCNFNAE) where ISERVICE : global::GNDLAPHMIFJ<EPROXY> where EPROXY : class, KDDKOBMIIID
	{
		NKGFNBPBCGI<ISERVICE>()?.FNNENEGFAPK(KHAMOCNFNAE);
	}

	public void FEHLOBALDOG(LIHIALKCLJK HKMCKDHPEMN)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public virtual void JMIJKFHFCBK<IT>(IT AEBBHGHLLHC) where IT : GBGKODMIKAO
	{
		PFFBPGJPOGD.Add(AEBBHGHLLHC);
	}

	protected void KDDHKNKGMEJ(in BEIMLBDEIBB GCOOBNNEBON, EEOOCJKKFLF MLJAAIOBKGA)
	{
		EEJDOMEICDN = MLJAAIOBKGA.DIIELFEDCEA<HKFGGMJDPKD>(GCOOBNNEBON.EEJDOMEICDN);
		MMBJIOLIOMN = GCOOBNNEBON.MMBJIOLIOMN;
		LEADNIFHFPD = MLJAAIOBKGA.DIIELFEDCEA<FPKJNKJODNN>(GCOOBNNEBON.LEADNIFHFPD);
		EDAKGPGPHHA = MLJAAIOBKGA.DIIELFEDCEA<IIDBBMMBFMH>(GCOOBNNEBON.EDAKGPGPHHA);
		KDODEJHJDHG = MLJAAIOBKGA.DIIELFEDCEA<LIHIALKCLJK>(GCOOBNNEBON.KDODEJHJDHG);
	}

	public virtual void APPDBDPPKNO(DIAOJFJKICD HNHBCCDGDDP)
	{
		HNHBCCDGDDP.OHBIFCKAMBO(EEJDOMEICDN);
		EEJDOMEICDN = null;
		MMBJIOLIOMN = 0L;
	}

	[BEHBPPGFFJE]
	public virtual IT NKGFNBPBCGI<IT>() where IT : GBGKODMIKAO
	{
		foreach (GBGKODMIKAO item in PFFBPGJPOGD)
		{
			GBGKODMIKAO current;
			if ((current = item) is IT)
			{
				return (IT)current;
			}
		}
		return default;
	}

	public virtual void GCOIBHGFMOC()
	{
		EEJDOMEICDN = null;
		PFFBPGJPOGD.Clear();
		LEADNIFHFPD = null;
	}

	public void JEPBKFCLPAE(FPKJNKJODNN FMIMJPGEAEL)
	{
		LEADNIFHFPD = FMIMJPGEAEL;
	}

	public virtual void FLEDICPOCNK<T>(T GPCMDMHHFIH)
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public BEIMLBDEIBB FMOKEKNAHCI(EEOOCJKKFLF MLJAAIOBKGA)
	{
		return new BEIMLBDEIBB
		{
			EEJDOMEICDN = MLJAAIOBKGA.DCNPFJFDNCK(EEJDOMEICDN),
			MMBJIOLIOMN = MMBJIOLIOMN,
			LEADNIFHFPD = OGLGGHCHOLG.GFCEJIIKLAD,
			EDAKGPGPHHA = MLJAAIOBKGA.DCNPFJFDNCK(EDAKGPGPHHA),
			KDODEJHJDHG = MLJAAIOBKGA.DCNPFJFDNCK(KDODEJHJDHG)
		};
	}
}
