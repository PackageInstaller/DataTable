namespace VGame.ModelView.Profile.PlatformPerformance
{
	internal sealed class XeSSSuperResolutionAlgorithm : SuperResolutionAlgorithmBase
	{
		private static readonly SuperResolutionAlgorithmMetadata MetadataDefinition;

		public override SuperResolutionAlgorithmId Id => (SuperResolutionAlgorithmId)(0);

		public override string Name => "XeSS";

		public override int Priority => 200;

		public override SuperResolutionAlgorithmMetadata Metadata => MetadataDefinition;

		public override bool IsEnvironmentSupported(out SuperResolutionFailureReason reason)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					reason = (SuperResolutionFailureReason)ExprUtility.Multiply((-1691519837), (0));
					return (byte)(1) != 0;
				default:
					num = ((!SuperResolutionCapability.IsXeSSSupported()) ? 2 : 1);
					break;
				case 2:
					reason = (SuperResolutionFailureReason)(4);
					return (byte)(0) != 0;
				}
			}
		}

		public unsafe override bool TryActivate(Camera camera, UniversalAdditionalCameraData cameraData, in SuperResolutionDetailData detail, out SuperResolutionFailureReason reason)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!SuperResolutionDetailUtil.TryEnableXeSS((Camera)(camera), (UniversalAdditionalCameraData)(cameraData), in *(UpscalerQualityParams*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref detail.pc.xess)))) ? 2 : 0);
					break;
				case 0:
					reason = (SuperResolutionFailureReason)ExprUtility.Multiply((-1691519837), (0));
					return (byte)(1) != 0;
				case 2:
					reason = (SuperResolutionFailureReason)5;
					return (byte)(0) != 0;
				}
			}
		}

		public override void Deactivate(UniversalAdditionalCameraData cameraDataOwner)
		{
			SuperResolutionDetailUtil.DisableAllUpscalers((UniversalAdditionalCameraData)(cameraDataOwner));
		}

		static XeSSSuperResolutionAlgorithm()
		{
			int id = ExprUtility.Multiply((-1691519837), (0));
			int inspectorOrder = 10;
			SuperResolutionDetailBinding[] array = new SuperResolutionDetailBinding[ExprUtility.Xor((-2097817526), (-2097817525))];
			array[0] = new SuperResolutionDetailBinding((SuperResolutionPlatformMask)ExprUtility.Xor((-2097817526), (-2097817525)), "pc.xess", (SuperResolutionEditorValueKind)(0));
			MetadataDefinition = new SuperResolutionAlgorithmMetadata((SuperResolutionAlgorithmId)id, "XeSS (PC)", inspectorOrder, new SuperResolutionDetailBindingList(array, 1));
		}
	}
}
