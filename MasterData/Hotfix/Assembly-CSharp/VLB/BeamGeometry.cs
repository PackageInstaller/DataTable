using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

namespace VLB;

[AddComponentMenu("")]
[ExecuteInEditMode]
[HelpURL("http://saladgamer.com/vlb-doc/comp-lightbeam/")]
public class BeamGeometry : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class GJEBDLKCHOI : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public BeamGeometry _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = (ulong)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0xEF*/;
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
				_ = (ulong)/*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Unknown opcode: 0xEF*/;
			}
		}

		[DebuggerHidden]
		public GJEBDLKCHOI(int _003C_003E1__state)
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
			BeamGeometry beamGeometry = _003C_003E4__this;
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
			if (beamGeometry.CPNPMCFGFCP.MFOMGEGLAJK)
			{
				beamGeometry.KDMGNLHNNIB();
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			beamGeometry.IKOFCLHAMGD(1f);
			beamGeometry.IGNGKNEFBOB = null;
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

	private VolumetricLightBeam CPNPMCFGFCP;

	private Matrix4x4 ANOFCPDPIHJ;

	private GKIOONBCBCP GACIPHDFHND;

	private Material DIBENGFEDPO;

	private Coroutine IGNGKNEFBOB;

	[CompilerGenerated]
	private MeshRenderer NJJEEMPIMLI__BackingField;

	[CompilerGenerated]
	private MeshFilter LPDOJKMHGIE__BackingField;

	[CompilerGenerated]
	private Mesh KEFHFKGCMFF__BackingField;

	private DynamicOcclusion GJFMDMPFLDI;

	public MeshRenderer CCBEAOLAHEG
	{
		[CompilerGenerated]
		get
		{
			return NJJEEMPIMLI__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NJJEEMPIMLI__BackingField = value;
		}
	}

	public MeshFilter BIEBFNGBLIG
	{
		[CompilerGenerated]
		get
		{
			return LPDOJKMHGIE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LPDOJKMHGIE__BackingField = value;
		}
	}

	public Mesh HDIAOGKBLAD
	{
		[CompilerGenerated]
		get
		{
			return KEFHFKGCMFF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KEFHFKGCMFF__BackingField = value;
		}
	}

	public bool KGLHBNLBMMA
	{
		get
		{
			return CCBEAOLAHEG.enabled;
		}
		set
		{
			CCBEAOLAHEG.enabled = value;
		}
	}

	public int NIKLIKPEOJH
	{
		get
		{
			return CCBEAOLAHEG.sortingLayerID;
		}
		set
		{
			CCBEAOLAHEG.sortingLayerID = value;
		}
	}

	public int CJGPGBEDFBF
	{
		get
		{
			return CCBEAOLAHEG.sortingOrder;
		}
		set
		{
			CCBEAOLAHEG.sortingOrder = value;
		}
	}

	public bool GKDBNBHLNLK => IGNGKNEFBOB != null;

	public static bool MKEOFFKIOBN => true;

	private bool JADFOEKNKFM
	{
		get
		{
			if (CPNPMCFGFCP.JADFOEKNKFM && CPNPMCFGFCP.noiseIntensity > 0f)
			{
				return Noise3D.OMBNAKNOKJP;
			}
			return false;
		}
	}

	private bool FAJHNPGJLMM
	{
		get
		{
			if (!EPNJHHCAJNC)
			{
				return false;
			}
			return EPNJHHCAJNC.HCJAOOIFODM.normal.sqrMagnitude > 0f;
		}
	}

	private bool FAIMCJDCEFJ
	{
		get
		{
			if (!FDPPNMCDFEG.ELAFDMGEONK)
			{
				return CPNPMCFGFCP.depthBlendDistance > 0f;
			}
			return true;
		}
	}

	public DynamicOcclusion EPNJHHCAJNC
	{
		get
		{
			return GJFMDMPFLDI;
		}
		set
		{
			GJFMDMPFLDI = value;
			if ((bool)DIBENGFEDPO)
			{
				bool flag = GJFMDMPFLDI != null;
				DIBENGFEDPO.EFKECMIBHKG("VLB_CLIPPING_PLANE", flag);
				if (flag)
				{
					AHPFACMEIBB();
				}
			}
			else
			{
				IEFBOHMFIML();
			}
		}
	}

	private void IKOFCLHAMGD(float IMBDBDFDNLH)
	{
		if (IMBDBDFDNLH > 0f)
		{
			CCBEAOLAHEG.enabled = true;
			AELEPGBKPLC();
			KBEHANCLKAF(EDBGEEBMAHM.IDNHIJMBBHP, IMBDBDFDNLH);
			NBCIFLFNKFM();
		}
		else
		{
			CCBEAOLAHEG.enabled = false;
		}
	}

	private void Start()
	{
		if (!CPNPMCFGFCP)
		{
			UnityEngine.Object.DestroyImmediate(gameObject);
		}
	}

	private void OnDisable()
	{
		if (NHKKGCDFOAB())
		{
			RenderPipelineManager.beginCameraRendering -= GIEFDPKGLHC;
		}
	}

	private void KBEHANCLKAF(int GHBFKLPCHBB, Matrix4x4 IMBDBDFDNLH)
	{
		if ((bool)DIBENGFEDPO)
		{
			DIBENGFEDPO.SetMatrix(GHBFKLPCHBB, IMBDBDFDNLH);
		}
		else
		{
			AADOGKDDLCL.EEPFNPAAHMC.SetMatrix(GHBFKLPCHBB, IMBDBDFDNLH);
		}
	}

	private void NBCIFLFNKFM()
	{
		if (DIBENGFEDPO == null)
		{
			CCBEAOLAHEG.SetPropertyBlock(AADOGKDDLCL.EEPFNPAAHMC);
		}
	}

	private static bool NHKKGCDFOAB()
	{
		if (RenderPipelineManager.currentPipeline == null)
		{
			return GraphicsSettings.renderPipelineAsset != null;
		}
		return true;
	}

	private void AELEPGBKPLC()
	{
		if (DIBENGFEDPO == null)
		{
			CCBEAOLAHEG.GetPropertyBlock(AADOGKDDLCL.EEPFNPAAHMC);
		}
	}

	private void FJKFJBFJGOE(Camera FIDKFDAAMKD)
	{
		if ((bool)FIDKFDAAMKD && (bool)CPNPMCFGFCP)
		{
			AELEPGBKPLC();
			Vector3 aJBCJJDBCCN = CPNPMCFGFCP.transform.InverseTransformPoint(FIDKFDAAMKD.transform.position);
			Vector3 normalized = transform.InverseTransformDirection(FIDKFDAAMKD.transform.forward).normalized;
			float w = (FIDKFDAAMKD.orthographic ? (-1f) : CPNPMCFGFCP.DJFDBHNGIAJ(aJBCJJDBCCN));
			KBEHANCLKAF(EDBGEEBMAHM.KLANPLEANEF, new Vector4(normalized.x, normalized.y, normalized.z, w));
			if (NHKKGCDFOAB())
			{
				Vector2 vector = (FIDKFDAAMKD.allowDynamicResolution ? new Vector2(ScalableBufferManager.widthScaleFactor, ScalableBufferManager.heightScaleFactor) : Vector2.one);
				KBEHANCLKAF(EDBGEEBMAHM.BLFPKENGKLP, vector);
			}
			if (CPNPMCFGFCP.colorMode == GLKDBCEMKOD.Gradient)
			{
				KBEHANCLKAF(EDBGEEBMAHM.FLKFOFNPLBF, ANOFCPDPIHJ);
			}
			NBCIFLFNKFM();
			if (CPNPMCFGFCP.depthBlendDistance > 0f)
			{
				FIDKFDAAMKD.depthTextureMode |= DepthTextureMode.Depth;
			}
		}
	}

	public void BIFNOFIELPC()
	{
		if (IGNGKNEFBOB != null)
		{
			StopCoroutine(IGNGKNEFBOB);
			IGNGKNEFBOB = null;
		}
		if ((bool)CPNPMCFGFCP && CPNPMCFGFCP.MFOMGEGLAJK)
		{
			IGNGKNEFBOB = StartCoroutine(JIPJLNLODJK());
		}
	}

	private void KDMGNLHNNIB()
	{
		Transform fadeOutCameraTransform = Config.Instance.fadeOutCameraTransform;
		if ((bool)fadeOutCameraTransform)
		{
			float iMBDBDFDNLH = KDMGNLHNNIB(fadeOutCameraTransform);
			IKOFCLHAMGD(iMBDBDFDNLH);
		}
		else
		{
			IKOFCLHAMGD(1f);
		}
	}

	private void AHPFACMEIBB()
	{
		Plane plane = EPNJHHCAJNC.HCJAOOIFODM;
		KBEHANCLKAF(EDBGEEBMAHM.PGPJGCHFIOH, new Vector4(plane.normal.x, plane.normal.y, plane.normal.z, plane.distance));
		KBEHANCLKAF(EDBGEEBMAHM.HPLEHJNIKGN, EPNJHHCAJNC.fadeDistanceToPlane);
	}

	[IteratorStateMachine(typeof(GJEBDLKCHOI))]
	private IEnumerator JIPJLNLODJK()
	{
		//yield-return decompiler failed: Could not find currentField
		return new GJEBDLKCHOI(0)
		{
			_003C_003E4__this = this
		};
	}

	public void NPDMGKJOMDO(VolumetricLightBeam IIPBFMBCHIO)
	{
		HideFlags hideFlags = CMMJLJNNANI.BKNPEPNPAHK;
		CPNPMCFGFCP = IIPBFMBCHIO;
		transform.SetParent(IIPBFMBCHIO.transform, worldPositionStays: false);
		CCBEAOLAHEG = gameObject.GGIKAPJFCNL<MeshRenderer>();
		CCBEAOLAHEG.hideFlags = hideFlags;
		CCBEAOLAHEG.shadowCastingMode = ShadowCastingMode.Off;
		CCBEAOLAHEG.receiveShadows = false;
		CCBEAOLAHEG.reflectionProbeUsage = ReflectionProbeUsage.Off;
		CCBEAOLAHEG.lightProbeUsage = LightProbeUsage.Off;
		if (Config.Instance.actualRenderingMode != KJJJHADPOKE.GPUInstancing)
		{
			DIBENGFEDPO = AADOGKDDLCL.IFKOGFOKIEC(PILNBNEEBIL: false);
			JLCJICMNIFI();
		}
		if (SortingLayer.IsValid(CPNPMCFGFCP.NIKLIKPEOJH))
		{
			NIKLIKPEOJH = CPNPMCFGFCP.NIKLIKPEOJH;
		}
		else
		{
			UnityEngine.Debug.LogError($"Beam '{FFEBOCDKDKG.AJNLBAPOCCC(CPNPMCFGFCP.transform)}' has an invalid sortingLayerID ({CPNPMCFGFCP.NIKLIKPEOJH}). Please fix it by setting a valid layer.");
		}
		CJGPGBEDFBF = CPNPMCFGFCP.CJGPGBEDFBF;
		BIEBFNGBLIG = gameObject.GGIKAPJFCNL<MeshFilter>();
		BIEBFNGBLIG.hideFlags = hideFlags;
		gameObject.hideFlags = hideFlags;
		BIFNOFIELPC();
	}

	private void OnEnable()
	{
		BIFNOFIELPC();
		if (NHKKGCDFOAB())
		{
			RenderPipelineManager.beginCameraRendering += GIEFDPKGLHC;
		}
	}

	public BeamGeometry()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void GIEFDPKGLHC(ScriptableRenderContext LBAGFFMFJLC, Camera FIDKFDAAMKD)
	{
		FJKFJBFJGOE(FIDKFDAAMKD);
	}

	public void LHPJDKNPDBN()
	{
		if (Config.Instance.geometryOverrideLayer)
		{
			gameObject.layer = Config.Instance.geometryLayerID;
		}
		else
		{
			gameObject.layer = CPNPMCFGFCP.gameObject.layer;
		}
		gameObject.tag = Config.Instance.geometryTag;
		if ((bool)HDIAOGKBLAD && GACIPHDFHND == GKIOONBCBCP.Custom)
		{
			UnityEngine.Object.DestroyImmediate(HDIAOGKBLAD);
		}
		GACIPHDFHND = CPNPMCFGFCP.geomMeshType;
		switch (CPNPMCFGFCP.geomMeshType)
		{
		case GKIOONBCBCP.Custom:
			HDIAOGKBLAD = KBKMBFLLLPN.CECCCPIENGI(1f, 1f, 1f, CPNPMCFGFCP.geomCustomSides, CPNPMCFGFCP.geomCustomSegments, CPNPMCFGFCP.geomCap, Config.Instance.useSinglePassShader);
			HDIAOGKBLAD.hideFlags = CMMJLJNNANI.BKNPEPNPAHK;
			BIEBFNGBLIG.mesh = HDIAOGKBLAD;
			break;
		case GKIOONBCBCP.Shared:
			HDIAOGKBLAD = DIMIDLFFPDI.GMBACJEEACH();
			BIEBFNGBLIG.sharedMesh = HDIAOGKBLAD;
			break;
		default:
			UnityEngine.Debug.LogError("Unsupported MeshType");
			break;
		}
		IEFBOHMFIML();
	}

	private void OnDestroy()
	{
		if ((bool)DIBENGFEDPO)
		{
			UnityEngine.Object.DestroyImmediate(DIBENGFEDPO);
			DIBENGFEDPO = null;
		}
	}

	private void OnWillRenderObject()
	{
		if (!NHKKGCDFOAB())
		{
			Camera current = Camera.current;
			if (current != null)
			{
				FJKFJBFJGOE(current);
			}
		}
	}

	private static bool IBHBOBGJHOI(Camera FIDKFDAAMKD)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	private void KBEHANCLKAF(int GHBFKLPCHBB, float IMBDBDFDNLH)
	{
		if ((bool)DIBENGFEDPO)
		{
			DIBENGFEDPO.SetFloat(GHBFKLPCHBB, IMBDBDFDNLH);
		}
		else
		{
			AADOGKDDLCL.EEPFNPAAHMC.SetFloat(GHBFKLPCHBB, IMBDBDFDNLH);
		}
	}

	private bool JLCJICMNIFI()
	{
		AADOGKDDLCL.FOALFEKIJAC iNAGOGFGGCE = AADOGKDDLCL.FOALFEKIJAC.Off;
		if (CPNPMCFGFCP.colorMode == GLKDBCEMKOD.Gradient)
		{
			iNAGOGFGGCE = ((FFEBOCDKDKG.FMAHCAOCBAF() != FFEBOCDKDKG.PFFAPGFGENF.High) ? AADOGKDDLCL.FOALFEKIJAC.MatrixLow : AADOGKDDLCL.FOALFEKIJAC.MatrixHigh);
		}
		AADOGKDDLCL.BGFGOFKFCIK bGFGOFKFCIK = new AADOGKDDLCL.BGFGOFKFCIK
		{
			KNFODOHJCOM = (AADOGKDDLCL.LOEIIGOOOLL)CPNPMCFGFCP.blendingMode,
			FPJEIBPMKBB = (JADFOEKNKFM ? AADOGKDDLCL.OHLKBCLJDHG.On : AADOGKDDLCL.OHLKBCLJDHG.Off),
			BGOHJLAPBAP = (FAIMCJDCEFJ ? AADOGKDDLCL.LANHIKLMFJD.On : AADOGKDDLCL.LANHIKLMFJD.Off),
			INAGOGFGGCE = iNAGOGFGGCE,
			EGADCGPBJIB = (FAJHNPGJLMM ? AADOGKDDLCL.PENKBHMHIJO.On : AADOGKDDLCL.PENKBHMHIJO.Off)
		};
		Material material = null;
		if (Config.Instance.actualRenderingMode != KJJJHADPOKE.GPUInstancing)
		{
			material = DIBENGFEDPO;
			if ((bool)material)
			{
				bGFGOFKFCIK.IPCEFHOMJNN(material);
			}
		}
		else
		{
			material = AADOGKDDLCL.EEJKCGLPFJA(CPNPMCFGFCP.GNOAAAMJPPP, bGFGOFKFCIK);
		}
		CCBEAOLAHEG.material = material;
		return material != null;
	}

	private void KBEHANCLKAF(int GHBFKLPCHBB, Vector4 IMBDBDFDNLH)
	{
		if ((bool)DIBENGFEDPO)
		{
			DIBENGFEDPO.SetVector(GHBFKLPCHBB, IMBDBDFDNLH);
		}
		else
		{
			AADOGKDDLCL.EEPFNPAAHMC.SetVector(GHBFKLPCHBB, IMBDBDFDNLH);
		}
	}

	private float KDMGNLHNNIB(Transform KLJKKHJHIPK)
	{
		if (CPNPMCFGFCP.MFOMGEGLAJK)
		{
			float value = Vector3.SqrMagnitude(CCBEAOLAHEG.bounds.center - KLJKKHJHIPK.position);
			return Mathf.InverseLerp(CPNPMCFGFCP.FBBNLHOCPLF * CPNPMCFGFCP.FBBNLHOCPLF, CPNPMCFGFCP.GHFCBFDNKFL * CPNPMCFGFCP.GHFCBFDNKFL, value);
		}
		return 1f;
	}

	private void KBEHANCLKAF(int GHBFKLPCHBB, Color IMBDBDFDNLH)
	{
		if ((bool)DIBENGFEDPO)
		{
			DIBENGFEDPO.SetColor(GHBFKLPCHBB, IMBDBDFDNLH);
		}
		else
		{
			AADOGKDDLCL.EEPFNPAAHMC.SetColor(GHBFKLPCHBB, IMBDBDFDNLH);
		}
	}

	private void MDEGHPDEMDH()
	{
		float num = Mathf.Max(CPNPMCFGFCP.coneRadiusStart, CPNPMCFGFCP.JBKNPKEMAOM);
		transform.localScale = new Vector3(num, num, CPNPMCFGFCP.fallOffEnd);
	}

	public void IEFBOHMFIML()
	{
		if (JLCJICMNIFI())
		{
			AELEPGBKPLC();
			if (FAJHNPGJLMM && DIBENGFEDPO == null)
			{
				AHPFACMEIBB();
			}
			float f = CPNPMCFGFCP.HPIEDBKLIGL * ((float)Math.PI / 180f) / 2f;
			KBEHANCLKAF(EDBGEEBMAHM.PMFNJHLDCDF, new Vector2(Mathf.Cos(f), Mathf.Sin(f)));
			KBEHANCLKAF(IMBDBDFDNLH: new Vector2(Mathf.Max(CPNPMCFGFCP.coneRadiusStart, 0.0001f), Mathf.Max(CPNPMCFGFCP.JBKNPKEMAOM, 0.0001f)), GHBFKLPCHBB: EDBGEEBMAHM.CHLJAIAPKBC);
			float iMBDBDFDNLH = Mathf.Sign(CPNPMCFGFCP.HHFCCAJCNFJ) * Mathf.Max(Mathf.Abs(CPNPMCFGFCP.HHFCCAJCNFJ), 0.0001f);
			KBEHANCLKAF(EDBGEEBMAHM.AGEJPNJMCEG, iMBDBDFDNLH);
			if (CPNPMCFGFCP.colorMode == GLKDBCEMKOD.Flat)
			{
				KBEHANCLKAF(EDBGEEBMAHM.FMHDNHCFFOI, CPNPMCFGFCP.color);
			}
			else
			{
				FFEBOCDKDKG.PFFAPGFGENF fMJNCNIPDAH = FFEBOCDKDKG.FMAHCAOCBAF();
				ANOFCPDPIHJ = CPNPMCFGFCP.colorGradient.FDOPKMPHEAL((int)fMJNCNIPDAH);
			}
			KBEHANCLKAF(EDBGEEBMAHM.MIIEBDFDAII, CPNPMCFGFCP.intensityInside);
			KBEHANCLKAF(EDBGEEBMAHM.OKCFNGPMGNM, CPNPMCFGFCP.intensityOutside);
			KBEHANCLKAF(EDBGEEBMAHM.NPIAENLKJHD, CPNPMCFGFCP.EOFKHAHKHJJ);
			KBEHANCLKAF(EDBGEEBMAHM.MJOCHECNGME, CPNPMCFGFCP.fallOffStart);
			KBEHANCLKAF(EDBGEEBMAHM.BIJPDJGLDNH, CPNPMCFGFCP.fallOffEnd);
			KBEHANCLKAF(EDBGEEBMAHM.NHHLLGJKCNI, CPNPMCFGFCP.cameraClippingDistance);
			KBEHANCLKAF(EDBGEEBMAHM.LKKHJNPIAGM, Mathf.Max(0.001f, CPNPMCFGFCP.fresnelPow));
			KBEHANCLKAF(EDBGEEBMAHM.JDPONGNJOGB, CPNPMCFGFCP.glareBehind);
			KBEHANCLKAF(EDBGEEBMAHM.DCAEDJBJLJE, CPNPMCFGFCP.glareFrontal);
			KBEHANCLKAF(EDBGEEBMAHM.HAHKNEKIBCD, CPNPMCFGFCP.geomCap ? 1 : 0);
			if (FAIMCJDCEFJ)
			{
				KBEHANCLKAF(EDBGEEBMAHM.OMEDFGGPDNH, CPNPMCFGFCP.depthBlendDistance);
			}
			if (JADFOEKNKFM)
			{
				Noise3D.GPENLKNBGCB();
				KBEHANCLKAF(EDBGEEBMAHM.HBNPDCJGEMA, new Vector4(CPNPMCFGFCP.noiseVelocityLocal.x, CPNPMCFGFCP.noiseVelocityLocal.y, CPNPMCFGFCP.noiseVelocityLocal.z, CPNPMCFGFCP.noiseScaleLocal));
				KBEHANCLKAF(EDBGEEBMAHM.MHPBCAGKKIO, new Vector4(CPNPMCFGFCP.noiseIntensity, CPNPMCFGFCP.noiseVelocityUseGlobal ? 1f : 0f, CPNPMCFGFCP.noiseScaleUseGlobal ? 1f : 0f, (CPNPMCFGFCP.noiseMode == LBKDDJKNECE.WorldSpace) ? 0f : 1f));
			}
			MDEGHPDEMDH();
			if (NHKKGCDFOAB() && Config.Instance.actualRenderingMode == KJJJHADPOKE.GPUInstancing)
			{
				KBEHANCLKAF(EDBGEEBMAHM.JCKILLHAPFL, transform.localToWorldMatrix);
				KBEHANCLKAF(EDBGEEBMAHM.PGGKDNENNLP, transform.worldToLocalMatrix);
			}
			NBCIFLFNKFM();
		}
	}
}
