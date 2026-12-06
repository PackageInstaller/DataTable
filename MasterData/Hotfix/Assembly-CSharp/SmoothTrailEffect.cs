using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

[ExecuteInEditMode]
public class SmoothTrailEffect : MonoBehaviour
{
	public enum CIAAKEPHDNH
	{
		Stretch,
		Tile,
		Still
	}

	public enum BOJPDMNHBBA
	{
		View,
		Local
	}

	public struct JGLHEGMHEEB
	{
		public Vector3 OPADFCOKLIM;

		public Vector3 BIMLBBMNGDF;

		public Vector3 OKNEOPAPHGO;

		public Vector3 EDMLKCMJGCP;

		public Color DEMILDDLMBN;

		public float FGCMPAFPBJP;

		public float DJOAFNOHCAF;

		private static float OKIEPLENENN(float IDFFHLDMBCL, float DHJCDCCAMOA, float MMDAOCFNNBE, float GLNHIDAOGFN, float GIANBBJADPH)
		{
			//IL_0041: Invalid comparison between F4 and I4
			//IL_0022: Invalid comparison between Unknown and I4
			if ((int)/*Error near IL_0005: Stack underflow*/ == 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000a: Stack underflow*/ <= /*Error near IL_000a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000e: Stack underflow*/ >= /*Error near IL_000a: ldarga 26 (out-of-bounds)*/)
			{
				if (/*Error near IL_0010: Stack underflow*/ >= /*Error near IL_0010: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0012: Stack underflow*/ >= /*Error near IL_0012: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0014: Stack underflow*/ >= /*Error near IL_0014: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0016: Stack underflow*/ < /*Error near IL_0016: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_001b: Stack underflow*/ <= /*Error near IL_001b: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_001d: Stack underflow*/ != /*Error near IL_001d: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_001f: Stack underflow*/ >= /*Error near IL_001f: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0021: Stack underflow*/ <= /*Error near IL_0021: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0024: Stack underflow*/ > -1)
				{
					/*Error: Invalid branch target*/;
				}
				_ = ((IntPtr[])/*Error near IL_0025: Stack underflow*/)[/*Error near IL_0025: Stack underflow*/];
				/*Error near IL_0025: Not a type handle*/;
			}
			if ((float)(long)(ulong)/*Error near IL_003f: Stack underflow*/ >= -1f)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0043: Metadata token must be either a methoddef, memberref or methodspec*/;
		}

		private static Vector3 JHMGEFCAJGP(Vector3 IDFFHLDMBCL, Vector3 DHJCDCCAMOA, Vector3 MMDAOCFNNBE, Vector3 GLNHIDAOGFN, float GIANBBJADPH)
		{
			return new Vector3(OKIEPLENENN(IDFFHLDMBCL.get_Item(0), DHJCDCCAMOA.get_Item(0), MMDAOCFNNBE.get_Item(0), GLNHIDAOGFN.get_Item(0), GIANBBJADPH), OKIEPLENENN(IDFFHLDMBCL.get_Item(1), DHJCDCCAMOA.get_Item(1), MMDAOCFNNBE.get_Item(1), GLNHIDAOGFN.get_Item(1), GIANBBJADPH), OKIEPLENENN(IDFFHLDMBCL.get_Item(2), DHJCDCCAMOA.get_Item(2), MMDAOCFNNBE.get_Item(2), GLNHIDAOGFN.get_Item(2), GIANBBJADPH));
		}

		private static Color DADNHOAGIAB(Color IDFFHLDMBCL, Color DHJCDCCAMOA, Color MMDAOCFNNBE, Color GLNHIDAOGFN, float GIANBBJADPH)
		{
			return new Color(OKIEPLENENN(IDFFHLDMBCL.get_Item(0), DHJCDCCAMOA.get_Item(0), MMDAOCFNNBE.get_Item(0), GLNHIDAOGFN.get_Item(0), GIANBBJADPH), OKIEPLENENN(IDFFHLDMBCL.get_Item(1), DHJCDCCAMOA.get_Item(1), MMDAOCFNNBE.get_Item(1), GLNHIDAOGFN.get_Item(1), GIANBBJADPH), OKIEPLENENN(IDFFHLDMBCL.get_Item(2), DHJCDCCAMOA.get_Item(2), MMDAOCFNNBE.get_Item(2), GLNHIDAOGFN.get_Item(2), GIANBBJADPH), OKIEPLENENN(IDFFHLDMBCL.get_Item(3), DHJCDCCAMOA.get_Item(3), MMDAOCFNNBE.get_Item(3), GLNHIDAOGFN.get_Item(3), GIANBBJADPH));
		}

		public static JGLHEGMHEEB EAMEOAILMGL(JGLHEGMHEEB ACCGGGPIHAM, JGLHEGMHEEB FMDHHEJLPML, JGLHEGMHEEB EPCMFJADIGC, JGLHEGMHEEB GLMFLEDLPEK, float GIANBBJADPH)
		{
			return new JGLHEGMHEEB(JHMGEFCAJGP(ACCGGGPIHAM.OPADFCOKLIM, FMDHHEJLPML.OPADFCOKLIM, EPCMFJADIGC.OPADFCOKLIM, GLMFLEDLPEK.OPADFCOKLIM, GIANBBJADPH), JHMGEFCAJGP(ACCGGGPIHAM.BIMLBBMNGDF, FMDHHEJLPML.BIMLBBMNGDF, EPCMFJADIGC.BIMLBBMNGDF, GLMFLEDLPEK.BIMLBBMNGDF, GIANBBJADPH), JHMGEFCAJGP(ACCGGGPIHAM.OKNEOPAPHGO, FMDHHEJLPML.OKNEOPAPHGO, EPCMFJADIGC.OKNEOPAPHGO, GLMFLEDLPEK.OKNEOPAPHGO, GIANBBJADPH), JHMGEFCAJGP(ACCGGGPIHAM.EDMLKCMJGCP, FMDHHEJLPML.EDMLKCMJGCP, EPCMFJADIGC.EDMLKCMJGCP, GLMFLEDLPEK.EDMLKCMJGCP, GIANBBJADPH), DADNHOAGIAB(ACCGGGPIHAM.DEMILDDLMBN, FMDHHEJLPML.DEMILDDLMBN, EPCMFJADIGC.DEMILDDLMBN, GLMFLEDLPEK.DEMILDDLMBN, GIANBBJADPH), OKIEPLENENN(ACCGGGPIHAM.FGCMPAFPBJP, FMDHHEJLPML.FGCMPAFPBJP, EPCMFJADIGC.FGCMPAFPBJP, GLMFLEDLPEK.FGCMPAFPBJP, GIANBBJADPH), OKIEPLENENN(ACCGGGPIHAM.DJOAFNOHCAF, FMDHHEJLPML.DJOAFNOHCAF, EPCMFJADIGC.DJOAFNOHCAF, GLMFLEDLPEK.DJOAFNOHCAF, GIANBBJADPH));
		}

		[SpecialName]
		public static JGLHEGMHEEB LIPKFHHPDOF(JGLHEGMHEEB DHJCDCCAMOA, JGLHEGMHEEB MMDAOCFNNBE)
		{
			return new JGLHEGMHEEB(DHJCDCCAMOA.OPADFCOKLIM - MMDAOCFNNBE.OPADFCOKLIM, DHJCDCCAMOA.BIMLBBMNGDF - MMDAOCFNNBE.BIMLBBMNGDF, DHJCDCCAMOA.OKNEOPAPHGO - MMDAOCFNNBE.OKNEOPAPHGO, DHJCDCCAMOA.EDMLKCMJGCP - MMDAOCFNNBE.EDMLKCMJGCP, DHJCDCCAMOA.DEMILDDLMBN - MMDAOCFNNBE.DEMILDDLMBN, DHJCDCCAMOA.FGCMPAFPBJP - MMDAOCFNNBE.FGCMPAFPBJP, DHJCDCCAMOA.DJOAFNOHCAF - MMDAOCFNNBE.DJOAFNOHCAF);
		}

		public JGLHEGMHEEB(Vector3 OPADFCOKLIM, Vector3 BIMLBBMNGDF, Vector3 OKNEOPAPHGO, Vector3 EDMLKCMJGCP, Color DEMILDDLMBN, float FGCMPAFPBJP, float IIHOOPNILOB)
		{
			this.OPADFCOKLIM = OPADFCOKLIM;
			this.BIMLBBMNGDF = BIMLBBMNGDF;
			this.OKNEOPAPHGO = OKNEOPAPHGO;
			this.EDMLKCMJGCP = EDMLKCMJGCP;
			this.DEMILDDLMBN = DEMILDDLMBN;
			this.FGCMPAFPBJP = FGCMPAFPBJP;
			DJOAFNOHCAF = IIHOOPNILOB;
		}

		[SpecialName]
		public static JGLHEGMHEEB PFGINIDOEPH(JGLHEGMHEEB DHJCDCCAMOA, JGLHEGMHEEB MMDAOCFNNBE)
		{
			return new JGLHEGMHEEB(DHJCDCCAMOA.OPADFCOKLIM + MMDAOCFNNBE.OPADFCOKLIM, DHJCDCCAMOA.BIMLBBMNGDF + MMDAOCFNNBE.BIMLBBMNGDF, DHJCDCCAMOA.OKNEOPAPHGO + MMDAOCFNNBE.OKNEOPAPHGO, DHJCDCCAMOA.EDMLKCMJGCP + MMDAOCFNNBE.EDMLKCMJGCP, DHJCDCCAMOA.DEMILDDLMBN + MMDAOCFNNBE.DEMILDDLMBN, DHJCDCCAMOA.FGCMPAFPBJP + MMDAOCFNNBE.FGCMPAFPBJP, DHJCDCCAMOA.DJOAFNOHCAF + MMDAOCFNNBE.DJOAFNOHCAF);
		}
	}

	[Tooltip("How to align the trail geometry: facing the camera (view) of using the transform's rotation (local).")]
	public BOJPDMNHBBA alignment;

	[Tooltip("Amount of smoothing iterations applied to the trail shape.")]
	[Range(1f, 8f)]
	public int smoothness = 2;

	[Tooltip("Initial width of trail points when they are first spawned.")]
	[Header("Width")]
	public float initialWidth = 1f;

	[Tooltip("How the width of the curve evolves with its length. The horizontal axis is normalized length (in the [0,1] range) and the vertical axis is a width multiplier.")]
	public AnimationCurve widthOverLength = AnimationCurve.Linear(0f, 1f, 0f, 1f);

	[Tooltip("How the width of the curve evolves with its lifetime. The horizontal axis is normalized lifetime (in the [0,1] range) and the vertical axis is a width multiplier.")]
	public AnimationCurve widthOverLifetime = AnimationCurve.Linear(0f, 1f, 0f, 1f);

	[ColorUsage(true, true)]
	[Tooltip("Initial color of trail points when they are first spawned.")]
	[Header("Color")]
	public Color initialColor = Color.white;

	[Tooltip("How vertex color evolves over the trail's length.")]
	public Gradient colorOverLength = new Gradient();

	[Tooltip("How vertex color evolves over the trail's lifetime.")]
	public Gradient colorOverLifetime = new Gradient();

	public Gradient colorOverUniformedTime = new Gradient();

	[Range(0.1f, 5f)]
	[Tooltip("Minimum amount of time (in seconds) that must pass before spawning a new point.")]
	[Header("Emission")]
	public float timeInterval = 0.5f;

	[Range(0.5f, 20f)]
	[Tooltip("Minimum distance (in meters) that must be left between consecutive points in the trail.")]
	public float minDistance = 2f;

	[Tooltip("Duration of the trail (in seconds).")]
	public float lifeSpan = 2f;

	[Tooltip("Toggles trail physics.")]
	public bool enablePhysics;

	[Tooltip("Initial velocity of trail points when they are first spawned.")]
	public Vector3 initialVelocity = Vector3.down;

	[Header("Rendering")]
	public Material[] materials = new Material[1];

	[Tooltip("How to apply the texture over the trail: stretch it all over its length, or tile it.")]
	public CIAAKEPHDNH textureMode = CIAAKEPHDNH.Still;

	[Tooltip("When the texture mode is set to 'Tile', defines the width of each tile.")]
	public float uvFactor = 1f;

	[Tooltip("When the texture mode is set to 'Still', defines the length of the uv.")]
	public float stillUvFactor = 10f;

	[HideInInspector]
	public List<JGLHEGMHEEB> points = new List<JGLHEGMHEEB>();

	public List<JGLHEGMHEEB> renderablePoints = new List<JGLHEGMHEEB>();

	private Mesh EMNFGAOPABH;

	private Vector3 BIMLBBMNGDF = Vector3.zero;

	private Vector3 CGLDGJDMOBJ;

	private float JIFBPHGAAPC;

	private List<Vector3> JDEPPHKMMHG = new List<Vector3>();

	private List<Vector3> OGNKOHDOJLK = new List<Vector3>();

	private List<Vector4> KADEMHEGEMI = new List<Vector4>();

	private List<Vector2> KBNNPDPJIGB = new List<Vector2>();

	private List<Color> OGPCADJMNHC = new List<Color>();

	private List<int> PIAHCADMAKO = new List<int>();

	private const float BHLKFAOFBKK = 1E-05f;

	private float NOINMHMPKMJ
	{
		get
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xB1*/;
		}
	}

	private float BKFMGFEAJKJ => Time.fixedDeltaTime;

	public Mesh BANPDINOBFF => EMNFGAOPABH;

	private void OnDisable()
	{
		UnityEngine.Object.DestroyImmediate(EMNFGAOPABH);
		points.Clear();
		JDEPPHKMMHG.Clear();
		OGNKOHDOJLK.Clear();
		KADEMHEGEMI.Clear();
		KBNNPDPJIGB.Clear();
		OGPCADJMNHC.Clear();
		PIAHCADMAKO.Clear();
		renderablePoints.Clear();
		RenderPipelineManager.beginCameraRendering -= LAHJJDEGGDI;
	}

	private void JFMGPFNJNBK()
	{
		EMNFGAOPABH.Clear();
		JDEPPHKMMHG.Clear();
		OGNKOHDOJLK.Clear();
		KADEMHEGEMI.Clear();
		KBNNPDPJIGB.Clear();
		OGPCADJMNHC.Clear();
		PIAHCADMAKO.Clear();
	}

	private void HICDILFEHGG()
	{
		EMNFGAOPABH.SetVertices(JDEPPHKMMHG);
		EMNFGAOPABH.SetNormals(OGNKOHDOJLK);
		EMNFGAOPABH.SetTangents(KADEMHEGEMI);
		EMNFGAOPABH.SetColors(OGPCADJMNHC);
		EMNFGAOPABH.SetUVs(0, KBNNPDPJIGB);
		EMNFGAOPABH.SetTriangles(PIAHCADMAKO, 0, calculateBounds: false);
	}

	private void KBJBMBDANJP()
	{
		for (int num = points.Count - 1; num >= 0; num--)
		{
			JGLHEGMHEEB value = points.get_Item(num);
			value.DJOAFNOHCAF -= NOINMHMPKMJ;
			points.set_Item(num, value);
			if (value.DJOAFNOHCAF <= 0f)
			{
				if (smoothness <= 1)
				{
					points.RemoveAt(num);
				}
				else if (points.get_Item(Mathf.Min(num + 1, points.Count - 1)).DJOAFNOHCAF <= 0f && points.get_Item(Mathf.Min(num + 2, points.Count - 1)).DJOAFNOHCAF <= 0f)
				{
					points.RemoveAt(num);
				}
			}
		}
	}

	private void EGBIPBMLGHP(float NMFMILGOHBM)
	{
		for (int i = 0; i < points.Count; i++)
		{
			JGLHEGMHEEB value = points.get_Item(i);
			value.OPADFCOKLIM += value.BIMLBBMNGDF * NMFMILGOHBM;
			points.set_Item(i, value);
		}
	}

	private List<JGLHEGMHEEB> ODJFAOLLGLO(int CONEILLICCH, int JCECOLIPJCB)
	{
		renderablePoints.Clear();
		if (smoothness <= 1)
		{
			for (int i = CONEILLICCH; i <= JCECOLIPJCB; i++)
			{
				renderablePoints.Add(points.get_Item(i));
			}
			return renderablePoints;
		}
		float num = 1E-05f;
		float num2 = 1f / (float)smoothness;
		int num3 = smoothness;
		for (int j = CONEILLICCH; j < JCECOLIPJCB; j++)
		{
			JGLHEGMHEEB aCCGGGPIHAM = ((j == CONEILLICCH) ? JGLHEGMHEEB.PFGINIDOEPH(points.get_Item(CONEILLICCH), JGLHEGMHEEB.LIPKFHHPDOF(points.get_Item(CONEILLICCH), points.get_Item(j + 1))) : points.get_Item(j - 1));
			JGLHEGMHEEB gLMFLEDLPEK = ((j == JCECOLIPJCB - 1) ? JGLHEGMHEEB.PFGINIDOEPH(points.get_Item(JCECOLIPJCB), JGLHEGMHEEB.LIPKFHHPDOF(points.get_Item(JCECOLIPJCB), points.get_Item(JCECOLIPJCB - 1))) : points.get_Item(j + 2));
			num = Vector3.Distance(points.get_Item(j + 1).OPADFCOKLIM, points.get_Item(j).OPADFCOKLIM);
			num3 = Mathf.Min(smoothness, Mathf.FloorToInt((float)smoothness * num / minDistance));
			if (!(num > 1E-05f))
			{
				continue;
			}
			for (int k = 0; k < num3; k++)
			{
				float gIANBBJADPH = (float)k * num2;
				JGLHEGMHEEB item = JGLHEGMHEEB.EAMEOAILMGL(aCCGGGPIHAM, points.get_Item(j), points.get_Item(j + 1), gLMFLEDLPEK, gIANBBJADPH);
				if (item.DJOAFNOHCAF > 0f)
				{
					renderablePoints.Add(item);
				}
			}
		}
		if (points.get_Item(JCECOLIPJCB).DJOAFNOHCAF > 0f)
		{
			renderablePoints.Add(points.get_Item(JCECOLIPJCB));
		}
		return renderablePoints;
	}

	private void KENJJKNMBKF(Camera FIDKFDAAMKD)
	{
		for (int i = 0; i < materials.Length; i++)
		{
			Graphics.DrawMesh(EMNFGAOPABH, Matrix4x4.identity, materials[i], gameObject.layer, null, 0, null);
		}
	}

	private void LateUpdate()
	{
		JOJLPGFJHNP();
		IMOBLOPEAJM();
		KBJBMBDANJP();
	}

	private void OnEnable()
	{
		points.Clear();
		JDEPPHKMMHG.Clear();
		OGNKOHDOJLK.Clear();
		KADEMHEGEMI.Clear();
		KBNNPDPJIGB.Clear();
		OGPCADJMNHC.Clear();
		PIAHCADMAKO.Clear();
		renderablePoints.Clear();
		EMNFGAOPABH = new Mesh();
		EMNFGAOPABH.name = "trailMesh1";
		EMNFGAOPABH.MarkDynamic();
		CGLDGJDMOBJ = transform.position;
		RenderPipelineManager.beginCameraRendering += LAHJJDEGGDI;
	}

	private void LAHJJDEGGDI(ScriptableRenderContext LBAGFFMFJLC, Camera FIDKFDAAMKD)
	{
		JFMGPFNJNBK();
		if (points.Count > 0)
		{
			KIEEPFELLDP(0, points.Count - 1, FIDKFDAAMKD.transform.position);
		}
		HICDILFEHGG();
		KENJJKNMBKF(FIDKFDAAMKD);
	}

	private void FixedUpdate()
	{
		if (enablePhysics)
		{
			EGBIPBMLGHP(BKFMGFEAJKJ);
		}
	}

	private void JOJLPGFJHNP()
	{
		JIFBPHGAAPC += NOINMHMPKMJ;
		if (points.Count <= 3)
		{
			DHECMBJEAFC(transform.position);
		}
		if (JIFBPHGAAPC >= timeInterval && (points.Count <= 1 || Vector3.Distance(transform.position, points.get_Item(points.Count - 2).OPADFCOKLIM) >= minDistance))
		{
			DHECMBJEAFC(transform.position);
			JIFBPHGAAPC = 0f;
		}
	}

	private void IMOBLOPEAJM()
	{
		if (points.Count > 0)
		{
			JGLHEGMHEEB value = points.get_Item(points.Count - 1);
			value.OPADFCOKLIM = transform.position;
			value.EDMLKCMJGCP = transform.forward;
			value.OKNEOPAPHGO = transform.right;
			points.set_Item(points.Count - 1, value);
		}
	}

	private void KIEEPFELLDP(int CONEILLICCH, int JCECOLIPJCB, Vector3 AJBFGFOCINB)
	{
		List<JGLHEGMHEEB> list = ODJFAOLLGLO(CONEILLICCH, JCECOLIPJCB);
		if (list.Count <= 1)
		{
			return;
		}
		int item = 1;
		int item2 = 0;
		float num = Mathf.Max(MFICBNADEAG(list), 1E-05f);
		float num2 = 0f;
		float time = Mathf.Clamp01(1f - list.get_Item(list.Count - 1).DJOAFNOHCAF / (lifeSpan + 1E-05f));
		float num3 = ((textureMode == CIAAKEPHDNH.Stretch) ? 0f : ((0f - uvFactor) * num));
		_ = Vector4.zero;
		Vector2 zero = Vector2.zero;
		float num4 = 0f;
		for (int num5 = list.Count - 1; num5 >= 0; num5--)
		{
			int index = Mathf.Max(num5 - 1, 0);
			int index2 = Mathf.Min(num5 + 1, list.Count - 1);
			Vector3 vector = list.get_Item(num5).OPADFCOKLIM - list.get_Item(index2).OPADFCOKLIM;
			Vector3 vector2 = list.get_Item(index).OPADFCOKLIM - list.get_Item(num5).OPADFCOKLIM;
			float time2 = Mathf.Clamp01(1f - list.get_Item(num5).DJOAFNOHCAF / (lifeSpan + 1E-05f));
			num4 = vector.magnitude;
			num2 += num4;
			float num6 = num2 / num;
			vector.Normalize();
			vector2.Normalize();
			Color item3 = list.get_Item(num5).DEMILDDLMBN * colorOverLifetime.Evaluate(time2) * colorOverLength.Evaluate(num6) * colorOverUniformedTime.Evaluate(time);
			OGPCADJMNHC.Add(item3);
			OGPCADJMNHC.Add(item3);
			float num7 = list.get_Item(num5).FGCMPAFPBJP * widthOverLifetime.Evaluate(time2) * widthOverLength.Evaluate(num6);
			Vector3 lhs = ((alignment == BOJPDMNHBBA.Local) ? list.get_Item(num5).OKNEOPAPHGO : (vector + vector2));
			lhs.Normalize();
			Vector3 vector3 = ((alignment == BOJPDMNHBBA.Local) ? list.get_Item(num5).EDMLKCMJGCP : (AJBFGFOCINB - list.get_Item(num5).OPADFCOKLIM));
			vector3.Normalize();
			Vector3 vector4 = Vector3.Cross(lhs, vector3);
			vector4.Normalize();
			JDEPPHKMMHG.Add(list.get_Item(num5).OPADFCOKLIM + vector4 * num7);
			JDEPPHKMMHG.Add(list.get_Item(num5).OPADFCOKLIM - vector4 * num7);
			OGNKOHDOJLK.Add(vector3);
			OGNKOHDOJLK.Add(vector3);
			if (num5 <= list.Count - 1)
			{
				int num8 = JDEPPHKMMHG.Count - 1;
				PIAHCADMAKO.Add(num8);
				PIAHCADMAKO.Add(item);
				PIAHCADMAKO.Add(item2);
				PIAHCADMAKO.Add(item2);
				PIAHCADMAKO.Add(num8 - 1);
				PIAHCADMAKO.Add(num8);
			}
			item = JDEPPHKMMHG.Count - 1;
			item2 = JDEPPHKMMHG.Count - 2;
			num3 = ((textureMode == CIAAKEPHDNH.Still) ? ((0f - num2) * 0.01f / stillUvFactor) : ((0f - uvFactor) * ((textureMode == CIAAKEPHDNH.Stretch) ? num6 : ((num - num2) / initialWidth))));
			zero.Set(num3, 0f);
			KBNNPDPJIGB.Add(zero);
			zero.Set(num3, 1f);
			KBNNPDPJIGB.Add(zero);
		}
	}

	private float MFICBNADEAG(List<JGLHEGMHEEB> CHKEBPHDCHL)
	{
		float num = 0f;
		for (int i = 0; i < CHKEBPHDCHL.Count - 1; i++)
		{
			num += Vector3.Distance(CHKEBPHDCHL.get_Item(i).OPADFCOKLIM, CHKEBPHDCHL.get_Item(i + 1).OPADFCOKLIM);
		}
		return num;
	}

	private void DHECMBJEAFC(Vector3 OPADFCOKLIM)
	{
		points.Add(new JGLHEGMHEEB(OPADFCOKLIM, initialVelocity, transform.right, transform.forward, initialColor, initialWidth, lifeSpan));
	}
}
