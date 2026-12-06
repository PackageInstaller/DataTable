using System;

namespace UnityEngine.Rendering.Universal;

[Serializable]
[VolumeComponentMenu("Post-processing/Temporal Anti-Aliasing")]
public class TemporalAntiAliasing : VolumeComponent, IPostProcessComponent
{
	public static bool s_GlobalEnable = true;

	public BoolParameter drawMotionVectors = new BoolParameter(value: false);

	public Vector2Parameter jitterIntensity = new Vector2Parameter(Vector2.one);

	public BoolParameter enableAlpha = new BoolParameter(value: false);

	public TAAQualityParameter TAAQuality = new TAAQualityParameter(TAAQualityEnum.Medium);

	public ClampedFloatParameter sharpen = new ClampedFloatParameter(5f, 0f, 20f);

	public BoolParameter debugButton = new BoolParameter(value: false);

	public ClampedFloatParameter debug = new ClampedFloatParameter(0.5f, 0f, 1f);

	private static int haltonIndex = 1;

	private static Vector2 lastOffset = Vector2.zero;

	public static Vector4 taaOffsets = Vector4.zero;

	public static Matrix4x4 jitteredProjectMatrix = Matrix4x4.identity;

	public bool IsActive()
	{
		if (s_GlobalEnable)
		{
			return active;
		}
		return false;
	}

	public bool IsTileCompatible()
	{
		return false;
	}

	private static float HaltonSeq(int prime, int index = 1)
	{
		float num = 0f;
		float num2 = 1f;
		for (int num3 = index; num3 > 0; num3 = (int)Mathf.Floor((float)num3 / (float)prime))
		{
			num2 /= (float)prime;
			num += num2 * (float)(num3 % prime);
		}
		return num;
	}

	private static Matrix4x4 GetJitteredMatrix(Camera camera, Vector2 matrixOffset, float renderScale)
	{
		if (camera.orthographic)
		{
			return GetJitteredOrthographicProjectionMatrix(camera, matrixOffset, renderScale);
		}
		return GetJitteredPerspectiveProjectionMatrix(camera, matrixOffset, renderScale);
	}

	public static Matrix4x4 GetJitteredPerspectiveProjectionMatrix(Camera camera, Vector2 matrixOffset, float renderScale)
	{
		matrixOffset.x /= (float)camera.pixelWidth * renderScale;
		matrixOffset.y /= (float)camera.pixelHeight * renderScale;
		Matrix4x4 nonJitteredProjectionMatrix = camera.nonJitteredProjectionMatrix;
		nonJitteredProjectionMatrix.set_Item(0, 2, matrixOffset.x);
		nonJitteredProjectionMatrix.set_Item(1, 2, matrixOffset.y);
		return nonJitteredProjectionMatrix;
	}

	public static Matrix4x4 GetJitteredOrthographicProjectionMatrix(Camera camera, Vector2 offset, float renderScale)
	{
		float orthographicSize = camera.orthographicSize;
		float num = orthographicSize * camera.aspect;
		offset.x *= num / ((float)camera.pixelWidth * renderScale);
		offset.y *= orthographicSize / ((float)camera.pixelHeight * renderScale);
		float left = offset.x - num;
		float right = offset.x + num;
		float top = offset.y + orthographicSize;
		float bottom = offset.y - orthographicSize;
		return Matrix4x4.Ortho(left, right, bottom, top, camera.nearClipPlane, camera.farClipPlane);
	}

	public static void GetJitterParameters(CameraData cameraData, Vector2 jitterIntensity)
	{
		Camera camera = cameraData.camera;
		haltonIndex = (haltonIndex + 1) & 0x3FF;
		Vector2 vector = new Vector2(HaltonSeq(2, haltonIndex + 1) - 0.5f, HaltonSeq(3, haltonIndex + 1) - 0.5f);
		float renderScale = cameraData.renderScale;
		Vector2 vector2 = new Vector2(vector.x, vector.y) * jitterIntensity * 2f;
		Matrix4x4 jitteredMatrix = GetJitteredMatrix(camera, vector2, renderScale);
		Vector2 vector3 = 0.5f * vector2;
		jitteredProjectMatrix = jitteredMatrix;
		taaOffsets = new Vector4(vector3.x, vector3.y, lastOffset.x, lastOffset.y);
		lastOffset = vector3;
	}
}
