using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class IMMHBFHMCNC
{
	[CompilerGenerated]
	private uint LMBHOMLEAGD__BackingField;

	private Dictionary<uint, int> FFGMAEEACMJ = new Dictionary<uint, int>();

	private Dictionary<int, uint> HLIGBANKAPL = new Dictionary<int, uint>();

	private LinkedList<uint> ADDKFOGGIKL = new LinkedList<uint>();

	private ENCNFDNCNNN JGHKLKEOFHE;

	public uint BGNKCEJAIIK
	{
		[CompilerGenerated]
		get
		{
			return LMBHOMLEAGD__BackingField;
		}
		[CompilerGenerated]
		set
		{
			LMBHOMLEAGD__BackingField = value;
		}
	}

	public void BIDBJKGOCEC(uint PAPJDGEPNMB, int IHCHOJFOAAJ, bool LDIKKALICGJ, IList<FPJOLKOMCBK> EJPEBFLLLEB)
	{
		if (ADDKFOGGIKL.Find(PAPJDGEPNMB) == null)
		{
			return;
		}
		bool flag = PAPJDGEPNMB == BGNKCEJAIIK;
		HLIGBANKAPL.Remove(IHCHOJFOAAJ);
		if (LDIKKALICGJ)
		{
			foreach (FPJOLKOMCBK item in EJPEBFLLLEB)
			{
				if (item.LADOMFNPHAO && item.KGHCBLOMOJM.KINBENHEMIM != 0)
				{
					HLIGBANKAPL.Remove(item.MCECGOJNAPA);
				}
			}
		}
		if (!flag)
		{
			return;
		}
		bool flag2 = false;
		foreach (uint value in HLIGBANKAPL.Values)
		{
			if (value == BGNKCEJAIIK)
			{
				flag2 = true;
				break;
			}
		}
		if (flag2)
		{
			return;
		}
		ADDKFOGGIKL.Remove(PAPJDGEPNMB);
		FFGMAEEACMJ.Remove(PAPJDGEPNMB);
		uint fEEJEHECLHL = BGNKCEJAIIK;
		if (ADDKFOGGIKL.Count != 0)
		{
			uint num = ADDKFOGGIKL.First.Value;
			foreach (uint item2 in ADDKFOGGIKL)
			{
				if (FFGMAEEACMJ.get_Item(num) > FFGMAEEACMJ.get_Item(item2))
				{
					num = item2;
				}
			}
			if (num != BGNKCEJAIIK)
			{
				BGNKCEJAIIK = num;
				MIDBDJDJHBJ(0f, 0f, BGNKCEJAIIK, fEEJEHECLHL, IEKENHGJGHD: false);
			}
		}
		else
		{
			MIDBDJDJHBJ(0f, 0f, 0u, BGNKCEJAIIK, IEKENHGJGHD: false);
			BGNKCEJAIIK = 0u;
		}
	}

	public void MIDBDJDJHBJ(float LDFDKFBCNIF, float MKLGCENPBKL, uint NIBPJNFAFLJ, uint FEEJEHECLHL, bool IEKENHGJGHD)
	{
		if (!(JGHKLKEOFHE is BOJFGPGNBNC { CKNJAEIGGBO: not false }))
		{
			JGHKLKEOFHE.PFCMPBFODBB(LDFDKFBCNIF, MKLGCENPBKL, NIBPJNFAFLJ, FEEJEHECLHL, IEKENHGJGHD);
			if (JGHKLKEOFHE is EDAIMMMNBCO eDAIMMMNBCO)
			{
				eDAIMMMNBCO.DHABGMCKAIB(NIBPJNFAFLJ == 0);
				eDAIMMMNBCO.LNALFBKLEBA(NIBPJNFAFLJ != 3, NFGEJCIDBOK.ShaderSwitch);
			}
		}
	}

	public void GCOIBHGFMOC()
	{
		ADDKFOGGIKL.Clear();
		HLIGBANKAPL.Clear();
		FFGMAEEACMJ.Clear();
	}

	public void MFJOEJHKKJN(uint PAPJDGEPNMB, int JDIOPLGDMBD, bool BMKOLHEPEEJ)
	{
		if (!HLIGBANKAPL.ContainsKey(JDIOPLGDMBD))
		{
			HLIGBANKAPL.Add(JDIOPLGDMBD, PAPJDGEPNMB);
		}
		if (ADDKFOGGIKL.Find(PAPJDGEPNMB) == null)
		{
			ADDKFOGGIKL.AddLast(PAPJDGEPNMB);
			uint num = BGNKCEJAIIK;
			JBENCNCGOHK dataById = LKPKEOCIFAI.GEGNOBOJBIG.GetDataById(PAPJDGEPNMB);
			if (dataById != null)
			{
				FFGMAEEACMJ.Add(PAPJDGEPNMB, (int)dataById.JGLLKKFDLGN);
			}
			if (BGNKCEJAIIK == 0)
			{
				BGNKCEJAIIK = PAPJDGEPNMB;
			}
			else if (FFGMAEEACMJ.get_Item(PAPJDGEPNMB) >= FFGMAEEACMJ.get_Item(BGNKCEJAIIK))
			{
				BGNKCEJAIIK = PAPJDGEPNMB;
			}
			if (BGNKCEJAIIK != num)
			{
				if (BMKOLHEPEEJ)
				{
					MIDBDJDJHBJ(0f, 0f, BGNKCEJAIIK, 0u, IEKENHGJGHD: false);
				}
				else
				{
					MIDBDJDJHBJ(0f, 0f, BGNKCEJAIIK, num, IEKENHGJGHD: false);
				}
			}
		}
		else if (BMKOLHEPEEJ)
		{
			MIDBDJDJHBJ(0f, 0f, BGNKCEJAIIK, 0u, IEKENHGJGHD: false);
		}
	}

	public IMMHBFHMCNC(ENCNFDNCNNN GOBDGCPNOBE)
	{
		JGHKLKEOFHE = GOBDGCPNOBE;
	}
}
