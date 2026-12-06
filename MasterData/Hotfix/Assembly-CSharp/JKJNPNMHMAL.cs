using System.Collections.Generic;
using UnityEngine;

internal sealed class JKJNPNMHMAL
{
	internal struct PJEHMHJHEEL
	{
		public int PPOBNPLCMNF;

		public INAFPMBCJEN MOOIAKONNFG;

		public NOIBENINIII DKCCIKDMMLJ;

		public Transform IIHMKDNGOAA;
	}

	private readonly List<PJEHMHJHEEL> BPFIAEGFEME = new List<PJEHMHJHEEL>(8);

	private readonly List<ONCCJEMAPMK> OONGPBGEHMC = new List<ONCCJEMAPMK>(8);

	public int PLOJGEPEHHL => BPFIAEGFEME.Count;

	public PJEHMHJHEEL GMBACJEEACH(int JFDBEBMJNEE)
	{
		return BPFIAEGFEME.get_Item(JFDBEBMJNEE);
	}

	public void NIJCKENBIHJ()
	{
		BPFIAEGFEME.Clear();
		OONGPBGEHMC.Clear();
	}

	public void CGDNPJJCJBK(MADPHEKFNMM HLIPHBIPNJE)
	{
		if (HLIPHBIPNJE == null)
		{
			return;
		}
		OFKOAKFOKKD oFKOAKFOKKD = HLIPHBIPNJE.EPMGGJIIBHF;
		if (oFKOAKFOKKD == null)
		{
			return;
		}
		OONGPBGEHMC.Clear();
		oFKOAKFOKKD.PHDHDIIJPDM(OONGPBGEHMC);
		if (OONGPBGEHMC.Count == 0)
		{
			return;
		}
		BPFIAEGFEME.Clear();
		PJEHMHJHEEL item = default;
		for (int i = 0; i < OONGPBGEHMC.Count; i++)
		{
			ONCCJEMAPMK oNCCJEMAPMK = OONGPBGEHMC.get_Item(i);
			if (oNCCJEMAPMK != null)
			{
				item.PPOBNPLCMNF = oNCCJEMAPMK.MNKMFFOAJKA;
				item.MOOIAKONNFG = oNCCJEMAPMK.MPGDGALNHOB;
				item.DKCCIKDMMLJ = oNCCJEMAPMK.AIFIAHFDKEC;
				item.IIHMKDNGOAA = oNCCJEMAPMK.MEEDMDMIPFM;
				BPFIAEGFEME.Add(item);
			}
		}
		OONGPBGEHMC.Clear();
	}
}
