using System.Collections.Generic;
using System.Runtime.CompilerServices;
using GF.DarKov.VolumeTrigger;
using UnityEngine;

internal sealed class OABCCAIDJJH
{
	private const string OBMPCABEPHF = "[VolumeTrigger]";

	private static readonly CNDHCHGCEMA[] JPHKPHPDPBL = new CNDHCHGCEMA[0];

	private readonly Dictionary<uint, int> GBFDGLCHEBG = new Dictionary<uint, int>();

	private CNDHCHGCEMA[] OFFIIEPHGHO = JPHKPHPDPBL;

	private int NKECONKLHPB;

	[CompilerGenerated]
	private uint IOEHFEKGLDK__BackingField;

	private int CHCKDFHGHMK = -1;

	internal uint PLEIIOBPELL
	{
		[CompilerGenerated]
		get
		{
			return IOEHFEKGLDK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			IOEHFEKGLDK__BackingField = value;
		}
	}

	internal CNDHCHGCEMA[] KGCGOMHGGGG => OFFIIEPHGHO;

	internal int PLOJGEPEHHL => NKECONKLHPB;

	internal int GJKIIPMEHEF => CHCKDFHGHMK;

	internal bool GIPBJLHJPOO(uint NBLKKEKGAGC, bool DOPNDNCHIAB)
	{
		if (!GBFDGLCHEBG.TryGetValue(NBLKKEKGAGC, out var value))
		{
			ICGIBJMKKJL.HCACLDKOOCC("[VolumeTrigger] set enabled failed, id not found: id={0}", NBLKKEKGAGC);
			return false;
		}
		PHHDGOGMELA(ref OFFIIEPHGHO[value], DOPNDNCHIAB);
		return true;
	}

	internal int KNHEDNPGMGF(uint NBLKKEKGAGC)
	{
		if (!GBFDGLCHEBG.TryGetValue(NBLKKEKGAGC, out var value))
		{
			return 0;
		}
		return OFFIIEPHGHO[value].BNDGKIHIAFF;
	}

	internal bool HCAOBPFNMBD(uint NBLKKEKGAGC, bool AKCIELFCDEF)
	{
		if (!GBFDGLCHEBG.TryGetValue(NBLKKEKGAGC, out var value))
		{
			return false;
		}
		ref CNDHCHGCEMA reference = ref OFFIIEPHGHO[value];
		if (!reference.JEKKLONAJKK)
		{
			return false;
		}
		if (!HLPNBCJEGLJ.DFAAKGNJLNJ(reference.APDEAGJFCDI, HLLKLCIIBHM.Enter))
		{
			return false;
		}
		if (reference.BFPDEPBEOAK == GHJBANOJLLM.Once && reference.JFKJADCONEN)
		{
			return false;
		}
		if (AKCIELFCDEF)
		{
			return reference.BPBGGLJHHIO;
		}
		if (!reference.BPBGGLJHHIO)
		{
			return reference.BNDGKIHIAFF > 0;
		}
		return true;
	}

	internal void NIJCKENBIHJ()
	{
		PLEIIOBPELL++;
		for (int i = 0; i < NKECONKLHPB; i++)
		{
			OFFIIEPHGHO[i] = default;
		}
		NKECONKLHPB = 0;
		GBFDGLCHEBG.Clear();
		CHCKDFHGHMK = -1;
	}

	internal bool DKACHJPFHAJ(uint DONIJOKCEHD, bool DOPNDNCHIAB)
	{
		int num = 0;
		for (int i = 0; i < NKECONKLHPB; i++)
		{
			if (OFFIIEPHGHO[i].NIGNAOPNOIE == DONIJOKCEHD)
			{
				PHHDGOGMELA(ref OFFIIEPHGHO[i], DOPNDNCHIAB);
				num++;
			}
		}
		if (num == 0)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[VolumeTrigger] set group enabled failed, group not found: group={0}", DONIJOKCEHD);
			return false;
		}
		return true;
	}

	internal bool IFJABGMAMOB(uint NBLKKEKGAGC)
	{
		return GBFDGLCHEBG.ContainsKey(NBLKKEKGAGC);
	}

	internal bool DMKAOIACCIN(uint NBLKKEKGAGC, out Vector3 PLBJLNMMDCI)
	{
		if (!GBFDGLCHEBG.TryGetValue(NBLKKEKGAGC, out var value))
		{
			PLBJLNMMDCI = Vector3.zero;
			return false;
		}
		float num = ((OFFIIEPHGHO[value].HFMEINEPBBE == 1) ? OFFIIEPHGHO[value].CNADDGGDFKA : OFFIIEPHGHO[value].EDDKPDOBKPD.y);
		Quaternion quaternion = Quaternion.Inverse(OFFIIEPHGHO[value].JDGPGEOIDOF);
		PLBJLNMMDCI = OFFIIEPHGHO[value].LLNFIDOBHCG + quaternion * new Vector3(0f, 0f - num, 0f);
		return true;
	}

	internal bool GBLEOLOKFKF(uint NBLKKEKGAGC)
	{
		if (GBFDGLCHEBG.TryGetValue(NBLKKEKGAGC, out var value))
		{
			return OFFIIEPHGHO[value].BPBGGLJHHIO;
		}
		return false;
	}

	internal void HCNACLAIJAB(uint CNIAKPFKFJF, DarKovVolumeTriggerExportData[] IKFIGPANENK)
	{
		NIJCKENBIHJ();
		int num = IKFIGPANENK?.Length ?? 0;
		if (OFFIIEPHGHO.Length < num)
		{
			OFFIIEPHGHO = new CNDHCHGCEMA[num];
		}
		for (int i = 0; i < num; i++)
		{
			PHHNEBNGDAP.LCDPGLOIAGK(ref IKFIGPANENK[i], out OFFIIEPHGHO[i]);
			GBFDGLCHEBG.set_Item(OFFIIEPHGHO[i].NKADKGAMLLJ, i);
		}
		NKECONKLHPB = num;
		CHCKDFHGHMK = (int)CNIAKPFKFJF;
	}

	private static void PHHDGOGMELA(ref CNDHCHGCEMA GIANBBJADPH, bool DOPNDNCHIAB)
	{
		if (DOPNDNCHIAB && !GIANBBJADPH.JEKKLONAJKK)
		{
			GIANBBJADPH.BPBGGLJHHIO = false;
		}
		GIANBBJADPH.JEKKLONAJKK = DOPNDNCHIAB;
	}

	internal void BPGKBKBCKNO(uint NBLKKEKGAGC, uint MOOFPJHEOFA, uint AFPNBBOHOEO, bool GAHDKALPEHO)
	{
		if (AFPNBBOHOEO == PLEIIOBPELL && GBFDGLCHEBG.TryGetValue(NBLKKEKGAGC, out var value) && OFFIIEPHGHO[value].BBMEMCDLKCO == MOOFPJHEOFA && OFFIIEPHGHO[value].KGONGBHABDO == GBAJFMGECMA.Cutscene)
		{
			OFFIIEPHGHO[value].JFKJADCONEN = GAHDKALPEHO;
		}
	}

	internal bool MIOJALEJGLP(uint NBLKKEKGAGC, out uint MOOFPJHEOFA)
	{
		MOOFPJHEOFA = 0u;
		if (!GBFDGLCHEBG.TryGetValue(NBLKKEKGAGC, out var value) || OFFIIEPHGHO[value].KGONGBHABDO != GBAJFMGECMA.Cutscene)
		{
			return false;
		}
		MOOFPJHEOFA = OFFIIEPHGHO[value].BBMEMCDLKCO;
		return MOOFPJHEOFA != 0;
	}

	internal bool LJHKKCHDILE(uint NBLKKEKGAGC)
	{
		if (!GBFDGLCHEBG.TryGetValue(NBLKKEKGAGC, out var value))
		{
			ICGIBJMKKJL.HCACLDKOOCC("[VolumeTrigger] reset failed, id not found: id={0}", NBLKKEKGAGC);
			return false;
		}
		ref CNDHCHGCEMA reference = ref OFFIIEPHGHO[value];
		reference.JFKJADCONEN = false;
		reference.AOBHDCGBKKH = false;
		reference.BNDGKIHIAFF = 0;
		reference.BPBGGLJHHIO = false;
		return true;
	}
}
