using System;
using Google.Protobuf.Collections;

public class BAKBBBODGCM
{
	private AJKNCHEJGEA NNPHKLFJIOC;

	public uint FBHLJBJPJOP;

	public EJPGKPFOGBN[] DCMLOCOKJAC;

	public long EOCHAFELIPE;

	public bool OCHDENMMBOI
	{
		get
		{
			if (DCMLOCOKJAC == null || DCMLOCOKJAC.Length == 0)
			{
				return false;
			}
			EJPGKPFOGBN[] dCMLOCOKJAC = DCMLOCOKJAC;
			for (int i = 0; i < dCMLOCOKJAC.Length; i++)
			{
				if (dCMLOCOKJAC[i].PLDNADKNAIA == 0)
				{
					return false;
				}
			}
			return true;
		}
	}

	public void AIOPHDBPBGL(long EOCHAFELIPE, MapField<long, EKGCDJIBGHF> KIIMONBDKBI)
	{
		this.EOCHAFELIPE = EOCHAFELIPE;
		DCMLOCOKJAC = new EJPGKPFOGBN[KIIMONBDKBI.Values.Count];
		int num = 0;
		foreach (EKGCDJIBGHF value in KIIMONBDKBI.Values)
		{
			DCMLOCOKJAC[num] = new EJPGKPFOGBN(value);
			num++;
		}
		Array.Sort(DCMLOCOKJAC, (EJPGKPFOGBN a1, EJPGKPFOGBN a2) => (a1.DLEKOMJHMGP > a2.DLEKOMJHMGP) ? 1 : (-1));
	}

	public BAKBBBODGCM(long EOCHAFELIPE, MapField<long, EKGCDJIBGHF> KIIMONBDKBI)
	{
		if (KIIMONBDKBI != null)
		{
			AIOPHDBPBGL(EOCHAFELIPE, KIIMONBDKBI);
		}
	}

	public void LJGJMGCPGCG()
	{
		if (FBHLJBJPJOP < LKPKEOCIFAI.HJEOEEHIBHG.KCNJFFLPPHB)
		{
			FBHLJBJPJOP++;
			EOCHAFELIPE = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() + (int)LKPKEOCIFAI.HJEOEEHIBHG.DPNICDKKJBA;
		}
	}

	public void MLMDDKLFJJB(uint CGKFECHNGCH)
	{
		FBHLJBJPJOP = CGKFECHNGCH;
	}
}
