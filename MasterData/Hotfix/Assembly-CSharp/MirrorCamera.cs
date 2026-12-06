using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class MirrorCamera : MonoBehaviour
{
	public GameObject mirror;

	public bool flipYAxis;

	public int pixelLights = 1;

	public int textureSize = 256;

	public float clipPlaneOffset = 0.07f;

	public LayerMask reflectLayers = -1;

	private Camera MPLLCBBBEAI;

	private RenderTexture HHIJMEHIKKG;

	private int MNCDLKEIGDK;

	private static bool BHOGDLNGMCJ;

	public RenderTexture APGDOBGPBLP => HHIJMEHIKKG;

	private void ENMECCIOGPM(int MICLJJNHJEA)
	{
		MPLLCBBBEAI.targetTexture = null;
		if (HHIJMEHIKKG != null)
		{
			UnityEngine.Object.DestroyImmediate(HHIJMEHIKKG);
		}
		HHIJMEHIKKG = new RenderTexture(MICLJJNHJEA, MICLJJNHJEA, 16);
		HHIJMEHIKKG.name = "__MirrorReflection" + GetInstanceID();
		HHIJMEHIKKG.isPowerOfTwo = true;
		HHIJMEHIKKG.hideFlags = HideFlags.DontSave;
		MPLLCBBBEAI.targetTexture = HHIJMEHIKKG;
	}

	private Vector4 KEHLIIPGBBI(Camera FIDKFDAAMKD, Vector3 HIBJHKBGELE, Vector3 EDMLKCMJGCP, float FCJPKGAMKOD)
	{
		Vector3 point = HIBJHKBGELE + EDMLKCMJGCP * clipPlaneOffset;
		Matrix4x4 worldToCameraMatrix = FIDKFDAAMKD.worldToCameraMatrix;
		Vector3 lhs = worldToCameraMatrix.MultiplyPoint(point);
		Vector3 rhs = worldToCameraMatrix.MultiplyVector(EDMLKCMJGCP).normalized * FCJPKGAMKOD;
		return new Vector4(rhs.x, rhs.y, rhs.z, 0f - Vector3.Dot(lhs, rhs));
	}

	public void CMDIAGMCCOO()
	{
		if (mirror == null)
		{
			return;
		}
		Camera current = Camera.current;
		if (current == null || BHOGDLNGMCJ)
		{
			return;
		}
		BHOGDLNGMCJ = true;
		if (HHIJMEHIKKG == null || HHIJMEHIKKG.width != textureSize)
		{
			ENMECCIOGPM(textureSize);
		}
		if (!(HHIJMEHIKKG == null))
		{
			Vector3 position = mirror.transform.position;
			Vector3 vector = mirror.transform.up;
			if (flipYAxis)
			{
				vector = -vector;
			}
			int pixelLightCount = QualitySettings.pixelLightCount;
			QualitySettings.pixelLightCount = pixelLights;
			ShadowQuality shadows = QualitySettings.shadows;
			QualitySettings.shadows = ShadowQuality.Disable;
			bool softVegetation = QualitySettings.softVegetation;
			QualitySettings.softVegetation = false;
			Vector4 iBONGBHBMHO = new Vector4(w: 0f - Vector3.Dot(vector, position) - clipPlaneOffset, x: vector.x, y: vector.y, z: vector.z);
			Matrix4x4 HMLDJCJEGLB = Matrix4x4.zero;
			GKEKCLCLFGC(ref HMLDJCJEGLB, iBONGBHBMHO);
			Vector3 position2 = current.transform.position;
			Vector3 position3 = HMLDJCJEGLB.MultiplyPoint(position2);
			MPLLCBBBEAI.worldToCameraMatrix = current.worldToCameraMatrix * HMLDJCJEGLB;
			Vector4 clipPlane = KEHLIIPGBBI(MPLLCBBBEAI, position, vector, 1f);
			Matrix4x4 projectionMatrix = current.CalculateObliqueMatrix(clipPlane);
			MPLLCBBBEAI.projectionMatrix = projectionMatrix;
			MPLLCBBBEAI.cullingMask = reflectLayers.value;
			MPLLCBBBEAI.targetTexture = HHIJMEHIKKG;
			GL.invertCulling = true;
			MPLLCBBBEAI.transform.position = position3;
			Vector3 eulerAngles = current.transform.eulerAngles;
			MPLLCBBBEAI.transform.eulerAngles = new Vector3(0f, eulerAngles.y, eulerAngles.z);
			MPLLCBBBEAI.Render();
			MPLLCBBBEAI.transform.position = position2;
			GL.invertCulling = false;
			QualitySettings.pixelLightCount = pixelLightCount;
			QualitySettings.shadows = shadows;
			QualitySettings.softVegetation = softVegetation;
			BHOGDLNGMCJ = false;
		}
	}

	private void Start()
	{
		if (MPLLCBBBEAI == null)
		{
			MPLLCBBBEAI = GetComponent<Camera>();
			if (MPLLCBBBEAI == null)
			{
				return;
			}
			MPLLCBBBEAI.depthTextureMode = DepthTextureMode.None;
		}
		Singleton<EAKLFIJDEMJ>.Instance.HPAAGBKDNIC(this);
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

	private void OOLMLLCOADE(Camera IKFIGPANENK, Camera IHGGDAAAJIO)
	{
		if (IHGGDAAAJIO == null)
		{
			return;
		}
		IHGGDAAAJIO.clearFlags = IKFIGPANENK.clearFlags;
		IHGGDAAAJIO.backgroundColor = IKFIGPANENK.backgroundColor;
		if (IKFIGPANENK.clearFlags == CameraClearFlags.Skybox)
		{
			Skybox skybox = IKFIGPANENK.GetComponent(typeof(Skybox)) as Skybox;
			Skybox skybox2 = IHGGDAAAJIO.GetComponent(typeof(Skybox)) as Skybox;
			if (!skybox || !skybox.material)
			{
				skybox2.enabled = false;
			}
			else
			{
				skybox2.enabled = true;
				skybox2.material = skybox.material;
			}
		}
		IHGGDAAAJIO.farClipPlane = IKFIGPANENK.farClipPlane;
		IHGGDAAAJIO.nearClipPlane = IKFIGPANENK.nearClipPlane;
		IHGGDAAAJIO.orthographic = IKFIGPANENK.orthographic;
		IHGGDAAAJIO.fieldOfView = IKFIGPANENK.fieldOfView;
		IHGGDAAAJIO.aspect = IKFIGPANENK.aspect;
		IHGGDAAAJIO.orthographicSize = IKFIGPANENK.orthographicSize;
	}

	private void BGEOHDGJPOC()
	{
		if (MPLLCBBBEAI != null)
		{
			MPLLCBBBEAI.targetTexture = null;
		}
		if (HHIJMEHIKKG != null)
		{
			UnityEngine.Object.Destroy(HHIJMEHIKKG);
			HHIJMEHIKKG = null;
		}
	}
}
