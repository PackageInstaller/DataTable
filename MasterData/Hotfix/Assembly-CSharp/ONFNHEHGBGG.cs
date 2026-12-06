using System.Collections.Generic;
using GF.DarKov;
using UnityEngine;

public class ONFNHEHGBGG : NNMDFGDHBIO
{
	private class EDGPIDJJIDA
	{
		public Matrix4x4 AHLMNAPDHKP;

		public Vector3 OEKBDIEELED;

		public Vector3 MICLJJNHJEA;

		public EDGPIDJJIDA(BoxCollider PEOMDIHIEGP)
		{
			AHLMNAPDHKP = PEOMDIHIEGP.transform.worldToLocalMatrix;
			OEKBDIEELED = PEOMDIHIEGP.center;
			MICLJJNHJEA = PEOMDIHIEGP.size;
		}
	}

	private class CCICJOIPGFC
	{
		public uint FJLPDJOIEAI;

		public bool JMOMGEBOHGK;

		public DarKovSceneOcclusionCulling AGFOOEIJDHF;

		public readonly List<EDGPIDJJIDA> IKMMIINHKJK = new List<EDGPIDJJIDA>(4);

		public Bounds NHIFFHODDDI;

		public bool CLPBMAKGAGK;

		public void FDCHEKJPFDJ()
		{
			IKMMIINHKJK.Clear();
			CLPBMAKGAGK = false;
			IReadOnlyList<BoxCollider> readOnlyList = AGFOOEIJDHF.JAABINEEHBK;
			for (int i = 0; i < readOnlyList.Count; i++)
			{
				BoxCollider boxCollider = readOnlyList.get_Item(i);
				if (!(boxCollider == null))
				{
					IKMMIINHKJK.Add(new EDGPIDJJIDA(boxCollider));
					HBDBLGMJJEK(boxCollider);
				}
			}
		}

		private void HBDBLGMJJEK(BoxCollider PEOMDIHIEGP)
		{
			Matrix4x4 localToWorldMatrix = PEOMDIHIEGP.transform.localToWorldMatrix;
			Vector3 center = PEOMDIHIEGP.center;
			Vector3 vector = PEOMDIHIEGP.size * 0.5f;
			for (int i = -1; i <= 1; i += 2)
			{
				for (int j = -1; j <= 1; j += 2)
				{
					for (int k = -1; k <= 1; k += 2)
					{
						Vector3 point = center + new Vector3(vector.x * (float)i, vector.y * (float)j, vector.z * (float)k);
						Vector3 vector2 = localToWorldMatrix.MultiplyPoint3x4(point);
						if (!CLPBMAKGAGK)
						{
							NHIFFHODDDI = new Bounds(vector2, Vector3.zero);
							CLPBMAKGAGK = true;
						}
						else
						{
							NHIFFHODDDI.Encapsulate(vector2);
						}
					}
				}
			}
		}

		public CCICJOIPGFC(DarKovSceneOcclusionCulling PEJNLIBHBFJ)
		{
			AGFOOEIJDHF = PEJNLIBHBFJ;
			FDCHEKJPFDJ();
		}
	}

	private const float DBKHGCDHKMP = 1.5f;

	private PMNDGJJMIOH LIDBCHCEKGA;

	private uint AOLAGJDAGLA;

	private readonly Dictionary<uint, CCICJOIPGFC> EHODHHHMJIH = new Dictionary<uint, CCICJOIPGFC>(8);

	private readonly HashSet<uint> NAIMOFHHOKO = new HashSet<uint>();

	private readonly HashSet<uint> BDFCOLAPMEF = new HashSet<uint>();

	private readonly HashSet<uint> BMPEEOGNBIB = new HashSet<uint>();

	private static bool MMDAAKOAAOI(CCICJOIPGFC MFEGNJHOFCM, Vector3 LNBDHLMMAIF, Vector3 FJPMLJHFICH)
	{
		if (!MFEGNJHOFCM.CLPBMAKGAGK || !LFGHDNOJCOJ(MFEGNJHOFCM.NHIFFHODDDI, LNBDHLMMAIF, FJPMLJHFICH))
		{
			return false;
		}
		for (int i = 0; i < MFEGNJHOFCM.IKMMIINHKJK.Count; i++)
		{
			EDGPIDJJIDA eDGPIDJJIDA = MFEGNJHOFCM.IKMMIINHKJK.get_Item(i);
			Vector3 cONEILLICCH = eDGPIDJJIDA.AHLMNAPDHKP.MultiplyPoint3x4(LNBDHLMMAIF) - eDGPIDJJIDA.OEKBDIEELED;
			Vector3 jCECOLIPJCB = eDGPIDJJIDA.AHLMNAPDHKP.MultiplyPoint3x4(FJPMLJHFICH) - eDGPIDJJIDA.OEKBDIEELED;
			Vector3 pFELAHGAKCI = eDGPIDJJIDA.MICLJJNHJEA * 0.5f;
			if (GCDKPGDAPNN(cONEILLICCH, jCECOLIPJCB, pFELAHGAKCI))
			{
				return true;
			}
		}
		return false;
	}

	private static bool GCDKPGDAPNN(Vector3 CONEILLICCH, Vector3 JCECOLIPJCB, Vector3 PFELAHGAKCI)
	{
		Vector3 vector = JCECOLIPJCB - CONEILLICCH;
		float PIEJCMLCBBL = 0f;
		float CNAEFEOPFPD = 1f;
		if (GFKJJNGFGLB(CONEILLICCH.x, vector.x, PFELAHGAKCI.x, ref PIEJCMLCBBL, ref CNAEFEOPFPD) && GFKJJNGFGLB(CONEILLICCH.y, vector.y, PFELAHGAKCI.y, ref PIEJCMLCBBL, ref CNAEFEOPFPD))
		{
			return GFKJJNGFGLB(CONEILLICCH.z, vector.z, PFELAHGAKCI.z, ref PIEJCMLCBBL, ref CNAEFEOPFPD);
		}
		return false;
	}

	public override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
		base.LKOLLIOIEBI(PHLIBECGKMO);
		LIDBCHCEKGA = PHLALMOHEID.NJDAHKKCOKB;
		if (LIDBCHCEKGA == null || LIDBCHCEKGA.AGKLHECLKBL == null)
		{
			foreach (KeyValuePair<uint, CCICJOIPGFC> item in EHODHHHMJIH)
			{
				if (item.Value.JMOMGEBOHGK)
				{
					item.Value.JMOMGEBOHGK = false;
					item.Value.AGFOOEIJDHF?.FAHBAIGEDHJ();
				}
			}
			NJFPKGONLLM();
			return;
		}
		Vector3 vector = LIDBCHCEKGA.AGKLHECLKBL.COAJIAIFHLN.NNIKPDKALCI;
		Vector3 fJPMLJHFICH = vector + Vector3.up * 1.5f;
		foreach (uint item2 in NAIMOFHHOKO)
		{
			if (!EHODHHHMJIH.TryGetValue(item2, out var value))
			{
				continue;
			}
			if (MMDAAKOAAOI(value, vector, fJPMLJHFICH))
			{
				if (!value.JMOMGEBOHGK)
				{
					value.JMOMGEBOHGK = true;
					value.AGFOOEIJDHF?.GDFIIIIBNKO();
				}
			}
			else if (value.JMOMGEBOHGK)
			{
				value.JMOMGEBOHGK = false;
				value.AGFOOEIJDHF?.FAHBAIGEDHJ();
			}
		}
		NJFPKGONLLM();
	}

	private void NJFPKGONLLM()
	{
		if (BDFCOLAPMEF.Count > 0)
		{
			foreach (uint item in BDFCOLAPMEF)
			{
				NAIMOFHHOKO.Add(item);
			}
			BDFCOLAPMEF.Clear();
		}
		if (BMPEEOGNBIB.Count <= 0)
		{
			return;
		}
		foreach (uint item2 in BMPEEOGNBIB)
		{
			NAIMOFHHOKO.Remove(item2);
		}
		BMPEEOGNBIB.Clear();
	}

	public void NFJBOHDMJGP(uint FJLPDJOIEAI)
	{
		if (EHODHHHMJIH.TryGetValue(FJLPDJOIEAI, out var value) && value.JMOMGEBOHGK)
		{
			value.JMOMGEBOHGK = false;
			value.AGFOOEIJDHF?.FAHBAIGEDHJ();
		}
		EHODHHHMJIH.Remove(FJLPDJOIEAI);
		BMPEEOGNBIB.Add(FJLPDJOIEAI);
		BDFCOLAPMEF.Remove(FJLPDJOIEAI);
	}

	public override void DMACILDKJIL()
	{
		LIDBCHCEKGA = PHLALMOHEID.NJDAHKKCOKB;
	}

	public uint CCKGCAOLPEL(DarKovSceneOcclusionCulling PEJNLIBHBFJ)
	{
		AOLAGJDAGLA++;
		CCICJOIPGFC cCICJOIPGFC = new CCICJOIPGFC(PEJNLIBHBFJ);
		cCICJOIPGFC.FJLPDJOIEAI = AOLAGJDAGLA;
		EHODHHHMJIH.Add(cCICJOIPGFC.FJLPDJOIEAI, cCICJOIPGFC);
		return AOLAGJDAGLA;
	}

	public override void HFDIIEGCJFF()
	{
		foreach (KeyValuePair<uint, CCICJOIPGFC> item in EHODHHHMJIH)
		{
			item.Value.AGFOOEIJDHF?.NCCMLIIEFHG();
		}
		EHODHHHMJIH.Clear();
		NAIMOFHHOKO.Clear();
		BDFCOLAPMEF.Clear();
		BMPEEOGNBIB.Clear();
		AOLAGJDAGLA = 0u;
		DarKovSceneOcclusionCulling.NFPEJIPGPKO();
	}

	public override void BIAFEHHDHEF()
	{
	}

	public void BANGKHGCNEC(uint FJLPDJOIEAI)
	{
		if (EHODHHHMJIH.TryGetValue(FJLPDJOIEAI, out var value) && value.JMOMGEBOHGK)
		{
			value.JMOMGEBOHGK = false;
			value.AGFOOEIJDHF?.FAHBAIGEDHJ();
		}
		BMPEEOGNBIB.Add(FJLPDJOIEAI);
		BDFCOLAPMEF.Remove(FJLPDJOIEAI);
	}

	public void HFMGBHELBHL(uint FJLPDJOIEAI)
	{
		BDFCOLAPMEF.Add(FJLPDJOIEAI);
		BMPEEOGNBIB.Remove(FJLPDJOIEAI);
	}

	public void DPAAJMBPODL(uint FJLPDJOIEAI)
	{
		if (EHODHHHMJIH.TryGetValue(FJLPDJOIEAI, out var value))
		{
			value.FDCHEKJPFDJ();
		}
	}

	private static bool GFKJJNGFGLB(float CONEILLICCH, float LNMBPJHDCHD, float PFELAHGAKCI, ref float PIEJCMLCBBL, ref float CNAEFEOPFPD)
	{
		if (Mathf.Approximately(LNMBPJHDCHD, 0f))
		{
			return Mathf.Abs(CONEILLICCH) <= PFELAHGAKCI;
		}
		float num = 1f / LNMBPJHDCHD;
		float num2 = (0f - PFELAHGAKCI - CONEILLICCH) * num;
		float num3 = (PFELAHGAKCI - CONEILLICCH) * num;
		if (num2 > num3)
		{
			float num4 = num2;
			num2 = num3;
			num3 = num4;
		}
		PIEJCMLCBBL = Mathf.Max(PIEJCMLCBBL, num2);
		CNAEFEOPFPD = Mathf.Min(CNAEFEOPFPD, num3);
		return PIEJCMLCBBL <= CNAEFEOPFPD;
	}

	private static bool LFGHDNOJCOJ(Bounds DFADCJIPDON, Vector3 CONEILLICCH, Vector3 JCECOLIPJCB)
	{
		Vector3 min = DFADCJIPDON.min;
		Vector3 max = DFADCJIPDON.max;
		if (CONEILLICCH.x >= min.x && CONEILLICCH.x <= max.x && CONEILLICCH.z >= min.z && CONEILLICCH.z <= max.z && CONEILLICCH.y <= max.y)
		{
			return JCECOLIPJCB.y >= min.y;
		}
		return false;
	}
}
