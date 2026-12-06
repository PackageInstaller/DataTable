using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class AFFKAAPDEDD
{
	[CompilerGenerated]
	private uint DIHJIEFPDLD__BackingField;

	[CompilerGenerated]
	private Vector3 IOMPCDDHFGA__BackingField;

	[CompilerGenerated]
	private Vector3 DLFECDBGCFK__BackingField;

	[CompilerGenerated]
	private Vector3 AMMIBGFHDNB__BackingField;

	[CompilerGenerated]
	private Vector3 DJIPGKBFHCL__BackingField;

	[CompilerGenerated]
	private Vector2Int AHOOCJGNOHN__BackingField;

	[CompilerGenerated]
	private Quaternion BJPIEFIMJAO__BackingField;

	private readonly Dictionary<Vector2Int, HashSet<uint>> LDKJHMBLFII = new Dictionary<Vector2Int, HashSet<uint>>();

	private readonly Dictionary<uint, List<Vector2Int>> NCFKIDFKPCN = new Dictionary<uint, List<Vector2Int>>();

	private HashSet<Vector2Int> DOIFGGGHCKF;

	public uint FELJPPCKCLO
	{
		[CompilerGenerated]
		get
		{
			return DIHJIEFPDLD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DIHJIEFPDLD__BackingField = value;
		}
	}

	public Vector3 JMMOANKCCOK
	{
		[CompilerGenerated]
		get
		{
			return IOMPCDDHFGA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IOMPCDDHFGA__BackingField = value;
		}
	}

	public Vector3 BPCFJMHHOME
	{
		[CompilerGenerated]
		get
		{
			return DLFECDBGCFK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DLFECDBGCFK__BackingField = value;
		}
	}

	public Vector3 OFCFCINJNFK
	{
		[CompilerGenerated]
		get
		{
			return AMMIBGFHDNB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AMMIBGFHDNB__BackingField = value;
		}
	}

	public Vector3 KNKFIMGAHNG
	{
		[CompilerGenerated]
		get
		{
			return DJIPGKBFHCL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DJIPGKBFHCL__BackingField = value;
		}
	}

	public Vector2Int EJIPGJNPBFF
	{
		[CompilerGenerated]
		get
		{
			return AHOOCJGNOHN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AHOOCJGNOHN__BackingField = value;
		}
	}

	public Quaternion FKJELPKBGIJ
	{
		[CompilerGenerated]
		get
		{
			return BJPIEFIMJAO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BJPIEFIMJAO__BackingField = value;
		}
	}

	public IReadOnlyCollection<Vector2Int> BHENDBGFAAG => DOIFGGGHCKF;

	private void EGJDEOGAGNN(Vector2Int HPFIIAAENEO, uint FGCKOBMEKBH)
	{
		if (LDKJHMBLFII.TryGetValue(HPFIIAAENEO, out var value))
		{
			value.Remove(FGCKOBMEKBH);
			if (value.Count == 0)
			{
				LDKJHMBLFII.Remove(HPFIIAAENEO);
			}
		}
	}

	public void FMHAAPLBFOP(uint FGCKOBMEKBH, List<Vector2Int> CGNLLOMBNLC)
	{
		if (NCFKIDFKPCN.TryGetValue(FGCKOBMEKBH, out var value))
		{
			foreach (Vector2Int item in value)
			{
				EGJDEOGAGNN(item, FGCKOBMEKBH);
			}
		}
		NCFKIDFKPCN.set_Item(FGCKOBMEKBH, new List<Vector2Int>(CGNLLOMBNLC));
		foreach (Vector2Int item2 in CGNLLOMBNLC)
		{
			if (!LDKJHMBLFII.TryGetValue(item2, out var value2))
			{
				value2 = new HashSet<uint>();
				LDKJHMBLFII.set_Item(item2, value2);
			}
			value2.Add(FGCKOBMEKBH);
		}
	}

	public HashSet<uint> IGALNINIBBD(Vector2Int HPFIIAAENEO)
	{
		LDKJHMBLFII.TryGetValue(HPFIIAAENEO, out var value);
		return value;
	}

	public Vector3 ECODGCKNFCL(Vector2Int OAIDLDDMEKA)
	{
		float nAHINAHLMEK = OEOHBJGGFKH.NAHINAHLMEK;
		return JMMOANKCCOK + BPCFJMHHOME * ((float)OAIDLDDMEKA.x * nAHINAHLMEK) + OFCFCINJNFK * ((float)OAIDLDDMEKA.y * nAHINAHLMEK);
	}

	public HashSet<Vector2Int> KEBEACIBPEA(List<Vector2Int> CGNLLOMBNLC, uint FGCIJJMNNPJ = 0u)
	{
		HashSet<Vector2Int> hashSet = new HashSet<Vector2Int>();
		foreach (Vector2Int item in CGNLLOMBNLC)
		{
			if (!LDKJHMBLFII.TryGetValue(item, out var value))
			{
				continue;
			}
			bool flag = false;
			foreach (uint item2 in value)
			{
				if (item2 != FGCIJJMNNPJ)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				hashSet.Add(item);
			}
		}
		return hashSet;
	}

	public bool FHLKDIACLAG(Vector2Int HPFIIAAENEO, uint FGCIJJMNNPJ = 0u)
	{
		if (!LDKJHMBLFII.TryGetValue(HPFIIAAENEO, out var value))
		{
			return false;
		}
		foreach (uint item in value)
		{
			if (item != FGCIJJMNNPJ)
			{
				return true;
			}
		}
		return false;
	}

	public bool DLHGLOECPMF(List<Vector2Int> CGNLLOMBNLC)
	{
		foreach (Vector2Int item in CGNLLOMBNLC)
		{
			if (!PGJAFPOIEAG(item))
			{
				return false;
			}
		}
		return true;
	}

	public void NIJCKENBIHJ()
	{
		LDKJHMBLFII.Clear();
		NCFKIDFKPCN.Clear();
	}

	public bool PGJAFPOIEAG(Vector2Int HPFIIAAENEO)
	{
		if (HPFIIAAENEO.x >= 0 && HPFIIAAENEO.x < EJIPGJNPBFF.x && HPFIIAAENEO.y >= 0)
		{
			return HPFIIAAENEO.y < EJIPGJNPBFF.y;
		}
		return false;
	}

	public void NEFGNEKFKPH(IEnumerable<Vector2Int> CGNLLOMBNLC)
	{
		if (CGNLLOMBNLC == null)
		{
			return;
		}
		if (DOIFGGGHCKF == null)
		{
			DOIFGGGHCKF = new HashSet<Vector2Int>();
		}
		foreach (Vector2Int item in CGNLLOMBNLC)
		{
			DOIFGGGHCKF.Add(item);
		}
	}

	public Vector2Int ECKIIOJOJLF(Vector3 MJKKFAGFKPA)
	{
		Vector3 lhs = MJKKFAGFKPA - JMMOANKCCOK;
		float nAHINAHLMEK = OEOHBJGGFKH.NAHINAHLMEK;
		return new Vector2Int(Mathf.FloorToInt(Vector3.Dot(lhs, BPCFJMHHOME) / nAHINAHLMEK + 0.0001f), Mathf.FloorToInt(Vector3.Dot(lhs, OFCFCINJNFK) / nAHINAHLMEK + 0.0001f));
	}

	public bool GPINJKGCFKN(Vector2Int HPFIIAAENEO)
	{
		if (DOIFGGGHCKF != null)
		{
			return DOIFGGGHCKF.Contains(HPFIIAAENEO);
		}
		return false;
	}

	public AFFKAAPDEDD(uint IOFIAEPHKGL, Vector3 KEEEHFNDALF, Vector3 LLIALCNKGJD, Vector3 MJLBEBJGNJF, int GJENEDKFPHB, int JAIBHNIGLJH)
	{
		FELJPPCKCLO = IOFIAEPHKGL;
		JMMOANKCCOK = KEEEHFNDALF;
		BPCFJMHHOME = ((LLIALCNKGJD.sqrMagnitude > 1E-10f) ? LLIALCNKGJD.normalized : Vector3.right);
		OFCFCINJNFK = ((MJLBEBJGNJF.sqrMagnitude > 1E-10f) ? MJLBEBJGNJF.normalized : Vector3.up);
		KNKFIMGAHNG = Vector3.Cross(BPCFJMHHOME, OFCFCINJNFK).normalized;
		if (KNKFIMGAHNG.sqrMagnitude < 1E-10f)
		{
			KNKFIMGAHNG = Vector3.forward;
		}
		EJIPGJNPBFF = new Vector2Int(GJENEDKFPHB, JAIBHNIGLJH);
		FKJELPKBGIJ = Quaternion.LookRotation(KNKFIMGAHNG, OFCFCINJNFK);
	}

	public void BDLNBOKOBPN(uint FGCKOBMEKBH)
	{
		if (!NCFKIDFKPCN.TryGetValue(FGCKOBMEKBH, out var value))
		{
			return;
		}
		foreach (Vector2Int item in value)
		{
			EGJDEOGAGNN(item, FGCKOBMEKBH);
		}
		NCFKIDFKPCN.Remove(FGCKOBMEKBH);
	}
}
