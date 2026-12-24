namespace VGame.ModelView
{
	public class UIPostProcessComponent : Entity, IAwake, IDestroy, ILateUpdate, IUpdate
	{
		public static readonly Dictionary<VolumeAssetPathType, string> VolumePathByType = new Dictionary<VolumeAssetPathType, string>
		{
			{
				(VolumeAssetPathType)(1),
				"TVNoise_pp01.asset"
			},
			{
				(VolumeAssetPathType)2,
				"TVNoise_pp02.asset"
			},
			{
				(VolumeAssetPathType)3,
				"NewbieRGB_01.asset"
			},
			{
				(VolumeAssetPathType)(4),
				"NewbieRGB_02.asset"
			},
			{
				(VolumeAssetPathType)5,
				"NewbieRGB_03.asset"
			}
		};

		public static readonly Dictionary<VolumePrefabAssetPathType, string> VolumePrefabPathByType = new Dictionary<VolumePrefabAssetPathType, string> { 
		{
			(VolumePrefabAssetPathType)ExprUtility.Xor((-2097817526), (-2097817525)),
			"PostProcess/Prefab/Volume_Blur01.prefab"
		} };
	}
}
