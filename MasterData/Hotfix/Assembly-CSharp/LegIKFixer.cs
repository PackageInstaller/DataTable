using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using RootMotion.FinalIK;
using UnityEngine;

public class LegIKFixer : MonoBehaviour
{
	[Serializable]
	public class LegTwistConfig
	{
		[Header("Main bones")]
		public Transform hip;

		public Transform knee;

		[Header("Twist bones")]
		public Transform hipTwist;

		public Transform kneeTwist;

		[Range(0f, 1f)]
		[Header("Weights")]
		public float hipTwistWeight = 1f;

		[Range(0f, 1f)]
		public float kneeTwistWeight = 1f;

		[HideInInspector]
		public Quaternion hipBindLocal;

		[HideInInspector]
		public Quaternion kneeBindLocal;

		[HideInInspector]
		public Quaternion hipTwistBindLocal;

		[HideInInspector]
		public Quaternion kneeTwistBindLocal;

		public void JJCAGNJNFKC()
		{
			if ((bool)hip)
			{
				hipBindLocal = hip.localRotation;
			}
			if ((bool)knee)
			{
				kneeBindLocal = knee.localRotation;
			}
			if ((bool)hipTwist)
			{
				hipTwistBindLocal = hipTwist.localRotation;
			}
			if ((bool)kneeTwist)
			{
				kneeTwistBindLocal = kneeTwist.localRotation;
			}
		}
	}

	[CompilerGenerated]
	private sealed class CAICGGGECEJ
	{
		public int idx;

		public LegIKFixer _003C_003E4__this;

		internal void DDPMPHFIOLH()
		{
			_003C_003E4__this.PFIJKGMMCHB(idx);
		}

		public CAICGGGECEJ()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	public Transform legIKHost;

	public LegIK[] legs;

	public LegTwistConfig[] configs;

	public Vector3 twistAxisLocal = Vector3.right;

	public string hipTwistNamePattern = "HipPart1_{0}";

	public string kneeTwistNamePattern = "KneePart1_{0}";

	public bool autoRebindOnStart;

	private IKSolver.BAOKIKPBPCC[] KKOPGLBKIJJ;

	private static string AKFLJFBKCCK(Transform GIANBBJADPH)
	{
		if (!GIANBBJADPH)
		{
			return null;
		}
		string text = GIANBBJADPH.name;
		if (text.EndsWith("_L"))
		{
			return "_L";
		}
		if (text.EndsWith("_R"))
		{
			return "_R";
		}
		return null;
	}

	private void Awake()
	{
		if (autoRebindOnStart && configs != null)
		{
			LegTwistConfig[] array = configs;
			for (int i = 0; i < array.Length; i++)
			{
				array[i]?.JJCAGNJNFKC();
			}
		}
	}

	private void OnDisable()
	{
		FNDEKPHHDAO();
	}

	private static bool HMMHKFAOMDJ(LegIK PLCPKFDFEGJ, out Transform KCABFPHKEOK, out Transform IPAMJBOHOOD, out Transform NDNFCMCJOEN, out Transform OEIGHCCCIAM)
	{
		KCABFPHKEOK = (IPAMJBOHOOD = (NDNFCMCJOEN = (OEIGHCCCIAM = null)));
		if (PLCPKFDFEGJ == null || PLCPKFDFEGJ.solver == null)
		{
			return false;
		}
		IKSolverLeg solver = PLCPKFDFEGJ.solver;
		if (solver != null)
		{
			KCABFPHKEOK = solver.thigh.transform;
			IPAMJBOHOOD = solver.calf.transform;
			NDNFCMCJOEN = solver.foot.transform;
			OEIGHCCCIAM = solver.toe.transform;
			if ((bool)KCABFPHKEOK)
			{
				return IPAMJBOHOOD;
			}
			return false;
		}
		return false;
	}

	private Transform OMONEELDAAD(Transform ILJMKGFLODI, Transform DAKLEAABHML, string MGHGGIFAPAB)
	{
		if (!ILJMKGFLODI || !DAKLEAABHML)
		{
			return null;
		}
		Transform transform = DKKOKDLBOHF(ILJMKGFLODI, MGHGGIFAPAB);
		if ((bool)transform)
		{
			return transform;
		}
		Debug.LogError($"[LegIKFixer] Can not find twist bone! searchRoot:{ILJMKGFLODI} main:{DAKLEAABHML} exactName:{MGHGGIFAPAB}");
		return null;
	}

	private static Quaternion KCBMKIAKJBE(Quaternion MDAOPCOGKBB, Vector3 BAOLGMOLIHL)
	{
		MDAOPCOGKBB.Normalize();
		Vector3 normalized = BAOLGMOLIHL.normalized;
		if (normalized.sqrMagnitude < 1E-12f)
		{
			return Quaternion.identity;
		}
		Vector3 vector = Vector3.Project(new Vector3(MDAOPCOGKBB.x, MDAOPCOGKBB.y, MDAOPCOGKBB.z), normalized);
		Quaternion result = new Quaternion(vector.x, vector.y, vector.z, MDAOPCOGKBB.w);
		if (result.w < 0f)
		{
			result.x = 0f - result.x;
			result.y = 0f - result.y;
			result.z = 0f - result.z;
			result.w = 0f - result.w;
		}
		result.Normalize();
		return result;
	}

	private void GNBOANKGAFL(int LMOJOLOLOCJ)
	{
		if (configs == null || configs.Length <= LMOJOLOLOCJ)
		{
			return;
		}
		LegTwistConfig legTwistConfig = configs[LMOJOLOLOCJ];
		if (legTwistConfig != null)
		{
			if ((bool)legTwistConfig.hip && (bool)legTwistConfig.hipTwist && legTwistConfig.hipTwistWeight > 0f)
			{
				Quaternion quaternion = KCBMKIAKJBE(legTwistConfig.hip.localRotation * Quaternion.Inverse(legTwistConfig.hipBindLocal), twistAxisLocal);
				legTwistConfig.hipTwist.localRotation = quaternion * legTwistConfig.hipTwistBindLocal;
			}
			if ((bool)legTwistConfig.knee && (bool)legTwistConfig.kneeTwist && legTwistConfig.kneeTwistWeight > 0f)
			{
				Quaternion quaternion2 = KCBMKIAKJBE(legTwistConfig.knee.localRotation * Quaternion.Inverse(legTwistConfig.kneeBindLocal), twistAxisLocal);
				legTwistConfig.kneeTwist.localRotation = quaternion2 * legTwistConfig.kneeTwistBindLocal;
			}
		}
	}

	private static Transform DKKOKDLBOHF(Transform IIHMKDNGOAA, string IEELGIJIDAL)
	{
		if (!IIHMKDNGOAA)
		{
			return null;
		}
		if (IIHMKDNGOAA.name == IEELGIJIDAL)
		{
			return IIHMKDNGOAA;
		}
		for (int i = 0; i < IIHMKDNGOAA.childCount; i++)
		{
			Transform transform = DKKOKDLBOHF(IIHMKDNGOAA.GetChild(i), IEELGIJIDAL);
			if ((bool)transform)
			{
				return transform;
			}
		}
		return null;
	}

	public void ICACBGMGJPM()
	{
		Transform transform = (legIKHost ? legIKHost : base.transform);
		LegIK[] components = transform.GetComponents<LegIK>();
		Dictionary<string, LegIK> dictionary = new Dictionary<string, LegIK>(2);
		LegIK[] array = components;
		foreach (LegIK legIK in array)
		{
			if (legIK == null || legIK.solver == null)
			{
				continue;
			}
			if (!HMMHKFAOMDJ(legIK, out var KCABFPHKEOK, out var IPAMJBOHOOD, out var NDNFCMCJOEN, out var OEIGHCCCIAM))
			{
				Debug.LogError("[LegIKFixer] Failed to read bones from LegIK " + legIK.name, this);
				continue;
			}
			string text = AKFLJFBKCCK(KCABFPHKEOK) ?? AKFLJFBKCCK(IPAMJBOHOOD) ?? AKFLJFBKCCK(NDNFCMCJOEN) ?? AKFLJFBKCCK(OEIGHCCCIAM);
			if (text == null)
			{
				Debug.LogError("[LegIKFixer] Cannot detect side for LegIK " + legIK.name + " (no _L/_R suffix on bones). Skipped.", this);
			}
			else if (dictionary.ContainsKey(text))
			{
				Debug.LogError("[LegIKFixer] Duplicate LegIK for side " + text + ". Keeping the first, ignoring " + legIK.name + ".", this);
			}
			else
			{
				dictionary.Add(text, legIK);
			}
		}
		List<LegIK> list = new List<LegIK>(2);
		if (dictionary.TryGetValue("_L", out var value))
		{
			list.Add(value);
		}
		if (dictionary.TryGetValue("_R", out var value2))
		{
			list.Add(value2);
		}
		legs = list.ToArray();
		Debug.Log($"[LegIKFixer] LegIKs on host '{transform.name}': {legs.Length}", this);
		List<LegTwistConfig> list2 = new List<LegTwistConfig>(legs.Length);
		Transform iLJMKGFLODI = base.transform;
		array = legs;
		foreach (LegIK legIK2 in array)
		{
			HMMHKFAOMDJ(legIK2, out var KCABFPHKEOK2, out var IPAMJBOHOOD2, out var _, out var _);
			string text2 = AKFLJFBKCCK(KCABFPHKEOK2) ?? AKFLJFBKCCK(IPAMJBOHOOD2) ?? "_L";
			LegTwistConfig legTwistConfig = new LegTwistConfig();
			legTwistConfig.hip = KCABFPHKEOK2;
			legTwistConfig.knee = IPAMJBOHOOD2;
			legTwistConfig.hipTwist = OMONEELDAAD(iLJMKGFLODI, KCABFPHKEOK2, string.Format(hipTwistNamePattern, text2.TrimStart('_')));
			legTwistConfig.kneeTwist = OMONEELDAAD(iLJMKGFLODI, IPAMJBOHOOD2, string.Format(kneeTwistNamePattern, text2.TrimStart('_')));
			legTwistConfig.hipTwistWeight = 1f;
			legTwistConfig.kneeTwistWeight = 1f;
			LegTwistConfig legTwistConfig2 = legTwistConfig;
			legTwistConfig2.JJCAGNJNFKC();
			list2.Add(legTwistConfig2);
			Debug.Log("[LegIKFixer] " + legIK2.name + ": hip=" + KCABFPHKEOK2?.name + ", knee=" + IPAMJBOHOOD2?.name + ", hipTwist=" + legTwistConfig2.hipTwist?.name + ", kneeTwist=" + legTwistConfig2.kneeTwist?.name, this);
		}
		configs = list2.ToArray();
		FNDEKPHHDAO();
		AGBOFAFEJGP();
	}

	private void OnEnable()
	{
		AGBOFAFEJGP();
	}

	private void AGBOFAFEJGP()
	{
		if (legs == null)
		{
			return;
		}
		KKOPGLBKIJJ = new IKSolver.BAOKIKPBPCC[legs.Length];
		for (int i = 0; i < legs.Length; i++)
		{
			CAICGGGECEJ CS_0024_003C_003E8__locals4 = new CAICGGGECEJ();
			CS_0024_003C_003E8__locals4._003C_003E4__this = this;
			LegIK legIK = legs[i];
			if (!(legIK == null) && legIK.solver != null)
			{
				CS_0024_003C_003E8__locals4.idx = i;
				KKOPGLBKIJJ[i] = () =>
				{
					CS_0024_003C_003E8__locals4._003C_003E4__this.PFIJKGMMCHB(CS_0024_003C_003E8__locals4.idx);
				};
				IKSolverLeg solver = legIK.solver;
				solver.OnPostUpdate = (IKSolver.BAOKIKPBPCC)Delegate.Combine(solver.OnPostUpdate, KKOPGLBKIJJ[i]);
			}
		}
	}

	private void FNDEKPHHDAO()
	{
		if (KKOPGLBKIJJ == null)
		{
			return;
		}
		for (int i = 0; i < legs.Length; i++)
		{
			LegIK legIK = legs[i];
			if (legIK != null && legIK.solver != null && KKOPGLBKIJJ[i] != null)
			{
				IKSolverLeg solver = legIK.solver;
				solver.OnPostUpdate = (IKSolver.BAOKIKPBPCC)Delegate.Remove(solver.OnPostUpdate, KKOPGLBKIJJ[i]);
			}
		}
		KKOPGLBKIJJ = null;
	}

	private void PFIJKGMMCHB(int OGDJMLEPNMA)
	{
		GNBOANKGAFL(OGDJMLEPNMA);
	}
}
