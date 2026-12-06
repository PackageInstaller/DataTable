using System.Collections.Generic;
using UnityEngine;

public class AMCOMGLNKIJ : PFBMJGNNMAN
{
	private struct DADBANNBFMH
	{
		public HashSet<JHMKCHDEJCD> MLDILCJDNON;
	}

	private struct JHMKCHDEJCD
	{
		public uint IHCHOJFOAAJ;

		public Vector2 OPADFCOKLIM;
	}

	private struct EBCEDHEBHLN
	{
		public string FPGEFLMBLHH;

		public string NGGAGLCLPCC;
	}

	private const float KIODEOEAAPN = 10f;

	private const float GIDGNLOABCI = 10f;

	private const float PBHKHGFMLJE = 15f;

	private Dictionary<int, DADBANNBFMH> OPGFNIBCECG = new Dictionary<int, DADBANNBFMH>(10);

	private Dictionary<int, HashSet<int>> ELIBMJABALG = new Dictionary<int, HashSet<int>>(10);

	private Dictionary<uint, EBCEDHEBHLN> IDCEGHENDBK = new Dictionary<uint, EBCEDHEBHLN>(10);

	private HashSet<string> BBDBGCNNPDG = new HashSet<string>();

	private HashSet<string> ELBBCIPMOLG = new HashSet<string>();

	private List<IJPCGKFCJDE> LMFPFBPLBNH;

	private HashSet<IKDBLFHJGFF> LKKLICGMOFE;

	private float ANKABIPDNEG;

	private bool KPGAKHIKMJC;

	public override void ANNAMAKHFOD(ref ENCGPDILLCN BLBAOLKJKLI)
	{
		KPGAKHIKMJC = true;
		base.ANNAMAKHFOD(ref BLBAOLKJKLI);
	}

	private void EJCJMAELKPH()
	{
	}

	public override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		if (KPGAKHIKMJC && ANKABIPDNEG > 0f)
		{
			ANKABIPDNEG -= PHLIBECGKMO;
			if (ANKABIPDNEG <= 0f)
			{
				ANKABIPDNEG = 10f;
				EJCJMAELKPH();
			}
		}
	}

	public override void FLEEKHBILKG()
	{
	}

	public override void GHPCAEGMIMN()
	{
		KPGAKHIKMJC = true;
		ANKABIPDNEG = 10f;
	}

	public override void ECEHICEBJCD(ref ENCGPDILLCN BLBAOLKJKLI)
	{
		KPGAKHIKMJC = false;
		base.ECEHICEBJCD(ref BLBAOLKJKLI);
	}

	private void MBJLAALIGCL(IKDBLFHJGFF LHNLBNABPBD)
	{
	}

	public void FDHABGFGLOJ(IMPKDDEAOIJ HLJEIFPNEHO, GBDDENNDLIH FOKCCMBPPMC, ref HashSet<string> KMENPOEJKPO, ref HashSet<string> IFEDFMFILML)
	{
	}

	public void GIKCODBAOOE(FABGEBHBMIO CBJNHMPKKCN)
	{
		foreach (IFOIECNOJOA item2 in CBJNHMPKKCN.IBPMKGLKAGO)
		{
			OBJMHCODOMD dataById = LKPKEOCIFAI.AIHMEHAGDJG.GetDataById(item2.CAPFJNDIMAF);
			EBCEDHEBHLN value = default;
			JOPBBADAPEG.HJCPPFBMDMO(item2.NIGNAOPNOIE, ref value.FPGEFLMBLHH, ref value.NGGAGLCLPCC);
			if (!IDCEGHENDBK.ContainsKey(item2.NIGNAOPNOIE))
			{
				IDCEGHENDBK.Add(item2.NIGNAOPNOIE, value);
			}
			JHMKCHDEJCD item = new JHMKCHDEJCD
			{
				IHCHOJFOAAJ = item2.NIGNAOPNOIE,
				OPADFCOKLIM = new Vector2(dataById.OPADFCOKLIM[0], dataById.OPADFCOKLIM[2])
			};
			int key = DKJAJHIHMBN.PPPFEEDEDIK((ushort)item.OPADFCOKLIM.x, (ushort)item.OPADFCOKLIM.y);
			if (!OPGFNIBCECG.ContainsKey(key))
			{
				OPGFNIBCECG.Add(key, default);
			}
			OPGFNIBCECG.get_Item(key).MLDILCJDNON.Add(item);
		}
	}

	private void CGEBLLNJCAG()
	{
		OPGFNIBCECG.Clear();
		ELIBMJABALG.Clear();
	}

	public override void NICOKPIEMHN()
	{
		KPGAKHIKMJC = false;
		BBDBGCNNPDG.Clear();
		ELBBCIPMOLG.Clear();
	}
}
