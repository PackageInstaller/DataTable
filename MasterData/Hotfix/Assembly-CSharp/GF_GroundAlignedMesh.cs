using System;
using UnityEngine;
using UnityEngine.Rendering;

[ExecuteAlways]
[DisallowMultipleComponent]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class GF_GroundAlignedMesh : MonoBehaviour
{
	public enum COOBLLGMNCP
	{
		Single,
		HorizontalGradient,
		VerticalGradient,
		FourCornersGradient
	}

	public enum HKNPFKDKFAD
	{
		KeepFlat,
		DropTriangles
	}

	private struct MMMCHCFDILG
	{
		public Vector3 JIHAKLJLEHM;

		public Vector3 LMBDOAJJBCO;

		public bool HCAMKFEPJJI;
	}

	[Min(0.01f)]
	[Header("Shape")]
	public float width = 4f;

	[Min(0.01f)]
	public float depth = 4f;

	[Range(1f, 24f)]
	public int segmentsX = 8;

	[Range(1f, 24f)]
	public int segmentsY = 8;

	public bool centered = true;

	[Header("Ground Projection")]
	public LayerMask groundMask = -1;

	[Min(0f)]
	public float surfaceOffset = 0.03f;

	[Min(0.01f)]
	public float raycastHeight = 50f;

	[Min(0.01f)]
	public float raycastDistance = 150f;

	[Range(0f, 180f)]
	public float maxNormalAngle = 85f;

	public QueryTriggerInteraction triggerInteraction = QueryTriggerInteraction.Ignore;

	public HKNPFKDKFAD missingHitMode = HKNPFKDKFAD.DropTriangles;

	[Header("NavMesh Supplement")]
	public bool useNavMesh = true;

	[Min(0.01f)]
	public float navMeshSampleDistance = 2f;

	public int navMeshAreaMask = -1;

	[Header("UV")]
	public Vector2 uvTiling = Vector2.one;

	public Vector2 uvOffset = Vector2.zero;

	[Header("Vertex Data")]
	public COOBLLGMNCP vertexColorMode;

	[ColorUsage(true, true)]
	public Color vertexColor = Color.white;

	[ColorUsage(true, true)]
	public Color leftColor = Color.white;

	[ColorUsage(true, true)]
	public Color rightColor = Color.white;

	[ColorUsage(true, true)]
	public Color bottomColor = Color.white;

	[ColorUsage(true, true)]
	public Color topColor = Color.white;

	[ColorUsage(true, true)]
	public Color bottomLeftColor = Color.white;

	[ColorUsage(true, true)]
	public Color bottomRightColor = Color.white;

	[ColorUsage(true, true)]
	public Color topLeftColor = Color.white;

	[ColorUsage(true, true)]
	public Color topRightColor = Color.white;

	[Range(0f, 5f)]
	public int normalSmoothIterations = 1;

	public bool generateTangents = true;

	[Header("Runtime / Preview")]
	public bool rebuildOnEnable = true;

	public bool rebuildWhenTransformChanged = true;

	public bool rebuildEveryFrame;

	public bool editorLivePreview = true;

	[Header("Lifetime Animation")]
	public bool enableLifetimeAnimation;

	[Min(0.01f)]
	public float lifetime = 1f;

	public bool loopLifetime;

	public AnimationCurve sizeOverLifetime = HODOBLLNALI();

	public Gradient colorOverLifetime = DGKLKDNGGDE();

	public string colorPropertyName = "_FixColor";

	private const float AMFODGJEPLI = 0.0001f;

	private MeshFilter BIEBFNGBLIG;

	private MeshRenderer CCBEAOLAHEG;

	private Mesh KOIPNHGBBNE;

	private Vector3[] ONBDFHOOCIC;

	private Vector3[] BOJGPCCLDBE;

	private Vector3 HOIOOMJHBJL;

	private Quaternion FIJGKDJFAMF;

	private Vector3 MJJFPEMKACM;

	private float EGBDFPCGHEB;

	private float OKMFLHOILGP = -1f;

	private Color OCGJNFAMBAG = Color.clear;

	private bool NFMCIOHDFAG;

	private MaterialPropertyBlock EEPFNPAAHMC;

	private string DICCGPKHING;

	private int DJJIGPJKFAH;

	public Vector3 PJJANEPPPDF(float KFGMKBJHBGB, float NECKPKCEBJM)
	{
		float x = (centered ? ((KFGMKBJHBGB - 0.5f) * width) : (KFGMKBJHBGB * width));
		float z = (centered ? ((NECKPKCEBJM - 0.5f) * depth) : (NECKPKCEBJM * depth));
		return new Vector3(x, 0f, z);
	}

	private static Gradient DGKLKDNGGDE()
	{
		Gradient gradient = new Gradient();
		gradient.SetKeys(new GradientColorKey[2]
		{
			new GradientColorKey(Color.white, 0f),
			new GradientColorKey(Color.white, 1f)
		}, new GradientAlphaKey[2]
		{
			new GradientAlphaKey(1f, 0f),
			new GradientAlphaKey(1f, 1f)
		});
		return gradient;
	}

	private MMMCHCFDILG EKDPLKBMOMK(Vector3 JHIJPAMDIEG)
	{
		bool hCAMKFEPJJI = HDMKNELMMGC(JHIJPAMDIEG, out var PPHFNNFFMGL, out var OCNBOFBKLEH);
		return new MMMCHCFDILG
		{
			JIHAKLJLEHM = transform.InverseTransformPoint(PPHFNNFFMGL),
			LMBDOAJJBCO = FPNIGPBDPHJ(OCNBOFBKLEH),
			HCAMKFEPJJI = hCAMKFEPJJI
		};
	}

	private void MLBMFFOLOEK(bool KOIOGLNOFPH)
	{
		if (!(KOIPNHGBBNE == null))
		{
			float time = PJNDDKMCOBN();
			float lNAGAPAPNGM = 1f;
			Color dEMILDDLMBN = HIACGHCPNLF();
			if (enableLifetimeAnimation)
			{
				lNAGAPAPNGM = ((sizeOverLifetime != null) ? sizeOverLifetime.Evaluate(time) : 1f);
				lNAGAPAPNGM = Mathf.Max(0f, lNAGAPAPNGM);
				dEMILDDLMBN = ((colorOverLifetime != null) ? colorOverLifetime.Evaluate(time) : Color.white);
			}
			PLNGIFLBMOL(lNAGAPAPNGM, KOIOGLNOFPH);
			IBDCJEKPJOL(dEMILDDLMBN, KOIOGLNOFPH);
		}
	}

	private Color32 KEJPFOCNDNG(float KFGMKBJHBGB, float NECKPKCEBJM)
	{
		return vertexColorMode switch
		{
			COOBLLGMNCP.HorizontalGradient => Color.Lerp(leftColor, rightColor, KFGMKBJHBGB), 
			COOBLLGMNCP.VerticalGradient => Color.Lerp(bottomColor, topColor, NECKPKCEBJM), 
			COOBLLGMNCP.FourCornersGradient => Color.Lerp(Color.Lerp(bottomLeftColor, bottomRightColor, KFGMKBJHBGB), Color.Lerp(topLeftColor, topRightColor, KFGMKBJHBGB), NECKPKCEBJM), 
			_ => vertexColor, 
		};
	}

	private float PJNDDKMCOBN()
	{
		float num = Mathf.Max(0.0001f, lifetime);
		float num2 = (BCMGDIICFKD() - EGBDFPCGHEB) / num;
		if (!loopLifetime)
		{
			return Mathf.Clamp01(num2);
		}
		return Mathf.Repeat(num2, 1f);
	}

	private bool KJNKNMHPDMM(Color ACCGGGPIHAM, Color FMDHHEJLPML)
	{
		if (Mathf.Abs(ACCGGGPIHAM.r - FMDHHEJLPML.r) < 0.0001f && Mathf.Abs(ACCGGGPIHAM.g - FMDHHEJLPML.g) < 0.0001f && Mathf.Abs(ACCGGGPIHAM.b - FMDHHEJLPML.b) < 0.0001f)
		{
			return Mathf.Abs(ACCGGGPIHAM.a - FMDHHEJLPML.a) < 0.0001f;
		}
		return false;
	}

	private int OFDNGHEPODM()
	{
		if (DICCGPKHING != colorPropertyName)
		{
			DICCGPKHING = colorPropertyName;
			DJJIGPJKFAH = Shader.PropertyToID(colorPropertyName);
		}
		return DJJIGPJKFAH;
	}

	public void HOJNDOBKKGL()
	{
		AIPDPFNOECB();
		KOIPNHGBBNE.Clear();
		ONBDFHOOCIC = null;
		BOJGPCCLDBE = null;
		OKMFLHOILGP = -1f;
	}

	private void IBDCJEKPJOL(Color DEMILDDLMBN, bool KOIOGLNOFPH)
	{
		if (!KOIOGLNOFPH && NFMCIOHDFAG && KJNKNMHPDMM(OCGJNFAMBAG, DEMILDDLMBN))
		{
			return;
		}
		AIPDPFNOECB();
		if (!(CCBEAOLAHEG == null) && !string.IsNullOrEmpty(colorPropertyName))
		{
			if (EEPFNPAAHMC == null)
			{
				EEPFNPAAHMC = new MaterialPropertyBlock();
			}
			CCBEAOLAHEG.GetPropertyBlock(EEPFNPAAHMC);
			EEPFNPAAHMC.SetColor(OFDNGHEPODM(), DEMILDDLMBN);
			CCBEAOLAHEG.SetPropertyBlock(EEPFNPAAHMC);
			OCGJNFAMBAG = DEMILDDLMBN;
			NFMCIOHDFAG = true;
		}
	}

	private void AIPDPFNOECB()
	{
		if (BIEBFNGBLIG == null)
		{
			BIEBFNGBLIG = GetComponent<MeshFilter>();
		}
		if (CCBEAOLAHEG == null)
		{
			CCBEAOLAHEG = GetComponent<MeshRenderer>();
		}
		if (KOIPNHGBBNE == null)
		{
			KOIPNHGBBNE = new Mesh();
			KOIPNHGBBNE.name = "GF_GroundAlignedMesh_Runtime";
			KOIPNHGBBNE.hideFlags = HideFlags.HideAndDontSave;
			KOIPNHGBBNE.indexFormat = IndexFormat.UInt32;
			KOIPNHGBBNE.MarkDynamic();
		}
		if (BIEBFNGBLIG.sharedMesh != KOIPNHGBBNE)
		{
			BIEBFNGBLIG.sharedMesh = KOIPNHGBBNE;
		}
	}

	public Mesh JFBCAEAKBII()
	{
		AIPDPFNOECB();
		return KOIPNHGBBNE;
	}

	private float BCMGDIICFKD()
	{
		//IL_0001: Invalid comparison between Unknown and I4
		//IL_0006: Invalid comparison between Unknown and I4
		if ((int)/*Error near IL_0003: Stack underflow*/ != 5)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ >= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0008: Stack underflow*/ != 4)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_000b: Stack underflow*/ != /*Error near IL_0008: ldarg 1 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000b: Invalid branch target*/;
	}

	private void OnDisable()
	{
		if (KOIPNHGBBNE != null)
		{
			if (Application.isPlaying)
			{
				UnityEngine.Object.Destroy(KOIPNHGBBNE);
			}
			else
			{
				UnityEngine.Object.DestroyImmediate(KOIPNHGBBNE);
			}
		}
		KOIPNHGBBNE = null;
		ONBDFHOOCIC = null;
		BOJGPCCLDBE = null;
		OKMFLHOILGP = -1f;
		NFMCIOHDFAG = false;
	}

	private void LJCNJMGCMPG(Vector3[] OGNKOHDOJLK, bool[] KDHMFJEPJAP, int JOBBPBCIBAA, int DNMIMCIKDKM, int CGGKIDFEOPB)
	{
		Vector3[] array = new Vector3[OGNKOHDOJLK.Length];
		for (int i = 0; i < CGGKIDFEOPB; i++)
		{
			for (int j = 0; j < DNMIMCIKDKM; j++)
			{
				for (int k = 0; k < JOBBPBCIBAA; k++)
				{
					int num = j * JOBBPBCIBAA + k;
					if (!KDHMFJEPJAP[num])
					{
						array[num] = OGNKOHDOJLK[num];
						continue;
					}
					Vector3 zero = Vector3.zero;
					int num2 = 0;
					for (int l = -1; l <= 1; l++)
					{
						for (int m = -1; m <= 1; m++)
						{
							int num3 = k + m;
							int num4 = j + l;
							if (num3 >= 0 && num3 < JOBBPBCIBAA && num4 >= 0 && num4 < DNMIMCIKDKM)
							{
								int num5 = num4 * JOBBPBCIBAA + num3;
								if (KDHMFJEPJAP[num5])
								{
									zero += OGNKOHDOJLK[num5];
									num2++;
								}
							}
						}
					}
					array[num] = ((num2 > 0) ? (zero / num2).normalized : OGNKOHDOJLK[num]);
				}
			}
			Array.Copy(array, OGNKOHDOJLK, OGNKOHDOJLK.Length);
		}
	}

	private void Update()
	{
		if (Application.isPlaying || editorLivePreview)
		{
			bool flag = false;
			if (rebuildEveryFrame)
			{
				NJPPBCJBHCG();
				HAPMNKFIIIN();
				flag = true;
			}
			else if (rebuildWhenTransformChanged && ILAKFEJGGNK())
			{
				NJPPBCJBHCG();
				HAPMNKFIIIN();
				flag = true;
			}
			if (enableLifetimeAnimation | flag)
			{
				MLBMFFOLOEK(flag);
			}
		}
	}

	private static AnimationCurve HODOBLLNALI()
	{
		return AnimationCurve.Linear(0f, 1f, 1f, 1f);
	}

	public bool PFDJBMNDFGA(float KFGMKBJHBGB, float NECKPKCEBJM, out Vector3 PPHFNNFFMGL, out Vector3 OCNBOFBKLEH)
	{
		return HDMKNELMMGC(PJJANEPPPDF(KFGMKBJHBGB, NECKPKCEBJM), out PPHFNNFFMGL, out OCNBOFBKLEH);
	}

	private void OnEnable()
	{
		AIPDPFNOECB();
		HAPMNKFIIIN();
		if (rebuildOnEnable)
		{
			NJPPBCJBHCG();
		}
		IOKBKPDBFIN();
	}

	private Color HIACGHCPNLF()
	{
		AIPDPFNOECB();
		if (CCBEAOLAHEG == null)
		{
			return Color.white;
		}
		Material sharedMaterial = CCBEAOLAHEG.sharedMaterial;
		if (sharedMaterial == null || string.IsNullOrEmpty(colorPropertyName) || !sharedMaterial.HasProperty(colorPropertyName))
		{
			return Color.white;
		}
		return sharedMaterial.GetColor(colorPropertyName);
	}

	private bool ILAKFEJGGNK()
	{
		if (!(transform.position != HOIOOMJHBJL) && !(transform.rotation != FIJGKDJFAMF))
		{
			return transform.lossyScale != MJJFPEMKACM;
		}
		return true;
	}

	private void DGECFOONKHJ(Mesh CEMFPDKCEDH)
	{
		int num = segmentsX + 1;
		int num2 = segmentsY + 1;
		int num3 = num * num2;
		int num4 = segmentsX * segmentsY * 6;
		Vector3[] array = new Vector3[num3];
		Vector3[] array2 = new Vector3[num3];
		Vector4[] array3 = (generateTangents ? new Vector4[num3] : null);
		Vector2[] array4 = new Vector2[num3];
		Vector2[] array5 = new Vector2[num3];
		Color32[] array6 = new Color32[num3];
		bool[] array7 = new bool[num3];
		int[] array8 = new int[num4];
		for (int i = 0; i < num2; i++)
		{
			float num5 = (float)i / (float)segmentsY;
			for (int j = 0; j < num; j++)
			{
				float num6 = (float)j / (float)segmentsX;
				int num7 = i * num + j;
				Vector3 jHIJPAMDIEG = PJJANEPPPDF(num6, num5);
				MMMCHCFDILG mMMCHCFDILG = EKDPLKBMOMK(jHIJPAMDIEG);
				array[num7] = mMMCHCFDILG.JIHAKLJLEHM;
				array2[num7] = mMMCHCFDILG.LMBDOAJJBCO;
				array7[num7] = mMMCHCFDILG.HCAMKFEPJJI;
				array4[num7] = new Vector2(num6 * uvTiling.x + uvOffset.x, num5 * uvTiling.y + uvOffset.y);
				array5[num7] = new Vector2(num6, num5);
				array6[num7] = KEJPFOCNDNG(num6, num5);
			}
		}
		if (normalSmoothIterations > 0)
		{
			LJCNJMGCMPG(array2, array7, num, num2, normalSmoothIterations);
		}
		if (generateTangents)
		{
			BEFPKNBKGBO(array2, array3);
		}
		int IHNABADJEPH = 0;
		for (int k = 0; k < segmentsY; k++)
		{
			for (int l = 0; l < segmentsX; l++)
			{
				int bJGKMFKJAGG = k * num + l;
				int iGLMCBLHGAB = (k + 1) * num + l;
				int num8 = (k + 1) * num + l + 1;
				int bBNJNCPKOOC = k * num + l + 1;
				MLGMAIAEAEB(bJGKMFKJAGG, iGLMCBLHGAB, num8, array7, array2, array8, ref IHNABADJEPH);
				MLGMAIAEAEB(bJGKMFKJAGG, num8, bBNJNCPKOOC, array7, array2, array8, ref IHNABADJEPH);
			}
		}
		if (IHNABADJEPH != array8.Length)
		{
			int[] array9 = new int[IHNABADJEPH];
			Array.Copy(array8, array9, IHNABADJEPH);
			array8 = array9;
		}
		ONBDFHOOCIC = array;
		BOJGPCCLDBE = null;
		OKMFLHOILGP = -1f;
		CEMFPDKCEDH.Clear();
		CEMFPDKCEDH.vertices = array;
		CEMFPDKCEDH.normals = array2;
		CEMFPDKCEDH.uv = array4;
		CEMFPDKCEDH.uv2 = array5;
		CEMFPDKCEDH.colors32 = array6;
		if (generateTangents)
		{
			CEMFPDKCEDH.tangents = array3;
		}
		CEMFPDKCEDH.triangles = array8;
		CEMFPDKCEDH.RecalculateBounds();
	}

	private void BEFPKNBKGBO(Vector3[] OGNKOHDOJLK, Vector4[] KADEMHEGEMI)
	{
		for (int i = 0; i < KADEMHEGEMI.Length; i++)
		{
			Vector3 vector = Vector3.ProjectOnPlane(Vector3.right, OGNKOHDOJLK[i]);
			if (vector.sqrMagnitude < 1E-06f)
			{
				vector = Vector3.forward;
			}
			vector.Normalize();
			KADEMHEGEMI[i] = new Vector4(vector.x, vector.y, vector.z, 1f);
		}
	}

	private void PLNGIFLBMOL(float LNAGAPAPNGM, bool KOIOGLNOFPH)
	{
		if (ONBDFHOOCIC == null || ONBDFHOOCIC.Length == 0 || (!KOIOGLNOFPH && Mathf.Abs(OKMFLHOILGP - LNAGAPAPNGM) < 0.0001f))
		{
			return;
		}
		if (Mathf.Abs(LNAGAPAPNGM - 1f) < 0.0001f)
		{
			KOIPNHGBBNE.vertices = ONBDFHOOCIC;
		}
		else
		{
			if (BOJGPCCLDBE == null || BOJGPCCLDBE.Length != ONBDFHOOCIC.Length)
			{
				BOJGPCCLDBE = new Vector3[ONBDFHOOCIC.Length];
			}
			for (int i = 0; i < ONBDFHOOCIC.Length; i++)
			{
				Vector3 vector = ONBDFHOOCIC[i];
				vector.x *= LNAGAPAPNGM;
				vector.z *= LNAGAPAPNGM;
				BOJGPCCLDBE[i] = vector;
			}
			KOIPNHGBBNE.vertices = BOJGPCCLDBE;
		}
		KOIPNHGBBNE.RecalculateBounds();
		OKMFLHOILGP = LNAGAPAPNGM;
	}

	private void HAPMNKFIIIN()
	{
		HOIOOMJHBJL = transform.position;
		FIJGKDJFAMF = transform.rotation;
		MJJFPEMKACM = transform.lossyScale;
	}

	public bool HDMKNELMMGC(Vector3 JHIJPAMDIEG, out Vector3 PPHFNNFFMGL, out Vector3 OCNBOFBKLEH)
	{
		Vector3 vector = transform.TransformPoint(JHIJPAMDIEG);
		if (Physics.Raycast(vector + Vector3.up * raycastHeight, maxDistance: raycastHeight + raycastDistance, direction: Vector3.down, hitInfo: out var hitInfo, layerMask: groundMask, queryTriggerInteraction: triggerInteraction))
		{
			PPHFNNFFMGL = hitInfo.point + hitInfo.normal * surfaceOffset;
			OCNBOFBKLEH = hitInfo.normal;
			return true;
		}
		if (useNavMesh && MLJGOCMEKNM.NKDEPGFLBOL(vector, navMeshSampleDistance, navMeshAreaMask, out var KLCPEBDGJAM))
		{
			PPHFNNFFMGL = new Vector3(vector.x, KLCPEBDGJAM + surfaceOffset, vector.z);
			OCNBOFBKLEH = Vector3.up;
			return true;
		}
		PPHFNNFFMGL = vector + Vector3.up * surfaceOffset;
		OCNBOFBKLEH = Vector3.up;
		return false;
	}

	public void NJPPBCJBHCG()
	{
		AIPDPFNOECB();
		DGECFOONKHJ(KOIPNHGBBNE);
		HAPMNKFIIIN();
		MLBMFFOLOEK(KOIOGLNOFPH: true);
	}

	private void OnValidate()
	{
		width = Mathf.Max(0.01f, width);
		depth = Mathf.Max(0.01f, depth);
		segmentsX = Mathf.Clamp(segmentsX, 1, 128);
		segmentsY = Mathf.Clamp(segmentsY, 1, 128);
		surfaceOffset = Mathf.Max(0f, surfaceOffset);
		raycastHeight = Mathf.Max(0.01f, raycastHeight);
		raycastDistance = Mathf.Max(0.01f, raycastDistance);
		maxNormalAngle = Mathf.Clamp(maxNormalAngle, 0f, 180f);
		navMeshSampleDistance = Mathf.Max(0.01f, navMeshSampleDistance);
		normalSmoothIterations = Mathf.Clamp(normalSmoothIterations, 0, 5);
		lifetime = Mathf.Max(0.0001f, lifetime);
		if (sizeOverLifetime == null)
		{
			sizeOverLifetime = HODOBLLNALI();
		}
		if (colorOverLifetime == null)
		{
			colorOverLifetime = DGKLKDNGGDE();
		}
		if (string.IsNullOrEmpty(colorPropertyName))
		{
			colorPropertyName = "_FixColor";
		}
		if (!Application.isPlaying && editorLivePreview && isActiveAndEnabled)
		{
			NJPPBCJBHCG();
			MLBMFFOLOEK(KOIOGLNOFPH: true);
		}
	}

	private void MLGMAIAEAEB(int BJGKMFKJAGG, int IGLMCBLHGAB, int BBNJNCPKOOC, bool[] KDHMFJEPJAP, Vector3[] OGNKOHDOJLK, int[] IGAIOFCCAMM, ref int IHNABADJEPH)
	{
		if ((missingHitMode != HKNPFKDKFAD.DropTriangles || (KDHMFJEPJAP[BJGKMFKJAGG] && KDHMFJEPJAP[IGLMCBLHGAB] && KDHMFJEPJAP[BBNJNCPKOOC])) && (!(maxNormalAngle < 180f) || (!(Vector3.Angle(OGNKOHDOJLK[BJGKMFKJAGG], OGNKOHDOJLK[IGLMCBLHGAB]) > maxNormalAngle) && !(Vector3.Angle(OGNKOHDOJLK[IGLMCBLHGAB], OGNKOHDOJLK[BBNJNCPKOOC]) > maxNormalAngle) && !(Vector3.Angle(OGNKOHDOJLK[BJGKMFKJAGG], OGNKOHDOJLK[BBNJNCPKOOC]) > maxNormalAngle))))
		{
			IGAIOFCCAMM[IHNABADJEPH++] = BJGKMFKJAGG;
			IGAIOFCCAMM[IHNABADJEPH++] = IGLMCBLHGAB;
			IGAIOFCCAMM[IHNABADJEPH++] = BBNJNCPKOOC;
		}
	}

	private Vector3 FPNIGPBDPHJ(Vector3 AJNCEMBEEIH)
	{
		Vector3 vector = transform.InverseTransformDirection(AJNCEMBEEIH);
		if (vector.sqrMagnitude < 1E-06f)
		{
			return Vector3.up;
		}
		return vector.normalized;
	}

	public void IOKBKPDBFIN()
	{
		EGBDFPCGHEB = BCMGDIICFKD();
		OKMFLHOILGP = -1f;
		NFMCIOHDFAG = false;
		MLBMFFOLOEK(KOIOGLNOFPH: true);
	}
}
