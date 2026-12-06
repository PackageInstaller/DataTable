using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Google.Protobuf;
using Google.Protobuf.Collections;
using UnityEngine;

public class ACOILGCMPBC
{
	private List<(int x, int y, int z)> EFENBOJFDOD;

	private List<(int x, int y, int z)> GFBMHBCGBNA;

	[CompilerGenerated]
	private Vector3 DLMILMCDDKL__BackingField;

	private int AKKJNIJIOID;

	private bool JICGMIIPFMI;

	[CompilerGenerated]
	private bool AJBDBEJMJDK__BackingField;

	[CompilerGenerated]
	private bool PKEMAMJGONC__BackingField;

	[CompilerGenerated]
	private bool PDODJLJPAJA__BackingField;

	[CompilerGenerated]
	private float ELHCJANMCNI__BackingField;

	private (int x, int y, int z) NIHHLMHGCKH;

	public Vector3 FFKEHCCBLCE
	{
		[CompilerGenerated]
		get
		{
			return DLMILMCDDKL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DLMILMCDDKL__BackingField = value;
		}
	}

	public bool JKLDDACAEPH
	{
		[CompilerGenerated]
		get
		{
			return AJBDBEJMJDK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AJBDBEJMJDK__BackingField = value;
		}
	}

	public bool NKONDDAPKKG
	{
		[CompilerGenerated]
		get
		{
			return PKEMAMJGONC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PKEMAMJGONC__BackingField = value;
		}
	}

	public bool OJOMHNJJACP
	{
		[CompilerGenerated]
		get
		{
			return PDODJLJPAJA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PDODJLJPAJA__BackingField = value;
		}
	}

	public float IJNKMELAMPO
	{
		[CompilerGenerated]
		get
		{
			return ELHCJANMCNI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ELHCJANMCNI__BackingField = value;
		}
	}

	private void CNEHAKAIFJA(RepeatedField<FCBAIIPIBMH> GMKBALLONGK)
	{
		GFBMHBCGBNA.Clear();
		if (AKKJNIJIOID < EFENBOJFDOD.Count && AKKJNIJIOID > 0)
		{
			for (int i = 1; i < AKKJNIJIOID; i++)
			{
				GFBMHBCGBNA.Add(EFENBOJFDOD.get_Item(i));
			}
		}
		EFENBOJFDOD.Clear();
		int count = GMKBALLONGK.Count;
		int num = -1;
		int num2 = 0;
		bool flag = false;
		for (int j = 0; j < count; j++)
		{
			(int, int, int) fMDHHEJLPML = KNJIGPNLEPJ(GMKBALLONGK[j]);
			if (j > 0 && num2 < GFBMHBCGBNA.Count && GFBMHBCGBNA.Count > 1)
			{
				if (FDCCKMJDALJ(GFBMHBCGBNA.get_Item(num2), fMDHHEJLPML))
				{
					if (num2 == 0)
					{
						num = j;
					}
					num2++;
					if (num2 == GFBMHBCGBNA.Count)
					{
						flag = true;
					}
				}
				else
				{
					num = -1;
					num2 = 0;
				}
			}
			EFENBOJFDOD.Add(KNJIGPNLEPJ(GMKBALLONGK[j]));
		}
		if ((num > 0 && num <= 3) & flag)
		{
			for (int num3 = EFENBOJFDOD.Count - 1; num3 >= 0; num3--)
			{
				if (num3 != 0 && num3 <= num)
				{
					EFENBOJFDOD.RemoveAt(num3);
				}
			}
		}
		if (EFENBOJFDOD.Count > 0)
		{
			if (NKONDDAPKKG)
			{
				FFKEHCCBLCE = LOCMLCMACDE(EFENBOJFDOD.get_Item(0)) - LOCMLCMACDE(NIHHLMHGCKH);
			}
			NIHHLMHGCKH = EFENBOJFDOD.get_Item(0);
		}
	}

	public void MALGGOMFLCA()
	{
		EFENBOJFDOD.Clear();
		GFBMHBCGBNA.Clear();
		AKKJNIJIOID = -1;
	}

	private bool ABPGKCJAMHJ(Vector3 ADIKLNIHNLK, Vector3 IGEOCCMNKIJ)
	{
		Vector3 vector = ADIKLNIHNLK - IGEOCCMNKIJ;
		if ((double)vector.x <= 0.001 && (double)vector.y <= 0.001)
		{
			return (double)vector.z <= 0.001;
		}
		return false;
	}

	public void EEHGKADFKEL()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Clear();
		stringBuilder.Append($"FinalAngle: {FFKEHCCBLCE}\n");
		stringBuilder.Append($"Final: {AKKJNIJIOID}");
		if (EFENBOJFDOD != null)
		{
			for (int i = 0; i < EFENBOJFDOD.Count; i++)
			{
				stringBuilder.Append($"{i}:  {EFENBOJFDOD.get_Item(i).Item1}|{EFENBOJFDOD.get_Item(i).Item3} ");
			}
		}
		ICGIBJMKKJL.HCACLDKOOCC(" " + stringBuilder.ToString());
	}

	private bool FDCCKMJDALJ((int x, int y, int z) ACCGGGPIHAM, (int x, int y, int z) FMDHHEJLPML)
	{
		if (ACCGGGPIHAM.x == FMDHHEJLPML.x && ACCGGGPIHAM.y == FMDHHEJLPML.y)
		{
			return ACCGGGPIHAM.z == FMDHHEJLPML.z;
		}
		return false;
	}

	private (int x, int y, int z) KNJIGPNLEPJ(FCBAIIPIBMH HIBJHKBGELE)
	{
		return (x: HIBJHKBGELE.IKJFNPEOLAC, y: HIBJHKBGELE.GDHJNDIODKJ, z: HIBJHKBGELE.EBPAPNPPMIB);
	}

	public bool GOJMNEIEKAI(out Vector3 MNGAKMELDDN)
	{
		int aKKJNIJIOID = AKKJNIJIOID;
		if (aKKJNIJIOID >= EFENBOJFDOD.Count || aKKJNIJIOID < 0)
		{
			MNGAKMELDDN = Vector3.zero;
			return false;
		}
		MNGAKMELDDN = LOCMLCMACDE(EFENBOJFDOD.get_Item(aKKJNIJIOID));
		return true;
	}

	private Vector3 LOCMLCMACDE((int x, int y, int z) HIBJHKBGELE)
	{
		return new Vector3(HIBJHKBGELE.x, HIBJHKBGELE.y, HIBJHKBGELE.z) / IPDOOONLBFL.HHFMPOOCNNB.MOKLNBFLMFP();
	}

	public bool AGLBMBJNJCD()
	{
		return AKKJNIJIOID == 0;
	}

	public void AHNCEBHAGLO(RepeatedField<FCBAIIPIBMH> GMKBALLONGK = null)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Clear();
		if (GMKBALLONGK != null)
		{
			stringBuilder.Append($"Receive : IsReversePath = {OJOMHNJJACP}");
			for (int i = 0; i < GMKBALLONGK.Count; i++)
			{
				stringBuilder.Append($"{i}: {GMKBALLONGK[i].IKJFNPEOLAC}|{GMKBALLONGK[i].EBPAPNPPMIB} ");
			}
			stringBuilder.Append("\nbefore: ");
		}
		if (EFENBOJFDOD != null)
		{
			for (int j = 0; j < EFENBOJFDOD.Count; j++)
			{
				stringBuilder.Append($"{j}:  {EFENBOJFDOD.get_Item(j).Item1}|{EFENBOJFDOD.get_Item(j).Item3} ");
			}
		}
		stringBuilder.Append($"CurrentIndex: {AKKJNIJIOID}");
		ICGIBJMKKJL.HCACLDKOOCC(" " + stringBuilder.ToString());
	}

	public bool GAPJIJDOPFN()
	{
		if (!BBOLBCGGAHP())
		{
			return true;
		}
		if (AKKJNIJIOID == EFENBOJFDOD.Count - 1)
		{
			return true;
		}
		return false;
	}

	public bool BBOLBCGGAHP()
	{
		return EFENBOJFDOD.Count > 0;
	}

	public void JPAGKFMKKBF(PGIDJFMDDPH.IBFLKBGCOKM.NGBCHKKAIEI.NKKDPEJJCNC.ODAKNOAEGID DPNDBEBCAGB, bool OGBCMMNGEDK = false)
	{
		RepeatedField<FCBAIIPIBMH> repeatedField = DPNDBEBCAGB.BEGGJMADLDC;
		if (repeatedField == null || repeatedField.Count <= 0)
		{
			MALGGOMFLCA();
			return;
		}
		JKLDDACAEPH = OGBCMMNGEDK;
		_ = DPNDBEBCAGB.JFFNKHLBPFC;
		OJOMHNJJACP = DPNDBEBCAGB.OJOMHNJJACP;
		IJNKMELAMPO = (float)DPNDBEBCAGB.JENMMJFKBCO * 0.01f;
		NKONDDAPKKG = OCOGOAAPCHF(repeatedField);
		if (OGBCMMNGEDK)
		{
			ICGIBJMKKJL.HCACLDKOOCC("Path receive Server = {0}", JsonFormatter.ToDiagnosticString(DPNDBEBCAGB));
			AHNCEBHAGLO(repeatedField);
			CNEHAKAIFJA(repeatedField);
			DHALMOBBEAM();
			EEHGKADFKEL();
		}
		else
		{
			CNEHAKAIFJA(repeatedField);
		}
		AKKJNIJIOID = -1;
	}

	public void DHALMOBBEAM()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Clear();
		stringBuilder.Append($"Complete: {AKKJNIJIOID}");
		if (GFBMHBCGBNA != null)
		{
			for (int i = 0; i < GFBMHBCGBNA.Count; i++)
			{
				stringBuilder.Append($"{i}:  {GFBMHBCGBNA.get_Item(i).Item1}|{GFBMHBCGBNA.get_Item(i).Item3} ");
			}
		}
		ICGIBJMKKJL.HCACLDKOOCC(" " + stringBuilder.ToString());
	}

	public void KOIKGHPHIAP()
	{
		int aKKJNIJIOID = AKKJNIJIOID;
		int aKKJNIJIOID2 = AKKJNIJIOID;
		aKKJNIJIOID2++;
		if (aKKJNIJIOID2 >= EFENBOJFDOD.Count || aKKJNIJIOID2 < 0)
		{
			return;
		}
		if (JKLDDACAEPH)
		{
			ICGIBJMKKJL.HCACLDKOOCC("MoveNext: currentMoveIndex = {0} next = {1} Len = {2}", AKKJNIJIOID, aKKJNIJIOID2, EFENBOJFDOD.Count);
		}
		AKKJNIJIOID = aKKJNIJIOID2;
		JICGMIIPFMI = true;
		if (aKKJNIJIOID >= 0 && FDCCKMJDALJ(EFENBOJFDOD.get_Item(aKKJNIJIOID), EFENBOJFDOD.get_Item(aKKJNIJIOID2)))
		{
			if (JKLDDACAEPH)
			{
				ICGIBJMKKJL.HCACLDKOOCC("MoveNext: SkipIndex = {0} vec = {1}--{2}-{3} Len = {4}", AKKJNIJIOID, EFENBOJFDOD.get_Item(aKKJNIJIOID2).Item1, EFENBOJFDOD.get_Item(aKKJNIJIOID2).Item2, EFENBOJFDOD.get_Item(aKKJNIJIOID2).Item3, EFENBOJFDOD.Count);
			}
			KOIKGHPHIAP();
		}
	}

	private bool OCOGOAAPCHF(RepeatedField<FCBAIIPIBMH> GMKBALLONGK)
	{
		if (GMKBALLONGK == null)
		{
			return true;
		}
		bool result = true;
		int num = GMKBALLONGK.Count;
		FCBAIIPIBMH fCBAIIPIBMH = null;
		if (num > 1)
		{
			while (num > 0)
			{
				num--;
				FCBAIIPIBMH fCBAIIPIBMH2 = GMKBALLONGK[num];
				if (fCBAIIPIBMH == null)
				{
					fCBAIIPIBMH = GMKBALLONGK[num];
				}
				else if (fCBAIIPIBMH.IKJFNPEOLAC != fCBAIIPIBMH2.IKJFNPEOLAC || fCBAIIPIBMH.GDHJNDIODKJ != fCBAIIPIBMH2.GDHJNDIODKJ || fCBAIIPIBMH.EBPAPNPPMIB != fCBAIIPIBMH2.EBPAPNPPMIB)
				{
					result = false;
					break;
				}
			}
		}
		return result;
	}

	public ACOILGCMPBC(int HGBFLAPDKOG)
	{
		EFENBOJFDOD = new List<(int, int, int)>(HGBFLAPDKOG);
		GFBMHBCGBNA = new List<(int, int, int)>(HGBFLAPDKOG);
		AKKJNIJIOID = -1;
	}
}
