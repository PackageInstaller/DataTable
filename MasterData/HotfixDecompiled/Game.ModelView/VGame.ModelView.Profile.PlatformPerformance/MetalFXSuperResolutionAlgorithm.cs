namespace VGame.ModelView.Profile.PlatformPerformance
{
	internal sealed class MetalFXSuperResolutionAlgorithm : SuperResolutionAlgorithmBase
	{
		private static readonly SuperResolutionAlgorithmMetadata MetadataDefinition;

		public override SuperResolutionAlgorithmId Id => (SuperResolutionAlgorithmId)ExprUtility.Xor((-2097817526), (-2097817525));

		public override string Name => "MetalFX";

		public override int Priority => 300;

		public override SuperResolutionAlgorithmMetadata Metadata => MetadataDefinition;

		public override bool IsEnvironmentSupported(out SuperResolutionFailureReason reason)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = (SuperResolutionDetailUtil.IsMetalFXSupported() ? 1 : 2);
					break;
				case 1:
					reason = (SuperResolutionFailureReason)ExprUtility.Multiply((-1691519837), (0));
					return (byte)(1) != 0;
				case 2:
					reason = (SuperResolutionFailureReason)(4);
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
			}
		}

		public unsafe override bool TryActivate(Camera camera, UniversalAdditionalCameraData cameraData, in SuperResolutionDetailData detail, out SuperResolutionFailureReason reason)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					reason = (SuperResolutionFailureReason)(0);
					return (byte)(1) != 0;
				default:
					num = ((!SuperResolutionDetailUtil.TryEnableMetalFX((Camera)(camera), (UniversalAdditionalCameraData)(cameraData), in *(MetalFxParams*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref detail.ios.metalfx)))) ? 1 : 0);
					break;
				case 1:
					reason = (SuperResolutionFailureReason)5;
					return (byte)(0) != 0;
				}
			}
		}

		public override void Deactivate(UniversalAdditionalCameraData cameraDataOwner)
		{
			SuperResolutionDetailUtil.DisableAllUpscalers((UniversalAdditionalCameraData)(cameraDataOwner));
		}

		static MetalFXSuperResolutionAlgorithm()
		{
			int id = ExprUtility.Xor((-2097817526), (-2097817525));
			int inspectorOrder = ExprUtility.Xor((597055633), (597055631));
			SuperResolutionDetailBinding[] array = new SuperResolutionDetailBinding[ExprUtility.Xor((-2097817526), (-2097817525))];
			array[0] = new SuperResolutionDetailBinding((SuperResolutionPlatformMask)(4), "ios.metalfx", (SuperResolutionEditorValueKind)(1));
			MetadataDefinition = new SuperResolutionAlgorithmMetadata((SuperResolutionAlgorithmId)id, "MetalFX (iOS)", inspectorOrder, new SuperResolutionDetailBindingList(array, ExprUtility.Xor((-2097817526), (-2097817525))));
		}
	}
}
