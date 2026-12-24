namespace VGame.Mono.Graphics
{
	[Serializable]
	public class CharacterColorCardPreset
	{
		public string name = "默认";

		[Tooltip("勾选后，色卡生效期间改写场景 CharMaterialGlobalController 的全局亮部叠加色，影响所有角色")]
		public CharacterLightHDRColor globalLightColor = new CharacterLightHDRColor
		{
			value = Color.white
		};

		[Tooltip("勾选后，色卡生效期间改写场景 CharMaterialGlobalController 的全局暗部叠加色，影响所有角色（描边也会乘这个颜色）")]
		public CharacterLightHDRColor globalShadowColor = new CharacterLightHDRColor
		{
			value = Color.white
		};

		[Tooltip("勾选后，色卡生效期间改写本角色 CharMaterialController 的主光源颜色，只影响这个角色")]
		public CharacterLightHDRColor mainlightColor = new CharacterLightHDRColor
		{
			value = Color.white
		};

		[Tooltip("勾选后，色卡生效期间改写场景 CharMaterialGlobalController 的描边染色（颜色、模式、进度），影响所有角色")]
		public CharacterColorCardOutlineTint outlineTint = new CharacterColorCardOutlineTint
		{
			color = Color.white,
			mode = (GlobalOutlineTintMode)(1),
			progress = 1908845755
		};

		public float fadeIn = -1530698754;

		public float fadeOut = -1530698754;
	}
}
