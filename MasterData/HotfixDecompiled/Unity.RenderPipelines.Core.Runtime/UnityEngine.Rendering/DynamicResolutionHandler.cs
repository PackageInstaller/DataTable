namespace UnityEngine.Rendering
{
	public class DynamicResolutionHandler
	{
		private struct ScalerContainer
		{
			public DynamicResScalePolicyType type;

			public PerformDynamicRes method;
		}

		public enum UpsamplerScheduleType
		{
			BeforePost,
			AfterDepthOfField,
			AfterPost
		}

		private bool m_Enabled;

		private bool m_UseMipBias;

		private float m_MinScreenFraction;

		private float m_MaxScreenFraction;

		private float m_CurrentFraction;

		private bool m_ForcingRes;

		private bool m_CurrentCameraRequest;

		private float m_PrevFraction;

		private bool m_ForceSoftwareFallback;

		private bool m_RunUpscalerFilterOnFullResolution;

		private float m_PrevHWScaleWidth;

		private float m_PrevHWScaleHeight;

		private Vector2Int m_LastScaledSize;

		private static DynamicResScalerSlot s_ActiveScalerSlot = DynamicResScalerSlot.User;

		private static ScalerContainer[] s_ScalerContainers = new ScalerContainer[2]
		{
			new ScalerContainer
			{
				type = DynamicResScalePolicyType.ReturnsMinMaxLerpFactor,
				method = DefaultDynamicResMethod
			},
			new ScalerContainer
			{
				type = DynamicResScalePolicyType.ReturnsMinMaxLerpFactor,
				method = DefaultDynamicResMethod
			}
		};

		private Vector2Int cachedOriginalSize;

		private static Dictionary<int, DynamicResUpscaleFilter> s_CameraUpscaleFilters = new Dictionary<int, DynamicResUpscaleFilter>();

		private DynamicResolutionType type;

		private GlobalDynamicResolutionSettings m_CachedSettings = GlobalDynamicResolutionSettings.NewDefault();

		private const int CameraDictionaryMaxcCapacity = 32;

		private WeakReference m_OwnerCameraWeakRef;

		private static Dictionary<int, DynamicResolutionHandler> s_CameraInstances = new Dictionary<int, DynamicResolutionHandler>(32);

		private static DynamicResolutionHandler s_DefaultInstance = new DynamicResolutionHandler();

		private static int s_ActiveCameraId = 0;

		private static DynamicResolutionHandler s_ActiveInstance = s_DefaultInstance;

		private static bool s_ActiveInstanceDirty = true;

		private static float s_GlobalHwFraction = 1f;

		private static bool s_GlobalHwUpresActive = false;

		private UpsamplerScheduleType m_UpsamplerSchedule = UpsamplerScheduleType.AfterPost;

		public DynamicResUpscaleFilter filter { get; private set; }

		public Vector2Int finalViewport { get; set; }

		public bool runUpscalerFilterOnFullResolution
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(504))
				{
					return WrappersManagerImpl.GetPatch(504).__Gen_Wrap_17(this);
				}
				if (!m_RunUpscalerFilterOnFullResolution)
				{
					return filter == DynamicResUpscaleFilter.EdgeAdaptiveScalingUpres;
				}
				return true;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(503))
				{
					WrappersManagerImpl.GetPatch(503).__Gen_Wrap_101(this, value);
				}
				else
				{
					m_RunUpscalerFilterOnFullResolution = value;
				}
			}
		}

		public UpsamplerScheduleType upsamplerSchedule
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(510))
				{
					return WrappersManagerImpl.GetPatch(510).__Gen_Wrap_206(this);
				}
				return m_UpsamplerSchedule;
			}
			set
			{
				if (WrappersManagerImpl.IsPatched(509))
				{
					WrappersManagerImpl.GetPatch(509).__Gen_Wrap_205(this, value);
				}
				else
				{
					m_UpsamplerSchedule = value;
				}
			}
		}

		public static DynamicResolutionHandler instance
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(511))
				{
					return WrappersManagerImpl.GetPatch(511).__Gen_Wrap_207();
				}
				return s_ActiveInstance;
			}
		}

		private void Reset()
		{
			if (WrappersManagerImpl.IsPatched(501))
			{
				WrappersManagerImpl.GetPatch(501).__Gen_Wrap_12(this);
				return;
			}
			m_Enabled = false;
			m_UseMipBias = false;
			m_MinScreenFraction = 1f;
			m_MaxScreenFraction = 1f;
			m_CurrentFraction = 1f;
			m_ForcingRes = false;
			m_CurrentCameraRequest = true;
			m_PrevFraction = -1f;
			m_ForceSoftwareFallback = false;
			m_RunUpscalerFilterOnFullResolution = false;
			m_PrevHWScaleWidth = 1f;
			m_PrevHWScaleHeight = 1f;
			m_LastScaledSize = new Vector2Int(0, 0);
			filter = DynamicResUpscaleFilter.CatmullRom;
		}

		private bool FlushScalableBufferManagerState()
		{
			if (WrappersManagerImpl.IsPatched(506))
			{
				return WrappersManagerImpl.GetPatch(506).__Gen_Wrap_17(this);
			}
			if (s_GlobalHwUpresActive == HardwareDynamicResIsEnabled() && s_GlobalHwFraction == m_CurrentFraction)
			{
				return false;
			}
			s_GlobalHwUpresActive = HardwareDynamicResIsEnabled();
			s_GlobalHwFraction = m_CurrentFraction;
			float num = (s_GlobalHwUpresActive ? s_GlobalHwFraction : 1f);
			ScalableBufferManager.ResizeBuffers(num, num);
			return true;
		}

		private static DynamicResolutionHandler GetOrCreateDrsInstanceHandler(Camera camera)
		{
			if (WrappersManagerImpl.IsPatched(508))
			{
				return WrappersManagerImpl.GetPatch(508).__Gen_Wrap_204(camera);
			}
			if (camera == null)
			{
				return null;
			}
			DynamicResolutionHandler value = null;
			int instanceID = camera.GetInstanceID();
			if (!s_CameraInstances.TryGetValue(instanceID, out value))
			{
				if (s_CameraInstances.Count >= 32)
				{
					int key = 0;
					DynamicResolutionHandler dynamicResolutionHandler = null;
					foreach (KeyValuePair<int, DynamicResolutionHandler> s_CameraInstance in s_CameraInstances)
					{
						if (s_CameraInstance.Value.m_OwnerCameraWeakRef == null || !s_CameraInstance.Value.m_OwnerCameraWeakRef.IsAlive)
						{
							dynamicResolutionHandler = s_CameraInstance.Value;
							key = s_CameraInstance.Key;
							break;
						}
					}
					if (dynamicResolutionHandler != null)
					{
						value = dynamicResolutionHandler;
						s_CameraInstances.Remove(key);
						s_CameraUpscaleFilters.Remove(key);
					}
				}
				if (value == null)
				{
					value = new DynamicResolutionHandler();
					value.m_OwnerCameraWeakRef = new WeakReference(camera);
				}
				else
				{
					value.Reset();
					value.m_OwnerCameraWeakRef.Target = camera;
				}
				s_CameraInstances.Add(instanceID, value);
			}
			return value;
		}

		private DynamicResolutionHandler()
		{
			Reset();
		}

		private static float DefaultDynamicResMethod()
		{
			if (WrappersManagerImpl.IsPatched(512))
			{
				return WrappersManagerImpl.GetPatch(512).__Gen_Wrap_208();
			}
			return 1f;
		}

		private void ProcessSettings(GlobalDynamicResolutionSettings settings)
		{
			if (WrappersManagerImpl.IsPatched(513))
			{
				WrappersManagerImpl.GetPatch(513).__Gen_Wrap_209(this, settings);
				return;
			}
			m_Enabled = settings.enabled && (Application.isPlaying || settings.forceResolution);
			if (!m_Enabled)
			{
				m_CurrentFraction = 1f;
			}
			else
			{
				type = settings.dynResType;
				m_UseMipBias = settings.useMipBias;
				float minScreenFraction = Mathf.Clamp(settings.minPercentage / 100f, 0.1f, 1f);
				m_MinScreenFraction = minScreenFraction;
				float maxScreenFraction = Mathf.Clamp(settings.maxPercentage / 100f, m_MinScreenFraction, 3f);
				m_MaxScreenFraction = maxScreenFraction;
				bool flag = s_CameraUpscaleFilters.TryGetValue(s_ActiveCameraId, out var value);
				filter = (flag ? value : settings.upsampleFilter);
				m_ForcingRes = settings.forceResolution;
				if (m_ForcingRes)
				{
					float currentFraction = Mathf.Clamp(settings.forcedPercentage / 100f, 0.1f, 1.5f);
					m_CurrentFraction = currentFraction;
				}
			}
			m_CachedSettings = settings;
		}

		public Vector2 GetResolvedScale()
		{
			if (WrappersManagerImpl.IsPatched(514))
			{
				return WrappersManagerImpl.GetPatch(514).__Gen_Wrap_210(this);
			}
			if (!m_Enabled || !m_CurrentCameraRequest)
			{
				return new Vector2(1f, 1f);
			}
			float x = m_CurrentFraction;
			float y = m_CurrentFraction;
			if (!m_ForceSoftwareFallback && type == DynamicResolutionType.Hardware)
			{
				x = ScalableBufferManager.widthScaleFactor;
				y = ScalableBufferManager.heightScaleFactor;
			}
			return new Vector2(x, y);
		}

		public float CalculateMipBias(Vector2Int inputResolution, Vector2Int outputResolution, bool forceApply = false)
		{
			if (WrappersManagerImpl.IsPatched(515))
			{
				return WrappersManagerImpl.GetPatch(515).__Gen_Wrap_211(this, inputResolution, outputResolution, forceApply);
			}
			if (!m_UseMipBias && !forceApply)
			{
				return 0f;
			}
			return (float)Math.Log((double)inputResolution.x / (double)outputResolution.x, 2.0);
		}

		public static void SetDynamicResScaler(PerformDynamicRes scaler, DynamicResScalePolicyType scalerType = DynamicResScalePolicyType.ReturnsMinMaxLerpFactor)
		{
			if (WrappersManagerImpl.IsPatched(516))
			{
				WrappersManagerImpl.GetPatch(516).__Gen_Wrap_212(scaler, scalerType);
				return;
			}
			s_ScalerContainers[0] = new ScalerContainer
			{
				type = scalerType,
				method = scaler
			};
		}

		public static void SetSystemDynamicResScaler(PerformDynamicRes scaler, DynamicResScalePolicyType scalerType = DynamicResScalePolicyType.ReturnsMinMaxLerpFactor)
		{
			if (WrappersManagerImpl.IsPatched(517))
			{
				WrappersManagerImpl.GetPatch(517).__Gen_Wrap_212(scaler, scalerType);
				return;
			}
			s_ScalerContainers[1] = new ScalerContainer
			{
				type = scalerType,
				method = scaler
			};
		}

		public static void SetActiveDynamicScalerSlot(DynamicResScalerSlot slot)
		{
			if (WrappersManagerImpl.IsPatched(518))
			{
				WrappersManagerImpl.GetPatch(518).__Gen_Wrap_213(slot);
			}
			else
			{
				s_ActiveScalerSlot = slot;
			}
		}

		public static void ClearSelectedCamera()
		{
			if (WrappersManagerImpl.IsPatched(519))
			{
				WrappersManagerImpl.GetPatch(519).__Gen_Wrap_36();
				return;
			}
			s_ActiveInstance = s_DefaultInstance;
			s_ActiveCameraId = 0;
			s_ActiveInstanceDirty = true;
		}

		public static void SetUpscaleFilter(Camera camera, DynamicResUpscaleFilter filter)
		{
			if (WrappersManagerImpl.IsPatched(520))
			{
				WrappersManagerImpl.GetPatch(520).__Gen_Wrap_214(camera, filter);
				return;
			}
			int instanceID = camera.GetInstanceID();
			if (s_CameraUpscaleFilters.ContainsKey(instanceID))
			{
				s_CameraUpscaleFilters[instanceID] = filter;
			}
			else
			{
				s_CameraUpscaleFilters.Add(instanceID, filter);
			}
		}

		public void SetCurrentCameraRequest(bool cameraRequest)
		{
			if (WrappersManagerImpl.IsPatched(521))
			{
				WrappersManagerImpl.GetPatch(521).__Gen_Wrap_101(this, cameraRequest);
			}
			else
			{
				m_CurrentCameraRequest = cameraRequest;
			}
		}

		public static void UpdateAndUseCamera(Camera camera, GlobalDynamicResolutionSettings? settings = null, Action OnResolutionChange = null)
		{
			if (WrappersManagerImpl.IsPatched(522))
			{
				WrappersManagerImpl.GetPatch(522).__Gen_Wrap_216(camera, settings, OnResolutionChange);
				return;
			}
			int num;
			if (camera == null)
			{
				s_ActiveInstance = s_DefaultInstance;
				num = 0;
			}
			else
			{
				s_ActiveInstance = GetOrCreateDrsInstanceHandler(camera);
				num = camera.GetInstanceID();
			}
			s_ActiveInstanceDirty = num != s_ActiveCameraId;
			s_ActiveCameraId = num;
			s_ActiveInstance.Update(settings.HasValue ? settings.Value : s_ActiveInstance.m_CachedSettings, OnResolutionChange);
		}

		public void Update(GlobalDynamicResolutionSettings settings, Action OnResolutionChange = null)
		{
			if (WrappersManagerImpl.IsPatched(523))
			{
				WrappersManagerImpl.GetPatch(523).__Gen_Wrap_215(this, settings, OnResolutionChange);
				return;
			}
			ProcessSettings(settings);
			if (!m_Enabled || !s_ActiveInstanceDirty)
			{
				FlushScalableBufferManagerState();
				s_ActiveInstanceDirty = false;
				return;
			}
			if (!m_ForcingRes)
			{
				ref ScalerContainer reference = ref s_ScalerContainers[(int)s_ActiveScalerSlot];
				if (reference.type == DynamicResScalePolicyType.ReturnsMinMaxLerpFactor)
				{
					float t = Mathf.Clamp(reference.method(), 0f, 1f);
					m_CurrentFraction = Mathf.Lerp(m_MinScreenFraction, m_MaxScreenFraction, t);
				}
				else if (reference.type == DynamicResScalePolicyType.ReturnsPercentage)
				{
					float num = Mathf.Max(reference.method(), 5f);
					m_CurrentFraction = Mathf.Clamp(num / 100f, m_MinScreenFraction, m_MaxScreenFraction);
				}
			}
			bool flag = false;
			bool flag2 = m_CurrentFraction != m_PrevFraction;
			m_PrevFraction = m_CurrentFraction;
			if (!m_ForceSoftwareFallback && type == DynamicResolutionType.Hardware)
			{
				flag = FlushScalableBufferManagerState();
				if (ScalableBufferManager.widthScaleFactor != m_PrevHWScaleWidth || ScalableBufferManager.heightScaleFactor != m_PrevHWScaleHeight)
				{
					flag = true;
				}
			}
			if (flag2 | flag)
			{
				OnResolutionChange?.Invoke();
			}
			s_ActiveInstanceDirty = false;
			m_PrevHWScaleWidth = ScalableBufferManager.widthScaleFactor;
			m_PrevHWScaleHeight = ScalableBufferManager.heightScaleFactor;
		}

		public bool SoftwareDynamicResIsEnabled()
		{
			if (WrappersManagerImpl.IsPatched(524))
			{
				return WrappersManagerImpl.GetPatch(524).__Gen_Wrap_17(this);
			}
			if (m_CurrentCameraRequest && m_Enabled && (m_CurrentFraction != 1f || runUpscalerFilterOnFullResolution))
			{
				if (!m_ForceSoftwareFallback)
				{
					return type == DynamicResolutionType.Software;
				}
				return true;
			}
			return false;
		}

		public bool HardwareDynamicResIsEnabled()
		{
			if (WrappersManagerImpl.IsPatched(507))
			{
				return WrappersManagerImpl.GetPatch(507).__Gen_Wrap_17(this);
			}
			if (!m_ForceSoftwareFallback && m_CurrentCameraRequest && m_Enabled)
			{
				return type == DynamicResolutionType.Hardware;
			}
			return false;
		}

		public bool RequestsHardwareDynamicResolution()
		{
			if (WrappersManagerImpl.IsPatched(525))
			{
				return WrappersManagerImpl.GetPatch(525).__Gen_Wrap_17(this);
			}
			if (m_ForceSoftwareFallback)
			{
				return false;
			}
			return type == DynamicResolutionType.Hardware;
		}

		public bool DynamicResolutionEnabled()
		{
			if (WrappersManagerImpl.IsPatched(526))
			{
				return WrappersManagerImpl.GetPatch(526).__Gen_Wrap_17(this);
			}
			if (m_CurrentCameraRequest && m_Enabled)
			{
				if (m_CurrentFraction == 1f)
				{
					return runUpscalerFilterOnFullResolution;
				}
				return true;
			}
			return false;
		}

		public void ForceSoftwareFallback()
		{
			if (WrappersManagerImpl.IsPatched(527))
			{
				WrappersManagerImpl.GetPatch(527).__Gen_Wrap_12(this);
			}
			else
			{
				m_ForceSoftwareFallback = true;
			}
		}

		public Vector2Int GetScaledSize(Vector2Int size)
		{
			if (WrappersManagerImpl.IsPatched(528))
			{
				return WrappersManagerImpl.GetPatch(528).__Gen_Wrap_84(this, size);
			}
			cachedOriginalSize = size;
			if (!m_Enabled || !m_CurrentCameraRequest)
			{
				return size;
			}
			return m_LastScaledSize = ApplyScalesOnSize(size);
		}

		[IDTag(1)]
		public Vector2Int ApplyScalesOnSize(Vector2Int size)
		{
			if (WrappersManagerImpl.IsPatched(529))
			{
				return WrappersManagerImpl.GetPatch(529).__Gen_Wrap_84(this, size);
			}
			return ApplyScalesOnSize(size, GetResolvedScale());
		}

		[IDTag(0)]
		internal Vector2Int ApplyScalesOnSize(Vector2Int size, Vector2 scales)
		{
			if (WrappersManagerImpl.IsPatched(530))
			{
				return WrappersManagerImpl.GetPatch(530).__Gen_Wrap_217(this, size, scales);
			}
			Vector2Int result = new Vector2Int(Mathf.CeilToInt((float)size.x * scales.x), Mathf.CeilToInt((float)size.y * scales.y));
			if (m_ForceSoftwareFallback || type != DynamicResolutionType.Hardware)
			{
				result.x += 1 & result.x;
				result.y += 1 & result.y;
			}
			result.x = Math.Min(result.x, size.x);
			result.y = Math.Min(result.y, size.y);
			return result;
		}

		public float GetCurrentScale()
		{
			if (WrappersManagerImpl.IsPatched(531))
			{
				return WrappersManagerImpl.GetPatch(531).__Gen_Wrap_0(this);
			}
			if (!m_Enabled || !m_CurrentCameraRequest)
			{
				return 1f;
			}
			return m_CurrentFraction;
		}

		public Vector2Int GetLastScaledSize()
		{
			if (WrappersManagerImpl.IsPatched(532))
			{
				return WrappersManagerImpl.GetPatch(532).__Gen_Wrap_218(this);
			}
			return m_LastScaledSize;
		}

		public float GetLowResMultiplier(float targetLowRes)
		{
			if (WrappersManagerImpl.IsPatched(533))
			{
				return WrappersManagerImpl.GetPatch(533).__Gen_Wrap_219(this, targetLowRes);
			}
			if (!m_Enabled)
			{
				return targetLowRes;
			}
			float num = Math.Min(m_CachedSettings.lowResTransparencyMinimumThreshold / 100f, targetLowRes);
			if (targetLowRes * m_CurrentFraction >= num)
			{
				return targetLowRes;
			}
			return Mathf.Clamp(num / m_CurrentFraction, 0f, 1f);
		}
	}
}
