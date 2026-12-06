using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class KW_CameraReflection_URP : MonoBehaviour
{
	private class HPGGJFEIFIG
	{
		private readonly bool BAAOIOKKEDB;

		private readonly int IBDGPBIIKLA;

		private readonly float EHPIHECCIIO;

		public HPGGJFEIFIG()
		{
			BAAOIOKKEDB = RenderSettings.fog;
			IBDGPBIIKLA = QualitySettings.maximumLODLevel;
			EHPIHECCIIO = QualitySettings.lodBias;
		}

		public void KCCFLHAEGFG()
		{
			GL.invertCulling = false;
			RenderSettings.fog = BAAOIOKKEDB;
			QualitySettings.maximumLODLevel = IBDGPBIIKLA;
			QualitySettings.lodBias = EHPIHECCIIO;
		}

		public void FEFCMDCNIAL()
		{
			GL.invertCulling = true;
			RenderSettings.fog = false;
			QualitySettings.maximumLODLevel++;
			QualitySettings.lodBias = EHPIHECCIIO * 0.5f;
		}
	}

	private GameObject IJIDGLLFNIJ;

	private Camera GEEBOBHLGNB;

	public RenderTexture reflectionRT;

	public RenderTexture reflectionCubemapRT;

	public float m_ClipPlaneOffset = -0.05f;

	public float m_planeOffset = -0.05f;

	private float HJAFFFOCHBJ;

	private int EHKDIOOEFAM;

	private int[] PIPGDEDLOEL = new int[5] { 0, 1, 2, 4, 5 };

	private bool BPKMPNHCDLO = true;

	private int CBEEPEPFIKB = -17;

	private void DDECFIFKPLL(Camera OIJBBNILBJH, int JLDMBEMFEFC)
	{
		GEEBOBHLGNB.transform.position = OIJBBNILBJH.transform.position;
		GEEBOBHLGNB.transform.rotation = OIJBBNILBJH.transform.rotation;
		GEEBOBHLGNB.fieldOfView = OIJBBNILBJH.fieldOfView;
		GEEBOBHLGNB.nearClipPlane = OIJBBNILBJH.nearClipPlane;
		GEEBOBHLGNB.farClipPlane = 30f;
		GEEBOBHLGNB.rect = OIJBBNILBJH.rect;
		GEEBOBHLGNB.aspect = OIJBBNILBJH.aspect;
		GEEBOBHLGNB.orthographicSize = OIJBBNILBJH.orthographicSize;
		GEEBOBHLGNB.renderingPath = RenderingPath.Forward;
		GEEBOBHLGNB.allowDynamicResolution = OIJBBNILBJH.allowDynamicResolution;
		GEEBOBHLGNB.cullingMask = JLDMBEMFEFC;
		GEEBOBHLGNB.clearFlags = OIJBBNILBJH.clearFlags;
		GEEBOBHLGNB.backgroundColor = OIJBBNILBJH.backgroundColor;
		if (OIJBBNILBJH.usePhysicalProperties)
		{
			GEEBOBHLGNB.usePhysicalProperties = true;
			GEEBOBHLGNB.focalLength = OIJBBNILBJH.focalLength;
			GEEBOBHLGNB.sensorSize = OIJBBNILBJH.sensorSize;
			GEEBOBHLGNB.lensShift = OIJBBNILBJH.lensShift;
			GEEBOBHLGNB.gateFit = OIJBBNILBJH.gateFit;
		}
	}

	private void MKIPBMDLGAK(int FGCMPAFPBJP, int KLCPEBDGJAM)
	{
		reflectionCubemapRT = FBLGOECNBDG.JLCBMPAIHCJ(reflectionCubemapRT, FGCMPAFPBJP, KLCPEBDGJAM, 0, RenderTextureFormat.ARGBHalf);
		reflectionCubemapRT.dimension = TextureDimension.Cube;
	}

	public void GCOIBHGFMOC()
	{
		FBLGOECNBDG.OHPHKOCAHFB(IJIDGLLFNIJ);
		FBLGOECNBDG.NJPMBDONFMB(reflectionRT, reflectionCubemapRT);
		HJAFFFOCHBJ = 0f;
		BPKMPNHCDLO = true;
	}

	private static Vector3 PPIJEKCCMGC(Vector3 HIBJHKBGELE)
	{
		return new Vector3(HIBJHKBGELE.x, 0f - HIBJHKBGELE.y, HIBJHKBGELE.z);
	}

	private static void GKEKCLCLFGC(ref Matrix4x4 HMLDJCJEGLB, Vector4 IBONGBHBMHO)
	{
		//IL_0007: Invalid comparison between Unknown and Obj
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			if (/*Error near IL_0004: Stack underflow*/ > /*Error near IL_0004: Stack underflow*/)
			{
				checked
				{
					_ = (long)/*Error near IL_0005: Stack underflow*/;
					/*Error near IL_0005: stloc 3 (out-of-bounds)*/;
				}
				if (Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_0009: Stack underflow*/) >= Unsafe.As<@null, UIntPtr>(ref null))
				{
					if (/*Error near IL_000b: Stack underflow*/ > /*Error near IL_000b: Stack underflow*/)
					{
						if ((int)/*Error near IL_0010: Stack underflow*/ == 0)
						{
							/*Error: Invalid branch target*/;
						}
						/*Error near IL_0010: Unknown opcode: 0xF8*/;
					}
					if (/*Error near IL_007f: Stack underflow*/ == /*Error near IL_007f: Stack underflow*/)
					{
						/*Error near IL_007f: Unknown opcode: 0xF2*/;
					}
					switch ((int)/*Error near IL_019b: Stack underflow*/)
					{
					default:
						/*Error: End of method reached without returning.*/;
					case 0:
						/*Error: Invalid branch target*/;
					case 1:
						/*Error: Invalid branch target*/;
					case 2:
						/*Error: Invalid branch target*/;
					case 3:
						/*Error: Invalid branch target*/;
					case 4:
						/*Error: Invalid branch target*/;
					case 5:
						/*Error: Invalid branch target*/;
					case 6:
						/*Error: Invalid branch target*/;
					case 7:
						/*Error: Invalid branch target*/;
					case 8:
						/*Error: Invalid branch target*/;
					case 9:
						/*Error: Invalid branch target*/;
					case 10:
						/*Error: Invalid branch target*/;
					case 11:
						/*Error: Invalid branch target*/;
					case 12:
						/*Error: Invalid branch target*/;
					case 13:
						/*Error: Invalid branch target*/;
					case 14:
						/*Error: Invalid branch target*/;
					case 15:
						/*Error: Invalid branch target*/;
					case 16:
						/*Error: Invalid branch target*/;
					case 17:
						/*Error: Invalid branch target*/;
					case 18:
						/*Error: Invalid branch target*/;
					case 19:
						/*Error: Invalid branch target*/;
					case 20:
						/*Error: Invalid branch target*/;
					case 21:
						/*Error: Invalid branch target*/;
					case 22:
						/*Error: Invalid branch target*/;
					case 23:
						/*Error: Invalid branch target*/;
					case 24:
						/*Error: Invalid branch target*/;
					case 25:
						/*Error: Invalid branch target*/;
					case 26:
						/*Error: Invalid branch target*/;
					case 27:
						/*Error: Invalid branch target*/;
					case 28:
						/*Error: Invalid branch target*/;
					case 29:
						/*Error: Invalid branch target*/;
					case 30:
						/*Error: Invalid branch target*/;
					case 31:
						/*Error: Invalid branch target*/;
					case 32:
						/*Error: Invalid branch target*/;
					case 33:
						/*Error: Invalid branch target*/;
					case 34:
						/*Error: Invalid branch target*/;
					case 35:
						/*Error: Invalid branch target*/;
					case 36:
						/*Error: Invalid branch target*/;
					case 37:
						/*Error: Invalid branch target*/;
					case 38:
						/*Error: Invalid branch target*/;
					case 39:
						/*Error: Invalid branch target*/;
					case 40:
						/*Error: Invalid branch target*/;
					case 41:
						/*Error: Invalid branch target*/;
					case 42:
						/*Error: Invalid branch target*/;
					case 43:
						/*Error: Invalid branch target*/;
					case 44:
						/*Error: Invalid branch target*/;
					case 45:
						/*Error: Invalid branch target*/;
					case 46:
						/*Error: Invalid branch target*/;
					case 47:
						/*Error: Invalid branch target*/;
					case 48:
						/*Error: Invalid branch target*/;
					case 49:
						/*Error: Invalid branch target*/;
					case 50:
						/*Error: Invalid branch target*/;
					case 51:
						/*Error: Invalid branch target*/;
					case 52:
						/*Error: Invalid branch target*/;
					case 53:
						/*Error: Invalid branch target*/;
					case 54:
						/*Error: Invalid branch target*/;
					case 55:
						/*Error: Invalid branch target*/;
					}
				}
				/*Error near IL_003c: Not a type handle*/;
			}
			_ = 972560920;
			/*Error near IL_0039: Invalid branch target*/;
		}
		if (/*Error near IL_0019: Stack underflow*/ > /*Error near IL_0019: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0019: Unknown opcode: 0xF0*/;
	}

	private void KLADHEIJKML()
	{
		IJIDGLLFNIJ = new GameObject("WaterReflectionCamera");
		IJIDGLLFNIJ.hideFlags = HideFlags.HideAndDontSave;
		IJIDGLLFNIJ.transform.parent = transform;
		GEEBOBHLGNB = IJIDGLLFNIJ.AddComponent<Camera>();
		GEEBOBHLGNB.cameraType = CameraType.Game;
		GEEBOBHLGNB.enabled = false;
		GEEBOBHLGNB.allowMSAA = false;
		GEEBOBHLGNB.useOcclusionCulling = false;
		UniversalAdditionalCameraData universalAdditionalCameraData = IJIDGLLFNIJ.AddComponent<UniversalAdditionalCameraData>();
		universalAdditionalCameraData.requiresColorOption = CameraOverrideOption.Off;
		universalAdditionalCameraData.requiresDepthOption = CameraOverrideOption.Off;
		universalAdditionalCameraData.renderShadows = false;
		universalAdditionalCameraData.renderPostProcessing = false;
		universalAdditionalCameraData.SetRenderer("ReflectionPlaneRenderData");
	}

	private Quaternion CADFEPDGGLO(CubemapFace IDBCAKBKFMN)
	{
		return IDBCAKBKFMN switch
		{
			CubemapFace.NegativeX => Quaternion.Euler(0f, -90f, 0f), 
			CubemapFace.PositiveX => Quaternion.Euler(0f, 90f, 0f), 
			CubemapFace.PositiveY => Quaternion.Euler(90f, 0f, 0f), 
			CubemapFace.NegativeY => Quaternion.Euler(-90f, 0f, 0f), 
			CubemapFace.PositiveZ => Quaternion.Euler(0f, 0f, 0f), 
			CubemapFace.NegativeZ => Quaternion.Euler(0f, -180f, 0f), 
			_ => Quaternion.identity, 
		};
	}

	private void FCMJKBHEPFO(ScriptableRenderContext LBAGFFMFJLC, Camera OIJBBNILBJH, Vector3 PPIHBCMMIKG, Matrix4x4 GPDLAFJEJPJ)
	{
		Vector3 vector = PPIHBCMMIKG + Vector3.up * m_planeOffset;
		Vector3 up = Vector3.up;
		float w = 0f - Vector3.Dot(up, vector) - m_ClipPlaneOffset;
		Vector4 iBONGBHBMHO = new Vector4(up.x, up.y, up.z, w);
		Matrix4x4 HMLDJCJEGLB = Matrix4x4.identity;
		HMLDJCJEGLB *= Matrix4x4.Scale(new Vector3(1f, -1f, 1f));
		GKEKCLCLFGC(ref HMLDJCJEGLB, iBONGBHBMHO);
		GEEBOBHLGNB.transform.forward = Vector3.Scale(OIJBBNILBJH.transform.forward, new Vector3(1f, -1f, 1f));
		GEEBOBHLGNB.worldToCameraMatrix = GPDLAFJEJPJ * HMLDJCJEGLB;
		Vector4 clipPlane = KEHLIIPGBBI(GEEBOBHLGNB, vector - Vector3.up * 0.1f, up, 1f);
		Matrix4x4 projectionMatrix = OIJBBNILBJH.CalculateObliqueMatrix(clipPlane);
		GEEBOBHLGNB.projectionMatrix = projectionMatrix;
		HPGGJFEIFIG hPGGJFEIFIG = new HPGGJFEIFIG();
		hPGGJFEIFIG.FEFCMDCNIAL();
		try
		{
			GEEBOBHLGNB.targetTexture = reflectionRT;
			FBLGOECNBDG.LBKPPLFJAJP(GEEBOBHLGNB);
		}
		finally
		{
			hPGGJFEIFIG.KCCFLHAEGFG();
		}
	}

	private void KDAMPHMPPIL(int FGCMPAFPBJP, int KLCPEBDGJAM, bool BGJJINOHKPM)
	{
		reflectionRT = FBLGOECNBDG.JLCBMPAIHCJ(reflectionRT, FGCMPAFPBJP, KLCPEBDGJAM, 24, RenderTextureFormat.ARGBHalf, null, JMBIMHFNJDD: false, BGJJINOHKPM);
	}

	public void PBOIOADMIBM(ScriptableRenderContext LBAGFFMFJLC, Camera OIJBBNILBJH, Vector3 PPIHBCMMIKG, float CFFHLJJNCAM, List<Material> DKIBOEKJJHB)
	{
		if (IJIDGLLFNIJ == null)
		{
			KLADHEIJKML();
		}
		DDECFIFKPLL(OIJBBNILBJH, CBEEPEPFIKB);
		int fGCMPAFPBJP = (int)Mathf.Min((float)OIJBBNILBJH.pixelWidth * CFFHLJJNCAM, 1024f);
		int kLCPEBDGJAM = (int)Mathf.Min((float)OIJBBNILBJH.pixelHeight * CFFHLJJNCAM, 1024f);
		KDAMPHMPPIL(fGCMPAFPBJP, kLCPEBDGJAM, BGJJINOHKPM: true);
		FCMJKBHEPFO(LBAGFFMFJLC, OIJBBNILBJH, PPIHBCMMIKG, OIJBBNILBJH.worldToCameraMatrix);
		foreach (Material item in DKIBOEKJJHB)
		{
			if (!(item == null))
			{
				item.SetTexture("KW_PlanarReflection", reflectionRT);
			}
		}
	}

	private Vector4 KEHLIIPGBBI(Camera FIDKFDAAMKD, Vector3 HIBJHKBGELE, Vector3 EDMLKCMJGCP, float FCJPKGAMKOD)
	{
		Vector3 point = HIBJHKBGELE + EDMLKCMJGCP * m_ClipPlaneOffset;
		Matrix4x4 worldToCameraMatrix = FIDKFDAAMKD.worldToCameraMatrix;
		Vector3 lhs = worldToCameraMatrix.MultiplyPoint(point);
		Vector3 rhs = worldToCameraMatrix.MultiplyVector(EDMLKCMJGCP).normalized * FCJPKGAMKOD;
		return new Vector4(rhs.x, rhs.y, rhs.z, 0f - Vector3.Dot(lhs, rhs));
	}

	private void OnDisable()
	{
		GCOIBHGFMOC();
	}

	private static float BELKLNPNPAE(float ACCGGGPIHAM)
	{
		if (ACCGGGPIHAM > 0f)
		{
			return 1f;
		}
		if (ACCGGGPIHAM < 0f)
		{
			return -1f;
		}
		return 0f;
	}

	private void FJPBELJCFGF(ScriptableRenderContext LBAGFFMFJLC, Camera OIJBBNILBJH, Vector3 PPIHBCMMIKG, CubemapFace IDBCAKBKFMN)
	{
		Matrix4x4 gPDLAFJEJPJ = Matrix4x4.Inverse(Matrix4x4.TRS(OIJBBNILBJH.transform.position, CADFEPDGGLO(IDBCAKBKFMN), new Vector3(1f, 1f, -1f)));
		FCMJKBHEPFO(LBAGFFMFJLC, OIJBBNILBJH, PPIHBCMMIKG, gPDLAFJEJPJ);
		Graphics.CopyTexture(reflectionRT, 0, reflectionCubemapRT, (int)IDBCAKBKFMN);
	}

	public void HGNPBOPBDAG(ScriptableRenderContext LBAGFFMFJLC, Camera OIJBBNILBJH, Vector3 PPIHBCMMIKG, float FIKGBNBAOAI, int JLDMBEMFEFC, int LJLDIEMFEOF, bool PKPAIMGCNJH, List<Material> DKIBOEKJJHB)
	{
		HJAFFFOCHBJ += FBLGOECNBDG.NOINMHMPKMJ();
		if (!BPKMPNHCDLO && HJAFFFOCHBJ < FIKGBNBAOAI / 6f)
		{
			return;
		}
		HJAFFFOCHBJ = 0f;
		if (IJIDGLLFNIJ == null)
		{
			KLADHEIJKML();
		}
		DDECFIFKPLL(OIJBBNILBJH, JLDMBEMFEFC);
		if (PKPAIMGCNJH)
		{
			GEEBOBHLGNB.clearFlags = CameraClearFlags.Color;
			GEEBOBHLGNB.backgroundColor = Color.black;
		}
		KDAMPHMPPIL(LJLDIEMFEOF, LJLDIEMFEOF, BGJJINOHKPM: false);
		MKIPBMDLGAK(LJLDIEMFEOF, LJLDIEMFEOF);
		float fieldOfView = GEEBOBHLGNB.fieldOfView;
		float aspect = GEEBOBHLGNB.aspect;
		GEEBOBHLGNB.fieldOfView = 90f;
		GEEBOBHLGNB.aspect = 1f;
		m_planeOffset = 0f;
		m_ClipPlaneOffset = 0f;
		if (BPKMPNHCDLO || FIKGBNBAOAI < 0.0001f)
		{
			FJPBELJCFGF(LBAGFFMFJLC, OIJBBNILBJH, PPIHBCMMIKG, CubemapFace.NegativeX);
			FJPBELJCFGF(LBAGFFMFJLC, OIJBBNILBJH, PPIHBCMMIKG, CubemapFace.NegativeZ);
			FJPBELJCFGF(LBAGFFMFJLC, OIJBBNILBJH, PPIHBCMMIKG, CubemapFace.PositiveX);
			FJPBELJCFGF(LBAGFFMFJLC, OIJBBNILBJH, PPIHBCMMIKG, CubemapFace.PositiveY);
			FJPBELJCFGF(LBAGFFMFJLC, OIJBBNILBJH, PPIHBCMMIKG, CubemapFace.PositiveZ);
		}
		else
		{
			int iDBCAKBKFMN = PIPGDEDLOEL[EHKDIOOEFAM];
			EHKDIOOEFAM = ((EHKDIOOEFAM < 4) ? (++EHKDIOOEFAM) : 0);
			FJPBELJCFGF(LBAGFFMFJLC, OIJBBNILBJH, PPIHBCMMIKG, (CubemapFace)iDBCAKBKFMN);
		}
		BPKMPNHCDLO = false;
		GEEBOBHLGNB.fieldOfView = fieldOfView;
		GEEBOBHLGNB.aspect = aspect;
		foreach (Material item in DKIBOEKJJHB)
		{
			if (!(item == null))
			{
				item.SetTexture("KW_ReflectionCube", reflectionCubemapRT);
			}
		}
	}
}
