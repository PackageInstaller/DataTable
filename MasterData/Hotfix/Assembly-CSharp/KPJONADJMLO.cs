using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public sealed class KPJONADJMLO
{
	private readonly NECCJBFEJEF[] ALJOIDPCFNF;

	[CompilerGenerated]
	private readonly uint MLJJMNGIDJM__BackingField;

	[CompilerGenerated]
	private readonly int LHBMFIPHCPF__BackingField;

	[CompilerGenerated]
	private readonly uint MHMKNKEHHPN__BackingField;

	[CompilerGenerated]
	private readonly uint DKPDEBADFGN__BackingField;

	[CompilerGenerated]
	private readonly string DCHAKAGACGP__BackingField;

	[CompilerGenerated]
	private readonly string EHHPAGBMNKI__BackingField;

	public IReadOnlyList<NECCJBFEJEF> KPBHPMIPJKP => ALJOIDPCFNF;

	public uint NEHAAJCANMG
	{
		[CompilerGenerated]
		get
		{
			return MLJJMNGIDJM__BackingField;
		}
	}

	public int IEHIOEDNFAH
	{
		[CompilerGenerated]
		get
		{
			return LHBMFIPHCPF__BackingField;
		}
	}

	public uint HFECNFHCGGM
	{
		[CompilerGenerated]
		get
		{
			return MHMKNKEHHPN__BackingField;
		}
	}

	public uint JIANKDNPFDG
	{
		[CompilerGenerated]
		get
		{
			return DKPDEBADFGN__BackingField;
		}
	}

	public string HCPJEAAKHGL
	{
		[CompilerGenerated]
		get
		{
			return DCHAKAGACGP__BackingField;
		}
	}

	public string LKMBFLAJNBB
	{
		[CompilerGenerated]
		get
		{
			return EHHPAGBMNKI__BackingField;
		}
	}

	public bool GDKHJELEOOO(uint IOFIAEPHKGL, out string AFCNNBHAJKO)
	{
		object obj;
		if (IOFIAEPHKGL != 0)
		{
			obj = ((IOFIAEPHKGL == HFECNFHCGGM) ? LKMBFLAJNBB : null);
		}
		else
		{
			obj = HCPJEAAKHGL;
		}
		AFCNNBHAJKO = (string)obj;
		return AFCNNBHAJKO != null;
	}

	public KPJONADJMLO(uint ACOMAGONNML, int HDLBLNMJEIF, uint KOKKEMABOMA, uint MBPFJABGELH, string KPOLBEJHJLI, string DMPHJLGGHLM, IEnumerable<NECCJBFEJEF> MFMINCCMOAF)
	{
		if (ACOMAGONNML == 0)
		{
			throw new ArgumentOutOfRangeException("seasonId");
		}
		if (KOKKEMABOMA == 0)
		{
			throw new ArgumentOutOfRangeException("itemId");
		}
		if (string.IsNullOrWhiteSpace(KPOLBEJHJLI))
		{
			throw new ArgumentException("Initial layout is empty.", "initLayout");
		}
		if (string.IsNullOrWhiteSpace(DMPHJLGGHLM))
		{
			throw new ArgumentException("Season layout is empty.", "seasonLayout");
		}
		if (MFMINCCMOAF == null)
		{
			throw new ArgumentNullException("loots");
		}
		List<NECCJBFEJEF> list = new List<NECCJBFEJEF>();
		HashSet<uint> hashSet = new HashSet<uint>();
		HashSet<string> hashSet2 = new HashSet<string>(StringComparer.Ordinal);
		foreach (NECCJBFEJEF item in MFMINCCMOAF)
		{
			if (item == null)
			{
				throw new ArgumentException("Loot list contains a null item.", "loots");
			}
			if (!hashSet.Add(item.DDJBFOIOGCC))
			{
				throw new ArgumentException($"Duplicate loot id {item.DDJBFOIOGCC}.", "loots");
			}
			if (!hashSet2.Add(item.FEICOPKBHHI))
			{
				throw new ArgumentException("Duplicate loot node " + item.FEICOPKBHHI + ".", "loots");
			}
			list.Add(item);
		}
		list.Sort((NECCJBFEJEF left, NECCJBFEJEF right) => (left.DMPHBCMIKDG == right.DMPHBCMIKDG) ? left.DDJBFOIOGCC.CompareTo(right.DDJBFOIOGCC) : left.DMPHBCMIKDG.CompareTo(right.DMPHBCMIKDG));
		ALJOIDPCFNF = list.ToArray();
		MLJJMNGIDJM__BackingField = ACOMAGONNML;
		LHBMFIPHCPF__BackingField = HDLBLNMJEIF;
		MHMKNKEHHPN__BackingField = KOKKEMABOMA;
		DKPDEBADFGN__BackingField = MBPFJABGELH;
		DCHAKAGACGP__BackingField = KPOLBEJHJLI;
		EHHPAGBMNKI__BackingField = DMPHJLGGHLM;
	}
}
