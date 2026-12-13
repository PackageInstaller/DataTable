using UnityEngine;
using UnityEngine.Rendering;

[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class CameraRenderRT : MonoBehaviour
{
	private Camera m_Cam;

	private CommandBuffer m_Buf;

	private int miScreenCopyID;

	private void Awake()
	{
		miScreenCopyID = Shader.PropertyToID("_ScreenCopyTexture");
		m_Cam = gameObject.GetComponent<Camera>();
	}

	private void Cleanup()
	{
		if (m_Buf != null)
		{
			m_Buf.ReleaseTemporaryRT(miScreenCopyID);
			if (m_Cam != null)
			{
				m_Cam.RemoveCommandBuffer(CameraEvent.AfterSkybox, m_Buf);
			}
			m_Buf.Clear();
			m_Buf.Dispose();
			m_Buf = null;
		}
	}

	private void OnEnable()
	{
		ActiveCommand();
	}

	private void OnDisable()
	{
		Cleanup();
	}

	private void ActiveCommand()
	{
		if (!gameObject.activeInHierarchy || !enabled)
		{
			Cleanup();
		}
		else if (m_Buf == null)
		{
			m_Buf = new CommandBuffer();
			m_Buf.name = "Grab screen";
			m_Buf.GetTemporaryRT(miScreenCopyID, m_Cam.pixelWidth, m_Cam.pixelHeight, 0, FilterMode.Bilinear, RenderTextureFormat.Default);
			m_Buf.Blit(BuiltinRenderTextureType.CurrentActive, miScreenCopyID);
			m_Buf.SetGlobalTexture("_GrabAfterOpaqueTexture", miScreenCopyID);
			m_Cam.AddCommandBuffer(CameraEvent.AfterSkybox, m_Buf);
		}
	}

	private void OnDestroy()
	{
		Cleanup();
	}
}
