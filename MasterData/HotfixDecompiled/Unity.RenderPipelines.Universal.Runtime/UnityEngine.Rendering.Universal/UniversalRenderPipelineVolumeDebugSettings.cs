namespace UnityEngine.Rendering.Universal
{
	public class UniversalRenderPipelineVolumeDebugSettings : VolumeDebugSettings<UniversalAdditionalCameraData>
	{
		public override Type targetRenderPipeline
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1429))
				{
					return WrappersManagerImpl.GetPatch(1429).__Gen_Wrap_444(this);
				}
				return typeof(UniversalRenderPipeline);
			}
		}

		public override VolumeStack selectedCameraVolumeStack
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1430))
				{
					return WrappersManagerImpl.GetPatch(1430).__Gen_Wrap_445(this);
				}
				if (selectedCamera == null)
				{
					return null;
				}
				UniversalAdditionalCameraData component = selectedCamera.GetComponent<UniversalAdditionalCameraData>();
				if (component == null)
				{
					return null;
				}
				VolumeStack volumeStack = component.volumeStack;
				if (volumeStack != null)
				{
					return volumeStack;
				}
				return VolumeManager.instance.stack;
			}
		}

		public override LayerMask selectedCameraLayerMask
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1432))
				{
					return WrappersManagerImpl.GetPatch(1432).__Gen_Wrap_6(this);
				}
				if (!(selectedCamera != null))
				{
					return 0;
				}
				return selectedCamera.GetComponent<UniversalAdditionalCameraData>().volumeLayerMask;
			}
		}

		public override Vector3 selectedCameraPosition
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1434))
				{
					return WrappersManagerImpl.GetPatch(1434).__Gen_Wrap_251(this);
				}
				if (!(selectedCamera != null))
				{
					return Vector3.zero;
				}
				return selectedCamera.transform.position;
			}
		}
	}
}
