using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class KFECHLDADKN
{
	[CompilerGenerated]
	private uint LCEDFAGFGBK__BackingField;

	private ILJHDKHNLJC MNLOAINACEJ;

	private readonly List<uint> ODPLEELCOPJ = new List<uint>();

	private uint OEPEDLLJEJJ;

	private bool DDEJHIAABPM = true;

	private HashSet<NOIBENINIII> AACPPLLJBHF = new HashSet<NOIBENINIII>();

	private readonly HashSet<uint> DOGGLOLNMLD = new HashSet<uint>();

	private bool HJKKNAGOOIN;

	private Vector3 BGBLHPBAMJA;

	private long BGAMOPKENEN;

	private readonly HashSet<uint> NHDALFIJCIO = new HashSet<uint>();

	private long AFBAPADGBAL = -1L;

	public uint NIGNAOPNOIE
	{
		[CompilerGenerated]
		get
		{
			return LCEDFAGFGBK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LCEDFAGFGBK__BackingField = value;
		}
	}

	public void EOGOLICEBPL()
	{
		DDEJHIAABPM = true;
	}

	public bool JENDEJKPGEG()
	{
		ELJMFBAJGOC();
		if (!HJKKNAGOOIN)
		{
			return true;
		}
		if (AFBAPADGBAL == BGAMOPKENEN)
		{
			return false;
		}
		AFBAPADGBAL = BGAMOPKENEN;
		return true;
	}

	public List<uint> BOALEIIPAMK()
	{
		ELJMFBAJGOC();
		return ODPLEELCOPJ;
	}

	private void ELJMFBAJGOC()
	{
		if (DDEJHIAABPM)
		{
			DDEJHIAABPM = false;
			FDCHEKJPFDJ();
		}
	}

	public void LPGHBBNLIFA(uint DONIJOKCEHD, ILJHDKHNLJC AMFKDBCCHIE)
	{
		NIGNAOPNOIE = DONIJOKCEHD;
		MNLOAINACEJ = AMFKDBCCHIE;
		DDEJHIAABPM = true;
	}

	public uint OPNPGMKOCNH()
	{
		ELJMFBAJGOC();
		return OEPEDLLJEJJ;
	}

	public long HKIEDNPOADO(Vector3 HIBJHKBGELE)
	{
		HJKKNAGOOIN = true;
		BGBLHPBAMJA = HIBJHKBGELE;
		return ++BGAMOPKENEN;
	}

	public bool LEMNBMKKBJG(out Vector3 HIBJHKBGELE, out long CIKJEHLNBCI)
	{
		ELJMFBAJGOC();
		HIBJHKBGELE = BGBLHPBAMJA;
		CIKJEHLNBCI = BGAMOPKENEN;
		return HJKKNAGOOIN;
	}

	private void FDCHEKJPFDJ()
	{
		NHDALFIJCIO.Clear();
		for (int i = 0; i < ODPLEELCOPJ.Count; i++)
		{
			NHDALFIJCIO.Add(ODPLEELCOPJ.get_Item(i));
		}
		ODPLEELCOPJ.Clear();
		OEPEDLLJEJJ = 0u;
		if (MNLOAINACEJ == null || !MNLOAINACEJ.FABFCJJJIHG)
		{
			return;
		}
		uint num = ((MNLOAINACEJ.MGOPCNGBLJH.Count > 0) ? MNLOAINACEJ.MGOPCNGBLJH[0] : 0u);
		AACPPLLJBHF.Clear();
		DMAIBPDOCDD.DDIEJIKCEEN?.CNLPBBCAOFO(GAOIAFMJJNA.EnemyEntity, ref AACPPLLJBHF);
		DOGGLOLNMLD.Clear();
		foreach (NOIBENINIII item in AACPPLLJBHF)
		{
			EDHFCOHKPGO eDHFCOHKPGO = item?.LCJGEJKPIFD;
			if (eDHFCOHKPGO?.JNMLMFHIDBM == null || item.EFNIKCHMADF == null || item.EFNIKCHMADF.KHPDGHODMFO || eDHFCOHKPGO.JNMLMFHIDBM.KCIPJFKDOHH != NIGNAOPNOIE)
			{
				continue;
			}
			uint num2 = item.DECAHODEMEC;
			if (DOGGLOLNMLD.Add(num2))
			{
				ODPLEELCOPJ.Add(num2);
				if (num != 0 && eDHFCOHKPGO.IEDJHPLNIML != null && eDHFCOHKPGO.IEDJHPLNIML.ALHBKKJKIEO == num)
				{
					OEPEDLLJEJJ = num2;
				}
			}
		}
		ODPLEELCOPJ.Sort();
		if (HJKKNAGOOIN && (ODPLEELCOPJ.Count == 0 || !NHDALFIJCIO.Overlaps(ODPLEELCOPJ)))
		{
			HJKKNAGOOIN = false;
		}
	}

	public void EOHADFKAOCK()
	{
		HJKKNAGOOIN = false;
	}
}
