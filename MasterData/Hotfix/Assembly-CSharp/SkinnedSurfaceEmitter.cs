using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

public class SkinnedSurfaceEmitter : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class NMNJFMKLKPN : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float life;

		public GameObject go;

		public SkinnedSurfaceEmitter _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and Obj
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				object obj = ((object[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0002: ldarg 2 (out-of-bounds)*/];
				if (Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_0006: Stack underflow*/) > Unsafe.As<object, UIntPtr>(ref obj))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Unknown and Obj
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				object obj = ((object[])/*Error near IL_0004: Stack underflow*/)[/*Error near IL_0002: ldarg 2 (out-of-bounds)*/];
				if (Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_0006: Stack underflow*/) > Unsafe.As<object, UIntPtr>(ref obj))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public NMNJFMKLKPN(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			SkinnedSurfaceEmitter skinnedSurfaceEmitter = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = new WaitForSeconds(life);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				if ((bool)go)
				{
					skinnedSurfaceEmitter.NAIMOFHHOKO.Remove(go);
					go.SetActive(value: false);
					skinnedSurfaceEmitter.BIDAOKJLHHC.Enqueue(go);
				}
				return false;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	[Header("目标网格列表")]
	public List<SkinnedMeshRenderer> targets = new List<SkinnedMeshRenderer>();

	[Header("特效预制体")]
	public GameObject prefab;

	[Header("发射规则")]
	public int maxParticles = 50;

	public int emitPerFrame = 5;

	public float emitInterval = 0.1f;

	public float bakeIntervalTime = 0.5f;

	public float recycleTime = 1f;

	public bool useTriangleWeight = true;

	private readonly List<Mesh> OINNKIPPOFB = new List<Mesh>();

	private readonly List<Vector3[]> ECLIILIKKJC = new List<Vector3[]>();

	private readonly List<int[]> NGNFGFCINEC = new List<int[]>();

	private readonly List<float[]> AJPPEBNFBPC = new List<float[]>();

	private readonly List<float> HOPOOFCACGD = new List<float>();

	private readonly List<Vector3[]> GKMNADEGBPP = new List<Vector3[]>();

	private readonly Queue<GameObject> BIDAOKJLHHC = new Queue<GameObject>();

	private readonly List<GameObject> NAIMOFHHOKO = new List<GameObject>();

	private float MMOLPCAJKDL;

	private int JOHLJJNAOJM;

	private Transform IDMCHCMPCJL;

	private void OnDisable()
	{
		foreach (GameObject item in NAIMOFHHOKO)
		{
			if ((bool)item)
			{
				item.SetActive(value: false);
				BIDAOKJLHHC.Enqueue(item);
			}
		}
		NAIMOFHHOKO.Clear();
		foreach (GameObject item2 in BIDAOKJLHHC)
		{
			if ((bool)item2)
			{
				UnityEngine.Object.Destroy(item2);
			}
		}
		if ((bool)IDMCHCMPCJL)
		{
			UnityEngine.Object.Destroy(IDMCHCMPCJL.gameObject);
		}
		BIDAOKJLHHC.Clear();
		KIDLJLDLJND();
	}

	private void LONKFEMECBF(int OGDJMLEPNMA)
	{
		SkinnedMeshRenderer skinnedMeshRenderer = targets.get_Item(OGDJMLEPNMA);
		Mesh mesh = OINNKIPPOFB.get_Item(OGDJMLEPNMA);
		if (skinnedMeshRenderer == null)
		{
			return;
		}
		skinnedMeshRenderer.BakeMesh(mesh);
		Vector3[] vertices = mesh.vertices;
		int[] triangles = mesh.triangles;
		ECLIILIKKJC.set_Item(OGDJMLEPNMA, vertices);
		NGNFGFCINEC.set_Item(OGDJMLEPNMA, triangles);
		HOPOOFCACGD.set_Item(OGDJMLEPNMA, Time.time);
		Transform transform = skinnedMeshRenderer.transform;
		int num = triangles.Length / 3;
		if (!useTriangleWeight)
		{
			return;
		}
		if (AJPPEBNFBPC.get_Item(OGDJMLEPNMA) == null || AJPPEBNFBPC.get_Item(OGDJMLEPNMA).Length != num)
		{
			AJPPEBNFBPC.set_Item(OGDJMLEPNMA, new float[num]);
		}
		if (GKMNADEGBPP.get_Item(OGDJMLEPNMA) == null || GKMNADEGBPP.get_Item(OGDJMLEPNMA).Length != num)
		{
			GKMNADEGBPP.set_Item(OGDJMLEPNMA, new Vector3[num]);
		}
		float num2 = 0f;
		for (int i = 0; i < num; i++)
		{
			int num3 = triangles[i * 3];
			int num4 = triangles[i * 3 + 1];
			int num5 = triangles[i * 3 + 2];
			Vector3 vector = vertices[num3];
			Vector3 vector2 = vertices[num4];
			Vector3 vector3 = vertices[num5];
			Vector3 normalized = Vector3.Cross(vector2 - vector, vector3 - vector).normalized;
			Vector3 normalized2 = transform.localToWorldMatrix.MultiplyVector(normalized).normalized;
			if (normalized2.y > 0.5f)
			{
				float num6 = Vector3.Cross(vector2 - vector, vector3 - vector).magnitude * 0.5f;
				AJPPEBNFBPC.get_Item(OGDJMLEPNMA)[i] = num6;
				GKMNADEGBPP.get_Item(OGDJMLEPNMA)[i] = normalized2;
				num2 += num6;
			}
			else
			{
				AJPPEBNFBPC.get_Item(OGDJMLEPNMA)[i] = 0f;
				GKMNADEGBPP.get_Item(OGDJMLEPNMA)[i] = Vector3.zero;
			}
		}
		if (num2 > 0f)
		{
			for (int j = 0; j < num; j++)
			{
				AJPPEBNFBPC.get_Item(OGDJMLEPNMA)[j] /= num2;
			}
		}
	}

	private int EPDNCKGFOCC(int OGDJMLEPNMA)
	{
		float num = UnityEngine.Random.Range(0f, 1f);
		float num2 = 0f;
		float[] array = AJPPEBNFBPC.get_Item(OGDJMLEPNMA);
		for (int i = 0; i < array.Length; i++)
		{
			num2 += array[i];
			if (num <= num2)
			{
				return i;
			}
		}
		return 0;
	}

	private void OnEnable()
	{
		targets.Clear();
		RoleMeshRes component = GetComponent<RoleMeshRes>();
		if (component != null)
		{
			foreach (SkinnedMeshRenderer value in component.TransformPath2SkinMeshRenderer.Values)
			{
				if (value != null && value.enabled && value.gameObject.activeSelf)
				{
					targets.Add(value);
				}
			}
		}
		else
		{
			targets = GetComponentsInChildren<SkinnedMeshRenderer>().ToList();
		}
		if (IDMCHCMPCJL == null)
		{
			GameObject gameObject = new GameObject("EffectRoot");
			IDMCHCMPCJL = gameObject.transform;
		}
		IDMCHCMPCJL.SetParent(transform, worldPositionStays: false);
		IDMCHCMPCJL.localPosition = Vector3.zero;
		KIDLJLDLJND();
		for (int i = 0; i < targets.Count; i++)
		{
			OINNKIPPOFB.Add(new Mesh());
			ECLIILIKKJC.Add(null);
			NGNFGFCINEC.Add(null);
			AJPPEBNFBPC.Add(null);
			GKMNADEGBPP.Add(null);
			HOPOOFCACGD.Add(0f);
		}
		MMOLPCAJKDL = Time.time;
	}

	private void KIDLJLDLJND()
	{
		foreach (Mesh item in OINNKIPPOFB)
		{
			if ((bool)item)
			{
				UnityEngine.Object.Destroy(item);
			}
		}
		OINNKIPPOFB.Clear();
		ECLIILIKKJC.Clear();
		NGNFGFCINEC.Clear();
		AJPPEBNFBPC.Clear();
		GKMNADEGBPP.Clear();
		HOPOOFCACGD.Clear();
	}

	[IteratorStateMachine(typeof(NMNJFMKLKPN))]
	private IEnumerator HMIAOFJIMBH(GameObject PJIBLJBPEAO, float DJOAFNOHCAF)
	{
		//yield-return decompiler failed: Could not find currentField
		return new NMNJFMKLKPN(0)
		{
			_003C_003E4__this = this,
			go = PJIBLJBPEAO,
			life = DJOAFNOHCAF
		};
	}

	private void MMGPAMLPANF(Vector3 MJKKFAGFKPA, Vector3 AJNCEMBEEIH)
	{
		GameObject gameObject = CGEHPDGDEFP();
		if (!(gameObject == null))
		{
			gameObject.transform.position = MJKKFAGFKPA;
			gameObject.transform.rotation = Quaternion.LookRotation(AJNCEMBEEIH);
			gameObject.transform.SetParent(IDMCHCMPCJL, worldPositionStays: true);
			NAIMOFHHOKO.Add(gameObject);
			StartCoroutine(HMIAOFJIMBH(gameObject, recycleTime));
		}
	}

	private void OnDestroy()
	{
		foreach (GameObject item in BIDAOKJLHHC)
		{
			if ((bool)item)
			{
				UnityEngine.Object.Destroy(item);
			}
		}
		foreach (GameObject item2 in NAIMOFHHOKO)
		{
			if ((bool)item2)
			{
				UnityEngine.Object.Destroy(item2);
			}
		}
		BIDAOKJLHHC.Clear();
		NAIMOFHHOKO.Clear();
		KIDLJLDLJND();
		if ((bool)IDMCHCMPCJL)
		{
			UnityEngine.Object.Destroy(IDMCHCMPCJL.gameObject);
		}
	}

	private void Update()
	{
		if (!(Time.time - MMOLPCAJKDL < emitInterval) && NAIMOFHHOKO.Count < maxParticles)
		{
			int num = Mathf.Min(emitPerFrame, maxParticles - NAIMOFHHOKO.Count);
			for (int i = 0; i < num; i++)
			{
				OBHALKGPEAO();
			}
			MMOLPCAJKDL = Time.time;
		}
	}

	private void OBHALKGPEAO()
	{
		if (targets.Count != 0)
		{
			int num = UnityEngine.Random.Range(0, targets.Count);
			if (GICJONEAMFD(num, out var JIHAKLJLEHM, out var AJNCEMBEEIH))
			{
				Vector3 mJKKFAGFKPA = targets.get_Item(num).transform.localToWorldMatrix.MultiplyPoint(JIHAKLJLEHM);
				MMGPAMLPANF(mJKKFAGFKPA, AJNCEMBEEIH);
			}
		}
	}

	private GameObject CGEHPDGDEFP()
	{
		if (BIDAOKJLHHC.Count > 0)
		{
			while (BIDAOKJLHHC.Count > 0)
			{
				GameObject gameObject = BIDAOKJLHHC.Dequeue();
				if ((bool)gameObject)
				{
					gameObject.SetActive(value: true);
					return gameObject;
				}
			}
		}
		if (prefab == null)
		{
			UnityEngine.Debug.LogError("SkinnedSurfaceEmitter on " + name + " is missing prefab.", this);
			return null;
		}
		return UnityEngine.Object.Instantiate(prefab);
	}

	private bool GICJONEAMFD(int OGDJMLEPNMA, out Vector3 JIHAKLJLEHM, out Vector3 AJNCEMBEEIH)
	{
		JIHAKLJLEHM = Vector3.zero;
		AJNCEMBEEIH = Vector3.zero;
		if (HOPOOFCACGD.get_Item(OGDJMLEPNMA) + bakeIntervalTime < Time.time)
		{
			LONKFEMECBF(OGDJMLEPNMA);
		}
		Vector3[] array = ECLIILIKKJC.get_Item(OGDJMLEPNMA);
		int[] array2 = NGNFGFCINEC.get_Item(OGDJMLEPNMA);
		float[] array3 = AJPPEBNFBPC.get_Item(OGDJMLEPNMA);
		Vector3[] array4 = GKMNADEGBPP.get_Item(OGDJMLEPNMA);
		if (array3 == null)
		{
			return false;
		}
		int num = ((!useTriangleWeight) ? (UnityEngine.Random.Range(0, array2.Length / 3) * 3) : (EPDNCKGFOCC(OGDJMLEPNMA) * 3));
		int num2 = num / 3;
		if (array3 == null || array3.Length <= num2 || array3[num2] <= 0f)
		{
			return false;
		}
		int num3 = array2[num];
		int num4 = array2[num + 1];
		int num5 = array2[num + 2];
		Vector3 vector = array[num3];
		Vector3 vector2 = array[num4];
		Vector3 vector3 = array[num5];
		float num6 = UnityEngine.Random.Range(0f, 1f);
		float num7 = UnityEngine.Random.Range(0f, 1f);
		if (num6 + num7 > 1f)
		{
			num6 = 1f - num6;
			num7 = 1f - num7;
		}
		float num8 = 1f - num6 - num7;
		JIHAKLJLEHM = num8 * vector + num6 * vector2 + num7 * vector3;
		AJNCEMBEEIH = array4[num2];
		return true;
	}
}
