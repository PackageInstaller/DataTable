using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Serialization;

[RequireComponent(typeof(LRawImage))]
public class LCaptureContainer : MonoBehaviour
{
	public enum ECaptureSizeMode
	{
		SpecifiedSize,
		Tier,
		RuntimeSet
	}

	private static GameObject s_worldRoot;

	[Tooltip("RT 尺寸来源模式")]
	[SerializeField]
	private ECaptureSizeMode sizeMode;

	[Tooltip("Tier 模式下申请的档位")]
	[SerializeField]
	public ERTTier tier;

	[FormerlySerializedAs("renderTexutreSize")]
	[SerializeField]
	private Vector2 renderTextureSize = new Vector2(256f, 256f);

	[Tooltip("勾选后使用 RectTransform 的实际尺寸作为申请尺寸，忽略 renderTextureSize 输入")]
	public bool useRectTransformSize;

	public Camera camera;

	public LRawImage rawImage;

	private Material m_rawImageMat;

	public int depthBuffer = 24;

	[SerializeField]
	private RenderTextureFormat format;

	private RenderTextureFormat m_oldformat;

	[Tooltip("让子节点的世界空间Scale为1")]
	public bool fixChildrenWorldScale = true;

	public bool moveChildrenToWorld;

	private bool m_isMovedToWorld;

	private readonly List<Transform> m_children = new List<Transform>();

	private RenderTexture m_renderTexture;

	private Vector2 m_lastRequestSize;

	private bool m_hasSetSize;

	public static GameObject WorldRoot
	{
		get
		{
			if (s_worldRoot == null)
			{
				s_worldRoot = new GameObject("[LCaptureContainer.WorldRoot]");
				s_worldRoot.transform.localPosition = Vector3.zero;
				s_worldRoot.transform.localRotation = Quaternion.identity;
				s_worldRoot.transform.localScale = Vector3.one;
				Object.DontDestroyOnLoad(s_worldRoot);
			}
			return s_worldRoot;
		}
	}

	private void Start()
	{
		if (fixChildrenWorldScale)
		{
			FixChildrenWorldScaleToOne();
		}
		if ((object)camera == null)
		{
			camera = GetComponentInChildren<Camera>();
		}
		if (moveChildrenToWorld)
		{
			MoveChildrenToWorld();
		}
		CreateAndSetupRenderTexture();
		if ((bool)rawImage && !m_rawImageMat)
		{
			m_rawImageMat = AssetManager.Instance.Instantiate("LCaptureContainer", rawImage.material);
			m_rawImageMat.EnableKeyword("FIX_TO_GAMMA");
			rawImage.material = m_rawImageMat;
		}
	}

	public void OnlyResetRtSize(Vector2 size)
	{
		renderTextureSize = size;
		m_hasSetSize = true;
		CreateAndSetupRenderTexture();
	}

	public void OnlyResetRtFormat(RenderTextureFormat rtFormat)
	{
		format = rtFormat;
		CreateAndSetupRenderTexture();
	}

	public void ResetRtSizeAndFormat(Vector2 size, RenderTextureFormat rtFormat)
	{
		renderTextureSize = size;
		format = rtFormat;
		m_hasSetSize = true;
		CreateAndSetupRenderTexture();
	}

	private void OnEnable()
	{
		m_oldformat = format;
		if (!m_renderTexture && (bool)camera)
		{
			CreateAndSetupRenderTexture();
		}
		if (m_isMovedToWorld)
		{
			SetChildrenActive(v: true);
		}
	}

	private void OnDisable()
	{
		ReleaseRenderTexture();
		if (m_isMovedToWorld)
		{
			SetChildrenActive(v: false);
		}
	}

	protected void OnDestroy()
	{
		ReleaseRenderTexture();
		if ((bool)m_rawImageMat)
		{
			AssetManager.Instance.DestroyInstantiatedObj(m_rawImageMat);
		}
		DestroyChildren();
	}

	private void Update()
	{
		if ((sizeMode != ECaptureSizeMode.RuntimeSet || m_hasSetSize) && (m_oldformat != format || !m_renderTexture || GetRenderTextureRealSize() != m_lastRequestSize))
		{
			CreateAndSetupRenderTexture();
		}
	}

	public void ReleaseRenderTexture()
	{
		if ((bool)m_renderTexture)
		{
			if ((bool)camera && camera.targetTexture == m_renderTexture)
			{
				camera.targetTexture = null;
			}
			if ((bool)rawImage && rawImage.texture == m_renderTexture)
			{
				rawImage.texture = null;
			}
			RTManager.Release(ref m_renderTexture);
		}
	}

	[ContextMenu("CreateAndSetupRenderTexture")]
	private void CreateAndSetupRenderTexture()
	{
		ReleaseRenderTexture();
		m_lastRequestSize = GetRenderTextureRealSize();
		if (sizeMode == ECaptureSizeMode.Tier)
		{
			m_renderTexture = RTManager.Get(tier, "LCaptureContainer", temp: true, depthBuffer, format);
		}
		else if (sizeMode == ECaptureSizeMode.SpecifiedSize || m_hasSetSize)
		{
			m_renderTexture = RTManager.GetBySize(Mathf.CeilToInt(m_lastRequestSize.x), Mathf.CeilToInt(m_lastRequestSize.y), "LCaptureContainer", temp: true, depthBuffer, format);
		}
		else
		{
			m_renderTexture = RTManager.GetBySize(4, 4, "LCaptureContainer", temp: true, depthBuffer, format);
		}
		if ((bool)rawImage)
		{
			rawImage.texture = m_renderTexture;
		}
		if ((bool)camera)
		{
			camera.targetTexture = m_renderTexture;
		}
		m_oldformat = format;
	}

	public Vector2 GetRenderTextureRealSize()
	{
		if (sizeMode == ECaptureSizeMode.Tier)
		{
			return new Vector2(Screen.width, Screen.height);
		}
		if (useRectTransformSize && transform is RectTransform { rect: var rect })
		{
			return rect.size;
		}
		return renderTextureSize;
	}

	public void ResetCamera(Camera camera)
	{
		this.camera = camera;
		if ((bool)camera)
		{
			camera.targetTexture = m_renderTexture;
		}
	}

	private void FixChildrenWorldScaleToOne()
	{
		foreach (Transform item in base.transform)
		{
			item.localScale = Vector3.one;
			Vector3 lossyScale = item.lossyScale;
			item.localScale = new Vector3(1f / lossyScale.x, 1f / lossyScale.y, 1f / lossyScale.z);
		}
	}

	private void MoveChildrenToWorld()
	{
		if (m_isMovedToWorld)
		{
			return;
		}
		m_children.Clear();
		foreach (Transform item in base.transform)
		{
			m_children.Add(item);
			item.SetParent(WorldRoot.transform, worldPositionStays: true);
		}
		m_isMovedToWorld = true;
	}

	private void MoveChildrenBack()
	{
		if (!m_isMovedToWorld)
		{
			return;
		}
		foreach (Transform child in m_children)
		{
			child.SetParent(transform, worldPositionStays: true);
		}
		m_children.Clear();
		m_isMovedToWorld = false;
	}

	private void SetChildrenActive(bool v)
	{
		foreach (Transform child in m_children)
		{
			if ((bool)child)
			{
				GameObject gameObject = child.gameObject;
				if (gameObject.activeSelf != v)
				{
					gameObject.SetActive(v);
				}
			}
		}
	}

	private void DestroyChildren()
	{
		foreach (Transform child in m_children)
		{
			if ((bool)child)
			{
				Object.Destroy(child.gameObject);
			}
		}
	}
}
