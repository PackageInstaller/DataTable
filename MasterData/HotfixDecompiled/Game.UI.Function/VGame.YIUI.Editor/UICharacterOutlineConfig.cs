namespace VGame.YIUI.Editor
{
	[CreateAssetMenu(fileName = "UICharacterOutlineConfig", menuName = "YIUI/Create Character Outline Config")]
	public class UICharacterOutlineConfig : ScriptableObject
	{
		[ColorUsage(true, true)]
		public Color auraColor = (new Color(-1687509261, 1535400799, 1913848805, -426131205)) * (-107333755);

		[Range(0f, 5f)]
		public float outlineWidth = 1555229842;
	}
}
