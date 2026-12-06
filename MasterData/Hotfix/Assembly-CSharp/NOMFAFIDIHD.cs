using System.Collections.Generic;
using UnityEngine;

public static class NOMFAFIDIHD
{
	public static int EIEHBOFLDHG(DFNLHMLANPI.MDIGICMJLCP JCMPGFFGENB, Vector3 ANGOFDGKFAF, int GPFLGKJMKHI, int NNCCABNHDEN, List<AMCMIILEIBG> JNPKKNPHAOK, List<DFNLHMLANPI.MDIGICMJLCP.INNAIPOHIIK> DDDPGKEMNLB)
	{
		if (JNPKKNPHAOK == null)
		{
			return 0;
		}
		JNPKKNPHAOK.Clear();
		if (JCMPGFFGENB == null || DDDPGKEMNLB == null || NNCCABNHDEN <= 0)
		{
			return 0;
		}
		GPFLGKJMKHI = Mathf.Max(0, GPFLGKJMKHI);
		Vector3 vector = ANGOFDGKFAF - JCMPGFFGENB.AHPKACMFPIE;
		float num = 1f / JCMPGFFGENB.IBLGOKEDGAF;
		int num2 = Mathf.FloorToInt(vector.x * num);
		int num3 = Mathf.FloorToInt(vector.z * num);
		for (int i = -GPFLGKJMKHI; i <= GPFLGKJMKHI; i++)
		{
			int num4 = num2 + i;
			for (int j = -GPFLGKJMKHI; j <= GPFLGKJMKHI; j++)
			{
				int num5 = num3 + j;
				JCMPGFFGENB.KHIBFIDMFAD(num4, num5, DDDPGKEMNLB);
				for (int k = 0; k < DDDPGKEMNLB.Count; k++)
				{
					DFNLHMLANPI.MDIGICMJLCP.INNAIPOHIIK iNNAIPOHIIK = DDDPGKEMNLB.get_Item(k);
					if (iNNAIPOHIIK.IHCHOJFOAAJ != 0)
					{
						float y = JCMPGFFGENB.AHPKACMFPIE.y + (float)(iNNAIPOHIIK.GLHMOCMMKHD + iNNAIPOHIIK.GMOGEMEMEIL) * 0.5f * JCMPGFFGENB.IBLGOKEDGAF;
						JNPKKNPHAOK.Add(new AMCMIILEIBG
						{
							OEKBDIEELED = new Vector3(JCMPGFFGENB.AHPKACMFPIE.x + ((float)num4 + 0.5f) * JCMPGFFGENB.IBLGOKEDGAF, y, JCMPGFFGENB.AHPKACMFPIE.z + ((float)num5 + 0.5f) * JCMPGFFGENB.IBLGOKEDGAF),
							MICLJJNHJEA = new Vector3(JCMPGFFGENB.IBLGOKEDGAF, (float)(iNNAIPOHIIK.GMOGEMEMEIL - iNNAIPOHIIK.GLHMOCMMKHD) * JCMPGFFGENB.IBLGOKEDGAF, JCMPGFFGENB.IBLGOKEDGAF),
							GHAONLKPBGJ = iNNAIPOHIIK.IHCHOJFOAAJ
						});
						if (JNPKKNPHAOK.Count >= NNCCABNHDEN)
						{
							return JNPKKNPHAOK.Count;
						}
					}
				}
			}
		}
		return JNPKKNPHAOK.Count;
	}
}
