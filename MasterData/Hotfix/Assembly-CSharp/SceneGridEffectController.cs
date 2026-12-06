using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;

[RequireComponent(typeof(MeshRenderer))]
[RequireComponent(typeof(MeshFilter))]
public class SceneGridEffectController : MonoBehaviour
{
	private enum MCBIBCIHFGM
	{
		Remove = -1,
		Old,
		New
	}

	private enum IONJNJNNCGM
	{
		BottomLeft,
		BottomRight,
		TopLeft,
		TopRight
	}

	private enum DJDDKFCGFPD
	{
		Right = 1,
		Top = 2,
		Left = 4,
		Down = 8
	}

	private class PEJIOGENHFD
	{
		public MCBIBCIHFGM GCEFGDNKIKN;

		public Vector2Int HOPLAPIOBNL = Vector2Int.zero;

		public uint FCPDELFGOPI = 16u;

		public uint HLJGNDDPLCH;

		public float NCAKKBGLALN = 1f;

		public bool EFBKIPDGBAP;

		public override string ToString()
		{
			return string.Concat(GCEFGDNKIKN.ToString(), ", ", HOPLAPIOBNL, ", ", Convert.ToString(FCPDELFGOPI, 2), ", ", Convert.ToString(HLJGNDDPLCH, 2));
		}
	}

	private class CMCPEAFFPKB
	{
		public uint LBKCNCPOJOM;

		public uint HKMLPJBGLNM;

		public Vector2 HOPLAPIOBNL = Vector2.zero;

		public override string ToString()
		{
			return string.Concat(HOPLAPIOBNL, ", ", Convert.ToString(LBKCNCPOJOM, 2), ", ", Convert.ToString(HKMLPJBGLNM, 2));
		}
	}

	[Serializable]
	public class ParticleAndRate
	{
		public ParticleSystem particleSystem;

		public float rate = 1f;
	}

	[CompilerGenerated]
	private sealed class KAKGHDPABPI : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public SceneGridEffectController _003C_003E4__this;

		public bool shouldUpdateMesh;

		private float _003Ctime_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public KAKGHDPABPI(int _003C_003E1__state)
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
			SceneGridEffectController sceneGridEffectController = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003Ctime_003E5__2 = 0f;
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (_003Ctime_003E5__2 <= sceneGridEffectController.transitionDuration)
			{
				_003Ctime_003E5__2 += Time.deltaTime;
				float num2 = _003Ctime_003E5__2 / sceneGridEffectController.transitionDuration;
				sceneGridEffectController.material?.SetFloat(FCJCEJAPDHB, num2);
				sceneGridEffectController.ECHENAHFGMK(num2);
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			sceneGridEffectController.material?.SetFloat(FCJCEJAPDHB, 1f);
			Dictionary<Vector2Int, PEJIOGENHFD>[] array = new Dictionary<Vector2Int, PEJIOGENHFD>[2] { sceneGridEffectController.IFOJPHEDCED, sceneGridEffectController.HNADAIKBBEI };
			for (int i = 0; i < array.Length; i++)
			{
				foreach (PEJIOGENHFD value in array[i].Values)
				{
					if (value.EFBKIPDGBAP)
					{
						value.EFBKIPDGBAP = false;
						value.NCAKKBGLALN = ((value.GCEFGDNKIKN == MCBIBCIHFGM.Remove) ? 0f : 1f);
					}
				}
			}
			sceneGridEffectController.ECHENAHFGMK(1f);
			if (shouldUpdateMesh)
			{
				sceneGridEffectController.ELBIEBKNEJL();
			}
			if (sceneGridEffectController.JLFNPHFFEBK != null)
			{
				sceneGridEffectController.JLFNPHFFEBK();
			}
			return false;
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct HKKNBJJIKBE
	{
		public float ratio;

		public Color[] colors;

		public int idx;
	}

	public Material material;

	public float transitionDuration = 2f;

	public bool enableBorder;

	public float borderPeriod = 1f;

	public float gridHeight = 0.03f;

	public float borderHeight = 0.2f;

	[Range(-2f, 2f)]
	public float particleMeshPadding;

	public ParticleSystem[] borderParticles = new ParticleSystem[0];

	public ParticleAndRate[] meshParticles = new ParticleAndRate[0];

	private MeshFilter BIEBFNGBLIG;

	private MeshRenderer CCBEAOLAHEG;

	public List<Vector3Int> mCachedAddGrids = new List<Vector3Int>();

	public List<Vector3Int> mCachedRemoveGrids = new List<Vector3Int>();

	private bool MKGBCNBJFMH;

	private bool DJJABPBCLDD;

	private Dictionary<Vector2Int, PEJIOGENHFD> IFOJPHEDCED = new Dictionary<Vector2Int, PEJIOGENHFD>();

	private Dictionary<Vector2Int, PEJIOGENHFD> HNADAIKBBEI = new Dictionary<Vector2Int, PEJIOGENHFD>();

	private Dictionary<Vector2, CMCPEAFFPKB> AFPNCGINJKM = new Dictionary<Vector2, CMCPEAFFPKB>();

	private Dictionary<Vector2, CMCPEAFFPKB> DGCEOLHBDDL = new Dictionary<Vector2, CMCPEAFFPKB>();

	private List<ParticleSystem.EmitParams> BACPCPBHBGL = new List<ParticleSystem.EmitParams>();

	private Mesh MDHBMMJEFHA;

	private Mesh LKHHCHLGOMF;

	private Coroutine ANHLKLMAPOJ;

	private static readonly int FCJCEJAPDHB = Shader.PropertyToID("_DissolveIntensity");

	private Action JLFNPHFFEBK;

	private static readonly Vector3[] ONBDFHOOCIC = new Vector3[4]
	{
		new Vector3(-0.5f, 0f, -0.5f),
		new Vector3(-0.5f, 0f, 0.5f),
		new Vector3(0.5f, 0f, 0.5f),
		new Vector3(0.5f, 0f, -0.5f)
	};

	private static readonly int[] GANKBILLJEJ = new int[6] { 0, 1, 2, 0, 2, 3 };

	private void GEDNCCBMJLF(Vector3Int[] MLMAFDPBDGP, bool OFLINCFGGDG)
	{
		for (int i = 0; i < MLMAFDPBDGP.Length; i++)
		{
			Vector3Int vector3Int = MLMAFDPBDGP[i];
			Vector2Int vector2Int = new Vector2Int(vector3Int.x, vector3Int.y);
			Dictionary<Vector2Int, PEJIOGENHFD> dictionary = ((vector3Int.z == 1) ? HNADAIKBBEI : IFOJPHEDCED);
			if (dictionary.ContainsKey(vector2Int))
			{
				continue;
			}
			PEJIOGENHFD pEJIOGENHFD = new PEJIOGENHFD
			{
				GCEFGDNKIKN = MCBIBCIHFGM.New,
				HOPLAPIOBNL = vector2Int,
				FCPDELFGOPI = 0u,
				HLJGNDDPLCH = 0u
			};
			dictionary.set_Item(vector2Int, pEJIOGENHFD);
			pEJIOGENHFD.NCAKKBGLALN = ((OFLINCFGGDG && pEJIOGENHFD.NCAKKBGLALN < 0.5f) ? 0f : 1f);
			pEJIOGENHFD.EFBKIPDGBAP = OFLINCFGGDG;
			for (int j = -1; j <= 1; j++)
			{
				for (int k = -1; k <= 1; k++)
				{
					if (j == 0 && k == 0)
					{
						continue;
					}
					Vector2Int vector2Int2 = new Vector2Int(j, k);
					Vector2Int key = vector2Int + vector2Int2;
					if (dictionary.TryGetValue(key, out var value))
					{
						switch (value.GCEFGDNKIKN)
						{
						case MCBIBCIHFGM.New:
							pEJIOGENHFD.FCPDELFGOPI |= (uint)(1 << 4 + j + 3 * k);
							value.FCPDELFGOPI |= (uint)(1 << 4 - j - 3 * k);
							break;
						case MCBIBCIHFGM.Old:
							pEJIOGENHFD.FCPDELFGOPI |= (uint)(1 << 4 + j + 3 * k);
							value.HLJGNDDPLCH |= (uint)(1 << 4 - j - 3 * k);
							break;
						}
					}
				}
			}
		}
	}

	public void BHMEFHHAHBH(Vector3Int[] MLMAFDPBDGP)
	{
		foreach (Vector3Int jEGALBFLCMC in MLMAFDPBDGP)
		{
			BHMEFHHAHBH(jEGALBFLCMC);
		}
	}

	private void JIGIOECNHEB()
	{
		ParticleSystem[] array = borderParticles;
		foreach (ParticleSystem particleSystem in array)
		{
			for (int j = 0; j < BACPCPBHBGL.Count; j++)
			{
				particleSystem.Emit(BACPCPBHBGL.get_Item(j), 1);
			}
		}
	}

	private CMCPEAFFPKB JDLIHJHJEOI(PEJIOGENHFD DLMOBEANCIP, Vector2 PALPIPNMDNF, IONJNJNNCGM ACCPPFCJFKG)
	{
		FIPDEOKFAOH(DLMOBEANCIP, ACCPPFCJFKG, out var LBKCNCPOJOM, out var HKMLPJBGLNM);
		return new CMCPEAFFPKB
		{
			HOPLAPIOBNL = PALPIPNMDNF,
			LBKCNCPOJOM = LBKCNCPOJOM,
			HKMLPJBGLNM = HKMLPJBGLNM
		};
	}

	private void Awake()
	{
		DKKOBKBCMDA(DOPNDNCHIAB: false);
	}

	private void ELGFLGIPOEC(Dictionary<Vector2, CMCPEAFFPKB> AJODIMFCFFO, PEJIOGENHFD DLMOBEANCIP, IONJNJNNCGM ACCPPFCJFKG)
	{
		Vector2 vector = ACCPPFCJFKG switch
		{
			IONJNJNNCGM.BottomRight => new Vector2(0.5f, -0.5f), 
			IONJNJNNCGM.TopLeft => new Vector2(-0.5f, 0.5f), 
			IONJNJNNCGM.TopRight => new Vector2(0.5f, 0.5f), 
			_ => new Vector2(-0.5f, -0.5f), 
		};
		Vector2 vector2 = DLMOBEANCIP.HOPLAPIOBNL + vector;
		if (!AJODIMFCFFO.TryGetValue(vector2, out var _))
		{
			AJODIMFCFFO.set_Item(vector2, JDLIHJHJEOI(DLMOBEANCIP, vector2, ACCPPFCJFKG));
		}
	}

	private void JDGBIJKOHON()
	{
		int num = IFOJPHEDCED.Count + HNADAIKBBEI.Count;
		int CCFNJIAIHMB = 0;
		Vector3[] array = new Vector3[num * 4];
		int[] array2 = new int[num * 6];
		Vector4[] array3 = new Vector4[num * 4];
		Color[] array4 = new Color[num * 4];
		Vector3 zero = Vector3.zero;
		float num2 = OEOECJDKKGM.FHONLPNJDHA.AEGDKGKFIEC();
		ACCGBDBCIEP(IFOJPHEDCED, zero, array, array2, array3, array4, ref CCFNJIAIHMB, 0f, gridHeight);
		ACCGBDBCIEP(HNADAIKBBEI, zero, array, array2, array3, array4, ref CCFNJIAIHMB, 0f, gridHeight + num2);
		if (MDHBMMJEFHA == null)
		{
			MDHBMMJEFHA = new Mesh();
		}
		MDHBMMJEFHA.name = $"({num})SceneGridEffectController Generated Mesh";
		MDHBMMJEFHA.Clear();
		MDHBMMJEFHA.SetVertices(array);
		MDHBMMJEFHA.SetUVs(0, array3);
		MDHBMMJEFHA.SetColors(array4);
		MDHBMMJEFHA.SetIndices(array2, MeshTopology.Triangles, 0);
		CCFNJIAIHMB = 0;
		ACCGBDBCIEP(IFOJPHEDCED, zero, array, ref CCFNJIAIHMB, particleMeshPadding, gridHeight);
		ACCGBDBCIEP(HNADAIKBBEI, zero, array, ref CCFNJIAIHMB, particleMeshPadding, gridHeight + num2);
		if (LKHHCHLGOMF == null)
		{
			LKHHCHLGOMF = new Mesh();
		}
		LKHHCHLGOMF.name = $"({num})SceneGridEffectController Generated Particle Mesh";
		LKHHCHLGOMF.Clear();
		LKHHCHLGOMF.SetVertices(array);
		LKHHCHLGOMF.SetIndices(array2, MeshTopology.Triangles, 0);
	}

	public void GAALILJBDIK(Vector3Int[] AMBBMHMCPOH)
	{
		foreach (Vector3Int cJCCHDNBKJK in AMBBMHMCPOH)
		{
			GAALILJBDIK(cJCCHDNBKJK);
		}
	}

	private void FIPDEOKFAOH(PEJIOGENHFD DLMOBEANCIP, IONJNJNNCGM ACCPPFCJFKG, out uint LBKCNCPOJOM, out uint HKMLPJBGLNM)
	{
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		bool flag4 = false;
		switch (ACCPPFCJFKG)
		{
		case IONJNJNNCGM.BottomLeft:
			flag = BNMBAGOGEBI(DLMOBEANCIP, 0);
			flag2 = BNMBAGOGEBI(DLMOBEANCIP, 1);
			flag3 = BNMBAGOGEBI(DLMOBEANCIP, 3);
			flag4 = true;
			break;
		case IONJNJNNCGM.BottomRight:
			flag = BNMBAGOGEBI(DLMOBEANCIP, 1);
			flag2 = BNMBAGOGEBI(DLMOBEANCIP, 2);
			flag3 = true;
			flag4 = BNMBAGOGEBI(DLMOBEANCIP, 5);
			break;
		case IONJNJNNCGM.TopLeft:
			flag = BNMBAGOGEBI(DLMOBEANCIP, 3);
			flag2 = true;
			flag3 = BNMBAGOGEBI(DLMOBEANCIP, 6);
			flag4 = BNMBAGOGEBI(DLMOBEANCIP, 7);
			break;
		case IONJNJNNCGM.TopRight:
			flag = true;
			flag2 = BNMBAGOGEBI(DLMOBEANCIP, 5);
			flag3 = BNMBAGOGEBI(DLMOBEANCIP, 7);
			flag4 = BNMBAGOGEBI(DLMOBEANCIP, 8);
			break;
		}
		uint lMOJOLOLOCJ = (flag ? 4u : 0u);
		uint lMOJOLOLOCJ2 = (flag2 ? 8u : 0u);
		uint lMOJOLOLOCJ3 = (flag3 ? 2u : 0u);
		uint lMOJOLOLOCJ4 = (flag4 ? 1u : 0u);
		uint bPHHALPPCME = (flag ? 8u : 0u);
		uint bPHHALPPCME2 = (flag2 ? 1u : 0u);
		uint bPHHALPPCME3 = (flag3 ? 4u : 0u);
		uint bPHHALPPCME4 = (flag4 ? 2u : 0u);
		uint LBKCNCPOJOM2 = 0u;
		uint HKMLPJBGLNM2 = 0u;
		PJCLFDIJCEA(lMOJOLOLOCJ, bPHHALPPCME, ref LBKCNCPOJOM2, ref HKMLPJBGLNM2);
		PJCLFDIJCEA(lMOJOLOLOCJ2, bPHHALPPCME2, ref LBKCNCPOJOM2, ref HKMLPJBGLNM2);
		PJCLFDIJCEA(lMOJOLOLOCJ3, bPHHALPPCME3, ref LBKCNCPOJOM2, ref HKMLPJBGLNM2);
		PJCLFDIJCEA(lMOJOLOLOCJ4, bPHHALPPCME4, ref LBKCNCPOJOM2, ref HKMLPJBGLNM2);
		LBKCNCPOJOM = LBKCNCPOJOM2;
		HKMLPJBGLNM = HKMLPJBGLNM2;
	}

	private void ELBIEBKNEJL()
	{
		HABEHKKHAOA();
		HDCFCOFHMAM(AFPNCGINJKM, IFOJPHEDCED);
		HDCFCOFHMAM(DGCEOLHBDDL, HNADAIKBBEI);
		JDGBIJKOHON();
		if (BIEBFNGBLIG != null)
		{
			BIEBFNGBLIG.mesh = MDHBMMJEFHA;
		}
		MGEEBINCNCD();
		material?.SetFloat(FCJCEJAPDHB, 0f);
		if (enableBorder)
		{
			BACPCPBHBGL.Clear();
			Vector3 zero = Vector3.zero;
			KHPPLKOAAGM(AFPNCGINJKM, zero);
			float kLCPEBDGJAM = OEOECJDKKGM.FHONLPNJDHA.AEGDKGKFIEC();
			KHPPLKOAAGM(DGCEOLHBDDL, zero, kLCPEBDGJAM);
			CancelInvoke();
			InvokeRepeating("JIGIOECNHEB", 0f, borderPeriod);
		}
	}

	private static Vector3 ABEIMGHJGLA(PEJIOGENHFD DLMOBEANCIP, int JFDBEBMJNEE)
	{
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		Vector3 vector = Vector3.zero;
		Vector3 vector2 = Vector3.zero;
		switch (JFDBEBMJNEE)
		{
		case 0:
			flag = BNMBAGOGEBI(DLMOBEANCIP, 0);
			flag2 = BNMBAGOGEBI(DLMOBEANCIP, 1);
			flag3 = BNMBAGOGEBI(DLMOBEANCIP, 3);
			vector = new Vector3(0f, 0f, -0.5f);
			vector2 = new Vector3(-0.5f, 0f, 0f);
			break;
		case 1:
			flag = BNMBAGOGEBI(DLMOBEANCIP, 6);
			flag2 = BNMBAGOGEBI(DLMOBEANCIP, 3);
			flag3 = BNMBAGOGEBI(DLMOBEANCIP, 7);
			vector = new Vector3(-0.5f, 0f, 0f);
			vector2 = new Vector3(0f, 0f, 0.5f);
			break;
		case 2:
			flag = BNMBAGOGEBI(DLMOBEANCIP, 8);
			flag2 = BNMBAGOGEBI(DLMOBEANCIP, 7);
			flag3 = BNMBAGOGEBI(DLMOBEANCIP, 5);
			vector = new Vector3(0f, 0f, 0.5f);
			vector2 = new Vector3(0.5f, 0f, 0f);
			break;
		case 3:
			flag = BNMBAGOGEBI(DLMOBEANCIP, 2);
			flag2 = BNMBAGOGEBI(DLMOBEANCIP, 5);
			flag3 = BNMBAGOGEBI(DLMOBEANCIP, 1);
			vector = new Vector3(0.5f, 0f, 0f);
			vector2 = new Vector3(0f, 0f, -0.5f);
			break;
		}
		Vector3 zero = Vector3.zero;
		if (flag)
		{
			if (flag2 & flag3)
			{
				return zero;
			}
			zero += (flag2 ? (-vector) : vector);
			return zero + (flag3 ? (-vector2) : vector2);
		}
		if (flag2 & flag3)
		{
			return zero + vector + vector2;
		}
		zero += (flag2 ? Vector3.zero : vector);
		return zero + (flag3 ? Vector3.zero : vector2);
	}

	private void MGEEBINCNCD()
	{
		if (LKHHCHLGOMF == null)
		{
			return;
		}
		float num = 0.5f * (float)LKHHCHLGOMF.triangles.Length;
		ParticleAndRate[] array = meshParticles;
		foreach (ParticleAndRate particleAndRate in array)
		{
			if (particleAndRate != null && !(particleAndRate.particleSystem == null))
			{
				ParticleSystem particleSystem = particleAndRate.particleSystem;
				Transform transform = particleSystem.transform;
				transform.localPosition = Vector3.zero;
				transform.rotation = Quaternion.identity;
				ParticleSystem.MainModule main = particleSystem.main;
				main.cullingMode = ParticleSystemCullingMode.Automatic;
				ParticleSystem.EmissionModule emission = particleSystem.emission;
				emission.rateOverTimeMultiplier = num * particleAndRate.rate;
				emission.enabled = num != 0f;
				ParticleSystem.ShapeModule shape = particleSystem.shape;
				shape.enabled = num != 0f;
				shape.mesh = LKHHCHLGOMF;
				shape.shapeType = ParticleSystemShapeType.Mesh;
				shape.meshShapeType = ParticleSystemMeshShapeType.Triangle;
				shape.position = new Vector3(0f, 0.05f, 0f);
			}
		}
	}

	public void LICMDGCFBLO(Vector3Int[] MLMAFDPBDGP, bool OFLINCFGGDG = false)
	{
		if (ANHLKLMAPOJ != null)
		{
			StopCoroutine(ANHLKLMAPOJ);
			ELBIEBKNEJL();
		}
		GEDNCCBMJLF(MLMAFDPBDGP, OFLINCFGGDG);
		JDGBIJKOHON();
		BIEBFNGBLIG.mesh = MDHBMMJEFHA;
		CCBEAOLAHEG.material = material;
		ANHLKLMAPOJ = StartCoroutine(HINLMANGDOP());
	}

	private void HDCFCOFHMAM(Dictionary<Vector2, CMCPEAFFPKB> AJODIMFCFFO, Dictionary<Vector2Int, PEJIOGENHFD> ELPCHDDGFPI)
	{
		AJODIMFCFFO.Clear();
		foreach (KeyValuePair<Vector2Int, PEJIOGENHFD> item in ELPCHDDGFPI.ToList())
		{
			PEJIOGENHFD value = item.Value;
			ELGFLGIPOEC(AJODIMFCFFO, value, IONJNJNNCGM.BottomLeft);
			ELGFLGIPOEC(AJODIMFCFFO, value, IONJNJNNCGM.BottomRight);
			ELGFLGIPOEC(AJODIMFCFFO, value, IONJNJNNCGM.TopLeft);
			ELGFLGIPOEC(AJODIMFCFFO, value, IONJNJNNCGM.TopRight);
		}
	}

	private void ECHENAHFGMK(float HIEIONGJBHK)
	{
		HKKNBJJIKBE hKKNBJJIKBE = default;
		hKKNBJJIKBE.ratio = HIEIONGJBHK;
		if (!(MDHBMMJEFHA == null))
		{
			int num = IFOJPHEDCED.Count + HNADAIKBBEI.Count;
			hKKNBJJIKBE.colors = new Color[num * 4];
			hKKNBJJIKBE.idx = 0;
			EAOBHOFABAJ(IFOJPHEDCED, ref hKKNBJJIKBE);
			EAOBHOFABAJ(HNADAIKBBEI, ref hKKNBJJIKBE);
			if (hKKNBJJIKBE.colors.Length != MDHBMMJEFHA.vertexCount)
			{
				Array.Resize(ref hKKNBJJIKBE.colors, MDHBMMJEFHA.vertexCount);
			}
			MDHBMMJEFHA.SetColors(hKKNBJJIKBE.colors);
		}
	}

	private void PJCLFDIJCEA(uint LMOJOLOLOCJ, uint BPHHALPPCME, ref uint LBKCNCPOJOM, ref uint HKMLPJBGLNM)
	{
		uint num = LBKCNCPOJOM;
		uint num2 = HKMLPJBGLNM;
		LBKCNCPOJOM = (num | LMOJOLOLOCJ) & ~(BPHHALPPCME | num2);
		HKMLPJBGLNM = (num2 | BPHHALPPCME) & ~(LMOJOLOLOCJ | num);
	}

	private void EGNFKKINNBO(Vector3Int[] MLMAFDPBDGP, Vector3Int[] AMBBMHMCPOH, bool OFLINCFGGDG)
	{
		GEDNCCBMJLF(MLMAFDPBDGP, OFLINCFGGDG);
		JOINFOGLPKP(AMBBMHMCPOH, OFLINCFGGDG);
	}

	private static void ACCGBDBCIEP(Dictionary<Vector2Int, PEJIOGENHFD> ELPCHDDGFPI, Vector3 DBJONDGPKIF, Vector3[] JDEPPHKMMHG, ref int CCFNJIAIHMB, float LIAJHOKAFPH, float KLCPEBDGJAM = 0f)
	{
		foreach (Vector2Int key in ELPCHDDGFPI.Keys)
		{
			PEJIOGENHFD pEJIOGENHFD = ELPCHDDGFPI.get_Item(key);
			Vector3 vector = DBJONDGPKIF + OEOECJDKKGM.JBMGCHNFEPO(new Vector3(pEJIOGENHFD.HOPLAPIOBNL.x, KLCPEBDGJAM, pEJIOGENHFD.HOPLAPIOBNL.y));
			for (int i = 0; i < ONBDFHOOCIC.Length; i++)
			{
				Vector3 vector2 = ABEIMGHJGLA(pEJIOGENHFD, i);
				JDEPPHKMMHG[CCFNJIAIHMB * 4 + i] = vector + ONBDFHOOCIC[i] * 1.8f + vector2 * LIAJHOKAFPH;
			}
			CCFNJIAIHMB++;
		}
	}

	[CompilerGenerated]
	internal static void EAOBHOFABAJ(Dictionary<Vector2Int, PEJIOGENHFD> ELPCHDDGFPI, ref HKKNBJJIKBE P_1)
	{
		foreach (PEJIOGENHFD value in ELPCHDDGFPI.Values)
		{
			float a;
			if (value.EFBKIPDGBAP)
			{
				a = ((value.GCEFGDNKIKN == MCBIBCIHFGM.New) ? Mathf.Lerp(0f, 1f, P_1.ratio) : Mathf.Lerp(1f, 0f, P_1.ratio));
			}
			else
			{
				a = value.NCAKKBGLALN;
			}
			Color color = new Color(1f, 1f, 1f, a);
			for (int i = 0; i < 4; i++)
			{
				P_1.colors[P_1.idx * 4 + i] = color;
			}
			P_1.idx++;
		}
	}

	private void KHPPLKOAAGM(Dictionary<Vector2, CMCPEAFFPKB> AJODIMFCFFO, Vector3 DBJONDGPKIF, float KLCPEBDGJAM = 0f)
	{
		foreach (Vector2 key in AJODIMFCFFO.Keys)
		{
			CMCPEAFFPKB cMCPEAFFPKB = AJODIMFCFFO.get_Item(key);
			uint lBKCNCPOJOM = cMCPEAFFPKB.LBKCNCPOJOM;
			Vector3 vector = new Vector3(0.5f, 0f, 0f) * 1.8f;
			for (int i = 0; i < 4; i++)
			{
				float f = (float)i * 0.5f * (float)Math.PI;
				float num = Mathf.Sin(f);
				float num2 = Mathf.Cos(f);
				if ((lBKCNCPOJOM & (1 << i)) != 0L)
				{
					ParticleSystem.EmitParams item = default;
					Vector3 vector2 = DBJONDGPKIF + OEOECJDKKGM.JBMGCHNFEPO(new Vector3(cMCPEAFFPKB.HOPLAPIOBNL.x, KLCPEBDGJAM + borderHeight, cMCPEAFFPKB.HOPLAPIOBNL.y));
					Vector3 vector3 = new Vector3(vector.x * num2 - vector.z * num, 0f, vector.x * num + vector.z * num2);
					item.position = vector2 + vector3;
					item.rotation3D = new Vector3(0f, (float)i * 90f, 0f);
					BACPCPBHBGL.Add(item);
				}
			}
		}
	}

	private void HABEHKKHAOA()
	{
		HABEHKKHAOA(IFOJPHEDCED);
		HABEHKKHAOA(HNADAIKBBEI);
	}

	public void HMPHFGBJMPB()
	{
		ELBIEBKNEJL();
	}

	[IteratorStateMachine(typeof(KAKGHDPABPI))]
	private IEnumerator HINLMANGDOP(bool OFLOKJEHOCE = true)
	{
		//yield-return decompiler failed: Could not find currentField
		return new KAKGHDPABPI(0)
		{
			_003C_003E4__this = this,
			shouldUpdateMesh = OFLOKJEHOCE
		};
	}

	public void IJAHLANMELH(Action EKKHGACDHMG)
	{
		JLFNPHFFEBK = EKKHGACDHMG;
	}

	public void OBKDLDKCGKO(Vector3Int[] AMBBMHMCPOH, bool OFLINCFGGDG = false)
	{
		if (ANHLKLMAPOJ != null)
		{
			StopCoroutine(ANHLKLMAPOJ);
			ELBIEBKNEJL();
		}
		JOINFOGLPKP(AMBBMHMCPOH, OFLINCFGGDG);
		JDGBIJKOHON();
		BIEBFNGBLIG.mesh = MDHBMMJEFHA;
		CCBEAOLAHEG.material = material;
		ANHLKLMAPOJ = StartCoroutine(HINLMANGDOP());
	}

	private void OnEnable()
	{
		BIEBFNGBLIG = GetComponent<MeshFilter>();
		CCBEAOLAHEG = GetComponent<MeshRenderer>();
	}

	public void NIJCKENBIHJ()
	{
		IFOJPHEDCED = new Dictionary<Vector2Int, PEJIOGENHFD>();
		HNADAIKBBEI = new Dictionary<Vector2Int, PEJIOGENHFD>();
		AFPNCGINJKM = new Dictionary<Vector2, CMCPEAFFPKB>();
		DGCEOLHBDDL = new Dictionary<Vector2, CMCPEAFFPKB>();
		if (MDHBMMJEFHA != null)
		{
			MDHBMMJEFHA.Clear();
		}
		if (LKHHCHLGOMF != null)
		{
			LKHHCHLGOMF.Clear();
		}
		JLFNPHFFEBK = null;
	}

	private void JOINFOGLPKP(Vector3Int[] AMBBMHMCPOH, bool OFLINCFGGDG)
	{
		for (int i = 0; i < AMBBMHMCPOH.Length; i++)
		{
			Vector3Int vector3Int = AMBBMHMCPOH[i];
			Vector2Int vector2Int = new Vector2Int(vector3Int.x, vector3Int.y);
			Dictionary<Vector2Int, PEJIOGENHFD> dictionary = ((vector3Int.z == 1) ? HNADAIKBBEI : IFOJPHEDCED);
			if (!dictionary.ContainsKey(vector2Int))
			{
				continue;
			}
			PEJIOGENHFD pEJIOGENHFD = dictionary.get_Item(vector2Int);
			pEJIOGENHFD.GCEFGDNKIKN = MCBIBCIHFGM.Remove;
			pEJIOGENHFD.FCPDELFGOPI &= 4294967279u;
			pEJIOGENHFD.HLJGNDDPLCH |= 16u;
			pEJIOGENHFD.NCAKKBGLALN = 1f;
			pEJIOGENHFD.EFBKIPDGBAP = OFLINCFGGDG;
			for (int j = -1; j <= 1; j++)
			{
				for (int k = -1; k <= 1; k++)
				{
					if (j == 0 && k == 0)
					{
						continue;
					}
					Vector2Int vector2Int2 = new Vector2Int(j, k);
					Vector2Int key = vector2Int + vector2Int2;
					if (dictionary.TryGetValue(key, out var value))
					{
						switch (value.GCEFGDNKIKN)
						{
						case MCBIBCIHFGM.Old:
							value.HLJGNDDPLCH &= (uint)(~(1 << 4 - j - 3 * k));
							break;
						case MCBIBCIHFGM.New:
							value.HLJGNDDPLCH &= (uint)(~(1 << 4 - j - 3 * k));
							value.FCPDELFGOPI &= (uint)(~(1 << 4 - j - 3 * k));
							break;
						}
					}
				}
			}
		}
	}

	public void NGHPNNEIBJL(Vector3Int[] MLMAFDPBDGP, Vector3Int[] AMBBMHMCPOH, bool OFLINCFGGDG = false)
	{
		if (ANHLKLMAPOJ != null)
		{
			StopCoroutine(ANHLKLMAPOJ);
		}
		EGNFKKINNBO(MLMAFDPBDGP, AMBBMHMCPOH, OFLINCFGGDG);
		JDGBIJKOHON();
		BIEBFNGBLIG.mesh = MDHBMMJEFHA;
		CCBEAOLAHEG.material = material;
		ANHLKLMAPOJ = StartCoroutine(HINLMANGDOP());
	}

	public void BHMEFHHAHBH(Vector3Int JEGALBFLCMC, bool OFLINCFGGDG = false)
	{
		if (!mCachedAddGrids.Contains(JEGALBFLCMC))
		{
			mCachedAddGrids.Add(JEGALBFLCMC);
		}
		if (mCachedRemoveGrids.Contains(JEGALBFLCMC))
		{
			mCachedRemoveGrids.Remove(JEGALBFLCMC);
		}
		MKGBCNBJFMH = true;
		DJJABPBCLDD = OFLINCFGGDG;
	}

	public void EFHCMGOBJKP(Vector3Int[] CJGGMGEDAPJ)
	{
		if (null == material)
		{
			UnityEngine.Debug.LogError(gameObject.name + "的SceneGridEffectController上并没有挂载材质球，无法正常显示地格特效。");
			return;
		}
		EGNFKKINNBO(CJGGMGEDAPJ, new Vector3Int[0], OFLINCFGGDG: false);
		HABEHKKHAOA();
		JDGBIJKOHON();
		MGEEBINCNCD();
		if (enableBorder)
		{
			HDCFCOFHMAM(AFPNCGINJKM, IFOJPHEDCED);
			HDCFCOFHMAM(DGCEOLHBDDL, HNADAIKBBEI);
			BACPCPBHBGL.Clear();
			Vector3 zero = Vector3.zero;
			KHPPLKOAAGM(AFPNCGINJKM, zero);
			float kLCPEBDGJAM = OEOECJDKKGM.FHONLPNJDHA.AEGDKGKFIEC();
			KHPPLKOAAGM(DGCEOLHBDDL, zero, kLCPEBDGJAM);
			CancelInvoke();
			InvokeRepeating("JIGIOECNHEB", 0f, borderPeriod);
		}
		BIEBFNGBLIG.mesh = MDHBMMJEFHA;
		CCBEAOLAHEG.material = material;
		gameObject.transform.localPosition = Vector3.zero;
	}

	private static void FMDELILNLAE(Dictionary<Vector2Int, PEJIOGENHFD> ELPCHDDGFPI, Vector3 DBJONDGPKIF, Vector3[] JDEPPHKMMHG, int[] EADDBJIPOOH, Vector4[] KBNNPDPJIGB, ref int CCFNJIAIHMB, float KLCPEBDGJAM = 0f)
	{
		foreach (Vector2Int key in ELPCHDDGFPI.Keys)
		{
			PEJIOGENHFD pEJIOGENHFD = ELPCHDDGFPI.get_Item(key);
			Vector3 vector = DBJONDGPKIF + OEOECJDKKGM.JBMGCHNFEPO(new Vector3(pEJIOGENHFD.HOPLAPIOBNL.x, KLCPEBDGJAM, pEJIOGENHFD.HOPLAPIOBNL.y));
			for (int i = 0; i < ONBDFHOOCIC.Length; i++)
			{
				JDEPPHKMMHG[CCFNJIAIHMB * 4 + i] = vector + ONBDFHOOCIC[i] * 1.8f;
			}
			for (int j = 0; j < GANKBILLJEJ.Length; j++)
			{
				EADDBJIPOOH[CCFNJIAIHMB * 6 + j] = CCFNJIAIHMB * 4 + GANKBILLJEJ[j];
			}
			for (int k = 0; k < ONBDFHOOCIC.Length; k++)
			{
				Vector4 vector2 = new Vector4(ONBDFHOOCIC[k].x + 0.5f, ONBDFHOOCIC[k].z + 0.5f, pEJIOGENHFD.FCPDELFGOPI, pEJIOGENHFD.HLJGNDDPLCH);
				KBNNPDPJIGB[CCFNJIAIHMB * 4 + k] = vector2;
			}
			CCFNJIAIHMB++;
		}
	}

	public void GAALILJBDIK(Vector3Int CJCCHDNBKJK, bool OFLINCFGGDG = false)
	{
		if (!mCachedRemoveGrids.Contains(CJCCHDNBKJK))
		{
			mCachedRemoveGrids.Add(CJCCHDNBKJK);
		}
		if (mCachedAddGrids.Contains(CJCCHDNBKJK))
		{
			mCachedAddGrids.Remove(CJCCHDNBKJK);
		}
		MKGBCNBJFMH = true;
		DJJABPBCLDD = OFLINCFGGDG;
	}

	private void Update()
	{
		if (MKGBCNBJFMH)
		{
			if (mCachedAddGrids.Count > 0)
			{
				LICMDGCFBLO(mCachedAddGrids.ToArray(), DJJABPBCLDD);
			}
			if (mCachedRemoveGrids.Count > 0)
			{
				OBKDLDKCGKO(mCachedRemoveGrids.ToArray(), DJJABPBCLDD);
			}
			mCachedAddGrids.Clear();
			mCachedRemoveGrids.Clear();
			MKGBCNBJFMH = false;
			DJJABPBCLDD = false;
			if (JLFNPHFFEBK != null)
			{
				JLFNPHFFEBK();
			}
		}
	}

	private void DKKOBKBCMDA(bool DOPNDNCHIAB)
	{
		ParticleAndRate[] array = meshParticles;
		for (int i = 0; i < array.Length; i++)
		{
			ParticleSystem particleSystem = array[i].particleSystem;
			ParticleSystem.MainModule main = particleSystem.main;
			if (!DOPNDNCHIAB)
			{
				main.cullingMode = ParticleSystemCullingMode.AlwaysSimulate;
			}
			ParticleSystem.EmissionModule emission = particleSystem.emission;
			emission.enabled = DOPNDNCHIAB;
			ParticleSystem.ShapeModule shape = particleSystem.shape;
			shape.enabled = DOPNDNCHIAB;
		}
	}

	private void NHMOBCMJFCH(Dictionary<Vector2, CMCPEAFFPKB> AJODIMFCFFO, Vector3 DBJONDGPKIF, List<Vector3> JDEPPHKMMHG, List<int> EADDBJIPOOH, List<Vector4> KBNNPDPJIGB, ref int CCFNJIAIHMB, float KLCPEBDGJAM = 0f)
	{
		foreach (Vector2 key in AJODIMFCFFO.Keys)
		{
			CMCPEAFFPKB cMCPEAFFPKB = AJODIMFCFFO.get_Item(key);
			uint lBKCNCPOJOM = cMCPEAFFPKB.LBKCNCPOJOM;
			Vector3 vector = new Vector3(1f, 1f, 0.2f);
			Vector3 vector2 = new Vector3(0.5f, 0f, 0f);
			for (int i = 0; i < 4; i++)
			{
				float f = (float)i * 0.5f * (float)Math.PI;
				float num = Mathf.Sin(f);
				float num2 = Mathf.Cos(f);
				if ((lBKCNCPOJOM & (1 << i)) != 0L)
				{
					Vector3 vector3 = DBJONDGPKIF + OEOECJDKKGM.JBMGCHNFEPO(new Vector3(cMCPEAFFPKB.HOPLAPIOBNL.x, KLCPEBDGJAM + borderHeight, cMCPEAFFPKB.HOPLAPIOBNL.y));
					for (int j = 0; j < ONBDFHOOCIC.Length; j++)
					{
						Vector3 vector4 = ONBDFHOOCIC[j];
						Vector3 vector5 = new Vector3(vector4.x * vector.x, vector4.y * vector.y, vector4.z * vector.z) + vector2;
						vector5 = new Vector3(vector5.x * num2 - vector5.z * num, vector5.y, vector5.x * num + vector5.z * num2);
						JDEPPHKMMHG.Add(vector3 + vector5 * 1.8f);
					}
					for (int k = 0; k < GANKBILLJEJ.Length; k++)
					{
						EADDBJIPOOH.Add(CCFNJIAIHMB * 4 + GANKBILLJEJ[k]);
					}
					for (int l = 0; l < ONBDFHOOCIC.Length; l++)
					{
						Vector2 vector6 = new Vector2(ONBDFHOOCIC[l].x, ONBDFHOOCIC[l].z);
						vector6 += new Vector2(0.5f, 0.5f);
						KBNNPDPJIGB.Add(vector6);
					}
					CCFNJIAIHMB++;
				}
			}
		}
	}

	private static bool BNMBAGOGEBI(PEJIOGENHFD DLMOBEANCIP, int IEELGIJIDAL)
	{
		return (DLMOBEANCIP.FCPDELFGOPI & (1 << IEELGIJIDAL)) != 0;
	}

	private static void ACCGBDBCIEP(Dictionary<Vector2Int, PEJIOGENHFD> ELPCHDDGFPI, Vector3 DBJONDGPKIF, Vector3[] JDEPPHKMMHG, int[] EADDBJIPOOH, Vector4[] KBNNPDPJIGB, Color[] FCCBAOGFLFI, ref int CCFNJIAIHMB, float LIAJHOKAFPH, float KLCPEBDGJAM = 0f)
	{
		foreach (Vector2Int key in ELPCHDDGFPI.Keys)
		{
			PEJIOGENHFD pEJIOGENHFD = ELPCHDDGFPI.get_Item(key);
			Vector3 vector = DBJONDGPKIF + OEOECJDKKGM.JBMGCHNFEPO(new Vector3(pEJIOGENHFD.HOPLAPIOBNL.x, KLCPEBDGJAM, pEJIOGENHFD.HOPLAPIOBNL.y));
			for (int i = 0; i < ONBDFHOOCIC.Length; i++)
			{
				Vector3 vector2 = ABEIMGHJGLA(pEJIOGENHFD, i);
				JDEPPHKMMHG[CCFNJIAIHMB * 4 + i] = vector + ONBDFHOOCIC[i] * 1.8f + vector2 * LIAJHOKAFPH;
			}
			for (int j = 0; j < GANKBILLJEJ.Length; j++)
			{
				EADDBJIPOOH[CCFNJIAIHMB * 6 + j] = CCFNJIAIHMB * 4 + GANKBILLJEJ[j];
			}
			for (int k = 0; k < ONBDFHOOCIC.Length; k++)
			{
				Vector4 vector3 = new Vector4(ONBDFHOOCIC[k].x + 0.5f, ONBDFHOOCIC[k].z + 0.5f, pEJIOGENHFD.FCPDELFGOPI, pEJIOGENHFD.HLJGNDDPLCH);
				KBNNPDPJIGB[CCFNJIAIHMB * 4 + k] = vector3;
			}
			for (int l = 0; l < ONBDFHOOCIC.Length; l++)
			{
				FCCBAOGFLFI[CCFNJIAIHMB * 4 + l] = new Color(1f, 1f, 1f, pEJIOGENHFD.NCAKKBGLALN);
			}
			CCFNJIAIHMB++;
		}
	}

	private static void HABEHKKHAOA(Dictionary<Vector2Int, PEJIOGENHFD> ELPCHDDGFPI)
	{
		foreach (KeyValuePair<Vector2Int, PEJIOGENHFD> item in ELPCHDDGFPI.ToList())
		{
			PEJIOGENHFD value = item.Value;
			switch (value.GCEFGDNKIKN)
			{
			case MCBIBCIHFGM.New:
				value.GCEFGDNKIKN = MCBIBCIHFGM.Old;
				value.HLJGNDDPLCH = value.FCPDELFGOPI;
				value.FCPDELFGOPI |= 16u;
				break;
			case MCBIBCIHFGM.Old:
				value.FCPDELFGOPI = value.HLJGNDDPLCH;
				value.FCPDELFGOPI |= 16u;
				break;
			default:
				ELPCHDDGFPI.Remove(item.Key);
				break;
			}
		}
	}
}
