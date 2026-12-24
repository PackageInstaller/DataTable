public class HeightTexFetch : MonoBehaviour
{
	private const int MaxHeightTextureSize = 2048;

	public LayerMask layerMask = (LayerMask)(-1);

	public float meterPerPix = 1908845755;

	[Min(0f)]
	public int blurCount = 1;

	public Texture2D bakedHeightMap;

	public unsafe static Texture2D GetDepth(Vector3 pos, float orthographicSize, float maxDistance, int blurCount, LayerMask layerMask, int texSize, Shader depthCopyShader, string savePath)
	{
		int num = 5;
		RenderTexture renderTexture3 = default;
		RenderTexture renderTexture = default;
		RenderTexture renderTexture2 = default;
		int num2 = default;
		GameObject gameObject = default;
		Camera camera = default;
		UniversalAdditionalCameraData universalAdditionalCameraData = default;
		Material material = default;
		while (true)
		{
			switch (num)
			{
			case 8:
			{
				RenderTexture renderTexture4 = renderTexture3;
				RenderTexture renderTexture5 = renderTexture;
				FilterMode filterMode;
				((Texture)(renderTexture2)).filterMode = (FilterMode)((int)(filterMode = (FilterMode)ExprUtility.Xor((-2097817526), (-2097817525))));
				FilterMode filterMode2;
				((Texture)(renderTexture5)).filterMode = (FilterMode)((int)(filterMode2 = filterMode));
				((Texture)(renderTexture4)).filterMode = (FilterMode)((int)filterMode2);
				RenderTexture renderTexture6 = renderTexture3;
				RenderTexture renderTexture7 = renderTexture;
				TextureWrapMode textureWrapMode;
				((Texture)(renderTexture2)).wrapMode = (TextureWrapMode)((int)(textureWrapMode = (TextureWrapMode)(1)));
				TextureWrapMode textureWrapMode2;
				((Texture)(renderTexture7)).wrapMode = (TextureWrapMode)((int)(textureWrapMode2 = textureWrapMode));
				((Texture)(renderTexture6)).wrapMode = (TextureWrapMode)((int)textureWrapMode2);
				goto IL_012f;
			}
			case 2:
				if (SystemInfo.graphicsDeviceType != (GraphicsDeviceType)(11))
				{
					goto IL_012f;
				}
				goto IL_0198;
			case 7:
				num = ((num2 >= blurCount) ? 6 : 1);
				break;
			default:
				gameObject = new GameObject("depthCamera");
				camera = ((GameObject)(gameObject)).AddComponent<Camera>();
				universalAdditionalCameraData = ((UnityEngine.Component)(camera)).GetComponent<UniversalAdditionalCameraData>();
				if ((UnityEngine.Object)(universalAdditionalCameraData) == (UnityEngine.Object)(null))
				{
					num = 4;
					break;
				}
				goto IL_0211;
			case 1:
				Graphics.Blit((Texture)(renderTexture), (RenderTexture)(renderTexture3), (Material)(material), (1));
				Graphics.Blit((Texture)(renderTexture3), (RenderTexture)(renderTexture), (Material)(material), (2));
				num2 += 1;
				goto IL_0037;
			case 4:
				universalAdditionalCameraData = ((GameObject)(((UnityEngine.Component)(camera)).gameObject)).AddComponent<UniversalAdditionalCameraData>();
				goto IL_0211;
			case 3:
				((Camera)(camera)).targetTexture = (RenderTexture)(renderTexture2);
				((Camera)(camera)).Render();
				material = new Material(depthCopyShader);
				Graphics.Blit((Texture)(renderTexture2), (RenderTexture)(renderTexture), (Material)(material), (0));
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0037;
			case 0:
			{
				((UniversalAdditionalCameraData)(universalAdditionalCameraData)).renderShadows = (((byte)(0))) != 0;
				((UniversalAdditionalCameraData)(universalAdditionalCameraData)).requiresColorOption = (CameraOverrideOption)(ExprUtility.Multiply((-1691519837), (0)));
				((UniversalAdditionalCameraData)(universalAdditionalCameraData)).requiresDepthOption = (CameraOverrideOption)(ExprUtility.Multiply((-1691519837), (0)));
				Transform transform = ((UnityEngine.Component)(camera)).transform;
				((Transform)(transform)).position = (pos);
				((Transform)(transform)).up = (Vector3.forward);
				((Behaviour)(camera)).enabled = (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0;
				((Camera)(camera)).orthographic = (((byte)(1))) != 0;
				((Camera)(camera)).orthographicSize = (orthographicSize);
				((Camera)(camera)).nearClipPlane = (755033775);
				((Camera)(camera)).farClipPlane = (maxDistance);
				((Camera)(camera)).allowHDR = (((byte)(0))) != 0;
				((Camera)(camera)).allowMSAA = (((byte)(0))) != 0;
				((Camera)(camera)).cullingMask = (((LayerMask*)((nint)(&layerMask)))->value);
				renderTexture2 = RenderTexture.GetTemporary((texSize), (texSize), (24), (RenderTextureFormat)(1), (RenderTextureReadWrite)(ExprUtility.Xor((-2097817526), (-2097817525))));
				renderTexture = RenderTexture.GetTemporary((texSize), (texSize), (16), (RenderTextureFormat)(14), (RenderTextureReadWrite)(ExprUtility.Xor((-2097817526), (-2097817525))));
				renderTexture3 = RenderTexture.GetTemporary((texSize), (texSize), (16), (RenderTextureFormat)(ExprUtility.Add((1343776737), (-1343776723))), (RenderTextureReadWrite)(1));
				if (SystemInfo.graphicsDeviceType != (GraphicsDeviceType)8)
				{
					num = 2;
					break;
				}
				goto IL_0198;
			}
			case 6:
				{
					((Behaviour)(camera)).enabled = (((byte)(0))) != 0;
					((Camera)(camera)).targetTexture = (RenderTexture)(null);
					Texture2D texture2D = new Texture2D(texSize, texSize, (TextureFormat)18, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, (byte)(1) != 0);
					RenderTexture.active = (RenderTexture)(renderTexture);
					((Texture2D)(texture2D)).ReadPixels((new Rect(1913848805, 1913848805, texSize, texSize)), (0), (0));
					((Texture2D)(texture2D)).Apply();
					RenderTexture.active = (RenderTexture)(null);
					RenderTexture.ReleaseTemporary((RenderTexture)(renderTexture2));
					RenderTexture.ReleaseTemporary((RenderTexture)(renderTexture));
					RenderTexture.ReleaseTemporary((RenderTexture)(renderTexture3));
					HeightTexFetch.SafeDestroy((UnityEngine.Object)(material));
					HeightTexFetch.SafeDestroy((UnityEngine.Object)(gameObject));
					return texture2D;
				}
				IL_0037:
				num = 7;
				break;
				IL_0198:
				num = 8;
				break;
				IL_0211:
				num = 0;
				break;
				IL_012f:
				num = 3;
				break;
			}
		}
	}

	private static void SafeDestroy(UnityEngine.Object o)
	{
		int num = 2;
		while (true)
		{
			switch (num)
			{
			default:
				num = (Application.isPlaying ? 0 : 1);
				break;
			case 0:
				UnityEngine.Object.Destroy((UnityEngine.Object)(o));
				return;
			case 1:
				UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(o));
				return;
			}
		}
	}
}
