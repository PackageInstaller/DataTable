using System.Collections.Generic;
using UnityEngine;

public class IGJOJNHDBNA : JJLHGCCHEDD
{
	private enum PEOPIFDMKOI
	{
		Reachable,
		Blocked,
		Unreachable
	}

	private const int HCKPGECEOFK = 9;

	private const float EOCPCEAEKLF = 0.0001f;

	private HashSet<HMNCJHHNKFG> HNPJGALEOGJ;

	private HashSet<HMNCJHHNKFG> BMPEEOGNBIB;

	private List<Vector3> CEDADNAHBMG = new List<Vector3>(8);

	private bool IHIAHEICCLA(List<Vector3> LJOKKHADJFE)
	{
		Vector3 vector = LJOKKHADJFE.get_Item(LJOKKHADJFE.Count - 1) - LJOKKHADJFE.get_Item(0);
		for (int i = 1; i < LJOKKHADJFE.Count - 1; i++)
		{
			Vector3 vector2 = LJOKKHADJFE.get_Item(i) - LJOKKHADJFE.get_Item(0);
			if (vector.z != 0f || vector2.z != 0f)
			{
				if (vector.z == 0f || vector2.z == 0f)
				{
					return false;
				}
				if (!Mathf.Approximately(Mathf.Sign(vector.x), Mathf.Sign(vector2.x)) || !Mathf.Approximately(Mathf.Sign(vector.z), Mathf.Sign(vector2.z)))
				{
					return false;
				}
				if (!Mathf.Approximately(vector.x / vector.z, vector2.x / vector2.z))
				{
					return false;
				}
			}
		}
		return true;
	}

	public override void NHLCAJHFPLF()
	{
		if (!ANONFFFAHIH.EJCBMNDMHIE)
		{
			foreach (HMNCJHHNKFG item in HNPJGALEOGJ)
			{
				item.ODHNMKLDBDF();
			}
		}
		if (BMPEEOGNBIB.Count <= 0)
		{
			return;
		}
		foreach (HMNCJHHNKFG item2 in BMPEEOGNBIB)
		{
			HNPJGALEOGJ.Remove(item2);
		}
		BMPEEOGNBIB.Clear();
	}

	public bool HOHIBKHAAMO(Vector3 KBMIOPOODDH, Vector3 AIKBEILBMJH, out Vector3 CBIJFIPLIBN)
	{
		switch (AMMHOPNKIPG(KBMIOPOODDH, AIKBEILBMJH, out CBIJFIPLIBN))
		{
		case PEOPIFDMKOI.Reachable:
			return true;
		case PEOPIFDMKOI.Blocked:
			CBIJFIPLIBN = LAPNMCKOFOK.OFIJEOGLOIF(CBIJFIPLIBN, KBMIOPOODDH, AIKBEILBMJH);
			return false;
		default:
		{
			if (!HEPMBOMENEN(KBMIOPOODDH, out var CBIJFIPLIBN2, DMDOBJDLMON: true))
			{
				CBIJFIPLIBN = KBMIOPOODDH;
				return false;
			}
			if (HEPMBOMENEN(AIKBEILBMJH, out var CBIJFIPLIBN3))
			{
				if (AMMHOPNKIPG(CBIJFIPLIBN2, CBIJFIPLIBN3, out CBIJFIPLIBN) == PEOPIFDMKOI.Reachable)
				{
					CBIJFIPLIBN = LAPNMCKOFOK.OFIJEOGLOIF(CBIJFIPLIBN, KBMIOPOODDH, AIKBEILBMJH);
					return true;
				}
				if (CBIJFIPLIBN != Vector3.zero)
				{
					CBIJFIPLIBN = LAPNMCKOFOK.OFIJEOGLOIF(CBIJFIPLIBN, KBMIOPOODDH, AIKBEILBMJH);
					return false;
				}
			}
			else if (CBIJFIPLIBN3 != Vector3.zero)
			{
				CBIJFIPLIBN = LAPNMCKOFOK.OFIJEOGLOIF(CBIJFIPLIBN3, KBMIOPOODDH, AIKBEILBMJH);
				return false;
			}
			CBIJFIPLIBN = KBMIOPOODDH;
			return false;
		}
		}
	}

	private PEOPIFDMKOI AMMHOPNKIPG(Vector3 KBMIOPOODDH, Vector3 AIKBEILBMJH, out Vector3 CBIJFIPLIBN, bool PMGAHHKCFDH = false)
	{
		if (EMKDCEAOPID.AMMHOPNKIPG(KBMIOPOODDH, AIKBEILBMJH, 9, ref CEDADNAHBMG))
		{
			if (CEDADNAHBMG.Count == 2)
			{
				if (AJPNHKPHBDP(AIKBEILBMJH, CEDADNAHBMG.get_Item(1)) > 0.0001f)
				{
					CBIJFIPLIBN = LAPNMCKOFOK.OFIJEOGLOIF(CEDADNAHBMG.get_Item(1), KBMIOPOODDH, AIKBEILBMJH);
				}
				else
				{
					CBIJFIPLIBN = AIKBEILBMJH;
				}
				return PEOPIFDMKOI.Reachable;
			}
			if (CEDADNAHBMG.Count > 2)
			{
				if (IHIAHEICCLA(CEDADNAHBMG))
				{
					CBIJFIPLIBN = CEDADNAHBMG.get_Item(CEDADNAHBMG.Count - 1);
					return PEOPIFDMKOI.Reachable;
				}
				CBIJFIPLIBN = PHKDCNNMFDI(KBMIOPOODDH, AIKBEILBMJH);
				return PEOPIFDMKOI.Blocked;
			}
		}
		CBIJFIPLIBN = Vector3.zero;
		return PEOPIFDMKOI.Unreachable;
	}

	private float AJPNHKPHBDP(Vector3 EMHPBBIJHKE, Vector3 JLJNMDODHLN)
	{
		return (JLJNMDODHLN.x - EMHPBBIJHKE.x) * (JLJNMDODHLN.x - EMHPBBIJHKE.x) + (JLJNMDODHLN.z - EMHPBBIJHKE.z) * (JLJNMDODHLN.z - EMHPBBIJHKE.z);
	}

	public override void LPGHBBNLIFA()
	{
		HNPJGALEOGJ = new HashSet<HMNCJHHNKFG>();
		BMPEEOGNBIB = new HashSet<HMNCJHHNKFG>();
	}

	public void KDKIIMDDIBM(HMNCJHHNKFG AAKDAINNPBB)
	{
		HNPJGALEOGJ.Add(AAKDAINNPBB);
	}

	public override void PAKCEIGMFDA()
	{
	}

	public void BBLFBNKGGFJ(HMNCJHHNKFG AAKDAINNPBB)
	{
		BMPEEOGNBIB.Add(AAKDAINNPBB);
	}

	public override void ANFGKNDPANM(float PHLIBECGKMO)
	{
		foreach (HMNCJHHNKFG item in HNPJGALEOGJ)
		{
			item.KPODEDMCDEI(PHLIBECGKMO);
		}
	}

	private bool HEPMBOMENEN(Vector3 OPADFCOKLIM, out Vector3 CBIJFIPLIBN, bool DMDOBJDLMON = false)
	{
		if (EMKDCEAOPID.FMGGODHBDBA(OPADFCOKLIM, out var DPPELIBFEDH, 5f, 9, CJKIGPHMAKG: false))
		{
			float num = AJPNHKPHBDP(OPADFCOKLIM, DPPELIBFEDH);
			CBIJFIPLIBN = DPPELIBFEDH;
			if (DMDOBJDLMON)
			{
				return num < 0.0001f;
			}
			return true;
		}
		CBIJFIPLIBN = Vector3.zero;
		return false;
	}

	private Vector3 PHKDCNNMFDI(Vector3 KBMIOPOODDH, Vector3 FMNEIAPBPMC)
	{
		Vector3 vector = FMNEIAPBPMC - KBMIOPOODDH;
		if (vector.sqrMagnitude < 0.0001f)
		{
			return FMNEIAPBPMC;
		}
		Vector3 vector2 = vector / 2f + KBMIOPOODDH;
		if (EMKDCEAOPID.AMMHOPNKIPG(KBMIOPOODDH, vector2, 9, ref CEDADNAHBMG))
		{
			if (CEDADNAHBMG.Count > 2 && !IHIAHEICCLA(CEDADNAHBMG))
			{
				return PHKDCNNMFDI(KBMIOPOODDH, vector2);
			}
			if (EMKDCEAOPID.AMMHOPNKIPG(vector2, FMNEIAPBPMC, 9, ref CEDADNAHBMG))
			{
				if (CEDADNAHBMG.Count > 2)
				{
					return PHKDCNNMFDI(vector2, FMNEIAPBPMC);
				}
				if (CEDADNAHBMG.Count == 2)
				{
					Vector3 vector3 = CEDADNAHBMG.get_Item(1);
					if (AJPNHKPHBDP(FMNEIAPBPMC, vector3) > 0.0001f)
					{
						return LAPNMCKOFOK.OFIJEOGLOIF(vector3, KBMIOPOODDH, FMNEIAPBPMC);
					}
				}
				return FMNEIAPBPMC;
			}
			if (EMKDCEAOPID.OFCDBIPLNDJ(FMNEIAPBPMC, out var KDOGBLGEPFJ, 9))
			{
				Vector3 vector4 = LAPNMCKOFOK.OFIJEOGLOIF(KDOGBLGEPFJ, KBMIOPOODDH, FMNEIAPBPMC);
				if ((vector4 - KBMIOPOODDH).sqrMagnitude < (FMNEIAPBPMC - KBMIOPOODDH).sqrMagnitude)
				{
					return vector4;
				}
			}
			return PHKDCNNMFDI(vector2, FMNEIAPBPMC);
		}
		if (EMKDCEAOPID.OFCDBIPLNDJ(vector2, out var KDOGBLGEPFJ2, 9))
		{
			Vector3 vector5 = LAPNMCKOFOK.OFIJEOGLOIF(KDOGBLGEPFJ2, KBMIOPOODDH, FMNEIAPBPMC);
			if ((vector5 - KBMIOPOODDH).sqrMagnitude < (vector2 - KBMIOPOODDH).sqrMagnitude)
			{
				return vector5;
			}
		}
		return PHKDCNNMFDI(KBMIOPOODDH, vector2);
	}

	public override void GCOIBHGFMOC()
	{
		HNPJGALEOGJ.Clear();
		HNPJGALEOGJ = null;
	}
}
