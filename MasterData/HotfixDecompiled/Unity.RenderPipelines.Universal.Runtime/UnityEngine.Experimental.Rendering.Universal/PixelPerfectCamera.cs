namespace UnityEngine.Experimental.Rendering.Universal
{
	[RequireComponent(typeof(Camera))]
	[DisallowMultipleComponent]
	[HelpURL("https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@latest/index.html?subfolder=/manual/2d-pixelperfect.html%23properties")]
	[MovedFrom("UnityEngine.Experimental.Rendering")]
	[AddComponentMenu("Rendering/2D/Pixel Perfect Camera")]
	[ExecuteInEditMode]
	public class PixelPerfectCamera : MonoBehaviour, IPixelPerfectCamera, ISerializationCallbackReceiver
	{
		public enum CropFrame
		{
			None,
			Pillarbox,
			Letterbox,
			Windowbox,
			StretchFill
		}

		public enum GridSnapping
		{
			None,
			PixelSnapping,
			UpscaleRenderTexture
		}

		public enum PixelPerfectFilterMode
		{
			RetroAA,
			Point
		}

		private enum ComponentVersions
		{
			Version_Unserialized,
			Version_1
		}

		[SerializeField]
		private int m_AssetsPPU = 100;

		[SerializeField]
		private int m_RefResolutionX = 320;

		[SerializeField]
		private int m_RefResolutionY = 180;

		[SerializeField]
		private CropFrame m_CropFrame;

		[SerializeField]
		private GridSnapping m_GridSnapping;

		[SerializeField]
		private PixelPerfectFilterMode m_FilterMode;

		private Camera m_Camera;

		private PixelPerfectCameraInternal m_Internal;

		private bool m_CinemachineCompatibilityMode;

		public CropFrame cropFrame
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(178))
				{
					return WrappersManagerImpl.GetPatch(178).__Gen_Wrap_55(this);
				}
				return m_CropFrame;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(179))
				{
					WrappersManagerImpl.GetPatch(179).__Gen_Wrap_56(this, value);
				}
				else
				{
					m_CropFrame = value;
				}
			}
		}

		public GridSnapping gridSnapping
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(180))
				{
					return WrappersManagerImpl.GetPatch(180).__Gen_Wrap_57(this);
				}
				return m_GridSnapping;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(181))
				{
					WrappersManagerImpl.GetPatch(181).__Gen_Wrap_58(this, value);
				}
				else
				{
					m_GridSnapping = value;
				}
			}
		}

		public float orthographicSize
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(182))
				{
					return WrappersManagerImpl.GetPatch(182).__Gen_Wrap_7(this);
				}
				return m_Internal.orthoSize;
			}
		}

		public int assetsPPU
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(183))
				{
					return WrappersManagerImpl.GetPatch(183).__Gen_Wrap_12(this);
				}
				return m_AssetsPPU;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(184))
				{
					WrappersManagerImpl.GetPatch(184).__Gen_Wrap_14(this, value);
				}
				else
				{
					m_AssetsPPU = ((value <= 0) ? 1 : value);
				}
			}
		}

		public int refResolutionX
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(185))
				{
					return WrappersManagerImpl.GetPatch(185).__Gen_Wrap_12(this);
				}
				return m_RefResolutionX;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(186))
				{
					WrappersManagerImpl.GetPatch(186).__Gen_Wrap_14(this, value);
				}
				else
				{
					m_RefResolutionX = ((value <= 0) ? 1 : value);
				}
			}
		}

		public int refResolutionY
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(187))
				{
					return WrappersManagerImpl.GetPatch(187).__Gen_Wrap_12(this);
				}
				return m_RefResolutionY;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(188))
				{
					WrappersManagerImpl.GetPatch(188).__Gen_Wrap_14(this, value);
				}
				else
				{
					m_RefResolutionY = ((value <= 0) ? 1 : value);
				}
			}
		}

		[Obsolete("Use gridSnapping instead", false)]
		public bool upscaleRT
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(189))
				{
					return WrappersManagerImpl.GetPatch(189).__Gen_Wrap_0(this);
				}
				return m_GridSnapping == GridSnapping.UpscaleRenderTexture;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(190))
				{
					WrappersManagerImpl.GetPatch(190).__Gen_Wrap_30(this, value);
				}
				else
				{
					m_GridSnapping = (value ? GridSnapping.UpscaleRenderTexture : GridSnapping.None);
				}
			}
		}

		[Obsolete("Use gridSnapping instead", false)]
		public bool pixelSnapping
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(191))
				{
					return WrappersManagerImpl.GetPatch(191).__Gen_Wrap_0(this);
				}
				return m_GridSnapping == GridSnapping.PixelSnapping;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(192))
				{
					WrappersManagerImpl.GetPatch(192).__Gen_Wrap_30(this, value);
				}
				else
				{
					m_GridSnapping = (value ? GridSnapping.PixelSnapping : GridSnapping.None);
				}
			}
		}

		[Obsolete("Use cropFrame instead", false)]
		public bool cropFrameX
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(193))
				{
					return WrappersManagerImpl.GetPatch(193).__Gen_Wrap_0(this);
				}
				if (m_CropFrame != CropFrame.StretchFill && m_CropFrame != CropFrame.Windowbox)
				{
					return m_CropFrame == CropFrame.Pillarbox;
				}
				return true;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(194))
				{
					WrappersManagerImpl.GetPatch(194).__Gen_Wrap_30(this, value);
				}
				else if (value)
				{
					if (m_CropFrame == CropFrame.None)
					{
						m_CropFrame = CropFrame.Pillarbox;
					}
					else if (m_CropFrame == CropFrame.Letterbox)
					{
						m_CropFrame = CropFrame.Windowbox;
					}
				}
				else if (m_CropFrame == CropFrame.Pillarbox)
				{
					m_CropFrame = CropFrame.None;
				}
				else if (m_CropFrame == CropFrame.Windowbox || m_CropFrame == CropFrame.StretchFill)
				{
					m_CropFrame = CropFrame.Letterbox;
				}
			}
		}

		[Obsolete("Use cropFrame instead", false)]
		public bool cropFrameY
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(195))
				{
					return WrappersManagerImpl.GetPatch(195).__Gen_Wrap_0(this);
				}
				if (m_CropFrame != CropFrame.StretchFill && m_CropFrame != CropFrame.Windowbox)
				{
					return m_CropFrame == CropFrame.Letterbox;
				}
				return true;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(196))
				{
					WrappersManagerImpl.GetPatch(196).__Gen_Wrap_30(this, value);
				}
				else if (value)
				{
					if (m_CropFrame == CropFrame.None)
					{
						m_CropFrame = CropFrame.Letterbox;
					}
					else if (m_CropFrame == CropFrame.Pillarbox)
					{
						m_CropFrame = CropFrame.Windowbox;
					}
				}
				else if (m_CropFrame == CropFrame.Letterbox)
				{
					m_CropFrame = CropFrame.None;
				}
				else if (m_CropFrame == CropFrame.Windowbox || m_CropFrame == CropFrame.StretchFill)
				{
					m_CropFrame = CropFrame.Pillarbox;
				}
			}
		}

		[Obsolete("Use cropFrame instead", false)]
		public bool stretchFill
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(197))
				{
					return WrappersManagerImpl.GetPatch(197).__Gen_Wrap_0(this);
				}
				return m_CropFrame == CropFrame.StretchFill;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(198))
				{
					WrappersManagerImpl.GetPatch(198).__Gen_Wrap_30(this, value);
				}
				else if (value)
				{
					m_CropFrame = CropFrame.StretchFill;
				}
				else
				{
					m_CropFrame = CropFrame.Windowbox;
				}
			}
		}

		public int pixelRatio
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(199))
				{
					return WrappersManagerImpl.GetPatch(199).__Gen_Wrap_12(this);
				}
				if (m_CinemachineCompatibilityMode)
				{
					if (m_GridSnapping == GridSnapping.UpscaleRenderTexture)
					{
						return m_Internal.zoom * m_Internal.cinemachineVCamZoom;
					}
					return m_Internal.cinemachineVCamZoom;
				}
				return m_Internal.zoom;
			}
		}

		public bool requiresUpscalePass
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(200))
				{
					return WrappersManagerImpl.GetPatch(200).__Gen_Wrap_0(this);
				}
				return m_Internal.requiresUpscaling;
			}
		}

		internal FilterMode finalBlitFilterMode
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(204))
				{
					return WrappersManagerImpl.GetPatch(204).__Gen_Wrap_61(this);
				}
				if (m_FilterMode != PixelPerfectFilterMode.RetroAA)
				{
					return FilterMode.Point;
				}
				return FilterMode.Bilinear;
			}
		}

		internal Vector2Int offscreenRTSize
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(205))
				{
					return WrappersManagerImpl.GetPatch(205).__Gen_Wrap_62(this);
				}
				return new Vector2Int(m_Internal.offscreenRTWidth, m_Internal.offscreenRTHeight);
			}
		}

		private Vector2Int cameraRTSize
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(206))
				{
					return WrappersManagerImpl.GetPatch(206).__Gen_Wrap_62(this);
				}
				RenderTexture targetTexture = m_Camera.targetTexture;
				if (!(targetTexture == null))
				{
					return new Vector2Int(targetTexture.width, targetTexture.height);
				}
				return new Vector2Int(Screen.width, Screen.height);
			}
		}

		public Vector3 RoundToPixel(Vector3 position)
		{
			if (WrappersManagerImpl.IsPatched(201))
			{
				return WrappersManagerImpl.GetPatch(201).__Gen_Wrap_59(this, position);
			}
			float unitsPerPixel = m_Internal.unitsPerPixel;
			if (unitsPerPixel == 0f)
			{
				return position;
			}
			Vector3 result = default;
			result.x = Mathf.Round(position.x / unitsPerPixel) * unitsPerPixel;
			result.y = Mathf.Round(position.y / unitsPerPixel) * unitsPerPixel;
			result.z = Mathf.Round(position.z / unitsPerPixel) * unitsPerPixel;
			return result;
		}

		public float CorrectCinemachineOrthoSize(float targetOrthoSize)
		{
			if (WrappersManagerImpl.IsPatched(202))
			{
				return WrappersManagerImpl.GetPatch(202).__Gen_Wrap_60(this, targetOrthoSize);
			}
			m_CinemachineCompatibilityMode = true;
			if (m_Internal == null)
			{
				return targetOrthoSize;
			}
			return m_Internal.CorrectCinemachineOrthoSize(targetOrthoSize);
		}

		private void PixelSnap()
		{
			if (WrappersManagerImpl.IsPatched(207))
			{
				WrappersManagerImpl.GetPatch(207).__Gen_Wrap_1(this);
				return;
			}
			Vector3 position = m_Camera.transform.position;
			Vector3 vector = RoundToPixel(position) - position;
			vector.z = 0f - vector.z;
			Matrix4x4 inverse = Matrix4x4.TRS(position + vector, Quaternion.identity, Vector3.one).inverse;
			Matrix4x4 inverse2 = Matrix4x4.Rotate(m_Camera.transform.rotation).inverse;
			Matrix4x4 matrix4x = Matrix4x4.Scale(new Vector3(1f, 1f, -1f));
			m_Camera.worldToCameraMatrix = matrix4x * inverse2 * inverse;
		}

		private void Awake()
		{
			if (WrappersManagerImpl.IsPatched(208))
			{
				WrappersManagerImpl.GetPatch(208).__Gen_Wrap_1(this);
				return;
			}
			m_Camera = GetComponent<Camera>();
			m_Internal = new PixelPerfectCameraInternal(this);
			UpdateCameraProperties();
		}

		private void UpdateCameraProperties()
		{
			if (WrappersManagerImpl.IsPatched(209))
			{
				WrappersManagerImpl.GetPatch(209).__Gen_Wrap_1(this);
				return;
			}
			Vector2Int vector2Int = cameraRTSize;
			m_Internal.CalculateCameraProperties(vector2Int.x, vector2Int.y);
			if (m_Internal.useOffscreenRT)
			{
				m_Camera.pixelRect = m_Internal.CalculateFinalBlitPixelRect(vector2Int.x, vector2Int.y);
			}
			else
			{
				m_Camera.rect = new Rect(0f, 0f, 1f, 1f);
			}
		}

		private void OnBeginCameraRendering(ScriptableRenderContext context, Camera camera)
		{
			if (WrappersManagerImpl.IsPatched(212))
			{
				WrappersManagerImpl.GetPatch(212).__Gen_Wrap_65(this, context, camera);
			}
			else if (camera == m_Camera)
			{
				UpdateCameraProperties();
				PixelSnap();
				if (!m_CinemachineCompatibilityMode)
				{
					m_Camera.orthographicSize = m_Internal.orthoSize;
				}
				PixelPerfectRendering.pixelSnapSpacing = m_Internal.unitsPerPixel;
			}
		}

		private void OnEndCameraRendering(ScriptableRenderContext context, Camera camera)
		{
			if (WrappersManagerImpl.IsPatched(213))
			{
				WrappersManagerImpl.GetPatch(213).__Gen_Wrap_65(this, context, camera);
			}
			else if (camera == m_Camera)
			{
				PixelPerfectRendering.pixelSnapSpacing = 0f;
			}
		}

		private void OnEnable()
		{
			if (WrappersManagerImpl.IsPatched(214))
			{
				WrappersManagerImpl.GetPatch(214).__Gen_Wrap_1(this);
				return;
			}
			m_CinemachineCompatibilityMode = false;
			RenderPipelineManager.beginCameraRendering += OnBeginCameraRendering;
			RenderPipelineManager.endCameraRendering += OnEndCameraRendering;
		}

		internal void OnDisable()
		{
			if (WrappersManagerImpl.IsPatched(215))
			{
				WrappersManagerImpl.GetPatch(215).__Gen_Wrap_1(this);
				return;
			}
			RenderPipelineManager.beginCameraRendering -= OnBeginCameraRendering;
			RenderPipelineManager.endCameraRendering -= OnEndCameraRendering;
			m_Camera.rect = new Rect(0f, 0f, 1f, 1f);
			m_Camera.ResetWorldToCameraMatrix();
		}

		public void OnBeforeSerialize()
		{
			if (WrappersManagerImpl.IsPatched(216))
			{
				WrappersManagerImpl.GetPatch(216).__Gen_Wrap_1(this);
			}
		}

		public void OnAfterDeserialize()
		{
			if (WrappersManagerImpl.IsPatched(217))
			{
				WrappersManagerImpl.GetPatch(217).__Gen_Wrap_1(this);
			}
		}
	}
}
