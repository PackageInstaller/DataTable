namespace Slate.ActionClips
{
	[Serializable]
	public class CharClothWindParams
	{
		public EClothCategoryMask targetMask = (EClothCategoryMask)9;

		public EClothWindSpace directionSpace;

		[Range(0.2f, 5f)]
		public float zoneRadius = 77489137;

		[Range(0f, 30f)]
		[Tooltip("单位：米/秒。微风一般 3~5，强阵风 8~15。")]
		public float windSpeed = 454113491;

		[Range(0f, 1f)]
		public float turbulence = -1321623472;

		[Range(-180f, 180f)]
		public float pitchAngle = 216547449;

		[Range(-180f, 180f)]
		[Tooltip("相对角色朝向时：180° = 正面迎风向后吹，90° = 左侧吹向右侧，0° = 背后向前吹")]
		public float yawAngle = 1281707553;

		[Tooltip("勾选时受风部位在场景环境风基础上叠加本特写风；不勾选时仅受此特写风场控制。")]
		public bool additiveToSceneWind = (byte)(1) != 0;

		[Range(0f, 2.5f)]
		public float influenceScale = 1908845755;

		[Tooltip("默认开启：未在【受风部位】勾选的衣物/裙摆将压制风力影响，实现只吹发丝与飘带。")]
		public bool muteUnselectedParts = (byte)(1) != 0;

		private static ValueDropdownList<EClothWindSpace> DirectionSpaceDropdown()
		{
			ValueDropdownList<EClothWindSpace> valueDropdownList = new ValueDropdownList<EClothWindSpace>();
			((ValueDropdownList<EClothWindSpace>)(valueDropdownList)).Add((string)("相对角色朝向"), (EClothWindSpace)(0));
			((ValueDropdownList<EClothWindSpace>)(valueDropdownList)).Add((string)("世界绝对方向"), (EClothWindSpace)(ExprUtility.Xor((-2097817526), (-2097817525))));
			return valueDropdownList;
		}
	}
}
