using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

namespace Ara;

[ExecuteInEditMode]
public class AraTrail : MonoBehaviour
{
	public enum BIOBMPEALAN
	{
		View,
		Velocity,
		Local
	}

	public enum HGDFBBJDCNE
	{
		OlderOnTop,
		NewerOnTop
	}

	public enum JGJAPHAAGPL
	{
		Normal,
		Unscaled
	}

	public enum NJJMDGFGFLF
	{
		Stretch,
		Tile,
		WorldTile
	}

	public struct PNMHHPIDFGB
	{
		public Vector3 OPADFCOKLIM;

		public Vector3 EDMLKCMJGCP;

		public Vector3 AKDEKOPIKHA;

		public Vector3 OKNEOPAPHGO;

		public Vector3 HHIHLEDDGOB(Vector3 FMEDHKKLLHF, Vector3 BHPEMGNPOCG)
		{
			Vector3 vector = BHPEMGNPOCG - OPADFCOKLIM;
			float num = Vector3.Dot(vector, vector);
			Vector3 vector2 = EDMLKCMJGCP - 2f / (num + 1E-05f) * Vector3.Dot(vector, EDMLKCMJGCP) * vector;
			Vector3 vector3 = OKNEOPAPHGO - 2f / (num + 1E-05f) * Vector3.Dot(vector, OKNEOPAPHGO) * vector;
			Vector3 vector4 = FMEDHKKLLHF - vector3;
			float num2 = Vector3.Dot(vector4, vector4);
			Vector3 vector5 = vector2 - 2f / (num2 + 1E-05f) * Vector3.Dot(vector4, vector2) * vector4;
			Vector3 aKDEKOPIKHA = Vector3.Cross(FMEDHKKLLHF, vector5);
			EDMLKCMJGCP = vector5;
			AKDEKOPIKHA = aKDEKOPIKHA;
			OKNEOPAPHGO = FMEDHKKLLHF;
			OPADFCOKLIM = BHPEMGNPOCG;
			return EDMLKCMJGCP;
		}

		public PNMHHPIDFGB(Vector3 OPADFCOKLIM, Vector3 EDMLKCMJGCP, Vector3 AKDEKOPIKHA, Vector3 OKNEOPAPHGO)
		{
			this.OPADFCOKLIM = OPADFCOKLIM;
			this.EDMLKCMJGCP = EDMLKCMJGCP;
			this.AKDEKOPIKHA = AKDEKOPIKHA;
			this.OKNEOPAPHGO = OKNEOPAPHGO;
		}
	}

	public struct EIJLHFDGNEF
	{
		public Vector3 OPADFCOKLIM;

		public Vector3 BIMLBBMNGDF;

		public Vector3 OKNEOPAPHGO;

		public Vector3 EDMLKCMJGCP;

		public Color DEMILDDLMBN;

		public float DPFPGBEJCDM;

		public float DJOAFNOHCAF;

		public float GDLDLNIEOCA;

		public bool BPFBOOBDPMI;

		public static float OKIEPLENENN(float IDFFHLDMBCL, float DHJCDCCAMOA, float MMDAOCFNNBE, float GLNHIDAOGFN, float GIANBBJADPH)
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

		public EIJLHFDGNEF(Vector3 OPADFCOKLIM, Vector3 BIMLBBMNGDF, Vector3 OKNEOPAPHGO, Vector3 EDMLKCMJGCP, Color DEMILDDLMBN, float DPFPGBEJCDM, float GDLDLNIEOCA, float IIHOOPNILOB)
		{
			this.OPADFCOKLIM = OPADFCOKLIM;
			this.BIMLBBMNGDF = BIMLBBMNGDF;
			this.OKNEOPAPHGO = OKNEOPAPHGO;
			this.EDMLKCMJGCP = EDMLKCMJGCP;
			this.DEMILDDLMBN = DEMILDDLMBN;
			this.DPFPGBEJCDM = DPFPGBEJCDM;
			DJOAFNOHCAF = IIHOOPNILOB;
			this.GDLDLNIEOCA = GDLDLNIEOCA;
			BPFBOOBDPMI = false;
		}

		[SpecialName]
		public static EIJLHFDGNEF LIPKFHHPDOF(EIJLHFDGNEF DHJCDCCAMOA, EIJLHFDGNEF MMDAOCFNNBE)
		{
			return new EIJLHFDGNEF(DHJCDCCAMOA.OPADFCOKLIM - MMDAOCFNNBE.OPADFCOKLIM, DHJCDCCAMOA.BIMLBBMNGDF - MMDAOCFNNBE.BIMLBBMNGDF, DHJCDCCAMOA.OKNEOPAPHGO - MMDAOCFNNBE.OKNEOPAPHGO, DHJCDCCAMOA.EDMLKCMJGCP - MMDAOCFNNBE.EDMLKCMJGCP, DHJCDCCAMOA.DEMILDDLMBN - MMDAOCFNNBE.DEMILDDLMBN, DHJCDCCAMOA.DPFPGBEJCDM - MMDAOCFNNBE.DPFPGBEJCDM, DHJCDCCAMOA.GDLDLNIEOCA - MMDAOCFNNBE.GDLDLNIEOCA, DHJCDCCAMOA.DJOAFNOHCAF - MMDAOCFNNBE.DJOAFNOHCAF);
		}

		[SpecialName]
		public static EIJLHFDGNEF PFGINIDOEPH(EIJLHFDGNEF DHJCDCCAMOA, EIJLHFDGNEF MMDAOCFNNBE)
		{
			return new EIJLHFDGNEF(DHJCDCCAMOA.OPADFCOKLIM + MMDAOCFNNBE.OPADFCOKLIM, DHJCDCCAMOA.BIMLBBMNGDF + MMDAOCFNNBE.BIMLBBMNGDF, DHJCDCCAMOA.OKNEOPAPHGO + MMDAOCFNNBE.OKNEOPAPHGO, DHJCDCCAMOA.EDMLKCMJGCP + MMDAOCFNNBE.EDMLKCMJGCP, DHJCDCCAMOA.DEMILDDLMBN + MMDAOCFNNBE.DEMILDDLMBN, DHJCDCCAMOA.DPFPGBEJCDM + MMDAOCFNNBE.DPFPGBEJCDM, DHJCDCCAMOA.GDLDLNIEOCA + MMDAOCFNNBE.GDLDLNIEOCA, DHJCDCCAMOA.DJOAFNOHCAF + MMDAOCFNNBE.DJOAFNOHCAF);
		}
	}

	public const float epsilon = 1E-05f;

	[Header("Overall")]
	[Tooltip("Trail cross-section asset, determines the shape of the emitted trail. If no asset is specified, the trail will be a simple strip.")]
	public TrailSection section;

	[Tooltip("Whether to use world or local space to generate and simulate the trail.")]
	public Space space;

	[Tooltip("Whether to use regular time.")]
	public JGJAPHAAGPL timescale;

	[Tooltip("How to align the trail geometry: facing the camera (view) of using the transform's rotation (local).")]
	public BIOBMPEALAN alignment;

	[Tooltip("Determines the order in which trail points will be rendered.")]
	public HGDFBBJDCNE sorting;

	[Tooltip("Thickness multiplier, in meters.")]
	public float thickness = 0.1f;

	[Range(1f, 8f)]
	[Tooltip("Amount of smoothing iterations applied to the trail shape.")]
	public int smoothness = 1;

	[Tooltip("Calculate accurate thickness at sharp corners.")]
	public bool highQualityCorners;

	[Range(0f, 12f)]
	public int cornerRoundness = 5;

	[Header("Lenght")]
	[Tooltip("How should the thickness of the curve evolve over its lenght. The horizontal axis is normalized lenght (in the [0,1] range) and the vertical axis is a thickness multiplier.")]
	public AnimationCurve thicknessOverLenght = AnimationCurve.Linear(0f, 1f, 0f, 1f);

	[Tooltip("How should vertex color evolve over the trail's length.")]
	public Gradient colorOverLenght = new Gradient();

	[Header("Time")]
	[Tooltip("How should the thickness of the curve evolve with its lifetime. The horizontal axis is normalized lifetime (in the [0,1] range) and the vertical axis is a thickness multiplier.")]
	public AnimationCurve thicknessOverTime = AnimationCurve.Linear(0f, 1f, 0f, 1f);

	[Tooltip("How should vertex color evolve over the trail's lifetime.")]
	public Gradient colorOverTime = new Gradient();

	[Header("Emission")]
	public bool emit = true;

	[Tooltip("Initial thickness of trail points when they are first spawned.")]
	public float initialThickness = 1f;

	[Tooltip("Initial color of trail points when they are first spawned.")]
	public Color initialColor = Color.white;

	[Tooltip("Initial velocity of trail points when they are first spawned.")]
	public Vector3 initialVelocity = Vector3.zero;

	[Tooltip("Minimum amount of time (in seconds) that must pass before spawning a new point.")]
	public float timeInterval = 0.025f;

	[Tooltip("Minimum distance (in meters) that must be left between consecutive points in the trail.")]
	public float minDistance = 0.025f;

	[Tooltip("Duration of the trail (in seconds).")]
	public float time = 2f;

	[Header("Physics")]
	[Tooltip("Toggles trail physics.")]
	public bool enablePhysics;

	[Tooltip("Amount of seconds pre-simulated before the trail appears. Useful when you want a trail to be already simulating when the game starts.")]
	public float warmup;

	[Tooltip("Gravity affecting the trail.")]
	public Vector3 gravity = Vector3.zero;

	[Range(0f, 1f)]
	[Tooltip("Amount of speed transferred from the transform to the trail. 0 means no velocity is transferred, 1 means 100% of the velocity is transferred.")]
	public float inertia;

	[Range(0f, 1f)]
	[Tooltip("Amount of temporal smoothing applied to the velocity transferred from the transform to the trail.")]
	public float velocitySmoothing = 0.75f;

	[Range(0f, 1f)]
	[Tooltip("Amount of damping applied to the trail's velocity. Larger values will slow down the trail more as time passes.")]
	public float damping = 0.75f;

	[Header("Rendering")]
	public Material[] materials = new Material[1];

	public ShadowCastingMode castShadows = ShadowCastingMode.On;

	public bool receiveShadows = true;

	public bool useLightProbes = true;

	[Header("Texture")]
	[Tooltip("Quad mapping will send the shader an extra coordinate for each vertex, that can be used to correct UV distortion using tex2Dproj.")]
	public bool quadMapping;

	[Tooltip("How to apply the texture over the trail: stretch it all over its lenght, or tile it.")]
	public NJJMDGFGFLF textureMode;

	[Tooltip("Defines how many times are U coords repeated across the length of the trail.")]
	public float uvFactor = 1f;

	[Tooltip("Defines how many times are V coords repeated trough the width of the trail.")]
	public float uvWidthFactor = 1f;

	[Tooltip("When the texture mode is set to 'Tile', defines where to begin tiling from: 0 means the start of the trail, 1 means the end.")]
	[Range(0f, 1f)]
	public float tileAnchor = 1f;

	[HideInInspector]
	public global::CCMPDLKLOHP<EIJLHFDGNEF> points = new global::CCMPDLKLOHP<EIJLHFDGNEF>();

	private global::CCMPDLKLOHP<EIJLHFDGNEF> NHMCEHPLNHC = new global::CCMPDLKLOHP<EIJLHFDGNEF>();

	private List<int> EOBPEDIDGCO = new List<int>();

	private Mesh EMNFGAOPABH;

	private Vector3 BIMLBBMNGDF = Vector3.zero;

	private Vector3 CGLDGJDMOBJ;

	private float JIFBPHGAAPC;

	private List<Vector3> JDEPPHKMMHG = new List<Vector3>();

	private List<Vector3> OGNKOHDOJLK = new List<Vector3>();

	private List<Vector4> KADEMHEGEMI = new List<Vector4>();

	private List<Vector4> KBNNPDPJIGB = new List<Vector4>();

	private List<Color> OGPCADJMNHC = new List<Color>();

	private List<int> PIAHCADMAKO = new List<int>();

	private Vector3 IHHDMEILEKN = Vector3.zero;

	private Vector3 FPDFCPGPBBB = Vector3.zero;

	private Vector3 CFGCMFJLFID = Vector3.zero;

	private Vector3 EDMLKCMJGCP = Vector3.zero;

	private Vector3 AKDEKOPIKHA = Vector3.zero;

	private Vector4 OKNEOPAPHGO = new Vector4(0f, 0f, 0f, 1f);

	private Vector4 GODEFCEIONM = Vector4.zero;

	private Vector4 GOKNMDIDKNB = Vector4.zero;

	private Color DEMILDDLMBN;

	private Action<ScriptableRenderContext, Camera> GPEPMLHOKFM;

	public Vector3 HKFIPCBELCF => BIMLBBMNGDF;

	private float NOINMHMPKMJ
	{
		get
		{
			if (timescale != JGJAPHAAGPL.Unscaled)
			{
				return Time.deltaTime;
			}
			return Time.unscaledDeltaTime;
		}
	}

	private float BKFMGFEAJKJ
	{
		get
		{
			if (timescale != JGJAPHAAGPL.Unscaled)
			{
				return Time.fixedDeltaTime;
			}
			return Time.fixedUnscaledDeltaTime;
		}
	}

	public Mesh CEMFPDKCEDH => EMNFGAOPABH;

	public event Action CICGJCBICOL;

	public float HLMBGGACLKD(global::CCMPDLKLOHP<EIJLHFDGNEF> NJLELAOLJLP)
	{
		float num = 0f;
		for (int i = 0; i < NJLELAOLJLP.PLOJGEPEHHL - 1; i++)
		{
			num += Vector3.Distance(NJLELAOLJLP.get_Item(i).OPADFCOKLIM, NJLELAOLJLP.get_Item(i + 1).OPADFCOKLIM);
		}
		return num;
	}

	private void EGBIPBMLGHP(float NMFMILGOHBM)
	{
		float num = Mathf.Pow(1f - Mathf.Clamp01(damping), NMFMILGOHBM);
		for (int i = 0; i < points.PLOJGEPEHHL; i++)
		{
			EIJLHFDGNEF iMBDBDFDNLH = points.get_Item(i);
			iMBDBDFDNLH.BIMLBBMNGDF += gravity * NMFMILGOHBM;
			iMBDBDFDNLH.BIMLBBMNGDF *= num;
			iMBDBDFDNLH.OPADFCOKLIM += iMBDBDFDNLH.BIMLBBMNGDF * NMFMILGOHBM;
			points.set_Item(i, iMBDBDFDNLH);
		}
	}

	public void OnValidate()
	{
		time = Mathf.Max(time, 1E-05f);
		warmup = Mathf.Max(0f, warmup);
	}

	private PNMHHPIDFGB PFMEOBHLEIF(Vector3 PLBJLNMMDCI, Vector3 MNGAKMELDDN)
	{
		Vector3 oKNEOPAPHGO = MNGAKMELDDN - PLBJLNMMDCI;
		if (Mathf.Approximately(Mathf.Abs(Vector3.Dot(oKNEOPAPHGO.normalized, transform.forward)), 1f))
		{
			oKNEOPAPHGO += transform.right * 0.01f;
		}
		return new PNMHHPIDFGB(PLBJLNMMDCI, transform.forward, transform.up, oKNEOPAPHGO);
	}

	[CompilerGenerated]
	private void LDHOBDJHMDJ(ScriptableRenderContext NGGFHJNGOFH, Camera FIDKFDAAMKD)
	{
		LAHJJDEGGDI(FIDKFDAAMKD);
	}

	private void JOJLPGFJHNP(float LMPKNNDBFFF)
	{
		JIFBPHGAAPC += LMPKNNDBFFF;
		if (JIFBPHGAAPC >= timeInterval && emit)
		{
			Vector3 vector = ((space == Space.Self) ? transform.localPosition : transform.position);
			if (points.PLOJGEPEHHL <= 1 || Vector3.Distance(vector, points.get_Item(points.PLOJGEPEHHL - 2).OPADFCOKLIM) >= minDistance)
			{
				DHECMBJEAFC(vector);
				JIFBPHGAAPC = 0f;
			}
		}
	}

	public void NIJCKENBIHJ()
	{
		points.Clear();
	}

	private void KCMIDKHPJOA()
	{
		for (int num = points.PLOJGEPEHHL - 1; num >= 0; num--)
		{
			EIJLHFDGNEF iMBDBDFDNLH = points.get_Item(num);
			iMBDBDFDNLH.DJOAFNOHCAF -= NOINMHMPKMJ;
			points.set_Item(num, iMBDBDFDNLH);
			if (iMBDBDFDNLH.DJOAFNOHCAF <= 0f)
			{
				if (smoothness <= 1)
				{
					points.RemoveAt(num);
				}
				else if (points.get_Item(Mathf.Min(num + 1, points.PLOJGEPEHHL - 1)).DJOAFNOHCAF <= 0f && points.get_Item(Mathf.Min(num + 2, points.PLOJGEPEHHL - 1)).DJOAFNOHCAF <= 0f)
				{
					points.RemoveAt(num);
				}
			}
		}
	}

	private void IMOBLOPEAJM()
	{
		if (points.PLOJGEPEHHL <= 0)
		{
			return;
		}
		EIJLHFDGNEF iMBDBDFDNLH = points.get_Item(points.PLOJGEPEHHL - 1);
		if (!emit)
		{
			iMBDBDFDNLH.BPFBOOBDPMI = true;
		}
		if (!iMBDBDFDNLH.BPFBOOBDPMI)
		{
			iMBDBDFDNLH.OPADFCOKLIM = ((space == Space.Self) ? transform.localPosition : transform.position);
			iMBDBDFDNLH.EDMLKCMJGCP = transform.forward;
			iMBDBDFDNLH.OKNEOPAPHGO = transform.right;
			if (points.PLOJGEPEHHL > 1)
			{
				iMBDBDFDNLH.GDLDLNIEOCA = points.get_Item(points.PLOJGEPEHHL - 2).GDLDLNIEOCA + Vector3.Distance(iMBDBDFDNLH.OPADFCOKLIM, points.get_Item(points.PLOJGEPEHHL - 2).OPADFCOKLIM);
			}
		}
		points.set_Item(points.PLOJGEPEHHL - 1, iMBDBDFDNLH);
	}

	private void LAHJJDEGGDI(Camera FIDKFDAAMKD)
	{
		if ((FIDKFDAAMKD.cullingMask & (1 << gameObject.layer)) == 0)
		{
			return;
		}
		JFMGPFNJNBK();
		if (points.PLOJGEPEHHL <= 1)
		{
			return;
		}
		Vector3 aJBFGFOCINB = ((space == Space.Self && transform.parent != null) ? transform.parent.InverseTransformPoint(FIDKFDAAMKD.transform.position) : FIDKFDAAMKD.transform.position);
		EOBPEDIDGCO.Clear();
		for (int i = 0; i < points.PLOJGEPEHHL; i++)
		{
			if (points.get_Item(i).BPFBOOBDPMI || i == points.PLOJGEPEHHL - 1)
			{
				EOBPEDIDGCO.Add(i);
			}
		}
		int cONEILLICCH = 0;
		for (int j = 0; j < EOBPEDIDGCO.Count; j++)
		{
			PFIMOCBJJKM(cONEILLICCH, EOBPEDIDGCO.get_Item(j), aJBFGFOCINB);
			cONEILLICCH = EOBPEDIDGCO.get_Item(j) + 1;
		}
		HICDILFEHGG();
		KENJJKNMBKF(FIDKFDAAMKD);
	}

	private void KENJJKNMBKF(Camera FIDKFDAAMKD)
	{
		for (int i = 0; i < materials.Length; i++)
		{
			Graphics.DrawMesh(EMNFGAOPABH, (space == Space.Self && transform.parent != null) ? transform.parent.localToWorldMatrix : Matrix4x4.identity, materials[i], gameObject.layer, FIDKFDAAMKD, 0, null, castShadows, receiveShadows, null, useLightProbes);
		}
	}

	public void DHECMBJEAFC(Vector3 OPADFCOKLIM)
	{
		float gDLDLNIEOCA = 0f;
		if (points.PLOJGEPEHHL > 0)
		{
			gDLDLNIEOCA = points.get_Item(points.PLOJGEPEHHL - 1).GDLDLNIEOCA + Vector3.Distance(OPADFCOKLIM, points.get_Item(points.PLOJGEPEHHL - 1).OPADFCOKLIM);
		}
		points.Add(new EIJLHFDGNEF(OPADFCOKLIM, initialVelocity + BIMLBBMNGDF * inertia, transform.right, transform.forward, initialColor, initialThickness, gDLDLNIEOCA, time));
	}

	private global::CCMPDLKLOHP<EIJLHFDGNEF> IAIKOHGJAMJ(int CONEILLICCH, int JCECOLIPJCB)
	{
		NHMCEHPLNHC.Clear();
		if (smoothness <= 1)
		{
			for (int i = CONEILLICCH; i <= JCECOLIPJCB; i++)
			{
				NHMCEHPLNHC.Add(points.get_Item(i));
			}
			return NHMCEHPLNHC;
		}
		EIJLHFDGNEF[] array = points.MDOEPDEILIN;
		float num = 1f / (float)smoothness;
		EIJLHFDGNEF oIAPNLFMIFI = new EIJLHFDGNEF(Vector3.zero, Vector3.zero, Vector3.zero, Vector3.zero, Color.white, 0f, 0f, 0f);
		for (int j = CONEILLICCH; j < JCECOLIPJCB; j++)
		{
			int num2 = ((j == CONEILLICCH) ? CONEILLICCH : (j - 1));
			int num3 = ((j == JCECOLIPJCB - 1) ? JCECOLIPJCB : (j + 2));
			int num4 = j + 1;
			float iDFFHLDMBCL = array[num2].OPADFCOKLIM.get_Item(0);
			float iDFFHLDMBCL2 = array[num2].OPADFCOKLIM.get_Item(1);
			float iDFFHLDMBCL3 = array[num2].OPADFCOKLIM.get_Item(2);
			float iDFFHLDMBCL4 = array[num2].BIMLBBMNGDF.get_Item(0);
			float iDFFHLDMBCL5 = array[num2].BIMLBBMNGDF.get_Item(1);
			float iDFFHLDMBCL6 = array[num2].BIMLBBMNGDF.get_Item(2);
			float iDFFHLDMBCL7 = array[num2].OKNEOPAPHGO.get_Item(0);
			float iDFFHLDMBCL8 = array[num2].OKNEOPAPHGO.get_Item(1);
			float iDFFHLDMBCL9 = array[num2].OKNEOPAPHGO.get_Item(2);
			float iDFFHLDMBCL10 = array[num2].EDMLKCMJGCP.get_Item(0);
			float iDFFHLDMBCL11 = array[num2].EDMLKCMJGCP.get_Item(1);
			float iDFFHLDMBCL12 = array[num2].EDMLKCMJGCP.get_Item(2);
			float iDFFHLDMBCL13 = array[num2].DEMILDDLMBN.get_Item(0);
			float iDFFHLDMBCL14 = array[num2].DEMILDDLMBN.get_Item(1);
			float iDFFHLDMBCL15 = array[num2].DEMILDDLMBN.get_Item(2);
			float iDFFHLDMBCL16 = array[num2].DEMILDDLMBN.get_Item(3);
			float dHJCDCCAMOA = array[j].OPADFCOKLIM.get_Item(0);
			float dHJCDCCAMOA2 = array[j].OPADFCOKLIM.get_Item(1);
			float dHJCDCCAMOA3 = array[j].OPADFCOKLIM.get_Item(2);
			float dHJCDCCAMOA4 = array[j].BIMLBBMNGDF.get_Item(0);
			float dHJCDCCAMOA5 = array[j].BIMLBBMNGDF.get_Item(1);
			float dHJCDCCAMOA6 = array[j].BIMLBBMNGDF.get_Item(2);
			float dHJCDCCAMOA7 = array[j].OKNEOPAPHGO.get_Item(0);
			float dHJCDCCAMOA8 = array[j].OKNEOPAPHGO.get_Item(1);
			float dHJCDCCAMOA9 = array[j].OKNEOPAPHGO.get_Item(2);
			float dHJCDCCAMOA10 = array[j].EDMLKCMJGCP.get_Item(0);
			float dHJCDCCAMOA11 = array[j].EDMLKCMJGCP.get_Item(1);
			float dHJCDCCAMOA12 = array[j].EDMLKCMJGCP.get_Item(2);
			float dHJCDCCAMOA13 = array[j].DEMILDDLMBN.get_Item(0);
			float dHJCDCCAMOA14 = array[j].DEMILDDLMBN.get_Item(1);
			float dHJCDCCAMOA15 = array[j].DEMILDDLMBN.get_Item(2);
			float dHJCDCCAMOA16 = array[j].DEMILDDLMBN.get_Item(3);
			float mMDAOCFNNBE = array[num4].OPADFCOKLIM.get_Item(0);
			float mMDAOCFNNBE2 = array[num4].OPADFCOKLIM.get_Item(1);
			float mMDAOCFNNBE3 = array[num4].OPADFCOKLIM.get_Item(2);
			float mMDAOCFNNBE4 = array[num4].BIMLBBMNGDF.get_Item(0);
			float mMDAOCFNNBE5 = array[num4].BIMLBBMNGDF.get_Item(1);
			float mMDAOCFNNBE6 = array[num4].BIMLBBMNGDF.get_Item(2);
			float mMDAOCFNNBE7 = array[num4].OKNEOPAPHGO.get_Item(0);
			float mMDAOCFNNBE8 = array[num4].OKNEOPAPHGO.get_Item(1);
			float mMDAOCFNNBE9 = array[num4].OKNEOPAPHGO.get_Item(2);
			float mMDAOCFNNBE10 = array[num4].EDMLKCMJGCP.get_Item(0);
			float mMDAOCFNNBE11 = array[num4].EDMLKCMJGCP.get_Item(1);
			float mMDAOCFNNBE12 = array[num4].EDMLKCMJGCP.get_Item(2);
			float mMDAOCFNNBE13 = array[num4].DEMILDDLMBN.get_Item(0);
			float mMDAOCFNNBE14 = array[num4].DEMILDDLMBN.get_Item(1);
			float mMDAOCFNNBE15 = array[num4].DEMILDDLMBN.get_Item(2);
			float mMDAOCFNNBE16 = array[num4].DEMILDDLMBN.get_Item(3);
			float gLNHIDAOGFN = array[num3].OPADFCOKLIM.get_Item(0);
			float gLNHIDAOGFN2 = array[num3].OPADFCOKLIM.get_Item(1);
			float gLNHIDAOGFN3 = array[num3].OPADFCOKLIM.get_Item(2);
			float gLNHIDAOGFN4 = array[num3].BIMLBBMNGDF.get_Item(0);
			float gLNHIDAOGFN5 = array[num3].BIMLBBMNGDF.get_Item(1);
			float gLNHIDAOGFN6 = array[num3].BIMLBBMNGDF.get_Item(2);
			float gLNHIDAOGFN7 = array[num3].OKNEOPAPHGO.get_Item(0);
			float gLNHIDAOGFN8 = array[num3].OKNEOPAPHGO.get_Item(1);
			float gLNHIDAOGFN9 = array[num3].OKNEOPAPHGO.get_Item(2);
			float gLNHIDAOGFN10 = array[num3].EDMLKCMJGCP.get_Item(0);
			float gLNHIDAOGFN11 = array[num3].EDMLKCMJGCP.get_Item(1);
			float gLNHIDAOGFN12 = array[num3].EDMLKCMJGCP.get_Item(2);
			float gLNHIDAOGFN13 = array[num3].DEMILDDLMBN.get_Item(0);
			float gLNHIDAOGFN14 = array[num3].DEMILDDLMBN.get_Item(1);
			float gLNHIDAOGFN15 = array[num3].DEMILDDLMBN.get_Item(2);
			float gLNHIDAOGFN16 = array[num3].DEMILDDLMBN.get_Item(3);
			for (int k = 0; k < smoothness; k++)
			{
				float gIANBBJADPH = (float)k * num;
				oIAPNLFMIFI.DJOAFNOHCAF = EIJLHFDGNEF.OKIEPLENENN(array[num2].DJOAFNOHCAF, array[j].DJOAFNOHCAF, array[num4].DJOAFNOHCAF, array[num3].DJOAFNOHCAF, gIANBBJADPH);
				if (oIAPNLFMIFI.DJOAFNOHCAF > 0f)
				{
					oIAPNLFMIFI.OPADFCOKLIM.x = EIJLHFDGNEF.OKIEPLENENN(iDFFHLDMBCL, dHJCDCCAMOA, mMDAOCFNNBE, gLNHIDAOGFN, gIANBBJADPH);
					oIAPNLFMIFI.OPADFCOKLIM.y = EIJLHFDGNEF.OKIEPLENENN(iDFFHLDMBCL2, dHJCDCCAMOA2, mMDAOCFNNBE2, gLNHIDAOGFN2, gIANBBJADPH);
					oIAPNLFMIFI.OPADFCOKLIM.z = EIJLHFDGNEF.OKIEPLENENN(iDFFHLDMBCL3, dHJCDCCAMOA3, mMDAOCFNNBE3, gLNHIDAOGFN3, gIANBBJADPH);
					oIAPNLFMIFI.BIMLBBMNGDF.x = EIJLHFDGNEF.OKIEPLENENN(iDFFHLDMBCL4, dHJCDCCAMOA4, mMDAOCFNNBE4, gLNHIDAOGFN4, gIANBBJADPH);
					oIAPNLFMIFI.BIMLBBMNGDF.y = EIJLHFDGNEF.OKIEPLENENN(iDFFHLDMBCL5, dHJCDCCAMOA5, mMDAOCFNNBE5, gLNHIDAOGFN5, gIANBBJADPH);
					oIAPNLFMIFI.BIMLBBMNGDF.z = EIJLHFDGNEF.OKIEPLENENN(iDFFHLDMBCL6, dHJCDCCAMOA6, mMDAOCFNNBE6, gLNHIDAOGFN6, gIANBBJADPH);
					oIAPNLFMIFI.OKNEOPAPHGO.x = EIJLHFDGNEF.OKIEPLENENN(iDFFHLDMBCL7, dHJCDCCAMOA7, mMDAOCFNNBE7, gLNHIDAOGFN7, gIANBBJADPH);
					oIAPNLFMIFI.OKNEOPAPHGO.y = EIJLHFDGNEF.OKIEPLENENN(iDFFHLDMBCL8, dHJCDCCAMOA8, mMDAOCFNNBE8, gLNHIDAOGFN8, gIANBBJADPH);
					oIAPNLFMIFI.OKNEOPAPHGO.z = EIJLHFDGNEF.OKIEPLENENN(iDFFHLDMBCL9, dHJCDCCAMOA9, mMDAOCFNNBE9, gLNHIDAOGFN9, gIANBBJADPH);
					oIAPNLFMIFI.EDMLKCMJGCP.x = EIJLHFDGNEF.OKIEPLENENN(iDFFHLDMBCL10, dHJCDCCAMOA10, mMDAOCFNNBE10, gLNHIDAOGFN10, gIANBBJADPH);
					oIAPNLFMIFI.EDMLKCMJGCP.y = EIJLHFDGNEF.OKIEPLENENN(iDFFHLDMBCL11, dHJCDCCAMOA11, mMDAOCFNNBE11, gLNHIDAOGFN11, gIANBBJADPH);
					oIAPNLFMIFI.EDMLKCMJGCP.z = EIJLHFDGNEF.OKIEPLENENN(iDFFHLDMBCL12, dHJCDCCAMOA12, mMDAOCFNNBE12, gLNHIDAOGFN12, gIANBBJADPH);
					oIAPNLFMIFI.DEMILDDLMBN.r = EIJLHFDGNEF.OKIEPLENENN(iDFFHLDMBCL13, dHJCDCCAMOA13, mMDAOCFNNBE13, gLNHIDAOGFN13, gIANBBJADPH);
					oIAPNLFMIFI.DEMILDDLMBN.g = EIJLHFDGNEF.OKIEPLENENN(iDFFHLDMBCL14, dHJCDCCAMOA14, mMDAOCFNNBE14, gLNHIDAOGFN14, gIANBBJADPH);
					oIAPNLFMIFI.DEMILDDLMBN.b = EIJLHFDGNEF.OKIEPLENENN(iDFFHLDMBCL15, dHJCDCCAMOA15, mMDAOCFNNBE15, gLNHIDAOGFN15, gIANBBJADPH);
					oIAPNLFMIFI.DEMILDDLMBN.a = EIJLHFDGNEF.OKIEPLENENN(iDFFHLDMBCL16, dHJCDCCAMOA16, mMDAOCFNNBE16, gLNHIDAOGFN16, gIANBBJADPH);
					oIAPNLFMIFI.DPFPGBEJCDM = EIJLHFDGNEF.OKIEPLENENN(array[num2].DPFPGBEJCDM, array[j].DPFPGBEJCDM, array[num4].DPFPGBEJCDM, array[num3].DPFPGBEJCDM, gIANBBJADPH);
					oIAPNLFMIFI.GDLDLNIEOCA = EIJLHFDGNEF.OKIEPLENENN(array[num2].GDLDLNIEOCA, array[j].GDLDLNIEOCA, array[num4].GDLDLNIEOCA, array[num3].GDLDLNIEOCA, gIANBBJADPH);
					NHMCEHPLNHC.Add(oIAPNLFMIFI);
				}
			}
		}
		if (points.get_Item(JCECOLIPJCB).DJOAFNOHCAF > 0f)
		{
			NHMCEHPLNHC.Add(points.get_Item(JCECOLIPJCB));
		}
		return NHMCEHPLNHC;
	}

	private void MMGPJGNLNDI(EIJLHFDGNEF[] DMLAAAJAFLL, ref PNMHHPIDFGB PMPFKPHJBBP, int LMOJOLOLOCJ, int CCFNJIAIHMB, float MDOBJOLPHEO, float PLHNIKMBJCK)
	{
		int segments = section.Segments;
		int num = segments + 1;
		for (int i = 0; i <= segments; i++)
		{
			EDMLKCMJGCP.x = (section.vertices.get_Item(i).x * AKDEKOPIKHA.x + section.vertices.get_Item(i).y * OKNEOPAPHGO.x) * MDOBJOLPHEO;
			EDMLKCMJGCP.y = (section.vertices.get_Item(i).x * AKDEKOPIKHA.y + section.vertices.get_Item(i).y * OKNEOPAPHGO.y) * MDOBJOLPHEO;
			EDMLKCMJGCP.z = (section.vertices.get_Item(i).x * AKDEKOPIKHA.z + section.vertices.get_Item(i).y * OKNEOPAPHGO.z) * MDOBJOLPHEO;
			CFGCMFJLFID.x = DMLAAAJAFLL[LMOJOLOLOCJ].OPADFCOKLIM.x + EDMLKCMJGCP.x;
			CFGCMFJLFID.y = DMLAAAJAFLL[LMOJOLOLOCJ].OPADFCOKLIM.y + EDMLKCMJGCP.y;
			CFGCMFJLFID.z = DMLAAAJAFLL[LMOJOLOLOCJ].OPADFCOKLIM.z + EDMLKCMJGCP.z;
			GODEFCEIONM.x = 0f - (EDMLKCMJGCP.y * PMPFKPHJBBP.OKNEOPAPHGO.z - EDMLKCMJGCP.z * PMPFKPHJBBP.OKNEOPAPHGO.y);
			GODEFCEIONM.y = 0f - (EDMLKCMJGCP.z * PMPFKPHJBBP.OKNEOPAPHGO.x - EDMLKCMJGCP.x * PMPFKPHJBBP.OKNEOPAPHGO.z);
			GODEFCEIONM.z = 0f - (EDMLKCMJGCP.x * PMPFKPHJBBP.OKNEOPAPHGO.y - EDMLKCMJGCP.y * PMPFKPHJBBP.OKNEOPAPHGO.x);
			GODEFCEIONM.w = 1f;
			GOKNMDIDKNB.x = (float)i / (float)segments * uvWidthFactor;
			GOKNMDIDKNB.y = PLHNIKMBJCK;
			GOKNMDIDKNB.z = 0f;
			GOKNMDIDKNB.w = 1f;
			JDEPPHKMMHG.Add(CFGCMFJLFID);
			OGNKOHDOJLK.Add(EDMLKCMJGCP);
			KADEMHEGEMI.Add(GODEFCEIONM);
			KBNNPDPJIGB.Add(GOKNMDIDKNB);
			OGPCADJMNHC.Add(DEMILDDLMBN);
			if (i < segments && LMOJOLOLOCJ < CCFNJIAIHMB - 1)
			{
				PIAHCADMAKO.Add(LMOJOLOLOCJ * num + i);
				PIAHCADMAKO.Add(LMOJOLOLOCJ * num + (i + 1));
				PIAHCADMAKO.Add((LMOJOLOLOCJ + 1) * num + i);
				PIAHCADMAKO.Add(LMOJOLOLOCJ * num + (i + 1));
				PIAHCADMAKO.Add((LMOJOLOLOCJ + 1) * num + (i + 1));
				PIAHCADMAKO.Add((LMOJOLOLOCJ + 1) * num + i);
			}
		}
	}

	private void PFIMOCBJJKM(int CONEILLICCH, int JCECOLIPJCB, Vector3 AJBFGFOCINB)
	{
		global::CCMPDLKLOHP<EIJLHFDGNEF> cCMPDLKLOHP = IAIKOHGJAMJ(CONEILLICCH, JCECOLIPJCB);
		if (sorting == HGDFBBJDCNE.NewerOnTop)
		{
			cCMPDLKLOHP.MGHPALGAPKG();
		}
		EIJLHFDGNEF[] array = cCMPDLKLOHP.MDOEPDEILIN;
		if (cCMPDLKLOHP.PLOJGEPEHHL <= 1)
		{
			return;
		}
		float num = Mathf.Max(HLMBGGACLKD(cCMPDLKLOHP), 1E-05f);
		float num2 = 0f;
		float num3 = ((textureMode == NJJMDGFGFLF.Stretch) ? 0f : ((0f - uvFactor) * num * tileAnchor));
		if (sorting == HGDFBBJDCNE.NewerOnTop)
		{
			num3 = 1f - num3;
		}
		PNMHHPIDFGB PMPFKPHJBBP = PFMEOBHLEIF(array[cCMPDLKLOHP.PLOJGEPEHHL - 1].OPADFCOKLIM, array[cCMPDLKLOHP.PLOJGEPEHHL - 2].OPADFCOKLIM);
		int PGEMEAILMKJ = 1;
		int BCDEDNPFADE = 0;
		for (int num4 = cCMPDLKLOHP.PLOJGEPEHHL - 1; num4 >= 0; num4--)
		{
			int num5 = Mathf.Max(num4 - 1, 0);
			int num6 = Mathf.Min(num4 + 1, cCMPDLKLOHP.PLOJGEPEHHL - 1);
			IHHDMEILEKN.x = array[num5].OPADFCOKLIM.x - array[num4].OPADFCOKLIM.x;
			IHHDMEILEKN.y = array[num5].OPADFCOKLIM.y - array[num4].OPADFCOKLIM.y;
			IHHDMEILEKN.z = array[num5].OPADFCOKLIM.z - array[num4].OPADFCOKLIM.z;
			FPDFCPGPBBB.x = array[num4].OPADFCOKLIM.x - array[num6].OPADFCOKLIM.x;
			FPDFCPGPBBB.y = array[num4].OPADFCOKLIM.y - array[num6].OPADFCOKLIM.y;
			FPDFCPGPBBB.z = array[num4].OPADFCOKLIM.z - array[num6].OPADFCOKLIM.z;
			float num7 = ((num5 == num4) ? FPDFCPGPBBB.magnitude : IHHDMEILEKN.magnitude);
			IHHDMEILEKN.Normalize();
			FPDFCPGPBBB.Normalize();
			if (alignment == BIOBMPEALAN.Local)
			{
				OKNEOPAPHGO = array[num4].OKNEOPAPHGO.normalized;
			}
			else
			{
				OKNEOPAPHGO.x = (IHHDMEILEKN.x + FPDFCPGPBBB.x) * 0.5f;
				OKNEOPAPHGO.y = (IHHDMEILEKN.y + FPDFCPGPBBB.y) * 0.5f;
				OKNEOPAPHGO.z = (IHHDMEILEKN.z + FPDFCPGPBBB.z) * 0.5f;
			}
			EDMLKCMJGCP = array[num4].EDMLKCMJGCP;
			if (alignment != BIOBMPEALAN.Local)
			{
				EDMLKCMJGCP = ((alignment == BIOBMPEALAN.View) ? (AJBFGFOCINB - array[num4].OPADFCOKLIM) : PMPFKPHJBBP.HHIHLEDDGOB(OKNEOPAPHGO, array[num4].OPADFCOKLIM));
			}
			EDMLKCMJGCP.Normalize();
			if (alignment == BIOBMPEALAN.Velocity)
			{
				AKDEKOPIKHA = PMPFKPHJBBP.AKDEKOPIKHA;
			}
			else
			{
				AKDEKOPIKHA.x = OKNEOPAPHGO.y * EDMLKCMJGCP.z - OKNEOPAPHGO.z * EDMLKCMJGCP.y;
				AKDEKOPIKHA.y = OKNEOPAPHGO.z * EDMLKCMJGCP.x - OKNEOPAPHGO.x * EDMLKCMJGCP.z;
				AKDEKOPIKHA.z = OKNEOPAPHGO.x * EDMLKCMJGCP.y - OKNEOPAPHGO.y * EDMLKCMJGCP.x;
			}
			AKDEKOPIKHA.Normalize();
			float num8 = ((sorting == HGDFBBJDCNE.OlderOnTop) ? (num2 / num) : ((num - num2) / num));
			float num9 = Mathf.Clamp01(1f - array[num4].DJOAFNOHCAF / time);
			num2 += num7;
			DEMILDDLMBN = array[num4].DEMILDDLMBN * colorOverTime.Evaluate(num9) * colorOverLenght.Evaluate(num8);
			float mDOBJOLPHEO = thickness * array[num4].DPFPGBEJCDM * thicknessOverTime.Evaluate(num9) * thicknessOverLenght.Evaluate(num8);
			if (textureMode == NJJMDGFGFLF.WorldTile)
			{
				num3 = tileAnchor + array[num4].GDLDLNIEOCA * uvFactor;
			}
			if (section != null)
			{
				MMGPJGNLNDI(array, ref PMPFKPHJBBP, num4, cCMPDLKLOHP.PLOJGEPEHHL, mDOBJOLPHEO, num3);
			}
			else
			{
				BOJANLJNGBC(array, ref PMPFKPHJBBP, num4, cCMPDLKLOHP.PLOJGEPEHHL, mDOBJOLPHEO, num3, ref PGEMEAILMKJ, ref BCDEDNPFADE);
			}
			float num10 = ((textureMode == NJJMDGFGFLF.Stretch) ? (num7 / num) : num7);
			num3 += uvFactor * ((sorting == HGDFBBJDCNE.NewerOnTop) ? (0f - num10) : num10);
		}
	}

	private void PPDPJGCFHEM()
	{
		RenderPipelineManager.beginCameraRendering -= GPEPMLHOKFM;
		Camera.onPreCull = (Camera.CameraCallback)Delegate.Remove(Camera.onPreCull, new Camera.CameraCallback(LAHJJDEGGDI));
	}

	private void OnDisable()
	{
		UnityEngine.Object.DestroyImmediate(EMNFGAOPABH);
		PPDPJGCFHEM();
	}

	public void Awake()
	{
		JGAIDGKODOK();
	}

	private void OnEnable()
	{
		CGLDGJDMOBJ = transform.position;
		BIMLBBMNGDF = Vector3.zero;
		EMNFGAOPABH = new Mesh();
		EMNFGAOPABH.name = "ara_trail_mesh";
		EMNFGAOPABH.MarkDynamic();
		OPOJFOFABPM();
	}

	private void JGAIDGKODOK()
	{
		if (!Application.isPlaying || !enablePhysics)
		{
			return;
		}
		for (float num = warmup; num > BKFMGFEAJKJ; num -= BKFMGFEAJKJ)
		{
			EGBIPBMLGHP(BKFMGFEAJKJ);
			JOJLPGFJHNP(BKFMGFEAJKJ);
			IMOBLOPEAJM();
			KCMIDKHPJOA();
			if (CICGJCBICOL != null)
			{
				CICGJCBICOL();
			}
		}
	}

	private void LateUpdate()
	{
		NDKKKEJGKOE();
		JOJLPGFJHNP(NOINMHMPKMJ);
		IMOBLOPEAJM();
		KCMIDKHPJOA();
		if (CICGJCBICOL != null)
		{
			CICGJCBICOL();
		}
	}

	private void FixedUpdate()
	{
		if (enablePhysics)
		{
			EGBIPBMLGHP(BKFMGFEAJKJ);
		}
	}

	private void BOJANLJNGBC(EIJLHFDGNEF[] DMLAAAJAFLL, ref PNMHHPIDFGB PMPFKPHJBBP, int LMOJOLOLOCJ, int CCFNJIAIHMB, float MDOBJOLPHEO, float PLHNIKMBJCK, ref int PGEMEAILMKJ, ref int BCDEDNPFADE)
	{
		bool num = highQualityCorners && alignment != BIOBMPEALAN.Local;
		Quaternion quaternion = Quaternion.identity;
		Vector3 vector = Vector3.zero;
		float num2 = 0f;
		float num3 = MDOBJOLPHEO;
		Vector3 vector2 = AKDEKOPIKHA;
		if (num)
		{
			Vector3 vector3 = ((LMOJOLOLOCJ == 0) ? AKDEKOPIKHA : Vector3.Cross(IHHDMEILEKN, Vector3.Cross(AKDEKOPIKHA, OKNEOPAPHGO)).normalized);
			if (cornerRoundness > 0)
			{
				vector2 = ((LMOJOLOLOCJ == CCFNJIAIHMB - 1) ? (-AKDEKOPIKHA) : Vector3.Cross(FPDFCPGPBBB, Vector3.Cross(AKDEKOPIKHA, OKNEOPAPHGO)).normalized);
				num2 = ((LMOJOLOLOCJ == 0 || LMOJOLOLOCJ == CCFNJIAIHMB - 1) ? 1f : Mathf.Sign(Vector3.Dot(IHHDMEILEKN, -vector2)));
				float num4 = ((LMOJOLOLOCJ == 0 || LMOJOLOLOCJ == CCFNJIAIHMB - 1) ? ((float)Math.PI) : Mathf.Acos(Mathf.Clamp(Vector3.Dot(vector3, vector2), -1f, 1f)));
				quaternion = Quaternion.AngleAxis(57.29578f * num4 / (float)cornerRoundness, EDMLKCMJGCP * num2);
				vector = vector2 * MDOBJOLPHEO * num2;
			}
			if (vector3.sqrMagnitude > 0.1f)
			{
				num3 = MDOBJOLPHEO / Mathf.Max(Vector3.Dot(AKDEKOPIKHA, vector3), 0.15f);
			}
		}
		if (num && cornerRoundness > 0)
		{
			if (num2 > 0f)
			{
				JDEPPHKMMHG.Add(DMLAAAJAFLL[LMOJOLOLOCJ].OPADFCOKLIM + vector2 * MDOBJOLPHEO);
				JDEPPHKMMHG.Add(DMLAAAJAFLL[LMOJOLOLOCJ].OPADFCOKLIM - AKDEKOPIKHA * num3);
			}
			else
			{
				JDEPPHKMMHG.Add(DMLAAAJAFLL[LMOJOLOLOCJ].OPADFCOKLIM + AKDEKOPIKHA * num3);
				JDEPPHKMMHG.Add(DMLAAAJAFLL[LMOJOLOLOCJ].OPADFCOKLIM - vector2 * MDOBJOLPHEO);
			}
		}
		else
		{
			JDEPPHKMMHG.Add(DMLAAAJAFLL[LMOJOLOLOCJ].OPADFCOKLIM + AKDEKOPIKHA * num3);
			JDEPPHKMMHG.Add(DMLAAAJAFLL[LMOJOLOLOCJ].OPADFCOKLIM - AKDEKOPIKHA * num3);
		}
		OGNKOHDOJLK.Add(EDMLKCMJGCP);
		OGNKOHDOJLK.Add(EDMLKCMJGCP);
		KADEMHEGEMI.Add(OKNEOPAPHGO);
		KADEMHEGEMI.Add(OKNEOPAPHGO);
		OGPCADJMNHC.Add(DEMILDDLMBN);
		OGPCADJMNHC.Add(DEMILDDLMBN);
		if (quadMapping)
		{
			GOKNMDIDKNB.Set(PLHNIKMBJCK * MDOBJOLPHEO, (sorting == HGDFBBJDCNE.NewerOnTop) ? (uvWidthFactor * MDOBJOLPHEO) : 0f, 0f, MDOBJOLPHEO);
			KBNNPDPJIGB.Add(GOKNMDIDKNB);
			GOKNMDIDKNB.Set(PLHNIKMBJCK * MDOBJOLPHEO, (sorting == HGDFBBJDCNE.NewerOnTop) ? 0f : (uvWidthFactor * MDOBJOLPHEO), 0f, MDOBJOLPHEO);
			KBNNPDPJIGB.Add(GOKNMDIDKNB);
		}
		else
		{
			GOKNMDIDKNB.Set(PLHNIKMBJCK, (sorting == HGDFBBJDCNE.NewerOnTop) ? uvWidthFactor : 0f, 0f, 1f);
			KBNNPDPJIGB.Add(GOKNMDIDKNB);
			GOKNMDIDKNB.Set(PLHNIKMBJCK, (sorting == HGDFBBJDCNE.NewerOnTop) ? 0f : uvWidthFactor, 0f, 1f);
			KBNNPDPJIGB.Add(GOKNMDIDKNB);
		}
		if (LMOJOLOLOCJ < CCFNJIAIHMB - 1)
		{
			int num5 = JDEPPHKMMHG.Count - 1;
			PIAHCADMAKO.Add(num5);
			PIAHCADMAKO.Add(PGEMEAILMKJ);
			PIAHCADMAKO.Add(BCDEDNPFADE);
			PIAHCADMAKO.Add(BCDEDNPFADE);
			PIAHCADMAKO.Add(num5 - 1);
			PIAHCADMAKO.Add(num5);
		}
		PGEMEAILMKJ = JDEPPHKMMHG.Count - 1;
		BCDEDNPFADE = JDEPPHKMMHG.Count - 2;
		if (!num || cornerRoundness <= 0)
		{
			return;
		}
		for (int i = 0; i <= cornerRoundness; i++)
		{
			JDEPPHKMMHG.Add(DMLAAAJAFLL[LMOJOLOLOCJ].OPADFCOKLIM + vector);
			OGNKOHDOJLK.Add(EDMLKCMJGCP);
			KADEMHEGEMI.Add(OKNEOPAPHGO);
			OGPCADJMNHC.Add(DEMILDDLMBN);
			GOKNMDIDKNB.Set(PLHNIKMBJCK, (!(num2 > 0f)) ? 1 : 0, 0f, 1f);
			KBNNPDPJIGB.Add(GOKNMDIDKNB);
			int num6 = JDEPPHKMMHG.Count - 1;
			PIAHCADMAKO.Add(num6);
			PIAHCADMAKO.Add(PGEMEAILMKJ);
			PIAHCADMAKO.Add(BCDEDNPFADE);
			if (num2 > 0f)
			{
				BCDEDNPFADE = num6;
			}
			else
			{
				PGEMEAILMKJ = num6;
			}
			vector = quaternion * vector;
		}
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
		EMNFGAOPABH.SetTriangles(PIAHCADMAKO, 0, calculateBounds: true);
	}

	private void OPOJFOFABPM()
	{
		GPEPMLHOKFM = (ScriptableRenderContext NGGFHJNGOFH, Camera FIDKFDAAMKD) =>
		{
			LAHJJDEGGDI(FIDKFDAAMKD);
		};
		RenderPipelineManager.beginCameraRendering += GPEPMLHOKFM;
		Camera.onPreCull = (Camera.CameraCallback)Delegate.Combine(Camera.onPreCull, new Camera.CameraCallback(LAHJJDEGGDI));
	}

	private void NDKKKEJGKOE()
	{
		if (NOINMHMPKMJ > 0f)
		{
			BIMLBBMNGDF = Vector3.Lerp((transform.position - CGLDGJDMOBJ) / NOINMHMPKMJ, BIMLBBMNGDF, velocitySmoothing);
		}
		CGLDGJDMOBJ = transform.position;
	}
}
