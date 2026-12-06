using System;
using System.Collections.Generic;
using GF.DarKov;
using UnityEngine;
using UnityEngine.AI;

internal static class LHIDDAGLILD
{
	internal sealed class MLNGJNFOFCL : IDisposable
	{
		private readonly PEMFKELGDOC CICNNOCKKLP;

		private readonly List<uint> AHMLFEHAAJJ = new List<uint>();

		private readonly List<NOIBENINIII> NAIJCLKMPEF = new List<NOIBENINIII>();

		private readonly HashSet<DarKovRuntimeNavMeshRegion> NKJJGLOLOFM = new HashSet<DarKovRuntimeNavMeshRegion>();

		private bool GEINPHBFHEO;

		private bool LEDAMGMLLHI;

		internal readonly Vector3 BMPKMJAHGJB;

		internal OBAMLPPEGNF LPMKKLMLFMP()
		{
			if (GEINPHBFHEO)
			{
				return OBAMLPPEGNF.Cancelled;
			}
			bool flag = false;
			for (int num = NAIJCLKMPEF.Count - 1; num >= 0; num--)
			{
				NOIBENINIII nOIBENINIII = NAIJCLKMPEF.get_Item(num);
				KLEJAKJNEKA kLEJAKJNEKA = nOIBENINIII?.NKGLAKNLJJM?.DIMLPEDMIBI;
				if (nOIBENINIII != null && (nOIBENINIII.PCEENLDJAOB || nOIBENINIII.CLGIGBJFFBF || (kLEJAKJNEKA != null && kLEJAKJNEKA.HCGADDJLGDG)))
				{
					NAIJCLKMPEF.RemoveAt(num);
					continue;
				}
				if (nOIBENINIII == null)
				{
					LEDAMGMLLHI = true;
				}
				else
				{
					if (kLEJAKJNEKA == null || kLEJAKJNEKA.CEGLHPJPGDC)
					{
						flag = true;
						continue;
					}
					if (!kLEJAKJNEKA.MPLBMOBPADA(out var BPNAMLNEDMJ) || BPNAMLNEDMJ == null)
					{
						LEDAMGMLLHI = true;
					}
					else
					{
						DarKovRuntimeNavMeshRegion[] componentsInChildren = BPNAMLNEDMJ.GetComponentsInChildren<DarKovRuntimeNavMeshRegion>();
						foreach (DarKovRuntimeNavMeshRegion darKovRuntimeNavMeshRegion in componentsInChildren)
						{
							if (darKovRuntimeNavMeshRegion.isActiveAndEnabled)
							{
								NKJJGLOLOFM.Add(darKovRuntimeNavMeshRegion);
							}
						}
					}
				}
				NAIJCLKMPEF.RemoveAt(num);
			}
			foreach (DarKovRuntimeNavMeshRegion item in NKJJGLOLOFM)
			{
				if (!(item == null))
				{
					OBAMLPPEGNF oBAMLPPEGNF = item.FJIDCOKDAKK;
					flag |= oBAMLPPEGNF == OBAMLPPEGNF.Pending;
					LEDAMGMLLHI |= oBAMLPPEGNF == OBAMLPPEGNF.Failed;
				}
			}
			if (!flag)
			{
				if (!LEDAMGMLLHI)
				{
					return OBAMLPPEGNF.Ready;
				}
				return OBAMLPPEGNF.Failed;
			}
			return OBAMLPPEGNF.Pending;
		}

		internal MLNGJNFOFCL(Vector3 OPADFCOKLIM)
		{
			BMPKMJAHGJB = OPADFCOKLIM;
			CICNNOCKKLP = PMOPOAMOAHO.GADLNOPEHOM<PEMFKELGDOC>();
			CICNNOCKKLP?.GOGGAEFGFLH(OPADFCOKLIM, this, NAIJCLKMPEF, AHMLFEHAAJJ);
			foreach (NavMeshSurface item in NavMeshSurface.HNAOKEEMHHB)
			{
				DarKovRuntimeNavMeshRegion componentInParent = item.GetComponentInParent<DarKovRuntimeNavMeshRegion>();
				if (componentInParent != null && componentInParent.isActiveAndEnabled && componentInParent.IBGDNNDHBFJ(out var DFADCJIPDON) && LNLOPIEIDHB(OPADFCOKLIM, DFADCJIPDON.center, DFADCJIPDON.extents.magnitude))
				{
					NKJJGLOLOFM.Add(componentInParent);
				}
			}
		}

		internal void KOBFMEBKGOE(DarKovRuntimeNavMeshRegion OFFJPDGKNDL)
		{
			NKJJGLOLOFM.Add(OFFJPDGKNDL);
		}

		public void Dispose()
		{
			if (GEINPHBFHEO)
			{
				return;
			}
			GEINPHBFHEO = true;
			foreach (uint item in AHMLFEHAAJJ)
			{
				CICNNOCKKLP?.OPBJNAHHHNL(item, this);
			}
			AHMLFEHAAJJ.Clear();
			NAIJCLKMPEF.Clear();
			NKJJGLOLOFM.Clear();
		}
	}

	private const int FFLPFHDPKKP = 1;

	private const float JEBJBGHMKHO = 0.2f;

	private const float HGOFNLFGAMP = 5f;

	private const float OHAMECHDDMG = 30f;

	internal static void KOEBHNEGABE(NOIBENINIII FOKCCMBPPMC)
	{
		if (BPALCEODBDC(FOKCCMBPPMC))
		{
			FOKCCMBPPMC.FLOFFJEJKGL.CDLHIBAOLIE();
		}
	}

	internal static bool MPKBONJFFCK(NOIBENINIII FOKCCMBPPMC, out Vector3 CBMAOHHJDED)
	{
		Vector3 vector = FOKCCMBPPMC.COAJIAIFHLN.NNIKPDKALCI;
		GBKHGKCNLLH gBKHGKCNLLH = PMOPOAMOAHO.KKEFBKJAOGA<GBKHGKCNLLH>();
		if (!JIEFEJOMPII(BBENFPHBMDF.CLMHKIKNFKA, vector, out CBMAOHHJDED) || gBKHGKCNLLH == null || gBKHGKCNLLH.OOBLNHGAAIC(vector + Vector3.up * 0.05f, CBMAOHHJDED + Vector3.up * 0.05f, out var _))
		{
			Debug.LogWarning($"[DarKovSpawnRecovery] No reachable NavMesh at spawn: entity={FOKCCMBPPMC.EJNJEKKMDMC}, position={vector}");
			return false;
		}
		return true;
	}

	internal static bool FAKAKBPDKAG(Vector3 FEJNILNCPEL, Vector3 BHPNAHLMIHE, float GMLNMKJCLGK, uint HKLLLEGIMJE)
	{
		float num = ((float.IsNaN(GMLNMKJCLGK) || float.IsInfinity(GMLNMKJCLGK)) ? 0f : (Mathf.Max(0f, GMLNMKJCLGK) * ((float)HKLLLEGIMJE / 1000f)));
		float num2 = Vector3.Distance(FEJNILNCPEL, BHPNAHLMIHE);
		if (num2 > num)
		{
			return !Mathf.Approximately(num2, num);
		}
		return false;
	}

	internal static bool JIEFEJOMPII(BCPEHIMIDCE MKEOJELDMHD, Vector3 OPADFCOKLIM, out Vector3 CBMAOHHJDED)
	{
		CBMAOHHJDED = OPADFCOKLIM;
		if (MKEOJELDMHD == null || !MKEOJELDMHD.CJMIODAMPAK || !FFCOLMHBJHB.MJEPONAECEG(OPADFCOKLIM))
		{
			return false;
		}
		bool flag = MKEOJELDMHD.OFBICPGPCLK(OPADFCOKLIM, 5f, 1, out var HCAMKFEPJJI) && FFCOLMHBJHB.MJEPONAECEG(HCAMKFEPJJI) && (HCAMKFEPJJI - OPADFCOKLIM).sqrMagnitude <= 25f;
		if (flag && Mathf.Abs(HCAMKFEPJJI.y - OPADFCOKLIM.y) <= 0.2f)
		{
			CBMAOHHJDED = HCAMKFEPJJI;
			return true;
		}
		for (float num = 0f; num <= 30f; num += 0.2f)
		{
			Vector3 hIBJHKBGELE = OPADFCOKLIM - Vector3.up * num;
			if (MKEOJELDMHD.OFBICPGPCLK(hIBJHKBGELE, 0.2f, 1, out var HCAMKFEPJJI2) && FFCOLMHBJHB.MJEPONAECEG(HCAMKFEPJJI2))
			{
				Vector3 vector = HCAMKFEPJJI2 - OPADFCOKLIM;
				if (!(vector.y > 0.2f) && !(vector.y < -30f) && !(vector.x * vector.x + vector.z * vector.z > 0.040000003f))
				{
					CBMAOHHJDED = HCAMKFEPJJI2;
					return true;
				}
			}
		}
		if (flag)
		{
			CBMAOHHJDED = HCAMKFEPJJI;
		}
		return flag;
	}

	internal static bool BPALCEODBDC(NOIBENINIII FOKCCMBPPMC)
	{
		if (FOKCCMBPPMC != null && !FOKCCMBPPMC.PCEENLDJAOB && !FOKCCMBPPMC.CLGIGBJFFBF && !FOKCCMBPPMC.EFNIKCHMADF.KHPDGHODMFO && !FOKCCMBPPMC.COAJIAIFHLN.FJNNLOIDOAN && FOKCCMBPPMC.FLOFFJEJKGL != null)
		{
			return !FOKCCMBPPMC.FLOFFJEJKGL.EODIAGLOFNL;
		}
		return false;
	}

	internal static bool LNLOPIEIDHB(Vector3 OPADFCOKLIM, Vector3 OEKBDIEELED, float NMHEHMFDNPJ)
	{
		Vector3 vector = OEKBDIEELED - OPADFCOKLIM;
		float num = 5f + Mathf.Max(0f, NMHEHMFDNPJ);
		if (vector.x * vector.x + vector.z * vector.z <= num * num && vector.y <= num)
		{
			return vector.y >= -30f - NMHEHMFDNPJ;
		}
		return false;
	}
}
