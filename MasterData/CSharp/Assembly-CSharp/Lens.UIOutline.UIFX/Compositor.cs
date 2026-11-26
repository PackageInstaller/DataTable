using Azur.Gameplay.Core.Asset;
using UnityEngine;

namespace Lens.UIOutline.UIFX;

internal class Compositor
{
	private static class ShaderPass
	{
		internal const int AlphaBlendedToPremultipliedAlpha = 0;
	}

	private const string CompositeShaderPath = "Hidden/Lens Render Pipeline/UI/Composite";

	private RenderTexture _rtRawSource;

	private RenderTexture _composite;

	private Matrix4x4 _projectionMatrix;

	private RenderTexture _prevRT;

	private Material _compositeMaterial;

	private Camera _prevCamera;

	private Matrix4x4 _viewMatrix;

	public void FreeResources()
	{
		RenderTextureHelper.ReleaseTemporary(ref _composite);
		RenderTextureHelper.ReleaseTemporary(ref _rtRawSource);
		if (_compositeMaterial != null)
		{
			AssetManager.Instance.DestroyNewAsset(_compositeMaterial);
			_compositeMaterial = null;
		}
	}

	public bool Start(Camera camera, RectInt textureRect)
	{
		if (_compositeMaterial == null)
		{
			_compositeMaterial = AssetManager.Instance.NewMaterial("Compositor", Shader.Find("Hidden/Lens Render Pipeline/UI/Composite"));
		}
		if (textureRect.width > Filters.GetMaxiumumTextureSize() || textureRect.height > Filters.GetMaxiumumTextureSize())
		{
			return false;
		}
		if (_composite != null && (_composite.width != textureRect.width || _composite.height != textureRect.height))
		{
			RenderTextureHelper.ReleaseTemporary(ref _composite);
		}
		if (textureRect.width <= 0 || textureRect.height <= 0)
		{
			return false;
		}
		if (_composite == null)
		{
			RenderTextureFormat format = RenderTextureFormat.ARGBHalf;
			if ((Filters.PerfHint & PerformanceHint.UseLessPrecision) != 0)
			{
				format = RenderTextureFormat.ARGB32;
			}
			_composite = RenderTexture.GetTemporary(textureRect.width, textureRect.height, 0, format, RenderTextureReadWrite.Linear);
			_composite.wrapMode = TextureWrapMode.Clamp;
		}
		if (camera == null)
		{
			_projectionMatrix = Matrix4x4.Ortho(textureRect.xMin, textureRect.xMax, textureRect.yMin, textureRect.yMax, -1000f, 1000f);
		}
		else
		{
			Rect zero = Rect.zero;
			zero.x = textureRect.x;
			zero.y = textureRect.y;
			zero.xMax = textureRect.xMax;
			zero.yMax = textureRect.yMax;
			zero.x -= camera.pixelRect.x;
			zero.y -= camera.pixelRect.y;
			zero.x /= camera.pixelWidth;
			zero.y /= camera.pixelHeight;
			zero.width /= camera.pixelWidth;
			zero.height /= camera.pixelHeight;
			float num = 1f / zero.width;
			float num2 = 1f / zero.height;
			Matrix4x4 matrix4x = Matrix4x4.Translate(new Vector3((0f - zero.x) * 2f * num, (0f - zero.y) * 2f * num2, 0f));
			Matrix4x4 matrix4x2 = Matrix4x4.Translate(new Vector3(num - 1f, num2 - 1f, 0f)) * Matrix4x4.Scale(new Vector3(num, num2, 1f));
			_projectionMatrix = matrix4x * matrix4x2 * camera.projectionMatrix;
		}
		_prevRT = RenderTexture.active;
		_viewMatrix = Matrix4x4.identity;
		if ((bool)camera)
		{
			_viewMatrix = camera.worldToCameraMatrix;
		}
		else
		{
			_viewMatrix = Matrix4x4.TRS(new Vector3(0f, 0f, -10f), Quaternion.identity, Vector3.one);
		}
		if (Camera.current != null)
		{
			_prevCamera = Camera.current;
			_prevCamera.worldToCameraMatrix = _viewMatrix;
		}
		RenderTexture.active = _composite;
		GL.Clear(clearDepth: false, clearColor: true, Color.clear);
		return true;
	}

	public void End()
	{
		_composite.IncrementUpdateCount();
		if ((bool)_prevCamera)
		{
			_prevCamera.ResetWorldToCameraMatrix();
			_prevCamera = null;
		}
		RenderTexture.active = _prevRT;
	}

	public void AddMesh(Transform xform, Mesh mesh, Material material, bool materialOutputPremultipliedAlpha)
	{
		if ((bool)mesh && (bool)material)
		{
			if (materialOutputPremultipliedAlpha)
			{
				RenderMeshDirectly(xform, mesh, material);
				return;
			}
			int pass = 0;
			RenderMeshWithAdjustment(xform, mesh, material, pass);
		}
	}

	private void RenderMeshDirectly(Transform xform, Mesh mesh, Material material)
	{
		RenderTexture.active = _composite;
		RenderMeshToActiveTarget(xform, mesh, material);
	}

	private void RenderMeshWithAdjustment(Transform xform, Mesh mesh, Material material, int pass)
	{
		_rtRawSource = RenderTexture.GetTemporary(_composite.width, _composite.height, 0, _composite.format, RenderTextureReadWrite.Linear);
		RenderTexture.active = _rtRawSource;
		GL.Clear(clearDepth: false, clearColor: true, Color.clear);
		RenderMeshToActiveTarget(xform, mesh, material);
		_rtRawSource.IncrementUpdateCount();
		Graphics.Blit(_rtRawSource, _composite, _compositeMaterial, pass);
		RenderTextureHelper.ReleaseTemporary(ref _rtRawSource);
	}

	private void RenderMeshToActiveTarget(Transform xform, Mesh mesh, Material material)
	{
		GL.PushMatrix();
		GL.LoadIdentity();
		GL.modelview = _viewMatrix;
		GL.LoadProjectionMatrix(GL.GetGPUProjectionMatrix(_projectionMatrix, renderIntoTexture: false));
		for (int i = 0; i < material.passCount; i++)
		{
			if (material.SetPass(i))
			{
				Graphics.DrawMeshNow(mesh, xform.localToWorldMatrix);
			}
		}
		GL.PopMatrix();
	}

	public RenderTexture GetTexture()
	{
		return _composite;
	}
}
