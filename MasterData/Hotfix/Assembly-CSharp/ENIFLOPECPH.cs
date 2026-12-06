using UnityEngine;
using UnityEngine.AI;

public static class ENIFLOPECPH
{
	public const float IDCFIODLFBE = 0.02f;

	private const float ECFMNHLPNGH = 1f;

	public static bool MMBIAHKCMDN(Vector3 HIBJHKBGELE, float CAAKFMMJECM, out Vector3 DPPELIBFEDH, float FLFFOBIOCPG, int MOOIAKONNFG)
	{
		bool flag = EMKDCEAOPID.FMGGODHBDBA(HIBJHKBGELE, out DPPELIBFEDH, FLFFOBIOCPG, MOOIAKONNFG);
		if (!flag || CAAKFMMJECM <= 0.02f)
		{
			return flag;
		}
		DPPELIBFEDH = JNFALONBJGH(DPPELIBFEDH, CAAKFMMJECM, MOOIAKONNFG);
		return true;
	}

	private static Vector3 JNFALONBJGH(Vector3 KEHDHCINLKM, float CAAKFMMJECM, int MOOIAKONNFG)
	{
		if (!EMKDCEAOPID.OFCDBIPLNDJ(KEHDHCINLKM, out var KDOGBLGEPFJ, MOOIAKONNFG))
		{
			return KEHDHCINLKM;
		}
		float num = GPCIJDFOOCF(KEHDHCINLKM, KDOGBLGEPFJ);
		float num2 = CAAKFMMJECM - num;
		if (num2 <= 0.02f)
		{
			return KEHDHCINLKM;
		}
		Vector3 vector = BBOIPMGDLCG(KDOGBLGEPFJ, KEHDHCINLKM);
		if (vector == Vector3.zero)
		{
			return KEHDHCINLKM;
		}
		Vector3 hIBJHKBGELE = KEHDHCINLKM + vector * num2;
		if (!BBENFPHBMDF.CLMHKIKNFKA.OFBICPGPCLK(hIBJHKBGELE, 1f, MOOIAKONNFG, out var HCAMKFEPJJI))
		{
			return KEHDHCINLKM;
		}
		if (!EMKDCEAOPID.OFCDBIPLNDJ(HCAMKFEPJJI, out var KDOGBLGEPFJ2, MOOIAKONNFG) || GPCIJDFOOCF(HCAMKFEPJJI, KDOGBLGEPFJ2) <= num)
		{
			return KEHDHCINLKM;
		}
		return HCAMKFEPJJI;
	}

	private static float GPCIJDFOOCF(Vector3 NEBKGLLPBPC, Vector3 DKHAJKOJBHF)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid field token*/;
	}

	public static float DCPIBPBPIPM(float FLLNGBBIFDJ, int KCLDINHJKDC)
	{
		NavMeshBuildSettings settingsByID = NavMesh.GetSettingsByID(KCLDINHJKDC);
		if (settingsByID.agentTypeID != KCLDINHJKDC || settingsByID.agentRadius <= 0f)
		{
			return 0f;
		}
		return Mathf.Max(0f, FLLNGBBIFDJ - settingsByID.agentRadius);
	}

	private static Vector3 BBOIPMGDLCG(Vector3 BBCOEKBMBNF, Vector3 CPEILABFKMF)
	{
		Vector3 vector = new Vector3(CPEILABFKMF.x - BBCOEKBMBNF.x, 0f, CPEILABFKMF.z - BBCOEKBMBNF.z);
		if (vector.sqrMagnitude < 1E-08f)
		{
			return Vector3.zero;
		}
		return vector.normalized;
	}
}
