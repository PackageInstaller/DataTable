using System.Collections.Generic;
using Unity.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Experimental.AI;

internal sealed class ADKKBAEMDBP
{
	private struct ILNIPJMKJLG
	{
		public Vector3 PHEDDMOBEBD;

		public Vector3 DKLDMOIJKBG;

		public Vector3 BFGJOGCONKD;

		public Vector3 NCDCPLGBEEK;

		public Vector2 CCLKPNCJNNO;

		public Vector2 OLEBHOMGBFD;

		public int JDEJPKJAMLE;

		public PolygonId PMKCNPEOFAO;
	}

	public readonly NavMeshData MDOEPDEILIN;

	public readonly int PGCAFIHFCDD;

	private readonly List<ILNIPJMKJLG> NOELGNFPMHO = new List<ILNIPJMKJLG>();

	private readonly Dictionary<(Vector3, float, int), NavMeshLocation> IALANOJCDHN = new Dictionary<(Vector3, float, int), NavMeshLocation>();

	private int MDNNENCLLLJ = -1;

	private uint BFCMKGDGHCD;

	private Matrix4x4 ILGMKJOMKKO;

	private PolygonId JNDCGHHGHNA(NavMeshQuery BCGBGNEEECD, Vector3 GIHANCHNOKE, Matrix4x4 HOCIPHHIENE, int OHMOPGFMDLD)
	{
		NavMeshLocation location = BCGBGNEEECD.MapLocation(GIHANCHNOKE, Vector3.one * 0.02f, PGCAFIHFCDD, OHMOPGFMDLD);
		if (!BCGBGNEEECD.IsValid(location) || !((location.position - GIHANCHNOKE).sqrMagnitude <= 4.0000004E-06f) || !(BCGBGNEEECD.PolygonLocalToWorldMatrix(location.polygon) == HOCIPHHIENE))
		{
			return default;
		}
		return location.polygon;
	}

	private static Vector3 IDAODNONACB(Vector3 PLBJLNMMDCI, Vector3 ACCGGGPIHAM, Vector3 FMDHHEJLPML)
	{
		Vector3 vector = FMDHHEJLPML - ACCGGGPIHAM;
		float sqrMagnitude = vector.sqrMagnitude;
		if (!(sqrMagnitude > 0f))
		{
			return ACCGGGPIHAM;
		}
		return ACCGGGPIHAM + vector * Mathf.Clamp01(Vector3.Dot(PLBJLNMMDCI - ACCGGGPIHAM, vector) / sqrMagnitude);
	}

	private static bool EOFHLMNKJCF(NavMeshQuery BCGBGNEEECD, PolygonId BLGEHPHBKPD, Vector3 AHDNMPCLDBC, Matrix4x4 HOCIPHHIENE, out NavMeshLocation CIFGCLAPDHI)
	{
		CIFGCLAPDHI = default;
		if (BLGEHPHBKPD.IsNull())
		{
			return false;
		}
		CIFGCLAPDHI = BCGBGNEEECD.CreateLocation(AHDNMPCLDBC, BLGEHPHBKPD);
		if (!BCGBGNEEECD.IsValid(CIFGCLAPDHI))
		{
			return false;
		}
		Vector3 vector = CIFGCLAPDHI.position - AHDNMPCLDBC;
		Vector3 vector2 = HOCIPHHIENE.GetColumn(1);
		return (vector - Vector3.Dot(vector, vector2) * vector2).sqrMagnitude <= 4.0000004E-06f;
	}

	public bool DIIELFEDCEA(Vector3 MKEMAJFGGCH, Bounds DFADCJIPDON, NavMeshQueryFilter MODJLNFBHEH)
	{
		NavMeshTriangulation navMeshTriangulation = NavMesh.CalculateTriangulation();
		DFADCJIPDON.Expand(2f);
		Matrix4x4 matrix4x = Matrix4x4.Translate(MKEMAJFGGCH);
		using (NavMeshQuery navMeshQuery = BGAKKCNHGCO())
		{
			for (int i = 0; i < navMeshTriangulation.indices.Length; i += 3)
			{
				Vector3 vector = navMeshTriangulation.vertices[navMeshTriangulation.indices[i]] - MKEMAJFGGCH;
				Vector3 vector2 = navMeshTriangulation.vertices[navMeshTriangulation.indices[i + 1]] - MKEMAJFGGCH;
				Vector3 vector3 = navMeshTriangulation.vertices[navMeshTriangulation.indices[i + 2]] - MKEMAJFGGCH;
				Vector3 vector4 = (vector + vector2 + vector3) / 3f;
				if (DFADCJIPDON.Contains(vector4))
				{
					int num = 1 << navMeshTriangulation.areas[i / 3];
					NavMeshLocation location = navMeshQuery.MapLocation(vector4 + MKEMAJFGGCH, new Vector3(0.02f, 1f, 0.02f), MODJLNFBHEH.agentTypeID, num);
					if (navMeshQuery.IsValid(location) && !(navMeshQuery.PolygonLocalToWorldMatrix(location.polygon) != matrix4x))
					{
						Vector3 vector5 = Vector3.Min(vector, Vector3.Min(vector2, vector3));
						Vector3 vector6 = Vector3.Max(vector, Vector3.Max(vector2, vector3));
						NOELGNFPMHO.Add(new ILNIPJMKJLG
						{
							PHEDDMOBEBD = vector,
							DKLDMOIJKBG = vector2,
							BFGJOGCONKD = vector3,
							JDEJPKJAMLE = num,
							NCDCPLGBEEK = location.position - MKEMAJFGGCH,
							CCLKPNCJNNO = new Vector2(vector5.x, vector5.z),
							OLEBHOMGBFD = new Vector2(vector6.x, vector6.z)
						});
					}
				}
			}
		}
		return NOELGNFPMHO.Count != 0;
	}

	public bool HEPMBOMENEN(NavMeshSurface AEBNHOBAMIG, Vector3 PLBJLNMMDCI, float KKLLNAOJDIL, NavMeshQueryFilter MODJLNFBHEH, uint DJFKEAEFNPD, NavMeshQuery BCGBGNEEECD, out Vector3 GHOPEGKKGML)
	{
		GHOPEGKKGML = PLBJLNMMDCI;
		Quaternion rotation = AEBNHOBAMIG.transform.rotation;
		Vector3 position = AEBNHOBAMIG.transform.position;
		Vector3 pLBJLNMMDCI = Quaternion.Inverse(rotation) * (PLBJLNMMDCI - position);
		float num = KKLLNAOJDIL * KKLLNAOJDIL;
		bool flag = false;
		Matrix4x4 matrix4x = Matrix4x4.TRS(position, rotation, Vector3.one);
		if (MDNNENCLLLJ != Time.frameCount || BFCMKGDGHCD != DJFKEAEFNPD || ILGMKJOMKKO != matrix4x)
		{
			IALANOJCDHN.Clear();
			MDNNENCLLLJ = Time.frameCount;
			BFCMKGDGHCD = DJFKEAEFNPD;
			ILGMKJOMKKO = matrix4x;
		}
		(Vector3, float, int) key = (PLBJLNMMDCI, KKLLNAOJDIL, MODJLNFBHEH.areaMask);
		NavMeshLocation value = default;
		bool flag2 = true;
		if (IALANOJCDHN.TryGetValue(key, out var value2))
		{
			if (value2.polygon.IsNull())
			{
				return false;
			}
			if (BCGBGNEEECD.IsValid(value2))
			{
				GHOPEGKKGML = value2.position;
				return true;
			}
			IALANOJCDHN.Remove(key);
		}
		for (int i = 0; i < NOELGNFPMHO.Count; i++)
		{
			ILNIPJMKJLG iLNIPJMKJLG = NOELGNFPMHO.get_Item(i);
			if ((MODJLNFBHEH.areaMask & iLNIPJMKJLG.JDEJPKJAMLE) == 0 || pLBJLNMMDCI.x + KKLLNAOJDIL < iLNIPJMKJLG.CCLKPNCJNNO.x || pLBJLNMMDCI.x - KKLLNAOJDIL > iLNIPJMKJLG.OLEBHOMGBFD.x || pLBJLNMMDCI.z + KKLLNAOJDIL < iLNIPJMKJLG.CCLKPNCJNNO.y || pLBJLNMMDCI.z - KKLLNAOJDIL > iLNIPJMKJLG.OLEBHOMGBFD.y)
			{
				continue;
			}
			Vector3 vector = GMJKJAALDFA(pLBJLNMMDCI, iLNIPJMKJLG);
			float num2 = vector.x - pLBJLNMMDCI.x;
			float num3 = vector.z - pLBJLNMMDCI.z;
			if (num2 * num2 + num3 * num3 > num)
			{
				continue;
			}
			Vector3 vector2 = position + rotation * vector;
			Vector3 gIHANCHNOKE = position + rotation * iLNIPJMKJLG.NCDCPLGBEEK;
			PolygonId polygonId = iLNIPJMKJLG.PMKCNPEOFAO;
			if (polygonId.IsNull() || !BCGBGNEEECD.IsValid(polygonId) || BCGBGNEEECD.PolygonLocalToWorldMatrix(polygonId) != matrix4x)
			{
				polygonId = (iLNIPJMKJLG.PMKCNPEOFAO = JNDCGHHGHNA(BCGBGNEEECD, gIHANCHNOKE, matrix4x, iLNIPJMKJLG.JDEJPKJAMLE));
				NOELGNFPMHO.set_Item(i, iLNIPJMKJLG);
			}
			if (!EOFHLMNKJCF(BCGBGNEEECD, polygonId, vector2, matrix4x, out var CIFGCLAPDHI) && !EOFHLMNKJCF(BCGBGNEEECD, JNDCGHHGHNA(BCGBGNEEECD, vector2, matrix4x, iLNIPJMKJLG.JDEJPKJAMLE), vector2, matrix4x, out CIFGCLAPDHI))
			{
				flag2 = false;
				continue;
			}
			float sqrMagnitude = (CIFGCLAPDHI.position - PLBJLNMMDCI).sqrMagnitude;
			if (!(sqrMagnitude > num))
			{
				value = CIFGCLAPDHI;
				GHOPEGKKGML = CIFGCLAPDHI.position;
				num = sqrMagnitude;
				flag = true;
				if (num == 0f)
				{
					break;
				}
			}
		}
		if (IALANOJCDHN.Count < 256 && (flag | flag2))
		{
			IALANOJCDHN.set_Item(key, value);
		}
		return flag;
	}

	public static NavMeshQuery BGAKKCNHGCO()
	{
		return new NavMeshQuery(NavMeshWorld.GetDefaultWorld(), Allocator.TempJob);
	}

	private static Vector3 GMJKJAALDFA(Vector3 PLBJLNMMDCI, ILNIPJMKJLG GIANBBJADPH)
	{
		Vector3 vector = GIANBBJADPH.DKLDMOIJKBG - GIANBBJADPH.PHEDDMOBEBD;
		Vector3 vector2 = GIANBBJADPH.BFGJOGCONKD - GIANBBJADPH.PHEDDMOBEBD;
		Vector3 vector3 = PLBJLNMMDCI - GIANBBJADPH.PHEDDMOBEBD;
		float num = vector.x * vector2.z - vector.z * vector2.x;
		if (Mathf.Abs(num) > 1E-07f)
		{
			float num2 = (vector3.x * vector2.z - vector3.z * vector2.x) / num;
			float num3 = (vector.x * vector3.z - vector.z * vector3.x) / num;
			if (num2 >= 0f && num3 >= 0f && num2 + num3 <= 1f)
			{
				return GIANBBJADPH.PHEDDMOBEBD + vector * num2 + vector2 * num3;
			}
		}
		Vector3 vector4 = IDAODNONACB(PLBJLNMMDCI, GIANBBJADPH.PHEDDMOBEBD, GIANBBJADPH.DKLDMOIJKBG);
		Vector3 vector5 = IDAODNONACB(PLBJLNMMDCI, GIANBBJADPH.DKLDMOIJKBG, GIANBBJADPH.BFGJOGCONKD);
		if ((vector5 - PLBJLNMMDCI).sqrMagnitude < (vector4 - PLBJLNMMDCI).sqrMagnitude)
		{
			vector4 = vector5;
		}
		Vector3 vector6 = IDAODNONACB(PLBJLNMMDCI, GIANBBJADPH.BFGJOGCONKD, GIANBBJADPH.PHEDDMOBEBD);
		if (!((vector6 - PLBJLNMMDCI).sqrMagnitude < (vector4 - PLBJLNMMDCI).sqrMagnitude))
		{
			return vector4;
		}
		return vector6;
	}

	public ADKKBAEMDBP(NavMeshData DMLAAAJAFLL, int KCLDINHJKDC)
	{
		MDOEPDEILIN = DMLAAAJAFLL;
		PGCAFIHFCDD = KCLDINHJKDC;
	}
}
