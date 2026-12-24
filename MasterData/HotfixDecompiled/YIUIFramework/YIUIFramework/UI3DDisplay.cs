namespace YIUIFramework
{
	public sealed class UI3DDisplay : MonoBehaviour, IDragHandler, IEventSystemHandler, IPointerDownHandler, IPointerUpHandler
	{
		[SerializeField]
		private GameObject m_ShowObject;

		[SerializeField]
		private bool m_ChangeObjectParent = true;

		[SerializeField]
		private Camera m_LookCamera;

		[SerializeField]
		private RawImage m_ShowImage;

		[SerializeField]
		private Camera m_ShowCamera;

		private Vector3 m_ShowCameraDefPos;

		[SerializeField]
		private UI3DDisplayCamera m_ShowCameraCtrl;

		[SerializeField]
		private Light m_ShowLight;

		[SerializeField]
		private Transform m_FitScaleRoot;

		[SerializeField]
		private bool m_AutoChangeSize = true;

		[SerializeField]
		private int m_ResolutionX = 512;

		[SerializeField]
		private int m_ResolutionY = 512;

		private readonly int m_RenderTextureDepthBuffer = 16;

		[SerializeField]
		private int m_ShowLayer;

		private const string YIUI3DLayer = "YIUI3DLayer";

		private string m_ShowLayerName = "YIUI3DLayer";

		[SerializeField]
		private bool m_CanDrag = true;

		[SerializeField]
		private float m_DragSpeed = 10f;

		[SerializeField]
		private Vector3 m_ShowOffset = Vector3.zero;

		[SerializeField]
		private Vector3 m_CameraShowOffset = Vector3.zero;

		[SerializeField]
		private Vector3 m_ShowRotation = Vector3.zero;

		[SerializeField]
		private Vector3 m_ShowScale = Vector3.one;

		[SerializeField]
		private Transform m_ReflectionPlane;

		[SerializeField]
		private Transform m_ShadowPlane;

		[SerializeField]
		private bool m_UseLookCameraColor;

		[SerializeField]
		private bool m_AutoSync;

		private float m_DragRotation;

		private RenderTexture m_ShowTexture;

		private Vector3 m_ShowPosition;

		private float m_OrthographicSize;

		private static int g_DisPlayUIIndex;

		private Vector3 m_ModelGlobalOffset = Vector3.zero;

		internal List<Renderer> m_RenderList = new List<Renderer>();

		private Camera m_UICamera;

		private Action<GameObject> m_RecycleLastAction;

		[SerializeField]
		private Vector2 m_OnClickOffset = new Vector2(50f, 50f);

		private Vector2 m_OnClickDownPos = Vector2.zero;

		private RaycastHit m_ClickRaycastHit;

		private RaycastHit m_DragRaycastHit;

		private Action<GameObject, GameObject> m_OnClickEvent;

		private GameObject m_DragTarge;

		[SerializeField]
		private bool m_MultipleTargetMode;

		internal List<GameObject> m_AllMultipleTarget;

		internal Dictionary<GameObject, GameObject> m_MultipleCache;

		private bool m_InitMultipleData;

		private Camera UICamera
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2294))
				{
					return WrappersManagerImpl.GetPatch(2294).__Gen_Wrap_409(this);
				}
				if (m_UICamera != null)
				{
					return m_UICamera;
				}
				m_UICamera = Singleton<PanelMgr>.Inst.UICamera;
				return m_UICamera;
			}
		}

		public string ShowLayerName
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2299))
				{
					return WrappersManagerImpl.GetPatch(2299).__Gen_Wrap_229(this);
				}
				return m_ShowLayerName;
			}
		}

		public Camera ShowCamera
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2267))
				{
					return WrappersManagerImpl.GetPatch(2267).__Gen_Wrap_409(this);
				}
				return m_ShowCamera;
			}
		}

		public bool CanDrag
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2309))
				{
					return WrappersManagerImpl.GetPatch(2309).__Gen_Wrap_21(this);
				}
				return m_CanDrag;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(2310))
				{
					WrappersManagerImpl.GetPatch(2310).__Gen_Wrap_22(this, value);
				}
				else
				{
					m_CanDrag = value;
				}
			}
		}

		public bool MultipleTargetMode
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2328))
				{
					return WrappersManagerImpl.GetPatch(2328).__Gen_Wrap_21(this);
				}
				return m_MultipleTargetMode;
			}
			private set
			{
				if (WrappersManagerImpl.IsPatched(2329))
				{
					WrappersManagerImpl.GetPatch(2329).__Gen_Wrap_22(this, value);
					return;
				}
				m_MultipleTargetMode = value;
				if (value)
				{
					InitRotationData();
				}
				else
				{
					ClearMultipleData();
				}
			}
		}

		private void SetAnimatorCullingMode(Transform target)
		{
			if (WrappersManagerImpl.IsPatched(2279))
			{
				WrappersManagerImpl.GetPatch(2279).__Gen_Wrap_12(this, target);
				return;
			}
			Animator component = target.GetComponent<Animator>();
			if ((bool)component)
			{
				component.cullingMode = AnimatorCullingMode.AlwaysAnimate;
			}
		}

		private void SetAllAnimatorCullingMode(Transform target)
		{
			if (WrappersManagerImpl.IsPatched(2278))
			{
				WrappersManagerImpl.GetPatch(2278).__Gen_Wrap_12(this, target);
				return;
			}
			SetAnimatorCullingMode(target);
			for (int i = 0; i < target.childCount; i++)
			{
				SetAnimatorCullingMode(target.GetChild(i));
			}
		}

		private void SetupShowLayer()
		{
			if (WrappersManagerImpl.IsPatched(2295))
			{
				WrappersManagerImpl.GetPatch(2295).__Gen_Wrap_11(this);
			}
			else if (m_ShowCameraCtrl != null && m_ShowCameraCtrl.ShowObject != null)
			{
				m_ShowCameraCtrl.SetupRenderer(m_ShowCameraCtrl.ShowObject.transform);
			}
		}

		private void ChangeLayerName(string layerName)
		{
			if (WrappersManagerImpl.IsPatched(2296))
			{
				WrappersManagerImpl.GetPatch(2296).__Gen_Wrap_12(this, layerName);
				return;
			}
			m_ShowLayerName = layerName;
			m_ShowLayer = LayerMask.NameToLayer(layerName);
			if (m_ShowLayer == -1)
			{
				if (layerName == "YIUI3DLayer")
				{
					UnityEngine.Debug.LogError("第一次使用请手动创建 YIUI3DLayer 层级");
					return;
				}
				UnityEngine.Debug.LogError("当前设定的UI层级不存在请检查 " + layerName + " 强制修改层级为 YIUI3DLayer");
				m_ShowLayerName = "YIUI3DLayer";
				m_ShowLayer = LayerMask.NameToLayer("YIUI3DLayer");
			}
		}

		private void SetupShowLayerTarget(Transform target)
		{
			if (WrappersManagerImpl.IsPatched(2297))
			{
				WrappersManagerImpl.GetPatch(2297).__Gen_Wrap_12(this, target);
			}
			else if (m_ShowCameraCtrl != null && m_ShowCameraCtrl.ShowObject != null)
			{
				m_ShowCameraCtrl.SetupRenderer(target);
			}
		}

		private void RecycleLastShow(GameObject lastShowObject)
		{
			if (WrappersManagerImpl.IsPatched(2271))
			{
				WrappersManagerImpl.GetPatch(2271).__Gen_Wrap_12(this, lastShowObject);
			}
			else if (!(lastShowObject == null))
			{
				lastShowObject.SetActive(value: false);
				m_RecycleLastAction?.Invoke(lastShowObject);
			}
		}

		private void UpdateShowObject(GameObject showObject)
		{
			if (WrappersManagerImpl.IsPatched(2270))
			{
				WrappersManagerImpl.GetPatch(2270).__Gen_Wrap_12(this, showObject);
				return;
			}
			if (showObject != m_ShowObject)
			{
				RecycleLastShow(m_ShowObject);
			}
			showObject.SetActive(value: true);
			m_ShowObject = showObject;
			m_DragRotation = 0f;
			m_DragTarge = (m_MultipleTargetMode ? null : m_ShowObject);
			Transform transform = m_ShowObject.transform;
			if (m_FitScaleRoot != null)
			{
				m_FitScaleRoot.localScale = Vector3.one;
				if (m_ChangeObjectParent)
				{
					transform.SetParent(m_FitScaleRoot, worldPositionStays: true);
				}
			}
			else if (m_ChangeObjectParent)
			{
				transform.SetParent(base.transform, worldPositionStays: true);
			}
			if ((object)m_ShowCameraCtrl == null)
			{
				m_ShowCameraCtrl = m_ShowCamera.GetOrAddComponent<UI3DDisplayCamera>();
			}
			if (m_ShowCameraCtrl == null)
			{
				UnityEngine.Debug.LogError("必须有 UI3DDisplayCamera 组件 请检查");
				return;
			}
			m_ShowCameraCtrl.ShowLayer = m_ShowLayer;
			m_ShowCameraCtrl.ShowObject = m_ShowObject;
			SetAllAnimatorCullingMode(m_ShowObject.transform);
			Quaternion quaternion = Quaternion.Euler(m_ShowRotation);
			Vector3 axis = quaternion * Vector3.up;
			quaternion *= Quaternion.AngleAxis(m_DragRotation, axis);
			transform.localRotation = quaternion;
			transform.localScale = m_ShowScale;
			transform.localPosition = m_ModelGlobalOffset + m_ShowOffset;
			m_ShowPosition = transform.localPosition;
			if (m_ReflectionPlane != null)
			{
				m_ReflectionPlane.position = transform.position;
				m_ReflectionPlane.rotation = transform.rotation;
			}
			DisableMeshRectShadow();
			if (m_ShadowPlane != null)
			{
				EnableMeshRectShadow(m_ShowObject.transform);
				m_ShadowPlane.position = transform.position;
				m_ShadowPlane.rotation = transform.rotation;
			}
			if (m_FitScaleRoot != null)
			{
				Vector3 lossyScale = m_FitScaleRoot.lossyScale;
				Vector3 localScale = base.transform.localScale;
				float num = lossyScale.x * localScale.x;
				float num2 = lossyScale.y * localScale.y;
				float num3 = lossyScale.z * localScale.z;
				m_FitScaleRoot.localScale = new Vector3(1f / ((num == 0f) ? 1f : num), 1f / ((num2 == 0f) ? 1f : num2), 1f / ((num3 == 0f) ? 1f : num3));
			}
		}

		private void UpdateLookCamera(Camera lookCamera)
		{
			if (WrappersManagerImpl.IsPatched(2282))
			{
				WrappersManagerImpl.GetPatch(2282).__Gen_Wrap_12(this, lookCamera);
				return;
			}
			lookCamera.gameObject.SetActive(value: false);
			m_ShowCamera.orthographic = lookCamera.orthographic;
			m_ShowCamera.orthographicSize = lookCamera.orthographicSize;
			m_ShowCamera.fieldOfView = lookCamera.fieldOfView;
			m_ShowCamera.nearClipPlane = lookCamera.nearClipPlane;
			m_ShowCamera.farClipPlane = lookCamera.farClipPlane;
			m_ShowCamera.orthographic = lookCamera.orthographic;
			m_ShowCamera.orthographicSize = lookCamera.orthographicSize;
			m_ShowCamera.clearFlags = CameraClearFlags.Color;
			m_ShowCamera.backgroundColor = (m_UseLookCameraColor ? lookCamera.backgroundColor : Color.clear);
			m_OrthographicSize = lookCamera.orthographicSize;
			m_LookCamera = lookCamera;
			m_ShowCamera.cullingMask = 1 << m_ShowLayer;
			if ((bool)m_ShowLight)
			{
				m_ShowLight.cullingMask = m_ShowCamera.cullingMask;
			}
			Transform transform = lookCamera.transform;
			if (lookCamera == m_ShowCamera)
			{
				lookCamera.transform.localPosition = m_ShowCameraDefPos + m_ModelGlobalOffset;
			}
			if (!m_ChangeObjectParent)
			{
				m_ShowCamera.transform.SetParent(m_ShowObject.transform);
				m_ShowCamera.transform.localPosition = m_CameraShowOffset;
				m_ShowCamera.transform.rotation = transform.rotation;
			}
			else
			{
				m_ShowCamera.transform.SetPositionAndRotation(transform.position, transform.rotation);
			}
			m_ShowCamera.enabled = true;
			m_ShowCamera.gameObject.SetActive(value: true);
		}

		private void SetTemporaryRenderTexture()
		{
			if (WrappersManagerImpl.IsPatched(2269))
			{
				WrappersManagerImpl.GetPatch(2269).__Gen_Wrap_11(this);
				return;
			}
			if (m_ShowTexture != null)
			{
				if (m_ShowCamera != null && m_ShowCamera.targetTexture == m_ShowTexture)
				{
					m_ShowCamera.targetTexture = null;
				}
				RenderTexture.ReleaseTemporary(m_ShowTexture);
			}
			m_ShowTexture = RenderTexture.GetTemporary(m_ResolutionX, m_ResolutionY, m_RenderTextureDepthBuffer);
			m_ShowImage.texture = m_ShowTexture;
			m_ShowCamera.targetTexture = m_ShowTexture;
			m_ShowImage.enabled = true;
		}

		private void EnableMeshRectShadow(Transform goNode)
		{
			if (WrappersManagerImpl.IsPatched(2281))
			{
				WrappersManagerImpl.GetPatch(2281).__Gen_Wrap_12(this, goNode);
				return;
			}
			SkinnedMeshRenderer component = goNode.GetComponent<SkinnedMeshRenderer>();
			if (component != null && component.shadowCastingMode == ShadowCastingMode.Off)
			{
				component.shadowCastingMode = ShadowCastingMode.On;
				m_RenderList.Add(component);
			}
			for (int i = 0; i < goNode.childCount; i++)
			{
				EnableMeshRectShadow(goNode.GetChild(i));
			}
		}

		private void DisableMeshRectShadow()
		{
			if (WrappersManagerImpl.IsPatched(2280))
			{
				WrappersManagerImpl.GetPatch(2280).__Gen_Wrap_11(this);
				return;
			}
			foreach (Renderer render in m_RenderList)
			{
				render.shadowCastingMode = ShadowCastingMode.Off;
			}
			m_RenderList.Clear();
		}

		private void ExchangeShowImage(RawImage img)
		{
			if (WrappersManagerImpl.IsPatched(2298))
			{
				WrappersManagerImpl.GetPatch(2298).__Gen_Wrap_12(this, img);
				return;
			}
			m_ShowImage = img;
			if (null != m_ShowTexture)
			{
				m_ShowImage.texture = m_ShowTexture;
				return;
			}
			m_ShowTexture = RenderTexture.GetTemporary(m_ResolutionX, m_ResolutionY, m_RenderTextureDepthBuffer);
			m_ShowImage.texture = m_ShowTexture;
			m_ShowCamera.targetTexture = m_ShowTexture;
		}

		public void AddRecycleLastAction(Action<GameObject> action)
		{
			if (WrappersManagerImpl.IsPatched(2300))
			{
				WrappersManagerImpl.GetPatch(2300).__Gen_Wrap_12(this, action);
			}
			else
			{
				m_RecycleLastAction = (Action<GameObject>)Delegate.Combine(m_RecycleLastAction, action);
			}
		}

		public void RemoveRecycleLastAction(Action<GameObject> action)
		{
			if (WrappersManagerImpl.IsPatched(2301))
			{
				WrappersManagerImpl.GetPatch(2301).__Gen_Wrap_12(this, action);
			}
			else
			{
				m_RecycleLastAction = (Action<GameObject>)Delegate.Remove(m_RecycleLastAction, action);
			}
		}

		internal void Show(GameObject showObject, Camera lookCamera)
		{
			if (WrappersManagerImpl.IsPatched(2268))
			{
				WrappersManagerImpl.GetPatch(2268).__Gen_Wrap_0(this, showObject, lookCamera);
				return;
			}
			if (showObject == null)
			{
				UnityEngine.Debug.LogError("必须设置显示对象");
				return;
			}
			if (lookCamera == null)
			{
				UnityEngine.Debug.LogError("必须设置参考摄像机");
				return;
			}
			SetTemporaryRenderTexture();
			UpdateShowObject(showObject);
			UpdateLookCamera(lookCamera);
		}

		public void ClearShow()
		{
			if (WrappersManagerImpl.IsPatched(2302))
			{
				WrappersManagerImpl.GetPatch(2302).__Gen_Wrap_11(this);
				return;
			}
			if (m_ShowCameraCtrl != null)
			{
				m_ShowCameraCtrl.ShowObject = null;
			}
			DisableMeshRectShadow();
			RecycleLastShow(m_ShowObject);
			m_ShowObject = null;
		}

		public void ResetRotation()
		{
			if (WrappersManagerImpl.IsPatched(2303))
			{
				WrappersManagerImpl.GetPatch(2303).__Gen_Wrap_11(this);
				return;
			}
			m_DragRotation = 0f;
			if (!(m_ShowObject == null))
			{
				Transform transform = m_ShowObject.transform;
				Quaternion quaternion = Quaternion.Euler(m_ShowRotation);
				quaternion *= Quaternion.AngleAxis(axis: quaternion * Vector3.up, angle: m_DragRotation);
				transform.rotation = quaternion;
			}
		}

		public void SetRotation(Vector3 rotation)
		{
			if (WrappersManagerImpl.IsPatched(2304))
			{
				WrappersManagerImpl.GetPatch(2304).__Gen_Wrap_413(this, rotation);
				return;
			}
			m_ShowRotation = rotation;
			if (!(m_ShowObject == null))
			{
				Transform transform = m_ShowObject.transform;
				Quaternion quaternion = Quaternion.Euler(m_ShowRotation);
				quaternion *= Quaternion.AngleAxis(axis: quaternion * Vector3.up, angle: m_DragRotation);
				transform.rotation = quaternion;
			}
		}

		public void SetOffset(Vector3 offset)
		{
			if (WrappersManagerImpl.IsPatched(2305))
			{
				WrappersManagerImpl.GetPatch(2305).__Gen_Wrap_413(this, offset);
				return;
			}
			m_ShowOffset = offset;
			if (!(m_ShowObject == null))
			{
				Transform transform = m_ShowObject.transform;
				transform.localPosition = m_ModelGlobalOffset + m_ShowOffset;
				m_ShowPosition = transform.localPosition;
			}
		}

		public void SetScale(Vector3 scale)
		{
			if (WrappersManagerImpl.IsPatched(2306))
			{
				WrappersManagerImpl.GetPatch(2306).__Gen_Wrap_413(this, scale);
				return;
			}
			m_ShowScale = scale;
			if (!(m_ShowObject == null))
			{
				m_ShowObject.transform.localScale = m_ShowScale;
			}
		}

		public void ChangeResolution(Vector2 newResolution)
		{
			if (WrappersManagerImpl.IsPatched(2307))
			{
				WrappersManagerImpl.GetPatch(2307).__Gen_Wrap_23(this, newResolution);
			}
			else if (Math.Abs(newResolution.x - (float)m_ResolutionX) > 0.01f || Math.Abs(newResolution.y - (float)m_ResolutionY) > 0.01f)
			{
				m_ResolutionX = (int)Math.Round(newResolution.x);
				m_ResolutionY = (int)Math.Round(newResolution.y);
				SetTemporaryRenderTexture();
			}
		}

		public void SetCameraOffset(Vector3 offset)
		{
			if (WrappersManagerImpl.IsPatched(2308))
			{
				WrappersManagerImpl.GetPatch(2308).__Gen_Wrap_413(this, offset);
				return;
			}
			m_CameraShowOffset = offset;
			if (!(m_ShowCamera == null))
			{
				m_ShowCamera.transform.localPosition = m_CameraShowOffset;
			}
		}

		public void AddClickEvent(Action<GameObject, GameObject> action)
		{
			if (WrappersManagerImpl.IsPatched(2311))
			{
				WrappersManagerImpl.GetPatch(2311).__Gen_Wrap_12(this, action);
			}
			else
			{
				m_OnClickEvent = (Action<GameObject, GameObject>)Delegate.Combine(m_OnClickEvent, action);
			}
		}

		public void RemoveClickEvent(Action<GameObject, GameObject> action)
		{
			if (WrappersManagerImpl.IsPatched(2312))
			{
				WrappersManagerImpl.GetPatch(2312).__Gen_Wrap_12(this, action);
			}
			else
			{
				m_OnClickEvent = (Action<GameObject, GameObject>)Delegate.Remove(m_OnClickEvent, action);
			}
		}

		public bool Raycast(Vector2 screenPoint, out RaycastHit hitInfo)
		{
			if (WrappersManagerImpl.IsPatched(2313))
			{
				return WrappersManagerImpl.GetPatch(2313).__Gen_Wrap_414(this, screenPoint, out hitInfo);
			}
			RectTransform rectTransform = transform as RectTransform;
			if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, screenPoint, UICamera, out var localPoint))
			{
				hitInfo = default;
				return false;
			}
			localPoint -= rectTransform.rect.min;
			return Physics.Raycast(m_ShowCamera.ScreenPointToRay(localPoint), out hitInfo, float.PositiveInfinity, 1 << m_ShowLayer);
		}

		public void OnDrag(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(2314))
			{
				WrappersManagerImpl.GetPatch(2314).__Gen_Wrap_12(this, eventData);
			}
			else if (m_CanDrag && (bool)m_DragTarge && m_DragSpeed > 0f)
			{
				float x = eventData.delta.x;
				float num = (0f - m_DragSpeed) * x * Time.deltaTime;
				Transform transform = m_DragTarge.transform;
				if (m_MultipleTargetMode)
				{
					transform.Rotate(Vector3.up * num, Space.World);
					return;
				}
				m_DragRotation += num;
				Quaternion quaternion = Quaternion.Euler(m_ShowRotation);
				Vector3 axis = quaternion * Vector3.up;
				quaternion *= Quaternion.AngleAxis(m_DragRotation, axis);
				transform.rotation = quaternion;
			}
		}

		public void OnPointerDown(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(2315))
			{
				WrappersManagerImpl.GetPatch(2315).__Gen_Wrap_12(this, eventData);
				return;
			}
			if (m_MultipleTargetMode)
			{
				if (!Raycast(eventData.position, out m_DragRaycastHit))
				{
					return;
				}
				m_DragTarge = GetMultipleTargetByClick(m_DragRaycastHit.collider.gameObject);
			}
			if (m_OnClickEvent != null)
			{
				m_OnClickDownPos = eventData.position;
			}
		}

		public void OnPointerUp(PointerEventData eventData)
		{
			if (WrappersManagerImpl.IsPatched(2319))
			{
				WrappersManagerImpl.GetPatch(2319).__Gen_Wrap_12(this, eventData);
			}
			else if (m_OnClickEvent != null && ClickSucceed(eventData.position) && Raycast(eventData.position, out m_ClickRaycastHit))
			{
				GameObject gameObject = m_ClickRaycastHit.collider.gameObject;
				GameObject arg = (m_MultipleTargetMode ? GetMultipleTargetByClick(gameObject) : m_ShowObject);
				try
				{
					m_OnClickEvent?.Invoke(gameObject, arg);
				}
				catch (Exception arg2)
				{
					UnityEngine.Debug.LogError($"{name} 点击回调执行报错: {arg2}");
				}
			}
		}

		private bool ClickSucceed(Vector2 upPos)
		{
			if (WrappersManagerImpl.IsPatched(2320))
			{
				return WrappersManagerImpl.GetPatch(2320).__Gen_Wrap_246(this, upPos);
			}
			Vector2 vector = upPos - m_OnClickDownPos;
			if (Math.Abs(vector.x) <= m_OnClickOffset.x)
			{
				return Math.Abs(vector.y) <= m_OnClickOffset.y;
			}
			return false;
		}

		private void Awake()
		{
			if (WrappersManagerImpl.IsPatched(2321))
			{
				WrappersManagerImpl.GetPatch(2321).__Gen_Wrap_11(this);
				return;
			}
			if ((object)m_ShowImage == null)
			{
				m_ShowImage = GetComponent<RawImage>();
			}
			if (m_ShowImage != null && m_ShowObject == null)
			{
				m_ShowImage.enabled = false;
			}
			if (m_ShowCamera != null)
			{
				if (m_ShowObject == null)
				{
					m_ShowCamera.enabled = false;
				}
				m_ShowCameraCtrl = m_ShowCamera.GetOrAddComponent<UI3DDisplayCamera>();
				m_ShowCameraDefPos = m_ShowCamera.transform.localPosition;
			}
			else
			{
				UnityEngine.Debug.LogError(gameObject.name + " ShowCamera == null 这是不允许的 请检查 建议直接使用默认预制 不要自己修改");
			}
			g_DisPlayUIIndex++;
			float num = (float)g_DisPlayUIIndex * 100f;
			if (num >= 2147f)
			{
				g_DisPlayUIIndex = 0;
			}
			m_ModelGlobalOffset = new Vector3(0f, num, 0f);
			if (m_MultipleTargetMode)
			{
				InitRotationData();
			}
		}

		private void Start()
		{
			if (WrappersManagerImpl.IsPatched(2323))
			{
				WrappersManagerImpl.GetPatch(2323).__Gen_Wrap_11(this);
			}
			else if (!m_MultipleTargetMode && m_ShowObject != null && m_LookCamera != null)
			{
				Show(m_ShowObject, m_LookCamera);
			}
		}

		private void OnEnable()
		{
			if (WrappersManagerImpl.IsPatched(2324))
			{
				WrappersManagerImpl.GetPatch(2324).__Gen_Wrap_11(this);
			}
			else if (!(m_ShowObject == null) && !(m_ShowTexture != null))
			{
				m_ShowTexture = RenderTexture.GetTemporary(m_ResolutionX, m_ResolutionY, m_RenderTextureDepthBuffer);
				if (m_ShowImage != null)
				{
					m_ShowImage.texture = m_ShowTexture;
					m_ShowImage.enabled = true;
				}
				if (m_ShowCamera != null)
				{
					m_ShowCamera.targetTexture = m_ShowTexture;
					m_ShowCamera.enabled = true;
				}
			}
		}

		private void OnDisable()
		{
			if (WrappersManagerImpl.IsPatched(2325))
			{
				WrappersManagerImpl.GetPatch(2325).__Gen_Wrap_11(this);
			}
			else if (!(m_ShowTexture == null))
			{
				if (m_ShowImage != null)
				{
					m_ShowImage.texture = null;
					m_ShowImage.enabled = false;
				}
				if (m_ShowCamera != null)
				{
					m_ShowCamera.targetTexture = null;
					m_ShowCamera.enabled = false;
				}
				RenderTexture.ReleaseTemporary(m_ShowTexture);
				m_ShowTexture = null;
			}
		}

		private void OnDestroy()
		{
			if (WrappersManagerImpl.IsPatched(2326))
			{
				WrappersManagerImpl.GetPatch(2326).__Gen_Wrap_11(this);
				return;
			}
			if (m_ShowTexture != null)
			{
				if (m_ShowImage != null)
				{
					m_ShowImage.texture = null;
				}
				if (m_ShowCamera != null)
				{
					m_ShowCamera.targetTexture = null;
					m_ShowCamera.enabled = false;
				}
				RenderTexture.ReleaseTemporary(m_ShowTexture);
				m_ShowTexture = null;
			}
			DisableMeshRectShadow();
			if (m_ShowCameraCtrl != null)
			{
				m_ShowCameraCtrl.ShowObject = null;
			}
		}

		private void Update()
		{
			if (WrappersManagerImpl.IsPatched(2327))
			{
				WrappersManagerImpl.GetPatch(2327).__Gen_Wrap_11(this);
			}
			else if ((bool)m_ShowCamera && m_AutoSync && (bool)m_LookCamera)
			{
				Transform transform = m_LookCamera.transform;
				m_ShowCamera.transform.SetPositionAndRotation(transform.position, transform.rotation);
			}
		}

		private void InitRotationData()
		{
			if (WrappersManagerImpl.IsPatched(2322))
			{
				WrappersManagerImpl.GetPatch(2322).__Gen_Wrap_11(this);
			}
			else if (!m_InitMultipleData)
			{
				m_AllMultipleTarget = new List<GameObject>();
				m_MultipleCache = new Dictionary<GameObject, GameObject>();
				m_InitMultipleData = true;
			}
		}

		private void ClearMultipleData()
		{
			if (WrappersManagerImpl.IsPatched(2330))
			{
				WrappersManagerImpl.GetPatch(2330).__Gen_Wrap_11(this);
				return;
			}
			m_AllMultipleTarget = null;
			m_MultipleCache = null;
			m_InitMultipleData = false;
			m_DragTarge = m_ShowObject;
		}

		public void AddMultipleTarget(GameObject obj, Camera lookCamera = null, Transform parent = null)
		{
			if (WrappersManagerImpl.IsPatched(2331))
			{
				WrappersManagerImpl.GetPatch(2331).__Gen_Wrap_415(this, obj, lookCamera, parent);
				return;
			}
			if (m_ShowObject == null)
			{
				UnityEngine.Debug.LogError("多目标 使用前 需要一个父级对象");
				return;
			}
			if (!m_InitMultipleData)
			{
				UnityEngine.Debug.LogError("多目标模式 未初始化");
				return;
			}
			SetPosAndRotAndParent(obj.transform, lookCamera, parent);
			SetAllAnimatorCullingMode(obj.transform);
			SetupShowLayerTarget(obj.transform);
			m_AllMultipleTarget.Add(obj);
		}

		public void RemoveMultipleTarget(GameObject obj)
		{
			if (WrappersManagerImpl.IsPatched(2333))
			{
				WrappersManagerImpl.GetPatch(2333).__Gen_Wrap_12(this, obj);
			}
			else if (!m_InitMultipleData)
			{
				UnityEngine.Debug.LogError("多目标模式 未初始化");
			}
			else
			{
				m_AllMultipleTarget.Remove(obj);
			}
		}

		private GameObject GetMultipleTargetByClick(GameObject child)
		{
			if (WrappersManagerImpl.IsPatched(2316))
			{
				return WrappersManagerImpl.GetPatch(2316).__Gen_Wrap_278(this, child);
			}
			GameObject multipleCache = GetMultipleCache(child);
			if (multipleCache != null)
			{
				return multipleCache;
			}
			if (IsMultipleTarget(child))
			{
				return child;
			}
			Transform parent = child.transform.parent;
			if ((bool)parent)
			{
				return GetMultipleTargetByClick(parent.gameObject);
			}
			UnityEngine.Debug.LogError("没有找到这个对象 " + child.name);
			return null;
		}

		private GameObject GetMultipleCache(GameObject obj)
		{
			if (WrappersManagerImpl.IsPatched(2317))
			{
				return WrappersManagerImpl.GetPatch(2317).__Gen_Wrap_278(this, obj);
			}
			m_MultipleCache.TryGetValue(obj, out var value);
			return value;
		}

		private bool IsMultipleTarget(GameObject obj)
		{
			if (WrappersManagerImpl.IsPatched(2318))
			{
				return WrappersManagerImpl.GetPatch(2318).__Gen_Wrap_226(this, obj);
			}
			foreach (GameObject item in m_AllMultipleTarget)
			{
				if (item == obj)
				{
					m_MultipleCache.Add(obj, item);
					return true;
				}
			}
			return false;
		}

		private static void SetPosAndRotAndParent(Transform target, Camera lookCamera = null, Transform parent = null)
		{
			if (WrappersManagerImpl.IsPatched(2332))
			{
				WrappersManagerImpl.GetPatch(2332).__Gen_Wrap_0(target, lookCamera, parent);
				return;
			}
			if ((bool)parent)
			{
				target.SetParent(parent, worldPositionStays: false);
			}
			target.localPosition = Vector3.zero;
			target.localScale = Vector3.one;
			target.localRotation = (lookCamera ? lookCamera.transform.localRotation : Quaternion.identity);
		}
	}
}
