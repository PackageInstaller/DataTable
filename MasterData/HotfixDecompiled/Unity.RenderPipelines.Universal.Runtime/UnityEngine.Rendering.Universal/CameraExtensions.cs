namespace UnityEngine.Rendering.Universal
{
	public static class CameraExtensions
	{
		public static UniversalAdditionalCameraData GetUniversalAdditionalCameraData(this Camera camera)
		{
			if (WrappersManagerImpl.IsPatched(2321))
			{
				return WrappersManagerImpl.GetPatch(2321).__Gen_Wrap_773(camera);
			}
			GameObject gameObject = camera.gameObject;
			if (!gameObject.TryGetComponent<UniversalAdditionalCameraData>(out var component))
			{
				return gameObject.AddComponent<UniversalAdditionalCameraData>();
			}
			return component;
		}

		public static VolumeFrameworkUpdateMode GetVolumeFrameworkUpdateMode(this Camera camera)
		{
			if (WrappersManagerImpl.IsPatched(2322))
			{
				return WrappersManagerImpl.GetPatch(2322).__Gen_Wrap_403(camera);
			}
			return camera.GetUniversalAdditionalCameraData().volumeFrameworkUpdateMode;
		}

		public static void SetVolumeFrameworkUpdateMode(this Camera camera, VolumeFrameworkUpdateMode mode)
		{
			if (WrappersManagerImpl.IsPatched(2324))
			{
				WrappersManagerImpl.GetPatch(2324).__Gen_Wrap_774(camera, mode);
				return;
			}
			UniversalAdditionalCameraData universalAdditionalCameraData = camera.GetUniversalAdditionalCameraData();
			if (universalAdditionalCameraData.volumeFrameworkUpdateMode != mode)
			{
				bool requiresVolumeFrameworkUpdate = universalAdditionalCameraData.requiresVolumeFrameworkUpdate;
				universalAdditionalCameraData.volumeFrameworkUpdateMode = mode;
				if (requiresVolumeFrameworkUpdate && !universalAdditionalCameraData.requiresVolumeFrameworkUpdate)
				{
					camera.UpdateVolumeStack(universalAdditionalCameraData);
				}
			}
		}

		[IDTag(1)]
		public static void UpdateVolumeStack(this Camera camera)
		{
			if (WrappersManagerImpl.IsPatched(2332))
			{
				WrappersManagerImpl.GetPatch(2332).__Gen_Wrap_1(camera);
				return;
			}
			UniversalAdditionalCameraData universalAdditionalCameraData = camera.GetUniversalAdditionalCameraData();
			camera.UpdateVolumeStack(universalAdditionalCameraData);
		}

		[IDTag(0)]
		public static void UpdateVolumeStack(this Camera camera, UniversalAdditionalCameraData cameraData)
		{
			if (WrappersManagerImpl.IsPatched(2327))
			{
				WrappersManagerImpl.GetPatch(2327).__Gen_Wrap_38(camera, cameraData);
			}
			else if (!cameraData.requiresVolumeFrameworkUpdate)
			{
				if (cameraData.volumeStack == null)
				{
					cameraData.GetOrCreateVolumeStack();
				}
				camera.GetVolumeLayerMaskAndTrigger(cameraData, out var layerMask, out var trigger);
				VolumeManager.instance.Update(cameraData.volumeStack, trigger, layerMask);
			}
		}

		[IDTag(1)]
		public static void DestroyVolumeStack(this Camera camera)
		{
			if (WrappersManagerImpl.IsPatched(2333))
			{
				WrappersManagerImpl.GetPatch(2333).__Gen_Wrap_1(camera);
				return;
			}
			UniversalAdditionalCameraData universalAdditionalCameraData = camera.GetUniversalAdditionalCameraData();
			camera.DestroyVolumeStack(universalAdditionalCameraData);
		}

		[IDTag(0)]
		public static void DestroyVolumeStack(this Camera camera, UniversalAdditionalCameraData cameraData)
		{
			if (WrappersManagerImpl.IsPatched(2334))
			{
				WrappersManagerImpl.GetPatch(2334).__Gen_Wrap_38(camera, cameraData);
			}
			else if (!(cameraData == null) && cameraData.volumeStack != null)
			{
				cameraData.volumeStack = null;
			}
		}

		internal static void GetVolumeLayerMaskAndTrigger(this Camera camera, UniversalAdditionalCameraData cameraData, out LayerMask layerMask, out Transform trigger)
		{
			if (WrappersManagerImpl.IsPatched(2330))
			{
				WrappersManagerImpl.GetPatch(2330).__Gen_Wrap_776(camera, cameraData, out layerMask, out trigger);
				return;
			}
			layerMask = 1;
			trigger = camera.transform;
			if (cameraData != null)
			{
				layerMask = cameraData.volumeLayerMask;
				trigger = ((cameraData.volumeTrigger != null) ? cameraData.volumeTrigger : trigger);
			}
			else if (camera.cameraType == CameraType.SceneView)
			{
				Camera main = Camera.main;
				UniversalAdditionalCameraData component = null;
				if (main != null && main.TryGetComponent<UniversalAdditionalCameraData>(out component))
				{
					layerMask = component.volumeLayerMask;
				}
				trigger = ((component != null && component.volumeTrigger != null) ? component.volumeTrigger : trigger);
			}
		}
	}
}
