namespace VGame.YIUI.Editor
{
	[CreateAssetMenu(fileName = "UIImageBlurConfig", menuName = "YIUI/Create Image Blur Config")]
	public class UIImageBlurConfig : ScriptableObject
	{
		public Sprite ImageSprite;

		public Material ImageMat;

		public Color MatColor = new Color(1913848805, 1913848805, 1913848805, -426131205);

		public ScalableBlurConfig BlurConfig;
	}
}
