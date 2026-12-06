using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Serialization;

namespace VLB;

[HelpURL("http://saladgamer.com/vlb-doc/comp-lightbeam/")]
[SelectionBase]
[ExecuteInEditMode]
[DisallowMultipleComponent]
public class VolumetricLightBeam : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class BPMELKOGNJM : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public VolumetricLightBeam _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = ((float[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
				/*Error near IL_0003: stloc 1 (out-of-bounds)*/;
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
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
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = ((float[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/];
				/*Error near IL_0003: stloc 1 (out-of-bounds)*/;
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public BPMELKOGNJM(int _003C_003E1__state)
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
			VolumetricLightBeam volumetricLightBeam = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (volumetricLightBeam.IBDCKADOEEO && volumetricLightBeam.enabled)
			{
				volumetricLightBeam.MHKHGPHFGAG();
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			volumetricLightBeam.NLNEDLKFBPD = null;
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

	public bool colorFromLight = true;

	public GLKDBCEMKOD colorMode;

	[ColorUsage(false, true)]
	[FormerlySerializedAs("colorValue")]
	public Color color = CMMJLJNNANI.INPEALBGEHL;

	public Gradient colorGradient;

	public bool intensityFromLight = true;

	public bool intensityModeAdvanced;

	[FormerlySerializedAs("alphaInside")]
	[Range(0f, 8f)]
	public float intensityInside = 1f;

	[Range(0f, 8f)]
	[FormerlySerializedAs("alpha")]
	[FormerlySerializedAs("alphaOutside")]
	public float intensityOutside = 1f;

	public OAJOCDKMEON blendingMode;

	[FormerlySerializedAs("angleFromLight")]
	public bool spotAngleFromLight = true;

	[Range(0.1f, 179.9f)]
	public float spotAngle = 35f;

	[FormerlySerializedAs("radiusStart")]
	public float coneRadiusStart = 0.1f;

	public GKIOONBCBCP geomMeshType;

	[FormerlySerializedAs("geomSides")]
	public int geomCustomSides = 18;

	public int geomCustomSegments = 5;

	public bool geomCap;

	[FormerlySerializedAs("fadeEndFromLight")]
	public bool fallOffEndFromLight = true;

	public PBPPDKECJNJ attenuationEquation = PBPPDKECJNJ.Quadratic;

	[Range(0f, 1f)]
	public float attenuationCustomBlending = 0.5f;

	[FormerlySerializedAs("fadeStart")]
	public float fallOffStart;

	[FormerlySerializedAs("fadeEnd")]
	public float fallOffEnd = 3f;

	public float depthBlendDistance = 2f;

	public float cameraClippingDistance = 0.5f;

	[Range(0f, 1f)]
	public float glareFrontal = 0.5f;

	[Range(0f, 1f)]
	public float glareBehind = 0.5f;

	[FormerlySerializedAs("fresnelPowOutside")]
	public float fresnelPow = 8f;

	public LBKDDJKNECE noiseMode;

	[SerializeField]
	[FormerlySerializedAs("noiseEnabled")]
	private bool _DEPRECATED_NoiseEnabled;

	[Range(0f, 1f)]
	public float noiseIntensity = 0.5f;

	public bool noiseScaleUseGlobal = true;

	[Range(0.01f, 2f)]
	public float noiseScaleLocal = 0.5f;

	public bool noiseVelocityUseGlobal = true;

	public Vector3 noiseVelocityLocal = CMMJLJNNANI.AEHCBMMDLHN;

	[SerializeField]
	private int pluginVersion = -1;

	[FormerlySerializedAs("trackChangesDuringPlaytime")]
	[SerializeField]
	private bool _TrackChangesDuringPlaytime;

	[SerializeField]
	private int _SortingLayerID;

	[SerializeField]
	private int _SortingOrder;

	[FormerlySerializedAs("fadeOutBegin")]
	[SerializeField]
	private float _FadeOutBegin = -150f;

	[FormerlySerializedAs("fadeOutEnd")]
	[SerializeField]
	private float _FadeOutEnd = -200f;

	[CompilerGenerated]
	private uint BCFPCANBLDC__BackingField;

	private BeamGeometry NBNPLOEKNMB;

	private Coroutine NLNEDLKFBPD;

	private Light JFCIMPFLJKA;

	[Obsolete("Use 'intensityGlobal' or 'intensityInside' instead")]
	public float IHLKHMDMBIP
	{
		get
		{
			return intensityInside;
		}
		set
		{
			intensityInside = value;
		}
	}

	[Obsolete("Use 'intensityGlobal' or 'intensityOutside' instead")]
	public float HOKCALNIJLA
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			checked
			{
				_ = (sbyte)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: stloc 1 (out-of-bounds)*/;
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}
		set
		{
			intensityOutside = value;
		}
	}

	public float KPKKELFOKEO
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			checked
			{
				_ = (sbyte)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: stloc 1 (out-of-bounds)*/;
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}
		set
		{
			intensityInside = value;
			intensityOutside = value;
		}
	}

	public float HPIEDBKLIGL => Mathf.Atan2(JBKNPKEMAOM - coneRadiusStart, fallOffEnd) * 57.29578f * 2f;

	public float JBKNPKEMAOM => FFEBOCDKDKG.FFIDBBAMBID(fallOffEnd, spotAngle);

	public float GCJHPMGNNDC
	{
		get
		{
			float num = coneRadiusStart;
			float num2 = JBKNPKEMAOM;
			return (float)Math.PI / 3f * (num * num + num * num2 + num2 * num2) * fallOffEnd;
		}
	}

	public float HHFCCAJCNFJ
	{
		get
		{
			float num = coneRadiusStart / JBKNPKEMAOM;
			if (num != 1f)
			{
				return fallOffEnd * num / (1f - num);
			}
			return float.MaxValue;
		}
	}

	public int BHMIAFOPJJJ
	{
		get
		{
			if (geomMeshType != GKIOONBCBCP.Custom)
			{
				return Config.Instance.sharedMeshSides;
			}
			return geomCustomSides;
		}
		set
		{
			geomCustomSides = value;
		}
	}

	public int NDOGCBCCHLE
	{
		get
		{
			if (geomMeshType != GKIOONBCBCP.Custom)
			{
				return Config.Instance.sharedMeshSegments;
			}
			return geomCustomSegments;
		}
		set
		{
			geomCustomSegments = value;
		}
	}

	[Obsolete("Use 'fallOffEndFromLight' instead")]
	public bool PEEFMKCDOND
	{
		get
		{
			return fallOffEndFromLight;
		}
		set
		{
			fallOffEndFromLight = value;
		}
	}

	public float EOFKHAHKHJJ
	{
		get
		{
			if (attenuationEquation == PBPPDKECJNJ.Linear)
			{
				return 0f;
			}
			if (attenuationEquation == PBPPDKECJNJ.Quadratic)
			{
				return 1f;
			}
			return attenuationCustomBlending;
		}
	}

	[Obsolete("Use 'fallOffStart' instead")]
	public float KLJODLNOIHE
	{
		get
		{
			return fallOffStart;
		}
		set
		{
			fallOffStart = value;
		}
	}

	[Obsolete("Use 'fallOffEnd' instead")]
	public float AGLEOPINDDA
	{
		get
		{
			return fallOffEnd;
		}
		set
		{
			fallOffEnd = value;
		}
	}

	public bool JADFOEKNKFM => noiseMode != LBKDDJKNECE.Disabled;

	[Obsolete("Use 'noiseMode' instead")]
	public bool OHNEHHJGGBP
	{
		get
		{
			return JADFOEKNKFM;
		}
		set
		{
			noiseMode = (value ? LBKDDJKNECE.WorldSpace : LBKDDJKNECE.Disabled);
		}
	}

	public float GHFCBFDNKFL
	{
		get
		{
			return _FadeOutBegin;
		}
		set
		{
			IEFDHPBHKJM(ref _FadeOutBegin, value);
		}
	}

	public float FBBNLHOCPLF
	{
		get
		{
			return _FadeOutEnd;
		}
		set
		{
			IEFDHPBHKJM(ref _FadeOutEnd, value);
		}
	}

	public bool MFOMGEGLAJK
	{
		get
		{
			if (_FadeOutBegin >= 0f)
			{
				return _FadeOutEnd >= 0f;
			}
			return false;
		}
	}

	public int NIKLIKPEOJH
	{
		get
		{
			return _SortingLayerID;
		}
		set
		{
			_SortingLayerID = value;
			if ((bool)NBNPLOEKNMB)
			{
				NBNPLOEKNMB.NIKLIKPEOJH = value;
			}
		}
	}

	public string GFBNHGGAKFK
	{
		get
		{
			return SortingLayer.IDToName(NIKLIKPEOJH);
		}
		set
		{
			NIKLIKPEOJH = SortingLayer.NameToID(value);
		}
	}

	public int CJGPGBEDFBF
	{
		get
		{
			return _SortingOrder;
		}
		set
		{
			_SortingOrder = value;
			if ((bool)NBNPLOEKNMB)
			{
				NBNPLOEKNMB.CJGPGBEDFBF = value;
			}
		}
	}

	public bool IBDCKADOEEO
	{
		get
		{
			return _TrackChangesDuringPlaytime;
		}
		set
		{
			_TrackChangesDuringPlaytime = value;
			HOJBNGMPAKG();
		}
	}

	public bool IJBJNFFNIFB => NLNEDLKFBPD != null;

	public bool JHOAKHIMBCE => NBNPLOEKNMB != null;

	public Bounds DFADCJIPDON
	{
		get
		{
			if (!(NBNPLOEKNMB != null))
			{
				return new Bounds(Vector3.zero, Vector3.zero);
			}
			return NBNPLOEKNMB.CCBEAOLAHEG.bounds;
		}
	}

	public int ANJGFJEBBEL => Mathf.Clamp((int)blendingMode, 0, Enum.GetValues(typeof(OAJOCDKMEON)).Length);

	public uint GNOAAAMJPPP
	{
		[CompilerGenerated]
		get
		{
			return BCFPCANBLDC__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			BCFPCANBLDC__BackingField = value;
		}
	}

	public string OAAIFGNAAKD
	{
		get
		{
			Mesh mesh = (NBNPLOEKNMB ? NBNPLOEKNMB.HDIAOGKBLAD : null);
			if ((bool)mesh)
			{
				return $"Cone angle: {HPIEDBKLIGL:0.0} degrees\nMesh: {mesh.vertexCount} vertices, {mesh.triangles.Length / 3} triangles";
			}
			return "no mesh available";
		}
	}

	public int PFAKPBIALHN
	{
		get
		{
			if (!NBNPLOEKNMB || !NBNPLOEKNMB.HDIAOGKBLAD)
			{
				return 0;
			}
			return NBNPLOEKNMB.HDIAOGKBLAD.vertexCount;
		}
	}

	public int NPFIPNFGHGE
	{
		get
		{
			if (!NBNPLOEKNMB || !NBNPLOEKNMB.HDIAOGKBLAD)
			{
				return 0;
			}
			return NBNPLOEKNMB.HDIAOGKBLAD.triangles.Length / 3;
		}
	}

	private Light LGFGJNLMPDJ
	{
		get
		{
			if (JFCIMPFLJKA == null)
			{
				JFCIMPFLJKA = GetComponent<Light>();
			}
			if ((bool)JFCIMPFLJKA && JFCIMPFLJKA.type == LightType.Spot)
			{
				return JFCIMPFLJKA;
			}
			return null;
		}
	}

	private void HOJBNGMPAKG()
	{
		if (Application.isPlaying && IBDCKADOEEO && NLNEDLKFBPD == null)
		{
			NLNEDLKFBPD = StartCoroutine(GIPGCBIGDLK());
		}
	}

	private void JBIGKGCNJHA()
	{
		if (MFOMGEGLAJK && (bool)NBNPLOEKNMB)
		{
			NBNPLOEKNMB.BIFNOFIELPC();
		}
	}

	public float DJFDBHNGIAJ(Vector3 AJBCJJDBCCN)
	{
		if (AJBCJJDBCCN.z < 0f)
		{
			return -1f;
		}
		Vector2 normalized = new Vector2(AJBCJJDBCCN.NBCILBLDADC().magnitude, AJBCJJDBCCN.z + HHFCCAJCNFJ).normalized;
		return Mathf.Clamp((Mathf.Abs(Mathf.Sin(HPIEDBKLIGL * ((float)Math.PI / 180f) / 2f)) - Mathf.Abs(normalized.x)) / 0.1f, -1f, 1f);
	}

	public virtual void KDEBGMOHPPF()
	{
		AGIIOFEPJJB(pluginVersion, 1764);
		pluginVersion = 1764;
		NDIECIKKNGI();
		if (NBNPLOEKNMB == null)
		{
			NBNPLOEKNMB = FFEBOCDKDKG.GIKAOCJAKPL<BeamGeometry>("Beam Geometry");
			NBNPLOEKNMB.NPDMGKJOMDO(this);
		}
		NBNPLOEKNMB.LHPJDKNPDBN();
		NBNPLOEKNMB.KGLHBNLBMMA = enabled;
	}

	[IteratorStateMachine(typeof(BPMELKOGNJM))]
	private IEnumerator GIPGCBIGDLK()
	{
		//yield-return decompiler failed: Could not find currentField
		return new BPMELKOGNJM(0)
		{
			_003C_003E4__this = this
		};
	}

	private void Start()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF0*/;
	}

	private void FBIAHCCPLLM()
	{
		intensityInside = Mathf.Clamp(intensityInside, 0f, 8f);
		intensityOutside = Mathf.Clamp(intensityOutside, 0f, 8f);
		attenuationCustomBlending = Mathf.Clamp01(attenuationCustomBlending);
		fallOffEnd = Mathf.Max(0.01f, fallOffEnd);
		fallOffStart = Mathf.Clamp(fallOffStart, 0f, fallOffEnd - 0.01f);
		spotAngle = Mathf.Clamp(spotAngle, 0.1f, 179.9f);
		coneRadiusStart = Mathf.Max(coneRadiusStart, 0f);
		depthBlendDistance = Mathf.Max(depthBlendDistance, 0f);
		cameraClippingDistance = Mathf.Max(cameraClippingDistance, 0f);
		geomCustomSides = Mathf.Clamp(geomCustomSides, 3, 256);
		geomCustomSegments = Mathf.Clamp(geomCustomSegments, 0, 64);
		fresnelPow = Mathf.Max(0f, fresnelPow);
		glareBehind = Mathf.Clamp01(glareBehind);
		glareFrontal = Mathf.Clamp01(glareFrontal);
		noiseIntensity = Mathf.Clamp(noiseIntensity, 0f, 1f);
	}

	private void NDIECIKKNGI()
	{
		HMFEOPBPJKM(LGFGJNLMPDJ);
		FBIAHCCPLLM();
	}

	private void AGIIOFEPJJB(int GMPDMMDLPFK, int HLBGOCDNLKC)
	{
		if (GMPDMMDLPFK != -1 && GMPDMMDLPFK != HLBGOCDNLKC)
		{
			if (GMPDMMDLPFK < 1301)
			{
				attenuationEquation = PBPPDKECJNJ.Linear;
			}
			if (GMPDMMDLPFK < 1501)
			{
				geomMeshType = GKIOONBCBCP.Custom;
				geomCustomSegments = 5;
			}
			if (GMPDMMDLPFK < 1610)
			{
				intensityFromLight = false;
				intensityModeAdvanced = !Mathf.Approximately(intensityInside, intensityOutside);
			}
			if (GMPDMMDLPFK < 1710)
			{
				noiseMode = (_DEPRECATED_NoiseEnabled ? LBKDDJKNECE.WorldSpace : LBKDDJKNECE.Disabled);
			}
			FFEBOCDKDKG.KJOGGPFNFKA();
		}
	}

	private void OnEnable()
	{
		if ((bool)NBNPLOEKNMB)
		{
			NBNPLOEKNMB.KGLHBNLBMMA = true;
		}
		HOJBNGMPAKG();
	}

	private void OnDisable()
	{
		if ((bool)NBNPLOEKNMB)
		{
			NBNPLOEKNMB.KGLHBNLBMMA = false;
		}
		NLNEDLKFBPD = null;
	}

	[Obsolete("Use 'GenerateGeometry()' instead")]
	public void GPNFPMLCOFO()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xF0*/;
	}

	public void CEDFBBJEICN(DynamicOcclusion EPNJHHCAJNC)
	{
		if ((bool)NBNPLOEKNMB)
		{
			NBNPLOEKNMB.EPNJHHCAJNC = EPNJHHCAJNC;
		}
	}

	private void OnDestroy()
	{
		CMCFJEKJIOG();
	}

	private void HMFEOPBPJKM(Light ONGLDKAPOOB)
	{
		if ((bool)ONGLDKAPOOB && ONGLDKAPOOB.type == LightType.Spot)
		{
			if (intensityFromLight)
			{
				intensityModeAdvanced = false;
				KPKKELFOKEO = ONGLDKAPOOB.intensity;
			}
			if (fallOffEndFromLight)
			{
				fallOffEnd = ONGLDKAPOOB.range;
			}
			if (spotAngleFromLight)
			{
				spotAngle = ONGLDKAPOOB.spotAngle;
			}
			if (colorFromLight)
			{
				colorMode = GLKDBCEMKOD.Flat;
				color = ONGLDKAPOOB.color;
			}
		}
	}

	private void IEFDHPBHKJM(ref float DPFIGODIKGP, float IMBDBDFDNLH)
	{
		bool flag = MFOMGEGLAJK;
		DPFIGODIKGP = IMBDBDFDNLH;
		if (MFOMGEGLAJK != flag)
		{
			JBIGKGCNJHA();
		}
	}

	private void CMCFJEKJIOG()
	{
		if ((bool)NBNPLOEKNMB)
		{
			UnityEngine.Object.DestroyImmediate(NBNPLOEKNMB.gameObject);
		}
		NBNPLOEKNMB = null;
	}

	public virtual void MHKHGPHFGAG()
	{
		NDIECIKKNGI();
		if ((bool)NBNPLOEKNMB)
		{
			NBNPLOEKNMB.IEFBOHMFIML();
		}
	}

	public float EOBDOLHIELL(Vector3 OJDAJDIGPMP)
	{
		return DJFDBHNGIAJ(transform.InverseTransformPoint(OJDAJDIGPMP));
	}
}
