using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace GF2.Battle.Mono;

public class EffectGridBorderDiffuse : MonoBehaviour
{
	public Material BorderMaterial;

	[Range(512f, 2048f)]
	public uint MaxCount = 512u;

	public float ExistDuration;

	public float FadeOutDuration = 2f;

	public float MoveVelocity = 1f;

	public float ScalingVelocity = 1f;

	public float Delay;

	public float GenStep = 0.9f;

	public float RandomSizeY = 0.2f;

	public Vector2 SizeStart = new Vector2(0.05f, 0.8f);

	public Vector2 SizeEnd = new Vector2(0.05f, 1.8f);

	private Vector3[] JDEPPHKMMHG;

	private Vector3[] OGNKOHDOJLK;

	private Vector4[] KADEMHEGEMI;

	private Color32[] FCCBAOGFLFI;

	private Vector2[] KBNNPDPJIGB;

	private int[] IGAIOFCCAMM;

	private Mesh CEMFPDKCEDH;

	private MeshRenderer DILPHDJAIMG;

	private MeshFilter MODJLNFBHEH;

	private float CMANIEMGKEC;

	private float BDDPNCGIGON;

	private uint OIDMOKHJCII = 3u;

	private MFGBINOCOIJ NCPJIIPKDGL;

	private bool EGIPHAPNDMJ;

	private readonly List<KBIMNEICMLE> DLBJDKIIEFA = new List<KBIMNEICMLE>();

	private readonly List<KBIMNEICMLE> DMIELJNMGMH = new List<KBIMNEICMLE>();

	private float IKEGBONMALO;

	private float KLHOHMGCBAD => SizeStart.x / 2f;

	private void FIDKCDFJHIK()
	{
		if (NCPJIIPKDGL == MFGBINOCOIJ.None)
		{
			return;
		}
		if (NCPJIIPKDGL == MFGBINOCOIJ.Delay)
		{
			if (BDDPNCGIGON >= Delay)
			{
				BDDPNCGIGON = 0f;
				KMHJILIOLBC();
				NCPJIIPKDGL = MFGBINOCOIJ.Moving;
			}
		}
		else
		{
			if (NCPJIIPKDGL == MFGBINOCOIJ.Scaling)
			{
				return;
			}
			if (NCPJIIPKDGL == MFGBINOCOIJ.Moving)
			{
				foreach (KBIMNEICMLE item in DLBJDKIIEFA)
				{
					item.LIJIEFJIKDE(ScalingVelocity);
					item.EBNDJMBIOIJ(MoveVelocity, GenStep, out var FNDJIABMFLB);
					if (FNDJIABMFLB)
					{
						EGFHOODKONG(item);
					}
				}
				foreach (KBIMNEICMLE item2 in DMIELJNMGMH)
				{
					item2.LIJIEFJIKDE(ScalingVelocity);
					item2.EBNDJMBIOIJ(MoveVelocity, GenStep, out var _);
				}
				if (CMANIEMGKEC - Delay >= ExistDuration)
				{
					NCPJIIPKDGL = MFGBINOCOIJ.FadeOut;
				}
			}
			else if (NCPJIIPKDGL == MFGBINOCOIJ.FadeOut)
			{
				foreach (KBIMNEICMLE item3 in DLBJDKIIEFA)
				{
					item3.KOGPBNFAJAA(FadeOutDuration);
				}
				foreach (KBIMNEICMLE item4 in DMIELJNMGMH)
				{
					item4.KOGPBNFAJAA(FadeOutDuration);
				}
				if (CMANIEMGKEC > IKEGBONMALO)
				{
					NCPJIIPKDGL = MFGBINOCOIJ.Dead;
				}
			}
			else if (NCPJIIPKDGL == MFGBINOCOIJ.Dead)
			{
				gameObject.SetActive(value: false);
				NCPJIIPKDGL = MFGBINOCOIJ.None;
			}
		}
	}

	private void KLAGEBHDNLL()
	{
		CMANIEMGKEC += Time.deltaTime;
		BDDPNCGIGON += Time.deltaTime;
	}

	private void EBPMCGJPGAB(int JFDBEBMJNEE, Vector3 HIBJHKBGELE, Vector2 PDBBCKHONID)
	{
		JDEPPHKMMHG[JFDBEBMJNEE * 4] = new Vector3(HIBJHKBGELE.x, HIBJHKBGELE.y, HIBJHKBGELE.z + KLHOHMGCBAD);
		JDEPPHKMMHG[JFDBEBMJNEE * 4 + 1] = new Vector3(HIBJHKBGELE.x + PDBBCKHONID.y, HIBJHKBGELE.y, HIBJHKBGELE.z + KLHOHMGCBAD);
		JDEPPHKMMHG[JFDBEBMJNEE * 4 + 2] = new Vector3(HIBJHKBGELE.x, HIBJHKBGELE.y, HIBJHKBGELE.z - KLHOHMGCBAD);
		JDEPPHKMMHG[JFDBEBMJNEE * 4 + 3] = new Vector3(HIBJHKBGELE.x + PDBBCKHONID.y, HIBJHKBGELE.y, HIBJHKBGELE.z - KLHOHMGCBAD);
	}

	private bool OECMEJFDOCG()
	{
		return CMANIEMGKEC >= IKEGBONMALO;
	}

	private void KALBIFDHMFC(int JFDBEBMJNEE, Vector3 HIBJHKBGELE, Vector2 PDBBCKHONID)
	{
		JDEPPHKMMHG[JFDBEBMJNEE * 4] = new Vector3(HIBJHKBGELE.x, HIBJHKBGELE.y, HIBJHKBGELE.z - KLHOHMGCBAD);
		JDEPPHKMMHG[JFDBEBMJNEE * 4 + 1] = new Vector3(HIBJHKBGELE.x - PDBBCKHONID.y, HIBJHKBGELE.y, HIBJHKBGELE.z - KLHOHMGCBAD);
		JDEPPHKMMHG[JFDBEBMJNEE * 4 + 2] = new Vector3(HIBJHKBGELE.x, HIBJHKBGELE.y, HIBJHKBGELE.z + KLHOHMGCBAD);
		JDEPPHKMMHG[JFDBEBMJNEE * 4 + 3] = new Vector3(HIBJHKBGELE.x - PDBBCKHONID.y, HIBJHKBGELE.y, HIBJHKBGELE.z + KLHOHMGCBAD);
	}

	private void Awake()
	{
		if (!EGIPHAPNDMJ)
		{
			LPGHBBNLIFA();
		}
	}

	private void DNOAHDPHNEA()
	{
		CEMFPDKCEDH.vertices = JDEPPHKMMHG;
		CEMFPDKCEDH.normals = OGNKOHDOJLK;
		CEMFPDKCEDH.triangles = IGAIOFCCAMM;
		CEMFPDKCEDH.colors32 = FCCBAOGFLFI;
		CEMFPDKCEDH.uv = KBNNPDPJIGB;
	}

	private Vector2 MGLGHOAKHHJ(Vector2 MBMBOLIAIJP)
	{
		return new Vector2(MBMBOLIAIJP.x, MBMBOLIAIJP.y + Random.Range(0f - RandomSizeY, RandomSizeY));
	}

	public void FILHJCMCBOP()
	{
		KLAGEBHDNLL();
		FIDKCDFJHIK();
		if (NCPJIIPKDGL != MFGBINOCOIJ.None && NCPJIIPKDGL != MFGBINOCOIJ.Delay)
		{
			KAEMKDAJCGF();
			DNOAHDPHNEA();
		}
	}

	private void KMHJILIOLBC()
	{
		Vector3 localPosition = transform.localPosition;
		DLBJDKIIEFA.Add(new KBIMNEICMLE(0, 0f, Vector3.forward, localPosition, MGLGHOAKHHJ(SizeStart), MGLGHOAKHHJ(SizeEnd)));
		DLBJDKIIEFA.Add(new KBIMNEICMLE(1, 0f, Vector3.back, localPosition, MGLGHOAKHHJ(SizeStart), MGLGHOAKHHJ(SizeEnd)));
		DLBJDKIIEFA.Add(new KBIMNEICMLE(2, 0f, Vector3.left, localPosition, MGLGHOAKHHJ(SizeStart), MGLGHOAKHHJ(SizeEnd)));
		DLBJDKIIEFA.Add(new KBIMNEICMLE(3, 0f, Vector3.right, localPosition, MGLGHOAKHHJ(SizeStart), MGLGHOAKHHJ(SizeEnd)));
		KAEMKDAJCGF();
		DNOAHDPHNEA();
	}

	private void LPGHBBNLIFA()
	{
		IKEGBONMALO = ExistDuration + FadeOutDuration;
		DILPHDJAIMG = gameObject.AddComponent<MeshRenderer>();
		CEMFPDKCEDH = new Mesh();
		CEMFPDKCEDH.MarkDynamic();
		MODJLNFBHEH = gameObject.AddComponent<MeshFilter>();
		MODJLNFBHEH.sharedMesh = CEMFPDKCEDH;
		JDEPPHKMMHG = new Vector3[MaxCount * 4];
		OGNKOHDOJLK = new Vector3[MaxCount * 4];
		KADEMHEGEMI = new Vector4[MaxCount * 4];
		FCCBAOGFLFI = new Color32[MaxCount * 4];
		KBNNPDPJIGB = new Vector2[MaxCount * 4];
		IGAIOFCCAMM = new int[MaxCount * 6];
		DILPHDJAIMG.shadowCastingMode = ShadowCastingMode.Off;
		DILPHDJAIMG.receiveShadows = false;
		DILPHDJAIMG.material = BorderMaterial;
		DILPHDJAIMG.lightProbeUsage = LightProbeUsage.Off;
		NCPJIIPKDGL = MFGBINOCOIJ.Delay;
	}

	private void JJLLMNDCMBD(int JFDBEBMJNEE, Vector3 HIBJHKBGELE, Vector2 PDBBCKHONID)
	{
		JDEPPHKMMHG[JFDBEBMJNEE * 4] = new Vector3(HIBJHKBGELE.x - KLHOHMGCBAD, HIBJHKBGELE.y, HIBJHKBGELE.z);
		JDEPPHKMMHG[JFDBEBMJNEE * 4 + 1] = new Vector3(HIBJHKBGELE.x - KLHOHMGCBAD, HIBJHKBGELE.y, HIBJHKBGELE.z - PDBBCKHONID.y);
		JDEPPHKMMHG[JFDBEBMJNEE * 4 + 2] = new Vector3(HIBJHKBGELE.x + KLHOHMGCBAD, HIBJHKBGELE.y, HIBJHKBGELE.z);
		JDEPPHKMMHG[JFDBEBMJNEE * 4 + 3] = new Vector3(HIBJHKBGELE.x + KLHOHMGCBAD, HIBJHKBGELE.y, HIBJHKBGELE.z - PDBBCKHONID.y);
	}

	private void DPMHMMGJPMA(int JFDBEBMJNEE, Vector3 HIBJHKBGELE, Vector2 PDBBCKHONID)
	{
		JDEPPHKMMHG[JFDBEBMJNEE * 4] = new Vector3(HIBJHKBGELE.x - KLHOHMGCBAD, HIBJHKBGELE.y, HIBJHKBGELE.z);
		JDEPPHKMMHG[JFDBEBMJNEE * 4 + 1] = new Vector3(HIBJHKBGELE.x - KLHOHMGCBAD, HIBJHKBGELE.y, HIBJHKBGELE.z + PDBBCKHONID.y);
		JDEPPHKMMHG[JFDBEBMJNEE * 4 + 2] = new Vector3(HIBJHKBGELE.x + KLHOHMGCBAD, HIBJHKBGELE.y, HIBJHKBGELE.z);
		JDEPPHKMMHG[JFDBEBMJNEE * 4 + 3] = new Vector3(HIBJHKBGELE.x + KLHOHMGCBAD, HIBJHKBGELE.y, HIBJHKBGELE.z + PDBBCKHONID.y);
	}

	public void Reset()
	{
		DLBJDKIIEFA.Clear();
		DMIELJNMGMH.Clear();
		CEMFPDKCEDH.Clear();
		BDDPNCGIGON = (CMANIEMGKEC = 0f);
		OIDMOKHJCII = 3u;
		NCPJIIPKDGL = MFGBINOCOIJ.None;
		EGIPHAPNDMJ = false;
	}

	private void KAEMKDAJCGF()
	{
		foreach (KBIMNEICMLE item in DLBJDKIIEFA)
		{
			FEDJPICEIOL(item.JGHOMMNALCB, item.LNGNJEGJOAA, item.OCIPEFDNGOB, item.BMPKMJAHGJB, item.NLNIOFKGBOH);
		}
		foreach (KBIMNEICMLE item2 in DMIELJNMGMH)
		{
			FEDJPICEIOL(item2.JGHOMMNALCB, item2.LNGNJEGJOAA, item2.OCIPEFDNGOB, item2.BMPKMJAHGJB, item2.NLNIOFKGBOH);
		}
	}

	private void FEDJPICEIOL(int JFDBEBMJNEE, float BHCGKACPHII, Vector2 PDBBCKHONID, Vector3 HIBJHKBGELE, Vector3 MAFGBGEHLBJ)
	{
		if (MAFGBGEHLBJ.Equals(Vector3.forward))
		{
			DPMHMMGJPMA(JFDBEBMJNEE, HIBJHKBGELE, PDBBCKHONID);
		}
		else if (MAFGBGEHLBJ.Equals(Vector3.back))
		{
			JJLLMNDCMBD(JFDBEBMJNEE, HIBJHKBGELE, PDBBCKHONID);
		}
		else if (MAFGBGEHLBJ.Equals(Vector3.left))
		{
			KALBIFDHMFC(JFDBEBMJNEE, HIBJHKBGELE, PDBBCKHONID);
		}
		else if (MAFGBGEHLBJ.Equals(Vector3.right))
		{
			EBPMCGJPGAB(JFDBEBMJNEE, HIBJHKBGELE, PDBBCKHONID);
		}
		OGNKOHDOJLK[JFDBEBMJNEE * 4] = Vector3.up;
		OGNKOHDOJLK[JFDBEBMJNEE * 4 + 1] = Vector3.up;
		OGNKOHDOJLK[JFDBEBMJNEE * 4 + 2] = Vector3.up;
		OGNKOHDOJLK[JFDBEBMJNEE * 4 + 3] = Vector3.up;
		FCCBAOGFLFI[JFDBEBMJNEE * 4] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, (byte)(255f * BHCGKACPHII));
		FCCBAOGFLFI[JFDBEBMJNEE * 4 + 2] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, (byte)(255f * BHCGKACPHII));
		FCCBAOGFLFI[JFDBEBMJNEE * 4 + 1] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, (byte)(255f * BHCGKACPHII));
		FCCBAOGFLFI[JFDBEBMJNEE * 4 + 3] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, (byte)(255f * BHCGKACPHII));
		KBNNPDPJIGB[JFDBEBMJNEE * 4] = new Vector2(0f, 0f);
		KBNNPDPJIGB[JFDBEBMJNEE * 4 + 1] = new Vector2(0f, 1f);
		KBNNPDPJIGB[JFDBEBMJNEE * 4 + 2] = new Vector2(1f, 0f);
		KBNNPDPJIGB[JFDBEBMJNEE * 4 + 3] = new Vector2(1f, 1f);
		IGAIOFCCAMM[JFDBEBMJNEE * 6] = JFDBEBMJNEE * 4;
		IGAIOFCCAMM[JFDBEBMJNEE * 6 + 2] = JFDBEBMJNEE * 4 + 1;
		IGAIOFCCAMM[JFDBEBMJNEE * 6 + 1] = JFDBEBMJNEE * 4 + 2;
		IGAIOFCCAMM[JFDBEBMJNEE * 6 + 3] = JFDBEBMJNEE * 4 + 2;
		IGAIOFCCAMM[JFDBEBMJNEE * 6 + 5] = JFDBEBMJNEE * 4 + 1;
		IGAIOFCCAMM[JFDBEBMJNEE * 6 + 4] = JFDBEBMJNEE * 4 + 3;
	}

	private void EGFHOODKONG(KBIMNEICMLE JHEKIPFKPMP)
	{
		JHEKIPFKPMP.PLEIIOBPELL++;
		Vector3 vector = Vector3.Cross(JHEKIPFKPMP.NLNIOFKGBOH, Vector3.up);
		Vector3 vector2 = -vector;
		if (JHEKIPFKPMP.JGHOMMNALCB + OIDMOKHJCII * JHEKIPFKPMP.PLEIIOBPELL < MaxCount)
		{
			_ = transform.position;
			Vector3 oPADFCOKLIM = JHEKIPFKPMP.NLNIOFKGBOH * JHEKIPFKPMP.PLEIIOBPELL * GenStep;
			KBIMNEICMLE item = new KBIMNEICMLE((int)(JHEKIPFKPMP.JGHOMMNALCB + OIDMOKHJCII * JHEKIPFKPMP.PLEIIOBPELL + 1), 0f, vector.normalized, oPADFCOKLIM, MGLGHOAKHHJ(SizeStart), MGLGHOAKHHJ(SizeEnd));
			KBIMNEICMLE item2 = new KBIMNEICMLE((int)(JHEKIPFKPMP.JGHOMMNALCB + OIDMOKHJCII * JHEKIPFKPMP.PLEIIOBPELL + 2), 0f, vector2.normalized, oPADFCOKLIM, MGLGHOAKHHJ(SizeStart), MGLGHOAKHHJ(SizeEnd));
			DMIELJNMGMH.Add(item);
			DMIELJNMGMH.Add(item2);
			OIDMOKHJCII++;
		}
	}
}
