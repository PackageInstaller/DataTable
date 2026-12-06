using System.Collections.Generic;

public static class MIDONAADOIE
{
	private static readonly Dictionary<MOJBGIBPEND, AKPGGPBKMIM> FIBLHIGOOHD;

	public static bool EJIPINKJPAM(int OFEAMDIDEMG)
	{
		return OFEAMDIDEMG == -1;
	}

	static MIDONAADOIE()
	{
		FIBLHIGOOHD = new Dictionary<MOJBGIBPEND, AKPGGPBKMIM>();
		if (FIBLHIGOOHD.Count > 0)
		{
			return;
		}
		LKPKEOCIFAI.OHPLKKABMJF.ForcePreLoadAll();
		foreach (FODGFMBMFNB item in LKPKEOCIFAI.OHPLKKABMJF.GetList())
		{
			if (item.KAHFIGNOOLA.Length >= 2 && item.JMEICFJDPEA.Length >= 2)
			{
				uint pOIOMCNEPKB = (uint)item.KAHFIGNOOLA[0];
				uint aNKBFNFKEJO = (uint)item.JMEICFJDPEA[0];
				AKPGGPBKMIM value = new AKPGGPBKMIM
				{
					JAEAGGNICAA = item.JAEAGGNICAA,
					NLCEOGLCJCH = (APPHFLPHMMI)item.NLCEOGLCJCH
				};
				uint aFCLBBEPFJB = GLJGBJEAJJI(item.KAHFIGNOOLA);
				uint hEMFMDCPACK = GLJGBJEAJJI(item.JMEICFJDPEA);
				MOJBGIBPEND key = new MOJBGIBPEND(aFCLBBEPFJB, pOIOMCNEPKB, hEMFMDCPACK, aNKBFNFKEJO);
				if (FIBLHIGOOHD.ContainsKey(key))
				{
					NKPCJIMOOLG.HCACLDKOOCC($"法术场融合条件重复, 请检查Id:{item.BJHIGAPDGBP}");
				}
				else
				{
					FIBLHIGOOHD.Add(key, value);
				}
			}
		}
	}

	private static uint GLJGBJEAJJI(IReadOnlyList<int> CKGDEHOEKEG)
	{
		uint num = 0u;
		for (int i = 1; i < CKGDEHOEKEG.Count; i++)
		{
			num |= (uint)(1 << CKGDEHOEKEG.get_Item(i) - 1);
		}
		return num;
	}

	public static bool FMEGIEAHPBM(out AKPGGPBKMIM NOHJLPMANFE, uint KHGPKAPEOLG, int AFCLBBEPFJB, uint MGEJNFJCKOL, int HEMFMDCPACK)
	{
		MOJBGIBPEND key = new MOJBGIBPEND((uint)AFCLBBEPFJB, KHGPKAPEOLG, (uint)HEMFMDCPACK, MGEJNFJCKOL);
		if (FIBLHIGOOHD.TryGetValue(key, out NOHJLPMANFE))
		{
			return true;
		}
		NOHJLPMANFE = default;
		return false;
	}
}
