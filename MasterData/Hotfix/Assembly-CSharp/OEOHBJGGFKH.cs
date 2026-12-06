using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class OEOHBJGGFKH
{
	public static float NAHINAHLMEK = 1f;

	[CompilerGenerated]
	private Vector3 IOMPCDDHFGA__BackingField;

	[CompilerGenerated]
	private Vector2Int AHOOCJGNOHN__BackingField;

	public const float GDHHODOGLMC = 0.1f;

	private readonly Dictionary<Vector2Int, Dictionary<uint, bool>> LDKJHMBLFII = new Dictionary<Vector2Int, Dictionary<uint, bool>>();

	private HashSet<Vector2Int> DABMHFEFIII;

	private HashSet<Vector2Int> DOIFGGGHCKF;

	private Dictionary<Vector2Int, float> NJLPODGLCPH;

	private readonly Dictionary<uint, List<Vector2Int>> NCFKIDFKPCN = new Dictionary<uint, List<Vector2Int>>();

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

	public bool IHGBMJHICEM => DABMHFEFIII != null;

	public IReadOnlyCollection<Vector2Int> LNJDJOEIKEE => DABMHFEFIII;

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

	public void FMHAAPLBFOP(uint FGCKOBMEKBH, List<Vector2Int> CGNLLOMBNLC, HashSet<Vector2Int> ONEFPEBAOCF = null)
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
				value2 = new Dictionary<uint, bool>();
				LDKJHMBLFII.set_Item(item2, value2);
			}
			value2.set_Item(FGCKOBMEKBH, ONEFPEBAOCF?.Contains(item2) ?? false);
		}
	}

	public Vector2Int ECKIIOJOJLF(Vector3 MJKKFAGFKPA)
	{
		Vector3 vector = MJKKFAGFKPA - JMMOANKCCOK;
		return new Vector2Int(Mathf.FloorToInt(vector.x / NAHINAHLMEK + 0.0001f), Mathf.FloorToInt(vector.z / NAHINAHLMEK + 0.0001f));
	}

	public void PMGMLNJBOPA(Dictionary<Vector2Int, float> MBKIKJCCCDC)
	{
		NJLPODGLCPH = ((MBKIKJCCCDC != null && MBKIKJCCCDC.Count > 0) ? MBKIKJCCCDC : null);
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

	public IReadOnlyCollection<uint> IGALNINIBBD(Vector2Int HPFIIAAENEO)
	{
		LDKJHMBLFII.TryGetValue(HPFIIAAENEO, out var value);
		return value?.Keys;
	}

	public Vector3 ECODGCKNFCL(Vector2Int OAIDLDDMEKA)
	{
		return JMMOANKCCOK + new Vector3((float)OAIDLDDMEKA.x * NAHINAHLMEK, 0f, (float)OAIDLDDMEKA.y * NAHINAHLMEK);
	}

	public void HEHNJKIAEDI(HashSet<Vector2Int> CGNLLOMBNLC)
	{
		DOIFGGGHCKF = ((CGNLLOMBNLC != null && CGNLLOMBNLC.Count > 0) ? CGNLLOMBNLC : null);
	}

	public bool GPINJKGCFKN(Vector2Int HPFIIAAENEO)
	{
		if (DOIFGGGHCKF != null)
		{
			return DOIFGGGHCKF.Contains(HPFIIAAENEO);
		}
		return false;
	}

	public bool DLHGLOECPMF(List<Vector2Int> CGNLLOMBNLC, float IIDLNHFNHMB)
	{
		foreach (Vector2Int item in CGNLLOMBNLC)
		{
			if (!PGJAFPOIEAG(item, IIDLNHFNHMB))
			{
				return false;
			}
		}
		return true;
	}

	public HashSet<Vector2Int> KEBEACIBPEA(List<Vector2Int> CGNLLOMBNLC, uint FGCIJJMNNPJ = 0u, uint MDCJADGDMAD = 0u, HashSet<uint> HMNKCGEMEOP = null, Dictionary<Vector2Int, HashSet<uint>> AEHJFIKHCDK = null, Func<uint, bool> CLFHAKLGMDM = null)
	{
		HashSet<Vector2Int> hashSet = new HashSet<Vector2Int>();
		foreach (Vector2Int item in CGNLLOMBNLC)
		{
			if (!LDKJHMBLFII.TryGetValue(item, out var value))
			{
				continue;
			}
			bool flag = false;
			foreach (KeyValuePair<uint, bool> item2 in value)
			{
				if (item2.Key != FGCIJJMNNPJ && item2.Key != MDCJADGDMAD && (HMNKCGEMEOP == null || !HMNKCGEMEOP.Contains(item2.Key)) && (AEHJFIKHCDK == null || !AEHJFIKHCDK.TryGetValue(item, out var value2) || !value2.Contains(item2.Key)) && (!item2.Value || (CLFHAKLGMDM != null && !CLFHAKLGMDM(item2.Key))))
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

	public bool PGJAFPOIEAG(Vector2Int HPFIIAAENEO, float IIDLNHFNHMB)
	{
		if (HPFIIAAENEO.x < 0 || HPFIIAAENEO.x >= EJIPGJNPBFF.x || HPFIIAAENEO.y < 0 || HPFIIAAENEO.y >= EJIPGJNPBFF.y)
		{
			return false;
		}
		if (DABMHFEFIII != null && !DABMHFEFIII.Contains(HPFIIAAENEO))
		{
			return false;
		}
		if (NJLPODGLCPH != null && NJLPODGLCPH.TryGetValue(HPFIIAAENEO, out var value) && Mathf.Abs(IIDLNHFNHMB - value) > 0.1f)
		{
			return false;
		}
		return true;
	}

	public OEOHBJGGFKH(Vector3 FPCBBCBABEO, int IPECNGCHNGO, int FEJKEEJAKIO)
	{
		NAHINAHLMEK = (float)LKPKEOCIFAI.IHMIGPPBMCB.PAPPPLONBEG;
		JMMOANKCCOK = FPCBBCBABEO;
		EJIPGJNPBFF = new Vector2Int(IPECNGCHNGO, FEJKEEJAKIO);
	}

	public bool FHLKDIACLAG(Vector2Int HPFIIAAENEO, uint FGCIJJMNNPJ = 0u, uint MDCJADGDMAD = 0u, HashSet<uint> HMNKCGEMEOP = null, Dictionary<Vector2Int, HashSet<uint>> AEHJFIKHCDK = null, Func<uint, bool> CLFHAKLGMDM = null)
	{
		if (!LDKJHMBLFII.TryGetValue(HPFIIAAENEO, out var value))
		{
			return false;
		}
		if (FGCIJJMNNPJ != 0 && value.ContainsKey(FGCIJJMNNPJ))
		{
			return false;
		}
		if (HMNKCGEMEOP != null)
		{
			foreach (uint item in HMNKCGEMEOP)
			{
				if (value.ContainsKey(item))
				{
					return false;
				}
			}
		}
		if (AEHJFIKHCDK != null && AEHJFIKHCDK.TryGetValue(HPFIIAAENEO, out var value2))
		{
			foreach (uint item2 in value2)
			{
				if (value.ContainsKey(item2))
				{
					return false;
				}
			}
		}
		foreach (KeyValuePair<uint, bool> item3 in value)
		{
			if (item3.Key != FGCIJJMNNPJ && item3.Key != MDCJADGDMAD && (HMNKCGEMEOP == null || !HMNKCGEMEOP.Contains(item3.Key)) && (AEHJFIKHCDK == null || !AEHJFIKHCDK.TryGetValue(HPFIIAAENEO, out var value3) || !value3.Contains(item3.Key)) && (!item3.Value || (CLFHAKLGMDM != null && !CLFHAKLGMDM(item3.Key))))
			{
				return true;
			}
		}
		return false;
	}

	public bool NOEEMIOGMAI(Vector2Int HPFIIAAENEO, uint FGCKOBMEKBH)
	{
		Dictionary<uint, bool> value;
		bool value2 = default;
		return (LDKJHMBLFII.TryGetValue(HPFIIAAENEO, out value) && value.TryGetValue(FGCKOBMEKBH, out value2)) & value2;
	}

	public void NIJCKENBIHJ()
	{
		LDKJHMBLFII.Clear();
		NCFKIDFKPCN.Clear();
	}

	public bool PGJAFPOIEAG(Vector2Int HPFIIAAENEO)
	{
		if (HPFIIAAENEO.x < 0 || HPFIIAAENEO.x >= EJIPGJNPBFF.x || HPFIIAAENEO.y < 0 || HPFIIAAENEO.y >= EJIPGJNPBFF.y)
		{
			return false;
		}
		if (DABMHFEFIII != null && !DABMHFEFIII.Contains(HPFIIAAENEO))
		{
			return false;
		}
		return true;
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

	public void PLBJGAJODDM(HashSet<Vector2Int> CGNLLOMBNLC)
	{
		DABMHFEFIII = ((CGNLLOMBNLC != null && CGNLLOMBNLC.Count > 0) ? CGNLLOMBNLC : null);
	}
}
