using System.Collections.Generic;

public class ADHMLAMILPN
{
	private uint JGCHJNDCACB;

	private uint EIGGGKAIBMI;

	private OGBNBLEHKMA MLOOJILCKCA;

	private bool OGLKPEKPCIA;

	private List<uint> PFFIEDGMOBL = new List<uint>();

	private Dictionary<EIJDILBKAGF, uint> LABBJIBNABB = new Dictionary<EIJDILBKAGF, uint>();

	private List<MPCAEBJJGFD> JHDECOKDJOL = new List<MPCAEBJJGFD>();

	public uint BHIIBCPEPKG => EIGGGKAIBMI;

	public OGBNBLEHKMA JPKGADFIJAC => MLOOJILCKCA;

	public bool EJDNGDNKGOK => OGLKPEKPCIA;

	public void EDGAGMMGNMH(uint IHCHOJFOAAJ, uint INBEPFFJIJG)
	{
		if (IHCHOJFOAAJ != 0 && LKPKEOCIFAI.MJKMPFOLMJK.GetDataById(IHCHOJFOAAJ).OLHOLPKHIEI != 0)
		{
			for (int i = 0; i < INBEPFFJIJG; i++)
			{
				PFFIEDGMOBL.Add(IHCHOJFOAAJ);
			}
		}
	}

	public void NIJCKENBIHJ()
	{
		OGLKPEKPCIA = false;
		MLOOJILCKCA = OGBNBLEHKMA.FinishReasonNone;
		PFFIEDGMOBL.Clear();
		LABBJIBNABB.Clear();
		EIGGGKAIBMI = 0u;
		JHDECOKDJOL.Clear();
	}

	public void HOBJOPKIAIN(OGBNBLEHKMA MOCNOCHBIGD)
	{
		OGLKPEKPCIA = true;
		MLOOJILCKCA = MOCNOCHBIGD;
	}

	public uint NCLFBGBMJIH(EIJDILBKAGF BJKOBKNMBMA)
	{
		if (LABBJIBNABB.TryGetValue(BJKOBKNMBMA, out var value))
		{
			return value;
		}
		return 0u;
	}

	public void BKGIIINJHOF(uint KOKKEMABOMA, uint INBEPFFJIJG)
	{
		for (int i = 0; i < JHDECOKDJOL.Count; i++)
		{
			if (JHDECOKDJOL.get_Item(i).IMJMMNPMIEH == KOKKEMABOMA)
			{
				JHDECOKDJOL.get_Item(i).INBEPFFJIJG += (int)INBEPFFJIJG;
				return;
			}
		}
		JHDECOKDJOL.Add(new MPCAEBJJGFD
		{
			IMJMMNPMIEH = (int)KOKKEMABOMA,
			INBEPFFJIJG = (int)INBEPFFJIJG
		});
	}

	public void GHEOAOGPFGJ(EIJDILBKAGF BCKGMBADGEI, uint PLBJLNMMDCI)
	{
		if (LABBJIBNABB.ContainsKey(BCKGMBADGEI))
		{
			LABBJIBNABB.get_Item(BCKGMBADGEI) += PLBJLNMMDCI;
		}
		else
		{
			LABBJIBNABB.Add(BCKGMBADGEI, PLBJLNMMDCI);
		}
		EIGGGKAIBMI += PLBJLNMMDCI;
	}

	public void LDGGCLIKJKL(EIJDILBKAGF BCKGMBADGEI, uint PLBJLNMMDCI)
	{
		if (LABBJIBNABB.TryGetValue(BCKGMBADGEI, out var value))
		{
			EIGGGKAIBMI -= value;
			LABBJIBNABB.set_Item(BCKGMBADGEI, PLBJLNMMDCI);
		}
		else
		{
			LABBJIBNABB.Add(BCKGMBADGEI, PLBJLNMMDCI);
		}
		EIGGGKAIBMI += PLBJLNMMDCI;
	}

	public void LDGGCLIKJKL(uint BCKGMBADGEI, uint PLBJLNMMDCI)
	{
		LDGGCLIKJKL((EIJDILBKAGF)BCKGMBADGEI, PLBJLNMMDCI);
	}

	public List<uint> EPBLJNHGHPC()
	{
		return PFFIEDGMOBL;
	}

	public int OLABFNHPGNF()
	{
		return PFFIEDGMOBL.Count;
	}
}
