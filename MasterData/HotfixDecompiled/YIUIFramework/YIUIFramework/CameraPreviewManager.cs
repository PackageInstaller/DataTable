namespace YIUIFramework
{
	public class CameraPreviewManager : MonoBehaviour
	{
		private static CameraPreviewManager _instance;

		private Dictionary<int, UGUICameraLivePreview> _previewInstances = new Dictionary<int, UGUICameraLivePreview>();

		private int _nextPreviewId = 1;

		private HashSet<int> _usedIds = new HashSet<int>();

		public static CameraPreviewManager Instance
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(2198))
				{
					return WrappersManagerImpl.GetPatch(2198).__Gen_Wrap_393();
				}
				if (_instance == null)
				{
					GameObject gameObject = new GameObject("[CameraPreviewManager]");
					_instance = gameObject.AddComponent<CameraPreviewManager>();
					UnityEngine.Object.DontDestroyOnLoad(gameObject);
					UnityEngine.Debug.Log("CameraPreviewManager：自动创建全局单例");
				}
				return _instance;
			}
		}

		public int CreatePreview(Camera targetCamera, RawImage previewRawImage, bool disableCameraScreenRender = true)
		{
			if (WrappersManagerImpl.IsPatched(2199))
			{
				return WrappersManagerImpl.GetPatch(2199).__Gen_Wrap_396(this, targetCamera, previewRawImage, disableCameraScreenRender);
			}
			if (targetCamera == null)
			{
				UnityEngine.Debug.LogError("CameraPreviewManager：targetCamera不能为空");
				return -1;
			}
			if (previewRawImage == null)
			{
				UnityEngine.Debug.LogError("CameraPreviewManager：previewRawImage不能为空");
				return -1;
			}
			int num = GenerateUniquePreviewId();
			if (num == -1)
			{
				UnityEngine.Debug.LogError("CameraPreviewManager：ID生成耗尽，创建失败");
				return -1;
			}
			UGUICameraLivePreview uGUICameraLivePreview = previewRawImage.GetComponent<UGUICameraLivePreview>();
			if (uGUICameraLivePreview == null)
			{
				uGUICameraLivePreview = previewRawImage.gameObject.AddComponent<UGUICameraLivePreview>();
			}
			uGUICameraLivePreview.InitFromManager(targetCamera, previewRawImage, disableCameraScreenRender);
			_previewInstances.Add(num, uGUICameraLivePreview);
			_usedIds.Add(num);
			UnityEngine.Debug.Log($"CameraPreviewManager：创建预览实例成功 | ID={num} | RawImage={previewRawImage.name} | Camera={targetCamera.name}");
			return num;
		}

		public bool UnloadPreview(int previewId)
		{
			if (WrappersManagerImpl.IsPatched(2205))
			{
				return WrappersManagerImpl.GetPatch(2205).__Gen_Wrap_223(this, previewId);
			}
			if (previewId <= 0 || !_previewInstances.ContainsKey(previewId))
			{
				UnityEngine.Debug.LogWarning($"CameraPreviewManager：ID={previewId}不存在或无效，无需卸载");
				return false;
			}
			UGUICameraLivePreview uGUICameraLivePreview = _previewInstances[previewId];
			if (uGUICameraLivePreview != null)
			{
				uGUICameraLivePreview.Cleanup();
				UnityEngine.Object.Destroy(uGUICameraLivePreview);
			}
			_previewInstances.Remove(previewId);
			_usedIds.Remove(previewId);
			UnityEngine.Debug.Log($"CameraPreviewManager：卸载预览实例成功 | ID={previewId}");
			return true;
		}

		public void UnloadAllPreviews()
		{
			if (WrappersManagerImpl.IsPatched(2207))
			{
				WrappersManagerImpl.GetPatch(2207).__Gen_Wrap_11(this);
				return;
			}
			foreach (KeyValuePair<int, UGUICameraLivePreview> previewInstance in _previewInstances)
			{
				if (previewInstance.Value != null)
				{
					previewInstance.Value.Cleanup();
					UnityEngine.Object.Destroy(previewInstance.Value);
				}
			}
			_previewInstances.Clear();
			_usedIds.Clear();
			_nextPreviewId = 1;
			UnityEngine.Debug.Log("CameraPreviewManager：卸载所有预览实例成功，ID生成器已重置");
		}

		public UGUICameraLivePreview GetPreview(int previewId)
		{
			if (WrappersManagerImpl.IsPatched(2208))
			{
				return WrappersManagerImpl.GetPatch(2208).__Gen_Wrap_397(this, previewId);
			}
			if (_previewInstances.ContainsKey(previewId))
			{
				return _previewInstances[previewId];
			}
			UnityEngine.Debug.LogWarning($"CameraPreviewManager：ID={previewId}不存在");
			return null;
		}

		public void DestroyManager()
		{
			if (WrappersManagerImpl.IsPatched(2209))
			{
				WrappersManagerImpl.GetPatch(2209).__Gen_Wrap_11(this);
				return;
			}
			UnloadAllPreviews();
			UnityEngine.Object.Destroy(gameObject);
			_instance = null;
			UnityEngine.Debug.Log("CameraPreviewManager：销毁自身成功");
		}

		private int GenerateUniquePreviewId()
		{
			if (WrappersManagerImpl.IsPatched(2200))
			{
				return WrappersManagerImpl.GetPatch(2200).__Gen_Wrap_88(this);
			}
			if (_nextPreviewId >= 2147482647)
			{
				return -1;
			}
			while (_usedIds.Contains(_nextPreviewId))
			{
				_nextPreviewId++;
			}
			int nextPreviewId = _nextPreviewId;
			_nextPreviewId++;
			return nextPreviewId;
		}

		private void Awake()
		{
			if (WrappersManagerImpl.IsPatched(2210))
			{
				WrappersManagerImpl.GetPatch(2210).__Gen_Wrap_11(this);
			}
			else if (_instance != null && _instance != this)
			{
				UnityEngine.Object.Destroy(gameObject);
			}
			else
			{
				_instance = this;
			}
		}

		private void OnDestroy()
		{
			if (WrappersManagerImpl.IsPatched(2211))
			{
				WrappersManagerImpl.GetPatch(2211).__Gen_Wrap_11(this);
			}
			else
			{
				UnloadAllPreviews();
			}
		}
	}
}
