using System;
using System.Collections.Generic;

public class IPMMOEODDHL : JJLHGCCHEDD
{
	public Action<uint, BIDGEDHFFJD> KGLEJPHFOLN;

	public Action<uint, BIDGEDHFFJD> MFLODJAMFOI;

	private uint BGPBHLNMGEL;

	private Dictionary<uint, BIDGEDHFFJD> KMIJHELLDGJ = new Dictionary<uint, BIDGEDHFFJD>(16);

	public Dictionary<uint, BIDGEDHFFJD> PEBJGCEMAOH()
	{
		return KMIJHELLDGJ;
	}

	public override void LPGHBBNLIFA()
	{
	}

	public override void GCOIBHGFMOC()
	{
	}

	public override void NHLCAJHFPLF()
	{
	}

	public override void ANFGKNDPANM(float PHLIBECGKMO)
	{
	}

	public void BBLFBNKGGFJ(uint IHCHOJFOAAJ)
	{
		if (KMIJHELLDGJ.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			KMIJHELLDGJ.Remove(IHCHOJFOAAJ);
			MFLODJAMFOI?.Invoke(IHCHOJFOAAJ, value);
		}
	}

	public override void PAKCEIGMFDA()
	{
	}

	public uint KDKIIMDDIBM(BIDGEDHFFJD AAKDAINNPBB, uint IHCHOJFOAAJ = 0u)
	{
		if (IHCHOJFOAAJ == 0)
		{
			BGPBHLNMGEL++;
			IHCHOJFOAAJ = BGPBHLNMGEL;
		}
		KMIJHELLDGJ.Add(IHCHOJFOAAJ, AAKDAINNPBB);
		KGLEJPHFOLN?.Invoke(IHCHOJFOAAJ, AAKDAINNPBB);
		return IHCHOJFOAAJ;
	}
}
