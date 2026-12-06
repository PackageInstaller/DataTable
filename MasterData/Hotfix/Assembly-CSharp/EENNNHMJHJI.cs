using System;
using System.Collections.Generic;

public class EENNNHMJHJI
{
	public uint LMFLKLGDPKG;

	private List<BOFOBHMNACH> IOOCOFJEEBE = new List<BOFOBHMNACH>();

	private Dictionary<uint, DLGBJNLGMKC> COEHMBLJEGF = new Dictionary<uint, DLGBJNLGMKC>();

	private Dictionary<long, List<uint>> AGLHDNMKLIG = new Dictionary<long, List<uint>>();

	public void CDDIIKKOFHM(uint GPBIGOCOFEF, IReadOnlyList<CPLDBCPDIDO> JNPKKNPHAOK, Action JJKNCOLEFOO)
	{
		if (COEHMBLJEGF.ContainsKey(GPBIGOCOFEF))
		{
			DLGBJNLGMKC dLGBJNLGMKC = COEHMBLJEGF.get_Item(GPBIGOCOFEF);
			if (dLGBJNLGMKC != null && !dLGBJNLGMKC.FMPHAGONONG)
			{
				dLGBJNLGMKC.CDDIIKKOFHM(JNPKKNPHAOK, JJKNCOLEFOO);
				return;
			}
		}
		JJKNCOLEFOO?.Invoke();
	}

	public void GOJIHOMJIIL(List<uint> CJGGMGEDAPJ, bool FLLFDDGNNEC)
	{
		foreach (BOFOBHMNACH item in IOOCOFJEEBE)
		{
			if (CJGGMGEDAPJ.Contains(item.BHHDFGNPJGE.GPNEDNDNELJ) && item.GCHCBHBKPML)
			{
				item.KMNHLHIEEEO(FLLFDDGNNEC);
			}
		}
		OPGJJGADKEL();
	}

	public EENNNHMJHJI(uint EBBINJNOLEG)
	{
		LMFLKLGDPKG = EBBINJNOLEG;
	}

	public DLGBJNLGMKC HJPGIEPEENB(uint IHCHOJFOAAJ)
	{
		if (COEHMBLJEGF.ContainsKey(IHCHOJFOAAJ))
		{
			return COEHMBLJEGF.get_Item(IHCHOJFOAAJ);
		}
		DLGBJNLGMKC dLGBJNLGMKC = new DLGBJNLGMKC(LMFLKLGDPKG, IHCHOJFOAAJ);
		COEHMBLJEGF.Add(IHCHOJFOAAJ, dLGBJNLGMKC);
		return dLGBJNLGMKC;
	}

	public void Update()
	{
		foreach (KeyValuePair<uint, DLGBJNLGMKC> item in COEHMBLJEGF)
		{
			item.Value.Update();
		}
		foreach (BOFOBHMNACH item2 in IOOCOFJEEBE)
		{
			bool flag = false;
			if (!item2.GCHCBHBKPML)
			{
				continue;
			}
			foreach (uint item3 in item2.BPONALNKOFD())
			{
				if (COEHMBLJEGF.TryGetValue(item3, out var value) && value.CCAEILPGCID())
				{
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				item2.ODHFJABEONB(DLGBJNLGMKC.JDJKBNCLDNN.Error);
			}
		}
	}

	public void DLOBFFLFBOI(BOFOBHMNACH KENJFFOBAGF)
	{
		IOOCOFJEEBE.Add(KENJFFOBAGF);
	}

	public void OPGJJGADKEL()
	{
		NIJCKENBIHJ();
		foreach (BOFOBHMNACH item in IOOCOFJEEBE)
		{
			foreach (uint item2 in item.BPONALNKOFD())
			{
				HJPGIEPEENB(item2).DLOBFFLFBOI(item);
			}
		}
		foreach (KeyValuePair<uint, DLGBJNLGMKC> item3 in COEHMBLJEGF)
		{
			item3.Value?.FAGHHFMMNLH();
		}
		foreach (BOFOBHMNACH item4 in IOOCOFJEEBE)
		{
			_ = item4.GCHCBHBKPML;
		}
	}

	public void FDPFHDKIPNO()
	{
		NIJCKENBIHJ();
		foreach (BOFOBHMNACH item in IOOCOFJEEBE)
		{
			if (item == null || item.BPONALNKOFD() == null)
			{
				continue;
			}
			foreach (uint item2 in item.BPONALNKOFD())
			{
				HJPGIEPEENB(item2)?.DLOBFFLFBOI(item);
			}
		}
		foreach (KeyValuePair<uint, DLGBJNLGMKC> item3 in COEHMBLJEGF)
		{
			item3.Value?.FAGHHFMMNLH();
		}
	}

	public void NIJCKENBIHJ()
	{
		foreach (KeyValuePair<uint, DLGBJNLGMKC> item in COEHMBLJEGF)
		{
			item.Value.NIJCKENBIHJ();
		}
		COEHMBLJEGF.Clear();
	}
}
